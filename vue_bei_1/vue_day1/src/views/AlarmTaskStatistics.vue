<template>
  <div class="alarm-task-statistics-page">
    <el-card shadow="hover" class="filter-card">
      <el-form :inline="true" :model="filterForm">
        <el-form-item label="桥梁">
          <el-select v-model="filterForm.bridgeId" placeholder="请选择桥梁" style="width: 220px" @change="handleBridgeChange">
            <el-option
              v-for="bridge in bridgeStore.bridgeList"
              :key="bridge.bridgeId"
              :label="bridge.bridgeName"
              :value="bridge.bridgeId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="时间范围">
          <el-radio-group v-model="datePreset" @change="handleDatePresetChange">
            <el-radio-button label="7d">近7天</el-radio-button>
            <el-radio-button label="30d">近30天</el-radio-button>
            <el-radio-button label="custom">自定义</el-radio-button>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="datePreset === 'custom'">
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
        <el-form-item label="负责人">
          <el-select v-model="filterForm.assignedTo" clearable placeholder="全部负责人" style="width: 200px">
            <el-option label="全部负责人" value="" />
            <el-option
              v-for="user in ownerOptions"
              :key="user.userId"
              :label="user.label"
              :value="user.userId"
            />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" :loading="loading" @click="loadStatistics">查询</el-button>
          <el-button :icon="Refresh" @click="resetFilters">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-alert
      v-if="errorMessage"
      :title="errorMessage"
      type="error"
      :closable="false"
      class="page-alert"
    />

    <el-row :gutter="16" class="summary-row">
      <el-col v-for="card in summaryCards" :key="card.label" :xs="12" :sm="8" :lg="6" :xl="3">
        <el-card shadow="hover" class="summary-card">
          <div class="summary-label">{{ card.label }}</div>
          <div class="summary-value" :style="{ color: card.color }">{{ card.value }}</div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="16" class="chart-row">
      <el-col :xs="24" :lg="8">
        <el-card shadow="hover" class="chart-card">
          <template #header>
            <div class="card-header">
              <h3>报警趋势</h3>
              <span>{{ statistics.filterInfo.bridgeName || '-' }}</span>
            </div>
          </template>
          <div ref="alarmChartRef" class="chart-container"></div>
        </el-card>
      </el-col>
      <el-col :xs="24" :lg="8">
        <el-card shadow="hover" class="chart-card">
          <template #header>
            <div class="card-header">
              <h3>任务趋势</h3>
              <span>{{ ownerFilterText }}</span>
            </div>
          </template>
          <div ref="taskChartRef" class="chart-container"></div>
        </el-card>
      </el-col>
      <el-col :xs="24" :lg="8">
        <el-card shadow="hover" class="chart-card">
          <template #header>
            <div class="card-header">
              <h3>联动对比</h3>
              <span>报警与任务</span>
            </div>
          </template>
          <div ref="linkageChartRef" class="chart-container"></div>
        </el-card>
      </el-col>
    </el-row>

    <el-card shadow="hover" class="table-card">
      <template #header>
        <div class="card-header">
          <h3>负责人任务统计</h3>
          <span>共 {{ statistics.taskByOwner.length }} 项</span>
        </div>
      </template>
      <el-table :data="statistics.taskByOwner" v-loading="loading" stripe empty-text="暂无负责人统计数据">
        <el-table-column prop="assignedUserName" label="负责人" min-width="140" />
        <el-table-column prop="pendingCount" label="待处理" width="100" align="center" />
        <el-table-column prop="processingCount" label="处理中" width="100" align="center" />
        <el-table-column prop="completedCount" label="已完成" width="100" align="center" />
        <el-table-column prop="totalCount" label="任务总数" width="100" align="center" />
      </el-table>
    </el-card>
  </div>
</template>

