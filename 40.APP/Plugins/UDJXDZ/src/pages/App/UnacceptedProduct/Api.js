import request from "../../../utils/request";

//品质点检确认-通过接口
export function InspectionCheck(data) {
  let url = "/tpm/InspectionLog/IpqcInspectionCheck";
  return request.post(url, data, {
    mode: "cors",
    headers: {
      "Content-Type": "application/json",
    },
  });
}
//获取点检确认列表
export function GetNoIpqcCheckTaskLogByShiftA(params) {
  let url = "/tpm/InspectionLog/GetNoIpqcCheckTaskLogByShiftA";
  return request.get(url, params);
}

export function GetCprocessNoItems(condition) {
  let url = `/jydz/Report/GetCprocessNoItems?condition=${condition}&number=10000`;
  return request.get(url);
}

//校验账号
export function GetEmpolyInfo(user) {
  let url = "/TPM/Tool/GetEmpolyInfo";
  let json = { Code: user };
  return request.post(url, json, {
    mode: "cors",
    headers: {
      "Content-Type": "application/json",
    },
  });
}

//查询料号
export function GetCitemIdItems(params) {
  let url = "/sfc/ws/Report/GetItems";
  return request.get(url, params);
}
export function GetProcessList(params) {
  let url = "/Defective/BillManager/GetProcessList";
  return request.get(url, params);
}
// 模糊搜索获取工单数据
export function GetMos(params) {
  let url = "/sfc/ws/Report/GetLotNoByItemId";
  return request.get(url, params);
}
export function GetBillDetail(params) {
  let url = "/Defective/BillManager/GetBillDetail";
  return request.get(url, params);
}
export function UploadAttaches(data) {
  let url = "/Defective/BillManager/UploadAttaches";
  return request.post(url, data);
}
export function SaveApplyBill(data) {
  let url = "/Defective/BillManager/SaveApplyBill";
  return request.post(url, data);
}
// 查询列表
export function Search(data) {
  let url = "/Defective/BillManager/Search";
  return request.post(url, data);
}
export function WatingForExaminDefectiveBillForMe(data) {
  let url = "/Defective/BillManager/WatingForExaminDefectiveBillForMe";
  return request.post(url, data);
}
export function ExamineBill(data) {
  let url = "/Defective/BillManager/ExamineBill";
  return request.post(url, data);
}
export function Examine(data) {
  let url = "/Defective/BillManager/Examine";
  return request.post(url, data);
}
export function SaveQualityConfirm(data) {
  let url = "/Defective/BillManager/SaveQualityConfirm";
  return request.post(url, data);
}
export function SaveFollowUp(data) {
  let url = "/Defective/BillManager/SaveFollowUp";
  return request.post(url, data);
}
export function SaveReasonAnaly(data) {
  let url = "/Defective/BillManager/SaveReasonAnaly";
  return request.post(url, data);
}
export function SavePrecaution(data) {
  let url = "/Defective/BillManager/SavePrecaution";
  return request.post(url, data);
}
export function SaveVerify(data) {
  let url = "/Defective/BillManager/SaveVerify";
  return request.post(url, data);
}
export function GetEgineerListForGY(params) {
  let url = "/Defective/BillManager/GetEgineerListForGY";
  return request.get(url, params);
}
export function GetUserIdByUserName(params) {
  let url = "/Defective/BillManager/GetUserIdByUserName";
  return request.get(url, params);
}
export function GetReturnNodeList(params) {
  let url = "/Defective/BillManager/GetReturnNodeList";
  return request.get(url, params);
}
export function GetEgineerListForIPQA(params) {
  let url = "/Defective/BillManager/GetEgineerListForIPQA";
  return request.get(url, params);
}
export function GetRespEngineerList(params) {
  let url = "/Defective/BillManager/GetRespEngineerList";
  return request.get(url, params);
}
export function GetHasFinishedNodeList(params) {
  let url = "/Defective/BillManager/GetHasFinishedNodeList";
  return request.get(url, params);
}
// 查询不合格品申请单列表
export function DefectiveBillIsMyLauch(data) {
  let url = "/Defective/BillManager/DefectiveBillIsMyLauch";
  return request.post(url, data);
}
