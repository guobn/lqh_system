<template>
  <div class="layout-container">
    <aside class="sidebar" :class="{ collapsed: appStore.isCollapse }">
      <div class="logo">
        <el-icon :size="24" color="#1890ff"><DataLine /></el-icon>
        <span v-show="!appStore.isCollapse" class="logo-text">桥梁振动数据管理服务器</span>
      </div>
      <el-menu
        :default-active="route.path"
        class="sidebar-menu"
        :collapse="appStore.isCollapse"
        background-color="#001529"
        text-color="#fff"
        active-text-color="#1890ff"
        router
      >
        <el-menu-item index="/dashboard"><el-icon><DataAnalysis /></el-icon><template #title>仪表盘</template></el-menu-item>
        <el-menu-item index="/realtime"><el-icon><Monitor /></el-icon><template #title>实时监测</template></el-menu-item>
        <el-menu-item index="/history"><el-icon><Clock /></el-icon><template #title>历史分析</template></el-menu-item>
        <el-menu-item index="/analysis-reports"><el-icon><Document /></el-icon><template #title>分析报告管理</template></el-menu-item>
        <el-menu-item index="/alarm"><el-icon><Warning /></el-icon><template #title>报警管理</template></el-menu-item>
        <el-menu-item index="/alarm-task-statistics"><el-icon><DataBoard /></el-icon><template #title>联动统计</template></el-menu-item>
        <el-menu-item index="/bridge-overview"><el-icon><OfficeBuilding /></el-icon><template #title>桥梁详情</template></el-menu-item>
        <el-menu-item index="/my-workspace"><el-icon><User /></el-icon><template #title>我的工作台</template></el-menu-item>
        <el-menu-item v-if="canAccessMaintenanceTask" index="/maintenance-task"><el-icon><Tools /></el-icon><template #title>养护任务</template></el-menu-item>
        <el-menu-item v-if="canAccessMaintenanceRecord" index="/maintenance-record"><el-icon><Memo /></el-icon><template #title>维修记录</template></el-menu-item>
        <el-menu-item v-if="canAccessSystemLog" index="/system-log"><el-icon><Document /></el-icon><template #title>系统日志</template></el-menu-item>
        <el-menu-item index="/settings"><el-icon><Setting /></el-icon><template #title>系统设置</template></el-menu-item>
      </el-menu>
    </aside>

    <div class="main-container">
      <header class="header">
        <div class="header-left">
          <el-icon class="collapse-icon" @click="appStore.toggleCollapse">
            <Fold v-if="!appStore.isCollapse" />
            <Expand v-else />
          </el-icon>

          <div class="bridge-selector">
            <span class="bridge-label">当前桥梁:</span>
            <el-select
              v-model="bridgeStore.currentBridgeId"
              placeholder="请选择桥梁"
              style="width: 220px"
              @change="handleBridgeChange"
            >
              <el-option
                v-for="bridge in bridgeStore.bridgeList"
                :key="bridge.bridgeId"
                :label="bridge.bridgeName"
                :value="bridge.bridgeId"
              />
            </el-select>
          </div>
        </div>

        <div class="header-right">
          <el-dropdown @command="handleCommand">
            <div class="user-info">
              <el-avatar :size="32" :icon="UserFilled" />
              <span class="username">{{ userStore.userInfo?.username || '当前用户' }}</span>
              <el-icon><ArrowDown /></el-icon>
            </div>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item command="profile">个人信息</el-dropdown-item>
                <el-dropdown-item divided command="logout">退出登录</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>
      </header>

      <main class="content">
        <router-view v-slot="{ Component }">
          <transition name="fade" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </main>
    </div>
  </div>
</template>

<script setup>
import { computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import {
  ArrowDown,
  Clock,
  DataAnalysis,
  DataBoard,
  DataLine,
  Document,
  Expand,
  Fold,
  Memo,
  Monitor,
  OfficeBuilding,
  Setting,
  Tools,
  User,
  UserFilled,
  Warning
} from '@element-plus/icons-vue'
import { useAppStore } from '@/stores/app'
import { useBridgeStore } from '@/stores/bridge'
import { useUserStore } from '@/stores/user'
import { useRealtimeData } from '@/composables/useRealtimeData'
import { hasAnyRole, maintenanceRecordAllowedRoles, systemLogAllowedRoles, taskAllowedRoles } from '@/utils/roleHelper'

const route = useRoute()
const router = useRouter()
const appStore = useAppStore()
const userStore = useUserStore()
const bridgeStore = useBridgeStore()

const currentRoles = computed(() => {
  const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
  return Array.isArray(roles) ? roles : []
})

const canAccessMaintenanceTask = computed(() => hasAnyRole(currentRoles.value, taskAllowedRoles))
const canAccessMaintenanceRecord = computed(() => hasAnyRole(currentRoles.value, maintenanceRecordAllowedRoles))
const canAccessSystemLog = computed(() => hasAnyRole(currentRoles.value, systemLogAllowedRoles))

useRealtimeData({
  autoConnect: true,
  autoSubscribe: true,
  onDataUpdate: () => {},
  onAlarm: () => {}
})

onMounted(async () => {
  const token = localStorage.getItem('token')
  if (!token) {
    ElMessage.warning('请先登录')
    router.push('/login')
    return
  }

  try {
    await bridgeStore.initBridges()
    if (!bridgeStore.bridgeList.length) {
      ElMessage.warning('当前没有可用桥梁，请先到系统设置中维护桥梁信息')
    }
  } catch (error) {
    if (error.code === 401) {
      ElMessage.error('登录状态已失效，请重新登录')
      router.push('/login')
    } else {
      ElMessage.error('加载桥梁列表失败')
    }
  }
})

const handleBridgeChange = () => {
  bridgeStore.setCurrentBridge(bridgeStore.currentBridgeId)
  ElMessage.success(`已切换到: ${bridgeStore.currentBridge?.bridgeName || '当前桥梁'}`)
}

const handleCommand = (command) => {
  if (command === 'profile') {
    router.push('/my-workspace')
    return
  }

  if (command === 'logout') {
    userStore.logout()
    router.push('/login')
    ElMessage.success('已退出登录')
  }
}
</script>

<style scoped>
.layout-container {
  display: flex;
  height: 100vh;
  width: 100%;
  overflow: hidden;
}

.sidebar {
  width: 220px;
  background-color: #001529;
  display: flex;
  flex-direction: column;
  transition: width 0.3s;
  flex-shrink: 0;
}

.sidebar.collapsed {
  width: 64px;
}

.logo {
  height: 60px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
}

.logo-text {
  color: #fff;
  font-size: 16px;
  font-weight: 700;
  white-space: nowrap;
}

.sidebar-menu {
  border-right: none;
  flex: 1;
  overflow-y: auto;
}

.sidebar-menu:not(.el-menu--collapse) {
  width: 220px;
}

.main-container {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  background-color: #f0f2f5;
}

.header {
  height: 60px;
  background-color: #fff;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 20px;
  flex-shrink: 0;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 16px;
}

.collapse-icon {
  font-size: 20px;
  cursor: pointer;
  color: #666;
}

.collapse-icon:hover {
  color: #1890ff;
}

.bridge-selector {
  display: flex;
  align-items: center;
  gap: 8px;
}

.bridge-label {
  color: #666;
  font-size: 14px;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
  padding: 4px 8px;
  border-radius: 4px;
}

.user-info:hover {
  background-color: #f5f5f5;
}

.username {
  font-size: 14px;
  color: #333;
}

.content {
  flex: 1;
  overflow: auto;
  padding: 20px;
}

.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.3s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
