import axios from '@/util/api.request'

//过数异常处理
export const SyncProductRecord = (params) => {
    return axios.request({
        url:'/api/qm/ipqc/InspectAudit/SyncProductRecord',
        method: 'get',
        params
    })
}

// 新增不需要过数验证的工单
export const InsertLotNoNotVerify = (params) => {
    return axios.request({
        url:'/api/qm/ipqc/InspectAudit/InsertLotNoNotVerify',
        method: 'get',
        params
    })
}
// 删除不需要过数验证的工单
export const DeleteLotNoNotVerify = (params) => {
    return axios.request({
        url:'/api/qm/ipqc/InspectAudit/DeleteLotNoNotVerify',
        method: 'get',
        params
    })
}

// 获取所有不需要过数工单
export const GetAllLotNotVerify = (params) => {
    return axios.request({
        url:'/api/qm/ipqc/InspectAudit/GetAllLotNotVerify?lotNo=',
        method: 'get',
        params
    })
}




