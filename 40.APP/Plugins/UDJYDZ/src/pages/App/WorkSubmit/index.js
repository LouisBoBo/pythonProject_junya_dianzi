import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button, Input, message, Divider, Select, Tooltip, InputNumber } from 'antd';
import { View, List, Card, Modal, SearchBar } from 'antd-mobile';
import { RightOutlined } from '@ant-design/icons'
import * as worksubmit from '../../../services/worksubmit';
import scanurl from '../../../assets/img/scan.png'
import mo_lot from '../../../assets/img/molot.png'
import Inherit from '../Inherit';
import moment from 'moment';

var key = '1'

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



class WorkSubmit extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            usercode: '',//员工编号
            username: '',//员工名称
            equipcode: '',//设备编号
            equipname: '',//设备名称
            worknum: 0,//报工数量
            wipcode: '', //工单编号
            optionList: [],//工序选项
            modalList: [],//模板选项
            showSearch1: false,//设备弹窗
            poDatas1: [],//设备数据
            inputValue1: '',//弹窗搜索

            modal: '',//模板
            CMO_LOT: '',//流程卡号
            CITEM_NO: '',//产品型号
            BOARD_TYPE: '',//板类型
            CPROCESS_NAME: '',//当前工序
            CPLAN_QTY: '',//工单数量
            CFINISH_QTY: '',//已报数量
            process: '',//工序
            classes: '',//层级
            showSearch: false,//控制工单弹窗
            CIS_FINISH: 'N',//控制是开工还是完工
            inputValue: '',//弹窗搜索
            poDatas: [],//弹窗列表
            CWC_ID: '',//设备id
            CIS_AUTO_GET_NUMBER: 'N',//是否自动获取数量（如果为Y，则报工数量=工单数量-已报数量）
            CIS_LOCK_NUMBER: 'N',//是否锁定数量（如果为Y，则报工数量文本框设为只读）
            CIS_CONTROL_NUMBER: 'N', //是否管控数量（如果为Y，则报工数量不能大于工单数量-已报数量）
            display: true,
            unit: '',//报工单位
            times: null,
            QTYList: [],
            tempseq: true,
            tempseqmsg: '',
        }
    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        // 显示右边文本按钮
        this.ShowRightText("历史记录", "PressRight");

        //自动聚焦输入框
        this.RequestFocus(() => {
            this.UserCodeInput.select();
        })
        if (localStorage.getItem('worksubmitexpires') != null) {

            const expires = localStorage.getItem('worksubmitexpires').split('|')
            if (new Date().getTime() - expires[2] > expires[3]) {
                this.setState({ usercode: '', username: '' })
            } else {
                this.setState({ usercode: expires[0], username: expires[1] }, () => {
                })
            }
        }
        if (localStorage.getItem('worksubmitunit') != null) {
            this.setState({ unit: localStorage.getItem('worksubmitunit') })
        } else {
            this.setState({ unit: 'PNL' })
        }
        let docmHeight = document.documentElement.clientHeight  //默认屏幕高度
        // window.onresize监听页面高度的变化
        window.onresize = () => {
            let showHeight = document.documentElement.clientHeight   //实时屏幕高度
            if (docmHeight > showHeight) {
                this.setState({ display: false })

            } else {
                this.setState({ display: true })
            }

        }

    }

    //校验员工账号并返回员工名称
    GetEmpolyInfo() {
        worksubmit.GetEmpolyInfo(this.state.usercode).then(res => {
            if (res == undefined) return
            if (res.Success) {
                localStorage.setItem('worksubmitexpires', `${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2 * 60 * 60 * 1000}`)
                this.setState({ username: res.data[0].Name })
                this.EquipCodeInput.select()
            } else {
                this.UserCodeInput.select();
            }
        })
    }

    //通过设备编号获取模板
    GetProcessByWc() {
        worksubmit.GetProcessByWc(this.state.equipcode).then(res => {
            if (res == undefined) return
            if (res.Success) {
                this.setState({ equipname: res.data.CWC_NAME, CWC_ID: res.data.CID })
                this.WipCodeInput.select()
            } else {
                this.setState({ equipcode: '', equipname: '' })
                this.EquipCodeInput.select();
            }
        })
    }

    //模糊搜索获取工单数据
    GetLikeData() {
        worksubmit.GetMoByWc(this.state.equipcode, this.state.inputValue).then(res => {
            if (res == undefined) return
            if (res.Success) {
                // console.log(res);
                this.setState({ poDatas: res.data })
            }
        })
    }

    //检测模板顺序（模板是否可进行报工）
    CheckInfo() {
        worksubmit.CheckInfo(
            this.state.modal.split(';')[0],
            this.state.wipcode,
            this.state.CITEM_NO,
            this.state.process.split(';')[0],
            this.state.equipcode
        ).then(res => {
            if (res == undefined) return
            if (!res.Success) {
                // console.log(res);
                this.setState({ tempseq: false, tempseqmsg: res.msg })
            } else {
                this.setState({ tempseq: true, tempseqmsg: '' })
            }
        })
    }

    //通过工单编号获取模板
    GetInfoByNo() {
        let str = this.state.wipcode
        if (this.state.wipcode.slice(-2) == '-A' || this.state.wipcode.slice(-2) == '-B') {
            str = this.state.wipcode.slice(0, -2)
        }
        worksubmit.GetInfoByNo(this.state.equipcode, str, 1).then(res => {
            if (res == undefined) return
            if (res.Success) {
                if (res.Success) {
                    // console.log((res.data.TEMPLATE.length == 1 && res.data.PROCESS.length == 1 && res.data.DEFAULT_PROCESS.CPROCESS_ID != 0));
                    this.setState({
                        unit:
                            (res.data.PROCESS.length > 1 && res.data.DEFAULT_PROCESS.CPROCESS_ID != 0)
                                ? res.data.DEFAULT_PROCESS.CUNIT
                                : res.data.PROCESS[0].CUNIT,
                        BOARD_TYPE: res.data.PROCESS[0].BOARD_TYPE,
                        QTYList: res.data.QTY,
                        times: moment().format('YYYY/MM/DD HH:mm:ss'),
                        worknum:
                            (res.data.PROCESS.length == 1)
                                ?
                                res.data.QTY[0].CPLAN_QTY - res.data.QTY[0].CFINISH_QTY < 0
                                    ? 0
                                    : res.data.QTY[0].CPLAN_QTY - res.data.QTY[0].CFINISH_QTY
                                :
                                (res.data.PROCESS.length > 1 && res.data.DEFAULT_PROCESS.CPROCESS_ID != 0)
                                    ? res.data.DEFAULT_PROCESS.CPLAN_QTY - res.data.QTY.find(item => item.CPROCESS_ID == res.data.DEFAULT_PROCESS.CPROCESS_ID).CFINISH_QTY < 0
                                        ? 0
                                        : res.data.DEFAULT_PROCESS.CPLAN_QTY - res.data.QTY.find(item => item.CPROCESS_ID == res.data.DEFAULT_PROCESS.CPROCESS_ID).CFINISH_QTY
                                    : 0,
                        CMO_LOT: res.data.PROCESS[0].CMO_LOT,
                        wipcode: res.data.PROCESS[0].CMO_LOT,
                        optionList: res.data.PROCESS,
                        CITEM_NO: res.data.PROCESS[0].CITEM_NO,
                        CPLAN_QTY:
                            (res.data.PROCESS.length > 1 && res.data.DEFAULT_PROCESS.CPROCESS_ID != 0)
                                ? res.data.DEFAULT_PROCESS.CPLAN_QTY
                                : res.data.QTY[0].CPLAN_QTY,
                        // : null,
                        CFINISH_QTY:
                            (res.data.PROCESS.length == 1)
                                ? res.data.QTY[0].CFINISH_QTY
                                :
                                (res.data.PROCESS.length > 1 && res.data.DEFAULT_PROCESS.CPROCESS_ID != 0)
                                    ? res.data.QTY.find(item => item.CPROCESS_ID == res.data.DEFAULT_PROCESS.CPROCESS_ID).CFINISH_QTY
                                    : 0,
                        // classes: res.data.PROCESS[0].CITEM_NO.includes('-') ? res.data.PROCESS[0].CITEM_NO.split('-')[1] :'外层',
                        process:
                            res.data.PROCESS.length == 1
                                ? `${res.data.PROCESS[0].CPROCESS_ID};${res.data.PROCESS[0].CUNIT};${res.data.PROCESS[0].CPLAN_QTY}`
                                :
                                res.data.PROCESS.length > 1
                                    ? res.data.DEFAULT_PROCESS.CPROCESS_ID == 0 ? '' : `${res.data.DEFAULT_PROCESS.CPROCESS_ID};${res.data.DEFAULT_PROCESS.CUNIT};${res.data.DEFAULT_PROCESS.CPLAN_QTY}`
                                    : '',
                        modal: '',
                        // res.data.TEMPLATE.length == 1
                        // ?`${res.data.TEMPLATE[0].CTEMPLATE_ID};${
                        //     res.data.TEMPLATE[0].CIS_FINISH};${
                        //         res.data.TEMPLATE[0].CIS_AUTO_GET_NUMBER};${
                        //             res.data.TEMPLATE[0].CIS_LOCK_NUMBER};${
                        //                 res.data.TEMPLATE[0].CIS_CONTROL_NUMBER};${
                        //                     res.data.TEMPLATE[0].CFINISH_QTY};${
                        //                         res.data.TEMPLATE[0].CPROMPT}`
                        // :'',
                        // modalList: res.data.TEMPLATE,
                        // CIS_FINISH: res.data.TEMPLATE[0].CIS_FINISH,
                        // CIS_AUTO_GET_NUMBER: res.data.TEMPLATE[0].CIS_AUTO_GET_NUMBER,
                        // CIS_LOCK_NUMBER: res.data.TEMPLATE[0].CIS_LOCK_NUMBER,
                        // CIS_CONTROL_NUMBER: res.data.TEMPLATE[0].CIS_CONTROL_NUMBER
                    }, () => {
                        if (this.state.modal != '' && this.state.modal != undefined && this.state.modal != null) {
                            this.CheckInfo()
                        }
                    })
                } else {
                    this.setState({
                        unit:
                            (res.data.PROCESS.length > 1 && res.data.DEFAULT_PROCESS.CPROCESS_ID != 0)
                                ? res.data.DEFAULT_PROCESS.CUNIT
                                : res.data.PROCESS[0].CUNIT,
                        BOARD_TYPE: res.data.PROCESS[0].BOARD_TYPE,
                        QTYList: res.data.QTY,
                        times: moment().format('YYYY/MM/DD HH:mm:ss'),
                        optionList: res.data.PROCESS,
                        CITEM_NO: res.data.PROCESS[0].CITEM_NO,
                        CPLAN_QTY:
                            (res.data.PROCESS.length > 1 && res.data.DEFAULT_PROCESS.CPROCESS_ID != 0)
                                ? res.data.DEFAULT_PROCESS.CPLAN_QTY
                                : res.data.QTY[0].CPLAN_QTY,
                        // : null,
                        CFINISH_QTY:
                            ( res.data.PROCESS.length == 1)
                                ? res.data.QTY[0].CFINISH_QTY
                                :
                                (res.data.PROCESS.length > 1 && res.data.DEFAULT_PROCESS.CPROCESS_ID != 0)
                                    ? res.data.QTY.find(item => item.CPROCESS_ID == res.data.DEFAULT_PROCESS.CPROCESS_ID).CFINISH_QTY
                                    : 0,
                        CMO_LOT: res.data.PROCESS[0].CMO_LOT,
                        // classes: res.data.PROCESS[0].CITEM_NO.includes('-') ? res.data.PROCESS[0].CITEM_NO.split('-')[1] :'外层' ,
                        process:
                            res.data.PROCESS.length == 1
                                ? `${res.data.PROCESS[0].CPROCESS_ID};${res.data.PROCESS[0].CUNIT};${res.data.PROCESS[0].CPLAN_QTY}`
                                :
                                res.data.PROCESS.length > 1
                                    ? res.data.DEFAULT_PROCESS.CPROCESS_ID == 0 ? '' : `${res.data.DEFAULT_PROCESS.CPROCESS_ID};${res.data.DEFAULT_PROCESS.CUNIT};${res.data.DEFAULT_PROCESS.CPLAN_QTY}`
                                    : '',
                        modal: '',
                        // res.data.TEMPLATE.length == 1
                        // ?
                        //  `${res.data.TEMPLATE[0].CTEMPLATE_ID};${
                        //     res.data.TEMPLATE[0].CIS_FINISH};${
                        //         res.data.TEMPLATE[0].CIS_AUTO_GET_NUMBER};${
                        //             res.data.TEMPLATE[0].CIS_LOCK_NUMBER};${
                        //                 res.data.TEMPLATE[0].CIS_CONTROL_NUMBER};${
                        //                     res.data.TEMPLATE[0].CFINISH_QTY};${
                        //                         res.data.TEMPLATE[0].CPROMPT}`
                        // :'',
                        // modalList: res.data.TEMPLATE,
                        // CIS_FINISH: res.data.TEMPLATE[0].CIS_FINISH,
                        // CIS_AUTO_GET_NUMBER: res.data.TEMPLATE[0].CIS_AUTO_GET_NUMBER,
                        // CIS_LOCK_NUMBER: res.data.TEMPLATE[0].CIS_LOCK_NUMBER,
                        // CIS_CONTROL_NUMBER: res.data.TEMPLATE[0].CIS_CONTROL_NUMBER
                    }, () => {
                        if (this.state.modal != '' && this.state.modal != undefined && this.state.modal != null) {
                            this.CheckInfo()
                        }
                    })
                }

                this.WorkNumInput.select()
            } else {
                this.WipCodeInput.select();
            }
        })
    }



    PressRight(url) {
        // console.log(url);
        this.goToSecondPage("历史记录", "/App/WorkSubmit/WorkSubmitRecord");
    }

    //刷新数据
    Refresh() {
        this.setState({
            CMO_LOT: '',
            classes: '',//产品层次
            wipcode: '', //工单编号
            modal: '',//模板
            CITEM_NO: '',//产品型号
            CPLAN_QTY: '',//工单数量
            CFINISH_QTY: '',//已报数量
            BOARD_TYPE: "",
            process: '',//工序
            worknum: 0,
        })
    }

    //扫描二维码，通过APP壳调用摄像头
    onscan = (index) => {
        if (index == '1') {
            key = '1'
        } else if (index == '2') {
            key = '2'
        } else if (index == '3') {
            key = '3'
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
        // alert(barcode)
        if (key == '1') {
            this.setState({ usercode: barcode }, () => {
                this.GetEmpolyInfo()
            })
        } else if (key == '2') {
            if (this.state.username == '') {
                message.error({
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.setState({ equipcode: '' })
                this.UserCodeInput.select()
                return
            }
            this.setState({ equipcode: barcode }, () => {

                this.GetProcessByWc()
            })
        } else if (key == '3') {
            if (this.state.username == '') {
                message.error({
                    content: '请输入员工账号',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.setState({ equipcode: '' })
                this.UserCodeInput.select()
                return
            }
            if (this.state.equipname == '') {
                message.error({
                    content: '设备名称不能为空',
                    style: {
                        marginTop: '20vh'
                    }
                })
                this.EquipCodeInput.select()
                return
            }

            let str = barcode
            if (barcode.slice(-2) == '-A' || barcode.slice(-2) == '-B') {
                str = barcode.slice(0, -2)
            }

            this.setState({ wipcode: str }, () => {


                this.GetInfoByNo()
            })
        }
    }

    //员工账号输入框回车
    handleUserEnter = (e) => {

        if (this.state.usercode == '') {
            message.error({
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
        // console.log('员工账号',e);
        this.setState({ usercode: e.target.value })
    }

    //设备编码输入框回车
    handleEquipEnter = (e) => {

        if (this.state.username == '') {
            message.error({
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({ equipcode: '' })
            this.UserCodeInput.select()
            return
        }
        if (this.state.equipcode == '') {
            message.error({
                content: '请输入设备编码',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.GetProcessByWc()
    }

    //设备编码输入框值改变
    handleEquipChange = (e) => {
        this.setState({ equipcode: e.target.value })
    }

    //工单编号输入框回车
    handleWipEnter = (e) => {

        if (this.state.username == '') {
            message.error({
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({ equipcode: '' })
            this.UserCodeInput.select()
            return
        }
        if (this.state.equipname == '') {
            message.error({
                content: '设备名称不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            this.EquipCodeInput.select()
            return
        }
        if (this.state.wipcode == '') {
            message.error({
                content: '请输入工单号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        let str = this.state.wipcode
        if (this.state.wipcode.slice(-2) == '-A' || this.state.wipcode.slice(-2) == '-B') {
            str = this.state.wipcode.slice(0, -2)
        }
        this.setState({ wipcode: str })
        this.GetInfoByNo()

    }

    //工单编号输入框值改变
    handleWipChange = (e) => {
        this.setState({ wipcode: e.target.value })
    }
    //工单弹窗
    changepiker = () => {
        if (this.state.username == '') {
            message.error({
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({ equipcode: '' })
            this.UserCodeInput.select()
            return
        }
        if (this.state.equipname == '') {
            message.error({
                content: '设备名称不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            this.EquipCodeInput.select()
            return
        }
        this.setState({ showSearch: true }, () => {
            this.GetLikeData()
        })
    }
    //搜索框输入
    onChangeSearchTxt = (value) => {
        this.setState({ inputValue: value })
    }
    //取消搜索
    clear = () => {
        this.setState({ inputValue: '' });
    };
    //弹窗内部搜索
    searchPO = (value) => {
        this.GetLikeData()
    }
    //关闭弹窗
    closeSearch = () => {
        this.setState({ showSearch: false })
    }
    //选择工单
    onSelectPO = (item) => {
        // console.log(item);
        this.setState({ wipcode: item.CMO_LOT, showSearch: false }, () => {
            this.GetInfoByNo()
        })
    }

    //选择模板
    modalChange = (value) => {
        if (this.state.process == '' || this.state.process == null || this.state.process == undefined) {
            message.error({
                content: '请选择工序',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        let num = 0
        let plannum = null
        this.state.QTYList.forEach(item => {
            if (item.CTEMPLATE_ID == value.split(';')[0] && item.CPROCESS_ID == this.state.process.split(';')[0]) {
                plannum = item.CPLAN_QTY
                num = item.CFINISH_QTY
            }
        })
        if (value.split(';')[2] == 'Y') {
            this.setState({
                CPLAN_QTY: plannum,
                // worknum:this.state.CPLAN_QTY - num < 0 ? 0: this.state.CPLAN_QTY - num ,
                worknum: plannum - num < 0 ? 0 : plannum - num,
                modal: value,
                CIS_FINISH: value.split(';')[1],
                CIS_AUTO_GET_NUMBER: value.split(';')[2],
                CIS_LOCK_NUMBER: value.split(';')[3],
                CIS_CONTROL_NUMBER: value.split(';')[4],
                // CFINISH_QTY: value.split(';')[5]
                CFINISH_QTY: num
            }, () => {
                if (value != '' && value != undefined && value != null) {
                    this.CheckInfo()
                }

            })
        } else {

            this.setState({
                CPLAN_QTY: plannum,
                worknum: plannum - num < 0 ? 0 : plannum - num,
                modal: value,
                CIS_FINISH: value.split(';')[1],
                CIS_AUTO_GET_NUMBER: value.split(';')[2],
                CIS_LOCK_NUMBER: value.split(';')[3],
                CIS_CONTROL_NUMBER: value.split(';')[4],
                // CFINISH_QTY: value.split(';')[5]
                CFINISH_QTY: num
            }, () => {
                if (value != '' && value != undefined && value != null) {
                    this.CheckInfo()
                }

            })
        }

    }
    //模糊搜索获取设备数据
    GetQmMachineList() {
        worksubmit.GetQmMachineList(this.state.inputValue1, 20).then(res => {
            if (res == undefined) return
            if (res.Success) {
                this.setState({ poDatas1: res.data })
            }
        })
    }
    //搜索框输入
    onChangeSearchTxt1 = (value) => {
        this.setState({ inputValue1: value })
    }
    //取消搜索
    clear1 = () => {
        this.setState({ inputValue1: '' });
    };
    //弹窗内部搜索
    searchPO1 = (value) => {
        this.GetQmMachineList()
    }
    //关闭弹窗
    closeSearch1 = () => {
        this.setState({ showSearch1: false })
    }
    //选择设备
    onSelectPO1 = (item) => {
        this.setState({ equipcode: item.CWC_NO, showSearch1: false }, () => {
            this.GetProcessByWc()
        })
        this.WipCodeInput.select()
    }
    //设备弹窗
    changepiker1 = () => {
        if (this.state.username == '') {
            message.error({
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({ equipcode: '' })
            this.UserCodeInput.select()
            return
        }
        this.setState({ showSearch1: true }, () => {
            this.GetQmMachineList()
        })
    }

    //选择工序
    processChange = (value) => {
        if (this.state.modal == '') {
            this.setState({ process: value, CPLAN_QTY: value.split(';')[2], unit: value.split(';')[1], worknum: 0 })
        } else {
            let num = 0
            let plannum = null
            this.state.QTYList.forEach(item => {
                if (item.CTEMPLATE_ID == this.state.modal.split(';')[0] && item.CPROCESS_ID == value.split(';')[0]) {
                    plannum = item.CPLAN_QTY
                    num = item.CFINISH_QTY
                }
            })
            // console.log(value,);
            this.setState({
                // CPLAN_QTY: value.split(';')[2],
                CPLAN_QTY: plannum,
                unit: value.split(';')[1],
                process: value,
                // worknum:value.split(';')[2] - num < 0 ? 0: value.split(';')[2] - num ,
                worknum: plannum - num < 0 ? 0 : plannum - num,
                CFINISH_QTY: num
            })
        }

    }

    // //选择单位
    // unitChange = (value) => {

    //     this.setState({unit: value},()=>{
    //         localStorage.setItem('worksubmitunit',this.state.unit)
    //     })
    // }

    //开工/完工 
    confirm = () => {
        if (this.state.username == '') {
            message.error({
                content: '请输入员工账号',
                style: {
                    marginTop: '20vh'
                }
            })
            this.setState({ equipcode: '' })
            this.UserCodeInput.select()
            return
        }
        if (this.state.equipname == '') {
            message.error({
                content: '设备名称不能为空',
                style: {
                    marginTop: '20vh'
                }
            })
            this.EquipCodeInput.select()
            return
        }
        if (this.state.wipcode == '') {
            message.error({
                content: '请输入工单号',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if (this.state.process == '') {
            message.error({
                content: '请选择工序',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        // if(this.state.modal == '') {
        //     message.error( {
        //         content: '请选择模板',
        //         style: {
        //             marginTop: '20vh'
        //         }
        //     })
        //     return
        // }
        if (!this.state.tempseq) {
            message.error({
                content: this.state.tempseqmsg,
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if (this.state.CIS_CONTROL_NUMBER == 'Y' && (this.state.CPLAN_QTY - this.state.CFINISH_QTY < this.state.worknum)) {
            //完工状态报工数量不为0
            message.error({
                content: '已报数量加报工数量超出工单数量，不允许报工',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }

        if (this.state.worknum <= 0) {
            // if(this.state.CIS_FINISH == 'Y' && this.state.worknum <= 0) {
            //完工状态报工数量不为0
            message.error({
                content: '报工数量不能为0',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        if (this.state.modal.split(';')[6] != '' && this.state.modal.split(';')[6] != undefined && this.state.modal.split(';')[6] != null) {
            Modal.alert(
                '提示',
                <div>
                    {this.state.modal.split(';')[6]}
                </div>,
                [
                    {
                        text: '取消', onPress: () => {
                            return
                        }
                    },
                    {
                        text: '确定', onPress: () => {
                            if (this.state.CIS_FINISH == 'Y') {

                                let json = {
                                    "wos": [this.state.wipcode],
                                    "wcNo": this.state.equipcode,
                                    "processNo": this.state.process.split(';')[0]
                                }
                                worksubmit.CheckEqupmentMaterial(json).then(res => {
                                    if (res == undefined) return
                                    if (res.Success) {
                                        if (res.data == null) {
                                            // localStorage.setItem('worksubmitLogInfo',JSON.stringify(
                                            //     {
                                            //         "CTEMPLATE_ID":Number(this.state.modal.split(';')[0]),
                                            //         "CWC_ID":this.state.CWC_ID,
                                            //         "CPROCESS_ID":this.state.process.split(';')[0],
                                            //         "CSCAN_BARCODE":this.state.wipcode,
                                            //         "CUSER_CREATED":this.state.usercode,
                                            //         "CWORK_NUMBER":this.state.worknum,
                                            //         "CIS_FINISH":this.state.CIS_FINISH,
                                            //         "BOARD_TYPE":this.state.BOARD_TYPE,
                                            //         "CITEM_NO": this.state.CITEM_NO,
                                            //         "CWC_NAME":this.state.equipname,
                                            //         "qty": this.state.worknum,
                                            //         "CUNIT": this.state.unit,
                                            //         "machineCode": this.state.equipcode,
                                            //     }
                                            // ))

                                            try {
                                                let json = {
                                                    "LogInfo": {
                                                        "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                                        "CWC_ID": this.state.CWC_ID,
                                                        "CPROCESS_ID": this.state.process.split(';')[0],
                                                        "CSCAN_BARCODE": this.state.wipcode,
                                                        "CUSER_CREATED": this.state.usercode,
                                                        "CWORK_NUMBER": this.state.worknum,
                                                        "CIS_FINISH": this.state.CIS_FINISH,
                                                        "BOARD_TYPE": this.state.BOARD_TYPE,
                                                        "CITEM_NO": this.state.CITEM_NO,
                                                        "CWC_NAME": this.state.equipname,
                                                        "qty": this.state.worknum,
                                                        "CUNIT": this.state.unit,
                                                        "machineCode": this.state.equipcode,
                                                    },
                                                    "LogItems": [],
                                                    "LogImages": []
                                                }
                                                worksubmit.WorkSubmitSave(json).then(res => {
                                                    this.setState({spinning:false})
                                                    if(res.Success) {
                                                        message.success(res.msg)
                                                        this.setState({
                                                            CMO_LOT: '',
                                                            classes: '',//产品层次
                                                            wipcode: '', //工单编号
                                                            modal: '',//模板
                                                            CITEM_NO: '',//产品型号
                                                            CPLAN_QTY: '',//工单数量
                                                            CFINISH_QTY: '',//已报数量
                                                            BOARD_TYPE: "",
                                                            process: '',//工序
                                                            worknum: 0,
                                                        })
                                                    }
                                                })
                                                // if (process.env.NODE_ENV == 'development') {
                                                //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                                                // } else {
                                                //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                                                // }
                                            }
                                            catch (exception) {
                                                Toast.info(exception.toString());
                                            }
                                            return
                                        }
                                        if (res.data.length <= 0) {
                                            // localStorage.setItem('worksubmitLogInfo', JSON.stringify(
                                            //     {
                                            //         "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                            //         "CWC_ID": this.state.CWC_ID,
                                            //         "CPROCESS_ID": this.state.process.split(';')[0],
                                            //         "CSCAN_BARCODE": this.state.wipcode,
                                            //         "CUSER_CREATED": this.state.usercode,
                                            //         "CWORK_NUMBER": this.state.worknum,
                                            //         "CIS_FINISH": this.state.CIS_FINISH,
                                            //         "CIS_FINISH": this.state.CIS_FINISH,
                                            //         "BOARD_TYPE": this.state.BOARD_TYPE,
                                            //         "CITEM_NO": this.state.CITEM_NO,
                                            //         "CWC_NAME": this.state.equipname,
                                            //         "qty": this.state.worknum,
                                            //         "CUNIT": this.state.unit,
                                            //         "machineCode": this.state.equipcode,
                                            //     }
                                            // ))

                                            try {
                                                let json = {
                                                    "LogInfo": {
                                                        "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                                        "CWC_ID": this.state.CWC_ID,
                                                        "CPROCESS_ID": this.state.process.split(';')[0],
                                                        "CSCAN_BARCODE": this.state.wipcode,
                                                        "CUSER_CREATED": this.state.usercode,
                                                        "CWORK_NUMBER": this.state.worknum,
                                                        "CIS_FINISH": this.state.CIS_FINISH,
                                                        "CIS_FINISH": this.state.CIS_FINISH,
                                                        "BOARD_TYPE": this.state.BOARD_TYPE,
                                                        "CITEM_NO": this.state.CITEM_NO,
                                                        "CWC_NAME": this.state.equipname,
                                                        "qty": this.state.worknum,
                                                        "CUNIT": this.state.unit,
                                                        "machineCode": this.state.equipcode,
                                                    },
                                                    "LogItems": [],
                                                    "LogImages": []
                                                }
                                                worksubmit.WorkSubmitSave(json).then(res => {
                                                    this.setState({spinning:false})
                                                    if(res.Success) {
                                                        message.success(res.msg)
                                                        this.setState({
                                                            CMO_LOT: '',
                                                            classes: '',//产品层次
                                                            wipcode: '', //工单编号
                                                            modal: '',//模板
                                                            CITEM_NO: '',//产品型号
                                                            CPLAN_QTY: '',//工单数量
                                                            CFINISH_QTY: '',//已报数量
                                                            BOARD_TYPE: "",
                                                            process: '',//工序
                                                            worknum: 0,
                                                        })
                                                    }
                                                })
                                                // if (process.env.NODE_ENV == 'development') {
                                                //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                                                // } else {
                                                //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                                                // }
                                            }
                                            catch (exception) {
                                                Toast.info(exception.toString());
                                            }
                                        } else {
                                            Modal.alert(
                                                '提示',
                                                <div style={{ display: 'flex', flexWrap: 'wrap', }}>
                                                    {
                                                        res.data.forEach(item => {
                                                            return (
                                                                <div>
                                                                    {item.wo}
                                                                </div>
                                                            )
                                                        })
                                                    }
                                                    中实际物料与BOM信息中物料不符，是否继续绑定
                                                </div>,
                                                [
                                                    {
                                                        text: '取消', onPress: () => {
                                                            return
                                                            // localStorage.setItem('worksubmitLogInfo', JSON.stringify(
                                                            //     {
                                                            //         "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                                            //         "CWC_ID": this.state.CWC_ID,
                                                            //         "CPROCESS_ID": this.state.process.split(';')[0],
                                                            //         "CSCAN_BARCODE": this.state.wipcode,
                                                            //         "CUSER_CREATED": this.state.usercode,
                                                            //         "CWORK_NUMBER": this.state.worknum,
                                                            //         "BOARD_TYPE": this.state.BOARD_TYPE,
                                                            //         "CIS_FINISH": this.state.CIS_FINISH,
                                                            //         "CITEM_NO": this.state.CITEM_NO,
                                                            //         "CWC_NAME": this.state.equipname,
                                                            //         "qty": this.state.worknum,
                                                            //         "CUNIT": this.state.unit,
                                                            //         "machineCode": this.state.equipcode,
                                                            //     }
                                                            // ))

                                                            try {
                                                                let json = {
                                                                    "LogInfo": {
                                                                        "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                                                        "CWC_ID": this.state.CWC_ID,
                                                                        "CPROCESS_ID": this.state.process.split(';')[0],
                                                                        "CSCAN_BARCODE": this.state.wipcode,
                                                                        "CUSER_CREATED": this.state.usercode,
                                                                        "CWORK_NUMBER": this.state.worknum,
                                                                        "BOARD_TYPE": this.state.BOARD_TYPE,
                                                                        "CIS_FINISH": this.state.CIS_FINISH,
                                                                        "CITEM_NO": this.state.CITEM_NO,
                                                                        "CWC_NAME": this.state.equipname,
                                                                        "qty": this.state.worknum,
                                                                        "CUNIT": this.state.unit,
                                                                        "machineCode": this.state.equipcode,
                                                                    },
                                                                    "LogItems": [],
                                                                    "LogImages": []
                                                                }
                                                                worksubmit.WorkSubmitSave(json).then(res => {
                                                                    this.setState({spinning:false})
                                                                    if(res.Success) {
                                                                        message.success(res.msg)
                                                                        this.setState({
                                                                            CMO_LOT: '',
                                                                            classes: '',//产品层次
                                                                            wipcode: '', //工单编号
                                                                            modal: '',//模板
                                                                            CITEM_NO: '',//产品型号
                                                                            CPLAN_QTY: '',//工单数量
                                                                            CFINISH_QTY: '',//已报数量
                                                                            BOARD_TYPE: "",
                                                                            process: '',//工序
                                                                            worknum: 0,
                                                                        })
                                                                    }
                                                                })
                                                                // if (process.env.NODE_ENV == 'development') {
                                                                //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                                                                // } else {
                                                                //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                                                                // }
                                                            }
                                                            catch (exception) {
                                                                Toast.info(exception.toString());
                                                            }
                                                        }
                                                    },
                                                    {
                                                        text: '确定', onPress: () => {
                                                            worksubmit.AddEqupmentMaterial(json).then(res => {
                                                                if (res == undefined) return
                                                                // localStorage.setItem('worksubmitLogInfo', JSON.stringify(
                                                                //     {
                                                                //         "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                                                //         "CWC_ID": this.state.CWC_ID,
                                                                //         "CPROCESS_ID": this.state.process.split(';')[0],
                                                                //         "CSCAN_BARCODE": this.state.wipcode,
                                                                //         "CUSER_CREATED": this.state.usercode,
                                                                //         "CWORK_NUMBER": this.state.worknum,
                                                                //         "CIS_FINISH": this.state.CIS_FINISH,
                                                                //         "BOARD_TYPE": this.state.BOARD_TYPE,
                                                                //         "CITEM_NO": this.state.CITEM_NO,
                                                                //         "CWC_NAME": this.state.equipname,
                                                                //         "qty": this.state.worknum,
                                                                //         "CUNIT": this.state.unit,
                                                                //         "machineCode": this.state.equipcode,
                                                                //     }
                                                                // ))

                                                                try {
                                                                    let json = {
                                                                        "LogInfo": {
                                                                            "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                                                            "CWC_ID": this.state.CWC_ID,
                                                                            "CPROCESS_ID": this.state.process.split(';')[0],
                                                                            "CSCAN_BARCODE": this.state.wipcode,
                                                                            "CUSER_CREATED": this.state.usercode,
                                                                            "CWORK_NUMBER": this.state.worknum,
                                                                            "CIS_FINISH": this.state.CIS_FINISH,
                                                                            "BOARD_TYPE": this.state.BOARD_TYPE,
                                                                            "CITEM_NO": this.state.CITEM_NO,
                                                                            "CWC_NAME": this.state.equipname,
                                                                            "qty": this.state.worknum,
                                                                            "CUNIT": this.state.unit,
                                                                            "machineCode": this.state.equipcode,
                                                                        },
                                                                        "LogItems": [],
                                                                        "LogImages": []
                                                                    }
                                                                    worksubmit.WorkSubmitSave(json).then(res => {
                                                                        this.setState({spinning:false})
                                                                        if(res.Success) {
                                                                            message.success(res.msg)
                                                                            this.setState({
                                                                                CMO_LOT: '',
                                                                                classes: '',//产品层次
                                                                                wipcode: '', //工单编号
                                                                                modal: '',//模板
                                                                                CITEM_NO: '',//产品型号
                                                                                CPLAN_QTY: '',//工单数量
                                                                                CFINISH_QTY: '',//已报数量
                                                                                BOARD_TYPE: "",
                                                                                process: '',//工序
                                                                                worknum: 0,
                                                                            })
                                                                        }
                                                                    })
                                                                    // if (process.env.NODE_ENV == 'development') {
                                                                    //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                                                                    // } else {
                                                                    //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                                                                    // }
                                                                }
                                                                catch (exception) {
                                                                    Toast.info(exception.toString());
                                                                }
                                                            })
                                                        }
                                                    },
                                                ]
                                            )
                                        }
                                    } else {
                                        this.MoLotInput.select();
                                    }
                                })
                            } else {
                                // localStorage.setItem('worksubmitLogInfo', JSON.stringify(
                                //     {
                                //         "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                //         "CWC_ID": this.state.CWC_ID,
                                //         "CPROCESS_ID": this.state.process.split(';')[0],
                                //         "CSCAN_BARCODE": this.state.wipcode,
                                //         "CUSER_CREATED": this.state.usercode,
                                //         "CWORK_NUMBER": this.state.worknum,
                                //         "CIS_FINISH": this.state.CIS_FINISH,
                                //         "BOARD_TYPE": this.state.BOARD_TYPE,
                                //         "CITEM_NO": this.state.CITEM_NO,
                                //         "CWC_NAME": this.state.equipname,
                                //         "qty": this.state.worknum,
                                //         "CUNIT": this.state.unit,
                                //         "machineCode": this.state.equipcode,
                                //     }
                                // ))

                                try {
                                    let json = {
                                        "LogInfo": {
                                            "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                            "CWC_ID": this.state.CWC_ID,
                                            "CPROCESS_ID": this.state.process.split(';')[0],
                                            "CSCAN_BARCODE": this.state.wipcode,
                                            "CUSER_CREATED": this.state.usercode,
                                            "CWORK_NUMBER": this.state.worknum,
                                            "CIS_FINISH": this.state.CIS_FINISH,
                                            "BOARD_TYPE": this.state.BOARD_TYPE,
                                            "CITEM_NO": this.state.CITEM_NO,
                                            "CWC_NAME": this.state.equipname,
                                            "qty": this.state.worknum,
                                            "CUNIT": this.state.unit,
                                            "machineCode": this.state.equipcode,
                                        },
                                        "LogItems": [],
                                        "LogImages": []
                                    }
                                    worksubmit.WorkSubmitSave(json).then(res => {
                                        this.setState({spinning:false})
                                        if(res.Success) {
                                            message.success(res.msg)
                                            this.setState({
                                                CMO_LOT: '',
                                                classes: '',//产品层次
                                                wipcode: '', //工单编号
                                                modal: '',//模板
                                                CITEM_NO: '',//产品型号
                                                CPLAN_QTY: '',//工单数量
                                                CFINISH_QTY: '',//已报数量
                                                BOARD_TYPE: "",
                                                process: '',//工序
                                                worknum: 0,
                                            })
                                        }
                                    })
                                    // if (process.env.NODE_ENV == 'development') {
                                    //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                                    // } else {
                                    //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                                    // }
                                }
                                catch (exception) {
                                    Toast.info(exception.toString());
                                }
                            }
                        }
                    },
                ]
            )
            return
        }

        if (this.state.CIS_FINISH == 'Y') {

            let json = {
                "wos": [this.state.wipcode],
                "wcNo": this.state.equipcode,
                "processNo": this.state.process.split(';')[0]
            }
            worksubmit.CheckEqupmentMaterial(json).then(res => {
                if (res == undefined) return
                if (res.Success) {
                    if (res.data == null) {
                        // localStorage.setItem('worksubmitLogInfo', JSON.stringify(
                        //     {
                        //         "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                        //         "CWC_ID": this.state.CWC_ID,
                        //         "CPROCESS_ID": this.state.process.split(';')[0],
                        //         "CSCAN_BARCODE": this.state.wipcode,
                        //         "CUSER_CREATED": this.state.usercode,
                        //         "CWORK_NUMBER": this.state.worknum,
                        //         "CIS_FINISH": this.state.CIS_FINISH,
                        //         "CITEM_NO": this.state.CITEM_NO,
                        //         "CWC_NAME": this.state.equipname,
                        //         "qty": this.state.worknum,
                        //         "CUNIT": this.state.unit,
                        //         "machineCode": this.state.equipcode,
                        //     }
                        // ))

                        try {
                            let json = {
                                "LogInfo": {
                                    "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                    "CWC_ID": this.state.CWC_ID,
                                    "CPROCESS_ID": this.state.process.split(';')[0],
                                    "CSCAN_BARCODE": this.state.wipcode,
                                    "CUSER_CREATED": this.state.usercode,
                                    "CWORK_NUMBER": this.state.worknum,
                                    "CIS_FINISH": this.state.CIS_FINISH,
                                    "BOARD_TYPE": this.state.BOARD_TYPE,
                                    "CITEM_NO": this.state.CITEM_NO,
                                    "CWC_NAME": this.state.equipname,
                                    "qty": this.state.worknum,
                                    "CUNIT": this.state.unit,
                                    "machineCode": this.state.equipcode,
                                },
                                "LogItems": [],
                                "LogImages": []
                            }
                            worksubmit.WorkSubmitSave(json).then(res => {
                                this.setState({spinning:false})
                                if(res.Success) {
                                    message.success(res.msg)
                                    this.setState({
                                        CMO_LOT: '',
                                        classes: '',//产品层次
                                        wipcode: '', //工单编号
                                        modal: '',//模板
                                        CITEM_NO: '',//产品型号
                                        CPLAN_QTY: '',//工单数量
                                        CFINISH_QTY: '',//已报数量
                                        BOARD_TYPE: "",
                                        process: '',//工序
                                        worknum: 0,
                                    })
                                }
                            })
                            // if (process.env.NODE_ENV == 'development') {
                            //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                            // } else {
                            //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                            // }
                        }
                        catch (exception) {
                            Toast.info(exception.toString());
                        }
                        return
                    }
                    if (res.data.length <= 0) {
                        // localStorage.setItem('worksubmitLogInfo', JSON.stringify(
                        //     {
                        //         "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                        //         "CWC_ID": this.state.CWC_ID,
                        //         "CPROCESS_ID": this.state.process.split(';')[0],
                        //         "CSCAN_BARCODE": this.state.wipcode,
                        //         "CUSER_CREATED": this.state.usercode,
                        //         "CWORK_NUMBER": this.state.worknum,
                        //         "CIS_FINISH": this.state.CIS_FINISH,
                        //         "CITEM_NO": this.state.CITEM_NO,
                        //         "CWC_NAME": this.state.equipname,
                        //         "qty": this.state.worknum,
                        //         "CUNIT": this.state.unit,
                        //         "machineCode": this.state.equipcode,
                        //     }
                        // ))

                        try {
                            let json = {
                                "LogInfo": {
                                    "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                    "CWC_ID": this.state.CWC_ID,
                                    "CPROCESS_ID": this.state.process.split(';')[0],
                                    "CSCAN_BARCODE": this.state.wipcode,
                                    "CUSER_CREATED": this.state.usercode,
                                    "BOARD_TYPE": this.state.BOARD_TYPE,
                                    "CWORK_NUMBER": this.state.worknum,
                                    "CIS_FINISH": this.state.CIS_FINISH,
                                    "CITEM_NO": this.state.CITEM_NO,
                                    "CWC_NAME": this.state.equipname,
                                    "qty": this.state.worknum,
                                    "CUNIT": this.state.unit,
                                    "machineCode": this.state.equipcode,
                                },
                                "LogItems": [],
                                "LogImages": []
                            }
                            worksubmit.WorkSubmitSave(json).then(res => {
                                this.setState({spinning:false})
                                if(res.Success) {
                                    message.success(res.msg)
                                    this.setState({
                                        CMO_LOT: '',
                                        classes: '',//产品层次
                                        wipcode: '', //工单编号
                                        modal: '',//模板
                                        CITEM_NO: '',//产品型号
                                        CPLAN_QTY: '',//工单数量
                                        CFINISH_QTY: '',//已报数量
                                        BOARD_TYPE: "",
                                        process: '',//工序
                                        worknum: 0,
                                    })
                                }
                            })
                            // if (process.env.NODE_ENV == 'development') {
                            //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                            // } else {
                            //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                            // }
                        }
                        catch (exception) {
                            Toast.info(exception.toString());
                        }
                    } else {
                        Modal.alert(
                            '提示',
                            <div style={{ display: 'flex', flexWrap: 'wrap', }}>
                                {
                                    res.data.forEach(item => {
                                        return (
                                            <div>
                                                {item.wo}
                                            </div>
                                        )
                                    })
                                }
                                中实际物料与BOM信息中物料不符，是否继续绑定
                            </div>,
                            [
                                {
                                    text: '取消', onPress: () => {
                                        return
                                        localStorage.setItem('worksubmitLogInfo', JSON.stringify(
                                            {
                                                "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                                "CWC_ID": this.state.CWC_ID,
                                                "CPROCESS_ID": this.state.process.split(';')[0],
                                                "CSCAN_BARCODE": this.state.wipcode,
                                                "CUSER_CREATED": this.state.usercode,
                                                "CWORK_NUMBER": this.state.worknum,
                                                "CIS_FINISH": this.state.CIS_FINISH,
                                                "CITEM_NO": this.state.CITEM_NO,
                                                "CWC_NAME": this.state.equipname,
                                                "qty": this.state.worknum,
                                                "CUNIT": this.state.unit,
                                                "machineCode": this.state.equipcode,
                                            }
                                        ))

                                        try {
                                            if (process.env.NODE_ENV == 'development') {
                                                this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                                            } else {
                                                this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                                            }
                                        }
                                        catch (exception) {
                                            Toast.info(exception.toString());
                                        }
                                    }
                                },
                                {
                                    text: '确定', onPress: () => {
                                        worksubmit.AddEqupmentMaterial(json).then(res => {
                                            if (res == undefined) return
                                            // localStorage.setItem('worksubmitLogInfo', JSON.stringify(
                                            //     {
                                            //         "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                            //         "CWC_ID": this.state.CWC_ID,
                                            //         "CPROCESS_ID": this.state.process.split(';')[0],
                                            //         "CSCAN_BARCODE": this.state.wipcode,
                                            //         "CUSER_CREATED": this.state.usercode,
                                            //         "CWORK_NUMBER": this.state.worknum,
                                            //         "CIS_FINISH": this.state.CIS_FINISH,
                                            //         "CITEM_NO": this.state.CITEM_NO,
                                            //         "CWC_NAME": this.state.equipname,
                                            //         "qty": this.state.worknum,
                                            //         "CUNIT": this.state.unit,
                                            //         "machineCode": this.state.equipcode,
                                            //     }
                                            // ))

                                            try {
                                                let json = {
                                                    "LogInfo": {
                                                        "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                                                        "CWC_ID": this.state.CWC_ID,
                                                        "CPROCESS_ID": this.state.process.split(';')[0],
                                                        "CSCAN_BARCODE": this.state.wipcode,
                                                        "CUSER_CREATED": this.state.usercode,
                                                        "CWORK_NUMBER": this.state.worknum,
                                                        "CIS_FINISH": this.state.CIS_FINISH,
                                                        "BOARD_TYPE": this.state.BOARD_TYPE,
                                                        "CITEM_NO": this.state.CITEM_NO,
                                                        "CWC_NAME": this.state.equipname,
                                                        "qty": this.state.worknum,
                                                        "CUNIT": this.state.unit,
                                                        "machineCode": this.state.equipcode,
                                                    },
                                                    "LogItems": [],
                                                    "LogImages": []
                                                }
                                                worksubmit.WorkSubmitSave(json).then(res => {
                                                    this.setState({spinning:false})
                                                    if(res.Success) {
                                                        message.success(res.msg)
                                                        this.setState({
                                                            CMO_LOT: '',
                                                            classes: '',//产品层次
                                                            wipcode: '', //工单编号
                                                            modal: '',//模板
                                                            CITEM_NO: '',//产品型号
                                                            CPLAN_QTY: '',//工单数量
                                                            CFINISH_QTY: '',//已报数量
                                                            BOARD_TYPE: "",
                                                            process: '',//工序
                                                            worknum: 0,
                                                        })
                                                    }
                                                })
                                                // if (process.env.NODE_ENV == 'development') {
                                                //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                                                // } else {
                                                //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                                                // }
                                            }
                                            catch (exception) {
                                                Toast.info(exception.toString());
                                            }
                                        })
                                    }
                                },
                            ]
                        )
                    }


                } else {
                    this.MoLotInput.select();
                }
            })
        } else {
            // localStorage.setItem('worksubmitLogInfo', JSON.stringify(
            //     {
            //         "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
            //         "CWC_ID": this.state.CWC_ID,
            //         "CPROCESS_ID": this.state.process.split(';')[0],
            //         "CSCAN_BARCODE": this.state.wipcode,
            //         "CUSER_CREATED": this.state.usercode,
            //         "CWORK_NUMBER": this.state.worknum,
            //         "CIS_FINISH": this.state.CIS_FINISH,
            //         "CITEM_NO": this.state.CITEM_NO,
            //         "CWC_NAME": this.state.equipname,
            //         "qty": this.state.worknum,
            //         "CUNIT": this.state.unit,
            //         "machineCode": this.state.equipcode,
            //     }
            // ))

            try {
                let json = {
                    "LogInfo": {
                        "CTEMPLATE_ID": Number(this.state.modal.split(';')[0]),
                        "CWC_ID": this.state.CWC_ID,
                        "CPROCESS_ID": this.state.process.split(';')[0],
                        "CSCAN_BARCODE": this.state.wipcode,
                        "CUSER_CREATED": this.state.usercode,
                        "CWORK_NUMBER": this.state.worknum,
                        "BOARD_TYPE": this.state.BOARD_TYPE,
                        "CIS_FINISH": this.state.CIS_FINISH,
                        "CITEM_NO": this.state.CITEM_NO,
                        "CWC_NAME": this.state.equipname,
                        "qty": this.state.worknum,
                        "CUNIT": this.state.unit,
                        "machineCode": this.state.equipcode,
                    },
                    "LogItems": [],
                    "LogImages": []
                }
                worksubmit.WorkSubmitSave(json).then(res => {
                    this.setState({spinning:false})
                    if(res.Success) {
                        message.success(res.msg)
                        this.setState({
                            CMO_LOT: '',
                            classes: '',//产品层次
                            wipcode: '', //工单编号
                            modal: '',//模板
                            CITEM_NO: '',//产品型号
                            CPLAN_QTY: '',//工单数量
                            CFINISH_QTY: '',//已报数量
                            BOARD_TYPE: "",
                            process: '',//工序
                            worknum: 0,
                        })
                    }
                })
                // if (process.env.NODE_ENV == 'development') {
                //     this.RedirectTo('/App/WorkSubmit/WorkSubmit');
                // } else {
                //     this.goToSecondPage("填写明细", "/App/WorkSubmit/WorkSubmit");
                // }
            }
            catch (exception) {
                Toast.info(exception.toString());
            }
        }



    }

    render() {
        return (
            <div
                style={{ height: '100%' }}
            // style={{
            //     width:'100%',
            //     bottom:'26%',
            //     display:'flex',
            //     // height: '100%',
            //     position: "fixed",
            // }}
            >
                <Card style={{ height: '90vh' }}>
                    <Card.Body style={{ height: '90vh', overflow: 'scroll' }}>
                        <div>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', paddingTop: 5 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >员工账号：</View>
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
                                        onClick={() => { this.onscan('1') }} />}
                                />&nbsp;&nbsp;&nbsp;&nbsp;
                                <span style={{ lineHeight: '35px', flex: '0 0 auto' }}>{this.state.username}</span>
                            </View>
                        </div>
                        <Divider style={{ borderBottom: '1px solid #000000' }} />

                        <div>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', paddingTop: 5 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >设备编码：</View>
                                <Input
                                    style={{ width: "65%", }}
                                    value={this.state.equipcode}
                                    ref={ref => this.EquipCodeInput = ref}
                                    placeholder="设备编码"
                                    onPressEnter={(e) => this.handleEquipEnter(e)}
                                    onChange={event => this.handleEquipChange(event)}
                                    allowClear
                                    id={'UserCodeInput'}
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('2') }} />}
                                    addonBefore={<RightOutlined onClick={this.changepiker1} />}


                                />
                            </View>

                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'left', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >设备名称：</View>
                                <View style={{ fontSize: 18, color: '#669999' }} >{this.state.equipname}</View>
                            </View>


                        </div>
                        <Divider style={{ borderBottom: '1px solid #000000' }} />

                        <div>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', paddingTop: 5 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >工单编号：</View>
                                <Input
                                    // disabled
                                    style={{ width: "65%", }}
                                    value={this.state.wipcode}
                                    ref={ref => this.WipCodeInput = ref}
                                    placeholder="工单编号"
                                    onPressEnter={(e) => this.handleWipEnter(e)}
                                    onChange={event => this.handleWipChange(event)}
                                    allowClear
                                    id={'UserCodeInput'}
                                    addonAfter={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('3') }} />}
                                    addonBefore={<RightOutlined onClick={this.changepiker} />}
                                />
                            </View>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >选择工序：</View>
                                <Select
                                    style={{ width: "65%", }}
                                    value={this.state.process}
                                    onChange={this.processChange}
                                >
                                    {
                                        this.state.optionList.length > 0 && this.state.optionList.map(item => {
                                            return <Select.Option value={`${item.CPROCESS_ID};${item.CUNIT};${item.CPLAN_QTY}`}>{item.CPROCESS_NAME}</Select.Option>
                                        })
                                    }

                                </Select>
                            </View>
                            {/* <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >选择模板：</View>
                                <Select
                                    style={{ width: "65%", }}
                                    value={this.state.modal}
                                    onChange={this.modalChange}
                                >
                                    {
                                        this.state.modalList.length > 0 && this.state.modalList.map(item => {
                                            return <Select.Option value={
                                                `${item.CTEMPLATE_ID};${item.CIS_FINISH};${item.CIS_AUTO_GET_NUMBER};${item.CIS_LOCK_NUMBER};${item.CIS_CONTROL_NUMBER};${item.CFINISH_QTY};${item.CPROMPT}`
                                            }>{item.CTEMPLATE_NAME}</Select.Option>
                                        })
                                    }

                                </Select>
                            </View> */}
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', paddingTop: 10, }}>
                                <View style={{ width: "35%", fontSize: 18 }} >报工数量：</View>
                                <Tooltip
                                    color={this.state.CIS_CONTROL_NUMBER == 'Y' ? '#FF0000' : 'green'}
                                    autoAdjustOverflow
                                    visible={this.state.CPLAN_QTY - this.state.CFINISH_QTY < this.state.worknum}
                                    title={<span>{`${this.state.CIS_CONTROL_NUMBER == 'Y' ? '工单已报工，不允许报工' : '不做管控'}`}</span>}
                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                >
                                    <InputNumber
                                        // id="input"
                                        formatter={(value) => `${value}`}
                                        parser={(value) => /^\d+$/.test(value) ? value : 0}
                                        disabled={this.state.CIS_LOCK_NUMBER == 'Y' ? true : false}
                                        min={0}
                                        style={{ width: "65%", }}
                                        value={this.state.worknum}
                                        ref={ref => this.WorkNumInput = ref}
                                        placeholder="请输入本次报工数量"
                                        onChange={event => this.setState({
                                            worknum: event
                                        })}
                                        allowClear
                                    />
                                </Tooltip>

                            </View>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'left', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >当前时间：</View>
                                <View style={{ fontSize: 18, color: '#669999' }} >{this.state.times}</View>
                            </View>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'left', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >流程卡号：</View>
                                <View style={{ fontSize: 18, color: '#669999' }} >{this.state.CMO_LOT}</View>
                            </View>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'left', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >产品型号：</View>
                                <View style={{ fontSize: 18, color: '#669999' }} >{this.state.CITEM_NO}</View>
                            </View>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'left', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >板类型：</View>
                                <View style={{ fontSize: 18, color: '#669999' }} >{this.state.BOARD_TYPE}</View>
                            </View>
                            {/* <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                                    <View style={{  width: "35%",fontSize:18 }} >产品层次：</View>
                                    <View style={{  fontSize:18,color:'#669999' }} >{this.state.classes}</View>
                                </View> */}
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'left', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >工单数量：</View>
                                <View style={{ fontSize: 18, color: '#669999' }} >{this.state.CPLAN_QTY}</View>
                            </View>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'left', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >已报数量：</View>
                                <View style={{ fontSize: 18, color: '#669999' }} >{this.state.CFINISH_QTY}</View>
                            </View>
                            <View style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'left', paddingTop: 10 }}>
                                <View style={{ width: "35%", fontSize: 18 }} >报工单位：</View>
                                <View style={{ fontSize: 18, color: '#669999' }} >{this.state.unit}</View>
                            </View>


                        </div>

                    </Card.Body>
                </Card>
                <Modal style={{ height: '85%' }} popup visible={this.state.showSearch1} animationType="slide-up" >
                    <SearchBar
                        value={this.state.inputValue1} placeholder="搜索设备"
                        onSubmit={value => this.searchPO1(value)} onClear={this.clear1}
                        onCancel={this.clear1} onChange={this.onChangeSearchTxt1}
                        ref={ref => this.autoFocusInst = ref} />
                    <div style={{ height: '80%', overflow: 'scroll' }} >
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
                                                <div style={{ textAlign: 'left' }}>设备编号：{item.CWC_NO}</div>
                                                <div style={{ textAlign: 'left' }}>设备名称：{item.CWC_NAME}</div>
                                            </Card.Body>
                                        </Card>
                                    </div>
                                )
                            })
                        }
                    </div>
                    <Button
                        type="ghost"
                        style={{ width: '100%', height: '15%' }}
                        inline
                        size={"small"}
                        className="am-button-borderfix"
                        onClick={this.closeSearch1}
                    >关 闭</Button>
                </Modal>

                <Modal style={{ height: '85%' }} popup visible={this.state.showSearch} animationType="slide-up" >
                    <SearchBar
                        value={this.state.inputValue} placeholder="搜索工单或产品"
                        onSubmit={value => this.searchPO(value)} onClear={this.clear}
                        onCancel={this.clear} onChange={this.onChangeSearchTxt}
                        ref={ref => this.autoFocusInst = ref} />
                    <div style={{ height: '80%', overflow: 'scroll' }} >
                        {
                            this.state.poDatas.length > 0 && this.state.poDatas.map((item) => {
                                return (
                                    <div onClick={() => this.onSelectPO(item)} key={item.CID}>
                                        <Card>
                                            <Card.Header
                                                title="工单-产品"
                                                extra={<div style={{ color: item.CSTATUS == 0 ? '' : '#0099CC' }}>{item.CSTATUS == 0 ? '未做生产记录' : '未完工'}</div>}
                                                thumb={mo_lot}
                                            />
                                            <Card.Body>
                                                <div style={{ textAlign: 'left' }}>工单：{item.CMO_LOT}</div>
                                                <div style={{ textAlign: 'left' }}>产品：{item.CITEM_NO}</div>
                                                <div style={{ textAlign: 'left' }}>流程卡号：{item.CLOT}</div>
                                            </Card.Body>
                                        </Card>
                                    </div>
                                )
                            })
                        }
                    </div>
                    <Button
                        type="ghost"
                        style={{ width: '100%', height: '15%' }}
                        inline
                        size={"small"}
                        className="am-button-borderfix"
                        onClick={this.closeSearch}
                    >关 闭</Button>
                </Modal>

                {
                    this.state.display
                        ? <div style={{ position: "fixed", bottom: "0", width: "100%", height: '5vh', }}>

                            <Button type='primary' style={{ height: '5vh' }} block onClick={this.confirm}>
                                {this.state.CIS_FINISH == 'Y' ? '完工' : '开工'}
                            </Button>
                        </div>
                        : ''
                }

            </div>
        )
    }
}

const WorkSubmitCom = createForm()(WorkSubmit);

export default connect((arg) => {
    return { ...arg };
})(WorkSubmitCom);