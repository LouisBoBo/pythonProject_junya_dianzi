import axios from "@/util/api.request";
// 工序下拉框接口
export const GetProcessDatas = (params) => {
  return axios.request({
    url: "/api/MEP/Material/GetProcessDatas",
    method: "get",
    params,
  });
};
// 模糊搜索产品编码获取数据
export const GetLikeData = (params) => {
  return axios.request({
    url: "/api/BD/Item/GetLikeData",
    method: "get",
    params,
  });
};
// 设备

export const GetWcLikeData = (params) => {
  return axios.request({
    url: "/api/MEP/Material/GetWcLikeData",
    method: "get",
    params,
  });
};
// 物料绑定
export const GetBindingDatas = (params) => {
  return axios.request({
    url: "/api/mep/MaterialTracking/GetBindingDatas",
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
// 报表导出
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
// 车间
export const GetWcData = (params) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/GetWcData",
    method: "get",
    params,
  });
};
