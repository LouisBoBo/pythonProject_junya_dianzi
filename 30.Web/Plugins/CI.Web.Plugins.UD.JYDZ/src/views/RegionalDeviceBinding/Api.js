import axios from "@/util/api.request";

// 模板管理列表接口
export const GetAllTemp = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/GetAllTemp",
    method: "post",
    data,
  });
};
// 新增区域设备
export const SaveAreDevice = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/SaveAreDevice",
    method: "post",
    data,
  });
};
// 删除区域设备
export const DeleteAreDeviceById = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/DeleteAreDeviceById",
    method: "get",
    params,
  });
};
// 修改区域设备
export const UpdateAreDevice = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/UpdateAreDevice",
    method: "post",
    data,
  });
};

// 新增区域
export const SaveAre = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/SaveAre",
    method: "post",
    data,
  });
};
// 删除区域
export const DeleteAreById = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/DeleteAreById",
    method: "get",
    params,
  });
};
// 修改区域
export const UpdateAre = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/UpdateAre",
    method: "post",
    data,
  });
};
// 查询区域
export const GetAreList = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/GetAreList",
    method: "get",
    params,
  });
};
// 变更模板 - 待审核列表接口
export const BeginTempVersionChange = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/BeginTempVersionChange",
    method: "get",
    params,
  });
};
// 模板新增 上传接口
export const Import = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/Import",
    method: "post",
    data,
  });
};
export const GetWsLogAll = (params) => {
  return axios.request({
    url: "/api/np/Parameter/GetParamDatas",
    method: "get",
    params,
  });
};
// 变更提交接口
export const CommitAuditTempVersionChange = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/CommitAuditTempVersionChange",
    method: "post",
    data,
  });
};
// 获取点检频次
export const GetFreq1 = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/Tool/GetFreq1",
    method: "post",
    data,
  });
};
// 获取待选设备
export const GetNotSelectedWc = (params) => {
  return axios.request({
    url: "/api/tpm/InspectionManage/GetNotSelectedWc",
    method: "get",
    params,
  });
};
// 获取已选设备
export const GetSelectedWc = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/GetSelectedWc",
    method: "get",
    params,
  });
};
// 保存模板设备关系
export const SaveTempWc = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/AddTempWc",
    method: "post",
    data,
  });
};

export const DeleteTempWc = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/UnBindingTempWc",
    method: "post",
    data,
  });
};

// 删除
export const DeleteTemp = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/DeleteTemp",
    method: "get",
    params,
  });
};
// 下载模板
export const DownloadFile = (params) => {
  return axios.request({
    url: "/api/NP/Template/DownloadFile",
    method: "get",
    params,
  });
};
//变更记录
export const GetTempChangeList = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/GetTempChangeList",
    method: "get",
    params,
  });
};
export const GetTempChangeDetailsList = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/InspectionManage/GetTempChangeDetailsList",
    method: "get",
    params,
  });
};

// 模板类型
export const GetByParentCode = (params) => {
  return axios.request({
    url: "/api/SYS/Dictionary/GetByParentCode",
    method: "get",
    params,
  });
};

// 获取车间
export const GetWcData = () => {
  return axios.request({
    url: "/api/tpm/InspectionReport/GetWcData",
    method: "get",
  });
};
// 获取区域设备
export const GeteviceListByAreaCIDNew = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/GeteviceListByAreaCIDNew",
    method: "get",
    params,
  });
};
// 查询区域设备
export const GeteviceListByAreaCID = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/GeteviceListByAreaCID",
    method: "get",
    params,
  });
};
