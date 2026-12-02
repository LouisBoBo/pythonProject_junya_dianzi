import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as NoTickets from '../../../services/notickets';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
class NoTicketsRecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: 0,  //工序
            equip: 0, //设备
            selectList:[],//工序选项
            equipList:[],//设备选项
            modals:0,//模板
            modalList:[],

            modal: false, //详情弹窗
            data1: [], //弹窗表格数据
            columns1: [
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
                                <div style={{textAlign: 'left'}}>设备：<span style={{color:'#669999'}}>{record.CWC_NAME}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title: '报工信息',
                    dataIndex: 'CWC_NAME',
                    key: 'CWC_NAME',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>报工模板：<span style={{color:'#669999'}}>{record.CTEMPLATE_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>报工人员：<span style={{color:'#669999'}}>{record.CSTART_DISPLAY_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>报工时间：<span style={{color:'#669999'}}>{moment(record.CSTART_TIME).format(dateFormat)}</span></div>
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
    GetWC = () => {
        NoTickets.GetWC(this.state.process).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({equipList: res.data})
            }
        })
    }

    //获取工序
    GetProcess = () => {
        NoTickets.GetProcess().then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({selectList: res.data})
            }
        })
    }

    //获取模板
    GetTemplateByWc = () => {
        NoTickets.GetTemplateByWc1(this.state.process).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({modalList: res.data})
            }
        })
    }

    //获取记录
    GetData = () => {
        // let json = {
        //     "Condition": "",
        //     "process": this.state.process,
        //     "wc": this.state.equip,
        //     "startDt": this.state.startTime,
        //     "endDt": this.state.endTime,
        //     "pageIndex": this.state.current,
        //     "pageSize": this.state.length,
        // }
        NoTickets.GetLogData(
            this.state.process,
            this.state.equip,
            this.state.modals,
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
    GetRecordData = (CHid) => {
        NoTickets.GetWsLogItem(CHid).then(res => {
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
        console.log(record);
        this.setState({modal: true},() => {
            this.GetRecordData(record.CID)
        })
    }
    //关闭弹窗
    onClose = () => {
        this.setState({modal: false})
    }

    //选择工序
    ChangeSelect = (e) => {
        
        if(e == undefined || e == null ||e=='' ) {
           e = 0
        }
        console.log(e);
        this.setState({process: e},()=>{
           
            this.GetData()
            this.GetWC()
            this.GetTemplateByWc()
        })
    }
    //工序下拉框搜索输入
    ChangeSearch = (e) => {
        console.log(e);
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
    //设备下拉框搜索输入
    ChangeEquipSearch = () => {

    }

    //选择模板
    ChangeModal = (e) => {
        console.log(e);
        if(e == undefined || e == null || e == '') {
            e=0
        }
        this.setState({modals: e},()=>{
           
            this.GetData()
        })
    }
    //模板下拉框搜索输入
    ChangeModalSearch = () => {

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
                    <span >车间：</span>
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
                                return  <Option key={index} value={ele.CPARENT_WC_ID}>{ele.Name}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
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
                </div>
                <div style={{paddingTop: 10}}>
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
                                return  <Option key={index} value={ele.CTEMPLATE_ID}>{`${ele.CTEMPLATE_NAME}`}</Option>
                            })
                        }
                    </Select>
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
            </div>
        )
    }
}



const NoTicketsRecordCom = createForm()(NoTicketsRecord);

export default connect( (arg) => {
    return { ...arg };
})(NoTicketsRecordCom);