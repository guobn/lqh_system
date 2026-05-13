import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { getBridges } from '@/api/bridge'

/**
 * 桥梁管理 Store
 * 管理桥梁列表和当前选中的桥梁
 */
export const useBridgeStore = defineStore('bridge', () => {
  // State
  const bridgeList = ref([])
  const currentBridgeId = ref('')
  const loading = ref(false)

  // Getters
  const currentBridge = computed(() => {
    return bridgeList.value.find(b => b.bridgeId === currentBridgeId.value) || null
  })

  const enabledBridges = computed(() => {
    return bridgeList.value.filter(b => b.status === 'enabled')
  })

  // Actions
  /**
   * 初始化桥梁列表
   */
  const initBridges = async () => {
    loading.value = true
    try {
      const res = await getBridges()
      if (res.code === 200) {
        bridgeList.value = res.data
        // 默认选中第一个启用的桥梁
        if (!currentBridgeId.value && enabledBridges.value.length > 0) {
          currentBridgeId.value = enabledBridges.value[0].bridgeId
        }
      }
    } catch (error) {
      console.error('获取桥梁列表失败:', error)
    } finally {
      loading.value = false
    }
  }

  /**
   * 设置当前选中的桥梁
   * @param {string} bridgeId - 桥梁ID
   */
  const setCurrentBridge = (bridgeId) => {
    currentBridgeId.value = bridgeId
    // 保存到本地存储
    localStorage.setItem('currentBridgeId', bridgeId)
  }

  /**
   * 添加桥梁
   * @param {Object} bridge - 桥梁信息
   */
  const addBridge = (bridge) => {
    bridgeList.value.push({
      ...bridge,
      bridgeId: `b${Date.now()}`,
      createTime: new Date().toISOString()
    })
  }

  /**
   * 更新桥梁信息
   * @param {string} bridgeId - 桥梁ID
   * @param {Object} data - 更新的数据
   */
  const updateBridge = (bridgeId, data) => {
    const index = bridgeList.value.findIndex(b => b.bridgeId === bridgeId)
    if (index !== -1) {
      bridgeList.value[index] = { ...bridgeList.value[index], ...data }
    }
  }

  /**
   * 删除桥梁
   * @param {string} bridgeId - 桥梁ID
   */
  const deleteBridge = (bridgeId) => {
    const index = bridgeList.value.findIndex(b => b.bridgeId === bridgeId)
    if (index !== -1) {
      bridgeList.value.splice(index, 1)
      // 如果删除的是当前选中的桥梁，重新选择第一个
      if (currentBridgeId.value === bridgeId && enabledBridges.value.length > 0) {
        currentBridgeId.value = enabledBridges.value[0].bridgeId
      }
    }
  }

  /**
   * 从本地存储恢复当前桥梁
   */
  const restoreCurrentBridge = () => {
    const saved = localStorage.getItem('currentBridgeId')
    if (saved) {
      currentBridgeId.value = saved
    }
  }

  return {
    // State
    bridgeList,
    currentBridgeId,
    loading,
    // Getters
    currentBridge,
    enabledBridges,
    // Actions
    initBridges,
    setCurrentBridge,
    addBridge,
    updateBridge,
    deleteBridge,
    restoreCurrentBridge
  }
})
