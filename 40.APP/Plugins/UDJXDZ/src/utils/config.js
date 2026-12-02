global.constants = {
  imei: "", //设备的IMEI码
  DeviceType: "", //设备类型
  hostSystem: "", //操作系统版本
  userName: "", //登录的用户名
  DisplayName: "", //显示的名称
  userCID: "", //用户CID
  ImageUrl: "../../../../../../../project/71908149/PDA2.0/src/assets/",

  //图标文件夹路径
  // serverip: 'http://113.194.88.224:6680/api',//鼎泰正式
  serverip: "", //
  //backserverip: "http://192.168.64.84:6682/api", //骏亚内网服务器地址
  backserverip: "http://192.168.64.84:6684/api", //骏亚内网服务器地址
  //backserverip: "http://localhost:6683/api",
  AppData: [], //应用菜单数据
  WorkData: [], //工作台菜单数据
  CollectionData: [],
  CollectionDataList: [],
  ImageData: [], //图片数组
  HeadInfo: "", //头部信息
};
//获取GUID
export function GetGuid() {
  var Guid = {
    NewGuid: function() {
      var guid = (
        this._G() +
        this._G() +
        "-" +
        this._G() +
        "-" +
        this._G() +
        "-" +
        this._G() +
        "-" +
        this._G() +
        this._G() +
        this._G()
      ).toUpperCase();
      return guid;
    },
    _G: function() {
      return (((1 + Math.random()) * 0x10000) | 0).toString(16).substring(1);
    },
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
    console.log("getBrowserInfo fail.");
  }
  return Sys;
}
