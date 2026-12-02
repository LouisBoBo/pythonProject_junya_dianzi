import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import * as orderSyncdata from '../../../services/orderSync';
import { Input, message } from 'antd';
import {  View,Card,List } from 'antd-mobile';
import scanurl from '../../../assets/img/scan.png'
import Inherit from '../Inherit';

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

class OrderSync extends Inherit {
    constructor(props) {
        super(props)

        this.state = {
            order:'',
            infolist:[]
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        //自动聚焦输入框
        this.RequestFocus(() => {
            this.OrderInput.select();
        })
    }

    SyncMo = () =>{
        let str = this.state.order
        if(this.state.order.slice(-2) == '-A' || this.state.order.slice(-2) == '-B'){
            str = this.state.order.slice(0,-2)
        }
        orderSyncdata.SyncMo(str).then(res => {
            if(res == undefined) return
            console.log(res);
            let arr = this.state.infolist
            if(res.Success){
                arr.unshift({bool: 'Y',info:res.msg})
            } else {
                arr.unshift({bool: 'N',info:res.msg})
            }
            this.setState({infolist: arr})
        })
    }

    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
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
        this.setState({order: barcode},()=>{
            this.SyncMo()
        })
    }

    //员工账号输入框回车
    handleUserEnter = (e) => {

        if(this.state.order == '') {
            message.error( {
                content: '请输入工单',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        this.SyncMo()

    }

    render() {
        return (
            <div>
                <Card>
                    <Card.Body>
                        <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:5,height: '60px'}}>
                            <View style={{  width: "35%",fontSize:18 }} >工单编号：</View>
                            <Input
                                // disabled
                                style={{ width: "65%", }}
                                value={this.state.order}
                                ref={ref => this.OrderInput = ref}
                                placeholder="工单编号"
                                onBlur={(e) => this.handleUserEnter(e)}
                                onPressEnter={(e) => this.handleUserEnter(e)}
                                onChange={e => this.setState({order: e.target.value})}
                                allowClear
                                id={'OrderInput'}
                                suffix={<img src={scanurl} width="25" height="25"
                                    onClick={() => { this.onscan() }} />}
                            />
                        </View>
                        <div style={{paddingTop: '50px',textAlign:'center',}}>
                            <h2>提示信息</h2>
                            <div style={{overflow: 'scroll',height: 500}}>
                                {
                                    this.state.infolist.length > 0 && this.state.infolist.map(item =>{ 
                                        return <div style={{color: item.bool == 'Y'?'green':'red',paddingTop: '10px'}}>{item.info}</div>
                                    })
                                }
                            </div>
                            
                        </div>
                    </Card.Body>
                </Card>
            </div>
        )
    }
}


const OrderSyncCom = createForm()(OrderSync);

export default connect( (arg) => {
    return { ...arg };
})(OrderSyncCom);