import request from './request'

export const getMaintenanceRecords = (params = {}) => {
  return request.get('/maintenance-record', { params }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

export const getMaintenanceRecordDetail = (recordId) => {
  return request.get(`/maintenance-record/${recordId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const createMaintenanceRecord = (payload) => {
  return request.post('/maintenance-record', payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const updateMaintenanceRecord = (recordId, payload) => {
  return request.put(`/maintenance-record/${recordId}`, payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const deleteMaintenanceRecord = (recordId) => {
  return request.delete(`/maintenance-record/${recordId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}
