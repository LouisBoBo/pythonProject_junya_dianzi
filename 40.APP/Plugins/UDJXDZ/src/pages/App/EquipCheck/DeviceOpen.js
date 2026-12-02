import React from "react";
import { connect } from "dva";
import { createForm } from "rc-form";

import {
  Button,
  Input,
  message,
  Divider,
  Select,
  Tooltip,
  InputNumber,
} from "antd";
import { View, List, Card, Modal, SearchBar } from "antd-mobile";
import { RightOutlined } from "@ant-design/icons";
import * as worksubmit from "../../../services/worksubmit";
import * as equipcheckdata from "../../../services/equipcheckdata";
import scanurl from "../../../assets/img/scan.png";
import mo_lot from "../../../assets/img/molot.png";
import Inherit from "../Inherit";
import moment from "moment";

var key = "1";

window.UpLoadBarCodeText = function(barcode) {
  //加载RN传过来的扫描数据
  if (window.callback != undefined) {
    window.callback.UpLoadBarCodeText(barcode);
  }
};
window.ReciveIp = function(ip) {
  //加载RN传过来的用户数据
  if (window.callback != undefined) {
    window.callback.ReciveIp(ip);
  }
};
window.Readinfor = function(information) {
  //加载RN传过来的用户信息
  if (window.callback != undefined) {
    window.callback.Readinfor(information);
  }
};
window.PressRight = function(url) {
  //历史记录
  if (window.callback != undefined) {
    window.callback.PressRight(url);
  }
};

window.Refresh = function() {
  //刷新页面
  if (window.callback != undefined) {
    window.callback.Refresh();
  }
};

class DeviceOpen extends Inherit {
  constructor(props) {
    super(props);

    this.state = {
      usercode: "", //员工编号
      username: "", //员工名称
      equipcode: "", //设备编号
      equipname: "", //设备名称
      showSearch1: false, //设备弹窗
      poDatas1: [], //设备数据
      inputValue1: "", //弹窗搜索
      CIS_FINISH: "N", //控制是开工还是完工
      inputValue: "", //弹窗搜索
      poDatas: [], //弹窗列表
      CWC_ID: "", //设备id
      CIS_AUTO_GET_NUMBER: "N", //是否自动获取数量（如果为Y，则报工数量=工单数量-已报数量）
      CIS_LOCK_NUMBER: "N", //是否锁定数量（如果为Y，则报工数量文本框设为只读）
      CIS_CONTROL_NUMBER: "N", //是否管控数量（如果为Y，则报工数量不能大于工单数量-已报数量）
      display: true,
      unit: "", //报工单位
      times: null,
      QTYList: [],
      tempseq: true,
      tempseqmsg: "",
    };
  }

  //接收服务中间件IP
  ReciveIp = (ip) => {
    global.constants.serverip = ip;
  };

