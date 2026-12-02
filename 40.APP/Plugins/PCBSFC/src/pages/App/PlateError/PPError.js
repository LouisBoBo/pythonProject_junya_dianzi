import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,Divider,Select,Table } from 'antd';
import {  View, List,Card,Modal,SearchBar  } from 'antd-mobile';
import { RightOutlined }from '@ant-design/icons'
import * as plateErrordata from '../../../services/plateError';
import scanurl from '../../../assets/img/scan.png'
import mo_lot from '../../../assets/img/molot.png'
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


class PPError extends Inherit {
    constructor(props) {
        super(props)

        this.state = {
            molot:'',//流程卡号
            platecode:'',//物料条码
            itemno:'',//产品型号
            bom:'',
            actualno:'',
            inputValue:'',
            username:"",
            usercode:"",
            poDatas:[],
            showSearch:false,//是否显示弹窗
        }
    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
        if(localStorage.getItem('worksubmitexpires2') != null){
            const expires = localStorage.getItem('worksubmitexpires2').split('|')
            if(new Date().getTime() - expires[2] > expires[3]) {
                this.setState({usercode:'',username:''})
            } else {
                this.setState({usercode:expires[0],username:expires[1]},()=>{
                })
            }
        }
        //自动聚焦输入框
        // this.RequestFocus(() => {
        //     this.UserCodeInput.select();
        // })
    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/PlateError/PPRecord");
    }

