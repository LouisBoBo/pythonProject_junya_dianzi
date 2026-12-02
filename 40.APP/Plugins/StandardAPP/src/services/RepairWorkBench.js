import request from "../utils/request";

export function getall(condition, startTime, endTime,pageIndex,pageSize) {
  let url = `/eam/repair/GetRepairConsole?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`;
  return request.get(url);
}

// export async function GetDetail(condition) {
//   let url = `/EAM/EquipmentRepairApi/GetRepairInfo?type=ASSIGN_INFO&condition=${condition}`;
//   return request.get(url);
// }

export async function GetDetail(condition) {
  let url = `/EAM/EquipmentRepairApi/GetBaoXiuDtl?Cid=${condition}`;
  return request.get(url);
}
//获取故障类别
export async function GetERRO() {
  let url = `/eam/repair/GetErrorCode`;
  return request.get(url);
}
//提交维修工作台数据
export function AddRepairDoc(formData) {
    let url = "/eam/repair/UpdateRepairConsole";
    return request.post(url, formData, {
      mode: "cors",
      headers: {
        // "Content-Type": "text/plain",
      },
    });
  }
/**
 * 维修驳回
 * @param {*} formData 
 * @returns 
 */
export function workbenchReject(formData) {
    let url = "/eam/repair/WorkbenchReject";
    return request.post(url, formData, {
      mode: "cors",
      headers: {
        // "Content-Type": "text/plain",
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
  export function GetM(cid) {
    let url = `/EAM/EquipmentRepairApi/GetM?cid=${cid}`;
    return request.get(url);
  }
  
  export function MUpDate(formData) {
    let url = "/EAM/EquipmentRepairApi/MUpDate";
    return request.post(url, formData, {
      mode: "cors",
      headers: {
       // "Content-Type": "text/plain",
      },
    });
  }
  export async function Delete(CLINK) {
    let url = `/EAM/EquipmentRepairApi/Delete?Cid=${CLINK}`;
    return request.get(url);
  }

  export  function GetDataBySp1(spName,type,condition)
{
    return request.get(`/EAP/DeviceAnalyDataApi/GetDataBySp1?spName=${spName}&type=${type}&condition=${condition}`);
}