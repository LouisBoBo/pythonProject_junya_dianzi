import axios from "@/util/api.request";

export function GetMsgUserList(params) {
  return axios.request({ url: "/api/JYDZ/MsgUser/GetMsgUserList", method: "get", params });
}

export function GetMsgUserOptions() {
  return axios.request({ url: "/api/JYDZ/MsgUser/GetMsgUserOptions", method: "get" });
}

export function AddMsgUser(data) {
  return axios.request({ url: "/api/JYDZ/MsgUser/AddMsgUser", method: "post", data });
}

export function UpdateMsgUser(data) {
  return axios.request({ url: "/api/JYDZ/MsgUser/UpdateMsgUser", method: "post", data });
}

export function DeleteMsgUser(data) {
  return axios.request({ url: "/api/JYDZ/MsgUser/DeleteMsgUser", method: "post", data });
}
