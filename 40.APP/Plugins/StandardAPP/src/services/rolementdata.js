import request from '../utils/request';

//获取所有角色
export function GetAllRole(json) {
    let url = '/SYS/Role/Web/GetAllRole';
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//新增加对应角色
export function AddRole(obj)
{
   
    let url = '/SYS/Role/Web/AddRole';
    return request.post(url, obj, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//修改角色信息
export function UpdateRole(obj)
{
   
    let url = '/SYS/Role/Web/UpdateRole';
    return request.post(url, obj, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取权限配置的相关信息
export function GetAllModule(json) {
   
    let url = '/SYS/Role/Web/GetAllModule';
    return request.post(url,json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取角色已有的默认权限或角色用户
export function GetRoleUserModule(json) {
   
    let url = '/SYS/Role/Web/GetRoleUserModule';
    return request.post(url,json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}


//添加角色用户
export function AddRoleUser(json) {
   
    let url = '/SYS/Role/Web/AddRoleUser';
    return request.post(url,json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}

//获取所有用户
export function GetAllUser(json) {
   
    let url = '/SYS/UserPermission/Web/GetAllUser';
    return request.post(url,json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}


//删除角色用户信息
export function DeleteRoleUser(json) {
   
    let url = '/SYS/Role/Web/DeleteRoleUser';
    return request.post(url,json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}


//清除角色所有用户信息
export function ClearRoleUser(json) {
   
    let url = '/SYS/Role/Web/ClearRoleUser';
    return request.post(url,json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}