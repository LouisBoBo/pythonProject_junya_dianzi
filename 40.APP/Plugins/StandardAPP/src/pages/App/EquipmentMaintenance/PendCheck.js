import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { Button,Input, message,DatePicker,Table,Select,Spin } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as PendCheck from '../../../services/MaintenPendCheck';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm:ss"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
const {Option} = Select
var bool = false

class pendCheck extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime:'',
            open1:false,
            endTime:'',
            startTime1:'',
            endTime1:'',
           objRow:{},
            process:'',//车间
            processList:[],//车间下拉选项
            temp:'',//模板
            equip:'',//设备
            selectedRowKeys:[],//存储选中key
            selecteddata:[], //存储选中数据
            open: false,//
            remark: '',//备注
            remarkList:[],
            spinning:false,
            flag:false,
            current: 1, //当前页
            length: 5, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '模板名称',
                    dataIndex: 'CINSPECT_TYPE',
                    key: 'CWC_NO',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>模板名称：<span style={{color:'#669999'}}>{record.CTEMP_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>任务有效时间：
                                    <span style={{color:'#669999'}}>
                                        {`${moment(record.CTASK_STAND_TIME_S).format('YYYY/MM/DD HH:mm:ss')}~~${moment(record.CTASK_STAND_TIME_E).format('YYYY/MM/DD HH:mm:ss')}`}
                                    </span>
                                    
                                </div>
                            </div>
                        )
                    }
                },
                {
                    title: '任务',
                    dataIndex: 'CINSPECT_TIME',
                    key: 'CWC_NO',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                <div style={{textAlign: 'left'}}>设备编号：<span style={{color:'#669999'}}>{record.CWC_NO}</span></div>
                                <div style={{textAlign: 'left'}}>设备名称：<span style={{color:'#669999'}}>{record.CWC_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>任务：<span style={{color:'#669999'}}>{record.CTASK_TAG}</span></div>
                                
                                
                            
                            </div>
                        )
                    }
                },
            ],
        }
    }

    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetWcData()
        this.GetWaitingTasks()
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        //接收服务中间件IP
      
        if(process.env.NODE_ENV == 'development'){
            this.GetWcData()
            this.GetWaitingTasks()
        }
        
    }
    //不执行原因
    GetByParentCode = () => {
        PendCheck.GetByParentCode().then(res => {
            if(res == undefined) return
            if(res.Success) {
                this.setState({remarkList:res.data})
            }
        })
    }
    rowClick = () =>{

    }
     //获取记录
    GetWaitingTasks = () => {
        PendCheck.GetWaitingTasks(
            this.state.temp,
            this.state.process,
            this.state.equip,
            this.state.current,
            this.state.length
        ).then(res => {
            if(res == undefined) return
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

    //获取模板
    GetWcData = (value) => {
        //调用接口前清空数据, 出现加载icon
        this.setState({
            processList: [],
            spinProcess: true
        })
        PendCheck.GetWcData(value).then(res => {
            this.setState({spinProcess: false})
            if(res == undefined) return
            if(res.Success) {
                this.setState({processList: res.data})
            }
        })
    }

    //选择车间
    processChange = (value) =>{
        this.setState({process:value,current:1},() => {
            this.GetWaitingTasks()
        })
    }

    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetWaitingTasks()
        })
    }

    //checkbox选择变化
    onSelectChange = (keys,record) => {
       this.setState({objRow:record})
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
            this.setState({selectedRowKeys: selectarr,selecteddata: res},()=>{
                console.log()
            })
        } else {
            bool = false
        }
        
       
    }

    //单选
    onSelect = (record,selected) => {
       
      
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
    //不执行维护
    pass = ()=>{
        if(this.state.selectedRowKeys.length <= 0) {
            message.error('请选择数据')
            return
        }
        this.setState({open:true},()=>{
            this.GetByParentCode()
        })
    }
    pass1 = ()=>{
        
        if(this.state.selectedRowKeys.length > 0) {
            this.setState({open1:true},()=>{
               
                this.setState({
                    startTime: moment(this.state.objRow[0].CTASK_STAND_TIME_S).format(dateFormat) ,
                    endTime:moment(this.state.objRow[0].CTASK_STAND_TIME_E).format(dateFormat) ,
                    startTime1:moment(this.state.objRow[0].CTASK_STAND_TIME_S).format(dateFormat) ,
                    endTime1:moment(this.state.objRow[0].CTASK_STAND_TIME_E).format(dateFormat) ,
                })
              
            })
          
        }else{
            message.error('请选择数据')
           
        }
       
    }
    onChange1(value){
console.log(value);
var arr=moment(value._d).format(dateFormat) 
this.setState({startTime1:arr})
    }
    onChange2(value){
        console.log(value);
        var arr=moment(value._d).format(dateFormat) 
        this.setState({endTime1:arr})
            }
    onClose = () =>{
        this.setState({open:false,remark:''})
    }
    onClose1 = () =>{
        this.setState({open1:false})
    }
    postData1=()=>{
        console.log(this.state.objRow[0]);
        const json = {
            CID: this.state.objRow[0].CID,
            StartTime: this.state.startTime1,
            EndTime: this.state.endTime1,
          };
          console.log(json);
          PendCheck.SubmitChangeTime(json).then(res=>{
            if(res.Success){
                message.success(res.msg)
                this.setState({open1:false})
                this.GetWaitingTasks()
            }
          })
    }

    postData = () => {
        if(!this.state.flag){
            this.setState({flag: true})
            setTimeout(() => {
                this.setState({flag: false})
            }, 5000);
        }
        let json = []
        this.state.selectedRowKeys.forEach(item => {
            json.push(
                {
                    "CID":item,
                    "CREMARK":this.state.remark
                }
            )
        })
        this.setState({spinning:true})
        PendCheck.SubmitWaitingRemark(json).then(res => {
            this.setState({spinning:false})
            if(res.Success) {
                message.success(res.msg)
                this.setState({
                    selectedRowKeys: [],
                    selecteddata: [],
                    remark:'',
                    open:false, 
                    temp:'',//模板
                    equip:'',
                    process:'',
                    processList:[],
                    current:1,
                },()=>{
                    this.GetWcData()
                    this.GetWaitingTasks()
                })
                
            }
        })
    }

    


    render() {
        return (
            <div style={{fontSize: 17}}>
            
                <div style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                    <div style={{fontSize:18 }} >车间：</div>
                    <Select
                        id='processSelect'
                        allowClear
                        showSearch
                        style={{ width: "75%", }}
                        value={this.state.process}
                        optionFilterProp="children"
                        onChange={e=>this.processChange(e)}
                        filterOption={(input, option) =>{
                            console.log(option.children.includes(input));
                                return option.children.includes(input)
                            }  
                        }
                        onSearch={this.ChangeSearch}
                    >
                        {
                            this.state.processList.length > 0 && this.state.processList.map((item,index) => {
                                return <Select.Option key={index}  value={item.Code}>{item.Name}</Select.Option>
                            })
                        }
                        
                    </Select>
                </div>
                <div style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                    <div style={{  fontSize:18 }} >模板：</div>
                    <Search
                        onSearch={(value) => { this.setState({current:1},()=>{this.GetWaitingTasks()})  }}
                        onChange={(e => {this.setState({temp: e.target.value})})}
                        allowClear
                        style={{width:'80%'}}
                        enterButton
                    />
                </div>
                <div style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'left',paddingTop:10}}>
                    <div style={{  fontSize:18 }} >设备：</div>
                    <Search
                        onSearch={(value) => { this.setState({current:1},()=>{this.GetWaitingTasks()}) }}
                        onChange={(e => {this.setState({equip: e.target.value})})}
                        allowClear
                        style={{width:'80%'}}
                        enterButton
                    />
                </div>
                <div style={{paddingTop: 10,paddingBottom:100}}>
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y: 600}}
                        bordered
                        rowSelection={{
                            type: 'checkbox',
                            selectedRowKeys: this.state.selectedRowKeys,
                            onChange: (keys,record)=>this.onSelectChange(keys,record),
                            onSelect: (record,selected)=>this.onSelect(record,selected),
                            onSelectAll: (e,v,n)=>this.onSelectAll(e,v,n)
                        }}
                        onRow={record => {
                            return {
                                onClick: event => {this.rowClick(event,record)}
                            }
                        }}
                    />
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

