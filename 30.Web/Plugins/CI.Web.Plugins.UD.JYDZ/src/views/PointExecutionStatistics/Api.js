import axios from '@/util/api.request'

// 查询报表
export const StatInpectionTastDoRate = (params) => {
    return axios.request({
        url:'/api/tpm/InspectionLog/StatInpectionTastDoRate',
        method: 'get',
        params
    })
}
// 查询打码报表
export const SearchPrintCodeList = (data) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/SearchPrintCodeList',
        method: 'post',
        data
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


