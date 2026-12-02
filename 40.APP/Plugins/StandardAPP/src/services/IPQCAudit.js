import request from '../utils/request';

//待审核数据查询
export function GetAuditData(typeId,processId,orderNo,itemNo,startTime,endTime,pageIndex,pageSize) {
    return request.get(`/qm/ipqc/InspectAudit/GetAuditData?typeId=${typeId}&templateId=${processId}&itemNo=${itemNo}&orderNo=${orderNo}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//待审核详细数据查询
export function GetInspectItem(inspectId) {
    return request.get(`/qm/ipqc/Report/GetInspectItem?inspectId=${inspectId}`);
}

//审核提交接口
export function SaveAudit(json) {
    let url = '/qm/ipqc/InspectAudit/SaveAudit';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取模板
export function GetTemplate(condition) {
    return request.get(`/qm/ipqc/InspectAudit/GetTemplate?condition=${condition}&number=200`);
}

//获取工序
export function GetLikeData(condition) {
    return request.get(`/bd/Process/GetLikeData?condition=${condition}&number=20`);
}

//获取工单
export function GetOrderNo(condition) {
    return request.get(`/qm/ipqc/InspectAudit/GetOrderNo?condition=${condition}&number=20`);
}

//获取型号
export function GetItemNo(condition) {
    return request.get(`/qm/ipqc/InspectAudit/GetItemNo?condition=${condition}&number=20`);
}

// 获取检验类型
export function GetInspectTypes(condition) {
    return request.get(`/qm/ipqc/InspectStandard/GetInspectTypes`);
}