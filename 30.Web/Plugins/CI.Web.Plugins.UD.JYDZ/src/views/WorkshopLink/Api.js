import axios from '@/util/api.request'

// 获取所有车间
export const getAll = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/Get_WC_Info',  
        method: 'get',
        params
    })
}
// 获取所有部门
export const GetProcessList = (params) => {
    return axios.request({
        url:'/api/SYS/Organization/GetAllOrganization',
        method: 'get',
        params
    })
}
// 获取车间关联部门 
export const GetItemById = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/Get_ORG_Info',
        method: 'get',
        params
    })
}
// 删除车间关联部门(wcId=0删除全部) 
export const DelItemById = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/DeleteBandCWC_ORG',
        method: 'get',
        params
    })
}
// 车间关联部门保存
export const Save = (data) => {
    return axios.request({
        url:'/api/JYDZ/WC/GetBandCWC_ORG',
        method: 'post',
        data
    })
}

