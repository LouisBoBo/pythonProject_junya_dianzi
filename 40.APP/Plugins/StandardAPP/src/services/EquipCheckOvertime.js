import request from '../utils/request';

//校验账号
export function GetEmpolyInfo(user) {
    let url = '/eam/Tool/GetEmpolyInfo';
    let json = {Code:user}
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//根据扫描的设备编号获取待执行任务信息
export function GetWcTaskInfo(code,user) {
    let url = '/eam/Maintain/GetWcTaskInfo';
    let json = {CWC_NO:code,CEMPOLYEE_NO: user}
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//根据待执行任务信息获取点检项目
// export function GetTaskItems(user,ids) {
//     let url = 'TPM/InspectionApp/GetTaskItems';
//     let json = {CEMPOLYEE_NO:user,CHIDS: ids}
//     return request.post(url, json, {
//         mode:'cors',
//         headers: {
//             'Content-Type': 'application/json'
//         },
//     });
// }
//获取任务
export function GetTaskItems(hids) {
    return request.get(`/eam/Maintain/GetTaskTempItemsTimeOut?hids=${hids}`);
}

//根据扫描的设备编号获取模板任务信息
export function GetWcTempInfo(code) {
    let url = '/eam/Maintain/GetWcTempFreq';
    let json = {CWC_NO:code}
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//根据模板任务信息获取点检项目
export function GetWcTempItems(code,user,freqs) {
    let url = '/eam/Maintain/GetWcTempItems';
    let json = {
        "CWC_NO": code,
        "CEMPOLYEE_NO": user,
        "CFREQS": freqs
    }
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//获取动态参数
export function GetDynamicParam(json) {
    let url = '/eam/Maintain/GetDynamicParam';
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}
//接口校验
export function ItemInputCheck(json) {
    let url = '/eam/Maintain/ItemInputCheck';
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//提交数据接口
export function InspectionCommit(json) {
    let url = '/eam/Maintain/MaintainCommitTimeOut';
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//历史记录
export function GetLog(json) {
    let url = '/eam/Maintain/GetLog_APP';
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//历史记录详情
export function GetLogDINFO(json) {
    let url = '/eam/Maintain/GetLogDINFO';
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//未检记录
export function GetUnExecutedTasks(condition,startTime,endTime,pageIndex,pageSize,parentWcNo) {
    return request.get(`/eam/Maintain/GetUnExecutedTasks?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}&parentWcNo=${parentWcNo}`);
}

//未检原因
export function GetByParentCode() {
    return request.get('/SYS/Dictionary/GetByParentCode?parentCode=PM_UN_EXCUTE_REASON');
}
//未检提交
export function SubmitRemark(json) {
    let url = '/eam/Maintain/SubmitRemark';
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//获取车间 
export function GetWcData() {
    return request.get(`/eam/Maintain/GetWcData`);
}


//获取车间  (待检车间接口)
// export function GetWcData() {
//     return request.get(`/eam/Maintain/GetWcData`);
// }
//模板 
export function GetTemplateByWc(workshop){
    return request.get(`/eam/Maintain/GetTemplateByWorkshop?condition=${workshop}`);
}
//上传
export function UploadImages(json) {
    let url = '/eam/Maintain/UploadImages';
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'application/json'
        // },
    });
}
