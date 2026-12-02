import React from "react";
import { connect } from "dva";
import { createForm } from "rc-form";

import {
  Button,
  Input,
  message,
  Divider,
  Select,
  InputNumber,
  Table,
} from "antd";
import { View, List, Card, Modal, SearchBar } from "antd-mobile";
import { RightOutlined } from "@ant-design/icons";
import * as plateErrordata from "../../../services/plateError";
import scanurl from "../../../assets/img/scan.png";
import mo_lot from "../../../assets/img/molot.png";
import Inherit from "../Inherit";
import moment from "moment";

var key = "1";

window.UpLoadBarCodeText = function(barcode) {
  //加载RN传过来的扫描数据
  if (window.callback != undefined) {
    // alert(barcode)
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

class PotionAdd extends Inherit {
  constructor(props) {
    super(props);

    this.state = {
      equipName: "", //设备名称
      inputValue1: "", //药水缸编号输入框
      poDatas1: [], //设备弹窗列表
      equip: "", //药水缸编号
      showSearch1: "", //是否显示设备弹窗
      molot: "", //流程卡号
      platecode: "", //PP条码
      CITEM_NAME: "", //物料名称
      CITEM_SPEC: "", //物料规格
      CITEM_NO: "", //物料编码
      inputValue: "",
      username: "",
      usercode: "",
      poDatas: [],
      showSearch: false, //是否显示弹窗
      ADD_NUMBER: "", //添加数量
      CUNIT: "L", //单位
    };
  }

  //接收服务中间件IP
  ReciveIp = (ip) => {
    global.constants.serverip = ip;
  };

  //DOM加载完成s
  componentDidMount() {
    this.initUser(this);
    this.ShowRightText("历史记录", "PressRight");
    if (localStorage.getItem("worksubmitexpires1") != null) {
      const expires = localStorage.getItem("worksubmitexpires1").split("|");
      if (new Date().getTime() - expires[2] > expires[3]) {
        this.setState({ usercode: "", username: "" });
      } else {
        this.setState({ usercode: expires[0], username: expires[1] }, () => {});
      }
    }

    //自动聚焦输入框
    // this.RequestFocus(() => {
    //     this.UserCodeInput.select();
    // })
  }
  PressRight = (url) => {
    this.goToSecondPage("历史记录", "/App/PlateError/PPRecord");
  };
  //调接口绑定
  CheckMaterial = () => {
    let platecode = this.state.platecode;
    if (this.state.platecode.includes("#")) {
      platecode = this.state.platecode.replace(/#/g, ".");
    }
    if (this.state.platecode.includes(";")) {
      platecode = this.state.platecode.replace(/;/g, ".");
    }
    if (this.state.platecode.includes("--")) {
      platecode = this.state.platecode.replace(/--/g, "*");
    }
    if (this.state.usercode == "") {
      message.error("请输入员工账号");
      return;
    }
    if (this.state.equip == "") {
      message.error("请输入药水缸编号");
      return;
    }
    if (this.state.platecode == "") {
      message.error("请输入药水条码");
      return;
    }
    if (this.state.ADD_NUMBER == "") {
      message.error("请输入药水添加数量");
      return;
    }
    let params = {
      type: "YS",
      wcNo: this.state.equip, //药水缸
      location: "11",
      barcode: platecode,
      userno: this.state.usercode,
      unit: this.state.CUNIT,
      qty: this.state.ADD_NUMBER,
    };
    plateErrordata.AddMaterialBindingNew(params).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        message.success({
          content: "药水添加成功",
          style: {
            marginTop: "20vh",
          },
        });
        this.setState({
          platecode: "",
          ADD_NUMBER: "",
          CITEM_NAME: "",
          CITEM_NO: "",
          CITEM_SPEC: "",
        });
        this.PlateCodeInput.select();
      } else {
        message.error({
          content: res.Content,
          style: {
            marginTop: "20vh",
          },
        });
      }
    });
  };
  AddRecord = (itemId) => {
    let json = {
      wo: this.state.molot,
      type: "PP",
      barcode: this.state.platecode,
      userno: this.state.usercode,
      result: "NG",
      itemId: itemId,
    };
    plateErrordata.AddRecord(json).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        message.success({
          content: "物料绑定成功",
          style: {
            marginTop: "20vh",
          },
        });
      }
    });
  };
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
    if (key == "1") {
      if (this.state.usercode == "") {
        message.error({
          content: "请输入员工账号",
          style: {
            marginTop: "20vh",
          },
        });
        this.setState({ equip: "" });
        this.UserCodeInput.select();
        return;
      }
      this.setState({ equip: barcode }, () => {
        this.GetMtByNo(1);
      });
    } else if (key == "2") {
      this.setState({ platecode: barcode }, () => {
        this.GetBarcodeInfo();
      });
      //   }
    } else if (key == "3") {
      this.setState({ usercode: barcode }, () => {
        plateErrordata.GetEmpolyInfo(this.state.usercode).then((res) => {
          if (res == undefined) return;
          if (res.Success) {
            this.setState({ username: res.data[0].Name }, () => {
              localStorage.setItem(
                "worksubmitexpires1",
                `${this.state.usercode}|${
                  res.data[0].Name
                }|${new Date().getTime()}|${2 * 60 * 60 * 1000}`
              );
            });
          } else {
            this.setState({ username: "", usercode: "" });
            this.UserCodeInput.select();
          }
        });
      });
    }
  };
  //流程卡号输入框值改变
  handleMoLotChange = (e) => {
    this.setState({ molot: e.target.value });
  };
  //PP条码输入框回车
  handlePlateEnter = (e) => {
    if (this.state.usercode == "") {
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
    if (e.target.value == "") {
      message.error("药水条码不能为空");
    } else {
      this.GetBarcodeInfo();
    }
  };
  //通过二维码查找物料信息
  GetBarcodeInfo = () => {
    let platecode = this.state.platecode;
    if (this.state.platecode.includes("#")) {
      platecode = this.state.platecode.replace(/#/g, ".");
    }
    if (this.state.platecode.includes(";")) {
      platecode = this.state.platecode.replace(/;/g, ".");
    }
    if (this.state.platecode.includes("--")) {
      platecode = this.state.platecode.replace(/--/g, "*");
    }
    plateErrordata.GetBarcodeInfo(this.state.platecode).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        this.setState({
          CITEM_NAME: res.data.CITEM_NAME,
          CITEM_SPEC: res.data.CITEM_SPEC,
          CITEM_NO: res.data.CITEM_NO,
        });
      } else {
        message.error({
          content: res.Content,
          style: {
            marginTop: "20vh",
          },
        });
      }
    });
  };
  //PP条码输入框值改变
  handlePlateChange = (e) => {
    this.setState({ platecode: e.target.value });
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
  //校验员工账号并返回员工名称
  GetEmpolyInfo = () => {
    plateErrordata.GetEmpolyInfo(this.state.usercode).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        localStorage.setItem(
          "worksubmitexpires1",
          `${this.state.usercode}|${
            res.data[0].Name
          }|${new Date().getTime()}|${2 * 60 * 60 * 1000}`
        );
        this.setState({ username: res.data[0].Name });
      } else {
        this.setState({ username: "", usercode: "" });
        this.UserCodeInput.select();
      }
    });
  };
  //员工账号输入框值改变
  handleUserChange = (e) => {
    console.log("员工账号", e);
    this.setState({ usercode: e.target.value });
  };
  //工单弹窗
  changepiker = () => {
    if (this.state.usercode == "") {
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

    this.setState({ showSearch: true }, () => {
      this.GetLikeData();
    });
  };
  //选择工单
  onSelectPO = (item) => {
    if (this.state.usercode == "") {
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
    // console.log(item);
    this.setState({ molot: item.CORDER_NO, showSearch: false }, () => {
      // this.GetInfoByNo()
    });
  };
  //关闭弹窗
  closeSearch = () => {
    this.setState({ showSearch: false });
  };
  //模糊搜索获取工单数据
  GetLikeData = () => {
    plateErrordata.GetMoByWc(this.state.inputValue).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        this.setState({ poDatas: res.data });
      }
    });
  };
  //搜索框输入
  onChangeSearchTxt = (value) => {
    this.setState({ inputValue: value });
  };
  //取消搜索
  clear = () => {
    this.setState({ inputValue: "" });
  };
  //弹窗内部搜索
  searchPO = (value) => {
    this.GetLikeData();
  };
  //设备编号输入框回车
  handleEquipEnter = (e) => {
    if (this.state.usercode == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    if (e.target.value == "") {
      message.error({
        content: "药水缸编号不能为空",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    } else {
      this.LocaInput.select();
    }
  };
  //设备编号输入框值改变
  handleEquipChange = (e) => {
    if (this.state.usercode == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    this.setState({ equip: e.target.value });
  };
  //设备弹窗
  changepiker1 = () => {
    if (this.state.usercode == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    this.setState({ showSearch1: true }, () => {
      this.GetWcDatas();
    });
  };
  //药水缸弹窗
  changepiker = () => {
    if (this.state.username == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      this.setState({ potion: "" });
      this.UserCodeInput.select();
      return;
    }
    this.setState({ showSearch: true, orderArr: [] }, () => {
      this.GetMtLikeData();
    });
  };
  //关闭弹窗
  closeSearch1 = () => {
    this.setState({ showSearch1: false });
  };
  //选择设备
  onSelectPO1 = (item) => {
    if (this.state.usercode == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    this.setState({
      equip: item.CMEDICINE_TANK_NO,
      equipName: item.CMEDICINE_TANK_NAME,
      showSearch1: false,
    });
  };
  //模糊搜索获取药水缸数据
  GetWcDatas = () => {
    plateErrordata.GetMtLikeData(this.state.equip, 1000).then((res) => {
      this.setState({ spinning: false });
      if (res == undefined) return;
      if (res.Success) {
        this.setState({ poDatas1: res.data });
      } else {
        this.PotionInput.select();
      }
    });
  };
  //模糊搜索获取药水缸数据
  GetWcDatas1 = () => {
    plateErrordata.GetMtLikeData(this.state.inputValue1, 1000).then((res) => {
      this.setState({ spinning: false });
      if (res == undefined) return;
      if (res.Success) {
        this.setState({ poDatas1: res.data });
      } else {
        this.PotionInput.select();
      }
    });
  };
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
    this.GetWcDatas1();
  };
  selectAfter = () => {
    return (
      <Select
        defaultValue="L"
        style={{ width: 70 }}
        onChange={(e) => {
          //   console.log(e);
          this.onChange1(e, "CUNIT");
        }}
      >
        <Option value="L">L</Option>
        <Option value="KG">KG</Option>
        <Option value="ml">ml</Option>
        <Option value="g">g</Option>
      </Select>
    );
  };
  onChange1 = (e, type) => {
    let text = e?.target ? e.target.value : e;
    this.setState(
      (prevState) => ({
        [type]: text, // 更新 CAPPLICANT_TIME
      }),
      () => {}
    );
  };
  //药水缸输入框回车
  handlePotionEnter = (e) => {
    if (this.state.username == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      this.setState({ potion: "" });
      this.UserCodeInput.select();
      return;
    }
    if (this.state.potion == "") {
      message.error({
        content: "请输入药水缸",
        style: {
          marginTop: "20vh",
        },
      });
      this.PotionInput.select();
      return;
    }
    this.GetMtByNo(1);
  };
  GetMtByNo(num) {
    plateErrordata.GetMtByNo(this.state.equip).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        this.setState({
          equipName: res.data[0].CMEDICINE_TANK_NAME,
        });
      } else {
        this.PotionInput.select();
      }
    });
  }
  render() {
    return (
      <div>
        <Card style={{ height: window.screen.height }}>
          <Card.Body>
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
                  // disabled
                  style={{ width: "45%" }}
                  value={this.state.usercode}
                  ref={(ref) => (this.UserCodeInput = ref)}
                  placeholder="员工账号"
                  onBlur={(e) => this.handleUserEnter(e)}
                  onPressEnter={(e) => this.handleUserEnter(e)}
                  onChange={(event) => this.handleUserChange(event)}
                  allowClear
                  id={"UserCodeInput"}
                  suffix={
                    <img
                      src={scanurl}
                      width="25"
                      height="25"
                      onClick={() => {
                        this.onscan("3");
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
                <View style={{ width: "35%", fontSize: 18 }}>药缸编号：</View>
                <Input
                  // disabled
                  style={{ width: "65%" }}
                  value={this.state.equip}
                  ref={(ref) => (this.EquipInput = ref)}
                  placeholder="药缸编号"
                  onBlur={(e) => this.handlePotionEnter(e)}
                  onPressEnter={(e) => this.handlePotionEnter(e)}
                  onChange={(event) => this.handleEquipChange(event)}
                  allowClear
                  id={"EquipInput"}
                  addonBefore={<RightOutlined onClick={this.changepiker1} />}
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
              </View>
            </div>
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
                <View style={{ width: "35%", fontSize: 18 }}>药缸名称：</View>
                <View style={{ width: "65%", fontSize: 18 }}>
                  {this.state.equipName}
                </View>
              </View>
            </div>
            <div>
              <View
                style={{
                  width: "100%",
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "center",
                  paddingTop: 10,
                }}
              >
                <View style={{ width: "35%", fontSize: 18 }}>药水条码：</View>
                <Input
                  // disabled
                  style={{ width: "65%" }}
                  value={this.state.platecode}
                  ref={(ref) => (this.PlateCodeInput = ref)}
                  placeholder="药水条码"
                  onBlur={(e) => this.handlePlateEnter(e)}
                  onPressEnter={(e) => this.handlePlateEnter(e)}
                  onChange={(event) => this.handlePlateChange(event)}
                  allowClear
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
                />
              </View>
            </div>
            <Divider style={{ borderBottom: "1px solid #000000" }} />
            <Card.Body>
              <div style={{ textAlign: "left", fontSize: 18 }}>
                物料名称：{this.state.CITEM_NAME}
              </div>
              <div style={{ textAlign: "left", fontSize: 18 }}>
                物料规格：{this.state.CITEM_SPEC}
              </div>
              <div style={{ textAlign: "left", fontSize: 18 }}>
                物料编码：{this.state.CITEM_NO}
              </div>
              <div style={{ textAlign: "left", fontSize: 18, display: "flex" }}>
                <View style={{ width: "35%", fontSize: 18 }}>添加数量：</View>
                <InputNumber
                  style={{ width: "65%" }}
                  value={this.state.ADD_NUMBER}
                  addonAfter={this.selectAfter()}
                  onChange={(e) => {
                    this.onChange1(e, "ADD_NUMBER");
                  }}
                />
              </div>
            </Card.Body>
          </Card.Body>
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
              onClick={this.CheckMaterial}
            >
              {"添加"}
            </Button>
          </div>
        </Card>

        <Modal
          style={{ height: "85%" }}
          popup
          visible={this.state.showSearch}
          animationType="slide-up"
        >
          <SearchBar
            value={this.state.inputValue}
            placeholder="搜索工单或产品"
            onSubmit={(value) => this.searchPO(value)}
            onClear={this.clear}
            onCancel={this.clear}
            onChange={this.onChangeSearchTxt}
            ref={(ref) => (this.autoFocusInst = ref)}
          />
          <div style={{ height: "80%", overflow: "scroll" }}>
            {this.state.poDatas.length > 0 &&
              this.state.poDatas.map((item) => {
                return (
                  <div onClick={() => this.onSelectPO(item)} key={item.CID}>
                    <Card>
                      <Card.Header title="工单-产品" thumb={mo_lot} />
                      <Card.Body>
                        <div style={{ textAlign: "left" }}>
                          工单：{item.CORDER_NO}
                        </div>
                        <div style={{ textAlign: "left" }}>
                          产品：{item.CITEM_NO}
                        </div>
                        {/* <div style={{textAlign:'left'}}>流程卡号：{item.CLOT}</div> */}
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
            onClick={this.closeSearch}
          >
            关 闭
          </Button>
        </Modal>
        {/* 药水缸列表弹窗 */}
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
                  <div onClick={() => this.onSelectPO1(item)} key={item.CID}>
                    <Card>
                      <Card.Header title="药水缸" thumb={mo_lot} />
                      <Card.Body>
                        <div style={{ textAlign: "left" }}>
                          药水缸编号：{item.CMEDICINE_TANK_NO}
                        </div>
                        <div style={{ textAlign: "left" }}>
                          药水缸名称：{item.CMEDICINE_TANK_NAME}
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
      </div>
    );
  }
}

const PotionAddCom = createForm()(PotionAdd);
export default connect((arg) => {
  return { ...arg };
})(PotionAddCom);
