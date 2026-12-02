import axios from '@/util/api.request'
// 获取稼动率
export const GetDrillEachAxleOeeWc = (params) => {
    return axios.request({
        url:'/api/jydz/eap/axle/oee',
        method: 'get',
        params
    })
}