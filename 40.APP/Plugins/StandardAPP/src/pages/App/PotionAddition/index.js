import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { SearchOutlined } from '@ant-design/icons';
import { Button,Input, message,DatePicker,Table,Select,InputNumber,Spin } from 'antd';
// import debounce from 'lodash.debounce';
import {  View} from 'antd-mobile';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as Api from './Api';
// import scanurl from '../../../../assets/img/scan.png'
import moment  from 'moment';
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
const sday = moment().subtract(1,'day').format(dateFormat);
const eday = moment().format(dateFormat);
import Inherit from '../Inherit';
var bool = false

class PotionAddition extends Inherit {
    constructor(props) {
        super(props)

        this.state = {
            selectedRowKeys:[],//存储选中key
            selecteddata:[], //存储选中数据
            current: 1, //当前页
            length: 5, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            workCenter:'', //工作中心
            workCenterData:[], //工作中心下拉框
            timer:null,
            medicine:'',
            medicineData:[], //药水缸下拉框
            testItemData:[], //化验项目
            testItem:'', //化验
            classes:'',
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            spinning: false,

        }
    }



    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().format('YYYY-MM-DD 08:00:00'),endTime:moment().format('YYYY-MM-DD 20:00:00')},()=>{
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetWcLikeData()
                    this.GetAll()
                };
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
              
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetWcLikeData()
                    this.GetAll()
                };
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
              
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetWcLikeData()
                    this.GetAll()
                };
            })
        }
        this.GetWcLikeData()
       
    }
    workCenterChange=(e)=>{
      if (e === undefined) {
        e = ''
      }
      this.setState({workCenter:e},()=>{
        this.GetMtLikeData()
        this.GetAll()
    })
    }

        //获取开始时间
        onChange1 = (value, dateString) => {
            this.setState({startTime: dateString},() => {
                this.GetAll()
            })
        };
        //获取结束时间
        onChange2 = (value, dateString) => {
            this.setState({endTime: dateString},() => {
                this.GetAll()
            })
        };
        //确定选择的开始时间
        onOK = (value) => {
            this.setState({startTime: moment(value).format('YYYY-MM-DD HH:mm:ss')},() => {
                this.GetAll()
            })
        }
        //确定选择的结束时间
        onOK1 = (value) => {
            this.setState({endTime: moment(value).format('YYYY-MM-DD HH:mm:ss')},() => {
                this.GetAll()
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

    //获取记录
    GetAll = () => {
        this.setState({spinning:true})
        Api.GetAll(
            this.state.workCenter == '' ? 0 : this.state.workCenter,
            this.state.medicine == '' ? 0 : this.state.medicine,
            this.state.classes,
            this.state.testItem,
            this.state.startTime,
            this.state.endTime,
            this.state.current,
            this.state.length
        ).then(res => {
            if(res == undefined) return
            this.setState({spinning:false})
            if(res.Success) {
                let arr = []
                if(res.data.length > 0) {
                    res.data.forEach(element => {
                        arr.push({...element,key: element.CID})
                    });
                }
                this.setState({data: arr,total:res.total,})
            }
        })
    }

    // 获取工作中心
    GetWcLikeData = ()=>{
       Api.GetWcLikeData(this.state.workCenter).then(res=>{
           if (res.Success) {
            this.setState({
                workCenterData:res.data
            })
           }
       })
    }

    // 获取化验项目
    GetAssayItem=()=>{
        Api.GetAssayItem(this.state.medicine ? this.state.medicine : '0').then(res=>{
            if (res.Success) {
                this.setState({testItemData:res.data})
                // this.testItemData 
            }
        })
    }

    
   

    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetAll()
        })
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

    pass = (index)=>{
        if(this.state.selectedRowKeys.length <= 0) {
            message.error('请选择数据')
            return
        }

        Api.UpdateInsepectData(this.state.selecteddata).then(res => {
            if(res.Success){
                message.success(res.msg)
                this.setState({
                    selectedRowKeys:[],//存储选中key
                    selecteddata:[], //存储选中数据
                    current: 1, //当前页
                    length: 5, // 每页条数
                    total: 0,//总条数
                    data:[], //表格数据
                    workCenter:0, //工作中心
                    workCenterData:[], //工作中心下拉框
                    timer:null,
                    medicine:0,
                    medicineData:[], //药水缸下拉框
                    testItemData:[], //化验项目
                    testItem:'', //化验
                    classes:'',
                    startTime: sday, //开始日期
                    endTime: eday, //结束日期
                },()=>{
                    this.GetAll()
                    this.GetWcLikeData()
                })
            }
        })
    }

    init = () => {
        this.columns = [
            {
                title: '基本信息',
                dataIndex: 'CRECEIVING_NO',
                key: 'CRECEIVING_NO',
                align: 'center',
                render:(text,record) => {
                    return (
                        <div >
                            <div style={{textAlign: 'left'}}>工作中心：<span style={{color:'#669999'}}>{record.CWC_NAME}</span></div>
                            <div style={{textAlign: 'left'}}>药水杠：<span style={{color:'#669999'}}>{record.CMEDICINE_TANK_NAME}</span></div>
                            <div style={{textAlign: 'left'}}>化验项目：<span style={{color:'#669999'}}>{record.CTEMPLATE_ITEM_NAME}</span></div>
                            <div style={{textAlign: 'left'}}>化验值：<span style={{color:'#669999'}}>{record.CINPUT_VALUE}</span></div>
                        </div>
                    )
                }
            },
            {
                title: '基本信息',
                dataIndex: 'CRECEIVING_NO',
                key: 'CRECEIVING_NO',
                align: 'center',
                render:(text,record) => {
                    return (
                        <div >
                             <div style={{textAlign: 'left'}}>警示范围：<span style={{color:'#669999'}}>{`${record.CALARM_MIN_VALUE}~${record.CALARM_MAX_VALUE}`  }</span></div>
                            <div style={{textAlign: 'left'}}>工艺范围：<span style={{color:'#669999'}}>{`${record.CSTANDARD_MIN_VALUE}~${record.CSTANDARD_MAX_VALUE}`}</span></div>
                            <div style={{textAlign: 'left'}}>补加量：<span style={{color:'#669999'}}>{record.CREPLENISHMENT}</span></div>
                            <div style={{textAlign: 'left'}}>化验结果：<span style={{color:'#669999'}}>{record.CRESULT == '0' ? '异常' :(record.CRESULT == '1' ? '正常' : '')}</span></div>
                            <div style={{textAlign: 'left'}}>化验时间：<span style={{color:'#669999'}}>{moment(record.CASSAY_TIME).format('YYYY-MM-DD HH:mm:ss') }</span></div>
                        </div>
                    )
                }
            }

           
        ]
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
        this.setState({condition: barcode},()=>{
            this.GetAll()
        })
    }

    searchWorkCenetr = (e) =>{
        clearTimeout(this.state.timer)
        this.setState({
            timer: setTimeout(() => {
                this.setState({workCenter:e},()=>{
                    this.GetWcLikeData()
                 }) 
            }, 1000)
        })
    }

    // 获取药水缸下拉
    GetMtLikeData=()=>{
        if (!this.state.workCenter)  return
        Api.GetMtLikeData(this.state.medicine,this.state.workCenter).then(res=>{
            if (res.Success) {
                this.setState({medicineData:res.data})
            }
        })
    }

    medicineChange=(e)=>{
        if (e === undefined) {
            e = ''
        }
        this.setState({medicine:e},()=>{
            this.GetAssayItem()
            this.GetAll()
        })
    }

    testItemChange=(e)=>{
        if (!e) {
            e=''
        }
        this.setState({testItem:e},()=>{
            this.GetAll()
        })
    }
    


    render() {
        this.init()
        return (
            <div style={{fontSize: 17,backgroundColor:'#fff',padding:10,}}>
                <div style={{height: '80vh',overflow: 'scroll'}}>
                    <div
                        style={{
                        display: "flex",
                        justifyContent: "space-around",
                        alignItems: "center",
                        paddingTop:7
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
                                format: 'HH:mm:ss',
                            }}
                        />
                        到:
                        <DatePicker
                            placeholder="结束时间"
                            showTime={{
                                format: 'HH:mm:ss',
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

                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center', paddingTop:7}}>
                        <View style={{  width: "35%",fontSize:18 }} >工作中心：</View>
                        <Select
                            style={{ width: "65%", }}
                            value={this.state.workCenter}
                            allowClear
                            showSearch
                            filterOption={(input, option) =>{
                                    return option.children.includes(input)
                                }  
                            }
                            optionFilterProp="children"
                            onChange={(e)=>this.workCenterChange(e)}
                            onSearch={e=>this.searchWorkCenetr(e)}
                        >
                            {
                                this.state.workCenterData.length > 0 && this.state.workCenterData.map(item => {
                                    return <Select.Option  
                                    value={item.CID}>{item.CWC_NAME}</Select.Option>
                                })
                            }
                            
                        </Select>
                    </View>

                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center', paddingTop:5}}>
                        <View style={{  width: "35%",fontSize:18 }} >药水缸：</View>
                        <Select
                            style={{ width: "65%", }}
                            value={this.state.medicine}
                            allowClear
                            showSearch
                            filterOption={(input, option) =>{
                                    return option.children.includes(input)
                                }  
                            }
                            optionFilterProp="children"
                            onChange={(e)=>this.medicineChange(e)}
                        >
                            {
                                this.state.medicineData.length > 0 && this.state.medicineData.map(item => {
                                    return <Select.Option  
                                    value={item.CID}>{item.CMEDICINE_TANK_NAME}</Select.Option>
                                })
                            }
                            
                        </Select>
                    </View>


                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center', paddingTop:7}}>
                        <View style={{  width: "35%",fontSize:18 }} >化验项目：</View>
                        <Select
                            style={{ width: "65%", }}
                            allowClear
                            showSearch
                            value={this.state.testItem}
                            filterOption={(input, option) =>{
                                    return option.children.includes(input)
                                }  
                            }
                            optionFilterProp="children"
                            onChange={(e)=>this.testItemChange(e)}
                        >
                            {
                                this.state.testItemData.length > 0 && this.state.testItemData.map(item => {
                                    return <Select.Option  
                                    value={item.CTEMPLATE_ITEM_NAME}>{item.CTEMPLATE_ITEM_NAME}</Select.Option>
                                })
                            }
                            
                        </Select>
                    </View>


                    <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center', paddingTop:7}}>
                        <View style={{  width: "35%",fontSize:18 }} >班次：</View>
                        <Select
                            style={{ width: "65%", }}
                            allowClear
                            showSearch
                            value={this.state.classes}
                            filterOption={(input, option) =>{
                                    return option.children.includes(input)
                                }  
                            }
                            optionFilterProp="children"
                            onChange={(e)=>this.setState({classes:e},()=>{
                                this.GetAll()
                            })}
                        >
                              <Select.Option  value='白班'>白班</Select.Option>
                              <Select.Option  value='晚班'>晚班</Select.Option>
                       
                        </Select>
                    </View>




                    <div style={{paddingTop: 10}}>
                        <Table
                            columns={this.columns}
                            dataSource={this.state.data}
                            size='small'
                            pagination={false}
                            scroll={{y: 400}}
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

                <div 
                    style={{position: 'absolute',
                        top: '40%', 
                        left: '42%'}}
                >
                    <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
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
                    <Button type="primary" block onClick={()=>this.pass()}>
                     确认
                    </Button>
                    </div>
                    
                </div>
            </div>
        )
    }
}



const PotionAdditionCom = createForm()(PotionAddition);

export default connect( (arg) => {
    return { ...arg };
})(PotionAdditionCom);