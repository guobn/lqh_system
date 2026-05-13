<template>
  <div class="history-analysis">
    <el-card shadow="hover" class="filter-card">
      <template #header>
        <div class="card-header">
          <div>
            <h3>历史分析</h3>
            <p class="header-tip">图表展示限制为 3 个传感器，AI 分析范围独立选择。</p>
          </div>
          <el-button type="primary" :icon="Download" @click="handleExportCsv" :disabled="!hasData">
            导出历史数据
          </el-button>
        </div>
      </template>

      <el-form :model="filterForm" label-position="top" class="filter-form">
        <el-row :gutter="16">
          <el-col :xs="24" :md="10">
            <el-form-item label="图表对比传感器（最多3个）">
              <el-select
                v-model="filterForm.sensorIds"
                multiple
                collapse-tags
                collapse-tags-tooltip
                :max-collapse-tags="2"
                placeholder="请选择传感器"
                style="width: 100%"
                @change="handleSensorChange"
              >
                <el-option-group
                  v-for="group in sensorGroups"
                  :key="group.label"
                  :label="group.label"
                >
                  <el-option
                    v-for="item in group.options"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                    :disabled="filterForm.sensorIds.length >= 3 && !filterForm.sensorIds.includes(item.value)"
                  />
                </el-option-group>
              </el-select>
            </el-form-item>
          </el-col>

          <el-col :xs="24" :md="8">
            <el-form-item label="时间范围">
              <el-radio-group v-model="timeRangeType" size="small" class="time-range-group">
                <el-radio-button label="1h">1小时</el-radio-button>
                <el-radio-button label="24h">24小时</el-radio-button>
                <el-radio-button label="7d">7天</el-radio-button>
                <el-radio-button label="custom">自定义</el-radio-button>
              </el-radio-group>
              <el-date-picker
                v-if="timeRangeType === 'custom'"
                v-model="filterForm.dateRange"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                style="width: 100%; margin-top: 8px"
                :shortcuts="dateShortcuts"
              />
            </el-form-item>
          </el-col>

          <el-col :xs="24" :md="6">
            <el-form-item label="数据类型">
              <el-checkbox-group v-model="filterForm.dataTypes">
                <el-checkbox label="raw">原始值</el-checkbox>
                <el-checkbox label="avg">平均值</el-checkbox>
                <el-checkbox label="max">最大值</el-checkbox>
                <el-checkbox label="min">最小值</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
          </el-col>
        </el-row>

        <div class="filter-actions">
          <el-button type="primary" :icon="Search" @click="handleQuery" :loading="loading">
            查询历史数据
          </el-button>
          <el-button :icon="Refresh" @click="handleReset">重置条件</el-button>
        </div>
      </el-form>
    </el-card>

    <el-card shadow="hover" class="ai-card">
      <template #header>
        <div class="card-header">
          <div>
            <h3>AI 智能分析</h3>
            <p class="header-tip">首次分析结果写入桥梁分析记录，后续追问仅保留当前短时会话。</p>
          </div>
          <div class="ai-header-actions">
            <el-button
              type="primary"
              :loading="aiAnalysisLoading"
              :disabled="!canAnalyzeWithAi"
              @click="handleAnalyzeWithAi"
            >
              生成 AI 分析
            </el-button>
            <el-button
              :loading="aiExportLoading"
              :disabled="!analysisSessionId"
              @click="handleExportAiReport"
            >
              导出 AI 报告
            </el-button>
          </div>
        </div>
      </template>

      <el-row :gutter="16">
        <el-col :xs="24" :lg="8">
          <el-form label-position="top">
            <el-form-item label="AI 分析范围">
              <el-select v-model="aiAnalysisScope" style="width: 100%">
                <el-option label="当前选中传感器" value="selected" />
                <el-option label="当前桥梁同类型全部传感器" value="sameType" />
                <el-option label="当前桥梁全部已加载传感器" value="allBridge" />
              </el-select>
            </el-form-item>
          </el-form>

          <div class="summary-panel">
            <div class="summary-item">
              <span class="label">分析对象</span>
              <span class="value">{{ aiTargetSummaryText }}</span>
            </div>
            <div class="summary-item">
              <span class="label">实际纳入</span>
              <span class="value">{{ aiActualSensorsText }}</span>
            </div>
            <div class="summary-item">
              <span class="label">会话状态</span>
              <span class="value">{{ analysisSessionId ? '已生成' : '未生成' }}</span>
            </div>
            <div class="summary-item" v-if="aiAnalysisRecordId">
              <span class="label">分析记录</span>
              <span class="value">#{{ aiAnalysisRecordId }}</span>
            </div>
          </div>

          <div v-if="aiAnalysisRecordId" class="report-links">
            <el-button size="small" @click="goToAnalysisReportDetail">查看报告详情</el-button>
            <el-button size="small" @click="goToBridgeOverviewAnalysis">打开桥梁详情分析页</el-button>
            <el-button size="small" type="primary" plain @click="goToAnalysisReportCenter">进入报告中心</el-button>
          </div>

          <el-alert
            v-for="notice in aiNotices"
            :key="notice"
            type="info"
            :closable="false"
            show-icon
            class="ai-notice"
            :title="notice"
          />
        </el-col>

        <el-col :xs="24" :lg="16">
          <div v-if="aiAnalysisResult" class="ai-result">
            <div class="result-top">
              <div>
                <div class="result-title">{{ aiAnalysisResult.reportTitle || 'AI 历史分析结果' }}</div>
                <div class="result-subtitle">{{ aiAnalysisResult.summary }}</div>
              </div>
              <el-tag :type="riskTagType(aiAnalysisResult.riskLevel)" effect="dark">
                {{ aiAnalysisResult.riskLevel || '未评级' }}
              </el-tag>
            </div>

            <el-row :gutter="12" class="score-row">
              <el-col :xs="12" :md="8" v-for="score in scoreCards" :key="score.key">
                <div class="score-card">
                  <div class="score-label">{{ score.label }}</div>
                  <div class="score-value">{{ score.value }}</div>
                </div>
              </el-col>
            </el-row>

            <div class="result-section">
              <h4>总体结论</h4>
              <p>{{ aiAnalysisResult.overallConclusion || '暂无' }}</p>
            </div>

            <div class="result-grid">
              <div class="result-section">
                <h4>异常发现</h4>
                <ul>
                  <li v-for="item in aiAnalysisResult.abnormalFindings" :key="item">{{ item }}</li>
                </ul>
              </div>
              <div class="result-section">
                <h4>趋势分析</h4>
                <ul>
                  <li v-for="item in aiAnalysisResult.trendAnalysis" :key="item">{{ item }}</li>
                </ul>
              </div>
              <div class="result-section">
                <h4>传感器洞察</h4>
                <ul>
                  <li v-for="item in aiAnalysisResult.sensorInsights" :key="item">{{ item }}</li>
                </ul>
              </div>
              <div class="result-section">
                <h4>运维建议</h4>
                <ul>
                  <li v-for="item in aiAnalysisResult.maintenanceSuggestions" :key="item">{{ item }}</li>
                </ul>
              </div>
              <div class="result-section">
                <h4>巡检建议</h4>
                <ul>
                  <li v-for="item in aiAnalysisResult.inspectionSuggestions" :key="item">{{ item }}</li>
                </ul>
              </div>
              <div class="result-section">
                <h4>推荐动作</h4>
                <ul>
                  <li v-for="item in aiAnalysisResult.recommendedActions" :key="item">{{ item }}</li>
                </ul>
              </div>
            </div>

            <div class="result-section" v-if="aiAnalysisResult.confidenceNotes">
              <h4>置信说明</h4>
              <p>{{ aiAnalysisResult.confidenceNotes }}</p>
            </div>
          </div>

          <el-empty v-else description="完成一次历史查询后，可对当前结果发起 AI 智能分析。" />
        </el-col>
      </el-row>

      <div class="follow-up-panel" v-if="analysisSessionId">
        <div class="follow-up-title">继续追问</div>
        <div class="chat-list" v-if="aiFollowUpMessages.length > 0">
          <div
            v-for="(message, index) in aiFollowUpMessages"
            :key="`${message.role}-${index}`"
            :class="['chat-item', message.role]"
          >
            <div class="chat-role">{{ message.role === 'user' ? '你' : 'AI' }}</div>
            <div class="chat-content">{{ message.content }}</div>
          </div>
        </div>
        <el-input
          v-model="aiQuestion"
          type="textarea"
          :rows="3"
          placeholder="例如：请解释哪几个传感器风险最高，是否建议创建养护任务？"
        />
        <div class="follow-up-actions">
          <el-button
            type="primary"
            :loading="aiFollowUpLoading"
            :disabled="!aiQuestion.trim()"
            @click="handleFollowUp"
          >
            发送追问
          </el-button>
        </div>
      </div>
    </el-card>

    <el-row :gutter="16" class="stats-row" v-if="hasData">
      <el-col :xs="12" :sm="6" v-for="item in statisticsData" :key="item.label">
        <el-card shadow="hover" class="stat-card">
          <div class="stat-content">
            <div class="stat-label">{{ item.label }}</div>
            <div class="stat-value">{{ item.value }}</div>
            <div class="stat-sub">{{ item.subLabel }}</div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-card shadow="hover" class="chart-card" v-if="hasData">
      <template #header>
        <div class="card-header">
          <div>
            <h3>历史趋势对比</h3>
            <p class="header-tip">{{ selectedSensors.length }} 个图表传感器</p>
          </div>
          <div class="chart-actions">
            <el-radio-group v-model="chartType" size="small">
              <el-radio-button label="line">折线图</el-radio-button>
              <el-radio-button label="bar">柱状图</el-radio-button>
              <el-radio-button label="area">面积图</el-radio-button>
            </el-radio-group>
            <el-checkbox v-model="showThreshold">显示阈值线</el-checkbox>
          </div>
        </div>
      </template>
      <div ref="historyChartRef" class="chart-container"></div>
    </el-card>

    <el-card shadow="hover" class="chart-card" v-if="hasData && hasVibrationSensor">
      <template #header>
        <div class="card-header">
          <div>
            <h3>频谱分析</h3>
            <p class="header-tip">基于当前已选振动类传感器计算近似频谱</p>
          </div>
          <el-radio-group v-model="spectrumType" size="small">
            <el-radio-button label="fft">FFT</el-radio-button>
            <el-radio-button label="psd">PSD</el-radio-button>
          </el-radio-group>
        </div>
      </template>
      <div ref="spectrumChartRef" class="chart-container"></div>
    </el-card>

    <el-card shadow="hover" class="table-card" v-if="hasData">
      <template #header>
        <div class="card-header">
          <div>
            <h3>历史明细</h3>
            <p class="header-tip">共 {{ total }} 个时间点</p>
          </div>
          <el-pagination
            v-model:current-page="currentPage"
            v-model:page-size="pageSize"
            :total="total"
            :page-sizes="[10, 20, 50, 100]"
            layout="sizes, prev, pager, next"
            size="small"
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
          />
        </div>
      </template>

      <el-table
        :data="tableData"
        stripe
        v-loading="loading"
        size="small"
        :row-class-name="getRowClassName"
      >
        <el-table-column type="index" label="#" width="60" align="center" />
        <el-table-column prop="timestamp" label="时间" width="180">
          <template #default="{ row }">{{ formatTime(row.timestamp) }}</template>
        </el-table-column>
        <el-table-column
          v-for="sensor in selectedSensors"
          :key="sensor.sensorId"
          :prop="sensor.sensorId"
          :label="sensor.sensorName"
          min-width="140"
        >
          <template #default="{ row }">
            <span :class="getValueClass(row[sensor.sensorId], sensor.threshold)">
              {{ formatValue(row[sensor.sensorId]) }} {{ sensor.unit }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="100" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" size="small" link @click="handleViewDetail(row)">
              详情
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-empty v-else description="请选择传感器并查询历史数据后查看趋势和 AI 分析。" class="empty-tip">
      <template #image>
        <el-icon :size="64" color="#c0c4cc"><DataLine /></el-icon>
      </template>
    </el-empty>

    <el-dialog v-model="detailDialogVisible" title="历史记录详情" width="720px">
      <el-descriptions :column="2" border v-if="currentDetail">
        <el-descriptions-item label="记录时间" :span="2">
          {{ formatTime(currentDetail.timestamp) }}
        </el-descriptions-item>
        <template v-for="sensor in selectedSensors" :key="sensor.sensorId">
          <el-descriptions-item :label="sensor.sensorName">
            <span :class="getValueClass(currentDetail[sensor.sensorId], sensor.threshold)">
              {{ formatValue(currentDetail[sensor.sensorId]) }} {{ sensor.unit }}
            </span>
          </el-descriptions-item>
          <el-descriptions-item :label="`${sensor.sensorName} 阈值`">
            {{ sensor.threshold ?? '-' }} {{ sensor.unit }}
          </el-descriptions-item>
        </template>
      </el-descriptions>
      <template #footer>
        <el-button @click="detailDialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, nextTick, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import * as echarts from 'echarts'
import { ElMessage } from 'element-plus'
import { Search, Refresh, Download, DataLine } from '@element-plus/icons-vue'
import request from '@/api/request'
import { analyzeHistoryWithAi, exportHistoryAiReport, followUpHistoryAi } from '@/api/historyAi'
import { useBridgeStore } from '@/stores/bridge'
import { useSensorStore } from '@/stores/sensor'

const sensorStore = useSensorStore()
const bridgeStore = useBridgeStore()
const router = useRouter()

const loading = ref(false)
const chartType = ref('line')
const spectrumType = ref('fft')
const showThreshold = ref(true)
const timeRangeType = ref('24h')

const historyChartRef = ref(null)
const spectrumChartRef = ref(null)
let charts = {}
let resizeHandler = null

const filterForm = reactive({
  sensorIds: [],
  dateRange: [],
  dataTypes: ['raw']
})

const currentPage = ref(1)
const pageSize = ref(20)
const total = ref(0)
const tableData = ref([])
const allData = ref([])
const sensorHistoryMap = ref({})

const detailDialogVisible = ref(false)
const currentDetail = ref(null)

const aiAnalysisLoading = ref(false)
const aiAnalysisScope = ref('sameType')
const aiTargetSensorIds = ref([])
const analysisSessionId = ref('')
const aiAnalysisResult = ref(null)
const aiFollowUpMessages = ref([])
const aiAnalysisRecordId = ref(null)
const aiExportLoading = ref(false)
const aiFollowUpLoading = ref(false)
const aiQuestion = ref('')
const aiActualSensors = ref([])
const aiNotices = ref([])

const hasData = computed(() => allData.value.length > 0)

const selectedSensors = computed(() => {
  return sensorStore.sensorList.filter((item) => filterForm.sensorIds.includes(item.sensorId))
})

const hasVibrationSensor = computed(() => {
  return selectedSensors.value.some((item) =>
    ['Vibration', 'Acceleration', 'Displacement', 'Strain'].includes(item.sensorType)
  )
})

const sensorGroups = computed(() => {
  const groups = [
    {
      label: '环境传感器',
      types: ['Temperature', 'Humidity', 'WindSpeed', 'WindDirection', 'AirPressure', 'Rainfall']
    },
    {
      label: '振动与结构传感器',
      types: ['Vibration', 'Acceleration', 'Displacement', 'Strain']
    },
    {
      label: '交通传感器',
      types: ['Traffic', 'TrafficFlow', 'VehicleSpeed', 'TrafficIntensity']
    }
  ]

  return groups
    .map((group) => ({
      label: group.label,
      options: sensorStore.sensorList
        .filter((sensor) => group.types.includes(sensor.sensorType))
        .map((sensor) => ({
          value: sensor.sensorId,
          label: `${sensor.sensorName}${sensor.location ? ` (${sensor.location})` : ''}`
        }))
    }))
    .filter((group) => group.options.length > 0)
})

const statisticsData = computed(() => {
  if (!hasData.value || selectedSensors.value.length === 0) {
    return []
  }

  const sensor = selectedSensors.value[0]
  const values = (sensorHistoryMap.value[sensor.sensorId] || [])
    .map((item) => item.value)
    .filter((item) => item !== undefined && item !== null)

  if (values.length === 0) {
    return []
  }

  const average = values.reduce((sum, item) => sum + item, 0) / values.length
  const max = Math.max(...values)
  const min = Math.min(...values)
  const threshold = Number(sensor.threshold || 0)
  const alarmCount = threshold > 0
    ? values.filter((item) => Math.abs(item) >= threshold * 0.85).length
    : 0

  return [
    { label: '平均值', value: average.toFixed(2), subLabel: sensor.unit || '-' },
    { label: '最大值', value: max.toFixed(2), subLabel: sensor.unit || '-' },
    { label: '最小值', value: min.toFixed(2), subLabel: sensor.unit || '-' },
    { label: '预警点数', value: String(alarmCount), subLabel: `共 ${values.length} 条` }
  ]
})

const canAnalyzeWithAi = computed(() => {
  return hasData.value && selectedSensors.value.length > 0 && !!bridgeStore.currentBridgeId
})

const aiTargetSummaryText = computed(() => {
  const sensors = resolveAiTargetSensors()
  if (sensors.length === 0) {
    return '未选择'
  }

  return `${sensors.length} 个：${sensors.slice(0, 4).map((item) => item.sensorCode).join('，')}${sensors.length > 4 ? '...' : ''}`
})

const aiActualSensorsText = computed(() => {
  if (aiActualSensors.value.length === 0) {
    return '尚未生成'
  }

  return `${aiActualSensors.value.length} 个：${aiActualSensors.value
    .slice(0, 4)
    .map((item) => item.sensorCode)
    .join('，')}${aiActualSensors.value.length > 4 ? '...' : ''}`
})

const scoreCards = computed(() => {
  const scores = aiAnalysisResult.value?.scores || {}
  return [
    { key: 'healthIndex', label: '健康指数', value: formatScore(scores.healthIndex) },
    { key: 'frequencyScore', label: '频率评分', value: formatScore(scores.frequencyScore) },
    { key: 'strainScore', label: '应变评分', value: formatScore(scores.strainScore) },
    { key: 'displacementScore', label: '位移评分', value: formatScore(scores.displacementScore) },
    { key: 'accelerationScore', label: '加速度评分', value: formatScore(scores.accelerationScore) },
    { key: 'windScore', label: '风荷载评分', value: formatScore(scores.windScore) },
    { key: 'trafficScore', label: '交通评分', value: formatScore(scores.trafficScore) }
  ]
})

const dateShortcuts = [
  { text: '最近1小时', value: () => [new Date(Date.now() - 3600000), new Date()] },
  { text: '最近24小时', value: () => [new Date(Date.now() - 24 * 3600000), new Date()] },
  { text: '最近7天', value: () => [new Date(Date.now() - 7 * 24 * 3600000), new Date()] }
]

const applyDefaultDateRange = (value) => {
  const now = new Date()
  if (value === '1h') {
    filterForm.dateRange = [new Date(now.getTime() - 3600000), now]
  } else if (value === '24h') {
    filterForm.dateRange = [new Date(now.getTime() - 24 * 3600000), now]
  } else if (value === '7d') {
    filterForm.dateRange = [new Date(now.getTime() - 7 * 24 * 3600000), now]
  } else {
    filterForm.dateRange = [new Date(now.getTime() - 24 * 3600000), now]
  }
}

watch(timeRangeType, (value) => {
  applyDefaultDateRange(value)
})

watch([chartType, showThreshold], () => {
  updateHistoryChart()
})

watch(spectrumType, () => {
  updateSpectrumChart()
})

watch(
  () => bridgeStore.currentBridgeId,
  async (bridgeId) => {
    if (!bridgeId) {
      return
    }

    await sensorStore.loadSensors(bridgeId)
    resetAnalysisSession()
    handleReset(false)
  }
)

const initCharts = () => {
  nextTick(() => {
    if (historyChartRef.value) {
      charts.history?.dispose?.()
      charts.history = echarts.init(historyChartRef.value)
    }

    if (spectrumChartRef.value) {
      charts.spectrum?.dispose?.()
      charts.spectrum = echarts.init(spectrumChartRef.value)
    }
  })
}

const updateHistoryChart = () => {
  if (!charts.history || !hasData.value) {
    return
  }

  const colors = ['#409eff', '#67c23a', '#e6a23c', '#f56c6c', '#9254de']
  const series = selectedSensors.value.map((sensor, index) => ({
    name: sensor.sensorCode,
    type: chartType.value === 'area' ? 'line' : chartType.value,
    smooth: true,
    showSymbol: false,
    lineStyle: { width: 2, color: colors[index % colors.length] },
    itemStyle: { color: colors[index % colors.length] },
    areaStyle: chartType.value === 'area'
      ? {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: `${colors[index % colors.length]}55` },
            { offset: 1, color: `${colors[index % colors.length]}08` }
          ])
        }
      : undefined,
    data: (sensorHistoryMap.value[sensor.sensorId] || []).map((item) => [item.timestamp, item.value]),
    markLine: showThreshold.value && sensor.threshold
      ? {
          silent: true,
          lineStyle: { type: 'dashed', color: colors[index % colors.length] },
          data: [{ yAxis: Number(sensor.threshold), name: `${sensor.sensorCode} 阈值` }]
        }
      : undefined
  }))

  charts.history.setOption(
    {
      tooltip: { trigger: 'axis', axisPointer: { type: 'cross' } },
      legend: { bottom: 0, data: selectedSensors.value.map((item) => item.sensorCode) },
      grid: { left: '4%', right: '4%', top: '8%', bottom: '18%', containLabel: true },
      xAxis: { type: 'time', name: '时间' },
      yAxis: { type: 'value', name: '数值', scale: true },
      dataZoom: [
        { type: 'inside', start: 0, end: 100 },
        { type: 'slider', start: 0, end: 100, bottom: 40 }
      ],
      series
    },
    true
  )
}

