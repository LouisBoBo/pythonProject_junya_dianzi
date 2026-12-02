import axios from '@/util/api.request'

// 获取钻孔状态数据
export function getDrillingStatus() {
  return axios.request({
    url: '/api/zl/Drill/GetDrillState',
    method: 'get',
    params: {
      deviceType: 1
    }
  })
}

// 获取工作中心列表
export function getWorkCenters() {
  return axios.request({
    url: '/api/work-centers',
    method: 'get'
  })
}

// 获取车间列表
export function getWorkshops() {
  return axios.request({
    url: '/api/workshops',
    method: 'get'
  })
}

