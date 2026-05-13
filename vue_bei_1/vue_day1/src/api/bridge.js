/**
 * 桥梁管理 API 模块
 * 对接后端真实API
 */
import request from './request'

/**
 * 获取桥梁列表
 * @returns {Promise<{code: number, message: string, data: Array}>}
 */
export const getBridges = () => {
  return request.get('/bridge').then(res => {
    console.log('Bridge API response:', res)
    return {
      code: res.code,
      message: res.message,
      data: (res.data || []).map(bridge => ({
        bridgeId: bridge.BridgeId?.toString() || bridge.bridgeId?.toString(),
        bridgeName: bridge.BridgeName || bridge.bridgeName,
        bridgeCode: `BRIDGE-${bridge.BridgeId || bridge.bridgeId}`,
        location: bridge.Location || bridge.location,
        structureType: bridge.BridgeType || bridge.bridgeType,
        length: bridge.Length || bridge.length,
        width: bridge.Width || bridge.width,
        sensorCount: bridge.SensorCount || bridge.sensorCount || 0,
        status: 'enabled',
        createTime: bridge.CreatedAt || bridge.createdAt,
        description: bridge.Description || bridge.description
      }))
    }
  })
}

/**
 * 获取桥梁详情
 * @param {string} bridgeId - 桥梁ID
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const getBridgeDetail = (bridgeId) => {
  return request.get(`/bridge/${bridgeId}`).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data ? {
      bridgeId: res.data.BridgeId?.toString() || res.data.bridgeId?.toString(),
      bridgeName: res.data.BridgeName || res.data.bridgeName,
      bridgeCode: `BRIDGE-${res.data.BridgeId || res.data.bridgeId}`,
      location: res.data.Location || res.data.location,
      structureType: res.data.BridgeType || res.data.bridgeType,
      length: res.data.Length || res.data.length,
      width: res.data.Width || res.data.width,
      sensorCount: res.data.SensorCount || res.data.sensorCount || 0,
      status: 'enabled',
      createTime: res.data.CreatedAt || res.data.createdAt,
      description: res.data.Description || res.data.description
    } : null
  }))
}

/**
 * 获取桥梁统计数据
 * @param {string} bridgeId - 桥梁ID
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const getBridgeStatistics = (bridgeId) => {
  return request.get(`/bridge/${bridgeId}/statistics`).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data ? {
      bridgeId: res.data.bridgeId?.toString(),
      totalSensors: res.data.totalSensors,
      onlineSensors: res.data.onlineSensors,
      offlineSensors: res.data.offlineSensors,
      faultSensors: res.data.faultSensors,
      todayAlarms: res.data.todayAlarms,
      unacknowledgedAlarms: res.data.unacknowledgedAlarms,
      healthIndex: res.data.healthIndex
    } : null
  }))
}

export const getBridgeOverview = (bridgeId) => {
  return request.get(`/bridge/${bridgeId}/overview`).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data || null
  }))
}

/**
 * 创建桥梁
 * @param {Object} data - 桥梁数据
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const createBridge = (data) => {
  const payload = {
    bridgeName: data.bridgeName,
    location: data.location,
    bridgeType: data.structureType,
    length: data.length,
    width: data.width,
    description: data.description,
    constructionYear: new Date().getFullYear()
  }
  return request.post('/bridge', payload).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data ? {
      bridgeId: res.data.BridgeId?.toString() || res.data.bridgeId?.toString(),
      ...data
    } : null
  }))
}

/**
 * 更新桥梁
 * @param {string} bridgeId - 桥梁ID
 * @param {Object} data - 更新数据
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const updateBridge = (bridgeId, data) => {
  const payload = {
    bridgeId: parseInt(bridgeId),
    bridgeName: data.bridgeName,
    location: data.location,
    bridgeType: data.structureType,
    length: data.length,
    width: data.width,
    description: data.description
  }
  return request.put(`/bridge/${bridgeId}`, payload).then(res => ({
    code: res.code,
    message: res.message,
    data: res.code === 200 ? data : null
  }))
}

/**
 * 删除桥梁
 * @param {string} bridgeId - 桥梁ID
 * @returns {Promise<{code: number, message: string, data: null}>}
 */
export const deleteBridge = (bridgeId) => {
  return request.delete(`/bridge/${bridgeId}`).then(res => ({
    code: res.code,
    message: res.message,
    data: null
  }))
}
