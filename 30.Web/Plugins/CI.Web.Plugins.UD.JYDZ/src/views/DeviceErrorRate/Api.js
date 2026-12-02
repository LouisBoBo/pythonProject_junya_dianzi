import axios from '@/util/api.request'
//FQA日报表
export const GetRepairDetails_Day = (params) => {
    return axios.request({
        url:'/api/QM/IPQC/FQAInspectRecord/GetRepairDetails_Day',
        method: 'get',
        params
    })
}
//FQA周报表
export const GetRepairDetails_Week = (params) => {
    return axios.request({
        url:'/api/QM/IPQC/FQAInspectRecord/GetRepairDetails_Week',
        method: 'get',
        params
    })
}
// FQA月报表
export const GetRepairDetails_Month = (params) => {
    return axios.request({
        url:'/api/QM/IPQC/FQAInspectRecord/GetRepairDetails_Month',
        method: 'get',
        params
    })
}

// 获取FQA模版
export const GetIpqcTemp = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/GetIPQC_TEMP_NAME?condition=&pageIndex=1&pageSize=10000&TempType=FQA',
        method: 'get',
    })
}

//获取设备故障率
export const GetListByDataSetId = (data) => {
    return axios.request({
        url:`/api/MD/DataSet/GetListByDataSetId`,
        method: 'post',
        data
    })
}
//根据CID获取故障率详情
export const GetRepairDetailsByIds = (data) => {
    return axios.request({
        url:`/api/JYDZ/Repair/GetRepairDetailsByIds`,
        method: 'post',
        data
    })
}


// 获取查看批退率详情列表
export const GetRecordDetails = (params) => {
    return axios.request({
        url:'/api/qm/ipqc/FQAInspectRecord/GetRecordDetails',
        method: 'get',
        params
    })
}
