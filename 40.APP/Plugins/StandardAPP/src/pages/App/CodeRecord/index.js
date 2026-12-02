import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as equipcheckdata from '../../../services/equipcheckdata';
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
class CodeRecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: '',  //工序
            equip: '', //设备
            workshop:'',//车间
            optionList:[],//车间下拉框选项数组
            spinning: false,
            modalList: [],

            modal: false, //详情弹窗
            data1: [], //弹窗表格数据
            columns1: [
                {
                    title: '基本信息',
                    dataIndex: 'CITEM_NAME',
                    key: 'CITEM_NAME',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}>项目名称：<span style={{color:'#669999'}}>{record.CITEM_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>标准值：<span style={{color:'#669999'}}>{record.CSTANDARD_VALUE}</span></div>
                                <div style={{textAlign: 'left'}}>标准值下限：<span style={{color:'#669999'}}>{record.CSTANDARD_MIN_VALUE}</span></div>
                                <div style={{textAlign: 'left'}}>标准值上限：<span style={{color:'#669999'}}>{record.CSTANDARD_MAX_VALUE}</span></div>
                                
                            </div>
                        )
                    }
                },
                {
                    title: '录入信息',
                    dataIndex: 'CITEM_NAME',
                    key: 'CITEM_NAME',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}>录入值：<span style={{color:'#669999'}}>{record.CINPUT_VALUE}</span></div>
                                <div style={{textAlign: 'left'}}>单位：<span style={{color:'#669999'}}>{record.CUNIT}</span></div>
                                <div style={{textAlign: 'left'}}>结果：<span style={{color:'#669999'}}>{record.CRESULT}</span></div>
                                 
                            </div>
                        )
                    }
                },
                // {
                //     title: '项目名称',
                //     dataIndex: 'CITEM_NAME',
                //     key: 'CITEM_NAME',
                //     align: 'center',
                // },
                // {
                //     title: '录入值',
                //     dataIndex: 'CINPUT_VALUE',
                //     key: 'CINPUT_VALUE',
                //     align: 'center',
                // },
                // {
                //     title: '单位',
                //     dataIndex: 'CUNIT',
                //     key: 'CUNIT',
                //     align: 'center',
                // },
                // {
                //     title: '标准值',
                //     dataIndex: 'CSTANDARD_VALUE',
                //     key: 'CSTANDARD_VALUE',
                //     align: 'center',
                // },
                // {
                //     title: '标准值下限',
                //     dataIndex: 'CWARM_MIN',
                //     key: 'CWARM_MIN',
                //     align: 'center',
                // },
                // {
                //     title: '标准值上限',
                //     dataIndex: 'CWARM_MAX',
                //     key: 'CWARM_MAX',
                //     align: 'center',
                // },
                // {
                //     title: '预警值上限',
                //     dataIndex: 'CALARM_MAX',
                //     key: 'CALARM_MAX',
                //     align: 'center',
                // },
                // {
                //     title: '预警值下限',
                //     dataIndex: 'CALARM_MIN',
                //     key: 'CALARM_MIN',
                //     align: 'center',
                // },
                // {
                //     title: '结果',
                //     dataIndex: 'CRESULT',
                //     key: 'CRESULT',
                //     align: 'center',
                // },
                // {
                //     title: '附加图片',
                //     dataIndex: 'FileLists',
                //     key: 'FileLists',
                //     align: 'center',
                //     render: (text,record) => {
                //         return (
                //             <span>
                //                 {
                //                     text.length > 0 && text.map((item,index) => {
                //                         return<Image
                //                             style={{ padding: 3 }}
                //                             key={index}
                //                             width={80}
                //                             height={80}
                //                             src={item.CFILE_BASE64}
                //                         />
                //                     })
                                    
                //                 }
                //             </span>
                //         )
                //     }
                // },
            ],


            current: 1, //当前页
            length: 20, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '基本信息',
                    dataIndex: 'CWC_PROCESS_NAME',
                    key: 'CWC_PROCESS_NAME',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}>车间：<span style={{color:'#669999'}}>{record.CWC_PROCESS_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>设备：<span style={{color:'#669999'}}>{record.CWC_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>模板：<span style={{color:'#669999'}}>{record.CTEMP_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>任务类型：<span style={{color:'#669999'}}>{record.CTASK_TYPE}</span></div>
                                <div style={{textAlign: 'left'}}>任务：<span style={{color:'#669999'}}>{record.CTASK_TAG}</span></div>
                                <div style={{textAlign: 'left'}}>任务有效时间：<span style={{color:'#669999'}}>{`${moment(record.CTASK_STAND_TIME_S).format('YYYY-MM-DD HH:mm:ss')} ~ ${moment(record.CTASK_STAND_TIME_E).format('YYYY-MM-DD HH:mm:ss')}`}</span></div>
                                
                            </div>
                        )
                    }
                },
                {
                    title: '检验信息',
                    dataIndex: 'CWC_PROCESS_NAME',
                    key: 'CWC_PROCESS_NAME',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}>执行状态：<span style={{color:'#669999'}}>{record.CTASK_STATUS_ZH}</span></div>
                                <div style={{textAlign: 'left'}}>点检人：<span style={{color:'#669999'}}>{record.CEMPOLYEE_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>点检时间：<span style={{color:'#669999'}}>{moment(record.CINSPECTION_TIME).format('YYYY-MM-DD HH:mm:ss')}</span></div>
                                <div style={{textAlign: 'left'}}>点检结果：<span style={{color: record.CRESULT == 'NG'?'red':''}}>{record.CRESULT}</span></div>
                            </div>
                        )
                    }
                },
                // {
                //     title: '车间',
                //     dataIndex: 'CWC_PROCESS_NAME',
                //     key: 'CWC_PROCESS_NAME',
                //     align: 'center',
                // },
                // {
                //     title: '设备',
                //     dataIndex: 'CWC_NAME',
                //     key: 'CWC_NAME',
                //     align: 'center',
                // },
                // {
                //     title: '模板',
                //     dataIndex: 'CTEMP_NAME',
                //     key: 'CTEMP_NAME',
                //     align: 'center',
                // },
                // {
                //     title: '任务类型',
                //     dataIndex: 'CTASK_TYPE',
                //     key: 'CTASK_TYPE',
                //     align: 'center',
                // },
                // {
                //     title: '任务',
                //     dataIndex: 'CTASK_TAG',
                //     key: 'CTASK_TAG',
                //     align: 'center',
                // },
                // {
                //     title: '执行状态',
                //     dataIndex: 'CTASK_STATUS_ZH',
                //     key: 'CTASK_STATUS_ZH',
                //     align: 'center',
                // },
                // {
                //     title: '点检人',
                //     dataIndex: 'CEMPOLYEE_NAME',
                //     key: 'CEMPOLYEE_NAME',
                //     align: 'center',
                // },{
                //     title: '任务有效时间',
                //     dataIndex: 'CTASK_STAND_TIME_S',
                //     key: 'CTASK_STAND_TIME_S',
                //     width: 180,
                //     align: 'center',
                //     render: (text,record) => {
                //         return <div>{`${moment(record.CTASK_STAND_TIME_S).format('YYYY-MM-DD HH:mm:ss')} ~ ${moment(record.CTASK_STAND_TIME_E).format('YYYY-MM-DD HH:mm:ss')}`}</div>
                //     }
                // },
                // {
                //     title: '点检时间',
                //     dataIndex: 'CINSPECTION_TIME',
                //     key: 'CINSPECTION_TIME',
                //     align: 'center',
                //     render: (text) => {
                //         return <div>{moment(text).format('YYYY-MM-DD HH:mm:ss')}</div>
                //     }
                // },
                // {
                //     title: '点检结果',
                //     dataIndex: 'CRESULT',
                //     fixed: 'right',
                //     key: 'CRESULT',
                //     align: 'center',
                //     render: (text,record) => {
                //         return <div style={{color: text == 'NG'?'red':''}}>{text}</div>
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
                    this.GetWork()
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
                    this.GetWork()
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
                    this.GetWork()
                    this.GetData()
                };
            })
        }
        
        
    }

    //获取模板
    // GetTemplateByWc = () => {
    //     equipcheckdata.GetTemplateByWc(this.state.workshop).then(res => {
    //         if(res == undefined) return
    //         console.log(res);
    //         if(res.Success) {
    //             this.setState({modalList: res.data})
    //         }
    //     })
    // }


    //获取车间选项
    GetWork() {

        equipcheckdata.GetWcData().then(res => {
            if(res == undefined) return
            if(res.Success) {
                console.log('车间',res);
                this.setState({optionList: res.data})
                // this.GetTemplateByWc()
            }else {

            }
        })
    }

    //获取记录
    GetData = () => {
        let json = {
            "ProcessName": this.state.process,
            "WCName": this.state.equip,
            "StartTime": this.state.startTime,
            "EndTime": this.state.endTime,
            "PageIndex": this.state.current,
            "PageSize": this.state.length,
            "Condition": "",
            "Parent_Wc_No":this.state.workshop
        }
        this.setState({spinning:true})
        equipcheckdata.GetLog(json).then(res => {
            this.setState({spinning:false})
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
    GetRecordData = (id) => {
        equipcheckdata.GetLogDINFO({HID:id}).then(res => {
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
        this.setState({startTime: moment(value).format('YYYY-MM-DD HH:mm:ss'),current: 1},() => {
            this.GetData()
        })
    }
    //确定选择的结束时间
    onOK1 = (value) => {
        this.setState({endTime: moment(value).format('YYYY-MM-DD HH:mm:ss'),current:1},() => {
            this.GetData()
        })
    }

    //选择车间回调函数
    ChangeSelect = (e)=>{
        console.log('workshop',e);
        this.setState({workshop: e,current: 1},()=>{
            this.GetData()
            // this.GetTemplateByWc()


        })
    }
    //车间下拉框可搜索时输入的内容
    SelectSearch = (e) => {
        console.log('selectsearch',e);
    } 

    ChangeModal = (e) => {
        console.log(e);
        if(e == undefined || e == null || e == '') {
            e=0
        }
        this.setState({process: e},()=>{
           
            this.GetData()
        })
    }
    ChangeModalSearch = () => {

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
        this.setState({equip: barcode,current: 1},()=>{
            this.GetData()
        })
    }

    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetData()
        })
    }
    //点击行
    rowClick = (e,record) => {
        this.setState({modal: true},() => {
            this.GetRecordData(record.CID)
        })
    }

    //关闭弹窗
    onClose = () => {
        this.setState({modal: false})
    }
    //查询
    confirm = () =>{

    }

    render() {
        const expandable = {
            expandedRowRender: (record, index, indent, expanded) => {
                console.log(record,index);
              return (
                <div style={{ margin: 0, width: '80%' }}>
                    <span>
                        {
                            record.FileLists.length > 0 && record.FileLists.map((item,index) => {
                                return<Image
                                    style={{ padding: 3 }}
                                    key={index}
                                    width={80}
                                    height={80}
                                    src={item.CIMAGE_CONTENT}
                                />
                            })
                            
                        }
                    </span>
                </div>
              )
            },
            rowExpandable: (record) => {
                return true;
            },
            columnWidth: 32,
            expandIconColumnIndex: 2
        }
        return (
            <div id="page" style={{height: '100vh',fontSize: 16}}>
                <div id="hd" style={{height: '25vh'}}>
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
                            // disabledDate={(startValue) => this.disabledStartDate(startValue)}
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
                            // disabledDate={(endValue) => this.disabledEndDate(endValue)}
                            value={moment(this.state.endTime, dateFormat)}
                            format={dateFormat}
                            allowClear={false}
                        />
                    </div>
                    <div style={{paddingTop: '2vh'}}>
                        <span > 设备：</span>
                        <span>
                            <Select
                                allowClear
                                showSearch
                                optionFilterProp="children"
                                style={{width: '87%'}}
                                onChange={e=>this.ChangeSelect(e)}
                                filterOption={(input, option) =>{
                                    console.log(option.children.includes(input));
                                        return option.children.includes(input)
                                    }  
                                }
                                onSearch={this.SelectSearch}
                            >
                                {
                                    this.state.optionList.length > 0 && this.state.optionList.map((item,index) => {
                                        return <Select.Option key={index} value={item.Name} >{item.Name}</Select.Option>
                                    })
                                }
                            </Select>
                        </span>
                    </div>
                    {/* <div style={{paddingTop: '3vh'}}>
                        <span >模板：</span>
                        <Select
                            allowClear
                            showSearch
                            optionFilterProp="children"
                            style={{width: '80%'}}
                            onFocus={()=>this.FocusWC}
                            onChange={e=>this.ChangeModal(e)}
                            filterOption={(input, option) =>{
                                console.log(option.children.includes(input));
                                    return option.children.includes(input)
                                }  
                            }
                            onSearch={this.ChangeModalSearch}
                        >
                            {
                                this.state.modalList.length > 0 && this.state.modalList.map((ele,index) => {
                                    return  <Option key={index} value={ele.CTEMP_NO}>{`${ele.CTEMP_NAME}`}</Option>
                                })
                            }
                        </Select>
                    </div> */}
                    <div style={{paddingTop: '2vh'}}>
                        <span >搜索：</span>
                        <span>
                            <Input
                                // disabled
                                style={{ width: "87%", fontSize: 17 }}
                                value={this.state.equip}
                                ref={ref => this.EquipCodeInput = ref}
                                placeholder="流程卡，产品型号"
                                onPressEnter={(e) => { 
                                    this.setState({current:1},
                                    ()=>{
                                        this.GetData()
                                    })  
                                }}
                                onChange={(e => {this.setState({equip: e.target.value})})}
                                allowClear
                                id={'EquipCodeInput'}
                                suffix={<img src={scanurl} width="25" height="25"
                                    onClick={() => { this.onscan() }} />}
                            />
                        </span>
                    </div>
                    <div style={{paddingTop: '2vh'}}>
                        <Button type='primary' block onClick={this.confirm}>
                            查询
                        </Button>
                    </div>
                    
                </div>
                <div id="bd" style={{height: '60vh'}}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y: '55vh'}}
                        bordered
                        onRow={record => {
                            return {
                                onClick: event => {this.rowClick(event,record)}
                            }
                        }}
                    />
                </div>
                <div style={{height: '3vh',position:'fixed',bottom: '2vh',width: '100%'}}>
                    <Pagination
                        // style={{position:'relative',top: '50%'}}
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
                        {...expandable}
                    />
                </Modal>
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


const CodeRecordCom = createForm()(CodeRecord);

export default connect( (arg) => {
    return { ...arg };
})(CodeRecordCom);