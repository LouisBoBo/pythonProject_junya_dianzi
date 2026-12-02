import axios from "@/util/api.request";

/**
 * 查询当前账号发起的记录。
 * @param {Object} data 日期、完成情况、分页
 * @returns {Promise} Datas 为列表，TotalRows 为总行数
 */
export const GetMyList = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/GetMyList",
    method: "post",
    data,
  });
};

/**
 * 查询当前角色待办。
 * @param {Object} data 日期、料号、FA型号、分页
 * @returns {Promise} Datas 为待办列表
 */
export const GetApproveList = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/GetApproveList",
    method: "post",
    data,
  });
};

/**
 * 查询全部记录。
 * @param {Object} data 日期、完成情况、料号、FA型号、发起人、环节、分页
 * @returns {Promise} Datas 为查询列表
 */
export const GetQueryList = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/GetQueryList",
    method: "post",
    data,
  });
};

/**
 * 读取一张记录的明细和流转记录。
 * @param {Number} id 主键
 * @returns {Promise} Datas 为明细
 */
export const GetDetail = (id) => {
  return axios.request({
    url: `/api/JYDZ/FaPressRecord/GetDetail?id=${id}`,
    method: "get",
  });
};

/**
 * 保存或提交发起资料。
 * @param {Object} data 基础资料、压板厚度、压板结构图片，Submit 为 true 时提交
 * @returns {Promise} Datas 为主键
 */
export const SaveLaunch = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/SaveLaunch",
    method: "post",
    data,
  });
};

/**
 * 办理当前环节。
 * @param {Object} data 当前环节填写内容
 * @returns {Promise} 成功时 Content 为提交成功
 */
export const Approve = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/Approve",
    method: "post",
    data,
  });
};

/**
 * 驳回到前面的环节。
 * @param {Object} data 主键、退回环节、意见
 * @returns {Promise} 成功时 Content 为已驳回
 */
export const Reject = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/Reject",
    method: "post",
    data,
  });
};

/**
 * 按料号查询档案。
 * @param {Object} params condition、pageIndex、pageSize
 * @returns {Promise} Datas 为料号、版本、规格、层数
 */
export const GetItems = (params) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/GetItems",
    method: "get",
    params,
  });
};

/**
 * 按料号和版本从 ERP MI 带出表上能对上的资料。
 * @param {Object} params itemNo 料号，version 版本
 * @returns {Promise} Datas 为型号、排版、板料、厚度要求、程序号、半固化片、靶距和叠层
 */
export const GetMi = (params) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/GetMi",
    method: "get",
    params,
  });
};

/**
 * 读取压板程序号。
 * @returns {Promise} Datas 为程序列表
 */
export const GetPrograms = () => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/GetPrograms",
    method: "get",
  });
};

/**
 * 读取一个程序的压板参数。
 * @param {Number} id 程序主键
 * @returns {Promise} Datas.Params 为温度、压力、时间
 */
export const GetProgram = (id) => {
  return axios.request({
    url: `/api/JYDZ/FaPressRecord/GetProgram?id=${id}`,
    method: "get",
  });
};

/**
 * 查询当前用户命中的办理角色。角色来自字典 FARole，发起不在这里控制。
 * @param {String} userName 登录账号
 * @returns {Promise} Datas 为角色编码
 */
export const GetUserRole = (userName) => {
  return axios.request({
    url: `/api/JYDZ/FaPressRecord/GetUserRole?userName=${userName || ""}`,
    method: "get",
  });
};

/**
 * 上传压板结构图片。
 * @param {FormData} data 字段名 formFile
 * @returns {Promise} Datas.CURL 为图片地址，Datas.CFILE_PATH 为相对路径
 */
export const UploadStructure = (data) => {
  return axios.request({
    url: "/api/JYDZ/FaPressRecord/UploadStructure",
    method: "post",
    data,
  });
};

/**
 * 按原表导出一张记录。
 * @param {Number} id 主键
 * @returns {Promise} Datas 为 xls 的 base64，Content 为文件名
 */
export const ExportRecord = (id) => {
  return axios.request({
    url: `/api/JYDZ/FaPressRecord/Export?id=${id}`,
    method: "get",
  });
};
