import axios from '@/util/api.request'

// 查询设备列表
export const GetList = (params) => {
  return axios.request({
    url: '/api/JYDZ/Equipment/GetEquipmentMeasureList',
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

// 查询校验记录列表
export const GetCheckList = (params) => {
  return axios.request({
    url: '/api/JYDZ/EquipmentCheck/GetList',
    method: 'get',
    params
  })
}

// 删除校验记录
export const DeleteCheck = (params) => {
  return axios.request({
    url: '/api/JYDZ/EquipmentCheck/Delete',
    method: 'get',
    params
  })
}

// 保存校验记录
export const SaveCheck = (data) => {
  return axios.request({
    url: '/api/JYDZ/EquipmentCheck/Save',
    method: 'post',
    data
  })
}

// 上传校验文件
export const UploadFiles = (data) => {
  return axios.request({
    url: '/api/JYDZ/EquipmentCheck/UploadFiles',
    method: 'post',
    data
  })
}

// 下载模板
export const DownloadFiles = (params) => {
    return axios.request({
        url:'/api/JYDZ/EquipmentCheck/DownloadFiles',
        method: 'get',
        params
    })  
}