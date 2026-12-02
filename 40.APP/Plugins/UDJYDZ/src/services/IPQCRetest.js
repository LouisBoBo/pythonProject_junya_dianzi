import request from '../utils/request';
//获取模板下拉框
export function GetTemplate(condition) {
    return request.get(`/NP/Template/GetIpqcTemp?condition=${condition}&number=20`);
}

//查询报表
export function GetAll(templateId,cmoLot,orderNo,itemNo,cshift,startDt,endDt,pageIndex,pageSize) {
    return request.get(`/qm/jydz/InspectRecord/GetReport_NG?templateId=${templateId}&cmoLot=${cmoLot}&orderNo=${orderNo}&itemNo=${itemNo}&cshift=${cshift}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}
//查询报表
export function GetReportInfo(cid,pageIndex,pageSize) {
    return request.get(`/qm/jydz/InspectRecord/GetReportInfo?cid=${cid}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}