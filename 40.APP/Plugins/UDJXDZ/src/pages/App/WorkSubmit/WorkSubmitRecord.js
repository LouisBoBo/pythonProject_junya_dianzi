import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin,Modal as Modal1 } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as worksubmit from '../../../services/worksubmit';
import localStorage from '../../../utils/localStorage';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        // alert(barcode)
        window.callback.UpLoadBarCodeText(barcode);
    }
};

window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
};



class WorkSubmitRecord extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: 0,  //工序
            equip: 0, //设备
            selectList:[],//工序选项
            equipList:[],//设备选项
            itemno:'',//型号
            modals:0,//模板
            modalList: [],//
            editname: '',
            editmodal: false,
            editrecord: null,

            modal: false, //详情弹窗
            data1: [], //弹窗表格数据
            spinning:false,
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
                                <div style={{textAlign: 'left'}}>产品型号：<span style={{color:'#669999'}}>{record.CITEM_NO}</span></div>
                                <div style={{textAlign: 'left'}}>工单：<span style={{color:'#669999'}}>{record.CSCAN_BARCODE}</span></div>
                                <div style={{textAlign: 'left'}}>流程卡号：<span style={{color:'#669999'}}>{record.CMO_LOT}</span></div>
                                {/* <div style={{textAlign: 'left'}}>备注：<span style={{color:'#669999'}}>{record.CREMARK}</span></div> */}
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
                                
                                <div style={{textAlign: 'left'}}>板类型：<span style={{color:'#669999'}}>{record.BOARD_TYPE}</span></div>
                                <div style={{textAlign: 'left'}}>报工数量：<span style={{color:'#669999'}}>{record.CWORK_NUMBER}</span></div>
                                <div style={{textAlign: 'left'}}>报工人员：<span style={{color:'#669999'}}>{record.CSTART_DISPLAY_NAME}</span></div>
                                {/* <div style={{textAlign: 'left'}}>完工作业员：<span style={{color:'#669999'}}>{record.CEND_DISPLAY_NAME}</span></div> */}
                                <div style={{textAlign: 'left'}}>报工时间：<span style={{color:'#669999'}}>{moment(record.CSTART_TIME).format(dateFormat)}</span></div>
                                <div style={{textAlign: 'left'}}>客户代码：<span style={{color:'#669999'}}>{record.CUST_CODE}</span></div>
                                {/* <div> 
                                    <Button size='small'  type='primary' onClick={()=>this.Edit(record)} style={{width:'60px'}}>修改</Button> 
                                    <Button size='small'  type='primary' onClick={() => this.Add(record)} style={{marginLeft: '20px',width:'60px'}}>新增</Button> 
                                    <Button size='small' onClick={() => this.rowClick(record)} type='primary' style={{marginLeft: '20px',width:'60px'}}>详情</Button>
                                  
                                </div> */}
                                {/* <div style={{textAlign: 'left'}}>完工时间：<span style={{color:'#669999'}}>{moment(record.CEND_TIME).format(dateFormat)}</span></div> */}
                            </div>
                        )
                    }
                },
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
                //                             src={item.CIMAGE_CONTENT}
                //                         />
                //                     })
                                    
                //                 }
                //             </span>
                //         )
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
                // this.GetProcess()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcess()
                };
                
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
                // this.GetProcess()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcess()
                };
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
                // this.GetProcess()
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetProcess()
                };
            })
        }
        
        
        
    }

    
    //刷新数据
    Refresh() {
        this.setState({
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            editmodal: false, 
            process: 0,  //工序
            equip: 0, //设备
            modals:0,//模板
        },()=>{
            this.GetProcess()
            this.GetWC()
            this.GetTemplateByWc()
            this.GetData()
        })
     }
    //获取设备
    GetWC = () => {
        worksubmit.GetWC(this.state.process).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({equipList: res.data})
            }
        })
    }

    //获取工序
    GetProcess = () => {
        worksubmit.GetProcess().then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({selectList: res.data})
            }
        })
    }

    //获取模板
    GetTemplateByWc = () => {
        worksubmit.GetTemplateByWc(this.state.process).then(res => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                this.setState({modalList: res.data})
            }
        })
    }

    //获取记录
    GetData = () => {
        this.setState({spinning:true})
        worksubmit.GetLogData(
            this.state.process,
            this.state.equip,
            this.state.itemno,
            this.state.modals,
            this.state.startTime,
            this.state.endTime,
            this.state.current,
            this.state.length,
        ).then(res => {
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
    //获取记录详情
    GetRecordData = (CHid) => {
        worksubmit.GetWsLogItem(CHid).then(res => {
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
    rowClick = (record) => {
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
        console.log(e);
        if(e == undefined || e == null || e=='' ) {
           e = 0
        }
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
        this.setState({itemno: barcode},()=>{
            this.GetData()
        })
    }

    // 编辑
    Edit = record => {
         this.setState({editmodal: true,editrecord: record})
    }

    handleOk = () => {
        worksubmit.GetEmpolyInfo(this.state.editname).then(res => {
            if(res == undefined) return
            if(res.Success){
                let record = this.state.editrecord
                record.ADDOREDIT = 1
                record.CUSER_MODIFIED = this.state.editname
                localStorage.add('processInformation',record)
                if (process.env.NODE_ENV == 'development') {
                    this.RedirectTo('/App/WorkSubmit/ProduceEdit');
                } else {
                    this.setState({
                        editmodal:false

                    })
                    this.goToThirdPage("编辑", "/App/WorkSubmit/ProduceEdit");

                }
            } else {
                message.error(res.msg)
            }
        })
    }

    // 新增
    Add = record => {
        record.ADDOREDIT = 2
        localStorage.add('processInformation',record)
        if (process.env.NODE_ENV == 'development') {
            this.RedirectTo('/App/WorkSubmit/ProduceEdit');
        } else {
            this.goToThirdPage("编辑", "/App/WorkSubmit/ProduceEdit");
        }
        
    }

    //刷新数据
    Refresh() {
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
                                return  <Option key={index} value={ele.CWC_ID}>{`${ele.CWC_NO}|${ele.CWC_NAME}`}</Option>
                            })
                        }
                    </Select>
                </div>
                {/* <div style={{paddingTop: 10}}>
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
                </div> */}
                <div style={{paddingTop: 10}}>
                    <span >型号：</span>
                    <span>
                        {/* <Search placeholder="型号"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({itemno: e.target.value})})}
                            allowClear
                            style={{width:'80%'}}
                            enterButton
                        /> */}
                        <Input
                            // disabled
                            style={{ width: "80%", fontSize: 17 }}
                            value={this.state.itemno}
                            ref={ref => this.ItemNoInput = ref}
                            placeholder="请输入或扫描型号"
                            onPressEnter={(e) => { this.GetData() }}
                            onChange={(e => {this.setState({itemno: e.target.value})})}
                            allowClear
                            id={'ItemNoInput'}
                            suffix={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan() }} />}
                        />
                    </span>
                </div>
                <div style={{paddingTop: 10,paddingBottom:50}}>
                    <Table
                     
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y:'calc(100vh - 305px)'}}
                        bordered
                        // onRow={record => {
                        //     return {
                        //         onClick: event => {this.rowClick(event,record)}
                        //     }
                        // }}
                        // {...expandable}
                    />
                </div>
                <div style={{ position: "fixed", bottom: "0px", width: "100%",height:'50px' }}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total /20)}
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
                <Modal1
                    visible={this.state.editmodal}
                    onCancel={()=>this.setState({editmodal: false})}
                    // className='CSSMODAL'
                    // animationType="slide-up"
                    footer={
                        [
                            <Button onClick={()=>{this.setState({editmodal: false})}}>取消</Button>,
                            <Button type='primary' onClick={this.handleOk}>确定</Button>
                        ]
                    }
                    bodyStyle={{height: '100px', }}
                >
                    <Input
                        // disabled
                        style={{ width: "80%", fontSize: 17 }}
                        value={this.state.editname}
                        ref={ref => this.EditNameInput = ref}
                        placeholder="请输入员工号"
                        onChange={(e => {this.setState({editname: e.target.value})})}
                        allowClear
                    />
                </Modal1>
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



const WorkSubmitRecordCom = createForm()(WorkSubmitRecord);

export default connect( (arg) => {
    return { ...arg };
})(WorkSubmitRecordCom);