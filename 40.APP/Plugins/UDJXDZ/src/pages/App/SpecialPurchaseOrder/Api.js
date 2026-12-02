import request from "../../../utils/request";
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
//品质审核
export function SavePzConfirm(data) {
  let url = "/Defective/SpecialFormManager/SavePzConfirm";
  return request.post(url, data, {
    mode: "cors",
    headers: {
      "Content-Type": "application/json",
    },
  });
}

//原因分析和改善措施
export function SaveGyReasonAnalyse(data) {
  let url = "/Defective/SpecialFormManager/SaveGyReasonAnalyse";
  return request.post(url, data, {
    mode: "cors",
    headers: {
      "Content-Type": "application/json",
    },
  });
}
//审批
export function Examine(data) {
  let url = "/Defective/SpecialFormManager/Examine";
  return request.post(url, data, {
    mode: "cors",
    headers: {
      "Content-Type": "application/json",
    },
  });
}
//FQA确认
export function SaveFQAConfirm(data) {
  let url = "/Defective/SpecialFormManager/SaveFQAConfirm";
  return request.post(url, data, {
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
  let url = "/Defective/SpecialFormManager/GetBillDetail";
  return request.get(url, params);
}
export function UploadAttaches(data) {
  let url = "/Defective/BillManager/UploadAttaches";
  return request.post(url, data);
}
//提交特采单
export function SaveApplyBill(data) {
  let url = "/Defective/SpecialFormManager/SaveApplyBill";
  return request.post(url, data);
}

// 查询列表
export function Search(data) {
  let url = "/Defective/SpecialFormManager/Search";
  return request.post(url, data);
}
export function WatingForExaminBillForMe(data) {
  let url = "/Defective/SpecialFormManager/WatingForExaminBillForMe";
  return request.post(url, data);
}
export function ExamineBill(data) {
  let url = "/Defective/BillManager/ExamineBill";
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
  let url = "/Defective/BillManager/GetSpecialFormReturnNodeList";
  return request.get(url, params);
}
export function GetReturnNodeList1(params) {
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
  let url = "/Defective/SpecialFormManager/BillIsMyLauch";
  return request.post(url, data);
}
