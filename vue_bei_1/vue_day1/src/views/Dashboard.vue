<template>
  <div class="dashboard">
    <!-- 第一行：健康指数 + 关键指标 -->
    <el-row :gutter="16" class="kpi-row">
      <!-- 综合健康指数 -->
      <el-col :xs="24" :sm="12" :md="6">
        <el-card shadow="hover" class="health-card">
          <div class="health-content">
            <div class="health-chart" ref="healthChartRef"></div>
            <div class="health-info">
              <div class="health-label">综合健康指数</div>
              <div class="health-status" :style="{ color: healthStatus.color }">
                {{ healthStatus.label }}
              </div>
              <div class="health-time">更新: {{ lastUpdateTime }}</div>
            </div>
          </div>
        </el-card>
      </el-col>

      <!-- 关键指标卡片 -->
      <el-col :xs="24" :sm="12" :md="4" v-for="(kpi, index) in kpiCards" :key="index">
        <el-card shadow="hover" class="kpi-card" @click="navigateToDetail(kpi.route)">
          <div class="kpi-content">
            <div class="kpi-icon" :style="{ background: kpi.bgColor }">
              <el-icon :size="24" :color="kpi.iconColor">
                <component :is="kpi.icon" />
              </el-icon>
            </div>
            <div class="kpi-info">
              <div class="kpi-value" :style="{ color: kpi.valueColor }">{{ kpi.value }}</div>
              <div class="kpi-unit">{{ kpi.unit }}</div>
              <div class="kpi-label">{{ kpi.label }}</div>
            </div>
          </div>
          <div class="kpi-trend" v-if="kpi.trend">
            <el-tag :type="kpi.trend > 0 ? 'danger' : 'success'" size="small">
              {{ kpi.trend > 0 ? '↑' : '↓' }} {{ Math.abs(kpi.trend) }}%
            </el-tag>
            <span class="trend-label">较昨日</span>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 第二行：环境传感器监控 -->
    <el-row :gutter="16" class="section-row">
      <el-col :span="24">
        <el-card shadow="hover" class="section-card">
          <template #header>
            <div class="card-header">
              <div class="header-left">
                <el-icon :size="20" color="#1890ff"><Sunny /></el-icon>
                <span class="header-title">环境传感器监控</span>
              </div>
              <el-tag type="info" size="small" effect="plain">每30秒更新</el-tag>
            </div>
          </template>
          <el-row :gutter="12">
            <!-- 温度 -->
            <el-col :xs="24" :sm="8" :md="8">
              <div class="sensor-panel">
                <div class="sensor-title">
                  <el-icon><Thermometer /></el-icon>
                  温度监测
                </div>
                <div class="sensor-values">
                  <div v-for="(temp, idx) in envData.temperature" :key="idx" class="sensor-item">
                    <span class="sensor-name">{{ temp.name }}</span>
                    <span class="sensor-value" :class="getTempClass(temp.value)">{{ temp.value }}°C</span>
                  </div>
                </div>
                <div ref="tempChartRef" class="mini-chart"></div>
              </div>
            </el-col>
            <!-- 湿度 -->
            <el-col :xs="24" :sm="8" :md="8">
              <div class="sensor-panel">
                <div class="sensor-title">
                  <el-icon><Water /></el-icon>
                  湿度监测
                </div>
                <div class="gauge-container">
                  <div ref="humidityGaugeRef" class="gauge-chart"></div>
                  <div class="gauge-value">{{ envData.humidity }}%</div>
                </div>
              </div>
            </el-col>
            <!-- 风速风向 -->
            <el-col :xs="24" :sm="8" :md="8">
              <div class="sensor-panel">
                <div class="sensor-title">
                  <el-icon><Wind /></el-icon>
                  风速风向
                </div>
                <div class="wind-container">
                  <div ref="windRoseRef" class="wind-rose"></div>
                  <div class="wind-info">
                    <div class="wind-speed">{{ envData.windSpeed }} m/s</div>
                    <div class="wind-direction">{{ envData.windDirection }}° {{ getWindDirectionText(envData.windDirection) }}</div>
                  </div>
                </div>
              </div>
            </el-col>

          </el-row>
        </el-card>
      </el-col>
    </el-row>

    <!-- 第三行：振动传感器监控 -->
    <el-row :gutter="16" class="section-row">
      <el-col :span="24">
        <el-card shadow="hover" class="section-card">
          <template #header>
            <div class="card-header">
              <div class="header-left">
                <el-icon :size="20" color="#ff4d4f"><Lightning /></el-icon>
                <span class="header-title">振动与结构监测</span>
              </div>
              <div class="header-actions">
                <el-radio-group v-model="vibrationView" size="small">
                  <el-radio-button label="acceleration">加速度</el-radio-button>
                  <el-radio-button label="displacement">位移</el-radio-button>
                  <el-radio-button label="strain">应变</el-radio-button>
                </el-radio-group>
                <el-tag type="success" size="small" effect="plain" class="live-tag">
                  <span class="live-dot"></span>实时
                </el-tag>
              </div>
            </div>
          </template>
          <el-row :gutter="12">
            <!-- 加速度曲线 -->
            <el-col :xs="24" :lg="12">
              <div class="vibration-panel">
                <div class="panel-subtitle">三轴加速度实时曲线</div>
                <div ref="accelerationChartRef" class="vibration-chart"></div>
              </div>
            </el-col>
            <!-- 频率、位移、应变 -->
            <el-col :xs="24" :lg="12">
              <el-row :gutter="8">
                <el-col :span="8">
                  <div class="metric-card">
                    <div class="metric-label">当前频率</div>
                    <div class="metric-value" :class="getFrequencyClass(structureData.frequency)">
                      {{ structureData.frequency }}
                    </div>
                    <div class="metric-unit">Hz</div>
                    <div class="metric-baseline">基线: {{ structureData.frequencyBaseline }}Hz</div>
                    <div class="metric-deviation" :class="getDeviationClass(structureData.frequencyDeviation)">
                      {{ structureData.frequencyDeviation > 0 ? '+' : '' }}{{ structureData.frequencyDeviation }}%
                    </div>
                  </div>
                </el-col>
                <el-col :span="8">
                  <div class="metric-card">
                    <div class="metric-label">最大位移</div>
                    <div class="metric-value" :class="getDisplacementClass(structureData.displacement)">
                      {{ structureData.displacement }}
                    </div>
                    <div class="metric-unit">mm</div>
                    <div class="metric-threshold">阈值: {{ structureData.displacementThreshold }}mm</div>
                    <el-progress 
                      :percentage="getDisplacementPercent(structureData.displacement, structureData.displacementThreshold)" 
                      :color="getProgressColor"
                      :show-text="false"
                      class="metric-progress"
                    />
                  </div>
                </el-col>
                <el-col :span="8">
                  <div class="metric-card">
                    <div class="metric-label">最大应变</div>
                    <div class="metric-value" :class="getStrainClass(structureData.strain)">
                      {{ structureData.strain }}
                    </div>
                    <div class="metric-unit">µε</div>
                    <div class="metric-threshold">阈值: {{ structureData.strainThreshold }}µε</div>
                    <el-progress 
                      :percentage="getStrainPercent(structureData.strain, structureData.strainThreshold)" 
                      :color="getProgressColor"
                      :show-text="false"
                      class="metric-progress"
                    />
                  </div>
                </el-col>
              </el-row>
              <div class="vibration-panel" style="margin-top: 12px;">
                <div class="panel-subtitle">位移/应变趋势</div>
                <div ref="structureChartRef" class="structure-chart"></div>
              </div>
            </el-col>
          </el-row>
        </el-card>
      </el-col>
    </el-row>

    <!-- 第四行：交通传感器 + 报警摘要 -->
    <el-row :gutter="16" class="section-row">
      <!-- 交通传感器 -->
      <el-col :xs="24" :lg="12">
        <el-card shadow="hover" class="section-card">
          <template #header>
            <div class="card-header">
              <div class="header-left">
                <el-icon :size="20" color="#52c41a"><Car /></el-icon>
                <span class="header-title">交通监测</span>
              </div>
              <el-tag type="info" size="small" effect="plain">实时</el-tag>
            </div>
          </template>
          <el-row :gutter="12">
            <el-col :span="12">
              <div class="traffic-panel">
                <div class="traffic-title">车流量 (辆/小时)</div>
                <div ref="trafficChartRef" class="traffic-chart"></div>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="traffic-metrics">
                <div class="traffic-metric-item">
                  <div class="metric-icon" style="background: #e6f7ff;">
                    <el-icon :size="20" color="#1890ff"><Car /></el-icon>
                  </div>
                  <div class="metric-detail">
                    <div class="detail-value">{{ trafficData.flow }}</div>
                    <div class="detail-label">当前流量</div>
                  </div>
                </div>
                <div class="traffic-metric-item">
                  <div class="metric-icon" style="background: #f6ffed;">
                    <el-icon :size="20" color="#52c41a"><Timer /></el-icon>
                  </div>
                  <div class="metric-detail">
                    <div class="detail-value">{{ trafficData.speed }}</div>
                    <div class="detail-label">平均车速(km/h)</div>
                  </div>
                </div>
                <div class="traffic-metric-item">
                  <div class="metric-icon" style="background: #fff7e6;">
                    <el-icon :size="20" color="#fa8c16"><Rank /></el-icon>
                  </div>
                  <div class="metric-detail">
                    <div class="detail-value">{{ trafficData.intensity }}</div>
                    <div class="detail-label">交通强度</div>
                  </div>
                </div>
              </div>
            </el-col>
          </el-row>
        </el-card>
      </el-col>

      <!-- 报警摘要 -->
      <el-col :xs="24" :lg="12">
        <el-card shadow="hover" class="section-card alarm-summary-card">
          <template #header>
            <div class="card-header">
              <div class="header-left">
                <el-icon :size="20" color="#ff4d4f"><Warning /></el-icon>
                <span class="header-title">报警摘要</span>
                <el-badge :value="unprocessedAlarms.length" v-if="unprocessedAlarms.length > 0" class="alarm-badge"/>
              </div>
              <el-link type="primary" :underline="false" @click="$router.push('/alarm')">
                查看全部 <el-icon><ArrowRight /></el-icon>
              </el-link>
            </div>
          </template>
          <!-- 报警滚动条 -->
          <div class="alarm-ticker" v-if="latestAlarms.length > 0">
            <el-carousel height="32px" direction="vertical" :interval="3000" indicator-position="none">
              <el-carousel-item v-for="(alarm, idx) in unprocessedAlarms.slice(0, 3)" :key="idx">
                <div class="ticker-item" :class="`level-${alarm.severity.toLowerCase()}`">
                  <el-icon><WarningFilled /></el-icon>
                  <span>{{ alarm.message }}</span>
                  <span class="ticker-time">{{ formatTime(alarm.timestamp) }}</span>
                </div>
              </el-carousel-item>
            </el-carousel>
          </div>
          <!-- 报警列表 -->
          <div class="alarm-list">
            <div v-for="(alarm, idx) in latestAlarms.slice(0, 5)" :key="idx" class="alarm-item">
              <div class="alarm-level" :class="`level-${alarm.severity.toLowerCase()}`">
                {{ getSeverityText(alarm.severity) }}
              </div>
              <div class="alarm-content">
                <div class="alarm-message">{{ alarm.message }}</div>
                <div class="alarm-meta">
                  <span>{{ alarm.sensorName }}</span>
                  <span>{{ formatTime(alarm.timestamp) }}</span>
                </div>
              </div>
              <div class="alarm-status">
                <el-tag :type="alarm.status === 'processed' ? 'success' : 'danger'" size="small">
                  {{ alarm.status === 'processed' ? '已确认' : '未处理' }}
                </el-tag>
              </div>
            </div>
            <el-empty v-if="latestAlarms.length === 0" description="暂无报警记录" />
          </div>
          <!-- 报警趋势图 -->
          <div ref="alarmTrendChartRef" class="alarm-trend-chart"></div>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted, watch, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import * as echarts from 'echarts'
