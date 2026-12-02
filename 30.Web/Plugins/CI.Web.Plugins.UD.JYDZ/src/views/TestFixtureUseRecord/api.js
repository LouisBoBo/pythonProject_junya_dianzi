import axios from "@/util/api.request";

// 分页查询使用记录
export function GetUseRecordList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetUseRecordList",
    method: "get",
    params,
  });
}

// 查询符合筛选条件的全部使用记录（不分页，导出 Excel 用）
export function GetUseRecordListExport(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetUseRecordListExport",
    method: "get",
    params,
  });
}

// 新增使用记录
export function AddUseRecord(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/AddUseRecord",
    method: "post",
    data,
  });
}

// 修改使用记录
export function UpdateUseRecord(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/UpdateUseRecord",
    method: "post",
    data,
  });
}

// 删除使用记录
export function DeleteUseRecord(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/DeleteUseRecord",
    method: "post",
    data,
  });
}

// 查询库位关联的测试架信息（状态、已使用次数、预警次数），用于录入校验和预警提示
export function GetLocationFixtureInfo(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetLocationFixtureInfo",
    method: "get",
    params,
  });
}
