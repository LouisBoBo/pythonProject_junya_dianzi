import React from "react";
import { connect } from "dva";
import { createForm } from "rc-form";
import { View, Text } from "antd-mobile";
import Inherit from "../Inherit";
import { Button, Input, message, Switch, notification, Tabs, Select, Radio } from "antd";
/// import { Card, Toast, Button,List } from 'antd-mobile'
import styles from "@/assets/style/baseFlex.css";
import classNames from "classnames";
import scanurl from "@/assets/img/scan.png";
import {
  GetUserWc,
  AddAttendance,
  UserChange,
  GetQualification,
} from "@/services/personnelManagement";
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss";
var scanKey = 'lineNo'

window.UpLoadBarCodeText = function (barcode) { //加载RN传过来的扫描数据
  if (window.callback != undefined) {
    window.callback.UpLoadBarCodeText(barcode);
  }
};
window.ReciveIp = function (ip) {//加载RN传过来的用户数据
  if (window.callback != undefined) {
      window.callback.ReciveIp(ip);
  }
};
// window.KeyboardDidHide = function () {
//   if (window.callback != undefined) {
//       window.callback.KeyboardDidHide();
//   }
// }
const default_state = {
  currentRow: null, // 第一次扫描数据
  CUSER_LOG: '',//操作人员
  CPROGRAM_NAME: "", // 程式信息

  STATION_data: [],
  UserName: '',
  department: '',
  departmentList: [],
  certification: [],
  certificationList: [],
  GroupValue: true,
  CSHIFT: '白班',

  lineNo: "", // 线体编号
  CSTATION_NO: "", // 产品型号
  CITEM_ID: '',// 产品ID
  CQUALIFICATION: [], // 治具编号
  CORDER_NO: '',//工单编号
  CSCHEDULE_ID: '',//工单ID
  open: false,
  checked: false,
  tilte: '',
  CWC_ID: '',
  condition: '',
  current: 1,
  total: 20,
  pageSize: 10,
  DrawerData: [

  ],

};
const { Search } = Input;
class pageView extends Inherit {
  constructor(props) {
    super(props);

    this.state = Object.assign({}, default_state);
  }

