import axios from "@/util/api.request";

// 分页查询设备/药水异常数据
export function GetAbnormalDataList(params) {
  return axios.request({
    url: "/api/JYDZ/AbnormalData/GetAbnormalDataList",
    method: "get",
    params,
  });
}

// 查询符合筛选条件的全部异常数据（不分页，导出 Excel 用）
export function GetAbnormalDataListExport(params) {
  return axios.request({
    url: "/api/JYDZ/AbnormalData/GetAbnormalDataListExport",
    method: "get",
    params,
  });
}

// 处理异常数据：回填受影响料号、LOT卡号和处理方案，状态改为已处理
export function FinishHandleAbnormalData(data) {
  return axios.request({
    url: "/api/JYDZ/AbnormalData/FinishHandleAbnormalData",
    method: "post",
    data,
  });
}

// 生产料号下拉数据（本模块接口，移植自 /api/sfc/ws/Report/GetItems）
export function GetItemOptions(params) {
  return axios.request({
    url: "/api/JYDZ/AbnormalData/GetItems",
    method: "get",
    params,
  });
}

// LOT卡号下拉数据（按生产料号联动，本模块接口，移植自 /api/sfc/ws/Report/GetLotNoByItemId）
export function GetLotNoOptions(params) {
  return axios.request({
    url: "/api/JYDZ/AbnormalData/GetLotNoByItemId",
    method: "get",
    params,
  });
}
