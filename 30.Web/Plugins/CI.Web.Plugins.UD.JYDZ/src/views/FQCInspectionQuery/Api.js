import axios from '@/util/api.request'



  // 解析
  export const ParseFileFn = (data) => axios.request({
    url: '/api/hy/cost/import/mainmaterial/one',
    method: 'post',
    data
  })
  // 解析
  export const AddFQCReportItem = (data) => axios.request({
    url: '/api/jydz/Report/AddFQCReportItem',
    method: 'post',
    data
  })
  // 审批
  export const EditCheckItems = (data) => axios.request({
    url: '/api/jydz/Report/EditCheckItems',
    method: 'post',
    data
  })

  // export const ParseFileFn = (data) => axios.request({
  //   url: '/api/hy/cost/import/backmaterial',
  //   method: 'post',
  //   data
  // })



  // 列表查询
  export const getAll = (params) => axios.request({
    url: '/api/UD/MO/HeatHumidity/GetCheck_Work',
    method: 'get',
    params
  })
  // 列表查询
  export const GetAllData = (params) => axios.request({
    url: '/api/jydz/Report/GetAllData',
    method: 'get',
    params
  })
    // 列表查询
    export const GetAllDatas = (params) => axios.request({
      url: '/api/jydz/Report/GetAllDatas',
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
