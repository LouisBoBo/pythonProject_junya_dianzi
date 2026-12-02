import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin,Modal,DatePicker, InputNumber} from 'antd';
import {  View, List,Card,Modal as Modal1 } from 'antd-mobile';
import * as IPQAdata from '../../../services/IPQA';
import scanurl from '../../../assets/img/scan.png'
import Inherit from '../Inherit';
import moment from 'moment'

window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        // alert(barcode)
        window.callback.UpLoadBarCodeText(barcode);
    }
};

class IPQA extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            usercode:'',//员工编号
            username:'',//员工名称
            temp:'',
            tempList:[],//模板
            dataAll:[],
            itemnum:0,
            data:[],
            remark:'',
            spinning: false,
            namelist:[],//必填未填项
            option:[],
            open: false,
            groupList:[],
            group:'',
            search:'',        
        }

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

    UpLoadBarCodeText = (barcode) => {
        this.setState({ usercode: barcode },() => {
            this.GetEmpolyInfo()
        })
        
    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetTemplateList()
    };

    //DOM加载完成
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
        if(localStorage.getItem('IPQAexpires') != null){
            const expires = localStorage.getItem('IPQAexpires').split('|')
            if(new Date().getTime() - expires[2] > expires[3]) {
                this.setState({usercode:'',username:''})
            } else {
                console.log('111',expires);
                this.setState({usercode:expires[0],username:expires[1]},()=>{
                })
            }
        }
        // pc端调试
        if(process.env.NODE_ENV == 'development'){
            this.GetTemplateList() 
        }

    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/IPQA/IPQARecord");
    }

    //校验员工账号并返回员工名称
    GetEmpolyInfo(){
        IPQAdata.GetEmpolyInfo(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                localStorage.setItem('IPQAexpires',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
            } else {
                this.UserCodeInput.select();
            }
        })
    }

    GetTemplateList = () => {
        IPQAdata.GetTemplate('').then(res => {
            if(res == undefined) return
            if(res.Success) {
                if(res.data.length == 1) {
                    this.setState({temp: res.data[0].CTEMPLATE_ID,tempList: res.data},()=>{
                        this.GetTemplateItem()
                    })
                } else {
                    this.setState({tempList: res.data})
                }
                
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


    //选择模板
    changeTemp = (value) => {
        if(value == null || value == undefined  || value == ''){
            value = 0
        }
        this.setState({temp:value},()=>{
            this.GetTemplateItem()
        })
    }
    

    //根据模板获取点检项目
    GetTemplateItem = () => {
        this.setState({spinning:true})
        IPQAdata.GetTemplateItemById(
            this.state.temp,
        ).then(res => {
            this.setState({spinning:false})
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                if(res.data.length > 0) {
                    let arr = []
                    let num = 0
                    let group = []
                    res.data.forEach(element => {
                        if(element.CINPUT_TYPE != 1 && element.CINPUT_TYPE != 0 && element.CINPUT_TYPE != 2) {
                            //非数字框和文本框先将下拉数据源由字符串转为数组
                            element.selectList = element.CLIST_SOURCE.split(';')
                        } 
                        
                        element.CINPUT_VALUE = element.CDEFAULT_VALUE
                        if(element.CINPUT_TYPE == 2 && (element.CINPUT_VALUE == null || element.CINPUT_VALUE == '')){
                            element.CINPUT_VALUE = new Date()
                        }
                        if(element.CIS_MUST == 'Y') {
                            if(element.CIS_CHECK_RESULT == 'Y') {
                                if(element.CINPUT_TYPE == 1) {
                                    if(element.CINPUT_VALUE >= element.CSTANDARD_MIN_VALUE && element.CINPUT_VALUE <= element.CSTANDARD_MAX_VALUE) {
                                        element.CRESULT = 'OK'
                                    } else {
                                        element.CRESULT = 'NG'
                                    }
                                }
                                if(element.CINPUT_TYPE == 8){
                                    if('√' == element.CINPUT_VALUE || element.CINPUT_VALUE == 'OK' || element.CINPUT_VALUE == '是' || element.CINPUT_VALUE=='已做'){
                                        element.CRESULT = 'OK'
                                    } else {
                                        if(element.CSTANDARD_VALUE == element.CINPUT_VALUE) {
                                            element.CRESULT = 'OK'
                                        } else {
                                            element.CRESULT = 'NG'
                                        }
                                    }
                                }
                            } else {
                                element.CRESULT = 'OK'
                            }
                            
                        }
                        //提取所有项目分组
                        if(group.length > 0) {
                            if(!group.includes(element.CTEMPLATE_ITEM_TAG)) {
                                group.push(element.CTEMPLATE_ITEM_TAG)
                            }
                        } else {
                            group.push(element.CTEMPLATE_ITEM_TAG)
                        }
                        arr.push(element)
                        if(element.CINPUT_VALUE == null || element.CINPUT_VALUE == '') {
                            //不存在默认值，则认为未填
                            num++
                        }
                    })
                    console.log(arr);
                    this.setState({data:[...arr],itemnum:arr.length - num,dataAll:[...arr],sourcedata: res.data,groupList:group})
                }
            }
        })
    }

     //录入值修改
     ChangeInput = (e,item,type) => {
        console.log('录入',e);
        let value = null
        let num = 0 //填写了多少项
        if( type == 0 || type == 8 || type == 1) {
            value = e.target.value
        } else if(type == 6 || type == 7) {
            if(typeof e == 'string'){
                value = e.replace(',',';')   
             } else{
                //多选选择将数组转为字符串
                value = e.join(';')
             }
        } else  {
            value = e
        }
        let result = []
        let resultAll = []
        this.state.dataAll.forEach(ele => {
            if(ele.CID == item.CID) {
                //数字框
                if(ele.CINPUT_TYPE == 1){
                    //是否需要正则校验
                    if(ele.CCHECK_CONTENT_NAME != null){ 
                        let reg = new RegExp(ele.CCHECK_CONTENT_NAME)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            
                            ele.contentNumb = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            
                            ele.contentNumb = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }
                        //是否进行结果校验，若不校验则默认结果为OK
                        if(ele.CIS_CHECK_RESULT  == 'Y') {
                              //气泡框提示是否打开
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG' 
                                ele.visibleNumb = true //弹出范围值提示
                            }
                        } else {
                            ele.visibleNumb = false
                            ele.CRESULT = 'OK'
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.visibleNumb = false
                        ele.contentNumb = 0
                        if(ele.CIS_CHECK_RESULT  == 'Y') {
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG' 
                                ele.visibleNumb = true
                            }
                        } else {
                            ele.CRESULT = 'OK'
                            ele.visibleNumb = false
                        }
                    }

                    
                   
                    
                }
                //文本框
                if(ele.CINPUT_TYPE == 0) {
                    //是否需要正则校验
                    if(ele.CCHECK_CONTENT_NAME != null){ 
                        let reg = new RegExp(ele.CCHECK_CONTENT_NAME)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            
                            ele.contentText = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            
                            ele.contentText = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }

                        if(value.includes(';')){
                            
                            let valuelist =  value.split(';')
                            if(ele.CIS_CHECK_RESULT  == 'Y') {
                                let vnum = 0
                                valuelist.forEach(v=>{
                                    if(v == undefined || v== null || v== ''){
                                        return
                                    }
                                    //判断录入值是否符合上下限，符合则结果为OK
                                    if(!(ele.CSTANDARD_MAX_VALUE >= Number(v) && Number(v) >= ele.CSTANDARD_MIN_VALUE)) {
                                        vnum++
                                    } 
                                })
                                if(vnum > 0) {
                                    ele.CRESULT = 'NG'
                                } else {
                                    ele.CRESULT = 'OK'
                                }
                            } else {
                                ele.CRESULT = 'OK'
                                ele.visibleText = false
                            }
                        } else {
                            if(ele.CIS_CHECK_RESULT  == 'Y') {
                                //判断录入值是否符合上下限，符合则结果为OK
                                if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                    ele.CRESULT = 'OK'
                                } else {
                                    ele.CRESULT = 'NG' 
                                    ele.visibleText = true
                                }
                            } else {
                                ele.CRESULT = 'OK'
                                ele.visibleText = false
                            }
                        }
                       
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.visibleText = false
                        ele.contentText = 0
                        if(value.includes(';')){
                            
                            let valuelist =  value.split(';')
                            if(ele.CIS_CHECK_RESULT  == 'Y') {
                                let vnum = 0
                                valuelist.forEach(v=>{
                                    if(v == undefined || v== null || v== ''){
                                        return
                                    }
                                    //判断录入值是否符合上下限，符合则结果为OK
                                    if(!(ele.CSTANDARD_MAX_VALUE >= Number(v) && Number(v) >= ele.CSTANDARD_MIN_VALUE)) {
                                        vnum++
                                    } 
                                })
                                if(vnum > 0) {
                                    ele.CRESULT = 'NG'
                                } else {
                                    ele.CRESULT = 'OK'
                                }
                            } else {
                                ele.CRESULT = 'OK'
                                ele.visibleText = false
                            }
                        } else {
                            if(ele.CIS_CHECK_RESULT  == 'Y') {
                                //判断录入值是否符合上下限，符合则结果为OK
                                if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                    ele.CRESULT = 'OK'
                                } else {
                                    ele.CRESULT = 'NG' 
                                    ele.visibleText = true
                                }
                            } else {
                                ele.CRESULT = 'OK'
                                ele.visibleText = false
                            }
                        }
                    }
                }
                //复选框
                if(ele.CINPUT_TYPE == 8) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT  == 'Y') {
                        if('√' == value || value == 'OK' || value == '是' || value=='已做'){
                            ele.CRESULT = 'OK'
                        } else {
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG'
                            }
                        }
                    } else {
                        ele.CRESULT = 'OK'
                    }
                }
                //下拉框
                if(ele.CINPUT_TYPE == 4) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT  == 'Y') {
                        if(ele.CSTANDARD_VALUE == value ) {
                            ele.CRESULT = 'OK'
                        } else {
                            ele.CRESULT = 'NG'
                        }
                    } else {
                        ele.CRESULT = 'OK'
                    }
                }
                //多选框
                if(ele.CINPUT_TYPE == 6) {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 'OK'
                }
                //可新增下拉框
                if(ele.CINPUT_TYPE == 5) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT  == 'Y') {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 'OK'
                        } else {
                            ele.CRESULT = 'NG'
                        }
                    } else {
                        ele.CRESULT = 'OK'
                    }
                }
                //可新增多选框
                if(ele.CINPUT_TYPE == 7) {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 'OK'
                }
                //日期框
                if(ele.CINPUT_TYPE == 2) {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 'OK'
                }
            }
            //进度条，未填多少项
            if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                num++
            } 
            if(this.state.group != '') {
                //用分组条件进行过虑
                if(this.state.group == ele.CTEMPLATE_ITEM_TAG) {
                    result.push(ele)
                }
            } else {
                result.push(ele)
            }
            
            resultAll.push(ele)
        })

        //用搜索条件进行过滤
        let arr  = result.filter(item => item.CTEMPLATE_ITEM_NAME.includes(this.state.search) === true)
        this.setState({dataAll: resultAll,data:arr,itemnum: arr.length - num,option:'' })
    }
    //录入值后失焦
    onBlur = (e,item,index) => {
        console.log(e);
        let result = []
        let resultAll = []
        let num = 0
        this.state.dataAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(index == 0) {
                    ele.visibleNumb = false
                } else if(index == 1) {
                    ele.visibleText = false
                }
                // if(item.CINPUT_TYPE == 1 && !/^-?\d+(\.\d{1,6})?/.test(item.CINPUT_VALUE)) {
                //     message.error(`${item.CTEMPLATE_ITEM_NAME}---录入值---${item.CINPUT_VALUE}不是规范数字，请输入规范数字`)
                //     item.CINPUT_VALUE = ''
                // }
                if(
                    item.CINPUT_TYPE == 1 && 
                    item.CINPUT_VALUE != undefined && 
                    item.CINPUT_VALUE != null &&
                    item.CINPUT_VALUE != '' &&
                    (!/^-?\d+(\.\d{1,6})?/.test(item.CINPUT_VALUE))
                ) {
                    message.error(`${item.CITEM_NAME}---录入值---${item.CINPUT_VALUE}不是规范数字，请输入规范数字`)
                    item.CINPUT_VALUE = ''
                }
            }
            if(this.state.group != '') {
                if(this.state.group == ele.CTEMPLATE_ITEM_TAG) {
                    result.push(ele)
                }
            } else {
                result.push(ele)
            }
            
            resultAll.push(ele)
        })
        let arr  = result.filter(item => item.CTEMPLATE_ITEM_NAME.includes(this.state.search) === true)
        this.setState({dataAll: resultAll,data:arr,option:''})
    }


    //下拉框新增 --- 存储输入值
    ChangeSearchAdd = (e,item) => {
        if(e){
            this.setState({option:e})
        } 
       
        
        
    }
    //下拉框新增 --- 焦点离开
    ChangeBlurAdd = (e,item) => {
        let result = []
        let resultAll = []
        this.state.dataAll.forEach(ele => {
            
            if(item.CID == ele.CID) {
                if(ele.CINPUT_TYPE == 5) {
                    if(!this.state.option){
                        
                    }else {
                       
                        ele.CINPUT_VALUE = this.state.option
                        ele.selectList.push(this.state.option)
                    }
                }
            }
            if(this.state.group != '') {
                if(this.state.group == ele.CTEMPLATE_ITEM_TAG) {
                    result.push(ele)
                }
            } else {
                result.push(ele)
            }
            resultAll.push(ele)
        })
        
        let arr  = result.filter(item => item.CTEMPLATE_ITEM_NAME.includes(this.state.search) === true)
        this.setState({dataAll: resultAll,data:arr,option:''})
        
        
    }
    //多选框新增 --- 存储输入值
    ChangeSearchAdd1 = (e,item) => {
        console.log('存储',e,item);
        if(e == '' || e==null){
            return
        }
       
    }
    //多选框新增 --- 焦点离开
    ChangeBlurAdd1 = (e,item) => {
        console.log('焦点',e,item);
        if(e.target.value == ''){
            return
        }
        this.state.dataAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(ele.CINPUT_TYPE == 7) {
                    ele.selectList.push(e.target.value)
                    if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == ''){
                        ele.CINPUT_VALUE = e.target.value
                    } else {
                        ele.CINPUT_VALUE += `;${e.target.value}`
                    }
                    this.ChangeInput(ele.CINPUT_VALUE,ele)
                }
            }
        })
       
    }

    //未填弹窗关闭
    onCancel = () => {
        this.setState({open: false})
    }
    //未填弹窗确定
    Mustno = () => {
        this.setState({open: false})
    }

    // //备注
    ChangeRemark = (e) => {
        this.setState({remark: e.target.value})
     } 
 
    //提交数据
    confirm = () => {
        if(!this.state.flag){
            this.setState({flag: true})
            setTimeout(() => {
                this.setState({flag: false})
            }, 5000);
        }
        if(this.state.username == null || this.state.username == undefined || this.state.username == ''){
            message.error("员工名称不存在")
            return
        }
        let params = []
        let Array = this.state.dataAll
        let arr = []
        let namelist = []
        Array.forEach(ele => {

            ele.CREMARK = this.state.remark
            
            if(ele.CIS_MUST == 'Y') {
                if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                    namelist.push(ele.CTEMPLATE_ITEM_NAME)
                } 
            } 

            if(ele.CRESULT == null) {
                ele.CRESULT = 'OK'
            }
            
            if(ele.CRESULT == 'NG') {
                arr.push(ele.CTEMPLATE_ITEM_NAME)
            }
            if(ele.CRESULT == 'OK') {
                ele.CRESULT = 1
            } else {
                ele.CRESULT = 0
            }
            params.push(ele)
        })
        if(namelist.length > 0) {
            //存在必填未填项
            this.setState({namelist,open: true})
            return
        }
        if(arr.length > 0) {
            //存在结果为NG
            Modal1.alert('提示',
                <div>
                    <div>存在NG数据,请确认是否提交</div>
                    <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap'}}>
                        {
                            arr.length > 0 && arr.map(item => {
                                return <div style={{color:'#669999'}}>{item}</div>
                            })
                            
                        }
                    </div>
                </div>,
                [
                    {text: '取消',onPress:()=>{return}},
                    {text: '确定',onPress:()=>{this.Postdata(params)}},
                    
                ]
            )
        } else {
            this.Postdata(params)
        }
        
    }
    //上传数据
    Postdata = (params) => {
        this.setState({spinning:true})
        IPQAdata.Save(params).then(res => {
            this.setState({spinning:false})
            if(res.Success) {
                console.log(res);
                message.success(res.msg)
                this.setState(
                    {
                        temp:'',
                        tempList:[],//模板
                        dataAll:[],
                        itemnum:0,
                        data:[],
                        remark:'',
                        spinning: false,
                        namelist:[],//必填未填项
                        option:[],
                        open: false,
                        groupList:[],
                        group:'',
                        search:'',        
                    },()=>{
                        this.GetTemplateList()
                    }
                )
                
            }
        })

    }
