import axios from '@/util/api.request'
// 产品信息
export const GetItemDatas = (params) => {
    return axios.request({
        url:'/api/mep/ProductBom/GetItemDatas',
        method: 'get',
        params
    })
}

// 物料清单
export const GetItemBom = (params) => {
    return axios.request({
        url:'/api/mep/ProductBom/GetItemBom',
        method: 'get',
        params
    })
}

// 移除物料清单
export const DeleteItemBom = (params) => {
    return axios.request({
        url:'/api/mep/ProductBom/DeleteItemBom',
        method: 'get',
        params
    })
}


// 替代料
export const GetItemBomReplace = (params) => {
    return axios.request({
        url:'/api/mep/ProductBom/GetItemBomReplace',
        method: 'get',
        params
    })
}

// 移除替代料
export const DeleteItemBomReplace = (params) => {
    return axios.request({
        url:'/api/mep/ProductBom/DeleteItemBomReplace',
        method: 'get',
        params
    })
}

// 获取工序
export const GetAllProcessDatas = (params) => {
    return axios.request({
        url:'/api/mep/Common/GetAllProcessDatas',
        method: 'get',
        params
    })
}


// 物料信息弹窗
export const GetMaterialDatas = (params) => {
    return axios.request({
        url:'/api/mep/ProductBom/GetMaterialDatas',
        method: 'get',
        params
    })
}

// 新增物料清单
export const AddItemBom = (data) => {
    return axios.request({
        url:'/api/mep/ProductBom/AddItemBom',
        method: 'post',
        data
    })
}

// 新增替代料
export const AddItemBomReplace = (data) => {
    return axios.request({
        url:'/api/mep/ProductBom/AddItemBomReplace',
        method: 'post',
        data
    })
}

// 导入模板
export const ImportItemBom = (data) => {
    return axios.request({
        url:'/api/mep/ProductBom/ImportItemBom',
        method: 'post',
        data
    })
}

// 下载模板
export const DownloadFile = (params) => {
    return axios.request({
        url:'/api/mep/Common/DownloadFile',
        method: 'get',
        params
    })
}
