import React from "react";
import { connect } from "dva";
import { createForm } from "rc-form";
import {
  Button,
  Input,
  message,
  DatePicker,
  Table,
  Image,
  Select,
  Spin,
} from "antd";
import { Icon, Modal } from "antd-mobile";
import * as ProcessInspectdata from "./Api";
import Inherit from "../Inherit";
import scanurl from "../../../assets/img/scan.png";
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment()
  .subtract(1, "day")
  .format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const { Search } = Input;
var bool = false;

window.UpLoadBarCodeText = function(barcode) {
  //加载RN传过来的扫描数据
  if (window.callback != undefined) {
    window.callback.UpLoadBarCodeText(barcode);
  }
};

window.Refresh = function() {
  //刷新页面
  if (window.callback != undefined) {
    window.callback.Refresh();
  }
};

let key = 0;
class QualityInspection extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      selecteddata: [], //存储选中数据
      selectedRowKeys: [], //存储选中key
      open: false, //弹窗开关
      open1: false, //测试弹窗开关
      explain: "", //审核说明
      title: "", //标题
      startTime: sday, //开始日期
      endTime: eday, //结束日期
      process: "", //工序
      equip: "", //设备
      temp: "", //模板
      result: "",
      workshop: "", //车间
      optionList: [], //车间下拉框选项数组
      spinning: false,
      current: 1, //当前页
      length: 20, // 每页条数
      total: 0, //总条数
      data: [], //表格数据
      columns: [
        {
          title: "车间",
          dataIndex: "CWC_PROCESS_NAME",
          key: "CWC_PROCESS_NAME",
          width: 100,
          align: "center",
        },
        {
          title: "设备",
          dataIndex: "CWC_NAME",
          key: "CWC_NAME",
          align: "center",
        },
        {
          title: "模板",
          dataIndex: "CTEMP_NAME",
          key: "CTEMP_NAME",
          align: "center",
        },
        {
          title: "任务",
          dataIndex: "CTASK_TAG",
          key: "CTASK_TAG",
          width: 120,
          align: "center",
        },
        {
          title: "点检结果",
          dataIndex: "CEMPOLYEE_NAME",
          key: "CEMPOLYEE_NAME",
          align: "center",
          render: (text, record) => {
            return (
              <div>
                <div style={{ textAlign: "left" }}>
                  <span style={{ color: record.CRESULT == "NG" ? "red" : "" }}>
                    {record.CRESULT}
                  </span>
                </div>
              </div>
            );
          },
        },

        {
          title: "执行状态",
          dataIndex: "CTASK_STATUS_ZH",
          key: "CTASK_STATUS_ZH",
          align: "center",
        },
        {
          title: "任务类型",
          dataIndex: "CTASK_TYPE",
          key: "CTASK_TYPE",
          align: "center",
        },

        {
          title: "任务有效时间",
          dataIndex: "CTASK_STAND_TIME_S",
          key: "CTASK_STAND_TIME_S",
          align: "center",
          render: (text, record) => {
            return (
              <div>
                <div style={{ textAlign: "left" }}>
                  任务有效时间：
                  <span style={{ color: "#669999" }}>{`${moment(
                    record.CTASK_STAND_TIME_S
                  ).format("YYYY-MM-DD HH:mm:ss")} ~ ${moment(
                    record.CTASK_STAND_TIME_E
                  ).format("YYYY-MM-DD HH:mm:ss")}`}</span>
                </div>
              </div>
            );
          },
        },

        {
          title: "点检人",
          dataIndex: "CEMPOLYEE_NAME",
          key: "CEMPOLYEE_NAME",
          align: "center",
        },

        {
          title: "点检时间",
          dataIndex: "CWC_PROCESS_NAME",
          key: "CWC_PROCESS_NAME",
          align: "center",
          render: (text, record) => {
            return (
              <div>
                <div style={{ textAlign: "left" }}>
                  <span style={{ color: "#669999" }}>
                    {moment(record.CINSPECTION_TIME).format(
                      "YYYY-MM-DD HH:mm:ss"
                    )}
                  </span>
                </div>
              </div>
            );
          },
        },
      ],
    };
  }
  //接收用户数据
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    this.UserName = data[1];
    this.UserCode = data[0];
  };
  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    this.GetData(); // 添加这行确保IP设置后立即获取数据
  };
  //刷新数据
  Refresh() {
    this.setState(
      {
        startTime: sday, //开始日期
        endTime: eday, //结束日期
        process: "", //工序
        equip: "", //设备
        temp: "", //模板
      },
      () => {
        this.GetData();
      }
    );
  }
  //DOM加载完成s
  componentDidMount() {
    if (new Date().getHours() >= 8 && new Date().getHours() <= 20) {
      this.setState(
        {
          startTime: moment().format("YYYY-MM-DD"),
          endTime: moment().format("YYYY-MM-DD"),
        },
        () => {
          ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetData();
          };
        }
      );
    } else if (new Date().getHours() <= 8 && new Date().getHours() >= 0) {
      this.setState(
        {
          startTime: moment()
            .subtract(1, "day")
            .format("YYYY-MM-DD"),
          endTime: moment().format("YYYY-MM-DD"),
        },
        () => {
          ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetData();
          };
        }
      );
    } else if (new Date().getHours() > 20) {
      this.setState(
        {
          startTime: moment().format("YYYY-MM-DD"),
          endTime: moment()
            .add(1, "day")
            .format("YYYY-MM-DD"),
        },
        () => {
          ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetData();
          };
        }
      );
    }
  }
  //退回修改
  update = (record) => {
    localStorage.setItem("updateid", JSON.stringify(record));
    try {
      if (process.env.NODE_ENV == "development") {
        this.RedirectTo("/App/QualityInspection/Update");
      } else {
        this.goToSecondPage("详情", "/App/QualityInspection/Update");
        // this.RedirectTo('/App/QualityInspection/Update');

        // this.goToThirdPage("详情", "/App/QualityInspection/Update");
      }
    } catch (exception) {
      Toast.info(exception.toString());
    }
  };
  //获取记录
  GetData = () => {
    let params = {
      ProcessName: this.state.workshop,
      WCName: this.state.equip,
      TempName: this.state.temp,
      StartTime: this.state.startTime,
      EndTime: this.state.endTime,
      Result: "",
      pageIndex: 1,
      pageSize: 100,
      UserName: this.UserCode != "SYS" ? this.UserCode : "00001542", //登录人 this.UserCode?this.UserCode : "00007747"
      checkName: "", //点检人
      Classes: 1, //0:全部 1:每班第一次点检
    };
    this.setState({ spinning: true });
    // this.setState({ open1: true });

    ProcessInspectdata.GetNoIpqcCheckTaskLogByShiftA(params).then((res) => {
      this.setState({ spinning: false });
      if (res == undefined) return;
      //   console.log(res);
      if (res.Success) {
        let arr = [];
        if (res.data.length > 0) {
          res.data.forEach((element) => {
            arr.push({ ...element, key: element.CID });
          });
        }
        this.setState({ data: arr, total: res.total, spinning: false });
      }
    });
  };
  //获取开始时间
  onChange1 = (value, dateString) => {
    this.setState({ startTime: dateString }, () => {
      this.GetData();
    });
  };
  //获取结束时间
  onChange2 = (value, dateString) => {
    this.setState({ endTime: dateString }, () => {
      this.GetData();
    });
  };
  //确定选择的开始时间
  onOK = (value) => {
    this.setState(
      { startTime: moment(value).format("YYYY-MM-DD"), current: 1 },
      () => {
        this.GetData();
      }
    );
  };
  //确定选择的结束时间
  onOK1 = (value) => {
    this.setState(
      { endTime: moment(value).format("YYYY-MM-DD"), current: 1 },
      () => {
        this.GetData();
      }
    );
  };
  //选择车间回调函数
  ChangeSelect = (e) => {
    if (e == undefined) {
      e = "";
    }
    // console.log("workshop", e);
    this.setState({ workshop: e, current: 1 }, () => {
      this.GetData();
    });
  };
  //车间下拉框可搜索时输入的内容
  SelectSearch = (e) => {
    console.log("selectsearch", e);
  };
  ChangeModal = (e) => {
    console.log(e);
    if (e == undefined || e == null || e == "") {
      e = 0;
    }
    this.setState({ process: e }, () => {
      this.GetData();
    });
  };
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
  //接收扫描条码数据
  UpLoadBarCodeText = (barcode) => {
    if (key == "1") {
      this.setState({ equip: barcode, current: 1 }, () => {
        this.GetData();
      });
    } else {
      this.setState({ temp: barcode, current: 1 }, () => {
        this.GetData();
      });
    }
  };
  //点击上/下一页
  ChangePage = (e) => {
    this.setState({ current: e }, () => {
      this.GetData();
    });
  };
  //查询
  confirm = () => {
    this.setState({ current: 1 }, () => {
      this.GetData();
    });
  };
  //checkbox选择变化
  onSelectChange = (keys) => {
    console.log("选择", keys, this.state.selectedRowKeys);
    if (!bool) {
      let selectarr = [...new Set([...this.state.selectedRowKeys, ...keys])];
      let arr = this.state.selecteddata;
      let arr1 = [];
      if (keys.length > 0) {
        if (this.state.data.length > 0) {
          this.state.data.forEach((ele) => {
            keys.forEach((item) => {
              if (ele.key == item) {
                arr1.push(ele);
              }
            });
          });
        }
        if (arr1.length > 0) {
          arr1.forEach((item) => {
            if (!arr.includes(item)) {
              arr.push(item);
            }
          });
        }
      }
      let res = [];
      arr.forEach((item) => {
        if (typeof item === "object" && item !== null) {
          const tmp = res.filter(
            (i) => JSON.stringify(i) === JSON.stringify(item)
          );
          if (tmp.length === 0) {
            res.push(item);
          }
        }
      });
      this.setState({ selectedRowKeys: selectarr, selecteddata: res });
    } else {
      bool = false;
    }
  };
  //单选
  onSelect = (record, selected) => {
    // console.log('单选',tasks);
    if (!selected) {
      const index = this.state.selectedRowKeys.findIndex(
        (item) => item === record.CID
      );
      this.setState({
        selectedRowKeys: this.state.selectedRowKeys.splice(index, 1),
        selecteddata: this.state.selecteddata.splice(index, 1),
      });
    }
    console.log("selectedRowKeys", this.state.selectedRowKeys);
  };
  //全选
  onSelectAll = (selected, selectedRows, changeRows) => {
    console.log("全选", selected, selectedRows, changeRows);
    if (!selected) {
      bool = true;
      const unSelectedobj = {};
      for (let item of changeRows) {
        unSelectedobj[item.CID] = item.CID;
      }
      const selectarr = [...this.state.selectedRowKeys];
      const arr = [...this.state.selecteddata];
      let count = 0;
      let len = changeRows.length;
      for (let i = 0; i <= selectarr.length; i++) {
        const ele = selectarr[i];
        if (count == len) {
          break;
        }
        if (unSelectedobj[ele]) {
          selectarr.splice(i, 1);
          arr.splice(i, 1);
          i--;
          count++;
        }
      }
      console.log(selectarr);
      this.setState({ selectedRowKeys: selectarr, selecteddata: arr });
    }
  };
  // 提交
  submitForm() {
    if (!this.state.flag) {
      this.setState({ flag: true });
      setTimeout(() => {
        this.setState({ flag: false });
      }, 5000);
    }
    let json = [];
    this.state.selectedRowKeys.forEach((item) => {
      json.push({
        HID: item,
        CreateTask: item.CRESULT == "NG" ? true : false,
      });
    });
    this.setState({ spinning: true });
    let data = {};
    if (this.state.title === "是否通过") {
      data = {
        CheckStatus: "1",
        CheckRemark: this.explain,
        HidArr: json,
      };
    } else {
      data = {
        CheckStatus: "2",
        CheckRemark: this.explain,
        HidArr: json,
      };
    }
    ProcessInspectdata.InspectionCheck(data).then((res) => {
      this.setState({ open: false });
      if (res.Success) {
        message.success(res.msg);
        this.setState(
          {
            selectedRowKeys: [],
            selecteddata: [],
            remark: "",
            open: false,
            temp: "", //模板
            equip: "",
            process: "",
            processList: [],
            current: 1,
          },
          () => {
            this.GetData();
          }
        );
      }
    });
  }
  // 驳回
  refuse() {
    const records = this.$refs.xTable1.getCheckboxRecords();
    if (records.length == 0) {
      return this.$message.error("请选择模板类型");
    } else {
      this.showProModal = true;
      this.title = "驳回";
    }
  }
  //不执行维护
  pass = (title) => (e) => {
    // 使用高阶函数返回事件处理器
    title = "是否" + title;
    e.preventDefault();
    this.setState({ open: true, title: title });
  };
  onClose = () => {
    this.setState({ open: false, explain: "", open1: false }); // 重置说明
  };
  render() {
    return (
      <div id="page" style={{ height: "100vh", fontSize: 16 }}>
        <div id="hd">
          <div
            style={{
              display: "flex",
              justifyContent: "space-around",
              alignItems: "center",
            }}
          >
            从:
            <DatePicker
              placeholder="开始时间"
              onChange={(value, dateString) =>
                this.onChange1(value, dateString)
              }
              // disabledDate={(startValue) => this.disabledStartDate(startValue)}
              value={moment(this.state.startTime, dateFormat)}
              onOk={this.onOK}
              allowClear={false}
              format={dateFormat}
              showTime={{
                format: "HH:mm",
              }}
            />
            到:
            <DatePicker
              placeholder="结束时间"
              showTime={{
                format: "HH:mm",
              }}
              onOk={this.onOK1}
              onChange={(value, dateString) =>
                this.onChange2(value, dateString)
              }
              // disabledDate={(endValue) => this.disabledEndDate(endValue)}
              value={moment(this.state.endTime, dateFormat)}
              format={dateFormat}
              allowClear={false}
            />
          </div>
          {/* <div
            style={{ display: "flex", alignItems: "center", marginTop: "10px" }}
          >
            <span style={{ width: "18%" }}> 车间：</span>
            <Select
              allowClear
              showSearch
              optionFilterProp="children"
              placeholder="请选择车间"
              style={{ width: "80%" }}
              onChange={(e) => this.ChangeSelect(e)}
            >
              {this.state.optionList.length > 0 &&
                this.state.optionList.map((item, index) => {
                  return (
                    <Select.Option key={index} value={item.Code}>
                      {item.Name}
                    </Select.Option>
                  );
                })}
            </Select>
          </div> */}

          <div
            style={{ display: "flex", alignItems: "center", marginTop: "10px" }}
          >
            <span style={{ width: "18%" }}>设备：</span>
            <Input
              // disabled
              style={{ width: "80%", fontSize: 17 }}
              value={this.state.equip}
              ref={(ref) => (this.EquipCodeInput = ref)}
              placeholder="请输入或扫描设备"
              onBlur={(e) => {
                this.setState({ current: 1 }, () => {
                  this.GetData();
                });
              }}
              onPressEnter={(e) => {
                this.setState({ current: 1 }, () => {
                  this.GetData();
                });
              }}
              onChange={(e) => {
                this.setState({ equip: e.target.value });
              }}
              allowClear
              id={"EquipCodeInput"}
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
          </div>
          <div
            style={{ display: "flex", alignItems: "center", marginTop: "10px" }}
          >
            <span style={{ width: "18%" }}>模板：</span>
            <Input
              // disabled
              style={{ width: "80%", fontSize: 17 }}
              value={this.state.temp}
              ref={(ref) => (this.tempCodeInput = ref)}
              placeholder="请输入或扫描模板"
              onBlur={(e) => {
                this.setState({ current: 1 }, () => {
                  this.GetData();
                });
              }}
              onPressEnter={(e) => {
                this.setState({ current: 1 }, () => {
                  this.GetData();
                });
              }}
              onChange={(e) => {
                this.setState({ temp: e.target.value });
              }}
              allowClear
              id={"tempCodeInput"}
              suffix={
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
          </div>
          <div style={{ paddingTop: "2vh" }}>
            <Button type="primary" block onClick={this.confirm}>
              查询
            </Button>
          </div>
        </div>
        <div id="bd" style={{ height: "55vh" }}>
          <Table
            columns={this.state.columns}
            dataSource={this.state.data}
            size="small"
            scroll={{ y: "55vh", x: 2000 }}
            rowSelection={{
              type: "checkbox",
              selectedRowKeys: this.state.selectedRowKeys,
              onChange: (keys) => this.onSelectChange(keys),
              onSelect: (record, selected) => this.onSelect(record, selected),
              onSelectAll: (e, v, n) => this.onSelectAll(e, v, n),
            }}
            bordered
          />
        </div>
        <div
          style={{
            position: "fixed",
            bottom: "0px",
            width: "100%",
            height: "100px",
          }}
        ></div>
        <div
          style={{
            position: "fixed",
            bottom: "0",
            width: "100%",
            height: "50px",
          }}
        >
          <Button
            style={{ height: "50px", width: "50%", color: "red" }}
            block
            onClick={this.pass("驳回")}
          >
            驳回
          </Button>
          <Button
            type="primary"
            style={{ height: "50px", width: "50%" }}
            block
            onClick={this.pass("通过")}
          >
            通过
          </Button>
        </div>
        <Modal
          visible={this.state.open}
          transparent
          maskClosable={false}
          onClose={this.onClose}
          title={this.state.title}
          footer={[
            {
              text: "取消",
              onPress: () => {
                this.onClose();
              },
            },
            {
              text: "确定",
              onPress: () => {
                this.submitForm();
              },
            },
          ]}
        >
          <span>{this.state.title}</span>
        </Modal>
        <Modal
          visible={this.state.open1}
          transparent
          maskClosable={false}
          onClose={this.onClose}
          title={this.state.title}
          footer={[
            {
              text: "取消",
              onPress: () => {
                this.onClose();
              },
            },
            {
              text: "确定",
              onPress: () => {
                this.submitForm();
              },
            },
          ]}
        >
          <span>{this.state.title}</span>
        </Modal>
        <div style={{ position: "absolute", top: "40%", left: "42%" }}>
          <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
        </div>
      </div>
    );
  }
}
const QualityInspectionCom = createForm()(QualityInspection);
export default connect((arg) => {
  return { ...arg };
})(QualityInspectionCom);
