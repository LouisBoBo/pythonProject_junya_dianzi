import React from "react";
import styles from "./index.less";
import { connect } from "dva";
import { createForm } from "rc-form";
import { Button, Table, Input, DatePicker, Select } from "antd";
import * as WorkBenchService from "../../../services/RepairWorkBench";
import Inherit from "../Inherit";
import { Pagination, Icon } from "antd-mobile";
import moment from "moment";
const dateFormat = "YYYY-MM-DD";
const locale = {
  prevText: "prev",
  nextText: "Next",
};

window.Refresh = function() {
  if (window.callback != undefined) {
    window.callback.Refresh();
  }
};

const startFormat = "YYYY-MM-DD";
const endFormat = "YYYY-MM-DD";
class RepairWorkBenchForm extends Inherit {
  constructor(pros) {
    super(pros);
    this.state = {
      dataSource: [], //表格数据源
      UserName: "",
      columns: [
        {
          title: "派工时间",
          dataIndex: "CASSIGNMENT_DATE",
          key: "CASSIGNMENT_DATE",

          render: (text) => {
            if (text)
              return <span>{moment(text).format("YYYY-MM-DD HH:mm")}</span>;
            else return <span>{"-"}</span>;
          },
        },
        {
          title: "指派人员",
          dataIndex: "CREPAIR_MAN_PRE_NAME",
          key: "CREPAIR_MAN_PRE_NAME",
          width: "90px",
          render: (text) => {
            if (text) return <span>{text}</span>;
            else return <span>{"待派单"}</span>;
          },
        },
        {
          title: "设备名称",
          dataIndex: "CWC_NAME",
          key: "CWC_NAME",
          width: "100px",
        },
        {
          title: "设备类型",
          dataIndex: "REPAIR_TYPE",
          key: "REPAIR_TYPE",
          // render: (text) => {
          //   if(text=="Y")
          //   return <span style={{ color: "red" }}>是</span>;
          //   else
          //   return <span>否</span>;
          // },
        },
        // {
        //   title: '维修单号',
        //   dataIndex: 'CREPAIR_CODE_JOIN',
        //   key: 'CREPAIR_CODE_JOIN',
        // },
        // {
        //   title: "设备位置",
        //   dataIndex: "CWORKSHOP_NAME",
        //   key: "CWORKSHOP_NAME",
        // },
        // {
        //   title: "异常类型",
        //   dataIndex: "CERROR_NAME",
        //   key: "CERROR_NAME",
        // },
        {
          title: "是否停机",
          dataIndex: "CCLOSE_ISCLOSE",
          key: "CCLOSE_ISCLOSE",
          render: (text, record) => {
            if (record.CCLOSE_ISCLOSE == "Y")
              return (
                <span>{`停机[${
                  record.CSTOP_REASON == 1
                    ? "设备故障"
                    : record.CSTOP_REASON == 2
                    ? "影响品质"
                    : ""
                }]`}</span>
              );
            else if (record.CCLOSE_ISCLOSE == "N")
              return <span>{"未停机"}</span>;
          },
        },
        {
          title: "是否紧急",
          dataIndex: "CIS_URGENT_ZH",
          key: "CIS_URGENT_ZH",
          render: (text) => {
            if (text == "是")
              return <span style={{ color: "red" }}>{text}</span>;
            else return <span>{text}</span>;
          },
        },

        {
          title: "是否影响生产",
          dataIndex: "CIS_PRODUCT_ZH",
          width: "80px",
          key: "CIS_PRODUCT_ZH",
          render: (text) => {
            if (text == "是")
              return <span style={{ color: "red" }}>{text}</span>;
            else return <span>{text}</span>;
          },
        },
        {
          title: "状态",
          dataIndex: "CSTATUS_NAME",
          key: "CSTATUS_NAME",
          render: (text) => {
            return <span style={{ color: "blue" }}>{text}</span>;
          },
        },

        // {
        //   title: "操作",
        //   render: (text, record) => (
        //     <a
        //       onClick={() => {
        //         this.chakan(record);
        //       }}
        //       style={{ color: "green" }}
        //     >
        //       查看
        //     </a>
        //   ),
        // },
      ],
      starttime: moment()
        .subtract(1, "month")
        .format(startFormat),
      endtime: moment().format(endFormat),
      content: "",
      repairType: "",
      assignMode: "0",
      current: 1,
      pageSize: 10,
      total: 0,
    };
  }

