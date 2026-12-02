import axios from '@/util/api.request'

// 查询打码报表
export const Get_QUALIFICATION_COUNT = () => {
    return axios.request({
        url:'/api/JYDZ/WC/Get_QUALIFICATION_COUNT',
        method: 'get',
    })
}
export const Get_QUALIFICATION_Detail = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/Get_QUALIFICATION_Detail',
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
//查询打码详情
export const GetPrintCodeListByLot = (params) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/GetPrintCodeListByLot',
        method: 'get',
        params
    })
}


