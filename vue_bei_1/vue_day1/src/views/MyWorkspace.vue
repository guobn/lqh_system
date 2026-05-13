<template>
  <div class="my-workspace-page">
    <el-card shadow="hover" class="profile-card">
      <template #header>
        <div class="card-header">
          <h3>我的工作台</h3>
          <div class="header-actions">
            <el-select
              v-model="filterForm.bridgeId"
              clearable
              placeholder="全部桥梁"
              style="width: 220px"
              @change="reloadAll"
            >
              <el-option label="全部桥梁" value="" />
              <el-option
                v-for="bridge in bridgeStore.bridgeList"
                :key="bridge.bridgeId"
                :label="bridge.bridgeName"
                :value="bridge.bridgeId"
              />
            </el-select>
            <el-button :icon="Refresh" @click="reloadAll">刷新</el-button>
            <el-button type="primary" :icon="Lock" @click="passwordDialogVisible = true">修改密码</el-button>
          </div>
        </div>
      </template>

      <el-skeleton :loading="profileLoading" animated>
        <template #template>
          <el-skeleton :rows="3" />
        </template>
        <el-descriptions v-if="profile" :column="2" border>
          <el-descriptions-item label="用户名">{{ profile.username }}</el-descriptions-item>
          <el-descriptions-item label="姓名">{{ profile.fullName || '-' }}</el-descriptions-item>
          <el-descriptions-item label="角色" :span="2">{{ formatRoles(profile.roles) }}</el-descriptions-item>
          <el-descriptions-item label="邮箱">{{ profile.email || '-' }}</el-descriptions-item>
          <el-descriptions-item label="手机号">{{ profile.phone || '-' }}</el-descriptions-item>
          <el-descriptions-item label="最近登录时间" :span="2">{{ formatTime(profile.lastLoginAt) }}</el-descriptions-item>
        </el-descriptions>
      </el-skeleton>
    </el-card>

    <el-row :gutter="20" class="summary-row">
      <el-col :xs="24" :lg="12">
        <el-card shadow="hover" class="section-card">
          <template #header>
            <div class="card-header">
              <h3>我的待办任务</h3>
              <div class="header-actions">
                <el-tag type="warning">{{ todoTasks.length }} 条</el-tag>
                <el-button v-if="canAccessTaskModule" link type="primary" @click="goToTaskPage('todo')">
                  去任务页处理
                </el-button>
              </div>
            </div>
          </template>

          <el-table :data="todoTasks" v-loading="todoLoading" stripe empty-text="暂无待办任务">
            <el-table-column prop="title" label="任务标题" min-width="180" show-overflow-tooltip />
            <el-table-column prop="bridgeName" label="桥梁" width="130" />
            <el-table-column prop="priority" label="优先级" width="90">
              <template #default="{ row }">
                <el-tag :type="priorityTagType(row.priority)" size="small">{{ row.priority }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="status" label="状态" width="100">
              <template #default="{ row }">
                <el-tag :type="statusTagType(row.status)" size="small">{{ row.status }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="maintenanceRecordCount" label="维修记录" width="90" align="center" />
            <el-table-column prop="dueDate" label="截止时间" width="170">
              <template #default="{ row }">{{ formatTime(row.dueDate) }}</template>
            </el-table-column>
            <el-table-column label="操作" width="200" fixed="right">
              <template #default="{ row }">
                <el-button link type="primary" size="small" @click="viewTaskDetail(row)">详情</el-button>
                <el-button v-if="canAccessTaskModule" link type="primary" size="small" @click="goToTaskDetail(row)">
                  去处理
                </el-button>
                <el-button v-if="canAccessRecordModule" link type="success" size="small" @click="goToRecordPage(row, true)">
                  登记维修
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-col>

      <el-col :xs="24" :lg="12">
        <el-card shadow="hover" class="section-card">
          <template #header>
            <div class="card-header">
              <h3>我的已完成任务</h3>
              <div class="header-actions">
                <el-tag type="success">{{ completedTasks.length }} 条</el-tag>
                <el-button v-if="canAccessTaskModule" link type="primary" @click="goToTaskPage('completed')">
                  查看全部
                </el-button>
              </div>
            </div>
          </template>

          <el-table :data="completedTasks" v-loading="completedLoading" stripe empty-text="暂无已完成任务">
            <el-table-column prop="title" label="任务标题" min-width="180" show-overflow-tooltip />
            <el-table-column prop="bridgeName" label="桥梁" width="130" />
            <el-table-column prop="priority" label="优先级" width="90">
              <template #default="{ row }">
                <el-tag :type="priorityTagType(row.priority)" size="small">{{ row.priority }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="completedAt" label="完成时间" width="170">
              <template #default="{ row }">{{ formatTime(row.completedAt) }}</template>
            </el-table-column>
            <el-table-column prop="maintenanceRecordCount" label="维修记录" width="90" align="center" />
            <el-table-column label="操作" width="90" fixed="right">
              <template #default="{ row }">
                <el-button link type="primary" size="small" @click="viewTaskDetail(row)">详情</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-col>
    </el-row>

    <el-card shadow="hover" class="section-card">
      <template #header>
        <div class="card-header">
          <h3>我的维修记录</h3>
          <div class="header-actions">
            <el-tag>{{ myRecords.length }} 条</el-tag>
            <el-button v-if="canAccessRecordModule" link type="primary" @click="goToRecordPage()">
              查看记录页
            </el-button>
          </div>
        </div>
      </template>

      <el-table :data="myRecords" v-loading="recordLoading" stripe empty-text="暂无维修记录">
        <el-table-column prop="recordId" label="记录编号" width="100" />
        <el-table-column prop="bridgeName" label="桥梁" width="140" />
        <el-table-column prop="taskTitle" label="关联任务" min-width="180" show-overflow-tooltip />
        <el-table-column prop="maintenanceType" label="维修类型" width="120" />
        <el-table-column prop="maintenanceDate" label="维修日期" width="170">
          <template #default="{ row }">{{ formatTime(row.maintenanceDate) }}</template>
        </el-table-column>
        <el-table-column prop="cost" label="费用(元)" width="100">
          <template #default="{ row }">{{ formatCost(row.cost) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="140" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" size="small" @click="viewRecordDetail(row)">详情</el-button>
            <el-button
              v-if="canAccessRecordModule"
              link
              type="primary"
              size="small"
              @click="goToRecordPage({ taskId: row.taskId, bridgeId: row.bridgeId })"
            >
              查看记录
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="taskDetailVisible" title="任务详情" width="640px">
      <el-descriptions v-if="currentTaskDetail" :column="2" border>
        <el-descriptions-item label="任务编号">{{ currentTaskDetail.taskId }}</el-descriptions-item>
        <el-descriptions-item label="桥梁">{{ currentTaskDetail.bridgeName }}</el-descriptions-item>
        <el-descriptions-item label="任务标题" :span="2">{{ currentTaskDetail.title }}</el-descriptions-item>
        <el-descriptions-item label="优先级">{{ currentTaskDetail.priority }}</el-descriptions-item>
        <el-descriptions-item label="状态">{{ currentTaskDetail.status }}</el-descriptions-item>
        <el-descriptions-item label="截止时间">{{ formatTime(currentTaskDetail.dueDate) }}</el-descriptions-item>
        <el-descriptions-item label="完成时间">{{ formatTime(currentTaskDetail.completedAt) }}</el-descriptions-item>
        <el-descriptions-item label="维修记录数">{{ currentTaskDetail.maintenanceRecordCount }}</el-descriptions-item>
        <el-descriptions-item label="创建时间">{{ formatTime(currentTaskDetail.createdAt) }}</el-descriptions-item>
        <el-descriptions-item label="任务说明" :span="2">{{ currentTaskDetail.description || '-' }}</el-descriptions-item>
        <el-descriptions-item label="完成说明" :span="2">{{ currentTaskDetail.completionNotes || '-' }}</el-descriptions-item>
      </el-descriptions>
    </el-dialog>

    <el-dialog v-model="recordDetailVisible" title="维修记录详情" width="640px">
      <el-descriptions v-if="currentRecordDetail" :column="2" border>
        <el-descriptions-item label="记录编号">{{ currentRecordDetail.recordId }}</el-descriptions-item>
        <el-descriptions-item label="桥梁">{{ currentRecordDetail.bridgeName }}</el-descriptions-item>
        <el-descriptions-item label="关联任务" :span="2">{{ currentRecordDetail.taskTitle }}</el-descriptions-item>
        <el-descriptions-item label="维修类型">{{ currentRecordDetail.maintenanceType }}</el-descriptions-item>
        <el-descriptions-item label="维修日期">{{ formatTime(currentRecordDetail.maintenanceDate) }}</el-descriptions-item>
        <el-descriptions-item label="执行人">{{ currentRecordDetail.performedBy || '-' }}</el-descriptions-item>
        <el-descriptions-item label="费用">{{ formatCost(currentRecordDetail.cost) }}</el-descriptions-item>
        <el-descriptions-item label="创建时间">{{ formatTime(currentRecordDetail.createdAt) }}</el-descriptions-item>
        <el-descriptions-item label="附件说明" :span="2">{{ currentRecordDetail.attachments || '-' }}</el-descriptions-item>
        <el-descriptions-item label="维修描述" :span="2">{{ currentRecordDetail.description || '-' }}</el-descriptions-item>
      </el-descriptions>
    </el-dialog>

    <el-dialog v-model="passwordDialogVisible" title="修改密码" width="460px" @closed="resetPasswordForm">
      <el-form ref="passwordFormRef" :model="passwordForm" :rules="passwordRules" label-width="92px">
        <el-form-item label="原密码" prop="oldPassword">
          <el-input v-model="passwordForm.oldPassword" type="password" show-password />
        </el-form-item>
        <el-form-item label="新密码" prop="newPassword">
          <el-input v-model="passwordForm.newPassword" type="password" show-password />
        </el-form-item>
        <el-form-item label="确认新密码" prop="confirmPassword">
          <el-input v-model="passwordForm.confirmPassword" type="password" show-password />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="passwordDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="passwordSaving" @click="submitPasswordChange">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Lock, Refresh } from '@element-plus/icons-vue'
import { changeMyPassword, getMyProfile, getMyRecords, getMyTasks } from '@/api/userWorkspace'
import { useBridgeStore } from '@/stores/bridge'
import { useUserStore } from '@/stores/user'
import { hasAnyRole, maintenanceRecordAllowedRoles, taskAllowedRoles } from '@/utils/roleHelper'

const router = useRouter()
const bridgeStore = useBridgeStore()
const userStore = useUserStore()

const profileLoading = ref(false)
const todoLoading = ref(false)
const completedLoading = ref(false)
const recordLoading = ref(false)
const passwordSaving = ref(false)

const profile = ref(null)
const todoTasks = ref([])
const completedTasks = ref([])
const myRecords = ref([])

const taskDetailVisible = ref(false)
const recordDetailVisible = ref(false)
const passwordDialogVisible = ref(false)
const currentTaskDetail = ref(null)
const currentRecordDetail = ref(null)
const passwordFormRef = ref()

const filterForm = reactive({
  bridgeId: ''
})

const passwordForm = reactive({
  oldPassword: '',
  newPassword: '',
  confirmPassword: ''
})

const passwordRules = {
  oldPassword: [{ required: true, message: '请输入原密码', trigger: 'blur' }],
  newPassword: [{ required: true, message: '请输入新密码', trigger: 'blur' }],
  confirmPassword: [
    { required: true, message: '请再次输入新密码', trigger: 'blur' },
    {
      validator: (_, value, callback) => {
        if (value !== passwordForm.newPassword) {
          callback(new Error('两次输入的新密码不一致'))
          return
        }
        callback()
      },
      trigger: 'blur'
    }
  ]
}

const currentRoles = computed(() => {
  const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
  return Array.isArray(roles) ? roles : []
})

const currentUserId = computed(() => userStore.userInfo?.userId || userStore.userInfo?.UserId || '')
const canAccessTaskModule = computed(() => hasAnyRole(currentRoles.value, taskAllowedRoles))
const canAccessRecordModule = computed(() => hasAnyRole(currentRoles.value, maintenanceRecordAllowedRoles))

const formatTime = (value) => {
  if (!value) return '-'
  return new Date(value).toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit'
  })
}

const formatCost = (value) => {
  if (value === null || value === undefined || value === '') return '-'
  return Number(value).toFixed(2)
}

const formatRoles = (roles) => {
  return Array.isArray(roles) && roles.length ? roles.join(' / ') : '-'
}

const statusTagType = (status) => {
  if (status === '待处理') return 'warning'
  if (status === '处理中') return 'primary'
  if (status === '已完成') return 'success'
  return 'info'
}

const priorityTagType = (priority) => {
  if (priority === '高') return 'danger'
  if (priority === '中') return 'warning'
  if (priority === '低') return 'success'
  return 'info'
}

const buildCommonParams = () => {
  const params = {}
  if (filterForm.bridgeId) {
    params.bridgeId = filterForm.bridgeId
  }
  return params
}

const loadProfile = async () => {
  profileLoading.value = true
  try {
    const res = await getMyProfile()
    if (res.code === 200) {
      profile.value = res.data
      return
    }
    ElMessage.error(res.message || '加载个人信息失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载个人信息失败')
  } finally {
    profileLoading.value = false
  }
}

const loadTodoTasks = async () => {
  todoLoading.value = true
  try {
    const res = await getMyTasks({
      ...buildCommonParams(),
      statusGroup: 'todo',
      limit: 5
    })
    if (res.code === 200) {
      todoTasks.value = res.data || []
      return
    }
    ElMessage.error(res.message || '加载待办任务失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载待办任务失败')
  } finally {
    todoLoading.value = false
  }
}

const loadCompletedTasks = async () => {
  completedLoading.value = true
  try {
    const res = await getMyTasks({
      ...buildCommonParams(),
      statusGroup: 'completed',
      limit: 5
    })
    if (res.code === 200) {
      completedTasks.value = res.data || []
      return
    }
    ElMessage.error(res.message || '加载已完成任务失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载已完成任务失败')
  } finally {
    completedLoading.value = false
  }
}

const loadRecords = async () => {
  recordLoading.value = true
  try {
    const res = await getMyRecords({
      ...buildCommonParams(),
      limit: 8
    })
    if (res.code === 200) {
      myRecords.value = res.data || []
      return
    }
    ElMessage.error(res.message || '加载维修记录失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载维修记录失败')
  } finally {
    recordLoading.value = false
  }
}

const reloadAll = async () => {
  await Promise.all([loadTodoTasks(), loadCompletedTasks(), loadRecords()])
}

const goToTaskPage = (statusGroup = 'todo') => {
  if (!canAccessTaskModule.value) return

  const status = statusGroup === 'completed' ? '已完成' : ''
  router.push({
    path: '/maintenance-task',
    query: {
      assignedTo: String(currentUserId.value || ''),
      ...(filterForm.bridgeId ? { bridgeId: String(filterForm.bridgeId) } : {}),
      ...(status ? { status } : {})
    }
  })
}

const goToTaskDetail = (row) => {
  if (!canAccessTaskModule.value || !row?.taskId) return

  router.push({
    path: '/maintenance-task',
    query: {
      taskId: String(row.taskId),
      openDetail: '1',
      assignedTo: String(currentUserId.value || ''),
      ...(row.bridgeId ? { bridgeId: String(row.bridgeId) } : filterForm.bridgeId ? { bridgeId: String(filterForm.bridgeId) } : {}),
      ...(row.status ? { status: String(row.status) } : {})
    }
  })
}

const goToRecordPage = (row = null, openCreate = false) => {
  if (!canAccessRecordModule.value) return

  router.push({
    path: '/maintenance-record',
    query: {
      ...(row?.taskId ? { taskId: String(row.taskId) } : {}),
      ...(row?.bridgeId ? { bridgeId: String(row.bridgeId) } : filterForm.bridgeId ? { bridgeId: String(filterForm.bridgeId) } : {}),
      ...(openCreate ? { openCreate: '1' } : {})
    }
  })
}

const viewTaskDetail = (row) => {
  currentTaskDetail.value = row
  taskDetailVisible.value = true
}

const viewRecordDetail = (row) => {
  currentRecordDetail.value = row
  recordDetailVisible.value = true
}

const resetPasswordForm = () => {
  passwordForm.oldPassword = ''
  passwordForm.newPassword = ''
  passwordForm.confirmPassword = ''
  passwordFormRef.value?.clearValidate()
}

const submitPasswordChange = async () => {
  const valid = await passwordFormRef.value?.validate().catch(() => false)
  if (!valid) return

  passwordSaving.value = true
  try {
    const res = await changeMyPassword({
      oldPassword: passwordForm.oldPassword,
      newPassword: passwordForm.newPassword
    })

    if (res.code === 200) {
      ElMessage.success(res.message || '密码修改成功')
      passwordDialogVisible.value = false
      return
    }

    ElMessage.error(res.message || '密码修改失败')
  } catch (error) {
    ElMessage.error(error?.message || '密码修改失败')
  } finally {
    passwordSaving.value = false
  }
}

onMounted(async () => {
  await bridgeStore.initBridges()

  if (bridgeStore.currentBridgeId) {
    filterForm.bridgeId = String(bridgeStore.currentBridgeId)
  }

  await loadProfile()
  await reloadAll()
})
</script>

<style scoped>
.my-workspace-page {
  display: flex;
  flex-direction: column;
  gap: 20px;
  padding-bottom: 20px;
}

.summary-row {
  margin: 0;
}

.profile-card,
.section-card {
  width: 100%;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.card-header h3 {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
}

.header-actions {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
}

@media (max-width: 768px) {
  .card-header {
    align-items: flex-start;
    flex-direction: column;
  }

  .header-actions {
    width: 100%;
  }
}
</style>
