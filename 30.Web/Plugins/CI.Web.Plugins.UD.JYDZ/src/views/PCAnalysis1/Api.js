import axios from "@/util/api.request";
// 工序
export const GetLikeData = (params) => {
  return axios.request({
    url: "/api/BD/Process/GetLikeData",
    method: "get",
    params,
  });
};
// 获取检验记录列表数据
export const GetEditData = (params) => {
  return axios.request({
    url: "/api/qm/ipqc/PhysicsLabortory/GetPhysicalPageData",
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
// 保存检验数据
export const UpdateFQAData = (data) => {
  return axios.request({
    url: "/api/qm/ipqc/FQAInspectRecord/UpdateFQAData",
    method: "post",
    data,
  });
};
// IPQC模板
export const GetIpqcTemp = (params) => {
  return axios.request({
    url: "/api/JYDZ/WC/GetIPQC_TEMP_NAME?condition=&pageIndex=1&pageSize=100&TempType=PC",
    method: "get",
    params,
  });
};

// 获取检验类型
export const GetInspectTypes = (params) => {
  return axios.request({
    url: "/api/qm/ipqc/InspectStandard/GetInspectTypes",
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
// 删除
export const DelInspectRecordById = (params) => {
  return axios.request({
    url: "/api/qm/ipqc/FQAInspectRecord/DelInspectRecordById",
    method: "get",
    params,
  });
};
// 删除
export const GetBarcodeSpecificationRequire = (params) => {
  return axios.request({
    url: "/api/MEP/Material/GetBarcodeSpecificationRequire",
    method: "get",
    params,
  });
};
