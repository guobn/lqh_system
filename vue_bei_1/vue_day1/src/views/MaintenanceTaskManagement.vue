<template>
  <div class="maintenance-task-page">
    <el-card shadow="hover" class="filter-card">
      <el-form :inline="true" :model="filterForm">
        <el-form-item label="桥梁">
          <el-select v-model="filterForm.bridgeId" clearable placeholder="全部桥梁" style="width: 180px">
            <el-option
              v-for="bridge in bridgeStore.bridgeList"
              :key="bridge.bridgeId"
              :label="bridge.bridgeName"
              :value="bridge.bridgeId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="filterForm.status" clearable placeholder="全部状态" style="width: 140px">
            <el-option label="待处理" value="待处理" />
            <el-option label="处理中" value="处理中" />
            <el-option label="已完成" value="已完成" />
          </el-select>
        </el-form-item>
        <el-form-item label="优先级">
          <el-select v-model="filterForm.priority" clearable placeholder="全部优先级" style="width: 120px">
            <el-option label="高" value="高" />
            <el-option label="中" value="中" />
            <el-option label="低" value="低" />
          </el-select>
        </el-form-item>
        <el-form-item label="负责人">
          <el-select v-model="filterForm.assignedTo" clearable placeholder="全部负责人" style="width: 180px">
            <el-option
              v-for="user in userOptions"
              :key="user.userId"
              :label="formatUserName(user)"
              :value="user.userId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="关键词">
          <el-input v-model="filterForm.keyword" placeholder="标题/描述" clearable style="width: 180px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" :loading="loading" @click="loadTasks">查询</el-button>
          <el-button :icon="Refresh" @click="resetFilters">重置</el-button>
          <el-button v-if="canCreateTask" type="success" :icon="Plus" @click="openCreateDialog">新建任务</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <h3>养护任务列表</h3>
          <span class="task-count">共 {{ taskList.length }} 条</span>
        </div>
      </template>

      <el-table :data="taskList" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="taskId" label="任务编号" width="90" />
        <el-table-column prop="title" label="任务标题" min-width="180" show-overflow-tooltip />
        <el-table-column prop="bridgeName" label="桥梁" width="140" />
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
        <el-table-column prop="assignedUserName" label="负责人" width="130" />
        <el-table-column prop="maintenanceRecordCount" label="维修记录" width="90" align="center" />
        <el-table-column prop="dueDate" label="截止时间" width="170">
          <template #default="{ row }">{{ formatTime(row.dueDate) }}</template>
        </el-table-column>
        <el-table-column prop="createdAt" label="创建时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createdAt) }}</template>
        </el-table-column>
        <el-table-column label="操作" min-width="360" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" size="small" @click="viewTaskDetail(row.taskId)">详情</el-button>
            <el-button link type="primary" size="small" @click="openMaintenanceRecordCreate(row)">登记维修</el-button>
            <el-button v-if="canEditTask(row)" link type="primary" size="small" @click="openEditDialog(row)">编辑</el-button>
            <el-button v-if="canStartTask(row)" link type="warning" size="small" @click="changeTaskStatus(row, '处理中')">
              开始处理
            </el-button>
            <el-button v-if="canCompleteTask(row)" link type="success" size="small" @click="openCompleteDialog(row)">
              标记完成
            </el-button>
            <el-button v-if="canDeleteTask(row)" link type="danger" size="small" @click="removeTask(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="editDialogVisible" :title="isEditMode ? '编辑养护任务' : '新建养护任务'" width="560px" @closed="resetEditForm">
      <el-form ref="editFormRef" :model="editForm" :rules="editRules" label-width="88px">
        <el-form-item label="桥梁" prop="bridgeId">
          <el-select v-model="editForm.bridgeId" placeholder="请选择桥梁" style="width: 100%">
            <el-option
              v-for="bridge in bridgeStore.bridgeList"
              :key="bridge.bridgeId"
              :label="bridge.bridgeName"
              :value="bridge.bridgeId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="标题" prop="title">
          <el-input v-model="editForm.title" maxlength="200" show-word-limit />
        </el-form-item>
        <el-form-item label="优先级" prop="priority">
          <el-select v-model="editForm.priority" placeholder="请选择优先级" style="width: 100%">
            <el-option label="高" value="高" />
            <el-option label="中" value="中" />
            <el-option label="低" value="低" />
          </el-select>
        </el-form-item>
        <el-form-item label="负责人">
          <el-select v-model="editForm.assignedTo" clearable placeholder="默认当前登录用户" style="width: 100%">
            <el-option
              v-for="user in userOptions"
              :key="user.userId"
              :label="formatUserName(user)"
              :value="user.userId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="截止时间">
          <el-date-picker
            v-model="editForm.dueDate"
            type="datetime"
            value-format="YYYY-MM-DDTHH:mm:ss"
            placeholder="可选"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="editForm.description" type="textarea" :rows="4" maxlength="500" show-word-limit />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="editDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="submitTaskForm">保存</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="completeDialogVisible" title="完成任务" width="500px" @closed="resetCompleteForm">
      <el-alert
        title="标记完成前，该任务至少需要登记一条维修记录。"
        type="warning"
        :closable="false"
        class="complete-alert"
      />
      <el-form ref="completeFormRef" :model="completeForm" :rules="completeRules" label-width="88px">
        <el-form-item label="完成说明" prop="completionNotes">
          <el-input v-model="completeForm.completionNotes" type="textarea" :rows="5" maxlength="500" show-word-limit />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="completeDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="submitCompleteForm">确认完成</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="detailDialogVisible" title="任务详情" width="620px">
      <el-descriptions v-if="currentTaskDetail" :column="2" border>
        <el-descriptions-item label="任务编号">{{ currentTaskDetail.taskId }}</el-descriptions-item>
        <el-descriptions-item label="桥梁">{{ currentTaskDetail.bridgeName }}</el-descriptions-item>
        <el-descriptions-item label="标题" :span="2">{{ currentTaskDetail.title }}</el-descriptions-item>
        <el-descriptions-item label="优先级">{{ currentTaskDetail.priority }}</el-descriptions-item>
        <el-descriptions-item label="状态">{{ currentTaskDetail.status }}</el-descriptions-item>
        <el-descriptions-item label="负责人">{{ currentTaskDetail.assignedUserName || '-' }}</el-descriptions-item>
        <el-descriptions-item label="创建人">{{ currentTaskDetail.createdByName || '-' }}</el-descriptions-item>
        <el-descriptions-item label="维修记录数">{{ currentTaskDetail.maintenanceRecordCount }}</el-descriptions-item>
        <el-descriptions-item label="截止时间">{{ formatTime(currentTaskDetail.dueDate) }}</el-descriptions-item>
        <el-descriptions-item label="创建时间">{{ formatTime(currentTaskDetail.createdAt) }}</el-descriptions-item>
        <el-descriptions-item label="完成时间" :span="2">{{ formatTime(currentTaskDetail.completedAt) }}</el-descriptions-item>
        <el-descriptions-item label="任务描述" :span="2">{{ currentTaskDetail.description || '-' }}</el-descriptions-item>
        <el-descriptions-item label="完成说明" :span="2">{{ currentTaskDetail.completionNotes || '-' }}</el-descriptions-item>
      </el-descriptions>
      <template #footer>
        <el-button type="primary" @click="viewMaintenanceRecords(currentTaskDetail)">查看关联维修记录</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Refresh, Search } from '@element-plus/icons-vue'
