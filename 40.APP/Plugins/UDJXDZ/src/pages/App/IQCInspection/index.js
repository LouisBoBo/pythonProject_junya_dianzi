import Inherit from "../Inherit"; //引入继承的类
import styles from "./IQCInspection.less";
import scanurl from "../../../assets/img/scan.png";
import {Modal,  View, Toast,Pagination,Icon} from "antd-mobile";
import * as IQCInspection from "./Api";
import { Input, Button, Spin,DatePicker,Select,message,Table,} from "antd";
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
window.Refresh = function () {
  //刷新页面
  if (window.callback != undefined) {
      window.callback.Refresh();
  }
};
const dateFormat = "YYYY-MM-DD"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'month').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const startFormat = "YYYY-MM-DD";
export default class RepairRequest extends Inherit {
  constructor(props) {
    super(props);
      this.state = {
      IQCTypeList: [
            'IQC检验报告',
            'IQC PP 检验报告',
            'IQC板材检验报告',
            'IQC油墨检查报告',
            'IQC钻咀/槽刀/锣刀检验报告',
            '翻磨钻咀/锣刀检查报告',
          ],
      modeName:'',//模版名称
      mode:'',//模版编号
      startTime: sday, //开始日期
      endTime: eday, //结束日期 
      options2:[],
      options3:[],
      CLOT_List:[],
      workOrder:[],
      dataList:[],
      current: 1, //当前页
      length: 20, // 每页条数
      total: 0,//总条数
      data: {
        "FinishStatus": '2',// 1:已完成 0：未完成 2：全部
        "LoginUserName": "",//登录名
        "ProcessName": "",//发起工序
        "ItemNo": "",//产品/批次
        "LotNo": "",//Lot卡号
        "AbnormalType": "",//异常类型
        "DefectType": "",//DefectType
        "ApplyName": "",//申请人
        "QaulityJudge": "",//品质判断
        "SeverityLevel": "",//验证程度
        "ResBelong": "",//责任归属
        "HandSuggest": "",//处理意见
        "CurrNodeName": "",//当前环节
        "CurrStatus": "0"//1:处理中 2：已结案 3：审批中 4：审批完成
      },
      columns:[
        {
          title: "序号",
          align: "center",
          width: "45px",
          render: (text, record, index) => {
            return index+1
          }
        },
        {
            title: 'IQC报表名称',
            width: "120px",
            dataIndex: 'TEMPLATE_NAME',
            key: 'TEMPLATE_NAME',
            align: 'center',
        },
        {
            title: '物料',
            width: "90px",
            dataIndex: 'CMATERIAL',
            key: 'CMATERIAL',
            align: 'center',
        },
        {
          title: '检验人',
          width: "90px",
          dataIndex: 'CINSPECT_USER_NAME',
          key: 'CINSPECT_USER_NAME',
          align: 'center',
        },
        {
            title: '检验时间',
            width: "80px",
            dataIndex: 'CINSPECT_TIME',
            key: 'CINSPECT_TIME',
            align: 'center',
        },
        {
            title: '规格',
            width: "110px",
            dataIndex: 'CSPEC',
            key: 'CSPEC',
            align: 'center',
        },
        {
            title: '来料日期',
            width: "130px",
            dataIndex: 'CINCOMING_DATE',
            key: 'CINCOMING_DATE',
            align: 'center',
            render:(text,record) => {
                return <span>{ record.CINCOMING_DATE ? record.CINCOMING_DATE.split(' ')[0] : '' }</span>
            }
        },
        {
            title: '供应商',
            width: "80px",
            dataIndex: 'CSUPPLIER',
            key: 'CSUPPLIER',
            align: 'center',
        },
        {
            title: '数量',
            width: "80px",
            dataIndex: 'CQUANTITY',
            key: 'CQUANTITY',
            align: 'center',
        },
        {
            title: '批次号',
            width: "80px",
            dataIndex: 'CBATCH_NO',
            key: 'CBATCH_NO',
            align: 'center',
        },
        {
            title: '操作',
            width: "50px",
            fixed:'right',
            align:'center',
            render:(text,record) => {
                return (
                <Button size='small' onClick={() => this.open(record)} style={{color:'#1890ff'}} type='text' >详情</Button>
                )
            }
        },
    ]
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
  init=()=>{
    // this.GetCprocessNoItems()
    // this.GetCitemIdItems("")
    // this.GetMos("")
    // this.GetProcessList("")
    this.onSubmit()
  }
  //刷新数据
  Refresh() {
    this.setState({ 
      startTime: sday, //开始日期
      endTime: eday, //结束日期 
      options2:[],
      options3:[],
      CLOT_List:[],
      workOrder:[],
      dataList:[
       
      ],
      current: 1, //当前页
      length: 5, // 每页条数
      total: 0,//总条数
      data: {
        "FinishStatus": '2',// 1:已完成 0：未完成 2：全部
        "LoginUserName": "",//登录名
        "ProcessName": "",//发起工序
        "ItemNo": "",//产品/批次
        "LotNo": "",//Lot卡号
        "AbnormalType": "",//异常类型
        "DefectType": "",//DefectType
        "ApplyName": "",//申请人
        "QaulityJudge": "",//品质判断
        "SeverityLevel": "",//验证程度
        "ResBelong": "",//责任归属
        "HandSuggest": "",//处理意见
        "CurrNodeName": "",//当前环节
        "CurrStatus": "0"//1:处理中 2：已结案 3：审批中 4：审批完成
      },
      },()=>{
        this.init()
      })
  }
  CNG_TYPE=(val)=>{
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
  open=(row)=>{
    console.log(row);
    IQCInspection.GetBillDetail({id:row.CID}).then(res=>{
      if (res.Success) {
        localStorage.setItem('ApprovalListData1',JSON.stringify(res.data))
        localStorage.setItem('ApprovalListData',JSON.stringify(row))
        if (process.env.NODE_ENV == 'development') {
          this.RedirectTo('/App/UnacceptedProduct/Particulars');
        } else {
            this.goToSecondPage("查看详情", "/App/UnacceptedProduct/Particulars");
        }
      }else{
        message.error(res.msg)
      }
    })

  };
  Add = () =>{
        if (process.env.NODE_ENV == 'development') {
          this.RedirectTo('/App/UnacceptedProduct/Application');
        } else {
            this.goToSecondPage("不合格品申请", "/App/UnacceptedProduct/Application");
        }

  };
  //获取二维码返回的信息
  UpLoadBarCodeText = (barcode) => {
  };
  PressRight() {
  }
  // 删除图片
  DelImage = (index, fs) => {
  }
  onSegChange = (e) => {
    const index = e.nativeEvent.selectedSegmentIndex;
    this.setState({
      multiple: index === 1,
    });
  }

  onChange = (e, type) => {
    let text=e?.target?e.target.value:e
    this.setState((prevState) => ({
      data: {
        ...prevState.data, // 保留其他属性
        [type]:text // 更新 CAPPLICANT_TIME
      }}), () => {
    })
}
GetCprocessNoItems = (e) => {
  IQCInspection.GetCprocessNoItems(e||"").then(res => {
    if (res.Success) {
      this.setState({
        options2:res.data
      }, () => {
      })
    } else {
      this.setState({
        options2:[]
      }, () => {
      })
    }
  })
};
GetProcessList = (e) => {
  IQCInspection.GetProcessList(e||"").then(res => {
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
    }
  })
};
GetCitemIdItems = (val) => {
  let params = {
    condition: val,
    number: 100,
  };
  IQCInspection.GetCitemIdItems(params).then((res) => {
    if (res.Success) {
      this.setState({
        CLOT_List:res.data
      },)
    } else {
      this.setState({
        CLOT_List:[]
      }, )
    }
  });
};
GetMos = (val) => {
  let params = {
    condition: val,
    number: 100,
  };
  IQCInspection.GetMos(params).then((res) => {
    if (res.Success) {
      this.setState({
        workOrder:res.data
      },)
    } else {
      this.setState({
        workOrder:[]
      }, )
    }
  });
};
  //点击上/下一页
  ChangePage = (e) => {
    this.setState({current: e},()=> {
        this.onSubmit()
    })
  }
  onSubmit = () => {
    const data = {
      "startDt":this.state.startTime,// 默认选最近一个月
      "endDt":this.state.endTime,
      "pageSize": this.state.length,// 1:已完成 0：未完成 2：全部
      "pageIndex": this.state.current,// 1:已完成 0：未完成 2：全部
      "condition": '',// 1:已完成 0：未完成 2：全部
      "temType":this.state.mode,  //登录名  "00002111"  this.UserCode
    };
  IQCInspection.GetIQCData(data).then(res => {
    if ( res.Success) {
      this.setState({dataList:res.data,total:res.total})
    } else {
      this.setState({dataList:[]})
      message.error(res.msg)
    }
  })
  
    
  }
  onChangeBegin = (date, dateString) => {
      this.setState((prevState) => ({
        [dateString]:date.format(startFormat),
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
  };
  commit = () => {
  
  };
  clear = () => {
    this.setState({
    
    });
    };
    modeChange = (value) => { 
        // 通过数组的 indexOf 方法获取索引
        const index = this.state.IQCTypeList.indexOf(value);
        this.setState({ 
          modeName: value,
          mode: index // 这里会得到当前选项在数组中的索引
        });
      }

  render() {
    return (
      <div className={styles.container}>
         <div className={styles.box}>
          <View >
            <View className={styles.flex}>
                <span className={styles.title} style={{flex:'0 0 auto'}}>日期：</span>
                <DatePicker
                    placeholder="开始时间"
                    onChange={(e)=>{
                    this.onChangeBegin(e,'startTime')
                    }}
                    value={moment(this.state.startTime, dateFormat)}
                    onOk={ this.onOK }
                    allowClear={false}
                    format={dateFormat}
                />
                到:
                <DatePicker
                    placeholder="结束时间"
                        onChange={(e)=>{
                          this.onChangeBegin(e,'endTime')
                        }}
                        value={moment(this.state.endTime, dateFormat)}
                        format={dateFormat}
                    allowClear={false}
                />              
            </View>
          </View>
            <View style={{width: '100%',display: 'flex',alignItems:'center',paddingTop:5,paddingBottom:5}}>
                <View className={styles.title} style={{  width: "25%",fontSize:18 }} >选择模板：</View>
                    <Select
                        id='process'
                        allowClear
                        showSearch
                        style={{ width: "75%", }}
                        value={this.state.modeName}
                        optionFilterProp="children"
                        onChange={e=>this.modeChange(e)}
                        filterOption={(input, option) =>{
                            console.log(option.children.includes(input));
                            return option.children.includes(input)
                            }}
                    >
                        {
                            this.state.IQCTypeList.length > 0 && this.state.IQCTypeList.map((item,index) => {
                            return <Select.Option key={index}  value={item}>{item}</Select.Option>
                            })}
                    </Select>
                </View>

          <View className={`${styles.ma_top5}`} >
            <View  className={styles.flex} >
            <Button
              className={styles.button}
              onClick={this.onSubmit}
            >
              查询
            </Button>

            <Button
              className={styles.button}
              type={"primary"}
              onClick={this.Add}
            >
              新增
            </Button>
            </View>
          </View>
          <View className={`${styles.ma_top5} ${styles.Table} `} >
            <Table
                        columns={this.state.columns}
                        dataSource={this.state.dataList}
                        size='small'
                        pagination={false}
                        scroll={{y: 500}}
                        bordered
                    />
          </View>
          <View >
          <Pagination
                className={`${styles.Pagination}`}
                defaultCurrent={1}
                total={Math.ceil(this.state.total / 20)}
                onChange={this.ChangePage}
                pageSize={this.state.length}
                current={this.state.current}
                locale={{
                    prevText: (<span className="arrow-align" ><Icon type="left" />上一页</span>),
                    nextText: (<span className="arrow-align" >下一页<Icon type="right" /></span>),
                }}
            />
          </View>
         
          </div>
      </div>
    );
  }
}
