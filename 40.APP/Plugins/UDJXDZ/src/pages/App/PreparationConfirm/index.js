import React from "react";
import styles from "./index.less";
import { connect } from "dva";
import { createForm } from "rc-form";
import { Button, message, Table, Input, DatePicker, Select } from "antd";
import { View, List, Card, Modal, SearchBar } from "antd-mobile";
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
class PreparationConfirmForm extends Inherit {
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
        // {
        //   title: "状态",
        //   dataIndex: "CSTATUS_NAME",
        //   key: "CSTATUS_NAME",
        //   render: (text) => {
        //     return <span style={{ color: "blue" }}>{text}</span>;
        //   },
        // },

        {
          title: "操作",
          render: (text, record) => (
            <a
              onClick={() => {
                this.chakan(record);
              }}
              style={{ color: "blue" }}
            >
              备料确认
            </a>
          ),
        },
      ],
      starttime: moment()
        .subtract(1, "month")
        .format(startFormat),
      endtime: moment().format(endFormat),
      content: "",
      repairType: "2",
      assignMode: "0",
      current: 1,
      pageSize: 10,
      total: 0,
    };
  }

  chakan = (record) => {
    Modal.alert("提示", <div>请确认该维修单的备料申请！</div>, [
      {
        text: "不同意",
        onPress: () => {
          this.setState({ itemno: "", bom: "", actualno: "" });
          const data = {
            CMATERIAL_AUDIT_MAN: "00009632", //审核人账号 "00009632" this.UserCode
            CIDS: [record.CID], // ID列表
          };
          WorkBenchService.AuditStockNoPass(data).then((res) => {
            this.setState({ spinning: false });
            if (res.Success) {
              message.success(res.msg);
              this.find();
            } else {
              message.error(res.msg);
            }
          });
          return;
        },
      },
      {
        text: "同意",
        onPress: () => {
          const data = {
            CMATERIAL_AUDIT_MAN: "00009632", //审核人账号 "00009632" this.UserCode
            CIDS: [record.CID], // ID列表
          };
          WorkBenchService.AuditStockData(data).then((res) => {
            this.setState({ spinning: false });
            if (res.Success) {
              message.success(res.msg);
              this.find();
            } else {
              message.error(res.msg);
            }
          });
        },
      },
    ]);
    // console.log("chakan", record);
    // localStorage.setItem("record4", JSON.stringify(record));
    // if (process.env.NODE_ENV == "development") {
    //   this.RedirectTo("/App/PreparationConfirm/Detail");
    // } else {
    //   this.goToSecondPage("维修详情", "/App/PreparationConfirm/Detail");
    // }
  };

  find = () => {
    const data = {
      SDate: this.state.starttime,
      EDate: this.state.endtime,
      PageSize: 100,
      PageIndex: 1,
      SearchKey: this.state.content, //通用查询内容
      RepairStatus: this.state.repairType, //已完成：EAM_REPAIR_STATUS_CLOSE，输入其他内容则是未完成
      Account: this.UserCode == "SYS" ? "00005901" : this.UserCode, //账号 "00009632" this.UserCode
    };
    WorkBenchService.getPreparationConfirm(data).then((result) => {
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
        <div className={styles.input}>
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
        </div>
        <div className={styles.div}>
          <span>审核类型：</span>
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
            <Select.Option value="0">已关闭未审核</Select.Option>
            <Select.Option value="1">已关闭已审核</Select.Option>
            <Select.Option value="2">未关闭未审核</Select.Option>
            <Select.Option value="3">未关闭已审核</Select.Option>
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
            // onRow={this.onClickRow}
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
const PreparationConfirm = createForm()(PreparationConfirmForm);
export default connect(function(arg) {
  return { ...arg };
})(PreparationConfirm);
