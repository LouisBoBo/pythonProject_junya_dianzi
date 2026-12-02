import axios from "@/util/api.request";

// 分页查询测试架清单
export function GetFixtureList(params) {
  return axios.request({ url: "/api/JYDZ/TestFixtureManager/GetFixtureList", method: "get", params });
}
// 查询全部测试架清单（导出 Excel 用）
export function GetFixtureListExport(params) {
  return axios.request({ url: "/api/JYDZ/TestFixtureManager/GetFixtureListExport", method: "get", params });
}
// 编辑入库记录（校验与入库一致）
export function UpdateFixtureStock(data) {
  return axios.request({ url: "/api/JYDZ/TestFixtureManager/UpdateFixtureStock", method: "post", data });
}
// 删除入库记录（逻辑删除，回退申请单已入库数量）
export function DeleteFixtureStock(data) {
  return axios.request({ url: "/api/JYDZ/TestFixtureManager/DeleteFixtureStock", method: "post", data });
}
// 查询检验报告清单
export function GetAcceReportList(params) {
  return axios.request({ url: "/api/JYDZ/TestFixtureManager/GetAcceReportList", method: "get", params });
}
// 上传验收报告文件
export function UploadAcceReport(data) {
  return axios.request({ url: "/api/JYDZ/TestFixtureManager/UploadAcceReport", method: "post", data });
}
// 供应商下拉选项
export function GetSupplierOptions() {
  return axios.request({ url: "/api/JYDZ/TestFixtureManager/GetSupplierOptions", method: "get" });
}
// 数据字典选项（测试架类型）
export function GetDictionaryOptions(parentCode) {
  return axios.request({ url: "/api/JYDZ/TestFixtureManager/GetDictionaryOptions", method: "get", params: { parentCode } });
}