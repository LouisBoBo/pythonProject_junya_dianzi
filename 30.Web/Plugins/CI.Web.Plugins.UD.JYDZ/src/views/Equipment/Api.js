import axios from '@/util/api.request'

// 查询设备列表
export const GetList = (params) => {
  return axios.request({
    url: '/api/JYDZ/Equipment/GetList',
    method: 'get',
    params
  })
}

// 查询设备计量详情
export const GetEquipmentMeasure = (params) => {
  return axios.request({
    url: '/api/JYDZ/Equipment/GetEquipmentMeasure',
    method: 'get',
    params
  })
}

// 保存设备计量详情
export const SaveEquipmentMeasure = (data) => {
  return axios.request({
    url: '/api/JYDZ/Equipment/SaveEquipmentMeasure',
    method: 'post',
    data
  })
}

// 查询部门列表
export const GetDeptList = () => {
  return axios.request({
    url: '/api/JYDZ/Common/GetDeptList',
    method: 'get'
  })
}

// 查询字典列表
export const GetDictionaryList = (params) => {
  return axios.request({
    url: '/api/JYDZ/Common/GetDictionaryList',
    method: 'get',
    params
  })
}
