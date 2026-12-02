import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin,Modal,DatePicker, InputNumber} from 'antd';
import {  View, List,Card,Modal as Modal1 } from 'antd-mobile';
import * as FirstMaterialItemdata from '../../../services/FirstMaterialItem';

import scanurl from '../../../assets/img/scan.png'
import * as Utils from '../../../utils/util';
import * as MD5 from '../../../utils/md5';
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

class UpdateInput extends Inherit {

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
            flag:false,
            rowResult: '',//检验结果
            dispose: '',//不合格处理方式
            // disabled:false,//不合格处理方式是否禁止选择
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
        this.setState({localObj: JSON.parse(localStorage.getItem('updateid'))})
    }

    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetTemplateItem()
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(process.env.NODE_ENV == 'development'){
            this.GetTemplateItem()
        }
      
    }
    //根据任务id获取点检项目
    GetTemplateItem = () => {
        
        console.log(this.state.localObj);
        this.setState({spinning:true})
        FirstMaterialItemdata.GetInspectItem(
            this.state.localObj.CID,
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
                        
                        if(element.CINPUT_TYPE == 2 && (element.CINPUT_VALUE == null || element.CINPUT_VALUE == '')){
                            element.CINPUT_VALUE = moment(CINPUT_VALUE)
                        }

                        if(element.CRESULT == 0){
                            element.CRESULT = 'NG'
                        } else if(element.CRESULT == 1){
                            element.CRESULT = 'OK'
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
                    this.setState({
                        data:[...arr],
                        itemnum:arr.length - num,
                        dataAll:[...arr],
                        sourcedata: res.data,
                        groupList:group,
                        remark:this.state.localObj.remark
                    })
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
        this.setState({dataAll: resultAll,data:arr,})
    }


    //下拉框新增 --- 存储输入值
    ChangeSearchAdd = (e,item) => {
        this.setState({option:e})
        if(e == ''){
            return
        }
        
    }
    //下拉框新增 --- 焦点离开
    ChangeBlurAdd = (e,item) => {
        console.log(this.state.option);
        
        this.state.dataAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(ele.CINPUT_TYPE == 5) {
                    ele.selectList.push(e.target.value)
                }
            }
        })
        if(this.state.option != ''){
            this.ChangeInput(this.state.option,item)
        }
        
        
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
        let arr = [] //存储结果为NG的项目
        let namelist = [] //存储必填未填项目
        let num = 0 //用来判断是否有项目需要结果校验 0表示没有 大于0表示存在

        Array.forEach(ele => {
            
            if(ele.CIS_MUST == 'Y') {
                if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                    namelist.push(ele.CTEMPLATE_ITEM_NAME)
                } 
            } 
            
            if(ele.CIS_CHECK_RESULT == 'Y'){
                num++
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
        if(num > 0) {
            if(arr.length > 0) {
                //存在结果为NG
                Modal1.alert('结果判定',
                    <div>
                        <div>检验结果为Rej</div>
                        <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap',paddingTop: '20px'}}>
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
                        </div>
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
            Modal1.alert('结果判定',
                <div>
                    
                    <div>
                        <div>请手动判定检验结果：</div>
                        <div>
                            <Radio.Group 
                                style={{width:'100%'}} 
                                buttonStyle="solid" 
                                size="large" 
                                onChange={(e) => {
                                    if(e.target.value == 'Rej') {
                                        disabled = true
                                    } else {
                                        disabled = false
                                    }
                                    this.setState({rowResult: e.target.value,dispose:''})
                                    }
                                }
                            >
                                    <Radio value={'Acc'}>Acc</Radio>
                                    <Radio value={'Rej'}>Rej</Radio>
                                
                            </Radio.Group>
                        </div>
                        
                    </div>
                    
                    
                    
                </div>,
                [
                    {text: '取消',onPress:()=>{this.setState({rowResult:'',dispose:''})}},
                    {text: '确定',onPress:()=>{
                        if(this.state.rowResult == '') {
                            message.error('请选择判定结果')
                            return
                        }
                        if(disabled) {
                            Modal1.alert('不合格处理方式',
                                <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap'}}>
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
                                </div>,
                                [
                                    {text: '取消',onPress:()=>{this.setState({rowResult:'',dispose: ''})}},
                                    {text: '确定',onPress:()=>{
                                        if(this.state.dispose == '') {
                                            message.error('请选择不合格处理方式')
                                            return
                                        }
                                        this.Postdata(params)
                                    }},
                                ]
                            )
                        } else {
                            this.Postdata(params)
                        }
                        
                    }},
                    
                ]
            )
        }
        
        
    }
    //上传数据
    Postdata = (params) => {
        // console.log(params);
        let json = {
            "InspectInfo": {
                "CID":this.state.localObj.CID,
                "CUSER_CREATED":this.state.localObj.CUSER_CREATED,
                'CREMARK': this.state.remark,
                "CRESULT":this.state.rowResult == 'Acc' ? 1: 2,
                "CNG_DISPOSAL":this.state.dispose,
            },
            "InspectItems": params
        }
        this.setState({spinning:true})
        FirstMaterialItemdata.Update(json).then(res => {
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
                                {/* <div style={{height:'60px'}}>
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
                                </div>
                                <Divider style={{borderBottom:'1px solid #000000'}} /> */}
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
                                
                                </div>
                                <Divider style={{borderBottom:'1px solid #000000'}} />
                                
                            </Card.Body>
                    </Card>
                </div>
                
                <div style={{height: '55vh',overflow: 'scroll'}}>
                    {
                        this.state.data.length > 0 && this.state.data.map((item,index) => {
                            return (
                                <div>
                                    <div
                                        style={{display: 'flex',flexWrap: 'wrap',width: '100%',paddingTop: '1vh',alignItems: 'center'}}
                                    >
                                        <div style={{ backgroundColor: '#F5F5F5',color: '#333',width: '30%' }}>
                                            {
                                                item.CIS_MUST == 'Y' ? <span style={{color:'red'}}>*</span>:''
                                            }
                                            {item.CTEMPLATE_ITEM_NAME}
                                        </div>
                                        <div style={{width: '60%'}}>
                                            {
                                                item.CINPUT_TYPE == 1
                                                ? <div  style={{display: 'flex',flexWrap:'wrap'}}>
                                                {
                                                    item.valueData?.map((ele,i) => {
                                                        
                                                        return  <Tooltip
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
                                                                            : (ele >=item.CSTANDARD_MIN_VALUE-item.LOWER_TOLERANCE && ele <= item.CSTANDARD_MAX_VALUE+item.UPPER_TOLERANCE
                                                                                ?'#99CC33':'#FF0000')
                                                                        :'#99CC33'
                                                                    }       
                                                                    zIndex={99999}
                                                                    autoAdjustOverflow 
                                                                    title={<span>
                                                                        {
                                                                            (item.CTYPE == 2 
                                                                            ? `标准值${item.CSTANDARD_VALUE}`
                                                                            :`范围值：${item.CSTANDARD_MIN_VALUE-item.LOWER_TOLERANCE}~${item.CSTANDARD_MAX_VALUE+item.UPPER_TOLERANCE}`)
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
                                                                                    : (ele >=item.CSTANDARD_MIN_VALUE-item.LOWER_TOLERANCE && ele <= item.CSTANDARD_MAX_VALUE+item.UPPER_TOLERANCE
                                                                                        ?'【录入值符合标准】': '【录入值不符合标准】')
                                                                                : '【录入值不需要结果校验】'
                                                                            )
                                                                        }
                                                                        </span>
                                                                    }
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                >
                                                                    <div style={{width: '33%'}}>
                                                                        <Input
                                                                            value={ele}
                                                                            style={{
                                                                                // width: '60%',
                                                                                marginTop: '1vh',
                                                                                color:
                                                                                    ele >=item.CSTANDARD_MIN_VALUE-item.LOWER_TOLERANCE && 
                                                                                    ele <= item.CSTANDARD_MAX_VALUE+item.UPPER_TOLERANCE
                                                                                ?'green' :'#FF0000',
                                                                            }}
                                                                            onBlur={(e) =>this.onBlur(e,item,1,i)}
                                                                            onChange={(e) => this.ChangeInput(e,item,1,i)}
                                                                        />
                                                                    </div>
                                                                    
                                                                </Tooltip>
                                                    })
                                                }
                                                </div>
                                                : item.CINPUT_TYPE == 0
                                                ?
                                                <div  style={{display: 'flex',}}>
                                                {
                                                    item.valueData?.map((ele,i) => {

                                                        return <div style={{width: '33%'}}>
                                                            <Input
                                                                value={ele}
                                                                style={{
                                                                    // width: '50%',
                                                                    marginTop: '1vh',
                                                                    color:
                                                                        ele >=item.CSTANDARD_MIN_VALUE-item.LOWER_TOLERANCE && 
                                                                        ele <= item.CSTANDARD_MAX_VALUE+item.UPPER_TOLERANCE
                                                                    ?'#FF0000':'green'
                                                                }}
                                                                onBlur={(e) =>this.onBlur(e,item,1,i)}
                                                                onChange={(e) => this.ChangeInput(e,item,0,i)}
                                                            />
                                                        </div> 
                                                    })
                                                }
                                                </div>
                                                : item.CINPUT_TYPE == 8
                                                ?
                                                <div>
                                                <Radio.Group 
                                                    style={{width:'100%'}} 
                                                    buttonStyle="solid" 
                                                    size="large" 
                                                    onChange={(e) => this.ChangeInput(e,item,8)}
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
                                                </div>
                                                :item.CINPUT_TYPE == 6
                                                ?<div>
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
                                                </div>
                                                :item.CINPUT_TYPE == 5
                                                ?<div> 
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
                                                </div> 
                                                :item.CINPUT_TYPE == 2
                                                ?<div>
                                                <DatePicker style={{width: '70%'}} allowClear={false} value={moment(item.CINPUT_VALUE)} format={'YYYY/MM/DD'} onChange={(e) => this.ChangeDate(e,item,2)} />
                                                </div>
                                                :<div>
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
                                                </div>
                                            }
                                        </div>
                                    </div>
                                    <div style={{fontSize: '8px'}}>
                                        {
                                            item.CIS_SHOW_STANDARD == 'Y'
                                            ? <div><span>标准值：</span><span style={{color: '#669999'}}>{item.CSTANDARD_VALUE}</span></div>
                                            : null
                                        }
                                    </div>
                                    <div style={{display: 'flex',flexWrap: 'wrap',width: '100%',paddingTop: '1vh',alignItems: 'center'}}>
                                            
                                            <div style={{fontSize: '8px',}}>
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
                                            <div style={{fontSize: '8px',}}>
                                                {
                                                    item.CIS_SHOW_STANDARD == 'Y'
                                                    ? 
                                                        <div style={{marginTop: '1vh',}}>
                                                            <span>上限值：</span>
                                                            <span>{item.CSTANDARD_MIN_VALUE}</span>
                                                        </div>
                                                    : null
                                                }
                                            </div>
                                            <div style={{fontSize: '8px',}}>
                                                {
                                                    item.CIS_SHOW_STANDARD == 'Y'
                                                    ? 
                                                        <div style={{marginTop: '1vh',}}>
                                                            <span>下公差：</span>
                                                            <span>{item.CSTANDARD_MIN_VALUE}</span>
                                                        </div>
                                                    : null
                                                }
                                            </div>
                                            <div style={{fontSize: '8px',}}>
                                                {
                                                    item.CIS_SHOW_STANDARD == 'Y'
                                                    ? 
                                                        <div style={{marginTop: '1vh',}}>
                                                            <span>上公差：</span>
                                                            <span>{item.CSTANDARD_MIN_VALUE}</span>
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

const UpdateInputCom = createForm()(UpdateInput);

export default connect( (arg) => {
    return { ...arg };
})(UpdateInputCom);