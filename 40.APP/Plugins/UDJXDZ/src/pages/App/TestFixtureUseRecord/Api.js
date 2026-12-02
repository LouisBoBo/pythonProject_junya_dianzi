import request from '../../../utils/request';
// 统一传 silent，避免请求层再弹一次错误提示，由页面自行提示
// 分页查询使用记录
export function GetUseRecordList(params) {
    let url = `/jydz/TestFixtureManager/GetUseRecordList`;
    return request.get(url, params, { silent: true });
}
// 新增使用记录
export function AddUseRecord(data) {
    let url = `/jydz/TestFixtureManager/AddUseRecord`;
    return request.post(url, data, { silent: true });
}
// 修改使用记录
export function UpdateUseRecord(data) {
    let url = `/jydz/TestFixtureManager/UpdateUseRecord`;
    return request.post(url, data, { silent: true });
}
// 删除使用记录
export function DeleteUseRecord(data) {
    let url = `/jydz/TestFixtureManager/DeleteUseRecord`;
    return request.post(url, data, { silent: true });
}
// 查询库位关联的测试架信息（状态、已使用次数、预警次数），用于录入校验和预警提示
export function GetLocationFixtureInfo(params) {
    let url = `/jydz/TestFixtureManager/GetLocationFixtureInfo`;
    return request.get(url, params, { silent: true });
}
