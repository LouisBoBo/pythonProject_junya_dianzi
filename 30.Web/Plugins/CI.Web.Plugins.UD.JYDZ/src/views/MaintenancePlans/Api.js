import axios from "@/util/api.request";
// 查询区域
export const GetAreList = (params) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaMaintenance/GetAreList",
    method: "get",
    params,
  });
};
// 查询区域设备
export const GeteviceListByAreaCID = (params) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaMaintenance/GeteviceListByAreaCID",
    method: "get",
    params,
  });
};
// 新增保养计划
export const SaveProject = (data) => {
  return axios.request({
    url: `/api/BY/Maintenance/AreaMaintenance/SaveProject`,
    method: "post",
    data,
  });
};

// 保养计划详情
export const GetDetailsList = (params) => {
  return axios.request({
    url: `/api/BY/Maintenance/AreaMaintenance/GetDetailsList`,
    method: "get",
    params,
  });
};
// 修改保养计划
export const UpdateProject = (data) => {
  return axios.request({
    url: `/api/BY/Maintenance/AreaMaintenance/UpdateProject`,
    method: "post",
    data,
  });
};
// 删除维修计划
export const DeleteProjectByCId = (params) => {
  return axios.request({
    url: `/api/BY/Maintenance/AreaMaintenance/DeleteProjectByCId`,
    method: "get",
    params,
  });
};
// 修改
export const UpdateIQCData = (data) => {
  return axios.request({
    url: `/api/qm/iqc/IQCInspectRecord/UpdateIQCData`,
    method: "post",
    data,
  });
};
// 获取IQC检验数据详情
export const GetModificationData = (params) => {
  return axios.request({
    url: `/api/qm/iqc/IQCInspectRecord/GetModificationData`,
    method: "get",
    params,
  });
};
// 获取待选设备
export const GetNotSelectedWc = (params) => {
  return axios.request({
    url: "/api/BY/Maintenance/InspectionManage/GetNotSelectedWc",
    method: "get",
    params,
  });
};

// 查询列表
export const GetProjectList = (params) => {
  return axios.request({
    url: "/api/BY/Maintenance/AreaMaintenance/GetProjectList",
    method: "get",
    params,
  });
};

// 上传附件
export const UploadAttaches = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/UploadAttaches`,
    method: "post",
    data,
  });
};

// 获取单据详情
export const GetBillDetail = (id) => {
  return axios.request({
    url: `/api/Defective/ReworkBillManager/GetBillDetail?id=${id}`,
    method: "get",
  });
};

// 获取已完成节点列表
export const GetHasFinishedNodeList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetHasFinishedNodeList`,
    method: "get",
    params,
  });
};

// 导出详情
export const ExportExcel = (data) => {
  return axios.request({
    responseType: "blob",
    url: "/api/md/TemplateDesign/ExportExcel/download",
    method: "post",
    data,
  });
};
export const ExportPdf = (data) => {
  return axios.request({
    responseType: "blob",
    url: "/api/md/TemplateDesign/ExportPdf/download",
    method: "post",
    data,
  });
};

// 按保养计划生成保养任务
export const GenerateTaskByProjectId = (params) => {
  return axios.request({
    url: `/api/by/Maintenance/AreaMaintenance/GenerateTaskByProjectId`,
    method: "post",
    params,
  });
};
