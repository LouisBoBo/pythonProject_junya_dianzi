import React from "react";
import { connect } from "dva";
import { createForm } from "rc-form";

import {
  Button,
  Input,
  message,
  notification,
  Select,
  Tooltip,
  InputNumber,
} from "antd";
import {
  View,
  List,
  Card,
  Modal,
  SearchBar,
  Checkbox,
  Modal as Modal1,
} from "antd-mobile";
import { RightOutlined } from "@ant-design/icons";
import * as Batchws from "../../../services/batchws";
import * as worksubmit from "../../../services/worksubmit";
import scanurl from "../../../assets/img/scan.png";
import mo_lot from "../../../assets/img/molot.png";
import Inherit from "../Inherit";
const CheckboxItem = Checkbox.CheckboxItem;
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

const Alert = Modal.alert;

class BatchWS extends Inherit {
  constructor(props) {
    super(props);

    this.state = {
      BOARD_TYPE: "", //板类型
      usercode: "", //员工编号
      username: "", //员工名称
      equipcode: "", //设备编号
      equipname: "", //设备名称
      worknum: 0, //报工数量
      wipcode: "", //工单编号
      optionList: [], //工序选项
      modalList: [], //模板选项
      showSearch1: false, //设备弹窗
      poDatas1: [], //设备数据
      inputValue1: "", //弹窗搜索
      modal: "", //模板
      CMO_LOT: "", //流程卡号
      CITEM_NO: "", //产品型号
      CPROCESS_NAME: "", //当前工序
      CPLAN_QTY: "", //工单数量
      CFINISH_QTY: "", //已报数量
      process: "", //工序
      classes: "", //层级
      showSearch: false, //控制工单弹窗
      CIS_FINISH: "开工", //控制是开工还是完工
      inputValue: "", //弹窗搜索
      poDatas: [], //弹窗列表
      CWC_ID: "", //设备id
      CIS_AUTO_GET_NUMBER: "N", //是否自动获取数量（如果为Y，则报工数量=工单数量-已报数量）
      CIS_LOCK_NUMBER: "N", //是否锁定数量（如果为Y，则报工数量文本框设为只读）
      CIS_CONTROL_NUMBER: "N", //是否管控数量（如果为Y，则报工数量不能大于工单数量-已报数量）
      display: true,
      unit: "", //报工单位
      times: null,
      orderList: [], //进行报工的工单
      orderArr: [], //弹窗选择的工单
      allbool: false, //判断是否已经进行全选
      CheckMarkFlag: false, //工单是否要检查涂Mark点
      GetMoIsCheckOspc: false, //获取工单是否要求在OSP C线报工
      IS_CHECK_MARK: null, //是否需要涂Mark点，1:需要，2：不需要
    };
  }

  //接收服务中间件IP
  ReciveIp = (ip) => {
    global.constants.serverip = ip;
  };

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
      this.setState({ equipcode: barcode }, () => {
        this.GetProcessByWc();
      });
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
      if (this.state.equipcode == "") {
        message.error({
          content: "请输入设备编号",
          style: {
            marginTop: "20vh",
          },
        });
        this.EquipCodeInput.select();
        return;
      }

      if (this.state.process == "") {
        message.error({
          content: "请选择工序",
          style: {
            marginTop: "20vh",
          },
        });
        return;
      }
      // if (this.state.modal == '') {
      //     message.error({
      //         content: '请选择模板',
      //         style: {
      //             marginTop: '20vh'
      //         }
      //     })
      //     return
      // }

      let str = barcode;
      if (barcode.slice(-2) == "-A" || barcode.slice(-2) == "-B") {
        str = barcode.slice(0, -2);
      }

