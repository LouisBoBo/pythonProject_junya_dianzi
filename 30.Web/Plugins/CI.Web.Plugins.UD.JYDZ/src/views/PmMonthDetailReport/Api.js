import axios from '@/util/api.request'
// 获取此模板详细月数据
export const GetPMMonthDetailData = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetRes_Inspection_Record',
        method: 'get',
        params
    })
}
// 模板下拉框数据
export const GetTemp = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetTemp',
        method: 'get',
        params
    })
}
// 设备下拉框数据
export const GetWcByTemp = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetSelectedWc',
        method: 'get',
        params
    })
}
// 根据模板编号获取文件信息
export const GetFileTempInfo = (params) => {
    return axios.request({
        url:'/api/Esop/GetFileTempInfo',
        method: 'get',
        params
    })
}
// 文件设下拉
export const GetAllWcByTempByID = (params) => {
    return axios.request({
        url:'/api/PM/InspectionReport/GetAllWcByTempByID',
        method: 'get',
        params
    })
}

// 文件列表
export const GetAllResInspectionRecord = (params) => {
    return axios.request({
        url:'/api/PM/InspectionManage/GetAllResInspectionRecord',
        method: 'get',
        params
    })
}

// 文件模板获取文件信息
export const GetAllFileTempInfo = (params) => {
    return axios.request({
        url:'/api/Esop/GetAllFileTempInfo',
        method: 'get',
        params
    })
}

// 车间
export const GetWcData = () => {
    return axios.request({
        url:'/api/TPM/InspectionReport/GetWcData',
        method: 'get',     
    })
}


//获取树
export const GetAll = (params) => {
    return axios.request({
      url: '/api/TPM/InspectionReport/GetEQUIPMENT_CHECK_REPORT',
      method: 'get',
      params
    })
  }
  