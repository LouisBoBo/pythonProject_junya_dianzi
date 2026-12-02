import axios from '@/util/api.request'


//提交


//数据字典
export const GetByParentCode = (params) => {
    return axios.request({
        url:'/api/sys/Dictionary/GetByParentCode',
        method: 'get',
        params
    })
}//产品下拉
export const ItemGetLikeData = (params) => {
    return axios.request({
        url:'/api/bd/Item/GetLikeData',
        method: 'get',
        params
    })
}
//工序下拉
export const ProcessGetLikeData = (params) => {
    return axios.request({
        url:'/api/bd/Process/GetLikeData',
        method: 'get',
        params
    })
}
//add

export const AddItemInspection = (data) => {
    return axios.request({
        url:'/api/bd/Item/AddItemInspection',
        method: 'post',
        data
    })
}



export const GetTempDatas = (params) => {
    return axios.request({
        url:'/api/bd/Item/GetTempDatas',
        method: 'get',
        params
    })
}
export const GetItemByTempID = (params) => {
    return axios.request({
        url:'/api/bd/Item/GetItemByTempID',
        method: 'get',
        params
    })
}
export const AddItemInspectionList = (data) => {
    return axios.request({
        url:'/api/bd/Item/AddItemInspectionList',
        method: 'post',
        data
    })
}
export const GetProcessLinks = (params) => {
    return axios.request({
        url:'/api/bd/Item/GetProcessLinks',
        method: 'get',
        params
    })
}
export const GetTemplateLink = (params) => {
    return axios.request({
        url:'/api/bd/Item/GetTemplateLink',
        method: 'get',
        params
    })
}
export const GetTemplateItemLink = (params) => {
    return axios.request({
        url:'/api/bd/Item/GetTemplateItemLink',
        method: 'get',
        params
    })
}


//新增
export const AddData = (data) => {
    return axios.request({
        url:'/api/Package/PackageRule/AddData',
        method: 'post',
        data
    })
}

//获得列表
export const GetAllDatas = (params) => {
    return axios.request({
        url:'/api/Package/PackageRule/GetAllDatas',
        method: 'get',
        params
    })
}
//删除
export const DeleteData = (data) => {
    return axios.request({
        url:'/api/Package/PackageRule/DeleteData',
        method: 'post',
        data
    })
}

//编辑
export const UpdateData = (data) => {
    return axios.request({
        url:'/api/Package/PackageRule/UpdateData',
        method: 'post',
        data
    })
}

