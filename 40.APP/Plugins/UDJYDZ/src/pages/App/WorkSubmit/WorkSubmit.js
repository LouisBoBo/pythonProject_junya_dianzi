import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin,Modal,DatePicker,notification} from 'antd';
import {  View, List,Card,Modal as Modal1,ImagePicker } from 'antd-mobile';
import * as worksubmit from '../../../services/worksubmit';
// import debounce from 'lodash.debounce';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from 'moment'
var key = null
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



class WorkSubmitInput extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            localObj:{},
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
            flag: false,
            files:[],
        }

        // this.confirm = debounce(this.confirm, 800);
    }


            //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        key = index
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

    

    //接收用户数据
    BackUser = (user) => {
        var data = user.split(",");
        global.constants.userName = data[0];
        //当前用户名
        this.UserName = data[1];
        this.UserCode = data[0];
    };

    componentWillMount() {
        this.setState({localObj: JSON.parse(localStorage.getItem('worksubmitLogInfo'))})
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if (process.env.NODE_ENV == 'development') {
            this.GetTemplateItem()
        }
        //接收服务中间件IP
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetTemplateItem()
        };
    }
    //根据任务id获取点检项目
     GetTemplateItem = async() => {
        let data
        if(this.state.localObj.CTEMPLATE_ID==164929697325126||this.state.localObj.CTEMPLATE_ID==167749236494406){
            data= await worksubmit.GetMI_GLOBAL_VALUE(this.state.localObj.CSCAN_BARCODE)
        }
        this.setState({spinning:true})
        worksubmit.GetTemplateItem(
            this.state.localObj.CTEMPLATE_ID,
            this.state.localObj.CSCAN_BARCODE,
            this.state.localObj.CITEM_NO,
            this.state.localObj.CPROCESS_ID,
            this.state.localObj.qty,
            this.state.localObj.CUNIT,
            this.state.localObj.machineCode,
        ).then(res => {
            this.setState({spinning:false})
            if(res == undefined) return
            if(res.Success) {
                if(res.data.length > 0) {
                    let arr = []
                    let num = 0
                    let group = []
                    res.data.forEach(element => {
                        element.visible  =  false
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
                        //提取所有项目分组
                        if(group.length > 0) {
                            if(!group.includes(element.CTEMPLATE_ITEM_TAG)) {
                                group.push(element.CTEMPLATE_ITEM_TAG)
                            }
                        } else {
                            group.push(element.CTEMPLATE_ITEM_TAG)
                        }
                        if(this.state.localObj.CTEMPLATE_ID==164929697325126){
                            if(element.CTEMPLATE_ITEM_NAME=='板材规格（经纬向大料尺寸）'){
                                element.CINPUT_VALUE = data.data[0]?.板材规格
                            }
                            if(element.CTEMPLATE_ITEM_NAME=='开料要求-铜厚（um）'){
                                element.CINPUT_VALUE = data.data[0]?.铜厚
                            }
                            if(element.CTEMPLATE_ITEM_NAME=='开料要求-板厚及公差（mm）'){
                                element.CINPUT_VALUE = data.data[0]?.板厚
                            }
                            if(element.CTEMPLATE_ITEM_NAME=='开料要求-尺寸（mm）'){
                                element.CINPUT_VALUE = data.data[0]?.PCS尺寸
                            }
                            if(element.CTEMPLATE_ITEM_NAME=='有卤/无卤'){
                                data.data[0]?.是否含卤=='含'?element.CINPUT_VALUE ='有卤':element.CINPUT_VALUE = '无卤'
                                
                            }
                        }
                        if(this.state.localObj.CTEMPLATE_ID==167749236494406){
                            if(element.CTEMPLATE_ITEM_NAME=='数量(pnl)'){
                                element.CINPUT_VALUE = data.data[0]?.数量
                            }
                            if(element.CTEMPLATE_ITEM_NAME=='生产板尺寸(mm)'){
                                element.CINPUT_VALUE = data.data[0]?.PNL尺寸
                            }
                            if(element.CTEMPLATE_ITEM_NAME=='板厚(mm)'){
                                element.CINPUT_VALUE = data.data[0]?.板厚
                            }
                            if(element.CTEMPLATE_ITEM_NAME=='靶距MI值(mm)-长边'){
                                element.CINPUT_VALUE = data.data[0]?.靶距AY
                            }
                            if(element.CTEMPLATE_ITEM_NAME=='靶距MI值(mm)-短边'){
                                element.CINPUT_VALUE = data.data[0]?.靶距BX
                            }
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
        console.log(e,item,type,'e,item,type')
        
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
            ele.visible  =  false
            if(ele.CID == item.CID) {
        console.log(ele.CINPUT_TYPE)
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
                            ele.visible = true
                              //气泡框提示是否打开
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG' 
                            }
                        } else {
                            ele.CRESULT = 'OK'
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        if(ele.CIS_CHECK_RESULT  == 'Y') {
                            ele.visible = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG' 
                            }
                        } else {
                            ele.CRESULT = 'OK'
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
                            ele.visible = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG' 
                            }
                        } else {
                            ele.CRESULT = 'OK'
                        }
                       
                    } else {
                        ele.CINPUT_VALUE = value
                        if(ele.CIS_CHECK_RESULT  == 'Y') {
                            ele.visible = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG' 
                            }
                        } else {
                            ele.CRESULT = 'OK'
                        }
                    }
                }
               
                //复选框
                if(ele.CINPUT_TYPE == 8) {
                    ele.CINPUT_VALUE = value
                    console.log(value);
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
        this.setState({dataAll: resultAll,data:arr,itemnum: arr.length - num })
    }



    //录入值后失焦
    onBlur = (e,item,index) => {
        // console.log(e,item,index,'onBlur');
        let result = []
        let resultAll = []
        let num = 0
        this.state.dataAll.forEach(ele => {
            // ele.visible  =  false
            if(item.CID == ele.CID) {
                if(index == 0) {
                    ele.visibleNumb = false
                } else if(index == 1) {
                    ele.visibleText = false
                }
                if(
                    item.CINPUT_TYPE == 1 && 
                    item.CINPUT_VALUE != undefined && 
                    item.CINPUT_VALUE != null &&
                    item.CINPUT_VALUE != '' &&
                    (!/^-?\d+(\.\d{1,6})?/.test(item.CINPUT_VALUE))
                ) {
                    
                    message.error(`${item.CTEMPLATE_ITEM_NAME}---录入值---${item.CINPUT_VALUE}不是规范数字，请输入规范数字`)
                    ele.CINPUT_VALUE = ''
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
        this.setState({dataAll: resultAll,data:arr,})
    }


    //下拉框新增 --- 存储输入值
    ChangeSearchAdd = (e,item) => {
        console.log(e,'333333');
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
                        // ele.CINPUT_VALUE = this.state.option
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
        console.log(params);
        let imglist = []
        if(this.state.files.length > 0){
            this.state.files.forEach(item =>{
                imglist.push({
                    CIMAGE_NAME: item.file.name,
                    CIMAGE_CONTENT: item.url
                })
            })
        }
        let json = {
            "LogInfo": {
                ...JSON.parse(localStorage.getItem('worksubmitLogInfo')),
                CREMARK: this.state.remark,
            },
            "LogItems": params,
            "LogImages":imglist
        }
        this.setState({spinning:true})



        
        worksubmit.WorkSubmitSave(json).then(res => {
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

    //搜索
    ChangeSearch = (e) => {
        console.log(e);
        //将当前分组点检项目中的搜索项目筛选出来
        if(this.state.dataAll.length > 0){
            let arr = []
            if(e != null && e != '') {
                arr  = this.state.dataAll.filter(item => item.CTEMPLATE_ITEM_NAME.includes(e) === true)
            } else {
                arr = this.state.dataAll
            }
            this.setState({data:arr})
        }
    }
    //未填弹窗关闭
    onCancel = () => {
        this.setState({open: false})
    }
    //未填弹窗确定
    Mustno = () => {
        this.setState({open: false})
    }
    //选择分组
    changeGroup = (value) => {
        let result = []
        this.state.dataAll.forEach(item => {
            // if(item.CTEMPLATE_ITEM_NAME.includes(value) === true &&  item.CTEMPLATE_ITEM_TAG == value) {
            //     result.push(item)
            // }
            if(item.CTEMPLATE_ITEM_TAG == value) {
                result.push(item)
            }
        })
        this.setState({data: result,group:value})
    }
    //日期框
    ChangeDate = (date,item,type) => {
        this.ChangeInput(moment(date).format('YYYY/MM/DD'),item,type)
    }
    //上传图片
    picOnChange = (files) =>{
        console.log(files);
        this.setState({files})
    }

    render() {
        return (
            <div>
                <div style={{height: '100%'}}
                >
                    <Card style={{height: '100%'}}>
                            <Card.Body>
                                <div>
                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            // paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >工站编号:</View>
                                        <View style={{  width: "65%", color:'#669999' }} >{this.state.localObj.CWC_NAME}</View>
                                    </View>

                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            // paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >工单编号:</View>
                                        <View style={{  width: "65%", color:'#669999' }} >{this.state.localObj.CSCAN_BARCODE}</View>
                                    </View>

                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            // paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >产品型号:</View>
                                        <View style={{  width: "65%",color:'#669999' }} >{this.state.localObj.CITEM_NO}</View>
                                    </View>

                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >报工数量:</View>
                                        <View style={{  width: "65%",color:'#669999' }} >{this.state.localObj.CWORK_NUMBER}</View>
                                    </View>
                                

                                </div>
                                <div>
                               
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
                                {/* <div 
                                    style={{
                                        marginTop: 10,
                                    }}
                                >
                                    
                                    <ImagePicker
                                        files={this.state.files}
                                        length={6}
                                        onChange={(files) => this.picOnChange(files)}
                                        multiple={true}
                                    />
                                </div> */}
                                <View style={{width: '100%',height: 20,paddingTop: 5}}>
                                    <Progress status="active"
                                        strokeWidth= {5}
                                        trailColor='lightgray'
                                        type="line" 
                                        percent={((this.state.itemnum/this.state.dataAll.length)*100).toFixed(0)} 
                                        format={(percent) => `${this.state.itemnum}/${this.state.dataAll.length}`} 
                                    />
                                </View>
                                
                                </div>
                                <Divider style={{borderBottom:'1px solid #000000'}} />
                                
                                

                            </Card.Body>
                    </Card>
                </div>
                
                <div 
                    style={{
                        overflow: 'scroll',
                        // position: "fixed",
                        bottom: "10%", 
                        width: "100%",
                        top:'45%',
                        display:'flex',
                        flexWrap: 'wrap',
                        paddingBottom:70,
                    }}
                >
                    
                    {
                        this.state.data.length > 0 && this.state.data.map((item,index) => {
                            if(item.CIS_CHECK_RESULT == 'Y'){
                                console.log(item);
                            }
                            
                            return (
                                    <Card style={{flex: '50%'}}>
                                        <Card.Header
                                            style={{ backgroundColor: '#F5F5F5',color: '#fff' }}
                                            title={item.CTEMPLATE_ITEM_NAME}
                                        />
                                        <Card.Body style={{paddingLeft:2,paddingRight:0}}>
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
                                                    visible={item.visible}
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
                                                        formatter={(value) => `${value}`}
                                                        parser={(value) =>  /^-?\d+(\.\d{1,6})?/.test(value)?value:null}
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

                                                    <Input 
                                                        value={item.CINPUT_VALUE}
                                                        style={{width: '95%'}}
                                                        // placeholder='录入值'
                                                        addonAfter={<img src={scanurl} width="25" height="25"
                                                        onClick={() => { this.onscan(index) }} />}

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
                                                    defaultValue={item.CINPUT_VALUE}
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
                                                        
                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                            return  <Option key={ele} value={ele}>{ele}</Option>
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

const WorkSubmitInputCom = createForm()(WorkSubmitInput);

export default connect( (arg) => {
    return { ...arg };
})(WorkSubmitInputCom);