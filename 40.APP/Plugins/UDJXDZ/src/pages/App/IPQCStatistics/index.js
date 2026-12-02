import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as IPQCStatistics from '../../../services/IPQCStatistics';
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
            workshop: '',//车间
            result: '',//检验结果
            optionList:[
                {value: '', label: '全部'},
                {value: '1', label: '首检'},
                {value: '2', label: '巡检'},
            ],//车间下拉框选项数组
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
            prevProcessName: null, // 保存前一行的CPROCESS_NAME值
            processNameRowIndex: 1, // 用于跟踪CPROCESS_NAME相同的行数
            columns:[
                {
                    title: '工序',
                    dataIndex: 'CPROCESS_NAME',
                    key: 'CPROCESS_NAME',
                    align: 'center',
                    width: 80,
                    onCell: (record, index) => ({
                        // rowSpan: 1,
                        rowSpan: this.getRowSpan(record, index),
                      }),
                },
                {
                    title: '检验次数',
                    dataIndex: 'CQTY',
                    key: 'CQTY',
                    align: 'center',
                    width: 80,
                   
                },
                {
                    title: '合格次数',
                    dataIndex: 'COK_QTY',
                    key: 'COK_QTY',
                    align: 'center',
                    width: 80,

                },
                {
                    title: '不合格次数',
                    dataIndex: 'CNG_QTY',
                    key: 'CNG_QTY',
                    align: 'center',
                    width: 100,

                },
                {
                    title: '检验合格率(%)',
                    dataIndex: 'CRATE',
                    key: 'CRATE',
                    align: 'center',
                    width: 100,


                },
                {
                    title: '班次',
                    dataIndex: 'CSHIFT',
                    key: 'CSHIFT',
                    align: 'center',
                    width: 80,

                },
                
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
                    // this.GetWork()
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
                    // this.GetWork()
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
                    // this.GetWork()
                    this.GetData()
                };
            })
        }
        
        
    }

    //获取模板
    // GetTemplateByWc = () => {
    //     IPQCStatistics.GetTemplateByWc(this.state.workshop).then(res => {
    //         if(res == undefined) return
    //         console.log(res);
    //         if(res.Success) {
    //             this.setState({modalList: res.data})
    //         }
    //     })
    // }


    // //获取车间选项
    // GetWork() {

    //     IPQCStatistics.GetWcData().then(res => {
    //         if(res == undefined) return
    //         if(res.Success) {
    //             console.log('车间',res);
    //             this.setState({optionList: res.data})
    //             // this.GetTemplateByWc()
    //         }else {

    //         }
    //     })
    // }
    getRowSpan = (record, index) => {
        const fields = ['CPROCESS_NAME',]
        const cellValue = record["CPROCESS_NAME"]
      if (fields.includes("CPROCESS_NAME")) {
        const prevRow = this.state.data[index - 1]
        let nextRow = this.state.data[index + 1]
        if (prevRow && prevRow["CPROCESS_NAME"] === cellValue) {
          return 0
        } else {
          let countRowspan = 1
          while (nextRow && nextRow["CPROCESS_NAME"] === cellValue) {
            nextRow = this.state.data[++countRowspan + index]
          }
          if (countRowspan > 1) {
            return countRowspan
          }
        }
      }
      };
    //获取记录
    GetData = () => {
        let json = {
            Id:192329535283270,//192329535283270,278165201887302--IPQC报表OK,
            Parameter :{
                "inspectType": this.state.workshop,
                "startDate": this.state.startTime,
                "endDate": this.state.endTime,
                "result":this.state.result,
                "PageIndex": 1,
                "PageSize": 99999,
            },
        }
        this.setState({spinning:true})
        IPQCStatistics.GetLog(json).then(res => {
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
        this.setState({workshop: e,},()=>{
            this.UserCodeInput.blur();
            this.GetData()
            // this.GetTemplateByWc()


        })
    }
        //选择车间回调函数
    ChangeSelect1 = (e) => {
        this.setState({ result: e }, () => {
            this.UserCodeInput.blur();
            this.GetData()})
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
 

    //关闭弹窗
    onClose = () => {
        this.setState({modal: false})
    }
    //查询
    confirm = () =>{
        this.GetData()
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
                <div id="hd" style={{height: '200px'}}>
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
                    <div style={{ paddingTop: '2vh', display: 'flex', alignItems: 'center' }}>
                        <span style={{ flex: '0 0 20%' }}>检验类型：</span>
                        <span style={{ flex: '1' }}>
                            <Select
                                allowClear
                                showSearch
                                optionFilterProp="children"
                                style={{ width: '100%' }}
                                onChange={e => this.ChangeSelect(e)}
                                ref={ref => this.UserCodeInput = ref}
                                filterOption={(input, option) => {
                                    console.log(option.children.includes(input));
                                    return option.children.includes(input)
                                }}
                                onSearch={this.SelectSearch}
                            >
                                {
                                    this.state.optionList.length > 0 && this.state.optionList.map((item, index) => {
                                        return <Select.Option key={index} value={item.value}>{item.label}</Select.Option>
                                    })
                                }
                            </Select>
                        </span>
                    </div>
                    <div style={{ paddingTop: '2vh', display: 'flex', alignItems: 'center' }}>
                        <span style={{ flex: '0 0 20%' }}>审核：</span>
                        <span style={{ flex: '1' }}>
                            <Select
                                allowClear
                                style={{ width: '100%' }}
                                onChange={e => this.ChangeSelect1(e)}
                                filterOption={(input, option) => {
                                    console.log(option.children.includes(input));
                                    return option.children.includes(input)
                                }}
                                onSearch={this.SelectSearch}
                                defaultValue={'1'}
                            >
                                <Select.Option value='0'>全部</Select.Option>
                                <Select.Option value='1'>已审核</Select.Option>
                            </Select>
                        </span>
                    </div>
                    <div style={{paddingTop: '2vh'}}>
                        <Button type='primary' block onClick={this.confirm}>
                            查询
                        </Button>
                    </div>
                    
                </div>
                <div id="bd" style={{height: '75vh'}}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y: '70vh'}}
                        bordered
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