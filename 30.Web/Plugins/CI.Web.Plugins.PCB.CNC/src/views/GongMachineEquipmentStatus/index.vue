<template>
  <div class="drilling-status">
    <!-- 查询条件区 -->
    <el-form :inline="true" class="search-form" size="small">
      <el-form-item label="设备状态:">
        <el-select v-model="deviceStatus" placeholder="请选择" @change="handleStatusChange">
          <el-option label="全部" value="all" />
          <el-option label="工作中" value="work" />
          <el-option label="报警中" value="alarm" />
          <el-option label="停机中" value="stop" />
          <el-option label="离线中" value="offline" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="fetchData">查询</el-button>
        <el-button @click="resetQuery">重置</el-button>
      </el-form-item>
    </el-form>

    <!-- 状态统计区 -->
    <el-row class="status-overview" :gutter="10">
      <el-col :span="4">
        <el-card shadow="hover">
          <div class="overview-item rate-item">
            <div class="label">稼动率</div>
            <div class="values" :class="{ 'reached': statistics.actualRate >= statistics.targetRate }">
              <div class="actual">{{statistics.actualRate}}%</div>
              <div class="target">目标:{{statistics.targetRate}}%</div>
            </div>
            <div class="progress-circle">
              <el-progress type="circle" 
                          :percentage="statistics.actualRate"
                          :stroke-width="10"
                          :color="statistics.actualRate >= statistics.targetRate ? '#67C23A' : '#E6A23C'"
                          :width="60">
              </el-progress>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="4">
        <el-card shadow="hover">
          <div class="overview-item rate-item">
            <div class="label">开动率</div>
            <div class="values" :class="{ 'reached': statistics.startRate >= 100 }">
              <div class="actual">{{statistics.startRate}}%</div>
              <div class="target">目标:100%</div>
            </div>
            <div class="progress-circle">
              <el-progress type="circle" 
                          :percentage="statistics.startRate"
                          :stroke-width="10"
                          :color="statistics.startRate >= 100 ? '#67C23A' : '#E6A23C'"
                          :width="60">
              </el-progress>
            </div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="4">
        <el-card shadow="hover">
          <div class="overview-item model-item">
            <div class="label">生产型号</div>
            <div class="model-count">
              <span class="number">{{statistics.modelCount}}</span>
              <span class="unit">个</span>
            </div>
            <i class="el-icon-s-operation model-icon"></i>
          </div>
        </el-card>
      </el-col>
      <el-col :span="3">
        <el-card shadow="hover">
          <div class="overview-item working">
            <div class="label">工作中</div>
            <div class="value">{{statistics.workingCount}}</div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="3">
        <el-card shadow="hover">
          <div class="overview-item alarm">
            <div class="label">报警中</div>
            <div class="value">{{statistics.alarmCount}}</div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="3">
        <el-card shadow="hover">
          <div class="overview-item stopped">
            <div class="label">停机中</div>
            <div class="value">{{statistics.stoppedCount}}</div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="3">
        <el-card shadow="hover">
          <div class="overview-item offline">
            <div class="label">离线中</div>
            <div class="value">{{statistics.offlineCount || 0}}</div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 设备状态网格 -->
    <div class="device-grid">
      <div v-for="device in devices" 
           :key="device.id" 
           class="device-card"
           :class="getCardClass(device.status)">
        <div class="card-header">
          <span class="device-id">{{device.id}}</span>
        </div>
        <div class="card-body">
          <div class="status-row">
            <span class="label">状态</span>
            <span class="status-text">{{device.statusText}}</span>
          </div>
          <div class="rate-row">
            <span class="label">稼动率</span>
            <span class="value">{{device.operationRate}}%</span>
          </div>
          <div class="model-row">
            <span class="label">生产型号</span>
            <el-tooltip :content="device.modelNo" placement="top" :disabled="!isOverflow(device.modelNo)">
              <span class="value model-value">{{device.modelNo}}</span>
            </el-tooltip>
          </div>
          <div class="progress-bar">
            <el-tooltip :content="`${device.operationRate}%`" placement="top">
              <div class="progress" :style="{width: device.operationRate + '%', backgroundColor: getProgressColor(device.status)}"></div>
            </el-tooltip>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getDrillingStatus } from './Api'

