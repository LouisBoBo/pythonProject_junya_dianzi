import axios from '@/util/api.request'


// 模糊搜索产品编码获取数据
export const productCode = (params) => {
    return axios.request({
        url:'/api/sfc/ws/Report/GetItems',
        method: 'get',
        params
    })
}
// 模糊搜索产品编码获取数据
export const AddData = (data) => {
    return axios.request({
        url:'/api/JYDZ/Repair/AddData',
        method: 'post',
        data
    })
}


