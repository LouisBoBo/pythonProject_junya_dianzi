import axios from "@/util/api.request";

// 分页查询审批角色列表
export function GetRoleList(params) {
  return axios.request({
    url: "/api/JYDZ/FlowRole/GetRoleList",
    method: "get",
    params,
  });
}

// 新增审批角色
export function AddRole(data) {
  return axios.request({
    url: "/api/JYDZ/FlowRole/AddRole",
    method: "post",
    data,
  });
}

// 修改审批角色
export function UpdateRole(data) {
  return axios.request({
    url: "/api/JYDZ/FlowRole/UpdateRole",
    method: "post",
    data,
  });
}

// 删除审批角色
export function DeleteRole(data) {
  return axios.request({
    url: "/api/JYDZ/FlowRole/DeleteRole",
    method: "post",
    data,
  });
}

// 分页查询可选人员（配置人员弹窗）
export function GetCandidateUsers(params) {
  return axios.request({
    url: "/api/JYDZ/FlowRole/GetCandidateUsers",
    method: "get",
    params,
  });
}

// 查询角色已配置人员（查看人员弹窗）
export function GetRoleUsers(params) {
  return axios.request({
    url: "/api/JYDZ/FlowRole/GetRoleUsers",
    method: "get",
    params,
  });
}

// 保存角色人员关联
export function SaveRoleUsers(data) {
  return axios.request({
    url: "/api/JYDZ/FlowRole/SaveRoleUsers",
    method: "post",
    data,
  });
}
