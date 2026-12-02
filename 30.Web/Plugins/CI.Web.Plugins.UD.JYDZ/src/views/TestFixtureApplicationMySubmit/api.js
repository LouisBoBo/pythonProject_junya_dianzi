import axios from "@/util/api.request";

// 查询我的测试架申请（我的发起）
export function GetMyTestFixtureList(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetMyTestFixtureList",
    method: "get",
    params,
  });
}

// 撤销流程
export function CancelTestFixture(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/CancelTestFixture",
    method: "post",
    data,
  });
}

// 下载测试架申请单PDF：后端返回 base64 字符串，前端解码后下载
export function DownloadTestFixturePdf(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/ExportTestFixturePdf",
    method: "get",
    params,
  });
}

// 获取当前状态下拉
export function GetTestFixtureStatusOptions(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetStatusOptions",
    method: "get",
    params,
  });
}