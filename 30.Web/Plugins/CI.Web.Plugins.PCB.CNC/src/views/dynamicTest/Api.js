import axios from '@/util/api.request'
//获取列表
export const GetAllData = (params) => {
    return axios.request({
        url:'/api/cnc/Dynamic/GetAllData',
        method: 'get',
        params
    })
}
// 设备
export const GetDeviceDatas = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetDeviceDatas',
        method: 'get',
        params
    })
}

// 新增接口
export const BatchAdd = (data) => {
    return axios.request({
        url:'/api/cnc/Dynamic/BatchAdd',
        method: 'post',
        data
    })
}
