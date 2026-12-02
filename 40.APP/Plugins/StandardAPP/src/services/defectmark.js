import request from '../utils/request';

//扫描条码获取数据
export function GetDefectByScanBarcode(ScanBarcode) {
    return request.get(`/sfc/dm/report/GetDefectByScanBarcode?ScanBarcode=${ScanBarcode}`);
}