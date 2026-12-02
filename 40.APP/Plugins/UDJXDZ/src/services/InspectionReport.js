import request from '../utils/request';
import fetch from 'dva/fetch';

//获取模板下拉框
export function GetTemplate(condition) {
    return request.get(`/NP/Template/GetIpqcTemp?condition=${condition}&number=100`);
}

//查询报表
export function GetAll(templateId,cmoLot,orderNo,itemNo,cshift,startDt,endDt,pageIndex,pageSize,CRESULT,remark) {
    return request.get(`/qm/jydz/InspectRecord/GetReport?templateId=${templateId}&cmoLot=${cmoLot}&orderNo=${orderNo}&itemNo=${itemNo}
        &cshift=${cshift}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}&CRESULT=${CRESULT}&remark=${remark}`);
}
export function GetAll1(params) {
    let url="/qm/jydz/InspectRecord/GetReport"
    return request.get(url,params)
}
//复测情况
export function GetReportInfo(cid,pageIndex,pageSize) {
    return request.get(`/qm/jydz/InspectRecord/GetReportInfo?cid=${cid}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}
//复测情况
export function ExportExcel(data) {
     // 设置 responseType 为 'blob'
    // return fetch('/md/TemplateDesign/ExportExcel/download', {
    //     method: 'POST',
    //     body: JSON.stringify(data), 
    //     credentials: 'include', // 如果需要跨域请求，请设置为 'include'
    //     cache: 'no-cache',
    //     redirect: 'follow',
    //     referrerPolicy: 'no-referrer',
    //     // 传递 responseType 作为选项
    //     [Symbol.toStringTag]: 'FetchRequest',
    //     __request__: {
    //     responseType: 'blob',
    //     },
    // })
    return request.post('/md/TemplateDesign/ExportExcel/download',data,{
        responseType: 'blob',
    }
    );
}