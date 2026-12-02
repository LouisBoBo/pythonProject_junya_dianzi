import axios from "@/util/api.request";

// 分页查询测试架保养记录
export function GetMaintainRecordList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetMaintainRecordList",
    method: "get",
    params,
  });
}

// 查询符合筛选条件的全部保养记录（不分页，导出 Excel 用）
export function GetMaintainRecordListExport(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetMaintainRecordListExport",
    method: "get",
    params,
  });
}

// 数据字典选项（测试架类型）
export function GetDictionaryOptions(parentCode) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetDictionaryOptions",
    method: "get",
    params: { parentCode },
  });
}
