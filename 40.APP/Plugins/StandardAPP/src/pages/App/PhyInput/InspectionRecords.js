import React from 'react';
import { connect, useParams } from 'dva';
import { createForm } from 'rc-form';

import { Upload,Table,Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin,Modal,DatePicker, InputNumber} from 'antd';
import { View, List,Card,Modal as Modal1 } from 'antd-mobile';
import { UploadOutlined } from '@ant-design/icons';
import * as PhyInputdata from '../../../services/PhyInput';
import scanurl from '../../../assets/img/scan.png'
import Inherit from '../Inherit';
import moment from 'moment'

var key = '1'

window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        // alert(barcode)
        window.callback.UpLoadBarCodeText(barcode);
    }
};
window.ReciveIp = function (ip) {//加载RN传过来的用户数据
    if (window.callback != undefined) {
        window.callback.ReciveIp(ip);
    }
};
window.Readinfor = function (information) {//加载RN传过来的用户信息
    if (window.callback != undefined) {
        window.callback.Readinfor(information);
    }
};
window.PressRight = function (url) { //历史记录
    if (window.callback != undefined) {
        // alert(url)
        window.callback.PressRight(url);
    }
};

window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
};

var disabled = false

class InspectionRecords extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            localObj:{},
            usercode:'',
            username:'',
            tem:0,
            temList:[],//检验模板
            data:[],
            dataAll:[],
            itemnum:0,
            option:[],
            search:'',
            spinning: false,
            namelist:[],//必填未填项
            open: false,
            groupList:[],
            group:'',
            
            flag:false,
            rowResult: '',//检验结果
            dispose: '',//不合格处理方式
            // disabled:false,//不合格处理方式是否禁止选择
            cols:[
                {
                    title: '文件名称',
                    dataIndex: 'filename',
                    key: 'filename',
                    align: 'center',
                    width:'50%'
                },

                {
                    title: '操作',
                    dataIndex: 'option',
                    key: 'option',
                    align: 'center',
                    width:'50%',
                }
            ],

            cid:localStorage.getItem('CID'),  //送检单id
            log_item_id:localStorage.getItem('CLOG_ITEM_ID'), //子表id
            input_value:[], //录入值
            staff:localStorage.getItem('person'), //送检人姓名
            staffno:localStorage.getItem('person_no'), //员工工号
            scrap_qyt:0,    //报废数
            remark:'',      //备注
            result:0       //结果



        }
    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
    };

    //接收用户数据
    BackUser = (user) => {
        var data = user.split(",");
        global.constants.userName = data[0];
        //当前用户名
        this.UserName = data[1];
        this.UserCode = data[0];
    };

    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1'){
            key='1'
        } 
        let obj = {
            "type": "scanbarcode"
        };
        let platform = navigator.platform.toString().toLowerCase();
        if (platform.indexOf('linux') >= 0) {
            //安卓设备
            window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
        } else if (platform.indexOf('iphone') >= 0) {
            //iOS设备
            window.webkit.messageHandlers.ReactNativeWebView.postMessage(obj);
        } else {
            notification.error({
                message: '该操作系统下暂时不支持扫描二维码的功能！'
            })
        }
    }

    UpLoadBarCodeText = (barcode) => {
        if(key == '1'){
            this.setState({ usercode: barcode },() => {
                this.GetEmpolyInfo()
            })
        } 
    }

    componentWillMount() {
    }

    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        
    };
    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(process.env.NODE_ENV == 'development'){

        }
    }


    //修改备注
    ChangeRemark = (e) => {
       this.setState({remark: e.target.value})
    } 


    //修改录入值
    ChangeInput=(e,item)=>{
        console.log(e);
        let arr = []
        this.state.data.forEach(ele => {
            if(item.CID == ele.CID){
                ele.CINPUT_VALUE = e.target.value
            }
            arr.push(ele)
        })
        this.setState({data: arr})
    }

    //修改送检要求
    ChangeRequest=(e,item)=>{
        console.log(e);
        let arr = []
        this.state.data.forEach(ele => {
            if(item.CID == ele.CID){
                ele.CSUBMIT_REQUEST = e.target.value
            }
            arr.push(ele)
        })
        this.setState({data: arr})
    }

    //提交数据
    confirm = () => {
        if(!this.state.flag){
            this.setState({flag: true})
            setTimeout(() => {
                this.setState({flag: false})
            }, 1000);
        }
        
        if(this.state.input_value.length == 0){
            message.error('项目录入数值不能为空')
            return
        }

        let data={
            "CID":this.state.cid,
            "CLOG_ITEM_ID": this.state.log_item_id,
            "CINPUT_VALUE": this.state.input_value.join(','),
            "CSTAFF_NO":this.state.staffno,
            "CSCRAP_QTY":this.state.scrap_qyt,
            "CREMARK": this.state.remark,
            "CRESULT": this.state.result
        }

        PhyInputdata.SaveInspectItem(data).then((res) => {
            if (res.Success) {
              message.info("检验成功")

              //跳转回原来的页面
              setTimeout(() => {
                this.goBack();//返回上一页
                this.refrehFront();//刷新上一页
            }, 1000)
            } else {
              message.info("检验失败")
            }
          })
        
    }
    //上传数据
    Postdata = (params) => {
        let json = {
            "InspectInfo": {
                "CID":localStorage.getItem('phyid'),
                "CUSER_CREATED":this.state.usercode,
                'CINSPECT_REMARK': this.state.remark,
            },
            "InspectItems": params
        }
        this.setState({spinning:true})
        PhyInputdata.Save(json).then(res => {
            this.setState({spinning:false})
            if(res.Success) {
                console.log(res);
                message.success(res.msg)
                setTimeout(() => {
                   
                    this.goBack();//返回上一页
                    this.refrehFront();//刷新上一页
                }, 1000)
            }
        })

    }

   

    //员工账号输入框回车
    handleUserEnter = (e) => {

        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        this.GetEmpolyInfo()

    }

    //员工账号输入框值改变
    handleUserChange = (e) => {
        console.log('员工账号',e);
        this.setState({usercode: e.target.value})
    }

    //生成录入值输入框
    buildvalueslist = (num) =>{
        var list = []
        for(let i = 0 ; i < num ; i++){
            list.push(<div style={{width: '100%',alignItems:'left',paddingTop:5}}>
                <div style={{width: '50%',alignItems:'left'}}>录入数值{i+1}:&nbsp;&nbsp;</div>
                <Input style={{width: '100%',zIndex:1}} onChange={(e)=>this.inputChange(e)} id={i}/>
            </div>)
        }
        return list
    }

    //修改录入值
    inputChange = (e) =>{
        let list = this.state.input_value
        list[e.target.id] = e.target.value
        this.setState({input_value:list})
    }

    //修改报废数
    scrapChange = (e) => {
        this.setState({scrap_qyt: e.target.value})
    }

    //修改检验结果
    resultChange = (e) =>{
        this.setState({result: e.target.value})
    }
    //校验员工账号并返回员工名称
    GetEmpolyInfo(){
        PhyInputdata.GetEmpolyInfo(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                localStorage.setItem('Phyexpires',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
            } else {
                this.UserCodeInput.select();
            }
        })
    }

    //自定义上传文件逻辑
    httpRequest4(options) {
        const { onSuccess, onError, file, onProgress } = options
        const formData = new FormData()
        // 将文件对象添加到 FormData 中
        formData.append("formFile", file)
     
        UploadImages(formData).then((res) => {
          if (res.code === 200 && res.data.Success) {
              var params = [
                  {
                    CPL_LOG_ITEM_ID: row.CLOG_ITEM_ID,
                    CIMAGE_NAME: file.file.name,
                    CIMAGE_PATH:
                      "http://" +
                      res.data.Datas.CSTORAGE_HOST +
                      "/" +
                      res.data.Datas.CFILE_PATH,
                  },
              ]
            

              SaveImages(params).then((res) => {
                  if (res.code === 200 && res.data.Success) {
                    this.getImg({Id:this.eidtForm.CLOG_ITEM_ID})
                    this.$message.success(res.data.Content)
                  } else {
                    this.$message.error(res.data.Content)
                  }
              })
          } else {
              this.$message.error(res.data.Content)
          }
        })
    }

    //根据工号搜索检验人
    searchstaff(e){
        PhyInputdata.GetStaffInfo(e.target.value).then(res=>{
            this.setState({staff:res.data['CDISPLAY_NAME']})
            if(res.data.length > 0){
                this.setState({staffno : e.target.value})
            }
        })
    }

    render() {
        return (
            <div>
                <div style={{height: '100%'}}>
                    <Card style={{height: '100%'}}>
                            <Card.Body>
                                <div>
                                    <div style={{width: '100%',display: 'flex',alignItems:'left',paddingTop:5}}>
                                        <div style={{width: '50%'}}>项目名称:&nbsp;&nbsp;{localStorage.getItem('name')}</div>
                                    </div>
                                    <div style={{width: '100%',display: 'flex',alignItems:'left',paddingTop:5}}>
                                        <div style={{width: '50%'}}>送检要求:&nbsp;&nbsp;{localStorage.getItem('request')}</div>
                                    </div>
                                    <div style={{width: '100%',display: 'flex',alignItems:'left',paddingTop:5}}>
                                        <div style={{width: '25%'}}>工号:&nbsp;&nbsp;</div>
                                        <Input style={{width: '75%'}}
                                                placeholder='工号'
                                                onPressEnter={(e) => this.searchstaff(e)}
                                                value={this.state.staffno}
                                        />
                                    </div>
                                    <div style={{width: '100%',display: 'flex',alignItems:'left',paddingTop:5}}>
                                        <div style={{width: '50%'}}>检验人:&nbsp;&nbsp;{this.state.staff}</div>
                                    </div>
                                    <div style={{width: '100%',display: 'flex',alignItems:'left',paddingTop:5}}>
                                        <div style={{width: '25%'}}>报废数量:&nbsp;&nbsp;</div>
                                        <Input
                                            style={{width: '75%'}}
                                            placeholder='报废数量'
                                            value={this.state.scrap_qyt}
                                            onChange={(e) => this.scrapChange(e)}
                                        />
                                    </div>
                                    <div style={{width: '100%',display: 'flex',alignItems:'left',paddingTop:5}}>
                                        <div style={{width: '25%'}}>备注:&nbsp;&nbsp;</div>
                                        <Input.TextArea 
                                            value={this.state.remark}
                                            placeholder='备注'
                                            style={{width: '75%'}}
                                            onChange={(e) => this.ChangeRemark(e)}
                                            // autoSize={{
                                            //     maxRows: 5,
                                            // }}
                                        />
                                    </div>
                                    <div style={{width: '100%', alignItems:'left',paddingTop:5}}>
                                        {this.buildvalueslist(localStorage.getItem('CTEXTBOX_QTY'))}
                                    </div>
                                    <div style={{width: '100%',display: 'flex',alignItems:'left',paddingTop:5}}>
                                        <div style={{width: '25%'}}>判断结果:&nbsp;&nbsp;</div>
                                        
                                        <div style={{width: '30%'}}>
                                            <Radio.Group 
                                                style={{width: '100%',alignItems:'left',paddingLeft:0}}
                                                onChange={(e) => this.resultChange(e)}
                                            >
                                                <Radio value={1}>ACC</Radio>
                                                <Radio value={2}>REJ</Radio>
                                            </Radio.Group>
                                        </div>
                                    </div>
                                    {/* <div style={{paddingTop:5}}>
                                        <Upload 
                                            customRequest={this.httpRequest4}
                                            action=''
                                        >
                                            <Button type="primary" icon={<UploadOutlined/>}>上传文件</Button>
                                        </Upload>
                                    </div>
                                        
                                    <div style={{paddingTop:5}}>
                                    <Table
                                        columns={this.state.cols}
                                        size='small'
                                        pagination={false}
                                        bordered
                                        />
                                    </div> */}
                                    
                                </div>
                            </Card.Body>
                    </Card>
                </div>
                
                <div 
                    style={{
                        overflow: 'scroll',
                        position: "fixed",
                        bottom: "10%", 
                        width: "100%",
                        top:'35%',
                        display:'flex',
                        flexWrap: 'wrap'
                    }}
                >
                </div>

                <div 
                    style={{position: 'absolute',
                        top: '40%', 
                        left: '42%'}}
                >
                    <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
                </div>
                   
                <div 
                    style={{ 
                        position: "fixed", 
                        bottom: "0", 
                        width: "100%",
                        height:'50px',
                        display:'flex',
                        flexWrap: 'wrap',
                        justifyContent:'space-around' 
                        }}
                    >
                    <Button type='primary' disabled={this.state.flag} style={{height:'50px',width: '100%'}} block onClick={this.confirm}>提交</Button>
                </div>
            </div>
        )
    }
}

const InspectionRecordsCom = createForm()(InspectionRecords);

export default connect( (arg) => {
    return { ...arg };
})(InspectionRecordsCom);