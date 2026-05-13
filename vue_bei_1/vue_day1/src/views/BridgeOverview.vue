<template>
  <div class="bridge-overview-page">
    <el-alert
      v-if="errorMessage"
      :title="errorMessage"
      type="error"
      :closable="false"
      class="page-alert"
    />

    <el-tabs v-model="activeTab" class="overview-tabs">
      <el-tab-pane label="总览" name="overview">
        <el-card shadow="hover" class="section-card">
          <template #header>
            <div class="card-header">
              <div>
                <h3>桥梁基础信息</h3>
                <p class="sub-text">按桥梁维度汇总当前监测、报警、任务、维修和分析数据</p>
              </div>
              <el-button :icon="Refresh" :loading="loadingOverview" @click="loadOverview">刷新</el-button>
            </div>
          </template>

          <el-skeleton :loading="loadingOverview" animated :rows="4">
            <template #default>
              <el-descriptions v-if="overview.bridgeInfo.bridgeId" :column="2" border>
                <el-descriptions-item label="桥梁编号">{{ overview.bridgeInfo.bridgeId }}</el-descriptions-item>
                <el-descriptions-item label="桥梁名称">{{ overview.bridgeInfo.bridgeName || '-' }}</el-descriptions-item>
                <el-descriptions-item label="桥梁位置">{{ overview.bridgeInfo.location || '-' }}</el-descriptions-item>
                <el-descriptions-item label="桥梁类型">{{ overview.bridgeInfo.bridgeType || '-' }}</el-descriptions-item>
                <el-descriptions-item label="建成年份">{{ overview.bridgeInfo.constructionYear || '-' }}</el-descriptions-item>
                <el-descriptions-item label="最近采集时间">{{ formatTime(overview.sensorSummary.latestRecordTime) }}</el-descriptions-item>
                <el-descriptions-item label="桥梁长度">{{ formatMeasure(overview.bridgeInfo.length, 'm') }}</el-descriptions-item>
                <el-descriptions-item label="桥梁宽度">{{ formatMeasure(overview.bridgeInfo.width, 'm') }}</el-descriptions-item>
                <el-descriptions-item label="桥梁说明" :span="2">{{ overview.bridgeInfo.description || '-' }}</el-descriptions-item>
              </el-descriptions>
              <el-empty v-else description="暂无桥梁数据" />
            </template>
          </el-skeleton>
        </el-card>

        <el-row :gutter="16" class="summary-row">
          <el-col :xs="24" :sm="12" :lg="6">
            <el-card shadow="hover" class="summary-card">
              <div class="summary-title">传感器</div>
              <div class="summary-value">{{ overview.sensorSummary.totalSensors }}</div>
              <div class="summary-meta">
                在线 {{ overview.sensorSummary.onlineSensors }} / 故障 {{ overview.sensorSummary.faultSensors }}
              </div>
            </el-card>
          </el-col>
          <el-col :xs="24" :sm="12" :lg="6">
            <el-card shadow="hover" class="summary-card">
              <div class="summary-title">报警</div>
              <div class="summary-value danger-text">{{ overview.alarmSummary.todayAlarmCount }}</div>
              <div class="summary-meta">未确认 {{ overview.alarmSummary.unacknowledgedCount }}</div>
            </el-card>
          </el-col>
          <el-col :xs="24" :sm="12" :lg="6">
            <el-card shadow="hover" class="summary-card">
              <div class="summary-title">任务</div>
              <div class="summary-value warning-text">
                {{ overview.taskSummary.pendingTaskCount + overview.taskSummary.processingTaskCount }}
              </div>
              <div class="summary-meta">
                待处理 {{ overview.taskSummary.pendingTaskCount }} / 处理中 {{ overview.taskSummary.processingTaskCount }}
              </div>
            </el-card>
          </el-col>
          <el-col :xs="24" :sm="12" :lg="6">
            <el-card shadow="hover" class="summary-card">
              <div class="summary-title">分析</div>
              <div class="summary-value success-text">{{ overview.analysisAndMaintenance.latestAnalysis?.healthIndex ?? '-' }}</div>
              <div class="summary-meta">
                最近分析 {{ formatTime(overview.analysisAndMaintenance.latestAnalysis?.analysisTime) }}
              </div>
            </el-card>
          </el-col>
        </el-row>

        <el-row :gutter="16" class="tables-row">
          <el-col :xs="24" :lg="8">
            <el-card shadow="hover" class="section-card">
              <template #header>
                <div class="mini-header">
                  <span>最近报警</span>
                  <el-tag size="small">{{ overview.alarmSummary.latestAlarms.length }}</el-tag>
                </div>
              </template>
              <el-table :data="overview.alarmSummary.latestAlarms" size="small" empty-text="暂无报警数据">
                <el-table-column prop="alarmTime" label="时间" min-width="120">
                  <template #default="{ row }">{{ formatTime(row.alarmTime) }}</template>
                </el-table-column>
                <el-table-column prop="alarmType" label="类型" min-width="90" />
                <el-table-column prop="alarmLevel" label="等级" width="80" />
                <el-table-column prop="isAcknowledged" label="状态" width="90">
                  <template #default="{ row }">
                    <el-tag :type="row.isAcknowledged ? 'success' : 'danger'" size="small">
                      {{ row.isAcknowledged ? '已确认' : '未确认' }}
                    </el-tag>
                  </template>
                </el-table-column>
              </el-table>
            </el-card>
          </el-col>

          <el-col :xs="24" :lg="8">
            <el-card shadow="hover" class="section-card">
              <template #header>
                <div class="mini-header">
                  <span>当前待处理任务</span>
                  <el-tag size="small">{{ overview.taskSummary.pendingTasks.length }}</el-tag>
                </div>
              </template>
              <el-table :data="overview.taskSummary.pendingTasks" size="small" empty-text="暂无任务数据">
                <el-table-column prop="title" label="任务标题" min-width="150" show-overflow-tooltip />
                <el-table-column prop="status" label="状态" width="90" />
                <el-table-column prop="assignedUserName" label="负责人" min-width="100" />
                <el-table-column prop="dueDate" label="截止时间" min-width="120">
                  <template #default="{ row }">{{ formatTime(row.dueDate) }}</template>
                </el-table-column>
              </el-table>
            </el-card>
          </el-col>

          <el-col :xs="24" :lg="8">
            <el-card shadow="hover" class="section-card">
              <template #header>
                <div class="mini-header">
                  <span>最近分析结果</span>
                  <el-tag size="small">{{ overview.analysisAndMaintenance.recentAnalysisList.length }}</el-tag>
                </div>
              </template>
              <el-table :data="overview.analysisAndMaintenance.recentAnalysisList" size="small" empty-text="暂无分析数据">
                <el-table-column prop="analysisTime" label="分析时间" min-width="120">
                  <template #default="{ row }">{{ formatTime(row.analysisTime) }}</template>
                </el-table-column>
                <el-table-column prop="analysisTypeName" label="分析类型" min-width="100" />
                <el-table-column prop="healthIndex" label="健康指数" width="90" />
              </el-table>
            </el-card>
          </el-col>
        </el-row>

        <el-row :gutter="16" class="tables-row">
          <el-col :xs="24" :lg="14">
            <el-card shadow="hover" class="section-card">
              <template #header>
                <div class="mini-header">
                  <span>传感器列表</span>
                  <el-tag size="small">{{ overview.sensorList.length }}</el-tag>
                </div>
              </template>
              <el-table :data="overview.sensorList" size="small" empty-text="暂无传感器数据">
                <el-table-column prop="sensorId" label="编号" width="80" />
                <el-table-column prop="sensorCode" label="传感器编码" min-width="120" />
                <el-table-column prop="sensorTypeName" label="类型" min-width="120" />
                <el-table-column prop="location" label="位置" min-width="120" />
                <el-table-column prop="status" label="状态" width="100">
                  <template #default="{ row }">
                    <el-tag :type="sensorStatusType(row.status)" size="small">{{ formatSensorStatus(row.status) }}</el-tag>
                  </template>
                </el-table-column>
              </el-table>
            </el-card>
          </el-col>

          <el-col :xs="24" :lg="10">
            <el-card shadow="hover" class="section-card">
              <template #header>
                <div class="mini-header">
                  <span>最近维修记录</span>
                  <el-tag size="small">{{ overview.analysisAndMaintenance.recentMaintenanceRecords.length }}</el-tag>
                </div>
              </template>
              <el-table :data="overview.analysisAndMaintenance.recentMaintenanceRecords" size="small" empty-text="暂无维修记录">
                <el-table-column prop="maintenanceDate" label="维修时间" min-width="120">
                  <template #default="{ row }">{{ formatTime(row.maintenanceDate) }}</template>
                </el-table-column>
                <el-table-column prop="maintenanceType" label="类型" min-width="90" />
                <el-table-column prop="performedBy" label="执行人" min-width="90" />
                <el-table-column prop="cost" label="费用" width="90">
                  <template #default="{ row }">{{ formatCost(row.cost) }}</template>
                </el-table-column>
              </el-table>
            </el-card>
          </el-col>
        </el-row>
      </el-tab-pane>

      <el-tab-pane label="分析结果" name="analysis">
        <el-card shadow="hover" class="section-card">
          <el-form :inline="true" :model="analysisFilter">
            <el-form-item label="分析类型">
              <el-select v-model="analysisFilter.analysisTypeId" clearable placeholder="全部分析类型" style="width: 220px">
                <el-option
                  v-for="item in analysisTypeOptions"
                  :key="item.analysisTypeId"
                  :label="item.typeName"
                  :value="item.analysisTypeId"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="时间范围">
              <el-date-picker
                v-model="analysisFilter.dateRange"
                type="daterange"
                value-format="YYYY-MM-DD"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                style="width: 260px"
              />
            </el-form-item>
            <el-form-item label="关键字">
              <el-input v-model="analysisFilter.keyword" clearable placeholder="分析类型/详情" style="width: 220px" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" :icon="Search" :loading="loadingAnalysis" @click="loadAnalysisList">查询</el-button>
              <el-button :icon="Refresh" @click="resetAnalysisFilter">重置</el-button>
              <el-button v-if="canManageAnalysis" type="success" :icon="Plus" @click="openCreateDialog">新增分析</el-button>
            </el-form-item>
          </el-form>
        </el-card>

        <el-card shadow="hover" class="section-card">
          <template #header>
            <div class="mini-header">
              <span>分析记录列表</span>
              <el-tag size="small">{{ analysisList.length }}</el-tag>
            </div>
          </template>
          <el-table :data="analysisList" v-loading="loadingAnalysis" size="small" empty-text="暂无分析记录">
            <el-table-column prop="analysisTime" label="分析时间" min-width="150">
              <template #default="{ row }">{{ formatTime(row.analysisTime) }}</template>
            </el-table-column>
            <el-table-column prop="analysisTypeName" label="分析类型" min-width="120" />
            <el-table-column prop="healthIndex" label="健康指数" width="100" />
            <el-table-column prop="startTime" label="开始时间" min-width="150">
              <template #default="{ row }">{{ formatTime(row.startTime) }}</template>
            </el-table-column>
            <el-table-column prop="endTime" label="结束时间" min-width="150">
              <template #default="{ row }">{{ formatTime(row.endTime) }}</template>
            </el-table-column>
            <el-table-column prop="createdByName" label="创建人" min-width="110" />
            <el-table-column label="操作" width="210" fixed="right">
              <template #default="{ row }">
                <el-button link type="primary" size="small" @click="viewAnalysisDetail(row.analysisId)">详情</el-button>
                <el-button v-if="canManageAnalysis" link type="primary" size="small" @click="openEditDialog(row.analysisId)">编辑</el-button>
                <el-button v-if="canManageAnalysis" link type="danger" size="small" @click="removeAnalysis(row.analysisId)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-tab-pane>
    </el-tabs>

    <el-dialog v-model="detailDialogVisible" title="分析结果详情" width="760px">
      <el-descriptions v-if="currentAnalysisDetail" :column="2" border>
        <el-descriptions-item label="分析编号">{{ currentAnalysisDetail.analysisId }}</el-descriptions-item>
        <el-descriptions-item label="分析类型">{{ currentAnalysisDetail.analysisTypeName }}</el-descriptions-item>
        <el-descriptions-item label="桥梁">{{ currentAnalysisDetail.bridgeName }}</el-descriptions-item>
        <el-descriptions-item label="分析时间">{{ formatTime(currentAnalysisDetail.analysisTime) }}</el-descriptions-item>
        <el-descriptions-item label="开始时间">{{ formatTime(currentAnalysisDetail.startTime) }}</el-descriptions-item>
        <el-descriptions-item label="结束时间">{{ formatTime(currentAnalysisDetail.endTime) }}</el-descriptions-item>
        <el-descriptions-item label="健康指数">{{ formatScore(currentAnalysisDetail.healthIndex) }}</el-descriptions-item>
        <el-descriptions-item label="频率评分">{{ formatScore(currentAnalysisDetail.frequencyScore) }}</el-descriptions-item>
        <el-descriptions-item label="应变评分">{{ formatScore(currentAnalysisDetail.strainScore) }}</el-descriptions-item>
        <el-descriptions-item label="位移评分">{{ formatScore(currentAnalysisDetail.displacementScore) }}</el-descriptions-item>
        <el-descriptions-item label="加速度评分">{{ formatScore(currentAnalysisDetail.accelerationScore) }}</el-descriptions-item>
        <el-descriptions-item label="风速评分">{{ formatScore(currentAnalysisDetail.windScore) }}</el-descriptions-item>
        <el-descriptions-item label="交通评分">{{ formatScore(currentAnalysisDetail.trafficScore) }}</el-descriptions-item>
        <el-descriptions-item label="创建人">{{ currentAnalysisDetail.createdByName || '-' }}</el-descriptions-item>
        <el-descriptions-item label="详情说明" :span="2">{{ currentAnalysisDetail.detailsJson || '-' }}</el-descriptions-item>
      </el-descriptions>
    </el-dialog>

    <el-dialog
      v-model="editDialogVisible"
      :title="isEditMode ? '编辑分析记录' : '新增分析记录'"
      width="720px"
      @closed="resetEditForm"
    >
      <el-form ref="editFormRef" :model="editForm" :rules="editRules" label-width="100px">
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="分析类型" prop="analysisTypeId">
              <el-select v-model="editForm.analysisTypeId" placeholder="请选择分析类型" style="width: 100%">
                <el-option
                  v-for="item in analysisTypeOptions"
                  :key="item.analysisTypeId"
                  :label="item.typeName"
                  :value="item.analysisTypeId"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="分析时间" prop="analysisTime">
              <el-date-picker
                v-model="editForm.analysisTime"
                type="datetime"
                value-format="YYYY-MM-DDTHH:mm:ss"
                placeholder="请选择分析时间"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="开始时间" prop="startTime">
              <el-date-picker
                v-model="editForm.startTime"
                type="datetime"
                value-format="YYYY-MM-DDTHH:mm:ss"
                placeholder="请选择开始时间"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="结束时间" prop="endTime">
              <el-date-picker
                v-model="editForm.endTime"
                type="datetime"
                value-format="YYYY-MM-DDTHH:mm:ss"
                placeholder="请选择结束时间"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="健康指数">
              <el-input-number v-model="editForm.healthIndex" :min="0" :max="100" :precision="2" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="频率评分">
              <el-input-number v-model="editForm.frequencyScore" :min="0" :max="100" :precision="2" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="应变评分">
              <el-input-number v-model="editForm.strainScore" :min="0" :max="100" :precision="2" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="位移评分">
              <el-input-number v-model="editForm.displacementScore" :min="0" :max="100" :precision="2" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="加速度评分">
              <el-input-number v-model="editForm.accelerationScore" :min="0" :max="100" :precision="2" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="风速评分">
              <el-input-number v-model="editForm.windScore" :min="0" :max="100" :precision="2" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="交通评分">
              <el-input-number v-model="editForm.trafficScore" :min="0" :max="100" :precision="2" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="详情说明">
              <el-input v-model="editForm.detailsJson" type="textarea" :rows="5" maxlength="2000" show-word-limit />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <template #footer>
        <el-button @click="editDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="savingAnalysis" @click="submitAnalysisForm">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Refresh, Search } from '@element-plus/icons-vue'
