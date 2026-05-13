/**
 * 认证 API 模块
 * 对接后端真实登录API
 */
import request from './request'

/**
 * 用户注册
 * @param {Object} data - 注册数据
 * @param {string} data.username - 用户名
 * @param {string} data.password - 密码
 * @param {string} data.confirmPassword - 确认密码
 * @param {string} data.fullName - 真实姓名
 * @param {string} data.email - 邮箱
 * @param {string} data.phone - 电话
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const register = (data) => {
  return request.post('/login/register', data)
}

/**
 * 用户登录
 * @param {string} username - 用户名
 * @param {string} password - 密码
 * @param {boolean} rememberMe - 是否记住登录（7天免登录）
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const login = (username, password, rememberMe = false) => {
  return request.post('/login', {
    username,
    password,
    rememberMe
  })
}

/**
 * 用户登出
 * @returns {Promise<{code: number, message: string, data: null}>}
 */
export const logout = () => {
  return request.post('/login/logout')
}

/**
 * 获取当前登录用户信息
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const getCurrentUser = () => {
  return request.get('/login/me')
}

/**
 * 刷新Token
 * @returns {Promise<{code: number, message: string, data: Object}>}
 */
export const refreshToken = () => {
  return request.post('/login/refresh')
}