  chakan = (record) => {
    console.log("chakan", record);
    localStorage.setItem("record4", JSON.stringify(record));
    // localStorage.setItem("CID1", record.CID)  //cdi
    // localStorage.setItem("CAPPLY_MAN1",record.CAPPLY_MAN)   //报修人员
    // localStorage.setItem("CAPPLY_MAN_NAME1",record.CAPPLY_MAN_NAME)   //报修人员名
    // localStorage.setItem("CWC_NO1",record.CWC_NO)   //设备名称
    // localStorage.setItem("CWC_ID1",record.CWC_ID)    //设备ID
    // localStorage.setItem("CERROR_ID1",record.CERROR_ID)  //故障ID
    // localStorage.setItem("CERROR_NAME1",record.CERROR_NAME)  //设备类型
    // localStorage.setItem("CIS_URGENT1",record.CIS_URGENT)  //是否紧急
    // localStorage.setItem("CSTATUS1",record.CSTATUS)  //处理状态
    // localStorage.setItem("CREMARK1",record.CREMARK)  //备注
    // localStorage.setItem("ImageList1",record.ImageList)  //图片
    // localStorage.setItem("CAPPLY_DATE1",record.CAPPLY_DATE)  //报修时间
    // localStorage.setItem("CWC_NAME1",record.CWC_NAME)  //报修工序
    // localStorage.setItem("CASSIGNMENT_DATE1",record.CASSIGNMENT_DATE)  //指派时间
    // localStorage.setItem("CASSIGNMENT_MAN_NAME1",record.CASSIGNMENT_MAN_NAME)  //指派人员
    // localStorage.setItem("CASSIGNMENT_MAN1",record.CASSIGNMENT_MAN)  //指派人员
    if (process.env.NODE_ENV == "development") {
      this.RedirectTo("/App/RepairWorkBench/Detail");
    } else {
      this.goToSecondPage("维修详情", "/App/RepairWorkBench/Detail");
    }
  };

