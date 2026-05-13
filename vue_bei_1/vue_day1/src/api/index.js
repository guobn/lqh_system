/**
 * API 统一导出模块
 * 集中导出所有 API 接口
 */

// 桥梁管理 API
export {
  getBridges,
  getBridgeDetail,
  getBridgeStatistics,
  createBridge,
  updateBridge,
  deleteBridge
} from './bridge'

// 传感器管理 API
export {
  getSensors,
  getSensorDetail,
  createSensor,
  updateSensor,
  deleteSensor,
  resetSensorApiKey
} from './sensor'

// 报警管理 API
export {
  getAlerts,
  getAlertDetail,
  updateAlertStatus,
  batchUpdateAlertStatus,
  deleteAlert,
  getAlertStatistics
} from './alert'

// 振动数据 API
export {
  getRealtimeData,
  getHistoryData,
  getSpectrumData,
  getStatistics
} from './vibration'
