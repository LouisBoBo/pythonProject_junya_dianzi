import Inherit from "../Inherit"; //引入继承的类
import styles from "./ExamineApprove.less";
import scanurl from "../../../assets/img/scan.png";
import { Modal, ImagePicker, View, Toast, } from "antd-mobile";
import * as ExamineApprove from "./Api";
import { Input, Button, Spin, DatePicker, Select, Radio, InputNumber, message, Image } from "antd";
import moment from 'moment';
const { TextArea } = Input;

const imgData = [];
const Alert = Modal.alert;
window.PressRight = () => {
  if (window.callback != undefined) {
    window.callback.PressRight();
  }
};
window.UpLoadBarCodeText = function (barcode) {//加载RN传过来的扫描数描
  // alert(barcode);
  window.callback.UpLoadBarCodeText(barcode);
};
const startFormat = "YYYY-MM-DD HH:mm:ss";
const dateFormat = 'YYYY-MM-DD HH:mm:ss';
export default class RepairRequest extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      data: {
        // 工序名称
        CUNIT: "PNL",
        'CPROC_NAME': null,
        CPROC_ID: null,
        CPROCESS_NAME: null,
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

        // 改善措施确定(纠正和预防措施)其它
        CACTION_RULE_OTHER: null,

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
        CPROCESS_NO: null,
      },
      data1: {},
      approvalData: {
        "DealContent": "",// 
        "DealResult": "1",// 
        "ToNodeName": "",// 
        "NextDealEmp": "",// 
      },
      display: 'none',
      UserCID: '',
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
      formData1: {
        "Id": 0,// 业务表单ID
        "NodeId": 0,//节点ID
        "NodeName": "",//节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        "DealResult": '1',//1:同意 2：退回
        "DealContent": "",//处理意见
        "UserName": this.UserCode,//申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名  
        "ToNodeName": "",// 退回的节点
        "Kind": ""        //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData2: {
        "Id": 0,// 业务表单ID
        "NodeId": 0,//节点ID
        "NodeName": "",//节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        "DealResult": '1',//1:同意 2：退回
        "DealContent": "",//处理意见
        "UserName": this.UserCode,//申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名  
        "ToNodeName": "",// 退回的节点
        "Kind": ""        //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData3: {
        "Id": 0,// 业务表单ID
        "NodeId": 0,//节点ID
        "NodeName": "",//节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        "DealResult": '1',//1:同意 2：退回
        "DealContent": "",//处理意见
        "UserName": this.UserCode,//申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名  
        "ToNodeName": "",// 退回的节点
        "Kind": ""        //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData4: {
        "Id": 0,// 业务表单ID
        "NodeId": 0,//节点ID
        "NodeName": "",//节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        "DealResult": '1',//1:同意 2：退回
        "DealContent": "",//处理意见
        "UserName": this.UserCode,//申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名  
        "ToNodeName": "",// 退回的节点
        "Kind": ""        //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData5: {
        "Id": 0,// 业务表单ID
        "NodeId": 0,//节点ID
        "NodeName": "",//节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        "DealResult": '1',//1:同意 2：退回
        "DealContent": "",//处理意见
        "UserName": this.UserCode,//申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名  
        "ToNodeName": "",// 退回的节点
        "Kind": ""        //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData6: {
        "Id": 0,// 业务表单ID
        "NodeId": 0,//节点ID
        "NodeName": "",//节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        "DealResult": '1',//1:同意 2：退回
        "DealContent": "",//处理意见
        "UserName": this.UserCode,//申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名  
        "ToNodeName": "",// 退回的节点
        "Kind": ""        //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      GetRoleAll: [205359627268166, 212468888121414],//权限主管列表
      CCURR_NODE: ['未提交', '品质确认', "责任归属确认", '工艺部跟进', '责任部门原因分析', '纠正和预防措施', '纠正和预防措施工艺确认', '品质部跟进验证', '部门经理审批', "完成"],
    };
  }
  //接收服务中间件IP
  ReciveIp = (ip) => {
    //alert(ip)
    global.constants.serverip = ip;
    this.init()
  };

  componentDidMount() {
    this.initUser(this);
    var h = document.body.scrollHeight
    //监听页面尺寸变化
    window.addEventListener("resize", () => {
    });
    //聚焦第一个输入框
    this.RequestFocus(() => {
    });
    //PC端调试
    if (process.env.NODE_ENV == 'development') {
      this.init()
    }
  }
  init = () => {
    // this.GetUserIdByUserName('lh')
    this.setState((prevState) => ({
      data: {
        ...prevState.data, // 保留其他属性
        ...JSON.parse(localStorage.getItem('ApprovalListData'))
      },
      data1: {
        ...JSON.parse(localStorage.getItem('ApprovalListData1'))
      }
    }), () => {
      if(this.state.data.CCURR_NODE == '部门经理审批' || this.state.data.CCURR_NODE == '总经理审批'){
        this.GetReturnNodeList(this.state.data)
      }
      if(this.state.data.CCURR_NODE == '申请审批' ){
        this.GetEgineerListForIPQA()
      }
      if(this.state.data.CCURR_NODE == '品质确认' ){
        this.GetProcessList()
      }
      if(this.state.data.CCURR_NODE == '工艺经理指派' ){
        this.GetEgineerListForGY1()
      }
      if(this.state.data.CCURR_NODE == '责任部经理指派' ){
        this.GetRespEngineerList(this.state.data)
      }
      switch (this.state.data.CCURR_NODE) {
        case '未提交':
          // 处理 '未提交' 的逻辑
          console.log('当前流程：未提交');
          this.setState((prevState) => ({
            data: {
              ...prevState.data, // 保留其他属性
              CAPPLICANT_MAN: this.UserName,
              CAPPLICANT_TIME:moment().format('YYYY-MM-DD HH:mm:ss')
            },
          }), () => {
          })
          break;
        case '品质确认':
          // 处理 '品质确认' 的逻辑
          console.log('品质确认');
          this.setState((prevState) => ({
            data: {
              ...prevState.data, // 保留其他属性
              CIS_CONFIG_MAN_PZ: this.UserName,
              CIS_CONFIG_TIME_PZ:moment().format('YYYY-MM-DD HH:mm:ss')
            },
          }), () => {
          })
          break;
        case '责任归属确认':
          // 处理 '品质确认' 的逻辑
          console.log('当前流程：责任归属确认');
          this.setState((prevState) => ({
            data: {
              ...prevState.data, // 保留其他属性
              CRES_HAVE_MAN: this.UserName,
              CRES_HAVE_MAN_TIME:moment().format('YYYY-MM-DD HH:mm:ss')
            },
          }), () => {
          })
          break;
        case '工艺部跟进':
          // 处理 '工艺部跟进' 的逻辑
          console.log('当前流程：工艺部跟进');
          this.setState((prevState) => ({
            data: {
              ...prevState.data, // 保留其他属性
              GY_CONFIRM_MAN: this.UserName,
              GY_CONFIRM_TIME:moment().format('YYYY-MM-DD HH:mm:ss')
            },
          }), () => {
          })
          break;
        // case '最终确认':
        //   // 处理 '最终确认' 的逻辑
        //   console.log('当前流程：最终确认');
        //   this.state.data.CFINAL_CONFIRM_MAN = this.UserName || "张思豪"
        //   this.state.data.CFINAL_CONFIRM_TIME = moment().format('YYYY-MM-DD HH:mm:ss')
        //   break;
        case '责任部门原因分析':
          // 处理 '原因分析' 的逻辑
          console.log('当前流程：责任部门原因分析');
          this.setState((prevState) => ({
            data: {
              ...prevState.data, // 保留其他属性
              CRES_CONFIRM_MAN: this.UserName,
              CRES_CONFIRM_TIME:moment().format('YYYY-MM-DD HH:mm:ss')
            },
          }), () => {
          })
          break;
        case '纠正和预防措施':
          // 处理 '纠正和预防措施' 的逻辑
          console.log('当前流程：纠正和预防措施');
          this.setState((prevState) => ({
            data: {
              ...prevState.data, // 保留其他属性
              CACTION_CRES_SUPERVISE: this.UserName,
              CACTION_CRES_SUPERVISE_TIME:moment().format('YYYY-MM-DD HH:mm:ss')
            },
          }), () => {
          })
          break;
        case '纠正和预防措施工艺确认':
          // 处理 '纠正和预防措施' 的逻辑
          console.log('当前流程：纠正和预防措施工艺确认');
          this.setState((prevState) => ({
            data: {
              ...prevState.data, // 保留其他属性
              CACTION_GY_SUPERVISE: this.UserName,
              CACTION_GY_SUPERVISE_TIME:moment().format('YYYY-MM-DD HH:mm:ss'),
              CACTION_TIME:moment().format('YYYY-MM-DD HH:mm:ss')
            },
          }), () => {
          })
          break;
        case '品质部跟进验证':
          // 处理 '品质部跟进验证' 的逻辑
          console.log('当前流程：品质部跟进验证');
          this.setState((prevState) => ({
            data: {
              ...prevState.data, // 保留其他属性
              CQC_FOLLOW_UP_MAN: this.UserName,
              CQC_FOLLOW_UP_MAN_TIME:moment().format('YYYY-MM-DD HH:mm:ss'),
              CQC_FOLLOW_UP_TIME:moment().format('YYYY-MM-DD HH:mm:ss')
            },
          }), () => {
          })
          break;
        case '部门经理审批':
          // 处理 '部门经理审批' 的逻辑
          // this.state.data.CRES_SUPERVISE = this.UserName || "张思豪"
          // this.state.data.CRES_SUPERVISE_TIME = moment().format('YYYY-MM-DD HH:mm:ss')
          break;
        default:
          // 处理未知状态的逻辑
          console.log('未知流程状态');
      }
    })
    this.GetUserIdByUserName(this.UserCode)
    let _data1 = { ...JSON.parse(localStorage.getItem('ApprovalListData1')) }

    if (_data1?.AttachList?.length) {
      this.setState((prevState) => ({
        files: [
          ...prevState.files, // 保留其他属性
          ..._data1?.AttachList],

      }), () => {
      })
    }
    if (_data1.GyFollowUpList?.length) {
      this.setState((prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          GY_CONFIRM_MAN: _data1.GyFollowUpList[0].CGY_CONFIRM_MAN,
          GY_CONFIRM_TIME: _data1.GyFollowUpList[0].CGY_CONFIRM_TIME,
          GY_CSUPERVISE_MAN: _data1.GyFollowUpList[0].CGY_CSUPERVISE_MAN,
          GY_CSUPERVISE_TIME: _data1.GyFollowUpList[0].CGY_CSUPERVISE_TIME,
          CCRES_SUPERVISE_RESULT: _data1.GyFollowUpList[0].CCRES_SUPERVISE_RESULT,
          GY_REMARK: _data1.GyFollowUpList[0].CGY_REMARK,
        },
      }), () => {
      })
    }
    if (_data1.PzFollowUpList?.length) {
      this.setState((prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          CQC_FOLLOW_UP: _data1.PzFollowUpList[0].CQC_FOLLOW_UP,
          CQC_FOLLOW_UP_NO: _data1.PzFollowUpList[0].CQC_FOLLOW_UP_NO,
          CQC_FOLLOW_UP_REMARK: _data1.PzFollowUpList[0].CQC_FOLLOW_UP_REMARK,
          CQC_FOLLOW_UP_MAN: _data1.PzFollowUpList[0].CQC_FOLLOW_UP_MAN,
          CQC_FOLLOW_UP_TIME: _data1.PzFollowUpList[0].CQC_FOLLOW_UP_TIME,
          CQC_FOLLOW_UP_SUPERVISE: _data1.PzFollowUpList[0].CQC_FOLLOW_UP_SUPERVISE,
          CQC_FOLLOW_UP_SUPERVISE_TIME: _data1.PzFollowUpList[0].CQC_FOLLOW_UP_SUPERVISE_TIME,
          CCRES_SUPERVISE_RESULT3: _data1.PzFollowUpList[0].CCRES_SUPERVISE_RESULT,
        },
      }), () => {
      })
    }
    if (_data1.ExamineList?.length) {
      _data1.ExamineList.forEach(item => {

        if (item.CKIND == '01' && !this.state.formData1.CID) {
          this.setState((prevState) => ({
            formData1: item,
          }), () => {
          })
        } else if (item.CKIND == '02' && !this.state.formData2.CID) {
          this.setState((prevState) => ({
            formData2: item,
          }), () => {
          })
        } else if (item.CKIND == '03' && !this.state.formData3.CID) {
          this.setState((prevState) => ({
            formData3: item,
          }), () => {
          })
        } else if (item.CKIND == '04' && !this.state.formData4.CID) {
          this.setState((prevState) => ({
            formData4: item,
          }), () => {
          })
        } else if (item.CKIND == '05' && !this.state.formData5.CID) {
          this.setState((prevState) => ({
            formData5: item,
          }), () => {
          })
        } else if (item.CKIND == '06' && !this.state.formData6.CID) {
          this.setState((prevState) => ({
            formData6: item,
          }), () => {
          })
        }

      })
    }

    if (_data1.ReasonAnalyList?.length) {
      this.setState((prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          CRES_CONFIRM_MAN: _data1.ReasonAnalyList[0].CRES_CONFIRM_MAN,
          CRES_SUPERVISE: _data1.ReasonAnalyList[0].CCRES_SUPERVISE,
          CRES_SUPERVISE_TIME: _data1.ReasonAnalyList[0].CCRES_SUPERVISE_TIME,
          CRES_SUPERVISE_RESULT1: _data1.ReasonAnalyList[0].CCRES_SUPERVISE_RESULT,
          CRES_CONFIRM_TIME: _data1.ReasonAnalyList[0].CRES_CONFIRM_TIME,
          CCAUSE_ANALYSIS: _data1.ReasonAnalyList[0].CCONTENT,
        },
      }), () => {
      })
    }
    if (_data1.PrecautionList?.length) {
      this.setState((prevState) => ({
        data: {
          ...prevState.data, // 保留其他属性
          CACTION_RULE: _data1.PrecautionList[0].CACTION_RULE,
          CACTION_RULE_OTHER: _data1.PrecautionList[0].CACTION_RULE_OTHER,
          CACTION_CRES_SUPERVISE_TIME: _data1.PrecautionList[0].CACTION_CRES_SUPERVISE_TIME,
          CACTION_CRES_SUPERVISE: _data1.PrecautionList[0].CACTION_CRES_SUPERVISE,
          CACTION_GY_SUPERVISE: _data1.PrecautionList[0].CACTION_GY_SUPERVISE,
          CACTION_GY_SUPERVISE_TIME: _data1.PrecautionList[0].CACTION_GY_SUPERVISE_TIME,
          CACTION_TIME: _data1.PrecautionList[0].CACTION_TIME,
          CDISPOSAL_OPINION: _data1.PrecautionList[0].CCONTENT,
          CACTION_CRES_MANAGE: _data1.PrecautionList[0].CACTION_CRES_MANAGE,
          CACTION_CRES_MANAGE_TIME: _data1.PrecautionList[0].CACTION_CRES_MANAGE_TIME,
          CCRES_SUPERVISE_RESULT2: _data1.PrecautionList[0].CCRES_SUPERVISE_RESULT,
        },
      }), () => {
      })
    }
    this.GetCprocessNoItems()
    if (this.state.data.CCURR_NODE == '纠正和预防措施') {
      this.GetEgineerListForGY()
    }
    
  }
  GetEgineerListForIPQA= () =>{
    ExamineApprove.GetEgineerListForIPQA().then(res => {
      if (res.Success) {
        this.setState({
          NextDealEmpList:res.data
        })
      } else {
        message.error(res.msg)
        this.setState({
          NextDealEmpList: []
        })
      }
    })
  };
  GetReturnNodeList= (row) =>{
    let params = {
      billId: row.CID
    }
    ExamineApprove.GetReturnNodeList(params).then(res => {
      if ( res.Success) {
        this.setState({
          NodeList:res.data
        })
      } else {
        this.setState({
          NodeList:[]
        })
        message.error(res?.msg|| '回退节点获取数据失败')
      }
    })
  };
  GetRespEngineerList= (row) =>{
    ExamineApprove.GetRespEngineerList({id:row.CID}).then(res => {
      if ( res.Success) {
        this.setState({
          NextDealEmpList:res.data
        })
      } else {
        this.setState({
          NextDealEmpList:[]
        })
        message.error(res?.msg)
      }
    })
  };
  selectAfter = () => {
    return <Select defaultValue="PNL" style={{ width: 60 }} onChange={(e) => {
      console.log(e)
      this.onChange(e, 'CUNIT')
    }}>
      <Option value="PNL">PNL</Option>
      <Option value="PCS">PCS</Option>
      <Option value="SET">SET</Option>
    </Select>
  };
  GetEgineerListForGY = () => {
    ExamineApprove.GetEgineerListForGY({ parentCode: 'DeptForDefectiveBillI' }).then(res => {
      if (res.Success) {
        this.setState({
          options4: res.data
        })
      } else {
        this.setState({
          options4: []
        })
        message.error(res.msg)
      }
    })
  };
  GetEgineerListForGY1 = () => {
    ExamineApprove.GetEgineerListForGY().then(res => {
      if (res.Success) {
        this.setState({
          NextDealEmpList:res.data
        })
      } else {
        message.error(res.msg)
        this.setState({
          NextDealEmpList: []
        })
      }
    })
  };
  //获取二维码返回的信息
  UpLoadBarCodeText = (barcode) => {
  };

  PressRight() {
  }
  GetProcessList = (e) => {
    ExamineApprove.GetProcessList(e||"").then(res => {
      if (res.Success) {
        this.setState({
          options3:res.data
        }, () => {
        })
      } else {
        this.setState({
          options3:[]
        }, () => {
        })
        message.error(res.msg) 
      }
    })
  };

  // 删除图片
  DelImage = (index, fs) => {
  }
  onSegChange = (e) => {
    const index = e.nativeEvent.selectedSegmentIndex;
    this.setState({
      multiple: index === 1,
    });
  }
  onChange1 = (files, type, index) => {
    console.log(files, type, index);
    this.setState({
      files,
    });

  };
  onChange = (e, type) => {
    let text = e?.target ? e.target.value : e
    this.setState((prevState) => ({
      data: {
        ...prevState.data, // 保留其他属性
        [type]: text // 更新 CAPPLICANT_TIME
      }
    }), () => {
    })
  }
  GetCprocessNoItems = (e) => {
    ExamineApprove.GetCprocessNoItems(e || "").then(res => {
      if (res.Success) {
        this.setState({
          options2: res.data
        }, () => {
        })
      } else {
        this.setState({
          options2: []
        }, () => {
        })
      }
    })
  };
  GetUserIdByUserName = (e) => {
    ExamineApprove.GetUserIdByUserName({userName:e} ).then(res => {
      if (res.Success) {
        this.setState({
          UserCID: res.data.CID
        }, () => {
        })
      } else {
        this.setState({
          UserCID: ""
        }, () => {
        })
      }
    })
  };

  Scan = () => {

  }

  submitApproval = () => {
    if (this.state.approvalData.DealResult == '2' && !this.state.approvalData.DealContent) {
      message.error('请输入处理意见')
      return
    }
    if (this.state.approvalData.DealResult == '1' && !this.state.approvalData.NextDealEmp && (this.state.data.CCURR_NODE == '申请审批' || this.state.data.CCURR_NODE == '工艺经理指派')) {
      message.error('请选择下一节点处理人')
      return
    }
    if (this.state.data.CCURR_NODE == '部门经理审批' || this.state.data.CCURR_NODE == '总经理审批') {
      let params = {
        ...this.state.approvalData,
        Id: this.state.data.CID,
        ToNodeName: this.state.approvalData.DealResult == 1 ? '' : this.state.approvalData.ToNodeName,
        NodeId: this.state.data.ExamineNode?.CID,
        NodeName: this.state.data.CCURR_NODE,
        Kind: this.state.data.ExamineNode?.CEXAMINE_KIND,
        "UserName": this.UserCode, //申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名  
      }
      ExamineApprove.ExamineBill(params).then(res => {
        if (res.Success) {
          message.success('保存成功')
          this.goBack();//返回上一页
          this.refrehFront();//刷新上一页
        } else {
          message.error(res.msg)
        }
      })
    } else {
      let params = {
        "Id": this.state.data.CID, // 业务表单ID
        "NodeId": this.state.data.ExamineNode?.CID, //节点ID
        "NodeName": this.state.data.CCURR_NODE, //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺审批/品质部跟进验证审批)
        "DealResult": this.state.approvalData.DealResult, //1:同意 2：退回
        "DealContent": this.state.approvalData.DealContent, //处理意见
        "NextDealEmp": this.state.approvalData.NextDealEmp, //处理意见
        "UserName": this.UserCode, //申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名        
        "UserId": this.state.UserCID, //申请人 //处理人姓名        
      }
      ExamineApprove.Examine(params).then(res => {
        if (res.Success) {
          message.success('审批成功')
          this.goBack();//返回上一页
          this.refrehFront();//刷新上一页
        } else {
          message.error(res.msg)
        }
      })
    }
  }
  onSubmit = () => {

    if (this.state.data.CCURR_NODE == '品质确认') {
      if (!this.state.data.CQC_RULE) {
        message.error('请选择判定')
        return
      }
      if (!this.state.data.CQC_LEVEL) {
        message.error('请选择严重程度')
        return
      }
      if (!this.state.data.CQC_CRES_BELONG) {
        message.error('请选择责任归属')
        return
      }
      let params = {
        ...this.state.data,
        "CAPPLICANT_DEPARTMENT": this.state.data.CAPPLICANT_DEPARTMENT,// 申请单位
        "CAPPLICANT_TIME": this.state.data.CAPPLICANT_TIME,
        "CAPPLICANT_MAN": this.state.data.CAPPLICANT_MAN,//申请人
        "CABNORMAL_TYPE": this.state.data.CABNORMAL_TYPE,//异常类型
        "CNG_TYPE": this.state.data.CNG_TYPE,//不良类型
        "CLOT": this.state.data.CLOT,//料号
        "CLOT_NO": this.state.data.CLOT_NO,//Lot卡号
        "CHECK_NUMBER": this.state.data.CHECK_NUMBER,//抽检数量
        "CNG_NUMBER": this.state.data.CNG_NUMBER,//不良数量
        "CNG_RATE": this.state.data.CNG_RATE,//不良率
        "ERROR_MSG": this.state.data.ERROR_MSG,//问题描述
        "CUNIT": this.state.data.CUNIT,// 单位
        "CNG_NO": this.state.data.CNG_NO,//处理单编号
        "CABNORMAL_OHTER": this.state.data.CABNORMAL_OHTER,//异常类型（其他）
        // ----------以上是申请信息 以下是品质判定信息------------
        "CQC_RULE": this.state.data.CQC_RULE,// 品质部判断
        "CQC_LEVEL": this.state.data.CQC_LEVEL,// 品质部判断
        "CQC_CRES_BELONG": this.state.data.CQC_CRES_BELONG,// 品质部判断
        "COTHER": this.state.data.COTHER,// 责任归属其他
        "CHAND_SUGGEST_ITEM": this.state.data.CHAND_SUGGEST_ITEM,// 处理意见(选项)
        "CHAND_SUGGEST": this.state.data.CHAND_SUGGEST,// 处理意见(描述)
        "Mode": "2",// 处理意见(描述)
        "CIS_CONFIG_MAN_PZ": this.UserName,// 品质确认人
        "CIS_CONFIG_TIME_PZ": this.state.data.CIS_CONFIG_TIME_PZ,//品只确认时间
        "CID": this.state.data.CID,
        "CPROCESS_NAME": this.state.data.CPROCESS_NAME,//发送工序名称
        "CPROCESS_NO": this.state.data.CPROCESS_NO,//发生工序编号（必填）
        "AttachList": []

      }
      ExamineApprove.SaveQualityConfirm(params).then(res => {
        if (res.Success) {
          message.success('保存成功')
          this.goBack();//返回上一页
          this.refrehFront();//刷新上一页
        } else {
          message.error(res.msg)
        }
      })
    }
    else if (this.state.data.CCURR_NODE == '部门经理审批') {
      let _data = {
      }
      if (this.state.data.ExamineNode?.CEXAMINE_KIND == '01') {
        _data = { ...this.state.formData1 }
      } else if (this.state.data.ExamineNode?.CEXAMINE_KIND == '02') {
        _data = { ...this.state.formData2 }
      } else if (this.state.data.ExamineNode?.CEXAMINE_KIND == '03') {
        _data = { ...this.state.formData3 }
      } else if (this.state.data.ExamineNode?.CEXAMINE_KIND == '04') {
        _data = { ...this.state.formData4 }
      }
      let params = {
        ..._data,
        Id: this.state.data.CID,
        NodeId: this.state.data.ExamineNode?.CID,
        NodeName: this.state.data.CCURR_NODE,
        Kind: this.state.data.ExamineNode?.CEXAMINE_KIND,
        "UserName": this.UserCode, //申请人, //处理人账号
        "RealName": this.UserName, //申请人 //处理人姓名  
      }
      ExamineApprove.ExamineBill(params).then(res => {
        if (res.Success) {
          message.success('保存成功')
          this.goBack();//返回上一页
          this.refrehFront();//刷新上一页
        } else {
          message.error(res.msg)
        }
      })
    }
    else if (this.state.data.CCURR_NODE == '工艺部跟进') {
      if (!this.state.data.GY_REMARK) {
        message.error('请输入跟进内容')
        return
      }
      let params = {
        ...this.state.data,
        "CPROCESS_NAME": this.state.data.CPROCESS_NAME,//发送工序名称
        "CPROCESS_NO": this.state.data.CPROCESS_NO,//发生工序编号（必填）
        "Mode": "2",// 处理意见(描述)
        "AttachList": [],
        GyFollowUpList: this.state.data.GyFollowUpList || []
        // "UserName": this.UserCode, //申请人, //处理人账号
        // "RealName": this.UserName, //申请人 //处理人姓名  
      }
      params.GyFollowUpList.unshift({
        "CID": 0,
        "CMAIN_ID": this.state.data.CID,
        "CGY_CONFIRM_MAN": this.state.data.GY_CONFIRM_MAN,
        "CGY_CONFIRM_TIME": this.state.data.GY_CONFIRM_TIME,
        "CGY_REMARK": this.state.data.GY_REMARK,
        "AttachList": [],
      })
      ExamineApprove.SaveFollowUp(params).then(res => {
        if (res.Success) {
          message.success('保存成功')
          this.goBack();//返回上一页
          this.refrehFront();//刷新上一页
        } else {
          message.error(res.msg)
        }
      })
    }
    else if (this.state.data.CCURR_NODE == '责任部门原因分析') {
      if (!this.state.data.CCAUSE_ANALYSIS) {
        message.error('请输入原因分析')
        return
      }
      let params = {
        ...this.state.data,
        "CPROCESS_NAME": this.state.data.CPROCESS_NAME,//发送工序名称
        "CPROCESS_NO": this.state.data.CPROCESS_NO,//发生工序编号（必填）
        "Mode": "2",// 处理意见(描述)
        "AttachList": [],
        ReasonAnalyList: this.state.data1.ReasonAnalyList || []
        // "UserName": this.UserCode, //申请人, //处理人账号
        // "RealName": this.UserName, //申请人 //处理人姓名  
      }
      params.ReasonAnalyList.unshift({
        "CID": 0,
        "CMAIN_ID": this.state.data.CID,
        "CRES_CONFIRM_MAN": this.state.data.CRES_CONFIRM_MAN,
        "CRES_CONFIRM_TIME": this.state.data.CRES_CONFIRM_TIME,
        "CCONTENT": this.state.data.CCAUSE_ANALYSIS,
        "AttachList": [],
      })
      ExamineApprove.SaveReasonAnaly(params).then(res => {
        if (res.Success) {
          message.success('保存成功')
          this.goBack();//返回上一页
          this.refrehFront();//刷新上一页
        } else {
          message.error(res.msg)
        }
      })
    }
    else if (this.state.data.CCURR_NODE == '纠正和预防措施' || this.state.data.CCURR_NODE == "纠正和预防措施工艺确认") {
      let params = {
        ...this.state.data,
        "CPROCESS_NAME": this.state.data.CPROCESS_NAME,//发送工序名称
        "CPROCESS_NO": this.state.data.CPROCESS_NO,//发生工序编号（必填）
        "Mode": "2",// 

        PrecautionList: this.state.data1.PrecautionList || []
        // "UserName": this.UserCode, //申请人, //处理人账号
        // "RealName": this.UserName, //申请人 //处理人姓名  
      }
      if (this.state.data.CCURR_NODE == "纠正和预防措施") {
        params.PrecautionList.unshift({
          "CID": 0,
          "CMAIN_ID": this.state.data.CID,
          "CACTION_RULE": this.state.data.CACTION_RULE,
          "CACTION_RULE_OTHER": this.state.data.CACTION_RULE_OTHER,
          "CACTION_CRES_SUPERVISE": this.state.data.CACTION_CRES_SUPERVISE,
          "CACTION_CRES_SUPERVISE_TIME": this.state.data.CACTION_CRES_SUPERVISE_TIME,
          "CACTION_GY_SUPERVISE": "",
          "CACTION_GY_SUPERVISE_TIME": "",
          "CACTION_TIME": "",
          "CCONTENT": this.state.data.CDISPOSAL_OPINION,
          "CACTION_CRES_MANAGE": "",
          "CACTION_CRES_MANAGE_TIME": "",
          "AttachList": [],
        })
      } else {
        if (!this.state.data.CDISPOSAL_OPINION || !this.state.data.CACTION_RULE) {
          message.error('请输入(选择)纠正和预防措施')
          return
        }
        params.PrecautionList = [{
          ...this.state.data1.PrecautionList[0],
          "CACTION_RULE": this.state.data.CACTION_RULE,
          "CACTION_RULE_OTHER": this.state.data.CACTION_RULE_OTHER,
          "CACTION_CRES_SUPERVISE": this.state.data.CACTION_CRES_SUPERVISE,
          "CACTION_CRES_SUPERVISE_TIME": this.state.data.CACTION_CRES_SUPERVISE_TIME,
          "CACTION_GY_SUPERVISE": this.state.data.CACTION_GY_SUPERVISE,
          "CACTION_GY_SUPERVISE_TIME": this.state.data.CACTION_GY_SUPERVISE_TIME,
          "CACTION_TIME": this.state.data.CACTION_TIME,
          "CCONTENT": this.state.data.CDISPOSAL_OPINION,
          "CACTION_CRES_MANAGE": this.state.data.CACTION_CRES_MANAGE,
          "CACTION_CRES_MANAGE_TIME": this.state.data.CACTION_CRES_MANAGE_TIME,
          "AttachList": [],
        }]
      }
      ExamineApprove.SavePrecaution(params).then(res => {
        if (res.Success) {
          message.success('保存成功')
          this.goBack();//返回上一页
          this.refrehFront();//刷新上一页
        } else {
          message.error(res.msg)
        }
      })
    }
    else if (this.state.data.CCURR_NODE == '品质部跟进验证') {
      if (!this.state.data.CQC_FOLLOW_UP) {
        message.error('请选择措施')
        return
      }
      if (this.state.data.CQC_FOLLOW_UP == "重新发出CAR" && !this.state.data.CQC_FOLLOW_UP_NO) {
        message.error('请输入编号')
        return
      }
      let params = {
        ...this.state.data,
        "CPROCESS_NAME": this.state.data.CPROCESS_NAME,//发送工序名称
        "CPROCESS_NO": this.state.data.CPROCESS_NO,//发生工序编号（必填）
        "Mode": "2",// 

        PzFollowUpList: this.state.data1.PzFollowUpList || []
        // "UserName": this.UserCode, //申请人, //处理人账号
        // "RealName": this.UserName, //申请人 //处理人姓名  
      }
      params.PzFollowUpList.unshift({
        "CID": 0,
        "CMAIN_ID": this.state.data.CID,
        "CQC_FOLLOW_UP": this.state.data.CQC_FOLLOW_UP,
        "CQC_FOLLOW_UP_NO": this.state.data.CQC_FOLLOW_UP_NO,
        "CQC_FOLLOW_UP_REMARK": this.state.data.CQC_FOLLOW_UP_REMARK,
        "CQC_FOLLOW_UP_MAN": this.state.data.CQC_FOLLOW_UP_MAN,
        "CQC_FOLLOW_UP_TIME": this.state.data.CQC_FOLLOW_UP_TIME,
        "AttachList": [],
      })
      ExamineApprove.SaveVerify(params).then(res => {
        if (res.Success) {
          message.success('保存成功')
          this.goBack();//返回上一页
          this.refrehFront();//刷新上一页
        } else {
          message.error(res.msg)
        }
      })
    }

  };
  onChangeBegin = (date, dateString) => {
    console.log(date.format(startFormat));
    this.setState((prevState) => ({
      data: {
        ...prevState.data, // 保留其他属性
        CAPPLICANT_TIME: date.format(startFormat) // 更新 CAPPLICANT_TIME
      }
    }), () => {
    })
  }
  //接收用户数据
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    this.UserName = data[1];
    this.UserCode = data[0];
    // this.GetUserIdByUserName(this.UserCode)
    
  };

  commit = () => {

  };
  CABNORMAL_TYPE = (val) => {
    let obj = {
      '0': '来料',
      '1': '制程',
      '2': 'FQA',
      '3': '客诉',
      '4': '退货',
      '5': '其他',
    }
    return obj[val]
  };

  clear = () => {
    if (process.env.NODE_ENV == 'development') {
      this.RedirectTo('/App/UnacceptedProduct/FlowInformation');
    } else {
        this.goToThirdPage("流转信息", "/App/UnacceptedProduct/FlowInformation");
    }
  };

  render() {
    return (
      <div className={styles.container}>
        <div className={styles.box} style={this.state.data.ExamineNode?.CKIND == 2 ? { height: 'calc(100vh - 260px)' } : { height: 'calc(100vh - 60px)' }}>
          <View className={`${styles.View} ${styles.flex}`}>
            <View >
              <span className={styles.title} style={{ flex: '0 0 auto' }}>日期：</span>
              {/* <DatePicker style={{flex:'1 1 auto'}} inputReadOnly onChange={this.onChangeBegin}   value={moment(this.state.data.CAPPLICANT_TIME)} format={dateFormat}
                showTime={{
                  format: 'hh:mm:ss',
              }} /> */}
              {this.state.data.CAPPLICANT_TIME}
            </View>
            <View>
              <span className={styles.title}>申请人：</span>
              <span className={styles.title}>{this.state.data.CAPPLICANT_MAN}</span>
            </View>

          </View>
          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title}>编号：</span>
              {this.state.data.CNG_NO}
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>申请单位：</span>
              {this.state.data.CAPPLICANT_DEPT_NO}

            </View>
          </View>

          <View className={styles.View}>
            <View className={styles.flex} style={{ alignItems: 'flex-start', }}>
              <span className={styles.title}>异常类型：</span>
              {this.CABNORMAL_TYPE(this.state.data.CABNORMAL_TYPE)}
              {this.state.data.CABNORMAL_TYPE == 5 ?
                <span>
                  ：{this.state.data.CABNORMAL_OHTER}
                </span>
                : ""
              }
            </View>
            <View className={styles.flex}>
              <span className={styles.title}>不良类型：</span>
              {this.state.data.CNG_TYPE}
            </View>
          </View>
          <View className={styles.View}>
            <View className={styles.flex}>
              <span className={styles.title} style={{width:"90px"}}>料号/批号：</span>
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
              <span className={styles.title} style={{ width: '60px' }}>不良率：</span>
              {this.state.data.CNG_RATE}%
            </View>
          </View>
          <View >
            <View>
              <span className={styles.title} style={{ width: '100px' }}>问题点描述：</span>
              {this.state.data.ERROR_MSG}
            </View>

          </View>
          <View >
            <View>
              <span className={styles.title}>图片:</span>
            </View>
            <View>
              {this.state.files.length > 0 ? this.state.files.map(item => {
                return <Image
                  width={50}
                  src={`http://192.168.64.84:6682/${item.CPATH}`}
                />
              })
                : ""}
            </View>
          </View>

          <View  >
            <View className={styles.flex}>
              <span className={styles.title}>审批：</span>
              {this.state.data.CSUPERVISE_MAN} {this.state.data.CAPPLICANT_TIME}
            </View>
          </View>
          <View  >
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CCONFIG_RESULT}
            </View>
          </View>

          <View >
            <View className={styles.flex}>
              <span className={styles.Headline}>品质确认</span>
            </View>
          </View>
          {
            this.state.data.CCURR_NODE == '品质确认' ?
              <View className={``}>
                <View className={`${styles.flex} ${styles.ma_top10}`} style={{ alignItems: 'flex-start', }}>
                  <span className={styles.title}>品质部判定：</span>
                  <Radio.Group
                    className={styles.flex}
                    style={{ flexWrap: 'wrap', }}
                    value={this.state.data.CQC_RULE}
                    onChange={(e) => {
                      this.onChange(e, 'CQC_RULE')
                    }}
                  >
                    <Radio style={{ flexGrow: '0', }} value='特采'>特采</Radio>
                    <Radio style={{ flexGrow: '0', }} value='返工'>返工</Radio>
                    <Radio style={{ flexGrow: '0', }} value='报废'>报废</Radio>
                  </Radio.Group>
                </View>
                <View className={`${styles.flex} ${styles.ma_top10}`} style={{ alignItems: 'flex-start', }}>
                  <span className={styles.title}>严重程度：</span>
                  <Radio.Group
                    className={styles.flex}
                    style={{ flexWrap: 'wrap', }}
                    value={this.state.data.CQC_LEVEL}
                    onChange={(e) => {
                      this.onChange(e, 'CQC_LEVEL')
                    }}
                  >
                    <Radio style={{ flexGrow: '0', }} value='重大'>重大</Radio>
                    <Radio style={{ flexGrow: '0', }} value='中度'>中度</Radio>
                    <Radio style={{ flexGrow: '0', }} value='轻微'>轻微</Radio>
                  </Radio.Group>
                </View>

                <View className={`${styles.flex} ${styles.ma_top10}`} style={{ alignItems: 'flex-start', }}>
                  <span className={styles.title}>责任归属：</span>
                  <Radio.Group
                    className={styles.flex}
                    style={{ flexWrap: 'wrap', }}
                    value={this.state.data.CQC_CRES_BELONG}
                    onChange={(e) => {
                      this.onChange(e, 'CQC_CRES_BELONG')
                      this.onChange("", 'COTHER')
                      this.onChange("",'CPROC_NAME')
                      this.onChange("",'CPROC_ID')

                    }}
                  >
                    <Radio style={{ flexGrow: '0', }} value='生产'>生产</Radio>
                    <Radio style={{ flexGrow: '0', }} value='工艺'>工艺</Radio>
                    <Radio style={{ flexGrow: '0', }} value='供应商'>供应商</Radio>
                    <Radio style={{ flexGrow: '0', }} value='设备'>设备</Radio>
                    <Radio style={{ flexGrow: '0', }} value='工程'>工程</Radio>
                    <View className={styles.flex} style={{ flexGrow: '1', }}>
                      <Radio value='其它'>其它:</Radio>
                      <Input
                        style={{ flex: '1 0 auto', width: '40px' }}
                        value={this.state.data.COTHER}
                        disabled={this.state.data.CQC_CRES_BELONG != '其它'}
                        placeholder=""
                        onChange={(e) => {
                          this.onChange(e, 'COTHER')
                        }}
                        allowClear
                      />
                    </View>

                  </Radio.Group>
                </View>
                <View className={`${styles.flex} ${styles.ma_top10}`} style={{ alignItems: 'flex-start', }}>
                  <span className={styles.title}>责任工序：</span>
                  <Select
                    allowClear
                    style={{ flex: '0 1 auto', width: '100%' }}
                    showSearch
                    optionFilterProp="children"
                    placeholder=""
                    disabled={this.state.data.CQC_CRES_BELONG!='生产'&&this.state.data.CQC_CRES_BELONG!='工艺'}
                    value={this.state.data.CPROC_NAME}
                    onChange={(e)=>{
                      this.onChange(e,'CPROC_NAME')
                      this.onChange("",'CPROC_ID')
                      this.state.options3.forEach(item => {
                        if (item.CPROCESS_NAME == e) {
                          this.onChange(item.CID,'CPROC_ID')
                        }
                      })
                    }}
                    filterOption={(input, option) => {
                      return option.children.includes(input)
                    }
                    }
                  >
                    {
                      this.state.options3.length > 0 &&
                      this.state.options3.map(imte =>
                        <Select.Option value={imte.CPROCESS_NAME} key={imte.CPROCESS_NAME} >{imte.CPROCESS_NAME}</Select.Option>
                      )
                    }
                  </Select>
                </View>

                <View className={`${styles.flex} ${styles.ma_top10}`} style={{ alignItems: 'flex-start', }}>
                  <span className={styles.title}>处理意见：</span>
                  <Radio.Group
                    className={styles.flex}
                    style={{ flexWrap: 'wrap', }}
                    value={this.state.data.CHAND_SUGGEST_ITEM}
                    onChange={(e) => {
                      this.onChange(e, 'CHAND_SUGGEST_ITEM')
                    }}
                  >
                    <Radio style={{ flexGrow: '0', }} value='暂停生产'>暂停生产</Radio>
                    <Radio style={{ flexGrow: '0', }} value='评审在线产品'>评审在线产品</Radio>
                    <Radio style={{ flexGrow: '0', }} value='评审库存品'>评审库存品</Radio>
                    <Radio style={{ flexGrow: '0', }} value='评审已出货品'>评审已出货品</Radio>
                  </Radio.Group>
                </View>
                <View>
                  <TextArea
                    onChange={(e) => {
                      this.onChange(e, 'CHAND_SUGGEST')
                    }}
                    rows={4}
                    value={this.state.data.CHAND_SUGGEST}
                  ></TextArea>
                </View>
              </View>
              : <View>
                <View className={`${styles.View}`}>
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
                    {this.state.data.CQC_CRES_BELONG == '其它' ? ":" + this.state.data.COTHER
                      : ""
                    }
                  </View>
                  <View className={styles.flex}>
                    <span className={styles.title}>责任工序：</span>
                    {this.state.data.CPROC_NAME}
                  </View>
                </View>
                <View  className={styles.flex}>
                <span className={styles.title}>处理意见：</span>
                  <View >
                    {this.state.data.CHAND_SUGGEST_ITEM}
                  </View>
                </View>
                <View  >
                  <View className={styles.flex}>
                    {this.state.data.CHAND_SUGGEST}
                  </View>
                </View>
              </View>
          }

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

          <View  >
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data1.CCONFIG_RESULT_PZ}
            </View>
          </View>

          <View >
            <View className={styles.flex}>
              <span className={styles.Headline}>工艺跟进</span>
            </View>
          </View>
          {
            this.state.data.CCURR_NODE == '工艺部跟进' ?
              <View className={``}>
                <View className={styles.flex}>
                  <span className={styles.title}>工艺部跟进（含返修方法）：</span>
                </View>
                <View>
                  <TextArea
                    onChange={(e) => {
                      this.onChange(e, 'GY_REMARK')
                    }}
                    rows={4}
                    value={this.state.data.GY_REMARK}
                  ></TextArea>
                </View>
              </View>
              : <View>
                <View >
                  <View className={styles.flex}>
                    <span className={styles.title}>工艺部跟进（含返修方法）：</span>
                  </View>
                  <View  >
                    <span>{this.state.data.GY_REMARK}</span>
                  </View>
                </View>
              </View>
          }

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

          <View  >
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CCRES_SUPERVISE_RESULT}
            </View>
          </View>


          <View >
            <View className={styles.flex}>
              <span className={styles.Headline}>原因分析</span>
            </View>
          </View>

          <View >
            <View className={styles.flex}>
              <span className={styles.title}>原因分析（责任部门）：（5W）</span>
            </View>
          </View>
          {
            this.state.data.CCURR_NODE == '责任部门原因分析' ?
              <View className={``}>
                <View>
                  <TextArea
                    onChange={(e) => {
                      this.onChange(e, 'CCAUSE_ANALYSIS')
                    }}
                    rows={4}
                    value={this.state.data.CCAUSE_ANALYSIS}
                  ></TextArea>
                </View>
              </View>
              : <View>
                <View >
                  <span>{this.state.data.CCAUSE_ANALYSIS}</span>
                </View>
              </View>
          }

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

          <View  >
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CRES_SUPERVISE_RESULT1}
            </View>
          </View>


          <View >
            <View className={styles.flex}>
              <span className={styles.Headline}>纠正和预防措施</span>
            </View>
          </View>

          <View >
            <View className={styles.flex}>
              <span className={styles.title}>纠正和预防措施（责任部门和工艺部）：（5M1E）</span>
            </View>

            {
              this.state.data.CCURR_NODE == '纠正和预防措施' || this.state.data.CCURR_NODE == '纠正和预防措施工艺确认' ?
                <View className={``}>
                  <View  >
                    <Radio.Group
                      style={{flexWrap: 'wrap',}}
                      className={styles.flex}
                      value={this.state.data.CACTION_RULE}
                      onChange={(e) => {
                        this.onChange(e, 'CACTION_RULE')
                      }}
                    >
                      <Radio style={{ flexGrow: '0', }} value={'修订SOP'}>修订SOP</Radio>
                      <Radio style={{ flexGrow: '0', }} value={'修订SIP'}>修订SIP</Radio>
                      <Radio style={{ flexGrow: '0', }} value={'修订FMEA'}>修订FMEA</Radio>
                      <Radio style={{ flexGrow: '0', }} value={'修订CP'}>修订CP</Radio>
                      <Radio style={{ flexGrow: '0', }} value={'其它'}>其它:</Radio>
                      <View className={styles.flex} style={{ flexGrow: '1', }}>
                      <Input
                        style={{ flex: '1 0 auto', width: '40px' }}
                        value={this.state.data.CACTION_RULE_OTHER}
                        disabled={this.state.data.CACTION_RULE != '其它'}
                        placeholder=""
                        onChange={(e) => {
                          this.onChange(e, 'CACTION_RULE_OTHER')
                        }}
                        allowClear
                      />
                      </View>
                      
                    </Radio.Group>
                  </View>
                  
                  <View className={styles.ma_top10}>
                    <TextArea
                      onChange={(e) => {
                        this.onChange(e, 'CDISPOSAL_OPINION')
                      }}
                      rows={4}
                      value={this.state.data.CDISPOSAL_OPINION}
                    ></TextArea>
                  </View>
                    </View>
                    : <View>
                      <View  >
                        <Radio.Group
                          style={{flexWrap: 'wrap',}}
                          className={styles.flex}
                          value={this.state.data.CACTION_RULE}
                          disabled={true}
                        >
                          <Radio style={{ flexGrow: '0', }} value={'修订SOP'}>修订1111SOP</Radio>
                          <Radio style={{ flexGrow: '0', }} value={'修订SIP'}>修订SIP</Radio>
                          <Radio style={{ flexGrow: '0', }} value={'修订FMEA'}>修订FMEA</Radio>
                          <Radio style={{ flexGrow: '0', }} value={'修订CP'}>修订CP</Radio>
                          <Radio style={{ flexGrow: '0', }} value={'其它'}>其它:</Radio>
                          <View className={styles.flex} style={{ flexGrow: '1', }}>
                          <Input
                            style={{ flex: '1 0 auto', width: '40px' }}
                            value={this.state.data.CACTION_RULE_OTHER}
                            disabled={this.state.data.CACTION_RULE != '其它'}
                            placeholder=""
                            onChange={(e) => {
                              this.onChange(e, 'CACTION_RULE_OTHER')
                            }}
                            allowClear
                          />
                          </View>
                        </Radio.Group>
                      </View>
                      <View  >
                    <span>{this.state.data.CDISPOSAL_OPINION}</span>
                  </View>
                </View>
            }
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex}>
              <span className={styles.title}>责任单位工程师：</span>
              {this.state.data.CACTION_CRES_SUPERVISE}
            </View>
            {
              this.state.data.CCURR_NODE == '纠正和预防措施' ?
                <View  className={styles.flex}>
                  <span className={styles.title}>工艺部：</span>
                  <Select
                    allowClear
                    style={{ flex: '0 1 auto', width: '100%' }}
                    showSearch
                    optionFilterProp="children"
                    placeholder=""
                    value={this.state.data.NextDealEmp?this.state.data.NextDealEmp.cid:undefined}
                    onChange={(e) => {
                      const selectedEmployee = this.state.options4.find(option => option.cid === e);
                      this.setState((prevState) => ({
                        data: {
                          ...prevState.data, // 保留其他属性
                          NextDealEmp:selectedEmployee,// 更新 CAPPLICANT_TIME
                        }
                      }), () => {
                      })
                    }}
                    filterOption={(input, option) => {
                      return option.children.includes(input)
                    }
                    }
                  >
                    {
                      this.state.options4.length > 0 &&
                      this.state.options4.map(imte =>
                        <Select.Option value={imte.cid} key={imte.cdisplay_name} >{imte.cdisplay_name}</Select.Option>
                      )
                    }
                  </Select>
                </View>
                :
                <View className={styles.flex}>
                  <span className={styles.title}>工艺部：</span>
                  {this.state.data.CACTION_GY_SUPERVISE}
                </View>
            }

          </View>

          <View  >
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

          <View  >
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CCRES_SUPERVISE_RESULT2}
            </View>
          </View>

          <View >
            <View className={styles.flex}>
              <span className={styles.Headline}>跟进验证</span>
            </View>
          </View>

          <View >
            <View className={styles.flex}>
              <span className={styles.title}>跟进验证（品质部）：</span>
            </View>

            {
              this.state.data.CCURR_NODE == '品质部跟进验证' ?
                <View className={``}>
                  <View>
                    <Radio.Group
                      className={styles.flex}
                      style={{ flexWrap: 'wrap', }}
                      value={this.state.data.CQC_FOLLOW_UP}
                      onChange={(e) => {
                        this.onChange(e, 'CQC_FOLLOW_UP')
                        this.onChange("", 'CQC_FOLLOW_UP_NO')

                      }}
                    >
                      <Radio value='结案'>结案</Radio>
                      <Radio value='继续跟进'>继续跟进</Radio>
                      <Radio value='重新发出CAR'>重新发出CAR</Radio>

                    </Radio.Group>
                    <View className={styles.flex} style={{}}>
                      <View style={{ flex: '0 0 auto' }}>编号：</View>
                      <Input
                        style={{ flex: '1 0 auto', width: '40px' }}
                        value={this.state.data.CQC_FOLLOW_UP_NO}
                        disabled={this.state.data.CQC_FOLLOW_UP != '重新发出CAR'}
                        placeholder=""
                        onChange={(e) => {
                          this.onChange(e, 'CQC_FOLLOW_UP_NO')
                        }}
                        allowClear
                      />
                    </View>
                  </View>

                  <View className={styles.ma_top10}>
                    <TextArea
                      onChange={(e) => {
                        this.onChange(e, 'CQC_FOLLOW_UP_REMARK')
                      }}
                      rows={4}
                      value={this.state.data.CQC_FOLLOW_UP_REMARK}
                    ></TextArea>
                  </View>
                </View>
                : <View>
                  <View  >
                    <Radio.Group
                      className={styles.flex}
                      value={this.state.data.CQC_FOLLOW_UP}
                      disabled={true}
                    >
                      <Radio style={{ flexGrow: '0', }} value={'结案'}>结案</Radio>
                      <Radio style={{ flexGrow: '0', }} value={'继续跟进'}>继续跟进</Radio>
                      <Radio style={{ flexGrow: '0', }} value={'重新发出CAR'}>重新发出CAR</Radio>
                      <Radio style={{ flexGrow: '0', }} value={'修订CP'}>修订CP</Radio>
                      <span >编号：{this.state.data.CQC_FOLLOW_UP_NO}</span>
                    </Radio.Group>
                  </View>
                  <View  >
                    <span>{this.state.data.CQC_FOLLOW_UP_REMARK}</span>
                  </View>
                </View>
            }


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

          <View  >
            <View className={styles.flex}>
              <span className={styles.title}>意见：</span>
              {this.state.data.CCRES_SUPERVISE_RESULT3}
            </View>
          </View>

          <View >
            <View className={styles.flex}>
              <span className={styles.Headline}>审批意见</span>
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex} style={{ flexWrap: 'wrap' }}>
              <span className={styles.title}>生产：</span>
              {this.state.formData1.CDEAL_MAN}&emsp;
              {this.state.formData1.CDATETIME_MODIFIED ?
                <span>
                  【{this.state.formData1.CDATETIME_MODIFIED}&emsp;{this.state.formData1.CCONTENT}
                </span>
                : ""
              }
              {this.state.formData1.CDEAL_RESULT == '2' ?
                <View style={{ color: 'red' }}>退回节点：{this.state.formData1.CRETURN_TO_NODE_NAME}
                </View>
                : ""
              }
            </View>
            <View className={styles.flex} style={{ flexWrap: 'wrap' }}>
              <span className={styles.title}>计划：</span>
              {this.state.formData4.CDEAL_MAN}&emsp;
              {this.state.formData4.CDATETIME_MODIFIED ?
                <span>
                  【{this.state.formData4.CDATETIME_MODIFIED}&emsp;{this.state.formData4.CCONTENT}
                </span>
                : ""
              }
              {this.state.formData4.CDEAL_RESULT == '2' ?
                <View style={{ color: 'red' }}>退回节点：{this.state.formData4.CRETURN_TO_NODE_NAME}
                </View>
                : ""
              }
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex} style={{ flexWrap: 'wrap' }}>
              <span className={styles.title}>工艺：</span>
              {this.state.formData2.CDEAL_MAN}&emsp;
              {this.state.formData2.CDATETIME_MODIFIED ?
                <span>
                  【{this.state.formData2.CDATETIME_MODIFIED}&emsp;{this.state.formData2.CCONTENT}
                </span>
                : ""
              }
              {this.state.formData2.CDEAL_RESULT == '2' ?
                <View style={{ color: 'red' }}>退回节点：{this.state.formData2.CRETURN_TO_NODE_NAME}
                </View>
                : ""
              }
            </View>
            <View className={styles.flex} style={{ flexWrap: 'wrap' }}>
              <span className={styles.title}>采购：</span>
              {this.state.formData5.CDEAL_MAN}&emsp;
              {this.state.formData5.CDATETIME_MODIFIED ?
                <span>
                  【{this.state.formData5.CDATETIME_MODIFIED}&emsp;{this.state.formData5.CCONTENT}
                </span>
                : ""
              }
              {this.state.formData5.CDEAL_RESULT == '2' ?
                <View style={{ color: 'red' }}>退回节点：{this.state.formData5.CRETURN_TO_NODE_NAME}
                </View>
                : ""
              }
            </View>
          </View>

          <View className={` ${styles.View} `}>
            <View className={styles.flex} style={{ flexWrap: 'wrap' }}>
              <span className={styles.title}>品质：</span>
              {this.state.formData3.CDEAL_MAN}&emsp;
              {this.state.formData3.CDATETIME_MODIFIED ?
                <span>
                  【{this.state.formData3.CDATETIME_MODIFIED}&emsp;{this.state.formData3.CCONTENT}
                </span>
                : ""
              }
              {this.state.formData3.CDEAL_RESULT == '2' ?
                <View style={{ color: 'red' }}>退回节点：{this.state.formData3.CRETURN_TO_NODE_NAME}
                </View>
                : ""
              }
            </View>
            <View className={styles.flex} style={{ flexWrap: 'wrap' }}>
              <span className={styles.title}>总经理/其他：</span>
              {this.state.formData6.CDEAL_MAN}&emsp;
              {this.state.formData6.CDATETIME_MODIFIED ?
                <span>
                  【{this.state.formData6.CDATETIME_MODIFIED}&emsp;{this.state.formData6.CCONTENT}
                </span>
                : ""
              }
              {this.state.formData6.CDEAL_RESULT == '2' ?
                <View style={{ color: 'red' }}>退回节点：{this.state.formData6.CRETURN_TO_NODE_NAME}
                </View>
                : ""
              }
            </View>
          </View>
        </div>
        {
          this.state.data.ExamineNode?.CKIND == 2 ?
            <div className={styles.operation}>
              <div>
                <View style={{ width: '100%', fontSize: '18px', fontWeight: "bold", textAlign: "center" }}>
                  审批
                </View>
                <View className={styles.flex} style={{ alignItems: 'flex-start', }}>
                  <View style={{ flex: '0 0 auto', width: "80px" }} className={styles.title}>
                    审批意见：
                  </View>
                  <View style={{ flex: '1 1 auto' }}>
                    <TextArea
                      onChange={(e) => {
                        this.setState((prevState) => ({
                          approvalData: {
                            ...prevState.approvalData, // 保留其他属性
                            DealContent:e.target.value // 更新 CAPPLICANT_TIME
                          }
                        }), () => {
                        })
                      }}
                      rows={2}
                      value={this.state.approvalData.DealContent}
                    ></TextArea>
                    <Radio.Group
                      className={`${styles.flex} ${styles.ma_top10}`}
                      value={this.state.approvalData.DealResult}
                      onChange={(e) => {
                        this.setState((prevState) => ({
                          approvalData: {
                            ...prevState.approvalData, // 保留其他属性
                            DealResult: e.target.value // 更新 CAPPLICANT_TIME
                          }
                        }), () => {
                        })
                      }}
                    >
                      <Radio style={{ flexGrow: '0', }} value={'1'}>通过</Radio>
                      <Radio style={{ flexGrow: '0', }} value={'2'}>不通过</Radio>
                    </Radio.Group>
                  </View>


                </View>
                {
                  this.state.approvalData.DealResult != '2' && (this.state.data.CCURR_NODE == '申请审批' || this.state.data.CCURR_NODE == '工艺经理指派' || this.state.data.CCURR_NODE == '责任部经理指派') ?
                    <View className={`${styles.flex} ${styles.ma_top10}`} style={{ alignItems: 'flex-start', width: '100%' }}>
                      <View style={{ flex: '0 0 auto', width: "80px" }} className={styles.title}>
                        指派：
                      </View>
                      <View style={{ flex: '1 1 auto' }} className={styles.title}>
                        <Select
                          allowClear
                          style={{ flex: '0 1 auto', width: '100%' }}
                          showSearch
                          optionFilterProp="children"
                          placeholder=""
                          value={this.state.approvalData.NextDealEmp?this.state.approvalData.NextDealEmp.cid:undefined}
                          onChange={(e) => {
                            const selectedNextDealEmp = this.state.NextDealEmpList.find(option => option.cid == e);
                            this.setState((prevState) => ({
                              approvalData: {
                                ...prevState.approvalData, // 保留其他属性
                                NextDealEmp: selectedNextDealEmp // 更新 CAPPLICANT_TIME
                              }
                            }), () => {
                            })
                          }}
                          filterOption={(input, option) => {
                            return option.children.includes(input)
                          }
                          }
                        >
                          {
                            this.state.NextDealEmpList.length > 0 &&
                            this.state.NextDealEmpList.map(imte =>
                              <Select.Option value={imte.cid} >{imte.cdisplay_name}</Select.Option>
                            )
                          }
                        </Select>
                      </View>
                    </View>
                    : ""
                }
                {
                  this.state.data.CCURR_NODE == '部门经理审批' || this.state.data.CCURR_NODE == '总经理审批' ?
                    <View className={`${styles.flex} ${styles.ma_top10}`} style={{ alignItems: 'flex-start', width: '100%' }}>
                      <View style={{ flex: '0 0 auto', width: "80px" }} className={styles.title}>
                        退回节点：
                      </View>
                      <View style={{ flex: '1 1 auto' }} className={styles.title}>
                        <Select
                          allowClear
                          style={{ flex: '0 1 auto', width: '100%' }}
                          showSearch
                          optionFilterProp="children"
                          placeholder=""
                          value={this.state.approvalData.ToNodeName}
                          onChange={(e) => {
                            this.setState((prevState) => ({
                              approvalData: {
                                ...prevState.approvalData, // 保留其他属性
                                ToNodeName: e // 更新 CAPPLICANT_TIME
                              }
                            }), () => {
                            })
                          }}
                          filterOption={(input, option) => {
                            return option.children.includes(input)
                          }
                          }
                        >
                          {
                            this.state.NodeList.length > 0 &&
                            this.state.NodeList.map(imte =>
                              <Select.Option value={imte.CNAME} >{imte.CNAME}</Select.Option>
                            )
                          }
                        </Select>
                      </View>
                    </View>
                    : ""
                }
              </div>
              <div className={styles.bottom}>
                <Button
                  className={styles.button}
                  onClick={() => { this.clear() }}
                >
                  流转信息
                </Button>
                <Button
                  className={styles.button}
                  type={"primary"}
                  onClick={() => { this.submitApproval() }}
                >
                  提交
                </Button>
              </div>
            </div>
            :
            <div className={styles.bottom}>
              <Button
                className={styles.button}
                onClick={() => { this.clear() }}
              >
                流转信息
              </Button>
              <Button
                className={styles.button}
                type={"primary"}
                onClick={() => { this.onSubmit() }}
              >
                提交
              </Button>
            </div>
        }

        <div style={{ display: this.state.display, position: 'absolute', width: ' calc(100% - 20px)', height: '100%', justifyContent: 'center', alignItems: 'center' }}>
          <Spin spinning={this.state.spinning} tip="提交中,请稍后..." />
        </div>
      </div>
    );
  }
}
