import axios from "@/util/api.request";
// 获取产品
export const GetBasicsInfo = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/basic/infoJYDZ",
    method: "get",
    params,
  });
};
// 生产记录
export const GetWsLogByMo = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/wc/recordJYDZ",
    method: "get",
    params,
  });
};
// 生产记录
export const horizontalJYDZ = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/wc/horizontalJYDZ",
    method: "get",
    params,
  });
};
// 生产记录详情
export const GetWsLogItem = (id) => {
  return axios.request({
    url: `/api/sfc/infocenter/wc/record/details/${id}`,
    method: "get",
    // params
  });
};
// 生产记录图片
export const GetImages = (id) => {
  return axios.request({
    url: `/api/sfc/infocenter/wc/record/images/${id}`,
    method: "get",
    // params
  });
};
// 品质检验
export const GetInspectRecordByMo = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/ipqc/inspect/recordJYDZ",
    method: "get",
    params,
  });
};
// FQA检验
export const GetFQARecordForInfoCenter = (params) => {
  return axios.request({
    url: "/api/qm/ipqc/FQAInspectRecord/GetFQARecordForInfoCenter",
    method: "get",
    params,
  });
};
// 品质项目详情
export const GetInspectItem = (id) => {
  return axios.request({
    url: `/api/sfc/infocenter/ipqc/inspect/details/${id}`,
    method: "get",
    // params
  });
};
// FQA项目详情
export const GetFQAItem = (params) => {
  return axios.request({
    url: "/api/qm/ipqc/FQAInspectRecord/GetInspectItem",
    method: "get",
    params,
  });
};
// 物理实验室
export const GetphysicsByMo = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/pl/inspect/recordJYDZ",
    method: "get",
    params,
  });
};
// 物理实验室项目详情
export const GetphysicsItem = (id) => {
  return axios.request({
    url: `/api/sfc/infocenter/pl/inspect/details/${id}`,
    method: "get",
    // params
  });
};
// 物料防错
export const GetMaterialInfo = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/material/infoJYDZ",
    method: "get",
    params,
  });
};
// 工单弹窗
export const GetMoDatas = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/mo/datas",
    method: "get",
    params,
  });
};
// 工艺流程
export const GetMIProcessFlowByMo = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/processflow/infoJYDZ",
    method: "get",
    params,
  });
};
//
export const GetRouteProcessMI = (params) => {
  return axios.request({
    url: "/api/JYDZ/Defective/GetRouteProcessMI",
    method: "get",
    params,
  });
};
//
export const GetRouteProcessMI_Dtl = (params) => {
  return axios.request({
    url: "/api/JYDZ/Defective/GetRouteProcessMI_Dtl",
    method: "get",
    params,
  });
};
// 化学实验室
export const GetAssayLogByMo = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/assay/inspect/recordJYDZ",
    method: "get",
    params,
  });
};
// 设备点检
export const GetPMByMo = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/pm/inspect/recordJYDZ",
    method: "get",
    params,
  });
};
// 包装管理
export const GetPackageInfoData = (params) => {
  return axios.request({
    url: "/api/JYDZ/Defective/GetPackageInfoData",
    method: "get",
    params,
  });
};
// 打码记录

export const GetPrintCodeInfoData = (params) => {
  return axios.request({
    url: "/api/JYDZ/Defective/GetPrintCodeInfoData",
    method: "get",
    params,
  });
};
// 读码记录
export const GetReadCodeInfoData = (params) => {
  return axios.request({
    url: "/api/JYDZ/Defective/GetReadCodeInfoData",
    method: "get",
    params,
  });
};
// 转码记录
export const GetTransferCodeInfoData = (params) => {
  return axios.request({
    url: "/api/JYDZ/Defective/GetTransferCodeInfoData",
    method: "get",
    params,
  });
};
// 点检任务详细信息接口
export const GetLogDINFO = (id) => {
  return axios.request({
    url: `/api/sfc/infocenter/pm/inspect/details/${id}`,
    method: "get",
    // data
  });
};

// 获取Tab
export const GetByParentCode = (params) => {
  return axios.request({
    url: "/api/sfc/infocenter/basic/Config",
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
// 查询打码报表
export const PnlCodeTraceBack = (params) => {
  return axios.request({
    url: "/api/PnlCode/StatReport/PnlCodeTraceBack",
    method: "get",
    params,
  });
};

// 查询列表
export const GetListByDataCWCNO = (params) => {
  return axios.request({
    url: "/api/jydz/MD/DataSet/GetListByDataCWCNO",
    method: "get",
    params,
  });
};
//查询设备
export const GetListById = () => {
  return axios.request({
    url: "/api/jydz/MD/DataSet/GetListById",
    method: "get",
  });
};
//查询设备详情
export const GetListByDataSet = (params) => {
  return axios.request({
    url: "/api/jydz/MD/DataSet/GetListByDataSet",
    method: "get",
    params,
  });
};
//查询打码详情
export const GetInsideBarocde = (params) => {
  return axios.request({
    url: "/api/Data/Report/GetInsideBarocde",
    method: "get",
    params,
  });
};
