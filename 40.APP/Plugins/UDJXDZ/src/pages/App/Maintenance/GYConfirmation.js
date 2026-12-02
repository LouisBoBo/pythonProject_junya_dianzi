import React from "react";
import { connect } from "dva";
import { createForm } from "rc-form";

import { Button, Input, message, DatePicker, Table, Image, Select } from "antd";
import { Pagination, Icon, Modal } from "antd-mobile";
import * as maintenances from "../../../services/maintenances";
import Inherit from "../Inherit";
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment()
  .subtract(1, "day")
  .format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const { Search } = Input;

window.UpLoadBarCodeText = function(barcode) {
  //加载RN传过来的扫描数据
  if (window.callback != undefined) {
    window.callback.UpLoadBarCodeText(barcode);
  }
};
class GYConfirmation extends Inherit {
  constructor(props) {
    super(props);

    this.state = {
      selecteddata: [], //存储选中数据
      selectedRowKeys: [], //存储选中key
      open: false, //审核弹窗
      title: "", //名称
      startTime: sday, //开始日期
      endTime: eday, //结束日期
      process: "", //工序
      equip: "", //设备
      workshop: "", //车间
      optionList: [], //车间下拉框选项数组
      modalList: [],
      modal: false, //详情弹窗
      data1: [], //弹窗表格数据
      columns1: [
        {
          title: "项目名称",
          dataIndex: "CITEM_NAME",
          key: "CITEM_NAME",
          align: "center",
        },
        {
          title: "正常",
          dataIndex: "CINPUT_VALUE",
          key: "CINPUT_VALUE",
          align: "center",
        },
        {
          title: "异常",
          dataIndex: "CABNORMITY",
          key: "CABNORMITY",
          align: "center",
        },
        {
          title: "更换配件",
          dataIndex: "CSPARE_PART_SWAP",
          key: "CSPARE_PART_SWAP",
          align: "center",
        },
        {
          title: "配件型号",
          dataIndex: "PART_MODEL",
          key: "PART_MODEL",
          align: "center",
        },
        {
          title: "标准值",
          dataIndex: "CSTANDARD_VALUE",
          key: "CSTANDARD_VALUE",
          align: "center",
        },
        {
          title: "结果",
          dataIndex: "CRESULT",
          key: "CRESULT",
          align: "center",
        },
        {
          title: "附加图片",
          dataIndex: "FileLists",
          key: "FileLists",
          align: "center",
          render: (text, record) => {
            return (
              <span>
                {text.length > 0 &&
                  text.map((item, index) => {
                    return (
                      <Image
                        style={{ padding: 3 }}
                        key={index}
                        width={80}
                        height={80}
                        src={item.CFILE_BASE64}
                      />
                    );
                  })}
              </span>
            );
          },
        },
      ],
      current: 1, //当前页
      length: 20, // 每页条数
      total: 0, //总条数
      data: [], //表格数据
      columns: [
        {
          title: "车间",
          dataIndex: "CWC_PROCESS_NAME",
          key: "CWC_PROCESS_NAME",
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
          title: "任务类型",
          dataIndex: "CTASK_TYPE",
          key: "CTASK_TYPE",
          align: "center",
        },
        {
          title: "任务",
          dataIndex: "CTASK_TAG",
          key: "CTASK_TAG",
          align: "center",
        },
        {
          title: "执行状态",
          dataIndex: "CTASK_STATUS_ZH",
          key: "CTASK_STATUS_ZH",
          align: "center",
        },
        {
          title: "保养人",
          dataIndex: "CEMPOLYEE_NAME",
          key: "CEMPOLYEE_NAME",
          align: "center",
        },
        {
          title: "任务有效时间",
          dataIndex: "CTASK_STAND_TIME_S",
          key: "CTASK_STAND_TIME_S",
          width: 180,
          align: "center",
          render: (text, record) => {
            return (
              <div>{`${moment(record.CTASK_STAND_TIME_S).format(
                "YYYY-MM-DD HH:mm:ss"
              )} ~ ${moment(record.CTASK_STAND_TIME_E).format(
                "YYYY-MM-DD HH:mm:ss"
              )}`}</div>
            );
          },
        },
        {
          title: "点检时间",
          dataIndex: "CINSPECTION_TIME",
          key: "CINSPECTION_TIME",
          align: "center",
          render: (text) => {
            return <div>{moment(text).format("YYYY-MM-DD HH:mm:ss")}</div>;
          },
        },
        {
          title: "点检结果",
          dataIndex: "CRESULT",
          fixed: "right",
          key: "CRESULT",
          align: "center",
          render: (text, record) => {
            return (
              <div style={{ color: text == "NG" ? "red" : "" }}>{text}</div>
            );
          },
        },
      ],
    };
  }

