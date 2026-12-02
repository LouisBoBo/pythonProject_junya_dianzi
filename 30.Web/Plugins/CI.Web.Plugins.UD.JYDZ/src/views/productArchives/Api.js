import axios from '@/util/api.request'

//获取产品分类
export const GetAll = (params) => {
    return axios.request({
        url:'/api/BD/ItemType/getall',
        method: 'get',
        params
    })
}

//获取产品档案
export const GetItemAll = (params) => {
    return axios.request({
        url:'/api/BD/Item/GetAllData',
        method: 'get',
        params
    })
}

//添加产品档案
export const Add = (data) => {
    return axios.request({
        url:'/api/BD/Item/Add',
        method: 'post',
        data
    })
}
//编辑产品档案
export const Update = (data) => {
    return axios.request({
        url:'/api/BD/Item/Update',
        method: 'post',
        data
    })
}

//获取管控方式
export const GetTypes = () => {
    return axios.request({
        url:'/api/BD/ItemType/GetTypes',
        method: 'get',
    })
}

//获取工艺流程
export const GetRoute = (params) => {
    return axios.request({
        url:'/api/BD/Route/getall',
        method: 'get',
        params
    })
}