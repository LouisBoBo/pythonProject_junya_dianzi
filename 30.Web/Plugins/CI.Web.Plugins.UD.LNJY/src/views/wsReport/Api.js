import axios from '@/util/api.request'
// 模板下拉框接口
export const GetTemplateByWc = (params) => {
    return axios.request({
        url:'/api/ud/lnjy/Report/GetTemplateByWc',
        method: 'get',
        params
    })
}
// 生产记录报表 - 列转行
export const GetWsLogAll = (params) => {
    return axios.request({
        url:'/api/ud/lnjy/Report/GetWsLogAll',
        method: 'get',
        params
    })
}
// 车间下拉框接口（模糊搜索）
export const GetWsWc = (params) => {
    return axios.request({
        url:'/api/ud/lnjy/Report/GetWsWc',
        method: 'get',
        params
    })
}

// 模糊搜索产品编码获取数据
export const productCode = (params) => {
    return axios.request({
        url:'/api/ud/lnjy/Report/GetItems',
        method: 'get',
        params
    })
}
// 模糊搜索获取工单数据
export const workOrder = (params) => {
    return axios.request({
        url:'/api/ud/lnjy/Report/GetMos',
        method: 'get',
        params
    })
}

// 设备
export const GetDataByWc = (params) => {
    return axios.request({
        url:'/api/ud/lnjy/Report/GetDataByWc',
        method: 'get',
        params
    })
}

