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
} from "antd";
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
        CPROC_NAME: null,
        // 申请单位
        CAPPLICANT_DEPARTMENT: null,
        // 问题描述
        ERROR_MSG: null,

        // 申请人
        CAPPLICANT_MAN: null,

        // 申请时间
        CAPPLICANT_TIME: null,

        // 主管确认
        CSUPERVISE_MAN: null,

        // 主管确认时间
        CSUPERVISE_TIME: null,
        CCONFIG_RESULT: null,

        // 责任工序
        CDISPOSAL_OPINION: null,

        // 品质确认人
        CIS_CONFIG_MAN_PZ: null,

        // 品质确认时间
        CIS_CONFIG_TIME_PZ: null,

        // 原因分析
        CCAUSE_ANALYSIS: null,

        // 改善措施
        CACTION: null,

        // 品质审核人
        CQC_AUDIT_MAN: null,

        // 品质审核时间
        CQC_AUDIT_TIME: null,

        // 生产部部门经理审批
        CAUDITMSG_SC: null,

        // 工艺部部门经理审批
        CAUDITMSG_GY: null,

        // 品质部部门经理审批
        CAUDITMSG_PZ: null,

        // 总经办部门经理审批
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
        COTHER: null,

        // 处理意见
        CHAND_SUGGEST_ITEM: null,
        CHAND_SUGGEST: null,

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
        NextDealEmp: null,

        // 工艺部确认时间(改善措施确定)
        CACTION_GY_SUPERVISE_TIME: null,

        // 时间(改善措施确定)
        CACTION_TIME: null,

        // 责任工序经理(改善措施确定)
        CACTION_CRES_MANAGE: null,

        // 责任工序经理确认时间(改善措施确定)
        CACTION_CRES_MANAGE_TIME: null,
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

        // 计划部部门经理审批
        CAUDITMSG_JH: null,

        // 采购部部门经理审批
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
      },
      data1: {},
      display: "none",
      files: [],
      AttachList: [],
      multiple: false,
      options2: [],
      options3: [],
      CLOT_List: [],
      workOrder: [],
      formData1: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: this.UserCode, //申请人, //处理人账号
        RealName: this.UserName, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData2: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: this.UserCode, //申请人, //处理人账号
        RealName: this.UserName, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData3: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: this.UserCode, //申请人, //处理人账号
        RealName: this.UserName, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData4: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: this.UserCode, //申请人, //处理人账号
        RealName: this.UserName, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData5: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: this.UserCode, //申请人, //处理人账号
        RealName: this.UserName, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData6: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: this.UserCode, //申请人, //处理人账号
        RealName: this.UserName, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      GetRoleAll: [205359627268166, 212468888121414], //权限主管列表
      CCURR_NODE: [
        "未提交",
        "品质确认",
        "责任归属确认",
        "工艺部跟进",
        "责任部门原因分析",
        "纠正和预防措施",
        "纠正和预防措施工艺确认",
        "品质部跟进验证",
        "部门经理审批",
        "完成",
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
    this.setState(
      (prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          ...JSON.parse(localStorage.getItem("ApprovalListData")),
        },
        data1: {
          ...JSON.parse(localStorage.getItem("ApprovalListData1")),
        },
      }),
      () => {
        console.log(this.state.data1, "000");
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
    if (_data1.GyFollowUpList?.length) {
      this.setState(
        (prevState) => ({
          data: {
            ...prevState.data, // 保留其他属性
            GY_CONFIRM_MAN: _data1.GyFollowUpList[0]?.CGY_CONFIRM_MAN,
            GY_CONFIRM_TIME: _data1.GyFollowUpList[0]?.CGY_CONFIRM_TIME,
            GY_CSUPERVISE_MAN: _data1.GyFollowUpList[0]?.CGY_CSUPERVISE_MAN,
            GY_CSUPERVISE_TIME: _data1.GyFollowUpList[0]?.CGY_CSUPERVISE_TIME,
            CCRES_SUPERVISE_RESULT:
              _data1.GyFollowUpList[0]?.CCRES_SUPERVISE_RESULT,
            GY_REMARK: _data1.GyFollowUpList[0]?.CGY_REMARK,
          },
        }),
        () => {}
      );
    }
    if (_data1.PzFollowUpList?.length) {
      this.setState(
        (prevState) => ({
          data: {
            ...prevState.data, // 保留其他属性
            CQC_FOLLOW_UP: _data1.PzFollowUpList[0]?.CQC_FOLLOW_UP,
            CQC_FOLLOW_UP_NO: _data1.PzFollowUpList[0]?.CQC_FOLLOW_UP_NO,
            CQC_FOLLOW_UP_REMARK:
              _data1.PzFollowUpList[0]?.CQC_FOLLOW_UP_REMARK,
            CQC_FOLLOW_UP_MAN: _data1.PzFollowUpList[0]?.CQC_FOLLOW_UP_MAN,
            CQC_FOLLOW_UP_TIME: _data1.PzFollowUpList[0]?.CQC_FOLLOW_UP_TIME,
            CQC_FOLLOW_UP_SUPERVISE:
              _data1.PzFollowUpList[0]?.CQC_FOLLOW_UP_SUPERVISE,
            CQC_FOLLOW_UP_SUPERVISE_TIME:
              _data1.PzFollowUpList[0]?.CQC_FOLLOW_UP_SUPERVISE_TIME,
            CCRES_SUPERVISE_RESULT3:
              _data1.PzFollowUpList[0]?.CCRES_SUPERVISE_RESULT,
          },
        }),
        () => {}
      );
    }
    if (_data1.ExamineList?.length) {
      _data1.ExamineList.forEach((item) => {
        if (item.CKIND == "01" && !this.state.formData1.CID) {
          this.setState(
            (prevState) => ({
              formData1: item,
            }),
            () => {}
          );
        } else if (item.CKIND == "02" && !this.state.formData2.CID) {
          this.setState(
            (prevState) => ({
              formData2: item,
            }),
            () => {}
          );
        } else if (item.CKIND == "03" && !this.state.formData3.CID) {
          this.setState(
            (prevState) => ({
              formData3: item,
            }),
            () => {}
          );
        } else if (item.CKIND == "04" && !this.state.formData4.CID) {
          this.setState(
            (prevState) => ({
              formData4: item,
            }),
            () => {}
          );
        } else if (item.CKIND == "05" && !this.state.formData5.CID) {
          this.setState(
            (prevState) => ({
              formData5: item,
            }),
            () => {}
          );
        } else if (item.CKIND == "06" && !this.state.formData6.CID) {
          this.setState(
            (prevState) => ({
              formData6: item,
            }),
            () => {}
          );
        }
      });
    }

    if (_data1.ReasonAnalyList?.length) {
      this.setState(
        (prevState) => ({
          data: {
            ...prevState.data, // 保留其他属性
            CRES_CONFIRM_MAN: _data1.ReasonAnalyList[0]?.CRES_CONFIRM_MAN,
            CRES_SUPERVISE: _data1.ReasonAnalyList[0]?.CCRES_SUPERVISE,
            CRES_SUPERVISE_TIME:
              _data1.ReasonAnalyList[0]?.CCRES_SUPERVISE_TIME,
            CRES_SUPERVISE_RESULT1:
              _data1.ReasonAnalyList[0]?.CCRES_SUPERVISE_RESULT,
            CRES_CONFIRM_TIME: _data1.ReasonAnalyList[0]?.CRES_CONFIRM_TIME,
            CCAUSE_ANALYSIS: _data1.ReasonAnalyList[0]?.CCONTENT,
          },
        }),
        () => {}
      );
    }
    if (_data1.PrecautionList?.length) {
      this.setState(
        (prevState) => ({
          data: {
            ...prevState.data, // 保留其他属性
            CACTION_RULE: _data1.PrecautionList[0]?.CACTION_RULE,
            CACTION_CRES_SUPERVISE_TIME:
              _data1.PrecautionList[0]?.CACTION_CRES_SUPERVISE_TIME,
            CACTION_CRES_SUPERVISE:
              _data1.PrecautionList[0]?.CACTION_CRES_SUPERVISE,
            CACTION_GY_SUPERVISE:
              _data1.PrecautionList[0]?.CACTION_GY_SUPERVISE,
            CACTION_GY_SUPERVISE_TIME:
              _data1.PrecautionList[0]?.CACTION_GY_SUPERVISE_TIME,
            CACTION_TIME: _data1.PrecautionList[0]?.CACTION_TIME,
            CDISPOSAL_OPINION: _data1.PrecautionList[0]?.CCONTENT,
            CACTION_CRES_MANAGE: _data1.PrecautionList[0]?.CACTION_CRES_MANAGE,
            CACTION_CRES_MANAGE_TIME:
              _data1.PrecautionList[0]?.CACTION_CRES_MANAGE_TIME,
            CCRES_SUPERVISE_RESULT2:
              _data1.PrecautionList[0]?.CCRES_SUPERVISE_RESULT,
          },
        }),
        () => {}
      );
    }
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
      this.RedirectTo("/App/UnacceptedProduct/FlowInformation");
    } else {
      this.goToThirdPage("流转信息", "/App/UnacceptedProduct/FlowInformation");
    }
  };
  onChangeBegin = (date, dateString) => {
    console.log(date.format(startFormat));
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
        <div className={styles.box}>
          <View className={`${styles.View} ${styles.flex}`}>
            <View>
              <span className={styles.title} style={{ flex: "0 0 auto" }}>
                日期：
              </span>
              {/* <DatePicker style={{flex:'1 1 auto'}} inputReadOnly onChange={this.onChangeBegin}   value={moment(this.state.data.CAPPLICANT_TIME)} format={dateFormat}
                showTime={{
                  format: 'hh:mm:ss',
              }} /> */}
              {this.state.data.CAPPLICANT_TIME}
            </View>
            <View>
              <span className={styles.title}>申请人：</span>
              <span className={styles.title}>
                {this.state.data.CAPPLICANT_MAN}
              </span>
            </View>
          </View>
          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title}>编号：</span>
              {this.state.data.CNG_NO}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>申请单位：</span>
              {this.state.data.CAPPLICANT_DEPARTMENT}
            </View>
          </View>

          <View className={styles.View}>
            <View className={styles.flex} style={{ alignItems: "flex-start" }}>
              <span className={styles.title}>异常类型：</span>
              {this.CABNORMAL_TYPE(this.state.data.CABNORMAL_TYPE)}
              {this.state.data.CABNORMAL_TYPE == 5 ? (
                <span>：{this.state.data.CABNORMAL_OHTER}</span>
              ) : (
                ""
              )}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>不良类型：</span>
              {this.state.data.CNG_TYPE}
            </View>
          </View>
          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title} style={{ width: "90px" }}>
                料号/批号：
              </span>
              {this.state.data.CLOT}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>Lot卡号：</span>
              {this.state.data.CLOT_NO}
            </View>
          </View>

          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title}>发生工序：</span>
              {this.state.data.CPROCESS_NAME}
            </View>
            <View className={`${styles.flex} `}>
              <span className={styles.title}>抽查数量：</span>
              {this.state.data.CHECK_NUMBER}&nbsp;{this.state.data.CUNIT}
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>不良数量：</span>
              {this.state.data.CNG_NUMBER}
            </View>
            <View className={styles.flex}>
              <span className={styles.title} style={{ width: "60px" }}>
                不良率：
              </span>
              {this.state.data.CNG_RATE}%
            </View>
          </View>
          <View>
            <View>
              <span className={styles.title} style={{ width: "100px" }}>
                问题点描述：
              </span>
              {this.state.data.ERROR_MSG}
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
              <span className={styles.title}>审批：</span>
              {this.state.data.CSUPERVISE_MAN && (
                <span>
                  {this.state.data.CSUPERVISE_MAN}&nbsp;
                  {this.state.data.CSUPERVISE_TIME}
                </span>
              )}
            </View>
          </View>
          <View>
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CCONFIG_RESULT}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>品质确认</span>
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>品质部判定：</span>
              {this.state.data.CQC_RULE}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>严重程度：</span>
              {this.state.data.CQC_LEVEL}
            </View>
          </View>
          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>责任归属：</span>
              {this.state.data.CQC_CRES_BELONG}
              {this.state.data.CQC_CRES_BELONG == "其它"
                ? ":" + this.state.data.COTHER
                : ""}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>责任工序：</span>
              {this.state.data.CPROC_NAME}
            </View>
          </View>
          <View className={styles.flex}>
            <span className={styles.title}>处理意见：</span>
            {this.state.data.CHAND_SUGGEST_ITEM}
          </View>
          <View>
            <View className={styles.flex}>{this.state.data.CHAND_SUGGEST}</View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>确认人：</span>
              {this.state.data.CIS_CONFIG_MAN_PZ}
            </View>
            <View className={styles.flex}>
              {this.state.data.CIS_CONFIG_TIME_PZ}
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>审批：</span>
              {this.state.data1.CSUPERVISE_MAN_PZ}
            </View>
            <View className={styles.flex}>
              {this.state.data1.CSUPERVISE_TIME_PZ}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data1.CCONFIG_RESULT_PZ}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>工艺跟进</span>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>工艺部跟进（含返修方法）：</span>
            </View>
            <View>
              <span>{this.state.data.GY_REMARK}</span>
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>工艺工程师：</span>
              {this.state.data.GY_CONFIRM_MAN}
            </View>
            <View className={styles.flex}>
              {this.state.data.GY_CONFIRM_TIME}
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>审批：</span>
              {this.state.data.GY_CSUPERVISE_MAN}
            </View>
            <View className={styles.flex}>
              {this.state.data.GY_CSUPERVISE_TIME}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CCRES_SUPERVISE_RESULT}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>原因分析</span>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>原因分析（责任部门）：（5W）</span>
            </View>
            <View>
              <span>{this.state.data.CCAUSE_ANALYSIS}</span>
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>分析人：</span>
              {this.state.data.CRES_CONFIRM_MAN}
            </View>
            <View className={styles.flex}>
              {this.state.data.CRES_CONFIRM_TIME}
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>审批：</span>
              {this.state.data.CRES_SUPERVISE}
            </View>
            <View className={styles.flex}>
              {this.state.data.CRES_SUPERVISE_TIME}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CRES_SUPERVISE_RESULT1}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>纠正和预防措施</span>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>
                纠正和预防措施（责任部门和工艺部）：（5M1E）
              </span>
            </View>
            <View>
              <Radio.Group
                className={styles.flex}
                value={this.state.data.CACTION_RULE}
                disabled={true}
              >
                <Radio style={{ flexGrow: "0" }} value={"修订SOP"}>
                  修订SOP
                </Radio>
                <Radio style={{ flexGrow: "0" }} value={"修订SIP"}>
                  修订SIP
                </Radio>
                <Radio style={{ flexGrow: "0" }} value={"修订FMEA"}>
                  修订FMEA
                </Radio>
                <Radio style={{ flexGrow: "0" }} value={"修订CP"}>
                  修订CP
                </Radio>
              </Radio.Group>
            </View>
            <View>
              <span>{this.state.data.CDISPOSAL_OPINION}</span>
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>责任单位工程师：</span>
              {this.state.data.CACTION_CRES_SUPERVISE}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>工艺部：</span>
              {this.state.data.CACTION_GY_SUPERVISE}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>完成日期：</span>
              {this.state.data.CACTION_TIME}
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>责任单位经理：</span>
              {this.state.data.CACTION_CRES_MANAGE}
            </View>
            <View className={styles.flex}>
              {this.state.data.CACTION_CRES_MANAGE_TIME}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CCRES_SUPERVISE_RESULT2}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>跟进验证</span>
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>跟进验证（品质部）：</span>
            </View>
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

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>跟进人：</span>
              {this.state.data.CQC_FOLLOW_UP_MAN}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>跟进日期：</span>
              {this.state.data.CQC_FOLLOW_UP_TIME}
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>主管审批：</span>
              {this.state.data.CQC_FOLLOW_UP_SUPERVISE}
            </View>
            <View className={styles.flex}>
              {this.state.data.CQC_FOLLOW_UP_SUPERVISE_TIME}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CCRES_SUPERVISE_RESULT3}
            </View>
          </View>

          <View>
            <View className={styles.flex}>
              <span className={styles.Headline}>审批意见</span>
            </View>
          </View>

          <View className={` ${styles.View1} `}>
            <View className={styles.flex} style={{ flexWrap: "wrap" }}>
              <span className={styles.title}>生产：</span>
              {this.state.formData1.CDEAL_MAN}&emsp;
              {this.state.formData1.CDATETIME_MODIFIED ? (
                <span>
                  【{this.state.formData1.CDATETIME_MODIFIED}&emsp;
                  {this.state.formData1.CCONTENT}
                </span>
              ) : (
                ""
              )}
              {this.state.formData1.CDEAL_RESULT == "2" ? (
                <View style={{ color: "red" }}>
                  退回节点：{this.state.formData1.CRETURN_TO_NODE_NAME}
                </View>
              ) : (
                ""
              )}
            </View>
            <View className={styles.flex} style={{ flexWrap: "wrap" }}>
              <span className={styles.title}>计划：</span>
              {this.state.formData4.CDEAL_MAN}&emsp;
              {this.state.formData4.CDATETIME_MODIFIED ? (
                <span>
                  【{this.state.formData4.CDATETIME_MODIFIED}&emsp;
                  {this.state.formData4.CCONTENT}
                </span>
              ) : (
                ""
              )}
              {this.state.formData4.CDEAL_RESULT == "2" ? (
                <View style={{ color: "red" }}>
                  退回节点：{this.state.formData4.CRETURN_TO_NODE_NAME}
                </View>
              ) : (
                ""
              )}
            </View>
          </View>

          <View className={` ${styles.View1} `}>
            <View className={styles.flex} style={{ flexWrap: "wrap" }}>
              <span className={styles.title}>工艺：</span>
              {this.state.formData2.CDEAL_MAN}&emsp;
              {this.state.formData2.CDATETIME_MODIFIED ? (
                <span>
                  【{this.state.formData2.CDATETIME_MODIFIED}&emsp;
                  {this.state.formData2.CCONTENT}
                </span>
              ) : (
                ""
              )}
              {this.state.formData2.CDEAL_RESULT == "2" ? (
                <View style={{ color: "red" }}>
                  退回节点：{this.state.formData2.CRETURN_TO_NODE_NAME}
                </View>
              ) : (
                ""
              )}
            </View>
            <View className={styles.flex} style={{ flexWrap: "wrap" }}>
              <span className={styles.title}>采购：</span>
              {this.state.formData5.CDEAL_MAN}&emsp;
              {this.state.formData5.CDATETIME_MODIFIED ? (
                <span>
                  【{this.state.formData5.CDATETIME_MODIFIED}&emsp;
                  {this.state.formData5.CCONTENT}
                </span>
              ) : (
                ""
              )}
              {this.state.formData5.CDEAL_RESULT == "2" ? (
                <View style={{ color: "red" }}>
                  退回节点：{this.state.formData5.CRETURN_TO_NODE_NAME}
                </View>
              ) : (
                ""
              )}
            </View>
          </View>

          <View className={` ${styles.View1} `}>
            <View className={styles.flex} style={{ flexWrap: "wrap" }}>
              <span className={styles.title}>品质：</span>
              {this.state.formData3.CDEAL_MAN}&emsp;
              {this.state.formData3.CDATETIME_MODIFIED ? (
                <span>
                  【{this.state.formData3.CDATETIME_MODIFIED}&emsp;
                  {this.state.formData3.CCONTENT}
                </span>
              ) : (
                ""
              )}
              {this.state.formData3.CDEAL_RESULT == "2" ? (
                <View style={{ color: "red" }}>
                  退回节点：{this.state.formData3.CRETURN_TO_NODE_NAME}
                </View>
              ) : (
                ""
              )}
            </View>
            <View className={styles.flex} style={{ flexWrap: "wrap" }}>
              <span className={styles.title}>总经理/其他：</span>
              {this.state.formData6.CDEAL_MAN}&emsp;
              {this.state.formData6.CDATETIME_MODIFIED ? (
                <span>
                  【{this.state.formData6.CDATETIME_MODIFIED}&emsp;
                  {this.state.formData6.CCONTENT}
                </span>
              ) : (
                ""
              )}
              {this.state.formData6.CDEAL_RESULT == "2" ? (
                <View style={{ color: "red" }}>
                  退回节点：{this.state.formData6.CRETURN_TO_NODE_NAME}
                </View>
              ) : (
                ""
              )}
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
