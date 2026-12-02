import axios from "@/util/api.request";

// 添加外发保养计划
export const CPlanSave = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecautionDtl/CSave",
    method: "post",
    data,
  });
};
// 删除外发保养计划
export const CPlanDelete = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecautionDtl/CDelete",
    method: "post",
    data,
  });
};
// 修改外发保养计划
export const CPlanUpdate = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecautionDtl/CUpdate",
    method: "post",
    data,
  });
};
// 查询外发保养计划列表
export const CPlanGetList = (params) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecautionDtl/CGetList",
    method: "get",
    params,
  });
};
// 添加外发保养设备
export const CSave = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecaution/CSave",
    method: "post",
    data,
  });
};

// 删除外发保养设备
export const CDelete = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecaution/CDelete",
    method: "post",
    data,
  });
};
// 修改外发保养设备
export const CUpdate = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecaution/CUpdate",
    method: "post",
    data,
  });
};
// 查询外发保养设备列表
export const CGetList = (params) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecaution/CGetList",
    method: "get",
    params,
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

// 获取车间下拉框
export const GetWorkShop = (params) => {
  return axios.request({
    url: `/api/eam/Report/GetWorkShop?condition=${params}`,
    method: "get",
  });
};

//提交图片信息至数据库
export const UploadImages = (data) => {
  return axios.request({
    url: "/api/eam/RepairJYDZ/UploadImages",
    method: "post",
    data,
  });
};

//提交图片信息
export const CUpdateImage = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecautionDtl/CUpdateImage",
    method: "post",
    data,
  });
};
//保养文件上传后审批
export const CApprove = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaPrecautionDtl/CApprove",
    method: "post",
    data,
  });
};