import { getBridgeOverview } from '@/api/bridge'
import {
  createBridgeAnalysis,
  deleteBridgeAnalysis,
  getBridgeAnalysisByBridge,
  getBridgeAnalysisDetail,
  getBridgeAnalysisTypes,
  updateBridgeAnalysis
} from '@/api/bridgeAnalysis'
import { useBridgeStore } from '@/stores/bridge'
import { useUserStore } from '@/stores/user'

const ANALYSIS_MANAGE_ROLES = ['系统管理员', '数据监测工程师', 'Administrator', 'SystemAdmin', 'Engineer']

const route = useRoute()
const bridgeStore = useBridgeStore()
const userStore = useUserStore()

const activeTab = ref('overview')
const loadingOverview = ref(false)
const loadingAnalysis = ref(false)
const savingAnalysis = ref(false)
const errorMessage = ref('')
const detailDialogVisible = ref(false)
const editDialogVisible = ref(false)
const isEditMode = ref(false)
const currentEditId = ref(null)
const currentAnalysisDetail = ref(null)
const analysisTypeOptions = ref([])
const analysisList = ref([])
const editFormRef = ref()

const overview = reactive({
  bridgeInfo: {},
  sensorSummary: {
    totalSensors: 0,
    onlineSensors: 0,
    offlineSensors: 0,
    faultSensors: 0,
    latestRecordTime: null
  },
  alarmSummary: {
    unacknowledgedCount: 0,
    todayAlarmCount: 0,
    latestAlarms: []
  },
  taskSummary: {
    pendingTaskCount: 0,
    processingTaskCount: 0,
    completedTaskCount: 0,
    pendingTasks: []
  },
  analysisAndMaintenance: {
    latestAnalysis: null,
    recentAnalysisList: [],
    recentMaintenanceRecords: []
  },
  sensorList: []
})

