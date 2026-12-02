import axios from '@/util/api.request'
// 维修查询
export const GetNewRepairDatas = (params) => {
    return axios.request({
        url:'/api/JYDZ/Repair/GetNewRepairDatas',
        method: 'get',
        params
    })
}


// 获取人员
export const getAssignList = (params) => {
    return axios.request({
        url:`/api/eam/repairJYDZ/GetUser`,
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
// 审批
export const UpdateAssignment = (data) => {
    return axios.request({
        url:'/api/JYDZ/Repair/UpdateAssignment',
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
