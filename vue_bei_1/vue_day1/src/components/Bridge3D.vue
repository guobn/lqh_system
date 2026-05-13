<template>
  <div class="bridge-3d-container" ref="containerRef">
    <div v-if="loading" class="loading-overlay">
      <div class="loading-spinner"></div>
      <p>加载 3D 场景中...</p>
    </div>
    <div v-else-if="error" class="error-overlay">
      <p class="error-message">{{ error }}</p>
      <el-button type="primary" @click="retry">重试</el-button>
    </div>
    <div v-if="hoveredSensor" class="sensor-tooltip" :style="tooltipStyle">
      <div class="tooltip-title">{{ hoveredSensor.name }}</div>
      <div class="tooltip-row">
        <span>位置:</span>
        <span>{{ hoveredSensor.location }}</span>
      </div>
      <div class="tooltip-row">
        <span>振动值:</span>
        <span :class="{'alarm-value': hoveredSensor.isAlarm}">{{ hoveredSensor.value }} mm</span>
      </div>
      <div v-if="hoveredSensor.isAlarm" class="alarm-badge">告警</div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, watch, nextTick, computed } from 'vue'

const props = defineProps({
  sensorList: {
    type: Array,
    default: () => []
  },
  realtimeData: {
    type: Array,
    default: () => []
  }
})

const emit = defineEmits(['sensor-click'])

const containerRef = ref(null)
const loading = ref(true)
const error = ref('')
const hoveredSensor = ref(null)
const tooltipPosition = ref({ x: 0, y: 0 })

const tooltipStyle = computed(() => ({
  left: tooltipPosition.value.x + 'px',
  top: tooltipPosition.value.y + 'px'
}))

let THREE, scene, camera, renderer, controls, raycaster, mouse, sensorMeshes
let animationId
let isMouseDown = false
let isDragging = false
let previousMousePosition = { x: 0, y: 0 }

const loadThreeJS = () => {
  return new Promise((resolve, reject) => {
    if (window.THREE) {
      console.log('THREE global found (window.THREE)')
      resolve()
      return
    }

    console.log('Loading Three.js from CDN...')
    const script = document.createElement('script')
    script.src = 'https://cdnjs.cloudflare.com/ajax/libs/three.js/r128/three.min.js'
    script.onload = () => {
      console.log('Three.js loaded, window.THREE:', window.THREE, 'window.THREE:', window.THREE)
      resolve()
    }
    script.onerror = (e) => {
      console.error('Failed to load Three.js:', e)
      reject(e)
    }
    document.head.appendChild(script)
  })
}

const getTHREE = () => {
  if (typeof window !== 'undefined') {
    return window.THREE || window.THREE
  }
  return null
}