const analysisFilter = reactive({
  analysisTypeId: '',
  dateRange: [],
  keyword: ''
})

const editForm = reactive({
  bridgeId: null,
  analysisTypeId: '',
  analysisTime: '',
  startTime: '',
  endTime: '',
  healthIndex: null,
  frequencyScore: null,
  strainScore: null,
  displacementScore: null,
  accelerationScore: null,
  windScore: null,
  trafficScore: null,
  detailsJson: ''
})

const editRules = {
  analysisTypeId: [{ required: true, message: '请选择分析类型', trigger: 'change' }],
  analysisTime: [{ required: true, message: '请选择分析时间', trigger: 'change' }],
  startTime: [{ required: true, message: '请选择开始时间', trigger: 'change' }],
  endTime: [{ required: true, message: '请选择结束时间', trigger: 'change' }]
}

const currentRoles = computed(() => {
  const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
  return Array.isArray(roles) ? roles : []
})

const canManageAnalysis = computed(() => currentRoles.value.some((item) => ANALYSIS_MANAGE_ROLES.includes(item)))

const currentBridgeId = computed(() => {
  if (route.query.bridgeId) {
    return String(route.query.bridgeId)
  }

  return bridgeStore.currentBridgeId ? String(bridgeStore.currentBridgeId) : ''
})

