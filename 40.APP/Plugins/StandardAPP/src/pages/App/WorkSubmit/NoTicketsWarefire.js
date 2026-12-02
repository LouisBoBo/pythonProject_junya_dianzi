import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,Radio,Select,Tooltip,Spin,Modal,DatePicker,notification,InputNumber } from 'antd';
import {  View,Card,Modal as Modal1  } from 'antd-mobile';
import { RightOutlined }from '@ant-design/icons'
import * as notickets from '../../../services/notickets';
import scanurl from '../../../assets/img/scan.png'
import mo_lot from '../../../assets/img/molot.png'
import Inherit from '../Inherit';
import moment, { unix } from 'moment';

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
        window.callback.PressRight(url);
    }
};

window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
};



class NoTicketsWarefire extends Inherit {

    constructor(props) {
        super(props)
        this.state = {
            usercode:'',//员工编号
            username:'',//员工名称
            CWC_ID:'',//设备ID
            equipcode:'',//设备编号
            equipname:'',//设备名称
            optionList:[],//工序选项
            modalList:[],//模板选项
            modal:'',//模板
            process:'',//工序
            open:false,//弹窗
            spinning:false,
            data:[],//存储展示数据
            dataAll:[], //存储数据源
            namelist:[], // 存储必填未填项
            remark:'',//备注
            itemno:'',//产品型号
            itemList:[],
            wipcode:'',//工单
            worknum:0,//报工数量
            unit:"PNL-A",//报工单位
        }
    }

    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1000'){
            key='1000'
        }else if(index=='1001'){
            key='1001'
        }  else if(index== '1002'){
            key = '1002'
        }else {
            key = index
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
        if(key == '1000'){
            this.setState({ usercode: barcode },() => {
                this.GetEmpolyInfo()
            })
        } else if(key == '1001') {
            if(this.state.username == '') {
                message.error( {
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.setState({equipcode:''})
                this.UserCodeInput.select()
                return
            }
            this.setState({ equipcode: barcode },() => {
                
                this.GetTemplateByWc()
            })
        } else if(key == '1002'){
            if(this.state.username == '') {
                message.error( {
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.setState({equipcode:''})
                this.UserCodeInput.select()
                return
            }
            if(this.state.equipcode == '') {
                message.error( {
                    content: '请输入设备编号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.setState({equipcode:''})
                this.EquipCodeInput.select()
                return
            }
            let str = barcode
            if(barcode.slice(-2) == '-A' || barcode.slice(-2) == '-B'){
                str = barcode.slice(0,-2)
            }
            this.setState({wipcode:str})
            this.GetInfoByNo()
        }else {
                  // 使用 URL 解码
            let decodedBarcode;
            try {
                decodedBarcode = decodeURIComponent(barcode);
            } catch (e) {
                decodedBarcode = barcode; // 如果解码失败，使用原始条码
            }
            let data = []
            this.state.dataAll.forEach((item,index)=>{
            if (index == key) {
                item.CINPUT_VALUE = decodedBarcode
            }
            data.push(item)
            })
            this.setState({dataAll:data})
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
        
        //自动聚焦输入框
        // this.RequestFocus(() => {
        //     this.UserCodeInput.select();
        // })
        if(localStorage.getItem('noticketsexpires') != null){
            const expires = localStorage.getItem('noticketsexpires').split('|')
            if(new Date().getTime() - expires[2] > expires[3]) {
                this.setState({usercode:'',username:''})
            } else {
                console.log('111',expires);
                this.setState({usercode:expires[0],username:expires[1]},()=>{
                })
            }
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
        this.goToSecondPage("历史记录", "/App/WorkSubmit/NoTicketsRecord");
    }

    //校验员工账号并返回员工名称
    GetEmpolyInfo(){
        notickets.GetEmpolyInfo(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){
                localStorage.setItem('noticketsexpires',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
                this.EquipCodeInput.select()
            } else {
                this.UserCodeInput.select();
            }
        })
    }

    //通过设备编号获取模板
    GetTemplateByWc(){
        notickets.GetTemplateByWc(this.state.equipcode).then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log(res.data.CTEMPLATE_LIST[0]);
                
                this.setState(
                    {
                        CWC_ID: res.data.CID,
                        equipname: res.data.CWC_NAME,
                        optionList:res.data.CPROCESS_LIST,
                        modalList:res.data.CTEMPLATE_LIST,
                        modal: res.data.CTEMPLATE_LIST.length == 1 ? `${res.data.CTEMPLATE_LIST[0].CID}`:'',
                        unit:res.data.CTEMPLATE_LIST.length == 1 ? `${res.data.CTEMPLATE_LIST[0].CUNIT}`:'',
                        process: res.data.CPROCESS_LIST.length == 1 ? `${res.data.CPROCESS_LIST[0].CID}`:''
                    },
                    ()=>{
                        if(this.state.modal != '' && this.state.process != '') {
                            this.GetNoOrderTemplateItem()
                        }
                    }
                )

            } else {
                this.setState({equipcode: '',equipname: ''})
                this.EquipCodeInput.select();
            }
        })
    }

    //根据任务id获取点检项目
    GetNoOrderTemplateItem = () => {
        this.setState({spinning:true})
        notickets.GetNoOrderTemplateItem(
            this.state.modal,
            this.state.process,
            this.state.equipcode,
        ).then(res => {
            this.setState({spinning:false})
            if(res == undefined) return
            if(res.Success) {
                console.log(res);
                if(res.data.length > 0) {
                    let arr = []
                    res.data.forEach(element => {
                        if(element.CINPUT_TYPE != 1 && element.CINPUT_TYPE != 0 && element.CINPUT_TYPE != 2) {
                            //非数字框和文本框先将下拉数据源由字符串转为数组
                            element.selectList = element.CLIST_SOURCE.split(';')
                        } 
                        element.CINPUT_VALUE = element.CDEFAULT_VALUE
                        if(element.CINPUT_TYPE == 2 && (element.CINPUT_VALUE == null || element.CINPUT_VALUE == '')){
                            element.CINPUT_VALUE = moment(new Date()).format('YYYY/MM/DD HH:mm:ss')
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
                        arr.push(element)
                    })
                    this.setState({data:[...arr],dataAll:[...arr]})
                }
            }
        })
    }

    //通过工单编号获取产品型号
    GetInfoByNo(){
        let str = this.state.wipcode
        if(this.state.wipcode.slice(-2) == '-A' || this.state.wipcode.slice(-2) == '-B'){
            str = this.state.wipcode.slice(0,-2)
        }
        notickets.GetInfoByNo(str).then(res => {
            if(res == undefined) return
            if(res.Success){
                notickets.GetLikeData(res.data[0].CITEM_NO).then(result => {
                    if(res == undefined) return
                    if(res.Success){
                        this.setState({itemList: result.data,itemno: res.data[0].CITEM_NO})
                    } 
                })
            } 
        })
    }

    //通过工单编号获取产品型号
    GetLikeData(value){
        notickets.GetLikeData(value).then(res => {
            if(res == undefined) return
            if(res.Success){
                this.setState({itemList: res.data})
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

    //设备编码输入框回车
    handleEquipEnter = (e) => {

        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({equipcode:''})
            this.UserCodeInput.select()
            return
        }
        if(this.state.equipcode == '') {
            message.error( {
                content: '请输入设备编码',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.GetTemplateByWc()
    }
    
    //设备编码输入框值改变
    handleEquipChange = (e) => {
        this.setState({equipcode: e.target.value})
    }

    //选择模板
    modalChange = (value) => {
        if(value == null || value == '' || value == undefined){
            return
        }
        console.log('选择模板');
        console.log(value);
        var cmodal = this.state.modalList.find(x=>x.CID==value);

        this.setState({modal: value,unit:cmodal.CUNIT},()=>{
            if(this.state.process != '') {
                this.GetNoOrderTemplateItem()
            } else {
                document.getElementById('process').select()
            }
        })
    }
    //扫描或输入工单回车
    handleWipEnter = () =>{
        let str = this.state.wipcode
        if(this.state.wipcode.slice(-2) == '-A' || this.state.wipcode.slice(-2) == '-B'){
            str = this.state.wipcode.slice(0,-2)
        }
        this.setState({wipcode: str})
        this.GetInfoByNo()
    }

    //型号被选中时的回调
    handleSelectItem = (value)=>{
        this.setState({itemno: value})
    }

    //型号文本框值变化时回调
    handleSearchItem = (value) => {
        this.GetLikeData(value)
    }

    //选择工序
    processChange = (value) => {
        if(value == null || value == '' || value == undefined){
            return
        }
        this.setState({process: value},()=>{
            if(this.state.modal != '') {
                this.GetNoOrderTemplateItem()
            } else {
                document.getElementById('template').select()
            }
        })

    }

    //录入值修改
    ChangeInput = (e,item,type) => {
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
            console.log(e,'value');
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
                       
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.visibleText = false
                        ele.contentText = 0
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
            result.push(ele)
            resultAll.push(ele)
        })

        this.setState({dataAll: resultAll,data:result })
    }
    //录入值后失焦
    onBlur = (e,item,index) => {
        let result = []
        let resultAll = []
        this.state.dataAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(index == 0) {
                    ele.visibleNumb = false
                } else if(index == 1) {
                    ele.visibleText = false
                }
                if(item.CINPUT_TYPE == 1 && !/^-?\d+(\.\d{1,6})?/.test(item.CINPUT_VALUE)) {
                    message.error(`${item.CITEM_NAME}---录入值---${item.CINPUT_VALUE}不是规范数字，请输入规范数字`)
                    item.CINPUT_VALUE = ''
                }
            }
            result.push(ele)
            resultAll.push(ele)
        })
        this.setState({dataAll: resultAll,data:result,})
    }


    //下拉框新增 --- 存储输入值
    ChangeSearchAdd = (e,item) => {
        console.log(e);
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
        // let arr  = result.filter(item => item.CTEMPLATE_ITEM_NAME.includes(this.state.search) === true)
        // this.setState({dataAll: resultAll,data:result})
        this.setState({dataAll: resultAll})
        
        
    }
    //多选框新增 --- 存储输入值
    ChangeSearchAdd1 = (e,item) => {
        if(e == '' || e==null){
            return
        }
       
    }
    //多选框新增 --- 焦点离开
    ChangeBlurAdd1 = (e,item) => {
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

    //提交数据
    confirm = () => {
        
        if(!this.state.flag){
            this.setState({flag: true})
            setTimeout(() => {
                this.setState({flag: false})
            }, 5000);
        }
        let params = []
        let Array = this.state.dataAll
        let arr = []
        let namelist = []
        Array.forEach(ele => {
            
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
        
        let json = {
            "LogInfo": {
                "CTEMPLATE_ID":this.state.modal,
                "CWC_ID":this.state.CWC_ID,
                "CPROCESS_ID":this.state.process,
                "CITEM_NO":this.state.itemno,
                "CUSER_CREATED":this.state.usercode,
                "CREMARK":this.state.remark,
                "CWORK_NUMBER":this.state.worknum,
                "CUNIT":this.state.unit
            },
            "LogItems": params
        }
        this.setState({spinning:true})
        notickets.SaveNoOrderTemplate(json).then(res => {
            this.setState({spinning:false})
            if(res.Success) {
                console.log(res);
                message.success(res.msg)
                this.setState({
                    CWC_ID:'',//设备ID
                    equipcode:'',//设备编号
                    equipname:'',//设备名称
                    optionList:[],//工序选项
                    modalList:[],//模板选项
                    modal:'',//模板
                    process:'',//工序
                    open:false,//弹窗
                    spinning:false,
                    data:[],//存储展示数据
                    dataAll:[], //存储数据源
                    namelist:[], // 存储必填未填项
                    remark:'',//备注
                })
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
    //日期框
    ChangeDate = (date,item,type) => {
        this.ChangeInput(moment(date).format('YYYY/MM/DD'),item,type)
    }

    // //备注
    ChangeRemark = (e) => {
        this.setState({remark: e.target.value})
     } 

    render() {
        return (
            <div>
                <div style={{
                        height: '50vh',
                        overflow: 'scroll',
                    }}>
                <Card >
                        <Card.Body style={{overflow: 'scroll'}}>
                            <div>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',paddingTop:5}}>
                                    <View style={{  width: "35%",fontSize:18 }} >员工账号：</View>
                                    <Input
                                        // disabled
                                        style={{ width: "45%", }}
                                        value={this.state.usercode}
                                        ref={ref => this.UserCodeInput = ref}
                                        placeholder="员工账号"
                                        onBlur={(e) => this.handleUserEnter(e)}
                                        onPressEnter={(e) => this.handleUserEnter(e)}
                                        onChange={event => this.handleUserChange(event)}
                                        allowClear
                                        id={'UserCodeInput'}
                                        addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('1000') }} />}
                                     
                                    />&nbsp;&nbsp;&nbsp;&nbsp;
                                    <span style={{lineHeight: '35px',flex:'0 0 auto'}}>{this.state.username}</span>
                                </View>
                                {/* <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                    <View style={{  width: "35%",fontSize:18, }} >员工名称：</View>
                                    <View style={{  fontSize:18,color:'#669999' }} >{this.state.username}</View>
                                </View> */}
                                
                            </div>

                            <div>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                    <View style={{  width: "35%",fontSize:18 }} >设备编码：</View>
                                    <Input
                                        // disabled
                                        style={{ width: "65%", }}
                                        value={this.state.equipcode}
                                        ref={ref => this.EquipCodeInput = ref}
                                        placeholder="设备编码"
                                        onBlur={(e) => this.handleEquipEnter(e)}
                                        onPressEnter={(e) => this.handleEquipEnter(e)}
                                        onChange={event => this.handleEquipChange(event)}
                                        allowClear
                                        id={'UserCodeInput'}
                                        addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('1001') }} />}
                                    />
                                </View>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                    <View style={{  width: "35%",fontSize:18 }} >设备名称：</View>
                                    <View style={{ fontSize:18,color:'#669999' }} >{this.state.equipname}</View>
                                </View>
                                
                                
                            </div>
                            <div>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                    <View style={{  width: "35%",fontSize:18 }} >选择工序：</View>
                                    <Select
                                        id='process'
                                        style={{ width: "65%", }}
                                        value={this.state.process}
                                        onChange={this.processChange}
                                    >
                                        {
                                            this.state.optionList.length > 0 && this.state.optionList.map(item => {
                                                return <Select.Option  value={`${item.CID}`}>{item.CPROCESS_NAME}</Select.Option>
                                            })
                                        }
                                        
                                    </Select>
                                </View>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                    <View style={{  width: "35%",fontSize:18 }} >选择模板：</View>
                                    <Select
                                        id="template"
                                        style={{ width: "65%", }}
                                        value={this.state.modal}
                                        onChange={this.modalChange}
                                    >
                                        {
                                            this.state.modalList.length > 0 && this.state.modalList.map(item => {
                                                return <Select.Option  value={`${item.CID}` }>{item.CTEMPLATE_NAME}</Select.Option>
                                            })
                                        }
                                        
                                    </Select>
                                </View>
                                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                    <View style={{  width: "35%",fontSize:18 }} >工单编号：</View>
                                    <Input
                                        style={{ width: "65%", }}
                                        value={this.state.wipcode}
                                        ref={ref => this.WipCodeInput = ref}
                                        placeholder="工单编号"
                                        onBlur={(e) => this.handleWipEnter(e)}
                                        onPressEnter={(e) => this.handleWipEnter(e)}
                                        onChange={event => this.setState({wipcode: event.target.value})}
                                        allowClear
                                        id={'WipCodeInput'}
                                        addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('1002') }} />}
                                    />
                                </View>
                                <div style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                    <View style={{  width: "35%",fontSize:18 }} >产品型号：</View>
                                    <Select
                                        id="itemnno"
                                        showSearch   //提供输入搜索功能
                                        allowClear
                                        placeholder="请输入"
                                        value={this.state.itemno}
                                        filterOption={false}    //关闭自动筛选
                                        optionFilterProp="label"
                                        defaultActiveFirstOption={false}
                                        notFoundContent={this.state.spinItem ? <Spin size="small"/> : null}
                                        onSearch={this.handleSearchItem}	//文本框值变化时回调
                                        onSelect={this.handleSelectItem}   //被选中时的回调
                                        style={{
                                            width: '75%',
                                        }}
                                    >
                                        {
                                            this.state.itemList.length > 0 && this.state.itemList.map((item, index) => {

                                                return <Option key={index} value={item.CITEM_NO}>{item.CITEM_NO}</Option>
                                            })
                                        }
                                    </Select>
                                </div>
                                <View style={{  width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10,}}>
                                    <View style={{  width: "35%",fontSize:18 }} >报工数量：</View>
                                        <InputNumber
                                            // id="input"
                                            formatter={(value) => `${value}`}
                                            parser={(value) =>  /^\d+$/.test(value)?value:0}
                                            min={0}
                                            style={{ width: "65%", }}
                                            value={this.state.worknum}
                                            ref={ref => this.WorkNumInput = ref}
                                            placeholder="请输入本次报工数量"
                                            onChange={event => this.setState({
                                                worknum: event
                                            })}
                                            allowClear
                                            addonAfter={
                                                <Select 
                                                value={this.state.unit}
                                                onChange={(value)=>{
                                                    // console.log(value);
                                                    this.setState({unit:value})
                                                }}
                                                style={{ width: 100 }}>
                                                    <Option value="PNL-A">PNL-A</Option>
                                                    <Option value="PNL-B">PNL-B</Option>
                                                    <Option value="SET">SET</Option>
                                                    <Option value="PCS">PCS</Option>
                                                </Select>
                                            }
                                        />
                                </View>
                                <div style={{paddingTop: 20}}>
                                    <Input.TextArea
                                        id="remark" 
                                        value={this.state.remark}
                                        placeholder='备注'
                                        style={{width: '100%'}}
                                        onChange={(e) => this.ChangeRemark(e)}
                                    />
                                </div>
                            </div>
                            {/* <Divider style={{borderBottom:'1px solid #000000'}} /> */}
                        </Card.Body>
                </Card>
                </div>
                <div 
                    style={{
                        height: '40vh',
                        overflow: 'scroll',
                        // position: "fixed",
                        // bottom: "10%", 
                        // width: "100%",
                        // top:
                        //     (document.activeElement == document.getElementById('itemnno') ||
                        //     document.activeElement == document.getElementById('remark'))
                        //     ? '70%'
                        //     : 
                        //     '50%'
                        // ,
                        // display:'flex',
                        // flexWrap: 'wrap'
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
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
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
                                                        // formatter={(value) => `${value}`}
                                                        // parser={(value) =>  /^-?\d+(\.\d{1,6})?/.test(value)?value:null}
                                                        value={item.CINPUT_VALUE}
                                                        // placeholder='录入值'
                                                        style={{width: '90%',color:item.CRESULT == 'NG'?'#FF0000':'green'}}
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
                                                {/* <Tooltip
                                                    color='#FF0000'       
                                                    autoAdjustOverflow 
                                                    title={<span>
                                                        {
                                                            `范围值：${item.CALARM_MIN_VALUE}~${item.CALARM_MAX_VALUE}`
                                                            + 
                                                            (
                                                                item.CIS_CHECK_RESULT == 'Y'
                                                                ? item.CRESULT == 'NG' ? '【录入值不在范围值内】':'【录入值符合范围值】'
                                                                : '【录入值不需要结果校验】'
                                                            )
                                                        }
                                                        </span>
                                                    }
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                > */}
                                                    <Input 
                                                        value={item.CINPUT_VALUE}
                                                        style={{width: '90%'}}
                                                        // placeholder='录入值'
                                                        addonAfter={<img src={scanurl} width="25" height="25"
                                                        onClick={() => { this.onscan(index) }} />}
                                                        onBlur={(e) =>this.onBlur(e,item)}
                                                        onChange={(e) => this.ChangeInput(e,item,0)}
                                                    />
                                                {/* </Tooltip> */}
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
                                                    style={{width: '90%'}} 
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
                                                    style={{width: '90%'}} 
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
                                                    style={{width: '90%'}} 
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
                                                <DatePicker style={{width: '90%'}} allowClear={false} value={moment(item.CINPUT_VALUE)} format={'YYYY/MM/DD'} onChange={(e) => this.ChangeDate(e,item,2)} />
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
                                                        style={{width: '90%'}} 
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
                    <Button type='primary' disabled={this.state.flag}  style={{height:'50px',width: '100%'}} block onClick={this.confirm}>提交</Button>
                </div>
            </div>
        )
    }
}

const NoTicketsWarefireCom = createForm()(NoTicketsWarefire);

export default connect( (arg) => {
    return { ...arg };
})(NoTicketsWarefireCom);

