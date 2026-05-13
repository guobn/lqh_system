<template>
  <div class="system-log-page">
    <el-card shadow="hover" class="filter-card">
      <el-form :inline="true" :model="filterForm">
        <el-form-item label="操作人">
          <el-select v-model="filterForm.userId" clearable placeholder="全部操作人" style="width: 180px">
            <el-option
              v-for="user in userOptions"
              :key="user.userId"
              :label="formatUserName(user)"
              :value="user.userId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="操作类型">
          <el-select v-model="filterForm.action" clearable filterable allow-create default-first-option placeholder="全部操作类型" style="width: 220px">
            <el-option v-for="action in actionOptions" :key="action" :label="action" :value="action" />
          </el-select>
        </el-form-item>
        <el-form-item label="时间范围">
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
        <el-form-item label="关键词">
          <el-input v-model="filterForm.keyword" placeholder="操作类型/详情" clearable style="width: 180px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" :loading="loading" @click="loadLogs">查询</el-button>
          <el-button :icon="Refresh" @click="resetFilters">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="hover">
      <template #header>
        <div class="card-header">
          <h3>系统日志列表</h3>
          <span class="task-count">共 {{ logList.length }} 条</span>
        </div>
      </template>

      <el-table :data="logList" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="logId" label="日志编号" width="100" />
        <el-table-column prop="logTime" label="时间" width="180">
          <template #default="{ row }">{{ formatTime(row.logTime) }}</template>
        </el-table-column>
        <el-table-column label="操作人" width="160">
          <template #default="{ row }">{{ formatOperator(row) }}</template>
        </el-table-column>
        <el-table-column prop="action" label="操作类型" width="170" />
        <el-table-column prop="ipAddress" label="IP地址" width="150" />
        <el-table-column prop="details" label="摘要详情" min-width="260" show-overflow-tooltip />
        <el-table-column label="操作" width="90" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" size="small" @click="viewDetail(row.logId)">详情</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="detailDialogVisible" title="日志详情" width="680px">
      <el-descriptions v-if="currentDetail" :column="2" border>
        <el-descriptions-item label="日志编号">{{ currentDetail.logId }}</el-descriptions-item>
        <el-descriptions-item label="时间">{{ formatTime(currentDetail.logTime) }}</el-descriptions-item>
        <el-descriptions-item label="操作人">{{ formatOperator(currentDetail) }}</el-descriptions-item>
        <el-descriptions-item label="操作类型">{{ currentDetail.action }}</el-descriptions-item>
        <el-descriptions-item label="IP地址" :span="2">{{ currentDetail.ipAddress || '-' }}</el-descriptions-item>
        <el-descriptions-item label="详细内容" :span="2">{{ currentDetail.details || '-' }}</el-descriptions-item>
      </el-descriptions>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, onMounted, reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'
import { Refresh, Search } from '@element-plus/icons-vue'
import request from '@/api/request'
import { getSystemLogDetail, getSystemLogs } from '@/api/systemLog'
import { useUserStore } from '@/stores/user'
import { hasAnyRole, systemLogAllowedRoles } from '@/utils/roleHelper'

const userStore = useUserStore()

const loading = ref(false)
const logList = ref([])
const userOptions = ref([])
const detailDialogVisible = ref(false)
const currentDetail = ref(null)

const filterForm = reactive({
  userId: '',
  action: '',
  dateRange: [],
  keyword: ''
})

const currentRoles = computed(() => {
  const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
  return Array.isArray(roles) ? roles : []
})

const hasLogAccess = computed(() => hasAnyRole(currentRoles.value, systemLogAllowedRoles))

const actionOptions = computed(() => {
  const actions = logList.value.map((item) => item.action).filter(Boolean)
  return [...new Set(actions)]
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

const formatUserName = (user) => {
  const name = user.fullName || user.username
  const roles = Array.isArray(user.roles) ? user.roles.join(' / ') : ''
  return roles ? `${name} (${roles})` : name
}

const formatOperator = (row) => {
  if (!row?.userId) return '系统'
  return row.fullName || row.username || `用户#${row.userId}`
}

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

const loadLogs = async () => {
  loading.value = true
  try {
    const params = {}
    if (filterForm.userId) params.userId = filterForm.userId
    if (filterForm.action) params.action = filterForm.action
    if (filterForm.keyword) params.keyword = filterForm.keyword
    if (filterForm.dateRange?.length === 2) {
      params.startDate = filterForm.dateRange[0]
      params.endDate = filterForm.dateRange[1]
    }

    const res = await getSystemLogs(params)
    if (res.code === 200) {
      logList.value = res.data || []
      return
    }

    ElMessage.error(res.message || '加载系统日志失败')
  } catch (error) {
    if (error?.code === 403) {
      ElMessage.error(error?.message || '当前账号没有系统日志模块权限')
      logList.value = []
      return
    }

    ElMessage.error(error?.message || '加载系统日志失败')
  } finally {
    loading.value = false
  }
}

const resetFilters = () => {
  filterForm.userId = ''
  filterForm.action = ''
  filterForm.dateRange = []
  filterForm.keyword = ''
  loadLogs()
}

const viewDetail = async (logId) => {
  try {
    const res = await getSystemLogDetail(logId)
    if (res.code === 200) {
      currentDetail.value = res.data
      detailDialogVisible.value = true
      return
    }

    ElMessage.error(res.message || '加载日志详情失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载日志详情失败')
  }
}

onMounted(async () => {
  if (!hasLogAccess.value) {
    ElMessage.error('当前账号没有系统日志模块权限')
    return
  }

  await loadUsers()
  await loadLogs()
})
</script>

<style scoped>
.system-log-page {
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