const resetOverview = () => {
  overview.bridgeInfo = {}
  overview.sensorSummary = {
    totalSensors: 0,
    onlineSensors: 0,
    offlineSensors: 0,
    faultSensors: 0,
    latestRecordTime: null
  }
  overview.alarmSummary = {
    unacknowledgedCount: 0,
    todayAlarmCount: 0,
    latestAlarms: []
  }
  overview.taskSummary = {
    pendingTaskCount: 0,
    processingTaskCount: 0,
    completedTaskCount: 0,
    pendingTasks: []
  }
  overview.analysisAndMaintenance = {
    latestAnalysis: null,
    recentAnalysisList: [],
    recentMaintenanceRecords: []
  }
  overview.sensorList = []
}

const normalizeOverview = (data) => {
  const bridgeInfo = data.bridgeInfo || data.BridgeInfo || {}
  const sensorSummary = data.sensorSummary || data.SensorSummary || {}
  const alarmSummary = data.alarmSummary || data.AlarmSummary || {}
  const taskSummary = data.taskSummary || data.TaskSummary || {}
  const analysisAndMaintenance = data.analysisAndMaintenance || data.AnalysisAndMaintenance || {}
  const sensorList = data.sensorList || data.SensorList || []

  overview.bridgeInfo = {
    bridgeId: bridgeInfo.bridgeId ?? bridgeInfo.BridgeId ?? null,
    bridgeName: bridgeInfo.bridgeName ?? bridgeInfo.BridgeName ?? '',
    location: bridgeInfo.location ?? bridgeInfo.Location ?? '',
    bridgeType: bridgeInfo.bridgeType ?? bridgeInfo.BridgeType ?? '',
    constructionYear: bridgeInfo.constructionYear ?? bridgeInfo.ConstructionYear ?? null,
    length: bridgeInfo.length ?? bridgeInfo.Length ?? null,
    width: bridgeInfo.width ?? bridgeInfo.Width ?? null,
    description: bridgeInfo.description ?? bridgeInfo.Description ?? ''
  }

  overview.sensorSummary = {
    totalSensors: sensorSummary.totalSensors ?? sensorSummary.TotalSensors ?? 0,
    onlineSensors: sensorSummary.onlineSensors ?? sensorSummary.OnlineSensors ?? 0,
    offlineSensors: sensorSummary.offlineSensors ?? sensorSummary.OfflineSensors ?? 0,
    faultSensors: sensorSummary.faultSensors ?? sensorSummary.FaultSensors ?? 0,
    latestRecordTime: sensorSummary.latestRecordTime ?? sensorSummary.LatestRecordTime ?? null
  }

  overview.alarmSummary = {
    unacknowledgedCount: alarmSummary.unacknowledgedCount ?? alarmSummary.UnacknowledgedCount ?? 0,
    todayAlarmCount: alarmSummary.todayAlarmCount ?? alarmSummary.TodayAlarmCount ?? 0,
    latestAlarms: (alarmSummary.latestAlarms ?? alarmSummary.LatestAlarms ?? []).map((item) => ({
      alarmId: item.alarmId ?? item.AlarmId,
      alarmTime: item.alarmTime ?? item.AlarmTime,
      alarmType: item.alarmType ?? item.AlarmType,
      alarmLevel: item.alarmLevel ?? item.AlarmLevel,
      message: item.message ?? item.Message,
      isAcknowledged: item.isAcknowledged ?? item.IsAcknowledged
    }))
  }

  overview.taskSummary = {
    pendingTaskCount: taskSummary.pendingTaskCount ?? taskSummary.PendingTaskCount ?? 0,
    processingTaskCount: taskSummary.processingTaskCount ?? taskSummary.ProcessingTaskCount ?? 0,
    completedTaskCount: taskSummary.completedTaskCount ?? taskSummary.CompletedTaskCount ?? 0,
    pendingTasks: (taskSummary.pendingTasks ?? taskSummary.PendingTasks ?? []).map((item) => ({
      taskId: item.taskId ?? item.TaskId,
      title: item.title ?? item.Title,
      priority: item.priority ?? item.Priority,
      status: item.status ?? item.Status,
      assignedUserName: item.assignedUserName ?? item.AssignedUserName ?? '',
      createdAt: item.createdAt ?? item.CreatedAt,
      dueDate: item.dueDate ?? item.DueDate
    }))
  }

  overview.analysisAndMaintenance = {
    latestAnalysis: mapAnalysisItem(analysisAndMaintenance.latestAnalysis ?? analysisAndMaintenance.LatestAnalysis),
    recentAnalysisList: (analysisAndMaintenance.recentAnalysisList ?? analysisAndMaintenance.RecentAnalysisList ?? []).map(mapAnalysisItem),
    recentMaintenanceRecords: (analysisAndMaintenance.recentMaintenanceRecords ?? analysisAndMaintenance.RecentMaintenanceRecords ?? []).map((item) => ({
      recordId: item.recordId ?? item.RecordId,
      taskId: item.taskId ?? item.TaskId,
      maintenanceDate: item.maintenanceDate ?? item.MaintenanceDate,
      maintenanceType: item.maintenanceType ?? item.MaintenanceType,
      description: item.description ?? item.Description,
      performedBy: item.performedBy ?? item.PerformedBy,
      cost: item.cost ?? item.Cost
    }))
  }

  overview.sensorList = sensorList.map((item) => ({
    sensorId: item.sensorId ?? item.SensorId,
    sensorCode: item.sensorCode ?? item.SensorCode,
    sensorTypeName: item.sensorTypeName ?? item.SensorTypeName,
    location: item.location ?? item.Location,
    status: item.status ?? item.Status
  }))
}

