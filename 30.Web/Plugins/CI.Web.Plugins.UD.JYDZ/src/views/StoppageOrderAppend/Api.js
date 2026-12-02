import axios from "@/util/api.request";

// 查询列表
export function GetAllDefectiveData(params) {
  return axios.request({
    url: "/api/Defective/StopProdNoticeManager/WatingForExaminBillForMe",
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
    url: `/api/Defective/StopProdNoticeManager/GetBillDetail?id=${id}`,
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

// 获取IPQA工程师列表
export const GetEgineerListForIPQA = () => {
  return axios.request({
    url: "/api/Defective/BillManager/GetEgineerListForIPQA",
    method: "get",
  });
};

// 获取工艺工程师列表
export const GetEgineerListForGY = () => {
  return axios.request({
    url: "/api/Defective/BillManager/GetEgineerListForGY",
    method: "get",
  });
};

// 获取责任工程师列表
export const GetRespEngineerList = (params) => {
  return axios.request({
    url: "/api/Defective/BillManager/GetRespEngineerList",
    method: "get",
    params,
  });
};

// 获取退回节点列表
export const GetReturnNodeList = (params) => {
  return axios.request({
    url: "/api/Defective/BillManager/GetReturnNodeList",
    method: "get",
    params,
  });
};

// 审批
export const Examine = (data) => {
  return axios.request({
    url: "/api/Defective/StopProdNoticeManager/Examine",
    method: "post",
    data,
  });
};

// 审批(部门经理/总经理)
export const ExamineBill = (data) => {
  return axios.request({
    url: "/api/Defective/BillManager/ExamineBill",
    method: "post",
    data,
  });
};

// 保存返工记录
export const SaveReworkRecord = (data) => {
  return axios.request({
    url: "/api/Defective/ReworkBillManager/SaveReworkRecord",
    method: "post",
    data,
  });
};

// IPQA确认审批
export const ExamineConfirmIPQA = (data) => {
  return axios.request({
    url: "/api/Defective/ReworkBillManager/ExamineConfirmIPQA",
    method: "post",
    data,
  });
};

// 保存接受部门处理
export const SaveRecemanDeal = (data) => {
  return axios.request({
    url: "/api/Defective/EffectPreventiveManager/SaveRecemanDeal",
    method: "post",
    data,
  });
};

// 保存改善方案
export const SaveImproveScheme = (data) => {
  return axios.request({
    url: "/api/Defective/StopProdNoticeManager/SaveImproveScheme",
    method: "post",
    data,
  });
};
