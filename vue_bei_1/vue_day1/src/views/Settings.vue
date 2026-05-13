<template>
  <div class="settings-page">
    <el-tabs v-model="activeTab" type="border-card">
      <el-tab-pane label="桥梁管理" name="bridge">
        <div class="tab-header">
          <el-button v-if="isAdmin" type="primary" :icon="Plus" @click="openBridgeDialog()">新增桥梁</el-button>
        </div>

        <el-table :data="bridgeList" stripe v-loading="loadingBridges">
          <el-table-column prop="bridgeId" label="桥梁ID" width="90" />
          <el-table-column prop="bridgeName" label="桥梁名称" min-width="160" />
          <el-table-column prop="location" label="位置" min-width="180" />
          <el-table-column prop="length" label="长度(m)" width="110" />
          <el-table-column prop="width" label="宽度(m)" width="110" />
          <el-table-column label="操作" width="220" fixed="right">
            <template #default="{ row }">
              <el-button link type="primary" @click="openBridgeOverview(row)">查看</el-button>
              <el-button v-if="isAdmin" link type="primary" @click="openBridgeDialog(row)">编辑</el-button>
              <el-button v-if="isAdmin" link type="danger" @click="removeBridge(row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-tab-pane>

      <el-tab-pane label="传感器管理" name="sensor">
        <div class="tab-header">
          <div class="filter-row">
            <el-select
              v-model="selectedBridgeId"
              clearable
              placeholder="选择桥梁"
              style="width: 220px"
              @change="loadSensors"
            >
              <el-option
                v-for="bridge in bridgeList"
                :key="bridge.bridgeId"
                :label="bridge.bridgeName"
                :value="bridge.bridgeId"
              />
            </el-select>
          </div>

          <el-button v-if="isAdmin" type="primary" :icon="Plus" :disabled="!selectedBridgeId" @click="openSensorDialog()">
            新增传感器
          </el-button>
        </div>

        <el-table :data="sensorList" stripe v-loading="loadingSensors">
          <el-table-column prop="sensorId" label="传感器ID" width="100" />
          <el-table-column prop="sensorCode" label="传感器编码" min-width="150" />
          <el-table-column prop="sensorType.typeName" label="类型" min-width="140" />
          <el-table-column prop="location" label="位置" min-width="160" />
          <el-table-column prop="status" label="状态" width="100">
            <template #default="{ row }">
              <el-tag :type="sensorStatusTagType(row.status)" size="small">
                {{ formatSensorStatus(row.status) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="220" fixed="right">
            <template #default="{ row }">
              <el-button link type="primary" @click="showDetail(row, 'sensor')">查看</el-button>
              <el-button v-if="isAdmin" link type="primary" @click="openSensorDialog(row)">编辑</el-button>
              <el-button v-if="isAdmin" link type="danger" @click="removeSensor(row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-tab-pane>

      <el-tab-pane label="用户管理" name="user">
        <div class="tab-header">
          <el-button v-if="isAdmin" type="primary" :icon="Plus" @click="openUserDialog()">新增用户</el-button>
        </div>

        <el-table :data="userList" stripe v-loading="loadingUsers">
          <el-table-column prop="userId" label="用户ID" width="90" />
          <el-table-column prop="username" label="用户名" min-width="140" />
          <el-table-column prop="fullName" label="姓名" min-width="140" />
          <el-table-column prop="email" label="邮箱" min-width="180" />
          <el-table-column prop="phone" label="电话" min-width="140" />
          <el-table-column prop="roles" label="角色" min-width="200">
            <template #default="{ row }">
              <el-space wrap>
                <el-tag
                  v-for="role in row.roles || []"
                  :key="role"
                  :type="userRoleTagType(role)"
                  size="small"
                >
                  {{ role }}
                </el-tag>
              </el-space>
            </template>
          </el-table-column>
          <el-table-column prop="isActive" label="状态" width="100">
            <template #default="{ row }">
              <el-tag :type="row.isActive ? 'success' : 'info'" size="small">
                {{ row.isActive ? '启用' : '停用' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="220" fixed="right">
            <template #default="{ row }">
              <el-button link type="primary" @click="showDetail(row, 'user')">查看</el-button>
              <el-button v-if="isAdmin" link type="primary" @click="openUserDialog(row)">编辑</el-button>
              <el-button v-if="isAdmin" link type="danger" @click="removeUser(row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-tab-pane>
    </el-tabs>

    <el-dialog v-model="bridgeDialogVisible" :title="bridgeForm.bridgeId ? '编辑桥梁' : '新增桥梁'" width="560px">
      <el-form ref="bridgeFormRef" :model="bridgeForm" :rules="bridgeRules" label-width="90px">
        <el-form-item label="桥梁名称" prop="bridgeName">
          <el-input v-model="bridgeForm.bridgeName" />
        </el-form-item>
        <el-form-item label="位置" prop="location">
          <el-input v-model="bridgeForm.location" />
        </el-form-item>
        <el-form-item label="长度" prop="length">
          <el-input-number v-model="bridgeForm.length" :min="0" :precision="2" style="width: 100%" />
        </el-form-item>
        <el-form-item label="宽度" prop="width">
          <el-input-number v-model="bridgeForm.width" :min="0" :precision="2" style="width: 100%" />
        </el-form-item>
        <el-form-item label="说明">
          <el-input v-model="bridgeForm.description" type="textarea" :rows="3" maxlength="200" show-word-limit />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="bridgeDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="savingBridge" @click="saveBridge">保存</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="sensorDialogVisible" :title="sensorForm.sensorId ? '编辑传感器' : '新增传感器'" width="600px">
      <el-form ref="sensorFormRef" :model="sensorForm" :rules="sensorRules" label-width="100px">
        <el-form-item label="所属桥梁" prop="bridgeId">
          <el-select v-model="sensorForm.bridgeId" style="width: 100%">
            <el-option
              v-for="bridge in bridgeList"
              :key="bridge.bridgeId"
              :label="bridge.bridgeName"
              :value="bridge.bridgeId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="传感器编码" prop="sensorCode">
          <el-input v-model="sensorForm.sensorCode" />
        </el-form-item>
        <el-form-item label="传感器类型" prop="sensorTypeId">
          <el-select v-model="sensorForm.sensorTypeId" style="width: 100%">
            <el-option
              v-for="type in sensorTypeList"
              :key="type.sensorTypeId"
              :label="type.typeName"
              :value="type.sensorTypeId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="安装位置" prop="location">
          <el-input v-model="sensorForm.location" />
        </el-form-item>
        <el-form-item label="最小量程">
          <el-input-number v-model="sensorForm.minRange" :precision="2" style="width: 100%" />
        </el-form-item>
        <el-form-item label="最大量程">
          <el-input-number v-model="sensorForm.maxRange" :precision="2" style="width: 100%" />
        </el-form-item>
        <el-form-item label="采样频率">
          <el-input-number v-model="sensorForm.sampleRate" :min="1" style="width: 100%" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="sensorForm.status" style="width: 100%">
            <el-option label="在线" value="Active" />
            <el-option label="离线" value="Inactive" />
            <el-option label="故障" value="Fault" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="sensorDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="savingSensor" @click="saveSensor">保存</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="userDialogVisible" :title="userForm.userId ? '编辑用户' : '新增用户'" width="620px">
      <el-form ref="userFormRef" :model="userForm" :rules="userRules" label-width="100px">
        <el-form-item label="用户名" prop="username">
          <el-input v-model="userForm.username" :disabled="Boolean(userForm.userId)" />
        </el-form-item>
        <el-form-item v-if="!userForm.userId" label="密码" prop="password">
          <el-input v-model="userForm.password" type="password" show-password />
        </el-form-item>
        <el-form-item label="姓名">
          <el-input v-model="userForm.fullName" />
        </el-form-item>
        <el-form-item label="邮箱">
          <el-input v-model="userForm.email" />
        </el-form-item>
        <el-form-item label="电话">
          <el-input v-model="userForm.phone" />
        </el-form-item>
        <el-form-item label="角色" prop="roleIds">
          <el-select v-model="userForm.roleIds" multiple style="width: 100%">
            <el-option
              v-for="role in roleOptions"
              :key="role.roleId"
              :label="role.roleName"
              :value="role.roleId"
            />
          </el-select>
        </el-form-item>
        <el-form-item v-if="userForm.userId" label="状态">
          <el-switch v-model="userForm.isActive" active-text="启用" inactive-text="停用" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="userDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="savingUser" @click="saveUser">保存</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="detailDialogVisible" title="详情" width="560px">
      <el-descriptions :column="1" border>
        <el-descriptions-item v-for="(value, key) in detailData" :key="key" :label="key">
          {{ value || '-' }}
        </el-descriptions-item>
      </el-descriptions>
    </el-dialog>
  </div>
</template>

<script setup>
import { computed, onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { useUserStore } from '@/stores/user'
import request from '@/api/request'

const router = useRouter()
const userStore = useUserStore()

const activeTab = ref('bridge')

const bridgeList = ref([])
const sensorList = ref([])
const sensorTypeList = ref([])
const userList = ref([])
const selectedBridgeId = ref('')

const loadingBridges = ref(false)
const loadingSensors = ref(false)
const loadingUsers = ref(false)

const bridgeDialogVisible = ref(false)
const sensorDialogVisible = ref(false)
const userDialogVisible = ref(false)
const detailDialogVisible = ref(false)

const savingBridge = ref(false)
const savingSensor = ref(false)
const savingUser = ref(false)

const bridgeFormRef = ref()
const sensorFormRef = ref()
const userFormRef = ref()
const detailData = ref({})

const roleOptions = [
  { roleId: 1, roleName: '系统管理员' },
  { roleId: 2, roleName: '数据监测工程师' },
  { roleId: 3, roleName: '养护工程师' },
  { roleId: 4, roleName: '普通操作员' }
]

const bridgeForm = reactive({
  bridgeId: null,
  bridgeName: '',
  location: '',
  length: 0,
  width: 0,
  description: ''
})

const sensorForm = reactive({
  sensorId: null,
  sensorCode: '',
  sensorTypeId: null,
  bridgeId: '',
  location: '',
  minRange: null,
  maxRange: null,
  sampleRate: 100,
  status: 'Active'
})

const userForm = reactive({
  userId: null,
  username: '',
  password: '',
  fullName: '',
  email: '',
  phone: '',
  roleIds: [],
  isActive: true
})

const bridgeRules = {
  bridgeName: [{ required: true, message: '请输入桥梁名称', trigger: 'blur' }],
  location: [{ required: true, message: '请输入桥梁位置', trigger: 'blur' }]
}

const sensorRules = {
  sensorCode: [{ required: true, message: '请输入传感器编码', trigger: 'blur' }],
  sensorTypeId: [{ required: true, message: '请选择传感器类型', trigger: 'change' }],
  bridgeId: [{ required: true, message: '请选择所属桥梁', trigger: 'change' }],
  location: [{ required: true, message: '请输入安装位置', trigger: 'blur' }]
}

const userRules = {
  username: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
  password: [{ required: true, message: '请输入密码', trigger: 'blur' }],
  roleIds: [{ required: true, message: '请选择角色', trigger: 'change' }]
}

const isAdmin = computed(() => {
  const roles = userStore.userInfo?.roles || userStore.userInfo?.Roles || []
  if (!Array.isArray(roles)) {
    return false
  }

  return roles.includes('系统管理员') || roles.includes('Administrator') || roles.includes('SystemAdmin')
})

const loadBridges = async () => {
  loadingBridges.value = true
  try {
    const res = await request.get('/bridge')
    if (res.code === 200) {
      bridgeList.value = res.data || []
      if (!selectedBridgeId.value && bridgeList.value.length) {
        selectedBridgeId.value = bridgeList.value[0].bridgeId
      }
    } else {
      ElMessage.error(res.message || '加载桥梁列表失败')
    }
  } catch (error) {
    ElMessage.error(error.message || '加载桥梁列表失败')
  } finally {
    loadingBridges.value = false
  }
}

const loadSensorTypes = async () => {
  try {
    const res = await request.get('/sensorType')
    if (res.code === 200) {
      sensorTypeList.value = (res.data || []).map((item) => ({
        sensorTypeId: item.sensorTypeId ?? item.SensorTypeId,
        typeName: item.typeName ?? item.TypeName
      }))
    }
  } catch (error) {
    console.error('加载传感器类型失败:', error)
  }
}

const loadSensors = async () => {
  loadingSensors.value = true
  try {
    const params = selectedBridgeId.value ? { bridgeId: selectedBridgeId.value } : {}
    const res = await request.get('/sensor', { params })
    if (res.code === 200) {
      sensorList.value = res.data || []
    } else {
      ElMessage.error(res.message || '加载传感器列表失败')
    }
  } catch (error) {
    ElMessage.error(error.message || '加载传感器列表失败')
  } finally {
    loadingSensors.value = false
  }
}

const loadUsers = async () => {
  loadingUsers.value = true
  try {
    const res = await request.get('/user')
    if (res.code === 200) {
      userList.value = res.data || []
    } else {
      ElMessage.error(res.message || '加载用户列表失败')
    }
  } catch (error) {
    ElMessage.error(error.message || '加载用户列表失败')
  } finally {
    loadingUsers.value = false
  }
}

const openBridgeOverview = (row) => {
  router.push({
    path: '/bridge-overview',
    query: { bridgeId: String(row.bridgeId) }
  })
}

const openBridgeDialog = (row = null) => {
  if (row) {
    bridgeForm.bridgeId = row.bridgeId
    bridgeForm.bridgeName = row.bridgeName || ''
    bridgeForm.location = row.location || ''
    bridgeForm.length = Number(row.length || 0)
    bridgeForm.width = Number(row.width || 0)
    bridgeForm.description = row.description || ''
  } else {
    bridgeForm.bridgeId = null
    bridgeForm.bridgeName = ''
    bridgeForm.location = ''
    bridgeForm.length = 0
    bridgeForm.width = 0
    bridgeForm.description = ''
  }
  bridgeDialogVisible.value = true
}

const saveBridge = async () => {
  if (!bridgeFormRef.value) return

  await bridgeFormRef.value.validate(async (valid) => {
    if (!valid) return

    savingBridge.value = true
    try {
      const payload = {
        bridgeId: bridgeForm.bridgeId,
        bridgeName: bridgeForm.bridgeName,
        location: bridgeForm.location,
        bridgeType: '',
        description: bridgeForm.description,
        length: Number(bridgeForm.length || 0),
        width: Number(bridgeForm.width || 0)
      }

      if (bridgeForm.bridgeId) {
        await request.put(`/bridge/${bridgeForm.bridgeId}`, payload)
        ElMessage.success('桥梁更新成功')
      } else {
        await request.post('/bridge', payload)
        ElMessage.success('桥梁创建成功')
      }

      bridgeDialogVisible.value = false
      await loadBridges()
    } catch (error) {
      ElMessage.error(error.message || '保存桥梁失败')
    } finally {
      savingBridge.value = false
    }
  })
}

const removeBridge = async (row) => {
  try {
    await ElMessageBox.confirm('确定删除该桥梁吗？', '提示', { type: 'warning' })
    await request.delete(`/bridge/${row.bridgeId}`)
    ElMessage.success('桥梁删除成功')
    await loadBridges()
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除桥梁失败')
    }
  }
}

const openSensorDialog = (row = null) => {
  if (row) {
    sensorForm.sensorId = row.sensorId
    sensorForm.sensorCode = row.sensorCode || ''
    sensorForm.sensorTypeId = row.sensorType?.sensorTypeId ?? row.sensorTypeId ?? null
    sensorForm.bridgeId = row.bridgeId || ''
    sensorForm.location = row.location || ''
    sensorForm.minRange = row.minRange
    sensorForm.maxRange = row.maxRange
    sensorForm.sampleRate = row.sampleRate || 100
    sensorForm.status = row.status || 'Active'
  } else {
    sensorForm.sensorId = null
    sensorForm.sensorCode = ''
    sensorForm.sensorTypeId = null
    sensorForm.bridgeId = selectedBridgeId.value || ''
    sensorForm.location = ''
    sensorForm.minRange = null
    sensorForm.maxRange = null
    sensorForm.sampleRate = 100
    sensorForm.status = 'Active'
  }
  sensorDialogVisible.value = true
}

const saveSensor = async () => {
  if (!sensorFormRef.value) return

  await sensorFormRef.value.validate(async (valid) => {
    if (!valid) return

    savingSensor.value = true
    try {
      const payload = {
        sensorId: sensorForm.sensorId,
        sensorCode: sensorForm.sensorCode,
        sensorTypeId: Number(sensorForm.sensorTypeId),
        bridgeId: Number(sensorForm.bridgeId),
        location: sensorForm.location,
        minRange: sensorForm.minRange,
        maxRange: sensorForm.maxRange,
        sampleRate: sensorForm.sampleRate,
        status: sensorForm.status,
        remarks: '',
        installationDate: null
      }

      if (sensorForm.sensorId) {
        await request.put(`/sensor/${sensorForm.sensorId}`, payload)
        ElMessage.success('传感器更新成功')
      } else {
        await request.post('/sensor', payload)
        ElMessage.success('传感器创建成功')
      }

      sensorDialogVisible.value = false
      await loadSensors()
    } catch (error) {
      ElMessage.error(error.message || '保存传感器失败')
    } finally {
      savingSensor.value = false
    }
  })
}

const removeSensor = async (row) => {
  try {
    await ElMessageBox.confirm('确定删除该传感器吗？', '提示', { type: 'warning' })
    await request.delete(`/sensor/${row.sensorId}`)
    ElMessage.success('传感器删除成功')
    await loadSensors()
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除传感器失败')
    }
  }
}

const openUserDialog = (row = null) => {
  if (row) {
    userForm.userId = row.userId
    userForm.username = row.username || ''
    userForm.password = ''
    userForm.fullName = row.fullName || ''
    userForm.email = row.email || ''
    userForm.phone = row.phone || ''
    userForm.roleIds = [...(row.roleIds || [])]
    userForm.isActive = row.isActive !== false
  } else {
    userForm.userId = null
    userForm.username = ''
    userForm.password = ''
    userForm.fullName = ''
    userForm.email = ''
    userForm.phone = ''
    userForm.roleIds = []
    userForm.isActive = true
  }
  userDialogVisible.value = true
}

const saveUser = async () => {
  if (!userFormRef.value) return

  const rules = userForm.userId
    ? { ...userRules, password: [] }
    : userRules

  userFormRef.value.clearValidate?.()
  userFormRef.value.rules = rules

  await userFormRef.value.validate(async (valid) => {
    if (!valid) return

    savingUser.value = true
    try {
      if (userForm.userId) {
        await request.put(`/user/${userForm.userId}`, {
          userId: userForm.userId,
          username: userForm.username,
          fullName: userForm.fullName,
          email: userForm.email,
          phone: userForm.phone,
          isActive: userForm.isActive
        })
        await request.put(`/user/${userForm.userId}/roles`, { roleIds: userForm.roleIds })
        ElMessage.success('用户更新成功')
      } else {
        await request.post('/user', {
          username: userForm.username,
          password: userForm.password,
          fullName: userForm.fullName,
          email: userForm.email,
          phone: userForm.phone,
          roleIds: userForm.roleIds
        })
        ElMessage.success('用户创建成功')
      }

      userDialogVisible.value = false
      await loadUsers()
    } catch (error) {
      ElMessage.error(error.message || '保存用户失败')
    } finally {
      savingUser.value = false
    }
  })
}

const removeUser = async (row) => {
  try {
    await ElMessageBox.confirm('确定删除该用户吗？', '提示', { type: 'warning' })
    await request.delete(`/user/${row.userId}`)
    ElMessage.success('用户删除成功')
    await loadUsers()
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除用户失败')
    }
  }
}

const showDetail = (row, type) => {
  if (type === 'sensor') {
    detailData.value = {
      传感器ID: row.sensorId,
      传感器编码: row.sensorCode,
      传感器类型: row.sensorType?.typeName || '-',
      所属桥梁: bridgeList.value.find((item) => String(item.bridgeId) === String(row.bridgeId))?.bridgeName || '-',
      安装位置: row.location || '-',
      状态: formatSensorStatus(row.status),
      最小量程: row.minRange ?? '-',
      最大量程: row.maxRange ?? '-',
      采样频率: row.sampleRate ?? '-'
    }
  } else if (type === 'user') {
    detailData.value = {
      用户ID: row.userId,
      用户名: row.username,
      姓名: row.fullName || '-',
      邮箱: row.email || '-',
      电话: row.phone || '-',
      角色: (row.roles || []).join(' / ') || '-',
      状态: row.isActive ? '启用' : '停用'
    }
  }
  detailDialogVisible.value = true
}

const sensorStatusTagType = (status) => {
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

const userRoleTagType = (role) => {
  if (role === '系统管理员' || role === 'Administrator' || role === 'SystemAdmin') return 'danger'
  if (role === '数据监测工程师' || role === 'Engineer') return 'warning'
  if (role === '养护工程师' || role === 'MaintenanceEngineer') return 'success'
  return 'info'
}

onMounted(async () => {
  await loadBridges()
  await loadSensorTypes()
  await loadSensors()
  await loadUsers()
})
</script>

<style scoped>
.settings-page {
  width: 100%;
}

.tab-header {
  margin-bottom: 16px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.filter-row {
  display: flex;
  align-items: center;
  gap: 12px;
}

:deep(.el-tabs__content) {
  padding: 20px;
}
</style>
