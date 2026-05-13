import { defineStore } from 'pinia'
import { ref } from 'vue'
import { login as loginApi, logout as logoutApi, getCurrentUser } from '@/api/auth'

export const useUserStore = defineStore('user', () => {
  const userInfo = ref(null)
  const isAuthenticated = ref(false)
  const token = ref(null)
  const tokenExpiresAt = ref(null)

  /**
   * 登录
   * @param {string} username - 用户名
   * @param {string} password - 密码
   * @param {boolean} rememberMe - 是否记住登录（7天免登录）
   * @returns {Promise<boolean>}
   */
  const login = async (username, password, rememberMe = false) => {
    try {
      const res = await loginApi(username, password, rememberMe)

      if (res.code !== 200) {
        throw new Error(res.message || '登录失败')
      }

      // 保存用户信息
      userInfo.value = res.data.userInfo
      token.value = res.data.token
      tokenExpiresAt.value = res.data.expiresAt
      isAuthenticated.value = true

      // 保存到 localStorage
      localStorage.setItem('token', res.data.token)
      localStorage.setItem('tokenExpiresAt', res.data.expiresAt)
      localStorage.setItem('userInfo', JSON.stringify(res.data.userInfo))
      localStorage.setItem('isAuthenticated', 'true')

      // 如果选择了记住登录，保存用户名
      if (rememberMe) {
        localStorage.setItem('rememberedUsername', username)
      }

      return true
    } catch (error) {
      console.error('登录失败:', error)
      throw error
    }
  }

  /**
   * 登出
   */
  const logout = async () => {
    try {
      // 调用后端登出接口（可选）
      await logoutApi()
    } catch (error) {
      console.error('登出失败:', error)
    } finally {
      // 清除本地数据
      userInfo.value = null
      token.value = null
      tokenExpiresAt.value = null
      isAuthenticated.value = false

      localStorage.removeItem('token')
      localStorage.removeItem('tokenExpiresAt')
      localStorage.removeItem('userInfo')
      localStorage.removeItem('isAuthenticated')
    }
  }

  /**
   * 初始化用户状态（从localStorage恢复）
   */
  const initUser = async () => {
    const storedToken = localStorage.getItem('token')
    const storedExpiresAt = localStorage.getItem('tokenExpiresAt')
    const storedUserInfo = localStorage.getItem('userInfo')
    const storedAuth = localStorage.getItem('isAuthenticated')

    if (!storedToken || !storedAuth) {
      return false
    }

    // 检查Token是否过期
    if (storedExpiresAt) {
      const expiresAt = new Date(storedExpiresAt)
      if (expiresAt < new Date()) {
        // Token已过期，清除数据
        await logout()
        return false
      }
    }

    // 恢复用户状态
    token.value = storedToken
    tokenExpiresAt.value = storedExpiresAt
    isAuthenticated.value = true

    if (storedUserInfo) {
      try {
        userInfo.value = JSON.parse(storedUserInfo)
      } catch (e) {
        console.error('解析用户信息失败:', e)
      }
    }

    // 尝试获取最新用户信息
    try {
      const res = await getCurrentUser()
      if (res.code === 200 && res.data) {
        userInfo.value = res.data
        localStorage.setItem('userInfo', JSON.stringify(res.data))
      }
    } catch (error) {
      console.error('获取用户信息失败:', error)
    }

    return true
  }

  /**
   * 获取Token
   */
  const getToken = () => {
    return token.value || localStorage.getItem('token')
  }

  /**
   * 检查Token是否即将过期（剩余时间小于30分钟）
   */
  const isTokenExpiringSoon = () => {
    if (!tokenExpiresAt.value) return false
    const expiresAt = new Date(tokenExpiresAt.value)
    const now = new Date()
    const diffMinutes = (expiresAt - now) / (1000 * 60)
    return diffMinutes < 30
  }

  return {
    userInfo,
    isAuthenticated,
    token,
    tokenExpiresAt,
    login,
    logout,
    initUser,
    getToken,
    isTokenExpiringSoon
  }
})
