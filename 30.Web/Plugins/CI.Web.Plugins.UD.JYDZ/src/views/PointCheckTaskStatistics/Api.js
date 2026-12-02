import axios from "@/util/api.request";

// 修改点检检详情的接口
export function EditInfo(data) {
  return axios.request({
    url: "/api/tpm/InspectionLog/EditInfo",
    method: "post",
    data,
  });
}

// 查询报表
export const StatPrintCodeByPrinter = (data) => {
  return axios.request({
    url: "/api/PnlCode/StatReport/StatPrintCodeByPrinter",
    method: "post",
    data,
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

// 查询点检任务统计
export const ExecCountInspTaskPro = (params) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/ExecCountInspTaskPro",
    method: "get",
    params,
  });
};

// 获取点检详情
export const PostinspectionDetailDatas = (data) => {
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
