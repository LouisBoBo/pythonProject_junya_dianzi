import axios from '@/util/api.request'

// 查询打码报表
export const SearchTransferCodeList = (data) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/SearchTransferCodeList',
        method: 'post',
        data
    })
}

//查询打码机
export const GetAllPrinters = (params) => {
    return axios.request({
        url:'/api/PnlCode/Common/GetAllPrinters',
        method: 'get',
        params
    })
}
//查询打码详情
export const GetPnlCodeDetail = (params) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/GetPnlCodeDetail',
        method: 'get',
        params
    })
}
//查询打码详情
export const GetInsideBarocde = (params) => {
    return axios.request({
        url:'/api/Data/Report/GetInsideBarocde',
        method: 'get',
        params
    })
}


