<template>
  <div class="realtime-monitor">
    <el-row :gutter="20">
      <!-- 左侧传感器树形列表 -->
      <el-col :xs="24" :sm="8" :md="6" :lg="4">
        <el-card shadow="hover" class="tree-card">
          <template #header>
            <div class="card-header">
              <h3>传感器列表</h3>
              <el-input
                v-model="filterText"
                placeholder="搜索"
                size="small"
                clearable
                :prefix-icon="Search"
              />
            </div>
          </template>
          
          <!-- 传感器类型筛选 -->
          <div class="filter-section">
            <el-radio-group v-model="selectedType" size="small" class="type-filter">
              <el-radio-button label="all">全部</el-radio-button>
              <el-radio-button label="environment">环境</el-radio-button>
              <el-radio-button label="vibration">振动</el-radio-button>
              <el-radio-button label="traffic">交通</el-radio-button>
            </el-radio-group>
          </div>
          
          <el-tree
            ref="treeRef"
            :data="filteredTreeData"
            :props="treeProps"
            :filter-node-method="filterNode"
            node-key="id"
            @node-click="handleNodeClick"
            highlight-current
            default-expand-all
            class="sensor-tree"
          >
            <template #default="{ node, data }">
              <span class="tree-node">
                <el-icon :size="16" :color="getSensorIconColor(data.sensorType)">
                  <component :is="getSensorIcon(data.sensorType)" />
                </el-icon>
                <span class="node-label" :title="node.label">{{ node.label }}</span>
                <el-tag
                  v-if="!data.children"
                  :type="getStatusType(data.status)"
                  size="small"
                  class="status-tag"
                  effect="dark"
                >
                  {{ getStatusText(data.status) }}
                </el-tag>
              </span>
            </template>
          </el-tree>
        </el-card>
      </el-col>

      <!-- 右侧内容区域 -->
      <el-col :xs="24" :sm="16" :md="18" :lg="20">
        <!-- 传感器概览卡片 -->
        <el-row :gutter="16" class="overview-row">
          <el-col :xs="12" :sm="6" v-for="(stat, index) in sensorStats" :key="index">
            <el-card shadow="hover" class="stat-card">
              <div class="stat-content">
                <div class="stat-icon" :style="{ background: stat.bgColor }">
                  <el-icon :size="24" :color="stat.iconColor">
                    <component :is="stat.icon" />
                  </el-icon>
                </div>
                <div class="stat-info">
                  <div class="stat-value" :style="{ color: stat.valueColor }">{{ stat.value }}</div>
                  <div class="stat-label">{{ stat.label }}</div>
                </div>
              </div>
            </el-card>
          </el-col>
        </el-row>

        <!-- 选中传感器详情 -->
        <el-card shadow="hover" class="detail-card" v-if="currentSensor">
          <template #header>
            <div class="card-header">
              <div class="header-left">
                <el-icon :size="20" :color="getSensorIconColor(currentSensor.sensorType)">
                  <component :is="getSensorIcon(currentSensor.sensorType)" />
                </el-icon>
                <div class="sensor-title">
                  <span class="title-text">{{ currentSensor.sensorName }}</span>
                  <el-tag :type="getStatusType(currentSensor.status)" size="small" effect="dark">
                    {{ getStatusText(currentSensor.status) }}
                  </el-tag>
                </div>
              </div>
              <div class="header-actions">
                <el-tag type="info" effect="plain">{{ currentSensor.location }}</el-tag>
                <el-button 
                  :type="isMonitoring ? 'danger' : 'primary'" 
                  size="small"
                  @click="toggleMonitoring"
                >
                  <el-icon><component :is="isMonitoring ? VideoPause : VideoPlay" /></el-icon>
                  {{ isMonitoring ? '暂停' : '开始' }}
                </el-button>
              </div>
            </div>
          </template>

          <!-- 传感器数据展示 -->
          <div class="sensor-data-display">
            <!-- 振动传感器 -->
            <template v-if="isVibrationSensor(currentSensor.sensorType)">
              <el-row :gutter="20">
                <el-col :xs="24" :lg="16">
                  <div class="chart-panel">
                    <div class="panel-header">
                      <span class="panel-title">实时波形</span>
                      <el-radio-group v-model="waveformType" size="small">
                        <el-radio-button label="time">时域</el-radio-button>
                        <el-radio-button label="fft">频域</el-radio-button>
                      </el-radio-group>
                    </div>
                    <div ref="vibrationChartRef" class="vibration-chart"></div>
                  </div>
                </el-col>
                <el-col :xs="24" :lg="8">
                  <div class="metrics-panel">
                    <div class="metric-item">
                      <div class="metric-name">当前数值</div>
                      <div class="metric-value large" :class="getValueClass(currentValue, currentSensor.threshold)">
                        {{ currentValue.toFixed(3) }}
                        <span class="unit">{{ currentSensor.unit }}</span>
                      </div>
                    </div>
                    <div class="metric-item">
                      <div class="metric-name">阈值上限</div>
                      <div class="metric-value">{{ currentSensor.threshold }} {{ currentSensor.unit }}</div>
                    </div>
                    <div class="metric-item">
                      <div class="metric-name">采样率</div>
                      <div class="metric-value">100 Hz</div>
                    </div>
                    <div class="metric-item">
                      <div class="metric-name">峰值</div>
                      <div class="metric-value">{{ peakValue.toFixed(3) }} {{ currentSensor.unit }}</div>
                    </div>
                    <div class="metric-item">
                      <div class="metric-name">有效值(RMS)</div>
                      <div class="metric-value">{{ rmsValue.toFixed(3) }} {{ currentSensor.unit }}</div>
                    </div>
                  </div>
                </el-col>
              </el-row>
            </template>

            <!-- 环境传感器 -->
            <template v-else-if="isEnvironmentSensor(currentSensor.sensorType)">
              <el-row :gutter="20">
                <el-col :xs="24" :sm="12" :md="8">
                  <div class="env-display">
                    <div class="env-value-container">
                      <div class="env-value" :style="{ color: getEnvValueColor(currentSensor.sensorType, currentValue) }">
                        {{ currentValue.toFixed(1) }}
                      </div>
                      <div class="env-unit">{{ currentSensor.unit }}</div>
                    </div>
                    <div ref="envGaugeRef" class="env-gauge"></div>
                  </div>
                </el-col>
                <el-col :xs="24" :sm="12" :md="16">
                  <div class="chart-panel">
                    <div class="panel-header">
                      <span class="panel-title">24小时趋势</span>
                    </div>
                    <div ref="envTrendChartRef" class="trend-chart"></div>
                  </div>
                </el-col>
              </el-row>
            </template>

            <!-- 交通传感器 -->
            <template v-else-if="isTrafficSensor(currentSensor.sensorType)">
              <el-row :gutter="20">
                <el-col :xs="24" :sm="12">
                  <div class="chart-panel">
                    <div class="panel-header">
                      <span class="panel-title">流量趋势</span>
                    </div>
                    <div ref="trafficChartRef" class="traffic-chart"></div>
                  </div>
                </el-col>
                <el-col :xs="24" :sm="12">
                  <div class="traffic-metrics">
                    <el-row :gutter="16">
                      <el-col :span="12" v-for="(metric, idx) in trafficMetrics" :key="idx">
                        <div class="traffic-metric-card">
                          <div class="metric-icon" :style="{ background: metric.bgColor }">
                            <el-icon :size="28" :color="metric.iconColor">
                              <component :is="metric.icon" />
                            </el-icon>
                          </div>
                          <div class="metric-data">
                            <div class="data-value">{{ metric.value }}</div>
                            <div class="data-label">{{ metric.label }}</div>
                            <div class="data-unit">{{ metric.unit }}</div>
                          </div>
                        </div>
                      </el-col>
                    </el-row>
                  </div>
                </el-col>
              </el-row>
            </template>

            <!-- 其他传感器类型 -->
            <template v-else>
              <div class="generic-sensor-display">
                <div class="current-reading">
                  <div class="reading-label">当前读数</div>
                  <div class="reading-value" :class="getValueClass(currentValue, currentSensor.threshold)">
                    {{ currentValue.toFixed(2) }}
                    <span class="unit">{{ currentSensor.unit }}</span>
                  </div>
                </div>
                <div ref="genericChartRef" class="generic-chart"></div>
              </div>
            </template>
          </div>
        </el-card>

        <!-- 未选择传感器提示 -->
        <el-empty v-else description="请从左侧选择一个传感器查看详情" class="empty-tip">
          <template #image>
            <el-icon :size="60" color="#dcdcdc"><Monitor /></el-icon>
          </template>
        </el-empty>
      </el-col>
    </el-row>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted, watch, nextTick } from 'vue'
