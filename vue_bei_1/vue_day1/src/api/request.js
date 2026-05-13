import axios from 'axios'

const request = axios.create({
  baseURL: '/api',
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json'
  }
})

request.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => Promise.reject(error)
)

request.interceptors.response.use(
  (response) => {
    if (response.config?.responseType === 'blob') {
      return response.data
    }

    const res = response.data

    if (res?.success !== undefined) {
      return {
        code: res.success ? 200 : 400,
        message: res.message || '',
        data: res.data !== undefined
          ? res.data
          : {
              token: res.token,
              expiresAt: res.expiresAt,
              userInfo: res.userInfo
            }
      }
    }

    return res
  },
  (error) => {
    if (error.response) {
      const { status, data } = error.response

      if (status === 401) {
        localStorage.removeItem('token')
        localStorage.removeItem('isAuthenticated')
        localStorage.removeItem('userInfo')
        window.location.href = '/login'
        return Promise.reject({
          code: 401,
          message: '登录已过期，请重新登录。',
          data: null
        })
      }

      return Promise.reject({
        code: status,
        message: data?.message || '请求失败',
        data: null
      })
    }

    return Promise.reject({
      code: 500,
      message: error.message || '网络错误',
      data: null
    })
  }
)

export default request