const mapAnalysisItem = (item) => {
  if (!item) {
    return null
  }

  return {
    analysisId: item.analysisId ?? item.AnalysisId,
    bridgeId: item.bridgeId ?? item.BridgeId,
    bridgeName: item.bridgeName ?? item.BridgeName,
    analysisTypeId: item.analysisTypeId ?? item.AnalysisTypeId,
    analysisTypeName: item.analysisTypeName ?? item.AnalysisTypeName,
    analysisTime: item.analysisTime ?? item.AnalysisTime,
    startTime: item.startTime ?? item.StartTime,
    endTime: item.endTime ?? item.EndTime,
    healthIndex: item.healthIndex ?? item.HealthIndex,
    frequencyScore: item.frequencyScore ?? item.FrequencyScore,
    strainScore: item.strainScore ?? item.StrainScore,
    displacementScore: item.displacementScore ?? item.DisplacementScore,
    accelerationScore: item.accelerationScore ?? item.AccelerationScore,
    windScore: item.windScore ?? item.WindScore,
    trafficScore: item.trafficScore ?? item.TrafficScore,
    detailsJson: item.detailsJson ?? item.DetailsJson,
    createdBy: item.createdBy ?? item.CreatedBy,
    createdByName: item.createdByName ?? item.CreatedByName
  }
}

