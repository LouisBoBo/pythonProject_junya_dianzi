import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as PhyInputdata from '../../../services/PhyInput';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
};
class PhyInput extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: 0,  //工序
            selectList:[],//工序选项
            testid:0,//测试项目
            testList:[],//测试项目下拉框选项
            spinning:false,
            itemno:'',//产品型号
            lot:'',//流程卡号
            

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
                                <div style={{textAlign: 'left'}}>送检工序：<span style={{color:'#669999'}}>{record.CPROCESS_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>工单编号：<span style={{color:'#669999'}}>{record.CSCAN_BARCODE}</span></div>
                                <div style={{textAlign: 'left'}}>流程卡号：<span style={{color:'#669999'}}>{record.CMO_LOT}</span></div>
                                <div style={{textAlign: 'left'}}>产品型号：<span style={{color:'#669999'}}>{record.CITEM_NO}</span></div>
                                <div style={{textAlign: 'left'}}>客户代码：<span style={{color:'#669999'}}>{record.CUSTOMER_CODE}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title: '送检信息',
                    dataIndex: 'CSCAN_BARCODE',
                    key: 'CSCAN_BARCODE',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                {/* <div style={{textAlign: 'left'}}>测试项目：<span style={{color:'#669999'}}>{record.CTEST_ITEM_NAME}</span></div> */}
                                <div style={{textAlign: 'left'}}>送检人：<span style={{color:'#669999'}}>{record.CSUBMIT_USER_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>送检时间：<span style={{color:'#669999'}}>{moment(record.CSUBMIT_TIME).format(dateFormat)}</span></div>
                                <div style={{textAlign: 'left'}}>送检数量：<span style={{color:'#669999'}}>{record.CSUBMIT_QTY}</span></div>
                                {/* <div style={{textAlign: 'left'}}>取样位置：<span style={{color:'#669999'}}>{record.CPOSITION}</span> </div> */}
                                <div style={{textAlign: 'left'}}>送检备注：<span style={{color:'#669999'}}>{record.CSUBMIT_REMARK}</span> </div>
                            </div>
                        )
                    }
                },
                {
                    title: '操作',
                    dataIndex: 'CTEST_ITEM_NAME',
                    key: 'CTEST_ITEM_NAME',
                    align: 'left',
                    width:'15%',
                    render: (text,record) => {
                        return (
                                <div style={{textAlign: 'left'}}>
                                    <Button type={'primary'}  onClick={(e)=>{this.update(record)}}>录入</Button>
                                </div>
                        )
                    }
                }
            ]
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().format('YYYY-MM-DD 08:00:00'),endTime:moment().format('YYYY-MM-DD 20:00:00')},()=>{
                this.GetProcess()
                this.GetData()
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
                this.GetProcess()
                this.GetData()
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
                this.GetProcess()
                this.GetData()
            })
        }
        
    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/PhyInput/Record");
    }

    //刷新数据
    Refresh() {
        this.setState({ 
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: 0,  //工序
            selectList:[],//工序选项
            testid:0,//测试项目
            testList:[],//测试项目下拉框选项
            spinning:false,
            itemno:'',//产品型号
            lot:'',//流程卡号
            

            current: 1, //当前页
            length: 20, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
        })
    }

    //获取测试项目
    GetTestItemByProcess = () => {
        PhyInputdata.GetTestItemByProcess(this.state.process,'').then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({testList: res.data})
            }
        })
    }

    //获取工序
    GetProcess = () => {
        PhyInputdata.GetSubmissionProcess().then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                if(res.data.length == 1){
                    this.setState({selectList: res.data},()=>{
                        this.GetData()
                    })
                } else {
                    this.setState({selectList: res.data,process:0},()=>{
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
        PhyInputdata.GetSubmission(
            this.state.process,
            this.state.lot,
            this.state.itemno,
            this.state.testid,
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

    //选择测试项目
    ChangeModal = (e) => {
        if(e == undefined || e == null || e == ''){
            e == 0
        }
        this.setState({testid: e},()=>{
            this.GetData()
        })
    }


    //选择工序
    ChangeSelect = (e) => {
        if(e == undefined || e == null || e== ''){
            e == 0
        }
        this.setState({process: e},()=>{
            this.GetTestItemByProcess()
            this.GetData()
        })
    }

    //工序下拉框搜索输入
    ChangeSearch = (e) => {
        console.log(e);
    }

    //退回修改
    update = (record) => {
        localStorage.setItem('phyid',record.CID)
        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/PhyInput/PhyInput');
            } else {
                this.goToSecondPage("修改明细", "/App/PhyInput/PhyInput");
            }
        }
        catch (exception) {
            Toast.info(exception.toString());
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
                    <span >送检工序：</span>
                    <Select
                        allowClear
                        showSearch
                        optionFilterProp="children"
                        style={{width: '75%'}}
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
                                return  <Option key={index} value={ele.CID}>{ele.CPROCESS_NAME}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >测试项目：</span>
                    <Select
                        allowClear
                        showSearch
                        optionFilterProp="children"
                        style={{width: '75%'}}
                        onChange={e=>this.ChangeModal(e)}
                    >
                        {
                            this.state.testList.length > 0 && this.state.testList.map((item,index) => {
                                return <Option key={index}  value={item.CID}>{item.CITEM_NAME}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >流程卡号：</span>
                    <span>
                        <Search placeholder="流程卡号"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({lot: e.target.value})})}
                            allowClear
                            style={{width:'75%'}}
                            enterButton
                        />
                    </span>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >产品型号：</span>
                    <span>
                        <Search placeholder="产品型号"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({itemno: e.target.value})})}
                            allowClear
                            style={{width:'75%'}}
                            enterButton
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



const PhyInputCom = createForm()(PhyInput);

export default connect( (arg) => {
    return { ...arg };
})(PhyInputCom);