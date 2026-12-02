import Inherit from "../Inherit";
import styles from "./BatchRepair.less";
import scanurl from "../../../assets/img/scan.png";
import { Toast, Modal, Card } from "antd-mobile";
import * as ProductRepairService from "../../../services/ProductRepair";
import { Input, Button, Select, Spin, message, InputNumber } from "antd";

const Alert = Modal.alert;

window.UpLoadBarCodeText = function (barcode) {
  if (window.callback != undefined) {
    window.callback.UpLoadBarCodeText(barcode);
  }
};

export default class BatchRepair extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      CRepairUser: "", // 维修工号
      CRepairName: "", // 维修人姓名
      CRepairType: "", // 维修工序
      MachineNo: "", // 读码器名
      Qty: 100, // 读码数量，默认100
      repairTypeList: [], // 维修工序字典
      readerList: [], // 读码器名字典
      dataList: [], // 查询结果列表
      disabled: false, // 保存按钮禁用
      spinning: false, // 控制Spin是否旋转
      display: "none", // 控制Spin容器是否显示
      spinTip: "加载中,请稍后...",
    };
  }

  // 接收服务中间件IP
  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    this.LoadRepairTypeList();
    this.LoadReaderList();
  };

  componentDidMount() {
    this.initUser(this);
    // 聚焦维修工号输入框
    this.RequestFocus(() => {
      if (this.repairUserInput) {
        this.repairUserInput.select();
      }
    });
    // PC端调试
    if (process.env.NODE_ENV == "development") {
      this.LoadRepairTypeList();
      this.LoadReaderList();
    }
  }

  // 加载维修工序字典
  LoadRepairTypeList = () => {
    ProductRepairService.GetDictionaryList("PRepair").then((result) => {
      if (result == undefined) return;
      if (result && result.data) {
        this.setState({
          repairTypeList: result.data,
        });
      }
    });
  };

  // 加载读码器名字典
  LoadReaderList = () => {
    ProductRepairService.GetDictionaryList("PRepairMachine").then((result) => {
      if (result == undefined) return;
      if (result && result.data) {
        this.setState({
          readerList: result.data,
        });
      }
    });
  };

  // 接收扫码返回的维修工号
  UpLoadBarCodeText = (barcode) => {
    this.setState({ CRepairUser: barcode }, () => {
      this.GetEmpolyInfo();
    });
  };

  // 扫码
  Scan = () => {
    let obj = { type: "scanbarcode" };
    let platform = navigator.platform.toString().toLowerCase();
    if (platform.indexOf("linux") >= 0) {
      window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
    } else if (platform.indexOf("iphone") >= 0) {
      window.webkit.messageHandlers.ReactNativeWebView.postMessage(obj);
    } else {
      message.error({
        content: "该操作系统下暂时不支持扫描二维码的功能！",
        style: {
          marginTop: "20vh",
        },
      });
    }
  };

  // 维修工序选择变化
  onRepairTypeChange = (value) => {
    this.setState({ CRepairType: value });
  };

  // 读码器名选择变化
  onMachineNoChange = (value) => {
    this.setState({ MachineNo: value });
  };

  // 根据工号获取员工姓名
  GetEmpolyInfo = () => {
    if (this.state.CRepairUser != "") {
      ProductRepairService.GetEmpolyInfo(this.state.CRepairUser.trim()).then(
        (result) => {
          if (result == undefined) return;
          if (result && result.data) {
            this.setState({
              CRepairName: result.data[0].Name || "",
            });
          } else {
            this.setState({
              CRepairName: "",
            });
            message.error({
              content: result.msg || "未查询到员工信息",
              style: {
                marginTop: "20vh",
              },
            });
          }
        }
      );
    } else {
      this.setState({
        CRepairName: "",
      });
    }
  };

  // 查询条码列表
  queryData = () => {
    if (!this.state.MachineNo) {
      message.error({
        content: "请选择读码器名",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    if (
      this.state.Qty === undefined ||
      this.state.Qty === null ||
      this.state.Qty === ""
    ) {
      message.error({
        content: "请输入读码数量",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }

    this.setState({
      spinning: true,
      display: "flex",
      spinTip: "查询中,请稍后...",
    });
    ProductRepairService.GetBarcodeList({
      nums: this.state.Qty,
      machineNo: this.state.MachineNo,
    }).then((result) => {
      this.setState({ spinning: false, display: "none" });
      if (result == undefined) return;
      let list = [];
      if (result && result.data) {
        list = Array.isArray(result.data) ? result.data : [];
      }
      this.setState({ dataList: list });
      if (list.length === 0) {
        message.info({
          content: result.msg || "未查询到数据",
          style: {
            marginTop: "20vh",
          },
        });
      }
    });
  };

  // 保存前校验
  saveData = () => {
    if (!this.state.CRepairType) {
      message.error({
        content: "请选择维修工序",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }

    if (!this.state.CRepairName || this.state.CRepairName.trim() === "") {
      message.error({
        content: "请扫描维修工号",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }

    if (!this.state.dataList || this.state.dataList.length === 0) {
      message.error({
        content: "请先查询条码数据",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }

    Alert("信息提示", "您确认提交查询结果吗?", [
      { text: "否" },
      { text: "是", onPress: () => this.commit() },
    ]);
  };

  // 提交查询结果列表
  commit = () => {
    let formdata = {
      RepairType: this.state.CRepairType,
      RepairUser: this.state.CRepairUser,
      RepairName: this.state.CRepairName,
      MachineNo: this.state.MachineNo,
      BarcodeList: this.state.dataList, // 把查询结果列表提交给服务端
    };
    this.setState({
      spinning: true,
      display: "flex",
      disabled: true,
      spinTip: "提交中,请稍后...",
    });
    ProductRepairService.SaveProductRepairBatch(formdata).then((result) => {
      if (result == undefined) {
        this.setState({ spinning: false, display: "none", disabled: false });
        return;
      }
      this.setState({ spinning: false, display: "none", disabled: false });
      Toast.info(result.msg || "提交成功", 1);
      if (result.Success !== false) {
        this.setState({ dataList: [] });
      }
    });
  };

  render() {
    return (
      <div className={styles.container}>
        {/* 上栏：查询条件及操作按钮 */}
        <div className={styles.queryBar}>
          <div className={styles.input}>
            <span className={styles.title}>维修工号：</span>
            <Input
              id="CRepairUser"
              allowClear={true}
              ref={(ref) => (this.repairUserInput = ref)}
              value={this.state.CRepairUser}
              style={{ width: "75%" }}
              placeholder="请扫描维修人条码"
              onChange={(e) => this.setState({ CRepairUser: e.target.value })}
              onBlur={(e) => {
                this.setState({ CRepairUser: e.target.value });
                this.GetEmpolyInfo();
              }}
              onPressEnter={(e) => {
                this.setState({ CRepairUser: e.target.value });
                this.GetEmpolyInfo();
              }}
              onFocus={() => this.StopKeyBoard("CRepairUser")}
              suffix={
                <img
                  src={scanurl}
                  width="25"
                  height="25"
                  onClick={() => this.Scan()}
                />
              }
            />
          </div>

          <div className={styles.input}>
            <span className={styles.title}>维修姓名：</span>
            <Input
              disabled={true}
              value={this.state.CRepairName}
              style={{ width: "75%" }}
            />
          </div>

          <div className={styles.input}>
            <span className={styles.title}>维修工序：</span>
            <Select
              showSearch
              optionFilterProp="children"
              style={{ width: "75%", marginLeft: "0px" }}
              value={this.state.CRepairType}
              placeholder="请选择维修工序"
              onChange={(value) => this.onRepairTypeChange(value)}
            >
              {this.state.repairTypeList.map((item, index) => {
                return (
                  <Select.Option key={item.CDIC_CODE} value={item.CDIC_NAME}>
                    {item.CDIC_NAME || item.CDIC_CODE}
                  </Select.Option>
                );
              })}
            </Select>
          </div>

          <div className={styles.input}>
            <span className={styles.title}>读码器名：</span>
            <Select
              showSearch
              optionFilterProp="children"
              style={{ width: "75%", marginLeft: "0px" }}
              value={this.state.MachineNo}
              placeholder="请选择读码器名"
              onChange={(value) => this.onMachineNoChange(value)}
            >
              {this.state.readerList.map((item, index) => {
                return (
                  <Select.Option key={item.CDIC_CODE} value={item.CDIC_NAME}>
                    {item.CDIC_NAME || item.CDIC_CODE}
                  </Select.Option>
                );
              })}
            </Select>
          </div>

          <div className={styles.input}>
            <span className={styles.title}>读码数量：</span>
            <InputNumber
              min={1}
              value={this.state.Qty}
              style={{ width: "75%" }}
              placeholder="请输入读码数量"
              onChange={(value) => this.setState({ Qty: value })}
            />
          </div>

          <div className={styles.bottom}>
            <Button
              className={styles.button}
              type={"default"}
              onClick={this.queryData}
            >
              查询
            </Button>
            <Button
              className={styles.button}
              type={"primary"}
              onClick={this.saveData}
              disabled={this.state.disabled}
            >
              保存
            </Button>
          </div>
        </div>

        {/* 下栏：查询结果卡片列表 */}
        <div className={styles.resultBar}>
          <div className={styles.resultTitle}>
            查询结果（{this.state.dataList.length}）
          </div>
          {this.state.dataList.length === 0 ? (
            <div className={styles.empty}>暂无数据，请先查询</div>
          ) : (
            this.state.dataList.map((item, index) => {
              return (
                <Card key={index} className={styles.card}>
                  <Card.Body>
                    <div className={styles.cardRow}>
                      <span className={styles.cardLabel}>条码：</span>
                      <span className={styles.cardValue}>{item.PNL || ""}</span>
                    </div>
                    <div className={styles.cardRow}>
                      <span className={styles.cardLabel}>产品编号：</span>
                      <span className={styles.cardValue}>{item.PrNo || ""}</span>
                    </div>
                    <div className={styles.cardRow}>
                      <span className={styles.cardLabel}>版本：</span>
                      <span className={styles.cardValue}>{item.Ver || ""}</span>
                    </div>
                    <div className={styles.cardRow}>
                      <span className={styles.cardLabel}>工单：</span>
                      <span className={styles.cardValue}>{item.LotNo || ""}</span>
                    </div>
                    <div className={styles.cardRow}>
                      <span className={styles.cardLabel}>读码时间：</span>
                      <span className={styles.cardValue}>
                        {item.ReadTime || ""}
                      </span>
                    </div>
                  </Card.Body>
                </Card>
              );
            })
          )}
        </div>

        <div
          style={{
            display: this.state.display,
            position: "absolute",
            width: "100%",
            height: "100%",
            justifyContent: "center",
            alignItems: "center",
            zIndex: 99,
          }}
        >
          <Spin spinning={this.state.spinning} tip={this.state.spinTip} />
        </div>
      </div>
    );
  }
}