import { useBridgeStore } from '@/stores/bridge'
import { useSensorStore } from '@/stores/sensor'
import { useAlertStore } from '@/stores/alert'
import {
  TrendCharts, Warning, Connection, CircleCheck,
  Clock, ArrowRight, Sunny, Water, Wind, Lightning,
  Car, Timer, Rank, WarningFilled, Thermometer
} from '@element-plus/icons-vue'

const router = useRouter()
const bridgeStore = useBridgeStore()
const sensorStore = useSensorStore()
const alertStore = useAlertStore()

// 图表实例
const healthChartRef = ref()
const tempChartRef = ref()
const humidityGaugeRef = ref()
const windRoseRef = ref()
const accelerationChartRef = ref()
const structureChartRef = ref()
const trafficChartRef = ref()
const alarmTrendChartRef = ref()

let charts = {}
let updateInterval = null

// 视图状态
const vibrationView = ref('acceleration')
const lastUpdateTime = ref('--:--:--')

// 健康指数数据
const healthIndex = ref(89)
const healthStatus = computed(() => {
  if (healthIndex.value >= 90) return { label: '优秀', color: '#52c41a' }
  if (healthIndex.value >= 75) return { label: '良好', color: '#faad14' }
  if (healthIndex.value >= 60) return { label: '一般', color: '#fa8c16' }
  return { label: '较差', color: '#ff4d4f' }
})

