import request from './request'

export const createMaintenanceTaskFromAlarm = (payload) => {
  return request.post('/maintenance-task/from-alarm', payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const getMaintenanceTasks = (params = {}) => {
  return request.get('/maintenance-task', { params }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

export const getMaintenanceTaskDetail = (taskId) => {
  return request.get(`/maintenance-task/${taskId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const createMaintenanceTask = (payload) => {
  return request.post('/maintenance-task', payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const updateMaintenanceTask = (taskId, payload) => {
  return request.put(`/maintenance-task/${taskId}`, payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const updateMaintenanceTaskStatus = (taskId, payload) => {
  return request.put(`/maintenance-task/${taskId}/status`, payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const deleteMaintenanceTask = (taskId) => {
  return request.delete(`/maintenance-task/${taskId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}
