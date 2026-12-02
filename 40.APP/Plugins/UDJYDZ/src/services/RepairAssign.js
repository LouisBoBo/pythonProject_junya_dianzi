import request from '../utils/request';
//获取维修信息
export async function GetAll(condition,startTime,endTime,pageIndex,pageSize,repairType,assignStatus) {
    let url = `/JYDZ/Repair/GetNewRepairDatas?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}&repairType=${repairType}&assignStatus=${assignStatus}`;
    return request.get(url);
}

// export async function GetDetail(condition) {
//     let url = `/EAM/EquipmentRepairApi/GetRepairInfo?type=ASSIGN_INFO&condition=${condition}`;
//     return request.get(url);
// }
//获取报修信息
export async function GetDetail(condition){
    let url = `/JYDZ/Repair/GetNewRepairDatas?Cid=${condition}`;
    return request.get(url);
}
//获取维修人员
export async function getAssignList(){
    let url = '/eam/repairJYDZ/GetUser';
    return request.get(url);
}
//获取权限人员
export async function GetRoleAllUser(data){
    let url = `/SYS/Role/GetRoleAllUser`;
    return request.post(url,data);
}
//指派提交
export function Add(formData1)
{

    let url = '/JYDZ/Repair/UpdateAssignment';
    return request.post(url, formData1, {
        mode:'cors',
        headers: {
            //'Content-Type': 'text/plain'
        },
    });
}
export function AddREJECT(formData1)
{

    let url = '/EAM/EquipmentRepairApi/AddREJECT';
    return request.post(url, formData1, {
        mode:'cors',
        headers: {
            //'Content-Type': 'text/plain'
        },
    });
}

export function UpdateTask(formData)
{
    let url = '/EAM/EquipmentRepairApi/UpdateTask'

    return request.post(url, formData, {
        mode:'cors',
        headers: {
           // 'Content-Type': 'text/plain'
        },
        //暂时关闭全局弹窗传参到request
        length:0
    });
}
export function GetDataBySp1(spName,type,condition)
{
    return request.get(`/EAP/DeviceAnalyDataApi/GetDataBySp1?spName=${spName}&type=${type}&condition=${condition}`);
}
export function MSG(formData)
{
    let url = '/MSG/SendMsg'

    return request.post(url, formData, {
        mode:'cors',
        headers: {
           // 'Content-Type': 'text/plain'
        },
        //暂时关闭全局弹窗传参到request
        length:0
    });
}


