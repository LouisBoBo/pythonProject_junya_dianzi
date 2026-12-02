import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as ProcessInspectdata from '../../../services/ProcessInspectdata';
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

window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
};
let key = 0
class QualityInspection extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: '',  //工序
            equip: '', //设备
            temp:'', //模板
            result:'',
            workshop:'',//车间
            optionList:[],//车间下拉框选项数组
            spinning: false,
            current: 1, //当前页
            length: 20, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '车间',
                    dataIndex: 'CWC_PROCESS_NAME',
                    key: 'CWC_PROCESS_NAME',
                    align: 'center',
                  
                },
                {
                    title: '设备',
                    dataIndex: 'CWC_NAME',
                    key: 'CWC_NAME',
                    align: 'center',
                   
                },
                {
                    title: '模板',
                    dataIndex: 'CTEMP_NAME',
                    key: 'CTEMP_NAME',
                    align: 'center',
                   
                },
                {
                    title: '执行状态',
                    dataIndex: 'CTASK_STATUS_ZH',
                    key: 'CTASK_STATUS_ZH',
                    align: 'center',
                   
                },
                {
                    title: '任务类型',
                    dataIndex: 'CTASK_TYPE',
                    key: 'CTASK_TYPE',
                    align: 'center',
                   
                },
                {
                    title: '任务',
                    dataIndex: 'CTASK_TAG',
                    key: 'CTASK_TAG',
                    align: 'center',
                   
                },
               
             
                {
                    title: '任务有效时间',
                    dataIndex: 'CTASK_STAND_TIME_S',
                    key: 'CTASK_STAND_TIME_S',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}>任务有效时间：<span style={{color:'#669999'}}>{`${moment(record.CTASK_STAND_TIME_S).format('YYYY-MM-DD HH:mm:ss')} ~ ${moment(record.CTASK_STAND_TIME_E).format('YYYY-MM-DD HH:mm:ss')}`}</span></div>
                            </div>
                        )
                    }
                },

                {
                    title: '点检人',
                    dataIndex: 'CEMPOLYEE_NAME',
                    key: 'CEMPOLYEE_NAME',
                    align: 'center',
                   
                },

                {
                    title: '点检时间',
                    dataIndex: 'CWC_PROCESS_NAME',
                    key: 'CWC_PROCESS_NAME',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}><span style={{color:'#669999'}}>{moment(record.CINSPECTION_TIME).format('YYYY-MM-DD HH:mm:ss')}</span></div>
                            </div>
                        )
                    }
                },

                {
                    title: '点检结果',
                    dataIndex: 'CEMPOLYEE_NAME',
                    key: 'CEMPOLYEE_NAME',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}><span style={{color: record.CRESULT == 'NG'?'red':''}}>{record.CRESULT}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title: '操作',
                    key: 'operation',
                    fixed: 'right',
                    width: 100,
                    render: (text,record) => <span style={{color:'blue'}} onClick={()=>{
                        this.update(record)
                    }}>详情</span>,
                  },
            
            ]
        }
    }


    ReciveIp=(ip)=>{
        global.constants.serverip = ip;
     
    }

     //刷新数据
     Refresh() {
        this.setState({
             startTime: sday, //开始日期
             endTime: eday, //结束日期
             process: '',  //工序
             equip: '', //设备
             temp:'', //模板
        },()=>{
         this.GetWork()
            this.GetData()
        })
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



        //退回修改
        update = (record) => {
            localStorage.setItem('updateid',JSON.stringify(record))
            try {
                if (process.env.NODE_ENV == 'development') {
                    this.RedirectTo('/App/QualityInspection/Update');
                } else {
                    this.goToSecondPage("详情", "/App/QualityInspection/Update");
                    // this.RedirectTo('/App/QualityInspection/Update');

                    // this.goToThirdPage("详情", "/App/QualityInspection/Update");
                }
            }
            catch (exception) {
                Toast.info(exception.toString());
            }
        }

    //获取车间选项
    GetWork() {

        ProcessInspectdata.GetWcData().then(res => {
            if(res == undefined) return
            if(res.Success) {
                console.log('车间',res);
                this.setState({optionList: res.data})
            }else {

            }
        })
    }

    //获取记录
    GetData = () => {
        this.setState({spinning:true})
        ProcessInspectdata.GetNoIpqcCheckTaskLog(
            this.state.workshop,
            this.state.equip,
            this.state.temp,
            this.state.startTime,
            this.state.endTime).then(res => {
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
                this.setState({data: arr,total:res.total,spinning:false})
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
        if(e ==undefined){
            e=''
        }
        console.log('workshop',e);
        this.setState({workshop: e,current: 1},()=>{
            this.GetData()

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


    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1'){
            key = '1'
        }else  if(index == '2'){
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

    //接收扫描条码数据
    UpLoadBarCodeText = (barcode) => {
        if(key == '1'){
            this.setState({equip: barcode,current: 1},()=>{
                this.GetData()
            })
        } else {
            this.setState({temp: barcode,current: 1},()=>{
                this.GetData()
            })
        }
      
    }

    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetData()
        })
    }

    //查询
    confirm = () =>{
        this.setState({current:1},()=>{
            this.GetData()
        })
    }

    render() {
      
        return (
            <div id="page" style={{height: '100vh',fontSize: 16}}>
                <div id="hd" >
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
                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}> 车间：</span>
                            <Select
                                allowClear
                                showSearch
                                optionFilterProp="children"
                                placeholder="请选择车间"
                                style={{width: '80%'}}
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
                                        return <Select.Option key={index} value={item.Code} >{item.Name}</Select.Option>
                                    })
                                }
                            </Select>
                    </div>

                
                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>设备：</span>
                            <Input
                                // disabled
                                style={{ width: "80%", fontSize: 17 }}
                                value={this.state.equip}
                                ref={ref => this.EquipCodeInput = ref}
                                placeholder="请输入或扫描设备"
                                onBlur={(e) => { 
                                    this.setState({current:1},
                                    ()=>{
                                        this.GetData()
                                    })  
                                }}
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
                                    onClick={() => { this.onscan('1') }} />}
                            />
                    </div>

                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span  style={{width:'18%'}}>模板：</span>
                            <Input
                                // disabled
                                style={{ width: "80%", fontSize: 17 }}
                                value={this.state.temp}
                                ref={ref => this.tempCodeInput = ref}
                                placeholder="请输入或扫描模板"
                                onBlur={(e) => { 
                                    this.setState({current:1},
                                    ()=>{
                                        this.GetData()
                                    })  
                                }}
                                onPressEnter={(e) => { 
                                    this.setState({current:1},
                                    ()=>{
                                        this.GetData()
                                    })  
                                }}
                                onChange={(e => {this.setState({temp: e.target.value})})}
                                allowClear
                                id={'tempCodeInput'}
                                suffix={<img src={scanurl} width="25" height="25"
                                    onClick={() => { this.onscan('2') }} />}
                            />
                    </div>

                
                    <div style={{paddingTop: '2vh'}}>
                        <Button type='primary' block onClick={this.confirm}>
                            查询
                        </Button>
                    </div>
                    
                </div>
                <div id="bd" style={{height: '55vh'}}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y: '55vh',x:2000}}
                        bordered
                      
                    />
                </div>
                {/* <div style={{height: '3vh',position:'fixed',bottom: '2vh',width: '100%'}}>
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
                </div> */}
             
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


const QualityInspectionCom = createForm()(QualityInspection);

export default connect( (arg) => {
    return { ...arg };
})(QualityInspectionCom);