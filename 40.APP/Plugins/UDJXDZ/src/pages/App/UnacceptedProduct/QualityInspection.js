import Inherit from "../Inherit"; //引入继承的类
import styles from "./Query.less";
import scanurl from "../../../assets/img/scan.png";
import { Modal, View, Toast, Pagination, Icon } from "antd-mobile";
import * as QualityInspection from "./Api";
import { Input, Button, Spin, DatePicker, Select, message, Table } from "antd";
import moment from "moment";
const { TextArea } = Input;

const imgData = [];
const Alert = Modal.alert;
window.PressRight = () => {
  if (window.callback != undefined) {
    window.callback.PressRight();
  }
};
window.UpLoadBarCodeText = function(barcode) {
  //加载RN传过来的扫描数描
  // alert(barcode);
  window.callback.UpLoadBarCodeText(barcode);
};
const dateFormat = "YYYY-MM-DD"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment()
  .subtract(1, "month")
  .format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const startFormat = "YYYY-MM-DD";
export default class RepairRequest extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      bool: true, //
      open: false, //审核弹窗
      startTime: sday, //开始日期
      endTime: eday, //结束日期
      selecteddata: [], //存储选中数据
      selectedRowKeys: [], //存储选中key
      options2: [],
      options3: [],
      CLOT_List: [],
      workOrder: [],
      dataList: [],
      current: 1, //当前页
      length: 5, // 每页条数
      total: 0, //总条数
      data: {
        FinishStatus: "2", // 1:已完成 0：未完成 2：全部
        LoginUserName: "", //登录名
        ProcessName: "", //发起工序
        ItemNo: "", //产品/批次
        LotNo: "", //Lot卡号
        AbnormalType: "", //异常类型
        DefectType: "", //DefectType
        ApplyName: "", //申请人
        QaulityJudge: "", //品质判断
        SeverityLevel: "", //验证程度
        ResBelong: "", //责任归属
        HandSuggest: "", //处理意见
        CurrNodeName: "", //当前环节
        CurrStatus: "0", //1:处理中 2：已结案 3：审批中 4：审批完成
      },
      columns: [
        {
          width: 100,
          title: "车间",
          dataIndex: "CWC_PROCESS_NAME",
          key: "CWC_PROCESS_NAME",
          align: "center",
        },
        {
          width: 100,
          title: "设备",
          dataIndex: "CWC_NAME",
          key: "CWC_NAME",
          align: "center",
        },
        {
          width: 200,
          title: "模板",
          dataIndex: "CTEMP_NAME",
          key: "CTEMP_NAME",
          align: "center",
        },
        {
          width: 120,
          title: "任务",
          dataIndex: "CTASK_TAG",
          key: "CTASK_TAG",
          align: "center",
        },
        {
          width: 100,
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
          width: 100,
          title: "执行状态",
          dataIndex: "CTASK_STATUS_ZH",
          key: "CTASK_STATUS_ZH",
          align: "center",
        },
        {
          width: 100,
          title: "任务类型",
          dataIndex: "CTASK_TYPE",
          key: "CTASK_TYPE",
          align: "center",
        },

        {
          width: 250,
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
          width: 100,
          title: "点检人",
          dataIndex: "CEMPOLYEE_NAME",
          key: "CEMPOLYEE_NAME",
          align: "center",
        },

        {
          width: 100,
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
  //接收服务中间件IP
  ReciveIp = (ip) => {
    //alert(ip)
    global.constants.serverip = ip;
    this.init();
  };

  componentDidMount() {
    this.initUser(this);
    var h = document.body.scrollHeight;
    //监听页面尺寸变化
    window.addEventListener("resize", () => {
      // 解决键盘弹起后遮挡输入框的问题
      // if (document.activeElement.tagName == "INPUT" || document.activeElement.tagName == "TEXTAREA") {
      //   window.setTimeout(function () {
      //     document.activeElement.scrollIntoViewIfNeeded();
      //   }, 0);
      // }
      // //解决键盘弹起把固定在底部的按钮顶上去的问题
      // const bottomBtn = document.querySelector("#inputsubmit");
      // if (document.body.scrollHeight < h) {
      //   bottomBtn.style.display = "none";
      // }
      // else {
      //   bottomBtn.style.display = "block";
      // }
    });
    //聚焦第一个输入框
    this.RequestFocus(() => {});
    //PC端调试
    if (process.env.NODE_ENV == "development") {
      this.init();
    }
  }
  init = () => {
    this.GetCprocessNoItems();
    this.GetCitemIdItems("");
    this.GetMos("");
    this.GetProcessList("");
    this.onSubmit();
  };
  CNG_TYPE = (val) => {
    let obj = {
      "0": "来料",
      "1": "制程",
      "2": "FQA",
      "3": "客诉",
      "4": "退货",
      "5": "其他",
    };
    return obj[val];
  };
  CCURR_STATUS = (val) => {
    let obj = {
      "0": "未提交",
      "1": "处理中",
      "2": "审批中",
      "3": "审批完成",
    };
    return obj[val];
  };
  open = (row) => {
    console.log(row);
    QualityInspection.GetBillDetail({ id: row.CID }).then((res) => {
      if (res.Success) {
        localStorage.setItem("ApprovalListData1", JSON.stringify(res.data));
        localStorage.setItem("ApprovalListData", JSON.stringify(row));
        if (process.env.NODE_ENV == "development") {
          this.RedirectTo("/App/UnacceptedProduct/Particulars");
        } else {
          this.goToSecondPage("查看详情", "/App/UnacceptedProduct/Particulars");
        }
      } else {
        message.error(res.msg);
      }
    });
  };
  //获取二维码返回的信息
  UpLoadBarCodeText = (barcode) => {};

  PressRight() {}

  // 删除图片
  DelImage = (index, fs) => {};
  onSegChange = (e) => {
    const index = e.nativeEvent.selectedSegmentIndex;
    this.setState({
      multiple: index === 1,
    });
  };

  onChange = (e, type) => {
    let text = e?.target ? e.target.value : e;
    this.setState(
      (prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          [type]: text, // 更新 CAPPLICANT_TIME
        },
      }),
      () => {}
    );
  };
  GetCprocessNoItems = (e) => {
    QualityInspection.GetCprocessNoItems(e || "").then((res) => {
      if (res.Success) {
        this.setState(
          {
            options2: res.data,
          },
          () => {}
        );
      } else {
        this.setState(
          {
            options2: [],
          },
          () => {}
        );
      }
    });
  };
  GetProcessList = (e) => {
    QualityInspection.GetProcessList(e || "").then((res) => {
      if (res.Success) {
        this.setState(
          {
            options3: res.data,
          },
          () => {}
        );
      } else {
        this.setState(
          {
            options3: [],
          },
          () => {}
        );
      }
    });
  };
  GetCitemIdItems = (val) => {
    let params = {
      condition: val,
      number: 100,
    };
    QualityInspection.GetCitemIdItems(params).then((res) => {
      if (res.Success) {
        this.setState({
          CLOT_List: res.data,
        });
      } else {
        this.setState({
          CLOT_List: [],
        });
      }
    });
  };
  GetMos = (val) => {
    let params = {
      condition: val,
      number: 100,
    };
    QualityInspection.GetMos(params).then((res) => {
      if (res.Success) {
        this.setState({
          workOrder: res.data,
        });
      } else {
        this.setState({
          workOrder: [],
        });
      }
    });
  };
  //点击上/下一页
  ChangePage = (e) => {
    this.setState({ current: e }, () => {
      this.onSubmit();
    });
  };
  onSubmit = () => {
    const params = {
      ProcessName: this.state.workshop,
      WCName: this.state.equip,
      TempName: this.state.temp,
      StartTime: this.state.startTime,
      EndTime: this.state.endTime,
      Result: "",
      pageIndex: 1,
      pageSize: 100,
      UserName: this.UserCode != "SYS" ? this.UserCode : "00001542", //登录人 this.UserCode != "SYS" ? this.UserCode : "00001542",
      checkName: "", //点检人
      Classes: 1, //0:全部 1:每班第一次点检
    };
    QualityInspection.GetNoIpqcCheckTaskLogByShiftA(params).then((res) => {
      //   this.setState({ spinning: false });
      if (res == undefined) return;
      if (res.Success) {
        let arr = [];
        if (res.data.length > 0) {
          res.data.forEach((element) => {
            arr.push({ ...element, key: element.CID });
          });
        }
        this.setState({ dataList: arr, total: res.total });
      } else {
        this.setState({ dataList: [] });
        message.error(res.msg);
      }
    });
  };
  onChangeBegin = (date, dateString) => {
    this.setState(
      (prevState) => ({
        [dateString]: date.format(startFormat),
      }),
      () => {}
    );
  };
  //接收用户数据
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    this.UserName = data[1];
    this.UserCode = data[0];
  };
  commit = () => {};

  clear = () => {
    this.setState({});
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
    QualityInspection.InspectionCheck(data).then((res) => {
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
            this.onSubmit();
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
      <div className={styles.container}>
        <div className={styles.box}>
          <View>
            <View className={styles.flex}>
              <span className={styles.title} style={{ flex: "0 0 auto" }}>
                日期：
              </span>
              <DatePicker
                placeholder="开始时间"
                onChange={(e) => {
                  this.onChangeBegin(e, "startTime");
                }}
                value={moment(this.state.startTime, dateFormat)}
                onOk={this.onOK}
                allowClear={false}
                format={dateFormat}
              />
              到:
              <DatePicker
                placeholder="结束时间"
                onChange={(e) => {
                  this.onChangeBegin(e, "endTime");
                }}
                value={moment(this.state.endTime, dateFormat)}
                format={dateFormat}
                allowClear={false}
              />
            </View>
          </View>

          <View className={`${styles.ma_top5}`}>
            <View className={styles.flex}>
              <Button
                className={styles.button}
                type={"primary"}
                onClick={this.onSubmit}
                disabled={this.state.disabled}
              >
                查询
              </Button>
            </View>
          </View>
          <View cclassName={`${styles.ma_top5} ${styles.Table} `}>
            <Table
              columns={this.state.columns}
              dataSource={this.state.dataList}
              size="small"
              pagination={false}
              rowSelection={{
                type: "checkbox",
                selectedRowKeys: this.state.selectedRowKeys,
                onChange: (keys) => this.onSelectChange(keys),
                onSelect: (record, selected) => this.onSelect(record, selected),
                onSelectAll: (e, v, n) => this.onSelectAll(e, v, n),
              }}
              scroll={{ y: 460 }}
              bordered
            />
          </View>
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
      </div>
    );
  }
}
