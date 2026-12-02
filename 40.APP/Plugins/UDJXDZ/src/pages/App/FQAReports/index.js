import React from "react";
import { connect } from "dva";
import { createForm } from "rc-form";

import {
  Button,
  Input,
  message,
  Divider,
  Select,
  Table,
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
import * as FQAReportsdata from "../../../services/FQAReports";
import scanurl from "../../../assets/img/scan.png";
import mo_lot from "../../../assets/img/molot.png";
import Inherit from "../Inherit";

var key = "1";

window.UpLoadBarCodeText = function(barcode) {
  //加载RN传过来的扫描数据
  if (window.callback != undefined) {
    // alert('111',barcode)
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

const CheckboxItem = Checkbox.CheckboxItem;
const Alert = Modal.alert;

class FQAReports extends Inherit {
  constructor(props) {
    super(props);

    this.state = {
      showView: false, //是否显示选择工序
      showView1: true, //是否显示输入工单号
      usercode: "", //员工编号
      username: "", //员工名称
      PlateType: "批量板", //板类型
      wipcode: "", //工单编号
      CITEM_NO: "", //产品型号
      optionList: [], //工序选项
      process: "0", //工序
      mode: "", //模板
      modeName: "", //模板名称
      modeList: [], //模板选项
      showSearch: false, //控制工单弹窗
      inputValue: "", //弹窗搜索
      poDatas: [], //弹窗列表
      orderArr: [],
      dataSource: [],
      columns: [
        {
          title: "信息",
          dataIndex: "CORDER_NO",
          key: "CORDER_NO",
          align: "center",
          width: "75%",
          render: (text, record) => {
            console.log(record);
            return (
              <div>
                <div style={{ textAlign: "left" }}>
                  工单编号：
                  <span style={{ color: "#669999" }}>{record.CORDER_NO}</span>
                </div>
                <div style={{ textAlign: "left" }}>
                  产品型号：
                  <span style={{ color: "#669999" }}>{record.CITEM_NO}</span>
                </div>
                <div style={{ textAlign: "left" }}>
                  流程卡号：
                  <span style={{ color: "#669999" }}>{record.CMO_LOT}</span>
                </div>
              </div>
            );
          },
        },
        {
          title: "操作",
          dataIndex: "CITEM_NO",
          key: "CITEM_NO",
          align: "left",
          width: "20%",
          render: (text, record) => {
            return (
              <Button danger onClick={(e) => this.delwip(e, record)}>
                删除
              </Button>
            );
          },
        },
      ],
      IS_CHECK_MARK: null, //是否需要涂Mark点，1:需要，2：不需要
    };
  }

  delwip = (e, reocrd) => {
    let arr = [];
    this.state.dataSource.forEach((item) => {
      if (reocrd.CID != item.CID) {
        arr.push(item);
      }
    });
    this.setState({ dataSource: arr });
  };

  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    this.GetTemplateByProcess();
  };

  //DOM加载完成s
  componentDidMount() {
    this.initUser(this);
    this.ShowRightText("历史记录", "PressRight");
    if (localStorage.getItem("FQAReportsexpires") != null) {
      const expires = localStorage.getItem("FQAReportsexpires").split("|");
      if (new Date().getTime() - expires[2] > expires[3]) {
        this.setState({ usercode: "", username: "" });
      } else {
        this.setState({ usercode: expires[0], username: expires[1] }, () => {});
      }
    }
    if (process.env.NODE_ENV == "development") {
      this.GetTemplateByProcess();
    }
    //自动聚焦输入框
    this.RequestFocus(() => {
      this.UserCodeInput.select();
    });
  }

  //通过模板获取工序下拉框
  GetProcessList = (e) => {
    console.log(this.state.mode);
    FQAReportsdata.GetCprocessNoItems(e || "").then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        if (res.data.length == 1) {
          this.setState({ process: res.data });
        } else {
          this.setState({ optionList: res.data });
        }
      }
    });
  };

  //校验员工账号并返回员工名称
  GetEmpolyInfo = () => {
    FQAReportsdata.GetEmpolyInfo(this.state.usercode).then((res) => {
      // if(res == undefined) return
      if (res.Success) {
        localStorage.setItem(
          "FQAReportsexpires",
          `${this.state.usercode}|${
            res.data[0].Name
          }|${new Date().getTime()}|${2 * 60 * 60 * 1000}`
        );
        this.setState({ username: res.data[0].Name });
        // this.WipCodeInput.select()
        // document.getElementById('process').select() //校验员工账号并返回员工名称后跳转到模版选择
      } else {
        message.error(res.msg);
        this.UserCodeInput.select();
      }
    });
  };

  //获取模板
  GetTemplateByProcess = () => {
    FQAReportsdata.GetTemplateByProcess1().then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        console.log(res.data);
        this.setState({ modeList: res.data }, () => {
          if (localStorage.getItem("FQAReportsprocessid") != null) {
            this.setState(
              {
                mode: JSON.parse(localStorage.getItem("FQAReportsprocessid"))
                  .CTEMPLATE_ID,
              },
              () => {
                if (
                  [
                    "278256105144390",
                    "289137648590918",
                    "281524974280774",
                  ].includes(this.state.mode)
                ) {
                  this.setState({ showView1: false, process: "" });
                }
                if (this.state.mode == "278256105275462") {
                  this.setState({ showView: true, process: "" });
                }
                this.GetProcessList();
              }
            );
          }
        });
      }
    });
  };

  //模糊搜索获取工单数据
  GetLikeData = () => {
    FQAReportsdata.GetLikeData1(this.state.process, this.state.inputValue).then(
      (res) => {
        if (res == undefined) return;
        if (res.Success) {
          console.log(res);
          this.setState({ poDatas: res.data });
        }
      }
    );
  };

  //通过工单编号获取数据
  GetInfoByNo = (num) => {
    let lot = "";
    let item1 = "";
    let code = "";
    if (num == 1) {
      code = this.state.wipcode;
      if (
        this.state.wipcode.slice(-2) == "-A" ||
        this.state.wipcode.slice(-2) == "-B"
      ) {
        str = this.state.wipcode.slice(0, -2);
      }
    } else {
      if (this.state.orderArr.length > 1) {
        this.state.orderArr.forEach((item) => {
          code += item.CMO_LOT + ";";
        });
      } else if (this.state.orderArr.length == 1) {
        code = this.state.orderArr[0].CMO_LOT;
      }
    }
    FQAReportsdata.GetInfoByNo(code).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        lot = res.data[0].CMO_LOT;
        item1 = res.data[0].CITEM_NO;
        if (
          this.state.mode == "278256104788038" ||
          this.state.mode == "278256105275462"
        ) {
          FQAReportsdata.GetMoIsCheckMark(this.state.wipcode).then((res) => {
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
                            CEQTMP: this.modeNameChange(this.state.mode),
                            CLOT: lot,
                            CITEM_NO: item1,
                            CTRIP_TYPE: "叉板Mark点检查",
                            CTRIP_TEXT:
                              "该客户打叉板需要涂Mark点,请检查打叉板是否已涂Mark点!",
                            CREMARK: "",
                          };
                          FQAReportsdata.CSave(data).then((res) => {});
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
                            CEQTMP: this.modeNameChange(this.state.mode),
                            CLOT: lot,
                            CITEM_NO: item1,
                            CTRIP_TYPE: "叉板Mark点检查",
                            CTRIP_TEXT:
                              "该客户打叉板需要涂Mark点,请检查打叉板是否已涂Mark点!",
                            CREMARK: "",
                          };
                          FQAReportsdata.CSave(data).then((res) => {});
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
        let arr = this.state.dataSource;
        if (res.data.length > 0) {
          res.data.forEach((item) => {
            item.CINSPECT_QTY = 0;
            arr.unshift(item);
          });
        }
        let data = [...new Map(arr.map((item) => [item.CID, item])).values()];
        this.setState({ dataSource: [...data] }, () => {
          console.log(this.state.dataSource);
        });
      }
    });
  };

  PressRight(url) {
    this.goToSecondPage("历史记录", "/App/FQAReports/FQAReportsRecord");
  }

  //刷新数据
  Refresh() {
    this.setState({
      wipcode: "", //工单编号

      dataSource: [],
    });
  }

  //扫描二维码，通过APP壳调用摄像头
  onscan = (index) => {
    if (index == "1") {
      key = "1";
    } else if (index == "2") {
      key = "2";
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
      this.setState({ usercode: barcode }, () => {
        this.GetEmpolyInfo();
      });
    } else {
      if (this.state.usercode == "" || this.state.username == "") {
        message.error({
          content: "请输入员工账号",
          style: {
            marginTop: "20vh",
          },
        });
        this.setState({ wipcode: "" });
        this.UserCodeInput.select();
        return;
      }
      if (
        this.state.process == "0" &&
        this.state.mode == "278256105275462" &&
        false
      ) {
        message.error({
          content: "请选择工序",
          style: {
            marginTop: "20vh",
          },
        });
        document.getElementById("process").select();
        return;
      }
      if (
        this.state.dataSource.length > 0 &&
        this.state.dataSource.findIndex((v) => v.CORDER_NO == barcode) != -1
      ) {
        message.error({
          content: `工单${barcode}已存在,请不要重复扫描`,
          style: {
            marginTop: "20vh",
          },
        });
        return;
      }
      let str = barcode;
      if (barcode.slice(-2) == "-A" || barcode.slice(-2) == "-B") {
        str = barcode.slice(0, -2);
      }
      this.setState({ wipcode: str }, () => {
        this.GetInfoByNo(1);
      });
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
  handleUserChange = (e) => {
    console.log("员工账号", e.target.value);
    this.setState({ usercode: e.target.value });
  };

  //工单编号输入框回车
  handleWipEnter = (e) => {
    if (this.state.usercode == "" || this.state.username == "") {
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
      this.state.wipcode?.slice(-2) == "-A" ||
      this.state.wipcode?.slice(-2) == "-B"
    ) {
      str = this.state.wipcode.slice(0, -2);
    }

    this.setState({ wipcode: str });

    if (
      this.state.dataSource.length > 0 &&
      this.state.dataSource.findIndex((v) => v.CORDER_NO == str) != -1
    ) {
      message.error({
        content: `工单${this.state.wipcode}已存在,请不要重复扫描`,
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }

    this.GetInfoByNo(1);
  };

  //工单编号输入框值改变
  handleWipChange = (e) => {
    console.log("工单编号", e);
    this.setState({ wipcode: e.target.value });
  };
  //产品型号输入框值改变
  handleWipChange1 = (e) => {
    console.log("产品型号", e);
    this.setState({ CITEM_NO: e.target.value });
  };
  //工单弹窗
  changepiker = () => {
    if (this.state.usercode == "" || this.state.username == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      this.setState({ wipcode: "" });
      this.UserCodeInput.select();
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
    console.log(value);
    this.GetLikeData();
  };
  //关闭弹窗
  closeSearch = () => {
    this.setState({ showSearch: false });
  };
  //选择工单
  onSelectPO = (e, item) => {
    let arr = this.state.orderArr;
    if (e.target.checked) {
      arr.push(item);
    } else {
      arr.splice(arr.findIndex((v) => v.CMO_LOT == item.CMO_LOT), 1);
    }

    this.setState({ orderArr: arr });
  };

  OK = () => {
    let arr = [];
    if (this.state.dataSource.length > 0) {
      if (this.state.orderArr.length > 0) {
        this.state.orderArr.forEach((item) => {
          if (
            this.state.dataSource.findIndex(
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
          <div style={{ color: "red" }}>所选工单已存在,请不要重复选择</div>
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
        this.GetInfoByNo(2);
      }
    );
  };

  //选择板类型
  processChange = (value) => {
    this.setState({ PlateType: value });
  };
  //工序下拉框输入
  ChangeSearch = (value) => {
    if (value == "") {
      this.setState({ process: "0" });
    }
  };

  //模板名称
  modeNameChange = (value) => {
    // 根据选中的ID查找对应的模板对象
    const selectedTemplate = this.state.modeList.find(
      (item) => item.CTEMPLATE_ID === value
    );
    // console.log("CTEMPLATE_NAME", selectedTemplate.CTEMPLATE_NAME);
    return selectedTemplate.CTEMPLATE_NAME;
  };
  //选择模板
  modeChange = (value) => {
    // 根据选中的ID查找对应的模板对象
    const selectedTemplate = this.state.modeList.find(
      (item) => item.CTEMPLATE_ID === value
    );
    if (selectedTemplate) {
      this.setState({ modeName: selectedTemplate.CTEMPLATE_NAME });
      console.log("modeName", this.state.modeName);
    }
    // console.log("3333", value);
    if (value == "278256105275462") {
      this.setState({ showView: true, process: "" });
    } else {
      this.setState({ showView: false });
    }
    if (
      value == "278256105144390" ||
      value == "281524974280774" ||
      value == "289137648590918"
    ) {
      this.setState({ showView1: false, process: "" });
    } else {
      this.setState({ showView1: true });
    }
    if (value == undefined) {
      this.setState({ mode: "" });
    } else {
      this.setState({ mode: value }, () => {
        this.GetProcessList();
      });
    }
  };

  //送检数输入框值变化
  handleInsectQtyChange = (e, record) => {
    console.log(e);
    let arr = [];
    this.state.dataSource.forEach((item) => {
      if (item.CORDER_NO == record.CORDER_NO) {
        item.CINSPECT_QTY = e;
      }
      arr.push(item);
    });
    console.log("222", arr);
    this.setState({ dataSource: [...arr] });
  };

  //开工/完工
  confirm = () => {
    if (this.state.usercode == "" || this.state.username == "") {
      message.error({
        content: "请输入员工账号",
        style: {
          marginTop: "20vh",
        },
      });
      this.setState({ wipcode: "" });
      this.UserCodeInput.select();
      return;
    }
    if (
      this.state.process == "" &&
      this.state.mode == "278256105275462" &&
      false
    ) {
      message.error({
        content: "请选择工序",
        style: {
          marginTop: "20vh",
        },
      });
      document.getElementById("process").select();
      return;
    } else {
      this.setState({ process: "0" });
    }
    if (
      this.state.dataSource.length <= 0 &&
      this.state.mode != "278256105144390" &&
      this.state.mode != "281524974280774" &&
      this.state.mode != "289137648590918" &&
      this.state.PlateType != "返工板"
    ) {
      message.error({
        content: "请输入工单号",
        style: {
          marginTop: "20vh",
        },
      });
      this.WipCodeInput.select();
      return;
    }

    let arr = [];
    let num = 0;
    this.state.dataSource.forEach((item) => {
      if (item.CINSPECT_QTY == 0) {
        num++;
      }
      arr.push({
        CSCAN_BARCODE: item.CORDER_NO,
        CINSPECT_QTY: item.CINSPECT_QTY,
        CITEM_NO: item.CITEM_NO,
        CITEM_VERSION: item.CITEM_VERSION,
        CITEM_ID: item.CITEM_ID,
        CUSTOMER_CODE: item.CUSTOMER_CODE,
        CCUSTOMER_MODEL: item.CCUSTOMER_MODEL,
        CurrentProcessName: item.CurrentProcessName,
        CurrentProcessID: item.CurrentProcessId || 0,
      });
    });
    if (num > 0) {
      message.error({
        content: "送检数不能为0",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    // console.log("FQAReportsprocessid11", this.state);
    localStorage.setItem(
      "FQAReportsprocessid",
      JSON.stringify({
        CTEMPLATE_ID: this.state.mode,
        CITEM_NO: this.state.CITEM_NO,
        CPROCESS_ID: "4445209556600157",
        CUSER_CREATED: this.state.usercode,
        InspectOrder: arr,
        PlateType: this.state.PlateType,
      })
    );

    try {
      if (process.env.NODE_ENV == "development") {
        this.RedirectTo("/App/FQAReports/FQAReports");
        this.setState({ CITEM_NO: "" });
      } else {
        this.goToSecondPage("填写明细", "/App/FQAReports/FQAReports");
        this.setState({ CITEM_NO: "" });
      }
    } catch (exception) {
      Toast.info(exception.toString());
    }
  };

  render() {
    return (
      <div>
        <Card>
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
                  style={{ width: "50%" }}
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
                        this.onscan("1");
                      }}
                    />
                  }
                />
                <span
                  style={{
                    lineHeight: "35px",
                    flex: "0 0 auto",
                    marginLeft: 5,
                  }}
                >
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
                  paddingTop: 10,
                }}
              >
                <View style={{ width: "35%", fontSize: 18 }}>选择模板：</View>
                <Select
                  id="process"
                  allowClear
                  showSearch
                  style={{ width: "65%" }}
                  value={this.state.mode}
                  optionFilterProp="children"
                  onChange={(e) => {
                    this.modeChange(e);
                  }}
                  filterOption={(input, option) => {
                    console.log(option.children.includes(input));
                    return option.children.includes(input);
                  }}
                >
                  {this.state.modeList.length > 0 &&
                    this.state.modeList.map((item, index) => {
                      return (
                        <Select.Option
                          key={item.CTEMPLATE_ID}
                          value={item.CTEMPLATE_ID}
                        >
                          {item.CTEMPLATE_NAME}
                        </Select.Option>
                      );
                    })}
                </Select>
              </View>

              <View
                style={{
                  width: "100%",
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "center",
                  paddingTop: 10,
                }}
              >
                <View style={{ width: "35%", fontSize: 18 }}>板类型：</View>
                <Select
                  id="processSelect"
                  allowClear
                  showSearch
                  style={{ width: "65%" }}
                  value={this.state.PlateType}
                  optionFilterProp="children"
                  onChange={(e) => this.processChange(e)}
                >
                  <Select.Option value="批量板">批量板</Select.Option>
                  <Select.Option value="返工板">返工板</Select.Option>
                </Select>
              </View>

              {this.state.showView1 && this.state.PlateType != "返工板" ? (
                <View
                  style={{
                    width: "100%",
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "center",
                    paddingTop: 10,
                  }}
                >
                  <View style={{ width: "35%", fontSize: 18 }}>工单编号：</View>
                  <Input
                    // disabled
                    style={{ width: "65%" }}
                    value={this.state.wipcode}
                    ref={(ref) => (this.WipCodeInput = ref)}
                    placeholder="工单编号"
                    // onBlur={(e) => this.handleWipEnter(e)}
                    onPressEnter={(e) => this.handleWipEnter(e)}
                    onChange={(event) => this.handleWipChange(event)}
                    allowClear
                    id={"WipCodeInput"}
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
                    // addonBefore={<RightOutlined onClick={this.changepiker} />}  //查询工单列表按钮
                  />
                </View>
              ) : null}
              {this.state.PlateType == "返工板" ? (
                <View
                  style={{
                    width: "100%",
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "center",
                    paddingTop: 10,
                  }}
                >
                  <View style={{ width: "35%", fontSize: 18 }}>产品型号：</View>
                  <Input
                    // disabled
                    style={{ width: "65%" }}
                    value={this.state.CITEM_NO}
                    ref={(ref) => (this.WipCodeInput = ref)}
                    placeholder="产品型号"
                    // onBlur={(e) => this.handleWipEnter(e)}
                    // onPressEnter={(e) => this.handleWipEnter(e)}
                    onChange={(event) => this.handleWipChange1(event)}
                    allowClear
                    id={"CITEM_NO"}
                    // addonAfter={<img src={scanurl} width="25" height="25"
                    //     onClick={() => { this.onscan('2') }} />}
                    // addonBefore={<RightOutlined onClick={this.changepiker} />}  //查询工单列表按钮
                  />
                </View>
              ) : null}
            </div>
            <Divider style={{ borderBottom: "1px solid #000000" }} />
          </Card.Body>
        </Card>
        <div
          style={{
            overflow: "scroll",
            height: "400px",
            width: "100%",
            display: "flex",
            flexWrap: "wrap",
          }}
        >
          {this.state.dataSource.length > 0 &&
            this.state.dataSource.map((item, index) => {
              return (
                <Card style={{ width: "100%", paddingBottom: 60 }}>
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
                      产品型号：
                      <span style={{ color: "#669999" }}>{item.CITEM_NO}</span>
                    </div>
                    <div style={{ textAlign: "left" }}>
                      版本号：
                      <span style={{ color: "#669999" }}>
                        {item.CITEM_VERSION}
                      </span>
                    </div>
                    <div style={{ textAlign: "left" }}>
                      流程卡号：
                      <span style={{ color: "#669999" }}>{item.CMO_LOT}</span>
                    </div>
                    <div style={{ textAlign: "left" }}>
                      客户代码：
                      <span style={{ color: "#669999" }}>
                        {item.CUSTOMER_CODE}
                      </span>
                    </div>
                    <div style={{ textAlign: "left" }}>
                      工单数量：
                      <span style={{ color: "#669999" }}>{item.CPLAN_QTY}</span>
                    </div>
                    <div style={{ textAlign: "left" }}>
                      <span>
                        检验数量：
                        <InputNumber
                          // disabled
                          style={{ width: "70%" }}
                          value={item.CINSPECT_QTY}
                          placeholder="请输入送检数"
                          min={0}
                          formatter={(value) => `${value}`}
                          parser={(text) => (/^\d+$/.test(text) ? text : 0)}
                          onChange={(event) =>
                            this.handleInsectQtyChange(event, item)
                          }
                          allowClear
                        />
                      </span>
                    </div>
                  </Card.Body>
                </Card>
              );
            })}
        </div>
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
                  <CheckboxItem
                    key={item.CID}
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
                          流程卡：{item.CLOT}
                        </div>
                      </Card.Body>
                    </Card>
                  </CheckboxItem>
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
              style={{ width: "45%", height: "100%" }}
              inline
              size={"small"}
              className="am-button-borderfix"
              onClick={this.closeSearch}
            >
              关 闭
            </Button>
            <Button
              type="primary"
              style={{ width: "45%", height: "100%" }}
              inline
              size={"small"}
              className="am-button-borderfix"
              onClick={this.OK}
            >
              确定
            </Button>
          </div>
        </Modal>

        <div
          style={{
            display: "flex",
            justifyContent: "space-around",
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
            检验
          </Button>
        </div>
      </div>
    );
  }
}

const FQAReportsCom = createForm()(FQAReports);

export default connect((arg) => {
  return { ...arg };
})(FQAReportsCom);
