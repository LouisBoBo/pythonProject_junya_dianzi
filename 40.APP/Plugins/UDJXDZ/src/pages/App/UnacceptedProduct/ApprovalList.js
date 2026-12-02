import Inherit from "../Inherit"; //引入继承的类
import styles from "./ApprovalList.less";
import scanurl from "../../../assets/img/scan.png";
import { Modal, View, Toast, Pagination, Icon } from "antd-mobile";
import * as ApprovalList from "./Api";
import { Input, Button, Spin, DatePicker, Select, message, Table } from "antd";
import moment from "moment";
import { connect } from "dva";
import { createForm } from "rc-form";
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
window.Refresh = function() {
  //刷新页面
  if (window.callback != undefined) {
    window.callback.Refresh();
  }
};
const dateFormat = "YYYY-MM-DD"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment()
  .subtract(1, "month")
  .format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const startFormat = "YYYY-MM-DD";
class RepairRequestForm extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      startTime: sday, //开始日期
      endTime: eday, //结束日期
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
          title: "序号",
          align: "center",
          width: "50px",
          render: (text, record, index) => {
            return index + 1;
          },
        },
        {
          title: "申请单位",
          width: "100px",
          dataIndex: "CAPPLICANT_DEPARTMENT",
          key: "CAPPLICANT_DEPARTMENT",
          align: "center",
        },
        {
          title: "申请人",
          width: "100px",
          dataIndex: "CAPPLICANT_MAN",
          key: "CAPPLICANT_MAN",
          align: "center",
        },
        {
          title: "日期",
          width: "150px",
          dataIndex: "CAPPLICANT_TIME",
          key: "CAPPLICANT_TIME",
          align: "center",
        },
        {
          title: "异常类型",
          width: "100px",
          dataIndex: "CABNORMAL_TYPE",
          key: "CABNORMAL_TYPE",
          align: "center",
          render: (text, record) => {
            return <span>{this.CNG_TYPE(record.CABNORMAL_TYPE)}</span>;
          },
        },
        {
          title: "申请工序",
          width: "100px",
          dataIndex: "CPROCESS_NAME",
          key: "CPROCESS_NAME",
          align: "center",
        },
        {
          title: "当前环节",
          width: "90px",
          dataIndex: "CCURR_NODE",
          key: "CCURR_NODE",
          align: "center",
        },
        {
          title: "Lot卡号",
          width: "130px",
          dataIndex: "CLOT_NO",
          key: "CLOT_NO",
          align: "center",
        },

        {
          title: "操作",
          width: "90px",
          fixed: "right",
          align: "center",
          render: (text, record) => {
            return (
              <Button
                size="small"
                onClick={() => this.open(record)}
                style={{ color: "#1890ff" }}
                type="text"
              >
                审批
              </Button>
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
      // const bottomBtn = document.ApprovalListSelector("#inputsubmit");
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
  //刷新数据
  Refresh() {
    this.setState(
      {
        startTime: sday, //开始日期
        endTime: eday, //结束日期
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
      },
      () => {
        this.init();
      }
    );
  }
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
  open = (row) => {
    console.log(row);
    ApprovalList.GetBillDetail({ id: row.CID }).then((res) => {
      if (res.Success) {
        localStorage.setItem("ApprovalListData1", JSON.stringify(res.data));
        localStorage.setItem("ApprovalListData", JSON.stringify(row));
        if (process.env.NODE_ENV == "development") {
          this.RedirectTo("/App/UnacceptedProduct/ExamineApprove");
        } else {
          this.goToSecondPage(
            "不合格品审批",
            "/App/UnacceptedProduct/ExamineApprove"
          );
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
    ApprovalList.GetCprocessNoItems(e || "").then((res) => {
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
    ApprovalList.GetProcessList(e || "").then((res) => {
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
    ApprovalList.GetCitemIdItems(params).then((res) => {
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
    ApprovalList.GetMos(params).then((res) => {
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
      SDate: this.state.startTime, // 默认选最近一个月
      EDate: this.state.endTime,
      ProcessName: this.state.data.ProcessName, // 1:已完成 0：未完成 2：全部
      ItemNo: this.state.data.ItemNo, // 1:已完成 0：未完成 2：全部
      LotNo: this.state.data.LotNo, // 1:已完成 0：未完成 2：全部
      LoginUserName: this.UserCode == "SYS" ? "00000569" : this.UserCode, // this.UserCode ,//登录名'00006042',
    };
    ApprovalList.WatingForExaminDefectiveBillForMe(params).then((res) => {
      if (res.Success) {
        this.setState({ dataList: res.data, total: res.total });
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
              <span className={styles.title}>发生工序：</span>
              <Select
                allowClear
                style={{ flex: "0 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                placeholder=""
                value={this.state.data.ProcessName}
                onChange={(e) => {
                  this.onChange(e, "CPROCESS_NAME");
                  this.state.options3.forEach((item) => {
                    if (item.CPROCESS_NAME == e) {
                      this.onChange(item.CPROCESS_NO, "ProcessName");
                    }
                  });
                }}
                filterOption={(input, option) => {
                  return option.children.includes(input);
                }}
              >
                {this.state.options3.length > 0 &&
                  this.state.options3.map((imte) => (
                    <Select.Option value={imte.CPROCESS_NAME}>
                      {imte.CPROCESS_NAME}
                    </Select.Option>
                  ))}
              </Select>
            </View>
          </View>

          <View className={styles.ma_top5}>
            <View className={styles.flex}>
              <span className={styles.title}>料号/批号：</span>
              <Select
                allowClear
                style={{ flex: "1 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                onSearch={this.GetCitemIdItems}
                placeholder=""
                value={this.state.data.ItemNo}
                onChange={(e) => {
                  this.onChange(e, "ItemNo");
                  if (!e) {
                    this.GetCitemIdItems("");
                  }
                }}
              >
                {this.state.CLOT_List.length > 0 &&
                  this.state.CLOT_List.map((imte) => (
                    <Select.Option value={imte.CITEM_NO}>
                      {imte.CITEM_NO}
                    </Select.Option>
                  ))}
              </Select>
            </View>
          </View>
          <View className={styles.ma_top5}>
            <View className={styles.flex}>
              <span className={styles.title}>Lot卡号：</span>
              <Select
                allowClear
                style={{ flex: "1 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                onSearch={this.GetMos}
                placeholder=""
                value={this.state.data.LotNo}
                onChange={(e) => {
                  this.onChange(e, "LotNo");
                  if (!e) {
                    this.GetMos("");
                  }
                }}
              >
                {this.state.workOrder.length > 0 &&
                  this.state.workOrder.map((imte) => (
                    <Select.Option value={imte.CSCAN_BARCODE}>
                      {imte.CSCAN_BARCODE}
                    </Select.Option>
                  ))}
              </Select>
            </View>
          </View>

          <View className={`${styles.ma_top5}`}>
            <View className={styles.flex}>
              <Button
                className={styles.button}
                type={"primary"}
                onClick={this.onSubmit}
              >
                查询
              </Button>
            </View>
          </View>
          <View className={`${styles.ma_top5} ${styles.Table}`}>
            <Table
              columns={this.state.columns}
              dataSource={this.state.dataList}
              size="small"
              pagination={false}
              scroll={{ y: 260 }}
              bordered
              // onRow={record => {
              //     return {
              //         onClick: event => {this.rowClick(event,record)}
              //     }
              // }}
            />
          </View>
          <View>
            <Pagination
              className={`${styles.Pagination}`}
              defaultCurrent={1}
              total={Math.ceil(this.state.total / 5)}
              onChange={this.ChangePage}
              pageSize={this.state.length}
              current={this.state.current}
              locale={{
                prevText: (
                  <span className="arrow-align">
                    <Icon type="left" />
                    上一页
                  </span>
                ),
                nextText: (
                  <span className="arrow-align">
                    下一页
                    <Icon type="right" />
                  </span>
                ),
              }}
            />
          </View>
        </div>
      </div>
    );
  }
}
const RepairRequest = createForm()(RepairRequestForm);
export default connect(function(arg) {
  return { ...arg };
})(RepairRequest);
