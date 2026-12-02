import React from 'react';
import { connect, useParams } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin,Modal,DatePicker, InputNumber} from 'antd';
import {  View, List,Card,Modal as Modal1 } from 'antd-mobile';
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

class PhyInputs extends Inherit {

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
            remark:'',
            flag:false,
            rowResult: '',//检验结果
            dispose: '',//不合格处理方式
            // disabled:false,//不合格处理方式是否禁止选择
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
        this.GetTestItemById()
    };
    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(process.env.NODE_ENV == 'development'){
            this.GetTestItemById()
        }
    }

    //获取测试项目
    GetTestItemById = ()=>{
        this.setState({spinning:true})
        PhyInputdata.GetTestItemById(localStorage.getItem('phyid')).then(res => {
            this.setState({spinning:false})
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
               this.setState({data: res.data})
            }
        })
    }

    // //备注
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
            }, 5000);
        }
        if(this.state.usercode == ''){
            message.error('请输入员工账号')
            return
        }
        let  num = 0
        this.state.data.forEach(ele => {
            if(!ele.CINPUT_VALUE){
                num++
            }
        })
        if(num > 0){
            message.error('项目录入数值不能为空')
            return
        }
       this.Postdata(this.state.data)
        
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

    render() {
        return (
            <div>
                <div style={{height: '100%'}}>
                    <Card style={{height: '100%'}}>
                            <Card.Body>
                                <div>
                                    <div style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                        <div style={{width: '20%'}}>员工账号:</div>
                                        <Input
                                            // disabled
                                            style={{ width: "80%", }}
                                            value={this.state.usercode}
                                            ref={ref => this.UserCodeInput = ref}
                                            placeholder="员工账号"
                                            onBlur={(e) => this.handleUserEnter(e)}
                                            onPressEnter={(e) => this.handleUserEnter(e)}
                                            onChange={event => this.handleUserChange(event)}
                                            allowClear
                                            id={'UserCodeInput'}
                                            suffix={<img src={scanurl} width="25" height="25"
                                                onClick={() => { this.onscan('1') }} />}
                                        />
                                    </div>
                                    
                                    <div style={{paddingTop: 20}}>
                                        <Input.TextArea 
                                            value={this.state.remark}
                                            placeholder='备注'
                                            style={{width: '100%'}}
                                            onChange={(e) => this.ChangeRemark(e)}
                                            // autoSize={{
                                            //     maxRows: 5,
                                            // }}
                                        />
                                    </div>
                            
                                
                                </div>
                                <Divider style={{borderBottom:'1px solid #000000'}} />
                                
                                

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
                    
                    {
                        this.state.data.length > 0 && this.state.data.map((item,index) => {
                            return (
                                    <Card style={{flex: '50%'}}>
                                        <Card.Header
                                            style={{ backgroundColor: '#F5F5F5',color: '#fff' }}
                                            title={item.CTEMPLATE_ITEM_NAME}
                                        />
                                        <Card.Body>
                                            <div style={{paddingTop: 10}}>
                                                <span>项目描述：</span>
                                                <span>{item.CTEMPLATE_ITEM_DESC}</span>
                                            </div>
                                            <div style={{paddingTop: 10}}>
                                                <span>取样位置：</span>
                                                <span>{item.CPOSITION}</span>
                                            </div>
                                            <div style={{paddingTop: 10}}>
                                                <span>录入数值：</span>
                                                <Input
                                                    value={item.CINPUT_VALUE}
                                                    style={{width: '70%'}}
                                                    onChange={(e) => this.ChangeInput(e,item)}
                                                />
                                            </div>
                                            <div style={{paddingTop: 10}}>
                                                <span>送检要求：</span>
                                                <Input.TextArea
                                                    value={item.CSUBMIT_REQUEST}
                                                    placeholder='送检要求'
                                                    style={{width: '70%'}}
                                                    onChange={(e) => this.ChangeRequest(e,item)}
                                                />
                                            </div>
                                        </Card.Body>
                                    </Card>
                            )
                        })
                    }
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

const PhyInputsCom = createForm()(PhyInputs);

export default connect( (arg) => {
    return { ...arg };
})(PhyInputsCom);