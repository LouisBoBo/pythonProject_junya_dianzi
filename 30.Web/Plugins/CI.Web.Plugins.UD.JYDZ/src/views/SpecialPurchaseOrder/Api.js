import axios from "@/util/api.request";

//查询我的特采申请单
export const GetBillIsMyLauch = (data) => {
  return axios.request({
    url: `/api/Defective/SpecialFormManager/BillIsMyLauch`,
    method: "post",
    data,
  });
};

// 获取责任工序
export const GetProcessList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetProcessList`,
    method: "get",
    params,
  });
};
//特采单查询
export const Search = (data) => {
  return axios.request({
    url: "/api/Defective/SpecialFormManager/Search",
    method: "post",
    data,
  });
};
// 更新客户展示
export const UpdateShowcase = (data) => {
  return axios.request({
    url: "/api/Defective/SpecialFormManager/UpdateShowcase",
    method: "post",
    data,
  });
};
//查看详情
export const GetBillDetail = (params) => {
  return axios.request({
    url: "/api/Defective/SpecialFormManager/GetBillDetail",
    method: "get",
    params,
  });
};
//提交特采单
export const SaveApplyBill = (data) => {
  return axios.request({
    url: "/api/Defective/SpecialFormManager/SaveApplyBill",
    method: "post",
    data,
  });
};
//获取待审批列表
export const WatingForExaminBillForMe = (data) => {
  return axios.request({
    url: `/api/Defective/SpecialFormManager/WatingForExaminBillForMe`,
    method: "post",
    data,
  });
};

//品质审核
export const SavePzConfirm = (data) => {
  return axios.request({
    url: `/api/Defective/SpecialFormManager/SavePzConfirm`,
    method: "post",
    data,
  });
};

//原因分析和改善措施
export const SaveGyReasonAnalyse = (data) => {
  return axios.request({
    url: `/api/Defective/SpecialFormManager/SaveGyReasonAnalyse`,
    method: "post",
    data,
  });
};

// 获取特采单退回节点列表
export const GetReturnNodeList = (params) => {
  return axios.request({
    url: "/api/Defective/BillManager/GetSpecialFormReturnNodeList",
    method: "get",
    params,
  });
};
// 获取退回节点列表
export const GetReturnNodeList1 = (params) => {
  return axios.request({
    url: "/api/Defective/BillManager/GetReturnNodeList",
    method: "get",
    params,
  });
};
//获取流转信息列表
export const GetHasFinishedNodeList = (params) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetHasFinishedNodeList`,
    method: "get",
    params,
  });
};

//审批
export const Examine = (data) => {
  return axios.request({
    url: `/api/Defective/SpecialFormManager/Examine`,
    method: "post",
    data,
  });
};

//FQA确认
export const SaveFQAConfirm = (data) => {
  return axios.request({
    url: `/api/Defective/SpecialFormManager/SaveFQAConfirm`,
    method: "post",
    data,
  });
};

//查询工序
export const GetAll = (condition) => {
  return axios.request({
    url: `/api/jydz/Report/GetCprocessNoItems?condition=${condition}&number=10000`,
    method: "get",
  });
};
//查询料号
export const GetCitemIdItems = (params) => {
  return axios.request({
    url: `/api/sfc/ws/Report/GetItems`,
    method: "get",
    params,
  });
};
//查询产品类型
export const GetItemInfo = (params) => {
  return axios.request({
    url: `/api/JYDZ/Defective/GetItemInfo`,
    method: "get",
    params,
  });
};

//查询产品类型
export const GetUserRole = (userName) => {
  return axios.request({
    url: `/api/JYDZ/Defective/GetUserRole?userName=${userName}`,
    method: "get",
    // data
  });
};

//新增
export const UploadAttaches = (data) => {
  return axios.request({
    url: `/api/Defective/BillManager/UploadAttaches`,
    method: "post",
    data,
  });
};

// 模糊搜索获取工单数据
export const workOrder = (params) => {
  return axios.request({
    url: "/api/sfc/ws/Report/GetMos",
    method: "get",
    params,
  });
};

//查询产品类型
export const GetRoleAllUser = (data) => {
  return axios.request({
    url: `/api/SYS/Role/GetRoleAllUser`,
    method: "post",
    data,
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
// 删除特采单
export const DeleteBill = (data) => {
  return axios.request({
    url: "/api/Defective/SpecialFormManager/DeleteForm",
    method: "post",
    data,
  });
};
// 获取不合格品单据详情
export const GetBillDetail1 = (id) => {
  return axios.request({
    url: `/api/Defective/BillManager/GetBillDetail?id=${id}`,
    method: "get",
    // data
  });
};