    //调接口绑定
    CheckMaterial(){
        let platecode = this.state.platecode
        if(this.state.platecode.includes('#')){
            platecode = this.state.platecode.replace(/#/g,'.')
        }
        if(this.state.platecode.includes(';')){
            platecode = this.state.platecode.replace(/;/g,'.')
        }
        if(this.state.platecode.includes('--')){
            platecode = this.state.platecode.replace(/--/g,'*')
        }
        plateErrordata.CheckMaterial(this.state.molot,'PP',platecode,this.state.usercode).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success){
                this.setState({itemno: res.data[0].CITEM_NO,bom:res.data[0].CBOM_NO,actualno: res.data[0].CACTUAL_NO})
                if(res.data[0].CIS_SUCCESS === 'true'){
                    message.success( {
                        content: '物料绑定成功',
                        style: {
                            marginTop: '20vh'
                        }
                    })
                    
                } else {
                    Modal.alert(
                        '提示',
                        <div>
                            实际物料与BOM信息中物料不符，是否继续绑定
                        </div>,
                        [
                            {text:'取消',onPress:()=>{
                                this.setState({itemno:'',bom:'',actualno:''})
                                return
                            }},
                            {text:'确定',onPress:()=>{
                                this.AddRecord(res.data)
                            }},
                        ]
                    )
                }
                
                this.PlateCodeInput.select()
            } else {
                this.MoLotInput.select();
            }
        })
    }

    AddRecord(item){
        let json = {
            "wo":this.state.molot,
            "type":"PP",
            "barcode":this.state.platecode,
            "result":"NG",
            "itemId":item.CITEM_ID,
            "userno":this.state.usercode,
            "actualno": item.CACTUAL_NO,
            "po": item.CPO,
            "serialno": item.CSERIAL_NO,
        }
        plateErrordata.AddRecord(json).then(res => {
            if(res == undefined) return
            if(res.Success){
                message.success( {
                    content: '物料绑定成功',
                    style: {
                        marginTop: '20vh'
                    }
                })
            }
           
        })
    }

    onscan=(index)=>{
        if(index=='1'){
            key='1'
        }else if(index=='2'){
            key='2'
        }else if(index=='3'){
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
        if(key == '1'){
            if(this.state.usercode == '') {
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
            this.setState({molot: barcode})
        }  else if(key == '2') {
            if(this.state.usercode == '') {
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
            if(barcode != null || barcode != '' || barcode != undefined){
                // if(this.state.molot == ''){
                //     message.error('请先扫描工单号');
                //     this.MoLotInput.select();
                //     return;
                // }
                
                this.setState({platecode: barcode},()=>{
                    this.CheckMaterial()
                })
            }
        }else if(key == '3'){
            this.setState({username: barcode},()=>{
                this.GetEmpolyInfo()
            })
        }
    }

    //流程卡号输入框回车
    handleMoLotEnter = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(e.target.value == '') {
            message.error('流程卡号不能为空')
            this.MoLotInput.select()
        } else {
            this.PlateCodeInput.select()
        }
    }

    //流程卡号输入框值改变
    handleMoLotChange = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({equipcode:''})
            this.UserCodeInput.select()
            this.setState({molot: ''})
            return
        }
        this.setState({molot: e.target.value})
    }

    //物料条码输入框回车
    handlePlateEnter = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(e.target.value == '') {
            message.error('物料条码不能为空')
        } else {
            this.CheckMaterial()
        }
    }

    //物料条码输入框值改变
    handlePlateChange = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.molot == '') {
            message.error('流程卡号不能为空')
            this.MoLotInput.select()
        } else {
            this.setState({platecode: e.target.value})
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
     //校验员工账号并返回员工名称
     GetEmpolyInfo(){
        plateErrordata.GetEmpolyInfo(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){
                localStorage.setItem('worksubmitexpires2',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
                this.MoLotInput.select()
            } else {
                this.setState({username: '',usercode:''})
                this.UserCodeInput.select();
            }
        })
    }
    //员工账号输入框值改变
    handleUserChange = (e) => {
        // console.log('员工账号',e);
        this.setState({usercode: e.target.value})
    }
     //工单弹窗
     changepiker = () =>  {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({equipcode:'',showSearch: false})
            this.UserCodeInput.select()
            return
        }
       
        this.setState({showSearch: true},() => {
            this.GetLikeData()
        })
    }
     //选择工单
     onSelectPO = (item) =>{
        if(this.state.usercode == '') {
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
        // console.log(item);
        this.setState({molot: item.CORDER_NO,showSearch: false},() => {
            // this.GetInfoByNo()
        })
    }
     //关闭弹窗
     closeSearch = () => {
        this.setState({showSearch: false})
    }
     //模糊搜索获取工单数据
     GetLikeData(){
        plateErrordata.GetMoByWc(this.state.inputValue).then(res => {
            if(res == undefined) return
            if(res.Success){
                // console.log(res);
                this.setState({poDatas: res.data})
            } 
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
        this.GetLikeData()
    }

    render() {
        return (
            <div>
                <Card style={{height:window.screen.height}}>
                    <Card.Body>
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
                                    onClick={() => { this.onscan('3') }} />}
                                />&nbsp;&nbsp;&nbsp;&nbsp;
                                <span style={{lineHeight: '35px',flex:'0 0 auto'}}>{this.state.username}</span>
                            </View>
                        </div>
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                <View style={{  width: "35%",fontSize:18 }} >流程卡号：</View>
                                <Input
                                    // disabled
                                    style={{ width: "65%", }}
                                    value={this.state.molot}
                                    ref={ref => this.MoLotInput = ref}
                                    placeholder="流程卡号"
                                    onPressEnter={(e) => this.handleMoLotEnter(e)}
                                    onChange={event => this.handleMoLotChange(event)}
                                    allowClear
                                    id={'MoLotInput'}
                                    suffix={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('1') }} />}
                                    addonBefore={<RightOutlined onClick={this.changepiker} />} 
                                />
                            </View>
                            
                        </div>
                        
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "35%",fontSize:18 }} >物料条码：</View>
                                <Input
                                    // disabled
                                    style={{ width: "65%", }}
                                    value={this.state.platecode}
                                    ref={ref => this.PlateCodeInput = ref}
                                    placeholder="物料条码"
                                    onPressEnter={(e) => this.handlePlateEnter(e)}
                                    onChange={event => this.handlePlateChange(event)}
                                    allowClear
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('2') }} />} 
                                />
                            </View>
                        </div>
                        <Divider style={{borderBottom:'1px solid #000000'}} />
                        <Card.Body>
                            <div style={{  textAlign: "left",fontSize:18 }}>产品型号：{this.state.itemno}</div>
                            <div style={{  textAlign: "left",fontSize:18 }}>BOM信息：{this.state.bom}</div>
                            <div style={{  textAlign: "left",fontSize:18 }}>实际物料：{this.state.actualno}</div>
                        </Card.Body>
                    </Card.Body>
                </Card>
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
                                    <div onClick={() => this.onSelectPO(item)} key={item.CID}>
                                        <Card>
                                            <Card.Header
                                                title="工单-产品"
                                                thumb={mo_lot}
                                            />
                                            <Card.Body>
                                                <div style={{textAlign:'left'}}>工单：{item.CORDER_NO}</div>
                                                <div style={{textAlign:'left'}}>产品：{item.CITEM_NO}</div>
                                                {/* <div style={{textAlign:'left'}}>流程卡号：{item.CLOT}</div> */}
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
                </Modal>
            </div>
        )
    }
}

const PPErrorCom = createForm()(PPError);

export default connect( (arg) => {
    return { ...arg };
})(PPErrorCom);