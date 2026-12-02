import React from "react";
import Inherit from "../Inherit";
import styles from "./index.less";
import { connect } from "dva";
import { createForm } from "rc-form";
import { DatePicker, Input, Table, Button, Spin } from "antd";
import { Pagination, Icon, Text } from 'antd-mobile';
import * as RepairQueryService from "../../../services/RepairQuery";
import moment from 'moment';

const dateFormat = 'YYYY-MM-DD HH:mm:ss';
const dateFormat_hhmm = 'YYYY-MM-DD HH:mm';

const { Search } = Input;
const onSearch = value => console.log(value);

window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
}

const startFormat = "YYYY-MM-DD 00:00:00";
const endFormat = "YYYY-MM-DD 23:59:59";
 class RepairCallback extends Inherit {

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
                // {
                //     title: "位置",
                //     dataIndex: "CWORKSHOP_NAME",
                //     // width: "13.3%",
                //     align: 'center',
                //     key: "CWORKSHOP_NAME",
                // },
                {
                    title: "异常类型",
                    dataIndex: "CERROR_NAME",
                    // width: "20%",
                    align: 'center',
                    key: "CERROR_NAME",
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
        const { starttime, endtime, content, current, pageSize } = this.state;

        let condition = `PI:${current};PS:${pageSize};ST:${starttime};ET:${endtime};SC:${content}`  //查询条件

        RepairQueryService.GetCanBackDatas(content,starttime, endtime, current, pageSize ).then(result => {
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
            this.RedirectTo('/App/RepairCallback/Detail');
        }else{
            this.goToSecondPage('维修详情', '/App/RepairCallback/Detail');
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
            <div className={styles.container}>

                <div className={styles.top_div}>
                    <div className={styles.div}>
                        <span>开始时间：</span>
                        <DatePicker inputReadOnly onChange={this.onChangeBegin} style={{ width: '75%' }} value={moment(this.state.starttime)} format={dateFormat} />
                    </div>

                    <div className={styles.div}>
                        <span>结束时间：</span>
                        <DatePicker inputReadOnly onChange={this.onChangeEnd} style={{ width: '75%' }} value={moment(this.state.endtime)} format={dateFormat} />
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
                    pagination={false}
                    scroll={{ y: 600,x:700 }}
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
const RepairCallback1 = createForm()(RepairCallback);
export default connect(function (arg) {
  return { ...arg };
})(RepairCallback1);