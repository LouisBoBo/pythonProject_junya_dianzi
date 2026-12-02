import request from '../utils/request';

/**
 * 获取钻锣机状态
 * @param {*} type 
 * @param {*} condition 
 * @returns 
 */
export function GetDeviceStatusOfZL(type, condition) {
    let url = `/cnc/Report/GetDeviceStatusOfZL?type=${type}&condition=${condition}`;
    return request.get(url);
}

/**
 * 获取设备状态
 * @param {*} code 设备编码 
 * @returns 
 */
export async function GetDeviceStatus(code) {
    let url = `/EAP/DeviceAnalyDataApi/GetDataBySp1?spName=SP_PM_APP_API&type=DEV_STATUS_Q&condition=DN:${code}`;
    return request.get(url);
}


//该接口放在 Middleware.Plugins.EAM.RepairSolution 程序集中 -找了半个小时接口而痛苦不堪的某人
/**
 * 添加设备状态(设备正常的时候)
 * @param {*} formdata 
 * @returns 
 */
export async function DeviceAddStatus(formdata) {
    let url = '/EAM/EquipmentLog/Add';
    return request.post(url, formdata, {
        // mode: 'cors',
        headers: {
            'Content-Type': 'text/plain'
        },
    });
}

/**
 * 更新设备状态(设备异常的时候)
 * @param {*} formdata 
 * @returns 
 */
export async function DeviceUpdateStatus(formdata) {
    let url = '/EAM/EquipmentLog/Update';
    return request.post(url, formdata, {
        // mode: 'cors',
        headers: {
            'Content-Type': 'text/plain'
        },
    });
}

export  function GetDataBySp1(spName,type,condition)
{
    return request.get(`/EAP/DeviceAnalyDataApi/GetDataBySp1?spName=${spName}&type=${type}&condition=${condition}`);
}