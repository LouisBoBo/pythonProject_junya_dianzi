import request from '../utils/request';

//获取送检清单数据
export function GetSubmission(processId,moLot,itemNo,testItemId,startDt,endDt,pageIndex,pageSize,) {
    return request.get(`/qm/pl/Inspect/GetSubmission?processId=${
        processId}&moLot=${moLot}&itemNo=${itemNo}&testItemId=${testItemId}&startDt=${startDt}&endDt=${endDt}&pageIndex=${
        pageIndex}&pageSize=${pageSize}`);
}

//获取工序下拉框
export function GetSubmissionProcess(val,num) {
    return request.get(`/qm/pl/InspectionRecord/GetProcessList?condition=${val}&number=${num}`);
}



//通过工序id获取测试项目下拉框
export function GetTestItemByProcess(procesdId,condition) {
    return request.get(`/qm/pl/PhysicsTestItem/GetTestItemByProcess?procesdId=${procesdId}&condition=${condition}`);
}

//获取模板下拉框
export function GetTemplateData() {
    return request.get(`/qm/pl/TemplateLink/GetTemplateData?condition=&number=5000`);
}

//通过模板id获取项目
export function GetTemplateItemById(templateId) {
    return request.get(`/qm/pl/Inspect/GetTemplateItemById?templateId=${templateId}`);
}

//保存录入数据
export function Save(json) {
    let url = '/qm/pl/Inspect/Save';
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'text/plain'
        // },
    });
}

//校验账号
export function GetEmpolyInfo(user) {
    let url = '/TPM/Tool/GetEmpolyInfo';
    let json = {Code:user}
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//获取送检清单历史数据
export function GetInspectionApp(processId,condition,pageIndex,pageSize,startDt,endDt) {
    return request.get(`/qm/pl/InspectionRecord/GetInspectionRecordApp?processId=${processId}&condition=${condition}&pageIndex=${
            pageIndex}&pageSize=${pageSize}&startDt=${startDt}&endDt=${endDt}`);
}

//获取送检清单历史详情数据
export function GetInspectItem(inspectId) {
    return request.get(`/qm/pl/InspectionRecord/GetInspectItem?inspectId=${inspectId}`);
}

//获取送检清单历史详情数据
export function GetTestItemById(inspectId) {
    return request.get(`/qm/pl/Inspect/GetTestItemById?id=${inspectId}`);
}

// 工序
export function GetProcessList(condition) {
    return request.get(`/qm/pl/InspectionRecord/GetProcessList?condition=${condition}`);
}

// 检验合格率列表
export function GetPassRate(processId,startTime,endTime) {
    return request.get(`/qm/pl/Report/GetPassRate?processId=${processId}&startTime=${startTime}&endTime=${endTime}`);
}

// 查询工序检验合格率
export function GetProcessInspection(processId,startTime,endTime) {
    return request.get(`/qm/pl/Report/GetProcessInspection?processId=${processId}&startDt=${startTime}&endDt=${endTime}`);
}

//上传
export function UploadImages(json) {
    let url = '/qm/pl/Inspect/UploadImages';
    return request.post(url, json, {
        mode:'cors',
    });
}

//保存图片地址
export function SaveImages(json) {
    let url = '/qm/pl/Inspect/SaveImages';
    return request.post(url, json, {
        mode:'cors',
    });
}


//获取项目检验清单
export function GetSubmissionWeb(processId, testName, orderNo, moLot, itemNo, shift, startDt, endDt, pageIndex, pageSize) {
    return request.get(`/qm/pl/Inspect/GetSubmissionByItemWeb?processId=${processId}&testName=${testName}&orderNo=${orderNo}&moLot=${moLot}&itemNo=${itemNo}&shift=${shift}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//获取班次下拉框
export function GetShiftList(condition) {
    return request.get(`/qm/pl/InspectionRecord/GetShiftList?condition=${condition}`);
}


//根据工号搜索检验人
export function GetStaffInfo(no) {
    return request.get(`/qm/pl/SubmitInspect/FindStaffInfo?staffNo=${no}`);
}

//根据检验人搜索工号
export function GetStaffNo(name) {
    return request.get(`/qm/pl/SubmitInspect/FindStaffNo?staffname=${name}`);
}


//保存图片地址
export function SaveInspectItem(json) {
    let url = '/qm/pl/Inspect/SaveInspectItem';
    return request.post(url, json, {
        mode:'cors',
    });
}

//获取车间列表
export const GetWcData = () => {
    return request.get(`/TPM/InspectionReport/GetWcDataNew`);
}

//获取保养分组数据
export const GetGroupData = (wc_no, startDt,endDt) => {
    return request.get(`/eam/Maintain/GetGroupData?WC_NO=${wc_no}&startDt=${startDt}&endDt=${endDt}`);
    
}