// 关键指标卡片
const kpiCards = computed(() => [
  {
    icon: 'TrendCharts',
    label: '当前频率',
    value: structureData.value.frequency,
    unit: 'Hz',
    bgColor: '#e6f7ff',
    iconColor: '#1890ff',
    valueColor: '#1890ff',
    trend: -2.5,
    route: '/realtime'
  },
  {
    icon: 'Connection',
    label: '最大位移',
    value: structureData.value.displacement,
    unit: 'mm',
    bgColor: '#f6ffed',
    iconColor: '#52c41a',
    valueColor: getDisplacementClass(structureData.value.displacement) === 'normal' ? '#52c41a' : '#ff4d4f',
    route: '/realtime'
  },
  {
    icon: 'CircleCheck',
    label: '最大应变',
    value: structureData.value.strain,
    unit: 'µε',
    bgColor: '#fff7e6',
    iconColor: '#fa8c16',
    valueColor: getStrainClass(structureData.value.strain) === 'normal' ? '#52c41a' : '#ff4d4f',
    route: '/realtime'
  },
  {
    icon: 'Wind',
    label: '当前风速',
    value: envData.value.windSpeed,
    unit: 'm/s',
    bgColor: '#f0f5ff',
    iconColor: '#722ed1',
    valueColor: '#722ed1',
    route: '/realtime'
  },
  {
    icon: 'Car',
    label: '车流量',
    value: trafficData.value.flow,
    unit: '辆/时',
    bgColor: '#fff2f0',
    iconColor: '#ff4d4f',
    valueColor: '#ff4d4f',
    route: '/history'
  }
])

// 环境数据 - 从传感器数据计算
const envData = computed(() => {
  const sensors = sensorStore.sensorList
  const data = {
    temperature: [],
    humidity: 0,
    windSpeed: 0,
    windDirection: 0
  }
  
  console.log('Dashboard: sensorList', sensors.length, '个传感器')
  console.log('Dashboard: realtimeData', sensorStore.realtimeData)
  console.log('Dashboard: 第一个传感器类型:', sensors[0]?.sensorType)
  
  // 获取温度传感器数据 (sensorType 是字符串)
  const tempSensors = sensors.filter(s => s.sensorType === 'Temperature')
  console.log('Dashboard: 温度传感器', tempSensors.length, '个')
  tempSensors.forEach(s => {
    const sensorId = s.sensorId.toString()
    const value = sensorStore.realtimeData[sensorId]
    console.log(`Dashboard: 温度传感器 ${s.sensorCode} (ID:${sensorId}) = ${value}`)
    if (value !== undefined && value !== null) {
      data.temperature.push({
        name: s.location || s.sensorName,
        value: Number(value).toFixed(1)
      })
    }
  })
  
  // 获取湿度
  const humiditySensor = sensors.find(s => s.sensorType === 'Humidity')
  if (humiditySensor) {
    const sensorId = humiditySensor.sensorId.toString()
    const value = sensorStore.realtimeData[sensorId]
    console.log(`Dashboard: 湿度传感器 ${humiditySensor.sensorCode} (ID:${sensorId}) = ${value}`)
    if (value !== undefined && value !== null) data.humidity = Number(value).toFixed(0)
  }
  
  // 获取风速风向
  const windSensor = sensors.find(s => s.sensorType === 'WindSpeed')
  if (windSensor) {
    const sensorId = windSensor.sensorId.toString()
    const sensorData = sensorStore.sensorDataMap[sensorId]
    console.log(`Dashboard: 风速传感器 ${windSensor.sensorCode} (ID:${sensorId}) = `, sensorData)
    if (sensorData) {
      data.windSpeed = Number(sensorData.valueFloat1 || 0).toFixed(1)
      data.windDirection = Number(sensorData.valueFloat2 || 0).toFixed(0)
    }
  }
  
  // 如果没有真实数据，显示"--"
  if (data.temperature.length === 0) {
    data.temperature = [{ name: '等待数据...', value: '--' }]
  }
  if (data.humidity === 0) data.humidity = '--'
  if (data.windSpeed === 0) data.windSpeed = '--'
  
  return data
})

