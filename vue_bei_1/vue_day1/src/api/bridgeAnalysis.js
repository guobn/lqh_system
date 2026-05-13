import request from './request'

export const getBridgeAnalysisTypes = () => {
  return request.get('/bridge-analysis/types').then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

export const getBridgeAnalysisList = (params = {}) => {
  return request.get('/bridge-analysis', { params }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

export const getBridgeAnalysisByBridge = (bridgeId, params = {}) => {
  return request.get(`/bridge-analysis/bridge/${bridgeId}`, { params }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || []
  }))
}

export const getBridgeAnalysisDetail = (analysisId) => {
  return request.get(`/bridge-analysis/${analysisId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || null
  }))
}

export const createBridgeAnalysis = (payload) => {
  return request.post('/bridge-analysis', payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || null
  }))
}

export const updateBridgeAnalysis = (analysisId, payload) => {
  return request.put(`/bridge-analysis/${analysisId}`, payload).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || null
  }))
}

export const deleteBridgeAnalysis = (analysisId) => {
  return request.delete(`/bridge-analysis/${analysisId}`).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || null
  }))
}

export const exportBridgeAnalysis = (analysisId) => {
  return request.get(`/bridge-analysis/${analysisId}/export`, {
    responseType: 'blob',
    timeout: 60000
  })
}