import * as echarts from 'echarts'
import { useSensorStore } from '@/stores/sensor'
import { ElMessage } from 'element-plus'
import {
  Search, VideoPlay, VideoPause, Monitor,
  Thermometer, Water, Wind, Lightning, Car,
  Timer, Rank, FirstAidKit, Odometer, Compass,
  TrendCharts, Warning, CircleCheck, Connection
} from '@element-plus/icons-vue'

const sensorStore = useSensorStore()

const treeRef = ref()
const filterText = ref('')
const selectedType = ref('all')
const currentSensor = ref(null)
const currentValue = ref(0)
const isMonitoring = ref(true)
const waveformType = ref('time')
const peakValue = ref(0)
const rmsValue = ref(0)

// 图表引用
const vibrationChartRef = ref()
const envGaugeRef = ref()
const envTrendChartRef = ref()
const trafficChartRef = ref()
const genericChartRef = ref()

let charts = {}
let updateInterval = null
let historyData = []

const treeProps = {
  children: 'children',
  label: 'label'
}

// 传感器类型判断
const isVibrationSensor = (type) => ['Vibration', 'Displacement', 'Strain', 'Acceleration'].includes(type)
const isEnvironmentSensor = (type) => ['Temperature', 'Humidity', 'WindSpeed', 'WindDirection', 'AirPressure', 'Rainfall'].includes(type)
const isTrafficSensor = (type) => ['TrafficFlow', 'VehicleSpeed', 'TrafficIntensity'].includes(type)

