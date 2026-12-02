import request from '../utils/request';
//根据流程卡和机台编码获取对应的信息
export async function GetWcInfo(wc_no) {
    let url = `/eam/repair/GetWcInfo?wc_no=${wc_no}`;
    return request.get(url);
}
//获取故障类别
export async function GetERRO(wc_no) {
    let url = `/eam/repair/GetErrorCode?wc_no=${wc_no}`;
    return request.get(url);
}
export async function GetSTATUS() {
    let url = `/eam/repair/GetRepairInfo?type=STATUS_LIST&condition=`;
    return request.get(url);
}
//提交故障信息
export function AddRepairDoc(obj) {
    let url = '/eam/Repair/AddRepair';
    return request.post(url, obj, {
        mode: 'cors',
        headers: {
            //'Content-Type': 'text/plain'
        },
    });
}
//提交图片信息
export function UploadImages(obj) {
    let url = '/eam/Repair/UploadImages';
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
    return request.get(`/eam/repair/GetDataBySp1?spName=${spName}&type=${type}&condition=${condition}`);
}
