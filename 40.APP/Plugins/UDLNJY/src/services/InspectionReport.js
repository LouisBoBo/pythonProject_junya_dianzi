import request from '../utils/request';
import fetch from 'dva/fetch';

//获取模板下拉框
export function GetTemplate(condition) {
    return request.get(`/NP/Template/GetIpqcTemp?condition=${condition}&number=100`);
}

//查询报表
export function GetAll(templateId,cmoLot,orderNo,itemNo,cshift,startDt,endDt,pageIndex,pageSize,CRESULT) {
    return request.get(`/qm/jydz/InspectRecord/GetReport?templateId=${templateId}&cmoLot=${cmoLot}&orderNo=${orderNo}&itemNo=${itemNo}&cshift=${cshift}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}&CRESULT=${CRESULT}`);
}
//复测情况
export function GetReportInfo(cid,pageIndex,pageSize) {
    return request.get(`/qm/jydz/InspectRecord/GetReportInfo?cid=${cid}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}
//复测情况
export function ExportExcel(data) {
    return request.post('/md/TemplateDesign/ExportExcel/download',data,{
        responseType: 'blob',
    }
    );
}