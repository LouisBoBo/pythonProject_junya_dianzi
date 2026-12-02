import axios from '@/util/api.request'
//获取模板信息
export const GetAllData = (params) => {
    return axios.request({
        url:'/api/NP/Template/GetAllData',
        method: 'get',
        params
    })
}