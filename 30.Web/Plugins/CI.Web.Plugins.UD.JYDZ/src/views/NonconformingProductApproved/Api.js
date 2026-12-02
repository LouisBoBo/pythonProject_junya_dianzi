import axios from "@/util/api.request";

// 查询列表
export const WatingForExaminDefectiveBillForMe = (data) => {
  return axios.request({
    url: "/api/Defective/BillManager/WatingForExaminDefectiveBillForMe",
    method: "post",
    data,
  });
};

//查询缺陷类型
export const GetByParentCode = (params) => {
  return axios.request({
    url: "/api/sys/Dictionary/GetByParentCode?parentCode=DefectType",
    method: "get",
    params,
  });
};
//查询工序
export const GetAll = (condition) => {
  return axios.request({
    url: `/api/jydz/Report/GetCprocessNoItems?condition=${condition}&number=10000`,
    method: "get",
  });
};
//查询料号
export const GetCitemIdItems = (params) => {
  return axios.request({
    url: `/api/sfc/ws/Report/GetItems`,
    method: "get",
    params,
  });
};
export const GetProcessList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetProcessList`,
    method: "get",
    params,
  });
};
//查询产品类型
export const GetItemInfo = (params) => {
  return axios.request({
    url: `/api/JYDZ/Defective/GetItemInfo`,
    method: "get",
    params,
  });
};
//新增
export const AddDefectiveData = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/SaveApplyBill`,
    method: "post",
    data,
  });
};
//重新提交
export const UploadAttaches = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/UploadAttaches`,
    method: "post",
    data,
  });
};
//审批
export const Examine = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/Examine`,
    method: "post",
    data,
  });
};
//部门经理审批
export const ExamineBill = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/ExamineBill`,
    method: "post",
    data,
  });
};
//工艺部跟进
export const SaveFollowUp = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/SaveFollowUp`,
    method: "post",
    data,
  });
};
//责任部门原因分析
export const SaveReasonAnaly = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/SaveReasonAnaly`,
    method: "post",
    data,
  });
};
//纠正和预防措施/纠正和预防措施工艺确认
export const SavePrecaution = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/SavePrecaution`,
    method: "post",
    data,
  });
};
//品质部跟进验证
export const SaveVerify = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/SaveVerify`,
    method: "post",
    data,
  });
};
//获取退回节点列表
export const GetReturnNodeList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetReturnNodeList`,
    method: "get",
    params,
  });
};
//查询流转信息列表
export const GetHasFinishedNodeList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetHasFinishedNodeList`,
    method: "get",
    params,
  });
};
export const GetEgineerListForIPQA = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetEgineerListForIPQA`,
    method: "get",
    params,
  });
};
export const GetEgineerListForGY = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetEgineerListForGY`,
    method: "get",
    params,
  });
};
export const GetRespEngineerList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetRespEngineerList`,
    method: "get",
    params,
  });
};
//品质确认
export const SaveQualityConfirm = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/SaveQualityConfirm`,
    method: "post",
    data,
  });
};
//查询产品类型
export const GetUserRole = (userName) => {
  return axios.request({
    url: `/api/JYDZ/Defective/GetUserRole?userName=${userName}`,
    method: "get",
    // data
  });
};
//查询产品类型
export const GetBillDetail = (id) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetBillDetail?id=${id}`,
    method: "get",
    // data
  });
};
//查询产品类型
export const GetRoleAllUser = (data) => {
  return axios.request({
    url: `/api/SYS/Role/GetRoleAllUser`,
    method: "post",
    data,
  });
};

// 模糊搜索获取工单数据
export const workOrder = (params) => {
  return axios.request({
    url: "/api/sfc/ws/Report/GetMos",
    method: "get",
    params,
  });
};
