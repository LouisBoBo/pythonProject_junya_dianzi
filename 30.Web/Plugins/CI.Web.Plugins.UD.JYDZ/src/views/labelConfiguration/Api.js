import axios from '@/util/api.request'
// 标签列表
export const GetAllTemplateDatas = (params) => {
    return axios.request({
        url:'/api/Package/LabelTemplate/GetAllTemplateDatas',
        method: 'get',
        params
    })
}
// 获取客户关联列表
export const GetTemplateCustomer = (params) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/GetPackageDatas',
        method: 'get',
        params
    })
}

// 获取产品列表
export const GetTemplateItem = (params) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/GetPackageDatas',
        method: 'get',
        params
    })
}

// 产品弹窗
export const GetItemDatas = (params) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/GetItemAllDatas',
        method: 'get',
        params
    })
}

// 客户弹窗
export const GetAllCustomerDatas = (params) => {
    return axios.request({
        url:'/api/Package/Common/GetAllCustomerDatas',
        method: 'get',
        params
    })
}

// 新增客户
export const AddCustomer = (data) => {
    return axios.request({
        url:'/api/Package/LabelTemplate/AddCustomer',
        method: 'post',
        data
    })
}

// 新增产品
export const AddItem = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/AddPackageTemplateFunction',
        method: 'post',
        data
    })
}

// 移除客户
export const DeleteCustomer = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/DeletePackageItem',
        method: 'post',
        data
    })
}

// 移除产品   
export const DeleteItem = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/DeletePackageItem',
        method: 'post',
        data
    })
}