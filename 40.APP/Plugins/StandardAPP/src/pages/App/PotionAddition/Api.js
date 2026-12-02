import request from '../../../utils/request';

export function GetAll(wcId,mtId,shift,itemName,startDt,endDt,pageIndex,pageSize) {
    return request.get(`/qm/assay/Report/GetItemDatas?wcId=${wcId}&mtId=${mtId}&shift=${shift}&itemName=${itemName}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

// 获取工作重心下拉框
export function GetWcLikeData(condition) {
    return request.get(`/qm/assay/MedicineTank/GetWcLikeData?condition=${condition}&number=50`);
}


// 获取药水缸下拉框
export function GetMtLikeData(condition,wcId) {
    return request.get(`/qm/assay/MedicineTank/GetMtLikeDataByWc?condition=${condition}&wcId=${wcId}&number=200`);
}

// 获取药水缸下拉框
export function GetAssayItem(medicineTankId) {
    return request.get(`/qm/assay/Report/GetAssayItem?medicineTankId=${medicineTankId}`);
}

// 确认
export function UpdateInsepectData(json) {
    let url = "/qm/assay/Report/CheckItems"
    return request.post(url,json, {
        mode:'cors',
        headers: {
            'Content-Type': 'text/plain'
        },
    });
}
