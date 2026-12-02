import request from "../utils/request";

//根据条码获取条码类型、产品编号、工单号等信息
export function GetBarcodeInfo(CBarcode) {
  let url = `/JYDZ/ProductRepair/GetBarcodeInfo?barcode=${CBarcode}`;
  return request.get(url);
}

//获取字典
export function GetDictionaryList(parent) {
  let url = "/JYDZ/ProductRepair/GetDictionaryList";
  return request.get(url, { parent: parent });
}

//提交产品维修数据
export function SaveProductRepair(data) {
  let url = "/JYDZ/ProductRepair/SaveProductRepair";
  return request.post(url, data, {
    mode: "cors",
    headers: {},
  });
}

//根据员工账号获取员工信息
export function GetEmpolyInfo(user) {
  let url = "/TPM/Tool/GetEmpolyInfo";
  let json = { Code: user };
  return request.post(url, json, {
    mode: "cors",
    headers: {},
  });
}

//查询条码列表
export function GetBarcodeList(params) {
  let url = "/JYDZ/ProductRepair/GetBarcodeList";
  return request.get(url, params);
}

//批量提交产品维修数据
export function SaveProductRepairBatch(data) {
  let url = "/JYDZ/ProductRepair/SaveProductRepairBatch";
  return request.post(url, data, {
    mode: "cors",
    headers: {},
  });
}
