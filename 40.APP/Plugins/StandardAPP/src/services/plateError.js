import request from '../utils/request';

//根据工单获取BOM信息
export function CheckMaterial(orderNo,type,barcode) {
    return request.get(`/MEP/Material/CheckMaterial?orderNo=${orderNo}&type=${type}&barcode=${barcode}`);
}

//板材
export function AddRecord(json) {
    let url = '/MEP/Material/AddRecord';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//工序下拉框
export function GetProcessDatas() {
    return request.get(`/MEP/Material/GetProcessDatas`)
}

//板材记录
export function GetBCAll(processNo,wcNo,itemNo,startTime,endTime,pageIndex,pageSize) {
    return request.get(`/MEP/Material/GetAll?condition=&type=BC&processNo=${processNo}&wcNo=${wcNo}&itemNo=${itemNo}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//PP记录
export function GetPPAll(processNo,wcNo,itemNo,startTime,endTime,pageIndex,pageSize) {
    return request.get(`/MEP/Material/GetAll?condition=&type=PP&processNo=${processNo}&wcNo=${wcNo}&itemNo=${itemNo}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//油墨/干膜
export function AddMaterialBinding(json) {
    let url = '/MEP/Material/AddMaterialBinding';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//油墨记录
export function GetYMBindingDatas(wcNo,startTime,endTime,pageIndex,pageSize) {
    return request.get(`/MEP/Material/GetBindingDatas?condition=&wcNo=${wcNo}&type=YM&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//干膜记录
export function GetGMBindingDatas(wcNo,startTime,endTime,pageIndex,pageSize) {
    return request.get(`/MEP/Material/GetBindingDatas?condition=&wcNo=${wcNo}&type=GM&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

// 获取设备
export function GetWcDatas(condition) {
    return request.get(`/mep/Common/GetWcDatas?condition=${condition}&`);
}
