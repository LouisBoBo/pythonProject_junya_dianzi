import request from '../utils/request';

//同步工单
export function SyncMo(orderNo) {
    return request.get(`/SFC/Mo/SyncMo?orderNo=${orderNo}`);
}