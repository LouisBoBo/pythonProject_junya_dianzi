import axios from '@/util/api.request'
//获取列表
export const GetDeviceStatusBySp3 = (params) => {
    return axios.request({
        url:'/api/cnc/Report/GetDeviceStatusBySp3',
        method: 'get',
        params
    })
}

