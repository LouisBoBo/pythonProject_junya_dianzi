import axios from "@/util/api.request";

/**
 * 电镀FA接口。三个页面都从这里引入。
 */
export const GetMyList = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPlateRecord/GetMyList",
    method: "post",
    data,
  });
};

export const GetApproveList = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPlateRecord/GetApproveList",
    method: "post",
    data,
  });
};

export const GetQueryList = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPlateRecord/GetQueryList",
    method: "post",
    data,
  });
};

export const GetDetail = (id) => {
  return axios.request({
    url: `/api/JYDZ/FaPlateRecord/GetDetail?id=${id}`,
    method: "get",
  });
};

export const SaveLaunch = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPlateRecord/SaveLaunch",
    method: "post",
    data,
  });
};

export const Approve = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPlateRecord/Approve",
    method: "post",
    data,
  });
};

export const Reject = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPlateRecord/Reject",
    method: "post",
    data,
  });
};

/**
 * 按产品型号搜索料号和版本。
 * @param {Object} params condition、pageIndex、pageSize
 */
export const GetItems = (params) => {
  return axios.request({
    url: "/api/JYDZ/FaPlateRecord/GetItems",
    method: "get",
    params,
  });
};

/**
 * 按产品型号和版本从 MI 带出基本资料。
 * @param {Object} params itemNo、version
 */
export const GetMi = (params) => {
  return axios.request({
    url: "/api/JYDZ/FaPlateRecord/GetMi",
    method: "get",
    params,
  });
};

export const GetUserRole = (userName) => {
  return axios.request({
    url: `/api/JYDZ/FaPlateRecord/GetUserRole?userName=${userName || ""}`,
    method: "get",
  });
};
