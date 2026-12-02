import Inherit from "../Inherit"; //引入继承的类
import styles from "./Application.less";
import scanurl from "../../../assets/img/scan.png";
import { Modal, ImagePicker, View, Toast } from "antd-mobile";
import * as Application from "./Api";
import {
  Input,
  Button,
  Spin,
  DatePicker,
  Select,
  Radio,
  InputNumber,
  message,
} from "antd";
import moment from "moment";
const { TextArea } = Input;
var key = "1";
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
import * as Utils from "../../../utils/util";
import { JsonFormatter } from "tslint/lib/formatters";
// import { getDate } from "lib/tool";
const startFormat = "YYYY-MM-DD HH:mm:ss";
const dateFormat = "YYYY-MM-DD HH:mm:ss";
export default class RepairRequest extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      data: {
        CID: 0, // 如果是新增，必须将该字段置为0
        CCUSTOMER: "", //客户代码
        CITEM_NO: "", //产品型号
        CRESP_PROCESS_ID: 0, //责任工序ID
        CAPPLY_NAME: "蒋国良", // 申请人姓名
        CAPPLY_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), //申请日期
        CNO: "", //编号，由接口生成
        CCURR_STATUS: 0, //0:未提交 1:审批中 2：审批完成
        CCURR_NODE_ID: 0, //当前节点ID
        CCURR_NODE: "", //当前节点名称
        CIS_FINISH: 0, //0:未完成 1：已完成（结案）
        CFINISH_TIME: "0001-01-01 00:00:00", // 完成时间
        CSHIFT_NO: "", //班别，由接口生成
        CRESP_PROCESS_NAME: "", //责任工序名称
        CPROCESS_NO: "", //申请工序编号
        CAPPLY_PROCESS_NAME: "", //申请工序名称
        CAPPLY_PROCESS_NO: "", //申请工序编号
        CCYCLE: "", //周期
        CQTY: 0, //数量
        CUNIT: "PNL", //默认值
        CNG_NAME: "", //缺陷名称
        CNG_DESC: "", //缺陷描述
        CPZ_LET_OFF: "0", //厂内评估特采放行  Y：是 N：否
        CPZ_ACCPET: "0", //客户同意让步接受  Y：是 N：否
        CPZ_ADD_COMMENT: "", //补充意见
        CPZ_USER_NAME: "", //品质审核人
        CPZ_MAN: "", //品质审核人姓名
        CPZ_DATE: null, //品质审核日期
        CGY_REASON_ANALY: "", //工艺部原因分析
        CGY_CORR_ACTION: "", //纠正和改进措施
        CFQA_CONFIRM: "", // FQA确认
        CPZ_UNDER_LINE: "", //板边划线 Y:是 N：否
        CPZ_UNDER_LINE_DESC: "", //板边划线
        CPZ_OUTER_SIGN: "", //成品外箱标识 Y:是 N：否
        CPZ_OUTER_SIGN_DESC: "", //成品外箱标识
        CFQA_MAN: "", //FQA确认人姓名
        CFQA_DATE: null, //FQA确认日期
        CFQA_USER_NAME: "", //FQA确认人
        CGY_MAN: "", //工艺确认人姓名
        CGY_DATE: null, //工艺确认日期
        CGY_USER_NAME: "", //工艺确认人
        CPZ_SIGN_DEPTS: "", //品质制定会签部门名称，用逗号分开
        CPZ_SIGN_DEPT_NOS: "", //品质制定会签部门编号，用逗号分开：03：品质部 02：生产部  11:工艺部 1401:计划 12：工程部 0312:品质售后 FGLD:分管领导 01：总经理
        CPZ_USER_NAME_IN: "", //品质确认录入人（跟品质审核人相同）
        CPZ_MAN_IN: "", //品质确认录入人
        CPZ_DATE_IN: null, //品质确认录入时间
        CGY_USER_NAME_IN: "", //工艺录入人（与工艺确认人不同）
        CGY_MAN_IN: "", //工艺录入
        CGY_DATE_IN: null, //工艺录入时间
        CFQA_USER_NAME_IN: "", //fqa录入人
        CFQA_MAN_IN: "", //fqa录入人
        CFQA_DATE_IN: null, //fqa录入时间
        CRESULT: "", //特采单审批结果OK/NG
        CRESULT_DESC: "", //结果描述
        ExamineNode: null, //当前审核节点（只在审批环节有用）
        Mode: 1, // 1：保存不提交 2：保存并提交
        RealName: "", //当前登录人真实姓名（在审核环节必须赋值）
        CUSER_CREATED: "JGL", //当前登录人（在审核环节必须赋值）
        AttachList: null, //附件，每个环节都需要
        SignNodeList: null, // 会签节点03：品质部 02：生产部  11:工艺部 1401:计划 12：工程部 0312:品质售后 FGLD:分管领导 01：总经理
      },
      usercode: "", //员工编号
      username: "", //员工名称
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
    //PC端调试
    if (process.env.NODE_ENV == "development") {
      this.init();
    }
  }
  init = () => {
    if (localStorage.getItem("flag") == "resubmit") {
      this.setState(
        (prevState) => ({
          data: {
            ...prevState.data, // 保留其他属性
            ...JSON.parse(localStorage.getItem("ApprovalListData1")),
            CHECK_NUMBER: JSON.parse(localStorage.getItem("ApprovalListData1"))
              .CQTY,
          },
          data1: {
            ...JSON.parse(localStorage.getItem("ApprovalListData")),
          },
        }),
        () => {
          console.log(this.state.data, "000");
          console.log(localStorage.getItem("flag"), "111");
          let _data1 = {
            ...JSON.parse(localStorage.getItem("ApprovalListData")),
          };
          this.setState(
            (prevState) => ({
              usercode: _data1.CUSER_CREATED,
              username: _data1.CAPPLY_NAME,
            }),
            () => {}
          );
        }
      );
    }
    this.setState(
      (prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"), // 更新 CAPPLICANT_TIME
          CAPPLICANT_MAN: this.UserName, // 更新 CAPPLICANT_TIME
        },
      }),
      () => {}
    );
    this.GetCprocessNoItems();
    this.GetCitemIdItems("");
    this.GetMos("");
    this.GetProcessList("");
  };
  reset = () => {
    this.setState({
      data: {
        CID: 0, // 如果是新增，必须将该字段置为0
        CCUSTOMER: "", //客户代码
        CITEM_NO: "", //产品型号
        CRESP_PROCESS_ID: 0, //责任工序ID
        CAPPLY_NAME: "蒋国良", // 申请人姓名
        CAPPLY_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), //申请日期
        CNO: "", //编号，由接口生成
        CCURR_STATUS: 0, //0:未提交 1:审批中 2：审批完成
        CCURR_NODE_ID: 0, //当前节点ID
        CCURR_NODE: "", //当前节点名称
        CIS_FINISH: 0, //0:未完成 1：已完成（结案）
        CFINISH_TIME: "0001-01-01 00:00:00", // 完成时间
        CSHIFT_NO: "", //班别，由接口生成
        CRESP_PROCESS_NAME: "", //责任工序名称
        CPROCESS_NO: "", //申请工序编号
        CAPPLY_PROCESS_NAME: "", //申请工序名称
        CCYCLE: "", //周期
        CQTY: 0, //数量
        CUNIT: "PNL", //默认值
        CNG_NAME: "", //缺陷名称
        CNG_DESC: "", //缺陷描述
        CPZ_LET_OFF: "0", //厂内评估特采放行  Y：是 N：否
        CPZ_ACCPET: "0", //客户同意让步接受  Y：是 N：否
        CPZ_ADD_COMMENT: "", //补充意见
        CPZ_USER_NAME: "", //品质审核人
        CPZ_MAN: "", //品质审核人姓名
        CPZ_DATE: null, //品质审核日期
        CGY_REASON_ANALY: "", //工艺部原因分析
        CGY_CORR_ACTION: "", //纠正和改进措施
        CFQA_CONFIRM: "", // FQA确认
        CPZ_UNDER_LINE: "", //板边划线 Y:是 N：否
        CPZ_UNDER_LINE_DESC: "", //板边划线
        CPZ_OUTER_SIGN: "", //成品外箱标识 Y:是 N：否
        CPZ_OUTER_SIGN_DESC: "", //成品外箱标识
        CFQA_MAN: "", //FQA确认人姓名
        CFQA_DATE: null, //FQA确认日期
        CFQA_USER_NAME: "", //FQA确认人
        CGY_MAN: "", //工艺确认人姓名
        CGY_DATE: null, //工艺确认日期
        CGY_USER_NAME: "", //工艺确认人
        CPZ_SIGN_DEPTS: "", //品质制定会签部门名称，用逗号分开
        CPZ_SIGN_DEPT_NOS: "", //品质制定会签部门编号，用逗号分开：03：品质部 02：生产部  11:工艺部 1401:计划 12：工程部 0312:品质售后 FGLD:分管领导 01：总经理
        CPZ_USER_NAME_IN: "", //品质确认录入人（跟品质审核人相同）
        CPZ_MAN_IN: "", //品质确认录入人
        CPZ_DATE_IN: null, //品质确认录入时间
        CGY_USER_NAME_IN: "", //工艺录入人（与工艺确认人不同）
        CGY_MAN_IN: "", //工艺录入
        CGY_DATE_IN: null, //工艺录入时间
        CFQA_USER_NAME_IN: "", //fqa录入人
        CFQA_MAN_IN: "", //fqa录入人
        CFQA_DATE_IN: null, //fqa录入时间
        CRESULT: "", //特采单审批结果OK/NG
        CRESULT_DESC: "", //结果描述
        ExamineNode: null, //当前审核节点（只在审批环节有用）
        Mode: 1, // 1：保存不提交 2：保存并提交
        RealName: "", //当前登录人真实姓名（在审核环节必须赋值）
        CUSER_CREATED: "JGL", //当前登录人（在审核环节必须赋值）
        AttachList: null, //附件，每个环节都需要
        SignNodeList: null, // 会签节点03：品质部 02：生产部  11:工艺部 1401:计划 12：工程部 0312:品质售后 FGLD:分管领导 01：总经理
      },
      display: "none",
      files: [],
      AttachList: [],
      multiple: false,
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
      if (this.state.CRESP_PROCESS_NAME == "") {
        message.error({
          content: "请选择责任工序",
          style: {
            marginTop: "20vh",
          },
        });
        // document.getElementById("process").select();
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
    if (type === "CRESP_PROCESS_NAME") {
      this.state.options3.forEach((item) => {
        if (item.CPROCESS_NAME == e) {
          this.setState((prevState) => ({
            data: {
              ...prevState.data,
              CRESP_PROCESS_ID: item.CID,
            },
          }));
        }
      });
    }
  };
  GetCprocessNoItems = (e) => {
    Application.GetCprocessNoItems(e || "").then((res) => {
      if (res.Success) {
        this.setState(
          {
            options2: res.data,
          },
          () => {}
        );
      } else {
        message.error(res.msg);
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
    Application.GetProcessList(e || "").then((res) => {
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
  GetCitemIdItems = (val) => {
    let params = {
      condition: val,
      number: 100,
    };
    Application.GetCitemIdItems(params).then((res) => {
      if (res.Success) {
        this.setState({
          CLOT_List: res.data,
        });
      } else {
        this.setState({
          CLOT_List: [],
        });
        message.error(res.msg);
      }
    });
  };
  GetMos = (val, ID) => {
    let params = {
      condition: val,
      itemId: ID || 0,
      number: 100,
    };
    Application.GetMos(params).then((res) => {
      if (res.Success) {
        this.setState({
          workOrder: res.data,
        });
      } else {
        this.setState({
          workOrder: [],
        });
        message.error(res.msg);
      }
    });
  };
  Scan = () => {};

  showAlert = (Mode) => {
    if (!this.state.data?.CRESP_PROCESS_NAME) {
      Toast.info("请选择责任工序");
      return;
    }
    let _data = {
      CID: this.state.data.CID || 0, // 新增时，必须填0，修改不要赋值
      // "CAPPLICANT_DEPARTMENT": this.state.data.CAPPLICANT_DEPARTMENT, // 申请单位
      // "CAPPLICANT_DEPT_NO": this.state.data.CAPPLICANT_DEPT_NO, // 申请单位
      CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
      CAPPLICANT_MAN: this.state.username, //申请人姓名
      CUSER_CREATED: this.state.usercode, //申请人账号
      CABNORMAL_TYPE: this.state.data.CABNORMAL_TYPE, //异常类型
      CNG_TYPE: this.state.data.CNG_TYPE, //不良类型
      CLOT: this.state.data.CLOT, //料号
      CLOT_NO: this.state.data.CLOT_NO, //Lot卡号
      // 工序名称
      CPROCESS_NAME: this.state.data?.CPROCESS_NAME,
      CPROCESS_NO: this.state.data?.CPROCESS_NO,
      CHECK_NUMBER: this.state.data.CHECK_NUMBER, //抽检数量
      CNG_NUMBER: this.state.data.CNG_NUMBER, //不良数量
      CNG_RATE: this.state.data.CNG_RATE, //不良率
      ERROR_MSG: this.state.data.ERROR_MSG, //问题描述
      CUNIT: this.state.data.CUNIT, // 单位
      CSUPERVISE_MAN: "", // 单位
      CDEAL_CONTETNT: "", // 单位
      CNG_NO: this.state.data.CNG_NO, //处理单编号
      Mode: Mode,
      CABNORMAL_OHTER: this.state.data.CABNORMAL_OHTER, //异常类型（其他
      AttachList: [...this.state.AttachList],
    };
    let _data1 = {
      CID: this.state.data.CID || 0, // 新增时，必须填0，修改不要赋值
      CCUSTOMER: this.state.data.CCUSTOMER, //客户代码
      CITEM_NO: this.state.data.CITEM_NO, //产品型号
      CRESP_PROCESS_ID: this.state.data.CRESP_PROCESS_ID, //责任工序ID
      CAPPLY_NAME: this.state.username, // 申请人姓名
      CAPPLY_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), //申请日期
      CNO: this.state.data.CNO ? this.state.data.CNO : "", //编号，由接口生成
      CCURR_STATUS: 0, //0:未提交 1:审批中 2：审批完成
      CCURR_NODE_ID: 0, //当前节点ID
      CCURR_NODE: "", //当前节点名称
      CIS_FINISH: 0, //0:未完成 1：已完成（结案）
      CFINISH_TIME: "0001-01-01 00:00:00", // 完成时间
      CSHIFT_NO: "", //班别，由接口生成
      CRESP_PROCESS_NAME: this.state.data.CRESP_PROCESS_NAME, //责任工序名称
      CPROCESS_NO: this.state.data.CPROCESS_NO, //工序编号
      CAPPLY_PROCESS_NO: this.state.data.CAPPLY_PROCESS_NO, //申请工序编号
      CAPPLY_PROCESS_NAME: this.state.data.CAPPLY_PROCESS_NAME, //申请工序名称
      CCYCLE: this.state.data.CCYCLE, //周期
      CQTY: this.state.data.CQTY, //数量
      CUNIT: this.state.data.CUNIT, //默认值
      CNG_NAME: this.state.data.CNG_NAME, //缺陷名称
      CNG_DESC: this.state.data.CNG_DESC, //缺陷描述
      CPZ_LET_OFF: "0", //厂内评估特采放行  Y：是 N：否
      CPZ_ACCPET: "0", //客户同意让步接受  Y：是 N：否
      CPZ_ADD_COMMENT: "", //补充意见
      CPZ_USER_NAME: "", //品质审核人
      CPZ_MAN: "", //品质审核人姓名
      CPZ_DATE: null, //品质审核日期
      CGY_REASON_ANALY: "", //工艺部原因分析
      CGY_CORR_ACTION: "", //纠正和改进措施
      CFQA_CONFIRM: "", // FQA确认
      CPZ_UNDER_LINE: "", //板边划线 Y:是 N：否
      CPZ_UNDER_LINE_DESC: "", //板边划线
      CPZ_OUTER_SIGN: "", //成品外箱标识 Y:是 N：否
      CPZ_OUTER_SIGN_DESC: "", //成品外箱标识
      CFQA_MAN: "", //FQA确认人姓名
      CFQA_DATE: null, //FQA确认日期
      CFQA_USER_NAME: "", //FQA确认人
      CGY_MAN: "", //工艺确认人姓名
      CGY_DATE: null, //工艺确认日期
      CGY_USER_NAME: "", //工艺确认人
      CPZ_SIGN_DEPTS: "", //品质制定会签部门名称，用逗号分开
      CPZ_SIGN_DEPT_NOS: "", //品质制定会签部门编号，用逗号分开：03：品质部 02：生产部  11:工艺部 1401:计划 12：工程部 0312:品质售后 FGLD:分管领导 01：总经理
      CPZ_USER_NAME_IN: "", //品质确认录入人（跟品质审核人相同）
      CPZ_MAN_IN: "", //品质确认录入人
      CPZ_DATE_IN: null, //品质确认录入时间
      CGY_USER_NAME_IN: "", //工艺录入人（与工艺确认人不同）
      CGY_MAN_IN: "", //工艺录入
      CGY_DATE_IN: null, //工艺录入时间
      CFQA_USER_NAME_IN: "", //fqa录入人
      CFQA_MAN_IN: "", //fqa录入人
      CFQA_DATE_IN: null, //fqa录入时间
      CRESULT: "", //特采单审批结果OK/NG
      CRESULT_DESC: "", //结果描述
      ExamineNode: null, //当前审核节点（只在审批环节有用）
      Mode: Mode, // 1：保存不提交 2：保存并提交
      RealName: this.state.username, //当前登录人真实姓名（在审核环节必须赋值）
      CUSER_CREATED: this.state.usercode, //当前登录人（在审核环节必须赋值）
      AttachList: [...this.state.AttachList],
      SignNodeList: null,
    };
    this.setState({ display: "flex" });
    const uploadPromises = this.state.files?.map((item) => {
      if (!item.CPATH) {
        // 将文件对象添加到 FormData 中
        let param = new FormData();
        param.append("formFile", item.file);
        return Application.UploadAttaches(param)
          .then((res) => {
            if (res.Success) {
              _data1.AttachList.push({
                CTAB_NAME: "", // 保存关联的表
                CKIND: "01", //表单的某个部分
                CPATH: res.data.CFILE_PATH, // 附件路径（前端只有赋值这个字段，其他字段后端赋值）
                CBID: 0, // 业务表id
                CMAIN_ID: 0, // 处理单表ID
              });
            } else {
              this.setState({ display: "none" });
              Toast.fail(res.msg);
            }
          })
          .catch((error) => {
            // 处理上传失败的情况
            return Promise.reject(error);
            // this.$message.error('上传失败: ' + error.message);
          });
      }
    });
    // return;
    if (uploadPromises?.length) {
      // 等待所有上传请求完成
      Promise.all(uploadPromises)
        .then(() => {
          // 所有文件上传完成后执行的操作
          Application.SaveApplyBill(_data1).then((res) => {
            if (res.Success) {
              this.setState({ display: "none" });
              message.success("提交成功");
              this.reset();
            } else {
              this.setState({ display: "none" });
              message.error(res.msg);
            }
          });
        })
        .catch((error) => {
          // 如果有任何一个请求失败，则会在这里捕获错误
          message.error("上传过程中出现错误: " + error);
          this.setState({ display: "none" });
        });
    } else {
      Application.SaveApplyBill(_data1).then((res) => {
        if (res.Success) {
          this.setState({ display: "none" });
          message.success("提交成功");
          this.reset();
        } else {
          this.setState({ display: "none" });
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
  };
  commit = () => {};

  clear = () => {
    this.setState({});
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
    this.setState({ usercode: e.target.value });
  };

  //校验员工账号并返回员工名称
  GetEmpolyInfo = () => {
    Application.GetEmpolyInfo(this.state.usercode).then((res) => {
      // if(res == undefined) return
      if (res.Success) {
        localStorage.setItem(
          "FirstMaterialexpires",
          `${this.state.usercode}|${
            res.data[0].Name
          }|${new Date().getTime()}|${2 * 60 * 60 * 1000}`
        );
        this.setState({ username: res.data[0].Name });
        // this.WipCodeInput.select()
        // document.getElementById('process').select()
      } else {
        message.error(res.msg);
        this.UserCodeInput.select();
      }
    });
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
                style={{ flex: "1 1 auto" }}
                inputReadOnly
                onChange={this.onChangeBegin}
                value={moment(this.state.data.CAPPLICANT_TIME)}
                format={dateFormat}
                showTime={{
                  format: "hh:mm:ss",
                }}
              />
            </View>
            <View className={`${styles.ma_top10}${styles.flex}`}>
              <View className={styles.title}>申请人：</View>
              <Input
                // disabled
                style={{ flex: "0 8 auto", width: "50%" }}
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
                    width="20"
                    height="20"
                    onClick={() => {
                      this.onscan("1");
                    }}
                  />
                }
              />
              <span style={{ width: "30%", flex: "0 0 auto", marginLeft: 5 }}>
                {this.state.username}
              </span>
            </View>
          </View>

          <View className={styles.ma_top10}>
            <View className={styles.flex}>
              <span className={styles.title}>客户代码：</span>
              <Input
                style={{ flex: "1 1 auto" }}
                value={this.state.data.CCUSTOMER}
                placeholder=""
                onChange={(e) => {
                  this.onChange(e, "CCUSTOMER");
                }}
                allowClear
              />
            </View>
          </View>

          <View className={`${styles.ma_top10}`}>
            <View className={styles.flex}>
              <span className={styles.title}>申请工序：</span>
              <Select
                allowClear
                style={{ flex: "0 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                placeholder=""
                value={this.state.data.CAPPLY_PROCESS_NAME}
                onChange={(e) => {
                  this.onChange(e, "CAPPLY_PROCESS_NAME");
                  this.state.options2.forEach((item) => {
                    if (item.CPROCESS_NAME == e) {
                      this.onChange(item.CPROCESS_NO, "CAPPLY_PROCESS_NO");
                    }
                  });
                }}
                filterOption={(input, option) => {
                  return option.children.includes(input);
                }}
              >
                {this.state.options2.length > 0 &&
                  this.state.options2.map((imte) => (
                    <Select.Option value={imte.CPROCESS_NAME}>
                      {imte.CPROCESS_NAME}
                    </Select.Option>
                  ))}
              </Select>
            </View>
          </View>

          <View className={`${styles.ma_top10}`}>
            <View className={styles.flex}>
              <span className={styles.title}>责任工序：</span>
              <Select
                allowClear
                style={{ flex: "0 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                placeholder=""
                value={this.state.data.CRESP_PROCESS_NAME}
                onChange={(e) => {
                  this.onChange(e, "CRESP_PROCESS_NAME");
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

          <View className={styles.ma_top10}>
            <View className={styles.flex}>
              <span className={styles.title}>生产料号：</span>
              <Select
                allowClear
                style={{ flex: "1 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                onSearch={this.GetCitemIdItems}
                placeholder=""
                value={this.state.data.CITEM_NO}
                onChange={(e) => {
                  this.onChange(e, "CITEM_NO");
                  this.state.CLOT_List.forEach((imte) => {
                    if (e == imte.CITEM_NO) {
                      this.GetMos("", imte.CITEM_ID);
                    }
                  });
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

          <View className={styles.ma_top10}>
            <View className={styles.flex}>
              <span className={styles.title}>周期：</span>
              <Input
                style={{ flex: "1 1 auto" }}
                value={this.state.data.CCYCLE}
                placeholder=""
                onChange={(e) => {
                  this.onChange(e, "CCYCLE");
                }}
                allowClear
              />
            </View>
          </View>

          <View className={`${styles.ma_top10} ${styles.flex} `}>
            <span className={styles.title}>不良数量：</span>
            <InputNumber
              value={this.state.data.CHECK_NUMBER}
              addonAfter={this.selectAfter()}
              onChange={(e) => {
                this.onChange(e, "CQTY");
                if (e && this.state.data.CQTY) {
                  let sum = ((this.state.data.CQTY / e) * 100).toFixed(2);
                  //   this.onChange(sum, "CNG_RATE");
                }
              }}
            />
          </View>

          <View className={`${styles.ma_top10} ${styles.flex} `}>
            <span className={styles.title}>缺陷名称：</span>
            <Input
              value={this.state.data.CNG_NAME}
              onChange={(e) => {
                this.onChange(e, "CNG_NAME");
              }}
            />
          </View>

          <View>
            <View>
              <span className={styles.title} style={{ width: "100px" }}>
                缺陷描述：
              </span>
              <TextArea
                onChange={(e) => {
                  this.onChange(e, "CNG_DESC");
                }}
                rows={4}
                value={this.state.data.CNG_DESC}
              ></TextArea>
            </View>
            <View></View>
          </View>
          <View>
            <View>
              <span className={styles.title}>图片:</span>
            </View>
            <View>
              <ImagePicker
                files={this.state.files}
                onChange={this.onChange1}
                onImageClick={(index, fs) => console.log(index, fs)}
                selectable={this.state.files.length < 7}
                multiple={this.state.multiple}
              />
            </View>
          </View>
        </div>
        <div className={styles.bottom}>
          <Button
            className={styles.button}
            type={"primary"}
            onClick={() => {
              this.showAlert(2);
            }}
            disabled={this.state.disabled}
          >
            提交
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
