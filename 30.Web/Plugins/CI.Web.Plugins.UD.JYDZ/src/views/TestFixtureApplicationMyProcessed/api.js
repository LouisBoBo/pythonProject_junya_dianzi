import axios from "@/util/api.request";

// 查询我已审的测试架申请
export function GetMyProcessedTestFixtureList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetMyProcessedTestFixtureList",
    method: "get",
    params,
  });
}

// 获取审批动作下拉
export function GetTestFixtureActionOptions(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetActionOptions",
    method: "get",
    params,
  });
}