import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as plateErrordata from '../../../services/plateError';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
var key="1"
window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        // alert(barcode)
        window.callback.UpLoadBarCodeText(barcode);
    }
};
class BCRecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            equip: '', //设备
            process:'',//工序
            condition:'',//关键词
            itemno:'',//型号
            equipList:[],//设备数据源
            selectList:[],//工序数据源

            current: 1, //当前页
            length: 20, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '基础信息',
                    dataIndex: 'CPROCESS_NAME',
                    key: 'CPROCESS_NAME',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                {/* <div style={{textAlign: 'left'}}>设备编号：<span style={{color:'#669999'}}>{record.CWC_NO}</span></div>
                                <div style={{textAlign: 'left'}}>设备名称：<span style={{color:'#669999'}}>{record.CWC_NAME}</span></div> */}
                                <div style={{textAlign: 'left'}}>物料编码：<span style={{color:'#669999'}}>{record.CACTUAL_CODE}</span></div>
                                <div style={{textAlign: 'left'}}>工单编号：<span style={{color:'#669999'}}>{record.CWO}</span></div>
                                <div style={{textAlign: 'left'}}>物料条码：<span style={{color:'#669999'}}>{record.CBARCODE}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title: '绑定信息',
                    dataIndex: 'CSCAN_BARCODE',
                    key: 'CSCAN_BARCODE',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>操作人：<span style={{color:'#669999'}}>{record.CDISPLAY_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>绑定时间：<span style={{color:'#669999'}}>{moment(record.CDATETIME_MODIFIED).format(dateFormat)}</span></div>
                            </div>
                        )
                    }
                },
            ]
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().format('YYYY-MM-DD 08:00:00'),endTime:moment().format('YYYY-MM-DD 20:00:00')},()=>{
                // this.GetProcess()
                // this.GetData()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcess()
                    this.GetData()
                };
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
                // this.GetProcess()
                // this.GetData()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcess()
                    this.GetData()
                };
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
                // this.GetProcess()
                // this.GetData()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcess()
                    this.GetData()
                };
            })
        }
        
        
    }

    //获取设备
    // GetWC = () => {
    //     worksubmit.GetWC(this.state.process).then(res => {
    //         if(res == undefined) return
    //         console.log(res);
    //         if(res.Success) {
    //             this.setState({equipList: res.data})
    //         }
    //     })
    // }

    //获取工序
    GetProcess = () => {
        plateErrordata.GetProcessDatas("").then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({selectList: res.data})
            }
        })
    }


    //获取记录
    GetData = () => {
        plateErrordata.GetBCAll(
            this.state.process||0,
            this.state.equip,
            this.state.itemno,
            this.state.startTime,
            this.state.endTime,
            this.state.current,
            this.state.length,
            this.state.condition
        ).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                let arr = []
                if(res.data.length > 0) {
                    res.data.forEach(element => {
                        arr.push({...element,key: element.CID})
                    });
                }
                this.setState({data: arr,total:res.total})
            }
        })
    }

    //获取开始时间
    onChange1 = (value, dateString) => {
        this.setState({startTime: dateString},() => {
            this.GetData()
        })
    };
    //获取结束时间
    onChange2 = (value, dateString) => {
        this.setState({endTime: dateString},() => {
            this.GetData()
        })
    };
    //确定选择的开始时间
    onOK = (value) => {
        this.setState({startTime: moment(value).format('YYYY-MM-DD HH:mm:ss')},() => {
            this.GetData()
        })
    }
    //确定选择的结束时间
    onOK1 = (value) => {
        this.setState({endTime: moment(value).format('YYYY-MM-DD HH:mm:ss')},() => {
            this.GetData()
        })
    }
    
    // 设置开始日期不能选择的时间
    disabledStartDate = (current) => {
        if (this.state.endTime) {
        return (
            current > Date.now() || current > new Date(this.state.endTime).getTime()
        );
        } else {
        return current > Date.now();
        }
    };

    // 设置结束不能选择的时间
    disabledEndDate = (current) => {
        console.log(current);
        return (
        current < new Date(this.state.startTime).getTime() || current > Date.now()
        );
    };
    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetData()
        })
    }

    //选择工序
    ChangeSelect = (e) => {
        if(e == undefined || e == null ) {
           e = ''
        }
        this.setState({process: e},()=>{
           
            this.GetData()
        })
    }

    //选择设备
    ChangeEquip = (e) => {
        console.log(e);
        if(e == undefined || e == null || e == '') {
            e=0
        }
        this.setState({equip: e},()=>{
           
            this.GetData()
        })
    }

    //扫描二维码，通过APP壳调用摄像头
    onscan=(index)=>{
        if(index == '1'){
            key = '1'
        } else if(index == '2'){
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
        if(key == '1'){
            this.setState({equip: barcode},()=>{
                this.GetData()
            })
        }
        if(key == '2'){
            this.setState({itemno: barcode},()=>{
                this.GetData()
            })
        }
       
    }

    render() {
        return (
            <div style={{fontSize: 17}}>
                 <div
                    style={{
                    display: "flex",
                    justifyContent: "space-around",
                    alignItems: "center",
                    }}
                >
                    从:
                    <DatePicker
                        placeholder="开始时间"
                        onChange={(value, dateString) =>
                            this.onChange1(value, dateString)
                        }
                        disabledDate={(startValue) => this.disabledStartDate(startValue)}
                        value={moment(this.state.startTime, dateFormat)}
                        onOk={ this.onOK }
                        allowClear={false}
                        format={dateFormat}
                        showTime={{
                            format: 'HH:mm',
                        }}
                    />
                    到:
                    <DatePicker
                        placeholder="结束时间"
                        showTime={{
                            format: 'HH:mm',
                        }}
                        onOk={ this.onOK1 }
                        onChange={(value, dateString) =>
                            this.onChange2(value, dateString)
                        }
                        disabledDate={(endValue) => this.disabledEndDate(endValue)}
                        value={moment(this.state.endTime, dateFormat)}
                        format={dateFormat}
                        allowClear={false}
                    />
                </div>
                <div style={{paddingTop: 10}}>
                    <span >工序：</span>
                    <Select
                        allowClear
                        showSearch
                        optionFilterProp="children"
                        style={{width: '80%'}}
                        onChange={e=>this.ChangeSelect(e)}
                        filterOption={(input, option) =>{
                            console.log(option.children.includes(input));
                                return option.children.includes(input)
                            }  
                        }
                        onSearch={this.ChangeSearch}
                    >
                        {
                            this.state.selectList.length > 0 && this.state.selectList.map((ele,index) => {
                                return  <Option key={index} value={ele.CPROCESS_ID}>{ele.CPROCESS_NAME}</Option>
                            })
                        }
                    </Select>
                </div>
                {/* <div style={{paddingTop: 10}}>
                    <span >设备：</span>
                    <Select
                        allowClear
                        showSearch
                        optionFilterProp="children"
                        style={{width: '80%'}}
                        onFocus={()=>this.FocusWC}
                        onChange={e=>this.ChangeEquip(e)}
                        filterOption={(input, option) =>{
                            console.log(option.children.includes(input));
                                return option.children.includes(input)
                            }  
                        }
                        onSearch={this.ChangeEquipSearch}
                    >
                        {
                            this.state.equipList.length > 0 && this.state.equipList.map((ele,index) => {
                                return  <Option key={index} value={ele.CID}>{`${ele.CWC_NO}|${ele.CWC_NAME}`}</Option>
                            })
                        }
                    </Select>
                </div> */}
                <div style={{paddingTop: 10}}>
                    <span >设备：</span>
                    <span>
                        {/* <Search placeholder="编号或名称"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {
                                this.setState({equip: e.target.value})
                            })}
                            allowClear
                            style={{width:'80%'}}
                            enterButton
                        /> */}
                        <Input
                            // disabled
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.equip}
                            ref={ref => this.EquipCodeInput = ref}
                            placeholder="请输入或扫描设备编号或名称"
                            onPressEnter={(e) => { this.GetData() }}
                            onChange={(e => {this.setState({equip: e.target.value})})}
                            allowClear
                            id={'EquipCodeInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan('1') }} />}
                        />
                    </span>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >型号：</span>
                    <span>
                        {/* <Search placeholder="编号或名称"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({itemno: e.target.value})})}
                            allowClear
                            style={{width:'80%'}}
                            enterButton
                        /> */}
                        <Input
                            // disabled
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.itemno}
                            ref={ref => this.ItemNoInput = ref}
                            placeholder="请输入或扫描型号"
                            onPressEnter={(e) => { this.GetData() }}
                            onChange={(e => {this.setState({itemno: e.target.value})})}
                            allowClear
                            id={'ItemNoInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan('2') }} />}
                        />
                    </span>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >关键词：</span>
                    <span>
                        {/* <Search placeholder="编号或名称"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({itemno: e.target.value})})}
                            allowClear
                            style={{width:'80%'}}
                            enterButton
                        /> */}
                        <Input
                            // disabled
                            style={{ width: "75%", fontSize: 17 }}
                            value={this.state.condition}
                            ref={ref => this.conditionInput = ref}
                            placeholder="请输入关键词"
                            onPressEnter={(e) => { this.GetData() }}
                            onChange={(e => {this.setState({condition: e.target.value})})}
                            allowClear
                            id={'conditionInput'}
                        />
                    </span>
                </div>
                <div style={{paddingTop: 10}}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y: 570}}
                        bordered
                       
                    />
                </div>
                <div style={{ position: "fixed", bottom: "0px", width: "100%",height:'50px' }}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total / 20)}
                        onChange={this.ChangePage}
                        pageSize={this.state.length}
                        current={this.state.current}
                        locale={{
                            prevText: (<span className="arrow-align" ><Icon type="left" />上一页</span>),
                            nextText: (<span className="arrow-align" >下一页<Icon type="right" /></span>),
                        }}
                    />
                </div>
            </div>
        )
    }
}



const BCRecordCom = createForm()(BCRecord);

export default connect( (arg) => {
    return { ...arg };
})(BCRecordCom);