export default {
  name: 'GongMachineEquipmentStatus',
  
  data() {
    return {
      deviceStatus: 'all',
      loading: false,
      statistics: {
        actualRate: 0,
        targetRate: 85,
        startRate: 0,
        modelCount: 0,
        workingCount: 0,
        alarmCount: 0,
        stoppedCount: 0,
        offlineCount: 0
      },
      devices: [],
      allDevices: [], // 保存所有设备数据
      gridHeight: null
    }
  },

  methods: {
    getStatusType(status) {
      const statusMap = {
        working: 'success',
        alarm: 'danger',
        stopped: 'warning',
        standby: 'info'
      }
      return statusMap[status] || 'info'
    },

    getProgressColor(status) {
      const colorMap = {
        'working': '#2196F3', // 蓝色进度条
        'alarm': '#F56C6C',   // 红色进度条
        'stopped': '#E6A23C', // 黄色进度条
        'offline': '#404040'  // 深灰色进度条
      }
      return colorMap[status] || '#2196F3'
    },

    convertStatus(status) {
      const statusMap = {
        'WORK': 'working',
        'ALARM': 'alarm',
        'STOP': 'stopped',
        'OFFLINE': 'offline'
      }
      return statusMap[status] || 'stopped'
    },

    getStatusText(status) {
      const textMap = {
        'WORK': '工作中',
        'ALARM': '报警中',
        'STOP': '停机中',
        'OFFLINE': '离线中'
      }
      return textMap[status] || '停机中'
    },

    handleStatusChange() {
      if (this.deviceStatus === 'all') {
        this.devices = this.allDevices
      } else {
        const statusMap = {
          'work': 'WORK',
          'alarm': 'ALARM',
          'stop': 'STOP',
          'offline': 'OFFLINE'
        }
        const targetStatus = statusMap[this.deviceStatus]
        this.devices = this.allDevices.filter(device => device.CSTATUS === targetStatus)
      }
      this.updateStatistics(this.devices)
    },

    updateStatistics(devices) {
      const totalDevices = this.allDevices.length
      const workingDevices = this.allDevices.filter(d => d.CSTATUS === 'WORK').length
      const alarmDevices = devices.filter(d => d.status === 'alarm').length
      const stoppedDevices = this.allDevices.filter(d => d.CSTATUS === 'STOP').length
      const offlineDevices = this.allDevices.filter(d => d.CSTATUS === 'OFFLINE').length

      // 计算开动率：(总数-离线数)/总数
      const activeDevices = totalDevices - offlineDevices

      this.statistics = {
        actualRate: Math.round(devices.reduce((sum, item) => sum + item.operationRate, 0) / devices.length * 100) / 100,
        targetRate: 85,
        startRate: Math.round((activeDevices / totalDevices) * 100 * 100) / 100,
        modelCount: new Set(devices.map(item => item.modelNo)).size,
        workingCount: workingDevices,
        alarmCount: alarmDevices,
        stoppedCount: stoppedDevices,
        offlineCount: offlineDevices
      }
    },

    async fetchData() {
      this.loading = true
      try {
        const { data } = await getDrillingStatus()
        if (data && Array.isArray(data.Datas)) {
          // 处理设备数据
          this.allDevices = data.Datas.map(item => ({
            id: item.CDEVICE_NAME,
            CSTATUS: item.CSTATUS,
            status: this.convertStatus(item.CSTATUS),
            statusText: this.getStatusText(item.CSTATUS),
            operationRate: item.COEE,
            modelNo: item.CPRODUCT_NAME
          }))

          // 根据当前选择的状态筛选设备
          if (this.deviceStatus === 'all') {
            this.devices = this.allDevices
          } else {
            const statusMap = {
              'work': 'WORK',
              'alarm': 'ALARM',
              'stop': 'STOP',
              'offline': 'OFFLINE'
            }
            const targetStatus = statusMap[this.deviceStatus]
            this.devices = this.allDevices.filter(device => device.CSTATUS === targetStatus)
          }

          // 更新统计数据
          this.updateStatistics(this.devices)
        } else {
          this.devices = []
          this.allDevices = []
          this.statistics = {
            actualRate: 0,
            targetRate: 85,
            startRate: 0,
            modelCount: 0,
            workingCount: 0,
            alarmCount: 0,
            stoppedCount: 0,
            offlineCount: 0
          }
        }
      } catch (error) {
        this.$message.error('获取数据失败')
        console.error(error)
      } finally {
        this.loading = false
      }
    },

    resetQuery() {
      this.deviceStatus = 'all'
      this.fetchData()
    },

    calculateGridHeight() {
      const totalHeight = document.querySelector('.drilling-status').offsetHeight
      const searchHeight = document.querySelector('.search-form').offsetHeight
      const overviewHeight = document.querySelector('.status-overview').offsetHeight
      this.gridHeight = totalHeight - searchHeight - overviewHeight - 45
    },

    getCardClass(status) {
      return {
        'status-working': status === 'working',
        'status-alarm': status === 'alarm',
        'status-stopped': status === 'stopped',
        'status-offline': status === 'offline'
      }
    },

    isOverflow(text) {
      // 判断文本是否超出显示范围
      const span = document.createElement('span')
      span.style.cssText = 'position:absolute; visibility:hidden; white-space:nowrap;'
      span.textContent = text
      document.body.appendChild(span)
      const width = span.offsetWidth
      document.body.removeChild(span)
      return width > 120 // 120px为预估的显示宽度，可根据实际情况调整
    }
  },

  mounted() {
    this.fetchData()
    this.calculateGridHeight()
    window.addEventListener('resize', this.calculateGridHeight)
  },

  beforeDestroy() {
    window.removeEventListener('resize', this.calculateGridHeight)
  }
}
</script>

