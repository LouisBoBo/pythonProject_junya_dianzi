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
export function GetData(data)
{
    //let url = `/sys/enterprise/getall?condition=${condition}&start=${start}&length=${length}`;
    // let url = `/JYDZ/Repair/GetRepairDatasTwo?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}&REPAIR_TYPE=${repairType}&assignMode=0`
    let url = `/JYDZ/Repair/GetRepairDatasTwo`
    return request.post(url,data);
}