import request from '../utils/request';

//校验账号
export function GetEmpolyInfo(user) {
    let url = '/TPM/Tool/GetEmpolyInfo';
    let json = {Code:user}
    return request.post(url, json, {
        mode:'cors',
        headers: {
            'Content-Type': 'application/json'
        },
    });
}

//药水缸弹窗获取数据
export function GetMtLikeData(condition,number) {
    return request.get(`/qm/assay/MedicineTank/GetMtLikeData?condition=${condition}&number=${number}`);
}

//药水缸通过编号获取名称
export function GetMtByNo(mtNo) {
    return request.get(`/qm/assay/MedicineTank/GetMtByNo?mtNo=${mtNo}`);
}

//提交取样数据
export function SampleSubmit(json) {
    let url = '/qm/assay/AssaySubmit/SampleSubmitList';
    return request.post(url, json, {
        mode:'cors',
       
    });
}

//取样历史数据查询
export function GetSampleData(wcId,mtId,status,startDt,endDt,pageIndex,pageSize) {
    return request.get(`/qm/assay/Report/GetSampleData?wcId=${wcId}&mtId=${mtId}&status=${status}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//获取设备
export function GetWcLikeData(condition) {
    return request.get(`/qm/assay/MedicineTank/GetWcLikeData?condition=&number=5000`);
}

/****************  药水分析合格率 ******/ 
// 药水下拉框
// export function GetMtLikeData(condition,number) {
//     return request.get(`/QM/MedicineTank/GetMtLikeData?condition=${condition}&number=${number}`);
// }

// 列表数据
export function GetPassRate(medicineTankId,assayType,startTime,endTime) {
    return request.get(`/qm/assay/Report/GetPassRate?medicineTankId=${medicineTankId}&assayType=${assayType}&startTime=${startTime}&endTime=${endTime}`);
}