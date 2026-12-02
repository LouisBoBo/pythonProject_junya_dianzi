import axios from "@/util/api.request";

// 设备开线的接口
export function StartDevice(data) {
  return axios.request({
    url: "/api/tpm/InspectionLog/StartDevice",
    method: "post",
    data,
  });
}
// 查询打码报表
export const PnlCodeTraceBack = (params) => {
  return axios.request({
    url: "/api/PnlCode/StatReport/PnlCodeTraceBack",
    method: "get",
    params,
  });
};
// 查询打码报表
export const GetPnlListByLotNoInReader = (params) => {
  return axios.request({
    url: "/api/PnlCode/StatReport/GetPnlListByLotNoInReader",
    method: "get",
    params,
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

// 获取车间设备模板关系
export const GetWcToEqmToTem = () => {
  return axios.request({
    url: "/api/tpm/InspectionReport/GetWcToEqmToTem",
    method: "get",
  });
};

// 根据车间获取设备
export const GetEqmByWcNo = (params) => {
  return axios.request({
    url: "/api/tpm/InspectionReport/GetEqmByWcNo",
    method: "get",
    params,
  });
};

// 根据车间获取模板
export const GetTemByWcNo = (params) => {
  return axios.request({
    url: "/api/tpm/InspectionReport/GetTemByWcNo",
    method: "get",
    params,
  });
};

// 添加获取日志列表的接口
export function GetLogIpqc(data) {
  return axios.request({
    url: "/api/tpm/InspectionLog/GetLogIpqc",
    method: "post",
    data,
  });
}

// 添加获取点检详情的接口
export function GetLogDINFO(data) {
  return axios.request({
    url: "/api/TPM/InspectionLog/GetLogDINFO",
    method: "post",
    data,
  });
}

// 获取该设备该模板的点检记录信息
export function PostInspectionDatas(data) {
  return axios.request({
    url: "/api/TPM/InspectionReport/PostInspectionDatas",
    method: "post",
    data,
  });
}
