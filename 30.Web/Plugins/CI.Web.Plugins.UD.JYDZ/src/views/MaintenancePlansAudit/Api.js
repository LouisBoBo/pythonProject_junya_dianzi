import axios from "@/util/api.request";
// 设备经理未审核数据查询
export const GettAssetManagerProjectList = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/GettAssetManagerProjectList",
    method: "get",
    params,
  });
};
// 部门经理未会签数据查询
export const GettDepartmentalProjectList = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/GettDepartmentalProjectList",
    method: "get",
    params,
  });
};
// 分管领导审批数据查询
export const GettCheckProjectList = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/GettCheckProjectList",
    method: "get",
    params,
  });
};
// 设备部经理审批
export const AssetManagerCheck = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/AssetManagerCheck",
    method: "post",
    data,
  });
};
// 各部门经理会签
export const DepartmentalCheck = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/DepartmentalCheck",
    method: "post",
    data,
  });
};
// 分管领导审批
export const TotalCheck = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaMaintenance/TotalCheck",
    method: "post",
    data,
  });
};
// 保养计划详情
export const GetDetailsList = (params) => {
  return axios.request({
    url: `/api/BY/Maintenance/AreaMaintenance/GetDetailsList`,
    method: "get",
    params,
  });
};
// 获取车间下拉
export const GetWorkShop = (params) => {
  return axios.request({
    url: `/api/eam/Report/GetWorkShop?condition=${params}`,
    method: "get",
  });
};
// 获取设备维修下拉
export const GetRepairStatus = (params) => {
  return axios.request({
    url: "/api/eam/Repair/GetRepairStatus",
    method: "get",
    params,
  });
};

// 获取故障类型
export const GetErrorCode = (params) => {
  return axios.request({
    url: "/api/eam/Repair/GetErrorCode",
    method: "get",
    params,
  });
};

//驳回
export const UpdateRepairReject_Web = (data) => {
  return axios.request({
    url: "/api/JYDZ/Repair/UpdateRepairReject_Web",
    method: "post",
    data,
  });
};
//获取部门各经理
export const GetRoleAllUser = (data) => {
  return axios.request({
    url: "/api/SYS/Role/GetRoleAllUser",
    method: "post",
    data,
  });
};
