import axios from "@/util/api.request";
export const productData = (params) => {
  return axios.request({
    url: "/api/BD/WC/GetLikeData",
    method: "get",
    params,
  });
};
// 工序
export const GetLikeData = (params) => {
  return axios.request({
    url: "/api/BD/Process/GetLikeData",
    method: "get",
    params,
  });
};
// 车间
export const GetWcData = () => {
  return axios.request({
    url: "/api/TPM/InspectionReport/GetWcData",
    method: "get",
  });
};
// 点检确认列表接口
export const GetNoCheckTaskLog = (params) => {
  return axios.request({
    url: "/api/tpm/InspectionLog/GetNoIpqcCheckTaskLogByShiftB",
    method: "get",
    params,
  });
};
// 点检确认详细信息接口
export const GetLogDINFO = (data) => {
  return axios.request({
    url: "/api/TPM/InspectionLog/GetLogDINFO",
    method: "post",
    data,
  });
};
// 点检确认-通过接口
export const InspectionCheck = (data) => {
  return axios.request({
    url: "/api/tpm/InspectionLog/IpqcInspectionCheck",
    method: "post",
    data,
  });
};

// 通过登录账号查找车间
export const GetWcByUserId = (params) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/GetWcByUserId",
    method: "get",
    params,
  });
};
// 药水添加记录查询
export const GetBindingDatasNew = (params) => {
  return axios.request({
    url: "/api/mep/MaterialTracking/GetBindingDatasNew",
    method: "get",
    params,
  });
};

// 药水添加记录审核
export const SaveProofBindAudit = (data) => {
  return axios.request({
    url: "/api/MEP/Material/SaveProofBindAudit",
    method: "post",
    data,
  });
};
