import axios from '@/util/api.request'

// 获取检验记录列表数据
export const GetReport = (params) => {
    return axios.request({
        url:'/api/qm/jydz/InspectRecord/GetReport',
        method: 'get',
        params
    })
}

// IPQC模板
export const GetIpqcTemp = (params) => {
    return axios.request({
        url:'/api/NP/Template/GetIpqcTemp',
        method: 'get',
        params
    })
}
export const GetReportInfo= (params) =>{
    return axios.request({
        url:'/api/qm/jydz/InspectRecord/GetReportInfo',
        method: 'get',
        params
    })
}

export const ExportExcel = (data) => {
      return axios.request({
      responseType: 'blob',
        url:'/api/md/TemplateDesign/ExportExcel/download',
         method: 'post',
        data
      })
}
export const ExportPdf = (data) => {
    return axios.request({
    responseType: 'blob',
      url:'/api/md/TemplateDesign/ExportPdf/download',
       method: 'post',
      data
    })
}