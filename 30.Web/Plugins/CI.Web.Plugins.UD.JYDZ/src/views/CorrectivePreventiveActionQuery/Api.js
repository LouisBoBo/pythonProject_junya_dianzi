import axios from "@/util/api.request";

// 查询列表
export function GetAllDefectiveData(params) {
  return axios.request({
    url: "/api/Defective/EffectPreventiveManager/Search",
    method: "post",
    data: params,
  });
}

// 查询工序
export const GetProcessList = () => {
  return axios.request({
    url: "/api/Defective/BillManager/GetProcessList",
    method: "get",
  });
};

// 查询料号
export const GetCitemIdItems = (params) => {
  return axios.request({
    url: `/api/sfc/ws/Report/GetItems`,
    method: "get",
    params,
  });
};

// 获取工单数据
export const GetWorkOrderList = (params) => {
  return axios.request({
    url: "/api/sfc/ws/Report/GetLotNoByItemId",
    method: "get",
    params,
  });
};

// 新增
export const AddDefectiveData = (data) => {
  return axios.request({
    url: `/api/Defective/ReworkBillManager/SaveApplyBill`,
    method: "post",
    data,
  });
};

// 修改
export const UpdateDefectiveData = (data) => {
  return axios.request({
    url: `/api/JYDZ/Defective/UpdateDefectiveEntity`,
    method: "post",
    data,
  });
};

// 上传附件
export const UploadAttaches = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/UploadAttaches`,
    method: "post",
    data,
  });
};

// 获取单据详情
export const GetBillDetail = (id) => {
  return axios.request({
    url: `/api/Defective/EffectPreventiveManager/GetBillDetail?id=${id}`,
    method: "get",
  });
};

// 获取已完成节点列表
export const GetHasFinishedNodeList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetHasFinishedNodeList`,
    method: "get",
    params,
  });
};

// 导出详情
export const ExportExcel = (data) => {
  return axios.request({
    responseType: "blob",
    url: "/api/md/TemplateDesign/ExportExcel/download",
    method: "post",
    data,
  });
};
export const ExportPdf = (data) => {
  return axios.request({
    responseType: "blob",
    url: "/api/md/TemplateDesign/ExportPdf/download",
    method: "post",
    data,
  });
};
// 获取不合格品单据详情
export const GetBillDetail1 = (id) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetBillDetail?id=${id}`,
    method: "get",
    // data
  });
};