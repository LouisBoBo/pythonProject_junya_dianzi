import request from '../utils/request';

//待检任务查询
export function GetWaitingTasks(templateName,parentWcNo,condition,pageIndex,pageSize) {
    return request.get(`/eam/Maintain/GetWaitingTasks?templateName=${templateName}&parentWcNo=${parentWcNo}&condition=${condition}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//未检原因
export function GetByParentCode() {
    return request.get('/SYS/Dictionary/GetByParentCode?parentCode=PM_UN_EXCUTE_REASON');
}
//不执行维护提交接口
export function SubmitWaitingRemark(json) {
    let url = '/eam/Maintain/SubmitWaitingRemark';
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'text/plain'
        // },
    });
}
//变更时间
export function SubmitChangeTime(json) {
    let url = '/eam/Maintain/SubmitChangeTime';
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'text/plain'
        // },
    });
}

//获取车间
export function GetWcData(condition) {
    return request.get(`/eam/Maintain/GetWcData`);
}