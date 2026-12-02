import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin,Modal,DatePicker,InputNumber} from 'antd';
import {  View, List,Card,Modal as Modal1 } from 'antd-mobile';
import * as Batchws from '../../../services/batchws';
// import debounce from 'lodash.debounce';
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



class InspectWSInput extends Inherit {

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
            sumscrap: 0,//报废数
            sumbad:0,//不良数
            badrate:0,//不良率
            fixnum:0,//修理数
        }

        // this.confirm = debounce(this.confirm, 800);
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
        this.setState({localObj: JSON.parse(localStorage.getItem('InspectWSLogInfo'))})
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        //接收服务中间件IP
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetTemplateItem()
        };
        // this.GetTemplateItem()
    }
    //根据任务id获取点检项目
    GetTemplateItem = () => {
        
        console.log(this.state.localObj);
        this.setState({spinning:true})
        Batchws.GetTemplateItem(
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
                        element.visible = false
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
            ele.visible = false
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
        let result = []
        let resultAll = []
        let num = 0
        let sumbad = 0
        let sumscrap = 0
        let badrate = 0
        let fixnum = 0
        this.state.dataAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(index == 0) {
                    ele.visibleNumb = false
                } else if(index == 1) {
                    ele.visibleText = false
                }
                console.log();
                if(
                    item.CINPUT_TYPE == 1 && 
                    item.CINPUT_VALUE != undefined && 
                    item.CINPUT_VALUE != null &&
                    item.CINPUT_VALUE != '' &&
                    (!/^-?\d+(\.\d{1,6})?$/.test(item.CINPUT_VALUE))
                ) {
                    
                    message.error(`${item.CTEMPLATE_ITEM_NAME}---录入值---${item.CINPUT_VALUE}不是规范数字，请输入规范数字`)
                    ele.CINPUT_VALUE = ''
                }
            }
            if(ele.CSUM_FIELD == 'bad') {
                sumbad += Number(ele.CINPUT_VALUE)
                badrate =  ((sumbad/this.state.localObj.CWORK_NUMBER)*100).toFixed('2')
            }
            if(ele.CSUM_FIELD == 'scrap') {
                sumscrap += Number(ele.CINPUT_VALUE)
                fixnum = sumbad - sumscrap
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
        // if(sumbad > this.state.localObj.CWORK_NUMBER){
        //     message.error('不良数超出报工数量,不能报工')
        // }
        // if(sumscrap > sumbad){
        //     message.error('报废数超出不良数,不能报工')
        // }
        
        this.setState({dataAll: resultAll,data:arr,sumbad,sumscrap,badrate,fixnum})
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
        if(this.state.sumbad > this.state.localObj.CWORK_NUMBER){
            message.error('不良数超出报工数量,不能报工')
            return
        }
        if(this.state.sumbad < this.state.sumscrap){
            message.error('报废数超出不良数,不能报工')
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
                "CTEMPLATE_ID":this.state.localObj.CTEMPLATE_ID,
                "CWC_ID":this.state.localObj.CWC_ID,
                "CPROCESS_ID":this.state.localObj.CPROCESS_ID,
                "CSCAN_BARCODE":this.state.localObj.CSCAN_BARCODE,
                "CUSER_CREATED":this.state.localObj.CUSER_CREATED,
                "CWORK_NUMBER":this.state.localObj.CWORK_NUMBER,
                "CUNIT":this.state.localObj.CUNIT,
                "CIS_FINISH":this.state.localObj.CIS_FINISH,
                "CREMARK": this.state.remark
            },
            "LogItems": params
        }
        this.setState({spinning:true})
        Batchws.WorkSubmitSave(json).then(res => {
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
    //上传数据
    // Postdata = (params) => {
    //     console.log(params);
    //     let OrderItems = []
    //     this.state.localObj.orderList.forEach(item => {
    //         OrderItems.push(
    //             {
    //                 "CSCAN_BARCODE":item.CORDER_NO,
    //                 "CWORK_NUMBER":item.CWORK_NUMBER,
    //             }
    //         )
    //     })
    //     let json = {
    //         "LogInfo": {
    //             "CTEMPLATE_ID":this.state.localObj.orderList[0].CTEMPLATE_ID,
    //             "CWC_ID":this.state.localObj.CWC_ID,
    //             "CPROCESS_ID":this.state.localObj.orderList[0].CPROCESS_ID,      
    //             "CNG_NUMBER":this.state.sumbad,
    //             "CSCRAP_NUMBER":this.state.sumscrap,
    //             "CUSER_CREATED":this.state.localObj.CUSER_CREATED,
    //             "CUNIT":this.state.localObj.CUNIT,
    //             "CREMARK": this.state.remark,
                
    //         },
    //         "OrderItems":OrderItems,
    //         "LogItems": params
    //     }
    //     this.setState({spinning:true})
    //     Batchws.SaveDatas(json).then(res => {
    //         this.setState({spinning:false})
    //         if(res.Success) {
    //             console.log(res);
    //             message.success(res.msg)
    //             setTimeout(() => {
                   
    //                 this.goBack();//返回上一页
    //                 this.refrehFront();//刷新上一页
    //             }, 1000)
    //         }
    //     })

    // }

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

    render() {
        return (
            <div>
                <div style={{height: '100%'}}
                    // style={{
                    //     width:'100%',
                    //     bottom:'58%',
                    //     // display:'flex',
                    //     // height: '200px',
                    //     position: "fixed",
                    // }}
                >
                    <Card style={{height: '100%'}}>
                            <Card.Body>
                            <div 
                                style={{
                                    width: '100%',
                                    display: 'flex',
                                    alignItems:'center',
                                    justifyContent: 'space-around',
                                    backgroundColor:'#99CC33'
                                }}
                            >
                                    <View 
                                        style={{
                                            // width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'space-around',
                                            backgroundColor:'#99CC33'
                                        }}
                                    >
                                        <View >不良数量:</View>
                                        <View style={{ color:'#FFFFFF', }} >{this.state.sumbad}</View>
                                    </View>
                                    <View 
                                        style={{
                                            // width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'space-around',
                                            backgroundColor:'#99CC33'
                                        }}
                                    >
                                        <View >不良率:</View>
                                        <View style={{ color:'#FFFFFF', }} >{this.state.badrate}%</View>
                                    </View>
                                </div>

                                <div 
                                    style={{
                                        width: '100%',
                                        display: 'flex',
                                        alignItems:'center',
                                        justifyContent: 'space-around',
                                        backgroundColor:'#99CC33'
                                    }}
                                >
                                    <View 
                                        style={{
                                            // width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'space-around',
                                            backgroundColor:'#99CC33'
                                        }}
                                    >
                                        <View >报废数量:</View>
                                        <View style={{ color:'#FFFFFF', }} >{this.state.sumscrap}</View>
                                    </View>
                                    <View 
                                        style={{
                                            // width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'space-around',
                                            backgroundColor:'#99CC33'
                                        }}
                                    >
                                        <View >修理数量:</View>
                                        <View style={{ color:'#FFFFFF', }} >{this.state.fixnum}</View>
                                    </View>
                                </div>
                                <div style={{height:'60px'}}>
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
                                    
                                    
                                    {/* <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            backgroundColor:'#99CC33'
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >报废数量:</View>
                                        <View style={{  width: "65%", color:'#003366' }} >{this.state.sumscrap}</View>
                                    </View> */}
                                </div>
                                
                                <View 
                                    style={{
                                        width: '100%',
                                        display: 'flex',
                                        alignItems:'center',
                                        justifyContent: 'left',
                                        paddingTop:10
                                    }}
                                >
                                    <View style={{  width: "25%", }} >报工数量:</View>
                                    <View style={{  width: "65%",color:'#669999' }} >{this.state.localObj.CWORK_NUMBER}</View>
                                </View>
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
                </div>
                
                <div 
                    style={{
                        overflow: 'scroll',
                        position: "fixed",
                        bottom: "10%", 
                        width: "100%",
                        top:'50%',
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

const InspectWSInputCom = createForm()(InspectWSInput);

export default connect( (arg) => {
    return { ...arg };
})(InspectWSInputCom);