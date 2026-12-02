import request from '../utils/request';

//校验账号
export function GetEmpolyInfo(user) {
    let url = '/TPM/Tool/GetEmpolyInfo';
    let json = {Code:user}
    return request.post(url, json, {
        mode:'cors',
        headers: {
           // 'Content-Type': 'text/plain'
        },
    });
}

//工序弹窗数据
export function GetProcessList(condition) {
    return request.get(`/qm/pl/SubmitInspect/GetProcessList?condition=${condition}`);
}

//扫描工序获取数据
export function GetProcessByNo(processNo) {
    return request.get(`/qm/pl/SubmitInspect/GetProcessByNo?processNo=${processNo}`);
}

//通过工序获取设备
export function GetWcListByProcess(processId,condition) {
    return request.get(`/qm/pl/SubmitInspect/GetWcListByProcess?processId=${processId}&condition=${condition}`);
}

//工单弹窗数据
export function GetMoByProcess(processId,condition) {
    return request.get(`/qm/pl/SubmitInspect/GetMoByProcess?procesdId=${processId}&condition=${condition}`);
}

//扫描工单获取数据
export function GetInfoByNo(orderNo) {
    return request.get(`/qm/pl/SubmitInspect/GetInfoByNo?orderNo=${orderNo}`);
}

//通过工序获取测试项目
export function GetTestItemByProcess(processId,condition) {
    return request.get(`/qm/pl/PhysicsTestItem/GetTestItemByProcess?processId=${processId}&condition=${condition}`);
}

//保存数据
export function Save(json) {
    let url = '/qm/pl/SubmitInspect/SaveList';
    
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'text/plain'
        // },
    });
}

// 无工单保存
export function SaveList2(json) {
    let url = '/qm/pl/SubmitInspect/SaveList2';
    
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'text/plain'
        // },
    });
}

//送检提交历史记录
export function GetInspectionRecord_APP(processId,testItem,cmoLot,itemNo,cshift,pageIndex,pageSize,startDt,endDt) {
    return request.get(`/qm/pl/InspectionRecord/GetInspectionRecord_APP?processId=${processId}&testItem=${testItem}&cmoLot=${cmoLot}&itemNo=${itemNo}&cshift=${cshift}&pageIndex=${pageIndex}&pageSize=${pageSize}&startDt=${startDt}&endDt=${endDt}`);
}

//工序
export function GetSubmissionReceiveProcess(condition,number) {
    return request.get(`/qm/pl/Inspect/GetSubmissionReceiveProcess?condition=${condition}&number=${number}`);
}

