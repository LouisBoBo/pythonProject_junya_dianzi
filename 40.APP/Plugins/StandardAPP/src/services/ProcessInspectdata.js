import request from '../utils/request';




//获取车间
export function GetWcData() {
    return request.get(`/TPM/InspectionReport/GetWcData`);
}

// 获取点检确认
export function GetNoCheckTaskLog(ProcessName,WCName,TempName,StartTime,EndTime) {
    return request.get(`/TPM/InspectionLog/GetNoCheckTaskLog?ProcessName=${ProcessName}&WCName=${WCName}&TempName=${TempName}&StartTime=${StartTime}&EndTime=${EndTime}&pageIndex=1&pageSize=1000`);
}

//根据扫描的设备编号获取模板任务信息
export function GetLogDINFO(code) {
    let url = '/TPM/InspectionLog/GetLogDINFO';
    let json = {HID:code}
    return request.post(url, json, {
        mode:'cors',
        headers: {
           // 'Content-Type': 'text/plain'
        },
    });
}


// 工序点检通过驳回提交接口
export function InspectionCheck(json) {
    let url = '/TPM/InspectionLog/InspectionCheck';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           // 'Content-Type': 'text/plain'
        },
    });
}


export function GetNoIpqcCheckTaskLog(ProcessName,WCName,TempName,StartTime,EndTime) {
    return request.get(`/tpm/InspectionLog/GetNoIpqcCheckTaskLog?ProcessName=${ProcessName}&WCName=${WCName}&TempName=${TempName}&StartTime=${StartTime}&EndTime=${EndTime}`);
}


// 品质点检通过驳回提交接口
export function IpqcInspectionCheck(json) {
    let url = '/tpm/InspectionLog/IpqcInspectionCheck';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           // 'Content-Type': 'text/plain'
        },
    });
}