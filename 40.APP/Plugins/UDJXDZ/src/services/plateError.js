import request from "../utils/request";

//根据工单获取BOM信息
export function CheckMaterial(orderNo, type, barcode, userno, CWC_NO) {
  return request.get(
    `/MEP/Material/CheckMaterial?orderNo=${orderNo}&type=${type}&barcode=${barcode}&userno=${userno}&CWC_NO=${CWC_NO}`
  );
}

//板材
export function AddRecord(json) {
  let url = "/MEP/Material/AddRecord";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}

//获取最新一次添加的字符油墨的物料条码
export function GetBindingCWCData(wcNo) {
  return request.get(`/mep/Material/GetBindingCWCData?wcNo=${wcNo}`);
}
//工序下拉框
export function GetProcessDatas(condition) {
  return request.get(`/mep/Common/GetAllProcessDatas?condition=${condition}`);
}

//板材记录
export function GetBCAll(
  processId,
  wcNo,
  itemNo,
  startTime,
  endTime,
  pageIndex,
  pageSize,
  condition
) {
  return request.get(
    `/mep/MaterialTracking/GetTrackingDatas?condition=${condition}&type=BC&processId=${processId}&wcNo=${wcNo}&itemNo=${itemNo}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}
//模糊搜索获取工单数据
export function GetMoByWc(condition) {
  return request.get(`/mep/Common/GetMoDatas?condition=${condition}`);
}
//阻焊油墨记录
export function GetZHYMAll(
  processId,
  wcNo,
  itemNo,
  startTime,
  endTime,
  pageIndex,
  pageSize,
  condition
) {
  return request.get(
    `/mep/MaterialTracking/GetTrackingDatas?condition=${condition}&type=PP&processId=${processId}&wcNo=${wcNo}&itemNo=${itemNo}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}
//阻焊油墨记录
export function GetZFYMAll(
  processId,
  wcNo,
  itemNo,
  startTime,
  endTime,
  pageIndex,
  pageSize,
  condition
) {
  return request.get(
    `/mep/MaterialTracking/GetTrackingDatas?condition=${condition}&type=PP&processId=${processId}&wcNo=${wcNo}&itemNo=${itemNo}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}
//PP记录
export function GetPPAll(
  processId,
  wcNo,
  itemNo,
  startTime,
  endTime,
  pageIndex,
  pageSize,
  condition
) {
  return request.get(
    `/mep/MaterialTracking/GetTrackingDatas?condition=${condition}&type=PP&processId=${processId}&wcNo=${wcNo}&itemNo=${itemNo}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}

//TB记录
export function GetTBAll(
  processId,
  wcNo,
  itemNo,
  startTime,
  endTime,
  pageIndex,
  pageSize,
  condition
) {
  return request.get(
    `/mep/MaterialTracking/GetTrackingDatas?condition=${condition}&type=TB&processId=${processId}&wcNo=${wcNo}&itemNo=${itemNo}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}
//油墨/干膜
export function AddMaterialBinding(json) {
  let url = "/MEP/Material/AddMaterialBinding";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}
//药水
export function AddMaterialBindingNew(json) {
  let url = "/MEP/Material/AddMaterialBindingNew";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}
//油墨记录
export function GetYMBindingDatas(
  wcNo,
  startTime,
  endTime,
  pageIndex,
  pageSize
) {
  return request.get(
    `/MEP/Material/GetBindingDatas?condition=&wcNo=${wcNo}&type=YM&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}

//干膜记录
export function GetGMBindingDatas(
  wcNo,
  startTime,
  endTime,
  pageIndex,
  pageSize
) {
  return request.get(
    `/MEP/Material/GetBindingDatas?condition=&wcNo=${wcNo}&type=GM&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}

// 获取设备
export function GetWcDatas(condition) {
  return request.get(`/mep/Common/GetWcDatas?condition=${condition}&`);
}
//校验账号
export function GetEmpolyInfo(user) {
  let url = "/TPM/Tool/GetEmpolyInfo";
  let json = { Code: user };
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}
//药水缸弹窗获取数据
export function GetMtLikeData(condition, number) {
  return request.get(
    `/qm/assay/MedicineTank/GetMtLikeData?condition=${condition}&number=${number}`
  );
}

//通过二维码查找物料信息
export function GetBarcodeInfo(Barcode) {
  return request.get(`/MEP/Material/GetBarcodeInfo?Barcode=${Barcode}`);
}

//药水缸通过编号获取名称
export function GetMtByNo(mtNo) {
  return request.get(`/qm/assay/MedicineTank/GetMtByNo?mtNo=${mtNo}`);
}
