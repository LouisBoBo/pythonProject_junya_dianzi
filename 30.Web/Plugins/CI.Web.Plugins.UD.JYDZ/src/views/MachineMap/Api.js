import axios from '@/util/api.request'
// 设备下拉框
export const GetWcInfo = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetWcInfo',
        method: 'get',
        params
    })
}
// 碎片图  加工信息  状态分布
export const GetDateTimeStatus = (params) => {
    return axios.request({
        url:'/api/cnc/Report/GetDateTimeStatus',
        method: 'get',
        params
    })
}
// 状态分布
