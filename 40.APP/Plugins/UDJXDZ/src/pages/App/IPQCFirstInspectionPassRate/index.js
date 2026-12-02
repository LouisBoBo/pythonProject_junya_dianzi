import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import ReactEcharts from 'echarts-for-react';

import { Button, Input, message, DatePicker, Table, Image, Select, Spin } from 'antd';
import { Pagination, Icon, Modal } from 'antd-mobile';
import * as IPQCFirstInspectionPassRate from '../../../services/IPQCFirstInspectionPassRate';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const { Search } = Input

window.UpLoadBarCodeText = function (barcode) { //加载RN传过来的扫描数据
    if (window.callback != undefined) {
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
            result:'1',//检验结果
            equip: '', //设备
            workshop: '',//车间
            option:{},
            optionList: [
            ],//车间下拉框选项数组
            spinning: false,
            modalList: [],

            modal: false, //详情弹窗
            data1: [], //弹窗表格数据



            current: 1, //当前页
            length: 20, // 每页条数
            total: 0,//总条数
            data: [], //表格数据
            columns: [
                {
                    title: '日期',
                    dataIndex: 'CNAME',
                    key: 'CNAME',
                    align: 'center',
                    width: 80,
                },
            ]
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.GetProcessList()
        if (new Date().getHours() >= 8 && new Date().getHours() <= 20) {
            this.setState({ startTime: moment().format('YYYY-MM-DD 08:00:00'), endTime: moment().format('YYYY-MM-DD 20:00:00') }, () => {
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcessList()
                    this.GetData()
                };

            })
        } else if (new Date().getHours() <= 8 && new Date().getHours() >= 0) {
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime: moment().format('YYYY-MM-DD 08:00:00')
            }, () => {
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcessList()
                    this.GetData()
                };
            })
        } else if (new Date().getHours() > 20) {
            this.setState({
                startTime:moment().format('YYYY-MM-DD 20:00:00'),
                endTime: moment().add(1, 'day').format('YYYY-MM-DD 08:00:00')
            }, () => {
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcessList()
                    this.GetData()
                };
            })
        }


    }

    //获取模板
    // GetTemplateByWc = () => {
    //     IPQCFirstInspectionPassRate.GetTemplateByWc(this.state.workshop).then(res => {
    //         if(res == undefined) return
    //         console.log(res);
    //         if(res.Success) {
    //             this.setState({modalList: res.data})
    //         }
    //     })
    // }


    //获取工序
    GetProcessList() {

        IPQCFirstInspectionPassRate.GetProcessList().then(res => {
            if (res == undefined) return
            if (res.Success) {
                console.log('车间', res);
                this.setState({ optionList: res.data })
                // this.GetTemplateByWc()
            } else {

            }
        })
    }

    //获取记录
    GetData = () => {
        let json = {
            "result":this.state.result,
            "processId": this.state.workshop || 0,
            "startTime": this.state.startTime,
            "endTime": this.state.endTime,
        }
        this.setState({ spinning: true })
        IPQCFirstInspectionPassRate.GetLog(json).then(res => {
            this.setState({ spinning: false })
            if (res == undefined) return
            console.log(res);
            if (res.Success) {
                let arr = [
                    {
                        CNAME: '首件批数',
                    },
                    {
                        CNAME: '合格批数',
                    },
                    {
                        CNAME: '合格率(%)',
                    }
                ]
                let brr = [
                    {
                        title: '日期',
                        dataIndex: 'CNAME',
                        key: 'CNAME',
                        align: 'center',
                        fixed: 'left',
                        width: 80,
                    },
                ]
                let option = {
                    title: {
                        text: '合格率',
                        // top: '5px',
                        left: 'center'
                    },
                    legend: {
                        data: ['合格率'],
                        top: '25px',
                    },
                    grid: {
                        left: '3%',
                        right: '4%',
                        bottom: '3%',
                        containLabel: true
                    },
                    toolbox: {
                        feature: {
                            saveAsImage: {}
                        }
                    },

                    xAxis: {
                        type: 'category',
                        boundaryGap: false,
                        data: []
                    },
                    yAxis: {
                        type: 'value'
                    },
                    series: [
                        {
                            data: [],
                            name: '合格率',
                            type: 'line',
                            stack: 'Total',
                        }
                    ]
                };

                if (res.data.length > 0) {
                    res.data.forEach(element => {
                        arr[0][element.CDATE] = element.CSUM_QTY
                        arr[1][element.CDATE] = element.COK_QTY
                        arr[2][element.CDATE] = element.COK_RATE
                        option.xAxis.data.push(element.CDATE)
                        option.series[0].data.push(element.COK_RATE)
                        brr.push({
                            title: element.CDATE,
                            dataIndex: element.CDATE,
                            key: element.CDATE,
                            align: 'center',
                            width: 100,
                        })
                    });
                }
                this.setState({ data: arr, columns: brr,option, })
            }
        })
    }



    //获取开始时间
    onChange1 = (value, dateString) => {
        this.setState({ startTime: dateString }, () => {
            this.GetData()
        })
    };
    //获取结束时间
    onChange2 = (value, dateString) => {
        this.setState({ endTime: dateString }, () => {
            this.GetData()
        })
    };
    //确定选择的开始时间
    onOK = (value) => {
        this.setState({ startTime: moment(value).format('YYYY-MM-DD HH:mm:ss'), current: 1 }, () => {
            this.GetData()
        })
    }
    //确定选择的结束时间
    onOK1 = (value) => {
        this.setState({ endTime: moment(value).format('YYYY-MM-DD HH:mm:ss'), current: 1 }, () => {
            this.GetData()
        })
    }
        //选择结果回调函数
    ChangeSelect1 = (e) => {
        console.log('result', e);
        this.setState({ result: e, }, () => {
            this.GetData()
            this.UserCodeInput.blur();
            // this.GetTemplateByWc()


        })
    }
        //选择车间回调函数
    ChangeSelect = (e) => {
        console.log('workshop', e);
        this.setState({ workshop: e, }, () => {
            this.UserCodeInput.blur();
            this.GetData()
            // this.GetTemplateByWc()


        })
    }

    //选择车间回调函数
    ChangeSelect = (e) => {
        console.log('workshop', e);
        this.setState({ workshop: e, }, () => {
            this.UserCodeInput.blur();
            this.GetData()
            // this.GetTemplateByWc()


        })
    }
    //车间下拉框可搜索时输入的内容
    SelectSearch = (e) => {
        console.log('selectsearch', e);
    }

    ChangeModal = (e) => {
        console.log(e);
        if (e == undefined || e == null || e == '') {
            e = 0
        }
        this.setState({ process: e }, () => {

            this.GetData()
        })
    }
    ChangeModalSearch = () => {

    }

    //扫描二维码，通过APP壳调用摄像头
    onscan = (index) => {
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
        this.setState({ equip: barcode, current: 1 }, () => {
            this.GetData()
        })
    }

    //点击上/下一页
    ChangePage = (e) => {
        this.setState({ current: e }, () => {
            this.GetData()
        })
    }


    //关闭弹窗
    onClose = () => {
        this.setState({ modal: false })
    }
    //查询
    confirm = () => {
        this.GetData()
    }

    render() {
        const expandable = {
            expandedRowRender: (record, index, indent, expanded) => {
                console.log(record, index);
                return (
                    <div style={{ margin: 0, width: '80%' }}>
                        <span>
                            {
                                record.FileLists.length > 0 && record.FileLists.map((item, index) => {
                                    return <Image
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
            <div id="page" style={{ height: '100vh', fontSize: 16 }}>
                <div id="hd" style={{ height: '125px' }}>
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
                            onOk={this.onOK}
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
                            onOk={this.onOK1}
                            onChange={(value, dateString) =>
                                this.onChange2(value, dateString)
                            }
                            // disabledDate={(endValue) => this.disabledEndDate(endValue)}
                            value={moment(this.state.endTime, dateFormat)}
                            format={dateFormat}
                            allowClear={false}
                        />
                    </div>
                    <div style={{ paddingTop: '2vh' }}>
                        <span >审核：</span>
                        <span>
                            <Select
                                allowClear
                                showSearch
                                optionFilterProp="children"
                                style={{ width: '85%' }}
                                ref={ref => this.UserCodeInput = ref}
                                onChange={e => this.ChangeSelect1(e)}
                                onSearch={this.SelectSearch}
                                defaultValue="1"
                            >
                                <Select.Option value="0" >全部</Select.Option>
                                <Select.Option value="1" >已审核</Select.Option>

                            </Select>
                        </span>
                    </div>                    
                    <div style={{ paddingTop: '2vh' }}>
                        <span >工序：</span>
                        <span>
                            <Select
                                allowClear
                                showSearch
                                optionFilterProp="children"
                                style={{ width: '85%' }}
                                ref={ref => this.UserCodeInput = ref}
                                onChange={e => this.ChangeSelect(e)}
                                filterOption={(input, option) => {
                                    console.log(option.children.includes(input));
                                    return option.children.includes(input)
                                }
                                }
                                onSearch={this.SelectSearch}
                            >
                                {
                                    this.state.optionList.length > 0 && this.state.optionList.map((item, index) => {
                                        return <Select.Option key={index} value={item.CPROCESS_ID} >{item.CPROCESS_NAME}</Select.Option>
                                    })
                                }
                            </Select>
                        </span>
                    </div>
                    <div style={{ paddingTop: '2vh' }}>
                        <Button type='primary' block onClick={this.confirm}>
                            查询
                        </Button>
                    </div>

                </div>
                <div id="bd" style={{ height: '205px' }}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{ y: '205px' }}
                        bordered
                    />
                </div>
                <div style={{ height: '280px' }}>
                    <ReactEcharts option={this.state.option} style={{ height: '280px', width: '100%' }} /> 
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
                        style={{ height: 400 }}
                        pagination={false}
                        scroll={{ y: 400 }}
                        bordered
                        {...expandable}
                    />
                </Modal>
                <div
                    style={{
                        position: 'absolute',
                        top: '40%',
                        left: '42%'
                    }}
                >
                    <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
                </div>
            </div>
        )
    }
}


const CodeRecordCom = createForm()(CodeRecord);

export default connect((arg) => {
    return { ...arg };
})(CodeRecordCom);