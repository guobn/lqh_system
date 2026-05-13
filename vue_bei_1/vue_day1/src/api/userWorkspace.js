import request from './request'

export const getMyProfile = () => {
  return request.get('/user/me').then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}

export const getMyTasks = (params = {}) => {
  return request.get('/user/me/tasks', { params }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

export const getMyRecords = (params = {}) => {
  return request.get('/user/me/records', { params }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

export const changeMyPassword = (payload) => {
  return request.post('/user/me/change-password', payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data
  }))
}
