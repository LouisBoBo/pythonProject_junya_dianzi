import request from '../utils/request';

//校验账号
export function GetEmpolyInfo(user) {
    let url = '/TPM/Tool/GetEmpolyInfo';
    let json = {Code:user}
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//工序下拉框
export function GetProcessDatas(condition,number) {
    return request.get(`/hy/Mo/GetProcessDatas?condition=${condition}&number=${number}`);
}

// 工单扫描接口
export function GetWipDatas(scanbarcode) {
    return request.get(`/hy/Mo/GetWipDatas?scanbarcode=${scanbarcode}`);
}



//提交
export function SubmitData(json) {
    let url = '/hy/Mo/SubmitData';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}


// 不良数工单扫描接口
export function GetWip(scanbarcode) {
    return request.get(`/hy/Mo/GetMrbWip?scanbarcode=${scanbarcode}`);
}


//不良数提交
export function Submit(json) {
    let url = '/hy/Mo/SubmitMrbWip';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

