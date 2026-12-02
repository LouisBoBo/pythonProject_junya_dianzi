import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as HuayuanOrderScandata from '../../../services/HuayuanOrderScandata';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input

window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        window.callback.UpLoadBarCodeText(barcode);
    }
};
let key = 0
const timer = null;
class HuayuanOrderScan extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
           
            wipcode:'', //工单
            operate:'', //操作
            itemCode:'', //产品编码
            itemName:'', //产品名称
            itemNorms:'', //产品规格
            process:'',//工序
            optionList:[],//工序下拉框选项数组
            nextProcess:'', //下一工序
            lotNumber:'',  //PNL数量
            lotNumber1:'',  //PCS数量
            nextOperate:'', //下一操作
            spinning: false,
            tempObj:{},
            isOut:'',
            data:[], //表格数据
            columns:[
                {
                    title: '扫描时间',
                    dataIndex: 'CDATETIME_CREATED',
                    key: 'CDATETIME_CREATED',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <span >{moment(record.CDATETIME_CREATED).format('YYYY-MM-DD HH:mm:ss') }</span>
                            </div>
                        )
                    }
                },
                {
                    title: '扫描工序',
                    dataIndex: 'CPROCESS_NAME',
                    key: 'CPROCESS_NAME',
                    align: 'center',
                 
                },
                {
                    title: '开工时间',
                    dataIndex: 'CDATETIME_START',
                    key: 'CDATETIME_START',
                    align: 'center',
                   
                },
                {
                    title: '完工时间',
                    dataIndex: 'CDATETIME_END',
                    key: 'CDATETIME_END',
                    align: 'center',
                   
                },
             
            ]
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        //  this.GetProcess()
    }


    processFocus(){
        HuayuanOrderScandata.GetProcessDatas('',1000).then(res => {
            if(res == undefined) return
            if(res.Success) {
                console.log('工序1',res);
                this.setState({optionList: res.data})
            }else {

            }
        })
    }

     
    //获取工序选项
    GetProcess() {
        HuayuanOrderScandata.GetProcessDatas(this.state.process,1000).then(res => {
            if(res == undefined) return
            if(res.Success) {
                console.log('工序',res);
                this.setState({optionList: res.data})
            }else {

            }
        })
    }

    //获取记录
    GetData = () => {
        this.setState({spinning:true})
        HuayuanOrderScandata.GetWipDatas(
            this.state.wipcode
           ).then(res => {
            console.log('工序2',res);
            this.setState({spinning:false})
            if(res == undefined) return
            if(res.Success) {

                this.setState({
                    itemCode:res.data.CITEM_NO,
                    itemName:res.data.CITEM_NAME,
                    itemNorms:res.data.CITEM_SPEC,
                    operate:res.data.CPROCESS_ACTION,
                    process:res.data.CPROCESS_NAME,
                    isOut:res.data.CIS_OUT,
                    nextProcess:res.data.CNEXT_PROCESS_NAME,
                    nextOperate:res.data.CNEXT_PROCESS_ACTION,
                    lotNumber:res.data.CQTY,
                    lotNumber1:res.data.CPCS_QTY1,
                    data:res.data.LogList,
                    tempObj:res.data
                })
              
            }
        })
    }


    //选择车间回调函数
    ChangeSelect = (e)=>{
        console.log(e,'eeeeee');
        if(e ==undefined){
            e=''
        }
        console.log('process',e);
        this.setState({process: e,})
    }
    //车间下拉框可搜索时输入的内容
    SelectSearch = (e) => {
        console.log('selectsearch',e);
    } 




    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1'){
            key = '1'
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
        if(key == '1'){
            this.setState({wipcode: barcode},()=>{
                this.GetData()
            })
        } 
    }


    Change=(e)=>{
        if(e.target.value>this.state.tempObj.CQTY){
            message.info('输入数量超出工单数量,请重新输入')
            this.setState({lotNumber: ''})
        }else{
            this.setState({lotNumber: e.target.value})
        }
    }

    //提交
    confirm = () =>{

        if(this.state.wipcode === ''){
            message.error('请先输入或扫描工单')
            return
        }
        if(this.state.lotNumber1 == ''){
            message.error('请输入产出数')
            return
        }
        this.setState({spinning:true})
       let data = {
            ...this.state.tempObj,
            CPROCESS_NAME:this.state.process,
            CPROCESS_ACTION:this.state.operate,
            CNEXT_PROCESS_NAME:this.state.nextProcess,
            CNEXT_PROCESS_ACTION:this.state.nextOperate,
            CQTY:this.state.lotNumber,
            CPCS_QTY1:this.state.lotNumber1
       }
       console.log('提交',data);




       //执行函数
           //取消上一次的定时器
        //    if (timer) {
        //        clearTimeout(timer)
        //    }
           this.setState({wipcode:''})
           //延迟执行
        //    timer = setTimeout(() => {
               //外部传入的请求函数
               HuayuanOrderScandata.SubmitData(data).then(res=>{
                if(res.Success){
                    this.setState({spinning:false})
                   message.success(res.msg)
                   this.setState({
                        process: '',  //工序
                        wipcode:'', //工单
                        operate:'', //操作
                        itemCode:'', //产品编码
                        itemName:'', //产品名称
                        itemNorms:'', //产品规格
                        nextProcess:'', //下一工序
                        nextOperate:'', //下一操作
                        data:[],
                        lotNumber:'',
                        lotNumber1:''
                   })
                }else {
                    message.error(res.msg)
                    this.setState({spinning:false})
                }
               })
        //    },300)
       }

    reset = () =>{
        this.setState({
            process: '',  //工序
            wipcode:'', //工单
            operate:'', //操作
            itemCode:'', //产品编码
            itemName:'', //产品名称
            itemNorms:'', //产品规格
            nextProcess:'', //下一工序
            nextOperate:'', //下一操作
            data:[],
            tempObj:{},
            lotNumber:'',
            lotNumber1:''
       })
    }
    render() {
      
        return (
            <div id="page" style={{height: '100vh',fontSize: 16}}>
                <div id="hd" >

                <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span style={{width:'18%'}}> 工单：</span>
                        <Input
                            style={{ width: "75%", }}
                            value={this.state.wipcode}
                            ref={ref => this.WipCodeInput = ref}
                            placeholder="工单编号"
                            onChange={event => this.setState({wipcode:event.target.value})}
                            onKeyPress={e=>{
                                this.GetData(e)
                            }}
                            allowClear
                            id={'WipCodeInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                            onClick={() => { this.onscan('1') }} />}
                        />
                               
                </div>
                   
                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span style={{width:'18%'}}> 上一工序：</span>

                        <Input
                                style={{ width: "80%", fontSize: 17 }}
                                value={this.state.process}
                                ref={ref => this.processInput = ref}
                                disabled={true}
                                onChange={(e => {this.setState({process: e.target.value})})}
                                allowClear
                                id={'itemCodeCodeInput'}
                              
                            />
                            {/*                         
                            <Select
                                allowClear
                                showSearch
                                optionFilterProp="children"
                                placeholder="请选择工序"
                                style={{width: '80%'}}
                                value={this.state.process}
                                onChange={e=>this.ChangeSelect(e)}
                                onFocus={e=>{
                                    this.processFocus()
                                }}
                                filterOption={(input, option) =>{
                                    console.log(option.children.includes(input));
                                        return option.children.includes(input)
                                    }  
                                }
                                onSearch={this.SelectSearch}
                            >
                                {
                                    this.state.optionList.length > 0 && this.state.optionList.map((item,index) => {
                                        return <Select.Option key={item.CID} value={item.CID} >{`${item.CPROCESS_NAME}---${item.CPROCESS_NO}`
                                        }</Select.Option>
                                    })
                                }
                            </Select> */}
                    </div>

                
                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>上一操作：</span>
                        <Input
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.operate}
                            ref={ref => this.operateInput = ref}
                            disabled={true}
                            onChange={(e => {this.setState({operate: e.target.value})})}
                            allowClear
                            id={'operateInput'}
                            
                        />
                        {/* <Select
                                allowClear
                                showSearch
                                optionFilterProp="children"
                                placeholder="请选择"
                                style={{width: '80%'}}
                                value={this.state.operate}
                                onChange={e=>this.setState({operate:e})}
                              
                            >
                                <Select.Option key="1" value="开工" >开工</Select.Option>
                                <Select.Option key="2" value="完工">完工</Select.Option>
                              
                            </Select> */}
                          
                    </div>



                    
                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>当前工序：</span>
                        <Input
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.nextProcess}
                            ref={ref => this.nextProcessInput = ref}
                            disabled={true}
                            onChange={(e => {this.setState({nextProcess: e.target.value})})}
                            allowClear
                            id={'nextProcessInput'}
                            
                        />
                     
                    </div>


  
                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>当前操作：</span>
                        <Input
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.nextOperate}
                            ref={ref => this.nextOperateInput = ref}
                            onChange={(e => {this.setState({nextOperate: e.target.value})})}
                            allowClear
                            id={'nextOperateInput'}
                            disabled={true}
                        />
                     
                    </div>
                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>数量：</span>
                        <Input
                            style={{ width: "30%", fontSize: 17 }}
                            value={this.state.lotNumber}
                            ref={ref => this.lotNumberInput = ref}
                            disabled={this.state.isOut=='Y'||this.state.nextProcess=='开料'?false:true}
                            onChange={(e => this.Change(e))}
                            allowClear
                            id={'lotNumberInput'}   
                        />
                        <span  style={{width:'11%'}}>PNL</span>
                        <Input
                            style={{ width: "30%", fontSize: 17 }}
                            value={this.state.lotNumber1}
                            ref={ref => this.lotNumber1Input = ref}
                            disabled={this.state.process=='包装'&&this.state.operate=='开工'?false:true}
                            onChange={(e => {this.setState({lotNumber1: e.target.value})})}
                            allowClear
                            id={'lotNumberInput'}   
                        />
                        <span  style={{width:'11%'}}>PCS</span>
                     
                    </div>


                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>产品编码：</span>
                            <Input
                                disabled
                                style={{ width: "80%", fontSize: 17 }}
                                value={this.state.itemCode}
                                ref={ref => this.itemCodeCodeInput = ref}
                               
                                onChange={(e => {this.setState({itemCode: e.target.value})})}
                                allowClear
                                id={'itemCodeCodeInput'}
                              
                            />
                    </div>


                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>产品名称：</span>
                            <Input
                                disabled
                                style={{ width: "80%", fontSize: 17 }}
                                value={this.state.itemName}
                                ref={ref => this.itemNameCodeInput = ref}
                               
                                onChange={(e => {this.setState({itemName: e.target.value})})}
                                allowClear
                                id={'itemNameCodeInput'}
                              
                            />
                    </div>

                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>产品规格：</span>
                            <Input
                                disabled
                                style={{ width: "80%", fontSize: 17 }}
                                value={this.state.itemNorms}
                                ref={ref => this.itemNormsCodeInput = ref}
                                onChange={(e => {this.setState({itemNorms: e.target.value})})}
                                allowClear
                                id={'itemNormsCodeInput'}
                               
                            />
                    </div>

                  
                    
                </div>
                <div id="bd" style={{height: '55vh',marginBottom:'50px'}}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y: '55vh'}}
                        bordered
                      
                    />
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
                    <Button type='primary' disabled={this.state.spinning}  style={{height:'50px',width: '45%'}} block onClick={this.confirm}>提交</Button>
                    <Button  disabled={this.state.spinning}  style={{height:'50px',width: '45%'}} block onClick={this.reset}>重置</Button>
                </div>

                {/* <div style={{paddingTop: '2vh'}}>
                    <Button type='primary' block onClick={this.confirm}>
                        提交
                    </Button>
                </div>
              */}
                <div 
                    style={{position: 'absolute',
                        top: '40%', 
                        left: '42%'}}
                >
                    <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
                </div>
            </div>
        )
    }
}


const HuayuanOrderScanCom = createForm()(HuayuanOrderScan);

export default connect( (arg) => {
    return { ...arg };
})(HuayuanOrderScanCom);