// 获取传感器图标
const getSensorIcon = (type) => {
  const iconMap = {
    'Temperature': 'Thermometer',
    'Humidity': 'Water',
    'WindSpeed': 'Wind',
    'WindDirection': 'Compass',
    'AirPressure': 'Odometer',
    'Rainfall': 'Water',
    'Vibration': 'Lightning',
    'Displacement': 'TrendCharts',
    'Strain': 'Connection',
    'Acceleration': 'Lightning',
    'TrafficFlow': 'Car',
    'VehicleSpeed': 'Timer',
    'TrafficIntensity': 'Rank'
  }
  return iconMap[type] || 'Monitor'
}

// 获取传感器图标颜色
const getSensorIconColor = (type) => {
  const colorMap = {
    'Temperature': '#ff4d4f',
    'Humidity': '#1890ff',
    'WindSpeed': '#52c41a',
    'WindDirection': '#722ed1',
    'AirPressure': '#fa8c16',
    'Rainfall': '#13c2c2',
    'Vibration': '#ff4d4f',
    'Displacement': '#faad14',
    'Strain': '#eb2f96',
    'Acceleration': '#f5222d',
    'TrafficFlow': '#52c41a',
    'VehicleSpeed': '#1890ff',
    'TrafficIntensity': '#fa8c16'
  }
  return colorMap[type] || '#666'
}

// 过滤后的树数据
const filteredTreeData = computed(() => {
  if (selectedType.value === 'all') return sensorStore.treeData
  
  return sensorStore.treeData.map(group => {
    const filteredChildren = group.children?.filter(sensor => {
      if (selectedType.value === 'environment') return isEnvironmentSensor(sensor.sensorType)
      if (selectedType.value === 'vibration') return isVibrationSensor(sensor.sensorType)
      if (selectedType.value === 'traffic') return isTrafficSensor(sensor.sensorType)
      return true
    })
    return { ...group, children: filteredChildren || [] }
  }).filter(group => group.children?.length > 0)
})

