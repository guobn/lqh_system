import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { getSensors, getSensorDetail } from '@/api/sensor'

/**
 * 传感器管理 Store
 * 管理传感器列表、实时数据和状态
 */
export const useSensorStore = defineStore('sensor', () => {
  // State
  const sensorList = ref([])
  const realtimeData = ref({})  // 存储传感器实时数值 { sensorId: value }
  const sensorDataMap = ref({}) // 存储完整传感器数据 { sensorId: { sensorId, sensorName, value, ... } }
  const vibrationHistory = ref({}) // 存储历史数据 { sensorId: [{ timestamp, value }, ...] }
  const loading = ref(false)
  let simulationInterval = null

  // Getters
  const totalCount = computed(() => sensorList.value.length)
  
  const onlineCount = computed(() => {
    return sensorList.value.filter(s => s.status === 'ONLINE').length
  })

  const offlineCount = computed(() => {
    return sensorList.value.filter(s => s.status === 'OFFLINE').length
  })

  const faultCount = computed(() => {
    return sensorList.value.filter(s => s.status === 'FAULT').length
  })

  const treeData = computed(() => {
    // 按位置分组构建树形数据
    const groups = {}
    sensorList.value.forEach(sensor => {
      const location = sensor.location || '其他'
      if (!groups[location]) {
        groups[location] = []
      }
      groups[location].push({
        id: sensor.sensorId,
        label: sensor.sensorName,
        ...sensor
      })
    })

    return Object.entries(groups).map(([location, sensors]) => ({
      id: `group-${location}`,
      label: location,
      children: sensors
    }))
  })

  // Actions
  /**
   * 加载传感器列表
   * @param {string} bridgeId - 桥梁ID
   */
  const loadSensors = async (bridgeId) => {
    loading.value = true
    try {
      const res = await getSensors(bridgeId)
      if (res.code === 200) {
        sensorList.value = res.data
        // 初始化实时数据（不再使用模拟数据）
        sensorList.value.forEach(sensor => {
          const sensorId = sensor.sensorId.toString()
          if (!realtimeData.value[sensorId]) {
            realtimeData.value[sensorId] = 0
            vibrationHistory.value[sensorId] = []
          }
        })
        // 不再启动模拟数据，使用真实数据
        // startSimulation()
        console.log('传感器列表加载完成，等待真实数据...')
      }
    } catch (error) {
      console.error('获取传感器列表失败:', error)
    } finally {
      loading.value = false
    }
  }

  /**
   * 获取传感器详情
   * @param {string} sensorId - 传感器ID
   */
  const getSensorInfo = async (sensorId) => {
    try {
      const res = await getSensorDetail(sensorId)
      if (res.code === 200) {
        return res.data
      }
    } catch (error) {
      console.error('获取传感器详情失败:', error)
    }
    return null
  }

  /**
   * 添加传感器
   * @param {Object} sensor - 传感器信息
   */
  const addSensor = (sensor) => {
    sensorList.value.push({
      ...sensor,
      sensorId: `s${Date.now()}`,
      status: 'ONLINE',
      lastHeartbeat: new Date().toISOString(),
      createTime: new Date().toISOString()
    })
  }

  /**
   * 更新传感器
   * @param {string} sensorId - 传感器ID
   * @param {Object} data - 更新的数据
   */
  const updateSensor = (sensorId, data) => {
    const index = sensorList.value.findIndex(s => s.sensorId === sensorId)
    if (index !== -1) {
      sensorList.value[index] = { ...sensorList.value[index], ...data }
    }
  }

  /**
   * 删除传感器
   * @param {string} sensorId - 传感器ID
   */
  const deleteSensor = (sensorId) => {
    const index = sensorList.value.findIndex(s => s.sensorId === sensorId)
    if (index !== -1) {
      sensorList.value.splice(index, 1)
      delete realtimeData.value[sensorId]
      delete vibrationHistory.value[sensorId]
    }
  }

  /**
   * 重置传感器API密钥
   * @param {string} sensorId - 传感器ID
   */
  const resetApiKey = (sensorId) => {
    const index = sensorList.value.findIndex(s => s.sensorId === sensorId)
    if (index !== -1) {
      sensorList.value[index].apiKey = `key_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`
    }
  }

  /**
   * 启动数据模拟
   */
  const startSimulation = () => {
    if (simulationInterval) {
      clearInterval(simulationInterval)
    }
    
    simulationInterval = setInterval(() => {
      sensorList.value.forEach(sensor => {
        if (sensor.status === 'ONLINE') {
          const newValue = generateVibrationWithOccasionalSpike(sensor.threshold)
          realtimeData.value[sensor.sensorId] = newValue
          
          // 更新历史数据
          const history = vibrationHistory.value[sensor.sensorId] || []
          history.push({
            timestamp: new Date().toISOString(),
            value: newValue,
            sensorId: sensor.sensorId
          })
          
          // 保持最多60条历史记录
          if (history.length > 60) {
            history.shift()
          }
          vibrationHistory.value[sensor.sensorId] = history
        }
      })
    }, 1000)
  }

  /**
   * 停止数据模拟
   */
  const stopSimulation = () => {
    if (simulationInterval) {
      clearInterval(simulationInterval)
      simulationInterval = null
    }
  }

  /**
   * 生成随机振动值
   */
  const generateRandomVibration = () => {
    return Math.round((Math.random() * 1.9 + 0.1) * 100) / 100
  }

  /**
   * 生成带有偶尔峰值的振动值
   * @param {number} threshold - 阈值
   */
  const generateVibrationWithOccasionalSpike = (threshold = 1.5) => {
    const base = Math.random() * (threshold * 0.8) + 0.1
    if (Math.random() < 0.05) {
      return Math.round((base + threshold * 0.3) * 100) / 100
    }
    return Math.round(base * 100) / 100
  }

  /**
   * 获取传感器当前值（优先使用真实数据，如果没有则使用模拟数据）
   * @param {string} sensorId - 传感器ID
   * @returns {number} 传感器当前值
   */
  const getSensorValue = (sensorId) => {
    // 优先返回真实数据
    if (realtimeData.value[sensorId] !== undefined) {
      return realtimeData.value[sensorId]
    }
    // 如果没有真实数据，返回0（不再使用模拟数据）
    return 0
  }

  /**
   * 获取传感器完整数据
   * @param {string} sensorId - 传感器ID
   * @returns {Object} 传感器完整数据
   */
  const getSensorData = (sensorId) => {
    return sensorDataMap.value[sensorId] || null
  }

  /**
   * 获取传感器历史数据
   * @param {string} sensorId - 传感器ID
   * @returns {Array} 历史数据数组
   */
  const getSensorHistory = (sensorId) => {
    return vibrationHistory.value[sensorId] || []
  }

  return {
    // State
    sensorList,
    realtimeData,
    sensorDataMap,
    vibrationHistory,
    loading,
    // Getters
    totalCount,
    onlineCount,
    offlineCount,
    faultCount,
    treeData,
    // Actions
    loadSensors,
    getSensorInfo,
    addSensor,
    updateSensor,
    deleteSensor,
    resetApiKey,
    startSimulation,
    stopSimulation,
    getSensorValue,
    getSensorData,
    getSensorHistory
  }
})
