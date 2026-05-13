/**
 * 振动数据 API 模块
 * 对接后端真实API
 */
import request from './request'

/**
 * 获取实时振动数据
 * @param {string} sensorId - 传感器ID
 * @param {number} limit - 数据条数限制
 * @returns {Promise<{code: number, message: string, data: Array}>}
 */
export const getRealtimeData = (sensorId, limit = 60) => {
  return request.get(`/sensordata/latest/${sensorId}/count/${limit}`).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data.map(item => ({
      timestamp: item.recordTime,
      value: item.valueFloat1 || 0,
      sensorId: sensorId
    }))
  }))
}

/**
 * 获取历史振动数据
 * @param {string} sensorId - 传感器ID
 * @param {string} startTime - 开始时间
 * @param {string} endTime - 结束时间
 * @param {number} interval - 数据间隔（分钟）
 * @returns {Promise<{code: number, message: string, data: Array}>}
 */
export const getHistoryData = (sensorId, startTime, endTime, interval = 10) => {
  return request.get(`/sensordata/history/${sensorId}`, {
    params: {
      startTime: new Date(startTime).toISOString(),
      endTime: new Date(endTime).toISOString()
    }
  }).then(res => ({
    code: res.code,
    message: res.message,
    data: res.data.map(item => ({
      timestamp: item.recordTime,
      value: item.valueFloat1 || 0,
      sensorId: sensorId,
      isAlarm: (item.valueFloat1 || 0) > 1.5 // 根据阈值判断
    }))
  }))
}

/**
 * 获取频谱分析数据
 * @param {string} sensorId - 传感器ID
 * @returns {Promise<{code: number, message: string, data: Array}>}
 */
export const getSpectrumData = (sensorId) => {
  // 后端暂无频谱分析接口，返回模拟数据
  return new Promise((resolve) => {
    setTimeout(() => {
      const data = []
      // 生成0-50Hz的频谱数据
      for (let freq = 0; freq <= 50; freq += 0.5) {
        let amplitude = Math.random() * 0.1
        // 在特定频率添加峰值
        if (Math.abs(freq - 2.5) < 1) amplitude += 0.8
        if (Math.abs(freq - 5.0) < 1) amplitude += 0.6
        if (Math.abs(freq - 10.0) < 1) amplitude += 0.4
        if (Math.abs(freq - 15.0) < 1) amplitude += 0.3

        data.push({
          frequency: freq,
          amplitude: Math.round(amplitude * 1000) / 1000
        })
      }
      resolve({
        code: 200,
        message: 'success',
        data
      })
    }, 500)
  })
}

/**
 * 获取统计数据
 * @param {string} sensorId - 传感器ID
 * @param {string} startTime - 开始时间
 * @param {string} endTime - 结束时间
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const getStatistics = (sensorId, startTime, endTime) => {
  return request.get(`/sensordata/history/${sensorId}`, {
    params: {
      startTime: new Date(startTime).toISOString(),
      endTime: new Date(endTime).toISOString()
    }
  }).then(res => {
    const values = res.data.map(item => item.valueFloat1 || 0)
    if (values.length === 0) {
      return {
        code: 200,
        message: 'success',
        data: {
          sensorId,
          startTime,
          endTime,
          max: 0,
          min: 0,
          avg: 0,
          rms: 0,
          peakCount: 0
        }
      }
    }

    const max = Math.max(...values)
    const min = Math.min(...values)
    const avg = values.reduce((a, b) => a + b, 0) / values.length
    const rms = Math.sqrt(values.reduce((a, b) => a + b * b, 0) / values.length)

    return {
      code: res.code,
      message: res.message,
      data: {
        sensorId,
        startTime,
        endTime,
        max: Math.round(max * 1000) / 1000,
        min: Math.round(min * 1000) / 1000,
        avg: Math.round(avg * 1000) / 1000,
        rms: Math.round(rms * 1000) / 1000,
        peakCount: values.filter(v => v > 1.5).length
      }
    }
  })
}
