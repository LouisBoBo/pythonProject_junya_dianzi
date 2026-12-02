import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import {
     Table, Input, Button, message, Form,
    Select,Modal,DatePicker
} from 'antd';
import { Pagination, Icon, } from 'antd-mobile';
import * as proattdata from '../../../services/proattdata';
import Inherit from '../Inherit';
import { UserOutlined, AudioOutlined } from '@ant-design/icons';
import Search from 'antd/lib/input/Search';
import moment from 'moment';

const {Option} = Select
const { TextArea } = Input;

class ProAtt extends Inherit {
    constructor(props) {
        super(props)
        this.state = {
            
            data:[],
            current:1,
            length: 10,
            total:0,
            visible: false,
            itemlist: [],
            date:null,
            item:null,
            time:null,
            type:null,
            textarea: null,
            visible1: false,
            rowobj: {},
            date1:null,
            item1:null,
            time1:null,
            type1:null,
            textarea1: null,
            UserID: '',
            columns:[
                {
                    title: '审核状态',
                    dataIndex: 'CSTATUS',
                    key: 'CSTATUS',
                    align: 'center',
                    width: '35%',
                    render: (text,record) => {
                        let txt = ''
                        switch(record.CWORK_TYPE) {
                            case 0:
                                txt = "正常上班";
                                break;
                            case 1:
                                txt = "工作日加班";
                                break;
                            case 2:
                                txt = "周末加班";
                                break;
                            case 3:
                                txt = "节假日加班";
                                break;
                        }
                        return (
                        <div>
                            <div style={{background: text == 0?'red':'green',color: '#fff'}}>{text == 0 ?'待确认': '已确认'}</div>
                            <div>{moment(record.CWORK_DATE).format('YYYY-MM-DD')}</div>
                            <div>{record.CPROJECT_NAME}</div>
                            <div>{record.CWORK_TIME}人天</div>
                            <div>{txt}</div>
                        </div>
                        )
                    }
                },
               
                {
                    title: '日志',
                    dataIndex: 'CREMARK',
                    key: 'CREMARK',
                    align: 'center',
                },
                {
                    title: '操作',
                    dataIndex: 'ACTION',
                    key: 'ACTION',
                    width: '20%',
                    align: 'center',
                    render: (text,record) =>{
                        if(record.CSTATUS == 0) {
                            return (
                                <div>
                                    <div style={{color:'#fff',backgroundColor: 'green',width: '50px'}} onClick={() => this.Update(record)}>
                                        修改
                                    </div>
                                    <div style={{color:'#fff',backgroundColor: 'green',width: '50px', marginTop: 20}} onClick={() => this.Delete(record)}>
                                        删除
                                    </div>
                                </div>
                            )
                        }
                       
                    }
                },
            ],
        }
    }

