<template lang="">
  <div class="PotionAddAudit">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display: flex">
          <div class="hearder">
            <span>车间：</span>
            <el-select
              filterable
              style="width: 70%"
              size="mini"
              v-model="workshop"
              clearable
            >
              <el-option
                v-for="(item, index) in product"
                :key="item.Code"
                :label="item.Name"
                :value="item.Code"
              >
              </el-option>
            </el-select>
          </div>
          <div class="hearder">
            <span>药水缸：</span>
            <el-input
              v-model="device"
              size="mini"
              placeholder="请输入药水缸查询"
              style="width: 70%"
            ></el-input>
          </div>
          <div style="display: flex; align-items: center">
            <span>日期：</span>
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
        </div>
      </template>

      <template #tools>
        <div style="display: flex">
          <el-button
            type="success"
            size="mini"
            @click="adopt"
            icon="el-icon-check"
            >通过</el-button
          >
          <el-button
            type="danger"
            size="mini"
            @click="refuse"
            icon="el-icon-close"
            >驳回</el-button
          >
          <el-button
            size="mini"
            type="primary"
            icon="el-icon-search"
            @click="queryButton"
            >查询</el-button
          >
          <el-button
            type="info"
            content=""
            @click="reset"
            size="mini"
            icon="el-icon-refresh-right"
            >重置</el-button
          >
        </div>
      </template>
    </vxe-toolbar>

    <!-- 表单 -->
    <vxe-table
      border
      ref="xTable1"
      resizable
      :loading="loading"
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
      show-overflow
    >
      <vxe-column
        sortable
        type="checkbox"
        width="60"
        align="center"
        fixed="left"
      ></vxe-column>
      <vxe-column field="GONGXU" width="100" title="工序"></vxe-column>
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

    <!-- 审核弹窗 -->
    <vxe-modal
      v-model="showProModal"
      v-if="showProModal"
      width="700"
      :title="title"
    >
      <template #default>
        <div>
          <h3 style="color: #4d7a05" v-if="title == '通过'">审核通过</h3>
          <h3 style="color: #d9001b" v-else>审核驳回</h3>
        </div>
        <vxe-textarea
          v-model="explain"
          placeholder="请输入审核说明"
          size="medium"
          maxlength="600"
          showWordCount
          resize="none"
          rows="10"
          cols="90"
        ></vxe-textarea>
        <div style="text-align: right; margin-top: 10px; margin-right: 20px">
          <vxe-button
            type="submit"
            status="primary"
            @click="submitForm"
            text-align="right"
            >提交</vxe-button
          >
          <vxe-button type="reset" @click="cancel" style="text-align: right"
            >取消</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetLogDINFO,
  GetWcData,
  GetNoCheckTaskLog,
  InspectionCheck,
  GetWcByUserId,
  GetBindingDatasNew,
  SaveProofBindAudit,
} from "./Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "PotionAddAudit",
  components: {},
  data() {
    return {
      showProModal: false, //审核弹窗
      showImgeModal: false,
      imageValue: [],
      timer: "", //计时器
      working: "", // 工序
      device: "", //设备
      explain: "", //审核说明
      workshop: "", //车间
      workshop1: "", //车间
      list: "", //工单
      title: "",
      dataValue: [
        moment().subtract(7, "days").format("YYYY-MM-DD"),
        moment().format("YYYY-MM-DD"),
      ],
      tableData: [], // 中间表单
      loading: false, //表单加载状态
      equipment: [], //设备
      product: [], //产品
      workOrder: [], //工单
      showModal: false, //弹窗
      modalTable: [], //弹窗表格
      Result: "",
      rowObj: {},
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }, //分页
      checkName: "", //点检人
    };
  },
  computed: {
    timeDate() {
      let timeDate = new Date();
      let Y = timeDate.getFullYear();
      let H = timeDate.getHours();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();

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
    this.setTimeValue();
    this.GetWcByUserId();
    this.productCode(); //车间
    this.queryButton();
  },
  mounted() {},
  methods: {
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      // 注意js里面的getMonth是从0开始的
      let FormattedDateTime =
        dateString.getFullYear() +
        "-" +
        (dateString.getMonth() + 1) +
        "-" +
        dateString.getDate() +
        " " +
        dateString.getHours() +
        ":" +
        dateString.getMinutes() +
        ":" +
        dateString.getSeconds();
      return FormattedDateTime;
    },
    getTime1(date) {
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
      let FormattedDateTime = Y + "-" + M + "-" + D + " " + H + ":" + Min;
      return FormattedDateTime;
    },
    // 查询按钮
    queryButton() {
      this.loading = true;
      let params = {
        condition: "",
        wcNo: this.device,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        itemNo: "",
        itemName: "",
        status: 0,
        gongxuid: "",
        parentWcNo: this.workshop,
      };
      GetBindingDatasNew(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
        }
      });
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
    reset() {
      this.working = "";
      this.device = ""; //设备
      this.workshop = ""; //车间
      this.list = ""; //工单
      this.setTimeValue();
      this.$set(this.dataValue);
      this.queryButton();
    },
    // 模糊搜索车间编码获取数据
    productCode() {
      GetWcData().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    //  分页
    pageChange(val) {
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.queryButton();
    },
    // 获取登录人所属车间
    GetWcByUserId() {
      let params = {
        userId: getLocalStorageStore("userInfo")?.CUSER_NAME || "00007747", //登录名
      };
      GetWcByUserId(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    workShop(val) {
      GetWcData({
        itemNo: val,
        number: 20,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    getWorkOrder(val) {
      workOrder({
        condition: val,
        number: 20,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workOrder = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    // 取消
    cancel() {
      this.showProModal = false;
    },
    // 通过
    adopt() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      if (records.length == 0) {
        return this.$message.error("请选择模板类型");
      } else {
        this.showProModal = true;
        this.title = "通过";
      }
    },
    // 提交
    submitForm() {
      const records = this.$refs.xTable1.getCheckboxRecords();

      if (this.title == "通过") {
        const selected = records.map((item) => ({
          CSTATUS_AUDITED: "1",
          CREMARKS_AUDITED: this.explain,
          CID: item.CID,
        }));
        SaveProofBindAudit(selected).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content);
            this.explain = "";
            this.queryButton();
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else {
        const selected = records.map((item) => ({
          CSTATUS_AUDITED: "2",
          CREMARKS_AUDITED: this.explain,
          CID: item.CID,
        }));
        SaveProofBindAudit(selected).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content);
            this.explain = "";
            this.queryButton();
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }
      this.showProModal = false;
    },
    // 驳回
    refuse() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      if (records.length == 0) {
        return this.$message.error("请选择模板类型");
      } else {
        this.showProModal = true;
        this.title = "驳回";
      }
    },
  },
};
</script>
<style lang="scss">
.PotionAddAudit {
  padding: 5px 10px 10px 10px;
  background: #fff;

  .vxe-table--body-wrapper {
    height: calc(100vh - 330px);
  }

  .hearder {
    display: flex;
    // width: 180px;
    // justify-content: center;
    align-items: center;
  }

  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .vxe-body--column {
    cursor: move;
    font-size: 12px;
  }

  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }
}
</style>
