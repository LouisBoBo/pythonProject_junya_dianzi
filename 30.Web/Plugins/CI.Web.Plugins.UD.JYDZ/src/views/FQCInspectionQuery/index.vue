<template>
  <div class="FQCInspectionQuery">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons> </template>
      <template #tools>
        <div style="display: flex; flex-wrap: wrap">
          <div style="margin-bottom: 10px">
            <span class="demonstration">日期: &nbsp;</span>
            <el-date-picker
              style="width: 280px"
              size="mini"
              v-model="dataValue"
              :clearable="false"
              type="datetimerange"
              start-placeholder="开始日期"
              range-separator="至"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd HH:mm:ss"
            >
            </el-date-picker>
            &nbsp;&nbsp;&nbsp;
          </div>
          <!-- <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">LOT卡号: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入LOT号" clearable style="width: 120px;" v-model="formData.cmo_lot"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div> -->
          <div style="margin-bottom: 10px">
            <span style="color: #333; font-size: 14px">设备: &nbsp;</span>
            <el-select
              size="mini"
              style="width: 120px"
              v-model="formData.cdevice_no"
              value-key="CWC_NAME"
              clearable
              filterable
              placeholder="请选择设备"
            >
              <el-option
                v-for="item in deviceData"
                :key="item.CWC_ID"
                :label="item.CWC_NAME"
                :value="item.CWC_NAME"
              >
              </el-option>
            </el-select>
            &nbsp;&nbsp;&nbsp;
          </div>
          <!-- <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">产品型号: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入产品型号" clearable style="width: 120px;"
                            v-model="formData.cequipment_model_name"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div> -->
          <div style="margin-bottom: 10px">
            <span style="color: #333; font-size: 14px">班次: &nbsp;</span>
            <el-select
              size="mini"
              style="width: 120px"
              v-model="formData.cshift_no"
              filterable
              clearable
              placeholder="请选择班次"
            >
              <el-option
                v-for="item in workingShift"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
            &nbsp;&nbsp;&nbsp;
          </div>

          <div style="margin-bottom: 10px">
            <span style="color: #333; font-size: 14px">关键字: &nbsp;</span>
            <el-input
              size="mini"
              placeholder="输入关键字查询"
              clearable
              style="width: 120px"
              v-model="formData.condition"
            ></el-input>
            &nbsp;&nbsp;&nbsp;
          </div>
          <div style="display: flex; margin-bottom: 10px">
            <el-button type="primary" size="mini" @click="onSubmit"
              >查询</el-button
            >
            <!-- <el-button type="primary" size="mini" @click="EditCheckItems"
              >审批</el-button
            > -->
          </div>
        </div>
      </template>
    </vxe-toolbar>

    <vxe-table
      ref="xTable"
      border
      align="center"
      show-overflow
      keep-source
      :loading="loading"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
      :edit-config="{ trigger: 'click', mode: 'row' }"
    >
      <vxe-column type="checkbox" border fixed="left" width="80"></vxe-column>
      <vxe-column
        type="seq"
        border
        fixed="left"
        title="序号"
        width="80"
      ></vxe-column>
      <vxe-column field="FQC_TIME" title="日期" min-width="120">
        <template #default="{ row }">{{
          moment(row.FQC_TIME).format("YYYY-MM-DD")
        }}</template>
      </vxe-column>
      <!-- <vxe-column field="CCHEK_STATUS" title="审核状态" min-width="120">
            </vxe-column> -->
      <vxe-column field="CSHIFT_NO" title="班次" min-width="120"> </vxe-column>
      <vxe-column field="CDEVICE_NO" title="设备编码" min-width="120">
      </vxe-column>
      <vxe-column field="CDEVICE_NAME" title="设备名称" min-width="120">
      </vxe-column>
      <vxe-column field="OTHER_CAREA" title="面积" min-width="120">
      </vxe-column>
      <vxe-column field="USER_NO" title="编号" min-width="80"> </vxe-column>
      <!-- <vxe-column field="CMO_LOT" title="lot卡号" min-width="120">
            </vxe-column>
            <vxe-column field="CEQUIPMENT_MODEL_NAME" title="生产型号" min-width="120">
            </vxe-column>
            <vxe-column field="OTHER_CAREA" title="面积" min-width="120">
            </vxe-column> -->
      <vxe-column field="CTEMP_SUM" title="检板总数" min-width="120">
      </vxe-column>
      <vxe-column field="CKANBAN_OK" title="OK板数" min-width="120">
      </vxe-column>
      <vxe-column field="CNG_QTY" title="不良数" min-width="120"> </vxe-column>
      <vxe-column field="CSAMPLE" title="样品" min-width="120"> </vxe-column>
      <vxe-column field="CMO_LOT" title="不合格率(%)" min-width="120">
        <template #default="{ row }">{{
          ((row.CNG_QTY / row.CTEMP_SUM) * 100).toFixed(2)
        }}</template>
      </vxe-column>
      <vxe-column fixed="right" title="操作" width="120">
        <template #default="{ row }">
          <el-button size="mini" type="text" @click="GetAllDatas(row)"
            >详情</el-button
          >
          <!-- <el-button size="mini" type="text" @click="handleEdit(row)">删除</el-button> -->
        </template>
      </vxe-column>
    </vxe-table>
    <!-- 分页 -->
    <vxe-pager
      align="right"
      size="small"
      @page-change="pageChange"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :total="Number(pageParams.totalResult)"
      :layouts="[
        'PrevJump',
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'NextJump',
        'Sizes',
        'FullJump',
        'Total',
      ]"
    >
    </vxe-pager>
    <vxe-modal
      v-model="showEdit"
      v-if="showEdit"
      width="90%"
      height="90%"
      @close="close('form')"
    >
      <template #title>
        <span>详情</span>
      </template>
      <template #default>
        <FQCParticulars :tableData="tableData1"></FQCParticulars>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  getAll,
  GetWcInfo,
  GetAllData,
  GetAllDatas,
  EditCheckItems,
} from "./Api";
import * as XLSX from "xlsx";
import { getLocalStorageStore } from "@/util/setStore";
import FQCParticulars from "./FQCParticulars";
import moment from "moment";
export default {
  name: "FQCInspectionQuery",
  components: {
    FQCParticulars,
  },
  data() {
    return {
      moment,
      loading: false, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      ProductNo: "", //搜索框
      showEdit: false, //新增或编辑弹窗
      pageParams: {
        currentPage: 1,
        pageSize: 20,
        totalResult: 0,
      },
      fileList_XLSX: [],
      fileList1: [],
      columnData: [],
      date: moment().subtract(1, "months"),
      ExeclTag: 1,
      formData: {
        cmo_lot: "",
        cequipment_model_name: "",
        cdevice_no: "",
        condition: "",
        cshift_no: "",
        startTime: "",
        endTime: "",
      },
      dataValue: [],
      deviceData: [],
      workingShift: [
        { value: "白班", label: "白班" },
        { value: "晚班", label: "晚班" },
      ],
    };
  },
  computed: {},
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      // this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [
      moment().subtract(1, "days").format("YYYY-MM-DD HH:mm:ss"),
      this.getTime(new Date()),
    ];
    // this.dataValue =moment().format('YYYY-MM-DD')
    this.GetWcInfo();
  },
  mounted() {
    // this.formData.date = [this.getTime(moment().subtract(1, 'month')), this.getTime(moment())];
    this.getAll();
  },
  methods: {
    // 获取设备
    GetWcInfo() {
      GetWcInfo().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.deviceData = res.data.Datas;
        } else {
          this.$message.error(res.data.msg || res.data.Content);
        }
      });
    },
    close() {
      this.showEdit = false;
    },
    EditCheckItems() {
      let arr = this.$refs.xTable.getCheckboxRecords(true);
      if (!arr.length) {
        this.$message.error("请选择数据");
        return;
      }
      let params = arr.map((item) => {
        return {
          CDEVICE_NO: item.CDEVICE_NO,
          CDEVICE_NAME: item.CDEVICE_NAME,
          FQC_TIME: item.FQC_TIME,
          CSHIFT_NO: item.CSHIFT_NO,
          USER_NO: row.USER_NO,
          CREVIEW_DATETIME: moment().format("YYYY-MM-DD HH:mm:ss"),
          CREVIEW_NAME: getLocalStorageStore("userInfo")?.CDISPLAY_NAME,
          CCHEK_STATUS: "已审核",
        };
      });
      EditCheckItems(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("审核成功");
          this.getAll();
        } else {
          this.$message.error(res.data.msg || res.data.Content);
        }
      });
    },

    getBase64(file) {
      return new Promise(function (resolve, reject) {
        let reader = new FileReader();
        let _result = "";
        reader.readAsDataURL(file);
        reader.onload = function () {
          _result = reader.result;
        };
        reader.onerror = function (error) {
          reject(error);
        };
        reader.onloadend = function () {
          resolve(_result);
        };
      });
    },
    // 列表数据
    exportAllDataEvent() {
      let params = {
        // ItemNo:this.ProductNo,
        ExeclTag: this.ExeclTag,
        Year: moment(this.date).format("YYYY"),
        Month: moment(this.date).format("MM"),
        PageIndex: 1,
        PageSize: this.pageParams.totalResult,
      };

      getAll(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$refs.xTable.exportData({
            filename: this.ExeclTag == 1 ? "AP报表" : "TP报表",
            type: "xlsx",
            isHeader: true,
            isFooter: true,
            data: res.data.Datas,
          });
        }
      });
    },

    //查询
    onSubmit() {
      this.getAll();
    },
    getAll() {
      let params = {
        ...this.formData,
        startTime: this.dataValue[0],
        //   "2025-09-24 00:00:00" > this.dataValue[0]
        //     ? "2025-09-24 00:00:00"
        //     : this.dataValue[0], //
        endTime: this.dataValue[1],
        PageIndex: this.pageParams.currentPage,
        PageSize: this.pageParams.pageSize,
      };
      this.loading = true;
      GetAllData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        }
      });
    },
    GetAllDatas(row) {
      let params = {
        startTime: row.FQC_TIME,
        endTime: row.FQC_TIME,
        cdevice_no: row.CDEVICE_NO,
        cshift_no: row.CSHIFT_NO,
        user_no: row.USER_NO,
        PageIndex: 1,
        PageSize: 10000,
      };
      this.tableData1 = [];
      this.showEdit = true;
      GetAllDatas(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.data.msg || res.data.Content);
        }
      });
    },
    //重置
    reset() {
      this.ExeclTag = 1;
      this.loading = true;
      this.pageParams.currentPage = 1;
      this.pageParams.pageSize = 10;
      this.getAll();
    },

    pageChange(val) {
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.getAll();
    },
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      // 注意js里面的getMonth是从0开始的
      let Y = dateString.getFullYear();
      let M =
        dateString.getMonth() + 1 < 10
          ? "0" + (dateString.getMonth() + 1)
          : dateString.getMonth() + 1;
      let D =
        dateString.getDate() < 10
          ? "0" + dateString.getDate()
          : dateString.getDate();
      let H =
        dateString.getHours() < 10
          ? "0" + dateString.getHours()
          : dateString.getHours();
      let Min =
        dateString.getMinutes() < 10
          ? "0" + dateString.getMinutes()
          : dateString.getMinutes();
      let S =
        dateString.getSeconds() < 10
          ? "0" + dateString.getSeconds()
          : dateString.getSeconds();
      let FormattedDateTime =
        Y + "-" + M + "-" + D + " " + H + ":" + Min + ":" + S;
      return FormattedDateTime;
    },
    footerMethod({ columns, data }) {
      let sum = 0;
      let sum1 = 0;
      let sum2 = 0;
      let sum3 = 0;
      data.forEach((item) => {
        sum += +item.CTEMP_SUM;
        sum1 += +item.CKANBAN_OK;
        sum2 += +item.CNG_QTY;
        if (item.CEQUIPMENT_MODEL_NAME == "样品") {
          sum3++;
        }
      });
      let means = [];
      let sums;
      if (sum3) {
        means = [
          "",
          "",
          "合计",
          sum,
          sum1,
          sum2,
          "",
          "",
          "",
          "",
          "样品",
          sum3,
          "款",
        ];
      } else {
        means = ["", "", "合计", sum, sum1, sum2];
      }
      sums = ["", "", "统计", this.formData.TOTAL_NAME];
      return [means, sums];
    },
    footerRowspanMethod({ _rowIndex, _columnIndex }) {
      if (_rowIndex === 1) {
        if (_columnIndex === 3) {
          return { rowspan: 1, colspan: 3 };
        }
      }
    },
  },
};
</script>
<style lang="scss">
.FQCInspectionQuery {
  padding: 5px 10px 0px 10px;
  background: #fff;
  height: calc(100vh - 130px);

  .vxe-table--body-wrapper {
    height: calc(100vh - 255px);
  }

  .el-form-item__error {
    color: #f56c6c;
    font-size: 12px;
    line-height: 1;
    padding-top: 4px;
    position: absolute;
    top: 70%;
    left: 0;
  }

  ._span {
    display: block;
    width: 8px;
    height: 8px;
    border-radius: 50%;
    margin: auto;
    background-color: #000;
    box-shadow: 2px 2px 4px rgba(0, 0, 0, 0.25);
    /* 这里是添加的阴影效果 */
  }

  .colgroup {
    font-size: 18px;
    font-weight: bold;
    color: #000;
    background-color: #e6f7ff;
  }
}
</style>
