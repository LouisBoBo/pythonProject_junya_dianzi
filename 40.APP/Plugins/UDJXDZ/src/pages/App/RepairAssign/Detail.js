import Inherit from "../Inherit";
import { connect } from "dva";
import { createForm } from "rc-form";
import React from "react";
import styles from "./Detail.less";
import scanurl from "../../../assets/img/scan.png";
import { Select, Button, Steps, Input, Image, Spin, message } from "antd";
import { View, Text, Toast, Accordion, Modal } from "antd-mobile";
const Alert = Modal.alert;
const { Step } = Steps;
import * as DetailService from "../../../services/RepairAssign";
import moment from "moment";
import * as Utils from "../../../utils/util";
const { TextArea } = Input;

let id = "http://111.75.242.249:6682/";
class DetailForm extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      loading: false,
      visible: false,
      item: undefined, //指派人员选择项
      district: [], //指派人员数据存储
      CAPPLY_DATE: "", //报修时间
      CUSER_CREATED_NAME: "", //报修人员
      CREPAIR_CODE_JOIN: "", //维修单号
      CEQUIPMENT_NAME: "", //报修设备
      //CWORKSHOP_NAME: "",//设备位置
      CERROR_NAME: "", //设备类型
      CIS_URGENT: "", //是否停产
      CIS_PRODUCT: "", //是否影响生产
      CCLOSE_ISCLOSE: "", //是否影响生产
      CSTATUS: "", //处理进度
      CREMARK: "", //报修备注
      CREPAIR_TYPE: "", //报修备注
      REPAIR_TYPE: "", //报修备注
      CREPAIR_MAN: [],
      activeKeys: ["0"],
      currentStep: 0,
      images: [],
      CAPPLY_MAN: "",
      overrule: "",
      CPROCESS_NAME: "",
      CEQUIPMENT_CODE: "",
      spining: true, //控制Spin是否旋转
      display: "flex", //控制Spin容器显示
      tip: "加载中,请稍后...",
      CIDS: "",
      show: true, //控制搜索框显示
      CWC_CHILDREN: "", //设备子节点
    };
  }

  LoadDropData = () => {
    this.setState({ spining: true, display: "flex" });
    DetailService.getAssignList().then((result) => {
      console.log("getAssignList-", result);
      if (result && result.data) {
        let datas = result.data || [];
        let data = [];
        datas.map((d) => {
          data.push({
            text: d.CDISPLAY_NAME,
            value: d.CUSER_NAME,
          });
        });
        this.setState({
          district: data,
        });
      }
    });
  };
  onChangeTextArea = (e) => {
    this.setState({ overrule: e.target.value });
  };
  onChangeSelect = (e) => {
    this.setState({ CREPAIR_TYPE: e });
  };
  GetDetailData = () => {
    //var cid = localStorage.getItem("CID")  //cdi
    // var CAPPLY_MAN= localStorage.getItem("CAPPLY_MAN")   //保修人员
    // var CWC_NO= localStorage.getItem("CWC_NO")   //设备名称
    // var CWC_ID =localStorage.getItem("CWC_ID")    //设备ID
    // var CERROR_ID = localStorage.getItem("CERROR_ID")  //故障ID
    // var CERROR_NAME =localStorage.getItem("CERROR_NAME")  //设备类型
    // var CIS_URGENT =localStorage.getItem("CIS_URGENT")  //是否紧急
    // var CSTATUS =localStorage.getItem("CSTATUS")  //处理状态
    // var CREMARK =localStorage.getItem("CREMARK")  //备注
    // var ImageList= localStorage.getItem("ImageList")  //图片
    // var CAPPLY_DATE= localStorage.getItem("CAPPLY_DATE")  //报修时间
    // var CWC_NAME= localStorage.getItem("CWC_NAME")  //报修工序

    let record3 = JSON.parse(localStorage.getItem("record3"));
    let currentStep = 0;
    switch (record3.CSTATUS) {
      case "EAM_REPAIR_STATUS_NEW":
        currentStep = 1;
        break;
      case "EAM_REPAIR_STATUS_ASSIGNMENT":
        currentStep = 2;
        break;
      case "EAM_REPAIR_STATUS_REPAIR":
        currentStep = 3;
        break;
      case "EAM_REPAIR_STATUS_COMPLETE":
        currentStep = 4;
        break;
      case "EAM_REPAIR_STATUS_CLOSE":
        currentStep = 5;
        break;
    }
    this.setState({ spining: false, display: "none" });
    this.setState({
      CUSER_CREATED_NAME: record3.CAPPLY_MAN_NAME,
      CREPAIR_CODE_JOIN: record3.CREPAIR_CODE_JOIN,
      CAPPLY_DATE: moment(record3.CAPPLY_DATE).format("YYYY-MM-DD HH:mm"),
      CEQUIPMENT_NAME: record3.CWC_NAME,
      CERROR_NAME: record3.CERROR_NAME,
      CIS_URGENT: record3.CIS_URGENT == "Y" ? "是" : "否",
      // CCLOSE_ISCLOSE:record3.CCLOSE_ISCLOSE== "Y" ? "是" : "否",
      CIS_PRODUCT: record3.CIS_PRODUCT == "Y" ? "是" : "否",
      CSTATUS: record3.CSTATUS,
      currentStep,
      CPROCESS_NAME: record3.CWC_NAME,
      CREMARK: record3.CERROR_DESC,
      CWC_CHILDREN: record3.CWC_Children,
      CIDS: record3.CID,
      images: record3.ImageList, //? ImageList.filter(item => item.CIMAGE_TYPE == 1):null,
    });
    //this.BindData(0, CDARA);
    // Promise.all([DetailService.GetDetail(CID)]).then((content) => {
    //   this.setState({ spining: false, display: 'none' });
    //   console.log("GetDetail=", content[0].data.CAPPLY_MAN);
    //   if (content && content[0].data) {
    //     this.setState({CAPPLY_MAN:content[0].data.CAPPLY_MAN,
    //       CEQUIPMENT_CODE:content[0].data.CEQUIPMENT_CODE})
    //     this.BindData(0, content[0].data);
    //   }
    // });
  };

  // BindData = (type = 0, obj) => {
  //   this.setState({
  //     CAPPLY_DATE: moment(obj.CAPPLY_DATE).format("YYYY-MM-DD HH:mm"),
  //     CUSER_CREATED_NAME: obj.CAPPLY_MAN,
  //     CPROCESS_NAME:obj.CWC_NAME,
  //     CEQUIPMENT_NAME: obj.CWC_NO,
  //     //CWORKSHOP_NAME: obj.CWORKSHOP_NAME,
  //     CERROR_NAME: obj.CERROR_NAME,
  //     CIS_URGENT: obj.CIS_URGENT == "Y" ? "是" : "否",
  //     CSTATUS: status,
  //     CREMARK: obj.CREMARK,
  //     images: obj.ImageList?obj.ImageList.filter(item => item.CIMAGE_TYPE == 1):[],
  //     currentStep
  //   });
  // };

  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    this.LoadDropData();
    this.GetDetailData();
    // this.GetRoleAllUser();
  };

  componentDidMount() {
    this.initUser(this);
    //PC端调试
    if (process.env.NODE_ENV == "development") {
      this.LoadDropData();
      this.GetDetailData();
      // this.GetRoleAllUser();
    }

    // this.LoadDropData();
    //   this.GetDetailData();
  }

  submitShowAlert = () => {
    if (!this.state.item) {
      Toast.info("请选择指派人员");
      return;
    }
    // Alert('选择设备状态',
    //     <div>
    //         <Select
    //           style={{ width: "80%",textAlign:'center' }}
    //           placeholder='请选择设备状态'
    //           onChange={(value, option) => this.onChangeSelect(value)}
    //         >
    //           <Select.Option  value='保养'>保养</Select.Option>
    //           <Select.Option  value='停机'>停机</Select.Option>
    //           <Select.Option  value='未停机'>未停机</Select.Option>
    //           <Select.Option  value='供应商'>供应商</Select.Option>
    //         </Select>
    //     </div>,
    //     [
    //         {text: '取消',onPress:()=>{
    //             this.setState({CREPAIR_TYPE: ''},)
    //         }},
    //         {text: '确定',onPress:()=>{
    //           if(this.state.CREPAIR_TYPE == '') {
    //               message.error('请选择设备状态')
    //               return
    //           }

    //         }},
    //     ]
    // )
    let res = this.state.CREPAIR_MAN.children;
    Alert("指派确认提示", `确定将维修单指派给${res}吗?`, [
      { text: "取消" },
      { text: "确认", onPress: () => this.commit() },
    ]);
  };
  GetRoleAllUser = () => {
    DetailService.GetRoleAllUser({ CID: 197931650105414 }).then((res) => {
      if (res.Success) {
        console.log("res", res.data);
        res.data.map((item) => {
          if (item.CDISPLAY_NAME == this.UserName) {
            this.setState({
              show: true,
            });
          }
        });
      } else {
        Toast.info("获取权限失败");
      }
    });
  };

  closeShowAlert = () => {
    Alert("关闭确认提示", "确定将该指派单关闭吗?", [
      { text: "取消" },
      { text: "确认", onPress: () => this.close() },
    ]);
  };
  close = () => {
    let formdata = {
      CID: this.state.CIDS,
      CSTATUS: "EAM_REPAIR_STATUS_CLOSE",
    };
    DetailService.UpdateTask(formdata).then((result) => {
      if (result.data && result.data.Success) Toast.info("关闭成功!", 1);
      //返回上一页
      setTimeout(() => {
        if (process.env.NODE_ENV == "development") {
          this.RedirectTo("/App/RepairAssign");
        } else {
          this.goBack();
        }
        this.refrehFront();
      }, 1000);
    });
  };
  overruleShowAlert = () => {
    Alert(
      "请输入驳回原因",
      <div>
        <TextArea
          onChange={(e) => this.onChangeTextArea(e)}
          rows={4}
        ></TextArea>
      </div>,
      [{ text: "取消" }, { text: "确认", onPress: () => this.overrule() }]
    );
  };
  overrule = () => {
    console.log("this.state.CAPPLY_MAN", this.state.CAPPLY_MAN);

    let formdata = {
      CID: this.state.CIDS,
      CSTATUS: "EAM_REPAIR_STATUS_REJECT",
      CREMARK: this.state.overrule,
      CUSER_MODIFIED: this.UserName,
    };
    // DetailService.UpdateTask(formdata).then(result => {
    //   if (result.data && result.data.Success) {
    //     let formdata1 = {
    //       CDOCUMENT_ID: localStorage.getItem("CID"),
    //       CREMARK: this.state.overrule,
    //       CUSER_CREATED: this.UserName
    //     };
    DetailService.Add(formdata).then((result) => {
      console.log("驳回", result);
      if (result.Success) {
        //this.sendMessage1();
        Toast.info("驳回功能已取消请更新APP版本!");
        // Toast.info("驳回成功!", 1);
      } else {
        Toast.info("驳回功能已取消请更新APP版本!");
      }
      setTimeout(() => {
        if (process.env.NODE_ENV == "development") {
          this.RedirectTo("/App/RepairAssign");
        } else {
          this.goBack();
        }
        this.refrehFront();
      }, 1000);
      //返回上一页
    });
    //   }

    // })
  };
  //接收用户数据
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    this.UserName = data[1];
    this.UserCode = data[0];
  };

  commit = () => {
    // let cid1 = localStorage.getItem("CID");
    // console.log('cid1:', cid1);
    let name1 = this.state.item;
    let data = [
      {
        CODE: this.state.CREPAIR_MAN.value,
        NAME: this.state.CREPAIR_MAN.children,
      },
    ];
    let formdata = {
      CID: this.state.CIDS,
      CSTATUS: "EAM_REPAIR_STATUS_ASSIGNMENT",
      CASSIGNMENT_MAN: this.UserCode,
      CREPAIR_TYPE: this.state.CREPAIR_TYPE,
      CREPAIR_MAN_PRE_LIST: data,
    };
    DetailService.Add(formdata).then((result) => {
      console.log("--addresult--", result);
      if (result.Success) {
        Toast.info("指派成功");
        //返回上一页
        setTimeout(() => {
          if (process.env.NODE_ENV == "development") {
            console.log(this.RedirectTo);
            this.RedirectTo("/App/RepairAssign");
          } else {
            this.goBack();
          }
          this.refrehFront();
        }, 1000);
        //推送消息
        //this.sendMessage();
      }
    });
  };

  //推送消息0

  sendMessage() {
    DetailService.GetDataBySp1(
      "SP_EAM_MAINTAIN_APP_API",
      "NAME",
      "CN:" + this.state.CEQUIPMENT_CODE
    ).then((result) => {
      let summary = `设备维修通知\n`;
      let res = this.state.CREPAIR_MAN.map((item) => item.children).join(",");

      summary += `${this.state.CAPPLY_DATE}  ${res}\n`;
      summary += `报修工序:${this.state.CPROCESS_NAME}\n`;
      summary += `报修设备:${this.state.CEQUIPMENT_NAME}\n`;
      summary += `报修故障:${this.state.CERROR_NAME}\n`;
      //summary += `报修位置:${this.state.CWORKSHOP_NAME}`;
      let pushAccounts = [this.state.item];
      for (let i = 0; i < result.data.length; i++) {
        pushAccounts.push(result.data[i].CUSER_NAME);
      }
      pushAccounts.forEach((name) => {
        let message = {
          CBEHAVIOR_PATH: "http:/App/RepairWorkBench",
          CDATETIME_CREATED: moment().format("YYYY-MM-DD HH:mm:ss"),
          CID: Utils.GetGuid(),
          CMODULE_NAME: "维修工作台",
          CMSG_CONTENT: "设备维修通知",
          CMSG_NO: Utils.GetGuid(),
          CMSG_SUMMARY: summary,
          CMSG_TITLE: "设备维修通知",
          CMSG_TYPE_ID: "0FE9C64C-8719-4715-9700-0D7601FA2E6F",
          CPARAMS: null,
          CSEND_TYPE: "APP",
          CSEND_USER: name,
          CUSER_CREATED: this.UserName,
        };

        DetailService.MSG(message);

        //   this.PushMessage(message);
        //企业微信推送消息
        this.PushWXMessage(name, summary);
      });
    });
  }
  sendMessage1() {
    DetailService.GetDataBySp1(
      "SP_EAM_MAINTAIN_APP_API",
      "NAME_BY_CODE",
      "UN:" + this.state.CEQUIPMENT_CODE
    ).then((result) => {
      DetailService.GetDataBySp1(
        "SP_EAM_MAINTAIN_APP_API",
        "GET_USERNAME",
        "UN:" + this.UserName
      ).then((result1) => {
        let time = moment().format("YYYY-MM-DD HH:mm:ss");
        let summary = `报修驳回通知\n`;
        summary += `${time} ${result1.data[0].CDISPLAY_NAME}\n`;
        summary += `报修设备:${this.state.CEQUIPMENT_NAME}\n`;
        summary += `驳回原因:${this.state.overrule}`;
        let pushAccounts = [];
        pushAccounts.push(this.state.CAPPLY_MAN);
        for (let i = 0; i < result.data.length; i++) {
          pushAccounts.push(result.data[i].CUSER_NAME);
        }
        console.log(pushAccounts);
        pushAccounts.forEach((name) => {
          let message = {
            CBEHAVIOR_PATH: "",
            CDATETIME_CREATED: time,
            CID: Utils.GetGuid(),
            CMODULE_NAME: "维修驳回",
            CMSG_CONTENT: "报修驳回通知",
            CMSG_NO: Utils.GetGuid(),
            CMSG_SUMMARY: summary,
            CMSG_TITLE: "报修驳回通知",
            CMSG_TYPE_ID: "4559544a-bb8b-4527-8a1a-8b818d46ca9b",
            CPARAMS: null,
            CSEND_TYPE: "APP",
            CSEND_USER: name,
            CUSER_CREATED: this.UserName,
          };
          this.PushMessage(message);
          //企业微信推送消息
          this.PushWXMessage(name, summary);
        });
      });
    });
  }
  cancel = () => {
    if (process.env.NODE_ENV == "development") {
      this.RedirectTo("/App/RepairAssign");
    } else {
      this.goBack();
    }
  };

  render() {
    return (
      <div className={styles.container}>
        {/* <div className={styles.input}>
          <span className={styles.title}>扫描设备:</span>
          <Input
            id='equipmentCode'
            allowClear={true}
            ref={ref => (this.input = ref)}
            value={this.state.CEQUIPMENT_CODE}
            style={{
              width: "80%",
            }}
            placeholder="请扫描设备二维码"
            onChange={(e) => this.setState({ CEQUIPMENT_CODE: e.target.value })}
            onPressEnter={(e) => {
              let code = e.target.value;
              this.setState({ CEQUIPMENT_CODE: code });
            }}
            onFocus={() => {
              this.StopKeyBoard('equipmentCode');
            }}
            suffix={
              <img
                src={scanurl}
                width="25"
                height="25"
                onClick={() => {
                  this.Scan();
                }}
              />
            }
          />
        </div> */}

        <div className={styles.input}>
          <span className={styles.title}>指派人员：</span>
          <Select
            showSearch
            optionFilterProp="children"
            style={{ width: "80%" }}
            // mode="multiple"
            value={this.state.item}
            placeholder="请选择指派人员"
            onChange={(value, option) => {
              this.setState({ item: value, CREPAIR_MAN: option });
              console.log(value, option);
            }}
            filterOption={(input, option) =>
              option.children.indexOf(input) >= 0
            }
          >
            {this.state.district.map((item, index) => {
              return (
                <Select.Option key={item.value + index} value={item.value}>
                  {item.text}
                </Select.Option>
              );
            })}
          </Select>
        </div>
        <Accordion
          activeKey={this.state.activeKeys}
          onChange={(key) => {
            this.setState({ activeKeys: key });
          }}
        >
          <Accordion.Panel
            header={<Text className={styles.panel_title}>设备报修信息</Text>}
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
                维修单号{this.state.CREPAIR_CODE_JOIN}
              </Text>
              <Text className={styles.panel_text}>
                报修设备：{this.state.CEQUIPMENT_NAME}
              </Text>
              {/* <Text className={styles.panel_text}>
                设备位置：{this.state.CWORKSHOP_NAME}
              </Text> */}
              <Text className={styles.panel_text}>
                设备子节点：{this.state.CWC_CHILDREN.CWC_NAME}
              </Text>
              <Text className={styles.panel_text}>
                {/* 设备类型：{this.state.CERROR_NAME} */}
                设备类型：{this.state.REPAIR_TYPE}
              </Text>
              {/* <Text className={styles.panel_text}>
                是否紧急：{this.state.CIS_URGENT}
              </Text> */}
              {/* <Text className={styles.panel_text}>
                维修状态：{this.state.CCLOSE_ISCLOSE}
              </Text> */}

              <Text className={styles.panel_text}>
                是否影响生产：{this.state.CIS_PRODUCT}
              </Text>

              <View
                style={{
                  display: "flex",
                  marginLeft: 10,
                  marginBottom: 10,
                  flexDirection: "column",
                }}
              >
                处理进度:
                <Steps
                  current={this.state.currentStep}
                  size="small"
                  style={{ display: "flex", flexDirection: "row" }}
                >
                  <Step title="1" description="新建" />
                  <Step title="2" description="派工" />
                  <Step title="3" description="开始" />
                  <Step title="4" description="完成" />
                  <Step title="" description="关闭" />
                </Steps>
              </View>
              <Text className={styles.panel_text}>
                报修备注：{this.state.CREMARK}
              </Text>

              <Text style={{ marginLeft: 10 }}> 报修图片:</Text>
              <View
                style={{
                  display: "flex",
                  marginBottom: "10px",
                  marginLeft: "10px",
                }}
              >
                {this.state.images
                  ? this.state.images.map((image, index) => {
                      return (
                        <Image
                          style={{ padding: 3 }}
                          key={index}
                          width={80}
                          height={80}
                          src={id + image.CIMAGE_PATH}
                          //   src={
                          //     id.substring(0, id.length - 3) + image.CIMAGE_PATH
                          //   }
                        />
                      );
                    })
                  : ""}
              </View>
            </View>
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
          {this.state.show ? (
            <Button
              style={{ width: "25%" }}
              type={"primary"}
              disabled={!this.state.show}
              onClick={this.submitShowAlert}
            >
              提交
            </Button>
          ) : (
            ""
          )}
          {/* {this.state.show ? (
            <Button
              style={{ width: "25%", marginRight: 10 }}
              danger={true}
              disabled={!this.state.show}
              onClick={this.overruleShowAlert}
            >
              驳回
            </Button>
          ) : (
            ""
          )} */}

          <Button
            style={{ width: "25%", marginRight: 10 }}
            onClick={this.cancel}
          >
            返回
          </Button>
        </div>
        <div
          style={{
            display: this.state.display,
            position: "absolute",
            width: "100%",
            height: "100%",
            justifyContent: "center",
            alignItems: "center",
          }}
        >
          <Spin spinning={this.state.spining} tip={this.state.tip} />
        </div>
      </div>
    );
  }
}
const Detail = createForm()(DetailForm);
export default connect(function(arg) {
  return { ...arg };
})(Detail);
