import axios from '@/util/api.request'

// 查询打码报表
export const GetRepairCount = (params) => {
    return axios.request({
        url:'/api/JYDZ/Repair/GetRepairCount',
        method: 'get',
        params
    })
}
// 