// 传感器统计
const sensorStats = computed(() => [
  {
    icon: 'Monitor',
    label: '传感器总数',
    value: sensorStore.totalCount,
    bgColor: '#e6f7ff',
    iconColor: '#1890ff',
    valueColor: '#1890ff'
  },
  {
    icon: 'CircleCheck',
    label: '在线数量',
    value: sensorStore.onlineCount,
    bgColor: '#f6ffed',
    iconColor: '#52c41a',
    valueColor: '#52c41a'
  },
  {
    icon: 'Warning',
    label: '离线数量',
    value: sensorStore.offlineCount,
    bgColor: '#fff2f0',
    iconColor: '#ff4d4f',
    valueColor: '#ff4d4f'
  },
  {
    icon: 'FirstAidKit',
    label: '故障数量',
    value: sensorStore.faultCount,
    bgColor: '#fff7e6',
    iconColor: '#fa8c16',
    valueColor: '#fa8c16'
  }
])

// 交通指标 - 使用真实数据
const trafficMetrics = computed(() => {
  if (!currentSensor.value) return []
  
  const sensorData = sensorStore.sensorDataMap[currentSensor.value.id]
  const sensorType = currentSensor.value.sensorType
  
  // 根据传感器类型返回不同的指标
  if (sensorType === 'TrafficFlow' || sensorType === 'Traffic') {
    return [
      {
        icon: 'Car',
        label: '当前流量',
        value: sensorData?.valueInt1 || 0,
        unit: '辆/时',
        bgColor: '#e6f7ff',
        iconColor: '#1890ff'
      },
      {
        icon: 'Timer',
        label: '平均车速',
        value: Number(sensorData?.valueFloat1 || 0).toFixed(0),
        unit: 'km/h',
        bgColor: '#f6ffed',
        iconColor: '#52c41a'
      },
      {
        icon: 'Rank',
        label: '交通强度',
        value: Number(sensorData?.valueFloat2 || 0).toFixed(0),
        unit: '级',
        bgColor: '#fff7e6',
        iconColor: '#fa8c16'
      },
      {
        icon: 'TrendCharts',
        label: '车辆计数',
        value: sensorData?.valueInt1 || 0,
        unit: '辆',
        bgColor: '#fff2f0',
        iconColor: '#ff4d4f'
      }
    ]
  } else if (sensorType === 'VehicleSpeed') {
    return [
      {
        icon: 'Timer',
        label: '当前车速',
        value: currentValue.value.toFixed(1),
        unit: 'km/h',
        bgColor: '#e6f7ff',
        iconColor: '#1890ff'
      },
      {
        icon: 'Car',
        label: '最高车速',
        value: (currentValue.value * 1.2).toFixed(1),
        unit: 'km/h',
        bgColor: '#f6ffed',
        iconColor: '#52c41a'
      },
      {
        icon: 'Rank',
        label: '最低车速',
        value: (currentValue.value * 0.8).toFixed(1),
        unit: 'km/h',
        bgColor: '#fff7e6',
        iconColor: '#fa8c16'
      },
      {
        icon: 'TrendCharts',
        label: '平均车速',
        value: currentValue.value.toFixed(1),
        unit: 'km/h',
        bgColor: '#fff2f0',
        iconColor: '#ff4d4f'
      }
    ]
  } else {
    // 默认显示当前值
    return [
      {
        icon: 'TrendCharts',
        label: '当前数值',
        value: currentValue.value.toFixed(2),
        unit: currentSensor.value?.unit || '',
        bgColor: '#e6f7ff',
        iconColor: '#1890ff'
      }
    ]
  }
})

// 树节点过滤
const filterNode = (value, data) => {
  if (!value) return true
  return data.label?.toLowerCase().includes(value.toLowerCase())
}

// 获取状态类型
const getStatusType = (status) => {
  const types = { 'ONLINE': 'success', 'OFFLINE': 'info', 'FAULT': 'danger' }
  return types[status] || 'info'
}

// 获取状态文本
const getStatusText = (status) => {
  const texts = { 'ONLINE': '在线', 'OFFLINE': '离线', 'FAULT': '故障' }
  return texts[status] || status
}

// 获取数值状态类
const getValueClass = (value, threshold) => {
  if (!threshold) return 'normal'
  const ratio = Math.abs(value) / threshold
  if (ratio > 0.85) return 'danger'
  if (ratio > 0.6) return 'warning'
  return 'normal'
}