import request from '@/api/request'
import {
  createMaintenanceTask,
  deleteMaintenanceTask,
  getMaintenanceTaskDetail,
  getMaintenanceTasks,
  updateMaintenanceTask,
  updateMaintenanceTaskStatus
} from '@/api/maintenanceTask'
import { useBridgeStore } from '@/stores/bridge'
import { useUserStore } from '@/stores/user'
import { hasAnyRole, maintenanceEngineerRoles, taskAllowedRoles } from '@/utils/roleHelper'

const router = useRouter()
const route = useRoute()
const bridgeStore = useBridgeStore()
const userStore = useUserStore()

const loading = ref(false)
const saving = ref(false)
const taskList = ref([])
const userOptions = ref([])
const editDialogVisible = ref(false)
const detailDialogVisible = ref(false)
const completeDialogVisible = ref(false)
const isEditMode = ref(false)
const currentTaskDetail = ref(null)
const currentTaskId = ref(null)
const editFormRef = ref()
const completeFormRef = ref()
const pendingOpenTaskId = ref(null)
const pendingOpenDetail = ref(false)

const filterForm = reactive({
  bridgeId: '',
  status: '',
  priority: '',
  assignedTo: '',
  keyword: ''
})

const editForm = reactive({
  taskId: null,
  bridgeId: '',
  title: '',
  description: '',
  priority: '中',
  assignedTo: undefined,
  dueDate: ''
})

const completeForm = reactive({
  completionNotes: ''
})

const editRules = {
  bridgeId: [{ required: true, message: '请选择桥梁', trigger: 'change' }],
  title: [{ required: true, message: '请输入任务标题', trigger: 'blur' }],
  priority: [{ required: true, message: '请选择优先级', trigger: 'change' }]
}

const completeRules = {
  completionNotes: [{ required: true, message: '请填写完成说明', trigger: 'blur' }]
}

const currentRoles = computed(() => {
  const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
  return Array.isArray(roles) ? roles : []
})

