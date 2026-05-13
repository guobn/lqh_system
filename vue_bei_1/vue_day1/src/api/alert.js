import request from './request'

export const getAlerts = (params = {}) => {
  const queryParams = {}
  if (params.bridgeId) queryParams.bridgeId = parseInt(params.bridgeId)
  if (params.sensorId) queryParams.sensorId = parseInt(params.sensorId)
  if (params.status) queryParams.isAcknowledged = params.status === 'processed'

  return request.get('/alarm', { params: queryParams }).then((res) => ({
    code: res.code,
    message: res.message,
    data: (res.data || []).map(normalizeAlarm)
  }))
}

export const getAlertDetail = (alertId) => {
  return request.get(`/alarm/${alertId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data ? normalizeAlarm(res.data) : null
  }))
}

export const updateAlertStatus = (alertId, status, acknowledgedBy) => {
  if (status === 'processed') {
    return request.put(`/alarm/${alertId}/acknowledge`, {
      acknowledgedBy
    }).then((res) => ({
      code: res.code,
      message: res.message,
      data: res.data
    }))
  }

  return Promise.resolve({
    code: 200,
    message: 'success',
    data: null
  })
}

export const batchUpdateAlertStatus = (alertIds, status, acknowledgedBy) => {
  if (status === 'processed') {
    return request.put('/alarm/batch/acknowledge', {
      alarmIds: alertIds.map((id) => parseInt(id)),
      acknowledgedBy
    }).then((res) => ({
      code: res.code,
      message: res.message,
      data: null
    }))
  }

  return Promise.resolve({
    code: 200,
    message: 'success',
    data: null
  })
}

export const deleteAlert = (alertId) => {
  return request.delete(`/alarm/${alertId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: null
  }))
}

export const getAlertStatistics = () => {
  return request.get('/alarm/statistics').then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
      ? {
          total: res.data.total,
          unprocessed: res.data.unacknowledged,
          processed: res.data.acknowledged,
          warning: res.data.yellowLevel,
          critical: res.data.redLevel
        }
      : null
  }))
}

function normalizeAlarm(alarm) {
  const sensor = alarm.Sensor || alarm.sensor
  const bridge = alarm.Bridge || alarm.bridge
  const sensorType = sensor?.SensorType || sensor?.sensorType

  return {
    alertId: alarm.AlarmId?.toString() || alarm.alarmId?.toString(),
    sensorId: alarm.SensorId?.toString() || alarm.sensorId?.toString(),
    sensorName:
      sensor?.SensorCode ||
      sensor?.sensorCode ||
      '未知传感器',
    bridgeId: alarm.BridgeId?.toString() || alarm.bridgeId?.toString(),
    bridgeName:
      bridge?.BridgeName ||
      bridge?.bridgeName ||
      '未知桥梁',
    value: alarm.Value ?? alarm.value,
    threshold: alarm.Threshold ?? alarm.threshold,
    severity: mapSeverity(alarm.AlarmLevel || alarm.alarmLevel),
    status: alarm.IsAcknowledged || alarm.isAcknowledged ? 'processed' : 'unprocessed',
    timestamp: alarm.AlarmTime || alarm.alarmTime,
    processTime: alarm.AcknowledgedTime || alarm.acknowledgedTime,
    message: alarm.Message || alarm.message,
    alarmType: alarm.AlarmType || alarm.alarmType || '',
    sensorType: sensorType?.TypeName || sensorType?.typeName || '',
    unit: sensorType?.Unit || sensorType?.unit || ''
  }
}

function mapSeverity(level) {
  const severityMap = {
    红色: 'Critical',
    橙色: 'Warning',
    黄色: 'Warning',
    Critical: 'Critical',
    Warning: 'Warning'
  }

  return severityMap[level] || 'Warning'
}
