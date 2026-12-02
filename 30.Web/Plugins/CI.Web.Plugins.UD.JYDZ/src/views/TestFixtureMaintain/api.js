import axios from "@/util/api.request";

// 分页查询待保养测试架
export function GetMaintainList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetMaintainList",
    method: "get",
    params,
  });
}

// 查询符合筛选条件的全部待保养测试架（不分页，导出 Excel 用）
export function GetMaintainListExport(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetMaintainListExport",
    method: "get",
    params,
  });
}

// 保养：新增保养记录并刷新测试架最后保养时间
export function AddMaintainRecord(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/AddMaintainRecord",
    method: "post",
    data,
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
