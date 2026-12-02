import request from '../utils/request';

//密码重置
export function ConfirmOk(json)
{
    let url = '/SYS/User/ResetPassword';
    console.log(json);
    // console.log("服务端传数据："+ JSON.stringify(json))
    return request.post(url, [json], {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取所有用户
export function GetAllUser(json)
{
    let url = '/SYS/UserPermission/Web/GetAllUser';
    console.log("服务端传数据："+ JSON.stringify(json))
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });

}

//获取用户拥有菜单
export function GetUserModule(json)
{
    let url = '/SYS/UserPermission/Web/GetUserModule';
    console.log("服务端传数据："+ JSON.stringify(json))
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });

}


//新增用户信息
export function AddUser(json)
{
    let url = '/SYS/UserPermission/Web/AddUser';
    console.log("服务端传数据："+ JSON.stringify(json))
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });

}

//修改用户信息
export function UpdateUser(json)
{
    let url = '/SYS/UserPermission/Web/UpdateUser';
    console.log("服务端传数据："+ JSON.stringify(json))
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });

}

//删除用户信息
export function DeleteUser(json)
{
    let url = '/SYS/UserPermission/Web/DeleteUser';
    console.log("服务端传数据："+ JSON.stringify(json))
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });

}

//获取权限配置的相关信息
export function GetAllModule1(json) {
   
    let url = '/SYS/Role/Web/GetAllModule';
    return request.post(url,json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//重置密码
export function ResetUserPwd(json) {
   
    let url = '/SYS/UserPermission/Web/ResetUserPwd';
    return request.post(url,json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

