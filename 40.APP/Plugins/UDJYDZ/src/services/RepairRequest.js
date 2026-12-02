import request from '../utils/request';
//根据流程卡和机台编码获取对应的信息
export async function GetWcInfo(wc_no) {
    let url = `/eam/repairJYDZ/GetWcInfo?wc_no=${wc_no}`;
    return request.get(url);
}
//获取故障类别
export async function GetWcByID(CID) {
    let url = `/BD/WC/QueryJYDZ?parentid=${CID}`;
    return request.get(url);
}
export async function GetSTATUS() {
    let url = `/eam/repairJYDZ/GetRepairInfo?type=STATUS_LIST&condition=`;
    return request.get(url);
}
export async function Get_WC_Info() {
    let url = `/JYDZ/Repair/Get_WC_Info`;
    return request.get(url);
}
//提交故障信息
export function AddRepairDoc(obj) {
    let url = '/JYDZ/Repair/AddRepair';
    return request.post(url, obj, {
        mode: 'cors',
        headers: {
            //'Content-Type': 'text/plain'
        },
    });
}
//提交图片信息
export function UploadImages(obj) {
    let url = '/eam/RepairJYDZ/UploadImages';
    return request.post(url, obj, {
        mode: 'cors',
        headers: {
          //  'Content-Type': 'multipart/form-data'
        },
    });
}

// //保存图片信息
// export function SaveImages(obj) {
//     let url = '/eam/Maintain/SaveImages';
//     return request.post(url, obj, {
//         mode: 'cors',
//         headers: {
//             'Content-Type': 'text/plain'
//         },
//     });
// }

export function GetDataBySp1(spName,type,condition)
{
    return request.get(`/eam/repairJYDZ/GetDataBySp1?spName=${spName}&type=${type}&condition=${condition}`);
}
