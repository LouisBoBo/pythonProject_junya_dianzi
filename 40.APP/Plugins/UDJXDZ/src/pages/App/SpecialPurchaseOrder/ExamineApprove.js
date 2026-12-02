import Inherit from "../Inherit"; //引入继承的类
import styles from "./ExamineApprove.less";
import scanurl from "../../../assets/img/scan.png";
import { Modal, ImagePicker, View, Toast } from "antd-mobile";
import * as ExamineApprove from "./Api";
import {
  Input,
  Button,
  Spin,
  DatePicker,
  Select,
  Radio,
  Checkbox,
  InputNumber,
  message,
  Image,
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
class ExamineApproveForm extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      data: {},
      SignNodeList: [],
      data1: {},
      approvalData: {
        DealContent: "", //
        DealResult: "1", //
        ToNodeName: "", //
        // NextDealEmp: "", //
        // IsNeedManagerAudit: false, //是否需要总经理审批 true或false
      },
      checkList1: [],
      display: "none",
      UserCID: "",
      files: [],
      AttachList: [],
      multiple: false,
      options2: [],
      options3: [],
      options4: [],
      NodeList: [],
      NextDealEmpList: [],
      CLOT_List: [],
      workOrder: [],
      flag: false, //是否做了责任区不良品处理判定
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
    // this.GetUserIdByUserName('lh')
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
        if (
          this.state.data.CCURR_NODE == "部门经理审批" ||
          this.state.data.CCURR_NODE == "总经理审批"
        ) {
          this.GetReturnNodeList(this.state.data);
        }
        if (this.state.data.CCURR_NODE == "申请审批") {
          this.GetEgineerListForIPQA();
        }
        if (this.state.data.CCURR_NODE == "品质确认") {
          this.GetProcessList();
        }
        if (this.state.data.CCURR_NODE == "工艺经理指派") {
          this.GetEgineerListForGY1();
        }
        if (this.state.data.CCURR_NODE == "责任部经理指派") {
          this.GetRespEngineerList(this.state.data);
        }
        switch (this.state.data.CCURR_NODE) {
          case "未提交":
            // 处理 '未提交' 的逻辑
            console.log("当前流程：未提交");
            this.setState(
              (prevState) => ({
                data: {
                  ...prevState.data, // 保留其他属性
                  CAPPLICANT_MAN: this.UserName,
                  CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
                },
              }),
              () => {}
            );
            break;
          case "品质确认":
            // 处理 '品质确认' 的逻辑
            console.log("品质确认");
            this.setState(
              (prevState) => ({
                data: {
                  ...prevState.data, // 保留其他属性
                  CIS_CONFIG_MAN_PZ: this.UserName,
                  CIS_CONFIG_TIME_PZ: moment().format("YYYY-MM-DD HH:mm:ss"),
                },
              }),
              () => {}
            );
            break;
          case "责任归属确认":
            // 处理 '品质确认' 的逻辑
            console.log("当前流程：责任归属确认");
            this.setState(
              (prevState) => ({
                data: {
                  ...prevState.data, // 保留其他属性
                  CRES_HAVE_MAN: this.UserName,
                  CRES_HAVE_MAN_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
                },
              }),
              () => {}
            );
            break;
          case "工艺部跟进":
            // 处理 '工艺部跟进' 的逻辑
            console.log("当前流程：工艺部跟进");
            this.setState(
              (prevState) => ({
                data: {
                  ...prevState.data, // 保留其他属性
                  GY_CONFIRM_MAN: this.UserName,
                  GY_CONFIRM_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
                },
              }),
              () => {}
            );
            break;
          case "责任部门原因分析":
            // 处理 '原因分析' 的逻辑
            console.log("当前流程：责任部门原因分析");
            this.setState(
              (prevState) => ({
                data: {
                  ...prevState.data, // 保留其他属性
                  CRES_CONFIRM_MAN: this.UserName,
                  CRES_CONFIRM_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
                },
              }),
              () => {}
            );
            break;
          case "纠正和预防措施":
            // 处理 '纠正和预防措施' 的逻辑
            console.log("当前流程：纠正和预防措施");
            this.setState(
              (prevState) => ({
                data: {
                  ...prevState.data, // 保留其他属性
                  CACTION_CRES_SUPERVISE: this.UserName,
                  CACTION_CRES_SUPERVISE_TIME: moment().format(
                    "YYYY-MM-DD HH:mm:ss"
                  ),
                },
              }),
              () => {}
            );
            break;
          case "纠正和预防措施工艺确认":
            // 处理 '纠正和预防措施' 的逻辑
            console.log("当前流程：纠正和预防措施工艺确认");
            this.setState(
              (prevState) => ({
                data: {
                  ...prevState.data, // 保留其他属性
                  CACTION_GY_SUPERVISE: this.UserName,
                  CACTION_GY_SUPERVISE_TIME: moment().format(
                    "YYYY-MM-DD HH:mm:ss"
                  ),
                  CACTION_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
                },
              }),
              () => {}
            );
            break;
          case "品质部跟进验证":
            // 处理 '品质部跟进验证' 的逻辑
            console.log("当前流程：品质部跟进验证");
            this.setState(
              (prevState) => ({
                data: {
                  ...prevState.data, // 保留其他属性
                  CQC_FOLLOW_UP_MAN: this.UserName,
                  CQC_FOLLOW_UP_MAN_TIME: moment().format(
                    "YYYY-MM-DD HH:mm:ss"
                  ),
                  CQC_FOLLOW_UP_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
                },
              }),
              () => {}
            );
            break;
          case "部门经理审批":
            break;
          default:
          // 处理未知状态的逻辑
          // console.log(this.state.data.CCURR_NODE);
        }
      }
    );
    this.GetUserIdByUserName(this.UserCode);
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
    if (_data1.GyFollowUpList?.length) {
      this.setState(
        (prevState) => ({
          data: {
            ...prevState.data, // 保留其他属性
            GY_CONFIRM_MAN: _data1.GyFollowUpList[0].CGY_CONFIRM_MAN,
            GY_CONFIRM_TIME: _data1.GyFollowUpList[0].CGY_CONFIRM_TIME,
            GY_CSUPERVISE_MAN: _data1.GyFollowUpList[0].CGY_CSUPERVISE_MAN,
            GY_CSUPERVISE_TIME: _data1.GyFollowUpList[0].CGY_CSUPERVISE_TIME,
            CCRES_SUPERVISE_RESULT:
              _data1.GyFollowUpList[0].CCRES_SUPERVISE_RESULT,
            GY_REMARK: _data1.GyFollowUpList[0].CGY_REMARK,
          },
        }),
        () => {}
      );
    }
    this.GetCprocessNoItems();
    if (this.state.data.CCURR_NODE == "纠正和预防措施") {
      this.GetEgineerListForGY();
    }
  };
  GetEgineerListForIPQA = () => {
    const additionalEngineer = {
      cdisplay_name: "杨欣",
      cid: "361",
      corg_id: "3",
      corg_name: "PCB-品质部",
      corg_no: "03",
      crole_code: "UN-ENGINEER",
      crole_name: "工程师",
      cuser_name: "00008150",
    };
    ExamineApprove.GetEgineerListForIPQA().then((res) => {
      if (res.Success) {
        // 检查是否已存在，避免重复添加
        const exists = res.data.some(
          (item) => item.cid === additionalEngineer.cid
        );
        const engineerList = exists
          ? res.data
          : [...res.data, additionalEngineer];
        console.log("engineerList", engineerList);

        this.setState({
          NextDealEmpList: engineerList,
        });
      } else {
        message.error(res.msg);
        this.setState({
          NextDealEmpList: [],
        });
      }
    });
  };
  GetReturnNodeList = (row) => {
    let params = {
      billId: row.CID,
    };
    ExamineApprove.GetReturnNodeList(params).then((res) => {
      if (res.Success) {
        this.setState({
          NodeList: res.data,
        });
      } else {
        this.setState({
          NodeList: [],
        });
        message.error(res?.msg || "回退节点获取数据失败");
      }
    });
  };
  GetRespEngineerList = (row) => {
    ExamineApprove.GetRespEngineerList({ id: row.CID }).then((res) => {
      if (res.Success) {
        this.setState({
          NextDealEmpList: res.data,
        });
      } else {
        this.setState({
          NextDealEmpList: [],
        });
        message.error(res?.msg);
      }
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
  GetEgineerListForGY = () => {
    ExamineApprove.GetEgineerListForGY({
      parentCode: "DeptForDefectiveBillI",
    }).then((res) => {
      if (res.Success) {
        this.setState({
          options4: res.data,
        });
      } else {
        this.setState({
          options4: [],
        });
        message.error(res.msg);
      }
    });
  };
  GetEgineerListForGY1 = () => {
    ExamineApprove.GetEgineerListForGY().then((res) => {
      if (res.Success) {
        this.setState({
          NextDealEmpList: res.data,
        });
      } else {
        message.error(res.msg);
        this.setState({
          NextDealEmpList: [],
        });
      }
    });
  };
  //获取二维码返回的信息
  UpLoadBarCodeText = (barcode) => {};

  PressRight() {}
  GetProcessList = (e) => {
    ExamineApprove.GetProcessList(e || "").then((res) => {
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
        message.error(res.msg);
      }
    });
  };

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
    if (type == "CQC_RULE") {
      if (text == "厂内评估特采放行") {
        this.setState((prevState) => ({
          data: {
            ...prevState.data, // 保留其他属性
            CPZ_ACCPET: "01", // 更新 CAPPLICANT_TIME
            CPZ_LET_OFF: "", // 更新 CAPPLICANT_TIME
            CPZ_SIGN_DEPTS: "品质部,生产部,工艺部,计划部,工程部,品质售后部",
            CPZ_SIGN_DEPT_NOS: "03,02,11,1401,12,0312",
            CPZ_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), // 更新 CPZ_DATE
            RealName: this.UserName, // 更新 RealName  '张旭' this.UserName
            CUSER_CREATED: this.UserCode, // 更新 CUSER_CREATED '00001542' this.UserCode
            Mode: 2,
          },
          flag: true,
        }));
      } else if (text == "客户同意让步接收") {
        this.setState((prevState) => ({
          data: {
            ...prevState.data, // 保留其他属性
            CPZ_ACCPET: "02", // 更新 CAPPLICANT_TIME
            CPZ_LET_OFF: "", // 更新 CAPPLICANT_TIME
            CPZ_SIGN_DEPTS: "品质部,生产部,工艺部,计划部,工程部,品质售后部",
            CPZ_SIGN_DEPT_NOS: "03,02,11,1401,12,0312",
            CPZ_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), // 更新 CPZ_DATE
            RealName: this.UserName, // 更新 RealName
            CUSER_CREATED: this.UserCode, // 更新 CUSER_CREATED
            Mode: 2,
          },
          flag: true,
        }));
      }
    }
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
    ExamineApprove.GetCprocessNoItems(e || "").then((res) => {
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
  GetUserIdByUserName = (e) => {
    ExamineApprove.GetUserIdByUserName({ userName: e }).then((res) => {
      if (res.Success) {
        this.setState(
          {
            UserCID: res.data.CID,
          },
          () => {}
        );
      } else {
        this.setState(
          {
            UserCID: "",
          },
          () => {}
        );
      }
    });
  };

  Scan = () => {};

  submitApproval = () => {
    if (
      this.state.approvalData.DealResult == "2" &&
      !this.state.approvalData.DealContent
    ) {
      message.error("请输入处理意见");
      return;
    }
    if (
      this.state.approvalData.DealResult == "1" &&
      !this.state.approvalData.NextDealEmp &&
      (this.state.data.CCURR_NODE == "申请审批" ||
        this.state.data.CCURR_NODE == "工艺经理指派")
    ) {
      message.error("请选择下一节点处理人");
      return;
    }
    if (
      this.state.data.CCURR_NODE == "部门经理及分管领导会签" ||
      this.state.data.CCURR_NODE == "总经理审批"
    ) {
      let params = {
        ...this.state.approvalData,
        Id: this.state.data.CID,
        ToNodeName:
          this.state.approvalData.DealResult == 1
            ? ""
            : this.state.approvalData.ToNodeName,
        NodeId: this.state.data.ExamineNode?.CID,
        NodeName: this.state.data.CCURR_NODE,
        Kind: this.state.data.ExamineNode?.CEXAMINE_KIND,
        UserName: this.UserCode == "SYS" ? "00001542" : this.UserCode, //申请人, //处理人账号 "00005150"  this.UserCode
        RealName: this.UserName == "系统" ? "王倩蓉" : this.UserName, //申请人 //处理人姓名 "张旭" this.UserName
        dateTime: moment().format("YYYY-MM-DD HH:mm:ss"),
      };
      this.setState({ disabled: true }); // 点击后立即禁用
      // 10秒后恢复按钮
      setTimeout(() => {
        this.setState({ disabled: false });
      }, 10000); // 10秒 = 10000毫秒
      //   return;
      ExamineApprove.Examine(params).then((res) => {
        if (res.Success) {
          message.success("保存成功");
          this.goBack(); //返回上一页
          this.refrehFront(); //刷新上一页
        } else {
          message.error(res.msg);
        }
      });
    } else {
      let params = {
        Id: this.state.data.CID, // 业务表单ID
        NodeId: this.state.data.ExamineNode?.CID, //节点ID
        NodeName: this.state.data.CCURR_NODE, //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺审批/品质部跟进验证审批)
        DealResult: this.state.approvalData.DealResult, //1:同意 2：退回
        DealContent: this.state.approvalData.DealContent, //处理意见
        NextDealEmp: this.state.approvalData.NextDealEmp, //处理意见
        UserName: this.UserCode, //申请人, //处理人账号
        RealName: this.UserName, //申请人 //处理人姓名
        UserId: this.state.UserCID, //申请人 //处理人姓名
      };
      this.setState({ disabled: true }); // 点击后立即禁用
      // 10秒后恢复按钮
      setTimeout(() => {
        this.setState({ disabled: false });
      }, 10000); // 10秒 = 10000毫秒
      ExamineApprove.Examine(params).then((res) => {
        if (res.Success) {
          message.success("审批成功");
          this.goBack(); //返回上一页
          this.refrehFront(); //刷新上一页
        } else {
          message.error(res.msg);
        }
      });
    }
  };
  onSubmit = async (type) => {
    if (this.state.data.CCURR_NODE == "品质审核") {
      if (!this.state.flag) {
        message.error("请选择责任区不良品处理判定");
        return;
      }
      let params = {
        ...this.state.data,
        AttachList: [],
      };
      this.setState({ disabled: true }); // 点击后立即禁用
      // 10秒后恢复按钮
      setTimeout(() => {
        this.setState({ disabled: false });
      }, 10000); // 10秒 = 10000毫秒
      //   return;
      ExamineApprove.SavePzConfirm(params).then((res) => {
        if (res.Success) {
          message.success("保存成功");
          this.goBack(); //返回上一页
          this.refrehFront(); //刷新上一页
        } else {
          message.error(res.msg);
        }
      });
    } else if (this.state.data.CCURR_NODE == "原因分析与改善措施") {
      let params = {
        ...this.state.data,
        CGY_DATE_IN: moment().format("YYYY-MM-DD HH:mm:ss"), // 更新 CGY_DATE
        CGY_MAN_IN: this.UserName, // 更新 RealName  '张旭' this.UserName
        RealName: this.UserName, // 更新 RealName  '张旭' this.UserName
        CUSER_CREATED: this.UserCode, // 更新 CUSER_CREATED '00001542' this.UserCode
        Mode: 2,
        AttachList: [],
      };
      this.setState({ disabled: true }); // 点击后立即禁用
      // 10秒后恢复按钮
      setTimeout(() => {
        this.setState({ disabled: false });
      }, 10000); // 10秒 = 10000毫秒
      //   return;
      ExamineApprove.SaveGyReasonAnalyse(params).then((res) => {
        if (res.Success) {
          message.success("保存成功");
          this.goBack(); //返回上一页
          this.refrehFront(); //刷新上一页
        } else {
          message.error(res.msg);
        }
      });
    } else if (this.state.data.CCURR_NODE == "FQA确认") {
      await new Promise((resolve) => {
        this.setState((prevState) => {
          const newData = { ...prevState.data };

          if (prevState.data.checkList1.includes("板边划线")) {
            newData.CPZ_UNDER_LINE = "Y";
          }
          if (prevState.data.checkList1.includes("成品外箱标识")) {
            newData.CPZ_OUTER_SIGN = "Y";
          }

          return { data: newData };
        }, resolve);
      });
      let params = {
        ...this.state.data,
        CPROCESS_NAME: this.state.data.CPROCESS_NAME, //发送工序名称
        CPROCESS_NO: this.state.data.CPROCESS_NO, //发生工序编号（必填）
        Mode: "2", // 处理意见(描述)
        AttachList: [],
        SignNodeList: this.state.SignNodeList || [],
        RealName: this.UserName == "系统" ? "张旭" : this.UserName, // 更新 RealName  '张旭' this.UserName
        CFQA_MAN: this.UserName == "系统" ? "张旭" : this.UserName, // 更新 RealName  '张旭' this.UserName
        CUSER_CREATED: this.UserCode, // 更新 CUSER_CREATED '00001542' this.UserCode
        CFQA_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), // 更新 CPZ_DATE
      };
      this.setState({ disabled: true }); // 点击后立即禁用
      // 10秒后恢复按钮
      setTimeout(() => {
        this.setState({ disabled: false });
      }, 10000); // 10秒 = 10000毫秒
      //   return;
      ExamineApprove.SaveFQAConfirm(params).then((res) => {
        if (res.Success) {
          message.success("保存成功");
          this.goBack(); //返回上一页
          this.refrehFront(); //刷新上一页
        } else {
          message.error(res.msg);
        }
      });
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
    // this.GetUserIdByUserName(this.UserCode)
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
    if (process.env.NODE_ENV == "development") {
      this.RedirectTo("/App/UnacceptedProduct/FlowInformation");
    } else {
      this.goToThirdPage("流转信息", "/App/UnacceptedProduct/FlowInformation");
    }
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
              <span className={styles.title} style={{ width: "90px" }}>
                周期：
              </span>
              {this.state.data.CCYCLE}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>不良数量：</span>
              {this.state.data.CQTY}&nbsp;{this.state.data.CUNIT}
            </View>
          </View>

          <View className={styles.View}>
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
          {this.state.data.CCURR_NODE == "品质审核" ? (
            <View className={``}>
              <View
                className={`${styles.flex} ${styles.ma_top10}`}
                style={{ alignItems: "flex-start" }}
              >
                <span className={styles.title}>责任区不良品处理判定：</span>
                <Radio.Group
                  className={styles.flex}
                  style={{ flexWrap: "wrap" }}
                  value={this.state.data.CQC_RULE}
                  onChange={(e) => {
                    this.onChange(e, "CQC_RULE");
                  }}
                >
                  <Radio style={{ flexGrow: "0" }} value="厂内评估特采放行">
                    厂内评估特采放行
                  </Radio>
                  <Radio style={{ flexGrow: "0" }} value="客户同意让步接收">
                    客户同意让步接收
                  </Radio>
                </Radio.Group>
              </View>

              <View
                className={`${styles.flex} ${styles.ma_top10}`}
                style={{ alignItems: "flex-start" }}
              >
                <span className={styles.title}>补充意见：</span>
              </View>
              <View>
                <TextArea
                  onChange={(e) => {
                    this.onChange(e, "CPZ_ADD_COMMENT");
                  }}
                  rows={4}
                  value={this.state.data.CPZ_ADD_COMMENT}
                ></TextArea>
              </View>
            </View>
          ) : (
            <View>
              <View className={`${styles.View}`}>
                <View className={styles.flex}>
                  <span className={styles.title}>责任区不良品处理判定：</span>
                </View>
                <View className={styles.View}>
                  {this.state.data.CPZ_ACCPET == "01"
                    ? "客户同意让步接收"
                    : this.state.data.CPZ_ACCPET == "02"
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
          )}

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
          {this.state.data.CCURR_NODE == "原因分析与改善措施" ? (
            <View className={``}>
              <View>
                <TextArea
                  onChange={(e) => {
                    this.onChange(e, "CGY_REASON_ANALY");
                  }}
                  rows={4}
                  value={this.state.data.CGY_REASON_ANALY}
                ></TextArea>
              </View>
            </View>
          ) : (
            <View>
              <View>
                <View>
                  <span>{this.state.data.CGY_REASON_ANALY}</span>
                </View>
              </View>
            </View>
          )}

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
            {this.state.data.CCURR_NODE == "原因分析与改善措施" ? (
              <View className={``}>
                <View className={styles.ma_top10}>
                  <TextArea
                    onChange={(e) => {
                      this.onChange(e, "CGY_CORR_ACTION");
                    }}
                    rows={4}
                    value={this.state.data.CGY_CORR_ACTION}
                  ></TextArea>
                </View>
              </View>
            ) : (
              <View>
                <View>
                  <span>{this.state.data.CGY_CORR_ACTION}</span>
                </View>
              </View>
            )}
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
            {true ? (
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
                    disabled={this.state.data.CCURR_NODE != "FQA确认"}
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
                        disabled={
                          !this.state.data.checkList1?.includes("板边划线") ||
                          this.state.data.CCURR_NODE != "FQA确认"
                        } // 动态禁用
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
                        disabled={
                          !this.state.data.checkList1?.includes(
                            "成品外箱标识"
                          ) || this.state.data.CCURR_NODE != "FQA确认"
                        } // 动态禁用
                      />
                    </View>
                  </Checkbox.Group>
                </View>
              </View>
            ) : (
              <View>
                <View>
                  <Radio.Group
                    className={styles.flex}
                    value={this.state.data.CQC_FOLLOW_UP}
                    disabled={true}
                  >
                    <Radio style={{ flexGrow: "0" }} value={"结案"}>
                      结案
                    </Radio>
                    <Radio style={{ flexGrow: "0" }} value={"继续跟进"}>
                      继续跟进
                    </Radio>
                    <Radio style={{ flexGrow: "0" }} value={"重新发出CAR"}>
                      重新发出CAR
                    </Radio>
                    <Radio style={{ flexGrow: "0" }} value={"修订CP"}>
                      修订CP
                    </Radio>
                    <span>编号：{this.state.data.CQC_FOLLOW_UP_NO}</span>
                  </Radio.Group>
                </View>
                <View>
                  <span>{this.state.data.CQC_FOLLOW_UP_REMARK}</span>
                </View>
              </View>
            )}
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>跟进及效果确认（FQA）</span>
            </View>
          </View>
          {this.state.data.CCURR_NODE == "FQA确认" ? (
            <View className={``}>
              <View>
                <TextArea
                  onChange={(e) => {
                    this.onChange(e, "CFQA_CONFIRM");
                  }}
                  rows={4}
                  value={this.state.data.CFQA_CONFIRM}
                ></TextArea>
              </View>
            </View>
          ) : (
            <View>
              <View>
                <View>
                  <span>{this.state.data.CFQA_CONFIRM}</span>
                </View>
              </View>
            </View>
          )}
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
        {this.state.data.ExamineNode?.CKIND == 2 ? (
          <div className={styles.operation}>
            <div>
              <View
                style={{
                  width: "100%",
                  fontSize: "18px",
                  fontWeight: "bold",
                  textAlign: "center",
                }}
              >
                审批
              </View>
              <View
                className={styles.flex}
                style={{ alignItems: "flex-start" }}
              >
                <View
                  style={{ flex: "0 0 auto", width: "80px" }}
                  className={styles.title}
                >
                  审批意见：
                </View>
                <View style={{ flex: "1 1 auto" }}>
                  <TextArea
                    onChange={(e) => {
                      this.setState(
                        (prevState) => ({
                          approvalData: {
                            ...prevState.approvalData, // 保留其他属性
                            DealContent: e.target.value, // 更新 CAPPLICANT_TIME
                          },
                        }),
                        () => {}
                      );
                    }}
                    rows={2}
                    value={this.state.approvalData.DealContent}
                  ></TextArea>

                  <Radio.Group
                    className={`${styles.flex} ${styles.ma_top10}`}
                    value={this.state.approvalData.DealResult}
                    onChange={(e) => {
                      this.setState(
                        (prevState) => ({
                          approvalData: {
                            ...prevState.approvalData, // 保留其他属性
                            DealResult: e.target.value, // 更新 CAPPLICANT_TIME
                          },
                        }),
                        () => {}
                      );
                    }}
                  >
                    <Radio style={{ flexGrow: "0" }} value={"1"}>
                      通过
                    </Radio>
                    <Radio style={{ flexGrow: "0" }} value={"2"}>
                      不通过
                    </Radio>
                  </Radio.Group>
                  {this.UserCode == "SYS" || this.UserCode == "0000000" ? (
                    <Radio.Group
                      className={`${styles.flex} ${styles.ma_top10}`}
                      value={this.state.approvalData.IsNeedManagerAudit}
                      onChange={(e) => {
                        this.setState(
                          (prevState) => ({
                            approvalData: {
                              ...prevState.approvalData, // 保留其他属性
                              IsNeedManagerAudit: e.target.value, // 更新 CAPPLICANT_TIME
                            },
                          }),
                          () => {
                            // console.log(this.state.approvalData);
                          }
                        );
                      }}
                    >
                      <Radio style={{ flexGrow: "0" }} value={true}>
                        需总经理审批
                      </Radio>
                      <Radio style={{ flexGrow: "0" }} value={false}>
                        不需总经理审批
                      </Radio>
                    </Radio.Group>
                  ) : (
                    ""
                  )}
                </View>
              </View>
              {this.state.approvalData.DealResult != "2" &&
              (this.state.data.CCURR_NODE == "申请审批" ||
                this.state.data.CCURR_NODE == "工艺经理指派" ||
                this.state.data.CCURR_NODE == "责任部经理指派") ? (
                <View
                  className={`${styles.flex} ${styles.ma_top10}`}
                  style={{ alignItems: "flex-start", width: "100%" }}
                >
                  <View
                    style={{ flex: "0 0 auto", width: "80px" }}
                    className={styles.title}
                  >
                    指派：
                  </View>
                  <View style={{ flex: "1 1 auto" }} className={styles.title}>
                    <Select
                      allowClear
                      style={{ flex: "0 1 auto", width: "100%" }}
                      showSearch
                      optionFilterProp="children"
                      placeholder=""
                      value={
                        this.state.approvalData.NextDealEmp
                          ? this.state.approvalData.NextDealEmp.cid
                          : undefined
                      }
                      onChange={(e) => {
                        const selectedNextDealEmp = this.state.NextDealEmpList.find(
                          (option) => option.cid == e
                        );
                        this.setState(
                          (prevState) => ({
                            approvalData: {
                              ...prevState.approvalData, // 保留其他属性
                              NextDealEmp: selectedNextDealEmp, // 更新 CAPPLICANT_TIME
                            },
                          }),
                          () => {}
                        );
                      }}
                      filterOption={(input, option) => {
                        return option.children.includes(input);
                      }}
                    >
                      {this.state.NextDealEmpList.length > 0 &&
                        this.state.NextDealEmpList.map((imte) => (
                          <Select.Option value={imte.cid}>
                            {imte.cdisplay_name}
                          </Select.Option>
                        ))}
                    </Select>
                  </View>
                </View>
              ) : (
                ""
              )}
              {this.state.data.CCURR_NODE == "部门经理审批" ||
              this.state.data.CCURR_NODE == "总经理审批" ? (
                <View
                  className={`${styles.flex} ${styles.ma_top10}`}
                  style={{ alignItems: "flex-start", width: "100%" }}
                >
                  <View
                    style={{ flex: "0 0 auto", width: "80px" }}
                    className={styles.title}
                  >
                    退回节点：
                  </View>
                  <View style={{ flex: "1 1 auto" }} className={styles.title}>
                    <Select
                      allowClear
                      style={{ flex: "0 1 auto", width: "100%" }}
                      showSearch
                      optionFilterProp="children"
                      placeholder=""
                      value={this.state.approvalData.ToNodeName}
                      onChange={(e) => {
                        this.setState(
                          (prevState) => ({
                            approvalData: {
                              ...prevState.approvalData, // 保留其他属性
                              ToNodeName: e, // 更新 CAPPLICANT_TIME
                            },
                          }),
                          () => {}
                        );
                      }}
                      filterOption={(input, option) => {
                        return option.children.includes(input);
                      }}
                    >
                      {this.state.NodeList.length > 0 &&
                        this.state.NodeList.map((imte) => (
                          <Select.Option value={imte.CNAME}>
                            {imte.CNAME}
                          </Select.Option>
                        ))}
                    </Select>
                  </View>
                </View>
              ) : (
                ""
              )}
            </div>
            <div className={styles.bottom}>
              <Button
                className={styles.button}
                onClick={() => {
                  this.clear();
                }}
              >
                流转信息
              </Button>
              <Button
                className={styles.button}
                type={"primary"}
                onClick={() => {
                  this.submitApproval();
                }}
                disabled={this.state.disabled}
              >
                {this.state.disabled ? "提交中..." : "提交"}
              </Button>
            </div>
          </div>
        ) : (
          <div className={styles.bottom}>
            <Button
              className={styles.button}
              onClick={() => {
                this.clear();
              }}
            >
              流转信息
            </Button>
            <Button
              className={styles.button}
              type={"primary"}
              onClick={() => {
                this.onSubmit(0);
              }}
              disabled={this.state.disabled}
            >
              {this.state.disabled ? "提交中..." : "提交"}
            </Button>
          </div>
        )}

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
const ExamineApprove1 = createForm()(ExamineApproveForm);
export default connect(function(arg) {
  return { ...arg };
})(ExamineApprove1);
