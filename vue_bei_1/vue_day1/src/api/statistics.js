import request from './request'

export const getAlarmTaskStatistics = (params = {}) => {
  return request.get('/statistics/alarm-task', { params }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}
