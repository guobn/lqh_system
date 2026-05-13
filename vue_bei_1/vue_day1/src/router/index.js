import { createRouter, createWebHistory } from 'vue-router'
import { ElMessage } from 'element-plus'
import Layout from '@/views/Layout.vue'
import { useUserStore } from '@/stores/user'
import {
  hasAnyRole,
  maintenanceRecordAllowedRoles,
  systemLogAllowedRoles,
  taskAllowedRoles
} from '@/utils/roleHelper'

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: () => import('@/views/Login.vue'),
    meta: { requiresAuth: false, public: true }
  },
  {
    path: '/register',
    name: 'Register',
    component: () => import('@/views/Register.vue'),
    meta: { requiresAuth: false, public: true }
  },
  {
    path: '/',
    component: Layout,
    redirect: '/dashboard',
    meta: { requiresAuth: true },
    children: [
      {
        path: 'dashboard',
        name: 'Dashboard',
        component: () => import('@/views/Dashboard.vue'),
        meta: { title: '仪表盘', icon: 'DataAnalysis', requiresAuth: true }
      },
      {
        path: 'realtime',
        name: 'RealtimeMonitor',
        component: () => import('@/views/RealtimeMonitor.vue'),
        meta: { title: '实时监测', icon: 'Monitor', requiresAuth: true }
      },
      {
        path: 'history',
        name: 'HistoryAnalysis',
        component: () => import('@/views/HistoryAnalysis.vue'),
        meta: { title: '历史分析', icon: 'Clock', requiresAuth: true }
      },
      {
        path: 'analysis-reports',
        name: 'AnalysisReportCenter',
        component: () => import('@/views/AnalysisReportCenter.vue'),
        meta: { title: '分析报告管理', icon: 'Document', requiresAuth: true }
      },
      {
        path: 'alarm',
        name: 'AlarmManagement',
        component: () => import('@/views/AlarmManagement.vue'),
        meta: { title: '报警管理', icon: 'Warning', requiresAuth: true }
      },
      {
        path: 'alarm-task-statistics',
        name: 'AlarmTaskStatistics',
        component: () => import('@/views/AlarmTaskStatistics.vue'),
        meta: { title: '联动统计', icon: 'DataBoard', requiresAuth: true }
      },
      {
        path: 'bridge-overview',
        name: 'BridgeOverview',
        component: () => import('@/views/BridgeOverview.vue'),
        meta: { title: '桥梁详情', icon: 'OfficeBuilding', requiresAuth: true }
      },
      {
        path: 'my-workspace',
        name: 'MyWorkspace',
        component: () => import('@/views/MyWorkspace.vue'),
        meta: { title: '我的工作台', icon: 'User', requiresAuth: true }
      },
      {
        path: 'maintenance-task',
        name: 'MaintenanceTaskManagement',
        component: () => import('@/views/MaintenanceTaskManagement.vue'),
        meta: { title: '养护任务', icon: 'Tools', requiresAuth: true, allowedRoles: taskAllowedRoles }
      },
      {
        path: 'maintenance-record',
        name: 'MaintenanceRecordManagement',
        component: () => import('@/views/MaintenanceRecordManagement.vue'),
        meta: { title: '维修记录', icon: 'Memo', requiresAuth: true, allowedRoles: maintenanceRecordAllowedRoles }
      },
      {
        path: 'system-log',
        name: 'SystemLogManagement',
        component: () => import('@/views/SystemLogManagement.vue'),
        meta: { title: '系统日志', icon: 'Document', requiresAuth: true, allowedRoles: systemLogAllowedRoles }
      },
      {
        path: 'settings',
        name: 'Settings',
        component: () => import('@/views/Settings.vue'),
        meta: { title: '系统设置', icon: 'Setting', requiresAuth: true }
      }
    ]
  },
  {
    path: '/:pathMatch(.*)*',
    redirect: '/login'
  }
]

const router = createRouter({
  history: createWebHistory(process.env.BASE_URL),
  routes
})

router.beforeEach(async (to, from, next) => {
  const userStore = useUserStore()

  if (!userStore.isAuthenticated) {
    await userStore.initUser()
  }

  const isAuthenticated = userStore.isAuthenticated

  if (to.meta.requiresAuth && !isAuthenticated) {
    next('/login')
    return
  }

  if ((to.path === '/login' || to.path === '/register') && isAuthenticated) {
    next('/dashboard')
    return
  }

  if (to.meta.allowedRoles) {
    const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
    if (!hasAnyRole(Array.isArray(roles) ? roles : [], to.meta.allowedRoles)) {
      ElMessage.error('当前账号没有该页面访问权限')
      next('/dashboard')
      return
    }
  }

  next()
})

export default router
