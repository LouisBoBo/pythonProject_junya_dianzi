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

// 设备保养任务统计
export const ExecCountInspTaskPro = (params) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaInspectionReport/ExecCountInspTaskPro",
    method: "get",
    params,
  });
};
// 设备保养任务统计-新
export const ExecCountInspTaskProNew = (params) => {
  return axios.request({
    url: "/api/qm/iqc/IQCInspectRecord/GetIqcInspectionStatistics",
    method: "get",
    params,
  });
};

// 获取点检详情
export const PostinspectionDetailDatas = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaInspectionReport/PostinspectIonDetailDatas",
    method: "post",
    data,
  });
};

// 添加获取点检详情的接口
export function GetLogDINFO(data) {
  return axios.request({
    url: "/api/by/Maintenance/AreaInspectionLog/GetLogDINFO",
    method: "post",
    data,
  });
}

// 查询列表
export const GetIQCData = (params) => {
  return axios.request({
    url: "/api/qm/iqc/IQCInspectRecord/GetIQCData",
    method: "get",
    params,
  });
};
// 获取IQC检验数据详情
export const GetModificationData = (params) => {
  return axios.request({
    url: `/api/qm/iqc/IQCInspectRecord/GetModificationData`,
    method: "get",
    params,
  });
};
