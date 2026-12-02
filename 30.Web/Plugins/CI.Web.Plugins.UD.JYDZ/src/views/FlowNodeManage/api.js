import axios from "@/util/api.request";

// 分页查询审批节点列表
export function GetNodeList(params) {
  return axios.request({
    url: "/api/JYDZ/FlowNode/GetNodeList",
    method: "get",
    params,
  });
}

// 新增审批节点
export function AddNode(data) {
  return axios.request({
    url: "/api/JYDZ/FlowNode/AddNode",
    method: "post",
    data,
  });
}

// 修改审批节点
export function UpdateNode(data) {
  return axios.request({
    url: "/api/JYDZ/FlowNode/UpdateNode",
    method: "post",
    data,
  });
}

// 删除审批节点
export function DeleteNode(data) {
  return axios.request({
    url: "/api/JYDZ/FlowNode/DeleteNode",
    method: "post",
    data,
  });
}

// 获取所属流程下拉（来源：流程管理维护的数据）
export function GetFlowOptions(params) {
  return axios.request({
    url: "/api/JYDZ/FlowManage/GetFlowOptions",
    method: "get",
    params,
  });
}

// 分页查询可选审批角色（来源：审批角色维护的数据）
export function GetCandidateRoles(params) {
  return axios.request({
    url: "/api/JYDZ/FlowRole/GetRoleList",
    method: "get",
    params,
  });
}

// 查询节点已配置审批角色
export function GetNodeRoles(params) {
  return axios.request({
    url: "/api/JYDZ/FlowNode/GetNodeRoles",
    method: "get",
    params,
  });
}

// 保存节点审批角色关联
export function SaveNodeRoles(data) {
  return axios.request({
    url: "/api/JYDZ/FlowNode/SaveNodeRoles",
    method: "post",
    data,
  });
}