  //DOM加载完成s
  componentDidMount() {
    this.initUser(this);
    // this.GetWork()
    if (new Date().getHours() >= 8 && new Date().getHours() <= 20) {
      this.setState(
        {
          startTime: moment().format("YYYY-MM-DD 08:00:00"),
          endTime: moment().format("YYYY-MM-DD 20:00:00"),
        },
        () => {
          this.GetWork();
          ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetWork();
            this.GetData();
          };
        }
      );
    } else if (new Date().getHours() <= 8 && new Date().getHours() >= 0) {
      this.setState(
        {
          startTime: moment()
            .subtract(1, "day")
            .format("YYYY-MM-DD 20:00:00"),
          endTime: moment().format("YYYY-MM-DD 08:00:00"),
        },
        () => {
          // this.GetWork()
          ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetWork();
            this.GetData();
          };
        }
      );
    } else if (new Date().getHours() > 20) {
      this.setState(
        {
          startTime: moment().format("YYYY-MM-DD 20:00:00"),
          endTime: moment()
            .add(1, "day")
            .format("YYYY-MM-DD 08:00:00"),
        },
        () => {
          // this.GetWork()
          ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetWork();
            this.GetData();
          };
        }
      );
    }
  }
  //接收用户数据
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    this.UserName = data[1];
    this.UserCode = data[0];
  };
  //获取车间选项
  GetWork() {
    maintenances.GetWcData().then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        this.setState({ optionList: res.data });
      } else {
      }
    });
  }
  //获取记录
  GetData = () => {
    // message.error(this.UserCode);
    let params = {
      ProcessName: this.state.workshop,
      WCName: this.state.equip,
      TempName: this.state.process,
      StartTime: this.state.startTime,
      EndTime: this.state.endTime,
      PageIndex: this.state.current,
      PageSize: this.state.length,
      Classes: 1,
      Result: "",
      UserName: this.UserCode != "SYS" ? this.UserCode : "00010091",
      checkName: "",
    };
    maintenances.GYGetNoCheckTaskLog(params).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        // message.success(this.UserCode);
        let arr = [];
        if (res.data.length > 0) {
          res.data.forEach((element) => {
            arr.push({ ...element, key: element.CID });
          });
        }
        this.setState({ data: arr, total: res.total });
      }
    });
  };
  //获取记录详情
  GetRecordData = (id) => {
    maintenances.ProductionGetLogDINFO({ HID: id }).then((res) => {
      if (res == undefined) return;
      if (res.Success) {
        let arr = [];
        if (res.data.length > 0) {
          res.data.forEach((element) => {
            arr.push({ ...element, key: element.CID });
          });
        }
        this.setState({ data1: arr });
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
      { startTime: moment(value).format("YYYY-MM-DD HH:mm:ss"), current: 1 },
      () => {
        this.GetData();
      }
    );
  };
  //确定选择的结束时间
  onOK1 = (value) => {
    this.setState(
      { endTime: moment(value).format("YYYY-MM-DD HH:mm:ss"), current: 1 },
      () => {
        this.GetData();
      }
    );
  };
  // 设置开始日期不能选择的时间
  disabledStartDate = (current) => {
    if (this.state.endTime) {
      return (
        current > Date.now() || current > new Date(this.state.endTime).getTime()
      );
    } else {
      return current > Date.now();
    }
  };
  // 设置结束不能选择的时间
  disabledEndDate = (current) => {
    return (
      current < new Date(this.state.startTime).getTime() || current > Date.now()
    );
  };
  //点击上/下一页
  ChangePage = (e) => {
    this.setState({ current: e }, () => {
      this.GetData();
    });
  };
  //点击行
  rowClick = (e, record) => {
    this.setState({ modal: true }, () => {
      this.GetRecordData(record.CID);
    });
  };
  //关闭弹窗
  onClose = () => {
    this.setState({ modal: false });
  };
  //选择车间回调函数
  ChangeSelect = (e) => {
    localStorage.setItem("workshop", e);
    this.setState({ workshop: e, current: 1 }, () => {
      this.GetData();
    });
  };
  //车间下拉框可搜索时输入的内容
  SelectSearch = (e) => {};

  //扫描二维码，通过APP壳调用摄像头
  onscan = (index) => {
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
    this.setState({ equip: barcode, current: 1 }, () => {
      this.GetData();
    });
  };
  ChangeModal = (e) => {
    if (e == undefined || e == null || e == "") {
      e = 0;
    }
    this.setState({ process: e }, () => {
      this.GetData();
    });
  };
  //checkbox选择变化
  onSelectChange = (keys) => {
    console.log("选择", keys, this.state.selectedRowKeys);
    if (!this.state.bool) {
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
      this.state.bool = false;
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
      this.state.bool = true;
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
    maintenances.GYInspectionCheck(data).then((res) => {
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
  //不执行维护
  pass = (title) => (e) => {
    // 使用高阶函数返回事件处理器
    title = "是否" + title;
    e.preventDefault();
    this.setState({ open: true, title: title });
  };
  render() {
    return (
      <div
        style={{
          fontSize: 17,
          display: "flex",
          flexDirection: "column",
          height: "98vh",
        }}
      >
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
            onChange={(value, dateString) => this.onChange1(value, dateString)}
            disabledDate={(startValue) => this.disabledStartDate(startValue)}
            value={moment(this.state.startTime, dateFormat)}
            onOk={this.onOK}
            allowClear={false}
            format={dateFormat}
          />
          到:
          <DatePicker
            placeholder="结束时间"
            onOk={this.onOK1}
            onChange={(value, dateString) => this.onChange2(value, dateString)}
            disabledDate={(endValue) => this.disabledEndDate(endValue)}
            value={moment(this.state.endTime, dateFormat)}
            format={dateFormat}
            allowClear={false}
          />
        </div>
        <div style={{ paddingTop: 10, fontSize: 18 }}>
          <span> 车间：</span>
          <span>
            <Select
              allowClear
              showSearch
              optionFilterProp="children"
              style={{ width: "80%" }}
              onChange={(e) => this.ChangeSelect(e)}
              filterOption={(input, option) => {
                return option.children.includes(input);
              }}
              onSearch={this.SelectSearch}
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
          </span>
        </div>

        <div style={{ paddingTop: 10 }}>
          <span>模板：</span>
          <Input
            optionFilterProp="children"
            style={{ width: "80%", fontSize: 17 }}
            value={this.state.process}
            placeholder="请输入设备保养模版"
            onPressEnter={(e) => {
              this.setState({ current: 1 }, () => {
                this.GetData();
              });
            }}
            onChange={(e) => {
              this.setState({ process: e.target.value }, () => {
                this.GetData();
              });
            }}
            allowClear
          />
        </div>

        <div style={{ paddingTop: 10 }}>
          <span>设备：</span>
          <span>
            <Input
              // disabled
              style={{ width: "80%", fontSize: 17 }}
              value={this.state.equip}
              ref={(ref) => (this.EquipCodeInput = ref)}
              placeholder="请输入或扫描设备编号或名称"
              onPressEnter={(e) => {
                this.setState({ current: 1 }, () => {
                  this.GetData();
                });
              }}
              onChange={(e) => {
                this.setState({ equip: e.target.value }, () => {
                  this.GetData();
                });
              }}
              allowClear
              id={"EquipCodeInput"}
            />
          </span>
        </div>
        <div style={{ flex: 1, paddingTop: 10 }}>
          <Table
            columns={this.state.columns}
            dataSource={this.state.data}
            size="small"
            pagination={false}
            rowSelection={{
              type: "checkbox",
              selectedRowKeys: this.state.selectedRowKeys,
              onChange: (keys) => this.onSelectChange(keys),
              onSelect: (record, selected) => this.onSelect(record, selected),
              onSelectAll: (e, v, n) => this.onSelectAll(e, v, n),
            }}
            scroll={{ x: 1500, y: 400 }}
            bordered
            onRow={(record) => {
              return {
                onClick: (event) => {
                  this.rowClick(event, record);
                },
              };
            }}
          />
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
        </div>
        <Modal
          popup
          visible={this.state.modal}
          onClose={this.onClose}
          className="CSSMODAL"
          animationType="slide-up"
        >
          <Table
            columns={this.state.columns1}
            dataSource={this.state.data1}
            size="small"
            style={{ height: 400 }}
            pagination={false}
            scroll={{ x: 1600, y: 400 }}
            bordered
          />
        </Modal>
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
                this.setState({ open: false });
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
      </div>
    );
  }
}

const GYConfirmationCom = createForm()(GYConfirmation);

export default connect((arg) => {
  return { ...arg };
})(GYConfirmationCom);
