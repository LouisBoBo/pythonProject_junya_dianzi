import Inherit from "../Inherit";
import { connect } from "dva";
import { createForm } from "rc-form";
import React from "react";
import styles from "./index.less";
import { DatePicker, Input, Table,Select } from "antd";
import { Pagination, Icon, Text } from 'antd-mobile';
import * as  RepairAssignService from '../../../services/RepairAssign';
import moment from 'moment';
const dateFormat = 'YYYY-MM-DD';
window.PressRight = () => {
  if (window.callback != undefined) {
    window.callback.PressRight();
  }
};

window.Refresh = function () {
  //刷新页面
  if (window.callback != undefined) {
    window.callback.Refresh();
  }
}

const startFormat = "YYYY-MM-DD";
const endFormat = "YYYY-MM-DD";

class RepairAssignForm extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      dataSource: [
      ],//表格数据源
      columns: [
        {
          title: '报修时间',
          dataIndex: 'CAPPLY_DATE',//要返回的字段名
          key: 'CAPPLY_DATE',
          render: (text, record) => moment(text).format("YYYY-MM-DD HH:mm")
        },
        {
          title: '设备名称',
          dataIndex: 'CWC_NAME',
          key: 'CWC_NAME',
        },
        {
          title: '设备类型',
          dataIndex: 'REPAIR_TYPE',
          key: 'REPAIR_TYPE',
        },
        {
          title: '报修人',
          dataIndex: 'CAPPLY_MAN_NAME',
          key: 'CAPPLY_MAN_NAME',
        },
        {
          title: '维修单号',
          dataIndex: 'CREPAIR_CODE_JOIN',
          key: 'CREPAIR_CODE_JOIN',
        },
        // {
        //   title: '异常类型',
        //   dataIndex: 'CERROR_NAME',
        //   key: 'CERROR_NAME',
        // },
        {
          title: '是否紧急',
          dataIndex: 'CIS_URGENT',
          key: 'CIS_URGENT',
          render: text => {
              return <Text>{text === 'Y' ? '是' : '否'}</Text>
          }
        },
        // {
        //   title: '是否停机',
        //   dataIndex: 'CCLOSE_ISCLOSE',
        //   key: 'CCLOSE_ISCLOSE',
        //   render: text => {
        //       return <Text>{text === 'Y' ? '是' : '否'}</Text>
        //   }
        // },
        {
          title: '是否影响生产',
          dataIndex: 'CIS_PRODUCT',
          key: 'CIS_PRODUCT',
          render: text => {
              return <Text>{text === 'Y' ? '是' : '否'}</Text>
          }
        },
        {
          title: '维修状态',
          dataIndex: 'CSTATUS_NAME',
          key: 'CSTATUS_NAME',
          render: text => {
            if (text == '待派工') {
              return <Text style={{ color: '#FF3B30' }}>{text}</Text>
            } else {
              return <Text style={{ color: '#0079FE' }}>{text}</Text>
            }
          }
        }
      ],
      starttime: moment().subtract(7, 'days').format(startFormat),
      endtime: moment().format(endFormat),
      content: '',
      assignStatus: 'EAM_REPAIR_STATUS_NEW',
      repairType: '',
      pageSize: 10,    //每页的记录数
      current: 1,      //当前页
      total: 0,        //记录总数
    };
  }

  Refresh() {
    this.setState({ current: 1 }, () => {
      this.LoadData();
    })
  }

  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    this.LoadData();
  };

  componentDidMount() {
    this.initUser(this);
    // this.ShowRightText("历史记录", "PressRight");
    //聚焦到查询条件输入框
    this.RequestFocus(() => {
      this.input.select();
    })
    //PC端调试
    if (process.env.NODE_ENV == 'development') {
      this.LoadData();
    }
  }

  PressRight() {
    this.goToSecondPage("历史记录", "/App/Enterprise/Detail");
  }

  onChange = (value, dateString) => {
    console.log("Selected Time: ", value);
    console.log("Formatted Selected Time: ", dateString);
  };

  LoadData = () => {
    let { starttime, endtime, current, content, pageSize,repairType,assignStatus } = this.state;
    console.log(starttime, endtime, content);
    //let condition = `PI:${current};PS:${pageSize};ST:${starttime};ET:${endtime};DS:REPAIR_DOCUMENT_STATUS_NEW;SC:${content}`  //查询条件

    RepairAssignService.GetAll(content,starttime, endtime,current,pageSize,repairType,assignStatus).then(result => {
      console.log("--GetAll--", result);
      let datas = result.data;
      let data = [];
      datas.map((d, index) => {
        data.push({
          ...d,
          key: index
        });
      });
      this.setState({ dataSource: data, total: Math.ceil(result.total / this.state.pageSize) });
    });
  }

  onRowClick = (record) => {
    console.log('点击',record);
    localStorage.setItem("record3", JSON.stringify(record));

    if (process.env.NODE_ENV == 'development') {
      this.RedirectTo("/App/RepairAssign/Detail");
    } else {
      this.goToSecondPage("维修指派", "/App/RepairAssign/Detail");
    }
  }

  onChangeBegin = (date, dateString) => {
    this.setState({ starttime: date.format(startFormat) }, () => {
      this.LoadData();
    })
  }

  onChangeEnd = (date, dateString) => {
    this.setState({ endtime: date.format(endFormat) }, () => {
      this.LoadData();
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
      this.LoadData();
    })
  }

  render() {
    return (
      <div className={styles.container}>
        <div className={styles.div}>
          <DatePicker
            inputReadOnly onChange={this.onChangeBegin} style={{ width: '75%' }}
            value={moment(this.state.starttime)} format={dateFormat}
          />
          到
          <DatePicker
            inputReadOnly onChange={this.onChangeEnd} style={{ width: '75%' }} value={moment(this.state.endtime)} format={dateFormat}
          />
        </div>

        <div className={styles.div}>
          <span>设备类型：</span>
          <Select
                allowClear
                showSearch
                optionFilterProp="children"
                placeholder="请选择设备类型"
                style={{width: '70%'}}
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
          <span>指派状态：</span>
          <Select
                allowClear
                showSearch
                optionFilterProp="children"
                placeholder="请选择设备类型"
                style={{width: '70%'}}
                value={this.state.assignStatus}
                onChange={e=>this.setState({
                  assignStatus:e
                })}
                filterOption={(input, option) =>{
                        return option.children.includes(input)
                    }  
                }
            >
                <Select.Option  value='EAM_REPAIR_STATUS_NEW' >待派工</Select.Option>
                <Select.Option  value='EAM_REPAIR_STATUS_ASSIGNMENT' >已派工</Select.Option>
            </Select>
          
        </div>

        <div className={styles.div}>
          <span >查询条件：</span>
          <Input.Search
            ref={ref => this.input = ref}
            style={{ width: '75%' }} value={this.state.content}
            placeholder="请输入查询内容"
            onChange={event => this.handleCode(event)}
            onSearch={(value) => this.onSearch(value)}
            enterButton="搜索"
            id="ok"
          />
        </div>

        <Table
          dataSource={this.state.dataSource}
          columns={this.state.columns}
          pagination={false}
          scroll={{ y: 500,x:600 }}
          onRow={record => {
            return {
              onClick: event => {
                this.onRowClick(record) // 点击行
              }, // 点击行
            };
          }}
        />

        <Pagination size="small"
          style={{ position: 'absolute', bottom: 0, width: '100%' }}
          className="custom-pagination-with-icon"
          current={this.state.current}
          total={this.state.total}
          locale={{
            prevText: (<span className="arrow-align"><Icon type="left" />上一页</span>),
            nextText: (<span className="arrow-align">下一页<Icon type="right" /></span>),
          }}
          onChange={(current) => { this.setState({ current }, () => { this.LoadData(); }) }}
        />
      </div>
    );
  }
}
const RepairAssign = createForm()(RepairAssignForm);
export default connect(function (arg) {
  return { ...arg };
})(RepairAssign);