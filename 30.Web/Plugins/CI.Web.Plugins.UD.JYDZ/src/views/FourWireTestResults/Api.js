import axios from '@/util/api.request'

// 查询列表
export const Get_Point_UPLOAD_Data_Dtl = (params) => {
    return axios.request({
        url:'/api/JYDZ/Defective/Get_Point_UPLOAD_Data_Dtl',
        method: 'get',
        params
    })
}
// 查询列表
export const Get_Point_UPLOAD_Data = (params) => {
    return axios.request({
        url:'/api/JYDZ/Defective/Get_Point_UPLOAD_Data',
        method: 'get',
        params
    })
}

//查询缺陷类型
export const GetByParentCode = (params) => {
    return axios.request({
        url:'/api/sys/Dictionary/GetByParentCode?parentCode=DefectType',
        method: 'get',
        params
    })
}
//查询工序
export const GetAll = (condition) => {
    return axios.request({
        url:`/api/bd/Process/GetAll?condition=${condition}&pageIndex=1&pageSize=10000`,
        method: 'get',
    })
}
//查询产品类型
export const GetItemInfo = (params) => {
    return axios.request({
        url:`/api/JYDZ/Defective/GetItemInfo`,
        method: 'get',
        params
    })
}
//新增
export const AddDefectiveData = (data) => {
    return axios.request({
        url:`/api/JYDZ/Defective/AddDefectiveData`,
        method: 'post',
        data
    })
}
//修改
export const UpdateDefectiveData = (data) => {
    return axios.request({
        url:`/api/JYDZ/Defective/UpdateDefectiveData`,
        method: 'post',
        data
    })
}
//查询产品类型
export const GetUserRole = (userName) => {
    return axios.request({
        url:`/api/JYDZ/Defective/GetUserRole?userName=${userName}`,
        method: 'get',
        // data
    })
}


