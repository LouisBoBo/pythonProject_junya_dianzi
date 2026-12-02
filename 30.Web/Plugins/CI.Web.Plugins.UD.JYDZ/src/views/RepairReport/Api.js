import axios from '@/util/api.request'

export const GetRepairDetails_Day = (params) => {
    return axios.request({
        url:'/api/JYDZ/Repair/GetRepairDetails_Day',
        method: 'get',
        params
    })
}
export const GetRepairDetails_Month = (params) => {
    return axios.request({
        url:'/api/JYDZ/Repair/GetRepairDetails_Month',
        method: 'get',
        params
    })
}
// 