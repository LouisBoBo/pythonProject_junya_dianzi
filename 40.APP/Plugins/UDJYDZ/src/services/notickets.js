import request from '../utils/request';

//校验账号
export function GetEmpolyInfo(user) {
    let url = '/TPM/Tool/GetEmpolyInfo';
    let json = {Code:user}
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//通过设备编号获取设备名称、工序和模板
// export function GetTemplateByWc(wcNo) {
//     return request.get(`/SFC/WS/TemplateLink/GetTemplateByWc?wcNo=${wcNo}`);
// }

export function GetTemplateByWc(wcNo) {
    return request.get(`/SFC/WS/TemplateLink/GetNoOrderTemplateByWc?wcNo=${wcNo}`);
}

//通过模板ID 获取项目
export function GetNoOrderTemplateItem(templateId,processId,machineCode) {
    return request.get(`/SFC/WS/TemplateLink/GetNoOrderTemplateItem?templateId=${templateId}&processId=${processId}&machineCode=${machineCode}`);
}

//提交
export function SaveNoOrderTemplate(json) {
    let url = '/SFC/WS/WorkSubmit/SaveNoOrderTemplate';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

export function GetLogData(parentWcNo,wcId,templateId,startDt,endDt,pageIndex,pageSize) {
    return request.get(`/SFC/WS/Report/GetWsLogNoOrderNo?parentWcNo=${parentWcNo}&wcId=${wcId}&itemNo=&moNo=&cmoLot=&templateId=${templateId}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//获取生产记录历史详情数据
export function GetWsLogItem(wsId) {
    return request.get(`/SFC/WS/Report/GetWsLogItem?wsId=${wsId}`);
}

//获取设备
// export function GetWC(wcNo) {
//     return request.get(`/SFC/WS/Report/GetMachineDataByWc?wcNo=${wcNo}&condition=`);
// }

//获取车间
export function GetProcess() {
    return request.get(`/SFC/WS/Report/GetWsWc?condition=&number=5000`);
}

//获取设备
export function GetWC(parentWcId) {
    return request.get(`/SFC/WS/Report/GetDataByWc?parentWcId=${parentWcId}&contition=`);
}

//获取模板
export function GetTemplateByWc1(parentWcId) {
    return request.get(`/SFC/WS/Report/GetTemplateByWc?parentWcId=${parentWcId}&contition=`);
}

//获取产品下拉框
export function GetLikeData(itemNO) {
    return request.get(`/BD/Item/GetLikeData?itemNo=${itemNO}&number=20`);
}

//扫描工单获取产品
export function GetInfoByNo(orderNo) {
    return request.get(`/SFC/Mo/GetInfoByNo?orderNo=${orderNo}`);
}