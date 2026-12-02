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
class InspectionList extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: 0,  //工序索引
            processid:0,     //工序CPROCESS_ID
            shift:'',    //班次
            processList:[],//工序选项
            shiftList:[],//班次选项

            testid:0,//测试项目
            testList:[],//测试项目下拉框选项
            spinning:false,

            orderNo:'',//工单编号
            itemNo:'',//产品型号
            lot:'',//流程卡号
            

            current: 1, //当前页
            length: 20, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '序号',
                    dataIndex: 'NUM',
                    key: 'NUM',
                    align: 'center',
                    width:'80',
                },
                {
                    title: '工序',
                    dataIndex: 'CPROCESS_NAME',
                    key: 'CPROCESS_NAME',
                    align: 'center',
                    width:'80',
                },
                {
                    title: '流程卡号',
                    dataIndex: 'CMO_LOT',
                    key: 'CMO_LOT',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '产品型号',
                    dataIndex: 'CITEM_NO',
                    key: 'CITEM_NO',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '客户代码',
                    dataIndex: 'CUSTOMER_CODE',
                    key: 'CUSTOMER_CODE',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '项目名称',
                    dataIndex: 'CTEMPLATE_ITEM_NAME',
                    key: 'CTEMPLATE_ITEM_NAME',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '上限',
                    dataIndex: 'CSTANDARD_MIN_VALUE',
                    key: 'CSTANDARD_MIN_VALUE',
                    align: 'center',
                    width:'80',
                },
                {
                    title: '下限',
                    dataIndex: 'CSTANDARD_MAX_VALUE',
                    key: 'CSTANDARD_MAX_VALUE',
                    align: 'center',
                    width:'80',
                },
                {
                    title: '送检要求',
                    dataIndex: 'CTEMPLATE_ITEM_DESC',
                    key: 'CTEMPLATE_ITEM_DESC',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '检验单号',
                    dataIndex: 'CINSPECT_CODE',
                    key: 'CINSPECT_CODE',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '检验类型',
                    dataIndex: 'CINSPECT_TYPE',
                    key: 'CINSPECT_TYPE',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '工单编号',
                    dataIndex: 'CSCAN_BARCODE',
                    key: 'CSCAN_BARCODE',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '送检数量',
                    dataIndex: 'CSUBMIT_QTY',
                    key: 'CSUBMIT_QTY',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '单位',
                    dataIndex: 'CUNIT',
                    key: 'CUNIT',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '送检时间',
                    dataIndex: 'CSUBMIT_TIME',
                    key: 'CSUBMIT_TIME',
                    align: 'center',
                    width:'300',
                },
                {
                    title: '送检人',
                    dataIndex: 'CSUBMIT_USER_NAME',
                    key: 'CSUBMIT_USER_NAME',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '送检备注',
                    dataIndex: 'CSUBMIT_REMARK',
                    key: 'CSUBMIT_REMARK',
                    align: 'center',
                    width:'140',
                },
                {
                    title: '操作',
                    dataIndex: 'CTEST_ITEM_NAME',
                    key: 'CTEST_ITEM_NAME',
                    align: 'center',
                    width:'40',
                    fixed: 'right',
                    render: (text,record) => {
                        return (
                                <div style={{textAlign: 'center'}} align='center'>
                                    <Button type={'primary'}  onClick={(e)=>{this.update(record)}} align='center' >检验</Button>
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
                this.GetProcessList("",20)
                this.GetData()
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
                this.GetProcessList()
                this.GetData()
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
                this.GetProcessList()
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
            process: 0,  //工序索引
            processid: 0,  //工序CPROCESS_ID
            shift:'',

            selectList:[],//工序选项
            testid:0,//测试项目
            testList:[],//测试项目下拉框选项
            spinning:false,
            itemNo:'',//产品型号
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

    //获取工序列表
    GetProcessList = (val,num) =>{
        PhyInputdata.GetSubmissionProcess(val,num).then(res=>{
            if(res.Success){
                let list=[]
                let n=1
                res.data.forEach(item => {
                    list.push({
                        index:n++,
                        CPROCESS_ID:item.CPROCESS_ID,
                        CPROCESS_NAME:item.CPROCESS_NAME
                    })
                })
                this.setState({processList:list})           
            }
        })
    }
    
    //获取班次列表
    GetShiftList = (val,num) =>{
        PhyInputdata.GetShiftList(val).then(res=>{
            if(res.Success){
                this.setState({shiftList:res.data})           
            }
        })
    }

    //获取记录
    GetData = () => {
        this.setState({spinning:true})
        PhyInputdata.GetSubmissionWeb(
            this.state.processid,     //工序id
            "",
            this.state.orderNo,
            this.state.lot,
            this.state.itemNo,
            this.state.shift,
            this.state.startTime,
            this.state.endTime,
            this.state.current,
            this.state.length
        ).then(res => {
            this.setState({spinning:false})
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                let arr = []
                if(res.data.length > 0) {
                    let n = 1
                    res.data.forEach(element => {
                        arr.push({
                            'NUM':n++,
                            'CPROCESS_NAME':element.CPROCESS_NAME,
                            'CMO_LOT':element.CMO_LOT,
                            'CITEM_NO':element.CITEM_NO,
                            'CUSTOMER_CODE':element.CUSTOMER_CODE,
                            'CTEMPLATE_ITEM_NAME':element.CTEMPLATE_ITEM_NAME,
                            'CSTANDARD_MIN_VALUE':element.CSTANDARD_MIN_VALUE,
                            'CSTANDARD_MAX_VALUE':element.CSTANDARD_MAX_VALUE,
                            'CTEMPLATE_ITEM_DESC':element.CTEMPLATE_ITEM_DESC,
                            'CINSPECT_CODE':element.CINSPECT_CODE,
                            'CINSPECT_TYPE':element.CINSPECT_TYPE == '1' ? '首件' : (element.CINSPECT_TYPE == '2' ? '复测' : (element.CINSPECT_TYPE == '3' ? '批量' : (element.CINSPECT_TYPE == '4' ? '工艺试验' : '类型分析'))),
                            'CSCAN_BARCODE':element.CSCAN_BARCODE,
                            'CSUBMIT_QTY':element.CSUBMIT_QTY,
                            'CUNIT':element.CUNIT,
                            'CSUBMIT_TIME':element.CSUBMIT_TIME,
                            'CSUBMIT_USER_NAME':element.CSUBMIT_USER_NAME,
                            'CSUBMIT_REMARK':element.CSUBMIT_REMARK,
                            'CTEXTBOX_QTY':element.CTEXTBOX_QTY,
                            'CID':element.CID,
                            'CLOG_ITEM_ID':element.CLOG_ITEM_ID
                        })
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
    ChangeSelectProcess = (e) => {
        if(e == undefined || e == null || e== ''){
            e = 0
        }

        this.setState({processid:e},()=>{
            //this.GetTestItemByProcess()
            this.GetData()
        })
    }

    //选择班次
    ChangeSelectShift = (e) => {
        if(e == undefined || e == null || e== 0){
            e = ''
        }
        this.setState({shift: e},()=>{
            //this.GetTestItemByProcess()
            this.GetData()
        })
    }

    //工序下拉框搜索输入
    ChangeSearch = (e) => {
        console.log(e);
    }

    //退回修改
    update = (record) => {
        localStorage.setItem('name',record.CPROCESS_NAME)
        localStorage.setItem('request',record.CTEMPLATE_ITEM_DESC)
        localStorage.setItem('person',record.CSUBMIT_USER_NAME)
        var i =''
        PhyInputdata.GetStaffNo(record.CSUBMIT_USER_NAME).then(res=>{
            i=res.data['CUSER_NAME']
            localStorage.setItem('person_no',i)
        })
        
        localStorage.setItem('CTEXTBOX_QTY',record.CTEXTBOX_QTY)
        localStorage.setItem('CID',record.CID)
        localStorage.setItem('CLOG_ITEM_ID',record.CLOG_ITEM_ID)

        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/PhyInput/InspectionRecords',record);
            } else {
                this.goToSecondPage("检验明细", "/App/PhyInput/InspectionRecords");
            }
        }
        catch (exception) {
            Toast.info(exception.toString());
        }
    }

    //按钮事件处理
    searchList = () => {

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
                        onChange={ e => this.ChangeSelectProcess(e)}
                        onSearch={ e => this.GetProcessList("",20)}
                        onClick={ e => this.GetProcessList("",20)}
                        filterOption={(input, option) =>{
                            console.log(option.children.includes(input));
                                return option.children.includes(input)
                            }  
                        }
                    >
                        {
                            this.state.processList.length > 0 && this.state.processList.map((ele,index) => {
                                return  <Option key={ele.index} value={ele.CPROCESS_ID}>{ele.CPROCESS_NAME}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >工单编号：</span>
                    <span>
                        <Search placeholder="工单编号"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({orderNo : e.target.value})})}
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
                            onChange={(e => {this.setState({itemNo: e.target.value})})}
                            allowClear
                            style={{width:'75%'}}
                            enterButton
                        />
                    </span>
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
                {/* 修改班次 */}
                <div style={{paddingTop: 10}}> 
                    <span >&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;班次：</span>
                    <Select
                        allowClear
                        showSearch
                        optionFilterProp="children"
                        style={{width: '75%'}}
                        onChange={e=>this.ChangeSelectShift(e)}
                        onSearch={ e => this.GetShiftList("",20)}
                        onClick={ e => this.GetShiftList("",20)}
                        filterOption={(input, option) =>{
                            console.log(option.children.includes(input));
                                return option.children.includes(input)
                            }  
                        }
                    >
                        {
                            this.state.shiftList.length > 0 && this.state.shiftList.map((ele,index) => {
                                return  <Option key={index} value={ele.CSHIFT}>{ele.CSHIFT}</Option>
                            })
                        }
                    </Select>
                </div>

                <div style={{paddingTop: 10, bottom: "0px", width: "100%",height:'500px'}}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='default'
                        pagination={false}
                        scroll={{x: 2400,y:400}}
                        bordered
                        style={{height: 400}}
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



const InspectionListCom = createForm()(InspectionList);

export default connect( (arg) => {
    return { ...arg };
})(InspectionListCom);