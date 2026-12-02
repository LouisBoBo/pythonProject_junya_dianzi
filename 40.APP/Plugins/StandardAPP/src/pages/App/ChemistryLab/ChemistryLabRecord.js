import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { SearchOutlined } from '@ant-design/icons';
import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as ChemistryLab from '../../../services/chemistryLab';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
class ChemistryLabRecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: 0,  //工序
            equip: 0, //设备
            selectList:[],//工序选项
            equipList:[],//设备选项
            status:1,//状态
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
                                <div style={{textAlign: 'left'}}>任务：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>任务有效期：<span style={{color:'#669999'}}>{`${moment(record.CTASK_STAND_TIME_S).format('YYYY/MM/DD HH:mm:ss')}~~~${moment(record.CTASK_STAND_TIME_E).format('YYYY/MM/DD HH:mm:ss')}`}</span></div>
                                {/* <div style={{textAlign: 'left'}}>任务状态：{record.CTASK_STATUS==0?<span style={{color:'#669999'}}>待执行</span>:record.CTASK_STATUS==1?<span style={{color:'#99CC33'}}>已执行</span>:<span style={{color:'#CCCCCC'}}>已关闭</span>}</div> */}
                            </div>
                        )
                    }
                },
                {
                    title: '化验信息',
                    dataIndex: 'CWC_NO',
                    key: 'CWC_NO',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                
                                <div style={{textAlign: 'left'}}>取样时间：
                                    <span style={{color:'#669999'}}>
                                        {
                                            record.CSAMPLE_TIME == null
                                            ?''
                                            :moment(record.CSAMPLE_TIME).format('YYYY/MM/DD HH:mm:ss')
                                        }
                                    </span>
                                </div>
                                <div style={{textAlign: 'left'}}>取样人：<span style={{color:'#669999'}}>{record.CSAMPLE_USER_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>化验状态：<span style={{color:'#669999'}}>{
                                        record.CASSAY_STATUS == 0
                                        ?<span style={{color:'#666666'}}>待取样</span>
                                        : record.CASSAY_STATUS == 1
                                        ?<span style={{color:'#6699CC'}}>待化验</span>
                                        :record.CASSAY_STATUS == 2
                                        ?<span style={{color:'#CCCCFF'}}>超时未化验</span>
                                        :record.CASSAY_STATUS == 3
                                        ?<span style={{color:'#666666'}}>复检待取样</span>
                                        :record.CASSAY_STATUS == 4
                                        ?<span style={{color:'#3399CC'}}>复检待化验</span>
                                        :<span style={{color:'#99CC33'}}>已化验</span>
                                }</span></div>
                                <div style={{textAlign: 'left'}}>化验时间：<span style={{color:'#669999'}}>{record.CASSAY_TIME == null?'':moment(record.CASSAY_TIME).format('YYYY/MM/DD HH:mm:ss')}</span></div>
                                <div style={{textAlign: 'left'}}>化验人：<span style={{color:'#669999'}}>{record.CASSAY_USER_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>化验结果：{record.CRESULT== 1?<span style={{color:'#99CC33'}}>正常</span>:record.CRESULT== 2?<span style={{color:'red'}}>异常</span>:''}</div>
                                <div style={{textAlign: 'left'}}>任务状态：{record.CTASK_STATUS==0?<span style={{color:'#669999'}}>待执行</span>:record.CTASK_STATUS==1?<span style={{color:'#99CC33'}}>已执行</span>:<span style={{color:'#CCCCCC'}}>已关闭</span>}</div>
                            </div>
                        )
                    }
                },
                // {
                //     title: '设备名称',
                //     dataIndex: 'CWC_NAME',
                //     key: 'CWC_NAME',
                //     align: 'center',
                // },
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
                //     title: '任务',
                //     dataIndex: 'CMEDICINE_TANK_NAME',
                //     key: 'CMEDICINE_TANK_NAME',
                //     align: 'center',
                // },
                // {
                //     title: '任务有效期',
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
                //     fixed:'right',
                //     align: 'center',
                //     render: (text,record) => {
                //         return <div style={{color: text==1?'#CCCCCC':'#99CC33'}}>{text == 1? '待化验' : '已化验'}</div>
                //     }
                // },
                // {
                //     title: '化验时间',
                //     dataIndex: 'CSAMPLE_TIME',
                //     key: 'CSAMPLE_TIME',
                //     align: 'center',
                //     fixed:'right',
                //     render: (text,record) => {
                //         return <div>{moment(text).format(dateFormat)}</div>
                //     }
                // },
                // {
                //     title: '化验人',
                //     dataIndex: 'CSAMPLE_USER_NAME',
                //     key: 'CSAMPLE_USER_NAME',
                //     fixed:'right',
                //     align: 'center',
                // },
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
                // {
                //     title: '项目名称',
                //     dataIndex: 'CTEMPLATE_ITEM_NAME',
                //     key: 'CTEMPLATE_ITEM_NAME',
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
                //     dataIndex: 'CSTANDARD_MIN_VALUE',
                //     key: 'CSTANDARD_MIN_VALUE',
                //     align: 'center',
                // },
                // {
                //     title: '标准值上限',
                //     dataIndex: 'CSTANDARD_MAX_VALUE',
                //     key: 'CSTANDARD_MAX_VALUE',
                //     align: 'center',
                // },
                // {
                //     title: '预警值上限',
                //     dataIndex: 'CALARM_MAX_VALUE',
                //     key: 'CALARM_MAX_VALUE',
                //     align: 'center',
                // },
                // {
                //     title: '预警值下限',
                //     dataIndex: 'CALARM_MIN_VALUE',
                //     key: 'CALARM_MIN_VALUE',
                //     align: 'center',
                // },
                // {
                //     title: '结果',
                //     dataIndex: 'CRESULT',
                //     key: 'CRESULT',
                //     fixed:'right',
                //     align: 'center',
                //     render: (text,record) => {
                //         return <div>{text == 0?<span style={{color:'red'}}>不合格</span>:<span style={{color:'green'}}>合格</span>}</div>
                //     }
                // },
            ],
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
        ChemistryLab.GetWcLikeData().then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({equipList: res.data})
            }
        })
    }

    //获取工序
    GetMtLikeData = () => {
        ChemistryLab.GetMtLikeData('',5000).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({selectList: res.data})
            }
        })
    }

    //获取记录
    GetData = () => {
        ChemistryLab.GetAllData(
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

    //获取记录
    GetAssayLogItem = (assayId) => {
        ChemistryLab.GetAssayLogItem(assayId).then(res => {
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
        console.log(value,dateString);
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
        if(e == undefined || e == null || e==''){
            e == 0
        }
        console.log(e);
        this.setState({process: e},()=>{
            this.GetData()
        })
    }
    // 搜索按钮
    searchBtn = () => {
        this.GetData()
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

    //点击行
    rowClick = (e,record) => {
        console.log(record);
        this.setState({modal: true},()=>{
            this.GetAssayLogItem(record.CID)
        })
    }

    //关闭弹窗
    onClose = () => {
        this.setState({modal: false})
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
                    <span >任务状态：</span>
                    <Select
                        value={this.state.status}
                        style={{width: '75%'}}
                        onChange={e=>this.setState({status: e},()=>{
                            this.GetData()
                        })}
                    >
                        <Option key={-1} value={-1}>全部</Option>
                        <Option key={0} value={0}>待执行</Option>
                        <Option key={1} value={1}>已执行</Option>
                        <Option key={2} value={2}>已取消</Option>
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



const ChemistryLabRecordCom = createForm()(ChemistryLabRecord);

export default connect( (arg) => {
    return { ...arg };
})(ChemistryLabRecordCom);