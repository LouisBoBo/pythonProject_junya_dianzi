import request from "../utils/request";

export function getall(condition, startTime, endTime,pageIndex,pageSize,UserName,repairType,assignMode) {
  let url = `/JYDZ/Repair/GetRepairConsole?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}&UserName=${UserName}&repairType=${repairType}&assignMode=${assignMode}`;
  return request.get(url);
}
export function getall1(condition, startTime, endTime,pageIndex,pageSize,UserName,repairType,assignMode) {
    let url = `/JYDZ/Repair/GetHandOverDatas?condition=${condition}&repairType=${repairType}`;
    return request.get(url);
  }
//获取备料数据
export function getPreparationConfirm(data) {
    let url = "/JYDZ/Repair/GetStockDatas";
    return request.post(url, data, {
      mode: "cors",
      headers: {
        // "Content-Type": "text/plain",
      },
    });
}
//同意备料
export function AuditStockData(data) {
    let url = "/JYDZ/Repair/AuditStockData";
    return request.post(url, data, {
      mode: "cors",
      headers: {
        // "Content-Type": "text/plain",
      },
    });
}
//不同意备料
export function AuditStockNoPass(data) {
    let url = "/JYDZ/Repair/AuditStockNoPass";
    return request.post(url, data, {
      mode: "cors",
      headers: {
        // "Content-Type": "text/plain",
      },
    });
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
  let url = `/eam/repairJYDZ/GetErrorCode`;
  return request.get(url);
}
//提交维修工作台数据
export function AddRepairDoc(formData) {
    let url = "/JYDZ/Repair/UpdateRepairConsole";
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
    let url = "/JYDZ/Repair/WorkbenchReject";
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
export function UpdateReturn(formData) {
  let url = "/JYDZ/Repair/UpdateReturn";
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
export function UpdateHandOver(formData) {
  let url = "/JYDZ/Repair/UpdateHandOver";
  return request.post(url, formData, {
    mode: "cors",
    headers: {
      // "Content-Type": "text/plain",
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