const currentUserId = computed(() => userStore.userInfo?.userId || userStore.userInfo?.UserId || null)
const hasTaskAccess = computed(() => hasAnyRole(currentRoles.value, taskAllowedRoles))
const isMaintenanceEngineer = computed(() => hasAnyRole(currentRoles.value, maintenanceEngineerRoles))
const canCreateTask = computed(() => hasTaskAccess.value)

const formatUserName = (user) => {
  const name = user.fullName || user.username
  const roles = Array.isArray(user.roles) ? user.roles.join(' / ') : ''
  return roles ? `${name} (${roles})` : name
}

const priorityTagType = (priority) => {
  if (priority === '高') return 'danger'
  if (priority === '中') return 'warning'
  return 'info'
}

const statusTagType = (status) => {
  if (status === '已完成') return 'success'
  if (status === '处理中') return 'warning'
  return 'info'
}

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

const canEditTask = (row) => !isMaintenanceEngineer.value || row.assignedTo === currentUserId.value
const canStartTask = (row) => canEditTask(row) && row.status === '待处理'
const canCompleteTask = (row) => canEditTask(row) && row.status !== '已完成'
const canDeleteTask = (row) => row.canDelete && !isMaintenanceEngineer.value

const loadUsers = async () => {
  try {
    const res = await request.get('/user')
    if (res.code === 200) {
      userOptions.value = (res.data || []).filter((user) => user.isActive !== false)
    }
  } catch (error) {
    console.error('加载用户失败:', error)
  }
}

const applyRouteFilters = () => {
  filterForm.bridgeId = route.query.bridgeId ? String(route.query.bridgeId) : ''
  filterForm.status = route.query.status ? String(route.query.status) : ''
  filterForm.assignedTo = route.query.assignedTo ? String(route.query.assignedTo) : ''
  pendingOpenTaskId.value = route.query.taskId ? String(route.query.taskId) : null
  pendingOpenDetail.value = route.query.openDetail === '1'

  if (!route.query.bridgeId) {
    filterForm.bridgeId = ''
  }

  if (!route.query.status) {
    filterForm.status = ''
  }

  if (!route.query.assignedTo) {
    filterForm.assignedTo = ''
  }

  if (route.query.bridgeId) {
    filterForm.bridgeId = String(route.query.bridgeId)
  }

  if (route.query.status) {
    filterForm.status = String(route.query.status)
  }

  if (route.query.assignedTo) {
    filterForm.assignedTo = String(route.query.assignedTo)
  }
}

const openTaskDetailFromRouteIfNeeded = async () => {
  if (!pendingOpenDetail.value || !pendingOpenTaskId.value) {
    return
  }

  const matchedTask = taskList.value.find((item) => String(item.taskId) === pendingOpenTaskId.value)
  pendingOpenDetail.value = false
  pendingOpenTaskId.value = null

  if (!matchedTask) {
    ElMessage.warning('未找到指定任务，或当前筛选条件下不可见')
    return
  }

  await viewTaskDetail(matchedTask.taskId)
}

const loadTasks = async () => {
  loading.value = true
  try {
    const params = {}
    if (filterForm.bridgeId) params.bridgeId = filterForm.bridgeId
    if (filterForm.status) params.status = filterForm.status
    if (filterForm.priority) params.priority = filterForm.priority
    if (filterForm.assignedTo) params.assignedTo = filterForm.assignedTo
    if (filterForm.keyword) params.keyword = filterForm.keyword

    const res = await getMaintenanceTasks(params)
    if (res.code === 200) {
      taskList.value = res.data || []
      await openTaskDetailFromRouteIfNeeded()
      return
    }

    ElMessage.error(res.message || '加载任务失败')
  } catch (error) {
    if (error?.code === 403) {
      ElMessage.error(error?.message || '当前账号没有养护任务模块权限')
      taskList.value = []
      return
    }

    ElMessage.error(error?.message || '加载任务失败')
  } finally {
    loading.value = false
  }
}

const resetFilters = () => {
  filterForm.bridgeId = ''
  filterForm.status = ''
  filterForm.priority = ''
  filterForm.assignedTo = ''
  filterForm.keyword = ''
  loadTasks()
}

const resetEditForm = () => {
  editForm.taskId = null
  editForm.bridgeId = ''
  editForm.title = ''
  editForm.description = ''
  editForm.priority = '中'
  editForm.assignedTo = currentUserId.value || undefined
  editForm.dueDate = ''
  editFormRef.value?.clearValidate()
}

const resetCompleteForm = () => {
  currentTaskId.value = null
  completeForm.completionNotes = ''
  completeFormRef.value?.clearValidate()
}

