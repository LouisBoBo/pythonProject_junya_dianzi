import request from "../utils/request";

//校验账号
export function GetEmpolyInfo(user) {
  let url = "/TPM/Tool/GetEmpolyInfo";
  let json = { Code: user };
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}

//通过设备编号获取设备名称、工序、模板
export function GetProcessByWc(wcNo) {
  return request.get(
    `/SFC/WS/TemplateLink/GetTemplateByWcWithoutTemplate?wcNo=${wcNo}`
  );
}

//模糊搜索获取工单数据
export function GetMoByProcessId(processId, condition, templateNo) {
  return request.get(
    `/SFC/WS/TemplateLink/GetMoByProcessId?processId=${processId}&condition=${condition}&templateNo=${templateNo}`
  );
}

//通过工单获取数据（多个）
export function GetDatasByOrderNo(orderNo, processId, templateId) {
  return request.get(
    `/SFC/WS/TemplateLink/GetDatasByOrderNo?orderNo=${orderNo}&processId=${processId}&templateId=${templateId}`
  );
}
//通过工单编号获取数据
export function GetInfoByNo(wcNo, orderNo, type) {
  return request.get(
    `/SFC/WS/TemplateLink/GetInfoByNoJYDZ?wcNo=${wcNo}&orderNo=${orderNo}&type=${type}`
  );
}
//通过模板ID 获取项目
export function GetTemplateItem(
  templateId,
  orderNo,
  itemNo,
  processId,
  qty,
  unit,
  machineCode
) {
  return request.get(
    `/SFC/WS/TemplateLink/GetTemplateItem?templateId=${templateId}&orderNo=${orderNo}&itemNo=${itemNo}&processId=${processId}&qty=${qty}&unit=${unit}&machineCode=${machineCode}`
  );
}

//提交
export function SaveDatas(json) {
  let url = "/SFC/WS/WorkSubmit/SaveDatas";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}
//提交
export function WorkSubmitSave(json) {
  let url = "/SFC/WS/WorkSubmit/Save";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      // 'Content-Type': 'text/plain'
    },
  });
}

//验证物料绑定
export function CheckEqupmentMaterial(json) {
  let url = "/MEP/Material/CheckEqupmentMaterial";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}

//添加物料绑定
export function AddEqupmentMaterial(json) {
  let url = "/MEP/Material/AddEqupmentMaterial";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}
