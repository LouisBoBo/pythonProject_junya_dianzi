import request from '../utils/request';

//校验账号
export function GetEmpolyInfo(user) {
    let url = '/TPM/InspectionManage/ToolService/GetEmpolyInfo';
    let json = {Code:user}
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//通过设备编号获取设备名称
export function GetProcessByWc(wcNo) {
    return request.get(`/SFC/WS/TemplateLink/GetProcessByWc?wcNo=${wcNo}`);
}

//通过工单编号获取数据
export function GetInfoByNo(wcNo,orderNo,type) {
    return request.get(`/SFC/WS/TemplateLink/GetInfoByNo?wcNo=${wcNo}&orderNo=${orderNo}&type=${type}`);
}

//模糊搜索获取工单数据
// export function GetLikeData(condition,number) {
//     return request.get(`/SFC/Mo/GetLikeData?condition=${condition}&number=${number}`);
// }

//模糊搜索获取工单数据
export function GetMoByWc(wcNo,condition) {
    return request.get(`/SFC/WS/TemplateLink/GetMoByWc?wcNo=${wcNo}&condition=${condition}`);
}

//通过模板ID 获取项目
export function GetTemplateItem(templateId,orderNo,itemNo,processId,qty,unit,machineCode) {
    return request.get(`/SFC/WS/TemplateLink/GetTemplateItem?templateId=${templateId}&orderNo=${orderNo}&itemNo=${itemNo}&processId=${processId}&qty=${qty}&unit=${unit}&machineCode=${machineCode}`);
}
// 修改提交
export function Update(json) {
    let url = '/SFC/WS/WorkSubmit/UpdateData';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}
//提交

export function WorkSubmitSave(json) {
    let url = '/SFC/WS/WorkSubmit/Save';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取生产记录历史数据
// export function GetLogData(condition,process,wc,startDt,endDt,pageIndex,pageSize) {
//     return request.get(`/SFC/WS/WorkSubmit/GetLogData?condition=${condition}&process=${process}&wc=${wc}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
// }

export function GetLogData(parentWcNo,wcId,itemNo,templateId,startDt,endDt,pageIndex,pageSize) {
    return request.get(`/SFC/WS/Report/GetWsLog?parentWcNo=${parentWcNo}&wcId=${wcId}&itemNo=${itemNo}&moNo=&cmoLot=&templateId=${templateId}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//获取生产记录历史详情数据
export function GetWsLogItem(wsId) {
    return request.get(`/SFC/WS/Report/GetWsLogItem?wsId=${wsId}`);
}

//获取工序
// export function GetProcess() {
//     return request.get(`/BD/Process/GetLikeData?condition=&number=500`);
// }

//获取设备
// export function GetWC(condition) {
//     return request.get(`/BD/WC/GetLikeData?condition=${condition}&number=5000`);
// }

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
export function GetTemplateByWc(parentWcId) {
    return request.get(`/SFC/WS/Report/GetTemplateByWc?parentWcId=${parentWcId}&contition=`);
}

//验证物料绑定
export function CheckEqupmentMaterial(json) {
    let url = '/MEP/Material/CheckEqupmentMaterial';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//添加物料绑定
export function AddEqupmentMaterial(json) {
    let url = '/MEP/Material/AddEqupmentMaterial';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//模板顺序检测
export function CheckInfo(templateId,orderNo,itemNo,processId,machineCode) {
    return request.get(`/SFC/WS/TemplateLink/CheckInfo?templateId=${templateId}&orderNo=${orderNo}&itemNo=${itemNo}&processId=${processId}&machineCode=${machineCode}`);
}

//FQC报工
//模糊搜索获取设备数据
export function GetQmMachineList(condition,number) {
    return request.get(`/SFC/WS/TemplateLink/GetQmMachineList?condition=${condition}&number=${number}`);
}

//客户标准
export function GetStandard(orderNo,itemNo) {
    return request.get(`/SFC/WS/WorkSubmit/GetStandard?orderNo=${orderNo}&itemNo=${itemNo}`);
}

// // 生产记录项目
export function GetProject(wsId) {
    return request.get(`/SFC/WS/Report/GetWsLogItem?wsId=${wsId}`);
}
//生产记录重复提交
export function AddDatas(json) {
    let url = '/SFC/WS/WorkSubmit/AddDatas'
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //    'Content-Type': 'text/plain'
        // },
    });
}


// 新增提交
export function AddLog(json) {
    let url = '/SFC/WS/WorkSubmit/AddLog';
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //    'Content-Type': 'text/plain'
        // },
    });
}


