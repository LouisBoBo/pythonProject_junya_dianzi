import axios from "@/util/api.request";

// 获取数据字典选项
export function GetTestFixtureDictionaryOptions(parentCode) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetDictionaryOptions",
    method: "get",
    params: { parentCode },
  });
}

// 生成申请单号：前缀CSJWF-yyyyMMdd-四位流水
export function GenerateTestFixtureNo() {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GenerateTestFixtureNo",
    method: "get",
  });
}

// 获取当前登录人账号与姓名
export function GetTestFixtureCurrentUser() {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetCurrentUserInfo",
    method: "get",
  });
}

// 获取单据详情
export function GetTestFixtureById(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetTestFixtureById",
    method: "get",
    params,
  });
}

// 提交 / 保存
export function SubmitTestFixture(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/SubmitTestFixture",
    method: "post",
    data,
  });
}

// 通过
export function ApproveTestFixture(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/ApproveTestFixture",
    method: "post",
    data,
  });
}

// 驳回
export function RejectTestFixture(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/RejectTestFixture",
    method: "post",
    data,
  });
}

// 上传附件
export function UploadTestFixtureAttach(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/UploadAttach",
    method: "post",
    data,
  });
}

// 删除附件
export function DeleteTestFixtureAttach(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/DeleteAttach",
    method: "post",
    data: params,
  });
}

// 审批记录
export function GetTestFixtureApproveLogs(params) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetApproveLogs",
    method: "get",
    params,
  });
}

// Word(.doc/.docx) 预览：后端解析为段落 HTML
export function GetTestFixtureDocPreview(data) {
  return axios.request({
    url: "/api/JYDZ/TestFixtureFlow/GetWordPreview",
    method: "post",
    data,
  });
}