const openCreateDialog = () => {
  isEditMode.value = false
  resetEditForm()
  editDialogVisible.value = true
}

const openEditDialog = (row) => {
  isEditMode.value = true
  editForm.taskId = row.taskId
  editForm.bridgeId = row.bridgeId
  editForm.title = row.title
  editForm.description = row.description || ''
  editForm.priority = row.priority
  editForm.assignedTo = row.assignedTo
  editForm.dueDate = row.dueDate || ''
  editDialogVisible.value = true
}

const viewTaskDetail = async (taskId) => {
  try {
    const res = await getMaintenanceTaskDetail(taskId)
    if (res.code === 200) {
      currentTaskDetail.value = res.data
      detailDialogVisible.value = true
      return
    }

    ElMessage.error(res.message || '加载任务详情失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载任务详情失败')
  }
}

const submitTaskForm = async () => {
  const valid = await editFormRef.value?.validate().catch(() => false)
  if (!valid) return

  saving.value = true
  try {
    const payload = {
      bridgeId: editForm.bridgeId,
      title: editForm.title,
      description: editForm.description || null,
      priority: editForm.priority,
      assignedTo: editForm.assignedTo || null,
      dueDate: editForm.dueDate || null
    }

    const res = isEditMode.value
      ? await updateMaintenanceTask(editForm.taskId, payload)
      : await createMaintenanceTask(payload)

    if (res.code === 200) {
      ElMessage.success(isEditMode.value ? '任务更新成功' : '任务创建成功')
      editDialogVisible.value = false
      await loadTasks()
      return
    }

    ElMessage.error(res.message || '保存失败')
  } catch (error) {
    ElMessage.error(error?.message || '保存失败')
  } finally {
    saving.value = false
  }
}

const changeTaskStatus = async (row, status, completionNotes = null) => {
  saving.value = true
  try {
    const res = await updateMaintenanceTaskStatus(row.taskId, { status, completionNotes })
    if (res.code === 200) {
      ElMessage.success('任务状态更新成功')
      await loadTasks()
      return
    }

    ElMessage.error(res.message || '任务状态更新失败')
  } catch (error) {
    ElMessage.error(error?.message || '任务状态更新失败')
  } finally {
    saving.value = false
  }
}

const openCompleteDialog = (row) => {
  currentTaskId.value = row.taskId
  completeDialogVisible.value = true
}

const submitCompleteForm = async () => {
  const valid = await completeFormRef.value?.validate().catch(() => false)
  if (!valid) return

  const row = taskList.value.find((item) => item.taskId === currentTaskId.value)
  if (!row) return

  await changeTaskStatus(row, '已完成', completeForm.completionNotes)
  completeDialogVisible.value = false
}

const navigateToMaintenanceRecords = (row, openCreate = false) => {
  if (!row?.taskId || !row?.bridgeId) {
    ElMessage.error('未获取到任务或桥梁信息')
    return
  }

  detailDialogVisible.value = false
  router.push({
    path: '/maintenance-record',
    query: {
      taskId: String(row.taskId),
      bridgeId: String(row.bridgeId),
      ...(openCreate ? { openCreate: '1' } : {})
    }
  })
}

const openMaintenanceRecordCreate = (row) => {
  navigateToMaintenanceRecords(row, true)
}

const viewMaintenanceRecords = (row) => {
  navigateToMaintenanceRecords(row, false)
}

const removeTask = async (row) => {
  try {
    await ElMessageBox.confirm(
      `确认删除任务“${row.title}”吗？按当前规则，仅未完成且未关联养护记录的任务允许删除。`,
      '删除确认',
      {
        type: 'warning',
        confirmButtonText: '删除',
        cancelButtonText: '取消'
      }
    )

    const res = await deleteMaintenanceTask(row.taskId)
    if (res.code === 200) {
      ElMessage.success('任务删除成功')
      await loadTasks()
      return
    }

    ElMessage.error(res.message || '删除失败')
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error(error?.message || '删除失败')
    }
  }
}

onMounted(async () => {
  if (!hasTaskAccess.value) {
    ElMessage.error('当前账号没有养护任务模块权限')
    return
  }

  await bridgeStore.initBridges()
  await loadUsers()
  applyRouteFilters()
  resetEditForm()
  await loadTasks()
})

watch(
  () => route.fullPath,
  async (newPath, oldPath) => {
    if (newPath === oldPath || !hasTaskAccess.value) {
      return
    }

    applyRouteFilters()
    await loadTasks()
  }
)
</script>

<style scoped>
.maintenance-task-page {
  padding-bottom: 20px;
}

.filter-card {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-header h3 {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
}

.task-count {
  color: #999;
  font-size: 13px;
}

.complete-alert {
  margin-bottom: 16px;
}
</style>
