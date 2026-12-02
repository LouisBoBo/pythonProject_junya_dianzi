import axios from '@/util/api.request'
// 生产记录查询
export const GetWsLog = (params) => {
    return axios.request({
        url:'/api/SFC/WS/WorkCheck/GetCheckWsLog',
        method: 'get',
        params
    })
}
// 车间下拉查询接口
export const GetWsWc = (params) => {
    return axios.request({
        url:'/api/SFC/WS/Report/GetWsWc',
        method: 'get',
        params
    })
}

// 模板下拉框接口
export const GetWcTemplate = (params) => {
    return axios.request({
        url:'/api/SFC/WS/Report/GetTemplateByWc',
        method: 'get',
        params
    })
}

// 设备
export const GetDataByWc = (params) => {
    return axios.request({
        url:'/api/SFC/WS/Report/GetDataByWc',
        method: 'get',
        params
    })
}
// 模糊搜索产品编码获取数据
export const productCode = (params) => {
    return axios.request({
        url:'/api/sfc/ws/Report/GetItems',
        method: 'get',
        params
    })
}
// 模糊搜索获取工单数据
export const workOrder = (params) => {
    return axios.request({
        url:'/api/sfc/ws/Report/GetMos',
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
// 车间下拉查询接口
export const GetWcData = (params) => {
    return axios.request({
        url:'/api/SFC/WS/Report/GetWsWc',
        method: 'get',
        params
    })
}
// 生产记录确认
export const WsLogCheck = (data) => {
    return axios.request({
        url:'/api/SFC/WS/WorkCheck/WsLogCheck',
        method: 'post',
        data
    })
}
// 模糊搜索获取流程卡号数据
export const workCmo = (params) => {
    return axios.request({
        url:'/api/SFC/Mo/GetLikeData',
        method: 'get',
        params
    })
}
