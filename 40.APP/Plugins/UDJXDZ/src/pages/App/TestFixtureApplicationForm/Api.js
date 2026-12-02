import request from '../../../utils/request';
// 统一传 silent，避免请求层再弹一次错误提示，由页面自行提示
export function GetDictionaryOptions(parentCode) {
    let url = `/jydz/TestFixtureFlow/GetDictionaryOptions`;
    return request.get(url, { parentCode }, { silent: true });
}
export function GenerateTestFixtureNo() {
    let url = `/jydz/TestFixtureFlow/GenerateTestFixtureNo`;
    return request.get(url, {}, { silent: true });
}
export function GetCurrentUserInfo() {
    let url = `/jydz/TestFixtureFlow/GetCurrentUserInfo`;
    return request.get(url, {}, { silent: true });
}
export function GetTestFixtureById(params) {
    let url = `/jydz/TestFixtureFlow/GetTestFixtureById`;
    return request.get(url, params, { silent: true });
}
export function SubmitTestFixture(data) {
    let url = `/jydz/TestFixtureFlow/SubmitTestFixture`;
    return request.post(url, data, { silent: true });
}
export function ApproveTestFixture(data) {
    let url = `/jydz/TestFixtureFlow/ApproveTestFixture`;
    return request.post(url, data, { silent: true });
}
export function RejectTestFixture(data) {
    let url = `/jydz/TestFixtureFlow/RejectTestFixture`;
    return request.post(url, data, { silent: true });
}
export function UploadAttach(data) {
    let url = `/jydz/TestFixtureFlow/UploadAttach`;
    return request.post(url, data, { silent: true });
}
export function DeleteAttach(data) {
    let url = `/jydz/TestFixtureFlow/DeleteAttach`;
    return request.post(url, data, { silent: true });
}
export function GetApproveLogs(params) {
    let url = `/jydz/TestFixtureFlow/GetApproveLogs`;
    return request.get(url, params, { silent: true });
}
// 我的待审列表
export function GetMyPendingTestFixtureList(params) {
    let url = `/jydz/TestFixtureFlow/GetMyPendingTestFixtureList`;
    return request.get(url, params, { silent: true });
}