const buildAnalysisParams = () => {
  const params = {}
  if (analysisFilter.analysisTypeId) {
    params.analysisTypeId = Number(analysisFilter.analysisTypeId)
  }
  if (analysisFilter.keyword) {
    params.keyword = analysisFilter.keyword.trim()
  }
  if (analysisFilter.dateRange?.length === 2) {
    params.startDate = analysisFilter.dateRange[0]
    params.endDate = analysisFilter.dateRange[1]
  }
  return params
}

const loadOverview = async () => {
  if (!currentBridgeId.value) {
    errorMessage.value = '当前没有可用桥梁，请先选择桥梁。'
    resetOverview()
    return
  }

  loadingOverview.value = true
  errorMessage.value = ''

  try {
    const res = await getBridgeOverview(currentBridgeId.value)
    if (res.code === 200 && res.data) {
      normalizeOverview(res.data)
      return
    }

    resetOverview()
    errorMessage.value = res.message || '加载桥梁详情失败'
  } catch (error) {
    resetOverview()
    errorMessage.value = error?.message || '加载桥梁详情失败'
    ElMessage.error(errorMessage.value)
  } finally {
    loadingOverview.value = false
  }
}

const loadAnalysisTypes = async () => {
  try {
    const res = await getBridgeAnalysisTypes()
    if (res.code === 200) {
      analysisTypeOptions.value = (res.data || []).map((item) => ({
        analysisTypeId: item.analysisTypeId ?? item.AnalysisTypeId,
        typeName: item.typeName ?? item.TypeName,
        description: item.description ?? item.Description,
        intervalDays: item.intervalDays ?? item.IntervalDays
      }))
      return
    }
  } catch (error) {
    console.error('加载分析类型失败:', error)
  }

  analysisTypeOptions.value = []
}

