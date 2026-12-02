import axios from '@/util/api.request'
//列表查询
export const GetPageDatas = (params) => {
    return axios.request({
        url:'/api/cnc/DrillFile/GetPageDatas',
        method: 'get',
        params
    })
}
// 产品弹窗
export const GetItemDatas = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetItemDatas',
        method: 'get',
        params
    })
}
// 工序下拉框
export const GetProcessDatas = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetProcessDatas',
        method: 'get',
        params
    })
}
// 文件名称检查
export const CheckDrillFile = (data) => {
    return axios.request({
        url:'/api/cnc/DrillFile/CheckDrillFile',
        method: 'post',
        data
    })
}

// 重复性检查
export const RepeatCheck = (data) => {
    return axios.request({
        url:'/api/cnc/DrillFile/RepeatCheck',
        method: 'post',
        data
    })
}

// 新增接口
export const AddDrillFile = (data) => {
    return axios.request({
        url:'/api/cnc/DrillFile/AddDrillFile',
        method: 'post',
        data
    })
}

// 更新接口
export const UpdateDrillFile = (data) => {
    return axios.request({
        url:'/api/cnc/DrillFile/UpdateDrillFile',
        method: 'post',
        data
    })
}

// 状态
export const UpdateState = (params) => {
    return axios.request({
        url:'/api/cnc/DrillFile/UpdateState',
        method: 'get',
        params
    })
}

// 下载
export const GetFileBase64Datas = (params) => {
    return axios.request({
        url:'/api/cnc/DrillFile/GetFileBase64Datas',
        method: 'get',
        params
    })
}