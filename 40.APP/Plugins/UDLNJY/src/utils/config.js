global.constants = {
    imei: '',//设备的IMEI码
    DeviceType: '',//设备类型
    hostSystem: '',//操作系统版本
    userName: '',//登录的用户名
    DisplayName: '',//显示的名称
    userCID: '',//用户CID
    ImageUrl: '../../../../../../../project/71908149/PDA2.0/src/assets/',

    //图标文件夹路径     
    // serverip: 'http://113.194.88.224:6680/api',//鼎泰正式 
    serverip: '',//
    // serverip: 'http://192.168.1.67:6682/api',//
    // serverip: 'http://192.168.108.196:6698/api',//梅州博敏
    // serverip: 'http://111.75.242.249:6682/api',//骏亚外网 
    // serverip: 'http://192.168.64.84:6682/api',//骏亚内网
    // serverip: 'http://192.168.64.89:6682/api',//骏亚测试
    // serverip: 'http://218.95.67.64:6682/api',//中骆
    // serverip: 'http://192.168.49.16:6682/api',//中骆测试
    // serverip: 'http://106.225.136.113:6682/api',//志博信
    // serverip: 'http://10.1.0.65:6682/api',//运丰
    // serverip: 'http://192.168.201.103:6685/api',//深圳博敏
    // serverip: 'http://111.75.242.249:6682/api',//服务器中间件IP地址 
    //  serverip: 'http://www.cimom.cn:19722/' , //王鹏
    // serverip: 'http://61.144.186.197:19715/api',// 潘工电脑
    // serverip: 'http://192.168.1.153:6600/api',// 潘工内网
    // serverip: 'http://www.cimom.cn:19722/api',// 测试外网
    // serverip: 'http://192.168.1.67:6682/api',// 公司测试
    // serverip: 'http://61.143.2.7:6682/api',// 运丰外网
    // http://192.168.108.187:6681/api  
    //深圳博敏192.168.201.101:6699  
    //公司192.168.1.11:5034   
    //骏亚内网  http://192.168.64.84:6682/api  
    //骏亚外网  http://111.75.242.249:6682/
    //华远外网   http://61.144.186.197:9713/
    // backserverip: 'http://192.168.64.89:6682/api',//骏亚测试服务器地址
    backserverip: 'http://192.168.64.84:6682/api',//骏亚内网服务器地址
    // backserverip: 'http://192.168.64.84:6696/api',//6696服务器地址
    // backserverip: 'http://111.75.242.249:6682/api',//骏亚外网服务器地址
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






    
    
    

