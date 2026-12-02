import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as IPQA from '../../../services/IPQA';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        // alert(barcode)
        window.callback.UpLoadBarCodeText(barcode);
    }
};
class IPQARecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            temp: '', //搜索

            modal: false, //详情弹窗
            data1: [], //弹窗表格数据
            columns1:[
                {
                    title: '项目名称',
                    dataIndex: 'CTEMPLATE_ITEM_NAME',
                    key: 'CTEMPLATE_ITEM_NAME',
                    align: 'center',
                },
                {
                    title: '录入值',
                    dataIndex: 'CINPUT_VALUE',
                    key: 'CINPUT_VALUE',
                    align: 'center',
                },
            ],


            current: 1, //当前页
            length: 5, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '模板名称',
                    dataIndex: 'CTEMPLATE_NAME',
                    key: 'CTEMPLATE_NAME',
                    align: 'center',
                },
                {
                    title: '操作时间',
                    dataIndex: 'CDATETIME_CREATED',
                    key: 'CDATETIME_CREATED',
                    align: 'center',
                    render:(text,record)=>{
                        return (
                            <div>
                                {moment(text).format(dateFormat)}
                            </div>
                        )
                    }
                },
                {
                    title: '操作人',
                    dataIndex: 'UserName',
                    key: 'UserName',
                    align: 'center',
                },
                // {
                //     title: '基础信息',
                //     dataIndex: 'CWC_NO',
                //     key: 'CWC_NO',
                //     align: 'center',
                //     render:(text,record) => {
                //         return (
                //             <div >
                //                 <div style={{textAlign: 'left'}}>设备编码：<span style={{color:'#669999'}}>{record.CWC_NO}</span></div>
                //                 <div style={{textAlign: 'left'}}>模板名称：<span style={{color:'#669999'}}>{record.CTEMPLATE_NAME}</span></div>
                //                 <div style={{textAlign: 'left'}}>药水缸编码：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NO}</span></div>
                //                 <div style={{textAlign: 'left'}}>药水缸名称：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NAME}</span></div>
                //             </div>
                //         )
                //     }
                // },
                // {
                //     title: '化验信息',
                //     dataIndex: 'CWC_NAME',
                //     key: 'CWC_NAME',
                //     align: 'center',
                //     render:(text,record) => {
                //         return (
                //             <div >
                //                 <div style={{textAlign: 'left'}}>取样容器：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NO}</span></div>
                //                 <div style={{textAlign: 'left'}}>取样时间：<span style={{color:'#669999'}}>{moment(record.CSAMPLE_TIME).format(dateFormat)}</span></div>
                //                 <div style={{textAlign: 'left'}}>检验人：<span style={{color:'#669999'}}>{record.UserName}</span></div>
                //                 <div style={{textAlign: 'left'}}>化验状态：<span style={{color: record.CSTATUS==1?'#CCCCCC':'#99CC33'}}>{record.CSTATUS == 1? '待化验' : '已化验'}</span></div>
                //             </div>
                //         )
                //     }
                // },
            ]
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().format('YYYY-MM-DD 08:00:00'),endTime:moment().format('YYYY-MM-DD 20:00:00')},()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetData()
                };
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetData()
                };
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetData()
                };
            })
        }
        
    }

    //获取记录
    GetData = () => {
        IPQA.GetPageData(
            this.state.temp,
            this.state.startTime,
            this.state.endTime,
            this.state.current,
            this.state.length,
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

    //获取记录详情
    GetItemData = (id) => {
        IPQA.GetItemData(id).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                let arr = []
                if(res.data.length > 0) {
                    res.data.forEach(element => {
                        arr.push({...element,key: element.CID})
                    });
                }
                this.setState({data1: arr})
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

    //点击行
    rowClick = (e,record) => {
        this.setState({modal: true},() => {
            this.GetItemData(record.CGROUP_ID)
        })
    }

    //关闭弹窗
    onClose = () => {
        this.setState({modal: false})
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

    //接收扫描条码数据
    UpLoadBarCodeText = (barcode) => {
        this.setState({temp: barcode},()=>{
            this.GetData()
        })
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
                    <span >搜索：</span>
                    <span>
                        {/* <Search placeholder="模板"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({temp: e.target.value})})}
                            allowClear
                            style={{width:'80%'}}
                            enterButton
                        /> */}
                        <Input
                            // disabled
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.temp}
                            ref={ref => this.EquipCodeInput = ref}
                            placeholder="请输入或扫描模板"
                            onBlur={(e) => { this.GetData() }}
                            onPressEnter={(e) => { this.GetData() }}
                            onChange={(e => {this.setState({temp: e.target.value})})}
                            allowClear
                            id={'EquipCodeInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan() }} />}
                        />
                    </span>
                </div>
                <div style={{paddingTop: 10}}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y: 600}}
                        bordered
                        onRow={record => {
                            return {
                                onClick: event => {this.rowClick(event,record)}
                            }
                        }}
                    />
                </div>
                
                <div style={{ position: "fixed", bottom: "0px", width: "100%",height:'50px' }}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total / 5)}
                        onChange={this.ChangePage}
                        pageSize={this.state.length}
                        current={this.state.current}
                        locale={{
                            prevText: (<span className="arrow-align" ><Icon type="left" />上一页</span>),
                            nextText: (<span className="arrow-align" >下一页<Icon type="right" /></span>),
                        }}
                    />
                </div>
                <Modal
                    popup
                    visible={this.state.modal}
                    onClose={this.onClose}
                    className='CSSMODAL'
                    animationType="slide-up"
                >
                   <Table
                        columns={this.state.columns1}
                        dataSource={this.state.data1}
                        size='small'
                        style={{height: 400}}
                        pagination={false}
                        scroll={{y:400}}
                        bordered
                    />
                </Modal>
            </div>
        )
    }
}



const IPQARecordCom = createForm()(IPQARecord);

export default connect( (arg) => {
    return { ...arg };
})(IPQARecordCom);