const initThree = async () => {
  try {
    console.log('Initializing Three.js...')
    await loadThreeJS()
    console.log('Three.js loaded, initializing scene...')
    
    let container = containerRef.value
    let retries = 0
    while (!container && retries < 10) {
      console.log('Waiting for container...', retries)
      await new Promise(r => setTimeout(r, 200))
      container = containerRef.value
      retries++
    }
    
    if (!container) {
      console.error('Container ref:', containerRef.value)
      throw new Error('容器不存在 after retries')
    }

    const width = container.clientWidth || 800
    const height = container.clientHeight || 400

    console.log('Creating scene with size:', width, height)
    THREE = getTHREE()
    console.log('getTHREE():', THREE)
    if (!THREE) {
      throw new Error('THREE not loaded')
    }
    console.log('THREE.Scene:', THREE.Scene)
    scene = new THREE.Scene()
    scene.background = new THREE.Color(0x1a1a2e)

    camera = new THREE.PerspectiveCamera(60, width / height, 0.1, 1000)
    camera.position.set(30, 25, 40)
    camera.lookAt(0, 0, 0)

    renderer = new THREE.WebGLRenderer({ antialias: true })
    renderer.setSize(width, height)
    renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2))
    container.appendChild(renderer.domElement)
    console.log('Renderer appended to container')

    const ambientLight = new THREE.AmbientLight(0x404040, 3)
    scene.add(ambientLight)

    const directionalLight = new THREE.DirectionalLight(0xffffff, 2)
    directionalLight.position.set(10, 20, 15)
    scene.add(directionalLight)

    const bridgeGeometry = new THREE.BoxGeometry(40, 1, 8)
    const bridgeMaterial = new THREE.MeshPhongMaterial({ 
      color: 0x5a7fb5,
      shininess: 30
    })
    const bridge = new THREE.Mesh(bridgeGeometry, bridgeMaterial)
    bridge.position.set(0, 5, 0)
    scene.add(bridge)

    for (let i = -1; i <= 1; i++) {
      const pierGeometry = new THREE.BoxGeometry(3, 10, 8)
      const pierMaterial = new THREE.MeshPhongMaterial({ 
        color: 0x3d5a80,
        shininess: 20
      })
      const pier = new THREE.Mesh(pierGeometry, pierMaterial)
      pier.position.set(i * 20, 0, 0)
      scene.add(pier)
    }

    raycaster = new THREE.Raycaster()
    mouse = new THREE.Vector2()
    sensorMeshes = []

    createSensors()

    const canvas = renderer.domElement
    canvas.style.touchAction = 'none'
    canvas.style.position = 'absolute'
    canvas.style.top = '0'
    canvas.style.left = '0'
    canvas.style.zIndex = '1'

    canvas.addEventListener('click', handleClick)
    canvas.addEventListener('mousedown', handleMouseDown)
    canvas.addEventListener('mousemove', handleMouseMove)
    canvas.addEventListener('mouseup', handleMouseUp)
    canvas.addEventListener('mouseleave', handleMouseUp)
    canvas.addEventListener('wheel', handleWheel)

    window.addEventListener('resize', handleResize)

    animate()
    loading.value = false
    console.log('Three.js initialization complete!')
  } catch (e) {
    console.error('Three.js initialization error:', e)
    error.value = e.message || '初始化失败'
    loading.value = false
  }
}

const createSensors = () => {
  if (!scene || !props.sensorList || !props.sensorList.length) {
    console.log('Skipping sensor creation: scene or sensorList not ready')
    return
  }
  
  sensorMeshes.forEach(mesh => scene.remove(mesh))
  sensorMeshes = []

  const sensorPositions = {
    '跨中': { x: 0, y: 5.5, z: 4 },
    '1/4跨': { x: -12, y: 5.5, z: -4 },
    '3/4跨': { x: 12, y: 5.5, z: 4 },
    '桥墩1': { x: -20, y: 5.5, z: -4 },
    '桥墩2': { x: 0, y: 5.5, z: -4 },
    '桥墩3': { x: 20, y: 5.5, z: -4 }
  }

  props.sensorList.forEach((sensor, index) => {
    const pos = sensorPositions[sensor.location] || { x: index * 8 - 20, y: 5.5, z: 0 }
    const realtime = props.realtimeData.find(d => d.sensorId === sensor.id)
    const value = realtime ? realtime.value : Math.random() * 1.5 + 0.1
    const isAlarm = value > (sensor.threshold || 1.5)

    const color = isAlarm ? 0xff4444 : (value > 0.8 ? 0xffaa00 : 0x44ff88)
    
    const geometry = new THREE.SphereGeometry(0.6, 16, 16)
    const material = new THREE.MeshPhongMaterial({ 
      color: color,
      emissive: color,
      emissiveIntensity: 0.3,
      shininess: 100
    })
    
    const sphere = new THREE.Mesh(geometry, material)
    sphere.position.set(pos.x, pos.y, pos.z)
    sphere.userData = {
      sensorId: sensor.id,
      name: sensor.name,
      value: value.toFixed(3),
      isAlarm: isAlarm,
      location: sensor.location || '未知位置'
    }
    
    scene.add(sphere)
    sensorMeshes.push(sphere)
  })
}

