import request from '../utils/request';


//获取设备点检已执行任务
export function GetAlreadyTasks(code) {
    let url = '/TPM/InspectionApp/GetAlreadyTasks';
    let json = {CWC_NO:code}
    return request.post(url, json, {
        mode:'cors',
        headers: {
         //   'Content-Type': 'text/plain'
        },
    });
}

//根据已执行任务ID获取任务详细
export function GetAlreadyTaskItems(code,user,ids) {
    let url = '/TPM/InspectionApp/GetAlreadyTaskItems';
    let json = {
        "CWC_NO": code,
        "CEMPOLYEE_NO": user,
        "CHIDS": ids
    }
    return request.post(url, json, {
        mode:'cors',
        headers: {
          //  'Content-Type': 'text/plain'
        },
    });
}

//根据已执行任务ID获取任务详细
export function AlreadyInspectionCommit(json) {
    let url = '/TPM/InspectionApp/AlreadyInspectionCommit';
    return request.post(url, json, {
        mode:'cors',
        headers: {
          //  'Content-Type': 'text/plain'
        },
    });
}

//获取抽检历史记录
export function GetAlreadyInspectionLog(json) {
    let url = '/TPM/InspectionLog/GetAlreadyInspectionLog';
    return request.post(url, json, {
        mode:'cors',
        headers: {
         //   'Content-Type': 'text/plain'
        },
    });
}

//获取抽检历史记录详情
export function GetAlreadyInspectionLogDtl(json) {
    let url = '/TPM/InspectionLog/GetAlreadyInspectionLogDtl';
    return request.post(url, json, {
        mode:'cors',
        headers: {
         //   'Content-Type': 'text/plain'
        },
    });
}

//获取车间
export function GetWcData() {
    return request.get(`/TPM/InspectionReport/GetWcData`);
}