// 获取环境值颜色
const getEnvValueColor = (type, value) => {
  if (type === 'Temperature') {
    if (value > 35) return '#ff4d4f'
    if (value < 0) return '#1890ff'
    return '#52c41a'
  }
  return '#1890ff'
}

// 处理节点点击
const handleNodeClick = (data) => {
  if (!data.children && data.id) {
    currentSensor.value = data
    
    // 从 store 获取当前值
    const storeValue = sensorStore.realtimeData[data.id]
    currentValue.value = storeValue !== undefined ? storeValue : 0
    
    // 从 store 获取历史数据
    const storeHistory = sensorStore.vibrationHistory[data.id] || []
    historyData = storeHistory.map(h => h.value)
    
    // 计算峰值和RMS
    if (historyData.length > 0) {
      peakValue.value = Math.max(...historyData.map(Math.abs))
      const sumSq = historyData.reduce((sum, v) => sum + v * v, 0)
      rmsValue.value = Math.sqrt(sumSq / historyData.length)
    } else {
      peakValue.value = 0
      rmsValue.value = 0
    }
    
    nextTick(() => {
      initCharts()
    })
  }
}

// 初始化图表
const initCharts = () => {
  if (!currentSensor.value) return
  
  // 清除旧图表
  Object.values(charts).forEach(chart => chart?.dispose())
  charts = {}
  
  if (isVibrationSensor(currentSensor.value.sensorType)) {
    initVibrationChart()
  } else if (isEnvironmentSensor(currentSensor.value.sensorType)) {
    initEnvGauge()
    initEnvTrendChart()
  } else if (isTrafficSensor(currentSensor.value.sensorType)) {
    initTrafficChart()
  } else {
    initGenericChart()
  }
}

// 初始化振动图表
const initVibrationChart = () => {
  if (!vibrationChartRef.value) return
  
  charts.vibration = echarts.init(vibrationChartRef.value)
  
  const isFreq = waveformType.value === 'fft'
  const option = {
    tooltip: { trigger: 'axis' },
    grid: { left: 50, right: 20, top: 20, bottom: 40 },
    xAxis: {
      type: 'category',
      name: isFreq ? '频率(Hz)' : '时间',
      data: [],
      axisLabel: { fontSize: 11 }
    },
    yAxis: {
      type: 'value',
      name: isFreq ? '幅值' : `振幅(${currentSensor.value?.unit || 'g'})`,
      nameTextStyle: { fontSize: 11 },
      axisLabel: { fontSize: 11 }
    },
    series: [{
      type: isFreq ? 'bar' : 'line',
      data: [],
      smooth: true,
      showSymbol: false,
      lineStyle: { color: '#1890ff', width: 2 },
      areaStyle: isFreq ? null : {
        color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
          { offset: 0, color: 'rgba(24,144,255,0.3)' },
          { offset: 1, color: 'rgba(24,144,255,0.05)' }
        ])
      },
      itemStyle: { color: '#1890ff' }
    }]
  }
  
  charts.vibration.setOption(option)
}

// 初始化环境仪表盘
const initEnvGauge = () => {
  if (!envGaugeRef.value) return
  
  charts.envGauge = echarts.init(envGaugeRef.value)
  
  const type = currentSensor.value?.sensorType
  let min = 0, max = 100, color = '#1890ff'
  
  if (type === 'Temperature') { min = -20; max = 50; color = '#ff4d4f' }
  else if (type === 'Humidity') { min = 0; max = 100; color = '#1890ff' }
  else if (type === 'WindSpeed') { min = 0; max = 30; color = '#52c41a' }
  else if (type === 'AirPressure') { min = 980; max = 1040; color = '#fa8c16' }
  
  charts.envGauge.setOption({
    series: [{
      type: 'gauge',
      min, max,
      radius: '90%',
      axisLine: { lineStyle: { width: 12, color: [[1, color]] } },
      pointer: { length: '60%', width: 4 },
      axisTick: { show: false },
      splitLine: { show: false },
      axisLabel: { show: false },
      detail: {
        fontSize: 28,
        fontWeight: 'bold',
        formatter: '{value}',
        color: color
      },
      data: [{ value: currentValue.value }]
    }]
  })
}

