import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import {debounce} from '../../../utils/util'
import { Button,Input, message,Divider,Select,Table,InputNumber ,notification} from 'antd';
import {  View, List,Card,Modal,SearchBar,Checkbox  } from 'antd-mobile';
import { RightOutlined }from '@ant-design/icons'
import * as FirstMaterialdata from '../../../services/FirstMaterial';
import scanurl from '../../../assets/img/scan.png'
import mo_lot from '../../../assets/img/molot.png'
import Inherit from '../Inherit';

var key = '1'

window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        // alert('111',barcode)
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

const CheckboxItem = Checkbox.CheckboxItem
const Alert = Modal.alert;


class FirstMaterialWarefire extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            defaultcount:0,//默认检验数量
            lotprocessID:'',//工单在制工序
            usercode:'',//员工编号
            username:'',//员工名称
            wipcode:'', //工单编号
            optionList:[],//工序选项
            process:'',//工序
            processname:'',//工序名
            mode:'',//模板
            modeList:[],//模板选项
            showSearch:false,//控制工单弹窗
            inputValue:'',//弹窗搜索
            poDatas: [],//弹窗列表
            orderArr:[],
            dataSource:[],
            columns:[
                {
                    title:'信息',
                    dataIndex:'CORDER_NO',
                    key:'CORDER_NO',
                    align:'center',
                    width:'75%',
                    render:(text,record)=>{
                        console.log(record);
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>工单编号：<span style={{color:'#669999'}}>{record.CORDER_NO}</span></div>
                                <div style={{textAlign: 'left'}}>产品型号：<span style={{color:'#669999'}}>{record.CITEM_NO}</span></div>
                                <div style={{textAlign: 'left'}}>流程卡号：<span style={{color:'#669999'}}>{record.CMO_LOT}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title:'操作',
                    dataIndex:'CITEM_NO',
                    key:'CITEM_NO',
                    align:'left',
                    width:'20%',
                    render: (text,record) => {
                        return(<Button danger onClick={(e)=>this.delwip(e,record)}>删除</Button>)
                    }
                },
            ],
        }
    }

    delwip=(e,reocrd) => {
        let arr = []
        this.state.dataSource.forEach(item => {
            if(reocrd.CID != item.CID) {
                arr.push(item)
            }
        })
        this.setState({dataSource: arr})
    }

    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        // this.GetTemplateByProcess()
    };


    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
     
        if(localStorage.getItem('FirstMaterialexpires') != null){
            const expires = localStorage.getItem('FirstMaterialexpires').split('|')
            if(new Date().getTime() - expires[2] > expires[3]) {
                this.setState({usercode:'',username:''})
            } else {
                this.setState({usercode:expires[0],username:expires[1]},()=>{
                })
            }
        }
        if(process.env.NODE_ENV == 'development'){
            // this.GetTemplateByProcess()
        }
        //自动聚焦输入框
        this.RequestFocus(() => {
            this.UserCodeInput.select();
        })
    }

    //通过模板获取工序下拉框
    GetProcessList(){
        console.log(this.state.mode);
        FirstMaterialdata.GetProcessList1(this.state.mode).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                if(res.data.length == 1) {
                    this.setState({process: res.data[0].CID,optionList:res.data})
                } else {
                    this.setState({optionList:res.data,process:''})
                }
            }
        })
    }

    //校验员工账号并返回员工名称
    GetEmpolyInfo(){
        FirstMaterialdata.GetEmpolyInfo(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                
                localStorage.setItem('FirstMaterialexpires',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
                this.WipCodeInput.select()
            // this.WipCodeInput.select()
                // document.getElementById('process').select()
                // this.GetTemplateByProcess();
            } else {
                this.UserCodeInput.select();
            }
        })
    }

    //获取模板
    GetTemplateByProcess(){
        FirstMaterialdata.GetTemplateByProcessbyuser(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log(res.data);
                this.setState({modeList:res.data},()=>{
                    // if(localStorage.getItem('FirstMaterialprocessid') != null) {
                    //     this.setState({mode:JSON.parse(localStorage.getItem('FirstMaterialprocessid')).CTEMPLATE_ID},()=>{
                    //         this.GetProcessList()
                    //     })
                        
                    // }
                })
            
            } 
        })
    }

    //模糊搜索获取工单数据
    GetLikeData(){
        FirstMaterialdata.GetLikeData1(this.state.process,this.state.inputValue).then(res => {
            if(res == undefined) return
            if(res.Success){
                console.log(res);
                this.setState({poDatas: res.data})
            } 
        })
    }
    
    //通过工单编号获取数据
    GetInfoByNo(num){
        let timer;
        clearTimeout(timer);
        timer = setTimeout(() => {
            this.GetInfoByNoTodo(num)
        }, 500);
    }
    GetInfoByNoTodo(num){
        let code = ""
        if(num == 1) {
            code = this.state.wipcode
            if(this.state.wipcode.slice(-2) == '-A' || this.state.wipcode.slice(-2) == '-B'){
                str = this.state.wipcode.slice(0,-2)
            }
        } else{
            if(this.state.orderArr.length > 1){
                this.state.orderArr.forEach(item => {
                    code += item.CMO_LOT + ';'
                })
            }else if(this.state.orderArr.length == 1){
                code = this.state.orderArr[0].CMO_LOT
            }
        }
        if(this.state.dataSource.length<1){
            FirstMaterialdata.GetQMLotInfoAndTempProcess(code).then(async res=>{
                if(res == undefined) return
                if(res.Success){
                    let arr = this.state.dataSource
                        this.setState({
                            modeList : res.data.TempLists,
                            mode : res.data.TempLists[0].CTEMPLATE_ID+'',
                            optionList:res.data.ProcessLists,
                            process:res.data.ProcessLists[0].CPROCESS_ID+'',
                            lotprocessID:res.data.ProcessLists[0].CID+'',
                            processname:`[${res.data.ProcessLists[0].CPROCESS_NO}]${res.data.ProcessLists[0].CPROCESS_NAME}`
                        })
                    var numb = await this.GetDefaultCountTodo(res.data.ProcessLists[0].CPROCESS_ID);
                    res.data.MoInfo.CINSPECT_QTY = numb;
                    arr.unshift(res.data.MoInfo)
                    this.setState({wipcode:""})     
                }
            })
        }
        else{

            FirstMaterialdata.GetQMLotInfoByNoProcess(code,this.state.process).then(res => {
                if(res == undefined) return
                if(res.Success){
                    let arr = this.state.dataSource
                    if(res.data.length > 0) {
                        res.data.forEach((item,index) => {

                            item.CINSPECT_QTY = this.state.defaultcount;
                            arr.unshift(item)
                            this.setState({wipcode:""})
                       
                    })
                }
                let data  = [...new Map(arr.map(item => [item.CID, item])).values()];
                this.setState({dataSource: [...data]},()=>{
                    console.log(this.state.dataSource);
                })
            } 
        })
    }
    }
     
     
    async GetDefaultCountTodo(processid){
        var res = await FirstMaterialdata.GetDefaultCount(processid);
            if(res == undefined) return 0
            if(res.Success){
                this.setState({defaultcount:res.data}) 
                this.state.dataSource.forEach(item=>{
                    if(item.CINSPECT_QTY==0)item.CINSPECT_QTY = res.data;
                })   
                return res.data 
            }else{
                return 0
            }
    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/FirstMaterial/FirstMaterialRecord");
    }

    //刷新数据
    Refresh() {
        this.setState({ 
            wipcode:'', //工单编号
            
            dataSource:[],
        })
    }

    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1'){
            key='1'
        }else if(index=='2'){
            key='2'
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
        
        if(key == '1'){
            this.setState({ usercode: barcode },() => {
                this.GetEmpolyInfo()
            })
        }  else {
            if(this.state.usercode == '' || this.state.username == '') {
            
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
            // if(this.state.process == '') {

            //     message.error( {
            //         content: '请选择工序',
            //         style: {
            //             marginTop: '20vh'
            //         }
            //     })
            //     document.getElementById('process').select()
            //     return
            // }
            if(this.state.dataSource.length > 0 &&this.state.dataSource.findIndex(v=>v.CORDER_NO  == barcode) != -1) {
                
                message.error( {
                    content: `工单${barcode}已存在,请不要重复扫描`,
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            } 
            let str = barcode
            if(barcode.slice(-2) == '-A' || barcode.slice(-2) == '-B'){
                str = barcode.slice(0,-2)
            }
            this.setState({ wipcode: str },() => {
                this.GetInfoByNo(1)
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

    //员工账号输入框值改变
    handleUserChange = (e) => {
        console.log('员工账号',e);
        this.setState({usercode: e.target.value})
    }
    

    //工单编号输入框回车
    handleWipEnter = (e) => {

        if(this.state.usercode == '' || this.state.username == '') {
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
        // if(this.state.process == '') {
        //     message.error( {
        //         content: '请选择工序',
        //         style: {
        //             marginTop: '20vh'
        //         }
        //     })
        //     document.getElementById('process').select()
        //     return
        // }
        if(e.target.value == '') {
            message.error( {
                content: '请输入工单号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        let str = this.state.wipcode
        if(this.state.wipcode?.slice(-2) == '-A' || this.state.wipcode?.slice(-2) == '-B'){
            str = this.state.wipcode.slice(0,-2)
        }

        this.setState({wipcode: str})

        if(this.state.dataSource.length > 0 &&this.state.dataSource.findIndex(v=>v.CORDER_NO  == str) != -1) {
            message.error( {
                content: `工单${this.state.wipcode}已存在,请不要重复扫描`,
                style: {
                    marginTop: '20vh'
                }
            })
            return
        } 

        this.GetInfoByNo(1)

    }
    
    //工单编号输入框值改变
    handleWipChange = (e) => {
        console.log('工单编号',e);
        this.setState({wipcode: e.target.value})
    }
    //工单弹窗
    changepiker = () =>  {
        if(this.state.usercode == '' || this.state.username == '') {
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
        if(this.state.process == '') {
            console.log('1111111');
            message.error( {
                content: '请选择工序',
                style: {
                    marginTop: '20vh'
                }
            })
            document.getElementById('process').select()
            return
        }
        this.setState({showSearch: true,orderArr:[]},() => {
            this.GetLikeData()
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
        console.log(value);
        this.GetLikeData()
    }
    //关闭弹窗
    closeSearch = () => {
        this.setState({showSearch: false})
    }
    //选择工单
    onSelectPO = (e,item) =>{
        // if(this.state.process == '') {
        //     message.error( {
        //         content: '请选择工序',
        //         style: {
        //             marginTop: '20vh'
        //         }
        //     })
        //     document.getElementById('process').select()
        //     return
        // }
        // console.log(item);
        // this.setState({wipcode: item.CORDER_NO,showSearch: false},() => {
        //     this.GetInfoByNo()
        // })
        let arr = this.state.orderArr
        if(e.target.checked) {
            arr.push(item)
        } else {
            arr.splice(arr.findIndex(v=>v.CMO_LOT == item.CMO_LOT),1)
        }
        

        this.setState({orderArr:arr})
    }

    OK = () => {
        let arr = []
        if(this.state.dataSource.length > 0) {
            if(this.state.orderArr.length > 0) {
                this.state.orderArr.forEach(item => {
                    if(this.state.dataSource.findIndex(v=>v.CORDER_NO  == item.CMO_LOT) != -1) {
                        arr.push(item)
                    } 
                })
            }
        }

        
        if(arr.length > 0) {
            Alert(
                '已存在工单',
                <div style={{height: '300px',overflow:'scroll'}}>
                    <div style={{color: 'red'}}>所选工单已存在,请不要重复选择</div>
                    <div style={{textAlign:'left'}}>重复选择的工单：</div>
                    <div style={{display: 'flex',justifyContent:'left',flexWrap:'wrap'}}>
                        {
                            arr.map(ele => {
                                return <div>{ele.CMO_LOT};</div>
                            })
                        }
                    </div>
                </div>,
                [{text:'确定',onPressEnter: () => {return}}]
            )
            return
        }
        this.setState({showSearch: false,wipcode: this.state.orderArr[0].CMO_LOT},() =>{
            this.GetInfoByNo(2)
        })
    }

    //选择工序
    processChange = (value) => {
        console.log('3333',value);
        if(value == undefined) {
            this.setState({process: '',processname:''})
        } else {
            
            this.setState({process: value.value,processname:value.label},()=>{
                // this.GetTemplateByProcess()
            })
            this.WipCodeInput.select()
            
        }
        
    }
    //工序下拉框输入
    ChangeSearch =(value) => {
        if(value == '') {
            this.setState({process:''})
        }
    }

    //选择模板
    modeChange = (value) => {
        // console.log('3333',value);
        if(value == undefined) {
            this.setState({mode: ''})
        } else {
            this.setState({mode: value},()=>{
                this.GetProcessList()
            })
            
        }
        
    }

    //送检数输入框值变化
    handleInsectQtyChange = (e,record) => {
        console.log(e);
        let arr = []
        this.state.dataSource.forEach(item => {
            if(item.CORDER_NO == record.CORDER_NO) {
                item.CINSPECT_QTY = e
            }
            arr.push(item)
        })
        console.log('222',arr);
        this.setState({dataSource:[...arr]})
    }
    

    //开工/完工 
    confirm = () => {
        if(this.state.usercode == '' || this.state.username == '') {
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
        if(this.state.process == '') {
            message.error( {
                content: '请选择工序',
                style: {
                    marginTop: '20vh'
                }
            })
            document.getElementById('process').select()
            return
        }
        if(this.state.dataSource.length <= 0) {
            message.error( {
                content: '请输入工单号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.WipCodeInput.select()
            return
        }

        let arr = []
        let num = 0
        this.state.dataSource.forEach(item => {
            if(item.CINSPECT_QTY == 0){
                num++
            }
            arr.push({CSCAN_BARCODE:item.CORDER_NO,CINSPECT_QTY:item.CINSPECT_QTY,item_no: item.CITEM_NO,CITEM_ID:item.CITEM_ID})
        })
        if(num > 0) {
            message.error( {
                content: '送检数不能为0',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        localStorage.setItem('FirstMaterialprocessid',JSON.stringify(
            {
                "CTEMPLATE_ID":this.state.mode,
                "CPROCESS_ID":this.state.process,
                "CUSER_CREATED":this.state.usercode,
                "InspectOrder": arr,
            }
        ))
        
        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/FirstMaterial/FirstMaterial');
            } else {
                this.goToSecondPage("填写明细", "/App/FirstMaterial/FirstMaterial");
            }
        }
        catch (exception) {
            Toast.info(exception.toString());
        }

    }

    render() {
        return (
            <div>
                <Card>
                    <Card.Body>
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',paddingTop:5}}>
                                <View style={{  width: "35%",fontSize:18 }} >员工账号：</View>
                                <Input
                                    // disabled
                                    style={{ width: "50%", }}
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
                                 <span style={{lineHeight: '35px',flex:'0 0 auto',marginLeft:5}}>{this.state.username}</span>
                            </View>
                            {/* <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                <View style={{  width: "35%",fontSize:18, }} >员工名称：</View>
                                <View style={{  fontSize:18,color:'#669999' }} >{this.state.username}</View>
                            </View> */}
                            
                        </div>
                        {/* <Divider style={{borderBottom:'1px solid #000000'}} /> */}
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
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
                                    id={'UserCodeInput'}
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('2') }} />}
                                    addonBefore={<RightOutlined onClick={this.changepiker} />}  
                                />
                            </View>
                        </div>
                        <div >
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "35%",fontSize:18 }} >选择模板：</View>
                                <Select
                                    id='process'
                                    allowClear
                                    showSearch
                                    style={{ width: "65%", }}
                                    value={this.state.mode}
                                    optionFilterProp="children"
                                    onChange={e=>this.modeChange(e)}
                                    filterOption={(input, option) =>{
                                        console.log(option.children.includes(input));
                                            return option.children.includes(input)
                                        }  
                                    }
                                    // onSearch={this.ChangeSearch}
                                >
                                    {
                                        this.state.modeList.length > 0 && this.state.modeList.map((item,index) => {
                                            return <Select.Option key={index}  value={`${item.CTEMPLATE_ID}`}>{item.CTEMPLATE_NAME}</Select.Option>
                                        })
                                    }
                                    
                                </Select>
                            </View>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "35%",fontSize:18 }} >选择工序：</View>
                                <Select
                                    id='processSelect'
                                    allowClear
                                    showSearch
                                    labelInValue
                                    style={{ width: "65%", }}
                                    value={this.state.process}
                                    optionFilterProp="children"
                                    onChange={e=>this.processChange(e)}
                                    filterOption={(input, option) =>{
                                        console.log(option.children.includes(input));
                                            return option.children.includes(input)
                                        }  
                                    }
                                    onSearch={this.ChangeSearch}
                                >
                                    {
                                        this.state.optionList.length > 0 && this.state.optionList.map((item,index) => {
                                            return <Select.Option key={index}  value={`${item.CPROCESS_ID}`}>{`[${item.CPROCESS_NO}]${item.CPROCESS_NAME}`}</Select.Option>
                                        })
                                    }
                                    
                                </Select>
                            </View>
                            {/* <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "35%",fontSize:18 }} >选择模板：</View>
                                <Select
                                    id='process'
                                    allowClear
                                    showSearch
                                    style={{ width: "65%", }}
                                    value={this.state.mode}
                                    optionFilterProp="children"
                                    onChange={e=>this.modeChange(e)}
                                    filterOption={(input, option) =>{
                                        console.log(option.children.includes(input));
                                            return option.children.includes(input)
                                        }  
                                    }
                                    // onSearch={this.ChangeSearch}
                                >
                                    {
                                        this.state.modeList.length > 0 && this.state.modeList.map((item,index) => {
                                            return <Select.Option key={index}  value={item.CID}>{`${item.CTEMPLATE_NAME}`}</Select.Option>
                                        })
                                    }
                                    
                                </Select>
                            </View> */}
                            {/* <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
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
                                    id={'UserCodeInput'}
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('2') }} />}
                                    addonBefore={<RightOutlined onClick={this.changepiker} />}  
                                />
                            </View> */}
                        </div>
                        <Divider style={{borderBottom:'1px solid #000000'}} />
                        {/* <div style={{width:'100%'}}>
                            <Table bordered scroll={{y: 300}} pagination={false} dataSource={this.state.dataSource} columns={this.state.columns}/>
                        </div> */}
                        
                    </Card.Body>
                </Card>
                <div 
                    style={{
                        overflow: 'scroll',
                        height: '400px',
                        width: "100%",
                        display:'flex',
                        flexWrap: 'wrap'
                    }}
                >
                    {
                        this.state.dataSource.length > 0 && this.state.dataSource.map((item,index) => {
                            return (
                                <Card style={{width:'100%',paddingBottom:60}}>
                                    <Card.Header
                                        title={`${item.CORDER_NO}`}
                                        thumb={mo_lot}
                                        extra={<Button danger onClick={(e)=>this.delwip(e,item)}>删除</Button>}
                                    />
                                    <Card.Body>
                                        {/* <div style={{textAlign: 'left'}}>工单编号：<span style={{color:'#669999'}}>{item.CORDER_NO}</span></div> */}
                                        <div style={{textAlign: 'left'}}>产品型号：<span style={{color:'#669999'}}>{item.CITEM_NO}</span></div>
                                        <div style={{textAlign: 'left'}}>流程卡号：<span style={{color:'#669999'}}>{item.CMO_LOT}</span></div>
                                        <div style={{textAlign: 'left'}}>在制工序：<span style={{color:'#669999'}}>{item.CPROCESS_NO}|{item.CPROCESS_NAME}</span></div>
                                        <div style={{textAlign: 'left'}}>客户代码：<span style={{color:'#669999'}}>{item.CUSTOMER_CODE}</span></div>
                                        <div style={{textAlign: 'left'}}>工单数量：<span style={{color:'#669999'}}>{item.CPLAN_QTY} {item.CUNIT}</span></div>
                                        <div style={{textAlign: 'left'}}>
                                            <span>检验数量：<InputNumber
                                                // disabled
                                                style={{ width: "70%", }}
                                                value={item.CINSPECT_QTY}
                                                placeholder="请输入送检数"
                                                min={0}
                                                formatter={(value) => `${value}`}
                                                parser={text=>/^\d+$/.test(text)?text:0}
                                                onChange={event => this.handleInsectQtyChange(event,item)}
                                                allowClear
                                            /></span>
                                            
                                        </div>
                                    </Card.Body>
                                </Card>
                            )
                        })
                    }
                </div>
                <Modal style={{ height: '85%' }} popup visible={this.state.showSearch} animationType="slide-up" >
                    <SearchBar
                        value={this.state.inputValue} placeholder="搜索工单或产品"
                        onSubmit={value => this.searchPO(value)} onClear={this.clear}
                        onCancel={this.clear} onChange={this.onChangeSearchTxt}
                        ref={ref => this.autoFocusInst = ref} />
                    <div style={{height: '80%',overflow: 'scroll'}} >
                        {
                            this.state.poDatas.length > 0 && this.state.poDatas.map((item) => {
                                return (
                                    <CheckboxItem key={item.CID} onChange={(e) => this.onSelectPO(e,item)}>
                                        <Card>
                                            <Card.Header
                                                title="工单-产品"
                                                thumb={mo_lot}
                                            />
                                            <Card.Body>
                                                <div style={{textAlign:'left'}}>工单：{item.CMO_LOT}</div>
                                                <div style={{textAlign:'left'}}>产品：{item.CITEM_NO}</div>
                                                <div style={{textAlign:'left'}}>流程卡：{item.CLOT}</div>
                                                <div style={{textAlign:'left'}}>在制工序：{item.CPROCESS}</div>
                                            </Card.Body>
                                        </Card>
                                    </CheckboxItem>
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
                            onClick={this.closeSearch}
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
                </Modal>
                   
                <div style={{ display:'flex',justifyContent:'space-around', position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
                    {/* <Button type='primary' style={{height:'50px',width: '45%',borderRadius:'20px'}} block onClick={this.confirm}>
                       取消
                    </Button> */}
                    <Button type='primary' style={{height:'50px',}} block onClick={this.confirm}>
                       检验
                    </Button>
                </div>
            </div>
        )
    }
}

const FirstMaterialWarefireCom = createForm()(FirstMaterialWarefire);

export default connect( (arg) => {
    return { ...arg };
})(FirstMaterialWarefireCom);