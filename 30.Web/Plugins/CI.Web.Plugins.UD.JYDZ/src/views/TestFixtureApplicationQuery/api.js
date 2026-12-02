import axios from "@/util/api.request";

// 综合查询测试架申请（分页）
export function SearchTestFixture(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/SearchTestFixture",
    method: "post",
    data,
  });
}

// 按查询条件获取全部匹配数据（不分页，导出 Excel 用）
export function GetTestFixtureExportList(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetTestFixtureExportList",
    method: "post",
    data,
  });
}

// 流程节点选项（当前节点下拉）
export function GetTestFixtureNodeOptions(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetNodeOptions",
    method: "get",
    params,
  });
}

// 数据字典选项（测试架类型/申请类型/骏亚电子提供/治具费用支付方）
export function GetTestFixtureDictionaryOptions(parentCode) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetDictionaryOptions",
    method: "get",
    params: { parentCode },
  });
}
