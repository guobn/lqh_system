export const taskAllowedRoles = [
  '系统管理员',
  '养护工程师',
  'Administrator',
  'SystemAdmin',
  'MaintenanceEngineer'
]

export const maintenanceEngineerRoles = ['养护工程师', 'MaintenanceEngineer']

export const maintenanceRecordAllowedRoles = [
  '系统管理员',
  '养护工程师',
  'Administrator',
  'SystemAdmin',
  'MaintenanceEngineer'
]

export const systemLogAllowedRoles = [
  '系统管理员',
  '数据监测工程师',
  'Administrator',
  'SystemAdmin',
  'Engineer'
]

export const bridgeOverviewAllowedRoles = [
  '系统管理员',
  '数据监测工程师',
  'Administrator',
  'SystemAdmin',
  'Engineer'
]

export const hasAnyRole = (roles, allowedRoles) => {
  if (!Array.isArray(roles) || !roles.length) {
    return false
  }

  return roles.some((role) => allowedRoles.includes(role))
}
