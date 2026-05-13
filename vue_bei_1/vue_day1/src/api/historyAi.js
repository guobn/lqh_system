import request from './request'

export const analyzeHistoryWithAi = (payload) => {
  return request.post('/history-ai/analyze', payload, {
    timeout: 90000
  }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || null
  }))
}

export const followUpHistoryAi = (payload) => {
  return request.post('/history-ai/follow-up', payload, {
    timeout: 60000
  }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || null
  }))
}

export const getHistoryAiSession = (sessionId) => {
  return request.get(`/history-ai/session/${sessionId}`, {
    timeout: 30000
  }).then((res) => ({
    code: res.code,
    message: res.message,
    data: res.data || null
  }))
}

export const exportHistoryAiReport = (sessionId) => {
  return request.get(`/history-ai/export/${sessionId}`, {
    responseType: 'blob',
    timeout: 60000
  })
}
