import request from '../../../utils/request';
// import request from '../../../utils/request';

//获取工序下拉框
export function GetProcessList(condition) {
    return request.get(`/qm/pl/InspectionRecord/GetProcessList?condition=${condition}`);
}

//查询

// orderCode:工单编号
// testItem  测试项目
// cresult  检验结果
// cmoLot  流程卡号
// customerCode  客户代码
// cstatus: 状态
// cshift:班次
// itemNo:this.typeValue, 
// processId:this.processes,

export function GetAll(
    orderCode,
    cresult,
    cstatus,
    itemNo,
    processId,
    startDt,endDt,pageIndex,pageSize) {
    return request.get(`/qm/pl/InspectionRecord/GetInspectionRecord?orderCode=${orderCode}&testItem=&cresult=${cresult}&cmoLot=&customerCode=&cstatus=${cstatus}&cshift=&itemNo=${itemNo}&processId=${processId}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}


// 项目详情
export function GetInspectItem(inspectId) {
    return request.get(`/qm/pl/InspectionRecord/GetInspectItem?inspectId=${inspectId}`);
}