// 结构数据 - 从传感器数据计算
const structureData = computed(() => {
  const sensors = sensorStore.sensorList
  const data = {
    frequency: 0,
    frequencyBaseline: 0.85,
    frequencyDeviation: 0,
    displacement: 0,
    displacementThreshold: 150,
    strain: 0,
    strainThreshold: 2000
  }
  
  // 获取振动传感器数据 (sensorType 是字符串)
  const vibrationSensor = sensors.find(s => s.sensorType === 'Vibration')
  if (vibrationSensor) {
    const sensorId = vibrationSensor.sensorId.toString()
    const sensorData = sensorStore.sensorDataMap[sensorId]
    console.log('Dashboard: 振动传感器', sensorId, sensorData)
    if (sensorData) {
      // 频率在 valueFloat4
      data.frequency = Number(sensorData.valueFloat4 || 0).toFixed(2)
      // 计算偏差
      data.frequencyDeviation = ((data.frequency - data.frequencyBaseline) / data.frequencyBaseline * 100).toFixed(1)
    }
  }
  
  // 获取位移传感器数据
  const displacementSensor = sensors.find(s => s.sensorType === 'Displacement')
  if (displacementSensor) {
    const sensorId = displacementSensor.sensorId.toString()
    const value = sensorStore.realtimeData[sensorId]
    console.log('Dashboard: 位移传感器', sensorId, value)
    if (value !== undefined && value !== null) {
      data.displacement = Number(value).toFixed(2)
      data.displacementThreshold = displacementSensor.maxRange || 150
    }
  }
  
  // 获取应变传感器数据
  const strainSensor = sensors.find(s => s.sensorType === 'Strain')
  if (strainSensor) {
    const sensorId = strainSensor.sensorId.toString()
    const value = sensorStore.realtimeData[sensorId]
    console.log('Dashboard: 应变传感器', sensorId, value)
    if (value !== undefined && value !== null) {
      data.strain = Number(value).toFixed(0)
      data.strainThreshold = strainSensor.maxRange || 2000
    }
  }
  
  return data
})

// 交通数据 - 从传感器数据计算
const trafficData = computed(() => {
  const sensors = sensorStore.sensorList
  const data = {
    flow: 0,
    speed: 0,
    intensity: 0
  }
  
  // 获取交通流量传感器 (sensorType 是字符串)
  const trafficSensor = sensors.find(s => s.sensorType === 'TrafficFlow')
  if (trafficSensor) {
    const sensorId = trafficSensor.sensorId.toString()
    const sensorData = sensorStore.sensorDataMap[sensorId]
    console.log('Dashboard: 交通流量传感器', sensorId, sensorData)
    if (sensorData) {
      data.flow = sensorData.valueInt1 || 0
    }
  }
  
  // 获取车速传感器
  const speedSensor = sensors.find(s => s.sensorType === 'VehicleSpeed')
  if (speedSensor) {
    const sensorId = speedSensor.sensorId.toString()
    const value = sensorStore.realtimeData[sensorId]
    console.log('Dashboard: 车速传感器', sensorId, value)
    if (value !== undefined && value !== null) data.speed = Number(value).toFixed(0)
  }
  
  // 获取交通强度
  const intensitySensor = sensors.find(s => s.sensorType === 'TrafficIntensity')
  if (intensitySensor) {
    const sensorId = intensitySensor.sensorId.toString()
    const sensorData = sensorStore.sensorDataMap[sensorId]
    console.log('Dashboard: 交通强度传感器', sensorId, sensorData)
    if (sensorData) {
      data.intensity = Number(sensorData.valueFloat2 || 0).toFixed(0)
    }
  }
  
  return data
})

// 报警数据
const latestAlarms = computed(() => alertStore.alarms.slice(0, 10))
const unprocessedAlarms = computed(() => alertStore.alarms.filter(a => a.status === 'unprocessed'))

// 初始化所有图表
const initCharts = () => {
  nextTick(() => {
    initHealthChart()
    initTempChart()
    initHumidityGauge()
    initWindRose()
    initAccelerationChart()
    initStructureChart()
    initTrafficChart()
    initAlarmTrendChart()
  })
}

// 健康指数仪表盘
const initHealthChart = () => {
  if (!healthChartRef.value) return
  charts.health = echarts.init(healthChartRef.value)
  charts.health.setOption({
    series: [{
      type: 'gauge',
      startAngle: 180,
      endAngle: 0,
      min: 0,
      max: 100,
      radius: '90%',
      center: ['50%', '70%'],
      splitNumber: 5,
      itemStyle: { color: healthStatus.value.color },
      progress: { show: true, width: 12 },
      pointer: { show: false },
      axisLine: { lineStyle: { width: 12, color: [[1, '#e8e8e8']] } },
      axisTick: { show: false },
      splitLine: { show: false },
      axisLabel: { show: false },
      detail: {
        valueAnimation: true,
        fontSize: 28,
        fontWeight: 'bold',
        offsetCenter: [0, '-10%'],
        formatter: '{value}'
      },
      data: [{ value: healthIndex.value }]
    }]
  })
}

// 温度趋势图
const initTempChart = () => {
  if (!tempChartRef.value) return
  charts.temp = echarts.init(tempChartRef.value)
  charts.temp.setOption({
    grid: { left: 0, right: 0, top: 5, bottom: 5 },
    xAxis: { type: 'category', show: false, data: Array(20).fill('') },
    yAxis: { type: 'value', show: false, min: 15, max: 30 },
    series: [{
      data: Array(20).fill(0).map(() => 20 + Math.random() * 5),
      type: 'line',
      smooth: true,
      symbol: 'none',
      lineStyle: { color: '#1890ff', width: 2 },
      areaStyle: { color: 'rgba(24,144,255,0.1)' }
    }]
  })
}

