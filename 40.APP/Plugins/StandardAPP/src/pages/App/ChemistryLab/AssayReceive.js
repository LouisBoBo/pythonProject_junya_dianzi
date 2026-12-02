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
var bool = false
class AssayReceive extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: 0,  //工序
            equip: 0, //设备
            flag:false,
            selectList:[],//工序选项
            equipList:[],//设备选项
            selectedRowKeys:[],//存储选中key
            current: 1, //当前页
            length: 5, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            selecteddata: [],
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
                    dataIndex: 'CWC_NO',
                    key: 'CWC_NO',
                    align: 'center',
                    render:(text,record) => {
                        return (
                            <div >
                                 <div style={{textAlign: 'left'}}>任务有效期：<span style={{color:'#669999'}}>{`${moment(record.CTASK_STAND_TIME_S).format('YYYY/MM/DD HH:mm:ss')}~~~${moment(record.CTASK_STAND_TIME_E).format('YYYY/MM/DD HH:mm:ss')}`}</span></div> 
                                <div style={{textAlign: 'left'}}>化验时间：<span style={{color:'#669999'}}>{record.CASSAY_TIME == null?'':moment(record.CASSAY_TIME).format('YYYY/MM/DD HH:mm:ss')}</span></div>
                                <div style={{textAlign: 'left'}}>接收时间：<span style={{color:'#669999'}}>{record.CCHECK_TIME == null?'':moment(record.CASSAY_TIME).format('YYYY/MM/DD HH:mm:ss')}</span></div>                    
                            </div>
                        )
                    }
                },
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
            ],
        }
    }

    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetWcLikeData()
        this.GetMtLikeData()
        this.GetData()
    };
    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        // 时间
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().format('YYYY-MM-DD 08:00:00'),endTime:moment().format('YYYY-MM-DD 20:00:00')},()=>{
                // this.GetWcLikeData()
                // this.GetMtLikeData()
                // this.GetData()
             
            })
         } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(1,'day').format('YYYY-MM-DD 20:00:00'),
                endTime:moment().format('YYYY-MM-DD 08:00:00')
            },()=>{
             
            })
         } else if(new Date().getHours() > 20){
            this.setState({
                startTime: moment().format('YYYY-MM-DD 20:00:00'),
                endTime:moment().add(1,'day').format('YYYY-MM-DD 08:00:00')
            },()=>{
              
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
        console.log('获取数据')
        ChemistryLab.GetReceiveData(
            this.state.equip,
            this.state.process,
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
                console.log(arr, res)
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
        // console.log(current);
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
        if(e === undefined || e === null || e===''){
            e = 0
        }
        console.log(e);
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
            e = 0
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
    // 搜索按钮
    searchBtn = () => {
        this.GetData()
    }

    // 接收
    receive = () =>{
        if(this.state.selectedRowKeys.length <= 0) {
            message.error('请选择数据')
            return
        }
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
                }
            )
        })
        ChemistryLab.SaveReceiveData(json).then(res =>{
           if(res.Success){
             message.success(res.msg)
             this.setState({
                selectedRowKeys: [],
                selecteddata: [],
                temp:'',//模板
                equip:0,  //设备
                process:0,  //药缸
                current:1,
            },()=>{
                this.GetWcLikeData()
                this.GetData()
            })
           }
        })

                // this.GetData()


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
                            // console.log(option.children.includes(input));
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
                <Button style={{width: '100%',marginTop: '2vh'}} type="primary"  icon={<SearchOutlined />} onClick={this.searchBtn}/>

                <div style={{paddingTop: 10}}>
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
                            onChange: (keys)=>this.onSelectChange(keys),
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
                        <Button type='primary' disabled={this.state.flag} style={{height:'50px'}} block onClick={this.receive}>接收</Button>       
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



const AssayReceiveCom = createForm()(AssayReceive);

export default connect( (arg) => {
    return { ...arg };
})(AssayReceiveCom);