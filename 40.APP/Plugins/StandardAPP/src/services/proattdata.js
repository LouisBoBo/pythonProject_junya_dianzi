import request from '../utils/request';


//查询登录账户CID
export function GetUserInfo(json) {
    let url = '/CO/Project/UserProjectWork/GetUserInfo';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取用户人天信息
export function GetUserProjectWorkPage(json) {
    let url = '/CO/Project/UserProjectWork/GetUserProjectWorkPage';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取可选择的项目
export function SearchProject(json) {
    let url = '/CO/Project/UserProjectWork/SearchProject';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//修改用户人天信息
export function UpdateUserProjectWorkLog(json) {
    let url = '/CO/Project/UserProjectWork/UpdateUserProjectWorkLog';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//项目人天确认-----获取用户管理项目
export function GetSelfManageProject(json) {
    let url = '/CO/Project/UserProjectWork/GetSelfManageProject';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//项目人天确认-----获取用户管理项目未确认人天
export function GetSelfManageProjectNotConfirmWork(json) {
    let url = '/CO/Project/UserProjectWork/GetSelfManageProjectNotConfirmWork';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//项目人天确认-----批量确认人天
export function ConfirmProjectUserWork(json) {
    let url = '/CO/Project/UserProjectWork/ConfirmProjectUserWork';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