const updateSpectrumChart = () => {
  if (!charts.spectrum || !hasData.value) {
    return
  }

  const sensor = selectedSensors.value.find((item) =>
    ['Vibration', 'Acceleration'].includes(item.sensorType)
  )

  if (!sensor) {
    charts.spectrum.clear()
    return
  }

  const values = (sensorHistoryMap.value[sensor.sensorId] || [])
    .map((item) => Number(item.value || 0))
    .filter((item) => Number.isFinite(item))

  if (values.length < 8) {
    charts.spectrum.clear()
    return
  }

  const average = values.reduce((sum, item) => sum + item, 0) / values.length
  const sample = values.slice(-Math.min(values.length, 64)).map((item) => item - average)
  const binCount = Math.min(24, Math.floor(sample.length / 2))
  const sampleIntervalSeconds = resolveSampleIntervalSeconds(sensorHistoryMap.value[sensor.sensorId] || [])
  const xAxisData = []
  const spectrumData = []

  for (let k = 1; k <= binCount; k += 1) {
    let real = 0
    let imag = 0
    for (let n = 0; n < sample.length; n += 1) {
      const angle = (2 * Math.PI * k * n) / sample.length
      real += sample[n] * Math.cos(angle)
      imag -= sample[n] * Math.sin(angle)
    }

    const magnitude = Math.sqrt(real * real + imag * imag) / sample.length
    xAxisData.push((k / (sample.length * sampleIntervalSeconds)).toFixed(2))
    spectrumData.push(Number(magnitude.toFixed(4)))
  }

  charts.spectrum.setOption(
    {
      tooltip: { trigger: 'axis' },
      grid: { left: '4%', right: '4%', top: '8%', bottom: '8%', containLabel: true },
      xAxis: { type: 'category', name: '频率 (Hz)', data: xAxisData },
      yAxis: { type: 'value', name: spectrumType.value === 'fft' ? '幅值' : 'PSD', min: 0 },
      series: [
        {
          type: 'bar',
          data: spectrumData,
          itemStyle: {
            color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
              { offset: 0, color: '#36cfc9' },
              { offset: 1, color: '#409eff' }
            ])
          }
        }
      ]
    },
    true
  )
}

