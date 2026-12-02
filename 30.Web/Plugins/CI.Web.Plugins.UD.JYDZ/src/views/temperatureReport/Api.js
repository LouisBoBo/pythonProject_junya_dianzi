import axios from '@/util/api.request'


export const InsertStenciCtensionDatas = (data) => {
    return axios.request({
        url:'/api/smt/StencilCtension/InsertStenciCtensionDatas',
        method: 'post',
        data
    })
}


// 车间
export const GetWcData = (params) => {
    return axios.request({
        url:'/api/UD/MO/HeatHumidity/GetAddressName',
        method: 'get',
        params
    })
}
export const GetDatas = (params) => {
    return axios.request({
        url:'/api/UD/MO/HeatHumidity/GetNewDatas',
        method: 'get',
        params
    })
}
