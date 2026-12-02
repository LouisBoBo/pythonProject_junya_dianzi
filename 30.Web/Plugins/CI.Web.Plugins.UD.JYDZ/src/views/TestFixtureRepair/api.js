import axios from "@/util/api.request";

// 分页查询报修单列表
export function GetRepairList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetRepairList",
    method: "get",
    params,
  });
}

// 查询符合筛选条件的全部报修单（不分页，导出 Excel 用）
export function GetRepairListExport(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/GetRepairListExport",
    method: "get",
    params,
  });
}

// 维修：补充维修信息并更新为已维修，同时把测试架状态改为正常
export function FinishRepair(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureManager/FinishRepair",
    method: "post",
    data,
  });
}