  //DOM加载完成s
  componentDidMount() {
    this.initUser(this);
    //自动聚焦输入框
    this.RequestFocus(() => {
      this.UserCodeInput.select();
    });
    if (localStorage.getItem("worksubmitexpires") != null) {
      const expires = localStorage.getItem("worksubmitexpires").split("|");
      if (new Date().getTime() - expires[2] > expires[3]) {
        this.setState({ usercode: "", username: "" });
      } else {
        this.setState({ usercode: expires[0], username: expires[1] }, () => {});
      }
    }
    if (localStorage.getItem("worksubmitunit") != null) {
      this.setState({ unit: localStorage.getItem("worksubmitunit") });
    } else {
      this.setState({ unit: "PNL" });
    }
    let docmHeight = document.documentElement.clientHeight; //默认屏幕高度
    // window.onresize监听页面高度的变化
    window.onresize = () => {
      let showHeight = document.documentElement.clientHeight; //实时屏幕高度
      if (docmHeight > showHeight) {
        this.setState({ display: false });
      } else {
        this.setState({ display: true });
      }
    };
  }
  //员工账号输入框值改变
  handleUserChange = (e) => {
    // console.log('员工账号',e);
    this.setState({ usercode: e.target.value });
  };
  //校验员工账号并返回员工名称
  GetEmpolyInfo() {
    worksubmit.GetEmpolyInfo(this.state.usercode).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        localStorage.setItem(
          "worksubmitexpires",
          `${this.state.usercode}|${
            res.data[0].Name
          }|${new Date().getTime()}|${2 * 60 * 60 * 1000}`
        );
        this.setState({ username: res.data[0].Name });
        this.EquipCodeInput.select();
      } else {
        this.UserCodeInput.select();
      }
    });
  }
  //检测模板顺序（模板是否可进行报工）
  CheckInfo() {
    worksubmit
      .CheckInfo(
        this.state.modal.split(";")[0],
        this.state.wipcode,
        this.state.CITEM_NO,
        this.state.process.split(";")[0],
        this.state.equipcode
      )
      .then((res) => {
        if (res == undefined) return;
        if (!res.Success) {
          // console.log(res);
          this.setState({ tempseq: false, tempseqmsg: res.msg });
        } else {
          this.setState({ tempseq: true, tempseqmsg: "" });
        }
      });
  }
  //刷新数据
  Refresh() {
    this.setState({
      CMO_LOT: "",
      classes: "", //产品层次
      wipcode: "", //工单编号
      modal: "", //模板
      CITEM_NO: "", //产品型号
      CPLAN_QTY: "", //工单数量
      CFINISH_QTY: "", //已报数量
      BOARD_TYPE: "",
      process: "", //工序
      worknum: 0,
    });
  }
  //扫描二维码，通过APP壳调用摄像头
  onscan = (index) => {
    if (index == "1") {
      key = "1";
    } else if (index == "2") {
      key = "2";
    } else if (index == "3") {
      key = "3";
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
  UpLoadBarCodeText = (barcode) => {
    // alert(barcode)
    if (key == "1") {
      this.setState({ usercode: barcode }, () => {
        this.GetEmpolyInfo();
      });
    } else if (key == "2") {
      if (this.state.username == "") {
        message.error({
          content: "请输入员工账号",
          style: {
            marginTop: "20vh",
          },
        });
        this.setState({ equipcode: "" });
        this.UserCodeInput.select();
        return;
      }
      this.setState({ equipcode: barcode }, () => {});
    } else if (key == "3") {
      if (this.state.username == "") {
        message.error({
          content: "请输入员工账号",
          style: {
            marginTop: "20vh",
          },
        });
        this.setState({ equipcode: "" });
        this.UserCodeInput.select();
        return;
      }
      if (this.state.equipname == "") {
        message.error({
          content: "设备名称不能为空",
          style: {
            marginTop: "20vh",
          },
        });
        this.EquipCodeInput.select();
        return;
      }

      let str = barcode;
      if (barcode.slice(-2) == "-A" || barcode.slice(-2) == "-B") {
        str = barcode.slice(0, -2);
      }

      this.setState({ wipcode: str }, () => {});
    }
  };
  //员工账号输入框回车
  handleUserEnter = (e) => {
    if (this.state.usercode == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }

    this.GetEmpolyInfo();
  };
  //员工账号输入框值改变
  handleUesrChange = (e) => {
    // console.log('员工账号',e);
    this.setState({ usercode: e.target.value });
  };
  //设备编码输入框回车
  handleEquipEnter = (e) => {
    if (this.state.username == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      this.setState({ equipcode: "" });
      this.UserCodeInput.select();
      return;
    }
    if (this.state.equipcode == "") {
      message.error({
        content: "请输入设备编码",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
  };
  //设备编码输入框值改变
  handleEquipChange = (e) => {
    this.setState({ equipcode: e.target.value });
  };
  //模糊搜索获取设备数据
  GetQmMachineList() {
    worksubmit.GetQmMachineList(this.state.inputValue1, 20).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        this.setState({ poDatas1: res.data });
      }
    });
  }
  //搜索框输入
  onChangeSearchTxt1 = (value) => {
    this.setState({ inputValue1: value });
  };
  //取消搜索
  clear1 = () => {
    this.setState({ inputValue1: "" });
  };
  //弹窗内部搜索
  searchPO1 = (value) => {
    this.GetQmMachineList();
  };
  //关闭弹窗
  closeSearch1 = () => {
    this.setState({ showSearch1: false });
  };
  //选择设备
  onSelectPO1 = (item) => {
    this.setState({
      equipcode: item.CWC_NO,
      equipname: item.CWC_NAME,
      showSearch1: false,
    });
  };
  //设备弹窗
  changepiker1 = () => {
    if (this.state.username == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      this.setState({ equipcode: "" });
      this.UserCodeInput.select();
      return;
    }
    this.setState({ showSearch1: true }, () => {
      this.GetQmMachineList();
    });
  };
  //开工/完工
  confirm = () => {
    if (this.state.username == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      this.setState({ equipcode: "" });
      this.UserCodeInput.select();
      return;
    }
    if (this.state.equipname == "") {
      message.error({
        content: "设备名称不能为空",
        style: {
          marginTop: "20vh",
        },
      });
      this.EquipCodeInput.select();
      return;
    }
    equipcheckdata
      .StartDevice({ CDEVICE_NO: this.state.equipcode })
      .then((res) => {
        if (res == undefined) return;
        if (res.Success) {
          message.success(this.state.equipname + "开线成功!");
          this.setState({ equipcode: "", equipname: "" });
        }
      });
  };

  render() {
    return (
      <div style={{ height: "100%" }}>
        <Card style={{ height: "90vh" }}>
          <Card.Body style={{ height: "90vh", overflow: "scroll" }}>
            <div>
              <View
                style={{
                  width: "100%",
                  display: "flex",
                  alignItems: "center",
                  paddingTop: 5,
                }}
              >
                <View style={{ width: "35%", fontSize: 18 }}>员工账号：</View>
                <Input
                  style={{ width: "45%" }}
                  value={this.state.usercode}
                  ref={(ref) => (this.UserCodeInput = ref)}
                  placeholder="员工账号"
                  onBlur={(e) => this.handleUserEnter(e)}
                  onPressEnter={(e) => this.handleUserEnter(e)}
                  onChange={(event) => this.handleUserChange(event)}
                  allowClear
                  id={"UserCodeInput"}
                  addonAfter={
                    <img
                      src={scanurl}
                      width="25"
                      height="25"
                      onClick={() => {
                        this.onscan("1");
                      }}
                    />
                  }
                />
                &nbsp;&nbsp;&nbsp;&nbsp;
                <span style={{ lineHeight: "35px", flex: "0 0 auto" }}>
                  {this.state.username}
                </span>
              </View>
            </div>
            <Divider style={{ borderBottom: "1px solid #000000" }} />

            <div>
              <View
                style={{
                  width: "100%",
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "center",
                  paddingTop: 5,
                }}
              >
                <View style={{ width: "35%", fontSize: 18 }}>设备编码：</View>
                <Input
                  style={{ width: "65%" }}
                  value={this.state.equipcode}
                  ref={(ref) => (this.EquipCodeInput = ref)}
                  placeholder="设备编码"
                  onPressEnter={(e) => this.handleEquipEnter(e)}
                  onChange={(event) => this.handleEquipChange(event)}
                  allowClear
                  id={"UserCodeInput"}
                  addonAfter={
                    <img
                      src={scanurl}
                      width="25"
                      height="25"
                      onClick={() => {
                        this.onscan("2");
                      }}
                    />
                  }
                  addonBefore={<RightOutlined onClick={this.changepiker1} />}
                />
              </View>

              <View
                style={{
                  width: "100%",
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "left",
                  paddingTop: 10,
                }}
              >
                <View style={{ width: "35%", fontSize: 18 }}>设备名称：</View>
                <View style={{ fontSize: 18, color: "#669999" }}>
                  {this.state.equipname}
                </View>
              </View>
            </div>
            <Divider style={{ borderBottom: "1px solid #000000" }} />
          </Card.Body>
        </Card>
        <Modal
          style={{ height: "85%" }}
          popup
          visible={this.state.showSearch1}
          animationType="slide-up"
        >
          <SearchBar
            value={this.state.inputValue1}
            placeholder="搜索设备"
            onSubmit={(value) => this.searchPO1(value)}
            onClear={this.clear1}
            onCancel={this.clear1}
            onChange={this.onChangeSearchTxt1}
            ref={(ref) => (this.autoFocusInst = ref)}
          />
          <div style={{ height: "80%", overflow: "scroll" }}>
            {this.state.poDatas1.length > 0 &&
              this.state.poDatas1.map((item) => {
                return (
                  <div onClick={() => this.onSelectPO1(item)}>
                    <Card>
                      <Card.Header title="设备" thumb={mo_lot} />
                      <Card.Body>
                        <div style={{ textAlign: "left" }}>
                          设备编号：{item.CWC_NO}
                        </div>
                        <div style={{ textAlign: "left" }}>
                          设备名称：{item.CWC_NAME}
                        </div>
                      </Card.Body>
                    </Card>
                  </div>
                );
              })}
          </div>
          <Button
            type="ghost"
            style={{ width: "100%", height: "15%" }}
            inline
            size={"small"}
            className="am-button-borderfix"
            onClick={this.closeSearch1}
          >
            关 闭
          </Button>
        </Modal>

        {this.state.display ? (
          <div
            style={{
              position: "fixed",
              bottom: "0",
              width: "100%",
              height: "5vh",
            }}
          >
            <Button
              type="primary"
              style={{ height: "5vh" }}
              block
              onClick={this.confirm}
            >
              开线
            </Button>
          </div>
        ) : (
          ""
        )}
      </div>
    );
  }
}

const DeviceOpenCom = createForm()(DeviceOpen);

export default connect((arg) => {
  return { ...arg };
})(DeviceOpenCom);
