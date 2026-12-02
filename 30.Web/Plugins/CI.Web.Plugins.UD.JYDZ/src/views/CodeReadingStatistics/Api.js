import axios from '@/util/api.request'

// 查询打码报表
export const SearchReadCodeList = (data) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/SearchReadCodeList',
        method: 'post',
        data
    })
}
// 查询读码率
export const StatReaderReadRate = (data) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/StatReaderReadRate',
        method: 'post',
        data
    })
}

//查询打码机
export const GetAllCodeReaders = (params) => {
    return axios.request({
        url:'/api/PnlCode/Common/GetAllCodeReaders',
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


