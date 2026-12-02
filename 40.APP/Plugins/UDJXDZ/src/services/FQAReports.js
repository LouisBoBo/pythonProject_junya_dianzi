import request from "../utils/request";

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
//获取工序下拉框
export function GetCprocessNoItems(condition) {
  let url = `/jydz/Report/GetCprocessNoItems?condition=${condition}&number=10000`;
  return request.get(url);
}
//获取模板下拉框
export function GetTemplateByProcessbyuser(user, processid) {
  return request.get(
    `/QM/IPQC/TemplateLink/GetAllByUser?condition=&pageIndex=1&pageSize=10000&User=${user}&processid=${
      processid == undefined ? "" : processid
    }`
  );
}
//获取模板下拉框
export function GetTemplateByProcess1(user) {
  return request.get(
    `/JYDZ/WC/GetIPQC_TEMP_NAME?condition=&pageIndex=1&pageSize=10000&TempType=FQA`
  );
}

//通过模板ID获取工序下拉框
export function GetProcessList1(templateId) {
  return request.get(
    `/QM/IPQC/TemplateLink/GetItemById?templateId=${templateId}`
  );
}

//通过工序ID获取工单
export function GetLikeData1(procesdId, condition) {
  return request.get(
    `/QM/IPQC/TemplateLink/GetMoByProcess?procesdId=${procesdId}&condition=${condition}`
  );
}

//获取工序下拉框
export function GetProcessList(condition) {
  return request.get(
    `/QM/IPQC/TemplateLink/GetProcessList?condition=${condition}`
  );
}

//模糊搜索获取工单数据
export function GetLikeData(condition, number) {
  return request.get(
    `/SFC/Mo/GetLikeData?condition=${condition}&number=${number}`
  );
}

//扫描工单获取数据
export function GetInfoByNo(orderNo) {
  return request.get(`/SFC/Mo/GetInfoByNo?orderNo=${orderNo}`);
}
//扫描工单获取数据并且验证工序
export function GetQMLotInfoByNoProcess(orderNo, processid) {
  return request.get(
    `/QM/IPQC/TemplateLink/GetQMLotInfoByNoProcess?orderNo=${orderNo}&processid=${
      processid == undefined ? "" : processid
    }`
  );
}

//通过工序ID获取模板
export function GetTemplateByProcess(processId) {
  return request.get(
    `/QM/IPQC/InspectRecord/GetTemplateByProcess?processId=${processId}`
  );
}

//通过模板ID获取项目
export function GetTemplateItemById(
  templateId,
  ItemNo,
  processId,
  CITEM_VERSION
) {
  return request.get(
    `/QM/IPQC/FQAInspectRecord/GetTemplateItemById?templateId=${templateId}&ItemNo=${ItemNo}&processId=${processId}&CITEM_VERSION=${CITEM_VERSION}`
  );
}

//通过模板ID获取项目
export function GetTemplateItemById1(templateId) {
  return request.get(
    `/QM/IPQC/FQAInspectRecord/GetTemplateItemData?templateId=${templateId}`
  );
}
//保存FQA检验数据
export function Save(json) {
  let url = "/qm/ipqc/FQAInspectRecord/Save";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //    'Content-Type': 'text/plain'
    },
  });
}

//保存测厚仪校正检验数据
export function SaveNoOrder(json) {
  let url = "/qm/ipqc/FQAInspectRecord/SaveNoOrder";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //    'Content-Type': 'text/plain'
    },
  });
}

//获取历史数据
export function GetLogData(
  condition,
  templateId,
  startDt,
  endDt,
  pageIndex,
  pageSize
) {
  return request.get(
    `/qm/ipqc/FQAInspectRecord/GetLogData?condition=${condition}&templateId=${templateId}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}

//获取历史详情数据
export function GetInspectItem(inspectId) {
  return request.get(
    `/qm/ipqc/FQAInspectRecord/GetInspectItem?inspectId=${inspectId}`
  );
}

//更新首件检验数据
export function Update(json) {
  let url = "/qm/ipqc/FQAInspectRecord/UpdateFQAData";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}

//保存检验记录
export function UpdateInspection(json) {
  let url = "/qm/ipqc/InspectStandard/UpdateInspection";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}

// 隐藏按钮
export function GetDetailsByTypeNo() {
  return request.get(`/sys/ParamService/GetDetailsByTypeNo?code=QM_IPQC`);
}

//获取工单是否需要涂Mark点
export function GetMoIsCheckMark(orderNo) {
  return request.get(`/sfc/Mo/GetMoIsCheckMark?orderNo=${orderNo}`);
}
//叉板Mark点检查确认
export function CSave(json) {
  let url = "/QM/IPQC/QcMark/CSave ";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}
