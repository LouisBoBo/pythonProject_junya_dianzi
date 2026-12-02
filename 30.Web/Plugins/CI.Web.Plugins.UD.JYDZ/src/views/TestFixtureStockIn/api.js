import axios from "@/util/api.request";

// 分页查询可入库的申请单（流程已完成）
export function GetStockInApplies(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetStockInApplies",
    method: "get",
    params,
  });
}

// 查询符合筛选条件的全部可入库申请单（不分页，导出 Excel 用）
export function GetStockInAppliesExport(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetStockInAppliesExport",
    method: "get",
    params,
  });
}

// 入库：新增测试架数据
export function AddFixtureStock(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/AddFixtureStock",
    method: "post",
    data,
  });
}

// 查询申请单已入库的测试架清单
export function GetFixtureStockList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetFixtureStockList",
    method: "get",
    params,
  });
}

// 供应商下拉选项（数据字典父编码 TestFixtureSupplier）
export function GetSupplierOptions() {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetSupplierOptions",
    method: "get",
  });
}

// 查询其他字典选项（测试架类型、申请类型、骏亚电子提供）
export function GetDictionaryOptions(parentCode) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetDictionaryOptions",
    method: "get",
    params: { parentCode },
  });
}

// 上传验收报告文件
export function UploadAcceReport(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/UploadAcceReport",
    method: "post",
    data,
  });
}
