import axios from '@/util/api.request'

// 查询列表
export const GetWSLogMain = (params) => {
    return axios.request({
        url:'/api/SFC/WS/Report/GetWSLogMain',
        method: 'get',
        params
    })
}
//查询设备
export const GetListById = () => {
    return axios.request({
        url:'/api/jydz/MD/DataSet/GetListById',
        method: 'get',
    })
}
//查询设备详情
export const GetWSLogDtl = (params) => {
    return axios.request({
        url:'/api/jydz/Report/GetWSLogDtl',
        method: 'get',
        params
    })
}
// 生产记录项目
export const GetWsLogItem = (params) => {
    return axios.request({
        url:'/api/SFC/WS/Report/GetWsLogItem',
        method: 'get',
        params
    })
}


