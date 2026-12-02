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


class Dryfilm extends Inherit {
    constructor(props) {
        super(props)

        this.state = {
            equip:'',//流程卡号
            loca:'',//板材条码
            code:'',//物料条码
            itemno:'',//产品型号
            bom:'',
            data:[],
            columns:[
                {
                    title: '时间',
                    dataIndex: 'time',
                    key: 'time',
                    align: 'center',
                    render:(text,record)=>{
                        return<div style={{color: record.bool == 1?'green':'red'}}>{text}</div>
                    }
                },
                {
                    title: '结果',
                    dataIndex: 'msg',
                    key: 'msg',
                    align: 'center',
                    render:(text,record)=>{
                        return<div style={{color: record.bool == 1?'green':'red'}}>{text}</div>
                    }
                },
            ],
            showSearch1:false,
            inputValue1:'',//弹窗搜索
            poDatas1: [],//弹窗列表

            username:"",
            usercode:"",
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
        if(localStorage.getItem('worksubmitexpires3') != null){
            const expires = localStorage.getItem('worksubmitexpires3').split('|')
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
        this.goToSecondPage("历史记录", "/App/PrintInk/GMRecord");
    }

    //通过工单获取BOM信息
    AddMaterialBinding(){
        let platecode = this.state.code
        if(this.state.code.includes('#')){
            platecode = this.state.code.replace(/#/g,'.')
        }
        if(this.state.code.includes(';')){
            platecode = this.state.code.replace(/;/g,'.')
        }
        if(this.state.code.includes('--')){
            platecode = this.state.code.replace(/--/g,'*')
        }
        let json = {
            "type":"GM",
            "wcNo":this.state.equip,
            "location":this.state.loca,
            "barcode":platecode,
            "userno":this.state.usercode,
        }
        plateErrordata.AddMaterialBinding(json).then(res => {
            if(res == undefined) return
            if(res.Success){
                let arr = this.state.data

                arr.unshift({
                    time: moment().format('YYYY/MM/DD HH:mm:ss'),
                    msg: res.msg,
                    bool: 1,
                })
                this.setState({data:[...arr]})
            } else {
                console.log(res);
                let arr = this.state.data

                arr.unshift({
                    time: moment().format('YYYY/MM/DD HH:mm:ss'),
                    msg: res.msg,
                    bool: 0,
                })
                this.setState({data:[...arr]})
            }
        })
    }

    onscan=(index)=>{
        if(index=='1'){
            key='1'
        }else if(index=='2'){
            key='2'
        } else if(index=='3'){
            key='3'
        } else if(index=='4'){
            key='4'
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
                return
            }

            this.setState({equip: barcode})
            this.LocaInput.select()

        } else if(key == '2'){
            if(this.state.usercode == '') {
                message.error( {
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            }

            if(this.state.equip == '') {
                message.error( {
                    content: '设备编号不能为空',
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            }
            this.setState({loca:barcode})
            this.CodeInput.select()

        } else if(key == '3'){
            if(this.state.usercode == '') {
                message.error( {
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            }
            if(this.state.equip == '') {
                message.error( {
                    content: '设备编号不能为空',
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            }
            this.setState({code: barcode},()=>{
                this.AddMaterialBinding()
            })

        }else if(key == '4'){
            this.setState({username: barcode},()=>{
                this.GetEmpolyInfo()
            })
        }
    }

    //设备编号输入框回车
    handleEquipEnter = (e) => {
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
            message.error( {
                content: '设备编号不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        } else {
            this.LocaInput.select()
        }

    }

    //设备编号输入框值改变
    handleEquipChange = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.setState({equip: e.target.value})
    }

    //位置信息输入框回车
    handleLocaEnter = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
       this.CodeInput.select()

    }

    //位置信息输入框值改变
    handleLocaChange = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.setState({loca: e.target.value})
    }

    //物料条码输入框回车
    handleCodeEnter = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.equip == '') {
            message.error( {
                content: '设备编号不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(e.target.value == '') {
            message.error( {
                content: '物料条码不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        this.AddMaterialBinding()


    }

    //物料条码输入框值改变
    handleCodeChange = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.setState({code: e.target.value})
    }


       //设备编号输入框回车
       handleEquipEnter = (e) => {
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
            message.error( {
                content: '设备编号不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        } else {
            this.LocaInput.select()
        }

    }

    //设备编号输入框值改变
    handleEquipChange = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.setState({equip: e.target.value})
    }

    //位置信息输入框回车
    handleLocaEnter = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
       this.CodeInput.select()

    }

    //位置信息输入框值改变
    handleLocaChange = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.setState({loca: e.target.value})
    }

    //物料条码输入框回车
    handleCodeEnter = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(this.state.equip == '') {
            message.error( {
                content: '设备编号不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if(e.target.value == '') {
            message.error( {
                content: '物料条码不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        this.AddMaterialBinding()


    }

    //物料条码输入框值改变
    handleCodeChange = (e) => {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.setState({code: e.target.value})
    }

    //设备弹窗
    changepiker1 = () =>  {
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        this.setState({showSearch1: true},() => {
            this.GetWcDatas()
        })
    }

    //关闭弹窗
    closeSearch1 = () => {
        this.setState({showSearch1: false})
    }

    //选择设备
    onSelectPO1 = (item) =>{
        if(this.state.usercode == '') {
            message.error( {
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.setState({equip: item.CWC_NO, showSearch1: false})
    }

    //模糊搜索获取设备数据
    GetWcDatas(){
        plateErrordata.GetWcDatas(this.state.inputValue1).then(res => {
            if(res == undefined) return
            if(res.Success){
                this.setState({poDatas1: res.data})
            } 
        })
    }

    //搜索框输入
    onChangeSearchTxt1 = (value) => {
        this.setState({inputValue1:value})
    }
    //取消搜索
    clear1 = () => {
        this.setState({ inputValue1: '' });
    }

    //弹窗内部搜索
    searchPO1 = (value) => {
        this.GetWcDatas()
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
                localStorage.setItem('worksubmitexpires3',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
                this.EquipInput.select()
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
                                    onClick={() => { this.onscan('4') }} />}
                                />&nbsp;&nbsp;&nbsp;&nbsp;
                                <span style={{lineHeight: '35px',flex:'0 0 auto'}}>{this.state.username}</span>
                            </View>
                        </div>
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5}}>
                                <View style={{  width: "35%",fontSize:18 }} >设备编号：</View>
                                <Input
                                    // disabled
                                    style={{ width: "65%", }}
                                    value={this.state.equip}
                                    ref={ref => this.EquipInput = ref}
                                    placeholder="设备编号"
                                    onPressEnter={(e) => this.handleEquipEnter(e)}
                                    onChange={event => this.handleEquipChange(event)}
                                    allowClear
                                    id={'EquipInput'}
                                    addonBefore={<RightOutlined onClick={this.changepiker1} />}  
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                    onClick={() => { this.onscan('1') }} />}
                                />
                            </View>
                            
                        </div>
                        
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "35%",fontSize:18 }} >位置信息：</View>
                                <Input
                                    // disabled
                                    style={{ width: "65%", }}
                                    value={this.state.loca}
                                    ref={ref => this.LocaInput = ref}
                                    placeholder="位置信息"
                                    onPressEnter={(e) => this.handleLocaEnter(e)}
                                    onChange={event => this.handleLocaChange(event)}
                                    allowClear
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('2') }} />} 
                                />
                            </View>
                        </div>
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "35%",fontSize:18 }} >物料条码：</View>
                                <Input
                                    // disabled
                                    style={{ width: "65%", }}
                                    value={this.state.code}
                                    ref={ref => this.CodeInput = ref}
                                    placeholder="物料条码"
                                    onPressEnter={(e) => this.handleCodeEnter(e)}
                                    onChange={event => this.handleCodeChange(event)}
                                    allowClear
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('3') }} />} 
                                />
                            </View>
                        </div>
                        <Divider style={{borderBottom:'1px solid #000000'}} />
                        <Table scroll={{y: 400}} pagination={false} columns={this.state.columns} dataSource={this.state.data} />
                    </Card.Body>
                </Card>


                
                <Modal style={{ height: '85%' }} popup visible={this.state.showSearch1} animationType="slide-up" >
                    <SearchBar
                        value={this.state.inputValue1} placeholder="搜索设备"
                        onSubmit={value => this.searchPO1(value)} onClear={this.clear1}
                        onCancel={this.clear1} onChange={this.onChangeSearchTxt1}
                        ref={ref => this.autoFocusInst = ref} />
                    <div style={{height: '80%',overflow: 'scroll'}} >
                        {
                            this.state.poDatas1.length > 0 && this.state.poDatas1.map((item) => {
                                return (
                                    <div onClick={() => this.onSelectPO1(item)} key={item.CID}>
                                        <Card>
                                            <Card.Header
                                                title="设备"
                                                thumb={mo_lot}
                                            />
                                            <Card.Body>
                                                <div style={{textAlign:'left'}}>设备编号：{item.CWC_NO}</div>
                                                <div style={{textAlign:'left'}}>设备名称：{item.CWC_NAME}</div>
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
                        onClick={this.closeSearch1}
                    >关 闭</Button>
                </Modal>
            </div>
        )
    }
}

const DryfilmCom = createForm()(Dryfilm);

export default connect( (arg) => {
    return { ...arg };
})(DryfilmCom);