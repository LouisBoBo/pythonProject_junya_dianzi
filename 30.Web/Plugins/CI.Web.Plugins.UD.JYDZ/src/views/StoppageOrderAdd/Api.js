import axios from "@/util/api.request";

// 查询列表
export function GetAllDefectiveData(params) {
  return axios.request({
    url: "/api/Defective/StopProdNoticeManager/BillIsMyLauch",
    method: "post",
    data: {
      LoginUserName: params.LoginUserName,
      PageIndex: params.PageIndex,
      PageSize: params.PageSize,
      SDate: params.SDate,
      EDate: params.EDate,
      FinishStatus: params.FinishStatus,
      ProcessName: "",
      OccurProcessName: params.ReceDeptNo,
      ItemNo: params.OccurredPlace,
      StopDesc: params.BillNo,
      Category: params.DefectiveClass,
    },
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
    url: `/api/Defective/StopProdNoticeManager/SaveDealBill`,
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
export const SaveEffectConfirm = (params) => {
  return axios.request({
    url: "/api/Defective/StopProdNoticeManager/ConfirmResult",
    method: "post",
    data: params,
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

// 保存长期有效纠正措施
export const SaveCorrectScheme = (params) => {
  return axios.request({
    url: "/api/Defective/StopProdNoticeManager/SaveCorrectScheme",
    method: "post",
    data: params,
  });
};

// 恢复正常生产通知
export const RecoverProduceNotice = (params) => {
  return axios.request({
    url: "/api/Defective/StopProdNoticeManager/RecoverProduceNotice",
    method: "post",
    data: params,
  });
};
