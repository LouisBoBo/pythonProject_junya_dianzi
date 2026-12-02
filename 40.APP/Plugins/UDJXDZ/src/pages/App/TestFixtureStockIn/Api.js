import request from '../../../utils/request';
// 统一传 silent，避免请求层再弹一次错误提示，由页面自行提示
// 分页查询可入库的申请单（流程已完成）
export function GetStockInApplies(params) {
    let url = `/jydz/TestFixtureManager/GetStockInApplies`;
    return request.get(url, params, { silent: true });
}
// 入库：新增测试架数据
export function AddFixtureStock(data) {
    let url = `/jydz/TestFixtureManager/AddFixtureStock`;
    return request.post(url, data, { silent: true });
}
// 查询申请单已入库的测试架清单
export function GetFixtureStockList(params) {
    let url = `/jydz/TestFixtureManager/GetFixtureStockList`;
    return request.get(url, params, { silent: true });
}
// 供应商下拉选项（数据字典父编码 TestFixtureSupplier）
export function GetSupplierOptions() {
    let url = `/jydz/TestFixtureManager/GetSupplierOptions`;
    return request.get(url, {}, { silent: true });
}
// 其他字典选项（测试架类型）
export function GetDictionaryOptions(parentCode) {
    let url = `/jydz/TestFixtureManager/GetDictionaryOptions`;
    return request.get(url, { parentCode }, { silent: true });
}
