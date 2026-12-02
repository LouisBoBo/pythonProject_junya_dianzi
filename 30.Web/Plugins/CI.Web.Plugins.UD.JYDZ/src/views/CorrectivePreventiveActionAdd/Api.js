import axios from "@/util/api.request";

// 查询列表
export function GetAllDefectiveData(params) {
  return axios.request({
    url: "/api/Defective/EffectPreventiveManager/BillIsMyLauch",
    method: "post",
    data: params,
  });
}

// 查询工序
export const GetProcessList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetProcessList`,
    method: "get",
    params,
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
    url: `/api/Defective/EffectPreventiveManager/SaveApplyBill`,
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

// 获取接收部门列表
export const GetReceiveDeptList = (id) => {
  return axios.request({
    url: `/api/Defective/EffectPreventiveManager/GetReceiveDeptList`,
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

export function GetDeptList() {
  return axios.request({
    url: "/api/System/Department/GetAllDeptList",
    method: "get",
  });
}

// 获取所有部门
export const GetAllOrganization = (params) => {
  return axios.request({
    url: "/api/SYS/Organization/GetAllOrganization",
    method: "get",
    params,
  });
};

// 根据部门获取用户列表
export const GetUsersByOrg = (params) => {
  return axios.request({
    url: "/api/SYS/User/GetUsersByOrg",
    method: "get",
    params,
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

// 保存效果确认
export const SaveEffectConfirm = (data) => {
  return axios.request({
    url: "/api/Defective/EffectPreventiveManager/SaveEffectConfirm",
    method: "post",
    data,
  });
};
