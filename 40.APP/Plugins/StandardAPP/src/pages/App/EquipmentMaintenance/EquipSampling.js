import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin} from 'antd';
import {  View, List,Card,ImagePicker   } from 'antd-mobile';
import * as equipsampldata from '../../../services/equipsampldata';
import scanurl from '../../../assets/img/scan.png'
import * as Utils from '../../../utils/util';
import * as MD5 from '../../../utils/md5';
import Inherit from '../Inherit';
import Item from 'antd/lib/list/Item';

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



class EquipSampling extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            data:[],
            dataAll:[],
            itemnum:0,
            option:[],
            search:'',
            spinning: false,
        }
    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetAlreadyTaskItems()

    };

    //接收用户数据
    BackUser = (user) => {
        var data = user.split(",");
        global.constants.userName = data[0];
        //当前用户名
        this.UserName = data[1];
        this.UserCode = data[0];
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(process.env.NODE_ENV == 'development'){
            this.GetAlreadyTaskItems()
        }
    }
    //根据任务id获取点检项目
    GetAlreadyTaskItems = () => {
        let ids = JSON.parse(localStorage.getItem('equipsampltempids'))
        let code = localStorage.getItem('equipsamplcode',)
        this.setState({spinning:true})
        equipsampldata.GetAlreadyTaskItems(code,this.UserCode,ids).then(res => {
            this.setState({spinning:false})
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                if(res.data.length > 0) {
                    let arr = []
                    let num = 0
                    res.data.forEach(element => {
                        if(element.ItemsInfo.length > 0) {
                            element.ItemsInfo.forEach(ele => {
                                if(ele.CINPUT_TYPE != 'NUMB' && ele.CINPUT_TYPE != 'TEXT') {
                                    ele.selectList = ele.CLIST_SOURCE.split(';')
                                }
                                ele.old_input_value = ele.CINPUT_VALUE
                                ele.CINPUT_VALUE = ''
                                arr.push({
                                    ...ele,
                                    CTEMP_NAME: element.TempInfo.CTEMP_NAME,
                                    CTASK_TAG: element.TempInfo.CTASK_TAG,
                                    files:[],
                                })
                                if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                                    num++
                                }
                            })
                            
                        }
                    });
                    console.log(arr);
                    this.setState({data:[...arr],itemnum:arr.length - num,dataAll:[...arr],sourcedata: res.data})
                }
            }
        })
    }
    //刷新数据
    Refresh() {
        this.setState({ 
            data:[],
            dataAll:[],
            itemnum:0,
            option:[],
            search:'',
            spinning: false,
        })
    }
    //搜索
    ChangeSearch = (e) => {
        console.log(e);
        //将当前分组点检项目中的搜索项目筛选出来
        if(this.state.dataAll.length > 0){
            let arr = []
            if(e != null && e != '') {
                arr  = this.state.dataAll.filter(item => item.CITEM_NAME.includes(e) === true)
            } else {
                arr = this.state.dataAll
            }
            this.setState({data:arr})
        }
    }
    //录入值修改
    ChangeInput = (e,item,type) => {
        console.log('录入',e);
        let value = null
        let num = 0 //填写了多少项
        if(type == 'input' || type == 'text' || type == "CHECKBOX") {
            value = e.target.value
        } else if(type == 'MULTYCOMBOX' || type == 'multiple') {
            if(typeof e == 'string'){
                value = e.replace(',',';')   
             } else{
                 value = e.join(';')
             }
        } else  {
            value = e
        }
        let result = []
        this.state.dataAll.forEach(ele => {
            if(ele.CID == item.CID) {
                //数字框
                if(ele.CINPUT_TYPE == 'NUMB'){
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.visibleNumb = false
                            ele.contentNumb = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.visibleNumb = true  //气泡框提示是否打开
                            ele.contentNumb = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }
                        if(ele.CIS_CHECK_RESULT) {
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CWARM_MAX >= Number(value) && Number(value) >= ele.CWARM_MIN) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG' 
                                ele.visibleNumb = true
                            }
                        } else {
                            ele.CRESULT = 'OK'
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.visibleNumb = false
                        ele.contentNumb = 0
                        if(ele.CIS_CHECK_RESULT) {
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CWARM_MAX >= Number(value) && Number(value) >= ele.CWARM_MIN) {
                                ele.CRESULT = 'OK'
                                ele.visibleNumb = false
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
                if(ele.CINPUT_TYPE == 'TEXT') {
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.visibleText = false
                            ele.contentText = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.visibleText = true  //气泡框提示是否打开
                            ele.contentText = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }

                        if(ele.CIS_CHECK_RESULT) {
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CWARM_MAX >= Number(value) && Number(value) >= ele.CWARM_MIN) {
                                ele.CRESULT = 'OK'
                            } else {
                                ele.CRESULT = 'NG' 
                                ele.visibleText = true
                            }
                        } else {
                            ele.CRESULT = 'OK'
                        }
                       
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.visibleText = false
                        ele.contentText = 0
                        if(ele.CIS_CHECK_RESULT) {
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CWARM_MAX >= Number(value) && Number(value) >= ele.CWARM_MIN) {
                                ele.CRESULT = 'OK'
                                ele.visibleText = false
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
                if(ele.CINPUT_TYPE == 'CHECKBOX') {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT) {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 'OK'
                        } else {
                            ele.CRESULT = 'NG'
                        }
                    } else {
                        ele.CRESULT = 'OK'
                    }
                }
                //下拉框
                if(ele.CINPUT_TYPE == 'COMBOX') {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT) {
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
                if(ele.CINPUT_TYPE == 'MULTYCOMBOX') {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 'OK'
                }
                //可新增下拉框
                if(ele.CINPUT_TYPE == 'COMBOX_ADD') {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT) {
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
                if(ele.CINPUT_TYPE == 'multiple') {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 'OK'
                }
            }
            //进度条，未填多少项
            if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                num++
            } 
            result.push(ele)
        })
        let arr  = result.filter(item => item.CITEM_NAME.includes(this.state.search) === true)

        this.setState({dataAll: result,data:arr,itemnum: result.length - num })
    }
    //录入值后失焦
    onBlur = (e,item,index) => {
        let result = []
        
        this.state.dataAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(index == 0) {
                    ele.visibleNumb = false
                } else if(index == 1) {
                    ele.visibleText = false
                }
                if(ele.CIS_SERVICE_CHECK) {
                
                    let json = {
                        "CHECK_URL": ele.CSERVICE,
                        "CHECK_PARAM": {INPUT_VALUE: ele.CINPUT_VALUE,INPUT_OBJ_JSON: this.state.data}
                    }
                    equipcheckdata.ItemInputCheck(json).then(res => {
                        console.log(res);
                        if(res.Success) {
                            message.success(res.msg)
                        } else {
                          ele.CINPUT_VALUE = res.data
                          e.target.value = res.data
                        }
                    })
                }
            }
            result.push(ele)

        })
        let arr  = result.filter(item => item.CITEM_NAME.includes(this.state.search) === true)
        this.setState({dataAll: result,data:arr})
    }


    //下拉框新增 --- 存储输入值
    ChangeSearchAdd = (e,item) => {
        this.setState({option:e})
        if(e == ''){
            return
        }
        
    }
    //下拉框新增 --- 焦点离开
    ChangeBlurAdd = (item) => {
        console.log(this.state.option);
        
        this.state.dataAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(ele.CINPUT_TYPE == 'COMBOX_ADD') {
                    ele.selectList.push(e)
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
                if(ele.CINPUT_TYPE == 'multiple') {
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

    //上传图片
    ChangeImage = (files,type,index,item) => {
        console.log(files,type,index,item);
        if(type == 'add') {
            //获取图片压缩后的文件
            let imgFiles = [];
            let arr = this.state.data
            let dataAll = this.state.dataAll
            files.forEach(file => {
                let url = file.url;
                Utils.compress(url, 800, 0.7).then(data => {
                    imgFiles.push({
                        ...file,
                        url: data,
                        CHID: item.CHID,
                        CDID: item.CID,
                        CFILE_SUFF: file.file.type.slice(6),
                        CMD5: MD5.MD5Crypto(data),
                        CFILE_BASE64: data
                    })
                    
                    arr.forEach(ele => {
                        if(item.CID == ele.CID){
                            ele.files = imgFiles
                        }
                    })
                    dataAll.forEach(element => {
                        if(item.CID == element.CID){
                            element.files = imgFiles
                        }

                    })
                    
                    this.setState({data: arr,dataAll})
                    console.log(arr);
                    
                })
            });
            
        } else {
            let arr = this.state.data
            let dataAll = this.state.dataAll
            arr.forEach(ele => {
                if(item.CID == ele.CID){
                    ele.files.splice(index,1)
                }
            })
            dataAll.forEach(ele => {
                if(item.CID == ele.CID){
                    ele.files.splice(index,1)
                }
            })
            console.log(arr);
            this.setState({data: arr,dataAll})
        }
    }
    //备注
    ChangeRecord = (e,item) => {
        let arr = this.state.data
        let dataAll = this.state.dataAll
        arr.forEach(ele => {
            if(ele.CID == item.CID) {
                ele.CREMARK = e.target.value
            }
        })
        dataAll.forEach(ele => {
            if(ele.CID == item.CID) {
                ele.CREMARK = e.target.value
            }
        })
        this.setState({data: arr,dataAll})
    } 

    //提交数据
    confirm = () => {
        let result = []
        let arr = []
        let MUSTnodata = []
        let Array = this.state.dataAll
        if(Array.length > 0) {

            // Array.forEach(item => {
            //     //将不符合正则表达式的点检项目挑出来
            //     if(item.contentNumb == 1 || item.contentText == 1){
            //         arr.push(item)
            //     }
            //     //将必填未填的点检项目挑出来
            //     if(item.CIS_MUST && (item.CINPUT_VALUE == null || item.CINPUT_VALUE == '')) {
            //         MUSTnodata.push(item)
            //     }
            //     item.visible = false
            // })
            // //是否存在不符合正则校验的
            // if(arr.length > 0) {
            //     this.setState({open: true,abnormal: arr, mustnodata: MUSTnodata,resultAll: Array})
            //     return
            // } else {
                    //将每个任务的点检项目归到同一个数组中
                    result = Object.values(Array.reduce((pre,cur)=>{
                        pre[cur.CHID]?pre[cur.CHID].push(cur):pre[cur.CHID] = [cur]
                        return pre
                    },{}))
                    //将每个任务的点检项目重新赋值到每个任务的ItemsInfo
                    let dataAll = this.state.sourcedata
                    dataAll.forEach((item,index) => {
                        if(item.ItemsInfo[0].CHID == result[index][0].CHID){
                            item.ItemsInfo = result[index]
                        }
                    })

                    this.Postdata(dataAll)
            // }
            
           
        }
        
    }

    Postdata = (params) => {
        //上传数据的参数
        params.forEach(item => {
            item.TempInfo.CRESULT = 'OK'
            item.TempInfo.CEMPOLYEE_NO =  this.state.UserCode
            item.TempInfo.CEMPOLYEE_NAME =  this.state.UserName
            item.ItemsInfo.forEach(ele => {
                if(ele.CRESULT == null) {
                    ele.CRESULT = 'OK'
                }
                if(ele.CRESULT == 'NG'){
                    item.TempInfo.CRESULT = 'NG'
                }
                item.FileInfo = item.FileInfo.concat(ele.files)
            })
        })
        console.log(params);
        this.setState({spinning:true})
        equipsampldata.AlreadyInspectionCommit(params).then(res => {
            this.setState({spinning:false})
            if(res.Success) {
                message.success(res.msg)
                setTimeout(() => {
                   
                    this.goBack();//返回上一页
                    this.refrehFront();//刷新上一页
                }, 1000)
            }
        })

    }

    render() {
        return (
            <div style={{height:'100%'}}>
                <div style={{height: '200px'}}>
                    <Card>
                            <Card.Body>
                                <div>
                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >设备编号:</View>
                                        <View style={{  width: "65%", color:'#669999' }} >{localStorage.getItem('equipsamplcode')}</View>
                                    </View>
                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >设备名称:</View>
                                        <View style={{  width: "65%",color:'#669999' }} >{localStorage.getItem('equipsamplname')}</View>
                                    </View>
                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >登录用户:</View>
                                        <View style={{  width: "65%",color:'#669999' }} >{`${this.UserCode}---${this.UserName}`}</View>
                                    </View>
                                </div>
                                <Divider style={{borderBottom:'1px solid #000000'}} />
                                
                                <div>
                                <div 
                                    style={{
                                        width: '100%',
                                        height: 20,
                                        marginTop: 20,
                                        paddingLeft: 10,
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
                                            style={{ width: "90%" }} 
                                            allowClear 
                                            placeholder="请输入点检项目名称" 
                                            onSearch={this.ChangeSearch}  
                                            onChange={(e) => this.setState({search: e.target.value})}
                                        />
                                    </div>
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
                <div 
                    style={{
                        overflow: 'scroll',
                        // position: "fixed",
                        bottom: "10%", 
                        width: "100%",
                        top:'30%',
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
                                            title={item.CITEM_NAME}
                                        />
                                        <Card.Body>
                                            <div>
                                                <span >模板名称：</span>
                                                <span style={{color:'#669999'}}>{`${item.CTEMP_NAME}----${item.CTASK_TAG}`}</span>
                                            </div>
                                            <div style={{padding:'10px 0',}}>
                                                <span >已点检值：</span>
                                                <span style={{color:'#339933',fontWeight:'bold'}}>{item.old_input_value}</span>
                                            </div>
                                            {
                                                item.CINPUT_TYPE == 'NUMB'
                                                ?<Tooltip
                                                    color='#FF0000'       
                                                    autoAdjustOverflow 
                                                    title={<span>
                                                        {
                                                        `范围值：${item.CWARM_MIN}~${item.CWARM_MAX}` 
                                                        +
                                                        (
                                                            item.CRESULT == 'NG'
                                                            ?(
                                                                item.contentNumb == 1 
                                                                ?`【${item.CREGULAR_TIPS},录入值不在范围内】`
                                                                : '【录入值不在范围内】' 
                                                            )
                                                            :(
                                                                item.contentNumb == 1
                                                                ?`【${item.CREGULAR_TIPS}】`
                                                                :''
                                                            )
                                                        )
                                                        }
                                                        </span>
                                                    }
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                >
                                                    <Input 
                                                        value={item.CINPUT_VALUE}
                                                        placeholder='录入值'
                                                        style={{width: '100%'}}
                                                        onBlur={(e) =>this.onBlur(e,item)}
                                                        onChange={(e) => this.ChangeInput(e,item,'input')}
                                                    />
                                                </Tooltip>
                                                : item.CINPUT_TYPE == 'TEXT'
                                                ?<Tooltip
                                                    color='#FF0000'       
                                                    autoAdjustOverflow 
                                                    title={<span>
                                                        {
                                                            `范围值：${item.CWARM_MIN}~${item.CWARM_MAX}` 
                                                            +   
                                                            (
                                                                item.CRESULT == 'NG'
                                                                ?(
                                                                    item.contentText == 1 
                                                                    ?`【${item.CREGULAR_TIPS},录入值不在范围内】`
                                                                    : '【录入值不在范围内】' )
                                                                :(
                                                                    item.contentText == 1
                                                                    ?`【${item.CREGULAR_TIPS}】`
                                                                    :''
                                                                )
                                                            )
                                                        }
                                                        </span>
                                                    }
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                >
                                                    <Input 
                                                        value={item.CINPUT_VALUE}
                                                        style={{width: '100%'}}
                                                        placeholder='录入值'
                                                        onBlur={(e) =>this.onBlur(e,item)}
                                                        onChange={(e) => this.ChangeInput(e,item,'text')}
                                                    />
                                                </Tooltip>
                                                : item.CINPUT_TYPE == 'CHECKBOX'
                                                ?<Radio.Group 
                                                    style={{width:'100%'}} 
                                                    buttonStyle="solid" 
                                                    size="large" 
                                                    onChange={(e) => this.ChangeInput(e,item,'CHECKBOX')}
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
                                                : item.CINPUT_TYPE == 'COMBOX'
                                                ? <Select 
                                                    style={{width: '100%'}} 
                                                    placeholder='录入值'
                                                    onChange={(e) => this.ChangeInput(e,item,'COMBOX')} 
                                                    value={item.CINPUT_VALUE}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                >
                                                    {
                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                        })
                                                    }
                                                </Select>
                                                :item.CINPUT_TYPE == 'MULTYCOMBOX'
                                                ? <Select 
                                                    showSearch={false}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    mode='multiple' 
                                                    placeholder='录入值'
                                                    style={{width: '100%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,'MULTYCOMBOX')} 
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
                                                :item.CINPUT_TYPE == 'COMBOX_ADD'
                                                ? <Select 
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    allowClear
                                                    showSearch
                                                    placeholder='录入值'
                                                    style={{width: '100%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,'COMBOX_ADD')} 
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
                                                : <Select 
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    mode='multiple' 
                                                    allowClear
                                                    showSearch
                                                    placeholder='录入值'
                                                    style={{width: '100%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,'multiple')} 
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
                                                
                                            }
                                            <div style={{paddingTop: 10}}>
                                                <span>上传图片：</span>
                                                <ImagePicker
                                                    style={{
                                                        // height: "80px",
                                                        width: "100%",
                                                    }}
                                                    files={item.files}
                                                    onChange={(e,type,index) => this.ChangeImage(e,type,index,item)}
                                                    onImageClick={(index, fs) => console.log(index, fs)}
                                                    selectable={item.files.length < 7}
                                                    multiple={true}
                                                />
                                            </div>
                                            <div>
                                                <Input 
                                                    value={item.CREMARK}
                                                    placeholder='备注'
                                                    style={{width: '100%'}}
                                                    onChange={(e) => this.ChangeRecord(e,item,)}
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
                    <Button type='primary' style={{height:'50px',width: '100%'}} block onClick={this.confirm}>提交</Button>
                </div>
            </div>
        )
    }
}

const EquipSamplingCom = createForm()(EquipSampling);

export default connect( (arg) => {
    return { ...arg };
})(EquipSamplingCom);