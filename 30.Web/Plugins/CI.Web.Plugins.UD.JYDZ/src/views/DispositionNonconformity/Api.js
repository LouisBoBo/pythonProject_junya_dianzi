import axios from "@/util/api.request";

// 查询列表
export const GetAllDefectiveData = (data) => {
  return axios.request({
    url: "/api/Defective/BillManager/DefectiveBillIsMyLauch",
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
//查询产品类型
export const GetHasFinishedNodeList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetHasFinishedNodeList`,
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
//查询工序
export const GetDictionaryByParentCode = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetDictionaryByParentCode`,
    method: "get",
    params,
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
    url: "/api/sfc/ws/Report/GetLotNoByItemId",
    method: "get",
    params,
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
