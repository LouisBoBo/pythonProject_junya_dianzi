import request from '../utils/request';


//校验员工账号
export function GetUser(user) {
    return request.get(`/hy/Mrb/GetUser?user=${user}`);
}


//通过工单编号获取数据
export function GetMoDatas(orderNo) {
    return request.get(`/hy/Mrb/GetMoDatas?&orderNo=${orderNo}`);
}

//获取工序
export function GetProcessDatas(condition) {
    return request.get(`/hy/Mrb/GetProcessDatas?condition=&number=500`);
}

//获取不良原因
export function GetReason(condition) {
    return request.get(`/hy/Mrb/GetReason?condition=`);
}
//获取特殊工艺
export function Getspecial(condition) {
    return request.get(`/hy/Mrb/Getspecial?condition=`);
}
//获取生产板类型
export function GetBoardType(condition) {
    return request.get(`/hy/Mrb/GetBoardType?condition=`); //${condition}
}

//提交
export function WorkSubmitSave(json) {
    let url = '/hy/Mrb/SubmitData';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}