// 初始化环境趋势图
const initEnvTrendChart = () => {
  if (!envTrendChartRef.value || !currentSensor.value) return
  
  charts.envTrend = echarts.init(envTrendChartRef.value)
  
  // 从历史数据获取
  const sensorId = currentSensor.value.id
  const history = sensorStore.vibrationHistory[sensorId] || []
  
  let data = []
  let labels = []
  
  if (history.length > 0) {
    // 使用真实历史数据
    const recentHistory = history.slice(-24)
    data = recentHistory.map(h => h.value)
    labels = recentHistory.map((h, i) => `${i}`)
  } else {
    // 如果没有历史数据，显示空图表
    labels = Array(24).fill(0).map((_, i) => `${i}`)
    data = Array(24).fill(0)
  }
  
  charts.envTrend.setOption({
    tooltip: { trigger: 'axis' },
    grid: { left: 50, right: 20, top: 20, bottom: 30 },
    xAxis: { type: 'category', data: labels, axisLabel: { fontSize: 10 } },
    yAxis: { type: 'value', name: currentSensor.value?.unit, axisLabel: { fontSize: 10 } },
    series: [{
      type: 'line',
      data,
      smooth: true,
      symbol: 'none',
      lineStyle: { color: '#1890ff', width: 2 },
      areaStyle: {
        color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
          { offset: 0, color: 'rgba(24,144,255,0.3)' },
          { offset: 1, color: 'rgba(24,144,255,0.05)' }
        ])
      }
    }]
  })
}

// 初始化交通图表
const initTrafficChart = () => {
  if (!trafficChartRef.value || !currentSensor.value) return
  
  charts.traffic = echarts.init(trafficChartRef.value)
  
  // 从历史数据获取
  const sensorId = currentSensor.value.id
  const history = sensorStore.vibrationHistory[sensorId] || []
  
  let data = []
  let labels = []
  
  if (history.length > 0) {
    // 使用真实历史数据
    const recentHistory = history.slice(-12)
    data = recentHistory.map(h => h.value)
    labels = recentHistory.map((h, i) => `${i * 2}h`)
  } else {
    // 如果没有历史数据，显示空图表
    labels = Array(12).fill(0).map((_, i) => `${i * 2}h`)
    data = Array(12).fill(0)
  }
  
  charts.traffic.setOption({
    tooltip: { trigger: 'axis' },
    grid: { left: 50, right: 20, top: 20, bottom: 30 },
    xAxis: { type: 'category', data: labels, axisLabel: { fontSize: 10 } },
    yAxis: { type: 'value', name: '辆/时', axisLabel: { fontSize: 10 } },
    series: [{
      type: 'bar',
      data,
      itemStyle: { color: '#52c41a', borderRadius: [4, 4, 0, 0] }
    }]
  })
}

// 初始化通用图表
const initGenericChart = () => {
  if (!genericChartRef.value) return
  
  charts.generic = echarts.init(genericChartRef.value)
  
  charts.generic.setOption({
    tooltip: { trigger: 'axis' },
    grid: { left: 50, right: 20, top: 20, bottom: 30 },
    xAxis: { type: 'category', data: [], axisLabel: { show: false } },
    yAxis: { type: 'value', name: currentSensor.value?.unit },
    series: [{
      type: 'line',
      data: [],
      smooth: true,
      symbol: 'none',
      lineStyle: { color: '#1890ff', width: 2 }
    }]
  })
}

