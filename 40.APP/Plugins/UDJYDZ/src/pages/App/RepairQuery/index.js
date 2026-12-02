import React from "react";
import Inherit from "../Inherit";
import styles from "./index.less";
import { connect } from "dva";
import { createForm } from "rc-form";
import { DatePicker, Input, Table, Button, Spin,Select} from "antd";
import { Pagination, Icon, Text } from 'antd-mobile';
import * as RepairQueryService from "../../../services/RepairQuery";
import moment from 'moment';

const dateFormat = 'YYYY-MM-DD';
const dateFormat_hhmm = 'YYYY-MM-DD HH:mm';

const { Search } = Input;
const onSearch = value => console.log(value);

window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
}

const startFormat = "YYYY-MM-DD";
const endFormat = "YYYY-MM-DD";
 class RepairQuery extends Inherit {

    constructor(props) {
        super(props);

        this.state = {
            dataSource: [],
            columns: [
                {
                    title: "创建时间",
                    dataIndex: "CAPPLY_DATE",
                    key: "CAPPLY_DATE",
                    // width: "20%",
                    align: 'center',
                    render: (text, record) => moment(text).format(dateFormat_hhmm)
                },
                {
                    title: "设备名称",
                    dataIndex: "CWC_NAME",
                    // width: "13.3%",
                    align: 'center',
                    key: "CWC_NAME",
                },
                {
                    title: '设备类型',
                    dataIndex: 'REPAIR_TYPE',
                    key: 'REPAIR_TYPE',
                    // render: text => {
                    //     return <Text>{text === 'Y' ? '是' : '否'}</Text>
                    // }
                  },
                  {
                    title: '设备状态',
                    dataIndex: 'CCLOSE_ISCLOSE',
                    key: 'CCLOSE_ISCLOSE',
                    render: (text,record) => {
                        if(record.CCLOSE_ISCLOSE=='Y')
                        return <span>{`停机[${record.CSTOP_REASON==1?'设备故障':record.CSTOP_REASON==2?'影响品质':""}]`}</span>;
                        else if(record.CCLOSE_ISCLOSE=='N')
                        return <span>{"未停机"}</span>;
                      },
                  },
                {
                    title: '维修单号',
                    dataIndex: 'CREPAIR_CODE_JOIN',
                    key: 'CREPAIR_CODE_JOIN',
                  },
                // {
                //     title: "位置",
                //     dataIndex: "CWORKSHOP_NAME",
                //     // width: "13.3%",
                //     align: 'center',
                //     key: "CWORKSHOP_NAME",
                // },
                {
                    title: "维修人",
                    dataIndex: "CREPAIR_MAN_NAME",
                    // width: "20%",
                    align: 'center',
                    key: "CREPAIR_MAN_NAME",
                },
                {
                    title: "是否停机",
                    dataIndex: "CCLOSE_ISCLOSE",
                    key: "CCLOSE_ISCLOSE",
                    render: (text,record) => {
                      if(record.CCLOSE_ISCLOSE=='Y')
                      return <span>{`停机[${record.CSTOP_REASON==1?'设备故障':record.CSTOP_REASON==2?'影响品质':""}]`}</span>;
                      else if(record.CCLOSE_ISCLOSE=='N')
                      return <span>{"未停机"}</span>;
                    },
                  },
                {
                    title: '是否紧急',
                    width:100,
                    dataIndex: 'CIS_URGENT',
                    key: 'CIS_URGENT',
                    render: text => {
                        return <Text>{text === 'Y' ? '是' : '否'}</Text>
                    }
                  },
                  
                  {
                    title: '是否影响生产',
                    width:100,
                    dataIndex: 'CIS_PRODUCT',
                    key: 'CIS_PRODUCT',
                    render: text => {
                        return <Text>{text === 'Y' ? '是' : '否'}</Text>
                    }
                  },
                {
                    title: "维修状态",
                    dataIndex: "CSTATUS_NAME",
                    // width: "20%",
                    align: 'center',
                    key: "CSTATUS_NAME",
                    render: (text) => {
                        return <Text style={{ color: 'green' }}>{text}</Text>
                    }
                }
            ],
            starttime: moment().subtract(7, "days").format(startFormat),
            endtime: moment().format(endFormat),
            repairType: '',
            content: '',
            pageSize: 10,    //每页的记录数
            current: 1,      //当前页
            total: 0,        //记录总数
        }
    }

    Refresh() {
        this.setState({ current: 1 }, () => {
            this.loadRepairData();
        })
    }

    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.loadRepairData();
    };
    /**组件加载完成时调用 */
    componentDidMount() {
        this.initUser(this);
        //导航栏右侧显示的按钮文字 点击事件方法名
        // this.ShowRightText('历史记录','PressRight')
        this.RequestFocus(() => {
            this.input.select();
        })
        
        if(process.env.NODE_ENV == 'development'){
            this.loadRepairData();
        }
        
    }

    loadRepairData = () => {
        const { starttime, endtime, content, current, pageSize,repairType } = this.state;

        let condition = `PI:${current};PS:${pageSize};ST:${starttime};ET:${endtime};SC:${content}`  //查询条件
        let params={
            SDate: starttime || "",
            EDate:endtime|| "", 
            PageIndex: current,
            SearchKey:content,//查询关键字
            RepairType:repairType ,// 维修类型（厂房设施/设备设施）
            DeviceStatus:"",// 设备状态 Y：停机 N：未停机
            AssignMode:0,// 派工方式 1：接单 2：派工 0:所有
            AccpOverTimeStatus:2,// 接单超时状态 2：所有 1：超时 0：未超时
            ConfOverTimeStatus:2,// 确认超时状态 2：所有 1：超时 0：未超时
            StopReason:0,//停机原因:1:设备故障 2:影响品质
            Workshop:this.workShop,//车间
            condition:content,
            ConfirmResult:'11',//维修确认
            RepairStatus:"",//维修状态
            pageSize: pageSize,
        }

        RepairQueryService.GetData(params).then(result => {
            console.log('getFault', result);
            if (result && result.data) {
                let datas = result.data || [];
                let data = [];
                datas.map((d, index) => {
                    data.push({
                        ...d,
                        key: index,
                    });
                });
                this.setState({ dataSource: data, total: Math.ceil(result.total / this.state.pageSize) });
            }
        })
    }

    clickRow = (record) => {
        
        localStorage.setItem("record2", JSON.stringify(record));
        console.log("record：", JSON.stringify(record));
        console.log(process.env.NODE_ENV);
        if (process.env.NODE_ENV == 'development') {
            this.RedirectTo('/App/RepairQuery/Detail');
        }else{
            this.goToSecondPage('维修详情', '/App/RepairQuery/Detail');
        }
        
    }

    search = () => {
        this.loadRepairData();
    }

    onChangeBegin = (date, dateString) => {
        this.setState({ starttime: date.format(startFormat) }, () => {
            this.loadRepairData();
        })
    }

    onChangeEnd = (date, dateString) => {
        this.setState({ endtime: date.format(endFormat) }, () => {
            this.loadRepairData();
        });
    }

    //在输入框发生变化的时候修改状态的值
    handleCode = (event) => {
        if (event && event.target) {
            let value = event.target.value;
            this.setState(() => ({ content: value }))
        }
    }

    //在输入框发生变化的时候修改状态的
    onSearch = (value) => {
        this.setState({ keyVal: value }, () => {
            this.loadRepairData();
        })
    }

    render() {
        return (
            <div className={styles.container} style={{position:'relative',height:'100vh'}}>

                <div className={styles.top_div}>
                    <div className={styles.div}>
                        {/* <span>开始时间：</span> */}
                        <DatePicker inputReadOnly onChange={this.onChangeBegin} style={{ width: '75%' }} value={moment(this.state.starttime)} format={dateFormat} />
                        到
                        <DatePicker inputReadOnly onChange={this.onChangeEnd} style={{ width: '75%' }} value={moment(this.state.endtime)} format={dateFormat} />
                    </div>

                    <div className={styles.div}>
          <span>设备类型：</span>
          <Select
                allowClear
                showSearch
                optionFilterProp="children"
                placeholder="请选择设备类型"
                style={{width: '80%'}}
                value={this.state.repairType}
                onChange={e=>this.setState({
                  repairType:e
                })}
                filterOption={(input, option) =>{
                        return option.children.includes(input)
                    }  
                }
            >
                <Select.Option  value='厂房设施' >厂房设施</Select.Option>
                <Select.Option  value='设备设施' >设备设施</Select.Option>
            </Select>
          
        </div>

                    <div className={styles.div}>
                        <span>查询条件：</span>
                        <Input.Search
                            ref={ref => this.input = ref}
                            style={{ width: '75%' }} value={this.state.content}
                            placeholder="请输入查询内容"
                            onChange={event => this.handleCode(event)}
                            onSearch={(value) => this.onSearch(value)}
                            enterButton="搜索"
                            id="ok"
                        ></Input.Search>
                    </div>
                </div>
                <Table
                    dataSource={this.state.dataSource}
                    columns={this.state.columns}
                    bordered
                    style={{height:'calc(100vh - 200px)',overflow:'auto'}}
                    pagination={false}
                    scroll={{y: 400, x:700 }}
                    size="middle"
                    onRow={record => {
                        return {
                            onClick: event => {
                                this.clickRow(record);
                            } // 点击行
                        };
                    }}
                />

                <div style={{ position: 'absolute', bottom: 0, width: '100%' }}>
                    <Pagination size="small"
                        className="custom-pagination-with-icon"
                        current={this.state.current}
                        total={this.state.total}
                        locale={{
                            prevText: (<span className="arrow-align"><Icon type="left" />上一页</span>),
                            nextText: (<span className="arrow-align">下一页<Icon type="right" /></span>),
                        }}
                        onChange={(current) => {
                            this.setState({ current }, () => {
                                this.loadRepairData();
                            })
                        }}
                    />
                </div>

                {/* <div className={styles.bottom}>
                    <Button className={styles.button} type={"primary"}>关闭</Button>
                    <Button className={styles.button} type={"primary"} danger>申请重修</Button>
                </div> */}
            </div>
        )
    }
}
const RepairQuery1 = createForm()(RepairQuery);
export default connect(function (arg) {
  return { ...arg };
})(RepairQuery1);