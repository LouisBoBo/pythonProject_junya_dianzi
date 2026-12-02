import axios from '@/util/api.request'


//根据工号查找账户
export const GetEmpolyInfo = (data) => {
    return axios.request({
        url:'/api/TPM/Tool/GetEmpolyInfo',
        method: 'post',
        data
    })
}
//选择模板
export const GetItemById = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/GetIPQC_TEMP_NAME?condition=&pageIndex=1&pageSize=10000&TempType=FQA',
        method: 'get',
        params
    })
}

export const GetMoByProcess = (params) => {
    return axios.request({
        url:'/api/QM/IPQC/TemplateLink/GetMoByProcess',
        method: 'get',
        params
    })
}
export const GetInfoByNo = (params) => {
    return axios.request({
        url:'/api/SFC/Mo/GetInfoByNo',
        method: 'get',
        params
    })
}
//通过模板ID获取项目
export const GetTemplateItemById = (params) => {
    return axios.request({
        url:'/api/QM/IPQC/FQAInspectRecord/GetTemplateItemById',
        method: 'get',
        params
    })
}
//提交
export const Save = (data) => {
    return axios.request({
        url:'/api/qm/ipqc/FQAInspectRecord/Save',
        method: 'post',
        data
    })
}
//保存测厚仪校正检验数据
export function SaveNoOrder(data) {
    return axios.request({
        url:'/api/qm/ipqc/FQAInspectRecord/SaveNoOrder',
        method: 'post',
        data
    })
    
}

// 保存检验记录
export const UpdateInspection = (data) => {
    return axios.request({
        url:'/api/qm/ipqc/InspectStandard/UpdateInspection',
        method: 'post',
        data
    })
}

// 隐藏按钮
export const GetDetailsByTypeNo = (params) => {
    return axios.request({
        url:'/api/sys/ParamService/GetDetailsByTypeNo',
        method: 'get',
        params
    })
}
// 获取复制上一次记录
export const GetPreviousInspectRecord = (params) => {
    return axios.request({
        url:'/api/QM/IPQC/InspectRecord/GetPreviousInspectRecord2',
        method: 'get',
        params
    })
}