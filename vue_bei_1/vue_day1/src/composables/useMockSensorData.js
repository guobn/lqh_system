import { ref, onMounted, onUnmounted } from 'vue'

const sensorPoints = [
  { id: 's1', name: '测点1', location: '跨中', bridgeId: 'b1', pierId: 'p0', threshold: 1.5, enabled: true },
  { id: 's2', name: '测点2', location: '1/4跨', bridgeId: 'b1', pierId: 'p0', threshold: 1.5, enabled: true },
  { id: 's3', name: '测点3', location: '3/4跨', bridgeId: 'b1', pierId: 'p0', threshold: 1.5, enabled: true },
  { id: 's4', name: '测点4', location: '桥墩1', bridgeId: 'b1', pierId: 'p1', threshold: 1.2, enabled: true },
  { id: 's5', name: '测点5', location: '桥墩2', bridgeId: 'b1', pierId: 'p2', threshold: 1.2, enabled: true },
  { id: 's6', name: '测点6', location: '桥墩3', bridgeId: 'b1', pierId: 'p3', threshold: 1.2, enabled: true }
]

const bridgeTreeData = [
  {
    label: '长江大桥',
    children: [
      {
        label: '桥墩区域',
        children: [
          { id: 's4', label: '测点4 (桥墩1)', location: '桥墩1', threshold: 1.2 },
          { id: 's5', label: '测点5 (桥墩2)', location: '桥墩2', threshold: 1.2 },
          { id: 's6', label: '测点6 (桥墩3)', location: '桥墩3', threshold: 1.2 }
        ]
      },
      {
        label: '跨中区域',
        children: [
          { id: 's1', label: '测点1 (跨中)', location: '跨中', threshold: 1.5 },
          { id: 's2', label: '测点2 (1/4跨)', location: '1/4跨', threshold: 1.5 },
          { id: 's3', label: '测点3 (3/4跨)', location: '3/4跨', threshold: 1.5 }
        ]
      }
    ]
  }
]

function generateRandomVibration() {
  return Math.round((Math.random() * 1.9 + 0.1) * 100) / 100
}

function generateVibrationWithOccasionalSpike() {
  const base = Math.random() * 1.4 + 0.1
  if (Math.random() < 0.05) {
    return Math.round((base + 0.5) * 100) / 100
  }
  return Math.round(base * 100) / 100
}

export function useMockSensorData() {
  const sensorList = ref(sensorPoints)
  const treeData = ref(bridgeTreeData)
  const realtimeData = ref({})
  const vibrationHistory = ref({})
  const onlineCount = ref(6)
  const totalCount = ref(6)

  let intervalId = null

  const initSensors = () => {
    sensorPoints.forEach(sensor => {
      realtimeData.value[sensor.id] = generateRandomVibration()
      vibrationHistory.value[sensor.id] = []
    })
  }

  const startSimulation = () => {
    initSensors()
    intervalId = window.setInterval(() => {
      sensorPoints.forEach(sensor => {
        if (sensor.enabled) {
          const newValue = generateVibrationWithOccasionalSpike()
          realtimeData.value[sensor.id] = newValue
          
          const history = vibrationHistory.value[sensor.id] || []
          history.push({
            timestamp: new Date().toISOString(),
            value: newValue,
            sensorId: sensor.id
          })
          
          if (history.length > 60) {
            history.shift()
          }
          vibrationHistory.value[sensor.id] = history
        }
      })
    }, 1000)
  }

  const stopSimulation = () => {
    if (intervalId) {
      clearInterval(intervalId)
      intervalId = null
    }
  }

  const getSensorById = (id) => {
    return sensorList.value.find(s => s.id === id)
  }

  const getFlattenedSensors = () => {
    return sensorList.value.map(s => ({
      value: s.id,
      label: `${s.name} (${s.location})`
    }))
  }

  onMounted(() => {
    startSimulation()
  })

  onUnmounted(() => {
    stopSimulation()
  })

  return {
    sensorList,
    treeData,
    realtimeData,
    vibrationHistory,
    onlineCount,
    totalCount,
    startSimulation,
    stopSimulation,
    getSensorById,
    getFlattenedSensors
  }
}
