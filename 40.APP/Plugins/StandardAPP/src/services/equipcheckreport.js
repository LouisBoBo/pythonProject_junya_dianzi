import request from '../utils/request';

//月度总览
export function GetMonthData(ProcessName,WcName,Condition,DateType,StartDate) {
    return request.get(`/TPM/InspectionReport/GetMonthData?ProcessName=${ProcessName}&WcName=${WcName}&Condition=${Condition}&DateType=${DateType}&StartDate=${StartDate}`);
}

//获取车间
export function GetWcData() {
    return request.get(`/TPM/InspectionReport/GetWcData`);
}

//详细月统计
export function GetMonthDetailData(ProcessName,WcName,Condition,DateType,StartDate) {
    return request.get(`/TPM/InspectionReport/GetMonthDetailData?ProcessName=${ProcessName}&WcName=${WcName}&Condition=${Condition}&DateType=${DateType}&StartDate=${StartDate}`);
}