    componentDidMount() {
        this.initUser(this)
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetUserInfo()
        };
        
    }
    //接收用户数据
    BackUser = (user) => {
        var data = user.split(",");
        global.constants.userName = data[0];
        //当前用户账号
        this.UserName = data[0];
    };
    //查询登录账号信息
    GetUserInfo = () => {
        proattdata.GetUserInfo({UserCode:this.UserName}).then(res => {
            if(res.data.length > 0) {
                this.setState({UserID: res.data[0].CID},() => {
                    this.loddata()
                })
            }
            console.log(res);
        })
    }
    //获取所有人天信息
    loddata = () => {
        
        let obj ={
            "UserID":this.state.UserID,  //102617032574589
            "PageIndex":this.state.current,
            "PageSize":this.state.length
        }
        proattdata.GetUserProjectWorkPage(obj).then(res=> {
            console.log('res',res);
            if(res == undefined) return
            let data = []
            if(res.data.length > 0) {
                res.data.forEach(element => {
                    data.push({...element,key: element.CID})
                });
            }
            this.setState({data: data,total:res.total})
        })  
    }
    //获取所有项目
    GetWorkItem = () => {
        let obj = {
            "Condition": "",
            "PageIndex": 1,
            "PageSize": 9999
        }
        proattdata.SearchProject(obj).then(res => {
            console.log('item',res);
            if(res == undefined) return
            console.log(typeof this.state.rowobj.CPROJECT_ID);
            if(this.state.rowobj != null) {
                this.setState({
                    itemlist: res.data,
                    date1:this.state.rowobj.CWORK_DATE,
                    item1:this.state.rowobj.CPROJECT_ID,
                    time1:this.state.rowobj.CWORK_TIME,
                    type1:this.state.rowobj.CWORK_TYPE,
                    textarea1: this.state.rowobj.CREMARK,
                })
            } else {
                this.setState({itemlist: res.data})
            }
           
        })
    }
    // 新增、修改、删除
    PostUpdate = (index) => {
        let obj = {}
        if(index == 1) {
            obj = {
                CUPDATE_TYPE: index,
                ...this.state.rowobj,
                CUPDATE_TYPE: index,
                CWORK_DATE: this.state.date1,
                CPROJECT_ID: this.state.item1,
                CWORK_TIME: this.state.time1,
                CWORK_TYPE: this.state.type1,
                CREMARK: this.state.textarea1,
            }
        } else if(index == 2) {
            obj = {
                CUPDATE_TYPE: index,
                CWORK_DATE: this.state.date,
                CPROJECT_ID: this.state.item,
                CWORK_TIME: this.state.time,
                CWORK_TYPE: this.state.type,
                CREMARK: this.state.textarea,
                CSTATUS: 0
            }
        }  else if(index == 3) {
            obj = {
                CUPDATE_TYPE: index,
                ...this.state.rowobj
            }
        }
       
        proattdata.UpdateUserProjectWorkLog([obj]).then(res => {
            console.log('update',res);
            if(res == undefined) return
            if(res.data.Success) {
                message.success(res.data.Content)
            } else {
                message.error(res.data.Content)
            }
            this.loddata()
        })
    }
    //点击新增
    btn =() => {
        this.setState({
            visible:true,
            date:moment(),
            item:null,
            time:null,
            type:null,
            textarea:null,
        },()=> {
            this.GetWorkItem()
        })
    }
    //点击修改按钮
    Update = (record) => {
        console.log('record',record);
        this.setState({
            visible1: true,
            rowobj: record,
           
        },() => {
            this.GetWorkItem()
        })
    }
    //点击删除
    Delete = (record) => {
        this.PostUpdate(3)
    }



    //新增----类型
    Worktype = (key) => {
        console.log('worktype',key);
        this.setState({type: key})
    }
    //新增----日期
    Workdate = (e,datetime) => {
        console.log('Workdate',e,datetime);
        this.setState({date: datetime})
    }
    //新增----项目
    Workitem = (e) => {
        console.log('Workitem',e);
        this.setState({item: e})
    }
    //新增----人天
    Worktime = (e) => {
        console.log('Worktime',e);
        this.setState({time: e})
    }
    //新增----日志
    WorkContent = (e) => {
        console.log('WorkContent',e);
        this.setState({textarea: e.target.value})
    }


    //修改----类型
    Worktype1 = (key) => {
        console.log('worktype',typeof key);
        this.setState({type1: key})
    }
    //修改----日期
    Workdate1 = (e,datetime) => {
        console.log('Workdate',e,datetime);
        this.setState({date1: datetime})
    }
    //修改----项目
    Workitem1 = (e) => {
        console.log('Workitem',e);
        this.setState({item1: e})
    }
     //修改----人天
    Worktime1 = (e) => {
        console.log('Worktime',e);
        this.setState({time1: e})
    }
    //修改----日志
    WorkContent1 = (e) => {
        console.log('WorkContent',e);
        this.setState({textarea1: e.target.value})
    }


    //新增----弹窗关闭
    onCancel = () => {
        this.setState({visible: false})
    }
    //修改----弹窗关闭
    onCancel1 = () => {
        this.setState({visible1: false})
    }


    //新增----弹窗确认
    onOk = () => {
        this.PostUpdate(2)
        this.setState({visible: false})
    }
    //修改----弹窗确认
    onOk1 = () => {
        this.PostUpdate(1)
        this.setState({visible1: false})
    }

    render() {
        return (
            <div>
                <div style={{height: 70,paddingTop: 20}}>
                    <Button type='primary' block onClick={this.btn}>新增</Button>
                </div>
                <Table 
                    columns={this.state.columns}
                    dataSource={this.state.data}
                    pagination={false}
                    bordered
                    scroll={{y: 450}}
                />
                <div className="pagination-container" style={{ position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total / 10)}
                        onChange={this.onChange}
                        pageSize={this.state.length}
                        current={this.state.current}
                        locale={{
                            prevText: (<span className="arrow-align" ><Icon type="left" />上一页</span>),
                            nextText: (<span className="arrow-align" >下一页<Icon type="right" /></span>),
                        }}
                    />
                </div>
                <Modal
                    title="新增人天信息"
                    visible={this.state.visible}
                    onCancel={() => this.onCancel()}
                    onOk={this.onOk}
                >
                    <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 50}}>
                        <div>日期</div>
                        <DatePicker style={{width: 150}} value={moment(this.state.date)} format={'YYYY-MM-DD'}  onChange={this.Workdate} />
                    </div>
                    <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 50}}>
                        <div>项目</div>
                        <Select 
                            style={{width: 150}}
                            onChange={this.Workitem}
                        >
                            {this.state.itemlist.length > 0 && this.state.itemlist.map(item => {
                                return <Option key={item.CID} value={item.CID}>{item.CPROJECT_NAME}</Option>
                            })}
                        </Select>
                    </div>
                    <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 50}}>
                        <div>人天</div>
                        <Select 
                            style={{width: 150}}
                            onChange={this.Worktime}
                        >
                            <Option key={0.25} value={0.25}>0.25人天</Option>
                            <Option key={0.5} value={0.5}>0.5人天</Option>
                            <Option key={0.75} value={0.75}>0.75人天</Option>
                            <Option key={1} value={1}>1人天</Option>
                        </Select>
                    </div>
                    <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 50}}>
                        <div>类型</div>
                        <Select 
                            style={{width: 150}}
                            onChange={this.Worktype}
                        >
                            <Option key={0} value={0}>正常上班</Option>
                            <Option key={1} value={1}>工作日加班</Option>
                            <Option key={2} value={2}>周末加班</Option>
                            <Option key={3} value={3}>节假日加班</Option>
                        </Select>
                    </div>
                    <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 100}}>
                        <TextArea onChange={this.WorkContent}  placeholder="日志" />
                    </div>
                </Modal>

                <Modal
                    title="修改人天信息"
                    visible={this.state.visible1}
                    onCancel={() => this.onCancel1()}
                    onOk={this.onOk1}
                >
                        <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 50}}>
                            <div>日期</div>
                            <DatePicker style={{width: 150}} value={moment(this.state.date1)} format={'YYYY-MM-DD'}  onChange={this.Workdate1} />
                        </div>
                       <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 50}}>
                            <div>项目</div>
                            <Select 
                                style={{width: 150}}
                                value={this.state.item1}
                                onChange={this.Workitem1}
                            >
                                {this.state.itemlist.length > 0 && this.state.itemlist.map(item => {
                                    return <Option key={item.CID} value={item.CID}>{item.CPROJECT_NAME}</Option>
                                })}
                            </Select>
                        </div>
                       <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 50}}>
                            <div>人天</div>
                            <Select 
                                style={{width: 150}}
                                value={this.state.time1}
                                onChange={this.Worktime1}
                            >
                                <Option key={0.25} value={0.25}>0.25人天</Option>
                                <Option key={0.5} value={0.5}>0.5人天</Option>
                                <Option key={0.75} value={0.75}>0.75人天</Option>
                                <Option key={1} value={1}>1人天</Option>
                            </Select>
                        </div>
                       <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 50}}>
                            <div>类型</div>
                            <Select 
                                style={{width: 150}}
                                value={this.state.type1}
                                onChange={this.Worktype1}
                            >
                                <Option key={0} value={0}>正常上班</Option>
                                <Option key={1} value={1}>工作日加班</Option>
                                <Option key={2} value={2}>周末加班</Option>
                                <Option key={3} value={3}>节假日加班</Option>
                            </Select>
                        </div>
                        <div style={{display: 'flex',flexDirection: 'row',justifyContent: 'space-around',alignItems: 'center',height: 100}}>
                            <TextArea value={this.state.textarea1} onChange={this.WorkContent1}  placeholder="日志" />
                        </div>
                </Modal>
            </div>
        )
    }
}

const ProAttComponent = createForm()(ProAtt);
export default connect( (arg) => {
    return { ...arg };
})(ProAttComponent);