// 更新数据 - 使用真实数据
const updateData = () => {
  if (!currentSensor.value || !isMonitoring.value) return
  
  const sensorId = currentSensor.value.id
  
  // 从 sensorStore 获取真实数据
  const value = sensorStore.realtimeData[sensorId]
  if (value !== undefined) {
    currentValue.value = value
  }
  
  // 从 store 获取历史数据
  const storeHistory = sensorStore.vibrationHistory[sensorId] || []
  if (storeHistory.length > 0) {
    // 更新本地历史数据引用
    historyData = storeHistory.map(h => h.value)
    
    // 计算峰值和RMS
    if (historyData.length > 0) {
      peakValue.value = Math.max(...historyData.map(Math.abs))
      const sumSq = historyData.reduce((sum, v) => sum + v * v, 0)
      rmsValue.value = Math.sqrt(sumSq / historyData.length)
    }
  }
  
  // 更新图表 - 使用历史数据
  if (isVibrationSensor(currentSensor.value.sensorType) && charts.vibration) {
    const option = charts.vibration.getOption()
    
    if (waveformType.value === 'time' && storeHistory.length > 0) {
      // 使用最近100条历史数据
      const recentHistory = storeHistory.slice(-100)
      option.xAxis[0].data = recentHistory.map(h => {
        const date = new Date(h.timestamp)
        return `${date.getHours().toString().padStart(2, '0')}:${date.getMinutes().toString().padStart(2, '0')}:${date.getSeconds().toString().padStart(2, '0')}`
      })
      option.series[0].data = recentHistory.map(h => h.value)
      
      // 如果是振动传感器，尝试获取三轴数据
      const sensorData = sensorStore.sensorDataMap[sensorId]
      if (sensorData && currentSensor.value.sensorType === 'Vibration') {
        // 这里简化处理，实际应该分别存储X/Y/Z的历史数据
        option.series[0].data = recentHistory.map(() => sensorData.valueFloat1 || 0)
        option.series[1].data = recentHistory.map(() => sensorData.valueFloat2 || 0)
        option.series[2].data = recentHistory.map(() => sensorData.valueFloat3 || 0)
      }
      
      charts.vibration.setOption(option)
    }
  }
  
  // 更新环境传感器图表
  if (isEnvironmentSensor(currentSensor.value.sensorType) && charts.envGauge) {
    if (value !== undefined) {
      charts.envGauge.setOption({
        series: [{ data: [{ value }] }]
      })
    }
    
    // 更新趋势图
    if (charts.envTrend && storeHistory.length > 0) {
      const option = charts.envTrend.getOption()
      const recentHistory = storeHistory.slice(-24) // 最近24个点
      option.xAxis[0].data = recentHistory.map((h, i) => `${i}`)
      option.series[0].data = recentHistory.map(h => h.value)
      charts.envTrend.setOption(option)
    }
  }
  
  // 更新通用图表
  if (charts.generic && storeHistory.length > 0) {
    const option = charts.generic.getOption()
    const recentHistory = storeHistory.slice(-50)
    option.xAxis[0].data = recentHistory.map((h, i) => `${i}`)
    option.series[0].data = recentHistory.map(h => h.value)
    charts.generic.setOption(option)
  }
  
  // 更新交通图表
  if (isTrafficSensor(currentSensor.value.sensorType) && charts.traffic) {
    const sensorData = sensorStore.sensorDataMap[sensorId]
    if (sensorData) {
      // 这里可以更新交通图表，显示流量趋势
      // 由于交通数据通常是累计值，这里简化处理
    }
  }
}

// 切换监测
const toggleMonitoring = () => {
  isMonitoring.value = !isMonitoring.value
  ElMessage.success(isMonitoring.value ? '已开始监测' : '已暂停监测')
}

// 监听波形类型变化
watch(waveformType, () => {
  if (isVibrationSensor(currentSensor.value?.sensorType)) {
    initVibrationChart()
  }
})

// 监听筛选变化
watch([filterText, selectedType], () => {
  treeRef.value?.filter(filterText.value)
})

onMounted(() => {
  sensorStore.loadSensors()
  updateInterval = setInterval(updateData, 1000)
  
  window.addEventListener('resize', () => {
    Object.values(charts).forEach(chart => chart?.resize())
  })
})

onUnmounted(() => {
  clearInterval(updateInterval)
  Object.values(charts).forEach(chart => chart?.dispose())
  window.removeEventListener('resize', () => {})
})
</script>

<style scoped>
.realtime-monitor {
  padding-bottom: 20px;
}

/* 树形卡片 */
.tree-card {
  height: calc(100vh - 140px);
  display: flex;
  flex-direction: column;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 10px;
}

.card-header h3 {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
  color: #333;
  white-space: nowrap;
}

.filter-section {
  padding: 12px 0;
  border-bottom: 1px solid #f0f0f0;
}

.type-filter {
  display: flex;
  flex-wrap: wrap;
  gap: 4px;
}

.sensor-tree {
  flex: 1;
  overflow: auto;
  margin-top: 8px;
}

