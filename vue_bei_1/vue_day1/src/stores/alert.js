import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { getAlerts, updateAlertStatus } from '@/api/alert'

export const useAlertStore = defineStore('alert', () => {
  const alarms = ref([])
  const loading = ref(false)
  let alarmCheckInterval = null

  const totalCount = computed(() => alarms.value.length)
  const unprocessedCount = computed(() => alarms.value.filter((alarm) => alarm.status === 'unprocessed').length)
  const processedCount = computed(() => alarms.value.filter((alarm) => alarm.status === 'processed').length)
  const todayCount = computed(() => {
    const today = new Date().toDateString()
    return alarms.value.filter((alarm) => new Date(alarm.timestamp).toDateString() === today).length
  })

  const loadAlarms = async (params = {}) => {
    loading.value = true
    try {
      const res = await getAlerts(params)
      if (res.code === 200) {
        alarms.value = res.data
      }
    } catch (error) {
      console.error('加载报警列表失败:', error)
    } finally {
      loading.value = false
    }
  }

  const processAlarm = async (alertId, acknowledgedBy) => {
    try {
      const res = await updateAlertStatus(alertId, 'processed', acknowledgedBy)
      if (res.code === 200) {
        const alarm = alarms.value.find((item) => item.alertId === alertId)
        if (alarm) {
          alarm.status = 'processed'
          alarm.processTime = new Date().toISOString()
        }
        return true
      }
    } catch (error) {
      console.error('确认报警失败:', error)
    }
    return false
  }

  const batchProcessAlarms = async (alertIds, acknowledgedBy) => {
    try {
      await Promise.all(alertIds.map((id) => updateAlertStatus(id, 'processed', acknowledgedBy)))
      alertIds.forEach((id) => {
        const alarm = alarms.value.find((item) => item.alertId === id)
        if (alarm) {
          alarm.status = 'processed'
          alarm.processTime = new Date().toISOString()
        }
      })
      return true
    } catch (error) {
      console.error('批量确认报警失败:', error)
    }
    return false
  }

  const addAlarm = (alarm) => {
    const normalizedAlarm = {
      ...alarm,
      alertId: alarm.alertId || `alert${Date.now()}`,
      status: alarm.status || 'unprocessed',
      timestamp: alarm.timestamp || new Date().toISOString()
    }

    const existingIndex = alarms.value.findIndex((item) => item.alertId === normalizedAlarm.alertId)
    if (existingIndex !== -1) {
      alarms.value.splice(existingIndex, 1, {
        ...alarms.value[existingIndex],
        ...normalizedAlarm
      })
      return
    }

    alarms.value.unshift(normalizedAlarm)
  }

  const deleteAlarm = (alertId) => {
    const index = alarms.value.findIndex((alarm) => alarm.alertId === alertId)
    if (index !== -1) {
      alarms.value.splice(index, 1)
    }
  }

  const filterAlarms = (filters = {}) => {
    let result = [...alarms.value]

    if (filters.status) {
      result = result.filter((alarm) => alarm.status === filters.status)
    }

    if (filters.startDate && filters.endDate) {
      const start = new Date(filters.startDate).getTime()
      const end = new Date(filters.endDate).getTime()
      result = result.filter((alarm) => {
        const time = new Date(alarm.timestamp).getTime()
        return time >= start && time <= end
      })
    }

    if (filters.sensorId) {
      result = result.filter((alarm) => alarm.sensorId === filters.sensorId)
    }

    return result
  }

  const getStatistics = () => ({
    total: totalCount.value,
    unprocessed: unprocessedCount.value,
    processed: processedCount.value,
    today: todayCount.value
  })

  const startAlarmCheck = (checkFn) => {
    if (alarmCheckInterval) {
      clearInterval(alarmCheckInterval)
    }

    alarmCheckInterval = setInterval(() => {
      const newAlarms = checkFn()
      if (newAlarms?.length) {
        newAlarms.forEach((alarm) => addAlarm(alarm))
      }
    }, 10000)
  }

  const stopAlarmCheck = () => {
    if (alarmCheckInterval) {
      clearInterval(alarmCheckInterval)
      alarmCheckInterval = null
    }
  }

  return {
    alarms,
    loading,
    totalCount,
    unprocessedCount,
    processedCount,
    todayCount,
    loadAlarms,
    processAlarm,
    batchProcessAlarms,
    addAlarm,
    deleteAlarm,
    filterAlarms,
    getStatistics,
    startAlarmCheck,
    stopAlarmCheck
  }
})