// 湿度仪表盘
const initHumidityGauge = () => {
  if (!humidityGaugeRef.value) return
  charts.humidity = echarts.init(humidityGaugeRef.value)
  const initialValue = typeof envData.value.humidity === 'number' ? envData.value.humidity : 0
  charts.humidity.setOption({
    series: [{
      type: 'gauge',
      startAngle: 180,
      endAngle: 0,
      min: 0,
      max: 100,
      radius: '90%',
      center: ['50%', '70%'],
      splitNumber: 4,
      axisLine: {
        lineStyle: {
          width: 8,
          color: [
            [0.3, '#52c41a'],
            [0.7, '#1890ff'],
            [1, '#ff4d4f']
          ]
        }
      },
      pointer: { length: '50%', width: 3 },
      axisTick: { show: false },
      splitLine: { show: false },
      axisLabel: { show: false },
      detail: { show: false },
      data: [{ value: initialValue }]
    }]
  })
}

// 风向玫瑰图
const initWindRose = () => {
  if (!windRoseRef.value) return
  charts.wind = echarts.init(windRoseRef.value)
  const initialDirection = typeof envData.value.windDirection === 'number' ? envData.value.windDirection : 0
  charts.wind.setOption({
    series: [{
      type: 'gauge',
      radius: '80%',
      startAngle: 90,
      endAngle: -270,
      pointer: { show: true, length: '60%', width: 4, itemStyle: { color: '#1890ff' } },
      progress: { show: false },
      detail: { show: false },
      data: [{ value: initialDirection }],
      axisLine: { lineStyle: { width: 1, color: [[1, '#ddd']] } },
      axisTick: { show: true, length: 5, lineStyle: { color: '#999' } },
      splitLine: { show: true, length: 8, lineStyle: { color: '#999' } },
      axisLabel: { show: true, distance: 10, formatter: (v) => ['N', '', 'E', '', 'S', '', 'W', ''][v / 45] || '' }
    }]
  })
}

// 加速度曲线
const initAccelerationChart = () => {
  if (!accelerationChartRef.value) return
  charts.acceleration = echarts.init(accelerationChartRef.value)
  charts.acceleration.setOption({
    tooltip: { trigger: 'axis' },
    legend: { data: ['X轴', 'Y轴', 'Z轴'], bottom: 0, textStyle: { fontSize: 11 } },
    grid: { left: 50, right: 20, top: 20, bottom: 40 },
    xAxis: { 
      type: 'category', 
      boundaryGap: false, 
      data: Array(20).fill('').map((_, i) => i),
      axisLabel: { show: false },
      axisLine: { show: false },
      axisTick: { show: false }
    },
    yAxis: { 
      type: 'value', 
      name: '加速度(g)', 
      axisLabel: { fontSize: 10 },
      splitLine: { lineStyle: { color: '#f0f0f0' } }
    },
    series: [
      { name: 'X轴', type: 'line', smooth: true, showSymbol: false, lineStyle: { color: '#ff4d4f', width: 2 }, data: Array(20).fill(0) },
      { name: 'Y轴', type: 'line', smooth: true, showSymbol: false, lineStyle: { color: '#52c41a', width: 2 }, data: Array(20).fill(0) },
      { name: 'Z轴', type: 'line', smooth: true, showSymbol: false, lineStyle: { color: '#1890ff', width: 2 }, data: Array(20).fill(0) }
    ]
  })
}

// 结构趋势图
const initStructureChart = () => {
  if (!structureChartRef.value) return
  charts.structure = echarts.init(structureChartRef.value)
  charts.structure.setOption({
    tooltip: { trigger: 'axis' },
    legend: { data: ['位移', '应变'], bottom: 0, textStyle: { fontSize: 11 } },
    grid: { left: 45, right: 45, top: 15, bottom: 35 },
    xAxis: { 
      type: 'category', 
      boundaryGap: false, 
      data: Array(20).fill('').map((_, i) => i),
      axisLabel: { show: false },
      axisLine: { show: false },
      axisTick: { show: false }
    },
    yAxis: [
      { type: 'value', name: 'mm', position: 'left', axisLabel: { fontSize: 10 }, splitLine: { lineStyle: { color: '#f0f0f0' } } },
      { type: 'value', name: 'µε', position: 'right', axisLabel: { fontSize: 10 }, splitLine: { show: false } }
    ],
    series: [
      { name: '位移', type: 'line', smooth: true, showSymbol: false, yAxisIndex: 0, lineStyle: { color: '#faad14', width: 2 }, data: Array(20).fill(0) },
      { name: '应变', type: 'line', smooth: true, showSymbol: false, yAxisIndex: 1, lineStyle: { color: '#722ed1', width: 2 }, data: Array(20).fill(0) }
    ]
  })
}

// 交通流量图
const initTrafficChart = () => {
  if (!trafficChartRef.value) return
  charts.traffic = echarts.init(trafficChartRef.value)
  charts.traffic.setOption({
    tooltip: { trigger: 'axis' },
    grid: { left: 40, right: 10, top: 10, bottom: 25 },
    xAxis: { type: 'category', data: Array(12).fill(0).map((_, i) => `${i * 2}:00`), axisLabel: { fontSize: 10 } },
    yAxis: { type: 'value', axisLabel: { fontSize: 10 } },
    series: [{
      data: [1200, 1500, 1800, 2200, 2800, 3200, 3500, 3200, 2800, 2200, 1800, 1500],
      type: 'bar',
      itemStyle: { color: '#52c41a', borderRadius: [4, 4, 0, 0] }
    }]
  })
}

