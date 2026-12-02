import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Tabs, Tooltip } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as defectMarkdata from '../../../services/defectmark'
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
class DefectMark extends Inherit {

    constructor(props) {
        super(props)
        this.state = {
            code: '',
            columns: [
            
            ],
            data: [
                
            ],
            modal: false,
            columns1: [
                {
                    title: 'X坐标',
                    dataIndex: 'Row',
                    key: 'Row',
                    align: 'center',
                },
                {
                    title: 'Y坐标',
                    dataIndex: 'Col',
                    key: 'Col',
                    align: 'center',
                },
                {
                    title: '不良类型',
                    dataIndex: 'NG',
                    key: 'NG',
                    width: 150,
                    ellipsis: true,
                    align: 'center',
                    render: (text) =>{
                        return <Tooltip trigger='hover' title={text}><div>{text}</div></Tooltip>
                    }
                },
            ],
            data1: []
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
    };
    
    onCustomCell(record,i) {
        console.log(record);
        if(record[`value${i}`] != ''){
            return {
                style: {
                  'background-color': 'red',
                },
            }
        } else {
            return {
                style: {
                  'background-color': 'green',
                },
            }
        }
        
    }

    GetData = () => {
        defectMarkdata.GetDefectByScanBarcode(this.state.code).then(res =>{
            if(res == undefined) return
            console.log(res);
            // this.initColumns(res.X,res.Y)
            let columns = [
                {
                    title: '坐标',
                    dataIndex: 'value',
                    key: 'value',
                    fixed: 'left',
                    align: 'center',
                    width: 80
                },
            ]
            let item = {}
            let datas = []
            for(let i = 0;i<res.data.Y;i++){
                columns.push(
                    {
                        title: i+1,
                        dataIndex: `value${i+1}`,
                        key: `value${i+1}`,
                        align: 'center',
                        ellipsis: true,
                        width: 60,
                        onCell:record => this.onCustomCell(record,i+1),
                    },
                )
                item[`value${i+1}`] = ''
                
            }
            for(let t = 0;t<res.data.X;t++){
                
                datas.push({
                    ...item,
                    value: t+1
                })
            }

            if(res.data.Units.length > 0 ){
                res.data.Units.forEach((element,index) => {
                    datas[element.Row -1][`value${element.Col}`] = element.NG
                });

                
            }
           
            
            columns.forEach((ele,index) =>{
                if(index > 0){
                    ele.render = (text) =>{
                        if(text != ''){
                            return <Tooltip trigger='hover' title={text}><div>{text}</div></Tooltip>
                        } else {
                            return <Tooltip trigger='hover' title={text}><div>{text}</div></Tooltip>
                        }
                        
                    }
                }
               
                
            })

            console.log(columns,datas);
            this.setState({columns: columns,data:datas,data1: res.data.Units})
        })
    }

    handleCodeEnter = (e) => {
        console.log('扫描条码',e.target.value);
        this.GetData()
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

    UpLoadBarCodeText = (barcode) => { 
        this.setState({code: barcode},()=>{
            this.GetData()
        })
    }

    onClose = () =>{
        this.setState({modal: false})
    }


    render() {
        return (
            <div id="page" style={{height: '100vh',fontSize: 16}}>
                <div id="hd" style={{height: '10vh'}}>
                    <div style={{paddingTop: '3vh'}}>
                        <span > 扫描条码：</span>
                        <Input
                            style={{ width: "75%", }}
                            value={this.state.code}
                            ref={ref => this.CodeInput = ref}
                            placeholder="请输入或扫描条码"
                            onPressEnter={(e) => this.handleCodeEnter(e)}
                            onChange={e => this.setState({code: e.target.value})}
                            allowClear
                            id={'CodeInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan() }} />}
                        />
                    </div>
                </div>
                <div id="bd" style={{height: '90vh'}}>
                <Tabs defaultActiveKey="1" centered>
                    <Tabs.TabPane tab="缺陷示意图" key="1">
                        <Table
                            columns={this.state.columns}
                            dataSource={this.state.data}
                            size='small'
                            pagination={false}
                            scroll={{y: '80vh',}}
                            bordered
                        />
                    </Tabs.TabPane>
                    <Tabs.TabPane tab="缺陷详情" key="2">
                        <Table
                            columns={this.state.columns1}
                            dataSource={this.state.data1}
                            size='small'
                            pagination={false}
                            scroll={{y: '90vh'}}
                            bordered
                        />
                    </Tabs.TabPane>
                </Tabs>
                </div>
            </div>
        )
    }
}

const DefectMarkCom = createForm()(DefectMark);

export default connect( (arg) => {
    return { ...arg };
})(DefectMarkCom);