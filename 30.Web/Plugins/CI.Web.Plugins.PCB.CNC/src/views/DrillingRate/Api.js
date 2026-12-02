import axios from '@/util/api.request'
// 设备下拉框
export const GetWcInfo = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetDrillNo',
        method: 'get',
        params
    })
}

export const GetOeeReport = (params) => {
    return axios.request({
        url:'/api/cnc/Report/GetOeeReport',
        method: 'get',
        params
    })
}
