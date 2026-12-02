import axios from '@/util/api.request'
// 模板
export const GetWsTemplate = (params) => {
    return axios.request({
        url:'/api/SFC/WS/Report/GetWsTemplate',
        method: 'get',
        params
    })
}
// 获取检验记录列表数据
export const GetPageData = (params) => {
    return axios.request({
        url:'/api/JYDZ/Report/GetPageData',
        // url:'/api/qm/jydz/InspectRecord/GetPageData',
        method: 'get',
        params
    })
}
// 获取项目详情
export const GetInspectItem = (params) => {
    return axios.request({
        url:'/api/QM/IPQC/Report/GetInspectItem',
        method: 'get',
        params
    })
}
// 模糊搜索获取流程卡号数据
export const workCmo = (params) => {
    return axios.request({
        url:'/api/SFC/Mo/GetLikeData',
        method: 'get',
        params
    })
}
// 删除
export const DelInspectRecordById = (params) => {
    return axios.request({
        url:'/api/QM/IPQC/InspectRecord/DelInspectRecordById',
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

// 获取检验类型
export const GetInspectTypes = (params) => {
    return axios.request({
        url:'/api/qm/ipqc/InspectStandard/GetInspectTypes',
        method: 'get',
        params
    })
}


// 工序下拉框
export const GetQMLinkProcessList = (params) => {
    return axios.request({
        url:'/api/qm/ipqc/Report/GetQMLinkProcessList',
        method: 'get',
        params
    })
}

// 导出详情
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
export const GetReportInfo= (params) =>{
    return axios.request({
        url:'/api/qm/jydz/InspectRecord/GetReportInfo',
        method: 'get',
        params
    })
}