const handleSensorChange = (values) => {
  if (values.length > 3) {
    ElMessage.warning('图表最多只能对比 3 个传感器。')
    filterForm.sensorIds = values.slice(0, 3)
  }

  resetAnalysisSession()
}

const handleQuery = async () => {
  if (filterForm.sensorIds.length === 0) {
    ElMessage.warning('请至少选择一个传感器。')
    return
  }

  if (!filterForm.dateRange || filterForm.dateRange.length !== 2) {
    ElMessage.warning('请选择时间范围。')
    return
  }

  loading.value = true
  resetAnalysisSession()

  try {
    const startTime = new Date(filterForm.dateRange[0]).toISOString()
    const endTime = new Date(filterForm.dateRange[1]).toISOString()
    const responses = await Promise.all(
      selectedSensors.value.map((sensor) =>
        request
          .get(`/sensordata/history/${sensor.sensorId}`, { params: { startTime, endTime } })
          .then((res) => ({ sensor, records: res.data || [] }))
      )
    )

    const nextSensorHistoryMap = {}
    const rowMap = new Map()

    responses.forEach(({ sensor, records }) => {
      const normalized = records
        .map((record) => {
          const timestamp = record.recordTime || record.RecordTime
          const value = extractSensorValue(record, sensor.sensorType)
          if (!timestamp || value === null || value === undefined || Number.isNaN(Number(value))) {
            return null
          }

          return {
            timestamp,
            value: Number(value),
            status: record.status || record.Status || ''
          }
        })
        .filter(Boolean)
        .sort((a, b) => new Date(a.timestamp) - new Date(b.timestamp))

      nextSensorHistoryMap[sensor.sensorId] = normalized

      normalized.forEach((item) => {
        const row = rowMap.get(item.timestamp) || { timestamp: item.timestamp }
        row[sensor.sensorId] = item.value
        rowMap.set(item.timestamp, row)
      })
    })

    sensorHistoryMap.value = nextSensorHistoryMap
    allData.value = Array.from(rowMap.values()).sort((a, b) => new Date(a.timestamp) - new Date(b.timestamp))
    currentPage.value = 1
    total.value = allData.value.length
    updateTableData()

    await nextTick()
    initCharts()
    updateHistoryChart()
    updateSpectrumChart()

    if (total.value === 0) {
      ElMessage.warning('当前条件下没有查询到数据库中的历史数据。')
      return
    }

    ElMessage.success(`查询完成，共 ${total.value} 个时间点。`)
  } catch (error) {
    console.error('查询历史数据失败:', error)
    ElMessage.error(error?.message || '查询历史数据失败。')
  } finally {
    loading.value = false
  }
}

