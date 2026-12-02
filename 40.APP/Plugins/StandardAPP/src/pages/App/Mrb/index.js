import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,Divider,Select,Tooltip,InputNumber ,Spin,Radio } from 'antd';
import {  View, List,Card,Modal,SearchBar, Toast  } from 'antd-mobile';
import { RightOutlined }from '@ant-design/icons'
import * as MrbServer from '../../../services/Mrb';
import scanurl from '../../../assets/img/scan.png'
import mo_lot from '../../../assets/img/molot.png'
import Inherit from '../Inherit';
import moment from 'moment';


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

var key = '0'

class MrbFrom extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            usercode:'',//员工编号
            username:'',//员工名称
            usercode1:'',//责任人编号
            username1:'',//责任人名称
            wipcode:'', //工单编号
            optionList:[],//工序选项
            process:'',//申请工序
            respon:'',//责任工序
            defectiveList:[],//不良原因选项
            defective:'',//不良原因
            cfinishTypeList:[],//生产板类型选项
            cfinishType:'',//生产板类型
            workmanshipList:[],//工艺选项
            workmanship:'',//工艺
            defectiveQty:'',//PNL不良数量
            defectiveNum:'',    //PC不良总数
            spinning:false,
            CITEMDATAS:[],//工单信息
            CITEM_NO:'',
            CITEM_TYPE:'',
            CITEM_NAME:'',
            CITEM_QTY:'',
            CITEM_PCS_QTY:'',
            CREMARK:''
        }
    }
    
    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        //接收服务中间件IP
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetProcessDatas()//获取工序
            this.GetReason()    //获取不良原因
            this.Getspecial()   //获取工艺
            this.GetBoardType() //获取板材类型
        };
            this.GetProcessDatas()//获取工序
            this.GetReason()    //获取不良原因
            this.Getspecial()   //获取工艺
            this.GetBoardType() //获取板材类型
        // 显示右边文本按钮
        this.ShowRightText("历史记录", "PressRight");
      
        //自动聚焦输入框
        this.RequestFocus(() => {
            this.UserCodeInput.select();
        })
        let docmHeight= document.documentElement.clientHeight  //默认屏幕高度
        // window.onresize监听页面高度的变化
        // window.onresize = ()=>{
        //     let showHeight= document.documentElement.clientHeight   //实时屏幕高度
        //     if(docmHeight > showHeight){
        //         this.setState({display: false})
                  
        //     }else{
        //         this.setState({display: true})                 
        //     }
            
        // }
        
    }
    //校验员工账号并返回员工名称
    GetEmpolyInfo(){
        MrbServer.GetUser(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log('责任人',res);
                localStorage.setItem('worksubmitexpires',`${this.state.usercode}|${res.data.Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data.UserName})
                this.UserCodeInput.focus()
                this.WipCodeInput.select()
            } else {
                this.UserCodeInput.select();
            }
        })
    }
        //校验责任人账号并返回员工名称
        GetEmpolyInfo1(){
            MrbServer.GetUser(this.state.usercode1).then(res => {
                if(res == undefined) return
                if(res.Success){
                    console.log('员工',res);
                    //localStorage.setItem('worksubmitexpires',`${this.state.usercode}|${res.data.Name}|${new Date().getTime()}|${2*60*60*1000}`)
                    this.setState({username1: res.data.UserName})
                    this.UserCodeInput1.focus()
                    this.WipCodeInput.select()
                } else {
                    this.UserCodeInput1.select();
                }
            })
        }
    //获取工单数据
    GetInfoByNo(){
        MrbServer.GetMoDatas(this.state.wipcode).then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log('工单信息',res);
                this.setState({
                    CITEM_NAME:res.data[0].CPROCESS_NAME, 
                    CITEM_QTY:res.data[0].CQTY,    
                    CITEM_PCS_QTY:res.data[0].CPCS_QTY,
                    CITEM_NO:res.data[0].CWIP_NO,
                    CITEM_TYPE:res.data[0].CITEM_NAME
                })
                this.WipCodeInput.focus();
            } else {
                this.WipCodeInput.select();
            }
        })
    }
    //获取工序
    GetProcessDatas(){
        MrbServer.GetProcessDatas().then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log('工序',res);
                this.setState({
                    optionList:res.data
                })            
            } 
        })
    }
    //获取不良原因
    GetReason(){
        MrbServer.GetReason().then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log('不良原因',res);
                this.setState({
                    defectiveList:res.data
                })
                
            } 
        })
    }
    //获取工艺
    Getspecial(){
        MrbServer.Getspecial().then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log('工艺',res);
                this.setState({
                    workmanshipList:res.data
                })
                
            } 
        })
    }
    //获取板材类型
    GetBoardType(){
        MrbServer.GetBoardType().then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log('板材类型',res);
                this.setState({
                    cfinishTypeList:res.data
                })
                
            } 
        })
    }
    // PressRight(url) {
    //     // console.log(url);
    //     this.goToSecondPage("历史记录", "/App/WorkSubmit/WorkSubmitRecord");
    // }
    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1'){
            key='1'
        }else if(index=='2'){
            key='2'
        }else if(index=='3'){
            key='3'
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
        // alert(barcode)
        if(key == '1'){
            this.setState({ usercode: barcode },() => {
                this.GetEmpolyInfo()
            })
        } else if(key == '2') {
            if(this.state.username == '') {
                message.error( {
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.setState({username1:''})
                this.UserCodeInput.select()
                return
            }
            this.setState({ usercode1: barcode },() => {
                
                this.GetEmpolyInfo1()
            })
        } else if(key == '3') {
            if(this.state.username == ''||this.state.username1 == '') {
                message.error( {
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.setState({wipcode:''})
                this.UserCodeInput1.select()
                return
            }
            this.setState({ wipcode: barcode },() => {
                
                this.GetInfoByNo()
            })
        } 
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
        //责任人账号输入框回车
        handleUserEnter1 = (e) => {
            if(this.state.usercode1 == '') {
                message.error( {
                    content: '请输入责任人账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            }
    
            this.GetEmpolyInfo1()
    
        }
    //员工账号输入框值改变
    handleUserChange = (e) => {
        // console.log('员工账号',e);
        this.setState({usercode: e.target.value})
    }
        //责任人账号输入框值改变
        handleUserChange1 = (e) => {
            // console.log('员工账号',e);
            this.setState({usercode1: e.target.value})
        }
    //工单编号输入框回车
    handleWipEnter = (e) => {

        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({wipcode:''})
            this.UserCodeInput.select()
            return
        }
        if(this.state.wipcode == '') {
            message.error( {
                content: '请输入工单号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.GetInfoByNo()

    }
    
    //工单编号输入框值改变
    handleWipChange = (e) => {
        this.setState({wipcode: e.target.value})
    }
    //选择申请工序
    processChange = (value) => {
        console.log(value);
        this.setState({
            process:value
        })
    }
    //选择责任工序
    responChange=(value)=>{
        console.log(value); 
        this.setState({
            respon:value
        })
    }
    //选择不良原因
    defectiveChange=(value)=>{
        console.log(value);
        this.setState({
            defective:value
        })
    }
    //选择板材类型 
    cfinishTypeChange=(value)=>{
        console.log(value);
        this.setState({
            cfinishType:value
        })
    }
    //选择工艺 
    workmanshipChange=(value)=>{
        console.log(value);
        this.setState({
            workmanship:value
        })
    }
    // //备注
    ChangeRemark = (e) => {
        //console.log(e.target.value);
        //console.log(this.state.CREMARK);
        this.setState({CREMARK: e.target.value})
    } 

    //开工/完工 
    confirm = () => {
        console.log('324',this.state.defectiveQty);
        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({wipcode:''})
            this.UserCodeInput.select()
            return
        }
        if(this.state.username1 == '') {
            message.error( {
                content: '请输入责任人账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({wipcode:''})
            this.UserCodeInput1.select()
            return
        }
        if(this.state.wipcode == '') {
            message.error( {
                content: '请输入工单号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.process == '') {
            message.error( {
                content: '请选择申请工序',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.respon == '') {
            message.error( {
                content: '请选择责任工序',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.defective == '') {
            message.error( {
                content: '请选择不良原因',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.cfinishType == '') {
            message.error( {
                content: '请选择板材类型',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.workmanship == '') {
            message.error( {
                content: '请选择工艺',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        // if(this.state.defectiveNum == '') {
        //     message.error( {
        //         content: '请输入不良数量',
        //         style: {
        //             marginTop: '20vh'
        //         }
        //     })
        //     return
        // }
        let json={
            "CORDER_NO":this.state.wipcode,
            "CSUBMIT_USER":this.state.usercode,
            "CSUBMIT_PROCESS_ID":this.state.process,
            "CDUTY_PROCESS_ID":this.state.respon,
            "CNG_QTY":this.state.defectiveQty,
            "CREASON_ID":this.state.defective,
            "CPRODUCTION_BOARD_ID":this.state.cfinishType,
            "CSPECIAL_HANDLE_ID":this.state.workmanship,
            "CREMARK":this.state.CREMARK,
            "CPCS_NG_QTY":this.state.defectiveNum,
            "CDUTY_USER":this.state.usercode1
        }
        console.log('提交',json);
        this.setState({spinning:true},()=>{
            MrbServer.WorkSubmitSave(json).then(res => {
                this.setState({spinning:false})
                if(res == undefined) return 
                if(res.Success){
                    console.log('返回',res);
                    this.setState({ 
                        usercode:'',//员工编号
                        username:'',//员工名称
                        usercode1:'',//责任人编号
                        username1:'',//责任人名称
                        wipcode:'', //工单编号
                        optionList:[],//工序选项
                        process:'',//申请工序
                        respon:'',//责任工序
                        defectiveList:[],//不良原因选项
                        defective:'',//不良原因
                        cfinishTypeList:[],//生产板类型选项
                        cfinishType:'',//生产板类型
                        workmanshipList:[],//工艺选项
                        workmanship:'',//工艺
                        defectiveQty:'',//PNL不良数量
                        defectiveNum:'',    //PC不良总数
                        spinning:false,
                        CITEMDATAS:[],//工单信息
                        CITEM_NO:'',
                        CITEM_TYPE:'',
                        CITEM_NAME:'',
                        CITEM_QTY:'',
                        CITEM_PCS_QTY:'',
                        CREMARK:''
                    })
                    Toast.info(res.msg)
                } 
            })
        })
       
        
    }
        //重置数据
        reset=()=> {
            this.setState({ 
                usercode:'',//员工编号
                username:'',//员工名称
                usercode1:'',//责任人编号
                username1:'',//责任人名称
                wipcode:'', //工单编号
                optionList:[],//工序选项
                process:'',//申请工序
                respon:'',//责任工序
                defectiveList:[],//不良原因选项
                defective:'',//不良原因
                cfinishTypeList:[],//生产板类型选项
                cfinishType:'',//生产板类型
                workmanshipList:[],//工艺选项
                workmanship:'',//工艺
                defectiveQty:'',//PNL不良数量
                defectiveNum:'',    //PC不良总数
                spinning:false,
                CITEMDATAS:[],//工单信息
                CITEM_NO:'',
                CITEM_TYPE:'',
                CITEM_NAME:'',
                CITEM_QTY:'',
                CITEM_PCS_QTY:'',
                CREMARK:''
            })
        }

    render() {
        return (
            <div 
                style={{height:'100%'}}
                // style={{
                //     width:'100%',
                //     bottom:'26%',
                //     display:'flex',
                //     // height: '100%',
                //     position: "fixed",
                // }}
            >   
                <div  style={{height:'60%'}}>
                    <Card >
                            <Card.Body style={{height:'90vh',overflow: 'scroll'}}>
                                <div>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                        <View style={{  width: "35%",fontSize:18 }} >员工账号：</View>
                                        <Input
                                            // disabled
                                            style={{ width: "65%", }}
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
                                    </View>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                        <View style={{  width: "35%",fontSize:18, }} >员工名称：</View>
                                        <View style={{  fontSize:18,color:'#669999' }} >{this.state.username}</View>
                                    </View>
                                    
                                </div>
                                <div>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                        <View style={{  width: "35%",fontSize:18 }} >责任人账号：</View>
                                        <Input
                                            // disabled
                                            style={{ width: "65%", }}
                                            value={this.state.usercode1}
                                            ref={ref => this.UserCodeInput1 = ref}
                                            placeholder="责任人账号"
                                            onBlur={(e) => this.handleUserEnter1(e)}
                                            onPressEnter={(e) => this.handleUserEnter1(e)}
                                            onChange={event => this.handleUserChange1(event)}
                                            allowClear
                                            id={'UserCodeInput1'}
                                            suffix={<img src={scanurl} width="25" height="25"
                                                onClick={() => { this.onscan('2') }} />}
                                        />
                                    </View>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                        <View style={{  width: "35%",fontSize:18, }} >责任人名称：</View>
                                        <View style={{  fontSize:18,color:'#669999' }} >{this.state.username1}</View>
                                    </View>
                                    
                                </div>
                                        
                                <div>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                        <View style={{  width: "35%",fontSize:18 }} >工单编号：</View>
                                        <Input
                                            // disabled
                                            style={{ width: "65%", }}
                                            value={this.state.wipcode}
                                            ref={ref => this.WipCodeInput = ref}
                                            placeholder="工单编号"
                                            onBlur={(e) => this.handleWipEnter(e)}
                                            onPressEnter={(e) => this.handleWipEnter(e)}
                                            onChange={event => this.handleWipChange(event)}
                                            allowClear
                                            id={'WipCodeInput'}
                                            addonAfter={<img src={scanurl} width="25" height="25"
                                                onClick={() => { this.onscan('3') }} />}   
                                        />
                                    </View>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                        <View style={{  width: "35%",fontSize:18 }} >申请工序：</View>
                                        <Select
                                            showSearch
                                            optionFilterProp="children"
                                            style={{ width: "65%", }}
                                            value={this.state.process}
                                            onChange={this.processChange}
                                        >
                                            {
                                                this.state.optionList.length > 0 && this.state.optionList.map(item => {
                                                    return <Select.Option  value={item.CID}>{`${item.CPROCESS_NO}&${item.CPROCESS_NAME}`}</Select.Option>
                                                })
                                            }
                                            
                                        </Select>
                                    </View>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                        <View style={{  width: "35%",fontSize:18 }} >责任工序：</View>
                                        <Select
                                            showSearch 
                                            optionFilterProp="children" 
                                            style={{ width: "65%", }}
                                            value={this.state.respon}
                                            onChange={this.responChange}
                                        >
                                            {
                                                this.state.optionList.length > 0 && this.state.optionList.map(item => {
                                                    return <Select.Option  value={item.CID}>{`${item.CPROCESS_NO}&${item.CPROCESS_NAME}`}</Select.Option>
                                                })
                                            }
                                            
                                        </Select>
                                    </View>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                        <View style={{  width: "35%",fontSize:18 }} >不良原因：</View>
                                        <Select
                                            showSearch 
                                            optionFilterProp="children" 
                                            style={{ width: "65%", }}
                                            value={this.state.defective}
                                            onChange={this.defectiveChange}
                                        >
                                            {
                                                this.state.defectiveList.length > 0 && this.state.defectiveList.map(item => {
                                                    return <Select.Option  value={item.CID}>{item.CNG_REASON_NAME}</Select.Option>
                                                })
                                            }
                                            
                                        </Select>
                                    </View>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                        <View style={{  width: "35%",fontSize:18 }} >板材类型：</View>
                                        <Select
                                            style={{ width: "65%", }}
                                            value={this.state.cfinishType}
                                            onChange={this.cfinishTypeChange}
                                        >
                                            {
                                                this.state.cfinishTypeList.length > 0 && this.state.cfinishTypeList.map(item => {
                                                    return <Select.Option  value={item.CID}>{item.CTYPE_NAME}</Select.Option>
                                                })
                                            }
                                            
                                        </Select>
                                    </View>
                                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                        <View style={{  width: "35%",fontSize:18 }} >特殊工艺：</View>
                                        <Select
                                            style={{ width: "65%", }}
                                            value={this.state.workmanship}
                                            onChange={this.workmanshipChange}
                                        >
                                            {
                                                this.state.workmanshipList.length > 0 && this.state.workmanshipList.map(item => {
                                                    return <Select.Option  value={item.CID}>{item.CNAME}</Select.Option>
                                                })
                                            }
                                            
                                        </Select>
                                    </View>
                                    <View style={{  width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10,}}>
                                        <View style={{  width: "35%",fontSize:18 }} >PNL数量：</View>
                                            <InputNumber
                                                // id="input"
                                                formatter={(value) => `${value}`}
                                                parser={(value) =>  /^\d+$/.test(value)?value:0}
                                                //disabled={this.state.CIS_LOCK_NUMBER == 'Y'?true:false}
                                                min={0}
                                                style={{ width: "55%", }}
                                                value={this.state.defectiveQty}
                                                ref={ref => this.defectiveQtyInput = ref}
                                                placeholder="请输入本次PNL不良数量"
                                                onChange={event => this.setState({
                                                    defectiveQty: event
                                                })}
                                                allowclear
                                            />
                                            <View style={{  width: "10%",fontSize:18 }} >PNL</View>
                                            
                                    </View>
                                    <View style={{  width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10,}}>
                                        <View style={{  width: "35%",fontSize:18 }} >PCS总数：</View>
                                            <InputNumber
                                                // id="input"
                                                formatter={(value) => `${value}`}
                                                parser={(value) =>  /^\d+$/.test(value)?value:0}
                                                //disabled={this.state.CIS_LOCK_NUMBER == 'Y'?true:false}
                                                min={0}
                                                style={{ width: "55%", }}
                                                value={this.state.defectiveNum}
                                                ref={ref => this.defectiveNumInput = ref}
                                                placeholder="请输入本次PCS不良总数量"
                                                onChange={event => this.setState({
                                                    defectiveNum: event
                                                })}
                                                allowclear
                                            />
                                            <View style={{  width: "10%",fontSize:18 }} >PCS</View>
                                            
                                    </View>
                                    {/* <View style={{  width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10,}}>
                                        <View style={{  width: "35%",fontSize:18 }} >不良单位：</View>
                                        <Radio.Group  style={{ width: "65%", }} onChange={e=>{this.setState({utill:e.target.value})}} value={this.state.utill}>
                                            <Radio.Button  value={'PNL'}>PNL</Radio.Button>
                                            <Radio.Button  value={'PCS'}>PCS</Radio.Button>
                                        </Radio.Group>
                                    </View> */}
                                    <View style={{  width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10,}}>
                                        <View style={{  width: "35%",fontSize:18 }} >备注：</View>
                                            <Input.TextArea 
                                                value={this.state.CREMARK}
                                                placeholder='备注'
                                                style={{width: '65%'}}
                                                onChange={(e) => this.ChangeRemark(e)}
                                                // autoSize={{
                                                //     maxRows: 5,
                                                // }}
                                            />
                                    </View>
                                </div>
                                
                            </Card.Body>

                    </Card>
                </div>
                {/* 卡片 */}
                <div  >
                    <Card >
                        <Card.Header
                            title={
                                <div style={{ color: '#5CACEE', fontWeight: 'bold' }}>工单信息</div>
                            }
                        />
                        <Card.Body style={{marginBottom:'50px'}}>
                            <div style={{ marginTop: '10px' }}>产品编码：{this.state.CITEM_NO}</div>
                            <div style={{ marginTop: '10px' }}>产品类型：{this.state.CITEM_TYPE}</div>
                            <div style={{ marginTop: '10px' }}>当前工序：{this.state.CITEM_NAME}</div>   
                            <div style={{ marginTop: '10px' }}>PNL数量：{this.state.CITEM_QTY}</div>
                            <div style={{ marginTop: '10px' }}>PCS数量：{this.state.CITEM_PCS_QTY}</div>
                        </Card.Body>

                    </Card>
                    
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
                    <Button type='primary' disabled={this.state.spinning}  style={{height:'50px',width: '45%'}} block onClick={this.confirm}>提交</Button>
                    <Button  disabled={this.state.spinning}  style={{height:'50px',width: '45%'}} block onClick={this.reset}>重置</Button>
                </div>
                <div 
                    style={{position: 'absolute',
                        top: '40%', 
                        left: '42%'}}
                >
                    <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
                </div>
            </div>
        )
    }
}

const MrbScrap = createForm()(MrbFrom);

export default connect( (arg) => {
    return { ...arg };
})(MrbScrap);