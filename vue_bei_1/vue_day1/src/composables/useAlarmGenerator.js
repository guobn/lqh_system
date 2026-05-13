import { ref, onMounted, onUnmounted } from 'vue'

const alarmList = ref([])
let alarmIdCounter = 1

function generateInitialAlarms() {
  const sensors = [
    { id: 's1', name: '测点1 (跨中)' },
    { id: 's2', name: '测点2 (1/4跨)' },
    { id: 's3', name: '测点3 (3/4跨)' },
    { id: 's4', name: '测点4 (桥墩1)' },
    { id: 's5', name: '测点5 (桥墩2)' },
    { id: 's6', name: '测点6 (桥墩3)' }
  ]

  const alarms = []
  const now = new Date()

  for (let i = 0; i < 8; i++) {
    const sensor = sensors[Math.floor(Math.random() * sensors.length)]
    const threshold = sensor.id === 's4' || sensor.id === 's5' || sensor.id === 's6' ? 1.2 : 1.5
    const value = Math.round((threshold + Math.random() * 0.8) * 100) / 100
    const time = new Date(now.getTime() - i * 3600000 * Math.random() * 5)
    
    alarms.push({
      id: `alarm${alarmIdCounter++}`,
      time: time.toISOString().replace('T', ' ').substring(0, 19),
      sensorId: sensor.id,
      sensorName: sensor.name,
      value,
      threshold,
      status: i < 3 ? 'unprocessed' : 'processed'
    })
  }

  return alarms.sort((a, b) => new Date(b.time).getTime() - new Date(a.time).getTime())
}

export function useAlarmGenerator() {
  const alarms = ref([])
  const todayAlarmCount = ref(0)
  
  let intervalId = null

  const initAlarms = () => {
    alarms.value = generateInitialAlarms()
    todayAlarmCount.value = alarms.value.length
  }

  const generateNewAlarm = () => {
    if (Math.random() < 0.1) {
      const sensors = [
        { id: 's1', name: '测点1 (跨中)' },
        { id: 's2', name: '测点2 (1/4跨)' },
        { id: 's3', name: '测点3 (3/4跨)' }
      ]
      const sensor = sensors[Math.floor(Math.random() * sensors.length)]
      const threshold = 1.5
      const value = Math.round((threshold + Math.random() * 0.5) * 100) / 100

      const newAlarm = {
        id: `alarm${alarmIdCounter++}`,
        time: new Date().toISOString().replace('T', ' ').substring(0, 19),
        sensorId: sensor.id,
        sensorName: sensor.name,
        value,
        threshold,
        status: 'unprocessed'
      }

      alarms.value.unshift(newAlarm)
      todayAlarmCount.value++
    }
  }

  const startAlarmSimulation = () => {
    initAlarms()
    intervalId = window.setInterval(generateNewAlarm, 10000)
  }

  const stopAlarmSimulation = () => {
    if (intervalId) {
      clearInterval(intervalId)
      intervalId = null
    }
  }

  const processAlarm = (alarmId) => {
    const alarm = alarms.value.find(a => a.id === alarmId)
    if (alarm) {
      alarm.status = 'processed'
    }
  }

  const batchProcessAlarms = (alarmIds) => {
    alarmIds.forEach(id => {
      const alarm = alarms.value.find(a => a.id === id)
      if (alarm) {
        alarm.status = 'processed'
      }
    })
  }

  const getStatistics = () => {
    return {
      total: alarms.value.length,
      unprocessed: alarms.value.filter(a => a.status === 'unprocessed').length,
      processed: alarms.value.filter(a => a.status === 'processed').length
    }
  }

  const getLatestAlarms = (count = 5) => {
    return alarms.value.slice(0, count)
  }

  onMounted(() => {
    startAlarmSimulation()
  })

  onUnmounted(() => {
    stopAlarmSimulation()
  })

  return {
    alarms,
    todayAlarmCount,
    startAlarmSimulation,
    stopAlarmSimulation,
    processAlarm,
    batchProcessAlarms,
    getStatistics,
    getLatestAlarms
  }
}
