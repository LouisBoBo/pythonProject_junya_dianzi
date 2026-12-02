import axios from "@/util/api.request";

// 查询我的待审测试架申请
export function GetMyPendingTestFixtureList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetMyPendingTestFixtureList",
    method: "get",
    params,
  });
}

// 获取流程节点下拉（待审节点）
export function GetTestFixtureNodeOptions(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetNodeOptions",
    method: "get",
    params,
  });
}