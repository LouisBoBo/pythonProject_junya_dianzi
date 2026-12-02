<template>
  <div class="MaintenancePlans1">
    <div
      style="
        text-align: center;
        font-size: 18px;
        font-weight: bold;
        color: #000;
      "
    >
      {{ this.Month }}-{{ this.PlansTypeName }}保养计划
    </div>
    <div
      style="
        font-size: 16px;
        font-weight: bold;
        color: #000;
        text-align: center;
        margin-bottom: 10px;
        display: flex;
        justify-content: space-between;
        align-items: center;
      "
    >
      <!-- 左侧：制作人 + 日期 -->
      <div>
        <span style="margin-right: 30px"
          >制作人：{{ InspectInfo.CINSPECT_USER_NAME }}</span
        >
        <span>日期：{{ InspectInfo.CINSPECT_TIME }}</span>
      </div>
      <!-- 右侧：新增按钮 -->
      <!-- <el-button type="primary" size="mini" @click="add">新增</el-button> -->
    </div>
    <vxe-table
      border
      stripe
      align="center"
      :data="projectDetails"
      height="90%"
      width="100%"
      :column-config="{ resizable: true }"
      :row-config="{ isHover: true }"
      :edit-config="{ trigger: 'click', mode: 'cell', showStatus: true }"
    >
      <vxe-column title="序号" fixed="left" type="seq" width="50"></vxe-column>
      <vxe-column
        fixed="left"
        field="CDEVICE_NAME"
        title="设备名称"
        width="100"
        :edit-render="{
          name: 'input',
          attrs: {
            placeholder: '设备名称',
          },
        }"
      >
      </vxe-column>
      <!-- <vxe-column fixed="left" field="CDEVICE_NAME" title="设备名称" width="160">
                <template #default="{ row }">
                    <el-select style="width: 100%" filterable clearable v-model="row.CDEVICE_CID" placeholder="请选择设备"
                        value-key="CWC_ID">
                        <el-option v-for="item in DeviceData" :key="item.CWC_ID" :label="item.CWC_NAME"
                            :value="item.CWC_ID"></el-option>
                    </el-select>
                </template>
      </vxe-column> -->
      <vxe-column
        fixed="left"
        field="CMAINTENANCE_TIME"
        title="保养时间(H)"
        width="100"
        :edit-render="{
          name: 'input',
          attrs: {
            placeholder: '保养时间',
          },
        }"
      ></vxe-column>
      <vxe-column title="1" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="2" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="3" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="4" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="5" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="6" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="7" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="8" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="9" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="10" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="11" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="12" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="13" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="14" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="15" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="16" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="17" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="18" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="19" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="20" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="21" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="22" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="23" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="24" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="25" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="26" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="27" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column title="28" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column v-if="this.days >= 29" title="29" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column v-if="this.days >= 30" title="30" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column v-if="this.days >= 31" title="31" width="40">
        <template #default="{ row, column }">
          <el-checkbox
            :checked="row.CDAY === column.title"
            @change="(checked) => handleCheck(row, column, checked)"
          ></el-checkbox>
        </template>
      </vxe-column>
      <vxe-column v-if="false" fixed="right" title="操作" width="60">
        <template #default="{ row }">
          <el-button
            type="text"
            style="color: #f56c6c"
            @click="removeReworkFlow(row)"
            >删除</el-button
          >
        </template>
      </vxe-column>
    </vxe-table>
  </div>
</template>

