import axios from "@/util/api.request";

// 查询列表
export const Search = (data) => {
  return axios.request({
    url: "/api/Defective/BillManager/Search",
    method: "post",
    data,
  });
};

// 删除不合格品处理单
export const DeleteBill = (data) => {
  return axios.request({
    url: "/api/Defective/BillManager/DeleteBill",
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
//查询产品类型
export const GetItemInfo = (params) => {
  return axios.request({
    url: `/api/JYDZ/Defective/GetItemInfo`,
    method: "get",
    params,
  });
};
//查询产品类型
export const GetHasFinishedNodeList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetHasFinishedNodeList`,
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
//新增
export const UploadAttaches = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/UploadAttaches`,
    method: "post",
    data,
  });
};
// 更新客户展示
export const UpdateShowcase = (data) => {
  return axios.request({
    url: "/api/Defective/BillManager/UpdateShowcase",
    method: "post",
    data,
  });
};
//修改
export const UpdateDefectiveData = (data) => {
  return axios.request({
    url: `/api/JYDZ/Defective/UpdateDefectiveEntity`,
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
//查询不合格品详情
export const GetBillDetail = (id) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetBillDetail?id=${id}`,
    method: "get",
    // data
  });
};
// 获取返工单据详情
export const GetReworkBill = (id) => {
  return axios.request({
    url: `/api/Defective/ReworkBillManager/GetBillDetail?id=${id}`,
    method: "get",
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
