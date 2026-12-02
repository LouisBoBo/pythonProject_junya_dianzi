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

class ProAttConfirm extends Inherit {
    constructor(props) {
        super(props)
        this.state = {
            rowkeys:[],
            rows: [],
            data:[],
            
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
                    title: '人员',
                    dataIndex: 'CUSER_NAME',
                    key: 'CUSER_NAME',
                    align: 'center',
                },
            ],
        }
    }

    componentDidMount() {
        this.initUser(this)
         //接收服务中间件IP
         ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.loddata()
        };
        
    }
    //获取所有人天信息
    loddata = () => {
        let obj ={
            "CUSER_ID":102809048702256,

        }
        proattdata.GetSelfManageProjectNotConfirmWork(obj).then(res=> {
            console.log('res',res);
            if(res == undefined) return
            let data = []
            if(res.data.length > 0) {
                res.data.forEach(element => {
                    data.push({...element,key: element.CID})
                });
            }
            this.setState({data: data})
        })  
    }

    //批量提交确认
    confirm = () => {
        // proattdata.ConfirmProjectUserWork(this.state.rows).then(res => {
        //     console.log('post',res);
        // })
    }
    render() {
        const rowSelection = {
            onChange: (selectedRowKeys, selectedRows) => {
              console.log('selectedRowKeys',selectedRowKeys, 'selectedRows: ', selectedRows);
              this.setState({rowkeys:selectedRowKeys,rows:selectedRows })
            },
            getCheckboxProps: (record) => ({
              disabled: record.name === 'Disabled User',
              // Column configuration not to be checked
              name: record.name,
            }),
        };
        return (
            <div>
                <Table 
                    columns={this.state.columns}
                    dataSource={this.state.data}
                    pagination={false}
                    bordered
                    scroll={{y: 450}}
                    rowSelection={{
                        type: 'checkbox',
                        ...rowSelection,
                    }}
                />
                <div style={{ position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
                    <Button type='primary' style={{height:'50px'}} block onClick={this.confirm}>新增</Button>
                </div>
            </div>
        )
    }
}

const ProAttConfirmComponent = createForm()(ProAttConfirm);
export default connect( (arg) => {
    return { ...arg };
})(ProAttConfirmComponent);