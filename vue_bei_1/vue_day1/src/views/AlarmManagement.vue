<template>
  <div class="alarm-management">
    <el-card shadow="hover" class="filter-card">
      <el-form :inline="true" :model="filterForm" class="filter-form">
        <el-form-item label="传感器">
          <el-select v-model="filterForm.sensorId" placeholder="请选择传感器" clearable style="width: 180px">
            <el-option
              v-for="item in sensorOptions"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="时间范围">
          <el-date-picker
            v-model="filterForm.dateRange"
            type="daterange"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            :shortcuts="dateShortcuts"
            style="width: 260px"
          />
        </el-form-item>
        <el-form-item label="处理状态">
          <el-select v-model="filterForm.status" placeholder="请选择" clearable style="width: 120px">
            <el-option label="未处理" value="unprocessed" />
            <el-option label="已确认" value="processed" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleQuery" :loading="loading">查询</el-button>
          <el-button :icon="Refresh" @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-row :gutter="20" class="stat-row">
      <el-col :xs="24" :sm="8">
        <el-card shadow="hover" class="stat-card">
          <div class="stat-content">
            <div class="stat-icon blue-bg">
              <el-icon :size="32" color="#1890ff"><Warning /></el-icon>
            </div>
            <div class="stat-info">
              <div class="stat-value">{{ statistics.total }}</div>
              <div class="stat-label">报警总数</div>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :xs="24" :sm="8">
        <el-card shadow="hover" class="stat-card">
          <div class="stat-content">
            <div class="stat-icon red-bg">
              <el-icon :size="32" color="#ff4d4f"><WarningFilled /></el-icon>
            </div>
            <div class="stat-info">
              <div class="stat-value danger-text">{{ statistics.unprocessed }}</div>
              <div class="stat-label">未处理报警</div>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :xs="24" :sm="8">
        <el-card shadow="hover" class="stat-card">
          <div class="stat-content">
            <div class="stat-icon green-bg">
              <el-icon :size="32" color="#52c41a"><CircleCheck /></el-icon>
            </div>
            <div class="stat-info">
              <div class="stat-value success-text">{{ statistics.processed }}</div>
              <div class="stat-label">已确认报警</div>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-card shadow="hover" class="table-card">
      <template #header>
        <div class="card-header">
          <h3>报警列表</h3>
          <el-button
            type="primary"
            :icon="Check"
            :disabled="selectedRows.length === 0"
            @click="handleBatchProcess"
          >
            批量确认 ({{ selectedRows.length }})
          </el-button>
        </div>
      </template>

      <el-table
        ref="tableRef"
        :data="filteredAlarms"
        stripe
        style="width: 100%"
        v-loading="loading"
        @selection-change="handleSelectionChange"
        :row-class-name="getRowClassName"
      >
        <el-table-column type="selection" width="50" align="center" />
        <el-table-column prop="timestamp" label="报警时间" width="180">
          <template #default="{ row }">
            <el-icon><Clock /></el-icon>
            {{ formatTime(row.timestamp) }}
          </template>
        </el-table-column>
        <el-table-column prop="bridgeName" label="桥梁名称" width="140" />
        <el-table-column prop="sensorName" label="传感器" min-width="160" />
        <el-table-column prop="value" label="报警值" width="120">
          <template #default="{ row }">
            <span class="value-text">{{ formatAlarmMetric(row.value, row.unit) }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="threshold" label="阈值" width="120">
          <template #default="{ row }">
            {{ formatAlarmMetric(row.threshold, row.unit) }}
          </template>
        </el-table-column>
        <el-table-column prop="severity" label="报警等级" width="100">
          <template #default="{ row }">
            <el-tag :type="row.severity === 'Critical' ? 'danger' : 'warning'" size="small">
              {{ row.severity === 'Critical' ? '红色' : '预警' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="status" label="状态" width="100">
          <template #default="{ row }">
            <el-tag :type="row.status === 'processed' ? 'success' : 'danger'" size="small" effect="dark">
              {{ row.status === 'processed' ? '已确认' : '未处理' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="220" fixed="right">
          <template #default="{ row }">
            <el-button
              v-if="row.status === 'unprocessed'"
              type="primary"
              size="small"
              link
              @click="handleProcess(row.alertId)"
            >
              确认报警
            </el-button>
            <el-button
              v-if="canCreateMaintenanceTask && row.status === 'unprocessed'"
              type="warning"
              size="small"
              link
              @click="openTransferDialog(row)"
            >
              转任务
            </el-button>
            <el-button type="primary" size="small" link @click="handleViewDetail(row)">
              查看详情
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="pagination-container">
        <el-pagination
          v-model:current-page="currentPage"
          v-model:page-size="pageSize"
          :total="total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
    </el-card>

    <el-dialog v-model="detailDialogVisible" title="报警详情" width="600px">
      <el-descriptions :column="2" border>
        <el-descriptions-item label="报警 ID" :span="2">{{ currentDetail?.alertId }}</el-descriptions-item>
        <el-descriptions-item label="桥梁名称">{{ currentDetail?.bridgeName }}</el-descriptions-item>
        <el-descriptions-item label="传感器">{{ currentDetail?.sensorName }}</el-descriptions-item>
        <el-descriptions-item label="报警时间">{{ formatTime(currentDetail?.timestamp) }}</el-descriptions-item>
        <el-descriptions-item label="报警值">{{ formatAlarmMetric(currentDetail?.value, currentDetail?.unit) }}</el-descriptions-item>
        <el-descriptions-item label="阈值">{{ formatAlarmMetric(currentDetail?.threshold, currentDetail?.unit) }}</el-descriptions-item>
        <el-descriptions-item label="报警等级">
          <el-tag :type="currentDetail?.severity === 'Critical' ? 'danger' : 'warning'">
            {{ currentDetail?.severity === 'Critical' ? '红色' : '预警' }}
          </el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="处理状态">
          <el-tag :type="currentDetail?.status === 'processed' ? 'success' : 'danger'">
            {{ currentDetail?.status === 'processed' ? '已确认' : '未处理' }}
          </el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="报警信息" :span="2">{{ currentDetail?.message || '-' }}</el-descriptions-item>
        <el-descriptions-item v-if="currentDetail?.processTime" label="确认时间" :span="2">
          {{ formatTime(currentDetail?.processTime) }}
        </el-descriptions-item>
      </el-descriptions>
      <template #footer>
        <el-button @click="detailDialogVisible = false">关闭</el-button>
        <el-button
          v-if="currentDetail?.status === 'unprocessed'"
          type="primary"
          @click="handleProcess(currentDetail?.alertId)"
        >
          确认报警
        </el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="transferDialogVisible" title="报警转养护任务" width="520px" @closed="resetTransferForm">
      <el-alert
        title="转任务成功后会自动确认当前报警"
        type="warning"
        :closable="false"
        class="transfer-alert"
      />

      <el-form ref="transferFormRef" :model="transferForm" :rules="transferRules" label-width="88px">
        <el-form-item label="报警编号">
          <el-input :model-value="transferTarget?.alertId || '-'" disabled />
        </el-form-item>
        <el-form-item label="负责人" prop="assignedTo">
          <el-select
            v-model="transferForm.assignedTo"
            placeholder="请选择负责人"
            style="width: 100%"
            :loading="loadingUsers"
            :disabled="loadingUsers || assignableUsers.length === 0"
          >
            <el-option
              v-for="user in assignableUsers"
              :key="user.userId"
              :label="formatUserLabel(user)"
              :value="user.userId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="截止时间">
          <el-date-picker
            v-model="transferForm.dueDate"
            type="datetime"
            placeholder="可选"
            style="width: 100%"
            value-format="YYYY-MM-DDTHH:mm:ss"
          />
        </el-form-item>
        <el-form-item label="优先级">
          <el-select v-model="transferForm.priority" placeholder="默认按报警等级映射" clearable style="width: 100%">
            <el-option label="高" value="高" />
            <el-option label="中" value="中" />
            <el-option label="低" value="低" />
          </el-select>
        </el-form-item>
        <el-form-item label="备注">
          <el-input
            v-model="transferForm.remark"
            type="textarea"
            :rows="4"
            maxlength="200"
            show-word-limit
            placeholder="补充养护任务说明，可不填"
          />
        </el-form-item>
      </el-form>

      <template #footer>
        <el-button @click="transferDialogVisible = false">取消</el-button>
        <el-button
          type="primary"
          :loading="submittingTransfer"
          :disabled="loadingUsers || assignableUsers.length === 0"
          @click="submitTransferTask"
        >
          确认转任务
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, onMounted, reactive, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  Check,
  CircleCheck,
  Clock,
  Refresh,
  Search,
  Warning,
  WarningFilled
} from '@element-plus/icons-vue'
import request from '@/api/request'
import { createMaintenanceTaskFromAlarm } from '@/api/maintenanceTask'
import { useAlertStore } from '@/stores/alert'
import { useBridgeStore } from '@/stores/bridge'
import { useSensorStore } from '@/stores/sensor'
import { useUserStore } from '@/stores/user'

const sensorStore = useSensorStore()
const alertStore = useAlertStore()
const bridgeStore = useBridgeStore()
const userStore = useUserStore()

const loading = ref(false)
const loadingUsers = ref(false)
const submittingTransfer = ref(false)
const tableRef = ref()
const transferFormRef = ref()

const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)
const selectedRows = ref([])
const sensorOptions = ref([])
const detailDialogVisible = ref(false)
const currentDetail = ref(null)
const transferDialogVisible = ref(false)
const transferTarget = ref(null)
const userList = ref([])

const filterForm = reactive({
  sensorId: '',
  dateRange: [],
  status: ''
})

const transferForm = reactive({
  assignedTo: undefined,
  dueDate: '',
  priority: '',
  remark: ''
})

const transferRules = {
  assignedTo: [{ required: true, message: '请选择负责人', trigger: 'change' }]
}

const dateShortcuts = [
  {
    text: '今天',
    value: () => {
      const start = new Date()
      start.setHours(0, 0, 0, 0)
      const end = new Date()
      end.setHours(23, 59, 59, 999)
      return [start, end]
    }
  },
  {
    text: '近7天',
    value: () => {
      const end = new Date()
      const start = new Date()
      start.setDate(start.getDate() - 7)
      return [start, end]
    }
  },
  {
    text: '本月',
    value: () => {
      const start = new Date()
      start.setDate(1)
      start.setHours(0, 0, 0, 0)
      const end = new Date()
      return [start, end]
    }
  }
]

const allowedRoles = ['系统管理员', '数据监测工程师', '普通操作员', 'Administrator', 'SystemAdmin', 'Engineer', 'Operator']
const deniedRoles = ['养护工程师', 'MaintenanceEngineer']

const currentUserRoles = computed(() => {
  const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
  return Array.isArray(roles) ? roles : []
})

const currentUserId = computed(() => userStore.userInfo?.userId || userStore.userInfo?.UserId || null)

const canCreateMaintenanceTask = computed(() => {
  const roles = currentUserRoles.value
  if (!roles.length) return false
  const hasAllowed = roles.some((role) => allowedRoles.includes(role))
  const hasDenied = roles.some((role) => deniedRoles.includes(role))
  if (hasDenied && !hasAllowed) {
    return false
  }
  return hasAllowed
})

const statistics = computed(() => alertStore.getStatistics())

const assignableUsers = computed(() => {
  return userList.value.filter((user) => user.isActive !== false)
})

const filteredAlarms = computed(() => {
  let result = [...alertStore.alarms]

  if (filterForm.sensorId) {
    result = result.filter((alarm) => alarm.sensorId === filterForm.sensorId)
  }

  if (filterForm.status) {
    result = result.filter((alarm) => alarm.status === filterForm.status)
  }

  if (filterForm.dateRange?.length === 2) {
    const start = new Date(filterForm.dateRange[0]).getTime()
    const end = new Date(filterForm.dateRange[1]).getTime()
    result = result.filter((alarm) => {
      const time = new Date(alarm.timestamp).getTime()
      return time >= start && time <= end
    })
  }

  total.value = result.length
  const startIndex = (currentPage.value - 1) * pageSize.value
  return result.slice(startIndex, startIndex + pageSize.value)
})

const formatTime = (timestamp) => {
  if (!timestamp) return '-'
  const date = new Date(timestamp)
  return date.toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit'
  })
}

const formatAlarmMetric = (value, unit = '') => {
  if (value === null || value === undefined || value === '') return '-'
  const suffix = unit ? ` ${unit}` : ''
  const numericValue = Number(value)
  return Number.isFinite(numericValue) ? `${numericValue.toFixed(2)}${suffix}` : `${value}${suffix}`
}

const formatMetric = (value) => {
  if (value === null || value === undefined || value === '') return '-'
  const numericValue = Number(value)
  return Number.isFinite(numericValue) ? `${numericValue.toFixed(2)} mm/s²` : `${value} mm/s²`
}

const formatUserLabel = (user) => {
  const name = user.fullName || user.username
  const roles = Array.isArray(user.roles) ? user.roles.join(' / ') : ''
  return roles ? `${name} (${roles})` : name
}

const getRowClassName = ({ row }) => {
  return row.status === 'unprocessed' ? 'unprocessed-row' : ''
}

const handleSelectionChange = (selection) => {
  selectedRows.value = selection
}

const handleSizeChange = (size) => {
  pageSize.value = size
  currentPage.value = 1
}

const handleCurrentChange = (page) => {
  currentPage.value = page
}

const handleViewDetail = (row) => {
  currentDetail.value = row
  detailDialogVisible.value = true
}

const handleQuery = async () => {
  loading.value = true
  try {
    const params = {}
    if (bridgeStore.currentBridgeId) params.bridgeId = bridgeStore.currentBridgeId
    if (filterForm.sensorId) params.sensorId = filterForm.sensorId
    if (filterForm.status) params.status = filterForm.status
    await alertStore.loadAlarms(params)
    currentPage.value = 1
  } catch (error) {
    console.error('加载报警列表失败:', error)
    ElMessage.error('加载报警列表失败')
  } finally {
    loading.value = false
  }
}

const handleReset = () => {
  filterForm.sensorId = ''
  filterForm.dateRange = []
  filterForm.status = ''
  currentPage.value = 1
  handleQuery()
}

const handleProcess = async (alertId) => {
  if (!currentUserId.value) {
    ElMessage.error('未获取到当前登录用户')
    return
  }

  try {
    await ElMessageBox.confirm('确认将该报警标记为已确认吗？', '提示', {
      confirmButtonText: '确认',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const success = await alertStore.processAlarm(alertId, currentUserId.value)
    if (success) {
      ElMessage.success('报警已确认')
      if (detailDialogVisible.value && currentDetail.value?.alertId === alertId) {
        currentDetail.value.status = 'processed'
        currentDetail.value.processTime = new Date().toISOString()
      }
    } else {
      ElMessage.error('确认报警失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('确认报警失败:', error)
    }
  }
}

const handleBatchProcess = async () => {
  if (!selectedRows.value.length) return
  if (!currentUserId.value) {
    ElMessage.error('未获取到当前登录用户')
    return
  }

  try {
    await ElMessageBox.confirm(`确认批量确认 ${selectedRows.value.length} 条报警吗？`, '提示', {
      confirmButtonText: '确认',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const alertIds = selectedRows.value.map((row) => row.alertId)
    const success = await alertStore.batchProcessAlarms(alertIds, currentUserId.value)
    if (success) {
      ElMessage.success('批量确认成功')
      selectedRows.value = []
      tableRef.value?.clearSelection()
    } else {
      ElMessage.error('批量确认失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('批量确认失败:', error)
    }
  }
}

const loadUsers = async () => {
  loadingUsers.value = true
  try {
    const res = await request.get('/user')
    if (res.code === 200) {
      userList.value = res.data || []
    } else {
      userList.value = []
      ElMessage.error(res.message || '加载用户列表失败')
    }
  } catch (error) {
    userList.value = []
    console.error('加载用户列表失败:', error)
    ElMessage.error('加载用户列表失败')
  } finally {
    loadingUsers.value = false
  }
}

const openTransferDialog = async (row) => {
  transferTarget.value = row
  transferDialogVisible.value = true

  if (!userList.value.length) {
    await loadUsers()
  }

  if (currentUserId.value) {
    const hasCurrentUser = assignableUsers.value.some((user) => user.userId === currentUserId.value)
    transferForm.assignedTo = hasCurrentUser ? currentUserId.value : assignableUsers.value[0]?.userId
  } else {
    transferForm.assignedTo = assignableUsers.value[0]?.userId
  }

  if (!assignableUsers.value.length) {
    ElMessage.warning('未加载到可指派用户，暂时无法转任务')
  }
}

const resetTransferForm = () => {
  transferTarget.value = null
  transferForm.assignedTo = undefined
  transferForm.dueDate = ''
  transferForm.priority = ''
  transferForm.remark = ''
  transferFormRef.value?.clearValidate()
}

const submitTransferTask = async () => {
  if (!transferFormRef.value || !transferTarget.value) return

  const valid = await transferFormRef.value.validate().catch(() => false)
  if (!valid) return

  submittingTransfer.value = true
  try {
    const res = await createMaintenanceTaskFromAlarm({
      alarmId: Number(transferTarget.value.alertId),
      assignedTo: transferForm.assignedTo,
      dueDate: transferForm.dueDate || null,
      priority: transferForm.priority || null,
      remark: transferForm.remark?.trim() || null
    })

    if (res.code === 200) {
      ElMessage.success('已转为养护任务，并自动确认报警')
      transferDialogVisible.value = false
      await handleQuery()
    } else {
      ElMessage.error(res.message || '转任务失败')
    }
  } catch (error) {
    console.error('转任务失败:', error)
    ElMessage.error(error?.message || '转任务失败')
  } finally {
    submittingTransfer.value = false
  }
}

onMounted(async () => {
  await sensorStore.loadSensors()
  sensorOptions.value = sensorStore.sensorList.map((sensor) => ({
    value: sensor.sensorId,
    label: `${sensor.sensorName} (${sensor.location})`
  }))

  await handleQuery()
})
</script>

<style scoped>
.alarm-management {
  padding-bottom: 20px;
}

.filter-card,
.table-card {
  margin-bottom: 20px;
}

.stat-row {
  margin-bottom: 20px;
}

.stat-card {
  transition: all 0.3s;
}

.stat-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.stat-content {
  display: flex;
  align-items: center;
  gap: 16px;
}

.stat-icon {
  width: 56px;
  height: 56px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.blue-bg {
  background: #e6f7ff;
}

.red-bg {
  background: #fff1f0;
}

.green-bg {
  background: #f6ffed;
}

.stat-value {
  font-size: 28px;
  font-weight: 700;
  line-height: 1;
  color: #333;
}

.stat-label {
  margin-top: 4px;
  color: #999;
  font-size: 14px;
}

.danger-text {
  color: #ff4d4f;
}

.success-text {
  color: #52c41a;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.card-header h3 {
  margin: 0;
  color: #333;
  font-size: 16px;
  font-weight: 600;
}

.pagination-container {
  display: flex;
  justify-content: flex-end;
  margin-top: 20px;
}

.value-text {
  color: #ff4d4f;
  font-weight: 700;
}

.transfer-alert {
  margin-bottom: 16px;
}

:deep(.unprocessed-row) {
  background-color: #fff1f0 !important;
}

:deep(.unprocessed-row:hover > td) {
  background-color: #ffccc7 !important;
}
</style>
