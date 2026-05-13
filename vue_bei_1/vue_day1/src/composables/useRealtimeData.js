import { ref, onMounted, onUnmounted, watch } from 'vue'
import signalRService from '@/services/signalr'
import { useSensorStore } from '@/stores/sensor'
import { useAlertStore } from '@/stores/alert'
import { useBridgeStore } from '@/stores/bridge'
import { ElMessage } from 'element-plus'

export function useRealtimeData(options = {}) {
  const {
    autoConnect = true,
    autoSubscribe = true,
    bridgeId: initialBridgeId = null,
    onDataUpdate = null,
    onAlarm = null
  } = options

  const sensorStore = useSensorStore()
  const alertStore = useAlertStore()
  const bridgeStore = useBridgeStore()

  const isConnected = ref(false)
  const isSubscribed = ref(false)
  const connectionError = ref(null)
  const lastUpdateTime = ref(null)
  const dataUpdateCount = ref(0)

  let unsubscribeCallbacks = []

  const initConnection = async () => {
    try {
      connectionError.value = null
      await signalRService.init()
      isConnected.value = true
      console.log('实时数据连接成功')

      const unsubscribeData = signalRService.addListener('SensorDataUpdate', handleSensorDataUpdate)
      const unsubscribeSingle = signalRService.addListener('SingleSensorUpdate', handleSingleSensorUpdate)
      const unsubscribeAlarm = signalRService.addListener('AlarmTriggered', handleAlarmTriggered)
      const unsubscribeAlarms = signalRService.addListener('AlarmsTriggered', handleAlarmsTriggered)
      const unsubscribeStatus = signalRService.addListener('SystemStatusUpdate', handleSystemStatusUpdate)

      unsubscribeCallbacks = [unsubscribeData, unsubscribeSingle, unsubscribeAlarm, unsubscribeAlarms, unsubscribeStatus]

      if (autoSubscribe) {
        await subscribeToBridge()
      }
    } catch (error) {
      console.error('实时数据连接失败:', error)
      connectionError.value = error.message || '连接失败'
      isConnected.value = false
      ElMessage.error('实时数据连接失败，请检查网络')
    }
  }

  const handleSensorDataUpdate = (data) => {
    if (!data || !Array.isArray(data)) {
      console.warn('收到的数据格式不正确:', data)
      return
    }

    data.forEach((item) => {
      if (item.sensorId === undefined) {
        return
      }

      const sensorId = item.sensorId.toString()
      const mainValue = getMainValue(item)
      sensorStore.realtimeData[sensorId] = mainValue
      sensorStore.sensorDataMap[sensorId] = {
        ...item,
        value: mainValue,
        timestamp: item.recordTime || new Date().toISOString()
      }

      if (!sensorStore.vibrationHistory[sensorId]) {
        sensorStore.vibrationHistory[sensorId] = []
      }

      sensorStore.vibrationHistory[sensorId].push({
        timestamp: item.recordTime || new Date().toISOString(),
        value: mainValue,
        sensorId,
        sensorType: item.sensorType,
        sensorName: item.sensorName
      })

      if (sensorStore.vibrationHistory[sensorId].length > 100) {
        sensorStore.vibrationHistory[sensorId].shift()
      }

      const sensor = sensorStore.sensorList.find((s) => s.sensorId?.toString() === item.sensorId?.toString())
      if (sensor) {
        sensor.currentValue = mainValue
        sensor.status = item.status
        sensor.lastUpdate = item.recordTime
      }
    })

    lastUpdateTime.value = new Date()
    dataUpdateCount.value += data.length

    if (onDataUpdate) {
      onDataUpdate(data)
    }
  }

  const getMainValue = (sensorData) => {
    const type = (sensorData.sensorType || '').toLowerCase()
    switch (type) {
      case 'temperature':
      case 'humidity':
      case 'windspeed':
      case 'pressure':
      case 'airpressure':
      case 'displacement':
      case 'strain':
      case 'rainfall':
        return sensorData.valueFloat1 || 0
      case 'winddirection':
        return sensorData.valueFloat2 || 0
      case 'vibration':
        return sensorData.valueFloat3 || sensorData.valueFloat1 || 0
      case 'traffic':
      case 'trafficflow':
        return sensorData.valueInt1 || 0
      case 'vehiclespeed':
        return sensorData.valueFloat1 || 0
      case 'trafficintensity':
        return sensorData.valueFloat2 || 0
      default:
        return sensorData.valueFloat1 || 0
    }
  }

  const handleSingleSensorUpdate = (data) => {
    if (!data || data.sensorId === undefined) return

    const sensorId = data.sensorId.toString()
    const mainValue = getMainValue(data)

    sensorStore.realtimeData[sensorId] = mainValue

    if (!sensorStore.vibrationHistory[sensorId]) {
      sensorStore.vibrationHistory[sensorId] = []
    }

    sensorStore.vibrationHistory[sensorId].push({
      timestamp: data.recordTime || new Date().toISOString(),
      value: mainValue,
      sensorId,
      sensorType: data.sensorType,
      sensorName: data.sensorName
    })

    if (sensorStore.vibrationHistory[sensorId].length > 100) {
      sensorStore.vibrationHistory[sensorId].shift()
    }

    const sensor = sensorStore.sensorList.find((s) => s.sensorId?.toString() === data.sensorId?.toString())
    if (sensor) {
      sensor.currentValue = mainValue
      sensor.status = data.status
      sensor.lastUpdate = data.recordTime
    }

    lastUpdateTime.value = new Date()
    dataUpdateCount.value++

    if (onDataUpdate) {
      onDataUpdate([data])
    }
  }

  const normalizeAlarm = (alarm) => {
    const bridge = alarm.bridge || alarm.Bridge
    const sensor = alarm.sensor || alarm.Sensor
    const alarmLevel = alarm.alarmLevel || alarm.AlarmLevel

    return {
      alertId: alarm.alertId || alarm.alarmId || alarm.AlarmId || `alert_${Date.now()}_${alarm.sensorId || alarm.SensorId || ''}`,
      sensorId: alarm.sensorId || alarm.SensorId,
      sensorName:
        alarm.sensorName ||
        sensor?.sensorCode ||
        sensor?.SensorCode ||
        alarm.sensorCode ||
        alarm.SensorCode ||
        '未知传感器',
      bridgeId: alarm.bridgeId || alarm.BridgeId,
      bridgeName:
        alarm.bridgeName ||
        bridge?.bridgeName ||
        bridge?.BridgeName ||
        '未知桥梁',
      value: alarm.value ?? alarm.Value,
      threshold: alarm.threshold ?? alarm.Threshold,
      severity: alarm.severity || mapSeverity(alarmLevel),
      message: alarm.message || alarm.Message || '监测值触发报警',
      timestamp: alarm.timestamp || alarm.alarmTime || alarm.AlarmTime || new Date().toISOString(),
      status: alarm.isAcknowledged || alarm.IsAcknowledged ? 'processed' : 'unprocessed',
      alarmType: alarm.alarmType || alarm.AlarmType || '',
      sensorType:
        sensor?.sensorType?.typeName ||
        sensor?.SensorType?.TypeName ||
        sensor?.sensorTypeName ||
        sensor?.SensorTypeName ||
        '',
      unit:
        sensor?.sensorType?.unit ||
        sensor?.SensorType?.Unit ||
        alarm.unit ||
        alarm.Unit ||
        ''
    }
  }

  const handleAlarmTriggered = (data) => {
    console.log('收到报警:', data)
    const normalized = normalizeAlarm(data)
    alertStore.addAlarm(normalized)

    ElMessage({
      message: `报警: ${normalized.message}`,
      type: normalized.severity === 'Critical' ? 'error' : 'warning',
      duration: 5000,
      showClose: true
    })

    if (onAlarm) {
      onAlarm(normalized)
    }
  }

  const handleAlarmsTriggered = (alarms) => {
    if (!alarms || !Array.isArray(alarms)) return

    const normalizedAlarms = alarms.map((alarm) => normalizeAlarm(alarm))
    normalizedAlarms.forEach((alarm) => alertStore.addAlarm(alarm))

    ElMessage({
      message: `收到 ${normalizedAlarms.length} 条报警，请及时处理`,
      type: 'warning',
      duration: 5000,
      showClose: true
    })

    if (onAlarm) {
      onAlarm(normalizedAlarms)
    }
  }

  const handleSystemStatusUpdate = (data) => {
    console.log('系统状态更新:', data)

    if (data.sensorStatuses) {
      data.sensorStatuses.forEach((status) => {
        const sensor = sensorStore.sensorList.find((s) => s.sensorId?.toString() === status.sensorId?.toString())
        if (sensor) {
          sensor.status = status.status
          sensor.lastHeartbeat = status.lastHeartbeat
        }
      })
    }
  }

  const subscribeToBridge = async (targetBridgeId = null) => {
    const bridgeId = targetBridgeId || initialBridgeId || bridgeStore.currentBridgeId

    if (!bridgeId) {
      await subscribeAll()
      return
    }

    try {
      await signalRService.subscribeBridge(bridgeId)
      await signalRService.subscribeAll()
      isSubscribed.value = true
    } catch (error) {
      console.error('订阅桥梁失败，尝试订阅全部:', error)
      try {
        await subscribeAll()
      } catch (allError) {
        console.error('订阅全部传感器失败:', allError)
        ElMessage.error('订阅实时数据失败')
      }
    }
  }

  const unsubscribeFromBridge = async (targetBridgeId = null) => {
    const bridgeId = targetBridgeId || initialBridgeId || bridgeStore.currentBridgeId
    if (!bridgeId) return

    try {
      await signalRService.unsubscribeBridge(bridgeId)
      isSubscribed.value = false
    } catch (error) {
      console.error('取消订阅失败:', error)
    }
  }

  const subscribeAll = async () => {
    try {
      await signalRService.subscribeAll()
      isSubscribed.value = true
    } catch (error) {
      console.error('订阅全部传感器失败:', error)
      throw error
    }
  }

  const disconnect = async () => {
    unsubscribeCallbacks.forEach((unsubscribe) => {
      if (typeof unsubscribe === 'function') {
        unsubscribe()
      }
    })
    unsubscribeCallbacks = []

    await signalRService.disconnect()
    isConnected.value = false
    isSubscribed.value = false
  }

  const reconnect = async () => {
    await disconnect()
    await initConnection()
  }

  if (autoSubscribe && !initialBridgeId) {
    watch(
      () => bridgeStore.currentBridgeId,
      async (newBridgeId, oldBridgeId) => {
        if (newBridgeId && newBridgeId !== oldBridgeId) {
          if (oldBridgeId) {
            await unsubscribeFromBridge(oldBridgeId)
          }
          if (isConnected.value) {
            await subscribeToBridge(newBridgeId)
          }
        }
      }
    )
  }

  onMounted(() => {
    if (autoConnect) {
      initConnection()
    }
  })

  onUnmounted(() => {
    disconnect()
  })

  return {
    isConnected,
    isSubscribed,
    connectionError,
    lastUpdateTime,
    dataUpdateCount,
    initConnection,
    subscribeToBridge,
    unsubscribeFromBridge,
    subscribeAll,
    disconnect,
    reconnect
  }
}

function mapSeverity(level) {
  if (level === '红色') return 'Critical'
  return 'Warning'
}

export default useRealtimeData