// 报警趋势图
const initAlarmTrendChart = () => {
  if (!alarmTrendChartRef.value) return
  charts.alarmTrend = echarts.init(alarmTrendChartRef.value)
  charts.alarmTrend.setOption({
    tooltip: { trigger: 'axis' },
    grid: { left: 30, right: 10, top: 5, bottom: 20 },
    xAxis: { type: 'category', data: Array(7).fill(0).map((_, i) => `${i * 4}h`), axisLabel: { fontSize: 9 } },
    yAxis: { type: 'value', minInterval: 1, axisLabel: { fontSize: 9 } },
    series: [
      { name: '红色', type: 'bar', stack: 'total', data: [1, 0, 2, 1, 0, 1, 0], itemStyle: { color: '#ff4d4f' } },
      { name: '橙色', type: 'bar', stack: 'total', data: [2, 1, 1, 2, 1, 2, 1], itemStyle: { color: '#fa8c16' } },
      { name: '黄色', type: 'bar', stack: 'total', data: [3, 2, 4, 3, 2, 3, 2], itemStyle: { color: '#faad14' } }
    ]
  })
}

// 图表数据缓冲区 - 用于实现流畅滚动效果
const chartDataBuffers = {
  acceleration: { x: [], y: [], z: [], time: [] },
  structure: { displacement: [], strain: [], time: [] },
  temp: { value: [], time: [] }
}

const MAX_DATA_POINTS = 50

// 更新图表数据 - 使用真实数据
const updateCharts = () => {
  const now = new Date()
  lastUpdateTime.value = `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}:${now.getSeconds().toString().padStart(2, '0')}`

  // 获取振动传感器数据 - 使用滚动更新
  const vibrationSensor = sensorStore.sensorList.find(s => s.sensorType === 'Vibration')
  if (vibrationSensor && charts.acceleration) {
    const sensorId = vibrationSensor.sensorId.toString()
    const sensorData = sensorStore.sensorDataMap[sensorId]
    
    if (sensorData) {
      const buffer = chartDataBuffers.acceleration
      const timeStr = `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}:${now.getSeconds().toString().padStart(2, '0')}`
      
      // 添加新数据点
      buffer.x.push(sensorData.valueFloat1 || 0)
      buffer.y.push(sensorData.valueFloat2 || 0)
      buffer.z.push(sensorData.valueFloat3 || 0)
      buffer.time.push(timeStr)
      
      // 保持固定长度，移除旧数据
      if (buffer.x.length > MAX_DATA_POINTS) {
        buffer.x.shift()
        buffer.y.shift()
        buffer.z.shift()
        buffer.time.shift()
      }
      
      charts.acceleration.setOption({
        xAxis: { data: buffer.time },
        series: [
          { data: buffer.x },
          { data: buffer.y },
          { data: buffer.z }
        ]
      })
    }
  }

  // 获取位移和应变传感器数据 - 使用滚动更新
  const displacementSensor = sensorStore.sensorList.find(s => s.sensorType === 'Displacement')
  const strainSensor = sensorStore.sensorList.find(s => s.sensorType === 'Strain')
  
  if (charts.structure) {
    const buffer = chartDataBuffers.structure
    const timeStr = `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}:${now.getSeconds().toString().padStart(2, '0')}`
    let hasNewData = false
    
    // 获取位移数据
    if (displacementSensor) {
      const sensorId = displacementSensor.sensorId.toString()
      const value = sensorStore.realtimeData[sensorId]
      if (value !== undefined) {
        buffer.displacement.push(Number(value))
        hasNewData = true
      } else {
        buffer.displacement.push(buffer.displacement.length > 0 ? buffer.displacement[buffer.displacement.length - 1] : 0)
      }
    }
    
    // 获取应变数据
    if (strainSensor) {
      const sensorId = strainSensor.sensorId.toString()
      const value = sensorStore.realtimeData[sensorId]
      if (value !== undefined) {
        buffer.strain.push(Number(value))
        hasNewData = true
      } else {
        buffer.strain.push(buffer.strain.length > 0 ? buffer.strain[buffer.strain.length - 1] : 0)
      }
    }
    
    if (hasNewData || buffer.time.length === 0) {
      buffer.time.push(timeStr)
      
      // 保持固定长度
      if (buffer.time.length > MAX_DATA_POINTS) {
        buffer.time.shift()
        if (buffer.displacement.length > 0) buffer.displacement.shift()
        if (buffer.strain.length > 0) buffer.strain.shift()
      }
      
      charts.structure.setOption({
        xAxis: { data: buffer.time },
        series: [
          { data: [...buffer.displacement] },
          { data: [...buffer.strain] }
        ]
      })
    }
  }
  
  // 更新温度图表 - 使用滚动更新
  const tempSensors = sensorStore.sensorList.filter(s => s.sensorType === 'Temperature')
  if (tempSensors.length > 0 && charts.temp) {
    const firstTempSensor = tempSensors[0]
    const sensorId = firstTempSensor.sensorId.toString()
    const value = sensorStore.realtimeData[sensorId]
    
    if (value !== undefined) {
      const buffer = chartDataBuffers.temp
      
      buffer.value.push(Number(value))
      // 保持固定长度
      if (buffer.value.length > 20) {
        buffer.value.shift()
      }
      
      charts.temp.setOption({
        series: [{ data: [...buffer.value] }]
      })
    }
  }
  
  // 更新湿度仪表盘
  const humiditySensor = sensorStore.sensorList.find(s => s.sensorType === 'Humidity')
  if (humiditySensor && charts.humidity) {
    const sensorId = humiditySensor.sensorId.toString()
    const value = sensorStore.realtimeData[sensorId]
    if (value !== undefined) {
      charts.humidity.setOption({
        series: [{ data: [{ value: Number(value) }] }]
      })
    }
  }
  
  // 更新风向玫瑰图
  const windSensor = sensorStore.sensorList.find(s => s.sensorType === 'WindSpeed')
  if (windSensor && charts.wind) {
    const sensorId = windSensor.sensorId.toString()
    const sensorData = sensorStore.sensorDataMap[sensorId]
    if (sensorData && sensorData.valueFloat2) {
      charts.wind.setOption({
        series: [{ data: [{ value: Number(sensorData.valueFloat2) }] }]
      })
    }
  }
}