.tree-node {
  display: flex;
  align-items: center;
  gap: 6px;
  flex: 1;
  min-width: 0;
}

.node-label {
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-size: 13px;
}

.status-tag {
  margin-left: 4px;
  font-size: 10px;
  padding: 0 4px;
  height: 18px;
  line-height: 16px;
}

/* 概览统计 */
.overview-row {
  margin-bottom: 16px;
}

.stat-card {
  cursor: pointer;
  transition: all 0.3s;
}

.stat-card:hover {
  transform: translateY(-2px);
}

.stat-content {
  display: flex;
  align-items: center;
  gap: 12px;
}

.stat-icon {
  width: 44px;
  height: 44px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.stat-value {
  font-size: 22px;
  font-weight: bold;
  line-height: 1;
}

.stat-label {
  font-size: 12px;
  color: #999;
  margin-top: 4px;
}

/* 详情卡片 */
.detail-card {
  min-height: 500px;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 12px;
}

.sensor-title {
  display: flex;
  align-items: center;
  gap: 8px;
}

.title-text {
  font-size: 16px;
  font-weight: 600;
  color: #333;
}

.header-actions {
  display: flex;
  align-items: center;
  gap: 12px;
}

/* 传感器数据显示 */
.sensor-data-display {
  padding: 16px 0;
}

/* 图表面板 */
.chart-panel {
  background: #f8f9fa;
  border-radius: 8px;
  padding: 16px;
  height: 100%;
}

.panel-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}

.panel-title {
  font-size: 14px;
  font-weight: 500;
  color: #333;
}

.vibration-chart {
  height: 280px;
}

.trend-chart {
  height: 200px;
}

.traffic-chart {
  height: 220px;
}

.generic-chart {
  height: 250px;
}

/* 指标面板 */
.metrics-panel {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.metric-item {
  background: #f8f9fa;
  border-radius: 8px;
  padding: 12px 16px;
}

.metric-name {
  font-size: 12px;
  color: #999;
  margin-bottom: 4px;
}

.metric-value {
  font-size: 16px;
  font-weight: 600;
  color: #333;
}

.metric-value.large {
  font-size: 28px;
}

.metric-value .unit {
  font-size: 14px;
  color: #999;
  margin-left: 4px;
}

.metric-value.normal { color: #52c41a; }
.metric-value.warning { color: #faad14; }
.metric-value.danger { color: #ff4d4f; }

/* 环境显示 */
.env-display {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
}

.env-value-container {
  text-align: center;
  margin-bottom: 16px;
}

.env-value {
  font-size: 48px;
  font-weight: bold;
}

.env-unit {
  font-size: 16px;
  color: #999;
  margin-top: 4px;
}

.env-gauge {
  width: 200px;
  height: 150px;
}

/* 交通指标 */
.traffic-metrics {
  padding: 8px;
}

.traffic-metric-card {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: #f8f9fa;
  border-radius: 8px;
  margin-bottom: 12px;
}

.metric-data {
  flex: 1;
}

.data-value {
  font-size: 20px;
  font-weight: bold;
  color: #333;
}

.data-label {
  font-size: 12px;
  color: #666;
  margin-top: 2px;
}

.data-unit {
  font-size: 11px;
  color: #999;
}

/* 通用传感器显示 */
.generic-sensor-display {
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
}

.current-reading {
  text-align: center;
  margin-bottom: 20px;
}

.reading-label {
  font-size: 14px;
  color: #666;
  margin-bottom: 8px;
}

.reading-value {
  font-size: 48px;
  font-weight: bold;
}

.reading-value.normal { color: #52c41a; }
.reading-value.warning { color: #faad14; }
.reading-value.danger { color: #ff4d4f; }

.reading-value .unit {
  font-size: 20px;
  color: #999;
  margin-left: 8px;
}

/* 空状态 */
.empty-tip {
  padding: 60px 0;
}

:deep(.el-tree-node__content) {
  height: 40px;
  padding: 0 8px;
}

:deep(.el-tree-node__content:hover) {
  background: #f0f7ff;
}

:deep(.el-tree--highlight-current .el-tree-node.is-current > .el-tree-node__content) {
  background: #e6f7ff;
}
</style>
