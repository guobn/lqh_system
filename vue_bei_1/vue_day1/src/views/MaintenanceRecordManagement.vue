<template>
  <div class="maintenance-record-page">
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
        <el-form-item label="任务">
          <el-select v-model="filterForm.taskId" clearable placeholder="全部任务" style="width: 220px">
            <el-option
              v-for="task in taskOptions"
              :key="task.taskId"
              :label="task.title"
              :value="task.taskId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="维修类型">
          <el-select
            v-model="filterForm.maintenanceType"
            clearable
            filterable
            allow-create
            default-first-option
            placeholder="全部类型"
            style="width: 160px"
          >
            <el-option v-for="type in maintenanceTypes" :key="type" :label="type" :value="type" />
          </el-select>
        </el-form-item>
        <el-form-item label="日期范围">
          <el-date-picker
            v-model="filterForm.dateRange"
            type="daterange"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            value-format="YYYY-MM-DD"
            style="width: 260px"
          />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" :loading="loading" @click="loadRecords">查询</el-button>
          <el-button :icon="Refresh" @click="resetFilters">重置</el-button>
          <el-button type="success" :icon="Plus" @click="openCreateDialog">新建记录</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <h3>维修记录列表</h3>
          <span class="task-count">共 {{ recordList.length }} 条</span>
        </div>
      </template>

      <el-table :data="recordList" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="recordId" label="记录编号" width="90" />
        <el-table-column prop="bridgeName" label="桥梁" width="140" />
        <el-table-column prop="taskTitle" label="关联任务" min-width="180" show-overflow-tooltip />
        <el-table-column prop="maintenanceType" label="维修类型" width="120" />
        <el-table-column prop="maintenanceDate" label="维修日期" width="170">
          <template #default="{ row }">{{ formatTime(row.maintenanceDate) }}</template>
        </el-table-column>
        <el-table-column prop="performedBy" label="执行人" width="120" />
        <el-table-column prop="cost" label="费用(元)" width="110">
          <template #default="{ row }">{{ formatCost(row.cost) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="230" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" size="small" @click="viewDetail(row.recordId)">详情</el-button>
            <el-button link type="primary" size="small" @click="openEditDialog(row)">编辑</el-button>
            <el-button v-if="row.canDelete" link type="danger" size="small" @click="removeRecord(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="editDialogVisible" :title="isEditMode ? '编辑维修记录' : '新建维修记录'" width="620px" @closed="resetEditForm">
      <el-form ref="editFormRef" :model="editForm" :rules="editRules" label-width="90px">
        <el-form-item label="桥梁" prop="bridgeId">
          <el-select v-model="editForm.bridgeId" placeholder="请选择桥梁" style="width: 100%" @change="handleBridgeChange">
            <el-option
              v-for="bridge in bridgeStore.bridgeList"
              :key="bridge.bridgeId"
              :label="bridge.bridgeName"
              :value="bridge.bridgeId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="关联任务" prop="taskId">
          <el-select v-model="editForm.taskId" placeholder="请选择任务" style="width: 100%">
            <el-option
              v-for="task in availableTaskOptions"
              :key="task.taskId"
              :label="task.title"
              :value="task.taskId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="维修日期" prop="maintenanceDate">
          <el-date-picker
            v-model="editForm.maintenanceDate"
            type="datetime"
            value-format="YYYY-MM-DDTHH:mm:ss"
            placeholder="请选择维修日期"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="维修类型" prop="maintenanceType">
          <el-select
            v-model="editForm.maintenanceType"
            filterable
            allow-create
            default-first-option
            placeholder="请选择或输入维修类型"
            style="width: 100%"
          >
            <el-option v-for="type in maintenanceTypes" :key="type" :label="type" :value="type" />
          </el-select>
        </el-form-item>
        <el-form-item label="执行人">
          <el-input v-model="editForm.performedBy" maxlength="100" />
        </el-form-item>
        <el-form-item label="维修费用">
          <el-input-number v-model="editForm.cost" :min="0" :precision="2" :step="100" style="width: 100%" />
        </el-form-item>
        <el-form-item label="附件说明">
          <el-input v-model="editForm.attachments" maxlength="500" placeholder="填写附件路径或简单说明" />
        </el-form-item>
        <el-form-item label="维修描述" prop="description">
          <el-input v-model="editForm.description" type="textarea" :rows="4" maxlength="500" show-word-limit />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="editDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="submitRecordForm">保存</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="detailDialogVisible" title="维修记录详情" width="620px">
      <el-descriptions v-if="currentDetail" :column="2" border>
        <el-descriptions-item label="记录编号">{{ currentDetail.recordId }}</el-descriptions-item>
        <el-descriptions-item label="桥梁">{{ currentDetail.bridgeName }}</el-descriptions-item>
        <el-descriptions-item label="关联任务" :span="2">{{ currentDetail.taskTitle }}</el-descriptions-item>
        <el-descriptions-item label="维修类型">{{ currentDetail.maintenanceType }}</el-descriptions-item>
        <el-descriptions-item label="维修日期">{{ formatTime(currentDetail.maintenanceDate) }}</el-descriptions-item>
        <el-descriptions-item label="执行人">{{ currentDetail.performedBy || '-' }}</el-descriptions-item>
        <el-descriptions-item label="任务负责人">{{ currentDetail.taskAssignedUserName || '-' }}</el-descriptions-item>
        <el-descriptions-item label="维修费用">{{ formatCost(currentDetail.cost) }}</el-descriptions-item>
        <el-descriptions-item label="创建时间">{{ formatTime(currentDetail.createdAt) }}</el-descriptions-item>
        <el-descriptions-item label="附件说明" :span="2">{{ currentDetail.attachments || '-' }}</el-descriptions-item>
        <el-descriptions-item label="维修描述" :span="2">{{ currentDetail.description }}</el-descriptions-item>
      </el-descriptions>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Refresh, Search } from '@element-plus/icons-vue'