// 工具函数
const getTempClass = (temp) => {
  if (temp < 0) return 'cold'
  if (temp > 35) return 'hot'
  return 'normal'
}

const getWindDirectionText = (deg) => {
  const directions = ['北', '东北', '东', '东南', '南', '西南', '西', '西北']
  return directions[Math.round(deg / 45) % 8]
}

const getFrequencyClass = (freq) => {
  const baseline = structureData.value.frequencyBaseline
  const deviation = Math.abs((freq - baseline) / baseline * 100)
  if (deviation > 20) return 'danger'
  if (deviation > 10) return 'warning'
  return 'normal'
}

const getDisplacementClass = (disp) => {
  const threshold = structureData.value.displacementThreshold
  const abs = Math.abs(disp)
  if (abs > threshold * 0.85) return 'danger'
  if (abs > threshold * 0.6) return 'warning'
  return 'normal'
}

const getStrainClass = (strain) => {
  const threshold = structureData.value.strainThreshold
  if (strain > threshold * 0.85) return 'danger'
  if (strain > threshold * 0.6) return 'warning'
  return 'normal'
}

const getDeviationClass = (dev) => {
  if (Math.abs(dev) > 20) return 'danger'
  if (Math.abs(dev) > 10) return 'warning'
  return 'normal'
}

const getDisplacementPercent = (disp, threshold) => {
  return Math.min(Math.abs(disp) / threshold * 100, 100)
}

const getStrainPercent = (strain, threshold) => {
  return Math.min(strain / threshold * 100, 100)
}

const getProgressColor = (percentage) => {
  if (percentage < 60) return '#52c41a'
  if (percentage < 85) return '#faad14'
  return '#ff4d4f'
}

const getSeverityText = (severity) => {
  const map = { Critical: '严重', Warning: '警告', Info: '提示' }
  return map[severity] || severity
}

const formatTime = (timestamp) => {
  if (!timestamp) return '--'
  const date = new Date(timestamp)
  return `${date.getHours().toString().padStart(2, '0')}:${date.getMinutes().toString().padStart(2, '0')}`
}

const navigateToDetail = (route) => {
  if (route) router.push(route)
}

// 监听桥梁变化
watch(() => bridgeStore.currentBridgeId, () => {
  sensorStore.loadSensors(bridgeStore.currentBridgeId)
  alertStore.loadAlarms({ bridgeId: bridgeStore.currentBridgeId })
})

// 监听振动视图变化
watch(vibrationView, () => {
  // 切换视图时的处理
})

// 处理窗口大小变化
const handleResize = () => {
  nextTick(() => {
    Object.values(charts).forEach(chart => {
      if (chart && typeof chart.resize === 'function') {
        chart.resize()
      }
    })
  })
}

// 使用 ResizeObserver 监听容器变化
let resizeObserver = null

onMounted(() => {
  bridgeStore.initBridges()
  sensorStore.loadSensors(bridgeStore.currentBridgeId)
  alertStore.loadAlarms({ bridgeId: bridgeStore.currentBridgeId })

  initCharts()

  updateInterval = setInterval(updateCharts, 1000)

  // 监听窗口大小变化
  window.addEventListener('resize', handleResize)

  // 使用 ResizeObserver 监听 dashboard 容器变化
  const dashboardEl = document.querySelector('.dashboard')
  if (dashboardEl && window.ResizeObserver) {
    resizeObserver = new ResizeObserver(() => {
      handleResize()
    })
    resizeObserver.observe(dashboardEl)
  }
})

onUnmounted(() => {
  clearInterval(updateInterval)
  window.removeEventListener('resize', handleResize)
  if (resizeObserver) {
    resizeObserver.disconnect()
  }
  Object.values(charts).forEach(chart => {
    if (chart && typeof chart.dispose === 'function') {
      chart.dispose()
    }
  })
})
</script>

<style scoped>
.dashboard {
  padding: 20px;
  background: #f5f7fa;
  min-height: calc(100vh - 60px);
}

/* 健康指数卡片 */
.health-card {
  height: 160px;
  border-radius: 12px;
  border: none;
}

.health-content {
  display: flex;
  align-items: center;
  height: 100%;
}

.health-chart {
  width: 120px;
  height: 120px;
}

.health-info {
  flex: 1;
  padding-left: 10px;
}

.health-label {
  font-size: 14px;
  color: #666;
  margin-bottom: 8px;
}

.health-status {
  font-size: 20px;
  font-weight: bold;
  margin-bottom: 8px;
}

.health-time {
  font-size: 12px;
  color: #999;
}

/* KPI卡片 */
.kpi-row {
  margin-bottom: 20px;
}

.kpi-card {
  height: 160px;
  cursor: pointer;
  transition: all 0.3s;
  border-radius: 12px;
  border: none;
}

.kpi-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.kpi-content {
  display: flex;
  align-items: center;
  gap: 12px;
}

.kpi-icon {
  width: 48px;
  height: 48px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.kpi-value {
  font-size: 24px;
  font-weight: bold;
  line-height: 1;
}

.kpi-unit {
  font-size: 12px;
  color: #999;
  margin-top: 2px;
}

.kpi-label {
  font-size: 13px;
  color: #666;
  margin-top: 4px;
}

.kpi-trend {
  margin-top: 12px;
  display: flex;
  align-items: center;
  gap: 8px;
}

.trend-label {
  font-size: 12px;
  color: #999;
}

/* 区域卡片 */
.section-row {
  margin-bottom: 20px;
}

.section-card {
  min-height: 320px;
  border-radius: 12px;
  border: none;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 8px;
}

.header-title {
  font-size: 16px;
  font-weight: 600;
  color: #333;
}

.header-actions {
  display: flex;
  align-items: center;
  gap: 12px;
}

.live-tag {
  display: flex;
  align-items: center;
  gap: 4px;
}

.live-dot {
  width: 6px;
  height: 6px;
  background: #52c41a;
  border-radius: 50%;
  animation: blink 1s infinite;
}

@keyframes blink {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.3; }
}

