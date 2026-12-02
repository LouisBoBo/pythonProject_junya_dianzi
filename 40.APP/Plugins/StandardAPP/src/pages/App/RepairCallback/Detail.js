import React from "react";
import Inherit from "../Inherit";
import styles from "./index.less";
import { connect } from "dva";
import { createForm } from "rc-form";
import { Button, Steps, Image, Space, Spin,Rate,Input,Table } from "antd";
import { View, Card, Toast, Modal, Accordion, Text } from "antd-mobile";
import * as RepairQueryService from "../../../services/RepairQuery";
import moment from "moment";
import { Tabs } from "antd";
const { TabPane } = Tabs;
const { Step } = Steps;
const { TextArea } = Input;
const dateFormat = "YYYY-MM-DD HH:mm:ss";

const Alert = Modal.alert;
// const { TextArea } = Input;
let id=''
//APP壳回调UMI页面方法
window.PressRight = () => {
  if (window.callback != undefined) {
    window.callback.PressRight();
  }
};

class Detail extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      CID: "",
      data:[],
      CAPPLY_DATE: "", //报修时间
      CUSER_CREATED_NAME: "", //报修人员
      CASSIGNMENT_MAN_NAME:'',
      CREPAIR_MAN_PRE_NAME:'', //指派人员
      CREPAIR_MAN_NAME1:'',
      CEQUIPMENT_NAME: "", //报修设备
      CWORKSHOP_NAME: "", //设备位置
      CERROR_NAME: "", //故障类型
      CIS_URGENT: "", //是否紧急
      CIS_PRODUCT:'', 
      currentStep: "", //处理进度
      CREMARK: "", //报修备注
      CREMARK1:'',//维修备注
      CREMARK2:'',//评价备注
      BX_IMAGE: [], //报修图片
      WX_IMAGE: [], //维修图片
      CASSIGNMENT_DATE: "", //派工时间
      CREPAIR_MAN_NAME: "", //维修人员
      CSTART_REPAIR_TIME: "", //维修开始时间
      CEND_REPAIR_TIME: "", //维修结束时间
      REPAIR_LOG_LIST: [], //维修日志
      activeKeys: ["0", "1", "2", "3","4","5"],
      haoshi: "",
      spinning: true, //控制是否旋转
      display:'flex',
      tip:"加载中,请稍后...",
      REMARK_CLOSE:"",
      //value:0,   //维修评价分数
      ASSING_LOG_LIST:[],   //指派记录
      CLOSE_LOG_LIST:[],   //维修关闭评价记录
      CSTATUS_NAME:'',
      RepairTime:'',
      RepairName:'',
      Repair:'',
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
      REJECT_REMARK:'',//驳回原因
    };
  }

  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    id=ip
    // this.getData();

    //   this.getData1();
    //   this.getData2();
    this.BindData()
  };

  componentDidMount() {
    this.initUser(this);
    //导航栏右侧显示的按钮文字 点击事件方法名
    // this.ShowRightText("历史记录", "PressRight");
    if(process.env.NODE_ENV == 'development'){
      // this.getData();      
        // this.getData1();
        // this.getData2();
        this.BindData()
    }
  }
  PressRight() {
    //跳转的页面显示标题  页面路径
    this.goToSecondPage("企业详情", "/App/Enterprise/Detail");
  }
  // getData = () => {
  //   let record = JSON.parse(localStorage.getItem("record"));
  //   this.setState({ spinning: true,display:'flex' ,
  //   CSTATUS_NAME:record.CSTATUS_NAME}); //网络请求前设置成true
  //   Promise.all([RepairQueryService.GetDetail(record.CID)]).then((result) => {
  //     //网络请求前设置false
  //     this.setState({ spinning: false,display:'none' });
  //     if (result && result[0].data) {
  //       console.log("Detail=", result[0].data);
  //       this.BindData(0, result[0].data);
  //     }
  //   });
  // };
  // getData = () => {
  //   let record = JSON.parse(localStorage.getItem("record"));
  //   this.setState({ spinning: true,display:'flex' ,
  //   CSTATUS_NAME:record.CSTATUS_NAME}); //网络请求前设置成true
  //   Promise.all([RepairQueryService.GetDetail(record.CID)]).then((result) => {
  //     //网络请求前设置false
  //     this.setState({ spinning: false,display:'none' });
  //     if (result && result[0].data) {
  //       console.log("Detail=", result[0].data);
  //       this.BindData(0, result[0].data);
  //     }
  //   });
  // };
  // getData1 = () => {
  //   let record = JSON.parse(localStorage.getItem("record"));
  //   this.setState({ 
  //   CSTATUS_NAME:record.CSTATUS_NAME}); //网络请求前设置成true
  //   Promise.all([RepairQueryService.GetDataBySp1("RepairQueryAppApi","LOAD","ID:"+record.CID)]).then((result) => {
  //     console.log("getData1",result)
  //     if(result[0].data.length>0){
  //       this.setState({RepairTime:result[0].data[0].CDATETIME_CREATED,
  //         RepairName:result[0].data[0].CDISPLAY_NAME,
  //         Repair:result[0].data[0].CREMARK
  //       })
  //     }
  //   });
  // };
  // getData2 = () => {
  //   let record = JSON.parse(localStorage.getItem("record"));
  //   Promise.all([RepairQueryService.GetDataBySp1("RepairQueryAppApi","MATERIALS","ID:"+record.CID)]).then((result) => {
  //     console.log("getData1",result)
  //     if(result[0].data.length>0){
  //       this.setState({data:result[0].data
  //       })
  //     }
  //   });
  // };
  BindData = () => {
    let record2 = JSON.parse(localStorage.getItem("record2"));
      this.setState({ spinning: false,display:'flex' ,
      CSTATUS_NAME:record2.CSTATUS_NAME
    }); //网络请求前设置成true
    let currentStep = "";

    console.log("CLOSE_LOG_LIST="+record2);
    switch (record2.CSTATUS) {
      case "EAM_REPAIR_STATUS_NEW":
        currentStep = 1;
        break;
      case "EAM_REPAIR_STATUS_ASSIGNMENT":
        currentStep = 2;
        break;
      case "EAM_REPAIR_STATUS_REPAIR"  :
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
      case "EAM_REPAIR_STATUS_REJECT":
        currentStep = 1;
        break;
    }
console.log(currentStep)
console.log(JSON.stringify(record2));
    this.setState({
      CID: record2.CID,
      CAPPLY_DATE: moment(record2.CAPPLY_DATE).format(dateFormat),
      CUSER_CREATED_NAME: record2.CAPPLY_MAN_NAME,
      CEQUIPMENT_NAME: record2.CWC_NAME,
      //CWORKSHOP_NAME: record2.CWORKSHOP_NAME,
      CERROR_NAME: record2.CERROR_NAME,
      CIS_URGENT: record2.CIS_URGENT == "Y" ? "是" : "否",
      CIS_PRODUCT: record2.CIS_PRODUCT == "Y" ? "是" : "否",
      CREMARK: record2.CERROR_DESC,//报修备注
      CREMARK1: record2.CREPAIR_DESC,//维修备注
      CREMARK2: record2.CREMARK,//评价备注
      CASSIGNMENT_MAN_NAME:record2.CASSIGNMENT_MAN_NAME,
      CREPAIR_MAN_PRE_NAME:record2.CREPAIR_MAN_PRE_NAME,
      REMARK_CLOSE: record2.CSCORE,//评价评分
      CASSIGNMENT_DATE: (record2.CASSIGNMENT_DATE==null||record2.CASSIGNMENT_DATE=="")?"":moment(record2.CASSIGNMENT_DATE).format(dateFormat),
      CREPAIR_MAN_NAME: record2.CASSIGNMENT_MAN_NAME,
      CREPAIR_MAN_NAME1:record2.CREPAIR_MAN_NAME,
      CSTART_REPAIR_TIME: record2.CSTART_REPAIR_DATE?moment(record2.CSTART_REPAIR_DATE).format(dateFormat):'',
      CEND_REPAIR_TIME: record2.CEND_REPAIR_DATE?moment(record2.CEND_REPAIR_DATE).format(dateFormat):'',
      haoshi:
        moment(record2.CEND_REPAIR_TIME).diff(moment(record2.CSTART_REPAIR_TIME)) /
        1000 /
        60 /
        60, //耗时
      currentStep,
     //BX_IMAGE:record2.ImageList,//? record2.ImageList.filter((item) => item.ImageList == 1):null,
     BX_IMAGE:record2.ImageList?record2.ImageList.filter((item) => item.CTYPE == 1):'',
      WX_IMAGE: record2.ImageList?record2.ImageList.filter((item) => item.CTYPE == 2):'',   //CREPAIR_DESC
      REPAIR_LOG_LIST: record2.REPAIR_LOG_LIST,
      //ASSING_LOG_LIST:record.ASSING_LOG_LIST,
      CLOSE_LOG_LIST:record2.CLOSE_LOG_LIST,
      RepairTime:record2.CDATETIME_MODIFIED ,    
      RepairName:record2.CUSER_MODIFIED,
      Repair:record2.CREMARK, //驳回原因
      data:record2.MaterialList

    });
  };

  close = () => {
    // let formdata = [];
    // formdata.push({
    //   CID:this.state.CID,
    //   CSTATUS:this.state.CSTATUS,
    //   CREPAIR_MAN:this.state.CREPAIR_MAN
    // })

    let a = {
      CID: this.state.CID,
      //CSTATUS: "EAM_REPAIR_STATUS_CLOSE",
      CCLOSE_MAN:this.UserName,
      // CLOSE_LIST:
      // [{
        CSCORE:this.state.value,   //评价分数
        CREMARK:this.state.REMARK_CLOSE   //评价备注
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
    console.log('返回1',a);
    RepairCloseService.UpdateTask(a).then((result) => {
      console.log('返回',result);
      if (result.data && result.data.Success) Toast.info("关闭成功!", 1);
      //返回上一页
      setTimeout(() => {
        this.RedirectTo("/App/RepairCallback")
        this.goBack();
        this.refrehFront();
      }, 1000);
    });
  }
  
  getload4=()=>{
    if(this.state.CSTATUS_NAME == '驳回'){
    }else{
      return( <Accordion.Panel header={<Text className={styles.panel_title}>维修评价</Text>} key="3">
      <View style={{ display: 'flex', flexDirection: 'column' }}>
    
          {/* {this.state.CLOSE_LOG_LIST?this.state.CLOSE_LOG_LIST.map((item, index) => {
            return ( */}
              <View  key={'4'}
                style={{
                  marginBottom: 10,
                  marginLeft: 10,
                  flexDirection: "row"
                }}
              >
                <View style={{ marginBottom: 10}}>
                  维修评分：&nbsp;&nbsp;&nbsp;
                  <Rate value={this.state.REMARK_CLOSE}></Rate>
                </View>
                <View style={{ marginBottom: 10}}>
                  维修备注：
                  <TextArea
                      rows={6}
                      value={this.state.CREMARK2}
                      style={{ marginLeft: "10px", width: "75%" }}
                      readOnly
                  ></TextArea>
                </View>
              </View>
            {/* );
          }):null} */}
      </View>
    </Accordion.Panel>
   )
    }
  }
 getload3=()=>{
  if(this.state.CSTATUS_NAME == '驳回'){
  }else{
    return(<Accordion.Panel header={<Text className={styles.panel_title}>维修记录</Text>}  key='2'>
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
              {/* {this.state.IMAGE_LIST.map((image, index) =>{
                return (
                <Image style={{ padding: 3 }} key={index} width={80} height={80} src={image.CFILE_BODY}/>
                );
              })} */}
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
    return(<Accordion.Panel header={<Text className={styles.panel_title}>材料耗用</Text>}  key='5'>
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
  getload2=()=>{
    if(this.state.CSTATUS_NAME == '驳回'){
    }else{
      return(<Accordion.Panel header={<Text className={styles.panel_title}>指派记录</Text>}  key='1'>
      <View style={{marginLeft: 10, display: 'flex', flexDirection: 'column'}}>
          {/* {this.state.ASSING_LOG_LIST ? this.state.ASSING_LOG_LIST.map((item, index) => {
            return ( */}
              <Text className={styles.panel_text} key={'2'} style={{flexWrap: "wrap" }}>
                  {(this.state.CASSIGNMENT_DATE==null||this.state.CASSIGNMENT_DATE=="")?"无指派记录":`${moment(this.state.CASSIGNMENT_DATE).format("YYYY-MM-DD HH:mm:ss")} 派给了 ${this.state.CREPAIR_MAN_PRE_NAME}`}
              </Text>
            {/* );
          }):null} */}
        </View>
    </Accordion.Panel>
   )
    }
  }
  getload5=()=>{
    if(this.state.CSTATUS_NAME == '驳回'){
      return(<Accordion.Panel header={<Text className={styles.panel_title}>驳回记录</Text>}  key='1'>
      <View style={{marginLeft: 10, display: 'flex', flexDirection: 'column'}}>
        <div>驳回时间:{this.state.RepairTime.replace("T"," ")}</div>
        <div>驳回人:{this.state.RepairName}</div>
        <div>驳回原因:{this.state.Repair}</div>
        </View>
    </Accordion.Panel>
   )
    }else{
    }
  }
  getload1= ()=>{
    if(this.state.CSTATUS_NAME == '驳回'){
    }else{
      return(<div><View style={{ marginBottom: 10, marginLeft: 10 }}>
        派工时间：
        <span style={{ marginLeft: 10 }}>
          {(this.state.CASSIGNMENT_DATE==null||this.state.CASSIGNMENT_DATE=="")?"":this.state.CASSIGNMENT_DATE}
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
        维修人员：
        <span style={{ marginLeft: 10 }}>
          {this.state.CREPAIR_MAN_NAME1?this.state.CREPAIR_MAN_NAME1:'暂无人员'}
        </span>
      </View>

      <View style={{ marginBottom: 10, marginLeft: 10 }}>
        维修开始：
        <span style={{ marginLeft: 10 }}>
          {this.state.CSTART_REPAIR_TIME?this.state.CSTART_REPAIR_TIME:'暂无数据'}
        </span>
      </View>
      <View style={{ marginBottom: 10, marginLeft: 10 }}>
        维修结束：
        <span style={{ marginLeft: 10 }}>
          {this.state.CEND_REPAIR_TIME?this.state.CEND_REPAIR_TIME:'暂无数据'}
        </span>
      </View></div>)
    }
  }
  getload= ()=>{
    if(this.state.CSTATUS_NAME == '驳回'){
      return(<Steps
        current={this.state.currentStep}
        size="small"
        style={{ display: "inline" }}
      >
        <Step title="1" description="新建" />
        <Step title="2" description="驳回" />
        <Step title="3" description="开始" />
        <Step title="4" description="完成" />
        <Step title="5" description="关闭" />
      </Steps>)
    
      
    }else{
      return(<Steps
        current={this.state.currentStep}
        size="small"
        style={{ display: "inline" }}
      >
        <Step title="1" description="新建" />
        <Step title="2" description="派工" />
        <Step title="3" description="开始" />
        <Step title="4" description="完成" />
        <Step title="5" description="关闭" />
      </Steps>)
    }
                   }
  onChangeTextArea = (e) => {
    this.setState({ REMARK_CLOSE: e.target.value });
  };
  /**
   * 驳回
   * @returns 
   */
  reject = () => {
    console.log("驳回");
    console.log(this.state.REJECT_REMARK);
    //驳回
    if (
      this.state.REJECT_REMARK == null||this.state.REJECT_REMARK == ""
    ) {
      Toast.info("驳回请输入原因");
      return;
    }
    this.state.value = ""
    Alert("确认弹窗", "您确认提交驳回吗?", [
      { text: "否" },
      { text: "是", onPress: () => this.commitReject() },
    ]);
  };
  commitReject = () => {
     
    let formdata={
      CID: this.state.CID,
      CSTATUS: "EAM_REPAIR_STATUS_REJECT", //驳回状态
      ImageList: [], //图片
      MaterialList:[],
      CREPAIR_DESC:this.state.REJECT_REMARK
    };
    this.setState({ spinning: true, display: "flex", tip: "提交中,请稍后..." }); //网络请求前设置成true
    RepairQueryService.workbenchReject(formdata).then((result) => {
      if ( result.Success) {
        Toast.info('提交成功')

        setTimeout(() => {
          if (process.env.NODE_ENV == 'development') {
        
         //this.goToSecondPage('维修指派','/App/RepairWorkBench')
            this.RedirectTo("/App/RepairCallback");
          } else {
            this.goBack();
          }
          this.refrehFront();
        }, 1000);
        
      }else{
        Toast.info(result.msg)
      }
      })

  };
  handleChange = value => {
    // console.log("value======="+value);
    this.setState({ value });
  };
  render() {
    //const { value } = this.state;
    return (
      <div>
        <div style={{display:this.state.display,width:'100%',height:'100%',zIndex:1000,justifyContent:'center',alignItems:'center'}}>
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
                报修设备：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CEQUIPMENT_NAME}
                </span>
              </View>
              {/* <View style={{ marginBottom: 10, marginLeft: 10 }}>
                设备位置：
                <span style={{ marginLeft: 10 }}>
                  {this.state.CWORKSHOP_NAME}
                </span>
              </View> */}
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                故障类型：
                <span style={{ marginLeft: 10 }}>{this.state.CERROR_NAME}</span>
              </View>
              <View style={{ marginBottom: 10, marginLeft: 10 }}>
                是否紧急：
                <span style={{ marginLeft: 10 }}>{this.state.CIS_URGENT}</span>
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
               { this.getload()}
               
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
                }):<span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;暂无报修图片</span>}{/*<span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;暂无图片</span>}*/}
              </View>
              {this.getload1()}
              {/* <View style={{ marginBottom: '10px', marginLeft: '10px' }}>耗时：<span style={{ marginLeft: '10px' }}>{this.state.haoshi}H</span></View> */}
            </View>
          </Accordion.Panel>
         { this.getload2()}
         { this.getload3()}
         { this.getload6()}
         { this.getload4()}
         { this.getload5()}
        </Accordion>
        <div>
          <View style={{ marginBottom: 10, marginLeft: 10 }}>
            驳回原因：
            <TextArea
                  onChange={(e) => {
                    this.setState({ REJECT_REMARK: e.target.value });
                  }}
                  rows={4}
                  value={this.state.REJECT_REMARK}
                  style={{ marginLeft: "10px", width: "75%" }}
            ></TextArea>
          </View>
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
              onClick={this.reject}
              >
              驳回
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
      </div>
    );
  }
}
const Detail2 = createForm()(Detail);
export default connect(function (arg) {
  return { ...arg };
})(Detail2);