import request from '../utils/request';

//获取文件
export function GetAll(condition,pageIndex,pageSize) {
    return request.get(`/Esop/GetAll?condition=${condition}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//获取车间
export function GetWcData() {
    return request.get(`/TPM/InspectionReport/GetWcData`);
}

// 获取产品
export function GetLikeData(itemNo,number){
    return request.get(`/BD/Item/GetLikeData?itemNo=${itemNo}&number=${number}`)
}

export function GetESOP(fileId) {
    return request.get(`/Esop/GetFileBase64Datas?fileId=${fileId}`);
}