<template lang="">
  <div class="PotionAdd">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex">
          <div style="display: flex; align-items: center">
            <span style="font-size: 12px">车间：</span>
            <el-select
              filterable
              clearable
              style="width: 70%"
              size="mini"
              v-model="farm"
            >
              <el-option
                v-for="(item, index) in workshop"
                :key="item.Code"
                :label="item.Name"
                :value="item.Code"
              >
              </el-option>
            </el-select>
          </div>
          <div style="display: flex; align-items: center; margin: 0 15px">
            <span style="width: 40%">药水缸：</span>
            <el-input
              placeholder="输入药水缸搜索"
              size="mini"
              v-model="device"
            ></el-input>
          </div>

          <div style="display: flex; align-items: center">
            <span style="width: 50%">物料名称:</span>
            <el-input
              placeholder="输入物料名称搜索"
              size="mini"
              v-model="itemName"
            ></el-input>
          </div>

          <div style="display: flex; align-items: center; margin-right: 10px">
            <span style="width: 50%">物料条码：</span>
            <el-input
              placeholder="输入物料条码搜索"
              size="mini"
              v-model="keyword"
            ></el-input>
          </div>
          <!-- <div style="display: flex; align-items: center; margin-right: 10px">
            <span style="width: 50%">物料编码：</span>
            <el-input
              placeholder="输入物料编码搜索"
              size="mini"
              v-model="itemNo"
            ></el-input>
          </div> -->
          <!-- <div style="display: flex; align-items: center; margin-right: 10px">
            <span style="width: 50%">工序：</span>
            <el-select
              clearable
              style="width: 70%"
              size="mini"
              placeholder="请选择类型"
              v-model="itemName"
            >
              <el-option
                v-for="item in typeData"
                :key="item.Code"
                :label="item.Name"
                :value="item.gongxuid"
              >
              </el-option>
            </el-select>
          </div> -->

          <div style="width: 35%; display: flex; align-items: center">
            <span>时间：</span>
            <el-date-picker
              style="width: 85%"
              size="mini"
              v-model="dataValue"
              value-format="yyyy-MM-dd HH:mm:ss"
              type="datetimerange"
              align="right"
              :default-time="[
                timeDate,
                timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
              ]"
            >
            </el-date-picker>
          </div>
          <div style="margin-right: 5px; display: flex; align-items: center">
            <el-button
              size="mini"
              type="primary"
              icon="el-icon-search"
              @click="queryButton"
            >
              查询</el-button
            >
            <el-button
              type="info"
              @click="reset"
              size="mini"
              icon="el-icon-refresh-right"
              >重置</el-button
            >
            <el-button
              size="mini"
              icon="el-icon-upload"
              @click="exportAllDataEvent"
              >导出</el-button
            >
          </div>
        </div>
      </template>
    </vxe-toolbar>
    <!-- 表单 -->
    <vxe-table
      border
      ref="xTable1"
      :export-config="{}"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
      :loading="loading"
      :edit-config="{ trigger: 'click', mode: 'row' }"
      resizable
      show-overflow
      align="center"
    >
      <!-- v-if="this.device.length > 0" -->
      <vxe-column sortable type="checkbox" width="60" fixed="left"></vxe-column>
      <vxe-column field="CWC_NO" width="140" title="药水缸编号"></vxe-column>
      <vxe-column field="CWC_NAME" width="140" title="药水缸名称"></vxe-column>
      <vxe-column field="CITEM_NAME" width="140" title="物料名称"></vxe-column>
      <vxe-column field="CITEM_NO" width="120" title="物料编码"></vxe-column>
      <vxe-column field="CITEM_SPEC" width="180" title="物料规格"></vxe-column>
      <vxe-column field="CQTY" width="90" title="添加数量">
        <template #default="{ row }">
          <span>{{ row.CQTY + row.CUNIT }}</span>
        </template>
      </vxe-column>
      <vxe-column field="CACTUAL_CODE" width="120" title="批次号"></vxe-column>
      <vxe-column field="CBARCODE" width="180" title="物料条码"></vxe-column>
      <vxe-column
        field="CVENDOR_NO"
        title="供应商编号"
        width="120"
      ></vxe-column>
      <vxe-column
        field="CSUPPLIER_NAME"
        width="220"
        title="供应商名称"
      ></vxe-column>
      <vxe-column field="CDISPLAY_NAME" width="80" title="添加人"></vxe-column>
      <vxe-column field="CDATETIME_CREATED" width="160" title="添加时间">
        <template #default="{ row }">
          <span>{{ getTime(row.CDATETIME_CREATED) }}</span>
        </template>
      </vxe-column>
      <vxe-column field="GONGXU" width="100" title="工序"></vxe-column>
      <vxe-column
        field="CSTATUS_AUDITED_NAME"
        width="100"
        title="审核状态"
      ></vxe-column>
      <vxe-column
        field="CUSER_AUDITED_NAME"
        width="80"
        title="审核人"
      ></vxe-column>
      <vxe-column
        field="CDATETIME_AUDITED"
        width="160"
        title="审核时间"
      ></vxe-column>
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
  </div>
