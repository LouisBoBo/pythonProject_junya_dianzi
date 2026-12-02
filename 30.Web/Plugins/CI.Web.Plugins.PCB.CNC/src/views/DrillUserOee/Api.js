import axios from '@/util/api.request'
//
export const GetDrillUserOee = (params) => {
    return axios.request({
        url:'/api/cnc/Report/GetDrillUserOee',
        method: 'get',
        params
    })
}