const handleAnalyzeWithAi = async () => {
  if (!canAnalyzeWithAi.value) {
    ElMessage.warning('请先完成历史数据查询。')
    return
  }

  const targetSensors = resolveAiTargetSensors()
  if (targetSensors.length === 0) {
    ElMessage.warning('当前 AI 分析范围下没有可分析的传感器。')
    return
  }

  aiAnalysisLoading.value = true
  aiTargetSensorIds.value = targetSensors.map((item) => Number(item.sensorId))

  try {
    const payload = {
      bridgeId: Number(bridgeStore.currentBridgeId),
      sensorIds: selectedSensors.value.map((item) => Number(item.sensorId)),
      startTime: new Date(filterForm.dateRange[0]).toISOString(),
      endTime: new Date(filterForm.dateRange[1]).toISOString(),
      analysisScope: aiAnalysisScope.value
    }

    const res = await analyzeHistoryWithAi(payload)
    if (res.code !== 200 || !res.data) {
      throw new Error(res.message || 'AI 分析失败')
    }

    analysisSessionId.value = res.data.sessionId
    aiAnalysisResult.value = res.data.result
    aiFollowUpMessages.value = []
    aiAnalysisRecordId.value = res.data.analysisRecordId
    aiActualSensors.value = res.data.actualSensors || []
    aiNotices.value = res.data.notices || []
    aiQuestion.value = ''

    ElMessage.success('AI 分析已生成，并写入桥梁分析记录。')
  } catch (error) {
    console.error('AI 分析失败:', error)
    ElMessage.error(error?.message || 'AI 分析失败。')
  } finally {
    aiAnalysisLoading.value = false
  }
}