</template>
<script>
import {
  GetBindingDatas,
  GetBindingDatasNew,
  ExportPdf,
  ExportExcel,
  GetWcData,
} from "./Api.js";
import moment from "moment";
export default {
  name: "PotionAdd",
  components: {},
  data() {
    return {
      moment,
      loading: false,
      timer: "", //计时器
      device: "", //设备
      list: "", //工单
      dataValue: [],
      typeValue: "",
      typeData: [
        { Name: "油墨", Code: "YM" },
        { Name: "干膜", Code: "GM" },
      ],
      tableData: [], // 中间表单
      workshop: [], //车间
      keyword: "",
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }, //分页
      equipment: [], //设备
      itemNo: "", // 物料编码
      itemName: "", // 物料名称
      status: "", // 审核状态
      gongxuid: "", // 工序
      farm: "", // 车间编号
    };
  },
  computed: {
    timeDate() {
      let timeDate = new Date();
      let Y = timeDate.getFullYear();
      let H = timeDate.getHours();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();
      console.log(H, M, D);
      M = M < 10 ? "0" + M : M;
      D = D < 10 ? "0" + D : D;
      if (H >= 8 && H < 20) {
        return "08:00:00";
      } else {
        return "20:00:00";
      }
    },
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable1.connect(this.$refs.xToolbar);
    });
    this.GetWcData(); //车间
    this.setTimeValue();
    this.GetBindingDatas();
  },
  mounted() {},
  methods: {
    //车间
    GetWcData() {
      GetWcData().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workshop = res.data.Datas;
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    // 导出
    exportAllDataEvent(type) {
      //   this.loading = true;
      const exportType = "PDF"; // 导出类型
      const records = this.$refs.xTable1.getCheckboxRecords();
      if (records.length == 0) {
        this.loading = false;
        return this.$message.error("请勾选要导出的数据");
      } else {
        const params = {
          CID: records.map((item) => item.CID).join(","),
          CTEMPLATE_NAME: records[0].CTEMPLATE_NAME,
        };
        // console.log('records:', records)
        this.export_part(params, exportType);
      }
      this.loading = false;
    },

    export_part(row, type) {
      const params = {
        Parameter: {
          ids: row.CID,
        },
        TemplateNo: "药水添加记录表",
      };
      // if (row.CSTATUS === 1) {
      //     this.$message.error('检验结果待审核,请审核后再导出该检验记录')
      // } else
      if (type == "Excel") {
        ExportExcel(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/vnd.ms-excel" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = "药水添加记录表" + ".xls";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      } else {
        ExportPdf(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/pdf" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = "药水添加记录表" + ".pdf";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      }
    },
    // 时间格式化
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date); // 注意js里面的getMonth是从0开始的
      let H =
        dateString.getHours() < 10
          ? "0" + dateString.getHours()
          : dateString.getHours();
      let M =
        dateString.getMinutes() < 10
          ? "0" + dateString.getMinutes()
          : dateString.getMinutes();
      let S =
        dateString.getSeconds() < 10
          ? "0" + dateString.getSeconds()
          : dateString.getSeconds();
      let FormattedDateTime =
        dateString.getFullYear() +
        "-" +
        (dateString.getMonth() + 1) +
        "-" +
        dateString.getDate() +
        " " +
        H +
        ":" +
        M +
        ":" +
        S;
      return FormattedDateTime;
    },
    //  时间
    setTimeValue() {
      let timeDate = new Date();
      let Y = timeDate.getFullYear();
      let H = timeDate.getHours();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();
      M = M < 10 ? "0" + M : M;
      D = D < 10 ? "0" + D : D;
      if (this.timeDate === "08:00:00") {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${M}-${D} ${
          this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"
        }`;
      } else {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = moment(`${Y}-${M}-${D}`)
          .add(+1, "day")
          .format(
            `YYYY-MM-DD ${
              this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"
            }`
          );
      }
    },
    // 设备
    reset() {
      this.device = "";
      this.typeValue = "";
      this.keyword = "";
      this.setTimeValue();
      this.$set(this.dataValue);
      this.GetBindingDatas();
    },
    // 查询按钮
    queryButton() {
      this.loading = true;
      this.pageParams.currentPage = 1;
      this.GetBindingDatas();
    },
    // 列表数据
    GetBindingDatas() {
      let params = {
        condition: this.keyword,
        type: this.typeValue,
        wcNo: this.device,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        itemNo: this.itemNo,
        itemName: this.itemName,
        status: this.status,
        gongxuid: this.gongxuid,
        parentWcNo: this.farm,
      };
      GetBindingDatasNew(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    //  分页
    pageChange(val) {
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetBindingDatas();
    },
  },
};
</script>
<style lang="scss">
.PotionAdd {
  padding: 5px 10px 0px 10px;
  background: #fff;
  height: calc(100vh - 119px);
  .vxe-table--body-wrapper {
    height: calc(100vh - 255px);
  }
  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }
}
</style>
