import Inherit from "../Inherit"; //引入继承的类
import styles from "./FlowInformation.less";
import scanurl from "../../../assets/img/scan.png";
import {Modal,  View, Toast,Pagination,Icon} from "antd-mobile";
import * as FlowInformation from "./Api";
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
      dataList:[
      ],
      current: 1, //当前页
      length: 5, // 每页条数
      total: 0,//总条数
      columns:[
        {
          title: "序号",
          align: "center",
          width: "50px",
          render: (text, record, index) => {
            return index+1
          }
        },
        {
            title: '节点名称',
            width: "100px",
            dataIndex: 'CNAME',
            key: 'CNAME',
            align: 'center',
        },
        {
            title: '处理时间',
            width: "140px",
            dataIndex: 'CDEAL_TIME',
            key: 'CDEAL_TIME',
            align: 'center',
        },
        {
            title: '处理人',
            width: "80px",
            dataIndex: 'CDEAL_MAN',
            key: 'CDEAL_MAN',
            align: 'center',
        },
        {
            title: '处理结果',
            width: "100px",
            dataIndex: 'CDEAL_RESULT',
            key: 'CDEAL_RESULT',
            align: 'center',
            render:(text,record) => {
              return <span>{ this.CDEAL_RESULT(record.CDEAL_RESULT) }</span>
          }
        },
        {
            title: '处理意见',
            width: "100px",
            dataIndex: 'CDEAL_CONTETNT',
            key: 'CDEAL_CONTETNT',
            align: 'center',
        },
        {
            title: '退回节点',
            width: "90px",
            dataIndex: 'CRETURN_TO_NODE_NAME',
            key: 'CRETURN_TO_NODE_NAME',
            align: 'center',
            render:(text,record) => {
              return (
                <div>
                  {
                    record.CDEAL_RESULT == '2'&&!record.CRETURN_TO_NODE_NAME?
                    <span >退回上一环节</span>
                    :<span  >{ record.CRETURN_TO_NODE_NAME}</span>
                  }
                </div>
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
    this.GetHasFinishedNodeList()
  }
  GetHasFinishedNodeList=()=>{
    FlowInformation.GetHasFinishedNodeList({ billId: JSON.parse(localStorage.getItem('ApprovalListData')).CID }).then(res => {
      if ( res.Success) {
        this.setState({
          dataList:res.data,
        })
      } else {
        message.error(res.msg)
      }
    })
  }
  CDEAL_RESULT=(val)=>{
    let obj = {
      '0': '未处理',
      '1': '同意',
      '2': '退回',
      '3': '驳回',
    }
    return obj[val]
  };
 
  //获取二维码返回的信息
  UpLoadBarCodeText = (barcode) => {
  };

  PressRight() {
  }

  // 删除图片
  DelImage = (index, fs) => {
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
   
  };

  render() {
    return (
      <div className={styles.container}>
         <div className={styles.box}>
          <View className={`${styles.ma_top5} ${styles.Table} `} >
            <Table
                        columns={this.state.columns}
                        dataSource={this.state.dataList}
                        size='small'
                        pagination={false}
                        scroll={{y: '95vh'}}
                        bordered
                    />
          </View>
          </div>
      </div>
    );
  }
}
