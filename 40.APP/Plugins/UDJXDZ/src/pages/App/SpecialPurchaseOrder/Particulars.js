import Inherit from "../Inherit"; //引入继承的类
import styles from "./Particulars.less";
import scanurl from "../../../assets/img/scan.png";
import { Modal, ImagePicker, View, Toast } from "antd-mobile";
import * as Particulars from "./Api";
import {
  Input,
  Button,
  Spin,
  DatePicker,
  Select,
  Radio,
  InputNumber,
  message,
  Image,
  Checkbox,
} from "antd";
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
const startFormat = "YYYY-MM-DD HH:mm:ss";
const dateFormat = "YYYY-MM-DD HH:mm:ss";
class ParticularsForm extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      data: {
        checkList1: [],
      },
      SignNodeList: [],
      checkList: [],
      data1: {},
      display: "none",
      files: [],
      AttachList: [],
      multiple: false,
      options2: [],
      options3: [],
      CLOT_List: [],
      workOrder: [],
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
    this.setState(
      (prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          ...JSON.parse(localStorage.getItem("ApprovalListData")),
        },
        data1: {
          ...JSON.parse(localStorage.getItem("ApprovalListData1")),
        },
        SignNodeList: JSON.parse(localStorage.getItem("ApprovalListData1"))
          .SignNodeList,
      }),
      () => {
        this.TCPBS();
        // console.log(this.state.data, "000");
      }
    );
    let _data1 = { ...JSON.parse(localStorage.getItem("ApprovalListData1")) };
    if (_data1?.AttachList?.length) {
      this.setState(
        (prevState) => ({
          files: [
            ...prevState.files, // 保留其他属性
            ..._data1?.AttachList,
          ],
        }),
        () => {}
      );
    }
  };
  //特采品标识初始化
  TCPBS = async () => {
    await new Promise((resolve) => {
      this.setState((prevState) => {
        const newData = { ...prevState.data };
        if (this.state.data.CPZ_OUTER_SIGN == "Y") {
          newData.checkList1.push("成品外箱标识");
        }
        if (this.state.data.CPZ_UNDER_LINE == "Y") {
          newData.checkList1.push("板边划线");
        }
        return { data: newData };
      }, resolve);
    });
  };
  selectAfter = () => {
    return (
      <Select
        defaultValue="PNL"
        style={{ width: 60 }}
        onChange={(e) => {
          this.onChange(e, "CUNIT");
        }}
      >
        <Option value="PNL">PNL</Option>
        <Option value="PCS">PCS</Option>
        <Option value="SET">SET</Option>
      </Select>
    );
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
  onChange1 = (files, type, index) => {
    this.setState({
      files,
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
    Particulars.GetCprocessNoItems(e || "").then((res) => {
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
    Particulars.GetProcessList(e || "").then((res) => {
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
    Particulars.GetCitemIdItems(params).then((res) => {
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
    Particulars.GetMos(params).then((res) => {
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
  Scan = () => {};

  showAlert = (Mode) => {
    if (process.env.NODE_ENV == "development") {
      this.RedirectTo("/App/SpecialPurchaseOrder/FlowInformation");
    } else {
      this.goToThirdPage(
        "流转信息",
        "/App/SpecialPurchaseOrder/FlowInformation"
      );
    }
  };
  onChangeBegin = (date, dateString) => {
    this.setState(
      (prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          CAPPLICANT_TIME: date.format(startFormat), // 更新 CAPPLICANT_TIME
        },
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
  CABNORMAL_TYPE = (val) => {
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

  clear = () => {
    this.goBack(); //返回上一页
    this.refrehFront(); //刷新上一页
  };

  render() {
    return (
      <div className={styles.container}>
        <div
          className={styles.box}
          style={
            this.state.data.ExamineNode?.CKIND == 2
              ? { height: "calc(100vh - 260px)" }
              : { height: "calc(100vh - 60px)" }
          }
        >
          <View className={`${styles.View} ${styles.flex}`}>
            <View>
              <span className={styles.title} style={{ flex: "0 0 auto" }}>
                日期：
              </span>
              {this.state.data.CAPPLY_DATE}
            </View>
          </View>
          <View className={`${styles.View} ${styles.flex}`}>
            <View className={styles.flex}>
              <span className={styles.title}>表单编号：</span>
              {this.state.data.CNO}
            </View>
          </View>
          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title}>申请工序：</span>
              {this.state.data.CAPPLY_PROCESS_NAME}
            </View>
            <View>
              <span className={styles.title}>申请人：</span>
              <span className={styles.title}>
                {this.state.data.CAPPLY_NAME}
              </span>
            </View>
          </View>
          <View className={styles.View}>
            <View className={styles.flex} style={{ alignItems: "flex-start" }}>
              <span className={styles.title}>责任工序：</span>
              {this.state.data.CRESP_PROCESS_NAME}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>客户代码：</span>
              {this.state.data.CCUSTOMER}
            </View>
          </View>
          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title}>产品型号：</span>
              {this.state.data.CITEM_NO}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>周期：</span>
              {this.state.data.CCYCLE}
            </View>
          </View>

          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title}>不良数量：</span>
              {this.state.data.CQTY}&nbsp;{this.state.data.CUNIT}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>缺陷名称：</span>
              {this.state.data.CNG_NAME}
            </View>
          </View>
          <View>
            <View>
              <span className={styles.title}>缺陷详情：</span>
              {this.state.data.CNG_DESC}
            </View>
          </View>
          <View>
            <View>
              <span className={styles.title}>图片:</span>
            </View>
            <View>
              {this.state.files.length > 0
                ? this.state.files.map((item) => {
                    return (
                      <Image
                        width={50}
                        src={`http://192.168.64.84:6682/${item.CPATH}`}
                      />
                    );
                  })
                : ""}
            </View>
            <View>
              {this.state.files.length > 0
                ? this.state.files.map((item) => {
                    return (
                      <Image
                        width={50}
                        src={`http://111.75.242.249:6682/${item.CPATH}`}
                      />
                    );
                  })
                : ""}
            </View>
          </View>
          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>品质审核</span>
            </View>
          </View>

          <View>
            <View className={`${styles.View}`}>
              <View className={styles.flex}>
                <span className={styles.title}>责任区不良品处理判定：</span>
              </View>
              <View className={styles.View}>
                {this.state.data.CPZ_ACCPET == 1
                  ? "客户同意让步接收"
                  : this.state.data.CPZ_LET_OFF == 1
                  ? "厂内评估特采放行"
                  : ""}
              </View>
            </View>
            <View>
              <View className={styles.flex}>
                <span className={styles.title}>补充意见：</span>
                {this.state.data.CPZ_ADD_COMMENT}
              </View>
            </View>
          </View>

          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title}>
                审核人：{this.state.data.CPZ_MAN}&nbsp;&nbsp;
                {this.state.data.CPZ_DATE_IN}
              </span>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>原因分析（责任工序）</span>
            </View>
          </View>

          <View>
            <View>
              <View>
                <span>{this.state.data.CGY_REASON_ANALY}</span>
              </View>
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>
                分析人：{this.state.data.CGY_MAN_IN}&nbsp;&nbsp;
                {this.state.data.CGY_DATE_IN}
              </span>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>纠正改善措施（责任工序）</span>
            </View>
          </View>

          <View>
            <View>
              <View>
                <span>{this.state.data.CGY_CORR_ACTION}</span>
              </View>
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>
                责任工序主管: {this.state.data.CGY_MAN_IN}&nbsp;&nbsp;
                {this.state.data.CGY_DATE_IN}
              </span>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>特采品标识</span>
            </View>
          </View>
          <View>
            <View className={``}>
              <View>
                <Checkbox.Group
                  className={styles.flex}
                  style={{ flexWrap: "wrap" }}
                  value={this.state.data.checkList1}
                  onChange={(checkList1) => {
                    this.setState({
                      data: {
                        ...this.state.data,
                        checkList1, // 更新选中项
                      },
                    });
                  }}
                  disabled={true}
                >
                  <View className={styles.View}>
                    <Checkbox key="board-line" value="板边划线">
                      板边划线
                    </Checkbox>
                    <Input
                      key="board-line-input"
                      style={{ marginLeft: "60px", flex: "auto" }}
                      value={this.state.data.CPZ_UNDER_LINE_DESC}
                      placeholder=""
                      onChange={(e) => {
                        this.onChange(e, "CPZ_UNDER_LINE_DESC");
                      }}
                      allowClear
                      disabled={true}
                    />
                  </View>
                  <View className={styles.View}>
                    <Checkbox key="outer-box" value="成品外箱标识">
                      成品外箱标识
                    </Checkbox>
                    <Input
                      key="outer-box-input"
                      style={{ marginLeft: "40px", flex: "auto" }}
                      value={this.state.data.CPZ_OUTER_SIGN_DESC}
                      placeholder=""
                      onChange={(e) => {
                        this.onChange(e, "CPZ_OUTER_SIGN_DESC");
                      }}
                      allowClear
                      disabled={true}
                    />
                  </View>
                </Checkbox.Group>
              </View>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>跟进及效果确认（FQA）</span>
            </View>
          </View>
          <View className={``}>
            <View>
              <TextArea
                disabled={true}
                onChange={(e) => {
                  this.onChange(e, "CFQA_CONFIRM");
                }}
                rows={4}
                value={this.state.data.CFQA_CONFIRM}
              ></TextArea>
            </View>
          </View>
          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>
                FQA确认: {this.state.data.CFQA_MAN}&nbsp;&nbsp;
                {this.state.data.CFQA_DATE}
              </span>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>会签部门</span>
            </View>
          </View>

          <View>
            <View className={styles.View}>
              <span className={styles.title}>品质部：</span>
              {this.state.SignNodeList.filter(
                (item) => item.CKIND_NAME === "品质部"
              ).map((item) => (
                <span>
                  {item.CREAL_NAME}&emsp;{item.CDATETIME_MODIFIED}&emsp;
                  {item.CDEAL_CONTENT}
                </span>
              ))}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>生产部：</span>
              {this.state.SignNodeList.filter(
                (item) => item.CKIND_NAME === "生产部"
              ).map((item) => (
                <span>
                  {item.CREAL_NAME}&emsp;{item.CDATETIME_MODIFIED}&emsp;
                  {item.CDEAL_CONTENT}
                </span>
              ))}
            </View>
          </View>

          <View>
            <View className={styles.View}>
              <span className={styles.title}>工艺部：</span>
              {this.state.SignNodeList.filter(
                (item) => item.CKIND_NAME === "工艺部"
              ).map((item) => (
                <span>
                  {item.CREAL_NAME}&emsp;{item.CDATETIME_MODIFIED}&emsp;
                  {item.CDEAL_CONTENT}
                </span>
              ))}
            </View>
            <View className={styles.View}>
              <span className={styles.title}>计划部：</span>
              {this.state.SignNodeList.filter(
                (item) => item.CKIND_NAME === "计划部"
              ).map((item) => (
                <span>
                  {item.CREAL_NAME}&emsp;{item.CDATETIME_MODIFIED}&emsp;
                  {item.CDEAL_CONTENT}
                </span>
              ))}
            </View>
          </View>

          <View>
            <View className={styles.View}>
              <span className={styles.title}>工程部：</span>
              {this.state.SignNodeList.filter(
                (item) => item.CKIND_NAME === "工程部"
              ).map((item) => (
                <span>
                  {item.CREAL_NAME}&emsp;{item.CDATETIME_MODIFIED}&emsp;
                  {item.CDEAL_CONTENT}
                </span>
              ))}
            </View>
            <View className={styles.View}>
              <span className={styles.title}>品质部售后：</span>
              {this.state.SignNodeList.filter(
                (item) => item.CKIND_NAME === "品质售后部"
              ).map((item) => (
                <span>
                  {item.CREAL_NAME}&emsp;{item.CDATETIME_MODIFIED}&emsp;
                  {item.CDEAL_CONTENT}
                </span>
              ))}
            </View>
          </View>

          <View>
            <View className={styles.View}>
              <span className={styles.title}>分管领导：</span>
              {this.state.SignNodeList.filter(
                (item) => item.CKIND_NAME === "分管领导"
              ).map((item) => (
                <span>
                  {item.CREAL_NAME}&emsp;{item.CDATETIME_MODIFIED}&emsp;
                  {item.CDEAL_CONTENT}
                </span>
              ))}
            </View>
            <View className={styles.View}>
              <span className={styles.title}>总经理：</span>
              {this.state.SignNodeList.filter(
                (item) => item.CKIND_NAME === "总经理"
              ).map((item) => (
                <span>
                  {item.CREAL_NAME}&emsp;{item.CDATETIME_MODIFIED}&emsp;
                  {item.CDEAL_CONTENT}
                </span>
              ))}
            </View>
          </View>
        </div>

        <div className={styles.bottom}>
          <Button
            className={styles.button}
            onClick={() => {
              this.clear(2);
            }}
          >
            关闭
          </Button>
          <Button
            className={styles.button}
            type={"primary"}
            onClick={() => {
              this.showAlert(2);
            }}
          >
            流转信息
          </Button>
        </div>

        <div
          style={{
            display: this.state.display,
            position: "absolute",
            width: " calc(100% - 20px)",
            height: "100%",
            justifyContent: "center",
            alignItems: "center",
          }}
        >
          <Spin spinning={this.state.spinning} tip="提交中,请稍后..." />
        </div>
      </div>
    );
  }
}

const Particulars1 = createForm()(ParticularsForm);
export default connect(function(arg) {
  return { ...arg };
})(Particulars1);
