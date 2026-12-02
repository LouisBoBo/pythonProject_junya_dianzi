import axios from '@/util/api.request'

// 模板
export const GetWsTemplate = (params) => {
    return axios.request({
        url:'/api/SFC/WS/Report/GetWsTemplate',
        method: 'get',
        params
    })
}
// 获取审核列表数据
export const GetIQCData = (params) => {
    return axios.request({
        url:'/api/qm/iqc/IQCInspectRecord/GetIQCData',
        method: 'get',
        params
    })
}

// 获取项目详情
export const GetInspectItem = (params) => {
    return axios.request({
        url: '/api/qm/ipqc/FQAInspectRecord/GetInspectItem',
        method: 'get',
        params
    })
}
// 审核接口
export const AuditIQCRecord = (data) => {
    return axios.request({
        url:'/api/qm/iqc/IQCInspectRecord/AuditIQCRecord',
        method: 'post',
        data
    })
}

// FQC模板
export const GetIpqcTemp = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/GetIPQC_TEMP_NAME?condition=&pageIndex=1&pageSize=10000&TempType=FQA',
        method: 'get',
    })
}
export const EditItems = (data) => {
    return axios.request({
        url:'/api/qm/ipqc/Report/EditItems',
        method: 'post',
        data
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
