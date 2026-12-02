import axios from '@/util/api.request'

// 
export const GetAllAssetData = (params) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/GetAllAssetData',
        method: 'get',
        params
    })
}
export const GetAllAssetTypeData = (params) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/GetAllAssetTypeData',
        method: 'get',
        params
    })
}
// 
export const Page = (data) => {
    return axios.request({
        url:'/api/md/formdata/Page',
        method: 'post',
        data
    })
}
//
export const AddEAM_ASSETData = (data) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/AddEAM_ASSETData',
        method: 'post',
        data
    })
}
export const AddEAM_SETTypeTData = (data) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/AddEAM_SETTypeTData',
        method: 'post',
        data
    })
}
export const DeleteEAM_SETTypeTData = (params) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/DeleteEAM_SETTypeTData',
        method: 'get',
        params
    })
}
export const UpdateEAM_ASSETData = (data) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/UpdateEAM_ASSETData',
        method: 'post',
        data
    })
}
//上传图片
export const UploadImages = (data) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/UploadImages',
        method: 'post',
        data
    })
}

//
export const GetByParentCode = (params) => {
    return axios.request({
        url:'/api/sys/Dictionary/GetByParentCode?parentCode=MANUFACTURER',
        method: 'get',
        // params
    })
}
//
export const GetAll = (params) => {
    return axios.request({
        url:'/api/bd/Supplier/GetAll',
        method: 'get',
        params
    })
}
//
export const GetPnlCodeDetail = (params) => {
    return axios.request({
        url:'/api/PnlCode/StatReport/GetPnlCodeDetail',
        method: 'get',
        params
    })
}


