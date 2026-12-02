import axios from '@/util/api.request'
export const productData = (params) => {
    return axios.request({
        url:'/api/BD/WC/GetLikeData',
        method: 'get',
        params
    })
}
// 工序
export const GetLikeData = (params) => {
    return axios.request({
        url:'/api/BD/Process/GetLikeData',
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
// 点检确认列表接口
export const GetNoCheckTaskLog = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetNoCheckTaskLog',
        method: 'get',
        params
    })
}
// 点检确认详细信息接口
export const GetLogDINFO = (data) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetLogDINFO',
        method: 'post',
        data
    })
}
// 点检确认-通过接口
export const InspectionCheck = (data) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/InspectionCheck',
        method: 'post',
        data
    })
}