import {
  createMaintenanceRecord,
  deleteMaintenanceRecord,
  getMaintenanceRecordDetail,
  getMaintenanceRecords,
  updateMaintenanceRecord
} from '@/api/maintenanceRecord'
import { getMaintenanceTasks } from '@/api/maintenanceTask'
import { useBridgeStore } from '@/stores/bridge'
import { useUserStore } from '@/stores/user'
import { hasAnyRole, maintenanceEngineerRoles, maintenanceRecordAllowedRoles } from '@/utils/roleHelper'

const route = useRoute()
const bridgeStore = useBridgeStore()
const userStore = useUserStore()

const loading = ref(false)
const saving = ref(false)
const recordList = ref([])
const taskOptions = ref([])
const editDialogVisible = ref(false)
const detailDialogVisible = ref(false)
const isEditMode = ref(false)
const currentDetail = ref(null)
const editFormRef = ref()

const maintenanceTypes = ['日常养护', '紧急维修', '定期检查']

const filterForm = reactive({
  bridgeId: '',
  taskId: '',
  maintenanceType: '',
  dateRange: []
})

const editForm = reactive({
  recordId: null,
  bridgeId: '',
  taskId: '',
  maintenanceDate: '',
  maintenanceType: '日常养护',
  description: '',
  performedBy: '',
  cost: 0,
  attachments: ''
})

const editRules = {
  bridgeId: [{ required: true, message: '请选择桥梁', trigger: 'change' }],
  taskId: [{ required: true, message: '请选择关联任务', trigger: 'change' }],
  maintenanceDate: [{ required: true, message: '请选择维修日期', trigger: 'change' }],
  maintenanceType: [{ required: true, message: '请输入维修类型', trigger: 'change' }],
  description: [{ required: true, message: '请输入维修描述', trigger: 'blur' }]
}

const currentRoles = computed(() => {
  const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
  return Array.isArray(roles) ? roles : []
})

const hasRecordAccess = computed(() => hasAnyRole(currentRoles.value, maintenanceRecordAllowedRoles))
const isMaintenanceEngineer = computed(() => hasAnyRole(currentRoles.value, maintenanceEngineerRoles))
const currentUserId = computed(() => userStore.userInfo?.userId || userStore.userInfo?.UserId || null)

const availableTaskOptions = computed(() => {
  if (!editForm.bridgeId) {
    return taskOptions.value
  }

  return taskOptions.value.filter((task) => String(task.bridgeId) === String(editForm.bridgeId))
})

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

const loadTasks = async () => {
  try {
    const params = {}
    if (isMaintenanceEngineer.value && currentUserId.value) {
      params.assignedTo = currentUserId.value
    }

    const res = await getMaintenanceTasks(params)
    if (res.code === 200) {
      taskOptions.value = res.data || []
      return
    }

    ElMessage.error(res.message || '加载任务列表失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载任务列表失败')
  }
}

const loadRecords = async () => {
  loading.value = true
  try {
    const params = {}
    if (filterForm.bridgeId) params.bridgeId = filterForm.bridgeId
    if (filterForm.taskId) params.taskId = filterForm.taskId
    if (filterForm.maintenanceType) params.maintenanceType = filterForm.maintenanceType
    if (filterForm.dateRange?.length === 2) {
      params.startDate = filterForm.dateRange[0]
      params.endDate = filterForm.dateRange[1]
    }

    const res = await getMaintenanceRecords(params)
    if (res.code === 200) {
      recordList.value = res.data || []
      return
    }

    ElMessage.error(res.message || '加载维修记录失败')
  } catch (error) {
    if (error?.code === 403) {
      ElMessage.error(error?.message || '当前账号没有维修记录模块权限')
      recordList.value = []
      return
    }

    ElMessage.error(error?.message || '加载维修记录失败')
  } finally {
    loading.value = false
  }
}