/* 传感器面板 */
.sensor-panel {
  padding: 20px;
  background: #ffffff;
  border-radius: 10px;
  height: 220px;
  border: 1px solid #e8e8e8;
  transition: all 0.3s;
}

.sensor-panel:hover {
  border-color: #1890ff;
  box-shadow: 0 2px 8px rgba(24, 144, 255, 0.1);
}

.sensor-title {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 14px;
  font-weight: 500;
  color: #333;
  margin-bottom: 12px;
}

.sensor-values {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.sensor-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 13px;
}

.sensor-name {
  color: #666;
}

.sensor-value {
  font-weight: 600;
}

.sensor-value.normal { color: #52c41a; }
.sensor-value.hot { color: #ff4d4f; }
.sensor-value.cold { color: #1890ff; }

.mini-chart {
  height: 80px;
  margin-top: 12px;
}

/* 湿度仪表盘 */
.gauge-container {
  position: relative;
  height: 150px;
}

.gauge-chart {
  height: 100%;
}

.gauge-value {
  position: absolute;
  bottom: 10px;
  left: 50%;
  transform: translateX(-50%);
  font-size: 20px;
  font-weight: bold;
  color: #1890ff;
}

/* 风向 */
.wind-container {
  display: flex;
  align-items: center;
  height: 150px;
}

.wind-rose {
  width: 120px;
  height: 120px;
}

.wind-info {
  flex: 1;
  text-align: center;
}

.wind-speed {
  font-size: 24px;
  font-weight: bold;
  color: #333;
}

.wind-direction {
  font-size: 14px;
  color: #666;
  margin-top: 4px;
}

/* 振动面板 */
.vibration-panel {
  padding: 20px;
  background: #ffffff;
  border-radius: 10px;
  border: 1px solid #e8e8e8;
}

.panel-subtitle {
  font-size: 14px;
  color: #666;
  margin-bottom: 16px;
  font-weight: 500;
}

.vibration-chart {
  height: 280px;
}

.structure-chart {
  height: 180px;
}

/* 指标卡片 */
.metric-card {
  padding: 20px 16px;
  background: #ffffff;
  border-radius: 10px;
  text-align: center;
  height: 180px;
  border: 1px solid #e8e8e8;
  transition: all 0.3s;
}

.metric-card:hover {
  border-color: #52c41a;
  box-shadow: 0 2px 8px rgba(82, 196, 26, 0.1);
}

.metric-label {
  font-size: 12px;
  color: #666;
  margin-bottom: 8px;
}

.metric-value {
  font-size: 24px;
  font-weight: bold;
}

.metric-value.normal { color: #52c41a; }
.metric-value.warning { color: #faad14; }
.metric-value.danger { color: #ff4d4f; }

.metric-unit {
  font-size: 12px;
  color: #999;
}

.metric-baseline, .metric-threshold {
  font-size: 11px;
  color: #999;
  margin-top: 4px;
}

.metric-deviation {
  font-size: 12px;
  font-weight: 500;
  margin-top: 4px;
}

.metric-deviation.normal { color: #52c41a; }
.metric-deviation.warning { color: #faad14; }
.metric-deviation.danger { color: #ff4d4f; }

.metric-progress {
  margin-top: 8px;
}

/* 交通面板 */
.traffic-panel {
  padding: 20px;
  background: #ffffff;
  border-radius: 10px;
  height: 240px;
  border: 1px solid #e8e8e8;
}

.traffic-title {
  font-size: 13px;
  color: #666;
  margin-bottom: 8px;
}

.traffic-chart {
  height: 180px;
}

.traffic-metrics {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.traffic-metric-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 20px;
  background: #ffffff;
  border-radius: 10px;
  border: 1px solid #e8e8e8;
  transition: all 0.3s;
}

.traffic-metric-item:hover {
  border-color: #52c41a;
  box-shadow: 0 2px 8px rgba(82, 196, 26, 0.1);
}

.metric-icon {
  width: 40px;
  height: 40px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.detail-value {
  font-size: 18px;
  font-weight: bold;
  color: #333;
}

.detail-label {
  font-size: 12px;
  color: #999;
}

/* 报警摘要 */
.alarm-summary-card {
  min-height: 480px;
  border-radius: 12px;
  border: none;
}

.alarm-badge {
  margin-left: 8px;
}

.alarm-ticker {
  background: #fff2f0;
  border: 1px solid #ffccc7;
  border-radius: 4px;
  padding: 0 12px;
  margin-bottom: 12px;
}

.ticker-item {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 13px;
  height: 32px;
}

.ticker-item.level-critical { color: #ff4d4f; }
.ticker-item.level-warning { color: #fa8c16; }

.ticker-time {
  margin-left: auto;
  font-size: 12px;
  color: #999;
}

.alarm-list {
  max-height: 280px;
  overflow-y: auto;
}

.alarm-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 10px 0;
  border-bottom: 1px solid #f0f0f0;
}

.alarm-item:last-child {
  border-bottom: none;
}

.alarm-level {
  padding: 2px 8px;
  border-radius: 4px;
  font-size: 12px;
  font-weight: 500;
  white-space: nowrap;
}

.alarm-level.level-critical {
  background: #ff4d4f;
  color: white;
}

.alarm-level.level-warning {
  background: #faad14;
  color: white;
}

.alarm-content {
  flex: 1;
  min-width: 0;
}

.alarm-message {
  font-size: 13px;
  color: #333;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.alarm-meta {
  font-size: 12px;
  color: #999;
  margin-top: 4px;
}

.alarm-meta span {
  margin-right: 12px;
}

.alarm-trend-chart {
  height: 120px;
  margin-top: 16px;
}
</style>
