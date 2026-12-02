<template lang="">
  <div class="RegionalDeviceBinding">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <el-button
          type="primary"
          size="small"
          icon="el-icon-plus"
          @click="addArea('add')"
          >新增区域</el-button
        >
      </template>
      <template #tools>
        <!-- <span>车间&nbsp;</span>
            <el-select
              clearable
              filterable
              size="mini"
              v-model="workShop"
              placeholder="请选择车间"
            >
              <el-option
                v-for="item in workShopLIst"
                :key="item.Code"
                :label="item.Name"
                :value="item.Code"
              >
              </el-option>
            </el-select>
  
            <span>&nbsp;&nbsp;状态&nbsp;</span>
            <el-select
              collapse-tags
              multiple
              size="mini"
              v-model="Status"
              placeholder="请选择"
            >
              <el-option
                v-for="item in statusLIst"
                :key="item.Key"
                :label="item.Value"
                :value="item.Key"
              >
              </el-option>
            </el-select> -->
        <span>&nbsp;&nbsp;关键词</span>
        <el-input
          style="width: 180px; margin: 0 10px"
          size="mini"
          v-model="condition"
          @keyup.enter.native="onSubmit"
          placeholder="请输入关键词搜索"
          clearable
        />
        <el-button
          type="primary"
          size="mini"
          icon="el-icon-search"
          @click="onSubmit"
          >搜索</el-button
        >
        <el-button
          type="info"
          content="重置"
          @click="reset"
          size="mini"
          icon="el-icon-refresh-right"
          >重置</el-button
        >
      </template>
    </vxe-toolbar>
    <div class="RegionalDeviceBinding_main">
      <div class="RegionalDeviceBinding_main_left">
        <vxe-table
          ref="xTable4"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading"
          :column-config="{ resizable: true }"
          :row-config="{ isCurrent: true, isHover: true }"
          @current-change="currentChangeEvent"
          :data="areaData"
        >
          <vxe-column type="seq" title="序号" width="60" />
          <vxe-column
            sortable
            field="CAREA_NAME"
            width="100"
            title="区域名称"
          ></vxe-column>
          <vxe-column
            sortable
            field="CAREA_CODE"
            width="100"
            title="区域编号"
          ></vxe-column>
          <vxe-column sortable field="count" width="100" title="设备数量">
          </vxe-column>
          <vxe-column sortable field="CWC_NUMBER" width="120" title="操作">
            <template #default="{ row }">
              <vxe-button
                style="color: red"
                type="text"
                status="primary"
                content="删除"
                @click="DeleteArea(row)"
              ></vxe-button>
              <vxe-button
                type="text"
                status="primary"
                content="修改"
                @click="addArea('updata', row)"
              ></vxe-button>
            </template>
          </vxe-column>
        </vxe-table>
        <!-- <vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
            :page-size.sync="pageParams.pageSize" :total="Number(pageParams.totalResult)" :layouts="[
                  'PrevJump',
                  'PrevPage',
                  'JumpNumber',
                  'NextPage',
                  'NextJump',
                  'Sizes',
                  'FullJump',
                  'Total',
                ]">
        </vxe-pager> -->
      </div>
      <div class="RegionalDeviceBinding_main_right">
        <el-tabs
          type="border-card"
          v-model="activeName"
          @tab-click="handleClick"
        >
          <el-tab-pane label="设备配置" name="first" class="first">
            <vxe-button
              style="margin-bottom: 5px"
              size="mini"
              status="primary"
              content="新增"
              @click="addAreaDevice('add')"
            ></vxe-button>
            <!-- <vxe-button style="margin-bottom: 5px" size="mini" status="danger" content="删除选中"
                    @click="deletechange()"></vxe-button> -->
            <span> 保养人：</span>
            <el-input
              style="width: 200px"
              size="mini"
              v-model="CMAINTENANCE_PERSON"
            ></el-input>

            <vxe-table
              ref="xTable2"
              border
              align="center"
              show-overflow
              keep-source
              :loading="loading1"
              :column-config="{ resizable: true }"
              :row-config="{ isHover: true }"
              :data="areaDeviceData"
              @checkbox-change="selectChangeEvent"
            >
              <vxe-column type="seq" title="序号" width="60" />
              <!-- <vxe-column sortable type="checkbox" width="60" /> -->
              <vxe-column
                sortable
                field="CDEVICE_CODE"
                width="160"
                title="设备编号"
              ></vxe-column>
              <vxe-column
                sortable
                field="CDEVICE_NAME"
                width="140"
                title="设备名称"
                align="center"
              ></vxe-column>
              <vxe-column
                sortable
                field="CMAINTENANCE_PERSON"
                width="100"
                title="保养人"
                align="center"
              ></vxe-column>
              <vxe-column
                sortable
                field="CMAINTENANCE_TIME"
                width="100"
                title="保养时间"
                align="center"
              >
                <template #default="{ row }">
                  {{ row.CMAINTENANCE_TIME }}H
                </template>
              </vxe-column>
              <vxe-column
                sortable
                field="CMAINTENANCE_FREQUENCY"
                width="100"
                title="保养频率"
                align="center"
              >
                <template #default="{ row }">
                  {{ row.CMAINTENANCE_FREQUENCY }}月/次
                </template>
              </vxe-column>
              <vxe-column
                sortable
                field="CMAINTENANCE_START_TIME"
                width="100"
                title="开始时间"
                align="center"
              ></vxe-column>
              <vxe-column
                sortable
                field="CMAINTENANCE_TYPE"
                width="100"
                title="保养类型"
                align="center"
              ></vxe-column>
              <vxe-column
                sortable
                field="CWC_NAME"
                fixed="right"
                title="操作"
                width="120"
                align="center"
              >
                <template #default="{ row }">
                  <vxe-button
                    style="color: red"
                    type="text"
                    status="primary"
                    content="删除"
                    :disabled="condition != '删除'"
                    @click="DeleteAreDeviceById(row)"
                  ></vxe-button>
                  <vxe-button
                    type="text"
                    status="primary"
                    content="修改"
                    @click="addAreaDevice('updata', row)"
                  ></vxe-button>
                </template>
              </vxe-column>
            </vxe-table>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
    <!--新增区域弹窗 -->
    <vxe-modal v-model="showSavearea" width="400" height="200">
      <template #title>
        <span>新增区域</span>
      </template>
      <div class="flex">
        <div>
          <span>区域名称：</span>
          <el-input v-model="areaName" style="width: 200px"></el-input>
        </div>
        <div>
          <span>区域编号：</span>
          <el-input v-model="areaNo" style="width: 200px"></el-input>
        </div>
      </div>
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button size="small" type="primary" @click="SaveAre(operationType)"
          >确定</el-button
        >
      </div>
    </vxe-modal>
    <!-- 新增区域设备弹窗 -->
    <vxe-modal v-model="showAddEquipment" width="650" height="260">
      <template #title>
        <span>新增区域设备</span>
      </template>
      <div class="flex">
        <div>
          <span> 设备：</span>
          <el-select
            style="width: 200px"
            filterable
            @change="DeviceSelect"
            clearable
            v-model="CDEVICE_CODE"
            placeholder="请选择设备"
          >
            <el-option
              v-for="item in selectData"
              :key="item.CWC_NO"
              :label="item.CWC_NAME"
              :value="item.CWC_NO"
            >
            </el-option>
          </el-select>
        </div>
        <div>
          <span> 保养人：</span>
          <el-input
            style="width: 200px"
            v-model="CMAINTENANCE_PERSON"
          ></el-input>
        </div>
        <div>
          <span>保养时间：</span>
          <el-input style="width: 200px" v-model="CMAINTENANCE_TIME">
            <template slot="append">H</template>
          </el-input>
        </div>
        <div>
          <span>保养频率：</span>
          <el-input
            style="width: 200px"
            type="number"
            v-model="CMAINTENANCE_FREQUENCY"
          >
            <template slot="append">月/次</template>
          </el-input>
        </div>

        <div>
          <span>开始时间：</span>
          <el-date-picker
            v-model="CMAINTENANCE_START_TIME"
            value-format="yyyy-MM"
            format="yyyy年MM月"
            style="width: 200px"
            type="month"
            placeholder="选择月"
          >
          </el-date-picker>
        </div>
        <div>
          <span>保养类型：</span>
          <el-select
            style="width: 200px"
            filterable
            clearable
            v-model="CMAINTENANCE_TYPE"
            placeholder="请选择保养类型"
          >
            <el-option value="内部保养" label="内部保养">内部保养</el-option>
            <el-option value="外发性保养" label="外发性保养"
              >外发性保养</el-option
            >
          </el-select>
        </div>
      </div>
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button
          size="small"
          type="primary"
          @click="SaveAreDevice(operationType)"
          >确定</el-button
        >
      </div>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetWsLogAll,
  GetTempChangeList,
  GetTempChangeDetailsList,
  BeginTempVersionChange,
  CommitAuditTempVersionChange,
  GetNotSelectedWc,
  DeleteTempWc,
  GetSelectedWc,
  SaveTempWc,
  GetFreq1,
  DeleteTemp,
  GetWcData,
  SaveAre,
  GetAreList,
  DeleteAreById,
  UpdateAre,
  SaveAreDevice,
  DeleteAreDeviceById,
  UpdateAreDevice,
  GeteviceListByAreaCID,
  GeteviceListByAreaCIDNew,
} from "./Api";
import Sortable from "sortablejs";
import excelModal from "./excelModal.vue";
import { reactive } from "vue";