const loadAnalysisList = async () => {
  if (!currentBridgeId.value) {
    analysisList.value = []
    return
  }

  loadingAnalysis.value = true
  try {
    const res = await getBridgeAnalysisByBridge(currentBridgeId.value, buildAnalysisParams())
    if (res.code === 200) {
      analysisList.value = (res.data || []).map(mapAnalysisItem)
      return
    }

    analysisList.value = []
    ElMessage.error(res.message || '加载分析记录失败')
  } catch (error) {
    analysisList.value = []
    ElMessage.error(error?.message || '加载分析记录失败')
  } finally {
    loadingAnalysis.value = false
  }
}

const resetAnalysisFilter = () => {
  analysisFilter.analysisTypeId = ''
  analysisFilter.dateRange = []
  analysisFilter.keyword = ''
  loadAnalysisList()
}

const viewAnalysisDetail = async (analysisId) => {
  try {
    const res = await getBridgeAnalysisDetail(analysisId)
    if (res.code === 200 && res.data) {
      currentAnalysisDetail.value = mapAnalysisItem(res.data)
      detailDialogVisible.value = true
      return
    }

    ElMessage.error(res.message || '加载分析详情失败')
  } catch (error) {
    ElMessage.error(error?.message || '加载分析详情失败')
  }
}

const resetEditForm = () => {
  currentEditId.value = null
  isEditMode.value = false
  editForm.bridgeId = currentBridgeId.value ? Number(currentBridgeId.value) : null
  editForm.analysisTypeId = ''
  editForm.analysisTime = ''
  editForm.startTime = ''
  editForm.endTime = ''
  editForm.healthIndex = null
  editForm.frequencyScore = null
  editForm.strainScore = null
  editForm.displacementScore = null
  editForm.accelerationScore = null
  editForm.windScore = null
  editForm.trafficScore = null
  editForm.detailsJson = ''
  editFormRef.value?.clearValidate?.()
}

const openCreateDialog = () => {
  resetEditForm()
  isEditMode.value = false
  editDialogVisible.value = true
}

const openEditDialog = async (analysisId) => {
  try {
    const res = await getBridgeAnalysisDetail(analysisId)
    if (res.code !== 200 || !res.data) {
      ElMessage.error(res.message || '加载分析详情失败')
      return
    }

    const item = mapAnalysisItem(res.data)
    currentEditId.value = analysisId
    isEditMode.value = true
    editForm.bridgeId = item.bridgeId
    editForm.analysisTypeId = item.analysisTypeId
    editForm.analysisTime = toDateTimeValue(item.analysisTime)
    editForm.startTime = toDateTimeValue(item.startTime)
    editForm.endTime = toDateTimeValue(item.endTime)
    editForm.healthIndex = item.healthIndex
    editForm.frequencyScore = item.frequencyScore
    editForm.strainScore = item.strainScore
    editForm.displacementScore = item.displacementScore
    editForm.accelerationScore = item.accelerationScore
    editForm.windScore = item.windScore
    editForm.trafficScore = item.trafficScore
    editForm.detailsJson = item.detailsJson || ''
    editDialogVisible.value = true
  } catch (error) {
    ElMessage.error(error?.message || '加载分析详情失败')
  }
}

