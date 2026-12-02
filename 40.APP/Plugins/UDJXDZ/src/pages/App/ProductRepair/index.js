import Inherit from "../Inherit";
import styles from "./index.less";
import scanurl from "../../../assets/img/scan.png";
import { Toast, Modal, View } from "antd-mobile";
import * as ProductRepairService from "../../../services/ProductRepair";
import { Input, Button, Select, Spin, message} from "antd";

const Alert = Modal.alert;
var key = "1";

window.UpLoadBarCodeText = function (barcode) {
  if (window.callback != undefined) {
    window.callback.UpLoadBarCodeText(barcode);
  }
};

export default class ProductRepair extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      CBarcode: "", //条码
      CBarCodeType: "", //条码类型
      CItem_No: "", //产品编号
      CLotNo: "", //工单号
      CRepairType: "", //维修工序
      CRepairUser: "", //维修人
      CRepairName: "", //维修人姓名
      repairTypeList: [], //维修工序字典数据
      disabled: false, //提交按钮禁用
      spinning: false, //控制Spin是否旋转
      display: "none", //控制Spin容器是否显示
    };
  }

  //接收服务中间件IP
  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    this.LoadRepairTypeList();
  };

  componentDidMount() {
    this.initUser(this);
    //重复扫描时选中条码输入框
    window.addEventListener("keypress", (e) => {
      if (e.which == 13) {
        document.getElementById("CBarcode").select();
      }
    });
    //聚焦第一个输入框
    this.RequestFocus(() => {
      this.barcodeInput.select();
    });
    //PC端调试
    if (process.env.NODE_ENV == "development") {
      this.LoadRepairTypeList();
    }
  }

  //加载维修工序字典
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

  //接收扫码返回的条码
  UpLoadBarCodeText = (barcode) => {
    if(key=="1"){
      this.setState({ CBarcode: barcode });
      this.GetBarcodeInfo(barcode);
    }
    else if(key=="2"){
      this.setState({ CRepairUser: barcode });
      this.GetEmpolyInfo();
    }
  };

  //扫码
  Scan = (index) => {
    key = index;
    let obj = { type: "scanbarcode" };
    let platform = navigator.platform.toString().toLowerCase();
    if (platform.indexOf("linux") >= 0) {
      window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
    } 
    else if (platform.indexOf("iphone") >= 0) {
      window.webkit.messageHandlers.ReactNativeWebView.postMessage(obj);
    } 
    else {
      message.error({
        content: "该操作系统下暂时不支持扫描二维码的功能！",
        style: {
          marginTop: "20vh",
        },
      });
    }
  };

  //根据条码获取信息
  GetBarcodeInfo = () => {
    if (this.state.CBarcode.trim() != "") { 
      ProductRepairService.GetBarcodeInfo(this.state.CBarcode.trim()).then((result) => {
        if (result == undefined) return;
        if (result && result.data && result.data.CItem_No !="") {
          this.setState({
            CBarCodeType: result.data.CBarCodeType || "",
            CItem_No: result.data.CItem_No || "",
            CLotNo: result.data.CLotNo || "",
          });
        } 
        else {
          this.setState({
            CBarCodeType: "",
            CItem_No: "",
            CLotNo: "",
          });
        }
      });
    }
    else{
      this.setState({
        CBarCodeType: "",
        CItem_No: "",
        CLotNo: "",
      });
    }
  };

  //维修工序选择变化
  onRepairTypeChange = (value) => {
    this.setState({ CRepairType: value });
  };

  GetEmpolyInfo = () => {
    if (this.state.CRepairUser != ""){
      ProductRepairService.GetEmpolyInfo(this.state.CRepairUser.trim()).then((result) => {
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
      });
    }
    else{
      this.setState({
        CRepairName: "",
      });
    }
  };

  //保存数据
  saveData = () => {
     if (!this.state.CBarcode || this.state.CBarcode.trim() === "") {
       message.error({
         content: "请扫描条码",
         style: {
           marginTop: "20vh",
         },
       });
       this.barcodeInput.select();
       return;
     }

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
        content: "请输入维修人",
        style: {
          marginTop: "20vh",
        },
      });
      return;
    }
    
    if (!this.state.CItem_No || this.state.CItem_No.trim() === "") {
      Alert("信息提示", "条码不存，您确认提交数据吗?", [
        { text: "否" },
        { text: "是", onPress: () => this.commit() },
      ]);
    }
    else{
      // Alert("信息提示", "您确认提交数据吗?", [
      //   { text: "否" },
      //   { text: "是", onPress: () => this.commit() },
      // ]);
      this.commit();
    }
  };

  //提交数据
  commit = () => {
    let formdata = {
      CBarcode: this.state.CBarcode,
      CBarCodeType: this.state.CBarCodeType,
      CItem_No: this.state.CItem_No,
      CLotNo: this.state.CLotNo,
      CRepairType: this.state.CRepairType,
      CRepairUser: this.state.CRepairUser,
      CRepairName: this.state.CRepairName,
    };
    this.setState({ spinning: true, display: "flex", disabled: true });
    ProductRepairService.SaveProductRepair(formdata).then((result) => {
      if (result == undefined) return;
      this.setState({ spinning: false, display: "none", disabled: false });
      Toast.info(result.msg || "提交成功", 1);
      //提交成功后清空数据
      if (!result.Success || result.Success === undefined) {
        //接口未返回成功标志，默认成功
      }
      this.clearData();
    });
  };

  //清空数据
  clearData = () => {
    this.setState(
      {
        CBarcode: "",
        CBarCodeType: "",
        CItem_No: "",
        CLotNo: "",
        //CRepairType: "",
      },
      () => {
        this.barcodeInput.select();
      }
    );
  };

  render() {
    return (
      <div className={styles.container}>
        <div className={styles.input}>
          <span className={styles.title}>条码：</span>
          <Input
            id="CBarcode"
            allowClear={true}
            ref={(ref) => (this.barcodeInput = ref)}
            value={this.state.CBarcode}
            style={{ width: "75%" }}
            placeholder="请扫描条码"
            onChange={(e) => this.setState({ CBarcode: e.target.value })}
            onBlur={(e) => {           
              this.setState({ CBarcode: e.target.value });
              this.GetBarcodeInfo();
            }}
            onPressEnter={(e) => {
              this.setState({ CBarcode: e.target.value });
              this.GetBarcodeInfo();
            }}
            onFocus={() => this.StopKeyBoard("CBarcode")}
            suffix={
              <img
                src={scanurl}
                width="25"
                height="25"
                onClick={() => this.Scan("1")}
              />
            }
          />
        </div>

        <div className={styles.input}>
          <span className={styles.title}>条码类型：</span>
          <Input
            disabled={true}
            value={this.state.CBarCodeType}
            style={{ width: "75%" }}
            readOnly={true}
          />
        </div>

        <div className={styles.input}>
          <span className={styles.title}>产品编号：</span>
          <Input
            disabled={true}
            value={this.state.CItem_No}
            style={{ width: "75%" }}
            readOnly={true}
          />
        </div>

        <div className={styles.input}>
          <span className={styles.title}>工单号：</span>
          <Input
            disabled={true}
            value={this.state.CLotNo}
            style={{ width: "75%" }}
            readOnly={true}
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
                <Select.Option
                  key={item.CDIC_CODE}
                  value={item.CDIC_NAME}
                >
                  {item.CDIC_NAME || item.CDIC_CODE}
                </Select.Option>
              );
            })}
          </Select>
        </div>

        <div className={styles.input}>
          <span className={styles.title}>维修工号：</span>
          <Input
            id="CRepairUser"
            allowClear={true}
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
                onClick={() => this.Scan("2")}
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

        <div className={styles.bottom}>
          <Button
            className={styles.button}
            type={"default"}
            onClick={this.clearData}
          >
            取消
          </Button>
          <Button
            className={styles.button}
            type={"primary"}
            onClick={this.saveData}
            disabled={this.state.disabled}
          >
            提交
          </Button>
        </div>

        <div
          style={{
            display: this.state.display,
            position: "absolute",
            width: "100%",
            height: "100%",
            justifyContent: "center",
            alignItems: "center",
          }}
        >
          <Spin spinning={this.state.spinning} tip="提交中,请稍后..." />
        </div>
      </div>
    );
  }
}
