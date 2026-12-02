import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { DatePicker,Radio,Input,Select,Table,Spin } from 'antd';
import { Pagination, Icon,} from 'antd-mobile';
import * as equipcheckreport  from '../../../services/MaintenEquipCheckReport'
import Inherit from '../Inherit';
import moment from 'moment';

class DetailReport extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            search:'',//搜索框内容
            datemonth: moment(),
            classtype: '',//班次
            dataSource:[],//表格数据源
            data:[],
            total:1,
            current: 1,
            length: 10,
            spinning:false,
            workshop:'',
            optionList:[],
            columns:[   //表格头部
                {
                    title: '模板名称',
                    dataIndex: 'CTEMP_NAME',
                    key: 'CTEMP_NAME',
                    align: 'center',
                    fixed:'left',
                },
                {
                    title: '信息',
                    dataIndex: 'CWC_NAME',
                    key: 'CWC_NAME',
                    width: 200,
                    // align: 'center',
                    fixed:'left',
                    render: (text,record) => {
                        return (
                            <div >
                                <div>车间：{record.WORK_SHOP}</div>
                                <div>设备编号：{record.CWC_NO}</div>
                                <div>设备名称：{record.CWC_NAME}</div>
                                <div>项目名称：{record.CITEM_NAME}</div>
                                <div>频次：{record.CITEM_FREQ}</div>
                                <div>班次：{record.CDAY_NAME}</div>
                                <div>标准值：{record.CSTANDARD_VALUE}</div>
                            </div>
                        )
                    }
                },
                // {
                //     title: '设备名称',
                //     dataIndex: 'CWC_NAME',
                //     key: 'CWC_NAME',
                //     align: 'center',
                //     fixed:'left',
                // },
                // {
                //     title: '项目名称',
                //     dataIndex: 'CITEM_NAME',
                //     key: 'CITEM_NAME',
                //     align: 'center',
                //     fixed:'left',
                // },
                // {
                //     title: '频次',
                //     dataIndex: 'CITEM_FREQ',
                //     key: 'CITEM_FREQ',
                //     align: 'center',
                //     fixed:'left',
                // },
                // {
                //     title: '标准值',
                //     dataIndex: 'CSTANDARD_VALUE',
                //     key: 'CSTANDARD_VALUE',
                //     align: 'center',
                //     fixed:'left',
                // },
                // {
                //     title: '班次',
                //     dataIndex: 'CDAY_NAME',
                //     key: 'CDAY_NAME',
                //     align: 'center',
                //     fixed:'left',
                // },
                // {
                //     title: '设备编号',
                //     dataIndex: 'CWC_NO',
                //     key: 'CWC_NO',
                //     align: 'center',
                // },
                {
                    title: '1号',
                    dataIndex: 'Day_01',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '2号',
                    dataIndex: 'Day_02',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '3号',
                    dataIndex: 'Day_03',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '4号',
                    dataIndex: 'Day_04',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '5号',
                    dataIndex: 'Day_05',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '6号',
                    dataIndex: 'Day_06',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '7号',
                    dataIndex: 'Day_07',
                    key: 'Day_01',
                    align: 'center',
                }, 
                {
                    title: '8号',
                    dataIndex: 'Day_08',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '9号',
                    dataIndex: 'Day_09',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '10号',
                    dataIndex: 'Day_10',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '11号',
                    dataIndex: 'Day_11',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '12号',
                    dataIndex: 'Day_12',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '13号',
                    dataIndex: 'Day_13',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '14号',
                    dataIndex: 'Day_14',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '15号',
                    dataIndex: 'Day_15',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '16号',
                    dataIndex: 'Day_16',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '17号',
                    dataIndex: 'Day_17',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '18号',
                    dataIndex: 'Day_18',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '19号',
                    dataIndex: 'Day_19',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '20号',
                    dataIndex: 'Day_20',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '21号',
                    dataIndex: 'Day_21',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '22号',
                    dataIndex: 'Day_22',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '23号',
                    dataIndex: 'Day_23',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '24号',
                    dataIndex: 'Day_24',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '25号',
                    dataIndex: 'Day_25',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '26号',
                    dataIndex: 'Day_26',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '27号',
                    dataIndex: 'Day_27',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '28号',
                    dataIndex: 'Day_28',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '29号',
                    dataIndex: 'Day_29',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '30号',
                    dataIndex: 'Day_30',
                    key: 'Day_01',
                    align: 'center',
                },
                {
                    title: '31号',
                    dataIndex: 'Day_31',
                    key: 'Day_01',
                    align: 'center',
                },
            ]
        }
    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetWork()
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        // this.GetData()
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetWork()
        };
        
    }

    //获取车间选项
    GetWork() {

        equipcheckreport.GetWcData().then(res => {
            if(res == undefined) return
            if(res.Success) {
                console.log('车间',res);
                this.setState({optionList: res.data})
            }else {

            }
        })
    }

    //获取数据
    GetData() {
        this.setState({spinning:true})
        equipcheckreport.GetMonthDetailData(
            this.state.workshop,
            this.state.search,
            '',
            this.state.classtype,
            `${new Date(this.state.datemonth).getFullYear()}-${new Date(this.state.datemonth).getMonth() + 1}-01`
        ).then(res => {
            this.setState({spinning:false})
            if(res == undefined) return
            if(res.Success) {
                let arr = []
                if(res.data.length  >= 10  ) {
                   arr = res.data.slice(0,10)
                } else {
                    arr = res.data
                }
                this.setState({dataSource:res.data,data:arr,total: res.data.length,current:1})
            }else {

            }
        })
    }

    //选择了月份回调函数
    changeDate = (date,dateString) => {
        console.log('date',date,dateString);
        this.setState({datemonth: date},()=>{
            this.GetData()
        })
    }
    //选择了班次回调函数
    changeRadio = (e) => {
        console.log('radio',e.target.value);
        this.setState({classtype: e.target.value},()=>{
            this.GetData()
        })
    }

    //分页
    ChangePage = (page) => {
        let arr = []
        if(this.state.dataSource.length >= page*10){
            arr = this.state.dataSource.slice(page*10,page*10+10)
        } else {
            arr = this.state.dataSource
        }
        
        this.setState({current:page,data:arr})
    }

    //选择车间回调函数
    ChangeSelect = (e)=>{
        console.log('workshop',e);
        this.setState({workshop: e},()=>{
            this.GetData()
        })
    }
    //车间下拉框可搜索时输入的内容
    SelectSearch = (e) => {
        console.log('selectsearch',e);
    } 


    render() {
        return (
            <div>
                <div style={{paddingTop: 10,fontSize: 18}}>
                    <span >选择月份：</span>
                    <span>
                        <DatePicker 
                            allowClear={false}
                            style={{width: '70%'}} 
                            format={'YYYY-MM'} 
                            value={moment(this.state.datemonth)}
                            onChange={(date,dateString)=>this.changeDate(date,dateString)} 
                            onOpenChange={this.onOpenChange}
                            picker="month" 
                        />
                    </span>
                </div>
                <div style={{paddingTop: 10,fontSize: 18}}>
                    <span >选择车间：</span>
                    <span>
                        <Select
                            showSearch
                            allowClear
                            optionFilterProp="children"
                            style={{width: '70%'}}
                            onChange={e=>this.ChangeSelect(e)}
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
                    </span>
                </div>
                <div style={{paddingTop: 10,fontSize: 18}}>
                    <span >条件查询：</span>
                    <span>
                        <Input.Search placeholder="编号或名称"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({search: e.target.value})})}
                            allowClear
                            style={{width:'70%'}}
                            enterButton
                           
                        />
                    </span>
                </div>
                <div style={{paddingTop: 10,fontSize: 18}}>
                    <span >选择班次：</span>
                    <span>
                        <Radio.Group onChange={this.changeRadio} value={this.state.classtype} optionType="button" buttonStyle="solid">
                            <Radio value={''}>全部</Radio>
                            <Radio value={'A'}>白班</Radio>
                            <Radio value={'B'}>晚班</Radio>
                        </Radio.Group>
                    </span>
                </div>

                <div style={{paddingTop: 20}}>
                    <Table 
                        dataSource={this.state.data} 
                        columns={this.state.columns} 
                        size="middle" 
                        bordered
                        scroll={{x: 3500,y: 450}}
                        pagination={false}
                    />
                </div>
                <div className="pagination-container" style={{ position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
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

const DetailReportCom = createForm()(DetailReport);

export default connect( (arg) => {
    return { ...arg };
})(DetailReportCom);