const handleClick = (event) => {
  if (isDragging) return
  if (!renderer || !camera) return
  console.log('Click event, sensorMeshes length:', sensorMeshes ? sensorMeshes.length : 0)
  
  const rect = renderer.domElement.getBoundingClientRect()
  mouse.x = ((event.clientX - rect.left) / rect.width) * 2 - 1
  mouse.y = -((event.clientY - rect.top) / rect.height) * 2 + 1

  raycaster.setFromCamera(mouse, camera)
  const intersects = raycaster.intersectObjects(sensorMeshes)

  if (intersects.length > 0) {
    const sensorData = intersects[0].object.userData
    console.log('Sensor clicked:', sensorData)
    emit('sensor-click', sensorData)
  }
}

const handleMouseDown = (event) => {
  console.log('Mouse down')
  isMouseDown = true
  isDragging = false
  previousMousePosition = { x: event.clientX, y: event.clientY }
}

const handleMouseUp = () => {
  isMouseDown = false
  isDragging = false
}

const handleMouseMove = (event) => {
  const rect = renderer?.domElement?.getBoundingClientRect()
  if (!rect) return
  
  const currentX = event.clientX
  const currentY = event.clientY
  const deltaX = currentX - previousMousePosition.x
  const deltaY = currentY - previousMousePosition.y
  
  if (Math.abs(deltaX) > 3 || Math.abs(deltaY) > 3) {
    isDragging = true
  }
  
  if (isMouseDown && isDragging && camera) {
    console.log('Rotating: isMouseDown=', isMouseDown, 'isDragging=', isDragging)
    const rotationSpeed = 0.005
    const center = new THREE.Vector3(0, 5, 0)
    const offset = camera.position.clone().sub(center)
    
    const spherical = new THREE.Spherical()
    spherical.setFromVector3(offset)
    
    spherical.theta -= deltaX * rotationSpeed
    spherical.phi -= deltaY * rotationSpeed
    
    spherical.phi = Math.max(0.1, Math.min(Math.PI - 0.1, spherical.phi))
    
    offset.setFromSpherical(spherical)
    camera.position.copy(center.clone().add(offset))
    camera.lookAt(center)
    
    previousMousePosition = { x: currentX, y: currentY }
    return
  }
  
  if (!renderer || !camera) return
  
  mouse.x = ((event.clientX - rect.left) / rect.width) * 2 - 1
  mouse.y = -((event.clientY - rect.top) / rect.height) * 2 + 1

  raycaster.setFromCamera(mouse, camera)
  const intersects = raycaster.intersectObjects(sensorMeshes)

  if (intersects.length > 0) {
    console.log('Hover detected:', intersects[0].object.userData)
    hoveredSensor.value = intersects[0].object.userData
    tooltipPosition.value = { x: event.clientX - rect.left + 15, y: event.clientY - rect.top + 15 }
  } else {
    hoveredSensor.value = null
  }
  
  renderer.domElement.style.cursor = intersects.length > 0 ? 'pointer' : 'default'
}

const handleWheel = (event) => {
  event.preventDefault()
  console.log('Wheel event:', event.deltaY)
  if (camera) {
    const zoomSpeed = 0.1
    const delta = event.deltaY > 0 ? 1 + zoomSpeed : 1 - zoomSpeed
    camera.position.multiplyScalar(delta)
    const len = camera.position.length()
    if (len < 15) {
      camera.position.setLength(15)
    } else if (len > 100) {
      camera.position.setLength(100)
    }
  }
}

const handleResize = () => {
  if (!containerRef.value || !camera || !renderer) return

  const width = containerRef.value.clientWidth
  const height = containerRef.value.clientHeight

  camera.aspect = width / height
  camera.updateProjectionMatrix()
  renderer.setSize(width, height)
}

