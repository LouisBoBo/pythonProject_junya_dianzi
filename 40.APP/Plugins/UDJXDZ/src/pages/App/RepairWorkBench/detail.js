import Inherit from "../Inherit";
import {
  Button,
  Space,
  Steps,
  Image,
  Input,
  Radio,
  Tabs,
  Spin,
  Dropdown,
  Menu,
  Select,
  Table,
  Checkbox,
} from "antd";
import { DownOutlined, SmileOutlined } from "@ant-design/icons";
import { connect } from "dva";
import { createForm } from "rc-form";
import * as DetailService from "../../../services/RepairWorkBench";
import * as Utils from "../../../utils/util";
import { ImagePicker, View, Text, Toast, Modal, Accordion } from "antd-mobile";
import styles from "./index.less";
import moment from "moment";
import { List } from "antd/lib/form/Form";
import { arrayify } from "tslint/lib/utils";
const dateFormat = "YYYY-MM-DD";

const { Step } = Steps;
const { TextArea } = Input;
const Alert = Modal.alert;

var imgFiles = [];
let imgDas = [];
let id = "http://111.75.242.249:6682/";
class Detail extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      waitDisabled: true,
      startDisabled: true,
      finshDisabled: true,
      rejectDisabled: true,
      WAITINGDisabled: true,
      iswaitState: false,
      CCLOSE_ISCLOSE: "",
      CSTOP_REASON: "",
      CID: "",
      CSTART_REPAIR_TIME: "",
      CAPPLY_MAN: "",
      CEQUIPMENT_NAME: "",
      CEQUIPMENT_CODE: "",
      CREPAIR_MAN_NAME: "",
      CASSIGNMENT_DATE: "",
      CREPAIR_CODE_JOIN: "",
      CDOCUMENT_CODE: "",
      CUSER_CREATED_NAME: "",
      CWC_CHILDREN: "",
      CWAIT_MATERIAL_DATE: "",
      CERROR_ID: "", //设备类型ID
      CERROR_NAME: "", //设备类型
      CIS_URGENT: "", //是否紧急
      CREPAIR_TYPE: "", //是否紧急
      REPAIR_TYPE: "", //是否紧急
      CCAUSE: "",
      CREPAIR_DESC: "",
      CIS_PRODUCT: "",
      CDEPT_NAME: "",
      CSTATUS: "",
      CREMARK: "",
      IMAGE_LIST: "",
      bx_images: [], //报修图片
      wx_images1: [],
      multiple: false,
      value: "",
      activeKeys: ["0", "1", "2", "3", "4", "5"],
      CUSER_CREATED: "",
      CWORKSHOP_NAME: "",
      CAPPLY_DATE: "",
      CSTATUS_NAME: "",
      REPAIR_REMARK: "", //维修备注
      wx_images: [], //维修图片
      spinning: true, //控制是否旋转
      display: "flex", //加载数据
      tip: "加载中，请稍后...",
      ASSING_LOG_LIST: [], //指派记录
      REPAIR_LOG_LIST: [], //维修记录
      district: [], //存储故障类别的数据
      ceshi11: [],
      ceshi22: [],
      ceshi33: [],
      columns: [
        {
          title: "序号",
          align: "center",
          //dataIndex: "CLOTNO",
          width: "50px",
          render: (text, record, index) => {
            return index + 1;
          },
        },
        {
          title: "操作",
          align: "center",
          width: "100px",
          render: (text, record, index) => {
            return (
              <div>
                <Button
                  type="link"
                  onClick={() => this.handleup(record, index)}
                >
                  +
                </Button>
                <Button
                  type="link"
                  onClick={() => this.handleDelete(record, index)}
                >
                  -
                </Button>
              </div>
            );
          },
        },
        {
          title: "名称",
          align: "center",
          width: "150px",
          render: (text, record, index) => {
            return (
              <Input
                onChange={(event) => {
                  let { ceshi11 } = this.state;
                  ceshi11.splice(record.CLOTNO - 1, 1, event.target.value);
                  this.setState({ ceshi11 });
                }}
                value={this.state.ceshi11[index]}
                width="100%"
              ></Input>
            );
          },
        },
        {
          title: "规格",
          align: "center",
          width: "80px",
          render: (text, record, index) => {
            return (
              <Input
                onChange={(event) => {
                  let { ceshi22 } = this.state;
                  ceshi22.splice(record.CLOTNO - 1, 1, event.target.value);
                  this.setState({ ceshi22: ceshi22 }, () => {});
                }}
                value={this.state.ceshi22[index]}
                width="100%"
              ></Input>
            );
          },
        },
        {
          title: "数量",
          align: "center",
          width: "80px",
          render: (text, record, index) => {
            return (
              <Input
                onChange={(event) => {
                  let { ceshi33 } = this.state;
                  ceshi33.splice(record.CLOTNO - 1, 1, event.target.value);
                  this.setState({ ceshi33: ceshi33 });
                }}
                value={this.state.ceshi33[index]}
                width="100%"
              ></Input>
            );
          },
        },
      ],
      data: [{ CLOTNO: 1 }],
    };
  }
  handleDelete(record, index) {
    let { data } = this.state;
    let { ceshi11 } = this.state;
    let { ceshi22 } = this.state;
    let { ceshi33 } = this.state;
    for (let i = 0; i < data.length; i++) {
      if (data[i].CLOTNO == record.CLOTNO) {
        data.splice(i, 1);
        ceshi11.splice(i, 1);
        ceshi22.splice(i, 1);
        ceshi33.splice(i, 1);
      }
    }

    this.setState(
      {
        data: data.filter((item) => {
          return true;
        }),
        ceshi11: ceshi11.filter((item) => {
          return true;
        }),
        ceshi22: ceshi22.filter((item) => {
          return true;
        }),
        ceshi33: ceshi33.filter((item) => {
          return true;
        }),
      },
      () => {}
    );
  }
  handleup(record) {
    let { data } = this.state;
    let { ceshi11 } = this.state;
    let { ceshi22 } = this.state;
    let { ceshi33 } = this.state;
    for (let i = 0; i < data.length; i++) {
      if (data.length == 1) {
        if (data[0].CLOTNO != 1) {
          data.splice(i, 0, { CLOTNO: 1 });
          ceshi11.splice(i, 1, "");
          ceshi22.splice(i, 1, "");
          ceshi33.splice(i, 1, "");
        } else {
          data.splice(data.length, 0, { CLOTNO: data.length + 1 });
        }
        break;
      } else {
        if (data[0].CLOTNO != 1) {
          data.splice(0, 0, { CLOTNO: 1 });
          ceshi11.splice(0, 1, "");
          ceshi22.splice(0, 1, "");
          ceshi33.splice(0, 1, "");
          break;
        } else if (i + 1 < data.length) {
          if (data[i].CLOTNO + 1 != data[i + 1].CLOTNO) {
            data.splice(i + 1, 0, { CLOTNO: i + 2 });

            break;
          } else {
          }
        } else if (i + 1 == data.length) {
          data.splice(data.length, 0, { CLOTNO: data.length + 1 });

          break;
        } else {
        }
      }
    }

    this.setState(
      {
        data: data.filter(() => {
          return true;
        }),
      },
      () => {}
    );
  }
  sendMessage1(cid) {
    let time = moment().format("YYYY-MM-DD HH:mm:ss");
    let name = "";
    this.state.ASSING_LOG_LIST.forEach((element) => {
      name += element.CREPAIR_MAN_NAME;
    });
    let summary = `${time} ${name}\n`;
    summary += `${this.state.CEQUIPMENT_NAME} ${this.state.CERROR_NAME}  维修完成!`;
    let pushAccounts = [];
    pushAccounts.push(this.state.CAPPLY_MAN);
    let params = { CID: cid };
    pushAccounts.forEach((name) => {
      let message = {
        CBEHAVIOR_PATH: "http:/App/RepairClose/Detail",
        CDATETIME_CREATED: time,
        CID: Utils.GetGuid(),
        CMODULE_NAME: "维修完成",
        CMSG_CONTENT: "维修完成通知",
        CMSG_NO: Utils.GetGuid(),
        CMSG_SUMMARY: summary,
        CMSG_TITLE: "维修完成通知",
        CMSG_TYPE_ID: "52207b4d-f58b-4317-b8eb-c1b8f6662b60",
        CPARAMS: JSON.stringify(params),
        CSEND_TYPE: "APP",
        CSEND_USER: name,
        CUSER_CREATED: this.UserCode,
      };
      //推送APP消息
      this.PushMessage(message);
      //推送企业微信消息
      this.PushWXMessage(name, summary);
    });
  }
  sendMessage() {
    let time = moment().format("YYYY-MM-DD HH:mm:ss");
    let name = "";
    this.state.ASSING_LOG_LIST.forEach((element) => {
      name += element.CREPAIR_MAN_NAME;
    });
    let summary = `${time} ${name}\n`;
    summary += `${this.state.CEQUIPMENT_NAME} ${this.state.CERROR_NAME}  维修完成!`;
    let pushAccounts = [];

    // DetailService.GetDataBySp1("SP_EAM_MAINTAIN_APP_API","NEWREPAIR","CN:"+this.state.CEQUIPMENT_CODE).then((result=>{

    //   for(let i = 0;i<result.data.length;i++){
    //     pushAccounts.push(result.data[i].CUSER_NAME)
    // }
    // pushAccounts.push(this.state.CAPPLY_MAN)
    // pushAccounts.forEach(name => {
    //   let message = {
    //     CBEHAVIOR_PATH: "",
    //     CDATETIME_CREATED: moment().format("YYYY-MM-DD HH:mm:ss"),
    //     CID: Utils.GetGuid(),
    //     CMODULE_NAME: "维修完成",
    //     CMSG_CONTENT: "维修完成通知",
    //     CMSG_NO: Utils.GetGuid(),
    //     CMSG_SUMMARY: summary,
    //     CMSG_TITLE: "维修完成通知",
    //     CMSG_TYPE_ID: "4559544a-bb8b-4527-8a1a-8b818d46ca9b",
    //     CPARAMS: null,
    //     CSEND_TYPE: "APP",
    //     CSEND_USER: name,
    //     CUSER_CREATED: this.UserName
    //   }
    //   //推送APP消息
    //   this.PushMessage(message);
    //   //推送企业微信消息
    //     this.PushWXMessage(name, summary);
    // })
    // }))
  }

  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    // this.LoadDropData();
    this.BindData();
  };
  //接收用户数据
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    this.UserName = data[1];
    this.UserCode = data[0];
  };

  componentDidMount() {
    this.initUser(this);
    //PC端调试
    if (process.env.NODE_ENV == "development") {
      // this.LoadDropData();
      this.BindData();
    }
  }

  //获取故障类别下拉框数据
  LoadDropData() {
    DetailService.GetERRO().then((result) => {
      if (result && result.data) {
        let datas = result.data || [];
        let data = [];
        datas.map((d) => {
          data.push({
            text: d.CERROR_NAME,
            value: d.CID,
          });
        });
        this.setState({
          district: data,
        });
      }
    });
  }

  BindData = () => {
    let record4 = JSON.parse(localStorage.getItem("record4"));
    this.setState({
      spinning: false,
      display: "none",
      CWAIT_MATERIAL_DATE: record4.CWAIT_MATERIAL_DATE,
    });
    let CSTATUS = record4.CSTATUS;
    console.log(CSTATUS, "CSTATUS");
    let currentStep = 0;
    switch (record4.CSTATUS) {
      case "EAM_REPAIR_STATUS_NEW":
        currentStep = 2;
        this.setState({
          rejectDisabled: false,
          waitDisabled: false,
          startDisabled: false,
          finshDisabled: true,
          WAITINGDisabled: false,
        });

        // currentStep = 1;
        break;
      case "EAM_REPAIR_STATUS_ASSIGNMENT":
        currentStep = 2;
        CSTATUS = "EAM_REPAIR_STATUS_REPAIR";
        this.setState({
          rejectDisabled: false,
          waitDisabled: false,
          startDisabled: false,
          finshDisabled: true,
          WAITINGDisabled: false,
        });
        break;
      case "EAM_REPAIR_STATUS_WAITING":
        CSTATUS = "EAM_REPAIR_STATUS_REPAIR";
        currentStep = 3;
        this.setState({
          rejectDisabled: false,
          waitDisabled: true,
          startDisabled: false,
          finshDisabled: true,
          WAITINGDisabled: true,
        });
        break;
      case "EAM_REPAIR_STATUS_REPAIR":
        currentStep = 2;
        CSTATUS = "EAM_REPAIR_STATUS_COMPLETE";
        this.setState({
          finshDisabled: false,
          WAITINGDisabled: false,
        });
        break;
      case "EAM_REPAIR_STATUS_COMPLETE":
        currentStep = 4;
        break;
      case "EAM_REPAIR_STATUS_CLOSE":
        currentStep = 5;
        break;
    }

    if (record4.CWAIT_MATERIAL_DATE != null) {
      this.setState({
        waitDisabled: true,
        iswaitState: true,
      });
    }
    let arr1 = []; //名称
    let arr2 = [];
    let arr3 = [];
    let arr4 = [];
    if (record4.MaterialList && record4.MaterialList.length > 0) {
      record4.MaterialList.forEach((item, index) => {
        arr1.push(item.CMATERIAL_NAME);
        arr2.push(item.CMATERIAL_SPEC);
        arr3.push(item.CQTY);
        arr4.push({ CLOTNO: index + 1 });
      });
    }
    console.log(record4, "333");
    this.setState({
      CAPPLY_DATE: moment(record4.CAPPLY_DATE).format("YYYY-MM-DD HH:mm:ss"), //报修时间
      CID: record4.CID, //CID
      CCLOSE_ISCLOSE: record4.CCLOSE_ISCLOSE, //设备状态
      CSTOP_REASON: record4.CSTOP_REASON, //停机原因
      CEQUIPMENT_NAME: record4.CWC_NAME, //设备名称
      CSTATION_NAME: record4.CSTATION_NAME, //报修车间
      CEQUIPMENT_CODE: record4.CWC_ID, //设备ID
      CSTATUS_NAME: record4.CSTATUS_NAME, //设备状态
      CERROR_ID: record4.CERROR_ID, //故障ID
      CERROR_NAME: record4.CERROR_NAME, //故障类别
      CREPAIR_CODE_JOIN: record4.CREPAIR_CODE_JOIN, //维修单号
      CASSIGNMENT_DATE: moment(record4.CASSIGNMENT_DATE).format(
        "YYYY-MM-DD HH:mm:ss"
      ), //指派时间
      ceshi11: arr1.length === 0 ? this.state.ceshi11 : arr1,
      ceshi22: arr2.length === 0 ? this.state.ceshi22 : arr2,
      ceshi33: arr3.length === 0 ? this.state.ceshi33 : arr3,
      data: arr4.length === 0 ? this.state.data : arr4,
      REPAIR_REMARK: record4.CREMARK, //维修备注
      CREPAIR_MAN_NAME: record4.CASSIGNMENT_MAN_NAME, //指派人员
      CIS_URGENT: record4.CIS_URGENT == "Y" ? "是" : "否", //是否紧急
      CIS_PRODUCT: record4.CIS_PRODUCT == "Y" ? "是" : "否", //是否影响生产
      CREMARK: record4.CERROR_DESC, //备注
      CREPAIR_TYPE: record4.CREPAIR_TYPE, //备注
      REPAIR_TYPE: record4.REPAIR_TYPE, //备注
      REPAIR_TYPE: record4.REPAIR_TYPE, //备注
      CCAUSE: record4.CCAUSE,
      CAUDIT_DEPARTMNT: record4.CAUDIT_DEPARTMNT,
      CREPAIR_DESC: record4.CREPAIR_DESC,
      currentStep,
      CUSER_CREATED: record4.CAPPLY_MAN, //报修人员
      CWC_CHILDREN: record4.CWC_Children, //报修人员
      CUSER_CREATED_NAME: record4.CAPPLY_MAN_NAME, //报修人员名
      CSTATUS: record4.CSTATUS,

      value: CSTATUS,
      bx_images: record4.ImageList?.filter(
        (item) => item.CTYPE_ZH == "故障图片"
      ), //obj.IMAGE_LIST.filter((item) => item.CIMAGE_TYPE == 1),
      wx_images1: record4.ImageList?.filter(
        (item) => item.CTYPE_ZH == "维修图片"
      ),
      CWC_ID: Number(record4.CWC_ID),
    });
  };

  onChange = (wx_images, type, index) => {
    let lastModified = wx_images[0].file.lastModified; //.substring(0,10)
    let timestamp = new Date().getTime(); //.substring(0,10)
    //alert(lastModified)

    if (timestamp - lastModified > 60000) {
      return Toast.info("当前图片选择错误,请选择现场拍照后上传");
    }
    this.setState({ wx_images });
    //获取图片压缩后的文件
    imgFiles = [];
    wx_images.forEach((file) => {
      let url = file.url;
      Utils.compress(url, 800, 0.7).then((data) => {
        imgFiles.push({
          ...file,
          url: data,
        });
      });
    });
    const formData = new FormData();
    formData.append("formFile", wx_images[wx_images.length - 1].file);
    DetailService.UploadImages(formData).then((res) => {
      if (res.data) {
        imgDas.push({
          CIMAGE_PATH: res.data.CFILE_PATH,
        });
        // this.setState({
        //   wx_images: imgDas
        // })
      }
    });
  };

  onChangeTextArea = (e) => {
    this.setState({ REPAIR_REMARK: e.target.value });
  };
  onWaitingChange = (e) => {
    //  console.log(e);
    if (e.target.checked == true) {
      this.setState({
        iswaitState: true,
        //  value:"EAM_REPAIR_STATUS_WAITING"
      });
    } else {
      this.setState({
        iswaitState: false,
        // value:"EAM_REPAIR_STATUS_WAITING"
      });
    }
    // console.log(this.state.iswaitState);
  };
  clear = () => {
    this.setState({ REPAIR_REMARK: "", value: 1 });
    this.goBack();
  };

  isnullorempty = (a) => {
    if (a != null && a != "" && a !== " ") {
      return true;
    } else {
      return false;
    }
  };
  showAlert = () => {
    //点完成,维修备注必填
    if (
      this.state.value == "EAM_REPAIR_STATUS_COMPLETE" &&
      (this.state.REPAIR_REMARK == null || this.state.REPAIR_REMARK == "")
    ) {
      Toast.info("请输入维修备注");
      return;
    }
    //当前状态为已派工,只能选开始，不能选完成

    if (
      this.state.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT" &&
      this.state.value == "EAM_REPAIR_STATUS_COMPLETE"
    ) {
      Toast.info("当前状态为已派工,不能直接点完成");
      return;
    }
    if (
      this.state.CSTATUS == "EAM_REPAIR_STATUS_ASSIGNMENT" &&
      this.state.value == "EAM_REPAIR_STATUS_COMPLETE"
    ) {
      Toast.info("当前状态为已派工,不能直接点完成");
      return;
    }
    if (this.state.value == this.state.CSTATUS) {
      Toast.info("当前状态为维修中,请勿重复开始维修");
      return;
    }
    Alert("确认弹窗", "您确认提交数据吗?", [
      { text: "否" },
      { text: "是", onPress: () => this.commit() },
    ]);
  };
  reject = () => {
    console.log("驳回");
    console.log(this.state.REPAIR_REMARK);
    //驳回
    if (this.state.REPAIR_REMARK == null || this.state.REPAIR_REMARK == "") {
      Toast.info("驳回请输入维修备注");
      return;
    }
    this.state.value = "";
    Alert("确认弹窗", "您确认提交驳回吗?", [
      { text: "否" },
      { text: "是", onPress: () => this.commitReject() },
    ]);
  };
  handover = () => {
    this.state.value = "";
    Alert("确认弹窗", "您确认提交退回交接吗?", [
      { text: "否" },
      {
        text: "是",
        onPress: () =>
          this.commitHandover(JSON.parse(localStorage.getItem("record4"))),
      },
    ]);
  };
  commitHandover = (record) => {
    let { ceshi11, ceshi22, ceshi33 } = this.state;
    let IMAGE_LIST = [];
    for (var index in imgFiles) {
      IMAGE_LIST.push({
        CIMAGE_TYPE: "2", //维修图片类型为2
        CPICTURE_NAME: imgFiles[index].file.name,
        data: imgFiles[index].url,
      });
    }
    let MaterialList1 = [];
    ceshi11.map((item, index) => {
      MaterialList1.push({
        CMATERIAL_NAME: item,
        CMATERIAL_SPEC: ceshi22[index],
        CQTY: ceshi33[index],
      });
    });

    var status = this.state.value;
    let formdata = {
      CID: this.state.CID,
      CSTATUS: this.state.CSTATUS, //报修状态
      ImageList: imgDas, //图片
      CERROR_ID: this.state.CERROR_ID,
      CREPAIR_MAN: this.UserCode,
      CREPAIR_TYPE: this.state.CREPAIR_TYPE, //设备状态
      MaterialList: MaterialList1,
      CREMARK: this.state.REPAIR_REMARK,
      CCAUSE: this.state.CCAUSE,
      CREPAIR_MAN_NAME: this.UserCode,
      CAUDIT_DEPARTMNT: this.state.CAUDIT_DEPARTMNT,
      CREPAIR_DESC: this.state.CREPAIR_DESC,
    };
    localStorage.setItem("formdata", JSON.stringify(formdata));
    this.setState({ spinning: true, display: "flex", tip: "提交中,请稍后..." }); //网络请求前设置成true
    localStorage.setItem("record3", JSON.stringify(record));
    setTimeout(() => {
      if (process.env.NODE_ENV == "development") {
        this.RedirectTo("/App/RepairAssign/Detail2");
      } else {
        this.goToThirdPage("维修指派", "/App/RepairAssign/Detail2");
      }
      this.refrehFront();
    }, 1000);
  };

  reassign = () => {
    this.state.value = "";
    Alert("确认弹窗", "您确认提交重新指派吗?", [
      { text: "否" },
      { text: "是", onPress: () => this.commitReassign() },
    ]);
  };
  commitReassign = () => {
    let { ceshi11, ceshi22, ceshi33 } = this.state;
    let IMAGE_LIST = [];
    for (var index in imgFiles) {
      IMAGE_LIST.push({
        CIMAGE_TYPE: "2", //维修图片类型为2
        CPICTURE_NAME: imgFiles[index].file.name,
        data: imgFiles[index].url,
      });
    }
    let MaterialList1 = [];
    ceshi11.map((item, index) => {
      MaterialList1.push({
        CMATERIAL_NAME: item,
        CMATERIAL_SPEC: ceshi22[index],
        CQTY: ceshi33[index],
      });
    });

    var status = this.state.value;
    // if((this.state.CSTATUS=="EAM_REPAIR_STATUS_NEW"||this.state.CSTATUS=="EAM_REPAIR_STATUS_ASSIGNMENT")&&this.state.waitDisabled==false){
    //   if(this.state.iswaitState==true){
    //     status="EAM_REPAIR_STATUS_WAITING";
    //   }
    // }
    let formdata = {
      CID: this.state.CID,
      CSTATUS: this.state.CSTATUS, //报修状态
      ImageList: imgDas, //图片
      CERROR_ID: this.state.CERROR_ID,
      CREPAIR_MAN: this.UserCode, // == "SYS" ? "lh" : this.UserName,
      CREPAIR_MAN_NAME: this.UserName, // == "系统" ? "刘浩" : this.UserName,
      CREPAIR_TYPE: this.state.CREPAIR_TYPE, //设备状态
      MaterialList: MaterialList1,
      CREMARK: this.state.REPAIR_REMARK,
      CCAUSE: this.state.CCAUSE,
      CAUDIT_DEPARTMNT: this.state.CAUDIT_DEPARTMNT,
      CREPAIR_DESC: this.state.CREPAIR_DESC,
    };
    this.setState({ spinning: true, display: "flex", tip: "提交中,请稍后..." }); //网络请求前设置成true
    DetailService.UpdateReturn(formdata).then((result) => {
      this.setState({ spinning: false, display: "none" });
      if (result.Success) {
        Toast.info("提交成功");

        setTimeout(() => {
          if (process.env.NODE_ENV == "development") {
            //this.goToSecondPage('维修指派','/App/RepairWorkBench')
            this.RedirectTo("/App/RepairWorkBench");
          } else {
            this.goBack();
          }
          this.refrehFront();
        }, 1000);
      } else {
        Toast.info(result.msg);
      }
    });
  };

  commit = () => {
    let { ceshi11, ceshi22, ceshi33 } = this.state;
    let IMAGE_LIST = [];
    for (var index in imgFiles) {
      IMAGE_LIST.push({
        CIMAGE_TYPE: "2", //维修图片类型为2
        CPICTURE_NAME: imgFiles[index].file.name,
        data: imgFiles[index].url,
      });
    }

    let MaterialList1 = [];
    ceshi11.map((item, index) => {
      MaterialList1.push({
        CMATERIAL_NAME: item,
        CMATERIAL_SPEC: ceshi22[index],
        CQTY: ceshi33[index],
      });
    });

    var status = this.state.value;
    // if((this.state.CSTATUS=="EAM_REPAIR_STATUS_NEW"||this.state.CSTATUS=="EAM_REPAIR_STATUS_ASSIGNMENT")&&this.state.waitDisabled==false){
    //   if(this.state.iswaitState==true){
    //     status="EAM_REPAIR_STATUS_WAITING";
    //   }
    // }
    let formdata = {
      CID: this.state.CID,
      CSTATUS: status, //报修状态 开始：EAM_REPAIR_STATUS_REPAIR
      ImageList: imgDas, //图片
      CERROR_ID: this.state.CERROR_ID,
      CREPAIR_MAN: this.UserCode, // == "SYS" ? "lh" : this.UserName,
      CREPAIR_MAN_NAME: this.UserName, // == "系统" ? "刘浩" : this.UserName,
      CREPAIR_TYPE: this.state.CREPAIR_TYPE, //设备状态
      MaterialList: MaterialList1,
      CREMARK: this.state.REPAIR_REMARK,
      CCAUSE: this.state.CCAUSE,
      CAUDIT_DEPARTMNT: this.state.CAUDIT_DEPARTMNT,
      CREPAIR_DESC: this.state.CREPAIR_DESC,
      CWC_ID: this.state.CWC_ID,
    };
    this.setState({ spinning: true, display: "flex", tip: "提交中,请稍后..." }); //网络请求前设置成true
    //   console.log('formdata',formdata)
    //   return
    DetailService.AddRepairDoc(formdata).then((result) => {
      this.setState({ spinning: false, display: "none" });
      if (result.Success) {
        Toast.info("提交成功");

        setTimeout(() => {
          if (process.env.NODE_ENV == "development") {
            //this.goToSecondPage('维修指派','/App/RepairWorkBench')
            this.RedirectTo("/App/RepairWorkBench");
          } else {
            this.goBack();
          }
          this.refrehFront();
        }, 1000);
      } else {
        Toast.info(result.msg);
      }
    });
  };
  commitReject = () => {
    let { ceshi11, ceshi22, ceshi33 } = this.state;
    let IMAGE_LIST = [];
    for (var index in imgFiles) {
      IMAGE_LIST.push({
        CIMAGE_TYPE: "2", //维修图片类型为2
        CPICTURE_NAME: imgFiles[index].file.name,
        data: imgFiles[index].url,
      });
    }
    let MaterialList1 = [];
    ceshi11.map((item, index) => {
      MaterialList1.push({
        CMATERIAL_NAME: item,
        CMATERIAL_SPEC: ceshi22[index],
        CQTY: ceshi33[index],
      });
    });
    let formdata = {
      CID: this.state.CID,
      CSTATUS: "EAM_REPAIR_STATUS_REJECT", //驳回状态
      ImageList: imgDas, //图片
      CERROR_ID: this.state.CERROR_ID,
      CREPAIR_MAN: this.UserCode,
      CREPAIR_MAN_NAME: this.UserName,
      MaterialList: MaterialList1,
      CREMARK: this.state.REPAIR_REMARK,
      CREPAIR_DESC: this.state.CREPAIR_DESC,
    };
    this.setState({ spinning: true, display: "flex", tip: "提交中,请稍后..." }); //网络请求前设置成true
    DetailService.workbenchReject(formdata).then((result) => {
      this.setState({ spinning: false, display: "none" });
      if (result.Success) {
        Toast.info("提交成功");

        setTimeout(() => {
          if (process.env.NODE_ENV == "development") {
            //this.goToSecondPage('维修指派','/App/RepairWorkBench')
            this.RedirectTo("/App/RepairWorkBench");
          } else {
            this.goBack();
          }
          this.refrehFront();
        }, 1000);
      } else {
        Toast.info(result.msg);
      }
    });
  };

  render() {
    const { REPAIR_LOG_LIST, ASSING_LOG_LIST } = this.state;
    const menu = (
      <Menu
        items={[
          {
            key: "1",
            label: (
              <Button
                style={{ width: "100%" }}
                type={"danger"}
                onClick={this.reassign}
              >
                重新指派
              </Button>
            ),
          },
          {
            key: "2",
            label: (
              <Button
                type={"danger"}
                style={{ width: "100%" }}
                onClick={this.handover}
              >
                退回交接
              </Button>
            ),
          },
          //   {
          //     key: "3",
          //     label: (
          //       <Button
          //         type={"danger"}
          //         style={{ width: "100%" }}
          //         onClick={this.reject}
          //       >
          //         驳回
          //       </Button>
          //     ),
          //   },
          // {
          //   key: '4',
          //   danger: true,
          //   label: 'a danger item',
          // },
        ]}
      />
    );
    return (
      <div className={styles.container}>
        <div
          style={{
            display: this.state.display,
            position: "fixed",
            width: "100%",
            height: "100%",
            zIndex: 1000,
            justifyContent: "center",
            alignItems: "center",
          }}
        >
          <Spin spinning={this.state.spinning} tip={this.state.tip} />
        </div>

        <Accordion
          activeKey={this.state.activeKeys}
          onChange={(key) => {
            this.setState({ activeKeys: key });
          }}
        >
          <Accordion.Panel
            header={<Text className={styles.panel_title}>报修信息</Text>}
            key="0"
          >
            <View style={{ display: "flex", flexDirection: "column" }}>
              <Text className={styles.panel_text}>
                报修时间: {this.state.CAPPLY_DATE}
              </Text>
              <Text className={styles.panel_text}>
                报修人员：{this.state.CUSER_CREATED_NAME}
              </Text>
              <Text className={styles.panel_text}>
                报修车间：{this.state.CSTATION_NAME}
              </Text>
              <Text className={styles.panel_text}>
                维修单号：{this.state.CREPAIR_CODE_JOIN}
              </Text>
              <Text className={styles.panel_text}>
                报修设备：{this.state.CEQUIPMENT_NAME}
              </Text>
              <Text className={styles.panel_text}>
                设备子节点：{this.state.CWC_CHILDREN.CWC_NAME}
              </Text>
              <Text className={styles.panel_text}>
                {/* 设备类型：{this.state.CERROR_NAME} */}
                设备类型：{this.state.REPAIR_TYPE}
              </Text>
              <Text className={styles.panel_text}>
                是否紧急：{this.state.CIS_URGENT}
              </Text>
              <Text className={styles.panel_text}>
                设备状态：
                {this.state.CCLOSE_ISCLOSE == "Y" ? (
                  <span style={{ marginBottom: 10, marginLeft: 10 }}>{`停机[${
                    this.state.CSTOP_REASON == 1
                      ? "设备故障"
                      : this.state.CSTOP_REASON == 2
                      ? "影响品质"
                      : ""
                  }]`}</span>
                ) : (
                  <span style={{ marginBottom: 10, marginLeft: 10 }}>
                    {"未停机"}
                  </span>
                )}
              </Text>
              <Text className={styles.panel_text}>
                是否影响生产：{this.state.CIS_PRODUCT}
              </Text>
              <View
                style={{
                  display: "flex",
                  flexDirection: "column",
                  marginBottom: "10px",
                  padding: "0px 10px 0px 10px",
                }}
              >
                处理进度：
                <Steps size="small" current={this.state.currentStep}>
                  <Step title={<Text style={{ fontSize: 10 }}>新建</Text>} />
                  <Step title={<Text style={{ fontSize: 10 }}>派工</Text>} />
                  <Step title={<Text style={{ fontSize: 10 }}>开始</Text>} />
                  <Step title={<Text style={{ fontSize: 10 }}>暂停</Text>} />
                  <Step title={<Text style={{ fontSize: 10 }}>完成</Text>} />
                  <Step title={<Text style={{ fontSize: 10 }}>关闭</Text>} />
                </Steps>
              </View>
              <Text className={styles.panel_text}>
                报修备注：{this.state.CREMARK}
              </Text>
              <Text style={{ marginLeft: 10 }}>报修图片：</Text>
              <View style={{ marginBottom: "10px", marginLeft: "10px" }}>
                {this.state.bx_images
                  ? this.state.bx_images.map((image, index) => {
                      return (
                        <Image
                          style={{ padding: 3 }}
                          key={index}
                          width={80}
                          height={80}
                          src={id + image.CIMAGE_PATH}
                        />
                      );
                    })
                  : null}
              </View>
              {/* <Text className={styles.panel_text}>
                派工时间: {this.state.CASSIGNMENT_DATE}
              </Text> */}
            </View>
          </Accordion.Panel>

          <Accordion.Panel
            header={
              <Text className={styles.panel_title}>
                维修信息-
                <span style={{ color: "red" }}>{this.state.CSTATUS_NAME}</span>
              </Text>
            }
            key="3"
          >
            <View style={{ display: "flex", flexDirection: "column" }}>
              {/* <View className={styles.panel_view1}>
                故障类别:
                <Select
                  style={{ width: "75%", marginLeft: "10px" }}
                  value={this.state.CERROR_NAME}
                  placeholder="请选择故障类别"
                  onChange={(value, option) => {
                    this.setState({
                      CERROR_ID: value,
                      CERROR_NAME:option.CERROR_NAME,
                    });
                  }}
                >
                  {this.state.district?this.state.district.map((item, index) => {
                    return (
                      <Select.Option
                        key={item.value + index}
                        value={item.value}
                      >
                        {item.text}
                      </Select.Option>
                    );
                  }):null}
                </Select>
              </View> */}
              <View className={styles.panel_view1} style={{ height: "40px" }}>
                请选择：
                <Radio.Group
                  onChange={this.onRadioChange}
                  value={this.state.value}
                >
                  <Radio
                    disabled={this.state.startDisabled}
                    value="EAM_REPAIR_STATUS_REPAIR"
                  >
                    开始
                  </Radio>

                  <Radio
                    disabled={this.state.WAITINGDisabled}
                    checked={this.state.iswaitState}
                    value="EAM_REPAIR_STATUS_WAITING"
                    onChange={this.onWaitingChange}
                  >
                    待料
                  </Radio>

                  <Radio
                    disabled={this.state.finshDisabled}
                    value="EAM_REPAIR_STATUS_COMPLETE"
                  >
                    完成
                  </Radio>
                </Radio.Group>
              </View>
              {/* <View className={styles.panel_view1} style={{ height: '40px', }}>
                设备状态：
                <div style={{ width: '75%', }}>
                  <Radio.Group
                    onChange={this.onRadioChange2}
                    value={this.state.CREPAIR_TYPE}
                  >
                    <Radio  value="保养">保养</Radio>
                    <Radio  value="停机">停机</Radio>
                    <Radio  value="未停机">未停机</Radio>
                    <Radio  value="供应商">供应商</Radio>
                  </Radio.Group>
                </div>
              </View>
              <View className={styles.panel_view1} style={{ height: '40px', }}>
                审核：
                <Radio.Group
                  onChange={this.onRadioChange1}
                  value={this.state.CAUDIT_DEPARTMNT}
                >
                  <Radio  value="品质">品质审核</Radio>
                  <Radio  value="工艺">工艺审核</Radio>
                </Radio.Group>
              </View> */}

              <View className={styles.panel_view1}>
                故障原因:
                <TextArea
                  onChange={(event) => {
                    this.setState({ CCAUSE: event.target.value });
                  }}
                  rows={2}
                  value={this.state.CCAUSE}
                  style={{ marginLeft: "10px", width: "75%" }}
                ></TextArea>
              </View>
              <View
                className={styles.panel_view1}
                style={{ marginTop: "10px" }}
              >
                解决办法:
                <TextArea
                  onChange={(event) => {
                    this.setState({ CREPAIR_DESC: event.target.value });
                  }}
                  rows={2}
                  value={this.state.CREPAIR_DESC}
                  style={{ marginLeft: "10px", width: "75%" }}
                ></TextArea>
              </View>

              <View
                className={styles.panel_view2}
                style={{ marginTop: "10px" }}
              >
                维修备注:
                <TextArea
                  onChange={(e) => this.onChangeTextArea(e)}
                  rows={2}
                  value={this.state.REPAIR_REMARK}
                  style={{ marginLeft: "10px", width: "75%" }}
                ></TextArea>
              </View>
              <View className={styles.panel_view3}>
                维修照片:
                {this.state.wx_images1
                  ? this.state.wx_images1.map((image, index) => {
                      return (
                        <Image
                          style={{ padding: 3 }}
                          key={index}
                          width={60}
                          height={60}
                          src={id + image.CIMAGE_PATH}
                        />
                      );
                    })
                  : null}
                <ImagePicker
                  style={{
                    height: "60px",
                    width: "180px",
                  }}
                  files={this.state.wx_images}
                  onChange={this.onChange}
                  onImageClick={(index, fs) => console.log(index, fs)}
                  selectable={this.state.wx_images.length < 7}
                  multiple={this.state.multiple}
                />
              </View>
            </View>
          </Accordion.Panel>
          <Accordion.Panel
            header={<Text className={styles.panel_title}>料件耗用</Text>}
            key="4"
          >
            <Table
              size="small"
              dataSource={this.state.data}
              columns={this.state.columns}
              pagination={false}
              scroll={{ y: 240 }}
            />
          </Accordion.Panel>
        </Accordion>
        <div
          style={{
            display: "flex",
            width: "100%",
            padding: 10,
            flexDirection: "row-reverse",
          }}
        >
          <div
            style={{
              display: "flex",
              width: "100%",
              flexDirection: "row-reverse",
            }}
          >
            <Button
              // style={{ width: "25%" }}
              type={"primary"}
              onClick={() => this.showAlert()}
            >
              提交
            </Button>
            {/* <Button
              style={{ marginRight: 10 }}
              onClick={this.clear}
            >
              取消
            </Button> */}
          </div>
          {/* <Dropdown overlay={menu}>
              <Space>
                更多
                <Dropdown.Button
                menu={{
                  items:this.state.items,
                  // onClick: onMenuClick,
                }}
              >
              </Dropdown.Button>
              </Space>
          </Dropdown> */}
          <Button
            style={{ marginRight: 10 }}
            type={"danger"}
            onClick={this.reassign}
          >
            重新指派
          </Button>
          <Button
            type={"danger"}
            style={{ marginRight: 10 }}
            onClick={this.handover}
          >
            退回交接
          </Button>
          {/* <Button
            type={"danger"}
            style={{ marginRight: 10 }}
            onClick={this.reject}
          >
            驳回
          </Button> */}
          {/* <Dropdown overlay={menu}>
              <Space>
              <Button
              type={"primary"}
            >
              更多
              <DownOutlined />
            </Button>
              </Space>
          </Dropdown> */}
        </div>
      </div>
    );
  }

  onRadioChange = (e) => {
    let value = e.target.value;

    this.setState({ value: value });
  };
  onRadioChange1 = (e) => {
    let value = e.target.value;

    this.setState({ CAUDIT_DEPARTMNT: value });
  };
  onRadioChange2 = (e) => {
    let value = e.target.value;
    this.setState({ CREPAIR_TYPE: value });
  };
}
const Detail1 = createForm()(Detail);
export default connect(function(arg) {
  return { ...arg };
})(Detail1);