const submitAnalysisForm = async () => {
  if (!editFormRef.value) {
    return
  }

  await editFormRef.value.validate(async (valid) => {
    if (!valid) {
      return
    }

    savingAnalysis.value = true
    try {
      const payload = {
        bridgeId: Number(currentBridgeId.value),
        analysisTypeId: Number(editForm.analysisTypeId),
        analysisTime: editForm.analysisTime,
        startTime: editForm.startTime,
        endTime: editForm.endTime,
        healthIndex: editForm.healthIndex,
        frequencyScore: editForm.frequencyScore,
        strainScore: editForm.strainScore,
        displacementScore: editForm.displacementScore,
        accelerationScore: editForm.accelerationScore,
        windScore: editForm.windScore,
        trafficScore: editForm.trafficScore,
        detailsJson: editForm.detailsJson
      }

      const res = isEditMode.value
        ? await updateBridgeAnalysis(currentEditId.value, payload)
        : await createBridgeAnalysis(payload)

      if (res.code !== 200) {
        ElMessage.error(res.message || '保存分析记录失败')
        return
      }

      ElMessage.success(isEditMode.value ? '分析记录更新成功' : '分析记录创建成功')
      editDialogVisible.value = false
      await loadAnalysisList()
      await loadOverview()
    } catch (error) {
      ElMessage.error(error?.message || '保存分析记录失败')
    } finally {
      savingAnalysis.value = false
    }
  })
}

const removeAnalysis = async (analysisId) => {
  try {
    await ElMessageBox.confirm('确定删除这条分析记录吗？', '提示', { type: 'warning' })
    const res = await deleteBridgeAnalysis(analysisId)
    if (res.code !== 200) {
      ElMessage.error(res.message || '删除分析记录失败')
      return
    }

    ElMessage.success('分析记录删除成功')
    await loadAnalysisList()
    await loadOverview()
  } catch (error) {
    if (error !== 'cancel' && error !== 'close') {
      ElMessage.error(error?.message || '删除分析记录失败')
    }
  }
}

const toDateTimeValue = (value) => {
  if (!value) {
    return ''
  }

  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return ''
  }

  const year = date.getFullYear()
  const month = `${date.getMonth() + 1}`.padStart(2, '0')
  const day = `${date.getDate()}`.padStart(2, '0')
  const hours = `${date.getHours()}`.padStart(2, '0')
  const minutes = `${date.getMinutes()}`.padStart(2, '0')
  const seconds = `${date.getSeconds()}`.padStart(2, '0')
  return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}`
}

const formatTime = (value) => {
  if (!value) {
    return '-'
  }

  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return '-'
  }

  return date.toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

const formatMeasure = (value, unit) => {
  if (value === null || value === undefined || value === '') {
    return '-'
  }

  return `${value} ${unit}`
}

const formatCost = (value) => {
  if (value === null || value === undefined || value === '') {
    return '-'
  }

  return `¥${Number(value).toFixed(2)}`
}

const formatScore = (value) => {
  if (value === null || value === undefined || value === '') {
    return '-'
  }

  return Number(value).toFixed(2)
}

const sensorStatusType = (status) => {
  if (status === 'Active') return 'success'
  if (status === 'Fault') return 'danger'
  return 'info'
}

const formatSensorStatus = (status) => {
  if (status === 'Active') return '在线'
  if (status === 'Inactive') return '离线'
  if (status === 'Fault') return '故障'
  return status || '-'
}

watch(
  () => bridgeStore.currentBridgeId,
  async () => {
    if (!route.query.bridgeId) {
      resetEditForm()
      await loadOverview()
      await loadAnalysisList()
    }
  }
)

watch(
  () => route.query.bridgeId,
  async () => {
    resetEditForm()
    await loadOverview()
    await loadAnalysisList()
  }
)

onMounted(async () => {
  if (!bridgeStore.bridgeList.length) {
    await bridgeStore.initBridges()
  }

  await loadAnalysisTypes()
  resetEditForm()
  await loadOverview()
  await loadAnalysisList()
})
</script>

<style scoped>
.bridge-overview-page {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.page-alert {
  margin-bottom: 4px;
}

.overview-tabs :deep(.el-tabs__content) {
  padding-top: 8px;
}

.section-card {
  border-radius: 8px;
}

.card-header,
.mini-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-header h3 {
  margin: 0 0 4px;
  font-size: 18px;
  color: #1f2937;
}

.sub-text {
  margin: 0;
  color: #6b7280;
  font-size: 13px;
}

.summary-row,
.tables-row {
  margin-top: 0;
}

.summary-card {
  min-height: 120px;
}

.summary-title {
  color: #6b7280;
  font-size: 14px;
  margin-bottom: 10px;
}

.summary-value {
  font-size: 28px;
  font-weight: 700;
  color: #111827;
  line-height: 1;
}

.summary-meta {
  margin-top: 12px;
  color: #6b7280;
  font-size: 13px;
}

.danger-text {
  color: #dc2626;
}

.warning-text {
  color: #d97706;
}

.success-text {
  color: #059669;
}
</style>