const animate = () => {
  animationId = requestAnimationFrame(animate)
  
  if (sensorMeshes.length > 0) {
    sensorMeshes.forEach((mesh, index) => {
      const realtime = props.realtimeData.find(d => d.sensorId === mesh.userData.sensorId)
      if (realtime) {
        const value = realtime.value
        const isAlarm = value > (props.sensorList.find(s => s.id === realtime.sensorId)?.threshold || 1.5)
        const color = isAlarm ? 0xff4444 : (value > 0.8 ? 0xffaa00 : 0x44ff88)
        
        mesh.material.color.setHex(color)
        mesh.material.emissive.setHex(color)
        mesh.userData.value = value.toFixed(3)
        mesh.userData.isAlarm = isAlarm
      }
    })
  }
  
  if (renderer && scene && camera) {
    renderer.render(scene, camera)
  }
}

const retry = () => {
  loading.value = true
  error.value = ''
  
  nextTick(() => {
    initThree()
  })
}

watch(() => props.realtimeData, () => {
  if (scene) {
    createSensors()
  }
}, { deep: true })

watch(() => props.sensorList, () => {
  if (scene) {
    createSensors()
  }
}, { deep: true })

onMounted(() => {
  console.log('Bridge3D mounted, waiting for container...')
  setTimeout(() => {
    console.log('Container ready, initializing...')
    initThree()
  }, 500)
})

onUnmounted(() => {
  if (animationId) {
    cancelAnimationFrame(animationId)
  }
  
  if (renderer) {
    const canvas = renderer.domElement
    if (canvas) {
      canvas.removeEventListener('click', handleClick)
      canvas.removeEventListener('mousedown', handleMouseDown)
      canvas.removeEventListener('mousemove', handleMouseMove)
      canvas.removeEventListener('mouseup', handleMouseUp)
      canvas.removeEventListener('mouseleave', handleMouseUp)
      canvas.removeEventListener('wheel', handleWheel)
    }
    renderer.dispose()
  }
  
  window.removeEventListener('resize', handleResize)
})
</script>

<style scoped>
.bridge-3d-container {
  width: 100%;
  height: 100%;
  position: relative;
  background: linear-gradient(135deg, #0f0f23 0%, #1a1a2e 50%, #16213e 100%);
  border-radius: 8px;
  overflow: hidden;
}

.loading-overlay {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(15, 15, 35, 0.8);
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  z-index: 10;
}

.loading-spinner {
  width: 40px;
  height: 40px;
  border: 4px solid rgba(90, 127, 181, 0.3);
  border-top: 4px solid #5a7fb5;
  border-radius: 50%;
  animation: spin 1s linear infinite;
  margin-bottom: 16px;
}

@keyframes spin {
  0% { transform: rotate(0deg); }
  100% { transform: rotate(360deg); }
}

.loading-overlay p {
  color: #fff;
  font-size: 14px;
  margin: 0;
}

.error-overlay {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(15, 15, 35, 0.8);
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  z-index: 10;
}

.error-message {
  color: #ff4444;
  font-size: 14px;
  margin-bottom: 16px;
  text-align: center;
}

.sensor-tooltip {
  position: absolute;
  background: rgba(20, 20, 40, 0.95);
  border: 1px solid #5a7fb5;
  border-radius: 8px;
  padding: 12px;
  min-width: 160px;
  z-index: 100;
  pointer-events: none;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.5);
}

.tooltip-title {
  color: #fff;
  font-size: 14px;
  font-weight: bold;
  margin-bottom: 8px;
  padding-bottom: 8px;
  border-bottom: 1px solid rgba(90, 127, 181, 0.3);
}

.tooltip-row {
  display: flex;
  justify-content: space-between;
  color: #aaa;
  font-size: 12px;
  margin: 4px 0;
}

.tooltip-row span:last-child {
  color: #fff;
}

.alarm-value {
  color: #ff4444 !important;
  font-weight: bold;
}

.alarm-badge {
  display: inline-block;
  background: #ff4444;
  color: #fff;
  font-size: 10px;
  padding: 2px 8px;
  border-radius: 4px;
  margin-top: 8px;
  font-weight: bold;
}
</style>