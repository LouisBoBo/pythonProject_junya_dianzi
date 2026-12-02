import axios from '@/util/api.request'


// 服务器下拉框
export const GetStationDatas = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/GetStationDatas',
        method: 'get',
        params
    })
}
// 水平线下拉框
export const GetWcByStation = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/GetWcByStation',
        method: 'get',
        params
    })
}
// 碎片图  
export const GetDateTimeStatus = (params) => {
    return axios.request({
        url:'/api/JYDZ/WC/GetDateTimeStatus',
        method: 'get',
        params
    })
}
