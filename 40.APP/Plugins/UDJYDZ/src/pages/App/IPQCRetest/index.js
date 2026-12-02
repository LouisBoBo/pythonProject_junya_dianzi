import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button, Input, message, DatePicker, Table, Spin, Select, Descriptions } from 'antd';
import { Pagination, Icon, Modal } from 'antd-mobile';
import * as IPQCRetestdata from '../../../services/IPQCRetest';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from "moment"; // 时间插件
import styles from './yourTable.module.less';
const dateFormat = "YYYY-MM-DD HH:mm"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1, 'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const { Search } = Input
var key = null
window.UpLoadBarCodeText = function (barcode) { //加载RN传过来的扫描数据
    if (window.callback != undefined) {
        window.callback.UpLoadBarCodeText(barcode);
    }
};
class IPQCRetest extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            template: '',  //模板
            model: '', //型号
            classes: '',//班次
            modalList: [],
            lotNo: '',//流程卡
            current: 1, //当前页
            length: 10, // 每页条数
            total: 0,//总条数
            data: [], //表格数据
            data1: [], //弹窗表格数据
            columns: [],
            columns1: [],
            loading: false,
            modal: false,
            modal1: false,
        }
    }
     //接收服务中间件IP
     ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetTemplate()
    };
    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if (new Date().getHours() >= 8 && new Date().getHours() <= 20) {
            this.setState({ startTime: moment().format('YYYY-MM-DD 08:00:00'), endTime: moment().format('YYYY-MM-DD 20:00:00') }, () => {
            })
        } else if (new Date().getHours() <= 8 && new Date().getHours() >= 0) {
            this.setState({
                startTime: moment().subtract(1, 'day').format('YYYY-MM-DD 20:00:00'),
                endTime: moment().format('YYYY-MM-DD 08:00:00')
            }, () => {
            })
        } else if (new Date().getHours() > 20) {
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime: moment().add(1, 'day').format('YYYY-MM-DD 08:00:00')
            }, () => {
            })
        }
        if(process.env.NODE_ENV == 'development'){
            this.GetTemplate()
        }
    }

    //获取模板
    GetTemplate = () => {
        IPQCRetestdata.GetTemplate(this.state.template).then(res => {
            if (res == undefined) return
            console.log(res, 'res')
            if (res.Success) {
                this.setState({ modalList: res.data })
            }
        })
    }

    //获取记录
    GetData = () => {
        this.setState({
            loading: true
        }, () => {
            IPQCRetestdata.GetAll(
                this.state.template,
                this.state.lotNo,
                '',
                this.state.model,
                this.state.classes,
                this.state.startTime,
                this.state.endTime,
                this.state.current,
                this.state.length,

            ).then(res => {
                if (res == undefined) return

                if (res.Success) {

                    this.setState({
                        data: [],
                        columns: [],
                    })
                    res.data.forEach(item => {
                        if (item['检验时间'] == null) {
                            item['检验时间'] = ''
                        }
                        if (item['检验结果'] == '1') {
                            item['检验结果'] = '合格'
                        } else if (item['检验结果'] == '2') {
                            item['检验结果'] = '不合格'
                        } else {
                            item['检验结果'] = ''
                        }
                        Object.defineProperty(item, 'CID', {
                            enumerable: false, // 设置为不可枚举
                            configurable: true, // 可以重新配置这个属性
                            writable: true, // 可以修改这个属性的值
                            value: item.CID // 保持原来的值不变
                        });
                        // delete item.CID
                        delete item.CSEQ
                    })

                    let arr = []
                    let arr1 = []
                    if (res.data.length > 0) {
                        delete res.data[0].CTEMPLATE_NAME
                        const baseWidth = 120;
                        for (const key in res.data[0]) {
                            const width = Math.max(baseWidth, key.length * 10,);
                            arr1.push({
                                title: key,
                                dataIndex: key,
                                render: (text, record) => {
                                    return (
                                        key == '产品型号' ?
                                            <Button type='text' onClick={() => { this.searchBtn(text) }} >
                                                <span style={{ color: '#108ee9' }}>{text}</span>
                                            </Button>
                                            :
                                        key == '复检次数' ?
                                            <Button type='text' onClick={() => { this.searchBtn3(record) }} >
                                                <span style={{ color: '#108ee9' }}>{text}</span>
                                            </Button>
                                            :
                                            <div style={text == '不合格' || text == 'Rej' ? { color: 'red' } : {}} >
                                                {key == '备注' ? text : text===""? '/' : text }
                                            </div>
                                    )
                                },
                                key: key,
                                width: baseWidth,
                                align: 'left',
                            },)
                        }
                        arr1.push({
                            title: '详情',
                            dataIndex: '详情',
                            render: (text, record) => {
                                return (
                                    <div>
                                        {/* <Button type='text' onClick={() => { this.searchBtn1(record) }} >
                                            <span style={{ color: '#108ee9' }}>查看</span>
                                        </Button> */}
                                        <Button type='text' onClick={() => { this.searchBtn2(record) }} >
                                            <span style={{ color: '#108ee9' }}>复检</span>
                                        </Button>
                                    </div>

                                )
                            },
                            key: key,
                            width: 150,
                            align: 'center',
                            fixed: "right"
                        },)
                        arr1[0].fixed = 'left'
                        arr1[1].fixed = 'left'
                        res.data.forEach(element => {
                            arr.push({ ...element, key: element.CID })
                        });
                    }
                    this.setState({ data: arr, total: res.total, columns: arr1 })
                } else {
                    message.error(res.msg)
                }
            }).finally(() => {
                this.setState({
                    loading: false
                })
            })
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
        return (
            current < new Date(this.state.startTime).getTime() || current > Date.now()
        );
    };
    //点击上/下一页
    ChangePage = (e) => {
        this.setState({ current: e }, () => {
            this.GetData()
        })
    }



    //选择班次回调函数
    ChangeSelect = (e) => {
        this.setState({ classes: e, current: 1 }, () => {
            this.GetData()

        })
    }


    //扫描二维码，通过APP壳调用摄像头
    onscan = (index) => {
        if (index === '1') {
            key = '1'
        } else if (index === '2') {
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
    //关闭弹窗
    onClose = () => {
        this.setState({ modal: false })
    }
    //关闭弹窗
    onClose1 = () => {
        this.setState({ modal1: false })
    }

    //接收扫描条码数据
    UpLoadBarCodeText = (barcode) => {
        if (key === '1') {
            this.setState({ model: barcode, current: 1 }, () => {
                this.GetData()
            })
        } else if (key === '2') {
            this.setState({ lotNo: barcode, current: 1 }, () => {
                this.GetData()
            })
        }

    }
    searchBtn = (e) => {
        IPQCRetestdata.GetAll(
            this.state.template,
            this.state.lotNo,
            '',
            e,
            this.state.classes,
            this.state.startTime,
            this.state.endTime,
            1,
            10000,

        ).then(res => {
            if (res == undefined) return
            if (res.Success) {
                this.setState({
                    data1: [],
                    columns1: [],
                })
                res.data.forEach(item => {
                    if (item['检验时间'] == null) {
                        item['检验时间'] = ''
                    }
                    if (item['检验结果'] == '1') {
                        item['检验结果'] = '合格'
                    } else if (item['检验结果'] == '2') {
                        item['检验结果'] = '不合格'
                    } else {
                        item['检验结果'] = ''
                    }
                    delete item.CID
                    delete item.CSEQ
                })

                let arr = []
                let arr1 = []
                if (res.data.length > 0) {
                    delete res.data[0].CTEMPLATE_NAME
                    const baseWidth = 120;
                    for (const key in res.data[0]) {
                        const width = Math.max(baseWidth, key.length * 10,);
                        arr1.push({
                            title: key,
                            dataIndex: key,
                            render: (text, record) => {
                                return (
                                    <div style={text == '不合格' || text == 'Rej' ? { color: 'red' } : {}} >
                                        {text}
                                    </div>
                                )
                            },
                            key: key,
                            width: baseWidth,
                            align: 'left',
                        },)
                    }
                    arr1[0].fixed = 'left'
                    arr1[1].fixed = 'left'
                    res.data.forEach(element => {
                        arr.push({ ...element, key: element.CID })
                    });
                }
                this.setState({ data1: arr, columns1: arr1, modal: true })
            } else {
                message.error(res.msg)
            }
        }).finally(() => {
        })

    }
    searchBtn1 = (e) => {
        this.setState({ modal1: true })

    }
    searchBtn2 = (e) => {
        console.log(e,'00000')
        localStorage.setItem('FirstCheckSecondCheckData',JSON.stringify(
            {
                "template":this.state.template,
                "process":e.工序,
                "wipcode":e.流程卡号,
                "inspectId":e.key,
                "CRECORD_ID":e.key,
                "CRESULT_COUNT":e.CRESULT_COUNT,
                "CNO":e.CNO
            }
        ))
        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/FirstCheckSecondCheck');
            } else {
                this.goToSecondPage("IPQC复检录入", "/App/FirstCheckSecondCheck");
            }
        }
        catch (exception) {
            Toast.info(exception.toString());
        }

    }
    searchBtn3 = (e) => {
        IPQCRetestdata.GetReportInfo(
             e.key,
            1,
            10000,

        ).then(res => {
            if (res == undefined) return
            if (res.Success) {
                this.setState({
                    data1: [],
                    columns1: [],
                })
                res.data.forEach(item => {
                    if (item['检验时间'] == null) {
                        item['检验时间'] = ''
                    }
                    if (item['检验结果'] == '1') {
                        item['检验结果'] = '合格'
                    } else if (item['检验结果'] == '2') {
                        item['检验结果'] = '不合格'
                    } else {
                        item['检验结果'] = ''
                    }
                    delete item.CID
                    delete item.CSEQ
                })

                let arr = []
                let arr1 = []
                if (res.data.length > 0) {
                    delete res.data[0].CTEMPLATE_NAME
                    const baseWidth = 120;
                    for (const key in res.data[0]) {
                        const width = Math.max(baseWidth, key.length * 10,);
                        arr1.push({
                            title: key,
                            dataIndex: key,
                            render: (text, record) => {
                                return (
                                    <div style={text == '不合格' || text == 'Rej' ? { color: 'red' } : {}} >
                                        {text}
                                    </div>
                                )
                            },
                            key: key,
                            width: baseWidth,
                            align: 'left',
                        },)
                    }
                    arr1[0].fixed = 'left'
                    arr1[1].fixed = 'left'
                    res.data.forEach(element => {
                        arr.push({ ...element, key: element.CID })
                    });
                }
                this.setState({ data1: arr, columns1: arr1, modal: true })
            } else {
                message.error(res.msg)
            }
        }).finally(() => {
        })

    }
    ChangeModal = (e) => {
        if (e == undefined || e == null || e == '') {
            e = 0
        }
        this.setState({ template: e }, () => {
            this.GetData()
        })
    }
    ChangeModalSearch = (e) => {
        this.setState({
            template: e
        }, () => {
            this.GetTemplate()
        })
    }

    render() {
        return (
            <div style={{ fontSize: 17, padding: 5 }}>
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
                        disabledDate={(endValue) => this.disabledEndDate(endValue)}
                        value={moment(this.state.endTime, dateFormat)}
                        format={dateFormat}
                        allowClear={false}
                    />
                </div>

                <div style={{ paddingTop: 10 }}>
                    <span >模板：</span>
                    <Select
                        allowClear
                        showSearch
                        optionFilterProp="children"
                        style={{ width: '80%' }}
                        onFocus={() => this.FocusWC}
                        onChange={e => this.ChangeModal(e)}
                        filterOption={(input, option) => {
                            return option.children.includes(input)
                        }
                        }
                        onSearch={this.ChangeModalSearch}
                    >
                        {
                            this.state.modalList.length > 0 && this.state.modalList.map((ele, index) => {
                                return <Option key={ele.CTEMPLATE_ID} value={ele.CTEMPLATE_ID}>{ele.CTEMPLATE_NAME}</Option>
                            })
                        }
                    </Select>
                </div>


                <div style={{ paddingTop: 10, fontSize: 18 }}>
                    <span > 班次：</span>
                    <span>
                        <Select
                            allowClear
                            showSearch
                            optionFilterProp="children"
                            style={{ width: '80%' }}
                            onChange={e => this.ChangeSelect(e)}
                            value={this.state.classes}
                            filterOption={(input, option) => {
                                return option.children.includes(input)
                            }
                            }
                        >
                            <Select.Option key={1} value='' >全部</Select.Option>
                            <Select.Option key={2} value='白班'>白班</Select.Option>
                            <Select.Option key={3} value='晚班'>晚班</Select.Option>

                        </Select>
                    </span>
                </div>



                <div style={{ paddingTop: 10, paddingBottom: 10 }}>
                    <span style={{ width: '20%' }}>型号：</span>
                    <span>
                        <Input
                            // disabled
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.model}
                            ref={ref => this.EquipCodeInput = ref}
                            placeholder="请输入或扫描型号"
                            onPressEnter={(e) => {
                                this.setState({ current: 1 },
                                    () => {
                                        this.GetData()
                                    })
                            }}
                            onChange={(e => { this.setState({ model: e.target.value }) })}
                            allowClear
                            id={'EquipCodeInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan('1') }} />}
                        />
                    </span>
                </div>

                {/* <div style={{ paddingTop: 10, paddingBottom: 10 }}>
                    <span style={{ width: '30%' }}>流程卡号：</span>
                    <span>
                        <Input
                            // disabled
                            style={{ width: "70%", fontSize: 17 }}
                            value={this.state.lotNo}
                            ref={ref => this.lotNoInput = ref}
                            placeholder="请输入或扫描流程卡号"
                            onPressEnter={(e) => {
                                this.setState({ current: 1 },
                                    () => {
                                        this.GetData()
                                    })
                            }}
                            onChange={(e => { this.setState({ lotNo: e.target.value }) })}
                            allowClear
                            id={'lotNoInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan('2') }} />}
                        />
                    </span>
                </div> */}



                <div style={{ height: '30vh', paddingBottom: 50 }}>
                    <Table
                        columns={this.state.columns}
                        className={styles["your-custom-table"]}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        style={{ paddingBottom: 50 }}
                        scroll={{ x: 1500, y: 500 }}
                        bordered
                    />
                </div>
                <div
                    style={{
                        position: 'absolute',
                        top: '40%',
                        left: '42%'
                    }}
                >
                    <Spin spinning={this.state.loading} tip="加载中,请稍后..." />
                </div>


                <div style={{ position: "fixed", bottom: "0px", width: "100%", height: '50px', zIndex: 999 }}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total / 10)}
                        onChange={this.ChangePage}
                        pageSize={this.state.length}
                        current={this.state.current}
                        locale={{
                            prevText: (<span className="arrow-align" ><Icon type="left" />上一页</span>),
                            nextText: (<span className="arrow-align" ><Icon type="right" />下一页</span>),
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
                        style={{ height: 400 }}
                        pagination={false}
                        scroll={{ y: 400 }}
                        bordered
                    />
                </Modal>
                <Modal
                    popup
                    visible={this.state.modal1}
                    onClose={this.onClose1}
                    className='CSSMODAL'
                    animationType="slide-up"
                >
                    <div style={{ height: 250, overflow: 'auto' }}>
                        <Descriptions
                            bordered
                            style={{ marginTop: '15px', marginBottom: '15px' }}
                            title=""
                            column={4}
                            size='small'
                            contentStyle={{ padding: 3, textAlign: 'left', }}
                            labelStyle={{ padding: 3, textAlign: 'right', }}
                        >
                            <Descriptions.Item label="客户：">客户</Descriptions.Item>
                            <Descriptions.Item label="型号：">型号</Descriptions.Item>
                            <Descriptions.Item label="批号：" >批号</Descriptions.Item>
                        </Descriptions>
                        <Descriptions
                            bordered
                            title="对位"
                            column={4}
                            style={{ marginBottom: '15px' }}
                            contentStyle={{ padding: 3, textAlign: 'left', }}
                            labelStyle={{ padding: 3, textAlign: 'right', }}
                            size='small'
                        >
                            <Descriptions.Item label="送检型号：">1</Descriptions.Item>
                            <Descriptions.Item label="送检数量：">1</Descriptions.Item>
                            <Descriptions.Item label="日期：" span={2} >1</Descriptions.Item>

                            <Descriptions.Item label="MI要求油墨型号：">1</Descriptions.Item>
                            <Descriptions.Item label="颜色：">1</Descriptions.Item>
                            <Descriptions.Item label="实际使用油墨类型："  >1</Descriptions.Item>
                            <Descriptions.Item label="颜色："  >1</Descriptions.Item>

                            <Descriptions.Item label="MI是否要求塞孔：">1</Descriptions.Item>
                            <Descriptions.Item label="实际是否塞孔：" span={3} >1</Descriptions.Item>

                            <Descriptions.Item label="MI要求版本号为： ">1</Descriptions.Item>
                            <Descriptions.Item label="实际生产使用菲林版本号：" span={3} >1</Descriptions.Item>

                            <Descriptions.Item label="MI要求是否有周期：">1</Descriptions.Item>
                            <Descriptions.Item label="实际生产使用周期：" span={3} >1</Descriptions.Item>



                            <Descriptions.Item label="送检时间：">1</Descriptions.Item>
                            <Descriptions.Item label="要求完成时间：">1</Descriptions.Item>
                            <Descriptions.Item label="签名：" span={2} >1</Descriptions.Item>
                        </Descriptions>

                        <Descriptions
                            bordered
                            title="IPQC"
                            column={4}
                            style={{ marginBottom: '15px' }}
                            contentStyle={{ padding: 3, textAlign: 'left', }}
                            labelStyle={{ padding: 3, textAlign: 'right', }}
                            size='small'
                        >
                            <Descriptions.Item label="油墨型号：">1</Descriptions.Item>
                            <Descriptions.Item label="油墨类型：">1</Descriptions.Item>
                            <Descriptions.Item label="版本号：" span={2} >1</Descriptions.Item>

                            <Descriptions.Item label="周期：" span={4}>1</Descriptions.Item>

                            <Descriptions.Item label="异常问题描述：" span={4}>1</Descriptions.Item>

                            <Descriptions.Item label="送检时间：">1</Descriptions.Item>
                            <Descriptions.Item label="要求完成时间："  >1</Descriptions.Item>
                            <Descriptions.Item label="签名：" span={2} >1</Descriptions.Item>

                        </Descriptions>
                        <Descriptions
                            bordered
                            layout="vertical"
                            column={6}
                            style={{ marginBottom: '15px' }}
                            contentStyle={{ padding: 3, textAlign: 'center', }}
                            size='small'
                        >
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} span={6} label="外观检查结果">检验标准：依《阻焊检验规范、MI》</Descriptions.Item>

                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="项目">要求</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="断绿油桥" >不允许</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="对偏位">不允许</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="标志/周期" ></Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="曝光不良">不允许</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="显影不净" >不允许</Descriptions.Item>

                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="实际">判定</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有" >x</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有">x</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有/周期" >x</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有">x</Descriptions.Item>
                            <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有" >x</Descriptions.Item>

                        </Descriptions>
                    </div>
                </Modal>

            </div>
        )
    }
}



const IPQCRetestCom = createForm()(IPQCRetest);

export default connect((arg) => {
    return { ...arg };
})(IPQCRetestCom);