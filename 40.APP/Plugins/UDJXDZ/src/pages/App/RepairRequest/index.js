import Inherit from "../Inherit"; //引入继承的类
import styles from "./index.less";
import scanurl from "../../../assets/img/scan.png";
import { Toast, Modal, ImagePicker, View, Accordion, Text } from "antd-mobile";
import * as RepairRequestService from "../../../services/RepairRequest";
import { Input, Button, Select, Checkbox, Spin } from "antd";
import moment from "moment";
const { TextArea } = Input;
const imgData = [];
const Alert = Modal.alert;
window.PressRight = () => {
  if (window.callback != undefined) {
    window.callback.PressRight();
  }
};
window.UpLoadBarCodeText = function(barcode) {
  //加载RN传过来的扫描数描
  // alert(barcode);
  window.callback.UpLoadBarCodeText(barcode);
};
import * as Utils from "../../../utils/util";
// import { JsonFormatter } from "tslint/lib/formatters";
// import { getDate } from "lib/tool";
var imgFiles = [];
let imgDas = [];
let id = "";
export default class RepairRequest extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      files: imgData,
      multiple: false,
      item: undefined, //故障类别下拉选项
      districtData: [], //存储故障类别的全部数据
      CERROR_CODE: [], //存储故障类别的故障代码
      CERROR_CODE_item: "", //存储故障类别的故障代码
      CERROR_CODE_item_ID: "", //存储故障类别的故障代码
      CERROR_DESC: [], //存储故障类别的故障描述
      CERROR_DESC_item: "", //存储故障类别的故障描述
      CERROR_DESC_item_ID: "", //存储故障类别的故障描述
      // district: [], //存储故障类别的数据
      district: [], //设备子节点的数据
      itemName: "", //故障类别文字
      CREMARK: "", //故障描述
      CEQUIPMENT_ID: "", //设备ID
      //CWORKSHOP_NAME: "", //位置
      WorkshopData: [],
      Workshop: "",
      CEQUIPMENT_NAME: "", //设备名称
      CEQUIPMENT_CODE: "", //设备编号
      CERROR_ID: "",
      CDIC_CODE: "",
      CPROCESS_NAME: "",
      disabled: false,
      CSPEC: "", //设备型号
      CSUPPLIER_NO: "", //供应商信息
      CEQUIPMENT_MODEL_NAME: "",
      CEQUIPMENT_MODEL_CODE: "",
      activeKeys: ["0", "1"],
      checked: false, //是否紧急
      spinning: false, //控制Spin是否旋转
      display: "none", //控制Spin容器是否显示
      CIS_PRODUCT: false,
      CTYPE: false,
      CCLOSE_ISCLOSE: "N",
      CSTOP_REASON: "",
      pushAccounts: [
        "ceshi",
        // 'M063863'//任欢测试账号
      ],
      //imgDas:[]
    };
  }
  //接收服务中间件IP
  ReciveIp = (ip) => {
    //alert(ip)
    global.constants.serverip = ip;
    this.Get_WC_Info();
    // this.LoadDropData();
  };
  componentDidMount() {
    this.initUser(this);
    var h = document.body.scrollHeight;
    //监听页面尺寸变化
    window.addEventListener("resize", () => {
      // 解决键盘弹起后遮挡输入框的问题
      // if (document.activeElement.tagName == "INPUT" || document.activeElement.tagName == "TEXTAREA") {
      //   window.setTimeout(function () {
      //     document.activeElement.scrollIntoViewIfNeeded();
      //   }, 0);
      // }
      // //解决键盘弹起把固定在底部的按钮顶上去的问题
      // const bottomBtn = document.querySelector("#inputsubmit");
      // if (document.body.scrollHeight < h) {
      //   bottomBtn.style.display = "none";
      // }
      // else {
      //   bottomBtn.style.display = "block";
      // }
    });
    //重复扫描选中扫的条码/*  */
    window.addEventListener("keypress", function(e) {
      if (e.which == 13) {
        document.getElementById("equipmentCode").select();
      }
    });
    //聚焦第一个输入框
    this.RequestFocus(() => {
      this.input.select();
    });
    //PC端调试
    if (process.env.NODE_ENV == "development") {
      this.Get_WC_Info();
    }
  }

  // //获取故障类别下拉框数据
  // LoadDropData() {
  //   RepairRequestService.GetERRO().then((result) => {
  //     if (result && result.data) {
  //       let datas = result.data || [];
  //       let data = [];
  //       let CERROR_CODE=[];
  //       let CERROR_DESC=[];
  //       datas.map(d => {
  //         data.push({
  //           text: d.CERROR_NAME,
  //           value: d.CID
  //         })
  //         CERROR_CODE.push({
  //           text: d.CERROR_CODE,
  //           value: d.CID
  //         })
  //         CERROR_DESC.push({
  //           text: d.CERROR_CODE+' | '+d.CERROR_NAME+' | '+d.CERROR_DESC,
  //           value: d.CID
  //         })
  //       })
  //       this.setState({
  //         district: data,districtData:datas,CERROR_CODE,CERROR_DESC,
  //       });
  //     }
  //   });
  // }
  //获取故障类别下拉框数据
  LoadDropData(CID) {
    RepairRequestService.GetWcByID(CID).then((result) => {
      if (result && result.data) {
        let datas = result.data || [];
        let data = [];
        let CERROR_CODE = [];
        let CERROR_DESC = [];
        this.setState({
          district: datas,
        });
      }
    });
  }
  Get_WC_Info() {
    RepairRequestService.Get_WC_Info().then((result) => {
      if (result && result.data) {
        this.setState({
          WorkshopData: result.data,
        });
      }
    });
  }

  //获取二维码返回的信息
  UpLoadBarCodeText = (barcode) => {
    this.setState({ CEQUIPMENT_CODE: barcode });
    this.GetWcInfo(barcode);
  };

  PressRight() {
    this.goToSecondPage("历史记录", "");
  }

  // 删除图片
  DelImage = (index, fs) => {};

  onChange = (files, type, index) => {
    if (type === "remove") {
      this.setState(
        {
          imgDas: delete imgDas[index],
          files: files,
        },
        () => {
          console.log(imgDas, files, this.state.files, index, "imgDas");
        }
      );
    } else {
      //  let lastModified=(files[0].file.lastModified)//.substring(0,10)
      //  let timestamp=(new Date().getTime())//.substring(0,10)
      //   if((timestamp-lastModified)>60000){
      //       return Toast.info('当前图片选择错误,请选择现场拍照后上传')
      //   }
      this.setState({ files });
      //获取图片压缩后的文件
      imgFiles = [];
      files.forEach((file) => {
        let url = file.url;
        Utils.compress(url, 800, 0.7).then((data) => {
          imgFiles.push({
            ...file,
            url: data,
          });
        });
      });
      const formData = new FormData();
      // 将文件对象添加到 FormData 中
      formData.append("formFile", files[files.length - 1].file);
      RepairRequestService.UploadImages(formData).then((res) => {
        // console.log(res,'res');
        if (res.Success) {
          imgDas.push({
            CIMAGE_PATH: res.data.CFILE_PATH,
          });
        }
      });

      // console.log(this.state.files,imgDas, index,type,'files, type, index');
    }
  };

  onChangeTextArea = (e) => {
    this.setState({ CREMARK: e.target.value });
  };

  //获取设备信息
  GetWcInfo = (condition) => {
    RepairRequestService.GetWcInfo(condition).then((result) => {
      if (result && result.data) {
        //let CWC_NAME = result.data[0].CWC_NAME;
        // let CEQUIPMENT_NAME = result.data[0].CEQUIPMENT_NAME;
        // let CEQUIPMENT_CODE = result.data[0].CEQUIPMENT_CODE;
        //let CEQUIPMENT_ID = result.data[0].CID;
        // let CSPEC = result.data[0].CSPEC;
        // let CSUPPLIER_NO = result.data[0].CSUPPLIER_NO;
        // let CEQUIPMENT_MODEL_NAME = result.data[0].CEQUIPMENT_MODEL_NAME;
        // let CEQUIPMENT_MODEL_CODE = result.data[0].CEQUIPMENT_MODEL_CODE;
        // let CPROCESS_NAME = result.data[0].CPROCESS_NAME;
        this.setState(
          {
            CEQUIPMENT_NAME: result.data.CWC_NAME,
            // CEQUIPMENT_NAME: CEQUIPMENT_NAME,
            CEQUIPMENT_CODE: result.data.CWC_NO,
            CEQUIPMENT_ID: result.data.CID,
            // CSPEC: CSPEC,
            // CSUPPLIER_NO: CSUPPLIER_NO,
            // CEQUIPMENT_MODEL_NAME:CEQUIPMENT_MODEL_NAME,
            // CEQUIPMENT_MODEL_CODE: CEQUIPMENT_MODEL_CODE,
            // CPROCESS_NAME:CPROCESS_NAME
          },
          () => {
            this.LoadDropData(result.data.CID);
          }
        );
      } else {
        this.setState({
          CEQUIPMENT_CODE: "",
          CEQUIPMENT_NAME: "",
          CEQUIPMENT_ID: "",
        });
        Toast.info(result.msg, 1);
      }
    });
  };
  onSelectChange = (value, option) => {
    this.state.districtData.forEach((item) => {
      if (item.CID == value) {
        this.setState({
          CERROR_CODE_item: item.CERROR_CODE,
          CERROR_DESC_item:
            item.CERROR_CODE +
            " | " +
            option.children +
            " | " +
            item.CERROR_DESC,
          item: value,
          itemName: option.children,
          CERROR_CODE_item_ID: value,
          CERROR_DESC_item_ID: value,
        });
      }
    });
  };
  onSelectChange1 = (value, option) => {
    this.setState({ item: value });
  };
  onSelectChange2 = (value, option) => {
    this.setState({ Workshop: value });
  };

  Scan = () => {
    let obj = {
      type: "scanbarcode",
    };
    let platform = navigator.platform.toString().toLowerCase();
    if (platform.indexOf("linux") >= 0) {
      //安卓设备
      window.ReactNativeWebView.postMessage(
        JSON.stringify(JSON.stringify(obj))
      );
    } else if (platform.indexOf("iphone") >= 0) {
      //iOS设备
      window.webkit.messageHandlers.ReactNativeWebView.postMessage(obj);
    } else {
      Toast.info("该操作系统下暂时不支持扫描二维码的功能！", 1);
    }
  };

  showAlert = () => {
    let code = this.state.CEQUIPMENT_NAME.trim();
    if (!code && !this.state.CTYPE) {
      Toast.info("请输入设备编码并回车");
      this.input.select();
      return;
    }
    if (this.state.CCLOSE_ISCLOSE == "Y" && this.state.CSTOP_REASON == "") {
      Toast.info("请选择停机原因");
      return;
    }
    //  if(!this.state.CWORKSHOP_NAME){
    //   Toast.info("请输入设备编码");
    //   return;
    // }
    Alert("确认弹窗", "您确认提交数据吗?", [
      { text: "否" },
      { text: "是", onPress: () => this.commit() },
    ]);
  };
  //接收用户数据
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    //当前用户名
    this.UserName = data[1];
    this.UserCode = data[0];
  };
  commit = () => {
    if (
      (this.state.CEQUIPMENT_ID == null || this.state.CEQUIPMENT_ID == "") &&
      !this.state.CTYPE
    ) {
      Toast.info("请输入设备编码并回车");
      return;
    }
    if (this.state.CTYPE && !this.state.Workshop) {
      Toast.info("请选择车间");
      return;
    }
    let formdata = [];
    let IMAGE_LIST = [];
    for (var index in imgFiles) {
      IMAGE_LIST.push({
        CIMAGE_TYPE: "1",
        CPICTURE_NAME: imgFiles[index].file.name,
        data: imgFiles[index].url,
      });
    }
    let CSTATION_NAME = "";
    if (this.state.CTYPE) {
      this.state.WorkshopData.forEach((item) => {
        if (item.CSTATION_ID == this.state.Workshop) {
          CSTATION_NAME = item.CSTATION_NAME;
        }
      });
    }

    formdata = {
      CWC_ID: this.state.CTYPE ? -1 : this.state.CEQUIPMENT_ID, //设备ID
      CWC_NO: this.state.CTYPE ? "" : this.state.CEQUIPMENT_CODE, //设备ID
      // CERROR_ID: this.state.item, //设备设备类型ID
      CAPPLY_MAN: this.UserCode, //报修人员账号
      CSTATUS: "REPAIR_DOCUMENT_STATUS_NEW", //报修状态
      CERROR_DESC: this.state.CREMARK, //备注
      CIS_URGENT: this.state.checked ? "Y" : "N", //
      CCLOSE_ISCLOSE: this.state.CCLOSE_ISCLOSE, //
      CSTOP_REASON: this.state.CSTOP_REASON || 0, //
      CIS_PRODUCT: this.state.CIS_PRODUCT ? "Y" : "N",
      CTYPE: this.state.CTYPE ? "1" : "0",
      REPAIR_TYPE: this.state.CTYPE ? "厂房设施" : "设备设施",
      CSTATION_NAME: this.state.CTYPE ? CSTATION_NAME : "",
      CSTATION_ID: this.state.CTYPE ? this.state.Workshop : -1,
      ImageList: imgDas, //图片
      CWC_CHILDREN: this.state.item, //设备子节点
    };
    this.setState({ spinning: true, display: "flex", disabled: true });
    RepairRequestService.AddRepairDoc(formdata).then((result) => {
      this.setState({ spinning: false, display: "none", disabled: false });
      Toast.info(result.msg);
      //this.sendMessage();
      this.setState({
        // imgDas:[],
        CEQUIPMENT_CODE: "",
        CEQUIPMENT_ID: "",
        CEQUIPMENT_NAME: "",
        item: "",
        CREMARK: "",
        checked: false,
        files: [],
        // CCLOSE_ISCLOSE: "N",//设备状态
        // CSTOP_REASON: "",//设备状态
        CIS_PRODUCT: false,
        CTYPE: false,
      });
    });
  };

  //推送消息
  sendMessage() {
    let time = moment().format("YYYY-MM-DD HH:mm:ss");
    RepairRequestService.GetDataBySp1(
      "SP_EAM_MAINTAIN_APP_API",
      "GET_USERNAME",
      "UN:" + this.UserName
    ).then((result1) => {
      let summary = `${time}  ${result1.data[0].CDISPLAY_NAME}\n`;
      summary += `报修工序:${this.state.CPROCESS_NAME}\n`;
      summary += `报修设备:${this.state.CEQUIPMENT_NAME}\n`;
      summary += `报修故障:${this.state.itemName}\n`;
      //summary += `设备位置:${this.state.CWORKSHOP_NAME}`;

      let pushAccounts = [];
      this.state.pushAccounts.forEach((i) => {
        pushAccounts.push({
          CUSER_NAME: i,
          CGROUP_NO: "",
        });
      });

      RepairRequestService.GetDataBySp1(
        "SP_EAM_MAINTAIN_APP_API",
        "NEWREPAIR",
        "CN:" + this.state.CEQUIPMENT_CODE
      ).then((result) => {
        for (let i = 0; i < result.data.length; i++) {
          pushAccounts.push(result.data[i]);
        }

        pushAccounts.forEach((name) => {
          let message = {
            CBEHAVIOR_PATH: "http:/App/RepairAssign",
            CDATETIME_CREATED: time,
            CID: Utils.GetGuid(),
            CMODULE_NAME: "维修指派",
            CMSG_CONTENT:
              name.CGROUP_NO == "HG_REPAIR" ? "维修指派通知" : "设备报修通知",
            CMSG_NO: Utils.GetGuid(),
            CMSG_SUMMARY: summary,
            CMSG_TITLE:
              name.CGROUP_NO == "HG_REPAIR" ? "维修指派通知" : "设备报修通知",
            CMSG_TYPE_ID: "0FA9C64C-8709-4795-9500-0D7601FA2E6D",
            CPARAMS: null,
            CSEND_TYPE: "APP",
            CSEND_USER: name.CUSER_NAME,
            CUSER_CREATED: this.UserName,
          };
          //推送APP消息
          this.PushMessage(message);
          //推送企业微信消息
          this.PushWXMessage(name.CUSER_NAME, summary);
        });
        this.clear();
      });
    });
  }

  clear = () => {
    this.setState({
      item: undefined, //设备状态下拉框选择项
      CEQUIPMENT_MODEL_CODE: "", //设备编号
      CEQUIPMENT_MODEL_NAME: "", //设备名称
      CEQUIPMENT_CODE: "", //设备编号扫描框
      CREMARK: "", //故障描述
      CEQUIPMENT_ID: "", //设备ID
      //CWORKSHOP_NAME: "", //设备位置
      CEQUIPMENT_NAME: "", //设备名称
      CERROR_ID: "",
      CDIC_CODE: "",
      CSPEC: "", //设备型号
      CSUPPLIER_NO: "", //供应商信息
      files: [],
    });
  };

  render() {
    return (
      <div className={styles.container}>
        <div className={styles.input}>
          <span className={styles.title}>厂房报修：</span>
          <Checkbox
            checked={this.state.CTYPE}
            onChange={(e) =>
              this.setState({
                CTYPE: e.target.checked,
                CEQUIPMENT_CODE: "",
                CEQUIPMENT_ID: "",
                CEQUIPMENT_NAME: "",
              })
            }
          ></Checkbox>
        </div>
        {this.state.CTYPE ? (
          <div className={styles.input}>
            <span className={styles.title}>选择车间:</span>
            <Select
              showSearch
              filterOption={true}
              // disabled={this.state.CTYPE}
              optionFilterProp="children"
              // optionLabelProp="children"
              autoClearSearchValue={false}
              style={{ width: "75%", marginLeft: "10px" }}
              value={this.state.Workshop}
              placeholder="请选择选择车间"
              onChange={(value, option) => {
                this.onSelectChange2(value, option);
              }}
            >
              {this.state.WorkshopData.map((item, index) => {
                return (
                  <Select.Option
                    key={item.CSTATION_ID}
                    value={item.CSTATION_ID}
                  >
                    {item.CSTATION_NAME}
                  </Select.Option>
                );
              })}
            </Select>
          </div>
        ) : (
          <div className={styles.input}>
            <span className={styles.title}>扫描设备:</span>
            <Input
              id="equipmentCode"
              disabled={this.state.CTYPE}
              allowClear={true}
              ref={(ref) => (this.input = ref)}
              value={this.state.CEQUIPMENT_CODE}
              style={{
                width: "80%",
              }}
              placeholder="请扫描设备二维码"
              onChange={(e) =>
                this.setState({ CEQUIPMENT_CODE: e.target.value })
              }
              onPressEnter={(e) => {
                let code = e.target.value;
                this.setState({ CEQUIPMENT_CODE: code });
                this.GetWcInfo(code);
              }}
              onFocus={() => {
                this.StopKeyBoard("equipmentCode");
              }}
              suffix={
                <img src={scanurl} width="25" height="25" onClick={this.Scan} />
              }
            />
          </div>
        )}

        <Accordion
          activeKey={this.state.activeKeys}
          onChange={(key) => {
            this.setState({ activeKeys: key });
          }}
        >
          <Accordion.Panel
            header={<Text className={styles.panel_title}>设备基础信息</Text>}
            key="0"
          >
            <View style={{ display: "flex", flexDirection: "column" }}>
              <Text className={styles.panel_text}>
                设备编号: {this.state.CEQUIPMENT_CODE}
              </Text>
              <Text className={styles.panel_text}>
                设备名称：{this.state.CEQUIPMENT_NAME}
              </Text>
              {/* <Text className={styles.panel_text}>
                设备位置：{this.state.CWORKSHOP_NAME}
              </Text>
              <Text className={styles.panel_text}>
                设备型号：{this.state.CEQUIPMENT_MODEL_NAME}
              </Text>
              <Text className={styles.panel_text}>
                供应商：{this.state.CSUPPLIER_NO}
              </Text> */}
            </View>
          </Accordion.Panel>
          <Accordion.Panel
            header={<Text className={styles.panel_title}>故障信息</Text>}
            className="pad"
            key="1"
          >
            <View style={{ display: "flex", flexDirection: "column" }}>
              <View className={styles.panel_view1}>
                <span style={{ width: "80px" }}>设备子节点:</span>
                <Select
                  showSearch
                  filterOption={true}
                  disabled={this.state.CTYPE}
                  optionFilterProp="children"
                  optionLabelProp="children"
                  autoClearSearchValue={false}
                  style={{ width: "70%", marginLeft: "10px" }}
                  value={this.state.item}
                  placeholder="请选择设备子节点"
                  onChange={(value, option) => {
                    this.onSelectChange1(value, option);
                  }}
                >
                  {this.state.district.map((item, index) => {
                    return (
                      <Select.Option key={item.CWC_NAME} value={item.CID}>
                        {item.CWC_NAME}
                      </Select.Option>
                    );
                  })}
                </Select>
              </View>
              <View
                style={{ display: "flex", justifyContent: "space-between" }}
              >
                <View className={styles.panel_view1}>
                  <span style={{ width: "80px" }}>设备状态:</span>
                  <Checkbox.Group
                    style={{ marginLeft: 10 }}
                    defaultValue={[this.state.CCLOSE_ISCLOSE]}
                    onChange={(e) => {
                      this.setState({
                        CCLOSE_ISCLOSE: e[0] || "N",
                        CSTOP_REASON: "",
                      });
                    }}
                  >
                    <Checkbox value="Y">停机</Checkbox>
                    {/* <Checkbox
                  value='Y'
                  >停机
                  </Checkbox> */}
                  </Checkbox.Group>
                  {
                    <View
                      style={{
                        display: "flex",
                        justifyContent: "space-between",
                      }}
                      className={styles.panel_view1}
                    >
                      <View style={{ width: "70px" }}>停机原因:</View>
                      <Select
                        showSearch
                        filterOption={true}
                        disabled={this.state.CCLOSE_ISCLOSE == "N"}
                        style={{ width: "110px", flex: "1 1 auto" }}
                        value={this.state.CSTOP_REASON}
                        placeholder=""
                        onChange={(e) => {
                          this.setState({ CSTOP_REASON: e });
                        }}
                      >
                        <Select.Option value="1">设备故障</Select.Option>
                        <Select.Option value="2">影响品质</Select.Option>
                      </Select>
                    </View>
                  }
                </View>
              </View>
              <View
                style={{ display: "flex", justifyContent: "space-between" }}
              >
                <View className={styles.panel_view1}>
                  <span style={{ width: "80px" }}></span>
                  <Checkbox
                    style={{ marginLeft: 10 }}
                    checked={this.state.checked}
                    onChange={(e) =>
                      this.setState({ checked: e.target.checked })
                    }
                  >
                    是否紧急
                  </Checkbox>
                  {/* <Checkbox
                  style={{ marginLeft: 10, marginBottom: 10 }}
                  checked={this.state.CCLOSE_ISCLOSE}
                  onChange={e => this.setState({ CCLOSE_ISCLOSE: e.target.checked })}
                >是否停机
                </Checkbox> */}

                  <Checkbox
                    style={{ marginLeft: 10 }}
                    checked={this.state.CIS_PRODUCT}
                    onChange={(e) =>
                      this.setState({ CIS_PRODUCT: e.target.checked })
                    }
                  >
                    是否影响生产
                  </Checkbox>
                </View>
              </View>
              {/* <View className={styles.panel_view1}>
                故障代码:
                <Select
                  style={{ width: "75%", marginLeft: "10px" }}
                  showSearch
                  optionFilterProp="children"
                  value={this.state.CERROR_CODE_item_ID}
                  placeholder='请选择故障类别代码'
                  onChange={(value, option) => { this.onSelectChange(value, option) }}
                >
                  {this.state.CERROR_CODE.map((item, index) => {
                    return (
                      <Select.Option key={item.value + index} value={item.value}>{item.text}</Select.Option>
                    );
                  })}
                </Select>
              </View> */}
              {/* <View className={styles.panel_view1}>
                故障类别描述:
                <Select
                  style={{ width: "67%", marginLeft: "10px" }}
                  showSearch
                  optionFilterProp="children"
                  value={this.state.CERROR_DESC_item_ID}
                  placeholder='请选择故障类别描述'
                  onChange={(value, option) => { this.onSelectChange(value, option) }}
                >
                  {this.state.CERROR_DESC.map((item, index) => {
                    return (
                      <Select.Option key={item.value + index} value={item.value}>{item.text}</Select.Option>
                    );
                  })}
                </Select>
              </View> */}
              <View className={styles.panel_view2}>
                <span style={{ width: "80px" }}>故障描述:</span>

                <TextArea
                  onChange={(e) => this.onChangeTextArea(e)}
                  rows={4}
                  value={this.state.CREMARK}
                  style={{ marginLeft: "10px", width: "70%" }}
                ></TextArea>
              </View>
              <View className={styles.panel_view3}>
                <span style={{ width: "80px" }}>添加图片:</span>

                <ImagePicker
                  style={{
                    height: "60px",
                    width: "180px",
                  }}
                  files={this.state.files}
                  onChange={this.onChange}
                  onImageClick={(index, fs) => this.DelImage(index, fs)}
                  selectable={this.state.files.length < 7}
                  multiple={this.state.multiple}
                />
              </View>
            </View>
          </Accordion.Panel>
        </Accordion>
        <div className={styles.bottom}>
          <Button
            className={styles.button}
            type={"default"}
            onClick={this.clear}
          >
            取消
          </Button>
          <Button
            className={styles.button}
            type={"primary"}
            onClick={this.showAlert}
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
