import request from './request'

export const getSystemLogs = (params = {}) => {
  return request.get('/system-log', { params }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

export const getSystemLogDetail = (logId) => {
  return request.get(`/system-log/${logId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}
