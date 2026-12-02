import request from '../utils/request';


//获取物理送检数据
export function GetSubmissionReceive(orderNo,processId,cmoLot,itemNo,testItem,pageIndex,pageSize,startDt,endDt) {
    return request.get(`/qm/pl/Inspect/GetSubmissionReceive?orderNo=${
        orderNo}&processId=${processId}&cmoLot=${cmoLot}&itemNo=${itemNo}&testItem=${testItem}&cshift=&pageIndex=${
        pageIndex}&pageSize=${pageSize}&startDt=${startDt}&endDt=${endDt}`);
}

//获取工序
export function GetSubmissionReceiveProcess(condition,number) {
    return request.get(`/qm/pl/Inspect/GetSubmissionReceiveProcess?condition=${
        condition}&number=${number}`);
}

//工序弹窗数据
export function GetProcessList(condition) {
    return request.get(`/qm/pl/SubmitInspect/GetProcessList?condition=${condition}`);
}


//获取工单
export function GetOrderNo(condition) {
    return request.get(`/qm/ipqc/Audit/GetOrderNo?condition=${condition}&number=20`);
}

//获取型号
export function GetItemNo(condition) {
    return request.get(`/qm/ipqc/Audit/GetItemNo?condition=${condition}&number=20`);
}

//获取流程卡号
export function GetLikeData(condition) {
    return request.get(`/sfc/Mo/GetLikeData?condition=${condition}&number=20`);
}

//保存送检数据
export function SubmissionReceive(json) {
    let url = '/qm/pl/Inspect/SubmissionReceive';
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'text/plain'
        // },
    });
}