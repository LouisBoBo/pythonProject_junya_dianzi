import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Spin,Select } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as Api from './Api';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
var key = null
window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        window.callback.UpLoadBarCodeText(barcode);
    }
};
class InspectionRecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: '',  //工序
            WorkOrder:'',
            itemNo:'',
            cstatus:'-1', //状态
            cresult:'-1',
            classes:'',//班次
            modalList: [],
            lotNo:'',//流程卡
            current: 1, //当前页
            length: 10, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            data1:[], //弹窗表格数据
            columns:[
                {
                    title: '产品型号',
                    dataIndex: 'CITEM_NO',
                    key: 'CITEM_NO',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CITEM_NO
                        }</span>
                        )
                    }
                },
                {
                    title: '工单编号',
                    dataIndex: 'CSCAN_BARCODE',
                    key: 'CSCAN_BARCODE',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CSCAN_BARCODE
                        }</span>
                        )
                    }
                },

                {
                    title: '检验类型',
                    dataIndex: 'CINSPECT_TYPE',
                    key: 'CINSPECT_TYPE',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CINSPECT_TYPE == '1' ? '首件' : (record.CINSPECT_TYPE == '2' ? '复测' : (record.CINSPECT_TYPE == '3' ? '批量' : (record.CINSPECT_TYPE == '4' ? '工艺试验' : '类型分析')))
                        }</span>
                        )
                    }
                },
                {
                    title: '工序',
                    dataIndex: 'CPROCESS_NAME',
                    key: 'CPROCESS_NAME',
                    width:100,
                    align: 'center',
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CPROCESS_NAME
                        }</span>
                        )
                    }
                },
                {
                    title: '检验模板',
                    dataIndex: 'CTEMPLATE_NAME',
                    key: 'CTEMPLATE_NAME',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CTEMPLATE_NAME
                        }</span>
                        )
                    }
                },
               
               
                {
                    title: '客户代码',
                    dataIndex: 'CUSTOMER_CODE',
                    key: 'CUSTOMER_CODE',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CUSTOMER_CODE
                        }</span>
                        )
                    }
                },
                {
                    title: '状态',
                    dataIndex: 'CSTATUS',
                    key: 'CSTATUS',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                          record.CSTATUS == 0 ? '待接收' :(record.CSTATUS == 1 ? '待检验' :'已检验')
                        }</span>
                        )
                    }
                },
                {
                    title: '检验时间',
                    dataIndex: 'CINSPECT_TIME',
                    key: 'CINSPECT_TIME',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CINSPECT_TIME
                        }</span>
                        )
                    }
                },
                {
                    title: '检验人',
                    dataIndex: 'CINSPECT_USER_NAME',
                    key: 'CINSPECT_USER_NAME',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CINSPECT_USER_NAME
                        }</span>
                        )
                    }
                },
                {
                    title: '检验结果',
                    dataIndex: 'CRESULT',
                    key: 'CRESULT',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : ''}}>{
                        record.CRESULT == '1' ? '合格' : (record.CRESULT == '2' ? '不合格' : '')
                        }</span>
                        )
                    }
                },
                {
                    title: '操作',
                    align: 'left',
                    fixed:'right',
                    width:80,
                    render: (text,record) => {
                        return (
                                <div style={{textAlign: 'left'}}>
                                    <Button type={'primary'}  onClick={(e)=>{this.details(record)}}>详情</Button>
                                </div>
                        )
                    }
                }
            ],
            columns1:[
                {
                    title: '排序',
                    dataIndex: 'CSEQ',
                    key: 'CSEQ',
                    align: 'center',
                    width:80,
                },
                {
                    title: '项目名称',
                    dataIndex: 'CTEMPLATE_ITEM_NAME',
                    key: 'CTEMPLATE_ITEM_NAME',
                    align: 'center',
                    width:100,
                },
                {
                    title: '取样位置',
                    dataIndex: 'CPOSITION',
                    key: 'CPOSITION',
                    align: 'center',
                    width:100,
                },
                {
                    title: '送检要求',
                    dataIndex: 'CSUBMIT_REQUEST',
                    key: 'CSUBMIT_REQUEST',
                    align: 'center',
                    width:100,
                },
                {
                    title: '录入值',
                    dataIndex: 'CINPUT_VALUE',
                    key: 'CINPUT_VALUE',
                    align: 'center',
                    width:100,
                },
                {
                    title: '判断结果',
                    dataIndex: 'CRESULT',
                    key: 'CRESULT',
                    align: 'center',
                    width:100,
                    render:(text,record) => {
                        return (
                       <span style={{color:record.CRESULT == '2' ? 'red' : 'green'}}>{
                        record.CRESULT == '1' ? '合格' : (record.CRESULT == '2' ? '不合格' : (record.CRESULT == '1' ? '合格' : '' ))
                        }</span>
                        )
                    }
                },
            ],
            loading:false,
            modal:false,
        }
    }

    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetProcessList()
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().format('YYYY-MM-DD 08:00:00'),endTime:moment().format('YYYY-MM-DD 20:00:00')},()=>{
              
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
               
              
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
              
            })
        }
        if(process.env.NODE_ENV == 'development'){
            this.GetProcessList()
            this.GetData()
        }
        
    }

    //获取工序
    GetProcessList = () => {
        Api.GetProcessList(this.state.process).then(res => {
            if(res == undefined) return
             console.log(res,'res')
            if(res.Success) {
                this.setState({modalList: res.data})
            }
        })
    }

    // 详情
    details=(e)=>{
        
        Api.GetInspectItem(e.CID).then(res=>{
            if (res.Success) {
                this.setState({
                   modal:true,
                   data1:res.data
                })
            }
        })

    }

    //获取记录
    GetData = () => {
        this.setState({
            loading:true,
            current: 1, //当前页
            length: 10, // 每页条数
            total: 0,//总条数
        },()=>{
            Api.GetAll(
                this.state.WorkOrder,
                this.state.cresult,
                this.state.cstatus,
                this.state.itemNo,
                this.state.process,
                this.state.startTime,
                this.state.endTime,
                this.state.current,
                this.state.length,
            ).then(res => {
                if(res == undefined) return
                if(res.Success) {
                    this.setState({data: res.data,total:res.total})
                }else{
                    message.error(res.msg)
                }
            }).finally(()=>{
                this.setState({
                    loading:false
                })
            })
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



    //选择回调函数
    ChangeSelect = (e)=>{
        if (!e) {
            e = '-1'
        }
        this.setState({cresult: e,current: 1},()=>{
            this.GetData()
            
        })
    }
    ChangeStatus=(e)=>{
        if (!e) {
            e = '-1'
        }
        this.setState({cstatus: e,current: 1},()=>{
            this.GetData()
            
        })
    }



    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if (index === '1') {
            key = '1'
        }else if (index === '2') {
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
    //关闭弹窗
    onClose = () => {
        this.setState({modal: false})
    }

    //接收扫描条码数据
    UpLoadBarCodeText = (barcode) => {
        if (key === '1') {
            this.setState({WorkOrder: barcode,current: 1},()=>{
                this.GetData()
            })
        }else if (key === '2') {
            this.setState({itemNo: barcode,current: 1},()=>{
                this.GetData()
            })
        }
       
    }


    ChangeModal = (e) => {
        if(e == undefined || e == null || e == '') {
            e=''
        }
        this.setState({process: e},()=>{
            this.GetData()
        })
    }
    ChangeModalSearch = (e) => {
        this.setState({
            process:e
        },()=>{
            this.GetProcessList()
        })
    }

    render() {
        return (
            <div style={{fontSize: 17,padding:5}}>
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


                <div style={{paddingTop: 5}}>
                    <div style={{display: 'flex', alignItems: 'center'}}>
                        <span style={{width: 100, minWidth: 100, display: 'inline-block'}}>工单编号：</span>
                        <Input 
                            placeholder="请输入或扫描工单编号"
                            size="middle" 
                            value={this.state.WorkOrder}
                            style={{width:"100%"}}
                            onChange={(e)=> this.setState({
                                WorkOrder:e.target.value
                            })}
                            suffix={<img src={scanurl} width="25" height="25"
                            onClick={() => { this.onscan('1') }} />}
                        ></Input>
                    </div>
                </div>

                <div style={{paddingTop: 5}}>
                    <div style={{display: 'flex', alignItems: 'center'}}>
                        <span style={{width: 100, minWidth: 100, display: 'inline-block'}}>产品型号：</span>
                        <Input
                            value={this.state.itemNo}
                            style={{width:"100%"}}
                            ref={ref => this.itemNoInput = ref}
                            placeholder="请输入或扫描产品型号"
                            onPressEnter={(e) => { 
                                this.setState({current:1},
                                ()=>{
                                    this.GetData()
                                })  
                            }}
                            onChange={(e => {this.setState({itemNo: e.target.value})})}
                            allowClear
                            id={'itemNoInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan('2') }} />}
                        />
                    </div>
                </div>


                <div style={{paddingTop: 5}}>
                    <div style={{display: 'flex', alignItems: 'center'}}>
                        <span style={{width: 100, minWidth: 100, display: 'inline-block'}}>状态：</span>
                        <Select
                            allowClear
                            showSearch
                            optionFilterProp="children"
                            style={{width:"100%"}}
                            onChange={e=>this.ChangeStatus(e)}
                            value={this.state.cstatus}
                            filterOption={(input, option) =>{
                                    return option.children.includes(input)
                                }  
                            }
                        >
                            <Select.Option key={1} value='-1' >全部</Select.Option>
                            <Select.Option key={2} value='0'>待接收</Select.Option>
                            <Select.Option key={3} value='1'>待检验</Select.Option>
                            <Select.Option key={4} value='2'>已检验</Select.Option>

                        </Select>
                    </div>
                </div>
           

                <div style={{paddingTop: 5}}>
                    <div style={{display: 'flex', alignItems: 'center'}}>
                        <span style={{width: 100, minWidth: 100, display: 'inline-block'}}>工序：</span>
                        <Select
                            allowClear
                            showSearch
                            optionFilterProp="children"
                            style={{width: '100%'}}
                            onChange={e=>this.ChangeModal(e)}
                            filterOption={(input, option) =>{
                                    return option.children.includes(input)
                                }  
                            }
                            onSearch={this.ChangeModalSearch}
                        >
                            {
                                this.state.modalList.length > 0 && this.state.modalList.map((ele,index) => {
                                    return  <Option key={ele.CPROCESS_ID} value={ele.CPROCESS_ID}>{ele.CPROCESS_NAME}</Option>
                                })
                            }
                        </Select>
                    </div>
                </div>



                <div style={{paddingTop: 5}}>
                    <div style={{display: 'flex', alignItems: 'center'}}>
                        <span style={{width: 100, minWidth: 100, display: 'inline-block'}}>检验结果：</span>
                        <Select
                            allowClear
                            showSearch
                            optionFilterProp="children"
                            style={{width: '100%'}}
                            onChange={e=>this.ChangeSelect(e)}
                            value={this.state.cresult}
                            filterOption={(input, option) =>{
                                    return option.children.includes(input)
                                }  
                            }
                        >
                            <Select.Option key={1} value='-1' >全部</Select.Option>
                            <Select.Option key={2} value='1'>合格</Select.Option>
                            <Select.Option key={3} value='2'>不合格</Select.Option>

                        </Select>
                    </div>
                </div>

                    <div  style={{height:'30vh',paddingBottom:50}}>
                        <Table
                            columns={this.state.columns}
                            dataSource={this.state.data}
                            size='small'
                            pagination={false}
                            style={{paddingBottom:50}}
                            scroll={{x: 1500,y: 500}}
                            bordered
                            />
                    </div>
                    <div 
                        style={{position: 'absolute',
                        top: '40%', 
                        left: '42%'}}
                    >
                        <Spin spinning={this.state.loading} tip="加载中,请稍后..." />
                   </div>


                <div style={{ position: "fixed", bottom: "0px", width: "100%",height:'50px',zIndex: 999}}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total / 10)}
                        onChange={this.ChangePage}
                        pageSize={this.state.length}
                        current={this.state.current}
                        locale={{
                            prevText: (<span className="arrow-align" ><Icon type="left"/>上一页</span>),
                            nextText: (<span className="arrow-align" ><Icon type="right"/>下一页</span>),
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



const InspectionRecordCom = createForm()(InspectionRecord);

export default connect( (arg) => {
    return { ...arg };
})(InspectionRecordCom);