<script>
import {
  SaveProject,
  UpdateDefectiveData,
  UploadAttaches,
  GetWorkOrderList,
  GeteviceListByAreaCID,
  GetNotSelectedWc,
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";

export default {
  name: "MaintenancePlans1",
  props: {
    detailData: {
      type: Array,
      default: "",
    },
    PlansType: {
      type: String,
      default: "",
    },
    PlansTypeName: {
      type: String,
      default: "",
    },
    Month: {
      type: String,
      default: "",
    },
  },
  data() {
    return {
      DeviceData: [], //设备列表
      checked: [],
      mergeCells: [
        { row: 1, col: 1, rowspan: 5 },
        { row: 1, col: 2, rowspan: 5 },
        { row: 1, col: 3, rowspan: 5 },
        { row: 1, col: 8, rowspan: 5 },
        { row: 6, col: 1, rowspan: 5 },
        { row: 6, col: 2, rowspan: 5 },
        { row: 6, col: 3, rowspan: 5 },
        { row: 6, col: 8, rowspan: 5 },
        { row: 11, col: 1, rowspan: 5 },
        { row: 11, col: 2, rowspan: 5 },
        { row: 11, col: 3, rowspan: 5 },
        { row: 11, col: 8, rowspan: 5 },
        { row: 16, col: 1, rowspan: 2 },
        { row: 16, col: 2, rowspan: 2 },
        { row: 16, col: 3, rowspan: 2 },
        { row: 16, col: 8, rowspan: 2 },
      ],
      projectDetails: [], //计划详情
      //检验列表
      inspectList1: [
        {
          CDEVICE_CID: "",
          CMAINTENANCE_TIME: "",
          CPROJECT_AREA_CID: "",
          CDAY: "",
          CMONTH: "",
          CREAMARK: "",
        },
        {
          CDEVICE_CID: "",
          CMAINTENANCE_TIME: "",
          CPROJECT_AREA_CID: "",
          CDAY: "",
          CMONTH: "",
          CREAMARK: "",
        },
        {
          CDEVICE_CID: "",
          CMAINTENANCE_TIME: "",
          CPROJECT_AREA_CID: "",
          CDAY: "",
          CMONTH: "",
          CREAMARK: "",
        },
      ],
      //检验列表
      isEditable: true,
      loading: false,
      fileList: [],
      AttachList: [],
      option: [0, 1, 2],
      options: {
        0: "",
        1: "PP",
        2: "覆铜板",
        3: ["阻焊", "字符", "塞孔"],
        4: ["钻咀", "槽刀", "锣刀"],
      },
      formData: {
        CFORM_NO: "",
        CCUSTOMER_NAME: "",
        CLOT_NO: "",
        CPRODUCT_MODEL: "",
        CPROCESS_NAME: "",
        CRESP_PROCESS_ID: "",
        NQTY: "",
        CUNIT: "PNL",
        NAREA: "",
        CRETURN_REASON: "",
        CAPPLICANT_MAN_NAME: "",
        CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
      },
      Dis: null,
      InspectInfo: {
        CMATERIAL: "",
        CSPEC: "",
        CINCOMING_DATE: "",
        CSUPPLIER: "",
        CQUANTITY: "",
        CBATCH_NO: "",
        CINSPECT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
        CINSPECT_USER_NAME:
          getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "张三", //申请人, //处理人账号,
        CSTATUS: 1,
        CAPPROVED_USER_NAME: null,
        CAPPROVED_TIME: null,
        CRESULT: "",
        CTEMPLATE_TYPE: this.PlansType,
        CTEMPERATURE: "",
        CHUMIDITY: "",
      },
      days: null,
    };
  },
  created() {
    this.init();
    this.updateDays();
    this.GeteviceListByAreaCID();
    this.GetNotSelectedWc();
  },
  mounted() {
    this.init();
  },
  methods: {
    //返回当月天数
    updateDays() {
      const [year, month] = this.Month.split("-").map(Number);
      this.days = new Date(year, month, 0).getDate();
      //   console.log("day", this.days);
    },
    //选择设备后处理
    DeviceSelect(selectedValue) {
      // 当使用clearable清空时，selectedValue为null
      if (!selectedValue) {
        this.CDEVICE_CODE = "";
        this.CDEVICE_NAME = "";
        return;
      }

      // 根据选中的值查找完整设备信息
      const selectedDevice = this.selectData.find(
        (item) => item.CWC_NO === selectedValue
      );

      if (selectedDevice) {
        // v-model已自动更新CDEVICE_CODE，此处只需更新名称
        this.CDEVICE_NAME = selectedDevice.CWC_NAME;
      } else {
        console.warn("未找到对应的设备信息");
        this.CDEVICE_CODE = ""; // 清空非法值
        this.CDEVICE_NAME = "";
      }
      // console.log(this.CDEVICE_CODE, '--', this.CDEVICE_NAME)
    },
    // 获取待选设备
    GetNotSelectedWc() {
      let params = {
        condition: "",
      };
      GetNotSelectedWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.DeviceData = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    //选中复选框
    handleCheck(row, column, checked) {
      if (checked) {
        // 选中时：设置当前列的 title 到 row.CDAY
        row.CDAY = column.title;
        // console.log("--", checked, "--");
        // console.log("projectDetails", this.projectDetails);
      } else {
        // 取消选中时：如果当前是已选中的列，则清空
        if (row.CDAY === column.title) {
          row.CDAY = "";
          // console.log('--', row.CDAY, '--')
          console.log(this.projectDetails);
        }
      }
    },
    //获取区域设备信息
    GeteviceListByAreaCID() {
      GeteviceListByAreaCID({ cid: this.PlansType }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // console.log(res.data)
          // 确保每个选项都有唯一的CID
          res.data.Datas.forEach((item) => {
            this.projectDetails.push({
              CDEVICE_NAME: item.CDEVICE_NAME,
              CDEVICE_CID: item.CID,
              CMAINTENANCE_TIME: item.CMAINTENANCE_TIME,
              CPROJECT_AREA_CID: item.CAREA_CID,
              CDAY: "",
              CMONTH: moment().add(1, "month").format("YYYY-MM"),
              CREAMARK: "",
            });
          });
          // console.log(this.projectDetails)
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    //删除行
    removeReworkFlow(row) {
      const index = this.projectDetails[this.PlansType].indexOf(row);
      if (index > -1) {
        this.projectDetails[this.PlansType].splice(index, 1);
      }
    },
    add() {
      this.projectDetails.push({
        CDEVICE_NAME: "",
        CDEVICE_CID: "",
        CMAINTENANCE_TIME: "",
        CPROJECT_AREA_CID: this.PlansType,
        CDAY: "",
        CMONTH: moment().month() + 2,
        CREAMARK: "",
      });
    },
    // 组件初始化数据
    init() {
      //初始化IQC物料
      if (this.PlansType < 3) {
        this.InspectInfo.CMATERIAL = this.options[this.PlansType];
      }
      // 初始化申请人信息
      this.formData.CAPPLICANT_MAN_NAME = localStorage.getItem("userInfo")
        ? JSON.parse(localStorage.getItem("userInfo")).CDISPLAY_NAME
        : "";
      this.formData.CAPPLICANT_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
      // 如果有传入的数据，则合并数据
      if (this.data) {
        this.formData = {
          ...this.formData,
          ...this.data,
        };
      }
      // 如果有附件列表，则初始化附件列表
      if (this.data1?.AttachList?.length) {
        this.AttachList = [...this.data1.AttachList];
        this.AttachList.forEach((item) => {
          item.name = item.CPATH.split("/")[item.CPATH.split("/").length - 1];
        });
      }
    },
    // 文件改变时的处理方法
    handleFileChange(file) {
      this.fileList.push(file);
    },
    // 移除文件前的处理方法
    handleFileRemove(file) {
      const index = this.fileList.findIndex((item) => item.uid === file.uid);
      if (index !== -1) {
        this.fileList.splice(index, 1);
      }
      return true;
    },
    // 处理附件点击事件
    edit(file) {
      window.open(window.location.origin + "/" + file.CPATH);
    },
    // 删除已上传的附件
    close1(row) {
      this.AttachList.forEach((item, index) => {
        if (item.name == row.name) {
          this.AttachList.splice(index, 1);
          index--;
        }
      });
    },
    // 获取Lot卡号列表
    getLotList(itemId = 0) {
      GetWorkOrderList({
        condition: "",
        itemId: itemId,
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // 确保每个选项都有唯一的CID
          this.options.workOrders = res.data.Datas.map((item) => ({
            ...item,
            CID: item.CID || Date.now(),
          }));
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    // 生产型号改变时更新Lot卡号列表
    onChange2(value) {
      // 更新责任工序ID
      const selectedProcess = this.options.processes.find(
        (item) => item.CPROCESS_NAME === value
      );
      if (selectedProcess) {
        this.formData.CRESP_PROCESS_ID = selectedProcess.CID;
      }

      const selectedModel = this.options.models.find(
        (item) => item.CITEM_NO === value
      );
      if (selectedModel) {
        this.getLotList(selectedModel.CITEM_ID || 0);
      }
    },
    // 提交表单
    onSubmit(Mode) {
      if (!this.formData.CPROCESS_NAME) {
        this.$message.error("请选择责任工序");
        return;
      }
      if (!this.formData.CLOT_NO) {
        this.$message.error("请选择Lot卡号");
        return;
      }
      if (!this.formData.CPRODUCT_MODEL) {
        this.$message.error("请选择生产型号");
        return;
      }

      // 获取选中的工序对象
      const selectedProcess = this.options.processes.find(
        (item) => item.CPROCESS_NAME === this.formData.CPROCESS_NAME
      );

      // 获取当前登录用户信息
      const userInfo = localStorage.getItem("userInfo")
        ? JSON.parse(localStorage.getItem("userInfo"))
        : {};

      let _data = {
        CID: this.formData.CID || 0,
        CCUSTOMER: this.formData.CCUSTOMER_NAME, // 客户
        CLOT_NO: this.formData.CLOT_NO, // 工单
        CITEM_NO: this.formData.CPRODUCT_MODEL, // 型号
        CRESP_PROCESS_ID: selectedProcess?.CPROCESS_ID || 0, // 工序ID
        CQTY: Number(this.formData.NQTY) || 0, // 数量
        CUNIT: this.formData.CUNIT?.toLowerCase() || "pnl", // 单位
        CAREA: Number(this.formData.NAREA) || 0, // 面积
        CAPPLY_NAME: userInfo.CDISPLAY_NAME || "", // 申请人
        CAPPLY_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), // 申请时间
        CNO: this.formData.CFORM_NO, // 编号
        CRESP_PROCESS_NAME: this.formData.CPROCESS_NAME, // 责任工序
        CREASON: this.formData.CRETURN_REASON, // 返工原因
        Mode: Mode, // 1:保存 2：提交
        RealName: userInfo.CDISPLAY_NAME || "", // 登录人姓名
        CUSER_CREATED: userInfo.CUSER_NAME || "00007747", // 登录人用户名
        AttachList: [],
        RecordList: [],
      };

      // 处理附件列表
      const uploadPromises = this.fileList?.map((item) => {
        if (!item.CPATH) {
          let param = new FormData();
          param.append("formFile", item.raw);
          return UploadAttaches(param).then((res) => {
            if (res.code === 200 && res.data.Success) {
              _data.AttachList.push({
                CPATH: res.data.Datas.CFILE_PATH,
              });
            } else {
              this.$message.error(res.data.Content);
            }
          });
        }
      });

      // 如果有已有的附件，添加到AttachList中
      if (this.AttachList?.length) {
        this.AttachList.forEach((item) => {
          _data.AttachList.push({
            CPATH: item.CPATH,
          });
        });
      }

      if (uploadPromises?.length) {
        Promise.all(uploadPromises)
          .then(() => {
            this.submitData(_data);
          })
          .catch((error) => {
            this.$message.error("上传过程中出现错误: " + error);
          });
      } else {
        this.submitData(_data);
      }
    },
    // 提交数据到服务器
    submitData(data) {
      let params = {
        //计划主表
        project: {
          CPROJECT_NAME: this.PlansTypeName,
          CPROJECT_MONTH: moment().add(1, "month").format("YYYY-MM"),
          CPROJECT_PERSON: getLocalStorageStore("userInfo")?.CUSER_NAME || "lh", //申请人, //处理人账号,
          CPROJECT_AREA_CID: this.PlansType,
        },
        //计划详情
        projectDetails: this.projectDetails,
      };
      // console.log('params', params)
      // return
      SaveProject(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(data.Mode === 1 ? "保存成功" : "提交成功");
          this.$emit("cancel");
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.MaintenancePlans1 {
  height: calc(100vh - 180px);
  overflow: hidden;
  padding: 10px;
  background-color: #fff;
  display: flex;
  flex-direction: column;

  .content-row {
    display: flex;
    height: calc(100% - 140px);

    .content-col {
      min-width: 0;
      display: flex;
      flex-direction: column;

      &:first-child {
        flex: 0 0 calc(100% * 5 / 6);
      }

      &:last-child {
        flex: 0 0 calc(100% / 6);
      }

      .el-descriptions {
        height: 100%;
        display: flex;
        flex-direction: column;

        ::v-deep .el-descriptions__body {
          flex: 1;
          display: flex;
          flex-direction: column;

          .el-descriptions-item__content {
            height: 100%;
          }
        }
      }

      .remarks-box {
        height: 100%;
        margin: 0;
        background: #fafafa;
        padding: 15px;
        border-radius: 4px;
        overflow-y: auto;
      }
    }
  }

  ::v-deep {
    .el-upload--picture-card {
      width: 100px;
      height: 100px;
      line-height: 100px;
    }

    .vxe-modal--content {
      padding: 0;
    }

    .el-upload-list--picture-card .el-upload-list__item {
      width: 100px;
      height: 100px;
    }

    .el-descriptions-item__label {
      width: 120px;
      text-align: right;
      padding-right: 12px;
      font-weight: normal;
      color: #606266;
    }

    .el-descriptions-item__content {
      padding: 8px 12px;
    }

    .el-descriptions {
      margin-bottom: 0;
    }
  }

  .flex-row {
    display: flex;
    align-items: center;
  }

  .remarks-box {
    background: #fafafa;
    padding: 15px;
    border-radius: 4px;
    min-height: 300px;

    p {
      margin: 0;
      padding: 4px 0 4px 12px;
      line-height: 1.6;
      position: relative;
      color: #606266;
      font-size: 13px;

      &::before {
        content: "";
        position: absolute;
        left: 2px;
        top: 12px;
        width: 3px;
        height: 3px;
        background: #909399;
        border-radius: 50%;
      }
    }
  }

  /* 滚动条样式 */
  ::-webkit-scrollbar {
    width: 7px;
    height: 7px;
  }

  ::-webkit-scrollbar,
  ::-webkit-scrollbar-track-piece {
    background-color: transparent;
  }

  ::-webkit-scrollbar-thumb {
    border-radius: 5px;
    background-color: hsla(225, 4%, 58%, 0.3);
  }
}
</style>
