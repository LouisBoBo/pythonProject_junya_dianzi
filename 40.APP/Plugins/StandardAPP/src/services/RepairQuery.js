import request from '../utils/request';
export  function GetDataBySp1(spName,type,condition)
{
    return request.get(`/EAP/DeviceAnalyDataApi/GetDataBySp1?spName=${spName}&type=${type}&condition=${condition}`);
}

export function getRepair(condition)
{
    //let url = `/sys/enterprise/getall?condition=${condition}&start=${start}&length=${length}`;
    let url = `/EAM/EquipmentRepairApi/GetRepairInfo?type=Q_DOC_LOG&condition=${condition}`
    return request.get(url);
}

export function GetDetail(cid)
{
    let url = `/EAM/EquipmentRepairApi/GetBaoXiuDtl?Cid=${cid}`;
    return request.get(url);
}




//维修查询数据
export function GetData(condition, startTime, endTime,pageIndex,pageSize)
{
    //let url = `/sys/enterprise/getall?condition=${condition}&start=${start}&length=${length}`;
    let url = `/eam/repair/GetRepairDatas?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
    return request.get(url);
}
//维修可驳回数据
export function GetCanBackDatas(condition, startTime, endTime,pageIndex,pageSize)
{
    let url = `/eam/repair/GetCanBackDatas?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}`
    return request.get(url);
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