<script setup>
import { computed, nextTick, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { Refresh, Search } from '@element-plus/icons-vue'
import * as echarts from 'echarts'
import request from '@/api/request'
import { getAlarmTaskStatistics } from '@/api/statistics'
import { useBridgeStore } from '@/stores/bridge'

const bridgeStore = useBridgeStore()

const loading = ref(false)
const errorMessage = ref('')
const datePreset = ref('7d')
const ownerOptions = ref([])

const alarmChartRef = ref(null)
const taskChartRef = ref(null)
const linkageChartRef = ref(null)

const charts = {
  alarm: null,
  task: null,
  linkage: null
}

const filterForm = reactive({
  bridgeId: '',
  assignedTo: '',
  dateRange: []
})

const statistics = reactive({
  filterInfo: {
    bridgeId: null,
    bridgeName: '',
    startDate: '',
    endDate: '',
    assignedTo: null,
    assignedUserName: ''
  },
  alarmSummary: {
    total: 0,
    unacknowledged: 0,
    acknowledged: 0,
    resolved: 0,
    todayCount: 0,
    redLevel: 0,
    orangeLevel: 0,
    yellowLevel: 0
  },
  taskSummary: {
    total: 0,
    pendingCount: 0,
    processingCount: 0,
    completedCount: 0,
    overdueCount: 0
  },
  trend: {
    dates: [],
    alarmCreatedSeries: [],
    alarmAcknowledgedSeries: [],
    taskCreatedSeries: [],
    taskCompletedSeries: []
  },
  taskByOwner: []
})

const summaryCards = computed(() => [
  { label: '报警总数', value: statistics.alarmSummary.total, color: '#2563eb' },
  { label: '未确认报警', value: statistics.alarmSummary.unacknowledged, color: '#dc2626' },
  { label: '已解决报警', value: statistics.alarmSummary.resolved, color: '#059669' },
  { label: '待处理任务', value: statistics.taskSummary.pendingCount, color: '#d97706' },
  { label: '处理中任务', value: statistics.taskSummary.processingCount, color: '#7c3aed' },
  { label: '已完成任务', value: statistics.taskSummary.completedCount, color: '#059669' },
  { label: '逾期任务', value: statistics.taskSummary.overdueCount, color: '#dc2626' }
])

const ownerFilterText = computed(() => statistics.filterInfo.assignedUserName || '全部负责人')

const formatDate = (date) => {
  const year = date.getFullYear()
  const month = `${date.getMonth() + 1}`.padStart(2, '0')
  const day = `${date.getDate()}`.padStart(2, '0')
  return `${year}-${month}-${day}`
}

const setPresetRange = (preset) => {
  const end = new Date()
  const start = new Date(end)
  if (preset === '30d') {
    start.setDate(start.getDate() - 29)
  } else {
    start.setDate(start.getDate() - 6)
  }

  filterForm.dateRange = [formatDate(start), formatDate(end)]
}

const handleDatePresetChange = (preset) => {
  if (preset === 'custom') {
    filterForm.dateRange = []
    return
  }
  setPresetRange(preset)
}

const handleBridgeChange = (bridgeId) => {
  bridgeStore.setCurrentBridge(bridgeId)
}

const resetStatistics = () => {
  statistics.filterInfo = {
    bridgeId: null,
    bridgeName: '',
    startDate: '',
    endDate: '',
    assignedTo: null,
    assignedUserName: ''
  }
  statistics.alarmSummary = {
    total: 0,
    unacknowledged: 0,
    acknowledged: 0,
    resolved: 0,
    todayCount: 0,
    redLevel: 0,
    orangeLevel: 0,
    yellowLevel: 0
  }
  statistics.taskSummary = {
    total: 0,
    pendingCount: 0,
    processingCount: 0,
    completedCount: 0,
    overdueCount: 0
  }
  statistics.trend = {
    dates: [],
    alarmCreatedSeries: [],
    alarmAcknowledgedSeries: [],
    taskCreatedSeries: [],
    taskCompletedSeries: []
  }
  statistics.taskByOwner = []
}

const normalizeStatistics = (data) => {
  const filterInfo = data.filterInfo || data.FilterInfo || {}
  const alarmSummary = data.alarmSummary || data.AlarmSummary || {}
  const taskSummary = data.taskSummary || data.TaskSummary || {}
  const trend = data.trend || data.Trend || {}
  const taskByOwner = data.taskByOwner || data.TaskByOwner || []

  statistics.filterInfo = {
    bridgeId: filterInfo.bridgeId ?? filterInfo.BridgeId ?? null,
    bridgeName: filterInfo.bridgeName ?? filterInfo.BridgeName ?? '',
    startDate: filterInfo.startDate ?? filterInfo.StartDate ?? '',
    endDate: filterInfo.endDate ?? filterInfo.EndDate ?? '',
    assignedTo: filterInfo.assignedTo ?? filterInfo.AssignedTo ?? null,
    assignedUserName: filterInfo.assignedUserName ?? filterInfo.AssignedUserName ?? ''
  }
  statistics.alarmSummary = {
    total: alarmSummary.total ?? alarmSummary.Total ?? 0,
    unacknowledged: alarmSummary.unacknowledged ?? alarmSummary.Unacknowledged ?? 0,
    acknowledged: alarmSummary.acknowledged ?? alarmSummary.Acknowledged ?? 0,
    resolved: alarmSummary.resolved ?? alarmSummary.Resolved ?? 0,
    todayCount: alarmSummary.todayCount ?? alarmSummary.TodayCount ?? 0,
    redLevel: alarmSummary.redLevel ?? alarmSummary.RedLevel ?? 0,
    orangeLevel: alarmSummary.orangeLevel ?? alarmSummary.OrangeLevel ?? 0,
    yellowLevel: alarmSummary.yellowLevel ?? alarmSummary.YellowLevel ?? 0
  }
  statistics.taskSummary = {
    total: taskSummary.total ?? taskSummary.Total ?? 0,
    pendingCount: taskSummary.pendingCount ?? taskSummary.PendingCount ?? 0,
    processingCount: taskSummary.processingCount ?? taskSummary.ProcessingCount ?? 0,
    completedCount: taskSummary.completedCount ?? taskSummary.CompletedCount ?? 0,
    overdueCount: taskSummary.overdueCount ?? taskSummary.OverdueCount ?? 0
  }
  statistics.trend = {
    dates: trend.dates ?? trend.Dates ?? [],
    alarmCreatedSeries: trend.alarmCreatedSeries ?? trend.AlarmCreatedSeries ?? [],
    alarmAcknowledgedSeries: trend.alarmAcknowledgedSeries ?? trend.AlarmAcknowledgedSeries ?? [],
    taskCreatedSeries: trend.taskCreatedSeries ?? trend.TaskCreatedSeries ?? [],
    taskCompletedSeries: trend.taskCompletedSeries ?? trend.TaskCompletedSeries ?? []
  }
  statistics.taskByOwner = taskByOwner.map((item) => ({
    assignedTo: item.assignedTo ?? item.AssignedTo ?? null,
    assignedUserName: item.assignedUserName ?? item.AssignedUserName ?? '未分配',
    pendingCount: item.pendingCount ?? item.PendingCount ?? 0,
    processingCount: item.processingCount ?? item.ProcessingCount ?? 0,
    completedCount: item.completedCount ?? item.CompletedCount ?? 0,
    totalCount: item.totalCount ?? item.TotalCount ?? 0
  }))
}

const buildParams = () => {
  if (!filterForm.bridgeId) {
    throw new Error('请先选择桥梁。')
  }

  if (!Array.isArray(filterForm.dateRange) || filterForm.dateRange.length !== 2) {
    throw new Error('请选择有效的时间范围。')
  }

  const [startDate, endDate] = filterForm.dateRange
  if (!startDate || !endDate) {
    throw new Error('请选择有效的时间范围。')
  }

  const params = {
    bridgeId: Number(filterForm.bridgeId),
    startDate,
    endDate
  }

  if (filterForm.assignedTo) {
    params.assignedTo = Number(filterForm.assignedTo)
  }

  return params
}

const loadOwnerOptions = async () => {
  try {
    const res = await request.get('/user')
    if (res.code === 200) {
      ownerOptions.value = (res.data || [])
        .filter((item) => item.isActive !== false)
        .map((item) => ({
          userId: item.userId ?? item.UserId,
          label: item.fullName || item.username || `用户#${item.userId ?? item.UserId}`
        }))
      return
    }
  } catch (error) {
    console.error('加载负责人列表失败:', error)
  }

  ownerOptions.value = []
}

const ensureChart = (chartKey, element) => {
  if (!element) return null
  if (charts[chartKey]) {
    charts[chartKey].dispose()
  }
  charts[chartKey] = echarts.init(element)
  return charts[chartKey]
}

const renderAlarmChart = () => {
  const chart = ensureChart('alarm', alarmChartRef.value)
  if (!chart) return

  chart.setOption({
    tooltip: { trigger: 'axis' },
    legend: { data: ['报警新增', '报警确认'] },
    grid: { left: 36, right: 20, top: 36, bottom: 36 },
    xAxis: { type: 'category', data: statistics.trend.dates },
    yAxis: { type: 'value', minInterval: 1 },
    series: [
      { name: '报警新增', type: 'line', smooth: true, data: statistics.trend.alarmCreatedSeries, color: '#dc2626' },
      { name: '报警确认', type: 'line', smooth: true, data: statistics.trend.alarmAcknowledgedSeries, color: '#2563eb' }
    ]
  })
}

const renderTaskChart = () => {
  const chart = ensureChart('task', taskChartRef.value)
  if (!chart) return

  chart.setOption({
    tooltip: { trigger: 'axis' },
    legend: { data: ['任务创建', '任务完成'] },
    grid: { left: 36, right: 20, top: 36, bottom: 36 },
    xAxis: { type: 'category', data: statistics.trend.dates },
    yAxis: { type: 'value', minInterval: 1 },
    series: [
      { name: '任务创建', type: 'bar', data: statistics.trend.taskCreatedSeries, color: '#7c3aed' },
      { name: '任务完成', type: 'bar', data: statistics.trend.taskCompletedSeries, color: '#059669' }
    ]
  })
}

const renderLinkageChart = () => {
  const chart = ensureChart('linkage', linkageChartRef.value)
  if (!chart) return

  chart.setOption({
    tooltip: { trigger: 'axis' },
    legend: { data: ['报警新增', '任务创建', '任务完成'] },
    grid: { left: 36, right: 20, top: 36, bottom: 36 },
    xAxis: { type: 'category', data: statistics.trend.dates },
    yAxis: { type: 'value', minInterval: 1 },
    series: [
      { name: '报警新增', type: 'line', smooth: true, data: statistics.trend.alarmCreatedSeries, color: '#dc2626' },
      { name: '任务创建', type: 'line', smooth: true, data: statistics.trend.taskCreatedSeries, color: '#7c3aed' },
      { name: '任务完成', type: 'line', smooth: true, data: statistics.trend.taskCompletedSeries, color: '#059669' }
    ]
  })
}

const renderCharts = () => {
  renderAlarmChart()
  renderTaskChart()
  renderLinkageChart()
}

const loadStatistics = async () => {
  loading.value = true
  errorMessage.value = ''

  try {
    const res = await getAlarmTaskStatistics(buildParams())
    if (res.code === 200 && res.data) {
      normalizeStatistics(res.data)
      await nextTick()
      renderCharts()
      return
    }

    resetStatistics()
    errorMessage.value = res.message || '加载联动统计失败'
  } catch (error) {
    resetStatistics()
    errorMessage.value = error?.message || '加载联动统计失败'
    ElMessage.error(errorMessage.value)
  } finally {
    loading.value = false
  }
}

const resetFilters = () => {
  filterForm.bridgeId = bridgeStore.currentBridgeId || bridgeStore.bridgeList[0]?.bridgeId || ''
  filterForm.assignedTo = ''
  datePreset.value = '7d'
  setPresetRange('7d')
  loadStatistics()
}

const handleResize = () => {
  Object.values(charts).forEach((chart) => chart?.resize())
}

watch(
  () => bridgeStore.currentBridgeId,
  (value) => {
    if (value && String(value) !== String(filterForm.bridgeId)) {
      filterForm.bridgeId = value
    }
  }
)

onMounted(async () => {
  if (!bridgeStore.bridgeList.length) {
    await bridgeStore.initBridges()
  }

  filterForm.bridgeId = bridgeStore.currentBridgeId || bridgeStore.bridgeList[0]?.bridgeId || ''
  setPresetRange('7d')
  await loadOwnerOptions()
  await loadStatistics()
  window.addEventListener('resize', handleResize)
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', handleResize)
  Object.values(charts).forEach((chart) => chart?.dispose())
})
</script>

<style scoped>
.alarm-task-statistics-page {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.page-alert {
  margin-bottom: 4px;
}

.summary-card,
.chart-card,
.filter-card,
.table-card {
  border-radius: 8px;
}

.summary-card {
  min-height: 116px;
}

.summary-label {
  color: #6b7280;
  font-size: 14px;
  margin-bottom: 12px;
}

.summary-value {
  font-size: 28px;
  font-weight: 700;
  line-height: 1;
}

.chart-container {
  width: 100%;
  height: 320px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 16px;
}

.card-header h3 {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
}
</style>
