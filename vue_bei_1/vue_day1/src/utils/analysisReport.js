export const ANALYSIS_MANAGE_ROLES = ['系统管理员', '数据监测工程师', 'Administrator', 'SystemAdmin', 'Engineer']

export const normalizeAnalysisItem = (item) => {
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
    createdByName: item.createdByName ?? item.CreatedByName,
    sourceType: item.sourceType ?? item.SourceType ?? inferSourceType(item.analysisTypeName ?? item.AnalysisTypeName),
    riskLevel: item.riskLevel ?? item.RiskLevel ?? '',
    canEdit: item.canEdit ?? item.CanEdit ?? false,
    canDelete: item.canDelete ?? item.CanDelete ?? false,
    parsedDetails: normalizeParsedDetails(item.parsedDetails ?? item.ParsedDetails)
  }
}

export const normalizeParsedDetails = (item) => {
  if (!item) {
    return null
  }

  return {
    reportTitle: item.reportTitle ?? item.ReportTitle ?? '',
    summary: item.summary ?? item.Summary ?? '',
    overallConclusion: item.overallConclusion ?? item.OverallConclusion ?? '',
    riskLevel: item.riskLevel ?? item.RiskLevel ?? '',
    confidenceNotes: item.confidenceNotes ?? item.ConfidenceNotes ?? '',
    model: item.model ?? item.Model ?? '',
    analysisScope: item.analysisScope ?? item.AnalysisScope ?? '',
    queryStartTime: item.queryStartTime ?? item.QueryStartTime ?? '',
    queryEndTime: item.queryEndTime ?? item.QueryEndTime ?? '',
    generatedAt: item.generatedAt ?? item.GeneratedAt ?? '',
    notices: normalizeStringArray(item.notices ?? item.Notices),
    abnormalFindings: normalizeStringArray(item.abnormalFindings ?? item.AbnormalFindings),
    sensorInsights: normalizeStringArray(item.sensorInsights ?? item.SensorInsights),
    trendAnalysis: normalizeStringArray(item.trendAnalysis ?? item.TrendAnalysis),
    maintenanceSuggestions: normalizeStringArray(item.maintenanceSuggestions ?? item.MaintenanceSuggestions),
    inspectionSuggestions: normalizeStringArray(item.inspectionSuggestions ?? item.InspectionSuggestions),
    recommendedActions: normalizeStringArray(item.recommendedActions ?? item.RecommendedActions),
    actualSensors: Array.isArray(item.actualSensors ?? item.ActualSensors)
      ? (item.actualSensors ?? item.ActualSensors).map((sensor) => ({
          sensorId: sensor.sensorId ?? sensor.SensorId,
          sensorCode: sensor.sensorCode ?? sensor.SensorCode,
          sensorName: sensor.sensorName ?? sensor.SensorName,
          sensorType: sensor.sensorType ?? sensor.SensorType,
          location: sensor.location ?? sensor.Location,
          unit: sensor.unit ?? sensor.Unit,
          threshold: sensor.threshold ?? sensor.Threshold
        }))
      : []
  }
}

export const normalizeStringArray = (value) => {
  if (!value) {
    return []
  }

  if (Array.isArray(value)) {
    return value
      .map((item) => {
        if (typeof item === 'string') {
          return item.trim()
        }
        if (item && typeof item === 'object') {
          const preferred = item.summary || item.conclusion || item.finding || item.insight || item.message || item.content || item.text
          if (preferred) {
            return String(preferred).trim()
          }
          return Object.entries(item).map(([key, current]) => `${key}: ${current}`).join('；').trim()
        }
        return item == null ? '' : String(item).trim()
      })
      .filter(Boolean)
  }

  return [String(value).trim()].filter(Boolean)
}

export const inferSourceType = (analysisTypeName) => {
  return analysisTypeName === 'AI历史分析' ? 'ai' : 'manual'
}

export const sourceTypeLabel = (sourceType) => {
  return sourceType === 'ai' ? 'AI' : '人工/预置'
}

export const sourceTagType = (sourceType) => {
  return sourceType === 'ai' ? 'success' : 'info'
}

export const riskTagType = (riskLevel) => {
  const value = String(riskLevel || '').toLowerCase()
  if (value.includes('高') || value.includes('high')) return 'danger'
  if (value.includes('中') || value.includes('medium')) return 'warning'
  if (value.includes('低') || value.includes('low')) return 'success'
  return 'info'
}

export const formatAnalysisScore = (value) => {
  if (value === undefined || value === null || value === '') {
    return '-'
  }

  return Number(value).toFixed(2)
}

export const formatDateTime = (value) => {
  if (!value) {
    return '-'
  }

  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return String(value)
  }

  return date.toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit'
  })
}
