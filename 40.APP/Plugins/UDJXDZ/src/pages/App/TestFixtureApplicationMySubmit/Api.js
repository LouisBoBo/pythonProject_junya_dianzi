import request from '../../../utils/request';
// 统一传 silent，避免请求层再弹一次错误提示，由页面自行提示
// 查询我的测试架申请（我的发起）
export function GetMyTestFixtureList(params) {
    let url = `/jydz/TestFixtureFlow/GetMyTestFixtureList`;
    return request.get(url, params, { silent: true });
}
// 撤销流程
export function CancelTestFixture(data) {
    let url = `/jydz/TestFixtureFlow/CancelTestFixture`;
    return request.post(url, data, { silent: true });
}
// 获取当前状态下拉
export function GetStatusOptions() {
    let url = `/jydz/TestFixtureFlow/GetStatusOptions`;
    return request.get(url, {}, { silent: true });
}
// 测试架类型字典（用于列表显示名称）
export function GetDictionaryOptions(parentCode) {
    let url = `/jydz/TestFixtureFlow/GetDictionaryOptions`;
    return request.get(url, { parentCode }, { silent: true });
}
