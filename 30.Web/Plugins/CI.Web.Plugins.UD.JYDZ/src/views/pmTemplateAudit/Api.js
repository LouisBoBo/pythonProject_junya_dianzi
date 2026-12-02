import axios from "@/util/api.request";
// pmTemplateAudit 点检模板审核

// 获取点检模板审核列表数据
export const GetWaitAuditTemp = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaTempleManage/GetWaitAuditTemp",
    method: "post",
    data,
  });
};

// 点检模板审核通过接口
export const TempVersionChangeAuditOK = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaTempleManage/TempVersionChangeAuditOK",
    method: "post",
    data,
  });
};
// 点检模板审核驳回接口
export const TempVersionChangeAuditNG = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaTempleManage/TempVersionChangeAuditNG",
    method: "post",
    data,
  });
};
// 模板审核列表 - 详细信息接口
export const GetAuditTempDtl = (params) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaTempleManage/GetAuditTempDtl",
    method: "get",
    params,
  });
};
// 搜索点检模板审核列表数据
export const SearchWaitAuditTemp = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaTempleManage/SearchWaitAuditTemp",
    method: "post",
    data,
  });
};
