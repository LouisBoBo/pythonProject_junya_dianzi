import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin,Modal,DatePicker, InputNumber,Checkbox} from 'antd';
import {  View, List,Card,Modal as Modal1 } from 'antd-mobile';
import * as Inspectiondata from '../../../services/Inspection';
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

class InspectionInput extends Inherit {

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
            IsYesterday:false,
            remark:'',
            flag:false,
            rowResult: '',//检验结果
            dispose: '',//不合格处理方式

            addopen: false,
            additem: '',
            upstand:'',
            downstand:'',
            upstand1:'',
            downstand1:'',
            addinput:'',
            addunit: '',
            emptyData:[],
        }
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
        this.setState({localObj: JSON.parse(localStorage.getItem('Inspectionprocessid'))})
        //接收服务中间件IP
    
    }
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetTemplateItem()
        this.GetDetailsByTypeNo()
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(process.env.NODE_ENV == 'development'){
            this.GetTemplateItem()
            this.GetDetailsByTypeNo()
        }
       
    }


    GetDetailsByTypeNo=()=>{
        Inspectiondata.GetDetailsByTypeNo().then(res=>{
            if (res.Success) {
                this.setState({emptyData:res.datas?.filter(item=>item.CPARAM_CODE === 'QM_IPQC_HIDE_STANDARD' && item.CPARAM_VALUE === '1')})
            }
        })
    }

    //根据任务id获取点检项目
    GetTemplateItem = () => {
        
        console.log(this.state.localObj);
        this.setState({spinning:true})
        Inspectiondata.GetTemplateItemById(
            this.state.localObj.CTEMPLATE_ID,
            this.state.localObj.InspectOrder[0].item_no,
            this.state.localObj.CPROCESS_ID,
            this.state.localObj.InspectOrder[0].CSCAN_BARCODE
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
                        //需要几个输入框
                        element.valueData = new Array(element.CINPUT_COUNT).fill(element.CDEFAULT_VALUE) 
                        element.visible = new Array(element.CINPUT_COUNT).fill(false)
                        element.visible1 =false
                        if(element.CINPUT_TYPE != 1 && element.CINPUT_TYPE != 0 && element.CINPUT_TYPE != 2) {
                            //非数字框和文本框先将下拉数据源由字符串转为数组
                            element.selectList = element.CLIST_SOURCE.split(';')
                        }  
                        
                        element.CINPUT_VALUE = element.CDEFAULT_VALUE
                        if(element.CINPUT_TYPE == 2 && (element.CINPUT_VALUE == null || element.CINPUT_VALUE == '')){
                            element.CINPUT_VALUE = new Date()
                        }
                        element.CRESULT = 'OK'
                        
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
                    let arr1 = JSON.parse(JSON.stringify(arr))
                    this.setState({data:[...arr1],itemnum:arr.length - num,dataAll:[...arr1],sourcedata: res.data,groupList:group})
                }
            }
        })
    }
    //录入值修改
    ChangeInput = (e,item,type,index,index1,limitValue) => {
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
        let grouping = []
        let resultAll = []
        this.state.dataAll.forEach((ele,i) => {
            ele.visible = new Array(ele.CINPUT_COUNT).fill(false)
            ele.visible1 = false
            if(ele.CID == item.CID) {
               
                //数字框
                if(ele.CINPUT_TYPE == 1){
                    //是否需要正则校验
                    if(ele.CCHECK_CONTENT_NAME != null){ 
                        let reg = new RegExp(ele.CCHECK_CONTENT_NAME)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(limitValue === 'CSTANDARD_MIN_VALUE'){
                            ele.CSTANDARD_MIN_VALUE = value
                        }else if (limitValue === 'CSTANDARD_MAX_VALUE') {
                            ele.CSTANDARD_MAX_VALUE = value
                        }else{
                            ele.valueData[index1] = value
                        }
                        if(reg.test(value) && limitValue != 'CSTANDARD_MIN_VALUE' && limitValue != 'CSTANDARD_MAX_VALUE') {
                            ele.contentNumb = 0  
                        } else {
                            // if(ele.CINPUT_VALUE){
                            //     ele.CINPUT_VALUE = + ';' + value
                            // } else {
                            //     ele.CINPUT_VALUE = value
                            // } //将录入值赋值到数据源中
                            
                            ele.contentNumb = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }
                        //是否进行结果校验，若不校验则默认结果为OK
                        if(ele.CIS_CHECK_RESULT  == 'Y') {
                            ele.visible[index1] = true
                            let a = ele.CRESULT
                            if(ele.CTYPE == 2){
                                if(ele.CCOMPUTE_SYMBOL1 == '≥'){
                                    if( ele.valueData[index1]*1 >= Number(ele.CSTANDARD_VALUE)  ){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                if(ele.CCOMPUTE_SYMBOL1 == '≤'){
                                    if(ele.valueData[index1]*1 <= Number(ele.CSTANDARD_VALUE)){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                if(ele.CCOMPUTE_SYMBOL1 == '＞'){
                                    if(ele.valueData[index1]*1 > Number(ele.CSTANDARD_VALUE) ){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                if(ele.CCOMPUTE_SYMBOL1 == '＜'){
                                    if(  ele.valueData[index1]*1 < Number(ele.CSTANDARD_VALUE)){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                if(ele.CCOMPUTE_SYMBOL1 == '='){
                                    if(Number(ele.CSTANDARD_VALUE) == ele.valueData[index1]*1){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                
                            } else {
                                if (!ele.CSTANDARD_MIN_VALUE && !ele.CSTANDARD_MAX_VALUE) {
                                    ele.CRESULT = 'OK'
                                }else if (ele.CSTANDARD_MAX_VALUE && !ele.CSTANDARD_MIN_VALUE) {  //有上限值无下限值
                                    if (Number(ele.valueData[index1]) > (ele.CSTANDARD_MAX_VALUE * 1 +ele.UPPER_TOLERANCE)) {
                                        ele.CRESULT = 'NG'
                                    }else {
                                        ele.CRESULT = 'OK'
                                    }
                                }else if (!ele.CSTANDARD_MAX_VALUE && ele.CSTANDARD_MIN_VALUE) { //有下限值无上限值
                                    if (Number(ele.valueData[index1]) < (ele.CSTANDARD_MIN_VALUE * 1 +ele.LOWER_TOLERANCE)) {
                                        ele.CRESULT = 'NG'
                                    }else {
                                        ele.CRESULT = 'OK'
                                    }
                                }else {  //上下限值都存在
                                    //判断录入值是否符合上下限，符合则结果为OK
                                    if((ele.CSTANDARD_MAX_VALUE * 1 +ele.UPPER_TOLERANCE) >= Number(ele.valueData[index1]) && Number(ele.valueData[index1]) >= (ele.CSTANDARD_MIN_VALUE * 1-ele.LOWER_TOLERANCE)) {
                                        ele.CRESULT = 'OK'
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                            }
                            
                            // if(a == 'NG'){
                            //     ele.CRESULT = 'NG'
                            // }
                        } else {
                            ele.CRESULT = 'OK'
                        }
                    } else {
                        if(limitValue === 'CSTANDARD_MIN_VALUE'){
                            ele.CSTANDARD_MIN_VALUE = value
                        }else if (limitValue === 'CSTANDARD_MAX_VALUE') {
                            ele.CSTANDARD_MAX_VALUE = value
                        }else{
                            ele.valueData[index1] = value
                        }
                        
                        ele.contentNumb = 0
                        if(ele.CIS_CHECK_RESULT  == 'Y') {
                            ele.visible[index1] = true
                            let a = ele.CRESULT
                            if(ele.CTYPE == 2){
                                if(ele.CCOMPUTE_SYMBOL1 == '≥'){
                                    if( ele.valueData[index1]*1 >= ele.CSTANDARD_VALUE ){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                if(ele.CCOMPUTE_SYMBOL1 == '≤'){
                                    if(ele.valueData[index1]*1 <= ele.CSTANDARD_VALUE){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                if(ele.CCOMPUTE_SYMBOL1 == '＞'){
                                    if( ele.valueData[index1]*1 > ele.CSTANDARD_VALUE ){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                if(ele.CCOMPUTE_SYMBOL1 == '＜'){
                                    if(ele.valueData[index1]*1 < ele.CSTANDARD_VALUE ){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                if(ele.CCOMPUTE_SYMBOL1 == '='){
                                    if(ele.CSTANDARD_VALUE == ele.valueData[index1]*1){
                                        ele.CRESULT = 'OK'  
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                                
                            } else {
                                if (!ele.CSTANDARD_MIN_VALUE && !ele.CSTANDARD_MAX_VALUE) {
                                    ele.CRESULT = 'OK'
                                }else if (ele.CSTANDARD_MAX_VALUE && !ele.CSTANDARD_MIN_VALUE) {  //有上限值无下限值
                                    if (Number(ele.valueData[index1]) > (ele.CSTANDARD_MAX_VALUE * 1 +ele.UPPER_TOLERANCE)) {
                                        ele.CRESULT = 'NG'
                                    }else {
                                        ele.CRESULT = 'OK'
                                    }
                                }else if (!ele.CSTANDARD_MAX_VALUE && ele.CSTANDARD_MIN_VALUE) { //有下限值无上限值
                                    if (Number(ele.valueData[index1]) < (ele.CSTANDARD_MIN_VALUE * 1 +ele.LOWER_TOLERANCE)) {
                                        ele.CRESULT = 'NG'
                                    }else {
                                        ele.CRESULT = 'OK'
                                    }
                                }else {  //上下限值都存在
                                    //判断录入值是否符合上下限，符合则结果为OK
                                    if((ele.CSTANDARD_MAX_VALUE * 1 +ele.UPPER_TOLERANCE) >= Number(ele.valueData[index1]) && Number(ele.valueData[index1]) >= (ele.CSTANDARD_MIN_VALUE * 1-ele.LOWER_TOLERANCE)) {
                                        ele.CRESULT = 'OK'
                                    } else {
                                        ele.CRESULT = 'NG' 
                                    }
                                }
                            }
                            // if(a == 'NG'){
                            //     ele.CRESULT = 'NG'
                            // }
                        } else {
                            ele.CRESULT = 'OK'
                        }
                    }
                    
                    ele.CINPUT_VALUE = ''
                    ele.valueData.forEach((r,valueindex) => {
                        if(valueindex == 0){
                            ele.CINPUT_VALUE =  r
                        } else {
                            ele.CINPUT_VALUE += ';' + r
                        }
                    })
                    console.log(ele,'ele')
                }
                //文本框
                if(ele.CINPUT_TYPE == 0) {
                    //是否需要正则校验
                    if(ele.CCHECK_CONTENT_NAME != null){ 
                        let reg = new RegExp(ele.CCHECK_CONTENT_NAME)//存储后端返回的正则表达式
                        ele.valueData[index1] = value
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            // if(ele.CINPUT_VALUE){
                            //     ele.CINPUT_VALUE = + ';' + value
                            // } else {
                            //     ele.CINPUT_VALUE = value
                            // }
                            
                            ele.contentText = 0  
                        } else {
                            // if(ele.CINPUT_VALUE){
                            //     ele.CINPUT_VALUE = + ';' + value
                            // } else {
                            //     ele.CINPUT_VALUE = value
                            // } //将录入值赋值到数据源中
                            
                            ele.contentText = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }

                        if(value.includes('/')){
                            
                            let valuelist =  value.split('/')
                            if(ele.CIS_CHECK_RESULT  == 'Y') {
                                ele.visible[index1] = true
                                let vnum = 0
                                valuelist.forEach(v=>{
                                    if(v == undefined || v== null || v== ''){
                                        return
                                    }
                                    //判断录入值是否符合上下限，符合则结果为OK
                                    if(!((ele.CSTANDARD_MAX_VALUE*1+ele.UPPER_TOLERANCE*1) >= Number(v) && Number(v) >= (ele.CSTANDARD_MIN_VALUE*1-ele.LOWER_TOLERANCE*1))) {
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
                            }
                        } else {
                            if(ele.CIS_CHECK_RESULT  == 'Y') {
                                ele.visible[index1] = true
                                let a = ele.CRESULT
                                //判断录入值是否符合上下限，符合则结果为OK
                                if((ele.CSTANDARD_MAX_VALUE*1+ele.UPPER_TOLERANCE*1) >= Number(value) && Number(value) >= (ele.CSTANDARD_MIN_VALUE*1-ele.LOWER_TOLERANCE*1)) {
                                    ele.CRESULT = 'OK'
                                } else {
                                    ele.CRESULT = 'NG' 
                                }
                                if(a == 'NG'){
                                    ele.CRESULT = 'NG'
                                }
                            } else {
                                ele.CRESULT = 'OK'
                            }
                        }
                       
                    } else {
                        ele.valueData[index1] = value
                        ele.contentText = 0
                        if(value.includes('/')){
                            
                            let valuelist =  value.split('/')
                            if(ele.CIS_CHECK_RESULT  == 'Y') {
                                ele.visible[index1] = true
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
                            }
                        } else {
                            if(ele.CIS_CHECK_RESULT  == 'Y') {
                                ele.visible[index1] = true
                                let a = ele.CRESULT
                                //判断录入值是否符合上下限，符合则结果为OK
                                if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                    ele.CRESULT = 'OK'
                                } else {
                                    ele.CRESULT = 'NG' 
                                }
                                if(a == 'NG'){
                                    ele.CRESULT = 'NG'
                                }
                            } else {
                                ele.CRESULT = 'OK'
                            }
                        }
                    }
                        ele.CINPUT_VALUE = ''
                        ele.valueData.forEach((r,valueindex) => {
                            if(valueindex == 0){
                                ele.CINPUT_VALUE =  r
                            } else {
                                ele.CINPUT_VALUE += ';' + r
                            }
                        })

                  
                }
                //单选框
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
                if(ele.CINPUT_TYPE != 0 && ele.CINPUT_TYPE != 1 && index + 1 <= this.state.dataAll.length - 1){
                    if(this.state.dataAll[index + 1].CINPUT_TYPE == 0  || this.state.dataAll[index + 1].CINPUT_TYPE == 1){
                        document.getElementById(`element${index+1}${0}`).select()
                    }
                }
                
            }
            //进度条，未填多少项
            if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                num++
            } 
            if(item.CTEMPLATE_ITEM_TAG&&ele.CTEMPLATE_ITEM_TAG==item.CTEMPLATE_ITEM_TAG){
                grouping.push(ele)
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
        //根据分组自动判断结果--JYDZ
        let CINPUT_VALUE_YQ = "" //要求
        let CINPUT_VALUE_SC = "" //实测
        let CINPUT_VALUE_PD = "" //判定
        let CINPUT_VALUE_CRESULT = "" //判定
        grouping.forEach((ele,i)=>{
            if(ele.CTEMPLATE_ITEM_NAME.includes('要求')){
                CINPUT_VALUE_YQ=ele.valueData[index1]
                if (CINPUT_VALUE_YQ&&!(this.extractAndValidateRange(CINPUT_VALUE_YQ).valid)&&item.CTEMPLATE_ITEM_NAME.includes('要求')) {
                    console.log(CINPUT_VALUE_YQ,this.extractAndValidateRange(CINPUT_VALUE_YQ).valid,'0000');
                    ele.visible1=true
                }else{
                    ele.visible1=false
                }
            }
            if(ele.CTEMPLATE_ITEM_NAME.includes('实际')||ele.CTEMPLATE_ITEM_NAME.includes('实测')){
                CINPUT_VALUE_SC=ele.valueData[index1] 
            }
            if(ele.CTEMPLATE_ITEM_NAME.includes('判断')||ele.CTEMPLATE_ITEM_NAME.includes('判定')){
                CINPUT_VALUE_PD=ele.valueData[index1] 
            }
        })
        if(grouping.length){
            //获取要求
            let CINPUT_VALUE_YQ_DATA=this.extractAndValidateRange(CINPUT_VALUE_YQ)
            //要求符合则判断
            if(CINPUT_VALUE_YQ_DATA.valid&&CINPUT_VALUE_SC){
                if(this.isValueInRange(CINPUT_VALUE_SC,CINPUT_VALUE_YQ_DATA)){
                    CINPUT_VALUE_PD="ACC"
                    CINPUT_VALUE_CRESULT="OK"
                }else{
                    CINPUT_VALUE_PD="Rej"
                    CINPUT_VALUE_CRESULT="NG"
                }
                grouping.forEach((ele,i)=>{
                    if(ele.CTEMPLATE_ITEM_NAME.includes('判断')||ele.CTEMPLATE_ITEM_NAME.includes('判定')){
                        ele.CINPUT_VALUE =CINPUT_VALUE_PD
                        ele.CRESULT =CINPUT_VALUE_CRESULT
                        console.log(CINPUT_VALUE_PD,'000');
                    }
                })

            }
            // 遍历 grouping 数组，替换 resultAll 中的对象
            grouping.forEach((ele, i) => {
                const index = resultAll.findIndex(item => item.CID === ele.CID);
                if (index !== -1) {
                    resultAll[index] = {...ele};
                }
            });
        }
        //用搜索条件进行过滤
        let arr  = result.filter(item => item.CTEMPLATE_ITEM_NAME.includes(this.state.search) === true)
        this.setState({dataAll: resultAll,data:arr,itemnum: arr.length - num,option:'' })
    }
    //要求格式校验、范围提取
    extractAndValidateRange=(str)=>{
        const regex = /^(>|<|=|≥|≤|>=|<=)?(-?\d+(\.\d+)?)([^\d\w.]+(-?\d+(\.\d+)?))?([a-zA-Z]*)$/;
        if (!regex.test(str)) {
            return { valid: false, value: null };
        }
        let match = str.match(/^(>|<|=|≥|≤|>=|<=)?(-?\d+(\.\d+)?)([^\d\w.]+(-?\d+(\.\d+)?))?([a-zA-Z]*)$/);
    
        if (match) {
            let operator = match[1];
            let start = parseFloat(match[2]);
            let separator = match[4];
            let end = separator ? parseFloat(match[5]) : null;
            let unit = match[7].trim();
    
            if (operator) {
                // 单边范围
                if (operator === '>' || operator === '≥' || operator === '>=') {
                    start = start;
                    end = Infinity;
                } else if (operator === '<' || operator === '≤' || operator === '<=') {
                    end = start;
                    start = -Infinity;
                } else if (operator === '=') {
                    start = end = start;
                }
                return { valid: true, value: { start, end, unit,operator } };
            } else if (separator) {
                // 范围值
                return { valid: true, value: { start, end, unit } };
            } else {
                // 单个数值
                return { valid: true, value: { start, end: start, unit} };
            }
        }
    
        return { valid: false, value: null };
    };
    //录入范围校验
    isValueInRange=(valueStr, rangeResult)=> {
        if (!rangeResult.valid) {
            return false;
        }
        const { start, end, unit,operator} = rangeResult.value;
    
        // 检查输入值是否包含连接符
        if (/[^\d.-]/.test(valueStr.replace(/[\d.-]+/, ''))) {
            return false;
        }
        // 提取输入值的数值部分
        const valueMatch = valueStr.match(/(-?\d+(\.\d+)?)*/);
        if (!valueMatch || valueMatch[0] === '') {
            return false;
        }
    
        const inputValue = parseFloat(valueMatch[0]);
        console.log(start,end);
        
    
       // 根据操作符进行比较
    if (operator) {
        switch (operator) {
            case '>':
                return inputValue > start;
            case '≥':
                return inputValue >= start;
            case '>=':
                return inputValue >= start;
            case '<':
                return inputValue < end;
            case '≤':
                return inputValue <= end;
            case '<=':
                return inputValue <= end;
            case '=':
                return inputValue === start;
            default:
                return false;
        }
    } else {
        // 默认比较
        return inputValue >= start && inputValue <= end;
    }
    };
    //录入值后失焦
    onBlur = (e,item,index,i) => {
        let result = []
        let resultAll = []
        let num = 0
        this.state.dataAll.forEach(ele => {
            ele.visible = new Array(ele.CINPUT_COUNT).fill(false)
            ele.visible1 =false
            if(item.CID == ele.CID) {
                if(index == 0) {
                    ele.visibleNumb = false
                } else if(index == 1) {
                    ele.visibleText = false
                }
                if(
                    item.CINPUT_TYPE == 1 && 
                    item.valueData[i] != undefined && 
                    item.valueData[i] != null &&
                    item.valueData[i] != '' &&
                    (!/^-?\d+(\.\d{1,6})?/.test(item.valueData[i]))
                ) {
                    
                    message.error(`${item.CTEMPLATE_ITEM_NAME}---第${i+1}录入值---${item.valueData[i]}不是规范数字，请输入规范数字`)
                    ele.valueData[i] = ''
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
    ChangeBlurAdd1 = (e,item,type,index) => {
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
                    this.ChangeInput(ele.CINPUT_VALUE,ele,type,index)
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
        let num = 0
        let dateTyte =0
        Array.forEach(ele => {
            if (ele.CTEMPLATE_ITEM_NAME=='送检时间'||ele.CTEMPLATE_ITEM_NAME=='送样时间') {
                // 测试字符串是否匹配正则表达式
                const timeRegex = /^(?:[01]\d|2[0-3]):[0-5]\d$/;
                if(!timeRegex.test(ele.CINPUT_VALUE)){
                    dateTyte++
                }
            }
            if(ele.CIS_MUST == 'Y') {
                if(ele.CINPUT_COUNT > 1){
                    if(ele.valueData.includes('')){
                        namelist.push(ele.CTEMPLATE_ITEM_NAME)
                    }
                } else {
                    if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                        namelist.push(ele.CTEMPLATE_ITEM_NAME)
                    } 
                }
                
                
            } 

            if(ele.CIS_CHECK_RESULT == 'Y'){
                num++
            }
            
            if(ele.CRESULT == 'NG') {
                arr.push(ele.CTEMPLATE_ITEM_NAME)
            }

            if(ele.CRESULT == 'OK') {
                ele.CRESULT = 1
            } 
            if(ele.CRESULT == 'NG'){
                ele.CRESULT = 0
            }
            params.push(ele)
        })
        if(namelist.length > 0) {
            //存在必填未填项
            this.setState({namelist,open: true})
            return
        }
        if(dateTyte > 0){
            Modal1.alert('校验错误',
                <div>
                    <div>
                        <div style={{color: 'red'}}>送检时间必须为："hh:mm"格式！（分号:必须为英文符号）</div>
                    </div>
                </div>,
                [
                    {text: '取消',onPress:()=>{}},
                    {text: '确定',onPress:()=>{
                    }},
                    
                ]
            )
            return
        }
        if(num > 0) {
            if(arr.length > 0) {
                //存在结果为NG
                Modal1.alert('结果判定',
                    <div>
                        <div>检验结果为Rej</div>
                        {/* <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap',paddingTop: '20px'}}>
                        <Radio.Group 
                            style={{width:'100%'}} 
                            buttonStyle="solid" 
                            size="large" 
                            onChange={(e) => this.setState({dispose: e.target.value})}
                        >
                                <Radio value={'MRB'}>MRB</Radio>
                                <Radio value={'UAI'}>UAI</Radio>
                                <Radio value={'返工'}>返工</Radio>
                        </Radio.Group>
                        </div> */}
                    </div>,
                    [
                        {text: '取消',onPress:()=>{return}},
                        {text: '确定',onPress:()=>{this.setState({rowResult: 'Rej'},()=>{
                            this.Postdata(params)
                        })}},
                        
                    ]
                )
            } else {
                this.setState({rowResult: 'Acc'},()=>{
                    this.Postdata(params)
                })
                
            }
        } else {
            // Modal1.alert('结果判定',
            //     <div>
                    
            //         <div>
            //             <div>请手动判定检验结果：</div>
            //             <div>
            //                 <Radio.Group 
            //                     style={{width:'100%'}} 
            //                     buttonStyle="solid" 
            //                     size="large" 
            //                     onChange={(e) => {
            //                         if(e.target.value == 'Rej') {
            //                             disabled = true
            //                         } else {
            //                             disabled = false
            //                         }
            //                         this.setState({rowResult: e.target.value,dispose:''})
            //                         }
            //                     }
            //                 >
            //                         <Radio value={'Acc'}>Acc</Radio>
            //                         <Radio value={'Rej'}>Rej</Radio>
                                
            //                 </Radio.Group>
            //             </div>
                        
            //         </div>
                    
                    
                    
            //     </div>,
            //     [
            //         {text: '取消',onPress:()=>{this.setState({rowResult:'',dispose:''})}},
            //         {text: '确定',onPress:()=>{
            //             if(this.state.rowResult == '') {
            //                 message.error('请选择判定结果')
            //                 return
            //             }
            //             this.Postdata(params)
                        
            //         }},
                    
            //     ]
            // )
            this.setState({rowResult: 'Acc'},()=>{
                this.Postdata(params)
            })
        }
        
    }
    //上传数据
    Postdata = (params) => {
        let json = {
            "InspectInfo": {
                "CTEMPLATE_ID":JSON.parse(localStorage.getItem('Inspectionprocessid')).CTEMPLATE_ID,
                "CPROCESS_ID":JSON.parse(localStorage.getItem('Inspectionprocessid')).CPROCESS_ID,
                "CUSER_CREATED":JSON.parse(localStorage.getItem('Inspectionprocessid')).CUSER_CREATED,
                'CINSPECT_TYPE': 2,
                'CREMARK': this.state.remark,
                "CRESULT":0,
                // "CRESULT":this.state.rowResult == 'Acc' ? 1: 2,
                "CNG_DISPOSAL":this.state.dispose,
            },
            'InspectOrder':JSON.parse(localStorage.getItem('Inspectionprocessid')).InspectOrder,
            "InspectItems": params,
            "IsYesterday":this.state.IsYesterday,
        }

        this.setState({spinning:true})
        
        Inspectiondata.Save(json).then(res => {
            this.setState({spinning:false})
            if(res.Success) {
                message.success(res.msg)
                setTimeout(() => {
                    this.goBack();//返回上一页
                    this.refrehFront();//刷新上一页
                }, 1000)
            }else{
                message.error(res.msg)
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
    ChangeDate = (date,item,type,index) => {
        this.ChangeInput(moment(date).format('YYYY/MM/DD'),item,type,index)
    }

    //新增项目
    add = () => {
        this.setState({addopen: true})
    }
    //新增项目确定
    addconfirm = () => {
        if(this.state.additem == '' || this.state.additem == null || this.state.additem == undefined){
            message.error('项目名不能为空')
            return
        }
        if(this.state.addinput == '' || this.state.addinput == null || this.state.addinput == undefined){
            message.error('结果值不能为空')
            return
        }
        let arr = []
        if(this.state.dataAll.length > 0) {
            this.state.dataAll.forEach(item => {
                arr.push(item)
            })
        }
         
        let object = {}
        object.CTEMPLATE_ITEM_ID = 0
        object.CTEMPLATE_ITEM_NAME = this.state.additem
        object.CTEMPLATE_ITEM_DESC = ''
        object.CSEQ += 1
        object.CTEMPLATE_ITEM_TAG = ''
        object.CSTANDARD_VALUE = ''
        object.CUNIT = this.state.addunit ? this.state.addunit:''
        object.CSTANDARD_MAX_VALUE = this.state.upstand ? this.state.upstand : ''
        object.CSTANDARD_MIN_VALUE = this.state.downstand ? this.state.downstand : ''
        object.CALARM_MAX_VALUE = this.state.upstand ? this.state.upstand : ''
        object.CALARM_MIN_VALUE = this.state.downstand ? this.state.downstand : ''
        object.CINPUT_VALUE = this.state.addinput
        object.CRESULT = 'OK'
        object.CCHECK_CONTENT = 0
        object.CCHECK_CONTENT_NAME = ''
        object.CCHECK_WAY = 0
        object.CDEFAULT_VALUE = ''
        object.CDEFAULT_VALUE_TYPE = ''
        object.CDEVIATION_TYPE = 0
        object.CENTERPRISE_CODE = 0
        object.CINPUT_TYPE = 0
        object.CIS_CHECK_RESULT = 'N'
        object.CINSTANCE_ID = ''
        object.CIS_CHEMISTAY_LAB = ''
        object.CIS_KEY_ITEM = ''
        object.CIS_MUST = 'N'
        object.CIS_PHYSICS_LAB = ''
        object.CIS_SHOW_STANDARD = 'N'
        object.CITEM_FREQ_PERIOD_ID = 0
        object.CLIST_SOURCE = null
        object.CLIST_SOURCE_TYPE = 0
        object.CORG_CODE = 0
        object.CREGEX_NAME = null
        object.CROWREMARK = ''
        object.CSTANDARD_MAX_ALLOW = 'Y'
        object.CSTANDARD_MIN_ALLOW = 'Y'
        object.CSTANDARD_VALUE_TYPE = ''
        object.CTEMPLATE_ITEM_CODE = ''
        object.CTOOL_ID = 0
        if(this.state.upstand && this.state.downstand && this.state.upstand1 && this.state.downstand1){
            if(Number(this.state.addinput) >= Number(this.state.downstand*1-this.state.downstand1*1) && Number(this.state.addinput) <= Number(this.state.upstand*1+this.state.upstand1*1)){
                object.CRESULT = 'OK'
            } else {
                object.CRESULT = 'NG'
            }
        } else if(this.state.upstand){
            if(Number(this.state.addinput) <= Number(this.state.upstand*1+this.state.upstand1*1)){
                object.CRESULT = 'OK'
            } else {
                object.CRESULT = 'NG'
            }
        } else if(this.state.downstand){
            if(Number(this.state.addinput) >= Number(this.state.downstand*1-this.state.downstand1*1)){
                object.CRESULT = 'OK'
            } else {
                object.CRESULT = 'NG'
            }
        }

        arr.push(object)
        let brr = []
        if(this.state.group){

        } else {
            //用搜索条件进行过滤
            brr  = arr.filter(item => item.CTEMPLATE_ITEM_NAME.includes(this.state.search) === true)
        }

        console.log(brr);
        
        this.setState({
            dataAll: arr,
            data: brr,
            addopen: false,
            additem: '',
            upstand:'',
            downstand:'',
            upstand1:'',
            downstand1:'',
            addinput:''
        })

    }
    //修改上下限
    ChangeStand = (value,item,type) => {
        let result = []
        let resultAll = []
        let num = 0
        this.state.dataAll.forEach(ele => {
            if(ele.CID == item.CID){
                if(type == 1) {
                    ele.CSTANDARD_MIN_VALUE = value
                } else if( type == 2){
                    ele.CSTANDARD_MAX_VALUE = value
                }
                //是否进行结果校验，若不校验则默认结果为OK
                if(ele.CIS_CHECK_RESULT  == 'Y') {
                    //判断录入值是否符合上下限，符合则结果为OK
                    // if(ele.CSTANDARD_MAX_VALUE >= Number(ele.CINPUT_VALUE) && Number(ele.CINPUT_VALUE) >= ele.CSTANDARD_MIN_VALUE) {
                    //     ele.CRESULT = 'OK'
                    // } else {
                    //     ele.CRESULT = 'NG' 
                    // }
                    if(ele.CSTANDARD_MAX_VALUE && ele.CSTANDARD_MIN_VALUE){
                        if(Number(ele.CINPUT_VALUE) >= Number(ele.CSTANDARD_MIN_VALUE*1-ele.LOWER_TOLERANCE*1) && Number(ele.CINPUT_VALUE) <= Number(ele.CSTANDARD_MAX_VALUE*1+ele.UPPER_TOLERANCE*1)){
                            ele.CRESULT = 'OK'
                        } else {
                            ele.CRESULT = 'NG'
                        }
                    } else if(ele.CSTANDARD_MAX_VALUE){
                        if(Number(ele.CINPUT_VALUE) <= Number(ele.CSTANDARD_MAX_VALUE*1+ele.UPPER_TOLERANCE*1)){
                            ele.CRESULT = 'OK'
                        } else {
                            ele.CRESULT = 'NG'
                        }
                    } else if(ele.CSTANDARD_MIN_VALUE){
                        if(Number(ele.CINPUT_VALUE) >= Number(ele.CSTANDARD_MIN_VALUE-ele.LOWER_TOLERANCE*1)){
                            ele.CRESULT = 'OK'
                        } else {
                            ele.CRESULT = 'NG'
                        }
                    }
                } else {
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
       console.log(arr);
       this.setState({dataAll: resultAll,data:arr,itemnum: arr.length - num })
    }

    // 数组去重
    uniqueByItenId=(array)=> {
        const seen = new Set()
        return array.filter(item => {
            if (!seen.has(item.CITEM_ID)) {
            seen.add(item.CITEM_ID)
            return true
            }
            return false
        });
    }


    SaveTest=()=>{
        let arr =this.uniqueByItenId(JSON.parse(localStorage.getItem('FirstMaterialprocessid')).InspectOrder) 
        let data = []
        arr.forEach(item => {
            this.state.data.forEach(item1 => {
                if (item1.CINPUT_TYPE == 1) {
                    data.push({
                        CITEM_ID:item.CITEM_ID,
                        CPROCESS_ID:JSON.parse(localStorage.getItem('FirstMaterialprocessid')).CPROCESS_ID,
                        CTEMP_ID:JSON.parse(localStorage.getItem('FirstMaterialprocessid')).CTEMPLATE_ID,
                        CTEMP_ITEM_ID:item1.CID,
                        CSTANDARD_VALUE:item1.CSTANDARD_VALUE ? item1.CSTANDARD_VALUE : null,
                        CMAX_STANDARD:item1.CSTANDARD_MAX_VALUE,
                        CMIN_STANDARD:item1.CSTANDARD_MIN_VALUE,
                        CTYPE:1,
                    });
                    }
                });
        });
        Inspectiondata.UpdateInspection(data).then(res => {
            this.setState({spinning:false})
            if(res.Success) {
                message.success(res.msg)
                // setTimeout(() => {
                //     this.goBack();//返回上一页
                //     this.refrehFront();//刷新上一页
                // }, 1000)
            }else{
                message.error(res.msg)
            }
        })
        // UpdateInspection
        
    }

    elementEnter = (item, index, i) => {
        this.state.dataAll.forEach((ele) => {
            if (item.CID === ele.CID) {
                if (index + 1 > this.state.dataAll.length - 1) {
                    return;
                }
                if ((this.state.dataAll[index + 1].CINPUT_TYPE === 0 || this.state.dataAll[index + 1].CINPUT_TYPE === 1) && i === item.valueData.length - 1) {
                    document.getElementById(`element${index + 1}${0}`).select();
                    return;
                }
                if (i + 1 <= item.valueData.length - 1) {
                    document.getElementById(`element${index}${i + 1}`).select();
                    return;
                }
            }
        });
    }
    

    render() {
        return (
            <div>
                <div style={{height: '35%'}}
                >
                    <Card style={{height: '100%'}}>
                            <Card.Body>
                                <div>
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
                                        搜索:
                                    </div>
                                    <div style={{width: '80%'}}>
                                        <Input.Search 
                                            value={this.state.search} 
                                            style={{ width: "100%" }} 
                                            allowClear 
                                            placeholder="请输入点检项目名称" 
                                            onSearch={this.ChangeSearch}  
                                            onChange={(e) => this.setState({search: e.target.value})}
                                        />
                                    </div>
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
                                        分组:
                                    </div>
                                    <div style={{width: '80%'}}>
                                    <Select 
                                        style={{width: '100%'}} 
                                        placeholder='项目分组'
                                        onChange={this.changeGroup} 
                                        getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                    >
                                        {
                                            this.state.groupList.length > 0 && this.state.groupList.map(ele => {
                                                return  <Option key={ele} value={ele}>{ele}</Option>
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
                                
                                </div>
                                {/* <Divider style={{borderBottom:'1px solid #000000'}} /> */}
                                
                                

                            </Card.Body>
                    </Card>
                </div>


                <div style={{height: '50vh',overflow: 'scroll'}}>
                    {
                        this.state.data.length > 0 && this.state.data.map((item,index) => {
                            return (
                                <div style={{border: '1px solid #CCCCCC' }}>
                                    <div
                                        style={{display: 'flex',flexWrap: 'wrap',width: '100%',paddingTop: '1vh',alignItems: 'center'}}
                                    >
                                        <div style={{ backgroundColor: '#F5F5F5',color: '#333',width: '30%' }}>
                                            {
                                                item.CIS_MUST == 'Y' ? <span style={{color:'red'}}>*</span>:''
                                            }
                                            {item.CTEMPLATE_ITEM_NAME}
                                        </div>
                                        <div style={{width: '68%'}}>
                                            {
                                                item.CINPUT_TYPE == 1
                                                ? <div  style={{display: 'flex',flexWrap:'wrap'}}>
                                                {
                                                    item.valueData.map((ele,i) => {
                                                        
                                                        return   <div style={{width: item.valueData.length>1?this.state.localObj.CTEMPLATE_ID=='167780248563782'
                                                        ||this.state.localObj.CTEMPLATE_ID=='185218324287558'&&item.valueData.length>2 ?'33%':'50%':'100%' }}>
                                                       
                                                                <Tooltip
                                                                    visible={item.visible[i]}
                                                                    color={
                                                                        item.CIS_CHECK_RESULT == 'Y'
                                                                        ?item.CTYPE == 2
                                                                            ? 
                                                                                (item.CCOMPUTE_SYMBOL1 == '≥' 
                                                                                ? ele >= Number(item.CSTANDARD_VALUE) ? '#99CC33':'#FF0000'
                                                                                : item.CCOMPUTE_SYMBOL1 == '≤'
                                                                                    ? ele <= Number(item.CSTANDARD_VALUE) ? '#99CC33':'#FF0000'
                                                                                    : item.CCOMPUTE_SYMBOL1 == '＞'
                                                                                        ? ele > Number(item.CSTANDARD_VALUE) ? '#99CC33':'#FF0000'
                                                                                        : item.CCOMPUTE_SYMBOL1 == '＜'
                                                                                            ? ele < Number(item.CSTANDARD_VALUE) ? '#99CC33':'#FF0000'
                                                                                            : ele == Number(item.CSTANDARD_VALUE) ? '#99CC33':'#FF0000')
                                                                            : (
                                                                                item.CRESULT == 'OK' ?  'green':'red'
                                                                                
                                                                                // ele >=item.CSTANDARD_MIN_VALUE-item.LOWER_TOLERANCE && ele <= item.CSTANDARD_MAX_VALUE+item.UPPER_TOLERANCE
                                                                                // ?'#99CC33':'#FF0000'
                                                                            )
                                                                        :'#000000'
                                                                    }       
                                                                    zIndex={99999}
                                                                    autoAdjustOverflow 
                                                                    title={<span>
                                                                        {
                                                                            (item.CTYPE == 2 
                                                                            // ? `标准值${item.CSTANDARD_VALUE}`
                                                                            ? <Input
                                                                            value={item.CSTANDARD_VALUE}
                                                                           
                                                                            // onBlur={(e) =>this.onBlur(e,item,1,i)}
                                                                            // onChange={(e) => this.ChangeInput(e,item,1,index,i,ele)}
                                                                            // onPressEnter={e =>this.elementEnter(item,index,i)}
                                                                        />

                                                                            :`范围值：${Number(item.CSTANDARD_MIN_VALUE)- Number(item.LOWER_TOLERANCE)}~${ Number(item.CSTANDARD_MAX_VALUE)+Number(item.UPPER_TOLERANCE)}`)
                                                                            + 
                                                                            (
                                                                                item.CIS_CHECK_RESULT == 'Y'
                                                                                ? item.CTYPE == 2
                                                                                    ? 
                                                                                        (item.CCOMPUTE_SYMBOL1 == '≥' 
                                                                                        ? ele >= Number(item.CSTANDARD_VALUE) ? '【录入值符合标准】': '【录入值不符合标准】'
                                                                                        : item.CCOMPUTE_SYMBOL1 == '≤'
                                                                                            ? ele <= Number(item.CSTANDARD_VALUE) ? '【录入值符合标准】': '【录入值不符合标准】'
                                                                                            : item.CCOMPUTE_SYMBOL1 == '＞'
                                                                                                ? ele > Number(item.CSTANDARD_VALUE) ? '【录入值符合标准】': '【录入值不符合标准】'
                                                                                                : item.CCOMPUTE_SYMBOL1 == '＜'
                                                                                                    ? ele < Number(item.CSTANDARD_VALUE) ? '【录入值符合标准】': '【录入值不符合标准】'
                                                                                                    : ele == Number(item.CSTANDARD_VALUE) ? '【录入值符合标准】': '【录入值不符合标准】')
                                                                                    : (
                                                                                        
                                                                                        
                                                                                        item.CRESULT === 'OK' ?
                                                                                        
                                                                                        
                                                                                        // ele >=Number(item.CSTANDARD_MIN_VALUE) - Number(item.LOWER_TOLERANCE) && ele <= Number(item.CSTANDARD_MAX_VALUE) + Number(item.UPPER_TOLERANCE)
                                                                                        // ?
                                                                                        '【录入值符合标准】' : '【录入值不符合标准】'
                                                                                    
                                                                                    )
                                                                                : '【录入值不需要结果校验】'
                                                                            )
                                                                        }
                                                                        </span>
                                                                    }
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                >
                                                                    <div style={{width: '100%'}}>
                                                                        <Input
                                                                            id={`element${index}${i}`}
                                                                            value={ele}
                                                                            style={{
                                                                                // width: '30%',
                                                                                marginTop: '1vh',
                                                                                color:
                                                                                item.CIS_CHECK_RESULT == 'Y'
                                                                                ?
                                                                                    item.CRESULT === 'OK'
                                                                                    ?'green' :'#FF0000'
                                                                                :'#000000',
                                                                            }}
                                                                            onBlur={(e) =>this.onBlur(e,item,1,i)}
                                                                            onChange={(e) => this.ChangeInput(e,item,1,index,i,ele)}
                                                                            onPressEnter={e =>this.elementEnter(item,index,i)}
                                                                        />

                                                                    </div>
                                                                    
                                                                </Tooltip>

                                                                {
                                                                    item.CIS_SHOW_STANDARD === 'Y' ? <div style={{width:'100%',display:'flex'}}>
    
                                                                    <Input
                                                                            id={`element${index}${i}`}
                                                                            value={item.CSTANDARD_MAX_VALUE}
                                                                            style={{
                                                                                // width: '100%',
                                                                                marginTop: '1vh',
                                                                                
                                                                            }}
                                                                            placeholder='上限值'
                                                                            // onBlur={(e) =>this.onBlur(e,item,1,i)}
                                                                            onChange={(e) => this.ChangeInput(e,item,1,index,i,'CSTANDARD_MAX_VALUE')}
                                                                            // onPressEnter={e =>this.elementEnter(item,index,i)}
                                                                        />
                                                                            <Input
                                                                            id={`element${index}${i}`}
                                                                            value={item.CSTANDARD_MIN_VALUE}
                                                                            style={{
                                                                                // width: '100%',
                                                                                marginTop: '1vh',
                                                                                
                                                                            }}
                                                                            placeholder='下限值'
                                                                            // onBlur={(e) =>this.onBlur(e,item,1,i)}
                                                                            onChange={(e) => this.ChangeInput(e,item,1,index,i,'CSTANDARD_MIN_VALUE')}
                                                                            // onPressEnter={e =>this.elementEnter(item,index,i)}
                                                                        />
                                                                        </div> : ''
                                                                }

                                                            

                                                        </div> 
                                                     
                                                    })
                                                }
                                                </div>
                                                : item.CINPUT_TYPE == 0
                                                ?
                                                <div  style={{display: 'flex',flexWrap: 'wrap'}}>
                                                {
                                                    (item.CTEMPLATE_ITEM_NAME!='送检时间'&& item.CTEMPLATE_ITEM_NAME!='送样时间')?
                                                    item.valueData?.map((ele,i) => {

                                                        return <div style={{width: item.valueData.length>1?this.state.localObj.CTEMPLATE_ID=='167780248563782'
                                                            ||this.state.localObj.CTEMPLATE_ID=='185218324287558'&&item.valueData.length>2 ?'33%':'50%':'100%' }}>
                                                            <Input.TextArea 
                                                                id={`element${index}${i}`}
                                                                value={ele}
                                                                autosize 
                                                                // style={{
                                                                //     // width: '50%',
                                                                //     marginTop: '1vh',
                                                                //     color:
                                                                //         ele >=item.CSTANDARD_MIN_VALUE-item.LOWER_TOLERANCE && 
                                                                //         ele <= item.CSTANDARD_MAX_VALUE+item.UPPER_TOLERANCE
                                                                //     ?'#FF0000':'green'
                                                                // }}
                                                                onBlur={(e) =>this.onBlur(e,item,1,i)}
                                                                onChange={(e) => this.ChangeInput(e,item,0,index,i)}
                                                                // onPressEnter={e =>this.elementEnter(item,index,i)}
                                                                onKeyPress={(e) => {
                                                                    if (e.key === 'Enter') {
                                                                        e.preventDefault()
                                                                        this.elementEnter(item, index, i);
                                                                    }
                                                                }}
                                                            />
                                                        </div> 
                                                    })
                                                    :
                                                    item.valueData?.map((ele,i) => {
                                                        return <div style={{width: item.valueData.length>1?this.state.localObj.CTEMPLATE_ID=='167780248563782'
                                                            ||this.state.localObj.CTEMPLATE_ID=='185218324287558'&&item.valueData.length>2 ?'33%':'50%':'100%' ,display:'flex',alignItems: 'center',}}>
                                                            <Tooltip
                                                                    visible={item?.visible1&&item.CTEMPLATE_ITEM_NAME.includes('要求')}
                                                                    color={
                                                                        'red'
                                                                    }       
                                                                    zIndex={99999}
                                                                    autoAdjustOverflow 
                                                                    title={<span>
                                                                       格式不正确
                                                                        </span>
                                                                    }
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                >
                                                                    
                                                                </Tooltip>
                                                            <Input.TextArea 
                                                                id={`element${index}${i}`}
                                                                value={ele}
                                                                style={{width:'70%'}}
                                                                autosize 
                                                                onBlur={(e) =>this.onBlur(e,item,1,i)}
                                                                onChange={(e) => this.ChangeInput(e,item,0,index,i)}
                                                                onKeyPress={(e) => {
                                                                    if (e.key === 'Enter') {
                                                                        e.preventDefault()
                                                                        this.elementEnter(item, index, i);
                                                                    }
                                                                }}
                                                            />
                                                            <Checkbox style={{marginLeft:'10px'}} checked={this.state.IsYesterday} onChange={(e)=>{
                                                                this.setState({ IsYesterday: e.target.checked })
                                                            }}>昨天</Checkbox>

                                                        </div> 
                                                    })
                                                }
                                                </div>
                                                : item.CINPUT_TYPE == 8
                                                ?
                                                <div>
                                                <Radio.Group 
                                                    id={`element${index}`}
                                                    style={{width:'100%'}} 
                                                    value={item.CINPUT_VALUE}
                                                    buttonStyle="solid" 
                                                    size="large" 
                                                    onChange={(e) => this.ChangeInput(e,item,8,index,)}
                                                >
                                                    {
                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                            return <Radio.Button 
                                                                    style={{textAlign:'center',}} 
                                                                    key={ele} 
                                                                    value={ele}
                                                                >
                                                                    {ele}
                                                                </Radio.Button>
                                                        })
                                                    }
                                                    
                                                </Radio.Group>
                                                </div>
                                                : item.CINPUT_TYPE == 4
                                                ?<div>
                                                    <Select 
                                                    id={`element${index}`}
                                                    style={{width: '70%'}} 
                                                    placeholder='录入值'
                                                    onChange={(e) => this.ChangeInput(e,item,4,index)} 
                                                    value={item.CINPUT_VALUE}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                >
                                                    {
                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                        })
                                                    }
                                                </Select>
                                                </div>
                                                :item.CINPUT_TYPE == 6
                                                ?<div>
                                                    <Select 
                                                    id={`element${index}`}
                                                    showSearch={false}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    mode='multiple' 
                                                    placeholder='录入值'
                                                    style={{width: '70%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,6,index)} 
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
                                                </div>
                                                :item.CINPUT_TYPE == 5
                                                ?<div> 
                                                <Select 
                                                    id={`element${index}`}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    allowClear
                                                    showSearch
                                                    placeholder='录入值'
                                                    style={{width: '70%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,5,index)} 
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
                                                </div> 
                                                :item.CINPUT_TYPE == 2
                                                ?<div>
                                                <DatePicker id={`element${index}`} style={{width: '70%'}} allowClear={false} value={moment(item.CINPUT_VALUE)} format={'YYYY/MM/DD'} onChange={(e) => this.ChangeDate(e,item,2,index)} />
                                                </div>
                                                :<div>
                                                    <Select 
                                                        id={`element${index}`}
                                                        getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                        mode='multiple' 
                                                        allowClear
                                                        showSearch
                                                        placeholder='录入值'
                                                        style={{width: '70%'}} 
                                                        onChange={(e) => this.ChangeInput(e,item,7,index)} 
                                                        onSearch={(e) => this.ChangeSearchAdd1(e,item)}
                                                        onBlur={(e) => this.ChangeBlurAdd1(e,item,7,index)}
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
                                                </div>
                                            }
                                        </div>
                                    </div>
                                    <div style={{fontSize: '14px'}}>
                                        {
                                            item.CIS_SHOW_STANDARD == 'Y'
                                            ? <div><span>标准值：</span><span style={{color: '#669999'}}>{item.CSTANDARD_VALUE}</span></div>
                                            : null
                                        }
                                    </div>
                                    <div style={{display: 'flex',flexWrap: 'wrap',width: '100%',paddingTop: '1vh',alignItems: 'center'}}>
                                            
                                    {
                                              item.CINPUT_TYPE == 1 ? '' :  <span style={{display: 'flex',flexWrap: 'wrap',width: '100%',paddingTop: '1vh',alignItems: 'center'}}>
                                               <div style={{fontSize: '14px',}}>
                                                {
                                                    item.CIS_SHOW_STANDARD == 'Y'
                                                    ? 
                                                        <div style={{marginTop: '1vh',}}>
                                                            <span>下限值：</span>
                                                            <span>{item.CSTANDARD_MIN_VALUE}</span>
                                                        </div>
                                                    : null
                                                }
                                            </div>
                                            <div style={{fontSize: '14px',}}>
                                                {
                                                    item.CIS_SHOW_STANDARD == 'Y'
                                                    ? 
                                                        <div style={{marginTop: '1vh',}}>
                                                            <span style={{fontSize: '14px',}}>上限值：</span>
                                                            <span style={{fontSize: '14px',}}>{item.CSTANDARD_MAX_VALUE}</span>
                                                        </div>
                                                    : null
                                                }
                                            </div>
                                              </span>
                                            }
                                            <div style={{fontSize: '14px',}}>
                                                {
                                                    item.CIS_SHOW_STANDARD == 'Y'
                                                    ? 
                                                        <div style={{marginTop: '1vh',}}>
                                                            <span style={{fontSize: '14px',}}>下公差：</span>
                                                            <span style={{fontSize: '14px',}}>{item.LOWER_TOLERANCE}</span>
                                                        </div>
                                                    : null
                                                }
                                            </div>
                                            <div style={{fontSize: '14px',}}>
                                                {
                                                    item.CIS_SHOW_STANDARD == 'Y'
                                                    ? 
                                                        <div style={{marginTop: '1vh',}}>
                                                            <span style={{fontSize: '14px',}}> 上公差：</span>
                                                            <span style={{fontSize: '14px',}}>{item.UPPER_TOLERANCE}</span>
                                                        </div>
                                                    : null
                                                }
                                            </div>
                                    </div>
                                </div>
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

                <Modal
                    title={<span>新增项目</span>}
                    visible={this.state.addopen}
                    style={{
                        width: '70%',
                    }}
                    bodyStyle={{height: '300px', overflowY: 'auto'}}
                    // onOk={this.Mustno}
                    onCancel={() => {
                        this.setState({
                            addopen: false,
                            additem:'',
                            upstand:'',
                            downstand:'',
                            upstand1:'',
                            downstand1:'',
                            addinput: '',
                        })
                    }}
                    footer={
                        [
                            <Button onClick={()=>{
                                this.setState({
                                addopen: false,
                                additem:'',
                                upstand:'',
                                downstand:'',
                                upstand1:'',
                                downstand1:'',
                                addinput: '',
                                })
                            }}>取消</Button>,
                            <Button style={{color: 'blue'}} onClick={this.addconfirm}>新增</Button>
                        ]
                    }
                >
                    <div>
                        <span>项目名：</span>
                        <Input style={{width: '70%'}} value={this.state.additem} onChange={(e) => this.setState({additem: e.target.value})}/>
                        <span style={{color:'red'}}>*</span>
                    </div>
                    <div style={{paddingTop: 30}}>
                        <span>标准值：</span>
                        <InputNumber
                            formatter={(value) => `${value}`}
                            parser={(value) =>  /^[+|-]?\d+(\.\d+)?/.test(value)?value:0}
                            style={{ width: "30%", }}
                            value={this.state.downstand}
                            placeholder='请输入下限'
                            onChange={(e) => this.setState({downstand: e})}
                        />
                        ~~~
                        <InputNumber
                            formatter={(value) => `${value}`}
                            parser={(value) =>  /^[+|-]?\d+(\.\d+)?/.test(value)?value:0}
                            style={{ width: "30%", }}
                            value={this.state.upstand}
                            placeholder='请输入上限'
                            onChange={(e) => this.setState({upstand: e})}
                        />
                        <InputNumber
                            formatter={(value) => `${value}`}
                            parser={(value) =>  /^[+|-]?\d+(\.\d+)?/.test(value)?value:0}
                            style={{ width: "30%", }}
                            value={this.state.downstand1}
                            placeholder='请输入下公差'
                            onChange={(e) => this.setState({downstand1: e})}
                        />
                        ~~~
                        <InputNumber
                            formatter={(value) => `${value}`}
                            parser={(value) =>  /^[+|-]?\d+(\.\d+)?/.test(value)?value:0}
                            style={{ width: "30%", }}
                            value={this.state.upstand1}
                            placeholder='请输入上公差'
                            onChange={(e) => this.setState({upstand1: e})}
                        />
                    </div>
                    <div style={{paddingTop: 30}}>
                        <span>结果值：</span>
                        <Tooltip
                            color={
                                (
                                    typeof this.state.upstand != 'string' &&
                                    this.state.upstand != '' && 
                                    this.state.upstand != undefined &&
                                    this.state.upstand != null
                                )
                                ? 
                                    (
                                        typeof this.state.downstand != 'string' && 
                                        this.state.downstand != undefined 
                                    )
                                    ?(this.state.addinput <= this.state.upstand+this.state.upstand1 && this.state.addinput >= this.state.downstand-this.state.downstand1) ? '#99CC33':'#FF0000'
                                    :  this.state.addinput <= this.state.upstand+this.state.upstand1 ?'#99CC33':'#FF0000'
                                : 
                                    (
                                        typeof this.state.downstand != 'string' && 
                                        this.state.downstand != undefined 
                                    )
                                    ? this.state.addinput >= this.state.downstand-this.state.downstand1 ? '#99CC33':'#FF0000'
                                    :  this.state.addinput <= this.state.upstand+this.state.upstand1 ?'#99CC33':'#FF0000'   
                            }       
                            autoAdjustOverflow 
                            title={<span>
                                {
                                    `范围值：${this.state.downstand-this.state.downstand1}~${this.state.upstand+this.state.upstand1}`
                                    + 
                                    (
                                        
                                        (
                                            typeof this.state.upstand != 'string' &&
                                            this.state.upstand != '' && 
                                            this.state.upstand != undefined &&
                                            this.state.upstand != null
                                        )
                                        ? 
                                            (
                                                typeof this.state.downstand != 'string' && 
                                                this.state.downstand != undefined 
                                            )
                                            ?(this.state.addinput <= this.state.upstand+this.state.upstand1 && this.state.addinput >= this.state.downstand-this.state.downstand1) ? '【录入值符合范围值】':'【录入值不在范围值内】'
                                            :  this.state.addinput <= this.state.upstand+this.state.upstand1 ?'【录入值符合范围值】':'【录入值不在范围值内】'
                                        : 
                                            (
                                                typeof this.state.downstand != 'string' && 
                                                this.state.downstand != undefined 
                                            )
                                            ? this.state.addinput >= this.state.downstand-this.state.downstand1 ? '【录入值符合范围值】':'【录入值不在范围值内】'
                                            :  this.state.addinput <= this.state.upstand+this.state.upstand1 ?'【录入值符合范围值】':'【录入值不在范围值内】'
                                    )
                                }
                                </span>
                            }
                            getPopupContainer={(triggerNode) => triggerNode.parentNode}
                        >
                            <InputNumber
                                formatter={(value) => `${value}`}
                                parser={(value) =>  /^[+|-]?\d+(\.\d+)?/.test(value)?value:0}
                                style={{ width: "70%", }}
                                value={this.state.addinput}
                                onChange={(e) => this.setState({addinput: e})}
                            />
                        </Tooltip>
                        <span style={{color:'red'}}>*</span>
                    </div>
                    <div style={{paddingTop: 30}}>
                        <span>单位：</span>
                        <Input style={{width: '70%'}} value={this.state.addunit} onChange={(e) => this.setState({addunit: e.target.value})}/>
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
                        height:'7vh',
                        display:'flex',
                        flexWrap: 'wrap',
                        justifyContent:'space-around' 
                        }}
                >

                    {
                        this.state.emptyData?.length === 0 ?    '' : <Button type='primary' disabled={this.state.flag} style={{height:'6vh',width: '33%'}} block onClick={this.SaveTest}>保存产品检验标准</Button> 
                    }

                    <Button type='primary' disabled={this.state.flag} style={{height:'6vh',width: '30%'}} block onClick={this.add}>新增项目</Button>
                    <Button type='primary' disabled={this.state.flag} style={{height:'6vh',width: '30%'}} block onClick={this.confirm}>提交</Button>
                </div>
            </div>
        )
    }
}

const InspectionInputCom = createForm()(InspectionInput);

export default connect( (arg) => {
    return { ...arg };
})(InspectionInputCom);