const handleFollowUp = async () => {
  if (!analysisSessionId.value || !aiQuestion.value.trim()) {
    return
  }

  aiFollowUpLoading.value = true
  try {
    const res = await followUpHistoryAi({
      sessionId: analysisSessionId.value,
      question: aiQuestion.value.trim()
    })

    if (res.code !== 200 || !res.data) {
      throw new Error(res.message || '追问失败')
    }

    aiFollowUpMessages.value = res.data.messages || []
    aiQuestion.value = ''
  } catch (error) {
    console.error('AI 追问失败:', error)
    ElMessage.error(error?.message || 'AI 追问失败。')
  } finally {
    aiFollowUpLoading.value = false
  }
}

const handleExportAiReport = async () => {
  if (!analysisSessionId.value) {
    ElMessage.warning('请先生成 AI 分析。')
    return
  }

  aiExportLoading.value = true
  try {
    const blob = await exportHistoryAiReport(analysisSessionId.value)
    const file = new Blob([blob], { type: 'text/markdown;charset=utf-8' })
    const link = document.createElement('a')
    link.href = URL.createObjectURL(file)
    link.download = `history-ai-${analysisSessionId.value}.md`
    link.click()
    URL.revokeObjectURL(link.href)
    ElMessage.success('AI 报告导出成功。')
  } catch (error) {
    console.error('导出 AI 报告失败:', error)
    ElMessage.error(error?.message || '导出 AI 报告失败。')
  } finally {
    aiExportLoading.value = false
  }
}

