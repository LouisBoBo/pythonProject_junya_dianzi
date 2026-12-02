import axios from '@/util/api.request'


export const GetUserWc = (params) => {
    return axios.request({
        url:'/api/UD/MO/UserAttendance/GetUserWc',
        method: 'get',
        params
    })
}
export const GetUserData = (params) => {
    return axios.request({
        url:'/api/UD/MO/UserAttendance/GetUserData',
        method: 'get',
        params
    })
}
export const GetAttendanceDatas = (params) => {
    return axios.request({
        url:'/api/UD/MO/UserAttendance/GetAttendanceDatas',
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


