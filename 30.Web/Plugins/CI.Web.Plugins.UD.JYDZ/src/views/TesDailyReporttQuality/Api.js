import axios from '@/util/api.request'


// 成品板合格率查询
export const GetAllPROData = (params) => {
    return axios.request({
        url:'/api/JYDZ/Repair/GetAllPROData',
        method: 'get',
        params
    })
}
// 维修合格率
export const GetAll_REPData = (params) => {
    return axios.request({
        url:'/api/JYDZ/Repair/GetAll_REPData',
        method: 'get',
        params
    })
}
// 异常统计
export const GetAll_ErrorData = (params) => {
    return axios.request({
        url:'/api/JYDZ/Repair/GetAll_ErrorData',
        method: 'get',
        params
    })
}