  find = () => {
    let {
      starttime,
      endtime,
      content,
      current,
      pageSize,
      repairType,
      assignMode,
    } = this.state;
    //let condition ="SC:" + content + ";" + "ST:" + starttime + ";" + "ET:" + endtime;
    WorkBenchService.getall(
      content,
      this.state.starttime,
      this.state.endtime,
      current,
      pageSize,
      this.UserCode, //== "SYS" ? "lh" : this.UserCode,
      repairType,
      assignMode
    ).then((result) => {
      console.log("--getall--", result);
      let datas = result.data;
      let data = [];
      datas.map((d, index) => {
        data.push({
          ...d,
          key: index,
        });
      });
      this.setState({
        dataSource: data,
        total: Math.ceil(result.total / this.state.pageSize),
      });
    });
  };

  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    this.find();
  };

  componentDidMount() {
    this.initUser(this);
    // this.ShowRightText('历史记录','PressRight')
    this.RequestFocus(() => {
      this.input.select();
    });

    //正式环境注释掉，直接写ReciveIp里面
    //this.find();
  }
  //接收用户数据
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    this.UserName = data[1];
    this.UserCode = data[0];
  };

  Refresh() {
    this.setState({ current: 1 }, () => {
      this.find();
    });
  }

  onClickRow = (record) => {
    return {
      onClick: () => {
        console.log("--CID--", record.CID);
        this.chakan(record);
      },
    };
  };
  rowClassName = (record) => {
    if (
      record.CCLOSE_ISCLOSE == "Y" ||
      record.CIS_URGENT_ZH == "是" ||
      record.CIS_PRODUCT_ZH == "是"
    ) {
      return styles._red;
    }
  };

  onChangeBegin = (date, dateString) => {
    this.setState({ starttime: date.format(startFormat) }, () => {
      this.find();
    });
  };

  onChangeEnd = (date, dateString) => {
    this.setState({ endtime: date.format(endFormat) }, () => {
      this.find();
    });
  };

  //在输入框发生变化的时候修改状态的值
  handleCode = (event) => {
    if (event && event.target) {
      let value = event.target.value;
      this.setState(() => ({ content: value }));
    }
  };

  //在输入框发生变化的时候修改状态的
  onSearch = (value) => {
    this.setState({ keyVal: value }, () => {
      this.find();
    });
  };

  render() {
    return (
      <div className={styles.container}>
        {/*  <button style={{width:'80%',height:40}} onClick={this.add}>加1</button> */}
        {/* <div className={styles.input}>
          <DatePicker
            inputReadOnly
            onChange={this.onChangeBegin}
            style={{ width: "100%" }}
            value={moment(this.state.starttime)}
            format={dateFormat}
          />
          到
          <DatePicker
            inputReadOnly
            onChange={this.onChangeEnd}
            style={{ width: "100%" }}
            value={moment(this.state.endtime)}
            format={dateFormat}
          />
        </div> */}
        <div className={styles.div}>
          <span>设备类型：</span>
          <Select
            allowClear
            showSearch
            optionFilterProp="children"
            placeholder="请选择设备类型"
            style={{ width: "80%" }}
            value={this.state.repairType}
            onChange={(e) =>
              this.setState({
                repairType: e,
              })
            }
            filterOption={(input, option) => {
              return option.children.includes(input);
            }}
          >
            <Select.Option value="厂房设施">厂房设施</Select.Option>
            <Select.Option value="设备设施">设备设施</Select.Option>
          </Select>
        </div>
        {/* <div className={styles.div}>
          <span>设备类型：</span>
          <Select
                allowClear
                showSearch
                optionFilterProp="children"
                placeholder="请选择设备类型"
                style={{width: '80%'}}
                value={this.state.assignMode}
                onChange={e=>this.setState({
                  assignMode:e
                })}
                filterOption={(input, option) =>{
                        return option.children.includes(input)
                    }  
                }
            >
                <Select.Option  value='0' >厂房设施</Select.Option>
                <Select.Option  value='1' >设备设施</Select.Option>
                <Select.Option  value='2' >设备设施</Select.Option>
            </Select>
          
        </div> */}
        <div className={styles.input}>
          <span style={{ width: 80 }}>查询条件：</span>
          <Input.Search
            ref={(ref) => (this.input = ref)}
            style={{ width: "75%" }}
            value={this.state.content}
            placeholder="请输入查询内容"
            onChange={(event) => this.handleCode(event)}
            onSearch={(value) => this.onSearch(value)}
            enterButton="搜索"
            id="ok"
          />
        </div>
        <div style={{ width: "100%" }}>
          <Table
            dataSource={this.state.dataSource}
            rowClassName={this.rowClassName}
            columns={this.state.columns}
            bordered={true}
            pagination={false}
            scroll={{ y: 500, x: 600 }}
            onRow={this.onClickRow}
          />

          {/* <Pagination
            size="small"
            style={{ position: "absolute", bottom: 0, width: "100%" }}
            total={this.state.total}
            current={this.state.current}
            locale={{
              prevText: (
                <span className="arrow-align">
                  <Icon type="left" />
                  上一页
                </span>
              ),
              nextText: (
                <span className="arrow-align">
                  下一页
                  <Icon type="right" />
                </span>
              ),
            }}
            onChange={(current) => {
              this.setState({ current }, () => {
                this.find();
              });
            }}
          /> */}
        </div>
      </div>
    );
  }
}
const RepairWorkBench = createForm()(RepairWorkBenchForm);
export default connect(function(arg) {
  return { ...arg };
})(RepairWorkBench);
