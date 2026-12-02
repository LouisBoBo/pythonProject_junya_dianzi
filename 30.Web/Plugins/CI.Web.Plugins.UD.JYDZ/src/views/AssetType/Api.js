import axios from '@/util/api.request'

// 
export const GetAll_EAM_EquipMentData = (params) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/GetAll_EAM_EquipMentData',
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
export const AddEAM_EquipMentData = (data) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/AddEAM_EquipMentData',
        method: 'post',
        data
    })
}
export const UpdateEAM_EquipMentData = (data) => {
    return axios.request({
        url:'/api/JYDZ/AssetManageMent/UpdateEAM_EquipMentData',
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
export const GetAllPrinters = (params) => {
    return axios.request({
        url:'/api/PnlCode/Common/GetAllPrinters',
        method: 'get',
        // params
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


