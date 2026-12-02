import axios from '@/util/api.request'

  // 导入提交
  export const SaveThreed_Data = (data) => axios.request({
    url: '/api/EAP/THReedrec/SaveThreed_Data',
    method: 'post',
    data
  })

  // 列表查询
  export const getAll = (params) => axios.request({
    url: '/api/EAP/THReedrec/GetAllTHREED_REPORT',
    method: 'get',
    params
  })
  // 列表查询
  export const GetAllTHREED_REPORT = (params) => axios.request({
    url: '/api/EAP/THReedrec/GetAllTHREED_REPORT',
    method: 'get',
    params
  })
    // 列表查询
    export const GetAllTHREED_REPORT_Dtl = (params) => axios.request({
      url: '/api/EAP/THReedrec/GetAllTHREED_REPORT_Dtl',
      method: 'get',
      params
    })

// 设备下拉框
export const GetWcInfo = (params) => {
  return axios.request({
      url:'/api/cnc/Common/GetWcInfo_AVI',
      method: 'get',
      params
  })
}
