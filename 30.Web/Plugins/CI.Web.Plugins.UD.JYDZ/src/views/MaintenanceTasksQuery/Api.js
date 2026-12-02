import axios from "@/util/api.request";

// 任务调度
export const SubmitChangeTime = (data) => {
  return axios.request({
    url: "/api/by/Maintenance/AreaInspectionTask/SubmitChangeTime",
    method: "post",
    data,
  });
};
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
export const GetWcData = (params) => {
  return axios.request({
    url: "/api/TPM/InspectionReport/GetWcData",
    method: "get",
    params,
  });
};

// 点检结果下拉框
export const GetByParentCode = (params) => {
  return axios.request({
    url: "/api/sys/Dictionary/GetByParentCode?parentCode=CRESULT",
    method: "get",
    params,
  });
};
// 查询
export const GetLog = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaInspectionLog/GetLogIpqc",
    method: "post",
    data,
  });
};
// 点检任务详细信息接口
export const GetLogDINFO = (data) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaInspectionLog/GetLogDINFO",
    method: "post",
    data,
  });
};
// 导出接口
export const GetExportDatas = (data) => {
  return axios.request({
    url: "/api/TPM/InspectionLog/GetExportDatas",
    method: "post",
    data,
  });
};
// 查询区域
export const GetAreList = (params) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaMaintenance/GetAreList",
    method: "get",
    params,
  });
};
