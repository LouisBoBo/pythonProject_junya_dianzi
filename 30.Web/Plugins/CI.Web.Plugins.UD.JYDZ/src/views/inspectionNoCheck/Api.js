import axios from '@/util/api.request'
// 点检未执行查询
export const GetUnExecutedTasksReason = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetUnExecutedTasks',
        method: 'get',
        params
    })
}
// 获取原因
export const GetByParentCodeReason = (params) => {
    return axios.request({
        url:'/api/sys/Dictionary/GetByParentCode',
        method: 'get',
        params
    })
}

// 提交数据
export const SubmitRemark = (data) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/SubmitRemark',
        method: 'post',
        data
    })
}
// 车间
export const GetWcData = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionReport/GetWcData',
        method: 'get',
        params
    })
}
// 导出接口
export const GetExportDatas = (data) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetExportDatas',
        method: 'post',
        data
    })
}

// 获取车间设备
export const GetWcLowerDatas = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionReport/GetWcLowerDatas',
        method: 'get',
        params
    })
}
