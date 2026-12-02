import axios from '@/util/api.request'

// 新增IQC检验数据
export const SaveData = (data) => {
    return axios.request({
        url:`/api/qm/iqc/IQCInspectRecord/SaveData`,
        method: 'post',
        data
    })
}

// 删除IQC检验数据
export const DelInspectRecordById = (params) => {
    return axios.request({
        url:`/api/qm/iqc/IQCInspectRecord/DelInspectRecordById`,
        method: 'get',
        params
    })
}
// 修改
export const UpdateIQCData = (data) => {
    return axios.request({
        url:`/api/qm/iqc/IQCInspectRecord/UpdateIQCData`,
        method: 'post',
        data
    })
}
// 获取IQC检验数据详情
export const GetModificationData = (params) => {
    return axios.request({
        url:`/api/qm/iqc/IQCInspectRecord/GetModificationData`,
        method: 'get',
        params
    })
}
// 查询列表
export const GetIQCData = (params) => {
    return axios.request({
        url:'/api/qm/iqc/IQCInspectRecord/GetIQCData',
        method: 'get',
        params
    })
}

// 上传附件
export const UploadAttaches = (data) => {
    return axios.request({
        url:`/api/Defective/BillManager/UploadAttaches`,
        method: 'post',
        data
    })
}

// 获取单据详情
export const GetBillDetail = (id) => {
    return axios.request({
        url:`/api/Defective/ReworkBillManager/GetBillDetail?id=${id}`,
        method: 'get'
    })
}

// 获取已完成节点列表
export const GetHasFinishedNodeList = (params) => {
    return axios.request({
        url:`/api/Defective/BillManager/GetHasFinishedNodeList`,
        method: 'get',
        params
    })
}

// 导出详情
export const ExportExcel = (data) => {
    return axios.request({
    responseType: 'blob',
      url:'/api/md/TemplateDesign/ExportExcel/download',
       method: 'post',
      data
    })
}
export const ExportPdf = (data) => {
    return axios.request({
    responseType: 'blob',
      url:'/api/md/TemplateDesign/ExportPdf/download',
       method: 'post',
      data
    })
}