const goToAnalysisReportDetail = () => {
  if (!aiAnalysisRecordId.value) {
    return
  }

  router.push({ name: 'AnalysisReportCenter', query: { analysisId: String(aiAnalysisRecordId.value) } })
}

const goToBridgeOverviewAnalysis = () => {
  router.push({
    name: 'BridgeOverview',
    query: {
      bridgeId: String(bridgeStore.currentBridgeId || ''),
      tab: 'analysis',
      analysisId: String(aiAnalysisRecordId.value || '')
    }
  })
}

const goToAnalysisReportCenter = () => {
  router.push({
    name: 'AnalysisReportCenter',
    query: {
      bridgeId: String(bridgeStore.currentBridgeId || ''),
      analysisId: String(aiAnalysisRecordId.value || '')
    }
  })
}

const updateTableData = () => {
  const start = (currentPage.value - 1) * pageSize.value
  const end = start + pageSize.value
  tableData.value = allData.value.slice(start, end)
}

const handleReset = (resetSensors = true) => {
  if (resetSensors) {
    filterForm.sensorIds = []
  }
  filterForm.dataTypes = ['raw']
  timeRangeType.value = '24h'
  applyDefaultDateRange(timeRangeType.value)
  allData.value = []
  tableData.value = []
  sensorHistoryMap.value = {}
  total.value = 0
  resetAnalysisSession()

  Object.values(charts).forEach((chart) => chart?.clear?.())
}

