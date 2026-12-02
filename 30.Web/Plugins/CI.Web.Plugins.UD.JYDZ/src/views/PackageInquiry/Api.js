import axios from '@/util/api.request'
// 获取所有包装信息
export const GetAllDatas = (params) => {
    return axios.request({
        url:'/api/Package/Report/GetAllPackageDatas',
        method: 'get',
        params
    })
}

// 获取内包信息
export const GetInsideDatas = (params) => {
    return axios.request({
        url:'/api/Package/Report/GetPackage_N',
        method: 'get',
        params
    })
}

// 获取SET码
export const GetSETDatas = (params) => {
    return axios.request({
        url:'/api/Package/Report/GetPackage_Set',
        method: 'get',
        params
    })
}
