import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table, Select, } from 'antd';
import { Pagination,Icon} from 'antd-mobile';
import * as equipcheckdata from '../../../services/equipcheckdata';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
var bool = false
let tasks = []  //手动任务选择的频次
class EquipNoCheck extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期 
            selectedRowKeys:[],//存储选中key
            selecteddata:[], //存储选中数据
            dataAll:[],//存储所有页的数据
            total: 0,
            current: 1,
            length: 10,
            dataSource:[],
            condition: '',
            workshop:'',
            optionList:[],
            defaultValue:'',//默认选中原因
            datas:[], //存储下拉框选项
            UserName:'',
            UserCode:'',
            columns:[
                {
                    title: '基本信息',
                    dataIndex: 'CWC_NO',
                    key: 'CWC_NO',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}>设备编号：<span style={{color:'#669999'}}>{record.CWC_NO}</span></div>
                                <div style={{textAlign: 'left'}}>设备名称：<span style={{color:'#669999'}}>{record.CWC_NAME}</span></div>
                                <div style={{textAlign: 'left'}}>模板：<span style={{color:'#669999'}}>{record.CTEMP_NAME}</span></div>
                            </div>
                        )
                    }
                },

                {
                    title: '基本信息',
                    dataIndex: 'CWC_NO',
                    key: 'CWC_NO',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div>
                                <div style={{textAlign: 'left'}}>任务：<span style={{color:'#669999'}}>{record.CTASK_TAG}</span></div>

                                <div style={{textAlign: 'left'}}>有效时间：<span style={{color:'#669999'}}>{`${moment(record.CTASK_STAND_TIME_S).format('YYYY-MM-DD HH:mm:ss')} ~ ${moment(record.CTASK_STAND_TIME_E).format('YYYY-MM-DD HH:mm:ss')}`}</span></div>
                                <div></div>
                                <div style={{textAlign: 'left'}}>模板：<span style={{color:'#669999'}}>{record.CTEMP_NAME}</span></div>
                            </div>
                        )
                    }
                },
               
                // {
                //     title: '任务',
                //     dataIndex: 'CTASK_TAG',
                //     key: 'CTASK_TAG',
                //     align: 'center',
                // },
                // {
                //     title: '有效时间',
                //     dataIndex: 'CTASK_STAND_TIME_S',
                //     key: 'CTASK_STAND_TIME_S',
                //     align: 'center',
                //     render: (text,record) => {
                //         return <div>{`${moment(record.CTASK_STAND_TIME_S).format('YYYY-MM-DD HH:mm:ss')} ~ ${moment(record.CTASK_STAND_TIME_E).format('YYYY-MM-DD HH:mm:ss')}`}</div>
                //     }
                // },
                {
                    title: '原因',
                    dataIndex: 'CREMARK',
                    key: 'CREMARK',
                    fixed:'right',
                    width:120,
                    align: 'center',
                    render: (text,record) => {
                        console.log(this.state.datas.find(v=>v.CDIC_CODE == text));
                        if(record.CREMARKSTATUS == 1) {
                            return <span style={{color: 'red'}}>{this.state.datas.length > 0 && this.state.datas.find(v=>v.CDIC_CODE == text).CDIC_NAME}</span>
                        } else {
                            // if(record.CREMARK)
                            return <Select
                            allowClear
                            style={{width: '100%'}}
                            key={record.CTASK_NO}
                            // value={record.CREMARK}
                            defaultValue={record.CREMARK }
                            onChange={e=>this.ChangeSelect(e,record)}
                        >
                            {
                                this.state.datas.length > 0 && this.state.datas.map(item => {
                                    return <Option key={item.CDIC_CODE} value={item.CDIC_CODE} >{item.CDIC_NAME}</Option>
                                })
                            }
                        </Select>
                        }
                        // return (

                        //     <div>
                        //         {
                        //             record.CREMARKSTATUS != 0 
                        //             ?<span style={{color: 'red'}}>{record.CREMARK}</span>
                        //             // ? <span style={{color: 'red'}}>{this.state.datas.length > 0 && this.state.datas.find(v=>v.CDIC_CODE == text).CDIC_NAME }</span>
                        //             :<Select
                        //                 allowClear
                        //                 style={{width: '100%'}}
                        //                 key={record.CTASK_NO}
                        //                 value={record.CREMARK}
                        //                 // defaultValue={this.state.datas.length > 0 ? this.state.datas[0].CDIC_CODE:'' }
                        //                 onChange={e=>this.ChangeSelect(e,record)}
                        //             >
                        //                 {
                        //                     this.state.datas.length > 0 && this.state.datas.map(item => {
                        //                         return <Option key={item.CDIC_CODE} value={item.CDIC_CODE} >{item.CDIC_NAME}</Option>
                        //                     })
                        //                 }
                        //             </Select>
                        //         }
                        //     </div>
                           
                        // )
                    }
                },
            ],
        }
    }

    ChangeSelect = (e,record) => {
        console.log(e,record);
        let arr = []
        let arr1 = []
        this.state.dataSource.forEach(item => {
            if(item.CTASK_NO == record.CTASK_NO) {
                item.CREMARK = e
                item.CREMARKSTATUS = 1
            }
            arr.push(item)
        })
        this.state.dataAll.forEach(item => {
            if(item.CTASK_NO == record.CTASK_NO) {
                item.CREMARK=e
                item.CREMARKSTATUS = 1
            }
            arr1.push(item)
        })
        console.log(arr1,arr);
        this.setState({dataAll: arr1,dataSource:arr})
    }

    

    componentWillMount() {
        
        
    }
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetWork()
        this.GetSelectData()
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
      
        //自动聚焦输入框
        // this.RequestFocus(() => {
        //     this.UserCodeInput.select();
        // })
        // this.GetData()
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().format('YYYY-MM-DD 08:00:00'),endTime:moment().format('YYYY-MM-DD 20:00:00')},()=>{
               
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
    //获取车间选项
    GetWork() {

        equipcheckdata.GetWcData().then(res => {
            if(res == undefined) return
            if(res.Success) {
                this.setState({optionList: res.data})
            }else {

            }
        })
    }
    //接收用户数据
    BackUser = (user) => {
        var data = user.split(",");
        global.constants.userName = data[0];
        //当前用户名
        this.UserName = data[1];
        this.UserCode = data[0];
    };
    //获取未检原因数据源
    GetSelectData = () =>{
        equipcheckdata.GetByParentCode().then(res => {
            if(res == undefined) return
            if(res.data.length > 0) {
                this.setState({datas: res.data,defaultValue:res.data[0].CDIC_CODE},()=>{
                    this.GetData()
                })
            }
        })
    }
    //获取记录
    GetData = () => {
        equipcheckdata.GetUnExecutedTasks(
            this.state.condition,
            this.state.startTime,
            this.state.endTime,
            this.state.current,
            this.state.length,
            this.state.workshop
        ).then((res) => {
            if(res == undefined) return
            console.log(res);
            if(res.Success) {
                let arr = []
                let arr1 = this.state.dataAll
                if(res.data.length > 0) {
                    res.data.forEach(element => {
                        // if(this.state.datas.length > 0 && element.CREMARK == null) {
                        //      element.CREMARK= this.state.datas[0].CDIC_CODE
                        // }

                        if(element.CREMARK != null) {
                            
                            element.CREMARKSTATUS = 1
                        } else {
                            element.CREMARK = this.state.defaultValue
                            element.CREMARKSTATUS = 0
                        }
                        // console.log(element);
                        arr.push({...element,key: element.CTASK_NO})
                        
                        if(arr1.length > 0) {
                            if(!arr1.some(item => item.CTASK_NO  == element.CTASK_NO)) {
                                arr1.push({...element,key: element.CTASK_NO})
                            }
                        }else {
                            arr1.push({...element,key: element.CTASK_NO})
                        }
                       
                    });
                }
                console.log(arr,arr1);
                this.setState({dataSource: [...arr],total:res.total,dataAll: [...arr1]})
            }
        })
    }
    //获取开始时间
    onChange1 = (value, dateString) => {
        this.setState({startTime: dateString,current:1},() => {
            
            this.GetData()
        })
    };
    //获取结束时间
    onChange2 = (value, dateString) => {
        this.setState({endTime: dateString,current:1},() => {
            this.GetData()
        })
    };
    //确定选择的开始时间
    onOK = (value) => {
        this.setState({startTime: moment(value).format('YYYY-MM-DD HH:mm')},() => {
            this.GetData()
        })
    }
    //确定选择的结束时间
    onOK1 = (value) => {
        this.setState({endTime: moment(value).format('YYYY-MM-DD HH:mm')},() => {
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
    //checkbox选择变化
    onSelectChange = (keys) => {
        tasks=keys
        // console.log('选择',keys,tasks);
        console.log('选择',keys,this.state.selectedRowKeys);
        if(!bool) {
            let selectarr = [...new Set([...this.state.selectedRowKeys,...keys])]
            let arr = this.state.selecteddata
            let arr1 = []
            if(keys.length > 0) {
                
                if(this.state.dataSource.length > 0) {
                    this.state.dataSource.forEach(ele => {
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
        // console.log('单选',tasks);
        if(!selected) {
            const index = this.state.selectedRowKeys.findIndex(item => item === record.CTASK_NO )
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
                unSelectedobj[item.CTASK_NO] = item.CTASK_NO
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
    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetData()
        })
    }
    //提交
    confirm = () => {
        console.log(this.state.dataAll);
        let json = []
        if(this.state.selecteddata.length < 0) {
            message.info('请选择数据')
            return
        }
        this.state.dataAll.forEach(item => {
            this.state.selecteddata.forEach(ele => {
                if(item.CTASK_NO == ele.CTASK_NO) {
                    console.log('reddd',item.CREMARK);
                    json.push({
                        CID: item.CTASK_NO,
                        CREMARK: item.CREMARK,
                        CREAL_NAME:this.UserName
                    })
                }
            })
        })
        console.log(json);
        equipcheckdata.SubmitRemark(json).then(res => {
            if(res.Success) {
                message.success(res.msg)
                this.setState({selectedRowKeys: [],selecteddata: []})
                this.GetData()
            }
        })
    }

    FormateData = () => {
        this.state.current = 1 
        this.GetData()
    }

    //选择车间回调函数
    ChangeSelect1 = (e)=>{
        console.log('workshop',e);
        this.setState({workshop: e},()=>{
            this.GetData()
        })
    }
    //车间下拉框可搜索时输入的内容
    SelectSearch = (e) => {
        console.log('selectsearch',e);
    } 
    //补录
    remedy = () => {
        if (tasks.length <= 0) {
            message.error({
                content: '请选择任务',
                style: {
                    marginTop: '20vh'
                }
            })
            return
        }
        // this.UserCode,this.UserName
        localStorage.setItem('equipcheckusercode', this.UserCode)
        localStorage.setItem('equipcheckusername', this.UserName)
        localStorage.setItem('equipcheckcode', '补录')
        localStorage.setItem('equipcheckimplement', JSON.stringify(tasks))
        localStorage.setItem('equipchecktype', 'Remedy')
        // localStorage.setItem('equipcheckwcid', this.state.implementobj.CWC_ID)
        // localStorage.setItem('equipchecktempno', this.state.implementobj.CTEMP_NO)
        try {
            if (process.env.NODE_ENV == 'development') {
                this.RedirectTo('/App/EquipCheck/EquipCheck');
            } else {
                this.goToSecondPage("填写明细", "/App/EquipCheck/EquipCheck");
            }
        }
        catch (exception) {
            Toast.info(exception.toString());
        }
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
                <div style={{ paddingTop:20, display: 'flex', alignItems: 'center',justifyContent: 'center'  }}>
                    <div >选择车间：</div>
                    <Select
                        allowClear
                        showSearch
                        optionFilterProp="children"
                        style={{width: '75%'}}
                        onChange={e=>this.ChangeSelect1(e)}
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
                <div style={{ paddingTop:20, display: 'flex', alignItems: 'center',justifyContent: 'center'  }}>
                    <div>搜索条件：</div>
                    <Input.Search placeholder="设备编号和名称"
                        onSearch={(value) => { this.FormateData() }}
                        onChange={(e => {this.setState({condition: e.target.value})})}
                        enterButton
                        allowClear
                        style={{width: '75%'}}
                    />
                </div>
                <div style={{paddingTop: 20,paddingBottom:100}}>
                    <Table 
                        dataSource={this.state.dataSource} 
                        columns={this.state.columns} 
                        size="middle" 
                        scroll={{x: 600,y: 450}}
                        rowKey='CTASK_NO'
                        rowSelection={{
                            type: 'checkbox',
                            selectedRowKeys: this.state.selectedRowKeys,
                            onChange: (keys)=>this.onSelectChange(keys),
                            onSelect: (record,selected)=>this.onSelect(record,selected),
                            onSelectAll: (e,v,n)=>this.onSelectAll(e,v,n)
                        }}
                        pagination={false}
                        
                    />
                </div>
                <div style={{ position: "fixed", bottom: "0px", width: "100%",height:'100px' }}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total / 10)}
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
                    <Button style={{height:'50px',width:'50%'}} block onClick={this.remedy}>补录</Button>
                    <Button type='primary' style={{height:'50px',width:'50%'}} block onClick={this.confirm}>提交</Button>
                </div>
            </div>
        )
    }
}

const EquipNoCheckCom = createForm()(EquipNoCheck);

export default connect( (arg) => {
    return { ...arg };
})(EquipNoCheckCom);