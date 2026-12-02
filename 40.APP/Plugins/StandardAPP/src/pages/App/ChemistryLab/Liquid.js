import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,Spin,Table,notification } from 'antd';
import {  View, List,Card,Modal,SearchBar,Checkbox  } from 'antd-mobile';
import { RightOutlined }from '@ant-design/icons'
import * as Liquiddata from '../../../services/liquid';
import scanurl from '../../../assets/img/scan.png'
import mo_lot from '../../../assets/img/molot.png'
import Inherit from '../Inherit';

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
const CheckboxItem = Checkbox.CheckboxItem
const Alert = Modal.alert;

class Liquid extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            usercode:'',//员工编号
            username:'',//员工名称
            potion:'',//药水缸编号
            potionname:'',//药水缸名称
            inputValue:'',//弹窗搜索
            poDatas:[],//弹窗数据
            remark:'',//备注
            spinning:false,
            flag:false,
            params:[],//提交数据
            orderArr:[],
            columns:[
                {
                    title:'信息',
                    dataIndex:'CMEDICINE_TANK_NO',
                    key:'CMEDICINE_TANK_NO',
                    align:'center',
                    width:'75%',
                    render:(text,record)=>{
                        console.log(record);
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>药缸编号：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NO}</span></div>
                                <div style={{textAlign: 'left'}}>药缸名称：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>取样容器：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NO}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title:'操作',
                    dataIndex:'CSAMPLE_USER',
                    key:'CSAMPLE_USER',
                    align:'center',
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
        this.state.params.forEach(item => {
            if(reocrd.CMEDICINE_TANK_NO != item.CMEDICINE_TANK_NO) {
                arr.push(item)
            }
        })
        this.setState({params: [...arr]})
    }

    /*************************** 扫描 *********************************/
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
    //接收扫描返回的条码
    UpLoadBarCodeText = (barcode) => {
        if(key == '1'){
            //扫描员工账号
            this.setState({ usercode: barcode },() => {
                this.GetEmpolyInfo()
            })
        }  else if(key == '2') {

            if(this.state.username == '') {
                message.error( {
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.setState({potion:''})
                this.UserCodeInput.select()
                return
            }
            if(this.state.params.findIndex(v=>v.CMEDICINE_TANK_NO  == barcode) != -1) {
                message.error( {
                    content: '药水缸已存在',
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            }
            this.setState({potion: barcode},()=>{
                this.GetMtByNo(1)
            })
            
        }
    }
    /*************************** 扫描 *********************************/

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
        //先判断本地缓存有没有员工账号，若有是否已失效，未失效将缓存赋值到输入框
        if(localStorage.getItem('Liquidexpires') != null){
            const expires = localStorage.getItem('Liquidexpires').split('|')
            if(new Date().getTime() - expires[2] > expires[3]) {
                this.setState({usercode:'',username:''})
            } else {
                this.setState({usercode:expires[0],username:expires[1]},()=>{
                })
            }
        }
        
        //自动聚焦输入框
        this.RequestFocus(() => {
            this.UserCodeInput.select();
        })
    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/ChemistryLab/LiquidRecord");
    }


    /*************************** 员工账号 *********************************/
    //校验员工账号并返回员工名称
    GetEmpolyInfo(){
        Liquiddata.GetEmpolyInfo(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                localStorage.setItem('Liquidexpires',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
                document.getElementById('PotionInput').select()
            } else {
                this.UserCodeInput.select();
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
        this.setState({usercode: e.target.value})
    }

    /*************************** 员工账号 *********************************/


    /*************************** 药水缸 *********************************/
    //药水缸弹窗获取数据
    GetMtByNo(num){
        let code = ""
        if(num == 1) {
            code = this.state.potion
        } else{
            if(this.state.orderArr.length > 1){
                this.state.orderArr.forEach(item => {
                    code += item.CMEDICINE_TANK_NO + ';'
                })
            }else if(this.state.orderArr.length == 1){
                code = this.state.orderArr[0].CMEDICINE_TANK_NO
            }
        }
        Liquiddata.GetMtByNo(code).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                console.log(res);
                    let arr = this.state.params
                    if(res.data.length > 0) {
                        res.data.forEach(item => {
                            arr.push({
                                "CMEDICINE_TANK_NO":item.CMEDICINE_TANK_NO, /*药水缸编号*/
                                "CSAMPLE_USER":this.state.usercode, /*取样人*/
                                // "CSAMPLE_REMARK":this.state.remark,
                                "CREMARK":this.state.remark,
                                "CMEDICINE_TANK_NAME":item.CMEDICINE_TANK_NAME
                            })
                        })
                    }
                    console.log(this.state.orderArr);

                    this.setState({potionname:res.data[0].CMEDICINE_TANK_NAME,params: [...arr]})
                    
                    
                    
                    // this.SampleInput.select()
                
            } else {
                this.PotionInput.select();
            }
        })
    }

    //药水缸弹窗获取数据
    GetMtLikeData(){
        this.setState({spinning:true,})
        Liquiddata.GetMtLikeData(this.state.inputValue,1000).then(res => {
            this.setState({spinning:false,})
            if(res == undefined) return
            if(res.Success){ 
                this.setState({poDatas: res.data})
            } else {
                this.PotionInput.select();
            }
        })
    }

    //药水缸输入框回车
    handlePotionEnter = (e) => {

        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({potion:''})
            this.UserCodeInput.select()
            return
        }
        if(this.state.potion == '') {
            message.error( {
                content: '请输入药水缸',
                style: {
                    marginTop: '20vh'
                }
            })
            this.PotionInput.select()
            return
        }

            if(this.state.params.findIndex(v=>v.CMEDICINE_TANK_NO  == this.state.potion) != -1) {
                message.error( {
                    content: '药水缸已存在',
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            }
       
       
        this.GetMtByNo(1)
    }
    
    //药水缸输入框值改变
    handlePotionChange = (e) => {
        this.setState({potion: e.target.value})
    }
    //药水缸弹窗
    changepiker = () =>  {
        if(this.state.username == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({potion:''})
            this.UserCodeInput.select()
            return
        }
        this.setState({showSearch: true,orderArr:[]},() => {
            this.GetMtLikeData()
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
        this.GetMtLikeData()
    }
    //关闭弹窗
    closeSearch = () => {
        this.setState({showSearch: false})
    }
    //选择药水缸
    onSelectPO = (e,item) =>{
        // let arr = this.state.params
        // if(this.state.params.findIndex(v=>v.CMEDICINE_TANK_NO  == item.CMEDICINE_TANK_NO) != -1) {
        //     message.error( {
        //         content: '药水缸已存在',
        //         style: {
        //             marginTop: '20vh'
        //         }
        //     })
        //     this.setState({showSearch: false})
        //     return
        // }
        // arr.push({
        //     "CMEDICINE_TANK_NO":item.CMEDICINE_TANK_NO, /*药水缸编号*/
        //     "CSAMPLE_USER":this.state.usercode, /*取样人*/
        //     "CMEDICINE_TANK_NAME":item.CMEDICINE_TANK_NAME,
        //     "CSAMPLE_REMARK":this.state.remark,
            
        // })
        // this.setState({potion: item.CMEDICINE_TANK_NO,potionname:item.CMEDICINE_TANK_NAME,showSearch: false,params: [...arr]})
        // this.SampleInput.select()
        let arr = this.state.orderArr
        if(e.target.checked) {
            arr.push(item)
        } else {
            arr.splice(arr.findIndex(v=>v.CMEDICINE_TANK_NO == item.CMEDICINE_TANK_NO),1)
        }
        

        this.setState({orderArr:arr})
    }

    OK = () => {
        let arr = []
        if(this.state.params.length > 0) {
            if(this.state.orderArr.length > 0) {
                this.state.orderArr.forEach(item => {
                    if(this.state.params.findIndex(v=>v.CMEDICINE_TANK_NO  == item.CMEDICINE_TANK_NO) != -1) {
                        arr.push(item)
                    } 
                })
            }
        }

        
        if(arr.length > 0) {
            Alert(
                '已存在工单',
                <div style={{height: '300px',overflow:'scroll'}}>
                    <div style={{color: 'red'}}>所选药缸已存在,请不要重复选择</div>
                    <div style={{textAlign:'left'}}>重复选择的药缸：</div>
                    <div style={{display: 'flex',justifyContent:'left',flexWrap:'wrap'}}>
                        {
                            arr.map(ele => {
                                return <div>{ele.CMEDICINE_TANK_NAME};</div>
                            })
                        }
                    </div>
                </div>,
                [{text:'确定',onPressEnter: () => {return}}]
            )
            return
        }
        this.setState({showSearch: false,potion: this.state.orderArr[0].CMEDICINE_TANK_NO,potionname:this.state.orderArr[0].CMEDICINE_TANK_NAME},() =>{
            this.GetMtByNo(2)
        })
    }

    /*************************** 药水缸 *********************************/



    //备注
    ChangeRemark = (e) => {
        this.setState({remark: e.target.value})
     } 

    confirm=()=>{
        if(this.state.params.length <= 0) {
            message.error( {
                content: '请扫描或选择药水缸',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(!this.state.flag){
            this.setState({flag: true})
            setTimeout(() => {
                this.setState({flag: false})
            }, 5000);
        }
        // let json = {
        //     "CMEDICINE_TANK_NO":this.state.potion, /*药水缸编号*/
        //     "CSAMPLE_USER":this.state.usercode, 
        //     "CSAMPLE_BARCODE":this.state.sample, /*取样容器*/
        //     "CSAMPLE_REMARK":this.state.remark
        // }
        this.setState({spinning:true,})
        Liquiddata.SampleSubmit(this.state.params).then(res => {
            this.setState({spinning:false,})
            if(res == undefined) return
            if(res.Success){ 
                console.log(res);
                message.success(res.msg)
                this.setState({
                    potion:'',//药水缸编号
                    potionname:'',//药水缸名称
                    inputValue:'',//弹窗搜索
                    poDatas:[],//弹窗数据
                    remark:'',//备注
                    params:[],
                })
            }
        })
    }

    render() {
        return (
            <div>
                <Card>
                    <Card.Body>
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                <View style={{  width: "25%",fontSize:18 }} >员工账号：</View>
                                <Input
                                    style={{ width: "75%", }}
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
                                <View style={{  width: "25%",fontSize:18, }} >员工名称：</View>
                                <View style={{  fontSize:18,color:'#669999' }} >{this.state.username}</View>
                            </View>
                            
                        </div>
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "25%",fontSize:18 }} >药缸编号：</View>
                                <Input
                                    style={{ width: "75%", }}
                                    value={this.state.potion}
                                    ref={ref => this.potionInput = ref}
                                    placeholder="药缸编号"
                                    onBlur={(e) => this.handlePotionEnter(e)}
                                    onPressEnter={(e) => this.handlePotionEnter(e)}
                                    onChange={event => this.handlePotionChange(event)}
                                    allowClear
                                    id={'PotionInput'}
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('2') }} />}
                                    addonBefore={<RightOutlined onClick={this.changepiker} />}  
                                />
                            </View>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                <View style={{  width: "25%",fontSize:18, }} >药缸名称：</View>
                                <View style={{  fontSize:18,color:'#669999' }} >{this.state.potionname}</View>
                            </View>
                        </div>
                        <div style={{paddingTop: 20}}>
                            <Input.TextArea 
                                value={this.state.remark}
                                placeholder='备注'
                                style={{width: '100%'}}
                                onChange={(e) => this.ChangeRemark(e)}
                            />
                        </div>
                        <div style={{width:'100%'}}>
                        <Table bordered pagination={false} scroll={{y: 300}} dataSource={this.state.params} columns={this.state.columns}/>
                        </div>
                    </Card.Body>
                </Card>
                <Modal style={{ height: '85%' }} popup visible={this.state.showSearch} animationType="slide-up" >
                    <SearchBar
                        value={this.state.inputValue} placeholder="搜索编号或名称"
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
                                                title="药水缸"
                                                thumb={mo_lot}
                                            />
                                            <Card.Body>
                                                <div style={{textAlign:'left'}}>药水缸编号：{item.CMEDICINE_TANK_NO}</div>
                                                <div style={{textAlign:'left'}}>药水缸名称：{item.CMEDICINE_TANK_NAME}</div>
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
                {/* <Modal style={{ height: '85%' }} popup visible={this.state.showSearch} animationType="slide-up" >
                    <SearchBar
                        value={this.state.inputValue} placeholder="搜索编号或名称"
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
                                                title="药水缸"
                                                thumb={mo_lot}
                                            />
                                            <Card.Body>
                                                <div style={{textAlign:'left'}}>药水缸编号：{item.CMEDICINE_TANK_NO}</div>
                                                <div style={{textAlign:'left'}}>药水缸名称：{item.CMEDICINE_TANK_NAME}</div>
                                                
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
                </Modal> */}
                <div 
                    style={{position: 'absolute',
                        top: '40%', 
                        left: '42%'}}
                >
                    <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
                </div>
                <div style={{ display:'flex',justifyContent:'space-around', position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
                    <Button type='primary' disabled={this.state.flag} style={{height:'50px',}} block onClick={this.confirm}>
                       提交
                    </Button>
                </div>
            </div>
        )
    }
}

const LiquidCom = createForm()(Liquid);

export default connect( (arg) => {
    return { ...arg };
})(LiquidCom);