const resetFilters = () => {
  filterForm.bridgeId = ''
  filterForm.taskId = ''
  filterForm.maintenanceType = ''
  filterForm.dateRange = []
  loadRecords()
}

const resetEditForm = () => {
  editForm.recordId = null
  editForm.bridgeId = ''
  editForm.taskId = ''
  editForm.maintenanceDate = new Date().toISOString().slice(0, 19)
  editForm.maintenanceType = '日常养护'
  editForm.description = ''
  editForm.performedBy = ''
  editForm.cost = 0
  editForm.attachments = ''
  editFormRef.value?.clearValidate()
}

const applyRoutePrefill = async () => {
  const taskId = route.query.taskId ? String(route.query.taskId) : ''
  const bridgeId = route.query.bridgeId ? String(route.query.bridgeId) : ''
  const openCreate = route.query.openCreate === '1'

  filterForm.taskId = taskId
  filterForm.bridgeId = bridgeId

  if (openCreate) {
    resetEditForm()
    editForm.taskId = taskId
    editForm.bridgeId = bridgeId
    isEditMode.value = false
    editDialogVisible.value = true
    await nextTick()
  }
}

const handleBridgeChange = () => {
  if (editForm.taskId) {
    const matchedTask = availableTaskOptions.value.find((task) => String(task.taskId) === String(editForm.taskId))
    if (!matchedTask) {
      editForm.taskId = ''
    }
  }
}

const openCreateDialog = () => {
  isEditMode.value = false
  resetEditForm()
  editDialogVisible.value = true
}

const openEditDialog = (row) => {
  isEditMode.value = true
  editForm.recordId = row.recordId
  editForm.bridgeId = row.bridgeId
  editForm.taskId = row.taskId
  editForm.maintenanceDate = row.maintenanceDate
  editForm.maintenanceType = row.maintenanceType
  editForm.description = row.description
  editForm.performedBy = row.performedBy || ''
  editForm.cost = row.cost ?? 0
  editForm.attachments = row.attachments || ''
  editDialogVisible.value = true
}

const viewDetail = async (recordId) => {
  try {
    const res = await getMaintenanceRecordDetail(recordId)
    if (res.code === 200) {
      currentDetail.value = res.data
      detailDialogVisible.value = true
      return
    }

    ElMessage.error(res.message || '加载维修记录详情失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载维修记录详情失败')
  }
}

const submitRecordForm = async () => {
  const valid = await editFormRef.value?.validate().catch(() => false)
  if (!valid) return

  saving.value = true
  try {
    const payload = {
      bridgeId: Number(editForm.bridgeId),
      taskId: Number(editForm.taskId),
      maintenanceDate: editForm.maintenanceDate,
      maintenanceType: editForm.maintenanceType,
      description: editForm.description,
      performedBy: editForm.performedBy || null,
      cost: editForm.cost ?? null,
      attachments: editForm.attachments || null
    }

    const res = isEditMode.value
      ? await updateMaintenanceRecord(editForm.recordId, payload)
      : await createMaintenanceRecord(payload)

    if (res.code === 200) {
      ElMessage.success(isEditMode.value ? '维修记录更新成功' : '维修记录创建成功')
      editDialogVisible.value = false
      await loadRecords()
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

const removeRecord = async (row) => {
  try {
    await ElMessageBox.confirm(`确认删除维修记录“${row.recordId}”吗？`, '删除确认', {
      type: 'warning',
      confirmButtonText: '删除',
      cancelButtonText: '取消'
    })

    const res = await deleteMaintenanceRecord(row.recordId)
    if (res.code === 200) {
      ElMessage.success('维修记录删除成功')
      await loadRecords()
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
  if (!hasRecordAccess.value) {
    ElMessage.error('当前账号没有维修记录模块权限')
    return
  }

  await bridgeStore.initBridges()
  await loadTasks()
  resetEditForm()
  await applyRoutePrefill()
  await loadRecords()
})

watch(
  () => route.fullPath,
  async (newPath, oldPath) => {
    if (newPath === oldPath || !hasRecordAccess.value) {
      return
    }

    await applyRoutePrefill()
    await loadRecords()
  }
)
</script>

<style scoped>
.maintenance-record-page {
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
</style>