//你就看这个render是怎么渲染怎么写的
    render() {
        return (
            <div>
                <Card style={{height: '100%'}}>
                    <Card.Body>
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
                        <div 
                            style={{
                                width: '100%',
                                height: 20,
                                marginTop: 20,
                                // paddingLeft: 20,
                                display: 'flex',
                                justifyContent:'center',
                                alignItems: 'center'
                            }}
                        >
                            <div style={{width: '20%'}}>
                                模板:
                            </div>
                            <div style={{width: '80%'}}>
                            <Select 
                                style={{width: '100%'}} 
                                placeholder='模板'
                                value={this.state.temp}
                                onChange={this.changeTemp} 
                                getPopupContainer={(triggerNode) => triggerNode.parentNode}
                            >
                                {
                                    this.state.tempList.length > 0 && this.state.tempList.map(ele => {
                                        return  <Option key={ele.CTEMPLATE_ID} value={ele.CTEMPLATE_ID}>{ele.CTEMPLATE_NAME}</Option>
                                    })
                                }
                            </Select>

                            </div>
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

                        <View style={{width: '100%',height: 20,paddingTop: 5}}>
                            <Progress status="active"
                                strokeWidth= {5}
                                trailColor='lightgray'
                                type="line" 
                                percent={((this.state.itemnum/this.state.dataAll.length)*100).toFixed(0)} 
                                format={(percent) => `${this.state.itemnum}/${this.state.dataAll.length}`} 
                            />
                        </View>
                    </Card.Body>
                    
                </Card>
                <div 
                    style={{
                        overflow: 'scroll',
                        position: "fixed",
                        bottom: "20%", 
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
                                            {
                                                item.CIS_SHOW_STANDARD == 'Y'
                                                ? <div><span>标准值：</span><span style={{color: '#669999'}}>{item.CSTANDARD_VALUE}</span></div>
                                                : ''
                                            }
                                            {
                                                item.CINPUT_TYPE == 1
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red'}}>*</span>:''
                                                }
                                                <Tooltip
                                                    color={
                                                        item.CIS_CHECK_RESULT == 'Y'
                                                        ?(item.CRESULT == 'NG'?'#FF0000':'#99CC33')
                                                        :'#99CC33'
                                                    }       
                                                    autoAdjustOverflow 
                                                    title={<span>
                                                        {
                                                            `范围值：${item.CALARM_MIN_VALUE}~${item.CALARM_MAX_VALUE}`
                                                            + 
                                                            (
                                                                item.CIS_CHECK_RESULT == 'Y'
                                                                ? (item.CRESULT == 'NG' ? '【录入值不在范围值内】':'【录入值符合范围值】')
                                                                : '【录入值不需要结果校验】'
                                                            )
                                                        }
                                                        </span>
                                                    }
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                >
                                                    <Input
                                                        value={item.CINPUT_VALUE}
                                                        // placeholder='录入值'
                                                        style={{width: '70%',color:item.CRESULT == 'NG'?'#FF0000':'green'}}
                                                        onBlur={(e) =>this.onBlur(e,item)}
                                                        onChange={(e) => this.ChangeInput(e,item,1)}
                                                    />
                                                </Tooltip>
                                                </span>
                                                : item.CINPUT_TYPE == 0
                                                ?
                                                <span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                    <Input 
                                                        value={item.CINPUT_VALUE}
                                                        style={{width: '70%'}}
                                                        // placeholder='录入值'
                                                        onBlur={(e) =>this.onBlur(e,item)}
                                                        onChange={(e) => this.ChangeInput(e,item,0)}
                                                    />
                                                </span>
                                                : item.CINPUT_TYPE == 8
                                                ?
                                                <span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                <Radio.Group 
                                                    style={{width:'100%'}} 
                                                    buttonStyle="solid" 
                                                    size="large" 
                                                    onChange={(e) => this.ChangeInput(e,item,8)}
                                                >
                                                    {
                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                            return <Radio.Button 
                                                                    style={{width:'50%',textAlign:'center',}} 
                                                                    key={ele} 
                                                                    value={ele}
                                                                >
                                                                    {ele}
                                                                </Radio.Button>
                                                        })
                                                    }
                                                    
                                                </Radio.Group>
                                                </span>
                                                : item.CINPUT_TYPE == 4
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                 <Select 
                                                    style={{width: '70%'}} 
                                                    placeholder='录入值'
                                                    onChange={(e) => this.ChangeInput(e,item,4)} 
                                                    value={item.CINPUT_VALUE}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                >
                                                    {
                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                        })
                                                    }
                                                </Select>
                                                </span>
                                                :item.CINPUT_TYPE == 6
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                 <Select 
                                                    showSearch={false}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    mode='multiple' 
                                                    placeholder='录入值'
                                                    style={{width: '70%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,6)} 
                                                    value={
                                                        (item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') 
                                                        ?(item.CINPUT_VALUE.split(';').filter(value=>value != null || value != ''))
                                                        :undefined
                                                    }
                                                >
                                                    {
                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                        })
                                                    }
                                                </Select>
                                                </span>
                                                :item.CINPUT_TYPE == 5
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                } 
                                                <Select 
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    allowClear
                                                    showSearch
                                                    placeholder='录入值'
                                                    style={{width: '70%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,5)} 
                                                    onSearch={(e) => this.ChangeSearchAdd(e,item)}
                                                    onBlur={(e) => this.ChangeBlurAdd(e,item)}
                                                    value={item.CINPUT_VALUE}
                                                >
                                                    {
                                                        
                                                        item.selectList.length > 0 && item.selectList.map((ele,index) => {
                                                            return  <Option key={index} value={ele}>{ele}</Option>
                                                        })
                                                    }
                                                </Select> 
                                                </span> 
                                                :item.CINPUT_TYPE == 2
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                <DatePicker style={{width: '70%'}} allowClear={false} value={moment(item.CINPUT_VALUE)} format={'YYYY/MM/DD'} onChange={(e) => this.ChangeDate(e,item,2)} />
                                                </span>
                                                :<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                } 
                                                    <Select 
                                                        getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                        mode='multiple' 
                                                        allowClear
                                                        showSearch
                                                        placeholder='录入值'
                                                        style={{width: '70%'}} 
                                                        onChange={(e) => this.ChangeInput(e,item,7)} 
                                                        onSearch={(e) => this.ChangeSearchAdd1(e,item)}
                                                        onBlur={(e) => this.ChangeBlurAdd1(e,item)}
                                                        value={
                                                            (item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') 
                                                            ?(item.CINPUT_VALUE.split(';').filter(value=>value != null || value != ''))
                                                            :undefined
                                                        }
                                                    >
                                                        {
                                                            
                                                            item.selectList.length > 0 && item.selectList.map(ele => {
                                                                return  <Option key={ele} value={ele}>{ele}</Option>
                                                            })
                                                        }
                                                    </Select>  
                                                </span>
                                            }
                                            <span>{item.CUNIT}</span>
                                           
                                        </Card.Body>
                                    </Card>
                            )
                        })
                    }
                </div>
                <Modal
                    title={<span style={{color: 'red'}}>必填未填</span>}
                    visible={this.state.open}
                    style={{
                        width: '70%',
                    }}
                    bodyStyle={{height: '300px', overflowY: 'auto'}}
                    // onOk={this.Mustno}
                    onCancel={() => this.onCancel()}
                    footer={
                        [
                            <Button onClick={this.onCancel}>确定</Button>
                        ]
                    }
                >
                    <div style={{color:'red'}}>存在必填未填项目共<sapn style={{color:'red'}}>{this.state.namelist.length}</sapn>项,请先填完再提交</div>
                    <div>具体未填项目名称如下：</div>
                    <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap'}}>
                        {
                            this.state.namelist.length > 0 && this.state.namelist.map(item => {
                                return <div style={{color:'#669999'}}>{item}</div>
                            })
                            
                        }
                    </div>
                </Modal>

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

const IPQACom = createForm()(IPQA);

export default connect( (arg) => {
    return { ...arg };
})(IPQACom);