<style lang="scss" scoped>
.drilling-status {
  height: calc(100vh - 133px);
  padding: 5px;
  display: flex;
  flex-direction: column;
  width: 100%;
  
  .search-form {
    text-align: right;
    margin-bottom: 10px;
    
    .el-form-item {
      margin-bottom: 0;
      margin-right: 15px;
      
      &:last-child {
        margin-right: 0;
      }
      
      &__label {
        font-weight: normal;
        padding-right: 8px;
      }
    }
  }

  .status-overview {
    margin-bottom: 5px;
    width: 100%;
    
    ::v-deep .el-card {
      height: 70px;
      border-radius: 8px;
      
      .el-card__body {
        padding: 0;
        height: 100%;
        display: flex;
        align-items: center;
        justify-content: center;
      }
    }
    
    .overview-item {
      text-align: center;
      width: 100%;
      padding: 8px;
      display: flex;
      flex-direction: column;
      justify-content: center;
      align-items: center;
      height: 100%;
      position: relative;
      
      &.rate-item {
        flex-direction: row;
        justify-content: space-between;
        align-items: center;
        padding: 5px 15px;
        
        .label {
          position: absolute;
          top: 5px;
          left: 15px;
          margin: 0;
          color: #606266;
          font-size: 14px;
          font-weight: bold;
        }
        
        .values {
          margin-top: 15px;
          text-align: left;
          transition: all 0.3s ease;
          
          &.reached {
            .actual {
              color: #67C23A;
            }
            
            .target {
              color: #67C23A;
              opacity: 0.8;
            }
          }
          
          .actual {
            color: #E6A23C;
            font-size: 20px;
            font-weight: bold;
            line-height: 1.2;
          }
          
          .target {
            color: #67C23A;
            opacity: 0.8;
            font-size: 13px;
          }
        }
        
        .progress-circle {
          margin-left: 10px;
        }
      }
      
      &.model-item {
        flex-direction: row;
        justify-content: space-between;
        align-items: center;
        padding: 5px 15px;
        
        .label {
          position: absolute;
          top: 5px;
          left: 15px;
          margin: 0;
          color: #606266;
          font-size: 14px;
          font-weight: bold;
        }
        
        .model-count {
          margin-top: 15px;
          text-align: left;
          
          .number {
            color: #303133;
            font-size: 24px;
            font-weight: bold;
          }
          
          .unit {
            color: #909399;
            font-size: 14px;
            margin-left: 4px;
          }
        }
        
        .model-icon {
          font-size: 40px;
          color: #409EFF;
          opacity: 0.8;
          margin-left: 15px;
        }
      }
      
      &.working {
        background-color: #90EE90;
        border: 2px solid #006400;
        border-radius: 4px;
        .value { color: #000000; }
      }
      
      &.alarm {
        background-color: #FF0000;
        border: 2px solid #8B0000;
        border-radius: 4px;
        .value { color: #000000; }
      }
      
      &.stopped {
        background-color: #FFD700;
        border: 2px solid #B8860B;
        border-radius: 4px;
        .value { color: #000000; }
      }
      
      &.offline {
        background-color: #808080;
        border: 2px solid #404040;
        border-radius: 4px;
        .value { color: #000000; }
      }
    }
  }

  .device-grid {
    flex: 1;
    overflow-y: auto;
    padding: 0;
    display: grid;
    grid-template-columns: repeat(6, 1fr);
    gap: 5px;
    border: 1px solid rgba(255, 255, 255, 0.2);
    border-radius: 10px;
    backdrop-filter: blur(10px);
    background: rgba(255, 255, 255, 0.1);
    padding: 8px;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
    
    .device-card {
      border: 3px solid #000;
      border-radius: 8px;
      overflow: hidden;
      height: 130px;
      display: flex;
      flex-direction: column;
      padding: 5px;

      &.status-working {
        background-color: #90EE90;
        border-color: #006400;
      }

      &.status-alarm {
        background-color: #FF0000;
        border-color: #8B0000;
      }

      &.status-stopped {
        background-color: #FFD700;
        border-color: #B8860B;
      }

      &.status-offline {
        background-color: #808080;
        border-color: #404040;
      }

      .card-header {
        margin-bottom: 2px;
        
        .device-id {
          font-size: 16px;
          font-weight: bold;
          color: #000;
        }
      }

      .card-body {
        flex: 1;
        display: flex;
        flex-direction: column;
        gap: 2px;

        .status-row,
        .rate-row,
        .model-row {
          display: flex;
          justify-content: space-between;
          align-items: flex-start;
          min-height: 20px;
          padding: 1px 0;

          .label {
            color: #000;
            font-size: 14px;
            flex-shrink: 0;
            margin-right: 8px;
            line-height: 1.3;
          }

          .value {
            color: #000;
            font-size: 14px;
            font-weight: bold;
            text-align: right;
            flex: 1;
            line-height: 1.3;
            
            &.model-value {
              max-width: 140px;
              display: -webkit-box;
              -webkit-line-clamp: 2;
              -webkit-box-orient: vertical;
              overflow: hidden;
              text-overflow: ellipsis;
              white-space: normal;
              word-break: break-all;
              min-height: 36px;
            }
          }
        }

        .progress-bar {
          height: 16px;
          background: #FFFFFF;
          border-radius: 0;
          overflow: hidden;
          margin-top: auto;
          margin-bottom: 4px;
          border: 2px solid #000;

          .progress {
            height: 100%;
            transition: width 0.3s ease;
          }
        }
      }
    }
  }
}
</style>
  