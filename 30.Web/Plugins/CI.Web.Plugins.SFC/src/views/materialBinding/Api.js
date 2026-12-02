import axios from '@/util/api.request'
// 工序下拉框接口
export const GetProcessDatas = (params) => {
    return axios.request({
        url:'/api/MEP/Material/GetProcessDatas',
        method: 'get',
        params
    })
}
// 模糊搜索产品编码获取数据
export const GetLikeData = (params) => {
    return axios.request({
        url:'/api/BD/Item/GetLikeData',
        method: 'get',
        params
    })
}
// 设备

export const GetWcLikeData = (params) => {
    return axios.request({
        url:'/api/MEP/Material/GetWcLikeData',
        method: 'get',
        params
    })
}
// 物料绑定
export const GetBindingDatas = (params) => {
    return axios.request({
        url:'/api/mep/MaterialTracking/GetBindingDatas',
        method: 'get',
        params
    })
}