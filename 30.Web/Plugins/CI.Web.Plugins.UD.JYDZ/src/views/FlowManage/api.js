import axios from "@/util/api.request";

// 分页查询流程列表
export function GetFlowList(params) {
  return axios.request({
    url: "/api/JYDZ/FlowManage/GetFlowList",
    method: "get",
    params,
  });
}

// 新增流程
export function AddFlow(data) {
  return axios.request({
    url: "/api/JYDZ/FlowManage/AddFlow",
    method: "post",
    data,
  });
}

// 修改流程
export function UpdateFlow(data) {
  return axios.request({
    url: "/api/JYDZ/FlowManage/UpdateFlow",
    method: "post",
    data,
  });
}

// 删除流程
export function DeleteFlow(data) {
  return axios.request({
    url: "/api/JYDZ/FlowManage/DeleteFlow",
    method: "post",
    data,
  });
}
