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

//温湿度异常更新
export const UpdateTemperatureHour = (params) => {
    return axios.request({
        url:'/api/cnc/Common/UpdateTemperatureHour',
        method: 'get',
        params
    })
}

//过数异常处理
export const SyncProductRecord = (params) => {
    return axios.request({
        url:'/api/qm/ipqc/InspectAudit/SyncProductRecord',
        method: 'get',
        params
    })
}

