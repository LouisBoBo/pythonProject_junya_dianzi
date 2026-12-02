import axios from '@/util/api.request'

// 查询打码报表
export const GetAllWipQueryData = (params) => {
    return axios.request({
        url:'/api/JYDZ/Defective/GetAllWipQueryData',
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
//查询打码机
export const GetPnlCodeDetail = (params) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/GetPnlCodeDetail',
        method: 'get',
        params
    })
}


