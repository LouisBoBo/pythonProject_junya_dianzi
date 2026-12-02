import axios from '@/util/api.request'


export const InsertStenciCtensionDatas = (data) => {
    return axios.request({
        url:'/api/smt/StencilCtension/InsertStenciCtensionDatas',
        method: 'post',
        data
    })
}

export const UpdateStenciCtensionDatas = (data) => {
    return axios.request({
        url:'/api/smt/StencilCtension/UpdateStenciCtensionDatas',
        method: 'post',
        data
    })
}
export const DelectStenciCtensionDatas = (data) => {
    return axios.request({
        url:'/api/smt/StencilCtension/DelectStenciCtensionDatas',
        method: 'post',
        data
    })
}

export const GetCustomerAlDatas = (params) => {
    return axios.request({
        url:'/api/smt/StencilCtension/GetCustomerAllDatas',
        method: 'get',
        params
    })
}
export const GetStenciCtensionDatas = (params) => {
    return axios.request({
        url:'/api/smt/StencilCtension/GetStenciCtensionDatas',
        method: 'get',
        params
    })
}


