import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button, Input, Checkbox, message } from 'antd';
import { Toast, Flex, View, List, Card, Modal as Modal1 } from 'antd-mobile';
import * as equipcheckdata from '../../../services/equipcheckdata';
import scanurl from '../../../assets/img/scan.png'
import Inherit from '../Inherit';
// import { alert } from 'antd-mobile-v5/es/components/dialog/alert';
var key = "1"
let tasks = []  //手动任务选择的频次
let arr1 = [] //存储待执行任务选择的频次
window.UpLoadBarCodeText = function (barcode) { //加载RN传过来的扫描数据
    if (window.callback != undefined) {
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



class EquipCheck extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            usercode: '', //员工账号
            equipcode: '', //设备编号
            isModalOpen: false,
            open: false, //弹窗
            username: '', //账号对应的名称
            data: [],
            templatedata: [],
            options1: [], //待执行任务的频次选项
            implementobj: {},  //待执行任务
            options: [], //手动任务的频次选项
            Manualobj: {},  //手动任务
            bool: false,
            option: [],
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
        //自动聚焦输入框
        this.RequestFocus(() => {
            this.UserCodeInput.select();
        })


        // window.addEventListener('keypress',(e)=> {
        //     if (e.keyCode == 13 ) {
        //         if ( e.target.id == 'UserCodeInput') {
        //             this.handleUserEnter(e)
        //         }else if ( e.target.id == 'EquipCodeInput') {
        //             this.handleEquipEnter(e)

        //         }
        //     }
        // })


        if (localStorage.getItem('equipexpires') != null) {
            const expires = localStorage.getItem('equipexpires').split('|')
            if (new Date().getTime() - expires[2] > expires[3]) {
                this.setState({ usercode: '', username: '' })
            } else {
                this.setState({ usercode: expires[0], username: expires[1] }, () => {
                })
            }
        }

        this.setState({
            equipcode: '', //设备编号
            isModalOpen: false,
            open: false, //弹窗
            data: [],
            templatedata: [],
            options1: [], //待执行任务的频次选项
            implementobj: {},  //待执行任务
            options: [], //手动任务的频次选项
            Manualobj: {},  //手动任务
            bool: false,
            option: []
        })
    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/EquipCheck/EquipCheckRecord");
    }
    //获取待执行任务

    //刷新数据
    Refresh() {
        this.setState({
            equipcode: '', //设备编号
            isModalOpen: false,
            open: false, //弹窗
            data: [],
            templatedata: [],
            options1: [], //待执行任务的频次选项
            implementobj: {},  //待执行任务
            options: [], //手动任务的频次选项
            Manualobj: {},  //手动任务
            s: false,
            option: []
        })
    }
    GetTaskdata = () => {
        equipcheckdata.GetWcTaskInfo(this.state.equipcode, this.state.usercode).then(res => {
            if (res == undefined) return
            if (res.Success) {

                if (res.data.CTASKS.length <= 0) {
                    message.error({
                        content: res.msg,
                        style: {
                            marginTop: '20vh'
                        }
                    })
                    this.GetTepmdata([])
                    this.setState({ implementobj: res.data })
                } else {
                    let arr = []
                    let option = []
                    res.data.CTASKS.forEach(element => {
                        arr.push({ label: `${element.CTASK_TAG}------[${element.CTEMP_NAME}]【${element.CTASK_REMARK}】【完成时限:${element.CTASK_STAND_TIME_E}】`, value: `${element.CTASK_NO}`, })
                        option.push({ label: `${element.CTASK_TAG}------[${element.CTEMP_NAME}]【${element.CTASK_REMARK}】【完成时限:${element.CTASK_STAND_TIME_E}】`, value: `${element.CTASK_NO}`, })
                    });

                    this.setState({ implementobj: res.data, options1: arr, }, () => {
                        this.GetTepmdata(arr)
                    })
                }

            }
        })
    }
    //手动任务
    GetTepmdata = (arr) => {
        equipcheckdata.GetWcTempInfo(this.state.equipcode).then(res => {
            if (res == undefined) return
            let arrs = []
            let option = arr
            if (res.Success) {

                if (res.data.length > 0) {
                    res.data.forEach(ele => {
                        if (ele.CFREQS.length > 0) {
                            ele.CFREQS.forEach(element => {
                                arrs.push({ label: element, value: element })
                                option.push({ label: `${element.CFREQ_TIMES}------[${ele.CTEMP_NAME}]【${element.STATUS_ZH}】`, value: `${element.CITEM_FREQ};${ele.CTEMP_ID}` })

                            });
                        }

                    })

                }
                this.setState({ Manualobj: res.data, options: arrs, option })
            }
            else {
                this.setState({ options: arrs, option })
            }
        })
    }



    //员工账号输入框值变化
    handleUserChange = (e) => {
        if (e.target.value == '') {
            this.setState({ username: '' })
        }
        this.setState({ usercode: e.target.value })
    }

    //员工账号输入框回车
    handleUserEnter = (e) => {
        equipcheckdata.GetEmpolyInfo(this.state.usercode).then(res => {
            if (res == undefined) return
            if (res.Success) {
                this.setState({ username: res.data[0].Name }, () => {
                    localStorage.setItem('equipexpires', `${this.state.usercode}|${this.state.username}|${new Date().getTime()}|${2 * 60 * 60 * 1000}`)
                    localStorage.setItem('equipcheckusercode', this.state.usercode)
                    localStorage.setItem('equipcheckusername', this.state.username)
                })

                this.EquipCodeInput.select()
            } else {
                this.setState({ usercode: '' })
            }
        })
    }

    //设备编号输入框值变化
    handleEquipChange = (e) => {
        if (e.target.value == '') {
            this.setState({ option: [], Manualobj: {} })
        }
        this.setState({ equipcode: e.target.value })
    }

    //设备编号输入框回车
    handleEquipEnter = (e) => {
        if (this.state.username == '') {
            message.error({
                content: '员工名称未返回，请扫描账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if (this.state.equipcode == '') {
            message.error({
                content: '请扫描设备编号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.GetTaskdata()
    }

    //扫描二维码，通过APP壳调用摄像头
    onscan = (index) => {
        if (index == '1') {
            key = '1'
        } else {
            key = '2'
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

    //接收扫描条码数据
    UpLoadBarCodeText = (barcode) => {
        if (key == '1') {
            this.setState({ usercode: barcode }, () => {
                equipcheckdata.GetEmpolyInfo(this.state.usercode).then(res => {
                    if (res == undefined) return
                    if (res.Success) {
                        this.setState({ username: res.data[0].Name }, () => {
                            localStorage.setItem('equipexpires', `${this.state.usercode}|${this.state.username}|${new Date().getTime()}|${2 * 60 * 60 * 1000}`)
                            localStorage.setItem('equipcheckusercode', this.state.usercode)
                            localStorage.setItem('equipcheckusername', this.state.username)
                            this.EquipCodeInput.select()
                        })
                    } else {
                        this.setState({ usercode: '' })
                        this.UserCodeInput.select()
                    }
                })
            })
        }
        if (key == '2') {
            if (this.state.username == '') {
                message.error({
                    content: '员工名称未返回，请扫描账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                return
            }
            this.setState({ equipcode: barcode }, () => {

                if (barcode == '') {
                    message.error({
                        content: '请扫描设备编号',
                        style: {
                            marginTop: '20vh'
                        }
                    })
                    return
                }
                this.EquipCodeInput.blur()
                this.GetTaskdata()
            })
        }


    }
    //开始点检
    confirm = () => {
        if (tasks.length <= 0) {
            message.error({
                content: '请选择任务',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        localStorage.setItem('equipcheckcode', this.state.equipcode)
        localStorage.setItem('equipcheckimplement', JSON.stringify(tasks))
        localStorage.setItem('equipcheckwcid', this.state.implementobj.CWC_ID)
        localStorage.setItem('equipchecktempno', this.state.implementobj.CTEMP_NO)
        localStorage.setItem('equipchecktype', 'equipcheck')
        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/EquipCheck/EquipCheck');
            } else {
                this.goToSecondPage("填写明细", "/App/EquipCheck/EquipCheck");
            }
        }
        catch (exception) {
            Toast.info(exception.toString());
        }
    }

    // 未开线
    unused = () => {
        if (this.state.username <= 0) {
            message.error({
                content: '请输入账号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if (this.state.equipcode <= 0) {
            message.error({
                content: '请选择设备',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        let params = {
            "CID": 0,
            "CDEVICE_NO": this.state.equipcode,//设备编号，必填
            "CREAL_NAME": this.state.username,// 必填
        }
        //存在结果为NG
        Modal1.alert('结果判定',
            <div>
                <div>请确认设备是否未开线</div>
            </div>,
            [
                { text: '取消', onPress: () => { return } },
                {
                    text: '确认', onPress: () => {
                        equipcheckdata.StopDevice(params).then(res => {
                            message.success('提交成功')
                            this.setState({ equipcode: '' })
                            this.setState({ option: [] })
                            this.setState({ implementobj: [] })
                        })
                    }
                },
            ]
        )
    }

    ChangeSelect = (value) => {
        tasks = value
    }


    render() {
        const { Manualobj, implementobj } = this.state
        return (
            <div style={{ fontSize: 17 }}>
                <div>
                    <View style={{ float: "left" }} >员工账号：</View>
                    <View style={{ display: 'flex', margin: '20px 0 20px 0', alignItems: 'center', justifyContent: 'center' }}>

                        <Input
                            // disabled
                            style={{ width: "90%", fontSize: 17 }}
                            value={this.state.usercode}
                            ref={ref => this.UserCodeInput = ref}
                            placeholder="员工账号"
                            type="text"
                            onBlur={(e) => this.handleUserEnter(e)}
                            onPressEnter={(e) => this.handleUserEnter(e)}
                            onChange={event => this.handleUserChange(event)}
                            allowClear
                            id={'UserCodeInput'}
                            addonAfter={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan('1') }} />}
                        // suffix={<img src={scanurl} width="25" height="25"
                        //     onClick={() => { this.onscan('1') }} />}
                        />
                    </View>
                    <Card>
                        <Card.Body>
                            <List>
                                <List.Item extra={<span style={{ color: '#000' }}>{this.state.username}</span>}>员工名称：</List.Item>
                            </List>
                        </Card.Body>
                    </Card>


                </div>
                <div>
                    <View style={{ float: "left" }} >设备编号：</View>
                    <View style={{ display: 'flex', margin: '20px 0 20px 0', alignItems: 'center', justifyContent: 'center' }}>

                        <Input
                            style={{ width: "90%", fontSize: 17 }}
                            value={this.state.equipcode}
                            ref={ref => this.EquipCodeInput = ref}
                            placeholder="请输入或扫描设备编号"
                            onPressEnter={(e) => this.handleEquipEnter(e)}
                            onChange={event => this.handleEquipChange(event)}
                            allowClear
                            id={'EquipCodeInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan('2') }} />}
                        />
                    </View>
                    <Card>
                        <Card.Body>
                            <List>
                                <List.Item extra={<span style={{ color: '#000' }}>{Object.prototype.isPrototypeOf(implementobj) && Object.keys(implementobj).length === 0 ? '' : implementobj.CWC_NO}</span>}>工站编号：</List.Item>
                                <List.Item extra={<span style={{ color: '#000' }}>{Object.prototype.isPrototypeOf(implementobj) && Object.keys(implementobj).length === 0 ? '' : implementobj.CWC_NAME}</span>}>工站名称：</List.Item>
                                <List.Item extra={<span style={{ color: '#000' }}></span>}>选择任务：</List.Item>
                                <Checkbox.Group style={{ fontSize: 20, height: 250, overflow: 'scroll', bottom: 100, }} onChange={this.ChangeSelect}>
                                    {
                                        this.state.option.length > 0 && this.state.option.map(item => {
                                            return <Checkbox value={item.value}><span style={{ color: item.label.indexOf('【已检】') == -1 ? '' : 'green' }}>{item.label}</span></Checkbox>
                                        })
                                    }
                                </Checkbox.Group>

                            </List>

                        </Card.Body>
                    </Card>

                </div>
                <div style={{ position: "fixed", bottom: "0", width: "100%", height: '50px' }}>
                    <Button style={{ height: '50px', width: '50%' }} onClick={this.unused}>未开线</Button>
                    <Button type='primary' style={{ height: '50px', width: '50%' }} block onClick={this.confirm}>开始点检</Button>
                </div>
            </div>
        )
    }
}

const EquipCheckCom = createForm()(EquipCheck);

export default connect((arg) => {
    return { ...arg };
})(EquipCheckCom);