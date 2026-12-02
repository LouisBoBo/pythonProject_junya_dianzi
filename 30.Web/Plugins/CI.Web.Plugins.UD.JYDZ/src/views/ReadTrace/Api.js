import axios from '@/util/api.request'

// 查询打码报表
export const PnlCodeTraceBack = (params) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/PnlCodeTraceBack',
        method: 'get',
        params
    })
}
// 查询打码报表
export const GetPnlListByLotNoInReader = (params) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/GetPnlListByLotNoInReader',
        method: 'get',
        params
    })
}

//查询打码机
export const GetAllPrinters = (params) => {
    return axios.request({
        url:'/api/PnlCode/Common/GetAllPrinters',
        method: 'get',
        // params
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


