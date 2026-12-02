import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { SearchOutlined } from '@ant-design/icons';
import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as Liquid from '../../../services/liquid';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
class LiquidRecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: 0,  //工序
            equip: 0, //设备
            selectList:[],//工序选项
            equipList:[],//设备选项
            status:0,//状态


            current: 1, //当前页
            length: 20, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '基础信息',
                    dataIndex: 'CWC_NO',
                    key: 'CWC_NO',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>设备编码：<span style={{color:'#669999'}}>{record.CWC_NO}</span></div>
                                <div style={{textAlign: 'left'}}>设备名称：<span style={{color:'#669999'}}>{record.CWC_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>药水缸编码：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NO}</span></div>
                                <div style={{textAlign: 'left'}}>药水缸名称：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NAME}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title: '化验信息',
                    dataIndex: 'CWC_NAME',
                    key: 'CWC_NAME',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>取样容器：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NO}</span></div>
                                <div style={{textAlign: 'left'}}>取样时间：<span style={{color:'#669999'}}>{moment(record.CSAMPLE_TIME).format(dateFormat)}</span></div>
                                <div style={{textAlign: 'left'}}>取样人：<span style={{color:'#669999'}}>{record.CSAMPLE_USER_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>化验状态：<span style={{color: record.CSTATUS==1?'#CCCCCC':'#99CC33'}}>{record.CSTATUS == 1? '待化验' : '已化验'}</span></div>
                            </div>
                        )
                    }
                },
                // {
                //     title: '药水缸编码',
                //     dataIndex: 'CMEDICINE_TANK_NO',
                //     key: 'CMEDICINE_TANK_NO',
                //     align: 'center',
                // },
                // {
                //     title: '药水缸名称',
                //     dataIndex: 'CMEDICINE_TANK_NAME',
                //     key: 'CMEDICINE_TANK_NAME',
                //     align: 'center',
                // },
                // {
                //     title: '取样容器',
                //     dataIndex: 'CSAMPLE_BARCODE',
                //     key: 'CSAMPLE_BARCODE',
                //     align: 'center',
                // },
                // {
                //     title: '取样时间',
                //     dataIndex: 'CSAMPLE_TIME',
                //     key: 'CSAMPLE_TIME',
                //     align: 'center',
                //     render: (text,record) => {
                //         return <div>{moment(text).format(dateFormat)}</div>
                //     }
                // },
                // {
                //     title: '取样人',
                //     dataIndex: 'CSAMPLE_USER_NAME',
                //     key: 'CSAMPLE_USER_NAME',
                //     align: 'center',
                // },
                // {
                //     title: '化验状态',
                //     dataIndex: 'CSTATUS',
                //     key: 'CSTATUS',
                //     align: 'center',
                //     fixed:'right',
                //     render: (text,record) => {
                //         return <div style={{color: text==1?'#CCCCCC':'#99CC33'}}>{text == 1? '待化验' : '已化验'}</div>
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
                // this.GetWcLikeData()
                // this.GetMtLikeData()
                // this.GetData()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetWcLikeData()
                    this.GetMtLikeData()
                    this.GetData()
                };
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
                // this.GetWcLikeData()
                // this.GetMtLikeData()
                // this.GetData()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetWcLikeData()
                    this.GetMtLikeData()
                    this.GetData()
                };
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
                // this.GetWcLikeData()
                // this.GetMtLikeData()
                // this.GetData()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetWcLikeData()
                    this.GetMtLikeData()
                    this.GetData()
                };
            })
        }
        
    }

    //获取设备
    GetWcLikeData = () => {
        Liquid.GetWcLikeData().then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({equipList: res.data})
            }
        })
    }

    //获取工序
    GetMtLikeData = () => {
        Liquid.GetMtLikeData('',5000).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({selectList: res.data})
            }
        })
    }

    //获取记录
    GetData = () => {
        Liquid.GetSampleData(
            this.state.equip,
            this.state.process,
            this.state.status,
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
        console.log(e);
        if(e == undefined || e == null || e==''){
            e == 0
        }
        this.setState({process: e},()=>{
            this.GetData()
        })
    }
    //工序下拉框搜索输入
    ChangeSearch = (e) => {
        console.log(e);
    }

    //选择设备
    ChangeEquip = (e) => {
        console.log(e);
        if(e == undefined || e == null || e==''){
            e == 0
        }
        this.setState({equip: e},()=>{
            this.GetData()
        })
    }
    //设备下拉框搜索输入
    ChangeEquipSearch = () => {

    }
    searchBtn = () => {
        this.GetData()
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
                    <span >药缸：</span>
                    <Select
                        allowClear
                        showSearch
                        value={this.state.process == 0? '':this.state.process}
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
                                return  <Option key={index} value={ele.CID}>{`${ele.CMEDICINE_TANK_NAME}---${ele.CMEDICINE_TANK_NO}`}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >设备：</span>
                    <Select
                        allowClear
                        showSearch
                        value={this.state.equip == 0? '':this.state.equip}
                        optionFilterProp="children"
                        style={{width: '80%'}}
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
                                return  <Option key={index} value={ele.CID}>{ele.CWC_NAME}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >状态：</span>
                    <Select
                        value={this.state.status}
                        style={{width: '80%'}}
                        onChange={e=>this.setState({status: e},()=>{
                            this.GetData()
                        })}
                    >
                        <Option key={0} value={0}>全部</Option>
                        <Option key={1} value={1}>待化验</Option>
                        <Option key={2} value={2}>已化验</Option>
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
            </div>
        )
    }
}



const LiquidRecordCom = createForm()(LiquidRecord);

export default connect( (arg) => {
    return { ...arg };
})(LiquidRecordCom);