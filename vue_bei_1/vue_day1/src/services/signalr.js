/**
 * SignalR 实时数据服务
 * 用于连接后端SignalR Hub并接收实时传感器数据
 */
import * as signalR from '@microsoft/signalr'

class SignalRService {
  constructor() {
    this.connection = null
    this.isConnected = false
    this.reconnectAttempts = 0
    this.maxReconnectAttempts = 5
    this.listeners = new Map()
  }

  /**
   * 初始化SignalR连接
   */
  async init() {
    if (this.connection) {
      console.log('SignalR连接已存在')
      return
    }

    try {
      this.connection = new signalR.HubConnectionBuilder()
        .withUrl('/sensorhub', {
          skipNegotiation: true,
          transport: signalR.HttpTransportType.WebSockets
        })
        .withAutomaticReconnect({
          nextRetryDelayInMilliseconds: (retryContext) => {
            if (retryContext.previousRetryCount >= this.maxReconnectAttempts) {
              return null // 停止重连
            }
            return Math.min(1000 * Math.pow(2, retryContext.previousRetryCount), 30000)
          }
        })
        .configureLogging(signalR.LogLevel.Information)
        .build()

      // 注册连接事件
      this.registerConnectionEvents()

      // 启动连接
      await this.connection.start()
      this.isConnected = true
      this.reconnectAttempts = 0
      console.log('SignalR连接成功')
    } catch (error) {
      console.error('SignalR连接失败:', error)
      this.isConnected = false
      throw error
    }
  }

  /**
   * 注册连接事件
   */
  registerConnectionEvents() {
    // 连接成功
    this.connection.onreconnected((connectionId) => {
      console.log('SignalR重新连接成功, ConnectionId:', connectionId)
      this.isConnected = true
      this.reconnectAttempts = 0
      // 重新订阅
      this.resubscribeAll()
    })

    // 正在重连
    this.connection.onreconnecting((error) => {
      console.log('SignalR正在重连...', error)
      this.isConnected = false
      this.reconnectAttempts++
    })

    // 连接关闭
    this.connection.onclose((error) => {
      console.log('SignalR连接关闭', error)
      this.isConnected = false
    })

    // 注册数据接收事件
    this.connection.on('SensorDataUpdate', (data) => {
      console.log('收到传感器数据更新:', data)
      this.notifyListeners('SensorDataUpdate', data)
    })

    this.connection.on('SingleSensorUpdate', (data) => {
      console.log('收到单条传感器更新:', data)
      this.notifyListeners('SingleSensorUpdate', data)
    })

    this.connection.on('AlarmTriggered', (data) => {
      console.log('收到报警信息:', data)
      this.notifyListeners('AlarmTriggered', data)
    })

    this.connection.on('AlarmsTriggered', (data) => {
      console.log('收到批量报警信息:', data)
      this.notifyListeners('AlarmsTriggered', data)
    })

    this.connection.on('SystemStatusUpdate', (data) => {
      console.log('收到系统状态更新:', data)
      this.notifyListeners('SystemStatusUpdate', data)
    })

    this.connection.on('Connected', (message) => {
      console.log('SignalR:', message)
      this.notifyListeners('Connected', message)
    })

    this.connection.on('Subscribed', (message) => {
      console.log('SignalR:', message)
      this.notifyListeners('Subscribed', message)
    })

    this.connection.on('Unsubscribed', (message) => {
      console.log('SignalR:', message)
      this.notifyListeners('Unsubscribed', message)
    })

    this.connection.on('Pong', (timestamp) => {
      console.log('SignalR Pong:', timestamp)
      this.notifyListeners('Pong', timestamp)
    })
  }

  /**
   * 添加事件监听器
   */
  addListener(eventName, callback) {
    if (!this.listeners.has(eventName)) {
      this.listeners.set(eventName, [])
    }
    this.listeners.get(eventName).push(callback)

    // 返回取消订阅函数
    return () => {
      const callbacks = this.listeners.get(eventName)
      const index = callbacks.indexOf(callback)
      if (index > -1) {
        callbacks.splice(index, 1)
      }
    }
  }

  /**
   * 通知所有监听器
   */
  notifyListeners(eventName, data) {
    const callbacks = this.listeners.get(eventName)
    if (callbacks) {
      callbacks.forEach(callback => {
        try {
          callback(data)
        } catch (error) {
          console.error(`执行${eventName}监听器时出错:`, error)
        }
      })
    }
  }

  /**
   * 重新订阅所有
   */
  resubscribeAll() {
    // 通知所有监听器重新订阅
    this.notifyListeners('Reconnected', null)
  }

  /**
   * 订阅指定桥梁的数据
   */
  async subscribeBridge(bridgeId) {
    if (!this.isConnected) {
      console.warn('SignalR未连接，无法订阅')
      return
    }
    try {
      await this.connection.invoke('SubscribeBridge', bridgeId)
      console.log(`已订阅桥梁 ${bridgeId} 的数据`)
    } catch (error) {
      console.error(`订阅桥梁 ${bridgeId} 失败:`, error)
    }
  }

  /**
   * 取消订阅指定桥梁的数据
   */
  async unsubscribeBridge(bridgeId) {
    if (!this.isConnected) return
    try {
      await this.connection.invoke('UnsubscribeBridge', bridgeId)
      console.log(`已取消订阅桥梁 ${bridgeId} 的数据`)
    } catch (error) {
      console.error(`取消订阅桥梁 ${bridgeId} 失败:`, error)
    }
  }

  /**
   * 订阅所有传感器数据
   */
  async subscribeAll() {
    if (!this.isConnected) {
      console.warn('SignalR未连接，无法订阅')
      return
    }
    try {
      await this.connection.invoke('SubscribeAll')
      console.log('已订阅所有传感器数据')
    } catch (error) {
      console.error('订阅所有传感器数据失败:', error)
    }
  }

  /**
   * 取消订阅所有传感器数据
   */
  async unsubscribeAll() {
    if (!this.isConnected) return
    try {
      await this.connection.invoke('UnsubscribeAll')
      console.log('已取消订阅所有传感器数据')
    } catch (error) {
      console.error('取消订阅所有传感器数据失败:', error)
    }
  }

  /**
   * 获取传感器列表
   */
  async getSensors(bridgeId) {
    if (!this.isConnected) {
      console.warn('SignalR未连接')
      return null
    }
    try {
      return await this.connection.invoke('GetSensors', bridgeId)
    } catch (error) {
      console.error('获取传感器列表失败:', error)
      return null
    }
  }

  /**
   * 发送心跳
   */
  async ping() {
    if (!this.isConnected) return
    try {
      await this.connection.invoke('Ping')
    } catch (error) {
      console.error('发送心跳失败:', error)
    }
  }

  /**
   * 断开连接
   */
  async disconnect() {
    if (this.connection) {
      try {
        await this.connection.stop()
        console.log('SignalR连接已断开')
      } catch (error) {
        console.error('断开SignalR连接失败:', error)
      } finally {
        this.connection = null
        this.isConnected = false
      }
    }
  }

  /**
   * 获取连接状态
   */
  getConnectionState() {
    return {
      isConnected: this.isConnected,
      connectionId: this.connection?.connectionId
    }
  }
}

// 创建单例实例
const signalRService = new SignalRService()

export default signalRService
