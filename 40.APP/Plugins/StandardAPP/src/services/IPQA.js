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

//获取模板下拉框
export function GetTemplate(condition) {
    return request.get(`/QM/IPQA/InspectRecord/GetTemplate?condition=${condition}`);
}

//通过模板ID获取点检项目
export function GetTemplateItemById(templateId) {
    return request.get(`/QM/IPQA/InspectRecord/GetTemplateItemById?templateId=${templateId}`);
}

//保存IPQA数据
export function Save(json) {
    let url = '/QM/IPQA/InspectRecord/Save';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取历史数据
export function GetPageData(condition,startTime,endTime,pageIndex,pageSize) {
    return request.get(`/QM/IPQA/Report/GetPageData?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//获取历史详情数据
export function GetItemData(groupId) {
    return request.get(`/QM/IPQA/Report/GetItemData?groupId=${groupId}`);
}