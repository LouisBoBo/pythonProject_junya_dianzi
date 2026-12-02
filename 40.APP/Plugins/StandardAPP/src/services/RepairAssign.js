import request from '../utils/request';
//获取维修信息
export async function GetAll(condition,startTime,endTime,pageIndex,pageSize) {
    let url = `/eam/repair/GetNewRepairDatas?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`;
    return request.get(url);
}

// export async function GetDetail(condition) {
//     let url = `/EAM/EquipmentRepairApi/GetRepairInfo?type=ASSIGN_INFO&condition=${condition}`;
//     return request.get(url);
// }
//获取报修信息
export async function GetDetail(condition){
    let url = `/eam/repair/GetNewRepairDatas?Cid=${condition}`;
    return request.get(url);
}
//获取维修人员
export async function getAssignList(){
    let url = '/eam/repair/GetUser';
    return request.get(url);
}
//指派提交
export function Add(formData1)
{

    let url = '/eam/repair/UpdateAssignment';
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


