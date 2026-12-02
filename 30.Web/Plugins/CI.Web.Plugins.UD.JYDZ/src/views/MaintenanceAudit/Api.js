import axios from '@/util/api.request'
// 维修查询
export const GetRepairDatas_Web = (params) => {
    return axios.request({
        url:'/api/JYDZ/Repair/GetRepairDatas_Web',
        method: 'get',
        params
    })
}

// 获取车间下拉
export const GetWorkShop = (params) => {
    return axios.request({
        url:`/api/eam/Report/GetWorkShop?condition=${params}`,
        method: 'get'
    })
}
// 获取设备维修下拉
export const GetRepairStatus = (params) => {
    return axios.request({
        url:'/api/eam/Repair/GetRepairStatus',
        method: 'get',
        params
    })
}

// 获取故障类型
export const GetErrorCode = (params) => {
    return axios.request({
        url:'/api/eam/Repair/GetErrorCode',
        method: 'get',
        params
    })
}
// 审批
export const UpdateRepairClose_Web = (data) => {
    return axios.request({
        url:'/api/JYDZ/Repair/UpdateRepairClose_Web',
        method: 'post',
        data
    })
}
//驳回
export const UpdateRepairReject_Web = (data) => {
    return axios.request({
        url:'/api/JYDZ/Repair/UpdateRepairReject_Web',
        method: 'post',
        data
    })
}
