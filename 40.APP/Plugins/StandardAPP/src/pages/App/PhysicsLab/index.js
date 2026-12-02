import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { SearchOutlined } from '@ant-design/icons';
import { Button,Input, message,DatePicker,Table,Select,Spin } from 'antd';
// import debounce from 'lodash.debounce';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as PhysicsLabdata from '../../../services/PhysicsLab';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
const {Option} = Select
var bool = false

class PhysicsLab extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            type:0,//检验类型
            process:0,//工序
            spinProcess: false, 
            processList:[],//工序下拉选项
            order:'',//工单
            spinOrder: false, 
            orderList:[],//工单下拉选项
            item:'',//型号
            spinItem: false, 
            itemList:[],//型号下拉选项
            like:'',
            spinLike: false,
            likeList:[],
            selectedRowKeys:[],//存储选中key
            selecteddata:[], //存储选中数据
            modal1: false,//通过
            remark: '通过',//通过备注
            modal2: false,//驳回
            remark1: '',//驳回备注
            current: 1, //当前页
            length: 5, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '基础信息',
                    dataIndex: 'CINSPECT_TYPE',
                    key: 'CWC_NO',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>工序：<span style={{color:'#669999'}}>{record.CPROCESS_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>工单编号：<span style={{color:'#669999'}}>{record.CSCAN_BARCODE}</span></div>
                                <div style={{textAlign: 'left'}}>产品型号：<span style={{color:'#669999'}}>{record.CITEM_NO}</span></div>
                                <div style={{textAlign: 'left'}}>流程卡号：<span style={{color:'#669999'}}>{record.CMO_LOT}</span></div>
                                <div style={{textAlign: 'left'}}>检验类型：<span style={{color:'#669999'}}>{record.CINSPECT_TYPE == '1' ? '首件' : (record.CINSPECT_TYPE == '2' ? '巡检'  : '')}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title: '检验信息',
                    dataIndex: 'CINSPECT_TIME',
                    key: 'CWC_NO',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>客户代码：<span style={{color:'#669999'}}>{record.CUSTOMER_CODE}</span></div>
                                <div style={{textAlign: 'left'}}>送检时间：<span style={{color:'#669999'}}>{moment(record.CSUBMIT_TIME).format('YYYY/MM/DD HH:mm:ss')}</span></div>
                                <div style={{textAlign: 'left'}}>送检人：<span style={{color:'#669999'}}>{record.CSUBMIT_USER_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>数量：<span style={{color:'#669999'}}>{record.CSUBMIT_QTY}</span></div>
                                <div style={{textAlign: 'left'}}>单位：<span style={{color:'#669999'}}>{record.CUNIT}</span></div>
                            </div>
                        )
                    }
                },
            ],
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
                                <div style={{textAlign: 'left'}}>录入值：<span style={{color:'#669999'}}>{record.CINPUT_VALUE}</span></div>
                                <div style={{textAlign: 'left'}}>录入结果：{text == 0?<span style={{color:'red'}}>不合格</span>:<span style={{color:'green'}}>合格</span>}</div>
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
            this.setState({startTime: moment().subtract(1,'day').format('YYYY-MM-DD 00:00:00'),endTime:moment().add(1,'days').format('YYYY-MM-DD 00:00:00')},()=>{
                
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetAuditData()
                };
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 00:00:00'),
                endTime:moment().add(1,'days').format('YYYY-MM-DD 00:00:00')
            },()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetAuditData()
                };
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 00:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 00:00:00')
            },()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetAuditData()
                };
            })
        }
       
    }
    searchBtn=()=>{
        this.setState({current:1},()=>{
            this.GetAuditData()
        })
    }

    //获取记录
    GetAuditData = () => {
        PhysicsLabdata.GetSubmissionReceive(
            this.state.order,
            this.state.process,
            this.state.like,
            this.state.item,
            '',
            this.state.current,
            this.state.length,
            this.state.startTime,
            this.state.endTime,
            
        ).then(res => {
            if(res == undefined) return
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

    //获取工序
    GetSubmissionReceiveProcess = (value) => {
        //调用接口前清空数据, 出现加载icon
        this.setState({
            processList: [],
            spinProcess: true
        })
        PhysicsLabdata.GetSubmissionReceiveProcess(value,50).then(res => {
            this.setState({spinProcess: false})
            if(res == undefined) return
            if(res.Success) {
                this.setState({processList: res.data})
            }
        })
    }

    //获取工单
    GetOrderNo = (value) => {
        //调用接口前清空数据, 出现加载icon
        this.setState({
            orderList: [],
            spinOrder: true
        })
        PhysicsLabdata.GetOrderNo(value).then(res => {
            this.setState({spinOrder: false})
            if(res == undefined) return
            if(res.Success) {
                this.setState({orderList: res.data})
            }
        })
    }

    //获取型号
    GetItemNo = (value) => {
        //调用接口前清空数据, 出现加载icon
        this.setState({
            itemList: [],
            spinItem: true
        })
        PhysicsLabdata.GetItemNo(value).then(res => {
            this.setState({spinItem: false})
            if(res == undefined) return
            if(res.Success) {
                this.setState({itemList: res.data})
            }
        })
    }

    //获取流程卡号
    GetLikeData = (value) => {
        //调用接口前清空数据, 出现加载icon
        this.setState({
            likeList: [],
            spinLike: true
        })
        PhysicsLabdata.GetLikeData(value).then(res => {
            this.setState({spinItem: false})
            if(res == undefined) return
            if(res.Success) {
                this.setState({likeList: res.data})
            }
        })
    }



    //获取开始时间
    onChange1 = (value, dateString) => {
        this.setState({startTime: dateString},() => {
            this.GetAuditData()
        })
    };
    //获取结束时间
    onChange2 = (value, dateString) => {
        this.setState({endTime: dateString},() => {
            this.GetAuditData()
        })
    };
    //确定选择的开始时间
    onOK = (value) => {
        this.setState({startTime: moment(value).format('YYYY-MM-DD HH:mm:ss')},() => {
            this.GetAuditData()
        })
    }
    //确定选择的结束时间
    onOK1 = (value) => {
        this.setState({endTime: moment(value).format('YYYY-MM-DD HH:mm:ss')},() => {
            this.GetAuditData()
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

    //工序被选中时的回调
    handleSelect = (value)=>{
        this.setState({process: value},()=>{
            this.GetAuditData()
        })
    }

    //工序文本框值变化时回调
    handleSearch = (value) => {
        this.GetSubmissionReceiveProcess(value)
    }

    //工单被选中时的回调
    handleSelectOrder = (value)=>{
        this.setState({order: value},()=>{
            this.GetAuditData()
        })
    }

    //工单文本框值变化时回调
    handleSearchOrder = (value) => {
        this.GetOrderNo(value)
    }

    //型号被选中时的回调
    handleSelectItem = (value)=>{
        this.setState({item: value},()=>{
            this.GetAuditData()
        })
    }

    //型号文本框值变化时回调
    handleSearchItem = (value) => {
        this.GetItemNo(value)
    }

    //流程卡号被选中时的回调
    handleSelectLike = (value)=>{
        this.setState({like: value},()=>{
            this.GetAuditData()
        })
    }

    //流程卡号文本框值变化时回调
    handleSearchLike = (value) => {
        this.GetLikeData(value)
    }

    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetAuditData()
        })
    }

    //点击行
    rowClick = (e,record) => {
        this.setState({modal: true},()=>{
            this.GetInspectItem(record.CID)
        })
    }

    //关闭弹窗
    onClose = () => {
        this.setState({modal: false})
    }


    //checkbox选择变化
    onSelectChange = (keys) => {
        console.log('选择',keys,this.state.selectedRowKeys);
        if(!bool) {
            let selectarr = [...new Set([...this.state.selectedRowKeys,...keys])]
            let arr = this.state.selecteddata
            let arr1 = []
            if(keys.length > 0) {
                
                if(this.state.data.length > 0) {
                    this.state.data.forEach(ele => {
                        keys.forEach(item =>{
                            if(ele.key == item) {
                                arr1.push(ele)
                            }
                        })
                        
                    })
                }
                if(arr1.length > 0) {
                    arr1.forEach(item => {
                        if(!arr.includes(item)) {
                           arr.push(item)
                        }
                    })
                }
                        
            }
            let res = [];
            arr.forEach(item => {
                if (typeof item === 'object' && item !== null) {
                    const tmp = res.filter(i => JSON.stringify(i) === JSON.stringify(item));
                    if (tmp.length === 0) {
                        res .push(item)
                    }
                }
            })
            this.setState({selectedRowKeys: selectarr,selecteddata: res})
        } else {
            bool = false
        }
        
       
    }

    //单选
    onSelect = (record,selected) => {
        console.log('单选',record,selected);
        if(!selected) {
            const index = this.state.selectedRowKeys.findIndex(item => item === record.CID )
            this.setState({
                selectedRowKeys: this.state.selectedRowKeys.splice(index,1),
                selecteddata: this.state.selecteddata.splice(index,1)
            })
        }
    }

    //全选
    onSelectAll = (selected,selectedRows,changeRows) => {
        console.log('全选',selected,selectedRows,changeRows);
        if(!selected) {
            bool = true
            const unSelectedobj = {}
            for(let item of changeRows){
                unSelectedobj[item.CID] = item.CID
            }
            const selectarr = [...this.state.selectedRowKeys]
            const arr = [...this.state.selecteddata]
            let count = 0
            let len = changeRows.length
            for(let i = 0; i<=selectarr.length;i++) {
                const ele = selectarr[i]
                if(count == len){
                    break
                }
                if(unSelectedobj[ele]){
                    selectarr.splice(i,1)
                    arr.splice(i,1)
                    i--
                    count++
                }
            }
            console.log(selectarr);
            this.setState({selectedRowKeys: selectarr,selecteddata: arr})
        }
    }

    pass = ()=>{
        if(this.state.selectedRowKeys.length <= 0) {
            message.error('请选择数据')
            return
        }
        let json = []
        this.state.selectedRowKeys.forEach(item => {
            json.push(
                {
                    "CID":item,
                    "CSTATUS":1,
                }
            )
        })
        PhysicsLabdata.SubmissionReceive(json).then(res => {
            if(res.Success){
                console.log(res);
                message.success(res.msg)
                this.GetAuditData()
            }
        })
        // this.setState({modal1:true})
    }

    // reject = ()=>{
    //     if(this.state.selectedRowKeys.length <= 0) {
    //         message.error('请选择数据')
    //         return
    //     }
    //     this.setState({modal2:true})
    // }


    // postData = (num) => {
    //     let json = []
    //     if(num == 1 && this.state.remark == '') {
    //         message.error('请输入驳回理由')
    //         return
    //     }
    //     if(num == 2 && this.state.remark1 == '') {
    //         message.error('请输入驳回理由')
    //         return
    //     }
        // this.state.selectedRowKeys.forEach(item => {
        //     json.push(
        //         {
        //             "CID":item,
        //             "CSTATUS":num == 1? "2":"3",
        //             "CCHECK_REMARK":num == 1? this.state.remark:this.state.remark1
        //         }
        //     )
        // })
    //     PhysicsLabdata.SaveAudit(json).then(res => {
    //         if(res.Success) {
    //             message.success(res.msg)
    //             this.setState({selectedRowKeys: [],selecteddata: [],remark:'',modal1:false,remark1:'',modal2:false},()=>{
    //                 this.GetAuditData()
    //             })
                
    //         }
    //     })
    // }

    //关闭弹窗
    onClose1 = () => {
        this.setState({modal1: false})
    }

    //关闭弹窗
    onClose2 = () => {
        this.setState({modal2: false})
    }


    render() {
        return (
            <div style={{fontSize: 17}}>
                <div style={{height: '85vh',overflow: 'scroll'}}>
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
                            showSearch   //提供输入搜索功能
                            allowClear
                            placeholder="请输入"
                            filterOption={false}    //关闭自动筛选
                            optionFilterProp="label"
                            defaultActiveFirstOption={false}
                            notFoundContent={this.state.spinProcess ? <Spin size="small"/> : null}
                            onSearch={this.handleSearch}	//文本框值变化时回调
                            onSelect={this.handleSelect}   //被选中时的回调
                            style={{
                                width: '80%',
                            }}
                        >
                            {
                                this.state.processList.length > 0 && this.state.processList.map((item, index) => {

                                    return <Option key={index} value={item.CID}>{item.CPROCESS_NAME}</Option>
                                })
                            }
                        </Select>
                    </div>

                    <div style={{paddingTop: 10}}>
                        <span >工单：</span>
                        <Select
                            showSearch   //提供输入搜索功能
                            allowClear
                            placeholder="请输入"
                            filterOption={false}    //关闭自动筛选
                            optionFilterProp="label"
                            defaultActiveFirstOption={false}
                            notFoundContent={this.state.orderProcess ? <Spin size="small"/> : null}
                            onSearch={this.handleSearchOrder}	//文本框值变化时回调
                            onSelect={this.handleSelectOrder}   //被选中时的回调
                            style={{
                                width: '80%',
                            }}
                        >
                            {
                                this.state.orderList.length > 0 && this.state.orderList.map((item, index) => {

                                    return <Option key={index} value={item.CSCAN_BARCODE}>{item.CSCAN_BARCODE}</Option>
                                })
                            }
                        </Select>
                    </div>

                    <div style={{paddingTop: 10}}>
                        <span >型号：</span>
                        <Select
                            showSearch   //提供输入搜索功能
                            allowClear
                            placeholder="请输入"
                            filterOption={false}    //关闭自动筛选
                            optionFilterProp="label"
                            defaultActiveFirstOption={false}
                            notFoundContent={this.state.spinItem ? <Spin size="small"/> : null}
                            onSearch={this.handleSearchItem}	//文本框值变化时回调
                            onSelect={this.handleSelectItem}   //被选中时的回调
                            style={{
                                width: '80%',
                            }}
                        >
                            {
                                this.state.itemList.length > 0 && this.state.itemList.map((item, index) => {

                                    return <Option key={index} value={item.CITEM_NO}>{item.CITEM_NO}</Option>
                                })
                            }
                        </Select>
                    </div>
                    <div style={{paddingTop: 10}}>
                        <span >流程卡号：</span>
                        <Select
                            showSearch   //提供输入搜索功能
                            allowClear
                            placeholder="请输入"
                            filterOption={false}    //关闭自动筛选
                            optionFilterProp="label"
                            defaultActiveFirstOption={false}
                            notFoundContent={this.state.spinLike ? <Spin size="small"/> : null}
                            onSearch={this.handleSearchLike}	//文本框值变化时回调
                            onSelect={this.handleSelectLike}   //被选中时的回调
                            style={{
                                width: '75%',
                            }}
                        >
                            {
                                this.state.likeList.length > 0 && this.state.likeList.map((item, index) => {

                                    return <Option key={index} value={item.CMO_LOT}>{item.CMO_LOT}</Option>
                                })
                            }
                        </Select>
                        {/* <Button type="primary"  icon={<SearchOutlined />} onClick={this.searchBtn}/> */}
                    </div>
                    <Button style={{width: '100%',marginTop: '2vh'}} type="primary"  icon={<SearchOutlined />} onClick={this.searchBtn}/>
                    <div style={{paddingTop: 10}}>
                        <Table
                            columns={this.state.columns}
                            dataSource={this.state.data}
                            size='small'
                            pagination={false}
                            scroll={{y: 600}}
                            bordered
                            rowSelection={{
                                type: 'checkbox',
                                selectedRowKeys: this.state.selectedRowKeys,
                                onChange: (keys)=>this.onSelectChange(keys),
                                onSelect: (record,selected)=>this.onSelect(record,selected),
                                onSelectAll: (e,v,n)=>this.onSelectAll(e,v,n)
                            }}
                        
                        />
                    </div>
                </div>
                <div style={{ position: "fixed", bottom: "60px", width: "100%",height:'50px' }}>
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
                <div style={{ position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
                    <div style={{display:'flex',justifyContent: 'space-around'}}>
                        <Button type='primary' style={{height:'50px'}} block onClick={this.pass}>接收</Button>
                    </div>
                    
                </div>
            </div>
        )
    }
}



const PhysicsLabCom = createForm()(PhysicsLab);

export default connect( (arg) => {
    return { ...arg };
})(PhysicsLabCom);