export default {
  name: "RegionalDeviceBinding",
  components: {
    excelModal,
  },
  data() {
    return {
      showAddEquipment: false, //新增设备弹窗
      CDEVICE_CODE: "", //设备编号
      CDEVICE_NAME: "", //设备名称
      CMAINTENANCE_PERSON: "", //保养人
      CMAINTENANCE_TIME: "4", //保养时间
      CMAINTENANCE_FREQUENCY: 1, //保养频率
      CMAINTENANCE_START_TIME: "2025-01", //开始时间
      CMAINTENANCE_TYPE: "内部保养", //保养类型
      CDEVICE_CID: "", //设备CID
      CAREA_CID: "", //区域CID
      areaDeviceData: [], //区域设备数据
      operationType: "", //操作类型
      condition: "", //查询关键词
      showSavearea: false, //增加区域弹窗
      areaData: [], //区域数据
      areaName: "", //区域名称
      areaNo: "", //区域编号
      areaCID: "", //区域CID
      loading: false, //左侧表格加载中
      loading1: false, //右侧表格加载中
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      },
      pageParams2: {
        //分页
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      },
      value: "",
      workShop: "",
      workShopLIst: [],
      Status: [],
      tableData5: [],
      detailsModel: false,
      tableData3: [],
      TemplateTable: [],
      addTemplatevalue: false, //新增设别点检
      activeName: "first",
      isDisable: false, //表单重复提交
      tableSelectedData5: [],
      tableData4: [],
      selectData: [], //待选
      selectedData: [], //已选
      names: "",
      checkedValue: [],
      deviceFrom: {},
      showDeviceModal: false,
      changeRow: [],
      checkboxValue: [],
      tableData1: [], //变更
      getChangeModal: false, //变更弹窗
      showExcelModal: false, //execl弹窗
      Index: 0,
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      },
      statusLIst: [
        { Key: -1, Value: "已发布" },
        { Key: 0, Value: "待提交" },
        { Key: 1, Value: "待审核" },
        { Key: 2, Value: "已通过" },
        { Key: 3, Value: "已驳回" },
      ],
      timesNo: [], //项目频次下拉框
      flag: false,
      tableData2: [],
      valueIndex: null,
      title: "",
      gegexlist: [], //正则表达式选项
      tableData: [
        { regionName: "", regionCount: 1 },
        { regionName: "", regionCount: 1 },
        { regionName: "", regionCount: 1 },
        { regionName: "", regionCount: 1 },
      ], //表格数据
      name: "", //搜索框
      showEdit: false, //新增或编辑弹窗
      rules: {},
      willSelect: "", // 待选
      seleted: "", //已选
      frequency: {},
      showValue: false,
      editLoading1: true,
      inputValue: "",
      tableValue: [],
      rowObj: {},
      dialogVisible: false,
      dataSource: "",
      emptyObj: {},
      showValue1: false,
      obj3: {},
      inputValue1: "",
      tableValue1: [],
    };
  },
  created() {
    this.productCode();
    this.GetAreList();
    this.GetNotSelectedWc();
  },
  mounted() {},
  beforeDestroy() {
    if (this.sortable) {
      this.sortable.destroy();
    }
  },
  methods: {
    //区域设备查询
    GeteviceListByAreaCID(row) {
      GeteviceListByAreaCIDNew({ cid: row.CID }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.areaDeviceData = res.data.Datas;
          this.loading1 = false;
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
    },
    //新增或修改区域设备
    SaveAreDevice(type) {
      let data = [
        {
          CDEVICE_CODE: this.CDEVICE_CODE,
          CDEVICE_NAME: this.CDEVICE_NAME,
          CMAINTENANCE_PERSON: this.CMAINTENANCE_PERSON,
          CMAINTENANCE_TIME: Number(this.CMAINTENANCE_TIME),
          CMAINTENANCE_FREQUENCY: this.CMAINTENANCE_FREQUENCY,
          CMAINTENANCE_START_TIME: this.CMAINTENANCE_START_TIME,
          CMAINTENANCE_TYPE: this.CMAINTENANCE_TYPE,
          CAREA_CID: this.CAREA_CID,
        },
      ];
      let data1 = {
        CID: this.CDEVICE_CID,
        CDEVICE_CODE: this.CDEVICE_CODE,
        CDEVICE_NAME: this.CDEVICE_NAME,
        CMAINTENANCE_PERSON: this.CMAINTENANCE_PERSON,
        CMAINTENANCE_TIME: this.CMAINTENANCE_TIME,
        CMAINTENANCE_FREQUENCY: this.CMAINTENANCE_FREQUENCY,
        CMAINTENANCE_START_TIME: this.CMAINTENANCE_START_TIME,
        CMAINTENANCE_TYPE: this.CMAINTENANCE_TYPE,
        CAREA_CID: this.CAREA_CID,
      };
      if (type == "add") {
        SaveAreDevice(data).then((res) => {
          if (res.code === 200 && res.data.Success) {
            this.$message.success("区域设备增加成功！");
            this.GetAreList();
            this.GeteviceListByAreaCID(this.CAREA_CID);
            this.Initialise();
            this.showAddEquipment = false;
          } else {
            this.$message.error(res.data.Content || res.message.msg);
          }
        });
      } else if (type == "updata") {
        UpdateAreDevice(data1).then((res) => {
          if (res.code === 200 && res.data.Success) {
            this.$message.success("区域设备修改成功！");
            this.GetAreList();
            this.GeteviceListByAreaCID(this.CAREA_CID);
            this.Initialise();
            this.showAddEquipment = false;
          } else {
            this.$message.error(res.data.Content || res.message.msg);
          }
        });
      }
    },
    //删除区域设备
    DeleteAreDeviceById(row) {
      DeleteAreDeviceById({ cid: row.CID }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.$message.success("区域设备删除成功！");
          this.GetAreList();
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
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
    addAreaDevice(type, row) {
      if (row != null) {
        this.CDEVICE_CID = row.CID;
        this.CDEVICE_CODE = row.CDEVICE_CODE;
        this.CDEVICE_NAME = row.CDEVICE_NAME;
        this.CMAINTENANCE_PERSON = row.CMAINTENANCE_PERSON;
        this.CMAINTENANCE_TIME = row.CMAINTENANCE_TIME;
        this.CMAINTENANCE_FREQUENCY = row.CMAINTENANCE_FREQUENCY;
        this.CMAINTENANCE_START_TIME = row.CMAINTENANCE_START_TIME;
        this.CMAINTENANCE_TYPE = row.CMAINTENANCE_TYPE;
        this.CAREA_CID = row.CAREA_CID;
      }
      this.operationType = type;
      this.showAddEquipment = true;
    },
    //区域查询
    GetAreList() {
      let params = {
        condition: this.conditio == "删除" ? "" : this.conditio,
        pageIndex: this.pageParams1.currentPage,
        pageSize: this.pageParams1.pageSize,
      };
      GetAreList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.areaData = res.data.Datas;
          this.CAREA_CID = this.CAREA_CID
            ? this.CAREA_CID
            : res.data.Datas[0].CID;
          // console.log(this.CAREA_CID)
          this.GeteviceListByAreaCID({ CID: this.CAREA_CID });
          this.loading = false;
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
    },
    //删除区域
    DeleteArea(row) {
      if (row.count > 0) {
        this.$message.error("该区域内存在设备，禁止删除!");
        return;
      }
      DeleteAreById({ cid: row.CID }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.$message.success("区域删除成功！");
          this.GetAreList();
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
    },
    //新增或修改区域
    SaveAre(type) {
      let data = [
        {
          CAREA_NAME: this.areaName,
          CAREA_CODE: this.areaNo,
        },
      ];
      let data1 = {
        CID: this.areaCID,
        CAREA_NAME: this.areaName,
        CAREA_CODE: this.areaNo,
      };
      if (type == "add") {
        SaveAre(data).then((res) => {
          if (res.code === 200 && res.data.Success) {
            this.$message.success("区域增加成功！");
            this.GetAreList();
            this.Initialise();
            this.showSavearea = false;
          } else {
            this.$message.error(res.data.Content || res.message.msg);
          }
        });
      } else if (type == "updata") {
        UpdateAre(data1).then((res) => {
          if (res.code === 200 && res.data.Success) {
            this.$message.success("区域修改成功！");
            this.GetAreList();
            this.Initialise();
            this.showSavearea = false;
          } else {
            this.$message.error(res.data.Content || res.message.msg);
          }
        });
      }
    },
    addArea(type, row) {
      if (row != null) {
        this.areaName = row.CAREA_NAME;
        this.areaNo = row.CAREA_CODE;
        this.areaCID = row.CID;
      }
      this.operationType = type;
      this.showSavearea = true;
    },
    Initialise() {
      this.operationType = ""; //操作类型
      this.showSavearea = false; //增加区域弹窗
      this.areaName = ""; //区域名称
      this.areaNo = ""; //区域编号
      this.areaCID = ""; //区域CID
    },
    //点击行
    currentChangeEvent({ row, rowIndex }) {
      this.loading1 = true;
      this.GeteviceListByAreaCID(row);
      this.CAREA_CID = row.CID;
      this.Index = rowIndex;
    },
    //查询
    onSubmit() {
      this.loading = true;
      this.loading1 = true;
      this.rowObj = {};
      this.GetAreList();
    },
    PZSH() {
      if (this.flag) {
        this.form.CNEED_PZ_CONFIRM = 1;
      } else {
        this.form.CNEED_PZ_CONFIRM = 0;
      }
      console.log(
        "flag:",
        this.flag,
        "CNEED_PZ_CONFIRM",
        this.form.CNEED_PZ_CONFIRM
      );
    },
    // 确定
    submit1() {
      let valueId = this.$refs.tableData1.getCurrentRecord();
      if (valueId == null) {
        this.$message.error("请先选择默认值！");
        return;
      }
      this.obj3.CDEFAULT_VALUE_EDIT = `${"$" + valueId.CPARAM_CODE}`;
      this.inputValue1 = "";

      this.editLoading1 = false;
      this.showValue1 = false;
    },
    pageChange2() {
      this.screenBtn1();
    },
    // 默认值弹窗按钮
    screenBtn1() {
      this.editLoading = true;
      let params = {
        type: 2,
        condition: this.inputValue1,
        pageIndex: this.pageParams2.currentPage,
        pageSize: this.pageParams2.pageSize,
      };
      GetWsLogAll(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log(res);
          this.tableValue1 = res.data.Datas;
          this.pageParams2.totalResult = res.data.TotalRows;
          this.editLoading1 = false;
        } else {
          this.$message.error(res.data.Content);
        }
        this.editLoading1 = false;
      });
    },
    editDefault(row, index) {
      this.title = "选择MI";
      this.valueIndex = index;
      this.showValue1 = true;
      this.obj3 = row;
      this.screenBtn1();
    },
    // 修改下拉框数据源按钮
    editSorce(row) {
      this.emptyObj = Object.assign({}, row);
      this.dialogVisible = true;
      this.dataSource = row.CLIST_SOURCE_EDIT;
    },
    submitSorce() {
      this.tableData1.forEach((item) => {
        if (item.CID === this.emptyObj.CID) {
          item.CLIST_SOURCE_EDIT = this.dataSource;
        }
      });
      this.dialogVisible = false;
    },
    selectChangeEvent() {},
    detailsModal(row) {
      let params = {
        CTEMP_ID: row.CTEMP_ID,
      };
      GetTempChangeDetailsList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData5 = res.data.Datas;
          this.detailsModel = true;
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
    },
    deletechange() {
      const records = this.$refs.xTable2.getCheckboxRecords();
      var arr = [];
      if (records && records.length > 0) {
        records.forEach((element) => {
          // if(element.children.length==0){
          arr.push(element.CWC_ID);
          //   }
        });

        let data = {
          TEMP_ID: this.rowObj.CTEMP_ID,
          WC_ID: arr,
        };
        this.$confirm("是否永久删除该数据, 是否继续?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        })
          .then(() => {
            DeleteTempWc(data).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success("保存成功");
                this.GetAreList();
                this.GetSelectedWc();
              } else {
                this.$message.error(res.data.Content || res.message.msg);
              }
            });
          })
          .catch(() => {
            this.$message({
              type: "info",
              message: "已取消删除",
            });
          });
      } else {
        this.$message.error("请先勾选设备");
      }
    },
    //提交选中
    submitPM() {
      const records = this.$refs.table4.getCheckboxRecords();
      var arr = [];
      if (records && records.length > 0) {
        records.forEach((element) => {
          if (element.children.length == 0) {
            arr.push(element.CWC_ID);
          }
        });

        let data = {
          TEMP_ID: this.rowObj.CTEMP_ID,
          WC_ID: arr,
        };
        SaveTempWc(data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.addTemplatevalue = false;
            this.GetAreList();
            this.GetSelectedWc();
          } else {
            this.$message.error(res.data.Content || res.message.msg);
          }
        });
      } else {
        this.$message.error("请先勾选设备");
      }
    },
    selectChangeEvent() {},
    handleClick() {
      console.log(11);
    },
    //变更记录
    updaterecords() {
      let params = {
        TempNo: this.rowObj.CTEMP_NO,
      };
      GetTempChangeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData3 = res.data.Datas;
        } else {
          this.tableData3 = [];
          this.$message.error("获取数据失败");
        }
      });
    },
    //新增模板
    addTemplate(row = this.rowObj) {
      if (row.CTEMP_STATE !== "已发布") {
        this.$message.error("模板审核未通过，不允许绑定工作中心");
      } else {
        this.addTemplatevalue = true;
        this.GetNotSelectedWc(); //待选
        //this.GetSelectedWc() //已选
      }
    },

    delBtn(row) {
      if (row.CTEMP_STATE == "已发布") {
        this.$message.error("模板已发布，不能删除");
        return;
      }
      this.$confirm("是否永久删除该数据, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          let params = {
            tempId: row.CTEMP_ID,
          };
          DeleteTemp(params).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success("删除成功");
              this.GetAreList();
            } else {
              this.$message.error("删除失败");
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
    close4() {
      this.showValue = false;
      this.addTemplatevalue = false;
      this.selectData = [];
      this.tableData4 = [];
    },
    pageChange1(val) {
      // this.loading = true;

      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.screenBtn();
    },
    // 点击项目频次
    editFrequency(row) {
      this.showValue = true;
      this.frequency = row;
      this.screenBtn();
    },
    submit() {
      let valueId = this.$refs.tableData.getCurrentRecord();
      if (valueId == null) {
        this.$message.error("请先选择频次！");
        return;
      }
      this.frequency.CITEM_FREQ_EDIT = `${valueId.CCOUNT}${valueId.CCOUNT_UNIT}${valueId.CFREQ_UNIT}`;
      this.inputValue = "";
      this.editLoading = false;
      this.showValue = false;
    },
    screenBtn() {
      this.editLoading = true;
      let params = {
        PageIndex: this.pageParams1.currentPage,
        PageSize: this.pageParams1.pageSize,
        Condition: this.inputValue,
      };
      GetFreq1(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log(res);
          this.tableValue = res.data.Datas;
          this.pageParams1.totalResult = res.data.TotalRows;
          this.editLoading = false;
        } else {
          this.$message.error(res.data.Content);
        }
        this.editLoading = false;
      });
    },
    // 待选搜索
    waitBtn() {
      this.GetNotSelectedWc();
    },
    // 已选搜索
    selectedBtn() {
      this.selectedData = this.tableSelectedData5.filter(
        (item) =>
          item.CWC_NO.includes(this.seleted) ||
          item.CWC_NAME.includes(this.seleted)
      );
    },
    //
    filterData(data) {
      let find = [];
      data.forEach((el) => {
        if (!!el.CWC_ID) {
          if (!find.find((e) => e.CWC_ID == el.CWC_ID)) {
            find.push(el);
          }
        } else {
          find.push(el);
        }
      });
      return find;
    },
    //  右
    select_right() {
      const records = this.$refs.table4.getCheckboxRecords(); //获取已选
      records.forEach((item) => {
        let index = this.selectData.findIndex((i) => i.CWC_ID === item.CWC_ID);
        let index2 = this.tableData4.findIndex((i) => i.CWC_ID === item.CWC_ID);
        this.selectData.splice(index, 1);
        this.tableData4.splice(index2, 1);
      });
      this.selectedData = this.filterData([...records, ...this.selectedData]);
      this.tableSelectedData5 = this.filterData([
        ...records,
        ...this.selectedData,
      ]);
      console.log(this.selectData, this.tableData4);
    },
    // 左
    select_left() {
      // console.log(this.selectedData);
      const records = this.$refs.table5.getCheckboxRecords();
      records.forEach((item) => {
        let index = this.selectedData.findIndex(
          (i) => i.CWC_NO === item.CWC_NO
        );
        let index2 = this.tableSelectedData5.findIndex(
          (i) => i.CWC_NO === item.CWC_NO
        );

        this.selectedData.splice(index, 1);
        //  this.tableSelectedData5.splice(index2, 1)
      });
      console.log(this.selectedData, this.tableSelectedData5);
      this.selectData.unshift(...records);
      this.tableData4.unshift(...records);
      this.selectData = this.filterData([...records, ...this.selectData]);
      this.tableData4 = this.filterData([...records, ...this.tableData4]);
      // console.log(this.selectedData);
    },
    close3() {
      this.showDeviceModal = false;
      this.showValue1 = false;
    },
    close2() {
      this.showValue1 = false;
    },
    // 取消
    cancel3() {
      this.showDeviceModal = false;
    },
    // 提交
    selSubmit() {
      this.seleted = "";
      this.selectedBtn();
      this.isDisable = true;
      const selArr = this.selectedData.map((item) => {
        return item.CWC_ID;
      });
      let data = {
        TEMP_ID: this.rowObj.CTEMP_ID,
        WC_ID: selArr,
      };
      SaveTempWc(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.showDeviceModal = false;
          this.isDisable = false;
          this.GetAreList();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 设备配置按钮
    changeDeviceModal(row) {
      if (row.CTEMP_STATE !== "已发布") {
        this.$message.error("模板审核未通过，不允许绑定工作中心");
      } else {
        this.willSelect = "";
        this.seleted = "";
        this.deviceFrom = row;
        this.showDeviceModal = true;
        this.GetNotSelectedWc(), //待选
          this.GetSelectedWc(); //已选
      }
    },
    // 获取待选设备
    GetNotSelectedWc() {
      let params = {
        tempId: this.rowObj.CTEMP_ID,
        condition: this.willSelect,
      };
      GetNotSelectedWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.selectData = res.data.Datas;
          this.tableData4 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 获取已选设备
    GetSelectedWc() {
      let params = {
        tempId: this.rowObj.CTEMP_ID,
        condition: "",
      };
      GetSelectedWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.selectedData = res.data.Datas;
        } else {
          this.$message.error("获取已选数据失败");
        }
      });
    },
    onChange(row) {
      const $table = this.$refs.xTable1;
      const updateRecords = $table.getUpdateRecords();
      if (row.CIS_MUST_UPLOAD_IMG_EDIT) {
        row.CIS_SHOW_UPLOAD_IMG_EDIT = true;
      }
      this.changeRow = updateRecords.map((item) => item.CID);
    },
    close1() {
      this.getChangeModal = false;
    },
    cancel1() {
      this.getChangeModal = false;
    },
    // 变更弹窗删除按钮
    // Del(row){
    Del(row) {
      console.log(row);
      this.tableData1.forEach((item, index) => (item.SCEQ_EDIT = index + 1));
      // this.tableData1.forEach((item, index) => item.CID = index + 1)
      let index = this.tableData1.findIndex(
        (item) => item.CSEQ_EDIT === row.CSEQ_EDIT
      );
      if (index !== -1) {
        this.tableData1.splice(index, 1);
        this.tableData1.forEach((item, index) => (item.CSEQ_EDIT = index + 1));
      }
    },
    // 变更新增
    insertEvent() {
      let newRow = {
        // CID:moment(new Date()).format('YYYYMMDDHHmmss'),
        CHID: this.form.CID,
        CSEQ_EDIT: 1,
        CITEM_NAME_EDIT: "", //项目名称
        CTEMP_DESC_EDIT: "", //项目描述
        CITEM_FREQ_EDIT: "1次/班", //频次
        CITEM_TAG_EDIT: "", //标签
        CUNIT_EDIT: "", //单位
        CDEFAULT_VALUE_EDIT: "", //默认值
        CSTANDARD_VALUE_EDIT: "", //标准值
        CWARM_MIN_EDIT: "0", //标准值下限
        CWARM_MAX_EDIT: "999", //标准值上
        CALARM_MIN_EDIT: "0", //预警值xia
        CALARM_MAX_EDIT: "999", //预警值上
        CINPUT_TYPE_EDIT: "CHECKBOX",
        CLIST_SOURCE_EDIT: "√;×", //下拉源数据
        CIS_SHOW_STANDARD_EDIT: false, //显示标准值
        CIS_KEY_ITEM_EDIT: false, //关键项目
        CIS_MUST_EDIT: true, //必填
        CIS_CHECK_RESULT_EDIT: false, //校验结果
        CIS_REGULAR_EDIT: false, //正则校验
        CREGULAR_EDIT: "否", // 正则表达
        CREGULAR_TIPS_EDIT: "否", //失败提示
        CIS_SERVICE_CHECK_EDIT: false, //服务校验
        CSERVICE_EDIT: "否", //服务校验
      };
      this.tableData1.push(newRow);
      this.tableData1.forEach((item, index) => (item.CSEQ_EDIT = index + 1));
      //  console.log(this.tableData1);
    },
    rowDrop() {
      this.$nextTick(() => {
        let xTable1 = this.$refs.xTable1;
        this.sortable = Sortable.create(
          xTable1.$el.querySelector(".body--wrapper>.vxe-table--body tbody"),
          {
            handle: ".vxe-body--row",
            animation: 150,
            onEnd: ({ newIndex, oldIndex }) => {
              this.tableData1.splice(
                newIndex,
                0,
                this.tableData1.splice(oldIndex, 1)[0]
              );
              var newArray = this.tableData1.slice(0);
              this.tableData1 = [];
              this.$nextTick(function () {
                this.tableData1 = newArray;
                this.tableData1.forEach(
                  (item, index) => (item.CSEQ_EDIT = index + 1)
                );
              });
            },
          }
        );
      });
    },
    reset() {
      this.Status = [];
      this.name = "";
      this.onSubmit();
    },
    close() {
      this.showExcelModal = false;
    },
    // 变更
    chengeModal(row) {
      if (!row.CTEMP_STATE.includes("已发布")) {
        // if (row.CTEMP_STATE !== "已发布") {
        this.$message.error("不允许变更");
        return;
      }
      (this.form.CTEMP_ID = row.CTEMP_ID),
        (this.form.CTEMP_NO = row.CTEMP_NO),
        (this.form.CTEMP_NAME = row.CTEMP_NAME), // 模板名称
        (this.form.CTEMP_VERSION = row.CTEMP_VERSION), // 模板名称
        (this.form.CTEMP_DESC = row.CTEMP_DESC);
      (this.form.CCHANGE_REMARK = row.CCHANGE_REMARK), //模板描述
        (this.getChangeModal = true);
      let params = {
        TempID: row.CTEMP_ID,
      };
      BeginTempVersionChange(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          res.data.Datas.TempItems.forEach((item) => {
            if (item.CIS_SHOW_UPLOAD_IMG_EDIT === null) {
              item.CIS_SHOW_UPLOAD_IMG_EDIT = true;
            }
          });
          this.tableData1 = res.data.Datas.TempItems;
          this.form.CID = res.data.Datas.TempInfo.CID;
          this.flag = res.data.Datas.TempInfo.CNEED_PZ_CONFIRM ? true : false;
          this.rowDrop();
        } else {
          this.$message.error("获取数据失败");
        }
      });
    },
    // 模糊搜索车间编码获取数据  a
    productCode() {
      GetWcData().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workShopLIst = res.data.Datas;
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    submitForm1() {
      if (!this.form.CTEMP_NAME) {
        this.$message({
          message: "模板名称不能为空，请输入模板名称",
          type: "error",
        });
        return;
      }
      if (!this.form.CTEMP_VERSION) {
        this.$message({
          message: "文件管控编号不能为空，请输入文件管控编号",
          type: "error",
        });
        return;
      }
      if (!this.form.CCHANGE_REMARK) {
        this.$message({
          message: "变更说明不能为空，请输入变更说明",
          type: "error",
        });
        return;
      }
      if (this.tableData1.length > 0) {
        let bool = 0;
        let obj = {};
        try {
          this.tableData1.forEach((item, index) => {
            if (item.CITEM_NAME_EDIT == null || item.CITEM_NAME_EDIT == "") {
              bool = 1;
              obj = { message: `第${index + 1}行项目名称不能为空`, value: 0 };
              throw new Error();
            }
            if (item.CINPUT_TYPE_EDIT == null) {
              bool = 1;
              obj = { message: `第${index + 1}行录入框类型不能为空`, value: 3 };
              throw new Error();
            }
            if (item.CINPUT_TYPE_EDIT == "NUMB" && item.CWARM_MIN_EDIT === "") {
              bool = 1;
              obj = { message: `第${index + 1}行标准值下限不能为空`, value: 1 };
              throw new Error();
            }
            if (item.CINPUT_TYPE_EDIT == "NUMB" && item.CWARM_MAX_EDIT == "") {
              bool = 1;
              obj = { message: `第${index + 1}行标准值上限不能为空`, value: 2 };
              throw new Error();
            }
            if (
              (item.CINPUT_TYPE_EDIT == "COMBOX" ||
                item.CINPUT_TYPE_EDIT == "MULTYCOMBOX" ||
                item.CINPUT_TYPE_EDIT == "CHECKBOX") &&
              (item.CLIST_SOURCE_EDIT == null || item.CLIST_SOURCE_EDIT == "")
            ) {
              bool = 1;
              obj = { message: `第${index + 1}行下拉数据源不能为空`, value: 3 };
              throw new Error();
            }
            if (
              item.CINPUT_TYPE_EDIT == "NUMB" &&
              item.CDEFAULT_VALUE_EDIT &&
              item.CDEFAULT_VALUE_EDIT.indexOf("$") == -1 &&
              isNaN(Number(item.CDEFAULT_VALUE_EDIT))
            ) {
              bool = 1;
              obj = { message: `第${index + 1}行默认值只能是数字`, value: 3 };
              throw new Error();
            }
          });
        } catch (error) {
          console.log(error);
        }
        if (bool == 1) {
          this.$message({
            message: obj.message,
            type: "error",
          });
          return;
        } else {
        }
      } else {
        this.$message({
          message: "模板中不存在项目",
          type: "error",
        });
        return;
      }
      this.isDisable = true;
      setTimeout(() => {
        this.isDisable = false;
      }, 2000);
      const arr = [];
      this.tableData1.forEach((item) => {
        if (!Object.keys(item).includes("CINPUT_TYPE")) {
          item.CINPUT_TYPE = item.CINPUT_TYPE_EDIT;
        }
        arr.push(item);
      });
      // console.log(arr);

      let data = {
        TempInfo: this.form,
        TempItems: arr,
      };
      CommitAuditTempVersionChange(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.loading = false;
          this.isDisable = false;
          this.GetAreList();
        } else {
          this.$message.error(res.data.Content);
        }
        this.getChangeModal = false;
        this.isDisable = false;
      });
    },
    //分页
    pageChange(val) {
      this.Index = 0;
      this.rowObj = {};
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetAreList();
    },
  },
};
</script>
<style lang="scss">
// .vxe-body--row:hover{
//   cursor: pointer
// }
.RegionalDeviceBinding {
  .midBtn {
    display: flex;
    justify-content: center;
    align-items: center;
    flex-direction: column;
    margin: 0 10px;
    width: 100px;

    .btn_right {
      margin-bottom: 13px;
      margin-left: 9px;
    }
  }

  .tempName {
    width: 100%;
    height: 30px;
    border-radius: 5px;
    line-height: 30px;
    background-color: #f4f4f5;
    padding-left: 5px;
    display: flex;
    align-items: center;
    padding-left: 10px;
  }

  padding: 5px 10px 0px 10px;
  background: #fff;

  //用表格高度去撑起
  .vxe-table--body-wrapper {
    height: calc(100vh - 265px);
  }

  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .vxe-body--column {
    // cursor: move;
    font-size: 12px;
  }

  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }

  .RegionalDeviceBinding_main {
    display: flex;

    .RegionalDeviceBinding_main_left {
      flex: 1;
      width: 35%;

      .vxe-table--body-wrapper {
        height: calc(100vh - 237px);
      }
    }

    .RegionalDeviceBinding_main_right {
      margin-left: 5px;
      width: 65%;

      .vxe-table--body-wrapper {
        height: calc(100vh - 337px);
      }

      .first {
        .vxe-table--body-wrapper {
          height: calc(100vh - 340px);
        }
      }
    }
  }
}

.flex {
  display: flex;
  flex-wrap: wrap;
  gap: 16px;
}

.flex > div {
  display: flex;
  align-items: center;
  /* 垂直居中 */
}

.flex > div > span {
  margin-right: 8px;
  /* 文字和选择框间距 */
  min-width: 80px;
  /* 统一文字宽度，使选择框对齐 */
  text-align: right;
  /* 文字右对齐 */
}
</style>
