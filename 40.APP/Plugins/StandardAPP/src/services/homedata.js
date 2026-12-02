import request from '../utils/request';

//获取首页配置路径
export function GetDefaultHome(UserName) {
    return request.get(`/sys/user/GetDefaultHome?UserName=${UserName}`);
}