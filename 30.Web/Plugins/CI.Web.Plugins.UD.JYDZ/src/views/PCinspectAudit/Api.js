import axios from "@/util/api.request";

// 模板
export const GetWsTemplate = (params) => {
  return axios.request({
    url: "/api/SFC/WS/Report/GetWsTemplate",
    method: "get",
    params,
  });
};
// 获取审核列表数据
export const GetAuditData = (params) => {
  return axios.request({
    url: "/api/qm/ipqc/PhysicsLabortory/GetPhysicalPageDataForNoTestAudit",
    method: "get",
    params,
  });
};

// 获取项目详情
export const GetInspectItem = (params) => {
  return axios.request({
    url: "/api/qm/ipqc/FQAInspectRecord/GetInspectItem",
    method: "get",
    params,
  });
};
// 审核接口
export const SaveAudit = (data) => {
  return axios.request({
    url: "/api/qm/ipqc/PhysicsLabortory/PhysicalAudit",
    method: "post",
    data,
  });
};
// IPQC模板
export const GetIpqcTemp = (params) => {
  return axios.request({
    url: "/api/JYDZ/WC/GetIPQC_TEMP_NAME",
    method: "get",
    params,
  });
};
export const EditItems = (data) => {
  return axios.request({
    url: "/api/qm/ipqc/Report/EditItems",
    method: "post",
    data,
  });
};
// 获取检验记录列表数据
export const GetEditData = (params) => {
  return axios.request({
    url: "/api/qm/ipqc/PhysicsLabortory/GetPhysicalPageDataForNoTestAudit",
    method: "get",
    params,
  });
};
