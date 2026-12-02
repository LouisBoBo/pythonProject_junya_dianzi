global.constants = {
    imei: '',//设备的IMEI码
    DeviceType: '',//设备类型
    hostSystem: '',//操作系统版本
    userName: '',//登录的用户名
    DisplayName: '',//显示的名称
    userCID: '',//用户CID  
    // http://192.168.20.234:6683  龙南鼎泰测试库
    ImageUrl: '../../../../../../../project/71908149/PDA2.0/src/assets/',//图标文件夹路径
    // serverip: 'http://www.cimom.cn:19722/api', //王鹏
    // serverip: 'http://192.168.1.67:6682/api', //公司测试
    // serverip: 'http://192.168.64.89:6682/api', //骏亚测试
    serverip: 'http://111.75.242.249:6682/api', //骏亚z正式
    // serverip: 'http://111.75.242.249:6682/api', //骏亚正式
    // serverip: '', 
    // serverip: 'http://192.168.20.234:6683/api',//服务器中间件IP地址  正式库：http://192.168.20.236:6680    测试库：http://192.168.20.234:6683
    backserverip: '',//调试的中间件服务器地址1227
    AppData: [],//应用菜单数据
    WorkData: [],//工作台菜单数据
    CollectionData: [],
    CollectionDataList: [],
    ImageData: [],//图片数组
    HeadInfo: '',//头部信息
    
};
//获取GUID
export function GetGuid() {
    var Guid = {
        NewGuid: function () {
            var guid = (this._G() + this._G() + "-" + this._G() + "-" + this._G() + "-" + this._G() + "-" + this._G() + this._G() + this._G()).toUpperCase();
            return guid;
        },
        _G: function () {
            return (((1 + Math.random()) * 0x10000) | 0).toString(16).substring(1);
        }
    };
    return Guid.NewGuid();
}

//获取浏览器类型
export function getBrowserInfo() {
    var Sys = {};
    var ua = navigator.userAgent.toLowerCase();
    var re = /(msie|firefox|chrome|opera|version).*?([\d.]+)/;
    var m = ua.match(re);
    try {
        Sys.browser = m[1].replace(/version/, "'safari");
        Sys.ver = m[2];
    } catch (e) {
        console.log("getBrowserInfo fail.")
    }
    return Sys;
    
}






    
    
    

