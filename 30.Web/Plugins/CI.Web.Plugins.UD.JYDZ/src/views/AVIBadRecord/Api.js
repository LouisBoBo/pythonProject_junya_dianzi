import axios from '@/util/api.request'

// 设备下拉框
export const GetAviWc = (params) => {
    return axios.request({
        url:'/api/jydz/avi/GetAviWc',
        method: 'get',
        params
    })
}


// 列表查询
export const GetAll = (params) => {
    return axios.request({
        url:'/api/jydz/avi/GetAllAviDetectionRecordData',
        method: 'get',
        params
    })
}



