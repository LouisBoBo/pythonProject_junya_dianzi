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
class UnacceptedProductForm extends Inherit {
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
      length: 20, // 每页条数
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
          width: "45px",
          render: (text, record, index) => {
            return index + 1;
          },
        },
        {
          title: "不合格品单号",
          width: "120px",
          dataIndex: "CNG_NO",
          key: "CNG_NO",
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
          title: "申请人",
          width: "80px",
          dataIndex: "CAPPLICANT_MAN",
          key: "CAPPLICANT_MAN",
          align: "center",
        },
        {
          title: "料号",
          width: "110px",
          dataIndex: "CLOT",
          key: "CLOT",
          align: "center",
        },
        {
          title: "Lot卡号",
          width: "130px",
          dataIndex: "CLOT_NO",
          key: "CLOT_NO",
          align: "center",
          //   render:(text,record) => {
          //     return <span>{ this.CNG_TYPE(record.CABNORMAL_TYPE) }</span>
          // }
        },
        {
          title: "发生工序",
          width: "80px",
          dataIndex: "CPROCESS_NAME",
          key: "CPROCESS_NAME",
          align: "center",
        },
        {
          title: "抽检数量",
          width: "80px",
          dataIndex: "CHECK_NUMBER",
          key: "CHECK_NUMBER",
          align: "center",
        },
        {
          title: "不良数量",
          width: "80px",
          dataIndex: "CNG_NUMBER",
          key: "CNG_NUMBER",
          align: "center",
        },
        {
          title: "不良率(%)",
          width: "90px",
          dataIndex: "CNG_RATE",
          key: "CNG_RATE",
          align: "center",
        },

        {
          title: "操作",
          width: "50px",
          fixed: "right",
          align: "center",
          render: (text, record) => (
            <div>
              <Button
                size="small"
                onClick={() => this.open(record)}
                style={{ color: "#1890ff" }}
                type="text"
              >
                详情
              </Button>

              {record.CCURR_NODE === "审批退回" && (
                <Button
                  size="small"
                  onClick={() => this.resubmit(record)} // 建议分开方法
                  style={{ color: "#1890ff" }} // 红色更符合操作警示
                  type="text"
                >
                  重新提交
                </Button>
              )}
            </div>
          ),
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
    window.addEventListener("resize", () => {});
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
          this.RedirectTo("/App/UnacceptedProduct/Particulars");
        } else {
          this.goToSecondPage("查看详情", "/App/UnacceptedProduct/Particulars");
        }
      } else {
        message.error(res.msg);
      }
    });
  };
  //重新提交
  resubmit = (row) => {
    console.log(row);
    ApprovalList.GetBillDetail({ id: row.CID }).then((res) => {
      if (res.Success) {
        res.data.CABNORMAL_TYPE = Number(res.data.CABNORMAL_TYPE);
        localStorage.setItem("flag", "resubmit");
        localStorage.setItem("ApprovalListData1", JSON.stringify(res.data));
        localStorage.setItem("ApprovalListData", JSON.stringify(row));
        if (process.env.NODE_ENV == "development") {
          this.RedirectTo("/App/UnacceptedProduct/Application");
        } else {
          this.goToSecondPage("重新提交", "/App/UnacceptedProduct/Application");
        }
      } else {
        message.error(res.msg);
      }
    });
  };
  //新增不合格品单
  Add = () => {
    localStorage.setItem("flag", "Add");
    if (process.env.NODE_ENV == "development") {
      this.RedirectTo("/App/UnacceptedProduct/Application");
    } else {
      this.goToSecondPage("不合格品申请", "/App/UnacceptedProduct/Application");
    }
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
    const data = {
      SDate: this.state.startTime, // 默认选最近一个月
      EDate: this.state.endTime,
      PageSize: this.state.length, // 1:已完成 0：未完成 2：全部
      PageIndex: this.state.current, // 1:已完成 0：未完成 2：全部
      FinishStatus: "2", // 1:已完成 0：未完成 2：全部
      LoginUserName: this.UserCode == "SYS" ? "00009714" : this.UserCode, //登录名  "00010947"  this.UserCode
    };
    ApprovalList.DefectiveBillIsMyLauch(data).then((res) => {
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
              <Button className={styles.button} onClick={this.onSubmit}>
                查询
              </Button>

              <Button
                className={styles.button}
                type={"primary"}
                onClick={this.Add}
              >
                新增
              </Button>
            </View>
          </View>
          <View className={`${styles.ma_top5} ${styles.Table} `}>
            <Table
              columns={this.state.columns}
              dataSource={this.state.dataList}
              size="small"
              pagination={false}
              scroll={{ y: 500 }}
              bordered
            />
          </View>
          <View>
            <Pagination
              className={`${styles.Pagination}`}
              defaultCurrent={1}
              total={Math.ceil(this.state.total / 20)}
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
const UnacceptedProduct = createForm()(UnacceptedProductForm);
export default connect(function(arg) {
  return { ...arg };
})(UnacceptedProduct);
