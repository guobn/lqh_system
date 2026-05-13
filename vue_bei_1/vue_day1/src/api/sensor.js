/**
 * 传感器管理 API 模块
 * 对接后端真实API
 */
import request from './request'

/**
 * 获取传感器列表
 * @param {string} bridgeId - 桥梁ID
 * @returns {Promise<{code: number, message: string, data: Array}>}
 */
export const getSensors = (bridgeId) => {
  const params = bridgeId ? { bridgeId: parseInt(bridgeId) } : {}
  return request.get('/sensor', { params }).then(res => {
    console.log('API 原始响应:', res)
    return {
      code: res.code,
      message: res.message,
      data: (res.data || []).map(sensor => {
        // 处理后端返回的数据格式（可能是大写或小写）
        const sensorTypeObj = sensor.SensorType || sensor.sensorType
        const typeName = sensorTypeObj?.TypeName || sensorTypeObj?.typeName || 'Unknown'
        console.log('传感器类型:', sensor.SensorCode || sensor.sensorCode, typeName)
        return {
          sensorId: sensor.SensorId?.toString() || sensor.sensorId?.toString(),
          sensorName: `${typeName}-${sensor.SensorCode || sensor.sensorCode}`,
          sensorCode: sensor.SensorCode || sensor.sensorCode,
          bridgeId: sensor.BridgeId?.toString() || sensor.bridgeId?.toString(),
          sensorType: typeName,
          location: sensor.Location || sensor.location,
          status: mapStatus(sensor.Status || sensor.status),
          threshold: sensor.MaxRange || sensor.maxRange,
          unit: sensorTypeObj?.Unit || sensorTypeObj?.unit || '',
          lastHeartbeat: new Date().toISOString(),
          apiKey: '',
          createTime: sensor.InstallationDate || sensor.installationDate
        }
      })
    }
  })
}

/**
 * 获取传感器详情
 * @param {string} sensorId - 传感器ID
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const getSensorDetail = (sensorId) => {
  return request.get(`/sensor/${sensorId}`).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data ? {
      sensorId: res.data.SensorId?.toString() || res.data.sensorId?.toString(),
      sensorName: `${res.data.SensorType?.TypeName || res.data.SensorType?.typeName || '传感器'}-${res.data.SensorCode || res.data.sensorCode}`,
      sensorCode: res.data.SensorCode || res.data.sensorCode,
      bridgeId: res.data.BridgeId?.toString() || res.data.bridgeId?.toString(),
      sensorType: res.data.SensorType?.TypeName || res.data.SensorType?.typeName || 'Unknown',
      location: res.data.Location || res.data.location,
      status: mapStatus(res.data.Status || res.data.status),
      threshold: res.data.MaxRange || res.data.maxRange,
      unit: res.data.SensorType?.Unit || res.data.SensorType?.unit || '',
      lastHeartbeat: new Date().toISOString(),
      apiKey: '',
      createTime: res.data.InstallationDate || res.data.installationDate
    } : null
  }))
}

/**
 * 创建传感器
 * @param {Object} data - 传感器数据
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const createSensor = (data) => {
  const payload = {
    sensorCode: data.sensorCode,
    bridgeId: parseInt(data.bridgeId),
    sensorTypeId: 1, // 需要根据实际类型映射
    location: data.location,
    minRange: 0,
    maxRange: data.threshold || 100,
    sampleRate: 1,
    remarks: ''
  }
  return request.post('/sensor', payload).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data ? {
      sensorId: res.data.SensorId?.toString() || res.data.sensorId?.toString(),
      ...data,
      status: 'ONLINE',
      lastHeartbeat: new Date().toISOString()
    } : null
  }))
}

/**
 * 更新传感器
 * @param {string} sensorId - 传感器ID
 * @param {Object} data - 更新数据
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const updateSensor = (sensorId, data) => {
  const payload = {
    sensorId: parseInt(sensorId),
    sensorCode: data.sensorCode,
    location: data.location,
    maxRange: data.threshold,
    status: data.status
  }
  return request.put(`/sensor/${sensorId}`, payload).then(res => ({
    code: res.code,
    message: res.message,
    data: res.code === 200 ? data : null
  }))
}

/**
 * 删除传感器
 * @param {string} sensorId - 传感器ID
 * @returns {Promise<{code: number, message: string, data: null}>}
 */
export const deleteSensor = (sensorId) => {
  return request.delete(`/sensor/${sensorId}`).then(res => ({
    code: res.code,
    message: res.message,
    data: null
  }))
}

/**
 * 重置传感器API密钥
 * @param {string} sensorId - 传感器ID
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const resetSensorApiKey = (sensorId) => {
  // 后端暂无此接口，返回模拟数据
  return Promise.resolve({
    code: 200,
    message: '重置成功',
    data: {
      apiKey: `key_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`
    }
  })
}

/**
 * 获取传感器树形结构
 * @param {string} bridgeId - 桥梁ID
 * @returns {Promise<{code: number, message: string, data: Array}>}
 */
export const getSensorTree = (bridgeId) => {
  const params = bridgeId ? { bridgeId: parseInt(bridgeId) } : {}
  return request.get('/sensor/tree', { params }).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

/**
 * 获取传感器统计
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const getSensorStatistics = () => {
  return request.get('/sensor/statistics').then(res => ({
    code: res.code,
    message: res.message,
    data: res.data ? {
      total: res.data.total,
      online: res.data.online,
      offline: res.data.offline,
      fault: res.data.fault
    } : null
  }))
}

/**
 * 状态映射：将后端状态映射为前端状态
 */
function mapStatus(status) {
  const statusMap = {
    'Active': 'ONLINE',
    'Inactive': 'OFFLINE',
    'Fault': 'FAULT'
  }
  return statusMap[status] || status
}
