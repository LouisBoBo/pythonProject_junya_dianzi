import axios from "@/util/api.request";

// 分页查询测试架清单
export function GetFixtureList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetFixtureList",
    method: "get",
    params,
  });
}

// 查询符合筛选条件的全部测试架清单（不分页，导出 Excel 用）
export function GetFixtureListExport(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetFixtureListExport",
    method: "get",
    params,
  });
}

// 报修：新增报修记录并更新测试架状态
export function RepairFixture(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/RepairFixture",
    method: "post",
    data,
  });
}

// 报废：更新测试架状态为已报废
export function ScrapFixture(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/ScrapFixture",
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
