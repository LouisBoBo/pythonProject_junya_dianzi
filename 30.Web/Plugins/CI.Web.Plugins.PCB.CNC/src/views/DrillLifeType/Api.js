import axios from '@/util/api.request'
// 产品类型列表
export const GetDrillLifeTypeDatas = (params) => {
    return axios.request({
        url:'/api/cnc/DrillLife/GetDrillLifeTypeDatas',
        method: 'get',
        params
    })
}

// 已关联钻咀刀径
export const GetDrillLifeByType = (params) => {
    return axios.request({
        url:'/api/cnc/DrillLife/GetDrillLifeByType',
        method: 'get',
        params
    })
}

// 未关联钻咀刀径
export const GetKnifedidmeterDatas = (params) => {
    return axios.request({
        url:'/api/cnc/DrillLife/GetKnifedidmeterDatas',
        method: 'get',
        params
    })
}

// 保存接口
export const SavetDrillLife = (data) => {
    return axios.request({
        url:'/api/cnc/DrillLife/SavetDrillLife',
        method: 'post',
        data
    })
}


// 新增类型
export const AddDrillLifeType = (data) => {
    return axios.request({
        url:'/api/cnc/DrillLife/AddDrillLifeType',
        method: 'post',
        data
    })
}


// 编辑类型
export const UpdateDrillLifeType = (data) => {
    return axios.request({
        url:'/api/cnc/DrillLife/UpdateDrillLifeType',
        method: 'post',
        data
    })
}