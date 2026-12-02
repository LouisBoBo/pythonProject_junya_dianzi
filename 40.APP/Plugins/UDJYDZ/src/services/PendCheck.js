import request from '../utils/request';

//待检任务查询
export function GetWaitingTasks(templateName,parentWcNo,condition,pageIndex,pageSize,startTime,endTime) {
    return request.get(`/TPM/InspectionLog/GetWaitingTasks?templateName=${templateName}&parentWcNo=${parentWcNo}&condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//未检原因
// export function GetByParentCode() {
//     return request.get('/BD/Dictionary/GetByParentCode?parentId=27409834911384576');
// }

//未检原因
export function GetByParentCode() {
    return request.get('/sys/Dictionary/GetByParentCode?parentCode=PM_UN_EXCUTE_REASON');
}
//不执行维护提交接口
export function SubmitWaitingRemark(json) {
    let url = '/TPM/InspectionLog/SubmitWaitingRemark';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取车间
export function GetWcData(condition) {
    return request.get(`/TPM/InspectionReport/GetWcData`);
}