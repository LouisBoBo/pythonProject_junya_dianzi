import request from '../utils/request';
import * as DeviceStatus from './DeviceStatus';
import Axios from 'axios';
// //获取钻机状态饼图的接口
// export function GetDrill() {
//     // return request.get('/EAP/Drill/GetAllDrill?condition=');
//     return DeviceStatus.GetDeviceStatusOfZL('EAP_STATUS_OEE', 'WN:DRILL');
// }
// //获取锣机状态图的接口
// export function GetGong() {
//     // return request.get(`/EAP/RMStatus/GetAllRMStatus`);
//     return DeviceStatus.GetDeviceStatusOfZL('EAP_STATUS_OEE', 'WN:GONG');
// }

//获取钻机状态饼图的接口
export function GetDrill() {
    // return request.get('/EAP/Drill/GetAllDrill?condition=');
    return DeviceStatus.GetDeviceStatusOfZL('EAP_STATUS_STC', 'WS:ZK');
}
//获取锣机状态图的接口
export function GetGong() {
    // return request.get(`/EAP/RMStatus/GetAllRMStatus`);
    return DeviceStatus.GetDeviceStatusOfZL('EAP_STATUS_STC', 'WS:CX');
}
export function getVistorBoardData(pageIndex) {
    return request.get('/MO/MoSchedule/GetMoScheduleList?condition=&startTime=2020-04-01&endTime=2020-04-30&pageIndex=' + pageIndex + '&pageSize=12&timestamp=637227151819743943');
}
export function getPNLData(startTime, endTime) {
    return request.get('/RPT/Product/ProductStats?statsType=date&dateType=day&startTime=' + startTime + '&endTime=' + endTime);
}
export function getDrillShiftOEE() {
    return request.get('/EAP/Drill/GetDrillShiftOEE?condition=');
}
export function getDrillHourOEE() {
    return request.get("/EAP/Drill/GetDrillHourOEE?condition=");
}
export function getDayWipQty() {
    return request.get("/SFC/WIP/GetDayWipQty");
}
export function getHourWipQty() {
    return request.get("/SFC/WIP/GetHourWipQty");
}
export  function GetDataBySp1(spName,type,condition)
{
    return request.get(`/EAP/DeviceAnalyDataApi/GetDataBySp1?spName=${spName}&type=${type}&condition=${condition}`);
}
export function getARPackage(formdata) {
    // let url = 'https://dev.lenovo-mr.com/api/v3/arpackage/tasks?arpackageId=633';
    let url = 'https://dev.lenovo-mr.com/api/v3/arpackage/tasks';
    return Axios.post(url, formdata, {
        headers: {
            // 'Access-Control-Allow-Origin': '*',
            'Authorization': 'Bearer eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJhdWQiOlsib3IiLCJtdCIsImVudiJdLCJsaWNlbnNlIjoiRzEwTjJMMTAyNEExMDBINUYxMDBCMTAwTzEwSzEwMEUxMEQxMDBDMTAwTTJJMTBKNSIsImRldmVsb3BlcklkIjoiMzkxIiwiYXBwSWQiOiIzODciLCJpc3MiOiJkZWZhdWx0IiwidGVuYW50SWQiOiIxMDAyIiwiZXhwIjoxNjMxMDk1NjQyLCJ1c2VyTmFtZSI6ImRldmJycSIsInVzZXJJZCI6IjM5MSIsImp0aSI6ImM5ZWU0ZGY1LTJjNzktNDMyYi04NzVlLWQxOTQ2M2QzMThmYyIsImF1dGhvcml0aWVzIjpbIlJPTEVfQVBQIiwiUk9MRV9EZXZlbG9wZXIiXX0.PDo8gWSQnrlRWdQ6DcqA_UpDErLysIIqADqMTrYe5f5FhuZz8jQvWpMRYi5AMVA4TxnBO4tsf2zQipGAtJqGYzSyIwTcG0GdUULXrj5WNbEALGfySIoEjVxr_36ZMM9c78-1dF0Ho5mJEEDXyeAEYBc6MXiPRtM2hmnJFuvU-X_0wRSsG6ttrxzCp-n6bRHdAShN2jraF1LBVs5cceLA4Gp-EbnYSlP0yOumj64R6Ov9s_IzO_JYTYM5dfg9FG5M52ZKjQu38EoUOlpwSC1bdLK01KoxHc0U8A9_DseauAIUrNdIAKJWk6AlCPTr092UTeVRSS5x8Xraxe0mY2tmXw'
        }
    });
}
