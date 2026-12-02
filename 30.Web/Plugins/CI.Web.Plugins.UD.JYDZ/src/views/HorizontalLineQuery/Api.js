import axios from '@/util/api.request'

// 查询列表
export const GetListByDataSetId = (params) => {
    return axios.request({
        url:'/api/jydz/MD/DataSet/GetListByDataSetId',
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
export const GetListByDataSet = (params) => {
    return axios.request({
        url:'/api/jydz/MD/DataSet/GetListByDataSet',
        method: 'get',
        params
    })
}


