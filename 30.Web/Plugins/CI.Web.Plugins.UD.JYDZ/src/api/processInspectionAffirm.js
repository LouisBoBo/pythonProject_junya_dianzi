import axios from '@/util/api.request'
export const productData = (params) => {
    return axios.request({
        url:'/api/BD/WC/GetLikeData',
        method: 'get',
        params
    })
}
export const GetLikeData = (params) => {
    return axios.request({
        url:'/api/BD/Process/GetLikeData',
        method: 'get',
        params
    })
}
export const GetNoCheckTaskLog_Process = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetNoCheckTaskLog_Process',
        method: 'get',
        params
    })
}
export const GetWcData = (params) => {
    return axios.request({
        url:'/api/TPM/InspectionReport/GetWcData',
        method: 'get',
        params
    })
}
export const GetLogDINFO = (data) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/GetLogDINFO',
        method: 'post',
        data
    })
}
export const InspectionCheck_Process = (data) => {
    return axios.request({
        url:'/api/TPM/InspectionLog/InspectionCheck_Process',
        method: 'post',
        data
    })
}
