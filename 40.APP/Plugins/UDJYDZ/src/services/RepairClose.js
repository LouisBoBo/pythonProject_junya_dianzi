import request from '../utils/request';

//获取故障关闭数据
export function getFault(condition, startTime, endTime,pageIndex,pageSize,UserName)
{
    //let url = `/sys/enterprise/getall?condition=${condition}&start=${start}&length=${length}`;
    let url = `/JYDZ/Repair/GetRepairComplete?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}&UserName=${UserName}`
    return request.get(url);
}

export function GetDetail(cid)
{
    let url = `/EAM/EquipmentRepairApi/GetBaoXiuDtl?Cid=${cid}`;
    return request.get(url);
}


export function UpdateTask(formData)
{
    let url = '/eam/repairJYDZ/UpdateRepairClose'

    return request.post(url, formData, {
        mode:'cors',
        headers: {
            // 'Content-Type': 'text/plain'
        },
        //暂时关闭全局弹窗传参到request
        length:0
    });
}