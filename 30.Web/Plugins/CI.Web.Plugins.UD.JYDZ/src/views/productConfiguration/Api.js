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
        url:'/api/package/jydz/PackageRule/GetItemRuleItem',
        method: 'get',
        params
    })
}

// 获取包装规则列表
export const GetTemplateItem = (params) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/GetItemDatas',
        method: 'get',
        params
    })
}
// 获取包装规则列表
export const GetTemplateItem1 = (params) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/GetTemplateItem?',
        method: 'get',
        params
    })
}

// 产品弹窗
export const GetItemDatas = (params) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/GetPackageAllDatas',
        method: 'get',
        params
    })
}
export const GetAllTemplate = (params) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/GetAllTemplate',
        method: 'get',
        params
    })
}
// 产品弹窗
export const GetRuleType = () => {
    return axios.request({
        url:'/api/BD/Rule/GetRuleType',
        method: 'get',
    })
}

// 编码规则弹窗
export const GetAllCustomerDatas = (params) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/GetItemRuleDatas',
        method: 'get',
        params
    })
}

// 新增客户
export const AddCustomer = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/AddRuleItem',
        method: 'post',
        data
    })
}

// 新增产品
export const AddItem = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/AddItemTemplateFunction',
        method: 'post',
        data
    })
}
export const AddTemplateItemList = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/AddTemplateItemList',
        method: 'post',
        data
    })
}

// 移除客户
export const DeleteCustomer = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/DeleteRuleItem',
        method: 'post',
        data
    })
}

// 包装规则  
export const DeleteItem = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/DeletePackageItem',
        method: 'post',
        data
    })
}
// 包装模板
export const DeleteTemplateItem = (data) => {
    return axios.request({
        url:'/api/package/jydz/PackageRule/DeleteTemplateItem',
        method: 'post',
        data
    })
}