  UserChangeFn = () => {
    let params = {
      condition: this.state.CUSER_LOG,
    };
    try {
      UserChange(params).then((res) => {
        if (res.Success) {
          if (res.data) {
            console.log(res.data);
            message.success({
              content: res.msg ? res.msg : "扫描数据成功",
              style: {
                marginTop: "20vh",
              },
            });
            this.setState({ UserName: res.data.CDISPLAY_NAME });
          } else {
            message.success({
              content: res.Content ? res.Content : "账号不存在",
              style: {
                marginTop: "20vh",
              },
            });
          }
        } else {
          this.handleTipMessage("返回数据异常", "error");
        }
      });
    } catch (error) {
      this.handleTipMessage("返回数据异常", "error");
    }
  };
  save = () => {
    if (!this.state.CUSER_LOG && !this.UserCode) {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      return
    }
    if (!this.state.department) {
      message.error({
        content: "请选择部门",
        style: {
          marginTop: "20vh",
        },
      });
      return
    }
    //获取当前时间

    let params = {
      "CUSER_NAME": this.state.CUSER_LOG || this.UserCode,
      "CWC_ID": this.state.department,
      "CQUALIFICATION": this.state.CQUALIFICATION.join(','),
      "CWORK_TIME": this.state.GroupValue ? this.getCurrentDateFormatted() : "",
      "COFF_TIME": this.state.GroupValue ? "" : this.getCurrentDateFormatted(),
      "CSHIFT":this.state.CSHIFT,
      "CREMARK": "",
    }

    try {
      AddAttendance(params).then((res) => {
        if (res?.Success) {
          message.success({
            content: res.msg ? res.msg : "提交成功",
            style: {
              marginTop: "20vh",
            },
          });
          let styCUSER_LOG = this.state.CUSER_LOG
          let UserName = this.state.UserName
          // let resetState = Object.assign({}, default_state);
          // this.setState(resetState);
          this.setState({ CUSER_LOG: styCUSER_LOG, UserName: UserName });
        } else {
          this.handleTipMessage(res.msg, "error");
        }
      });
    } catch (error) {
      this.handleTipMessage('提交数据异常', "error");
    }
  };
  getCurrentDateFormatted = () => {
    const date = new Date();
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    const seconds = String(date.getSeconds()).padStart(2, '0');

    return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`;
  }
  handleScnanLogic = (_fieldName) => {
    let _nextStep = true
    switch (_fieldName) {
      case "CQUALIFICATION":
        // 物料条码
        break;
      default:
        _nextStep = true
        break;
    }
    // this.setState(
    //   {
    //     [_fieldName]: "",
    //   }
    // )
    return _nextStep
  }
  // 重写，根据几个扫描框来定制
  onscan = (_fieldName) => {
    scanKey = _fieldName // 记录当前扫描的输入框
    if (!this.handleScnanLogic(_fieldName)) {
      return
    }
    let obj = {
      type: "scanbarcode",
    };
    let platform = navigator.platform.toString().toLowerCase();
    if (platform.indexOf("linux") >= 0) {
      //安卓设备
      window.ReactNativeWebView.postMessage(
        JSON.stringify(JSON.stringify(obj))
      );
    } else if (platform.indexOf("iphone") >= 0) {
      //iOS设备
      window.webkit.messageHandlers.ReactNativeWebView.postMessage(obj);
    } else {
      notification.error({
        message: "该操作系统下暂时不支持扫描二维码的功能！",
      });
    }
  };
  // 手机返回数据交互函数
  UpLoadBarCodeText = (barcode) => {
    let _self = this
    this.setState({ [scanKey]: barcode })
    setTimeout(() => {
      switch (scanKey) {
        case "CUSER_LOG":
          this.setState(
            // {
            //   [fieldName]: e.target.value,
            // },
            () => {
              _self.UserChangeFn();
            }
          );
          break;
        case "CSTATION_NO":
          // 站位编号
          // _self.ScanStationFn();
          break;
        case "CQUALIFICATION":
          // 飞达型号
          break;
        case "CITEM_NO":
          // 物料条码
          // _self.ScanItemBarcodeFn();
          break;
        default:
          break;
      }
    }, 300)

  };
  handleTipMessage = (_messageTip = "", type = "success") => {
    let newRecord = {
      OPERATION_DateTime: moment().format(dateFormat),
      OPERATION_Tips: _messageTip,
      messageType: type,
    };

  };

  //扫描输入框值改变
  handleInputChange = (e, fieldName) => {
    if (fieldName && e.target.value) {
      this.setState({ [fieldName]: e.target.value });
    } else {
      this.setState({ [fieldName]: "" });
    }
  };

  //扫描输入框回车
  handleInputEnterEvent = (e, fieldName) => {
    //阻止事件冒泡或默认行为
    e.preventDefault();
    clearTimeout(this.enterTimer)
    this.enterTimer = setTimeout(() => {
      if (fieldName && e.target.value) {
        switch (fieldName) {

          case "CUSER_LOG":
            this.setState(
              {
                [fieldName]: e.target.value,
              },
              () => {
                this.UserChangeFn();
              }
            );
            break;
          case "CSTATION_NO":
            this.setState(
              {
                [fieldName]: e.target.value,
              },
            );
            break;
          case "CQUALIFICATION":
            this.setState(
              {
                [fieldName]: e.target.value,
              },

            );
            break;
          default:
            break;
        }
      }
    }, 500)

  };




  GetUserWc = (value) => {
    // 使用filter方法创建一个不包含指定id的新数组
    GetUserWc({ condition: value || '' }).then(res => {
      console.log(res);
      if (res.Success) {
        this.setState({ departmentList: res.data });
      } else {
        this.handleTipMessage("获取部门失败", "error");
      }
    })

  };
  GetQualification = (value) => {
    // 使用filter方法创建一个不包含指定id的新数组
    GetQualification({ condition: value || '' }).then(res => {
      console.log(res);
      if (res.Success) {
        this.setState({ certificationList: res.data });
      } else {
        this.handleTipMessage("获取部门失败", "error");
      }
    })

  };
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    // CUSER_LOG
    this.UserName = data[1];
    this.UserCode = data[0];
    this.setState({ UserName: data[1] });
    this.setState({ CUSER_LOG: data[0] });
  };
  //选择部门
  Changedepartment = (e) => {
    if (e == undefined || e == null || e == '') {
      e == 0
    }
    this.setState({ department: e })
  };
  //设备下拉框搜索输入
ChangedepartmentSearch = () => {

}
//选择部门
Changedepartment1 = (e) => {
  console.log(e)
  // if (e == undefined || e == null || e == '') {
  //   e == 0
  // }
  this.setState({ CQUALIFICATION: e })
};
//设备下拉框搜索输入
ChangedepartmentSearch1 = () => {

};
//接收服务中间件IP
ReciveIp = (ip) => {
  global.constants.serverip = ip;
};

  //DOM加载完成s
  componentDidMount() {
    this.initUser(this);
    //接收服务中间件IP
    ReciveIp = (ip) => {
      global.constants.serverip = ip;
      this.GetUserWc();
      this.GetQualification();
    };
    this.GetQualification();
    

   // this.setState({ userNmae: "" });
}
render() {
  return (
   <View
     className={classNames(
        styles.flex,
      styles.flex_col,
      styles.overflow_hidden
    )}
     style={{height:'calc(100vh - 60px)'}}
    >
    <View
      style={{ height: 250 }}
      className={classNames(
            styles.p_10px,
           styles.flex,
          styles.flex_col,
          styles.overflow_hidden
        )}
        >
            <View style={{marginBottom:'10px'}} className={classNames(styles.flex, styles.w_full)}>
            <Text
              className={classNames(
                styles.flex,
                styles.justify_end,
                styles.items_center,
                styles.pr
              )}
            >
              员工工号:
            </Text>
            <View className={classNames(styles.flex_1,styles.flex)} >
              <Input
               style={{width:'85%',}}
                value={this.state.CUSER_LOG}
                ref={(ref) => (this.CUSER_LOG = ref)}
                placeholder="请扫描员工工号"
                onPressEnter={(e) => this.handleInputEnterEvent(e, "CUSER_LOG")}
                onChange={(event) => this.handleInputChange(event, "CUSER_LOG")}
                allowClear
                id={"CUSER_LOG"}
                suffix={
                  <img
                    src={scanurl}
                    width="25"
                    height="25"
                    onClick={() => {
                      this.onscan("CUSER_LOG");
                    }}
                  />
                }
              />&nbsp;&nbsp;&nbsp;&nbsp;
              <span style={{lineHeight: '35px',flex:'0 0 auto'}}>{this.state.UserName}</span>
            </View>
          </View>
          <View className={classNames(styles.flex, styles.w_full)} style={{marginBottom:'10px'}}>
            <Text
              className={classNames(
                styles.flex,
                styles.justify_end,
                styles.items_center,
                styles.pr
              )}
            >
              工作部门:
            </Text>
            <View className={classNames(styles.flex_1)}>
            <Select
                allowClear
                showSearch

                value={this.state.department == 0? '':this.state.department}
                optionFilterProp="children"
                style={{width: '100%'}}
                onChange={e=>this.Changedepartment(e)}
                filterOption={(input, option) =>{
                    console.log(option.children);
                        return option.children.includes(input)
                    }  
                }
                onSearch={this.ChangedepartmentSearch}
            >
                {
                    this.state.departmentList.length > 0 && this.state.departmentList.map((ele,index) => {
                        return  <Option key={index} value={ele.CID}>{ele.CWC_NAME}</Option>
                    })
                }
            </Select>
            </View>
          </View>
          <View className={classNames(styles.flex, styles.w_full,styles.mt_2)} style={{marginBottom:'10px'}}>
            <Text
              className={classNames(
                styles.flex,
                styles.justify_end,
                styles.items_center,
                styles.pr
              )}
            >
              &emsp;资格证:
            </Text>
            <View className={classNames(styles.flex_1)}>
              <Select
                allowClear
                showSearch
                mode="multiple"
                maxTagCount={2}
                value={this.state.CQUALIFICATION }
                optionFilterProp="children"
                style={{width: '100%'}}
                onChange={e=>this.Changedepartment1(e)}
                filterOption={(input, option) =>{
                  console.log(option.children);
                        return option.children.join(',').includes(input)
                    }
                }
                onSearch={this.ChangedepartmentSearch1}
            >
                {
                    this.state.departmentList.length > 0 && this.state.certificationList.map((ele,index) => {
                        return  <Option key={index} value={ele.CDIC_NAME}> {ele.CDIC_NAME}</Option>
                    })
                }
            </Select>
            </View>
          </View>
          <View className={classNames(styles.flex, styles.w_full)} style={{marginTop:'0.5rem'}}>
            <Text
              className={classNames(
                styles.flex,
                styles.justify_end,
                styles.items_center,
                styles.pr
              )}
            >
              &emsp;&emsp;班次：
            </Text>
            <View className={classNames(styles.flex_1)}>
                <Radio.Group 
                  value={this.state.CSHIFT}
                  onChange={val => {
                    this.setState({ CSHIFT: val.target.value})
                  }}
                  >
                  
                  <Radio  value={'白班'}  >
                    白班
                  </Radio>
                  <Radio style={{marginLeft:'2rem'}} value={'晚班'} >
                    晚班
                  </Radio>
                </Radio.Group>
            </View>
          </View>
          <View className={classNames(styles.flex, styles.w_full)} style={{marginTop:'0.5rem'}}>
            <Text
              className={classNames(
                styles.flex,
                styles.justify_end,
                styles.items_center,
                styles.pr
              )}
            >
              &emsp;&emsp;&emsp;&emsp;&emsp;
            </Text>
            <View className={classNames(styles.flex_1)}>
                <Radio.Group 
                  value={this.state.GroupValue}
                  onChange={val => {
                    this.setState({ GroupValue: val.target.value})
                  }}
                  >
                  
                  <Radio  value={true}  >
                    上班
                  </Radio>
                  <Radio style={{marginLeft:'2rem'}} value={false} >
                    下班
                  </Radio>
                </Radio.Group>
            </View>
          </View>
       
        </View>
       
        <View
          className={classNames(
            styles.fixed,
            styles.flex,
            styles.w_full,
            styles.p_10px,
            styles.bottom_0
          )}
        >
         
          <Button
            type="primary"
            style={{ height: "40px",width:'100%',margin:'auto'  }}
            onClick={()=>this.save()}
          >
            打卡
          </Button>
        </View>
      </View>
    );
  }
}

///////////// 可以保持不变 必须//////////////////////
const pageViewComponent = createForm()(pageView);

export default connect((arg) => {
  return { ...arg };
})(pageViewComponent);
///////////// 可以保持不变 必须//////////////////////