const handleExportCsv = () => {
  if (!hasData.value) {
    ElMessage.warning('暂无历史数据可导出。')
    return
  }

  const headers = ['时间', ...selectedSensors.value.map((item) => item.sensorName)]
  const rows = allData.value.map((row) => [
    formatTime(row.timestamp),
    ...selectedSensors.value.map((sensor) => formatValue(row[sensor.sensorId]))
  ])
  const csvContent = [headers.join(','), ...rows.map((item) => item.join(','))].join('\n')
  const blob = new Blob(['\ufeff' + csvContent], { type: 'text/csv;charset=utf-8;' })
  const link = document.createElement('a')
  link.href = URL.createObjectURL(blob)
  link.download = `${bridgeStore.currentBridge?.bridgeName || 'bridge'}_history_${new Date().toISOString().slice(0, 10)}.csv`
  link.click()
  URL.revokeObjectURL(link.href)
}

const handleViewDetail = (row) => {
  currentDetail.value = row
  detailDialogVisible.value = true
}

const handleSizeChange = (size) => {
  pageSize.value = size
  currentPage.value = 1
  updateTableData()
}

const handleCurrentChange = (page) => {
  currentPage.value = page
  updateTableData()
}

const getRowClassName = ({ row }) => {
  const hasAlarm = selectedSensors.value.some((sensor) => {
    const value = row[sensor.sensorId]
    if (value === undefined || value === null || !sensor.threshold) {
      return false
    }

    const comparable = shouldUseAbsoluteThreshold(sensor.sensorType) ? Math.abs(value) : value
    return comparable >= Number(sensor.threshold) * 0.85
  })

  return hasAlarm ? 'alarm-row' : ''
}

const getValueClass = (value, threshold) => {
  if (value === undefined || value === null || !threshold) {
    return 'normal'
  }

  const ratio = Math.abs(Number(value)) / Number(threshold)
  if (ratio >= 0.85) {
    return 'danger'
  }
  if (ratio >= 0.6) {
    return 'warning'
  }
  return 'normal'
}

const formatValue = (value) => {
  if (value === undefined || value === null || Number.isNaN(Number(value))) {
    return '-'
  }
  return Number(value).toFixed(2)
}

const formatTime = (timestamp) => {
  if (!timestamp) {
    return '-'
  }

  const date = new Date(timestamp)
  if (Number.isNaN(date.getTime())) {
    return String(timestamp)
  }

  const yyyy = date.getFullYear()
  const mm = String(date.getMonth() + 1).padStart(2, '0')
  const dd = String(date.getDate()).padStart(2, '0')
  const hh = String(date.getHours()).padStart(2, '0')
  const mi = String(date.getMinutes()).padStart(2, '0')
  const ss = String(date.getSeconds()).padStart(2, '0')
  return `${yyyy}-${mm}-${dd} ${hh}:${mi}:${ss}`
}

const formatScore = (value) => {
  return value === undefined || value === null || Number.isNaN(Number(value))
    ? '-'
    : Number(value).toFixed(1)
}

const riskTagType = (riskLevel) => {
  const value = String(riskLevel || '').toLowerCase()
  if (value.includes('高') || value.includes('high')) return 'danger'
  if (value.includes('中') || value.includes('medium')) return 'warning'
  if (value.includes('低') || value.includes('low')) return 'success'
  return 'info'
}

const extractSensorValue = (record, sensorType) => {
  switch (sensorType) {
    case 'Temperature':
    case 'Humidity':
    case 'WindSpeed':
    case 'AirPressure':
    case 'Rainfall':
    case 'VehicleSpeed':
      return record.valueFloat1 ?? record.ValueFloat1
    case 'WindDirection':
      return record.valueFloat2 ?? record.ValueFloat2 ?? record.valueFloat1 ?? record.ValueFloat1
    case 'Vibration':
    case 'Acceleration':
      return record.valueFloat1 ?? record.ValueFloat1
    case 'Displacement':
      return record.valueFloat5 ?? record.ValueFloat5 ?? record.valueFloat1 ?? record.ValueFloat1
    case 'Strain':
      return record.valueFloat6 ?? record.ValueFloat6 ?? record.valueFloat1 ?? record.ValueFloat1
    case 'Traffic':
    case 'TrafficFlow':
      return record.valueInt1 ?? record.ValueInt1 ?? record.valueFloat1 ?? record.ValueFloat1
    case 'TrafficIntensity':
      return record.valueFloat2 ?? record.ValueFloat2 ?? record.valueInt1 ?? record.ValueInt1 ?? record.valueFloat1 ?? record.ValueFloat1
    default:
      return (
        record.valueFloat1 ?? record.ValueFloat1 ??
        record.valueFloat2 ?? record.ValueFloat2 ??
        record.valueInt1 ?? record.ValueInt1 ??
        record.valueFloat5 ?? record.ValueFloat5 ??
        record.valueFloat6 ?? record.ValueFloat6
      )
  }
}

const shouldUseAbsoluteThreshold = (sensorType) => {
  return ['Vibration', 'Acceleration', 'Displacement', 'Strain'].includes(sensorType)
}

