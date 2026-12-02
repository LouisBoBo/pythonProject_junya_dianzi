import axios from '@/util/api.request'
// 获取产品
export const GetBasicsInfo = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/basic/info',
        method: 'get',
        params
    })
}
// 生产记录
export const GetWsLogByMo = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/wc/record',
        method: 'get',
        params
    })
}
// 生产记录详情
export const GetWsLogItem = (id) => {
    return axios.request({
        url:`/api/sfc/infocenter/wc/record/details/${id}`,
        method: 'get',
        // params
    })
}
// 生产记录图片
export const GetImages = (id) => {
    return axios.request({
        url:`/api/sfc/infocenter/wc/record/images/${id}`,
        method: 'get',
        // params
    })
}
// 品质检验
export const GetInspectRecordByMo = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/ipqc/inspect/record',
        method: 'get',
        params
    })
}
// 品质项目详情
export const GetInspectItem = (id) => {
    return axios.request({
        url:`/api/sfc/infocenter/ipqc/inspect/details/${id}`,
        method: 'get',
        // params
    })
}
// 物理实验室
export const GetphysicsByMo = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/pl/inspect/record',
        method: 'get',
        params
    })
}
// 物理实验室项目详情
export const GetphysicsItem = (id) => {
    return axios.request({
        url:`/api/sfc/infocenter/pl/inspect/details/${id}`,
        method: 'get',
        // params
    })
}
// 物料防错
export const GetMaterialInfo = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/material/info',
        method: 'get',
        params
    })
}
// 工单弹窗
export const GetMoDatas = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/mo/datas',
        method: 'get',
        params
    })
}
// 工艺流程
export const GetMIProcessFlowByMo = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/processflow/info',
        method: 'get',
        params
    })
}
// 化学实验室
export const GetAssayLogByMo = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/assay/inspect/record',
        method: 'get',
        params
    })
}
// 设备点检
export const GetPMByMo = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/pm/inspect/record',
        method: 'get',
        params
    })
}
// 点检任务详细信息接口
export const GetLogDINFO = (id) => {
    return axios.request({
        url:`/api/sfc/infocenter/pm/inspect/details/${id}`,
        method: 'get',
        // data
    })
}



// 获取Tab
export const GetByParentCode = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/basic/Config',
        method: 'get',
        params
    })
}

// 关键参数
export const GetParameter = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/eap/record',
        method: 'get',
        params
    })
}

// 关键参数---右边
export const GetDatas = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/eap/datas',
        method: 'get',
        params
    })
}

// 包装信息
export const getPackageData = (params) => {
    return axios.request({
        url:'/api/sfc/infocenter/package/datas',
        method: 'get',
        params
    })
}