      if (
        this.state.orderList.length > 0 &&
        this.state.orderList.findIndex((v) => v.CORDER_NO == str) != -1
      ) {
        message.error({
          content: `工单${str}已存在,请不要重复扫描`,
          style: {
            marginTop: "20vh",
          },
        });
        this.setState({ wipcode: "" });
        return;
      }
      this.setState({ wipcode: str }, () => {
        this.GetDatasByOrderNo(1);
      });
    }
  };

  //DOM加载完成s
  componentDidMount() {
    this.initUser(this);
    this.ShowRightText("历史记录", "PressRight");

    //自动聚焦输入框
    this.RequestFocus(() => {
      this.UserCodeInput.select();
    });
    if (localStorage.getItem("BatchWSexpires1") != null) {
      const expires = localStorage.getItem("BatchWSexpires1").split("|");
      if (new Date().getTime() - expires[2] > expires[3]) {
        this.setState({ usercode: "", username: "" });
      } else {
        console.log("111", expires);
        this.setState({ usercode: expires[0], username: expires[1] }, () => {});
      }
    }
    let docmHeight = document.documentElement.clientHeight; //默认屏幕高度
    window.onresize = () => {
      let showHeight = document.documentElement.clientHeight; //实时屏幕高度
      if (docmHeight > showHeight) {
        this.setState({ display: false });
      } else {
        this.setState({ display: true });
      }
    };
  }

  PressRight(url) {
    this.goToSecondPage("历史记录", "/App/WorkSubmit/WorkSubmitRecord");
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
      process: "", //工序
      orderList: [], //进行报工的工单
      orderArr: [], //弹窗选择的工单
    });
  }

  //校验员工账号并返回员工名称
  GetEmpolyInfo() {
    Batchws.GetEmpolyInfo(this.state.usercode).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        localStorage.setItem(
          "BatchWSexpires1",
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
  handleUserChange = (e) => {
    console.log("员工账号", e);
    this.setState({ usercode: e.target.value });
  };

  //通过设备编号获取设备名称
  GetProcessByWc() {
    Batchws.GetProcessByWc(this.state.equipcode).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        this.setState({
          equipname: res.data.CWC_NAME,
          CWC_ID: res.data.CID,
          modal:
            res.data.CTEMPLATE_LIST.length == 1
              ? res.data.CTEMPLATE_LIST[0].CID
              : "",
          modalList: res.data.CTEMPLATE_LIST,
          optionList: res.data.CPROCESS_LIST,
          process:
            res.data.CPROCESS_LIST.length == 1
              ? res.data.CPROCESS_LIST[0].CID
              : "",
        });
        //FQC车间设备报工时需要检查是否涂Mark点
        if (res.data.CNAME_PATH.includes("FQC")) {
          this.setState({ CheckMarkFlag: true });
          //   console.log("FQC车间", this.state.CheckMarkFlag);
        } else {
          this.setState({ CheckMarkFlag: false });
          //   console.log("非FQC车间", this.state.CheckMarkFlag);
        }
        //获取工单是否要求在OSP C线报工
        if (res.data.CWC_NO.includes("OSP")) {
          this.setState({ GetMoIsCheckOspc: true });
          //   console.log("OSP线", this.state.GetMoIsCheckOspc);
        } else {
          this.setState({ GetMoIsCheckOspc: false });
          //   console.log("非OSP线", this.state.GetMoIsCheckOspc);
        }
        // this.WipCodeInput.select()
      } else {
        this.setState({ equipcode: "", equipname: "" });
        this.EquipCodeInput.select();
      }
    });
  }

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
    this.GetProcessByWc();
  };

  //设备编码输入框值改变
  handleEquipChange = (e) => {
    this.setState({ equipcode: e.target.value });
  };

  //选择模板
  modalChange = (value) => {
    this.setState({
      modal: value,
    });
  };

  //选择工序
  processChange = (value) => {
    this.setState({ process: value });
  };
  //模糊搜索获取工单数据
  GetLikeData() {
    Batchws.GetMoByProcessId(this.state.process, this.state.inputValue).then(
      (res) => {
        if (res == undefined) return;
        if (res.Success) {
          let arr = [];
          if (res.data.length > 0) {
            res.data.forEach((item) => {
              arr.push({ ...item, checked: false });
            });
          }
          console.log(arr);
          this.setState({ poDatas: arr, allbool: false });
        }
      }
    );
  }

  //工单编号输入框回车
  handleWipEnter = (e) => {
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
        content: "请输入设备编号",
        style: {
          marginTop: "20vh",
        },
      });
      this.EquipCodeInput.select();
      return;
    }
    if (this.state.process == "") {
      message.error({
        content: "请选择工序",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    // if (this.state.modal == '') {
    //     message.error({
    //         content: '请选择模板',
    //         style: {
    //             marginTop: '20vh'
    //         }
    //     })
    //     return
    // }
    if (this.state.wipcode == "") {
      message.error({
        content: "请输入工单号",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }

    let str = this.state.wipcode;
    if (
      this.state.wipcode.slice(-2) == "-A" ||
      this.state.wipcode.slice(-2) == "-B"
    ) {
      str = this.state.wipcode.slice(0, -2);
    }
    this.setState({ wipcode: str });

    if (
      this.state.orderList.length > 0 &&
      this.state.orderList.findIndex((v) => v.CORDER_NO == str) != -1
    ) {
      message.error({
        content: `工单${str}已存在,请不要重复扫描`,
        style: {
          marginTop: "20vh",
        },
      });
      this.setState({ wipcode: "" });
      return;
    }

    this.GetDatasByOrderNo(1);
  };

  //工单编号输入框值改变
  handleWipChange = (e) => {
    this.setState({ wipcode: e.target.value });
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
    this.setState({ equipcode: item.CWC_NO, showSearch1: false }, () => {
      this.GetProcessByWc();
    });
    // this.WipCodeInput.select()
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
  //工单弹窗
  changepiker = () => {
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
        content: "请输入设备编号",
        style: {
          marginTop: "20vh",
        },
      });
      this.EquipCodeInput.select();
      return;
    }
    // if (this.state.modal == '') {
    //     message.error({
    //         content: '请选择模板',
    //         style: {
    //             marginTop: '20vh'
    //         }
    //     })
    //     return
    // }
    if (this.state.process == "") {
      message.error({
        content: "请选择工序",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    this.setState({ showSearch: true, orderArr: [] }, () => {
      this.GetLikeData();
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
    this.setState({ orderArr: [], poDatas: [] });
    this.GetLikeData();
  };
  //关闭弹窗
  closeSearch = () => {
    this.setState({ showSearch: false });
  };
  //选择工单
  onSelectPO = (e, item) => {
    console.log(e, item);
    let arr = this.state.orderArr;
    if (e.target.checked) {
      item.checked = true;
      arr.push(item);
    } else {
      item.checked = false;
      arr.splice(arr.findIndex((v) => v.CORDER_NO == item.CORDER_NO), 1);
    }

    this.setState({ orderArr: arr });
  };

  OK = () => {
    let arr = [];
    if (this.state.orderList.length > 0) {
      if (this.state.orderArr.length > 0) {
        this.state.orderArr.forEach((item) => {
          if (
            this.state.orderList.findIndex(
              (v) => v.CORDER_NO == item.CMO_LOT
            ) != -1
          ) {
            arr.push(item);
          }
        });
      }
    }

    if (arr.length > 0) {
      Alert(
        "已存在工单",
        <div style={{ height: "300px", overflow: "scroll" }}>
          <div style={{ color: "red" }}>所选工单已存在,不能重复选择</div>
          <div style={{ textAlign: "left" }}>重复选择的工单：</div>
          <div
            style={{
              display: "flex",
              justifyContent: "left",
              flexWrap: "wrap",
            }}
          >
            {arr.map((ele) => {
              return <div>{ele.CMO_LOT};</div>;
            })}
          </div>
        </div>,
        [
          {
            text: "确定",
            onPressEnter: () => {
              return;
            },
          },
        ]
      );
      return;
    }
    this.setState(
      { showSearch: false, wipcode: this.state.orderArr[0].CMO_LOT },
      () => {
        this.GetDatasByOrderNo(2);
      }
    );
  };

  //通过工单获取数据
  GetDatasByOrderNo(num) {
    let code = "";
    let lot = "";
    let item1 = "";
    if (num == 1) {
      code = this.state.wipcode;
      Batchws.GetInfoByNo(this.state.equipcode, this.state.wipcode, 1).then(
        (res) => {
          if (res.Success) {
            this.setState({ BOARD_TYPE: res.data.PROCESS[0].BOARD_TYPE });
            lot = res.data.PROCESS[0].CMO_LOT;
            item1 = res.data.PROCESS[0].CITEM_NO;
            if (
              item1.charAt(3) == "F" &&
              this.state.equipname == "连线喷印机2#"
            ) {
              Modal1.alert(
                "喷锡板报工提醒",
                <div>
                  <div>
                    喷锡板需要在连线喷印机1#报工,请勿在连线喷印机2#上报工!
                  </div>
                </div>,
                [
                  {
                    text: "取消",
                    onPress: () => {
                      let data = {
                        CUSER_NAME: this.state.usercode,
                        CUSER_CREATED: this.state.usercode,
                        CUSER_MODIFIED: this.state.usercode,
                        CEQTMP: this.state.equipname,
                        CLOT: lot,
                        CITEM_NO: item1,
                        CTRIP_TYPE: "喷锡板报工提醒",
                        CTRIP_TEXT:
                          "喷锡板需要在连线喷印机1#报工,请勿在连线喷印机2#上报工!",
                        CREMARK: "",
                      };
                      worksubmit.CSave(data).then((res) => {});
                      return;
                    },
                  },
                  {
                    text: "确认",
                    onPress: () => {
                      let data = {
                        CUSER_NAME: this.state.usercode,
                        CUSER_CREATED: this.state.usercode,
                        CUSER_MODIFIED: this.state.usercode,
                        CEQTMP: this.state.equipname,
                        CLOT: lot,
                        CITEM_NO: item1,
                        CTRIP_TYPE: "喷锡板报工提醒",
                        CTRIP_TEXT:
                          "喷锡板需要在连线喷印机1#报工,请勿在连线喷印机2#上报工!",
                        CREMARK: "",
                      };
                      worksubmit.CSave(data).then((res) => {});
                      return;
                    },
                  },
                ]
              );
            }
          }
        }
      );
      if (
        this.state.wipcode.slice(-2) == "-A" ||
        this.state.wipcode.slice(-2) == "-B"
      ) {
        code = this.state.wipcode.slice(0, -2);
      }
    } else {
      if (this.state.orderArr.length > 0) {
        this.state.orderArr.forEach((item) => {
          Batchws.GetInfoByNo(this.state.equipcode, item.CMO_LOT, 1).then(
            (res) => {
              if (res.Success) {
                this.setState({ BOARD_TYPE: res.data.PROCESS[0].BOARD_TYPE });
                lot = res.data.PROCESS[0].CMO_LOT;
                item1 = res.data.PROCESS[0].CITEM_NO;
                if (
                  item1.charAt(3) == "F" &&
                  this.state.equipname == "连线喷印机2#"
                ) {
                  Modal1.alert(
                    "喷锡板报工提醒",
                    <div>
                      <div>
                        喷锡板需要在连线喷印机1#报工,请勿在连线喷印机2#上报工!
                      </div>
                    </div>,
                    [
                      {
                        text: "取消",
                        onPress: () => {
                          let data = {
                            CUSER_NAME: this.state.usercode,
                            CUSER_CREATED: this.state.usercode,
                            CUSER_MODIFIED: this.state.usercode,
                            CEQTMP: this.state.equipname,
                            CLOT: lot,
                            CITEM_NO: item1,
                            CTRIP_TYPE: "喷锡板报工提醒",
                            CTRIP_TEXT:
                              "喷锡板需要在连线喷印机1#报工,请勿在连线喷印机2#上报工!",
                            CREMARK: "",
                          };
                          worksubmit.CSave(data).then((res) => {});
                          return;
                        },
                      },
                      {
                        text: "确认",
                        onPress: () => {
                          let data = {
                            CUSER_NAME: this.state.usercode,
                            CUSER_CREATED: this.state.usercode,
                            CUSER_MODIFIED: this.state.usercode,
                            CEQTMP: this.state.equipname,
                            CLOT: lot,
                            CITEM_NO: item1,
                            CTRIP_TYPE: "喷锡板报工提醒",
                            CTRIP_TEXT:
                              "喷锡板需要在连线喷印机1#报工,请勿在连线喷印机2#上报工!",
                            CREMARK: "",
                          };
                          worksubmit.CSave(data).then((res) => {});
                          return;
                        },
                      },
                    ]
                  );
                }
              }
            }
          );

          code += item.CMO_LOT + ";";
        });
      }
    }
    if (this.state.CheckMarkFlag) {
      worksubmit.GetMoIsCheckMark(this.state.wipcode).then((res) => {
        if (res === undefined) return;
        if (res.Success && res.data !== undefined) {
          this.setState({ IS_CHECK_MARK: res.data.IS_CHECK_MARK }, () => {
            // 状态更新后执行
            if (this.state.IS_CHECK_MARK == "1") {
              console.log(
                "该客户打叉板需要涂Mark点,请检查打叉板是否已涂Mark点!"
              );
              //存在结果为NG
              Modal1.alert(
                "叉板Mark点检查",
                <div>
                  <div>
                    该客户打叉板需要涂Mark点,请检查打叉板是否已涂Mark点!
                  </div>
                </div>,
                [
                  {
                    text: "取消",
                    onPress: () => {
                      let data = {
                        CUSER_NAME: this.state.usercode,
                        CUSER_CREATED: this.state.usercode,
                        CUSER_MODIFIED: this.state.usercode,
                        CEQTMP: this.state.equipname,
                        CLOT: lot,
                        CITEM_NO: item1,
                        CTRIP_TYPE: "叉板Mark点检查",
                        CTRIP_TEXT:
                          "该客户打叉板需要涂Mark点,请检查打叉板是否已涂Mark点!",
                        CREMARK: "",
                      };
                      worksubmit.CSave(data).then((res) => {});
                      return;
                    },
                  },
                  {
                    text: "确认",
                    onPress: () => {
                      let data = {
                        CUSER_NAME: this.state.usercode,
                        CUSER_CREATED: this.state.usercode,
                        CUSER_MODIFIED: this.state.usercode,
                        CEQTMP: this.state.equipname,
                        CLOT: lot,
                        CITEM_NO: item1,
                        CTRIP_TYPE: "叉板Mark点检查",
                        CTRIP_TEXT:
                          "该客户打叉板需要涂Mark点,请检查打叉板是否已涂Mark点!",
                        CREMARK: "",
                      };
                      worksubmit.CSave(data).then((res) => {});
                      return;
                    },
                  },
                ]
              );
            }
          });
        }
      });
    }
    if (this.state.GetMoIsCheckOspc) {
      worksubmit.GetMoIsCheckOspc(this.state.wipcode).then((res) => {
        console.log("IS_CHECK_OSPC 当前值:6666");
        if (res === undefined) return;
        if (res.Success && res.data !== undefined) {
          this.setState({ IS_CHECK_OSP: res.data.IS_CHECK_OSPC }, () => {
            // 状态更新后执行
            console.log("IS_CHECK_OSPC 当前值:", this.state.IS_CHECK_OSPC);

            if (this.state.IS_CHECK_OSP == "1") {
              console.log(
                "该客户产品需要在OSP C线报工,请确保该工单在OSP C线报工!"
              );
              //存在结果为NG
              Modal1.alert(
                "产品OSP C线报工提醒",
                <div>
                  <div>
                    该客户产品需要在OSP C线报工,请确保该工单在OSP C线报工!
                  </div>
                </div>,
                [
                  {
                    text: "取消",
                    onPress: () => {
                      let data = {
                        CUSER_NAME: this.state.usercode,
                        CUSER_CREATED: this.state.usercode,
                        CUSER_MODIFIED: this.state.usercode,
                        CEQTMP: this.state.equipname,
                        CLOT: lot,
                        CITEM_NO: item1,
                        CTRIP_TYPE: "产品OSP C线报工提醒",
                        CTRIP_TEXT:
                          "该客户产品需要在OSP C线报工,请确保该工单在OSP C线报工!",
                        CREMARK: "",
                      };
                      worksubmit.CSave(data).then((res) => {});
                      return;
                    },
                  },
                  {
                    text: "确认",
                    onPress: () => {
                      let data = {
                        CUSER_NAME: this.state.usercode,
                        CUSER_CREATED: this.state.usercode,
                        CUSER_MODIFIED: this.state.usercode,
                        CEQTMP: this.state.equipname,
                        CLOT: lot,
                        CITEM_NO: item1,
                        CTRIP_TYPE: "产品OSP C线报工提醒",
                        CTRIP_TEXT:
                          "该客户产品需要在OSP C线报工,请确保该工单在OSP C线报工!",
                        CREMARK: "",
                      };
                      worksubmit.CSave(data).then((res) => {});
                      return;
                    },
                  },
                ]
              );
            }
          });
        }
      });
    }
    Batchws.GetDatasByOrderNo(
      code,
      this.state.process,
      this.state.modal || -1
    ).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        if (res.data.length > 0) {
          let arr = this.state.orderList;
          if (arr.length > 0) {
            res.data.forEach((item) => {
              if (item.CPLAN_QTY - item.CFINISH_QTY < 0) {
                item.CWORK_NUMBER = 0;
              } else {
                item.CWORK_NUMBER = item.CPLAN_QTY - item.CFINISH_QTY;
              }
              if (!JSON.stringify(arr).includes(JSON.stringify(item))) {
                arr.unshift(item);
              }
            });
          } else {
            res.data.forEach((item) => {
              if (item.CPLAN_QTY - item.CFINISH_QTY < 0) {
                item.CWORK_NUMBER = 0;
              } else {
                item.CWORK_NUMBER = item.CPLAN_QTY - item.CFINISH_QTY;
              }
              arr.unshift(item);
            });
          }
          console.log("arr", arr);
          this.setState({
            orderList: arr,
            wipcode: "",
            CIS_FINISH: arr[0].CIS_FINISH,
          });
        } else {
          message.error("返回数据为空");
        }
      } else {
        this.setState({ wipcode: "" });
      }
    });
  }
  //删除
  delwip = (e, record) => {
    let arr = [];
    this.state.orderList.forEach((item) => {
      if (JSON.stringify(item) != JSON.stringify(record)) {
        arr.push(item);
      }
    });
    this.setState({ orderList: arr });
  };

  changeWorkNum = (e, record) => {
    console.log("ee", e);
    let arr = [];
    this.state.orderList.forEach((item) => {
      if (JSON.stringify(item) == JSON.stringify(record)) {
        item.CWORK_NUMBER = e;
      }
      arr.push(item);
    });
    this.setState({ orderList: arr });
  };
  //判断某个属性是否都是相同的值
  isRepeat = (arr, key) => {
    let set = new Set();
    arr.forEach((item, index) => {
      set.add(item[key]);
    });
    return set.size === 1;
  };

  //开工/完工
  confirm = () => {
    let overnum = [];
    let zeronum = [];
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
        content: "请输入设备编号",
        style: {
          marginTop: "20vh",
        },
      });
      this.EquipCodeInput.select();
      return;
    }

    if (this.state.orderList.length > 1) {
      let processarr = [];
      let modalarr = [];
      let itemnoarr = [];
      for (let i = 0; i < this.state.orderList.length; i++) {
        let item = this.state.orderList;
        let a = this.state.orderList[i].CITEM_NO.includes("-")
          ? this.state.orderList[i].CITEM_NO.includes("-")[0]
          : this.state.orderList[i].CITEM_NO;
        let b = item[item.length - 1].CITEM_NO.includes("-")
          ? item[item.length - 1].CITEM_NO.includes("-")[0]
          : item[item.length - 1].CITEM_NO;
        if (i < item.length - 1) {
          if (
            item[item.length - 1].CPROCESS_ID !=
            this.state.orderList[i].CPROCESS_ID
          ) {
            processarr.push(this.state.orderList[i].CORDER_NO);
          }
          if (
            item[item.length - 1].CTEMPLATE_ID !=
            this.state.orderList[i].CTEMPLATE_ID
          ) {
            modalarr.push(this.state.orderList[i].CORDER_NO);
          }
          if (b != a) {
            itemnoarr.push(this.state.orderList[i].CORDER_NO);
          }
        }
      }
      if (processarr.length > 0) {
        Alert(
          "工序不同",
          <div style={{ height: "300px", overflow: "scroll" }}>
            <div style={{ color: "red" }}>
              所有工单不是同一工序,不能批量报工
            </div>
            <div style={{ textAlign: "left" }}>
              与第一个工单不是同一工序的有：
            </div>
            <div
              style={{
                display: "flex",
                justifyContent: "left",
                flexWrap: "wrap",
              }}
            >
              {processarr.map((ele) => {
                return <div>{ele};</div>;
              })}
            </div>
          </div>,
          [
            {
              text: "确定",
              onPressEnter: () => {
                return;
              },
            },
          ]
        );
        return;
      }
      // if (modalarr.length > 0) {
      //     Alert(
      //         '模板不同',
      //         <div style={{ height: '300px', overflow: 'scroll' }}>
      //             <div style={{ color: 'red' }}>所有工单不是同一模板,不能批量报工</div>
      //             <div style={{ textAlign: 'left' }}>与第一个工单不是同一模板的有：</div>
      //             <div style={{ display: 'flex', justifyContent: 'left', flexWrap: 'wrap' }}>
      //                 {
      //                     modalarr.map(ele => {
      //                         return <div>{ele};</div>
      //                     })
      //                 }
      //             </div>
      //         </div>,
      //         [{ text: '确定', onPressEnter: () => { return } }]
      //     )
      //     return
      // }
      if (itemnoarr.length > 0) {
        Alert(
          "型号不同",
          <div style={{ height: "300px", overflow: "scroll" }}>
            <div style={{ color: "red" }}>
              所有工单不是同一型号,不能批量报工
            </div>
            <div style={{ textAlign: "left" }}>
              与第一个工单不是同一型号的有：
            </div>
            <div
              style={{
                display: "flex",
                justifyContent: "left",
                flexWrap: "wrap",
              }}
            >
              {itemnoarr.map((ele) => {
                return <div>{ele};</div>;
              })}
            </div>
          </div>,
          [
            {
              text: "确定",
              onPressEnter: () => {
                return;
              },
            },
          ]
        );
        return;
      }
    }

    if (this.state.orderList.length <= 0) {
      message.error({
        content: "没有扫描或选择工单",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    } else {
      this.state.orderList.forEach((item) => {
        if (
          item.CIS_CONTROL_NUMBER == "Y" &&
          item.CPLAN_QTY - item.CFINISH_QTY < item.CWORK_NUMBER
        ) {
          overnum.push(item);
        }
        if (item.CWORK_NUMBER <= 0) {
          zeronum.push(item);
        }
      });
    }

    if (overnum.length > 0) {
      Alert(
        "提示",
        <div style={{ height: "300px", overflow: "scroll" }}>
          <div style={{ color: "red" }}>
            已报数量加报工数量超出工单数量，不允许报工
          </div>
          <div style={{ textAlign: "left" }}>
            已报数量加报工数量超出工单数量的有：
          </div>
          <div
            style={{
              display: "flex",
              justifyContent: "left",
              flexWrap: "wrap",
            }}
          >
            {overnum.map((ele) => {
              return <div>{ele.CORDER_NO};</div>;
            })}
          </div>
        </div>,
        [
          {
            text: "确定",
            onPressEnter: () => {
              return;
            },
          },
        ]
      );
      return;
    }
    if (zeronum.length > 0) {
      Alert(
        "提示",
        <div style={{ height: "300px", overflow: "scroll" }}>
          <div style={{ color: "red" }}>报工数量不能为0，不允许报工</div>
          <div style={{ textAlign: "left" }}>报工数量不能为0的有：</div>
          <div
            style={{
              display: "flex",
              justifyContent: "left",
              flexWrap: "wrap",
            }}
          >
            {zeronum.map((ele) => {
              return <div>{ele.CORDER_NO};</div>;
            })}
          </div>
        </div>,
        [
          {
            text: "确定",
            onPressEnter: () => {
              return;
            },
          },
        ]
      );
      return;
    }
    let json = {
      wos: this.state.wipcode.split(","),
      wcNo: this.state.equipcode,
      processNo: this.state.process,
    };
    Batchws.CheckEqupmentMaterial(json).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        if (res.data == null) {
          // localStorage.setItem('worksubmitLogInfo1',JSON.stringify(
          //     {
          //         "CTEMPLATE_ID":this.state.orderList[0].CTEMPLATE_ID,
          //         "CWC_ID":this.state.CWC_ID,
          //         "CPROCESS_ID":this.state.orderList[0].CPROCESS_ID,
          //         "CSCAN_BARCODE":this.state.orderList[0].CORDER_NO,
          //         "CUSER_CREATED":this.state.usercode,
          //         "CWORK_NUMBER":this.state.orderList[0].CWORK_NUMBER,
          //         "CIS_FINISH":this.state.orderList[0].CIS_FINISH,
          //         "CITEM_NO": this.state.orderList[0].CITEM_NO,
          //         "CWC_NAME":this.state.equipname,
          //         "qty": this.state.orderList[0].CWORK_NUMBER,
          //         "CUNIT": this.state.unit,
          //         "machineCode": this.state.equipcode,
          //         "orderList": this.state.orderList
          //     }
          // ))

          try {
            // if (process.env.NODE_ENV == 'development') {
            //     this.RedirectTo('/App/WorkSubmit/BatchWSInput');
            // } else {
            //     this.goToSecondPage("填写明细", "/App/WorkSubmit/BatchWSInput");
            // }
            let OrderItems = [];
            this.state.orderList.forEach((item) => {
              OrderItems.push({
                CSCAN_BARCODE: item.CORDER_NO,
                CWORK_NUMBER: item.CWORK_NUMBER,
                CUNIT: item.CUNIT,
              });
            });
            let json = {
              LogInfo: {
                CTEMPLATE_ID: Number(-1),
                CWC_ID: this.state.CWC_ID,
                CPROCESS_ID: this.state.orderList[0].CPROCESS_ID,
                CUSER_CREATED: this.state.usercode,
                CUNIT: this.state.unit,
                CREMARK: "",
                BOARD_TYPE: this.state.BOARD_TYPE,
              },
              OrderItems: OrderItems,
              LogItems: [],
            };
            Batchws.SaveDatas(json).then((res) => {
              if (res.Success) {
                message.success(res.msg);
                setTimeout(() => {
                  this.setState({
                    CMO_LOT: "",
                    classes: "", //产品层次
                    wipcode: "", //工单编号
                    modal: "", //模板
                    CITEM_NO: "", //产品型号
                    CPLAN_QTY: "", //工单数量
                    CFINISH_QTY: "", //已报数量
                    process: "", //工序
                    orderList: [], //进行报工的工单
                    orderArr: [], //弹窗选择的工单
                  });
                }, 1000);
              }
            });
          } catch (exception) {
            Toast.info(exception.toString());
          }
          return;
        }
        if (res.data.length <= 0) {
          // localStorage.setItem('worksubmitLogInfo1',JSON.stringify(
          //     {
          //         "CTEMPLATE_ID":this.state.orderList[0].CTEMPLATE_ID,
          //         "CWC_ID":this.state.CWC_ID,
          //         "CPROCESS_ID":this.state.orderList[0].CPROCESS_ID,
          //         "CSCAN_BARCODE":this.state.orderList[0].CORDER_NO,
          //         "CUSER_CREATED":this.state.usercode,
          //         "CWORK_NUMBER":this.state.orderList[0].CWORK_NUMBER,
          //         "CIS_FINISH":this.state.orderList[0].CIS_FINISH,
          //         "CITEM_NO": this.state.orderList[0].CITEM_NO,
          //         "CWC_NAME":this.state.equipname,
          //         "qty": this.state.orderList[0].CWORK_NUMBER,
          //         "CUNIT": this.state.unit,
          //         "machineCode": this.state.equipcode,
          //         "orderList": this.state.orderList
          //     }
          // ))

          try {
            // if (process.env.NODE_ENV == 'development') {
            //     this.RedirectTo('/App/WorkSubmit/BatchWSInput');
            // } else {
            //     this.goToSecondPage("填写明细", "/App/WorkSubmit/BatchWSInput");
            // }
            let OrderItems = [];
            this.state.orderList.forEach((item) => {
              OrderItems.push({
                CSCAN_BARCODE: item.CORDER_NO,
                CWORK_NUMBER: item.CWORK_NUMBER,
                CUNIT: item.CUNIT,
              });
            });
            let json = {
              LogInfo: {
                CTEMPLATE_ID: Number(-1),
                CWC_ID: this.state.CWC_ID,
                CPROCESS_ID: this.state.orderList[0].CPROCESS_ID,
                CUSER_CREATED: this.state.usercode,
                CUNIT: this.state.unit,
                CREMARK: "",
                BOARD_TYPE: this.state.BOARD_TYPE,
              },
              OrderItems: OrderItems,
              LogItems: [],
            };
            Batchws.SaveDatas(json).then((res) => {
              if (res.Success) {
                message.success(res.msg);
                setTimeout(() => {
                  this.setState({
                    CMO_LOT: "",
                    classes: "", //产品层次
                    wipcode: "", //工单编号
                    modal: "", //模板
                    CITEM_NO: "", //产品型号
                    CPLAN_QTY: "", //工单数量
                    CFINISH_QTY: "", //已报数量
                    process: "", //工序
                    orderList: [], //进行报工的工单
                    orderArr: [], //弹窗选择的工单
                  });
                }, 1000);
              }
            });
          } catch (exception) {
            Toast.info(exception.toString());
          }
        } else {
          Modal.alert(
            "提示",
            <div style={{ display: "flex", flexWrap: "wrap" }}>
              {res.data.forEach((item) => {
                return <div>{item.wo}</div>;
              })}
              中实际物料与BOM信息中物料不符，是否继续绑定
            </div>,
            [
              {
                text: "取消",
                onPress: () => {
                  // localStorage.setItem('worksubmitLogInfo1',JSON.stringify(
                  //     {
                  //         "CTEMPLATE_ID":this.state.orderList[0].CTEMPLATE_ID,
                  //         "CWC_ID":this.state.CWC_ID,
                  //         "CPROCESS_ID":this.state.orderList[0].CPROCESS_ID,
                  //         "CSCAN_BARCODE":this.state.orderList[0].CORDER_NO,
                  //         "CUSER_CREATED":this.state.usercode,
                  //         "CWORK_NUMBER":this.state.orderList[0].CWORK_NUMBER,
                  //         "CIS_FINISH":this.state.orderList[0].CIS_FINISH,
                  //         "CITEM_NO": this.state.orderList[0].CITEM_NO,
                  //         "CWC_NAME":this.state.equipname,
                  //         "qty": this.state.orderList[0].CWORK_NUMBER,
                  //         "CUNIT": this.state.unit,
                  //         "machineCode": this.state.equipcode,
                  //         "orderList": this.state.orderList
                  //     }
                  // ))

                  try {
                    // if (process.env.NODE_ENV == 'development') {
                    //     this.RedirectTo('/App/WorkSubmit/BatchWSInput');
                    // } else {
                    //     this.goToSecondPage("填写明细", "/App/WorkSubmit/BatchWSInput");
                    // }
                    let OrderItems = [];
                    this.state.orderList.forEach((item) => {
                      OrderItems.push({
                        CSCAN_BARCODE: item.CORDER_NO,
                        CWORK_NUMBER: item.CWORK_NUMBER,
                        CUNIT: item.CUNIT,
                      });
                    });
                    let json = {
                      LogInfo: {
                        CTEMPLATE_ID: Number(-1),
                        CWC_ID: this.state.CWC_ID,
                        CPROCESS_ID: this.state.orderList[0].CPROCESS_ID,
                        CUSER_CREATED: this.state.usercode,
                        CUNIT: this.state.unit,
                        CREMARK: "",
                        BOARD_TYPE: this.state.BOARD_TYPE,
                      },
                      OrderItems: OrderItems,
                      LogItems: [],
                    };
                    Batchws.SaveDatas(json).then((res) => {
                      if (res.Success) {
                        message.success(res.msg);
                        setTimeout(() => {
                          this.setState({
                            CMO_LOT: "",
                            classes: "", //产品层次
                            wipcode: "", //工单编号
                            modal: "", //模板
                            CITEM_NO: "", //产品型号
                            CPLAN_QTY: "", //工单数量
                            CFINISH_QTY: "", //已报数量
                            process: "", //工序
                            orderList: [], //进行报工的工单
                            orderArr: [], //弹窗选择的工单
                          });
                        }, 1000);
                      }
                    });
                  } catch (exception) {
                    Toast.info(exception.toString());
                  }
                },
              },
              {
                text: "确定",
                onPress: () => {
                  Batchws.AddEqupmentMaterial(json).then((res) => {
                    if (res == undefined) return;
                    // localStorage.setItem('worksubmitLogInfo1',JSON.stringify(
                    //     {
                    //         "CTEMPLATE_ID":this.state.orderList[0].CTEMPLATE_ID,
                    //         "CWC_ID":this.state.CWC_ID,
                    //         "CPROCESS_ID":this.state.orderList[0].CPROCESS_ID,
                    //         "CSCAN_BARCODE":this.state.orderList[0].CORDER_NO,
                    //         "CUSER_CREATED":this.state.usercode,
                    //         "CWORK_NUMBER":this.state.orderList[0].CWORK_NUMBER,
                    //         "CIS_FINISH":this.state.orderList[0].CIS_FINISH,
                    //         "CITEM_NO": this.state.orderList[0].CITEM_NO,
                    //         "CWC_NAME":this.state.equipname,
                    //         "qty": this.state.orderList[0].CWORK_NUMBER,
                    //         // "CUNIT": this.state.unit,
                    //         "machineCode": this.state.equipcode,
                    //         "orderList": this.state.orderList
                    //     }
                    // ))

                    try {
                      // if (process.env.NODE_ENV == 'development') {
                      //     this.RedirectTo('/App/WorkSubmit/BatchWSInput');
                      // } else {
                      //     this.goToSecondPage("填写明细", "/App/WorkSubmit/BatchWSInput");
                      // }
                      let OrderItems = [];
                      this.state.orderList.forEach((item) => {
                        OrderItems.push({
                          CSCAN_BARCODE: item.CORDER_NO,
                          CWORK_NUMBER: item.CWORK_NUMBER,
                          CUNIT: item.CUNIT,
                        });
                      });
                      let json = {
                        LogInfo: {
                          CTEMPLATE_ID: Number(-1),
                          CWC_ID: this.state.CWC_ID,
                          CPROCESS_ID: this.state.orderList[0].CPROCESS_ID,
                          CUSER_CREATED: this.state.usercode,
                          CUNIT: this.state.unit,
                          CREMARK: "",
                          BOARD_TYPE: this.state.BOARD_TYPE,
                        },
                        OrderItems: OrderItems,
                        LogItems: [],
                      };
                      Batchws.SaveDatas(json).then((res) => {
                        if (res.Success) {
                          message.success(res.msg);
                          setTimeout(() => {
                            this.setState({
                              CMO_LOT: "",
                              classes: "", //产品层次
                              wipcode: "", //工单编号
                              modal: "", //模板
                              CITEM_NO: "", //产品型号
                              CPLAN_QTY: "", //工单数量
                              CFINISH_QTY: "", //已报数量
                              process: "", //工序
                              orderList: [], //进行报工的工单
                              orderArr: [], //弹窗选择的工单
                            });
                          }, 1000);
                        }
                      });
                    } catch (exception) {
                      Toast.info(exception.toString());
                    }
                  });
                },
              },
            ]
          );
        }
      } else {
        this.MoLotInput.select();
      }
    });
  };
  //全选
  allSelect = () => {
    let arr = [];
    if (this.state.poDatas.length > 0) {
      if (this.state.allbool) {
        this.state.poDatas.forEach((item) => {
          item.checked = false;
          arr.push(item);
        });
      } else {
        this.state.poDatas.forEach((item) => {
          item.checked = true;
          arr.push(item);
        });
      }
      console.log(arr);
      this.setState({
        poDatas: arr,
        allbool: !this.state.allbool,
        orderArr: arr,
      });
    } else {
      message.error("无工单可选");
    }
  };

  render() {
    return (
      <div style={{ height: "100%" }}>
        <Card style={{ height: "100%" }}>
          <Card.Body style={{ height: "100%" }}>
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
            {/* <Divider style={{borderBottom:'1px solid #000000'}} /> */}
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
                  // disabled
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
                <View style={{ width: "35%", fontSize: 18 }}>选择工序：</View>
                <Select
                  style={{ width: "65%" }}
                  value={this.state.process}
                  onChange={this.processChange}
                >
                  {this.state.optionList.length > 0 &&
                    this.state.optionList.map((item) => {
                      return (
                        <Select.Option value={item.CID}>
                          {item.CPROCESS_NAME}
                        </Select.Option>
                      );
                    })}
                </Select>
              </View>
              {/* <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >选择模板：</View>
                                <Select
                                    style={{ width: "65%", }}
                                    value={this.state.modal}
                                    onChange={this.modalChange}
                                >
                                    {
                                        this.state.modalList.length > 0 && this.state.modalList.map(item => {
                                            return <Select.Option value={item.CID}>{item.CTEMPLATE_NAME}</Select.Option>
                                        })
                                    }

                                </Select>
                            </View> */}
            </div>
            <View
              style={{
                width: "100%",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                paddingTop: 5,
              }}
            >
              <View style={{ width: "35%", fontSize: 18 }}>工单编号：</View>
              <Input
                // disabled
                style={{ width: "65%" }}
                value={this.state.wipcode}
                ref={(ref) => (this.WipCodeInput = ref)}
                placeholder="工单编号"
                onPressEnter={(e) => this.handleWipEnter(e)}
                onChange={(event) => this.handleWipChange(event)}
                allowClear
                id={"UserCodeInput"}
                addonAfter={
                  <img
                    src={scanurl}
                    width="25"
                    height="25"
                    onClick={() => {
                      this.onscan("3");
                    }}
                  />
                }
                addonBefore={<RightOutlined onClick={this.changepiker} />}
              />
            </View>
            {this.state.orderList?.length ? (
              <View
                style={{
                  width: "100%",
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "center",
                  paddingTop: 15,
                }}
              >
                <View
                  style={{
                    textAlign: "center",
                    fontSize: "16px",
                    color: "#1890ff",
                  }}
                >
                  {" "}
                  工单信息
                  <span
                    style={{
                      display: "inline-block",
                      borderRadius: "50%",
                      backgroundColor: "#1890ff",
                      fontWeight: "bold",
                      fontSize: "16px",
                      width: "28px",
                      height: "28px",
                      textAlign: "center",
                      lineHeight: "28px",
                      marginLeft: "10px",
                      color: "#FFF",
                    }}
                  >
                    {this.state.orderList?.length}
                  </span>
                </View>
              </View>
            ) : (
              ""
            )}
          </Card.Body>
        </Card>
        <div
          style={{
            overflow: "scroll",
            // position: "fixed",
            // bottom: "10%",
            height: "250px",
            width: "100%",
            display: "flex",
            flexWrap: "wrap",
          }}
        >
          {this.state.orderList.length > 0 &&
            this.state.orderList.map((item, index) => {
              return (
                <Card style={{ width: "100%", paddingBottom: "15px" }}>
                  <Card.Header
                    title={`${item.CORDER_NO}`}
                    thumb={mo_lot}
                    extra={
                      <Button danger onClick={(e) => this.delwip(e, item)}>
                        删除
                      </Button>
                    }
                  />
                  <Card.Body>
                    <div style={{ textAlign: "left" }}>
                      产品型号：{item.CITEM_NO}
                    </div>
                    {/* <div style={{textAlign:'left'}}>模板：{item.CTEMPLATE_ID}</div> */}
                    {/* <div style={{textAlign:'left'}}>产品层次：{item.CMO_LOT.includes('-') ? item.CMO_LOT.split('-')[1] :'外层'}</div> */}
                    <div style={{ textAlign: "left" }}>
                      工单数量：{item.CPLAN_QTY}
                    </div>
                    <div style={{ textAlign: "left" }}>
                      已报数量：{item.CFINISH_QTY}
                    </div>
                    <div style={{ textAlign: "left" }}>
                      报工单位：{item.CUNIT}
                    </div>
                    <div
                      style={{
                        bottom: "30%",
                        width: "100%",
                        display: "flex",
                        alignItems: "center",
                        justifyContent: "left",
                        paddingTop: 10,
                      }}
                    >
                      <View style={{ width: "35%", fontSize: 18 }}>
                        报工数量：
                      </View>
                      <Tooltip
                        color={
                          this.state.CIS_CONTROL_NUMBER == "Y"
                            ? "#FF0000"
                            : "green"
                        }
                        autoAdjustOverflow
                        visible={
                          item.CPLAN_QTY - item.CFINISH_QTY < item.CWORK_NUMBER
                        }
                        title={
                          <span>{`${
                            item.CIS_CONTROL_NUMBER == "Y"
                              ? "工单已报工，不允许报工"
                              : "不做管控"
                          }`}</span>
                        }
                        // title={<span>{`已报数量加报工数量超出工单数量，${item.CIS_CONTROL_NUMBER == 'Y'?'不允许报工':'不做管控'}`}</span>}
                        getPopupContainer={(triggerNode) =>
                          triggerNode.parentNode
                        }
                      >
                        <InputNumber
                          formatter={(value) => `${value}`}
                          parser={(value) => (/^\d+$/.test(value) ? value : 0)}
                          disabled={item.CIS_LOCK_NUMBER == "Y" ? true : false}
                          min={0}
                          style={{ width: "40%" }}
                          value={item.CWORK_NUMBER < 0 ? 0 : item.CWORK_NUMBER}
                          ref={(ref) => (this.WorkNumInput = ref)}
                          placeholder="请输入报工数量"
                          onChange={(e) => this.changeWorkNum(e, item)}
                          allowClear
                        />
                      </Tooltip>
                    </div>
                  </Card.Body>
                </Card>
              );
            })}
        </div>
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
                  // <div onClick={() => this.onSelectPO(item)} key={item.CID}>
                  <CheckboxItem
                    key={item.CID}
                    checked={item.checked}
                    onChange={(e) => this.onSelectPO(e, item)}
                  >
                    <Card>
                      <Card.Header title="工单-产品" thumb={mo_lot} />
                      <Card.Body>
                        <div style={{ textAlign: "left" }}>
                          工单：{item.CMO_LOT}
                        </div>
                        <div style={{ textAlign: "left" }}>
                          产品：{item.CITEM_NO}
                        </div>
                        <div style={{ textAlign: "left" }}>
                          流程卡号：{item.CLOT}
                        </div>
                        <div style={{ textAlign: "left" }}>
                          数量：{item.CPLAN_QTY}
                        </div>
                        <div style={{ textAlign: "left" }}>
                          已报工数量：{item.CWORK_NUMBER}
                        </div>
                      </Card.Body>
                    </Card>
                  </CheckboxItem>
                  // </div>
                );
              })}
          </div>
          <div
            style={{
              display: "flex",
              justifyContent: "space-around",
              height: "10%",
            }}
          >
            <Button
              type="primary"
              style={{ width: "30%", height: "100%" }}
              inline
              size={"small"}
              className="am-button-borderfix"
              onClick={this.allSelect}
            >
              全选
            </Button>
            <Button
              type="primary"
              style={{ width: "30%", height: "100%" }}
              inline
              size={"small"}
              className="am-button-borderfix"
              onClick={this.closeSearch}
            >
              关 闭
            </Button>
            <Button
              type="primary"
              style={{ width: "30%", height: "100%" }}
              inline
              size={"small"}
              className="am-button-borderfix"
              onClick={this.OK}
            >
              确定
            </Button>
          </div>
        </Modal>
        {this.state.display ? (
          <div
            style={{
              position: "fixed",
              bottom: "0",
              width: "100%",
              height: "50px",
            }}
          >
            <Button
              type="primary"
              style={{ height: "50px" }}
              block
              onClick={this.confirm}
            >
              {this.state.CIS_FINISH}
            </Button>
          </div>
        ) : (
          ""
        )}
      </div>
    );
  }
}

const BatchWSCom = createForm()(BatchWS);

export default connect((arg) => {
  return { ...arg };
})(BatchWSCom);