const resolveSampleIntervalSeconds = (historyList) => {
  if (!historyList || historyList.length < 2) {
    return 60
  }

  const times = historyList
    .map((item) => new Date(item.timestamp).getTime())
    .filter((item) => Number.isFinite(item))
    .sort((a, b) => a - b)

  if (times.length < 2) {
    return 60
  }

  const deltas = []
  for (let i = 1; i < times.length; i += 1) {
    const delta = (times[i] - times[i - 1]) / 1000
    if (delta > 0) {
      deltas.push(delta)
    }
  }

  if (deltas.length === 0) {
    return 60
  }

  return Math.max(1, deltas[Math.floor(deltas.length / 2)])
}

const resolveAiTargetSensors = () => {
  if (selectedSensors.value.length === 0) {
    return []
  }

  if (aiAnalysisScope.value === 'selected') {
    return selectedSensors.value
  }

  if (aiAnalysisScope.value === 'allBridge') {
    return sensorStore.sensorList
  }

  const types = [...new Set(selectedSensors.value.map((item) => item.sensorType).filter(Boolean))]
  return sensorStore.sensorList.filter((item) => types.includes(item.sensorType))
}

const resetAnalysisSession = () => {
  analysisSessionId.value = ''
  aiAnalysisResult.value = null
  aiFollowUpMessages.value = []
  aiAnalysisRecordId.value = null
  aiQuestion.value = ''
  aiActualSensors.value = []
  aiNotices.value = []
  aiTargetSensorIds.value = []
}

onMounted(async () => {
  if (bridgeStore.currentBridgeId) {
    await sensorStore.loadSensors(bridgeStore.currentBridgeId)
  }

  applyDefaultDateRange(timeRangeType.value)

  resizeHandler = () => {
    Object.values(charts).forEach((chart) => chart?.resize?.())
  }
  window.addEventListener('resize', resizeHandler)
})

onUnmounted(() => {
  if (resizeHandler) {
    window.removeEventListener('resize', resizeHandler)
  }
  Object.values(charts).forEach((chart) => chart?.dispose?.())
})
</script>

<style scoped>
.history-analysis {
  padding-bottom: 20px;
}

.filter-card,
.ai-card,
.chart-card,
.table-card {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.card-header h3 {
  margin: 0 0 4px;
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

.header-tip {
  margin: 0;
  color: #909399;
  font-size: 12px;
}

.filter-actions,
.follow-up-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.time-range-group {
  display: flex;
  flex-wrap: wrap;
}

.ai-header-actions,
.chart-actions {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
}

.summary-panel {
  background: #f7f9fc;
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 14px;
}

.summary-item {
  display: flex;
  justify-content: space-between;
  gap: 12px;
  font-size: 13px;
  line-height: 1.7;
}

.summary-item .label {
  color: #606266;
}

.summary-item .value {
  color: #303133;
  text-align: right;
}

.ai-notice {
  margin-top: 12px;
}

.report-links {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 12px;
}

.ai-result {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.result-top {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 16px;
}

.result-title {
  font-size: 18px;
  font-weight: 600;
  color: #303133;
}

.result-subtitle {
  margin-top: 6px;
  color: #606266;
  line-height: 1.6;
}

.score-row {
  margin-top: 4px;
}

.score-card {
  background: #f7f9fc;
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 12px;
}

.score-label {
  color: #909399;
  font-size: 12px;
  margin-bottom: 6px;
}

.score-value {
  color: #303133;
  font-size: 20px;
  font-weight: 600;
}

.result-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
  gap: 12px;
}

.result-section {
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 14px;
}

.result-section h4 {
  margin: 0 0 10px;
  font-size: 14px;
  color: #303133;
}

.result-section p,
.result-section li {
  color: #606266;
  line-height: 1.7;
}

.result-section ul {
  margin: 0;
  padding-left: 18px;
}

.follow-up-panel {
  margin-top: 20px;
  border-top: 1px solid #ebeef5;
  padding-top: 20px;
}

.follow-up-title {
  margin-bottom: 12px;
  font-size: 15px;
  font-weight: 600;
  color: #303133;
}

.chat-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
  margin-bottom: 12px;
}

.chat-item {
  border-radius: 8px;
  padding: 12px;
  border: 1px solid #ebeef5;
}

.chat-item.user {
  background: #f0f9ff;
}

.chat-item.assistant {
  background: #fafafa;
}

.chat-role {
  font-size: 12px;
  color: #909399;
  margin-bottom: 6px;
}

.chat-content {
  white-space: pre-wrap;
  line-height: 1.7;
  color: #303133;
}

.stats-row {
  margin-bottom: 20px;
}

.stat-card {
  height: 100%;
}

.stat-content {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.stat-label {
  color: #909399;
  font-size: 12px;
}

.stat-value {
  color: #303133;
  font-size: 24px;
  font-weight: 600;
}

.stat-sub {
  color: #606266;
  font-size: 12px;
}

.chart-container {
  width: 100%;
  height: 360px;
}

.empty-tip {
  padding: 60px 0;
  background: #fff;
  border-radius: 8px;
}

.normal {
  color: #67c23a;
}

.warning {
  color: #e6a23c;
}

.danger {
  color: #f56c6c;
  font-weight: 600;
}

:deep(.alarm-row) {
  background-color: #fff7f7 !important;
}

:deep(.alarm-row:hover > td) {
  background-color: #fde2e2 !important;
}

@media (max-width: 992px) {
  .card-header,
  .result-top {
    flex-direction: column;
    align-items: stretch;
  }

  .filter-actions,
  .follow-up-actions {
    justify-content: flex-start;
  }
}
</style>
