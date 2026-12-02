// import request from '@/util/http';
import axios from "@/util/api.request";

//获取树
export const GetAll = (params) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/GetPRODUCTION_EQUIPMENT_CHECK_REPORT",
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

// 获取详情
export const GetDetails = (params) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/GetEQUIPMENT_CHECK_REPORT_Details",
    method: "get",
    params,
  });
};

// 获取详情
export const GetReportCount = (params) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/GetEQUIPMENT_CHECK_REPORTAllCount",
    method: "get",
    params,
  });
};
// 悬浮详情
export const GetReportResult = (params) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/GetEQUIPMENT_CHECK_REPORTResult",
    method: "get",
    params,
  });
};

//PDF导出
export const ExportPdf = (data) => {
  return axios.request({
    responseType: "blob",
    url: "/api/md/TemplateDesign/ExportPdf/download",
    method: "post",
    data,
  });
};

export const ExportExcel = (data) => {
  return axios.request({
    responseType: "blob",
    url: "/api/md/TemplateDesign/ExportExcel/download",
    method: "post",
    data,
  });
};

// 获取该设备该模板的点检记录信息
export function PostInspectionDatas(data) {
  return axios.request({
    url: "/api/TPM/InspectionReport/PostInspectionProductDatas",
    method: "post",
    data,
  });
}
