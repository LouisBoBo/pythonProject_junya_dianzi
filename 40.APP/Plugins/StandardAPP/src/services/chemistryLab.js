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

//扫描取样容器获取数据
export function GetInfoBySampleBarcode(sampleBarcode) {
    return request.get(`/qm/assay/AssaySubmit/GetInfoBySampleBarcode?sampleBarcode=${sampleBarcode}`);
}

//药水缸弹窗获取数据
export function GetMtLikeData(condition,number) {
    return request.get(`/qm/assay/MedicineTank/GetMtLikeData?condition=${condition}&number=${number}`);
}

//药水缸通过编号获取名称
export function GetMtByNo(mtNo) {
    return request.get(`/qm/assay/MedicineTank/GetMtByNo?mtNo=${mtNo}`);
}



//扫描药水缸获取数据
export function GetTask(medicineTankNo) {
    return request.get(`/qm/assay/AssaySubmit/GetTask?medicineTankNo=${medicineTankNo}`);
}


//根据任务ID获取项目
export function GetTaskTempItems(taskIds) {
    return request.get(`/qm/assay/AssaySubmit/GetTaskTempItems?taskIds=${taskIds}`);
}

//提交化验录入数据
export function ChemistryLabSave(json) {
    let url = '/qm/assay/AssaySubmit/Save';
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'text/plain'
        // },
    });
}

//化验历史数据查询
// export function GetAllData(wcId,mtId,taskStatus,startDt,endDt,pageIndex,pageSize) {
//     return request.get(`/QM/Assay/Report/GetAllData?wcId=${wcId}&mtId=${mtId}&taskStatus=${taskStatus}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
// }

//化验历史数据查询
export function GetAllData(wcId,mtId,taskStatus,startDt,endDt,pageIndex,pageSize) {
    return request.get(`/qm/assay/Report/GetAppLogData?wcId=${wcId}&mtId=${mtId}&taskStatus=${taskStatus}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}

//化验详情历史数据查询
export function GetAssayLogItem(assayId) {
    return request.get(`/qm/assay/Report/GetAssayLogItem?assayId=${assayId}`);
}

//化验详情历史数据查询
// export function GetSampleData(wcId,mtId,result,startDt,endDt,pageIndex,pageSize) {
//     return request.get(`/QM/Assay/Report/GetItemData?wcId=${wcId}&mtId=${mtId}&result=${result}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
// }

//获取设备
export function GetWcLikeData(condition) {
    return request.get(`/qm/assay/MedicineTank/GetWcLikeData?condition=&number=5000`);
}
// 化验接收列表查询  
export function GetReceiveData(wcId,mtId,startDt,endDt,pageIndex,pageSize) {
    return request.get(`/qm/assay/AssayReceive/GetReceiveData?wcId=${wcId}&mtId=${mtId}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
}
// 接收接口
export function SaveReceiveData(json) {
    let url = '/qm/assay/AssayReceive/SaveReceiveData';
    return request.post(url, json, {
        mode:'cors',
        // headers: {
        //     'Content-Type': 'text/plain'
        // },
    });
}
// 获取化验项目
export function GetItemDataByMt(condition,mtId) {
    return request.get(`/qm/assay/MedicineTank/GetItemDataByMt?condition=${condition}&mtId=${mtId}`);
}

export const GetAssayItemReport = (itemCode,startDt,endDt,cisOpenLine) => {
    return request.get(`/qm/assay/Report/GetAssayItemReport?itemCode=${itemCode}&startDt=${startDt}&endDt=${endDt}&cisOpenLine=${cisOpenLine}`);
}


