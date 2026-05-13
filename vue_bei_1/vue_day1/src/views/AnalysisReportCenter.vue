<template>
  <div class="analysis-report-page">
    <el-card shadow="hover" class="filter-card">
      <template #header>
        <div class="card-header">
          <div>
            <h3>分析报告管理</h3>
            <p class="header-tip">统一查看当前桥梁下的人工分析记录和 AI 历史分析报告。</p>
          </div>
          <div class="header-actions">
            <el-button :icon="Refresh" :loading="loading" @click="loadReports">刷新</el-button>
          </div>
        </div>
      </template>

      <el-form :inline="true" :model="filterForm">
        <el-form-item label="桥梁">
          <el-select v-model="filterForm.bridgeId" style="width: 220px" clearable placeholder="当前桥梁优先">
            <el-option
              v-for="bridge in bridgeStore.bridgeList"
              :key="bridge.bridgeId"
              :label="bridge.bridgeName"
              :value="bridge.bridgeId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="分析类型">
          <el-select v-model="filterForm.analysisTypeId" style="width: 220px" clearable placeholder="全部分析类型">
            <el-option
              v-for="item in analysisTypeOptions"
              :key="item.analysisTypeId"
              :label="item.typeName"
              :value="item.analysisTypeId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="报告来源">
          <el-select v-model="filterForm.sourceType" style="width: 160px" clearable placeholder="全部来源">
            <el-option label="AI" value="ai" />
            <el-option label="人工/预置" value="manual" />
          </el-select>
        </el-form-item>
        <el-form-item label="日期范围">
          <el-date-picker
            v-model="filterForm.dateRange"
            type="daterange"
            value-format="YYYY-MM-DD"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            style="width: 260px"
          />
        </el-form-item>
        <el-form-item label="创建人">
          <el-input v-model="filterForm.createdByName" placeholder="创建人姓名" clearable style="width: 180px" />
        </el-form-item>
        <el-form-item label="关键词">
          <el-input v-model="filterForm.keyword" placeholder="分析类型/桥梁/详情" clearable style="width: 220px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" :loading="loading" @click="loadReports">查询</el-button>
          <el-button :icon="Refresh" @click="resetFilters">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="hover" class="list-card">
      <template #header>
        <div class="card-header">
          <div>
            <h3>报告列表</h3>
            <p class="header-tip">共 {{ reports.length }} 条</p>
          </div>
        </div>
      </template>

      <el-table :data="reports" v-loading="loading" size="small" empty-text="暂无分析报告">
        <el-table-column prop="analysisTime" label="分析时间" min-width="160">
          <template #default="{ row }">{{ formatDateTime(row.analysisTime) }}</template>
        </el-table-column>
        <el-table-column prop="bridgeName" label="桥梁" min-width="150" />
        <el-table-column prop="analysisTypeName" label="分析类型" min-width="130" />
        <el-table-column label="来源" width="110">
          <template #default="{ row }">
            <el-tag size="small" :type="sourceTagType(row.sourceType)">{{ sourceTypeLabel(row.sourceType) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="风险等级" width="110">
          <template #default="{ row }">
            <el-tag size="small" :type="riskTagType(row.riskLevel)">{{ row.riskLevel || '-' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="healthIndex" label="健康指数" width="100">
          <template #default="{ row }">{{ formatAnalysisScore(row.healthIndex) }}</template>
        </el-table-column>
        <el-table-column prop="createdByName" label="创建人" min-width="120" />
        <el-table-column label="数据范围" min-width="220">
          <template #default="{ row }">{{ formatDateTime(row.startTime) }} 至 {{ formatDateTime(row.endTime) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="260" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" size="small" @click="openDetail(row.analysisId)">详情</el-button>
            <el-button link type="primary" size="small" :disabled="!row.canEdit" @click="openEdit(row.analysisId)">编辑</el-button>
            <el-button link type="success" size="small" @click="handleExport(row.analysisId)">导出</el-button>
            <el-button link type="danger" size="small" :disabled="!row.canDelete" @click="handleDelete(row.analysisId)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-drawer v-model="detailVisible" size="760px" title="报告详情">
      <template v-if="currentReport">
        <div class="detail-top">
          <div>
            <div class="detail-title">{{ currentReport.parsedDetails?.reportTitle || currentReport.analysisTypeName }}</div>
            <div class="detail-subtitle">{{ currentReport.bridgeName }} · {{ formatDateTime(currentReport.analysisTime) }}</div>
          </div>
          <div class="detail-tags">
            <el-tag :type="sourceTagType(currentReport.sourceType)">{{ sourceTypeLabel(currentReport.sourceType) }}</el-tag>
            <el-tag :type="riskTagType(currentReport.riskLevel)">{{ currentReport.riskLevel || '未评级' }}</el-tag>
          </div>
        </div>

        <el-descriptions :column="2" border class="detail-descriptions">
          <el-descriptions-item label="报告编号">{{ currentReport.analysisId }}</el-descriptions-item>
          <el-descriptions-item label="创建人">{{ currentReport.createdByName || '-' }}</el-descriptions-item>
          <el-descriptions-item label="分析类型">{{ currentReport.analysisTypeName }}</el-descriptions-item>
          <el-descriptions-item label="报告来源">{{ sourceTypeLabel(currentReport.sourceType) }}</el-descriptions-item>
          <el-descriptions-item label="分析时间">{{ formatDateTime(currentReport.analysisTime) }}</el-descriptions-item>
          <el-descriptions-item label="数据范围">{{ formatDateTime(currentReport.startTime) }} 至 {{ formatDateTime(currentReport.endTime) }}</el-descriptions-item>
          <el-descriptions-item label="健康指数">{{ formatAnalysisScore(currentReport.healthIndex) }}</el-descriptions-item>
          <el-descriptions-item label="频率评分">{{ formatAnalysisScore(currentReport.frequencyScore) }}</el-descriptions-item>
          <el-descriptions-item label="应变评分">{{ formatAnalysisScore(currentReport.strainScore) }}</el-descriptions-item>
          <el-descriptions-item label="位移评分">{{ formatAnalysisScore(currentReport.displacementScore) }}</el-descriptions-item>
          <el-descriptions-item label="加速度评分">{{ formatAnalysisScore(currentReport.accelerationScore) }}</el-descriptions-item>
          <el-descriptions-item label="交通评分">{{ formatAnalysisScore(currentReport.trafficScore) }}</el-descriptions-item>
        </el-descriptions>

        <div v-if="currentReport.parsedDetails" class="detail-content">
          <DetailSection title="报告摘要" :content="currentReport.parsedDetails.summary" />
          <DetailSection title="总体结论" :content="currentReport.parsedDetails.overallConclusion" />
          <DetailList title="异常发现" :items="currentReport.parsedDetails.abnormalFindings" />
          <DetailList title="趋势分析" :items="currentReport.parsedDetails.trendAnalysis" />
          <DetailList title="传感器洞察" :items="currentReport.parsedDetails.sensorInsights" />
          <DetailList title="运维建议" :items="currentReport.parsedDetails.maintenanceSuggestions" />
          <DetailList title="巡检建议" :items="currentReport.parsedDetails.inspectionSuggestions" />
          <DetailList title="推荐动作" :items="currentReport.parsedDetails.recommendedActions" />

          <div class="detail-section" v-if="currentReport.parsedDetails.actualSensors.length">
            <h4>分析对象与传感器</h4>
            <el-table :data="currentReport.parsedDetails.actualSensors" size="small">
              <el-table-column prop="sensorCode" label="传感器编码" min-width="120" />
              <el-table-column prop="sensorName" label="名称" min-width="140" />
              <el-table-column prop="sensorType" label="类型" min-width="120" />
              <el-table-column prop="location" label="位置" min-width="120" />
            </el-table>
          </div>
        </div>

        <el-collapse>
          <el-collapse-item title="原始详情 JSON" name="raw">
            <pre class="raw-json">{{ currentReport.detailsJson || '-' }}</pre>
          </el-collapse-item>
        </el-collapse>
      </template>
    </el-drawer>

    <el-dialog v-model="editVisible" title="编辑分析记录" width="720px">
      <el-form v-if="editForm" label-width="110px">
        <el-row :gutter="16">
          <el-col :span="12"><el-form-item label="分析类型"><el-select v-model="editForm.analysisTypeId" style="width: 100%"><el-option v-for="item in analysisTypeOptions" :key="item.analysisTypeId" :label="item.typeName" :value="item.analysisTypeId" /></el-select></el-form-item></el-col>
          <el-col :span="12"><el-form-item label="分析时间"><el-date-picker v-model="editForm.analysisTime" type="datetime" value-format="YYYY-MM-DDTHH:mm:ss" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="12"><el-form-item label="开始时间"><el-date-picker v-model="editForm.startTime" type="datetime" value-format="YYYY-MM-DDTHH:mm:ss" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="12"><el-form-item label="结束时间"><el-date-picker v-model="editForm.endTime" type="datetime" value-format="YYYY-MM-DDTHH:mm:ss" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="健康指数"><el-input-number v-model="editForm.healthIndex" :min="0" :max="100" :precision="2" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="频率评分"><el-input-number v-model="editForm.frequencyScore" :min="0" :max="100" :precision="2" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="应变评分"><el-input-number v-model="editForm.strainScore" :min="0" :max="100" :precision="2" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="位移评分"><el-input-number v-model="editForm.displacementScore" :min="0" :max="100" :precision="2" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="加速度评分"><el-input-number v-model="editForm.accelerationScore" :min="0" :max="100" :precision="2" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="风速评分"><el-input-number v-model="editForm.windScore" :min="0" :max="100" :precision="2" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="交通评分"><el-input-number v-model="editForm.trafficScore" :min="0" :max="100" :precision="2" style="width: 100%" /></el-form-item></el-col>
          <el-col :span="24"><el-form-item label="详情说明"><el-input v-model="editForm.detailsJson" type="textarea" :rows="8" /></el-form-item></el-col>
        </el-row>
      </el-form>
      <template #footer>
        <el-button @click="editVisible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="saveEdit">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, onMounted, reactive, ref, defineComponent, h, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Refresh, Search } from '@element-plus/icons-vue'
import { useBridgeStore } from '@/stores/bridge'
import {
  deleteBridgeAnalysis,
  exportBridgeAnalysis,
  getBridgeAnalysisDetail,
  getBridgeAnalysisList,
  getBridgeAnalysisTypes,
  updateBridgeAnalysis
} from '@/api/bridgeAnalysis'
import {
  formatAnalysisScore,
  formatDateTime,
  normalizeAnalysisItem,
  riskTagType,
  sourceTagType,
  sourceTypeLabel
} from '@/utils/analysisReport'

const DetailSection = defineComponent({
  props: { title: String, content: String },
  setup(props) {
    return () => props.content
      ? h('div', { class: 'detail-section' }, [h('h4', props.title), h('p', props.content)])
      : null
  }
})

const DetailList = defineComponent({
  props: { title: String, items: Array },
  setup(props) {
    const list = computed(() => Array.isArray(props.items) ? props.items.filter(Boolean) : [])
    return () => list.value.length
      ? h('div', { class: 'detail-section' }, [h('h4', props.title), h('ul', list.value.map((item) => h('li', item)))])
      : null
  }
})

const bridgeStore = useBridgeStore()
const route = useRoute()
const loading = ref(false)
const saving = ref(false)
const reports = ref([])
const analysisTypeOptions = ref([])
const detailVisible = ref(false)
const editVisible = ref(false)
const currentReport = ref(null)
const editForm = ref(null)

const filterForm = reactive({
  bridgeId: null,
  analysisTypeId: '',
  sourceType: '',
  dateRange: [],
  createdByName: '',
  keyword: ''
})

const creatorKeyword = computed(() => filterForm.createdByName.trim())

const loadTypes = async () => {
  const res = await getBridgeAnalysisTypes()
  if (res.code === 200) {
    analysisTypeOptions.value = res.data || []
  }
}

const buildParams = () => {
  const params = {}
  if (filterForm.bridgeId) params.bridgeId = Number(filterForm.bridgeId)
  if (filterForm.analysisTypeId) params.analysisTypeId = Number(filterForm.analysisTypeId)
  if (filterForm.sourceType) params.sourceType = filterForm.sourceType
  if (filterForm.dateRange?.length === 2) {
    params.startDate = filterForm.dateRange[0]
    params.endDate = filterForm.dateRange[1]
  }
  if (filterForm.keyword) params.keyword = filterForm.keyword.trim()
  return params
}

const loadReports = async () => {
  loading.value = true
  try {
    const res = await getBridgeAnalysisList(buildParams())
    if (res.code !== 200) {
      throw new Error(res.message || '加载分析报告失败')
    }

    let nextReports = (res.data || []).map(normalizeAnalysisItem)
    if (creatorKeyword.value) {
      nextReports = nextReports.filter((item) => String(item.createdByName || '').includes(creatorKeyword.value))
    }
    reports.value = nextReports
  } catch (error) {
    reports.value = []
    ElMessage.error(error?.message || '加载分析报告失败')
  } finally {
    loading.value = false
  }
}

const openDetail = async (analysisId) => {
  const res = await getBridgeAnalysisDetail(analysisId)
  if (res.code !== 200 || !res.data) {
    ElMessage.error(res.message || '加载分析详情失败')
    return
  }

  currentReport.value = normalizeAnalysisItem(res.data)
  detailVisible.value = true
}

const openEdit = async (analysisId) => {
  const res = await getBridgeAnalysisDetail(analysisId)
  if (res.code !== 200 || !res.data) {
    ElMessage.error(res.message || '加载分析详情失败')
    return
  }

  const report = normalizeAnalysisItem(res.data)
  if (!report.canEdit) {
    ElMessage.warning('你没有编辑这条分析记录的权限。')
    return
  }

  editForm.value = {
    analysisId: report.analysisId,
    bridgeId: report.bridgeId,
    analysisTypeId: report.analysisTypeId,
    analysisTime: normalizeDateTimeForEditor(report.analysisTime),
    startTime: normalizeDateTimeForEditor(report.startTime),
    endTime: normalizeDateTimeForEditor(report.endTime),
    healthIndex: report.healthIndex,
    frequencyScore: report.frequencyScore,
    strainScore: report.strainScore,
    displacementScore: report.displacementScore,
    accelerationScore: report.accelerationScore,
    windScore: report.windScore,
    trafficScore: report.trafficScore,
    detailsJson: report.detailsJson || ''
  }
  editVisible.value = true
}

const saveEdit = async () => {
  if (!editForm.value) {
    return
  }

  saving.value = true
  try {
    const payload = {
      bridgeId: Number(editForm.value.bridgeId),
      analysisTypeId: Number(editForm.value.analysisTypeId),
      analysisTime: editForm.value.analysisTime,
      startTime: editForm.value.startTime,
      endTime: editForm.value.endTime,
      healthIndex: editForm.value.healthIndex,
      frequencyScore: editForm.value.frequencyScore,
      strainScore: editForm.value.strainScore,
      displacementScore: editForm.value.displacementScore,
      accelerationScore: editForm.value.accelerationScore,
      windScore: editForm.value.windScore,
      trafficScore: editForm.value.trafficScore,
      detailsJson: editForm.value.detailsJson
    }

    const res = await updateBridgeAnalysis(editForm.value.analysisId, payload)
    if (res.code !== 200) {
      throw new Error(res.message || '保存失败')
    }

    ElMessage.success('分析记录保存成功')
    editVisible.value = false
    await loadReports()
    if (currentReport.value?.analysisId === editForm.value.analysisId) {
      await openDetail(editForm.value.analysisId)
    }
  } catch (error) {
    ElMessage.error(error?.message || '保存失败')
  } finally {
    saving.value = false
  }
}

const handleDelete = async (analysisId) => {
  try {
    await ElMessageBox.confirm('确定删除这条分析记录吗？', '提示', { type: 'warning' })
    const res = await deleteBridgeAnalysis(analysisId)
    if (res.code !== 200) {
      throw new Error(res.message || '删除失败')
    }

    ElMessage.success('分析记录删除成功')
    if (currentReport.value?.analysisId === analysisId) {
      detailVisible.value = false
      currentReport.value = null
    }
    await loadReports()
  } catch (error) {
    if (error !== 'cancel' && error !== 'close') {
      ElMessage.error(error?.message || '删除失败')
    }
  }
}

const handleExport = async (analysisId) => {
  try {
    const blob = await exportBridgeAnalysis(analysisId)
    const file = new Blob([blob], { type: 'text/markdown;charset=utf-8' })
    const link = document.createElement('a')
    link.href = URL.createObjectURL(file)
    link.download = `analysis-report-${analysisId}.md`
    link.click()
    URL.revokeObjectURL(link.href)
    ElMessage.success('导出成功')
  } catch (error) {
    ElMessage.error(error?.message || '导出失败')
  }
}

const resetFilters = () => {
  filterForm.bridgeId = bridgeStore.currentBridgeId || null
  filterForm.analysisTypeId = ''
  filterForm.sourceType = ''
  filterForm.dateRange = []
  filterForm.createdByName = ''
  filterForm.keyword = ''
  loadReports()
}

const normalizeDateTimeForEditor = (value) => {
  if (!value) return ''
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return ''
  const year = date.getFullYear()
  const month = `${date.getMonth() + 1}`.padStart(2, '0')
  const day = `${date.getDate()}`.padStart(2, '0')
  const hours = `${date.getHours()}`.padStart(2, '0')
  const minutes = `${date.getMinutes()}`.padStart(2, '0')
  const seconds = `${date.getSeconds()}`.padStart(2, '0')
  return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}`
}

onMounted(async () => {
  if (!bridgeStore.bridgeList.length) {
    await bridgeStore.initBridges()
  }
  filterForm.bridgeId = Number(route.query.bridgeId || bridgeStore.currentBridgeId || 0) || null
  await loadTypes()
  await loadReports()
  if (route.query.analysisId) {
    await openDetail(Number(route.query.analysisId))
  }
})

watch(
  () => route.query.analysisId,
  async (analysisId) => {
    if (analysisId) {
      await openDetail(Number(analysisId))
    }
  }
)
</script>

<style scoped>
.analysis-report-page {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.filter-card,
.list-card {
  border-radius: 8px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 16px;
}

.card-header h3 {
  margin: 0 0 4px;
  font-size: 18px;
}

.header-tip {
  margin: 0;
  color: #909399;
  font-size: 12px;
}

.detail-top {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 16px;
}

.detail-title {
  font-size: 18px;
  font-weight: 600;
  color: #303133;
}

.detail-subtitle {
  color: #909399;
  margin-top: 6px;
}

.detail-tags {
  display: flex;
  gap: 8px;
  align-items: flex-start;
}

.detail-descriptions {
  margin-bottom: 16px;
}

.detail-content {
  display: flex;
  flex-direction: column;
  gap: 12px;
  margin-bottom: 16px;
}

.detail-section {
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 14px;
}

.detail-section h4 {
  margin: 0 0 8px;
  font-size: 14px;
}

.detail-section p,
.detail-section li {
  line-height: 1.7;
  color: #606266;
}

.detail-section ul {
  margin: 0;
  padding-left: 18px;
}

.raw-json {
  white-space: pre-wrap;
  word-break: break-word;
  margin: 0;
  font-size: 12px;
}
</style>
