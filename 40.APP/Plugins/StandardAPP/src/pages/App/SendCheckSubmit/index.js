import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,Divider,Select,Tooltip,Spin,Modal,DatePicker,InputNumber,Radio,notification } from 'antd';
import {  View,Card,Modal as Modal1,SearchBar,Checkbox  } from 'antd-mobile';
import { RightOutlined }from '@ant-design/icons'
import * as sendchecksubmit from '../../../services/sendchecksubmit';
import scanurl from '../../../assets/img/scan.png'
import mo_lot from '../../../assets/img/molot.png'
import Inherit from '../Inherit';
import moment from 'moment';
import Item from 'antd/lib/list/Item';

var key = '1'
const CheckboxItem = Checkbox.CheckboxItem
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



class SendCheckSubmit extends Inherit {

    constructor(props) {
        super(props)
        this.state = {
            usercode:'',//员工编号
            username:'',//员工名称
            CWC_ID:'',//设备ID
            equipcode:'',//设备编号
            equipname:'',//设备名称
            equipList:[],//设备选项
            optionList:[],//工序选项
            modalList:[],//模板选项
            modal:'',//模板
            processno:'',//工序编号
            processname:'',//工序名称
            processid:'',//工序id
            remark:'',//备注
            spinning:false,
            poDatas:[],
            showSearch:false,
            wipcode:'',//工单
            inputValue:'',//工单弹窗搜索
            processinput:'',//工序弹窗搜索
            showprocess:false,
            testitem:'',//测试项目
            testList:[],//测试项目选项
            unit:'',//单位
            getlocation:'',
            inspectqty:0,
            request:'',
            remark:'',
            CINSPECTION_TYPE:'1',
            showItem: false,//测试弹窗
            testiteminput: '',//弹窗内部搜索
            orderArr:[],//弹窗内部选择
        }
    }

    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1'){
            key='1'
        }else if(index=='2'){
            key='2'
        }  else if(index == '3'){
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
        if(key == '1') {
            this.setState({ usercode: barcode },() => {
                this.GetEmpolyInfo()
            })
        } else if(key == '2'){
            this.setState({processno:barcode},()=>{
                this.GetProcessByNo()
            })
        } else if(key == '3'){
            let str = barcode
            if(barcode.slice(-2) == '-A' || barcode.slice(-2) == '-B'){
                str = barcode.slice(0,-2)
            }
            this.setState({wipcode: str},()=>{
                this.GetInfoByNo()
            })
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
        
        //自动聚焦输入框
        this.RequestFocus(() => {
            this.UserCodeInput.select();
        })
        if(localStorage.getItem('secdChecksexpires') != null){
            const expires = localStorage.getItem('secdChecksexpires').split('|')
            if(new Date().getTime() - expires[2] > expires[3]) {
                this.setState({usercode:'',username:''})
            } else {
                console.log('111',expires);
                this.setState({usercode:expires[0],username:expires[1]},()=>{
                })
            }
        }
        if(localStorage.getItem('secdChecksprocess') != null){
            const procssed = localStorage.getItem('secdChecksprocess')
            this.setState({processid: procssed.split(";")[0],processno: procssed.split(";")[1],processname: procssed.split(";")[2]},()=>{
                this.GetWcListByProcess()
            })
        }
        let docmHeight= document.documentElement.clientHeight  //默认屏幕高度
        // window.onresize监听页面高度的变化
        window.onresize = ()=>{
            let showHeight= document.documentElement.clientHeight   //实时屏幕高度
            if(docmHeight > showHeight){
                this.setState({display: false})
                  
            }else{

                this.setState({display: true})
                    
            }
            
        }
        
    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/SendCheckSubmit/Record");
    }

    //校验员工账号并返回员工名称
    GetEmpolyInfo(){
        sendchecksubmit.GetEmpolyInfo(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){
                localStorage.setItem('secdChecksexpires',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
                document.getElementById('ProcessInput').select()
            } else {
                this.UserCodeInput.select();
            }
        })
    }

    //工序弹窗数据
    GetProcessList(){
        sendchecksubmit.GetProcessList(this.state.processinput).then(res => {
            if(res == undefined) return
            if(res.Success){
                this.setState({optionList: res.data})
            } else {
                this.UserCodeInput.select();
            }
        })
    }

    //扫描工序获取数据
    GetProcessByNo(){
        
        sendchecksubmit.GetProcessByNo(encodeURIComponent(this.state.processno)).then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log(res);
                
                this.setState({processid: res.data.CID,processname:res.data.CPROCESS_NAME},()=>{
                    this.GetWcListByProcess()
                    // document.getElementById('EquipCodeInput').select()
                    localStorage.setItem('secdChecksprocess',`${this.state.processid};${this.state.processno};${this.state.processname}`)
                })
            }
        })
    }

    //通过工序获取设备
    GetWcListByProcess(){
        sendchecksubmit.GetWcListByProcess(this.state.processid,'').then(res => {
            if(res == undefined) return
            if(res.Success){
                // if(res.data.length <= 0){
                //     message.error( {
                //         content: '该工序下还未绑定设备',
                //         style: {
                //             marginTop: '20vh'
                //         }
                //     })
                // }
                this.setState({equipList: res.data})
            } 
        })
    }

    //工单弹窗数据
    GetMoByProcess(){
        sendchecksubmit.GetMoByProcess(this.state.processid,this.state.inputValue).then(res => {
            if(res == undefined) return
            if(res.Success){
                this.setState({poDatas: res.data})
            } 
        })
    }

    //扫描工单获取数据
    GetInfoByNo(){
        if (!this.state.wipcode) return
        let str = this.state.wipcode
        if(this.state.wipcode.slice(-2) == '-A' || this.state.wipcode.slice(-2) == '-B'){
            str = this.state.wipcode.slice(0,-2)
        }
        sendchecksubmit.GetInfoByNo(str).then(res => {
            if(res == undefined) return
            if(res.Success){
               message.success(res.msg ? res.msg : '扫描成功')
                this.setState({unit:res.data.CUNIT},()=>{
                    this.GetTestItemByProcess()
                    document.getElementById('TestItemInput').select()
                })
                
            }else{
                message.error(res.msg ? res.msg : '扫描失败')
            }
        })
    }

    //通过工序获取测试项目
    GetTestItemByProcess(){
        sendchecksubmit.GetTestItemByProcess(this.state.processid,this.state.testiteminput).then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log(res);
                this.setState({testList: res.data})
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

    //工序输入框回车
    handleProcessEnter = (e) => {

        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        if(this.state.process == '') {
            message.error( {
                content: '请输入工序',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        // this.GetProcessList()

    }

    //工序输入框值改变
    handleProcessChange = (e) => {
        this.setState({process: e.target.value})
    }

    //工序弹窗
    changeprocesspiker = () =>  {
        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.UserCodeInput.select()
            return
        }
        this.setState({showprocess: true},() => {
            this.GetProcessList()
        })
    }
    //搜索框输入
    onChangeprocess = (value) => {
        this.setState({processinput:value})
    }
    //取消搜索
    clearprocess = () => {
        this.setState({ processinput: '' });
    };
    //弹窗内部搜索
    searchPS = (value) => {
        this.GetProcessList()
    }
    //关闭弹窗
    closeprocess = () => {
        this.setState({showprocess: false})
    }
    //选择工序
    onSelectPS = (item) =>{
        console.log(item);
        this.setState({processno: item.CPROCESS_NO,showprocess: false},() => {
            this.GetProcessByNo()
        })
    }
    //选择设备
    equipChange = (e) => {
        this.setState({equipcode: e})
        this.WipCodeInput.select()
    }

    //工单输入框回车
    handleProcessEnter = (e) => {

        if(this.state.username == '') {
            message.error( {
                content: '请扫描员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        if(this.state.process == '') {
            message.error( {
                content: '请输入工单',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        // this.GetEmpolyInfo()

    }

    //工单输入框回车
    handleWipEnter = (e) => {
        if(!e.target.value)  return

        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        if(this.state.process == '') {
            message.error( {
                content: '请输入工序',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        let str = this.state.wipcode
        if(this.state.wipcode.slice(-2) == '-A' || this.state.wipcode.slice(-2) == '-B'){
            str = this.state.wipcode.slice(0,-2)
        }
        this.setState({wipcode: str})
        this.GetInfoByNo()
        // this.GetProcessList()

    }

    //工单输入框值改变
    // handleProcessChange = (e) => {
    //     this.setState({wipcode: e.target.value})
    // }
    
    //工单弹窗
    changepiker = () =>  {
        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.UserCodeInput.select()
            return
        }
        if(this.state.processid == '') {
            message.error( {
                content: '请选择工序',
                style: {
                    marginTop: '20vh'
                }
            })
            this.ProcessInput.select()
            return
        }
        // if(this.state.equipcode == '') {
        //     message.error( {
        //         content: '请选择设备编号',
        //         style: {
        //             marginTop: '20vh'
        //         }
        //     })
        //     document.getElementById('EquipCodeInput').select()
        //     return
        // }
        this.setState({showSearch: true},() => {
            this.GetMoByProcess()
        })
    }
    //搜索框输入
    onChangeSearchTxt = (value) => {
        this.setState({inputValue:value})
    }
    //取消搜索
    clear = () => {
        this.setState({ inputValue: '' });
    };
    //弹窗内部搜索
    searchPO = (value) => {
        this.GetMoByProcess()
    }
    //关闭弹窗
    closeSearch = () => {
        this.setState({showSearch: false})
    }
    //选择工单
    onSelectPO = (item) =>{
        console.log(item);
        this.setState({wipcode: item.CMO_LOT,showSearch: false},() => {
            this.GetInfoByNo()
            
        })
    }

    //选择测试项目
    // testChange = (e) => {
    //     this.setState({testitem: e})
    //     document.getElementById('GetLocaInput').select()
    // }
    //测试弹窗
    changepikeritem = () =>  {
        this.setState({showItem: true},() => {
            this.GetTestItemByProcess()
        })
    }

    //测试项目弹窗内部搜索
    searchPT = (value) => {
        this.GetTestItemByProcess()
    }
    //测试项目弹窗内部选择
    onSelectPT = (e,item) =>{

        let arr = this.state.orderArr
        if(e.target.checked) {
            arr.push(item)
        } else {
            arr.splice(arr.findIndex(v=>v.CID == item.CID),1)
        }
        

        this.setState({orderArr:arr})
    }

    //测试项目选完确定
    OK=()=>{
        // console.log(this.state.orderArr);
        if(this.state.orderArr.length <= 0){
            message.error('请选择测试项目')
            return
        }
        const result = this.state.orderArr.reduce((acc, curr) => {
            const index = acc.findIndex((item) => item.CID === curr.CID)
            if (index < 0) {
                acc.push(curr)
            }
            return acc
        }, [])
        let string = ''
        this.state.orderArr.forEach(item => {
            string += `${item.CITEM_NAME};`
        })
        this.setState({showItem: false,orderArr:result,testitem:string})
    }
    //取样位置
    ChangeLocation = (e,ele) => {
        let arr = []
        this.state.orderArr.forEach(item => {
            if(ele.CID == item.CID){
                item.CPOSITION = e.target.value
            }
            arr.push(item)
        })
        this.setState({orderArr: arr})
    }
    //送检要求
    ChangeRequest = (e,ele) => {
        let arr = []
        this.state.orderArr.forEach(item => {
            if(ele.CID == item.CID){
                item.CSUBMIT_REQUEST = e.target.value
            }
            arr.push(item)
        })
        this.setState({orderArr: arr})
    }

    //删除
    delwip = (e,record) => {
        let arr = []
        this.state.orderArr.forEach(item =>{
            // if(JSON.stringify(item) != JSON.stringify(record)) {
            //     arr.push(item)
            // }
            if(item.CID != record.CID){
                arr.push(item)
            }
        })
        this.setState({orderArr:arr})
    }

    //提交数据
    confirm = () => {
        
        if(!this.state.flag){
            this.setState({flag: true})
            setTimeout(() => {
                this.setState({flag: false})
            }, 5000);
        }

        if(this.state.username == ''|| this.state.username == null || this.state.username == undefined){
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        if(this.state.processid == ''|| this.state.processid == null || this.state.processid == undefined){
            message.error( {
                content: '请选择工序',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        

        // if(this.state.wipcode == ''|| this.state.wipcode == null || this.state.wipcode == undefined){
        //     message.error( {
        //         content: '请选择工单',
        //         style: {
        //             marginTop: '20vh'
        //         }
        //     })
        //     return
        // }

        if(this.state.CINSPECTION_TYPE == ''|| this.state.CINSPECTION_TYPE == null || this.state.CINSPECTION_TYPE == undefined){
            message.error( {
                content: '请选择类型',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        if(this.state.inspectqty == ''|| this.state.inspectqty == null || this.state.inspectqty == undefined){
            message.error( {
                content: '请输入送检数量',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.orderArr.length <= 0){
            message.error( {
                content: '请选择测试项目',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        let arr = []
        this.state.orderArr.forEach(item =>{
            arr.push( {
                "CTEMPLATE_ITEM_ID": item.CID, /*测试项目CID*/
                "CPOSITION": item.CPOSITION, /*取样*/
                "CSUBMIT_REQUEST": item.CSUBMIT_REQUEST
             })
        })
        let json ={  
            "InspectInfo": {
                "CPROCESS_ID":this.state.processid,
                "CINSPECT_TYPE": this.state.CINSPECTION_TYPE,
                "CWC_ID":0,
                // "CTEST_ITEM_NAME":this.state.testitem, /*测试项目*/
                // "CTEST_ITEM_ID":this.state.testitem, /*测试项目*/
                "CSCAN_BARCODE":this.state.wipcode,
                "CSUBMIT_QTY":this.state.inspectqty, /*送检数量*/
                "CUNIT":this.state.unit,
                "CSUBMIT_USER":this.state.usercode,
                // "CPOSITION":this.state.getlocation, /*取样*/
                // "CSUBMIT_REQUEST":this.state.request,
                "CSUBMIT_REMARK":this.state.remark,
            },
            "InspectItems": arr
        }
        if (!this.state.wipcode) {

            sendchecksubmit.SaveList2(json).then(res => {
                if(res == undefined) return
                if(res.Success){
                    message.success(res.msg)
                    this.setState({
                        CWC_ID:'',//设备ID
                        equipcode:'',//设备编号
                        equipname:'',//设备名称
                        equipList:[],//设备选项
                        optionList:[],//工序选项
                        modalList:[],//模板选项
                        modal:'',//模板
                        processno:'',//工序编号
                        processname:'',//工序名称
                        processid:'',//工序id
                        remark:'',//备注
                        spinning:false,
                        poDatas:[],
                        showSearch:false,
                        wipcode:'',//工单
                        inputValue:'',//工单弹窗搜索
                        processinput:'',//工序弹窗搜索
                        showprocess:false,
                        testitem:'',//测试项目
                        testList:[],//测试项目选项
                        unit:'',//单位
                        getlocation:'',
                        inspectqty:0,
                        request:'',
                        remark:'',
                        orderArr:[],
                    })
                    // this.setState({testList: res.data})
                } 
            }) 
        }else{
            sendchecksubmit.Save(json).then(res => {
                if(res == undefined) return
                if(res.Success){
                    console.log(res);
                    message.success(res.msg)
                    this.setState({
                        CWC_ID:'',//设备ID
                        equipcode:'',//设备编号
                        equipname:'',//设备名称
                        equipList:[],//设备选项
                        optionList:[],//工序选项
                        modalList:[],//模板选项
                        modal:'',//模板
                        processno:'',//工序编号
                        processname:'',//工序名称
                        processid:'',//工序id
                        remark:'',//备注
                        spinning:false,
                        poDatas:[],
                        showSearch:false,
                        wipcode:'',//工单
                        inputValue:'',//工单弹窗搜索
                        processinput:'',//工序弹窗搜索
                        showprocess:false,
                        testitem:'',//测试项目
                        testList:[],//测试项目选项
                        unit:'',//单位
                        getlocation:'',
                        inspectqty:0,
                        request:'',
                        remark:'',
                        orderArr:[],
                    })
                    // this.setState({testList: res.data})
                } 
            })
    
        }

    
    }

    render() {
        return (
            <div>
                <Card style={{height:'100%'}}>
                        <Card.Body style={{height:'100%'}}>
                            <div>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:5}}>
                                    <View style={{  fontSize:18 }} >员工账号：</View>
                                    <Input
                                        // disabled
                                        style={{ width: "70%", }}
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
                                    <View style={{ fontSize:18, }} >员工名称：</View>
                                    <View style={{  fontSize:18,color:'#669999' }} >{this.state.username}</View>
                                </View>
                                
                            </div>
                            <div>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:5}}>
                                    <View style={{ fontSize:18 }} >选择工序：</View>
                                    <Input
                                        disabled
                                        style={{ width: "70%", }}
                                        value={this.state.processname}
                                        ref={ref => this.ProcessInput = ref}
                                        placeholder="工序"
                                        // onPressEnter={(e) => this.handleProcessEnter(e)}
                                        // onChange={event => this.handleProcessChange(event)}
                                        allowClear
                                        id={'ProcessInput'}
                                        addonAfter={<img src={scanurl} width="25" height="25"
                                            onClick={() => { this.onscan('2') }} />}
                                        addonBefore={<RightOutlined onClick={this.changeprocesspiker} />}   
                                    />
                                </View>
                            </div>
                            {/* <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "25%",fontSize:18 }} >选择设备：</View>
                                <Select
                                    id='EquipCodeInput'
                                    ref={ref => this.EquipCodeInput = ref}
                                    allowClear
                                    showSearch
                                    style={{ width: "75%", }}
                                    value={this.state.equipcode}
                                    optionFilterProp="children"
                                    onChange={e=>this.equipChange(e)}
                                    filterOption={(input, option) =>{
                                        console.log(option.children.includes(input));
                                            return option.children.includes(input)
                                        }  
                                    }
                                    // onSearch={this.ChangeSearch}
                                >
                                    {
                                        this.state.equipList.length > 0 && this.state.equipList.map((item,index) => {
                                            return <Select.Option key={index}  value={`${item.CWC_ID}`}>{`${item.CWC_NAME}---${item.CWC_NO}`}</Select.Option>
                                        })
                                    }
                                    
                                </Select>
                            </View> */}
                            
                            <div>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:5}}>
                                    <View style={{ fontSize:18 }} >工单编号：</View>
                                    <Input
                                        // disabled
                                        style={{ width: "70%", }}
                                        value={this.state.wipcode}
                                        ref={ref => this.WipCodeInput = ref}
                                        placeholder="工单编号"
                                        onBlur={(e) => this.handleWipEnter(e)}
                                        onPressEnter={(e) => this.handleWipEnter(e)}
                                        onChange={event => this.setState({wipcode:event.target.value})}
                                        allowClear
                                        id={'WipCodeInput'}
                                        addonAfter={<img src={scanurl} width="25" height="25"
                                            onClick={() => { this.onscan('3') }} />}
                                        addonBefore={<RightOutlined onClick={this.changepiker} />}   
                                    />
                                </View>
                            </div>

                            <div>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:5}}>
                                    <View style={{ fontSize:18 }} >送检类型：</View>
                                    <Radio.Group style={{width: "70%"}} onChange={(e) => {console.log(e); this.setState({CINSPECTION_TYPE: e.target.value}),this.TestItemInput.select()}} defaultValue="1">
                                        <Radio value="1">首件</Radio>
                                        <Radio value="2">巡检</Radio>
                                    </Radio.Group>
                                </View>
                            </div>

                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                <View style={{  fontSize:18 }} >测试项目：</View>
                                <Input
                                    // disabled
                                    style={{ width: "70%", }}
                                    value={this.state.testitem}
                                    ref={ref => this.TestItemInput = ref}
                                    onPressEnter={(e) => this.handleWipEnter(e)}
                                    onChange={event => this.setState({testitem: event.target.value})}
                                    allowClear
                                    id={'TestItemInput'}
                                    addonBefore={<RightOutlined onClick={this.changepikeritem} />}   
                                />
                                {/* <Select
                                    id='TestItemInput'
                                    ref={ref => this.TestItemInput = ref}
                                    allowClear
                                    showSearch
                                    style={{ width: "75%", }}
                                    value={this.state.testitem}
                                    optionFilterProp="children"
                                    onChange={e=>this.testChange(e)}
                                    filterOption={(input, option) =>{
                                        console.log(option.children.includes(input));
                                            return option.children.includes(input)
                                        }  
                                    }
                                    // onSearch={this.ChangeSearch}
                                >
                                    {
                                        this.state.testList.length > 0 && this.state.testList.map((item,index) => {
                                            return <Select.Option key={index}  value={`${item.CID}`}>{`${item.CITEM_NAME}`}</Select.Option>
                                        })
                                    }
                                    
                                </Select> */}
                            </View>

                            {/* <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                <View style={{  width: "25%",fontSize:18 }} >取样位置：</View>
                                <Input
                                    // disabled
                                    style={{ width: "75%", }}
                                    value={this.state.getlocation}
                                    ref={ref => this.GetLocaInput = ref}
                                    placeholder="取样位置"
                                    onPressEnter={(e) => {this.InspectQtyInput.select()}}
                                    onChange={event => {
                                        this.setState({getlocation:event.target.value})
                                        
                                    }}
                                    allowClear
                                    id={'GetLocaInput'}
                                    suffix={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('1') }} />}
                                />
                            </View> */}

                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:5}}>
                                <View style={{ fontSize:18 }} >检验数量：</View>
                                <InputNumber
                                    // disabled
                                    id="InspectQtyInput"
                                    ref={ref => this.InspectQtyInput = ref}
                                    style={{ width: "70%", }}
                                    value={this.state.inspectqty}
                                    placeholder="请输入送检数"
                                    min={0}
                                    formatter={(value) => `${value}`}
                                    parser={text=>/^\d+$/.test(text)?text:0}
                                    // onPressEnter={()=>{this.RemarkInput.select()}}
                                    onChange={event => {
                                        this.setState({inspectqty:event})
                                        
                                    }}
                                    allowClear
                                />
                            </View>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                <View style={{ fontSize:18 }} >检验单位：</View>
                                <View style={{  fontSize:18,color:'#669999' }} >{this.state.unit}</View>
                            </View>
                            {/* <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:5}}>
                                <View style={{  width: "25%",fontSize:18 }} >送检要求：</View>
                                <Input.TextArea 
                                    id="RequestInput"
                                    ref={ref => this.RequestInput = ref}
                                    value={this.state.request}
                                    placeholder='要求'
                                    style={{width: '75%'}}
                                    onPressEnter={()=>{this.RemarkInput.select()}}
                                    onChange={(e) => {
                                        this.setState({request:e.target.value})
                                        
                                    }}
                                />
                            </View> */}
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:5}}>
                                <View style={{ fontSize:18 }} >输入备注：</View>
                                <Input.TextArea 
                                    id="RemarkInput"
                                    style={{ width: "70%", }}
                                    ref={ref => this.RemarkInput = ref}
                                    value={this.state.remark}
                                    placeholder='备注'
                                    onChange={(e) => this.setState({remark:e.target.value})}
                                />
                            </View>
                        </Card.Body>
                </Card>
                <div 
                    style={{
                        overflow: 'scroll',
                        height: '200px',
                        bottom: '60px',
                        width: "100%",
                        display:'flex',
                        flexWrap: 'wrap'
                    }}
                >
                    {
                        this.state.orderArr.length > 0 && this.state.orderArr.map((item,index)=>{
                            return(
                                <Card style={{width:'100%'}}>
                                    <Card.Header
                                        title={`${item.CITEM_NAME}`}
                                        thumb={mo_lot}
                                        extra={<Button danger onClick={(e)=>this.delwip(e,item)}>删除</Button>}
                                    />
                                    <Card.Body>
                                        <div style={{ bottom:'30%', width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                            <View style={{  width: "25%",fontSize:18 }} >取样位置：</View>
                                            <Input
                                                // disabled
                                                style={{ width: "75%", }}
                                                value={item.CPOSITION}
                                                ref={ref => this.GetLocaInput = ref}
                                                placeholder="取样位置"
                                                onChange={(e) => this.ChangeLocation(e,item)}
                                                allowClear
                                                id={'GetLocaInput'}
                                            />
                                        </div>
                                        <div style={{ bottom:'30%', width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                            <View style={{  width: "25%",fontSize:18 }} >送检要求：</View>
                                            <Input
                                                // disabled
                                                style={{ width: "75%", }}
                                                value={item.CSUBMIT_REQUEST}
                                                ref={ref => this.RequestInput = ref}
                                                placeholder="送检要求"
                                                onChange={(e) => this.ChangeRequest(e,item)}
                                                allowClear
                                                id={'RequestInput'}
                                            />
                                        </div>
                                    </Card.Body>
                                </Card>
                            )
                        })
                    }
                </div>
                <Modal1 style={{ height: '85%' }} popup visible={this.state.showprocess} animationType="slide-up" >
                    <SearchBar
                        value={this.state.processinput} placeholder="搜索工序"
                        onSubmit={value => this.searchPS(value)} onClear={this.clearprocess}
                        onCancel={this.clearprocess} onChange={this.onChangeprocess}
                        ref={ref => this.autoFocusInst = ref} />
                    <div style={{height: '80%',overflow: 'scroll'}} >
                        {
                            this.state.optionList.length > 0 && this.state.optionList.map((item) => {
                                return (
                                    <div onClick={() => this.onSelectPS(item)} key={item.CID}>
                                        <Card>
                                            <Card.Header
                                                title="工序"
                                                thumb={mo_lot}
                                            />
                                            <Card.Body>
                                                <div style={{textAlign:'left'}}>工序编号：{item.CPROCESS_NO}</div>
                                                <div style={{textAlign:'left'}}>工序名称：{item.CPROCESS_NAME}</div>
                                            </Card.Body>
                                        </Card>
                                    </div>
                                )
                            })
                        }
                    </div>
                    <Button
                        type="ghost" 
                        style={{width: '100%',height: '15%'}} 
                        inline 
                        size={"small"} 
                        className="am-button-borderfix" 
                        onClick={this.closeprocess}
                    >关 闭</Button>
                </Modal1>

                <Modal1 style={{ height: '85%' }} popup visible={this.state.showSearch} animationType="slide-up" >
                    <SearchBar
                        value={this.state.inputValue} placeholder="搜索工单或产品"
                        onSubmit={value => this.searchPO(value)} onClear={this.clear}
                        onCancel={this.clear} onChange={this.onChangeSearchTxt}
                        ref={ref => this.autoFocusInst = ref} />
                    <div style={{height: '80%',overflow: 'scroll'}} >
                        {
                            this.state.poDatas.length > 0 && this.state.poDatas.map((item) => {
                                return (
                                    <div onClick={() => this.onSelectPO(item)} key={item.CID}>
                                        <Card>
                                            <Card.Header
                                                title="工单-产品"
                                                thumb={mo_lot}
                                            />
                                            <Card.Body>
                                                <div style={{textAlign:'left'}}>工单：{item.CMO_LOT}</div>
                                                <div style={{textAlign:'left'}}>产品：{item.CITEM_NO}</div>
                                                <div style={{textAlign:'left'}}>流程卡号：{item.CLOT}</div>
                                            </Card.Body>
                                        </Card>
                                    </div>
                                )
                            })
                        }
                    </div>
                    <Button
                        type="ghost" 
                        style={{width: '100%',height: '15%'}} 
                        inline 
                        size={"small"} 
                        className="am-button-borderfix" 
                        onClick={this.closeSearch}
                    >关 闭</Button>
                </Modal1>

                <Modal1 
                    style={{ height: '85%' }} 
                    popup 
                    visible={this.state.showItem} 
                    animationType="slide-up" 
                >
                    <SearchBar
                        value={this.state.testiteminput} placeholder="搜索测试项目"
                        onSubmit={value => this.searchPT(value)} onClear={()=>this.setState({testiteminput: ''})}
                        onCancel={()=>this.setState({testiteminput: ''})} onChange={(e)=>this.setState({testiteminput:e})}
                        ref={ref => this.autoFocusInst = ref} />
                    <div style={{height: '80%',overflow: 'scroll'}} >
                        {
                            this.state.testList.length > 0 && this.state.testList.map((item) => {
                                return (
                                    // <div onClick={() => this.onSelectPO(item)} key={item.CID}>
                                        <CheckboxItem key={item.CID} onChange={(e) => this.onSelectPT(e,item)}>
                                                {/* <Card>
                                                    <Card.Body>
                                                        <div style={{textAlign:'left'}}>{item.CITEM_NAME}</div>
                                                    </Card.Body>
                                                </Card> */}
                                                <div style={{textAlign:'left'}}>{item.CITEM_NAME}</div>
                                        </CheckboxItem>
                                    // </div>
                                )
                            })
                        }
                    </div>
                    <div style={{display:'flex',justifyContent:'space-around',height:'10%'}}>
                        <Button
                            type="primary" 
                            style={{width: '45%',height:'100%'}} 
                            inline 
                            size={"small"} 
                            className="am-button-borderfix" 
                            onClick={()=>{this.setState({showItem: false})}}
                        >关 闭</Button>
                        <Button
                            type="primary" 
                            style={{width: '45%',height:'100%'}} 
                            inline 
                            size={"small"} 
                            className="am-button-borderfix" 
                            onClick={this.OK}
                        >确定</Button>
                    </div>
                </Modal1>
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
                    <Button type='primary' disabled={this.state.flag}  style={{height:'50px',width: '100%'}} block onClick={this.confirm}>提交</Button>
                </div>
            </div>
        )
    }
}

const SendCheckSubmitCom = createForm()(SendCheckSubmit);

export default connect( (arg) => {
    return { ...arg };
})(SendCheckSubmitCom);

