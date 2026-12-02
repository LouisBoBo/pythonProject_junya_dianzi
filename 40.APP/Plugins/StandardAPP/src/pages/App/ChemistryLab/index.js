import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,Spin,Divider,Checkbox,notification } from 'antd';
import {  View, List,Card,Modal,SearchBar  } from 'antd-mobile';
import { RightOutlined }from '@ant-design/icons'
import * as ChemistryLabdata from '../../../services/chemistryLab';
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

class ChemistryLab extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            usercode:'',//员工编号
            username:'',//员工名称
            potion:'',//药水缸编号
            potionname:'',//药水缸名称
            inputValue:'',//弹窗搜索
            poDatas:[],//弹窗数据
            sample: '',//取样容器
            taskList:[],//获取任务
            tasks:[],//选择的任务
        }
    }

    /*************************** 扫描 *********************************/
    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1'){
            key='1'
        }else if(index=='2'){
            key='2'
        } else if(index=='3'){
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
            this.setState({potion: barcode},()=>{
                this.GetTask()
            })
            
        } else if(key == '3') {
            //扫描取样容器
            this.setState({ potion: barcode },() => {
                this.GetInfoBySampleBarcode()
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
        if(localStorage.getItem('ChemistryLabdataexpires') != null){
            const expires = localStorage.getItem('ChemistryLabdataexpires').split('|')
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
        this.goToSecondPage("历史记录", "/App/ChemistryLab/ChemistryLabRecord");
    }

    //刷新数据
    Refresh() {
        this.setState({ 
            potion:'',//药水缸编号
            potionname:'',//药水缸名称
            inputValue:'',//弹窗搜索
            poDatas:[],//弹窗数据
            sample: '',//取样容器
            taskList:[],//获取任务
            tasks:[],//选择的任务
        })
    }


    /*************************** 员工账号 *********************************/
    //校验员工账号并返回员工名称
    GetEmpolyInfo(){
        ChemistryLabdata.GetEmpolyInfo(this.state.usercode).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                localStorage.setItem('ChemistryLabdataexpires',`${this.state.usercode}|${res.data[0].Name}|${new Date().getTime()}|${2*60*60*1000}`)
                this.setState({username: res.data[0].Name})
                // document.getElementById('SampleInput').select()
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
        if(e.target.value == ''){
            this.setState({username: ''})
        }
        this.setState({usercode: e.target.value})
    }

    /*************************** 员工账号 *********************************/


    /*************************** 药水缸 *********************************/
    //扫描药水缸获取名称
    GetTask(){
        ChemistryLabdata.GetTask(this.state.potion).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                console.log(res);
                this.setState({taskList: res.data})
                // this.SampleInput.select()
            } else {
                // this.PotionInput.select();
                document.getElementById('PotionInput').select()
            }
        })
    }

    //药水缸弹窗获取数据
    GetMtLikeData(){
        ChemistryLabdata.GetMtLikeData(this.state.inputValue,1000).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                this.setState({poDatas: res.data})
            } else {
                // this.PotionInput.select();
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
            document.getElementById('PotionInput').select()
            return
        }
        this.GetTask()
    }
    
    //药水缸输入框值改变
    handlePotionChange = (e) => {
        if(e.target.value == ''){
            this.setState({potionname: ''})
        }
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
        this.setState({showSearch: true},() => {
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
    onSelectPO = (item) =>{
        this.setState({potion: item.CMEDICINE_TANK_NO,potionname:item.CMEDICINE_TANK_NAME,showSearch: false},()=>{
            this.GetTask()
        })
        // this.SampleInput.select()
    }

    //药缸失焦
    potionBlur = () => {
        if(e.target.value == ''){
            this.setState({potionname: ''})
        }
    }

    /*************************** 药水缸 *********************************/


    /*************************** 取样容器 *********************************/
    //扫描容器获取数据
    GetInfoBySampleBarcode=()=>{
        ChemistryLabdata.GetInfoBySampleBarcode(this.state.sample).then(res => {
            if(res == undefined) return
            if(res.Success){ 
                this.setState({taskList: res.data,potion: res.data[0].CMEDICINE_TANK_NO,potionname:res.data[0].CMEDICINE_TANK_NAME})
            } else {
                // this.PotionInput.select();
            }
        })
    }

    //取样容器输入框回车
    handleSampleEnter = (e) => {

        if(this.state.sample == '') {
            message.error( {
                content: '请输入取样容器',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        this.GetInfoBySampleBarcode()
    }

    //取样容器输入框值改变
    handleSampleChange = (e) => {
        console.log('取样容器',e);
        this.setState({sample: e.target.value})
    }

    /*************************** 取样容器 *********************************/

    //选择任务
    ChangeTask = (value) => {
        this.setState({tasks: value})
    }

    //化验录入
    confirm=()=>{
        console.log('提交');
        if(this.state.username == '') {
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
        if(this.state.potion == '') {
            message.error( {
                content: '请输入药水缸',
                style: {
                    marginTop: '20vh'
                }
            })
            document.getElementById('PotionInput').select()
            return
        }

        if(this.state.tasks.length <= 0) {
            message.error( {
                content: '请选择任务',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        // console.log(this.state.tasks.toString());
        // return
        localStorage.setItem('chemistryLabLogInfo',JSON.stringify(
            {
                "CID":this.state.tasks,
                "CASSAY_USER":this.state.usercode, /*化验员*/
                "CMEDICINE_TANK_NO":this.state.potion, /*药水缸编号*/
                "CSAMPLE_BARCODE":this.state.potion, /*取样容器*/
            }
        ))

        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/ChemistryLab/ChemistryLab');
            } else {
                this.goToSecondPage("填写明细", "/App/ChemistryLab/ChemistryLab");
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
                        {/* <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "25%",fontSize:18 }} >取样容器：</View>
                                <Input
                                    style={{ width: "75%", }}
                                    value={this.state.sample}
                                    ref={ref => this.SampleInput = ref}
                                    placeholder="取样容器"
                                    onPressEnter={(e) => this.handleSampleEnter(e)}
                                    onChange={event => this.handleSampleChange(event)}
                                    allowClear
                                    id={'SampleInput'}
                                    suffix={<img src={scanurl} width="25" height="25"
                                        onClick={() => { this.onscan('3') }} />}
                                />
                            </View>
                        </div> */}
                        <div>
                            <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',paddingTop:10}}>
                                <View style={{  width: "25%",fontSize:18 }} >药缸编号：</View>
                                <Input
                                    style={{ width: "75%", }}
                                    value={this.state.potion}
                                    ref={ref => this.potionInput = ref}
                                    placeholder="药缸编号"
                                    onBlur={()=>{this.potionBlur}}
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
                        <Divider style={{borderBottom:'1px solid #000000'}} />
                        <List>
                            <Checkbox.Group style={{fontSize: 20,height: 250,overflow:'scroll',bottom: 100,}} onChange={this.ChangeTask}>
                            {
                                this.state.taskList.length > 0 && this.state.taskList.map(item => {
                                    console.log(new Date());
                                    return  <Checkbox 
                                                disabled={(new Date(item.CSTART_TIME).getTime() < new Date().getTime() )?  false : true}  
                                                value={item.CTASK_ID}
                                            ><span>{item.CTASK_TAG}---(开始时间:{moment(item.CSTART_TIME).format('MM-DD HH:mm')})</span></Checkbox>
                                    })
                            }
                            </Checkbox.Group>
                            
                        </List>
                        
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
                </Modal>
                <div style={{ display:'flex',justifyContent:'space-around', position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
                    <Button type='primary' style={{height:'50px',}} block onClick={this.confirm}>
                       化验
                    </Button>
                </div>
            </div>
        )
    }
}

const ChemistryLabCom = createForm()(ChemistryLab);

export default connect( (arg) => {
    return { ...arg };
})(ChemistryLabCom);