import request from '../utils/request1';
export function getwhole(type) {
    return request.get('/EAP/RMStatus/GetAllRMStatus?type='+type);
}
export function getMyOptional() {
    return request.get('/EAP/RMStatus/GetAllRMStatus2');
}
export function getjournal(cdt,page,pageSize) {
    return request.get('/EAP/RMStatus/GetRMStatusLog?condition='+cdt+'&start='+page+'&length='+pageSize);
}
export function GetDrillSummary(condition) {
    return request.get(`/EAP/Drill/GetDrillSummary?condition=${condition}`);
}