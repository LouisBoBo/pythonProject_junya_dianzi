import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as Inspectiondata from '../../../services/Inspection';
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
class InspectionRecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: '',  //工序
            equip: '', //搜索
            selectList:[],//工序选项
            equipList:[],//设备选项
            templateid:'',//模板
            modeList:[],//模板下拉框选项
            spinning:false,

            modal: false, //详情弹窗
            data1: [], //弹窗表格数据
            columns1: [
                {
                    title: '基础信息',
                    dataIndex: 'CTEMPLATE_ITEM_NAME',
                    key: 'CTEMPLATE_ITEM_NAME',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                
                                <div style={{textAlign: 'left'}}>标准值下限：<span style={{color:'#669999'}}>{record.CSTANDARD_MIN_VALUE}</span></div>
                                <div style={{textAlign: 'left'}}>标准值上限：<span style={{color:'#669999'}}>{record.CSTANDARD_MAX_VALUE}</span></div>
                                <div style={{textAlign: 'left'}}>预警值上限：<span style={{color:'#669999'}}>{record.CALARM_MAX_VALUE}</span></div>
                                <div style={{textAlign: 'left'}}>预警值下限：<span style={{color:'#669999'}}>{record.CALARM_MIN_VALUE}</span></div>
                                
                            </div>
                        )
                    }
                },
                {
                    title: '录入结果',
                    dataIndex: 'CRESULT',
                    key: 'CRESULT',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>项目名称：<span style={{color:'#669999'}}>{record.CTEMPLATE_ITEM_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>单位：<span style={{color:'#669999'}}>{record.CUNIT}</span></div>
                                <div style={{textAlign: 'left'}}>标准值：<span style={{color:'#669999'}}>{record.CSTANDARD_VALUE}</span></div>
                                <div style={{textAlign: 'left'}}>录入值： {
                                        record.CINPUT_VALUE.split(';').length>1?
                                        <span style={{color:'#3399CC'}} onClick={(e)=>{this.rowClick1(record.CINPUT_VALUE)}}>详情</span>
                                        :
                                        <span style={{color:'#669999'}}>
                                        {record.CINPUT_VALUE}
                                        </span>
                                    }</div>
                                {/* <div style={{textAlign: 'left'}}>检验结果：<span style={{color:record.CRESULT == 0?'red':'green'}}>{record.CRESULT == 0?'不合格':'合格'}</span></div> */}
                                {/* <div style={{textAlign: 'left'}}>录入结果：{
                                    record.CTEMPLATE_ITEM_NAME.includes('不良数')
                                    ? record.CINPUT_VALUE != null && record.CINPUT_VALUE != undefined && record.CINPUT_VALUE != 0&& record.CINPUT_VALUE != '无'
                                        ?<span style={{color:'red'}}>不合格</span>
                                        :<span style={{color:'green'}}>合格</span>
                                    :text == 0?<span style={{color:'red'}}>不合格</span>:<span style={{color:'green'}}>合格</span>
                                    
                                }</div> */}
                            </div>
                        )
                    }
                },
            ],

            modal1: false, //详情弹窗
            data3: [], //弹窗表格数据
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
                                <div style={{textAlign: 'left'}}>工序：<span style={{color:'#669999'}}>{record.CPROCESS_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>班次：<span style={{color:'#669999'}}>{record.CSHIFT}</span></div>
                                <div style={{textAlign: 'left'}}>客户代码：<span style={{color:'#669999'}}>{record.CUST_CODE}</span></div>
                                <div style={{textAlign: 'left'}}>产品型号：<span style={{color:'#669999'}}>{record.CITEM_NO}</span></div>
                                <div style={{textAlign: 'left'}}>工单：<span style={{color:'#669999'}}>{record.CSCAN_BARCODE}</span></div>
                                <div style={{textAlign: 'left'}}>流程卡号：<span style={{color:'#669999'}}>{record.CMO_LOT}</span></div>
                                <div style={{textAlign: 'left'}}>备注：<span style={{color:'#669999'}}>{record.CREMARK}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title: '检验信息',
                    dataIndex: 'CSCAN_BARCODE',
                    key: 'CSCAN_BARCODE',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>检验数：<span style={{color:'#669999'}}>{record.CINSPECT_QTY}</span></div>
                                <div style={{textAlign: 'left'}}>检验员：<span style={{color:'#669999'}}>{record.CDISPLAY_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>检验时间：<span style={{color:'#669999'}}>{moment(record.CINSPECT_TIME).format(dateFormat)}</span></div>
                                <div style={{textAlign: 'left'}}>检验结果：<span style={{color:record.CRESULT == 2?'red':'green'}}>{record.CRESULT == 2?'不合格':'合格'}</span></div>
                                <div style={{textAlign: 'left'}}>处理状态：
                                    {
                                        record.CSTATUS == 1
                                        ?<span>待审核</span>
                                        :record.CSTATUS == 2
                                        ?<span style={{color:'green'}}>通过</span>
                                        :<span style={{color:'red'}}>退回</span>
                                    }
                                </div>
                                <div style={{textAlign: 'left'}}>检验详情：<span style={{color:'#3399CC'}} onClick={(e)=>{this.rowClick(record)}}>详情</span></div>
                                {
                                    record.CSTATUS != 2
                                    ?<div style={{textAlign: 'left'}}><Button type={'primary'} onClick={(e)=>{this.update(record)}}>修改</Button></div>
                                    :''
                                }
                            </div>
                        )
                    }
                },
            ],
            columns2: [
                {
                    title: '',
                    dataIndex: 'idx1',
                    key: 'idx1',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div style={{'lineHeight':'1.5',color:'#669999',height:'22px'}}>
                               {text}
                            </div>
                        )
                    }
                },
                {
                    title: '',
                    dataIndex: 'idx2',
                    key: 'idx2',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div style={{'lineHeight':'1.5',color:'#669999',height:'22px'}}>
                                {text}
                            </div>
                        )
                    }
                },
            ],
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().format('YYYY-MM-DD 08:00:00'),endTime:moment().format('YYYY-MM-DD 20:00:00')},()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetTemplateByProcess1()
                    this.GetData()
                };
                // this.GetTemplateByProcess1()
                // this.GetData()
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetTemplateByProcess1()
                    this.GetData()
                };
                // this.GetTemplateByProcess1()
                // this.GetData()
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetTemplateByProcess1()
                    this.GetData()
                };
                // this.GetTemplateByProcess1()
                // this.GetData()
            })
        }
        
    }

    //获取模板
    GetTemplateByProcess1 = () => {
        Inspectiondata.GetTemplateByProcess1().then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({modeList: res.data})
            }
        })
    }

    //获取工序
    GetProcess = () => {
        Inspectiondata.GetProcessList1(this.state.templateid).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                if(res.data.length == 1){
                    this.setState({process:res.data[0].CPROCESS_NAME,selectList: res.data},()=>{
                        this.GetData()
                    })
                } else {
                    this.setState({selectList: res.data,process:''},()=>{
                        console.log(this.state.process);
                        this.GetData()
                    })
                }
                
            }
        })
    }

    //获取记录
    GetData = () => {
        this.setState({spinning:true})
        Inspectiondata.GetLogData(
            this.state.equip,
            this.state.process,
            this.state.startTime,
            this.state.endTime,
            this.state.current,
            this.state.length,
        ).then(res => {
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
    GetRecordData = (CHid) => {
        Inspectiondata.GetInspectItem(CHid).then(res => {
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
    rowClick = (record) => {     
        this.setState({modal: true},() => {
            this.GetRecordData(record.CID)
        })
    }
     //点击行
     rowClick1 = (record) => {  
        let obj={

        }
        let data=[]
        record.split(';').forEach((item,index)=>{
            if(  index % 2 != 0){
                obj.idx2=item
                data.push(obj)
                obj={}
            }else{
                obj.idx1=item
            }
            if(index==record.split(';').length-1&& index % 2 == 0){
                data.push(obj)
            }
        })
        console.log(data);
        this.setState({modal1: true,data3: data},() => {
            // this.GetRecordData(record.CID)
        })
    }
    //关闭弹窗
    onClose = () => {
        this.setState({modal: false})
    }
    //关闭弹窗
    onClose1 = () => {
        this.setState({modal1: false})
    }
    //选择模板
    ChangeModal = (e) => {
        if(e == undefined || e == null){
            e == 0
        }
        console.log(e);
        this.setState({templateid: e},()=>{
            this.GetProcess()
        })
    }


    //选择工序
    ChangeSelect = (e) => {
        if(e == undefined || e == null){
            e == ''
        }
        console.log(e);
        this.setState({process: e},()=>{
            this.GetData()
        })
    }
    //工序下拉框搜索输入
    ChangeSearch = (e) => {
        console.log(e);
    }

    //选择设备
    // ChangeSelect = (e) => {
    //     console.log(e);
    //     this.setState({equip: e},()=>{
    //         this.GetData()
    //     })
    // }
    //设备下拉框搜索输入
    ChangeEquipSearch = () => {

    }

    //退回修改
    update = (record) => {
        console.log(record);
        localStorage.setItem('updateid',JSON.stringify(
            {
                "CID":record.CID,
                "remark": record.remark,
                "CUSER_CREATED":record.CUSER_CREATED,
            }
        ))
        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/Inspection/Update');
            } else {
                this.goToThirdPage("修改明细", "/App/Inspection/Update");
            }
        }
        catch (exception) {
            Toast.info(exception.toString());
        }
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
        this.setState({equip: barcode},()=>{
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
                    <span >模板：</span>
                    <Select
                        allowClear
                        showSearch
                        optionFilterProp="children"
                        style={{width: '80%'}}
                        onChange={e=>this.ChangeModal(e)}
                    >
                        {
                            this.state.modeList.length > 0 && this.state.modeList.map((item,index) => {
                                return <Option key={index}  value={`${item.CTEMPLATE_ID}`}>{`${item.CTEMPLATE_NAME}`}</Option>
                            })
                        }
                    </Select>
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
                                return  <Option key={index} value={ele.CPROCESS_NAME}>{ele.CPROCESS_NAME}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >搜索：</span>
                    <span>
                        {/* <Search placeholder="工单或产品或型号"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({equip: e.target.value})})}
                            allowClear
                            style={{width:'80%'}}
                            enterButton
                        /> */}
                        <Input
                            // disabled
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.equip}
                            ref={ref => this.EquipCodeInput = ref}
                            placeholder="请输入或扫描工单或产品或型号"
                            onBlur={(e) => { this.GetData() }}
                            onPressEnter={(e) => { this.GetData() }}
                            onChange={(e => {this.setState({equip: e.target.value})})}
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
                        // onRow={record => {
                        //     return {
                        //         onClick: event => {this.rowClick(event,record)}
                        //     }
                        // }}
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
                <Modal
                    popup
                    visible={this.state.modal1}
                    showCloseButton={true}
                    onClose={this.onClose1}
                    className='CSSMODAL'
                    closable
                    title={'录入结果详情'}
                    animationType="slide-up"
                >
                
                   <Table
                        columns={this.state.columns2}
                        dataSource={this.state.data3}
                        size='small'
                        style={{height: 400}}
                        pagination={false}
                        scroll={{y:400}}
                        bordered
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



const InspectionRecordCom = createForm()(InspectionRecord);

export default connect( (arg) => {
    return { ...arg };
})(InspectionRecordCom);