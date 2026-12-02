import React from "react";
import Inherit from "../Inherit";
import { connect } from "dva";
import { createForm } from "rc-form";
import styles from "./index.less";
import { Button, Steps, Image, Table, Spin,Rate,Input,Radio } from "antd";
import { View, Card, Toast, Modal, Accordion, Text } from "antd-mobile";
import * as RepairCloseService from "../../../services/RepairClose";
import moment from "moment";
import { Tabs } from "antd";
const { TabPane } = Tabs;
const { Step } = Steps;
const dateFormat = "YYYY-MM-DD HH:mm:ss";

const Alert = Modal.alert;
const { TextArea } = Input;

//APP壳回调UMI页面方法
window.PressRight = () => {
  if (window.callback != undefined) {
    window.callback.PressRight();
  }
};

let id=''
class Detail extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      CID: "",
      CAPPLY_DATE: "", //报修时间
      CUSER_CREATED_NAME: "", //报修人员
      CEQUIPMENT_NAME: "", //报修设备
      CREPAIR_CODE_JOIN: "", //报修设备
      CWC_CHILDREN: "", //报修设备
      CWORKSHOP_NAME: "", //设备位置
      CCONFIRM_RESULT: "1", //维修确认
      CERROR_NAME: "", //设备类型
      CIS_URGENT: "", //是否紧急
      CREPAIR_TYPE: "", //是否紧急
      REPAIR_TYPE: "", //是否紧急
      CAUDIT_DEPARTMNT: "", //审核
      CIS_PRODUCT:'',
      currentStep: "", //处理进度
      CASSIGNMENT_MAN_NAME:'',
      CREMARK: "", //报修备注
      CREPAIR_MAN_PRE_NAME:'', //指派人员
      BX_IMAGE: [], //报修图片
      WX_IMAGE: [], //维修图片
      CASSIGNMENT_DATE: "", //派工时间
      CREPAIR_MAN_NAME: "", //维修人员
      CCAUSE: "", //故障原因
      CREPAIR_DESC: "", //解决办法 
      CSTART_REPAIR_TIME: "", //维修开始时间
      CEND_REPAIR_TIME: "", //维修结束时间
      REPAIR_LOG_LIST: [], //维修日志
      activeKeys: ["0", "1", "2", "3"],
      haoshi: "",
      spinning: true, //控制是否旋转
      display:'flex',
      tip:"加载中,请稍后...",
      REMARK_CLOSE:"",
      value:0,
      ASSING_LOG_LIST:[],   //指派记录
      CREPAIR_MAN_NAME1:'', 
      CREMARK1:'',//维修备注
      columns: [
        {
          title: "名称",
          align: "center",
          width: "150px",
          dataIndex: "CMATERIAL_NAME",
        },
        {
          title: "规格",
          align: "center",
          width: "80px",
          dataIndex: "CMATERIAL_SPEC",
        },
        {
          title: "数量",
          align: "center",
          width: "80px",
          dataIndex: "CQTY",
        },
      ],
      data:[],
    };
  }

  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    // this.getData();
    this.BindData();
  };
  ReceiveParams(params) {
    // let obj = JSON.parse(JSON.stringify(params));
    // if (obj) {
    //   this.setState({ CID: obj.CID }, () => {
    //     this.getDataNew(obj.CID)
    //   })
    // }
  }
  componentDidMount() {
    this.initUser(this);
    //导航栏右侧显示的按钮文字 点击事件方法名
    // this.ShowRightText("历史记录", "PressRight");

    this.BindData();
  }
  PressRight() {
    //跳转的页面显示标题  页面路径
    this.goToSecondPage("企业详情", "/App/Enterprise/Detail");
  }
  // getData = () => {
  //   let record = JSON.parse(localStorage.getItem("record"));
  //   this.setState({ spinning: true,display:'flex' }); //网络请求前设置成true
  //   // Promise.all([RepairCloseService.GetDetail(record.CID)]).then((result) => {
  //   //   //网络请求前设置false
  //   //   this.setState({ spinning: false,display:'none' });
  //   //   if (result && result[0].data) {
  //   //     console.log("Detail=", result[0].data);
  //   //     this.BindData(0, result[0].data);
  //   //   }
  //   // });
  // };
  // getDataNew = (cid) => {
  //   this.setState({ spinning: true,display:'flex' }); //网络请求前设置成true
  //   // Promise.all([RepairCloseService.GetDetail(cid)]).then((result) => {
  //   //   //网络请求前设置false
  //   //   this.setState({ spinning: false,display:'none' });
  //   //   if (result && result[0].data) {
  //   //     console.log("Detail=", result[0].data);
  //   //     this.BindData(0, result[0].data);
  //   //   }
  //   // });
  // };
  BindData = () => {
    this.setState({ spinning: false,display:'none' });
    let record = JSON.parse(localStorage.getItem("record"));
    console.log('数据',record);
    let currentStep = "";
    switch (record.CSTATUS) {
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
      case "EAM_REPAIR_STATUS_CANCEL":
        currentStep = 6;
        break;
    }

    this.setState({
      CID: record.CID,
      CAPPLY_DATE: moment(record.CAPPLY_DATE).format(dateFormat),
      CUSER_CREATED_NAME: record.CAPPLY_MAN_NAME,
      CEQUIPMENT_NAME: record.CWC_NAME,
      CWC_CHILDREN: record.CWC_Children,
      //CWORKSHOP_NAME: record.CWORKSHOP_NAME,
      CERROR_NAME: record.CERROR_NAME,
      CIS_URGENT: record.CIS_URGENT == "Y" ? "是" : "否",
      CREPAIR_TYPE: record.CREPAIR_TYPE,
      REPAIR_TYPE: record.REPAIR_TYPE,
      CIS_PRODUCT: record.CIS_PRODUCT == "Y" ? "是" : "否",
      CAUDIT_DEPARTMNT: record.CAUDIT_DEPARTMNT,
      CREPAIR_CODE_JOIN: record.CREPAIR_CODE_JOIN,
      CREMARK: record.CERROR_DESC,
      CREPAIR_MAN_PRE_NAME:record.CREPAIR_MAN_PRE_NAME,
      CASSIGNMENT_MAN_NAME:record.CASSIGNMENT_MAN_NAME,
      CASSIGNMENT_DATE:record.CASSIGNMENT_DATE,  //派工日期
      CREPAIR_MAN_NAME: record.CREPAIR_MAN_NAME,
      CCAUSE:record.CCAUSE, //故障原因
      CREPAIR_DESC:record.CREPAIR_DESC, //解决办法 
      CSTART_REPAIR_TIME: moment(record.CSTART_REPAIR_DATE).format(dateFormat),
      CEND_REPAIR_TIME: moment(record.CEND_REPAIR_DATE).format(dateFormat),
      haoshi:
        moment(record.CEND_REPAIR_DATE).diff(moment(record.CSTART_REPAIR_DATE)) /
        1000 /
        60 /
        60, //耗时
      currentStep,
      BX_IMAGE: record.ImageList? record.ImageList.filter((item) => item.CTYPE == 1):null,
      WX_IMAGE: record.ImageList?.filter((item) => item.CTYPE == 2),
      REPAIR_LOG_LIST: record.REPAIR_LOG_LIST,
      ASSING_LOG_LIST:record.ASSING_LOG_LIST,
      CREPAIR_MAN_NAME1:record.CREPAIR_MAN_NAME,
      CREMARK1: record.CREPAIR_DESC,//维修备注
      data:record.MaterialList

    });
  };

  close = () => {
   
    let a = {
      CID: this.state.CID,
      //CSTATUS: "REPAIR_DOCUMENT_STATUS_CLOSE",
      CCLOSE_MAN:this.UserName,
      // CLOSE_LIST:
      // [{
        CSCORE:this.state.value,   //评价分数
        CREMARK:this.state.REMARK_CLOSE,   //评价备注
        CCONFIRM_RESULT:this.state.CCONFIRM_RESULT   //评价情况
      // }]
    };
    Alert("确认弹窗", "您确认关闭数据吗？", [
      { text: "否" },
      {
        text: "是",
        onPress: () => {
          this.ok(a);
        },
      },
    ]);
  };

  ok(a) {
    RepairCloseService.UpdateTask(a).then((result) => {
      console.log('返回',result);
      if (result.Success) Toast.info("关闭成功!", 1);
      //返回上一页
      setTimeout(() => {
        if (process.env.NODE_ENV == 'development') {
           this.RedirectTo("/App/RepairClose");
         } else {
           this.goBack();
         }
        this.refrehFront();
      }, 1000);
    });
  }
  calculateDuration = (date1, date2) =>  {
    const startDate = moment(date1, 'YYYY-MM-DD HH:mm:ss');
    const endDate = moment(date2, 'YYYY-MM-DD HH:mm:ss');
  
    const diffYears = endDate.diff(startDate, 'years');
    const diffMonths = endDate.diff(startDate, 'months');
    const diffDays = endDate.diff(startDate, 'days');
    const diffHours = endDate.diff(startDate, 'hours');
    const diffMinutes = endDate.diff(startDate, 'minutes');
    const diffSeconds = endDate.diff(startDate, 'seconds');
  
    let years = 0;
    let months = 0;
    let days = 0;
    let hours = 0;
    let minutes = 0;
    let seconds = 0;
  
    // 调整月份和天数，因为moment.js的diff方法可能会返回负数
    if (diffYears > 0) {
      years = diffYears;
      months = diffMonths % 12;
      days = diffDays % 30; // 简化处理，实际月份天数可能不同
      hours = diffHours % 24;
      minutes = diffMinutes % 60;
      seconds = diffSeconds % 60;
    } else if (diffMonths > 0) {
      months = diffMonths;
      days = diffDays % 30; // 简化处理
      hours = diffHours % 24;
      minutes = diffMinutes % 60;
      seconds = diffSeconds % 60;
    } else if (diffDays > 0) {
      days = diffDays;
      hours = diffHours % 24;
      minutes = diffMinutes % 60;
      seconds = diffSeconds % 60;
    } else if (diffHours > 0) {
      hours = diffHours;
      minutes = diffMinutes % 60;
      seconds = diffSeconds % 60;
    } else if (diffMinutes > 0) {
      minutes = diffMinutes;
      seconds = diffSeconds % 60;
    } else {
      seconds = diffSeconds;
    }
  
    // 构建输出字符串
    let output = '';
    if (years > 0) {
      output += `${years}年`;
    }
    if (months > 0) {
      output += `${months}月`;
    }
    if (days > 0) {
      output += `${days}天`;
    }
    if (hours > 0) {
      output += `${hours}小时`;
    }
    if (minutes > 0) {
      output += `${minutes}分钟`;
    }
    if (seconds > 0) {
      output += `${seconds}秒`;
    }
    return output || '0秒';
  };

  onChangeTextArea = (e) => {
    this.setState({ REMARK_CLOSE: e.target.value });
  };

  handleChange = value => {
    console.log("value======="+value);
    this.setState({ value });
  };

  getload3=()=>{
      if(this.state.CSTATUS_NAME == '驳回'){
      }else{
        return(
        <Accordion.Panel header={<Text className={styles.panel_title}>维修记录</Text>}  key='2'>
            <View style={{ display: 'flex', flexDirection: 'column'}}>
                {this.state.CSTART_REPAIR_TIME?(
                    <View  key={'3'}
                      style={{
                        marginBottom: 10,
                        marginLeft: 10,
                        flexDirection: "row"
                      }}
                    >
                      <span> 
                        {moment(this.state.CSTART_REPAIR_TIME).format("YYYY-MM-DD HH:mm:ss")}
                        &nbsp;&nbsp;
                        {this.state.CREPAIR_MAN_NAME1}
                      </span>
                      <br></br>
                      <span>
                        {this.state.CREMARK1}
                      </span>
                      <br></br>

                      {this.state.WX_IMAGE?this.state.WX_IMAGE.map((image, index) => {
                          return (
                            <Image
                              style={{ padding: 3 }}
                              key={index}
                              width={80}
                              height={80}
                              src={id.substring(0, id.length - 3)+image.CIMAGE_PATH}
                            />
                          );
                        }):null}
                      {/*<Image style={{ padding: 3 }} key={'3'} width={80} height={80} src={id.substring(0, id.length - 3)+this.state.WX_IMAGE?.CIMAGE_PATH}/>*/}
                    </View>
                ):'暂无数据'}
            </View>
         </Accordion.Panel>
    )
    }
  }


  getload6=()=>{
      if(this.state.CSTATUS_NAME == '驳回'){
      }else{
        return(
        <Accordion.Panel header={<Text className={styles.panel_title}>材料耗用</Text>}  key='5'>
          <View style={{ display: 'flex', flexDirection: 'column'}}>
          <Table
              size="small"
              dataSource={this.state.data}
              columns={this.state.columns}
              pagination={false}
              scroll={{ y: 240 }}
            />
          </View>
        </Accordion.Panel>
          )
    }
  }


  render() {
    const { value } = this.state;
    return (
      <div>
        <div style={{display:this.state.display,position:'fixed',width:'100%',height:'100%',zIndex:1000,justifyContent:'center',alignItems:'center'}}>
          <Spin spinning={this.state.spinning} tip={this.state.tip}/>
        </div>
        <Accordion
          activeKey={this.state.activeKeys}
          onChange={(key) => {
            this.setState({ activeKeys: key });
          }}
        >
          <Accordion.Panel header={<Text className={styles.panel_title}>维修详情</Text>} key="0">
            <View style={{ display: 'flex', flexDirection: 'column' }}>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                报修时间：
                <span style={{ marginLeft: 10 }}>{this.state.CAPPLY_DATE}</span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                报修人员：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CUSER_CREATED_NAME}
                </span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                维修单号：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CREPAIR_CODE_JOIN}
                </span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                报修设备：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CEQUIPMENT_NAME}
                </span>
              </View>
              <Text className={styles.panel_text}>
                设备子节点：{this.state.CWC_CHILDREN.CWC_NAME}
              </Text>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                设备类型：
                {/* <span style={{ marginLeft: 10 }}>{this.state.CERROR_NAME}</span> */}
                <span style={{ marginLeft: 10 }}>{this.state.REPAIR_TYPE}</span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                是否紧急：
                <span style={{ marginLeft: 10 }}>{this.state.CIS_URGENT}</span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                设备状态：
                <span style={{ marginLeft: 10 }}>{this.state.CREPAIR_TYPE}</span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                是否影响生产：
                <span style={{ marginLeft: 10 }}>{this.state.CIS_PRODUCT}</span>
              </View>
              <View
                style={{
                  display: "flex",
                  marginBottom: 10,
                  marginLeft: 10,
                  flexDirection: "column",
                }}
              >
                处理进度：
                <Steps
                  current={this.state.currentStep}
                  size="small"
                  style={{ display: "flex",flexDirection:'row' }}
                >
                  <Step title="1" description="新建" />
                  <Step title="2" description="派工" />
                  <Step title="3" description="开始" />
                  <Step title="4" description="完成" />
                  <Step title="5" description="关闭" />
                </Steps>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                审核：
                  <span style={{ marginLeft: 10 }}>
                    {this.state.CAUDIT_DEPARTMNT}审核
                  </span>
                </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                报修备注：
                <span style={{ marginLeft: 10 }}>{this.state.CREMARK}</span>
              </View>
              <Text style={{ marginLeft: 10 }}>报修图片：</Text>
              <View
                style={{
                  marginBottom: 10,
                  marginLeft: 10,
                  flexDirection: "row",
                }}
              >
                {this.state.BX_IMAGE?this.state.BX_IMAGE.map((image, index) => {
                  return (
                    <Image
                      style={{ padding: 3 }}
                      key={index}
                      width={80}
                      height={80}
                      src={id.substring(0, id.length - 3)+image.CIMAGE_PATH}
                    />
                  );
                }):null}
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                派工时间：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CASSIGNMENT_DATE}
                </span>
              </View>

              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                派工人：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CASSIGNMENT_MAN_NAME}
                </span>
              </View>

              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                指派人员：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CREPAIR_MAN_PRE_NAME}
                </span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                故障原因：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CCAUSE}
                </span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                解决办法：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CREPAIR_DESC}
                </span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                维修人员：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CREPAIR_MAN_NAME}
                </span>
              </View>

              

              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                维修开始：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CSTART_REPAIR_TIME}
                </span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                维修结束：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CEND_REPAIR_TIME}
                </span>
              </View>
              <View style={{ marginBottom: '10px', marginLeft: '10px' }}>维修总时长：<span style={{ marginLeft: '10px' }}>{this.calculateDuration(this.state.CSTART_REPAIR_TIME,this.state.CEND_REPAIR_TIME)}</span></View>
            </View>
          </Accordion.Panel>

          {/* <Accordion.Panel header={<Text className={styles.panel_title}>指派记录</Text>}  key='1'>
            <View style={{marginLeft: 10, display: 'flex', flexDirection: 'column'}}>
                {this.state.ASSING_LOG_LIST?.map((item, index) => {
                  return (
                    <Text className={styles.panel_text} key={index} style={{flexWrap: "wrap" }}>
                        {moment(item.CDATETIME_CREATED).format("YYYY-MM-DD HH:mm:ss")}&nbsp;&nbsp;派给了&nbsp;&nbsp;{item.CREPAIR_MAN_NAME}
                    </Text>
                  );
                })}
              </View>
          </Accordion.Panel> */}
          {/* <Accordion.Panel header={<Text className={styles.panel_title}>维修记录</Text>}  key='2'>
            <View style={{ display: 'flex', flexDirection: 'column'}}>
                {this.state.REPAIR_LOG_LIST.map((item, index) => {
                  return (
                    <View  key={index}
                      style={{
                        marginBottom: 10,
                        marginLeft: 10,
                        flexDirection: "row"
                      }}
                    >
                      <span> 
                        {moment(item.CDATETIME_CREATED).format("YYYY-MM-DD HH:mm:ss")}
                        &nbsp;&nbsp;
                        {item.CREPAIR_MAN_NAME}
                      </span>
                      <br></br>
                      <span>
                        {item.CREMARK}
                      </span>
                      <br></br>
                      {item.IMAGE_LIST.map((image, index) =>{
                        return (<Image style={{ padding: 3 }} key={index} width={80} height={80} src={image.CFILE_BODY}/>);
                      })}
                      
                    </View>
                  );
                })}
            </View>
          </Accordion.Panel> */}
           { this.getload3()}
           { this.getload6()}

          <Accordion.Panel header={<Text className={styles.panel_title}>维修确认</Text>} key="3">
            <View style={{ display: 'flex', flexDirection: 'column' }}>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                维修评分：&nbsp;&nbsp;&nbsp;
                <Rate onChange={this.handleChange} value={value}></Rate>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                维修确认：&nbsp;&nbsp;&nbsp;
                <Radio.Group
                  onChange={e=>{
                    console.log(e);
                    this.setState({CCONFIRM_RESULT:e.target.value})
                  }}
                  value={this.state.CCONFIRM_RESULT}
                >
                  <Radio  value="1">维修完成</Radio>
                  <Radio  value="2">维修未完成</Radio>
                </Radio.Group>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                未完成原因：
                <TextArea
                    onChange={(e) => this.onChangeTextArea(e)}
                    rows={6}
                    value={this.state.REMARK_CLOSE}
                    style={{ marginLeft: "10px", width: "75%" }}
                ></TextArea>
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
          <Button
            style={{ width: "25%" }}
            type={"primary"}
            onClick={this.close}
          >
            提交
          </Button>
          <Button
            style={{ width: "25%", marginRight: 10 }}
            onClick={() => {
              this.goBack();
            }}
          >
            取消
          </Button>
        </div>
      </div>
    );
  }
}
const Detail1 = createForm()(Detail);
export default connect(function (arg) {
  return { ...arg };
})(Detail1);
