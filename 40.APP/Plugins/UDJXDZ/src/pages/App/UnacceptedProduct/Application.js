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
        // 工序名称
        CUNIT: "PNL",
        CPROCESS_NAME: null,
        // 申请单位
        CAPPLICANT_DEPARTMENT: null,
        CAPPLICANT_DEPT_NO: null,
        // 问题描述
        ERROR_MSG: null,

        // 申请人
        CAPPLICANT_MAN: "null",

        // 申请时间
        CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),

        // 主管确认
        CSUPERVISE_MAN: null,

        // 主管确认时间
        CSUPERVISE_TIME: null,

        // 责任工序
        CDISPOSAL_OPINION: null,

        // 品质确认人
        CQC_Confirm_MAN: null,

        // 品质确认时间
        CQC_Confirm_TIME: null,

        // 原因分析
        CCAUSE_ANALYSIS: null,

        // 改善措施
        CACTION: null,

        // 品质审核人
        CQC_AUDIT_MAN: null,

        // 品质审核时间
        CQC_AUDIT_TIME: null,

        // 生产部审批意见
        CAUDITMSG_SC: null,

        // 工艺部审批意见
        CAUDITMSG_GY: null,

        // 品质部审批意见
        CAUDITMSG_PZ: null,

        // 总经办审批意见
        CAUDITMSG_ZJB: null,

        // 不良类型描述(不良类型其他)
        CABNORMAL_OHTER: null,

        // 不良类型
        CABNORMAL_TYPE: null,

        // 料号/批号
        CLOT: null,

        // Lot卡号
        CLOT_NO: null,

        // 抽查数量
        CHECK_NUMBER: null,

        // 不良数量
        CNG_NUMBER: null,

        // 不良率
        CNG_RATE: null,

        // 品质部判定
        CQC_RULE: null,

        // 严重程度(品质部认为的严重程度)
        CQC_LEVEL: null,

        // 责任归属
        CQC_CRES_BELONG: null,

        // 责任归属其他描述
        CQC_CRES_BELONG_OTHER: null,

        // 处理意见
        CQC_VIEW: null,

        // 品质审核人意见
        CQC_CONFIRM_REMARK: null,

        // 品质主管确认
        CQC_CSUPERVISE_MAN: null,

        // 品质主管确认时间
        CQC_CSUPERVISE_TIME: null,

        // 工艺部跟进：(含返修方法)
        GY_REMARK: null,

        // 工艺部确认人(工艺工程师)
        GY_CONFIRM_MAN: null,

        // 工艺部确认时间
        GY_CONFIRM_TIME: null,

        // 工艺部主管确认
        GY_CSUPERVISE_MAN: null,

        // 工艺部主管确认时间
        GY_CSUPERVISE_TIME: null,

        // 分析人(责任部门(原因分析))
        CRES_CONFIRM_MAN: null,

        // 分析人确认时间(责任部门(原因分析))
        CRES_CONFIRM_TIME: null,

        // 改善措施确定(纠正和预防措施)
        CACTION_RULE: null,

        // 责任工序主管(改善措施确定)
        CACTION_CRES_SUPERVISE: null,

        // 责任工序主管确认时间(改善措施确定)
        CACTION_CRES_SUPERVISE_TIME: null,

        // 工艺部(改善措施确定)
        CACTION_GY_SUPERVISE: null,

        // 工艺部确认时间(改善措施确定)
        CACTION_GY_SUPERVISE_TIME: null,

        // 时间(改善措施确定)
        CACTION_TIME: null,

        // 责任工序经理(改善措施确定)
        CACTION_CRES_MANAGE: null,

        // 责任工序经理确认时间(改善措施确定)
        CACTION_CRES_MANAGE_TIME: null,

        // 跟进验证（品质部）
        CQC_FOLLOW_UP: null,

        // 编号(跟进验证（品质部）)
        CQC_FOLLOW_UP_NO: null,

        // 描述(跟进验证（品质部）)
        CQC_FOLLOW_UP_REMARK: null,

        // 跟进人（品质部）
        CQC_FOLLOW_UP_MAN: null,

        // 跟进人确认（品质部）
        CQC_FOLLOW_UP_MAN_TIME: null,

        // 单位主管（跟进验证，品质部）
        CQC_FOLLOW_UP_SUPERVISE: null,

        // 单位主管确认时间（跟进验证，品质部）
        CQC_FOLLOW_UP_SUPERVISE_TIME: null,

        // 跟进验证日期
        CQC_FOLLOW_UP_TIME: null,

        // 计划部审批意见
        CAUDITMSG_JH: null,

        // 采购部审批意见
        CAUDITMSG_CG: null,

        // 记录保存年数
        SAVE_TIME: null,

        // 不合格品表单编号
        CNG_NO: null,
        // 当前流程
        CCURR_NODE: null,
        // 不良类型
        CNG_TYPE: null,
        // 责任主管(原因分析）
        CRES_SUPERVISE: null,
        // 责任归属人
        CRES_HAVE_MAN: null,
        // 责任归属人确认时间
        CRES_HAVE_MAN_TIME: null,
        // 责任归属人主管
        CRES_HAVE_SUPERVISE: null,
        CPROCESS_NO: null,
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
      disabled: false, // 提交按钮禁用状态（防重复提交）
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
          },
          data1: {
            ...JSON.parse(localStorage.getItem("ApprovalListData")),
          },
        }),
        () => {
          console.log(this.state.data1, "000");
          console.log(localStorage.getItem("flag"), "111");
        }
      );
    }
    let _data1 = { ...JSON.parse(localStorage.getItem("ApprovalListData")) };
    this.setState(
      (prevState) => ({
        usercode: _data1.CUSER_CREATED,
        username: _data1.CAPPLICANT_MAN,
      }),
      () => {}
    );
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
        // 工序名称
        CUNIT: "PNL",
        CPROCESS_NAME: null,
        // 申请单位
        CAPPLICANT_DEPARTMENT: null,
        CAPPLICANT_DEPT_NO: null,
        // 问题描述
        ERROR_MSG: null,

        // 申请人
        CAPPLICANT_MAN: "null",

        // 申请时间
        CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),

        // 主管确认
        CSUPERVISE_MAN: null,

        // 主管确认时间
        CSUPERVISE_TIME: null,

        // 责任工序
        CDISPOSAL_OPINION: null,

        // 品质确认人
        CQC_Confirm_MAN: null,

        // 品质确认时间
        CQC_Confirm_TIME: null,

        // 原因分析
        CCAUSE_ANALYSIS: null,

        // 改善措施
        CACTION: null,

        // 品质审核人
        CQC_AUDIT_MAN: null,

        // 品质审核时间
        CQC_AUDIT_TIME: null,

        // 生产部审批意见
        CAUDITMSG_SC: null,

        // 工艺部审批意见
        CAUDITMSG_GY: null,

        // 品质部审批意见
        CAUDITMSG_PZ: null,

        // 总经办审批意见
        CAUDITMSG_ZJB: null,

        // 不良类型描述(不良类型其他)
        CABNORMAL_OHTER: null,

        // 不良类型
        CABNORMAL_TYPE: null,

        // 料号/批号
        CLOT: null,

        // Lot卡号
        CLOT_NO: null,

        // 抽查数量
        CHECK_NUMBER: null,

        // 不良数量
        CNG_NUMBER: null,

        // 不良率
        CNG_RATE: null,

        // 品质部判定
        CQC_RULE: null,

        // 严重程度(品质部认为的严重程度)
        CQC_LEVEL: null,

        // 责任归属
        CQC_CRES_BELONG: null,

        // 责任归属其他描述
        CQC_CRES_BELONG_OTHER: null,

        // 处理意见
        CQC_VIEW: null,

        // 品质审核人意见
        CQC_CONFIRM_REMARK: null,

        // 品质主管确认
        CQC_CSUPERVISE_MAN: null,

        // 品质主管确认时间
        CQC_CSUPERVISE_TIME: null,

        // 工艺部跟进：(含返修方法)
        GY_REMARK: null,

        // 工艺部确认人(工艺工程师)
        GY_CONFIRM_MAN: null,

        // 工艺部确认时间
        GY_CONFIRM_TIME: null,

        // 工艺部主管确认
        GY_CSUPERVISE_MAN: null,

        // 工艺部主管确认时间
        GY_CSUPERVISE_TIME: null,

        // 分析人(责任部门(原因分析))
        CRES_CONFIRM_MAN: null,

        // 分析人确认时间(责任部门(原因分析))
        CRES_CONFIRM_TIME: null,

        // 改善措施确定(纠正和预防措施)
        CACTION_RULE: null,

        // 责任工序主管(改善措施确定)
        CACTION_CRES_SUPERVISE: null,

        // 责任工序主管确认时间(改善措施确定)
        CACTION_CRES_SUPERVISE_TIME: null,

        // 工艺部(改善措施确定)
        CACTION_GY_SUPERVISE: null,

        // 工艺部确认时间(改善措施确定)
        CACTION_GY_SUPERVISE_TIME: null,

        // 时间(改善措施确定)
        CACTION_TIME: null,

        // 责任工序经理(改善措施确定)
        CACTION_CRES_MANAGE: null,

        // 责任工序经理确认时间(改善措施确定)
        CACTION_CRES_MANAGE_TIME: null,

        // 跟进验证（品质部）
        CQC_FOLLOW_UP: null,

        // 编号(跟进验证（品质部）)
        CQC_FOLLOW_UP_NO: null,

        // 描述(跟进验证（品质部）)
        CQC_FOLLOW_UP_REMARK: null,

        // 跟进人（品质部）
        CQC_FOLLOW_UP_MAN: null,

        // 跟进人确认（品质部）
        CQC_FOLLOW_UP_MAN_TIME: null,

        // 单位主管（跟进验证，品质部）
        CQC_FOLLOW_UP_SUPERVISE: null,

        // 单位主管确认时间（跟进验证，品质部）
        CQC_FOLLOW_UP_SUPERVISE_TIME: null,

        // 跟进验证日期
        CQC_FOLLOW_UP_TIME: null,

        // 计划部审批意见
        CAUDITMSG_JH: null,

        // 采购部审批意见
        CAUDITMSG_CG: null,

        // 记录保存年数
        SAVE_TIME: null,

        // 不合格品表单编号
        CNG_NO: null,
        // 当前流程
        CCURR_NODE: null,
        // 不良类型
        CNG_TYPE: null,
        // 责任主管(原因分析）
        CRES_SUPERVISE: null,
        // 责任归属人
        CRES_HAVE_MAN: null,
        // 责任归属人确认时间
        CRES_HAVE_MAN_TIME: null,
        // 责任归属人主管
        CRES_HAVE_SUPERVISE: null,
        CPROCESS_NO: null,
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
          console.log(e);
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
      if (this.state.process == "") {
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
    console.log(files, type, index);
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
    if (localStorage.getItem("flag") === "Add") {
      if (!this.state.data?.CPROCESS_NO) {
        Toast.info("请选择工序");
        return;
      }
      // 校验通过后、所有请求之前立即禁用，防止重复提交
      this.setState({ disabled: true, display: "flex" });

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

      const uploadPromises = this.state.files?.map((item) => {
        if (!item.CPATH) {
          // 将文件对象添加到 FormData 中
          let param = new FormData();
          param.append("formFile", item.file);
          return Application.UploadAttaches(param).then((res) => {
            if (res?.Success) {
              _data.AttachList.push({
                CTAB_NAME: "", // 保存关联的表
                CKIND: "01", //表单的某个部分
                CPATH: res.data.CFILE_PATH, // 附件路径（前端只有赋值这个字段，其他字段后端赋值）
                CBID: 0, // 业务表id
                CMAIN_ID: 0, // 处理单表ID
              });
            } else {
              // res 为 undefined 说明网络层已失败（request.js 已弹通知）
              // 无论哪种失败都中断主链，避免带着缺附件的数据继续保存
              return Promise.reject(res?.msg || "附件上传失败");
            }
          })
          .catch((error) => {
            // 处理上传失败的情况
            return Promise.reject(error);
            // this.$message.error('上传失败: ' + error.message);
          });
        }
      });
      if (uploadPromises?.length) {
        // 等待所有上传请求完成
        Promise.all(uploadPromises)
          .then(() => Application.SaveApplyBill(_data))
          .then((res) => {
            if (res?.Success) {
              message.success("提交成功");
              this.reset();
            } else if (res) {
              // 服务器返回的业务失败
              message.error(res.msg);
            }
            // res 为 undefined：网络层错误，request.js 已弹通知，这里不再重复提示
          })
          .catch((error) => {
            // 如果有任何一个请求失败，则会在这里捕获错误
            message.error("上传过程中出现错误: " + error);
          })
          .finally(() => {
            this.setState({ display: "none", disabled: false });
          });
      } else {
        Application.SaveApplyBill(_data).then((res) => {
          if (res?.Success) {
            message.success("提交成功");
            this.reset();
          } else if (res) {
            message.error(res.msg);
          }
          // res 为 undefined：网络层错误，request.js 已弹通知
        })
        .catch((err) => {
          message.error("保存失败: " + err);
        })
        .finally(() => {
          this.setState({ display: "none", disabled: false });
        });
      }
    } else {
      // 重新提交分支：补上防重和遮罩
      this.setState({ disabled: true, display: "flex" });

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
        AttachList: [...this.state.data.AttachList],
      };
      Application.SaveApplyBill(_data).then((res) => {
        if (res?.Success) {
          message.success("提交成功");
          this.reset();
        } else if (res) {
          message.error(res.msg);
        }
        // res 为 undefined：网络层错误，request.js 已弹通知
      })
      .catch((err) => {
        message.error("提交失败: " + err);
      })
      .finally(() => {
        this.setState({ display: "none", disabled: false });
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

  // //接收扫描条码数据
  // UpLoadBarCodeText = (barcode) => {
  //   if (key === '1') {
  //     this.setState({ model: barcode, current: 1 }, () => {
  //       this.GetData()
  //     })
  //   } else if (key === '2') {
  //     this.setState({ lotNo: barcode, current: 1 }, () => {
  //       this.GetData()
  //     })
  //   }

  // }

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
    // console.log('员工账号',e);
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
  // 提交处理函数
  handleSubmit = () => {
    // 这里继续你的原有提交逻辑
    this.showAlert(2);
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
            <View className={styles.flex} style={{ alignItems: "flex-start" }}>
              <span className={styles.title}>异常类型：</span>
              <Radio.Group
                className={styles.flex}
                style={{ flexWrap: "wrap" }}
                value={this.state.data.CABNORMAL_TYPE}
                onChange={(e) => {
                  this.onChange(e, "CABNORMAL_TYPE");
                  this.onChange("", "CABNORMAL_OHTER");
                }}
              >
                <Radio style={{ flexGrow: "0" }} value={0}>
                  来料
                </Radio>
                <Radio style={{ flexGrow: "0" }} value={1}>
                  制程
                </Radio>
                <Radio style={{ flexGrow: "0" }} value={2}>
                  FQA
                </Radio>
                <Radio style={{ flexGrow: "0" }} value={3}>
                  客诉
                </Radio>
                <Radio style={{ flexGrow: "0" }} value={4}>
                  退货
                </Radio>
                <View className={styles.flex} style={{ flexGrow: "1" }}>
                  <Radio value={5}>其它:</Radio>
                  <Input
                    style={{ flex: "1 1 auto", width: "20px" }}
                    value={this.state.data.CABNORMAL_OHTER}
                    disabled={this.state.data.CABNORMAL_TYPE != 5}
                    placeholder=""
                    onChange={(e) => {
                      this.onChange(e, "CABNORMAL_OHTER");
                    }}
                    allowClear
                  />
                </View>
              </Radio.Group>
            </View>
          </View>

          <View className={styles.ma_top10}>
            <View className={styles.flex}>
              <span className={styles.title}>不良类型：</span>
              <Input
                style={{ flex: "1 1 auto" }}
                value={this.state.data.CNG_TYPE}
                placeholder=""
                onChange={(e) => {
                  this.onChange(e, "CNG_TYPE");
                }}
                allowClear
              />
            </View>
          </View>

          <View className={styles.ma_top10}>
            <View className={styles.flex}>
              <span className={styles.title}>料号/批号：</span>
              <Select
                allowClear
                style={{ flex: "1 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                onSearch={this.GetCitemIdItems}
                placeholder=""
                value={this.state.data.CLOT}
                onChange={(e) => {
                  this.onChange(e, "CLOT");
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
              <span className={styles.title}>Lot卡号：</span>
              <Select
                allowClear
                style={{ flex: "1 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                onSearch={(e) => {
                  this.state.CLOT_List.forEach((imte) => {
                    if (this.state.data.CLOT == imte.CITEM_NO) {
                      this.GetMos(e, imte.CITEM_ID);
                    }
                  });
                }}
                placeholder=""
                value={this.state.data.CLOT_NO}
                onChange={(e) => {
                  this.onChange(e, "CLOT_NO");
                  if (!e) {
                    this.GetMos("");
                  }
                }}
              >
                {this.state.workOrder.length > 0 &&
                  this.state.workOrder.map((imte) => (
                    <Select.Option value={imte.CORDER_NO}>
                      {imte.CORDER_NO}
                    </Select.Option>
                  ))}
              </Select>
            </View>
          </View>

          <View className={`${styles.ma_top10}`}>
            <View className={styles.flex}>
              <span className={styles.title}>发生工序：</span>
              <Select
                allowClear
                style={{ flex: "0 1 auto", width: "100%" }}
                showSearch
                optionFilterProp="children"
                placeholder=""
                value={this.state.data.CPROCESS_NAME}
                onChange={(e) => {
                  this.onChange(e, "CPROCESS_NAME");
                  this.state.options2.forEach((item) => {
                    if (item.CPROCESS_NAME == e) {
                      this.onChange(item.CPROCESS_NO, "CPROCESS_NO");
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
            <View className={`${styles.ma_top10} ${styles.flex} `}>
              <span className={styles.title}>抽查数量：</span>
              <InputNumber
                value={this.state.data.CHECK_NUMBER}
                addonAfter={this.selectAfter()}
                onChange={(e) => {
                  this.onChange(e, "CHECK_NUMBER");
                  if (e && this.state.data.CNG_NUMBER) {
                    let sum = ((this.state.data.CNG_NUMBER / e) * 100).toFixed(
                      2
                    );
                    this.onChange(sum, "CNG_RATE");
                  }
                }}
              />
            </View>
          </View>

          <View className={`${styles.ma_top10} ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>不良数量：</span>
              <InputNumber
                value={this.state.data.CNG_NUMBER}
                onChange={(e) => {
                  this.onChange(e, "CNG_NUMBER");
                  if (this.state.data.CHECK_NUMBER && e) {
                    let sum = (
                      (e / this.state.data.CHECK_NUMBER) *
                      100
                    ).toFixed(2);
                    this.onChange(sum, "CNG_RATE");
                  }
                }}
              />
              &nbsp;
            </View>
            <View className={styles.flex}>
              <span className={styles.title} style={{ width: "60px" }}>
                不良率：
              </span>
              <InputNumber
                precision={2}
                value={this.state.data.CNG_RATE}
                onChange={(e) => {
                  this.onChange(e, "CNG_RATE");
                }}
              />
              %
            </View>
          </View>
          <View>
            <View>
              <span className={styles.title} style={{ width: "100px" }}>
                问题点描述：
              </span>
              <TextArea
                onChange={(e) => {
                  this.onChange(e, "ERROR_MSG");
                }}
                rows={4}
                value={this.state.data.ERROR_MSG}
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
          {/* <Button
            className={styles.button}
            type={"primary"}
            onClick={()=>{this.showAlert(1)}}
          >
            保存
          </Button> */}
          <Button
            className={styles.button}
            type={"primary"}
            onClick={this.handleSubmit}
            disabled={this.state.disabled}
          >
            {this.state.disabled ? "提交中..." : "提交"}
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
