import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input,Modal,Checkbox, message } from 'antd';
import { Toast, Flex, View, List,Card } from 'antd-mobile';
import * as equipsampldata from '../../../services/equipsampldata';
import scanurl from '../../../assets/img/scan.png'
import Inherit from '../Inherit';

var key="1"
let tasks = []  //手动任务选择的频次
let arr1 = [] //存储待执行任务选择的频次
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
        window.callback.PressRight(url);
    }
};

window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
};



class EquipSampl extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            equipcode:'',//设备编号
            option: [],//任务
            displaycode: '',//展示设备编号
            displayname:'',//展示设备名称
            tempids: [],
        }
    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
      
        //自动聚焦输入框
        this.RequestFocus(() => {
            // this.UserCodeInput.select();
        })

        this.setState({ 
            equipcode:'',//设备编号
            option: [],//任务
        })

    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/EquipCheck/EquipCheckRecord");
    }
    //获取设备点检已执行任务
    GetData = () => {
        equipsampldata.GetAlreadyTasks(this.state.equipcode).then(res => {
            if(res == undefined) return
            if(res.Success) {
                if(res.data.length > 0){
                    let arr = []
                    res.data.forEach(item => {
                        arr.push({value:item.CID,label:`${item.CTASK_TAG}-----${item.CTEMP_NAME}------${item.CEMPOLYEE_NAME}` })
                    })
                    this.setState({displaycode:res.data[0].CWC_NO,displayname:res.data[0].CWC_NAME,option: arr})
                } else {
                    this.setState({
                        option: [],//任务
                        displaycode: '',//展示设备编号
                        displayname:'',//展示设备名称
                        tempids: [],
                    })
                }
            }
        })
    }

    //刷新数据
    Refresh() {
        this.setState({ 
            equipcode:'',//设备编号
            option: [],//任务
        })
    }

    //设备编号输入框值变化
    handleEquipChange = (e) => {
        this.setState({ equipcode: e.target.value })
    }

    //设备编号输入框回车
    handleEquipEnter = (e) => {
        if(this.state.equipcode == '') {
            message.error({
                content: '请扫描设备编号',
                style: {
                    marginTop: '20vh'
                }
            })

            this.setState({
                option: [],//任务
                displaycode: '',//展示设备编号
                displayname:'',//展示设备名称
                tempids: [],
            })
            return
        }
        this.GetData()
    }

    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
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

    //接收扫描条码数据
    UpLoadBarCodeText = (barcode) => {
            this.setState({ equipcode: barcode },()=>{
               
                if(barcode == '') {
                    message.error({
                        content: '请扫描设备编号',
                        style: {
                            marginTop: '20vh'
                        }
                    })
                    this.setState({
                        option: [],//任务
                        displaycode: '',//展示设备编号
                        displayname:'',//展示设备名称
                        tempids: [],
                    })
                    return
                }
                this.EquipCodeInput.blur()
                this.GetData()
            })
        
       
    }
    //开始点检
    confirm = () => {
        if(this.state.tempids.length <= 0) {
            message.error({
                content: '请选择任务',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
       
        localStorage.setItem('equipsamplcode',this.state.displaycode)
        localStorage.setItem('equipsamplname',this.state.displayname)
        localStorage.setItem('equipsampltempids',JSON.stringify(this.state.tempids))
       
        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/EquipCheck/EquipSampling');
            } else {
                this.goToSecondPage("填写明细", "/App/EquipCheck/EquipSampling");
            }
        }
        catch (exception) {
            Toast.info(exception.toString());
        }
    }


    ChangeSelect = (value) => {
        console.log(value);
        this.setState({tempids:value})
    }


    render() {
        return (
            <div style={{fontSize: 17}}>
                <div >
                    <div style={{ display: 'flex', padding: '10px 0', alignItems: 'center',justifyContent: 'center'  }}>
                    <View style={{ float: "left" }} >设备编号：</View>
                    <View >
                       
                        <Input
                            // disabled
                            style={{ width: "100%", fontSize: 17 }}
                            value={this.state.equipcode}
                            ref={ref => this.EquipCodeInput = ref}
                            placeholder="请输入编号或扫描设备编号"
                            onBlur={(e) => this.handleEquipEnter(e)}
                            onPressEnter={(e) => this.handleEquipEnter(e)}
                            onChange={event => this.handleEquipChange(event)}
                            allowClear
                            id={'EquipCodeInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan() }} />}
                        />
                    </View>
                    </div>
                    <Card>
                        <Card.Body>
                            <List>
                                {/* <List.Item extra={<span style={{color:'#000'}}>{Object.prototype.isPrototypeOf(implementobj) && Object.keys(implementobj).length === 0 ? '':implementobj.CWC_NO }</span>}>工站编号：</List.Item>
                                <List.Item extra={<span style={{color:'#000'}}>{Object.prototype.isPrototypeOf(implementobj) && Object.keys(implementobj).length === 0 ? '':implementobj.CWC_NAME}</span>}>工站名称：</List.Item> */}
                                <List.Item>设备编号：<span style={{color:'#669999'}}>{this.state.displaycode}</span></List.Item>
                                <List.Item>设备名称：<span style={{color:'#669999'}}>{this.state.displayname}</span></List.Item>
                                <List.Item extra={<span style={{color:'#000'}}></span>}>选择任务：</List.Item>
                                <Checkbox.Group style={{fontSize: 20,height: 350,overflow:'scroll',bottom: 100,}} onChange={this.ChangeSelect}>
                                {
                                    this.state.option.length > 0 && this.state.option.map(item => {
                                       return  <Checkbox  value={item.value}>{item.label}</Checkbox>
                                       })
                                }
                                </Checkbox.Group>
                               
                            </List>
                            
                        </Card.Body>
                    </Card> 
                    
                    
                </div>
                <div style={{ position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
                    <Button type='primary' style={{height:'50px'}} block onClick={this.confirm}>开始抽检</Button>
                </div>
            </div>
        )
    }
}

const EquipSamplCom = createForm()(EquipSampl);

export default connect( (arg) => {
    return { ...arg };
})(EquipSamplCom);