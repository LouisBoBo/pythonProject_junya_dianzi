import axios from "@/util/api.request";

// 查询报表
export const StatInpectionTastDoRate = (params) => {
  return axios.request({
    url: `/api/tpm/InspectionLog/StatInpectionTastDoRate?date=${params.date}`,
    method: "get",
  });
};
// 查询打码报表
export const SearchPrintCodeList = (data) => {
  return axios.request({
    url: "/api/PnlCode/StatReport/SearchPrintCodeList",
    method: "post",
    data,
  });
};

// 获取点检记录详细信息（分白晚班的生产确认、品质确认信息）
export const PostDetailDatas = (data) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/PostDetailDatas",
    method: "post",
    data,
  });
};

//查询打码机
export const GetAllPrinters = (params) => {
  return axios.request({
    url: "/api/PnlCode/Common/GetAllPrinters",
    method: "get",
    // params
  });
};
//查询打码详情
export const GetPnlCodeDetail = (params) => {
  return axios.request({
    url: "/api/PnlCode/StatReport/GetPnlCodeDetail",
    method: "get",
    params,
  });
};

// 查询点检情况
export const PostInspectionDetailDatas = (data) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/PostInspectionDetailDatas",
    method: "post",
    data,
  });
};

// 添加获取点检详情的接口
export function GetLogDINFO(data) {
  return axios.request({
    url: "/api/TPM/InspectionLog/GetLogDINFO",
    method: "post",
    data,
  });
}