<Button type='primary' disabled={this.state.flag} style={{height:'50px'}}  onClick={this.pass1}>保养时间变更</Button>
                        <Button type='primary' disabled={this.state.flag} style={{height:'50px'}}  onClick={this.pass}>不执行维护</Button>
                     

</div>   
                </div>
                <Modal
                    visible={this.state.open}
                    transparent
                    maskClosable={false}
                    onClose={this.onClose}
                    title="不执行任务"
                    footer={
                        [
                            { text: '取消', onPress: () => { this.onClose() } },
                            { text: '确定', onPress: () => { this.postData() } }
                        ]
                    }
                >
                    <div>
                        <span>原因：</span>
                        <Select
                            style={{ width: "75%", }}
                            value={this.state.remark}
                            optionFilterProp="children"
                            onChange={e=>this.setState({remark:e})}
                        >
                            {
                                this.state.remarkList.length > 0 && this.state.remarkList.map((item,index) => {
                                    return <Select.Option key={index}  value={item.CDIC_CODE}>{item.CDIC_NAME}</Select.Option>
                                })
                            }
                            
                        </Select>
                    </div>
                    
                </Modal>
                <Modal
                style={{width:'550px'}}
                    visible={this.state.open1}
                    transparent
                    maskClosable={false}
                    onClose={this.onClose}
                    title="保养时间变更"
                    footer={
                        [
                            { text: '取消', onPress: () => { this.onClose1() } },
                            { text: '确定', onPress: () => { this.postData1() } }
                        ]
                    }
                >
                    <div style={{display:'flex',}}>
                        <span>原有时间：</span>
                    <DatePicker
                        placeholder="开始时间"
                       
                        disabledDate={(startValue) => this.disabledStartDate(startValue)}
                        value={moment(this.state.startTime, dateFormat)}
                        disabled={true}
                        allowClear={false}
                        format={dateFormat}
                        showTime={{
                            format: 'HH:mm',
                        }}
                    />&nbsp;&nbsp;
                     <DatePicker
                        placeholder="结束时间"
                        
                       disabled={true}
                        value={moment(this.state.endTime, dateFormat)}
                       
                        format={dateFormat}
                        showTime={{
                            format: 'HH:mm',
                        }}
                    />
                       
                    </div><br/>
                    <div style={{display:'flex',}}>
                    <span>变更时间：</span>
                    <DatePicker
                        placeholder="开始时间"
                        onChange={(value, dateString) =>
                            this.onChange1(value, dateString)
                        }
                        
                        value={moment(this.state.startTime1, dateFormat)}
                        onOk={ this.onOK }
                        allowClear={false}
                        format={dateFormat}
                        showTime={{
                            format: 'HH:mm',
                        }}
                    />&nbsp;&nbsp;
                     <DatePicker
                        placeholder="结束时间"
                        onChange={(value, dateString) =>
                            this.onChange2(value, dateString)
                        }
                     
                        value={moment(this.state.endTime1, dateFormat)}
                        onOk={ this.onOK }
                        allowClear={false}
                        format={dateFormat}
                        showTime={{
                            format: 'HH:mm',
                        }}
                    />
                       
                    </div>
                    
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



const PendCheckCom = createForm()(pendCheck);

export default connect( (arg) => {
    return { ...arg };
})(PendCheckCom);