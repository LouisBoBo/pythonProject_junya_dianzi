<template lang="">
  <div class="inspectionAffirm1">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display: flex">
          <div class="hearder">
            <span>结果：</span>
            <el-select
              filterable
              style="width: 70%"
              size="mini"
              v-model="Result"
              clearable
            >
              <el-option key="1" label="合格" value="OK"></el-option>
              <el-option key="2" label="不合格" value="NG"></el-option>
            </el-select>
          </div>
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
            <span>设备：</span>
            <el-input
              v-model="device"
              size="mini"
              placeholder="请输入设备查询"
              style="width: 70%"
            ></el-input>
          </div>
          <div class="hearder">
            <span>模板：</span>
            <el-input
              v-model="working"
              size="mini"
              placeholder="请输入模板查询"
              style="width: 70%"
            ></el-input>
          </div>
          <div style="display: flex; align-items: center">
            <span>日期：</span>
            <el-date-picker
              style="width: 220px; margin-right: 10px"
              size="mini"
              v-model="dataValue"
              :clearable="false"
              type="daterange"
              date-format="MMM DD, YYYY"
              value-format="yyyy-MM-dd"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
            >
            </el-date-picker>
          </div>
        </div>
      </template>

      <template #tools>
        <div style="display: flex">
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

    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div class="hearder">
          <span>点检人：</span>
          <el-input
            v-model="checkName"
            size="mini"
            placeholder="请输入点检人查询"
            style="width: 65%"
          ></el-input>
        </div>
      </template>
      <template #tools>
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
      <vxe-column
        sortable
        field="CWC_PROCESS_NAME"
        title="车间"
        fixed="left"
        width="150"
      ></vxe-column>
      <vxe-column
        sortable
        field="CWC_NAME"
        title="设备"
        fixed="left"
        width="100"
      ></vxe-column>
      <vxe-column
        sortable
        field="CTEMP_NAME"
        title="模板名称"
        fixed="left"
        width="170"
      ></vxe-column>
      <vxe-column
        sortable
        field="CTASK_TYPE"
        title="任务类型"
        fixed="left"
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CTASK_TAG"
        title="任务"
        show-overflow
        width="150"
      ></vxe-column>
      <vxe-column
        sortable
        field="CTASK_STATUS_ZH"
        title="执行状态"
        show-overflow
        width="100"
      ></vxe-column>
      <vxe-column
        sortable
        field="CEMPOLYEE_NAME"
        title="点检人"
        show-overflow
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CCHANGE_TIME"
        title="任务有效时间"
        show-overflow
        width="200"
      >
        <template #default="{ row }">
          <span
            >{{ getTime(row.CTASK_STAND_TIME_S) }}~{{
              getTime(row.CTASK_STAND_TIME_E)
            }}</span
          >
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CREMARK"
        title="备注"
        show-overflow
        width="150"
      ></vxe-column>
      <vxe-column
        sortable
        field="CINSPECTION_TIME"
        title="点检时间"
        show-overflow
        width="150"
        fixed="right"
      >
        <template #default="{ row }">
          <span>{{ getTime1(row.CDATETIME_MODIFIED) }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CRESULT"
        title="结果"
        show-overflow
        width="100"
        fixed="right"
      >
        <template #default="{ row }">
          <span v-if="row.CRESULT == 'NG'" style="color: red">不合格</span>
          <span v-else-if="row.CRESULT == 'OK'">合格</span>
        </template>
      </vxe-column>
      <vxe-column sortable title="操作" show-overflow width="100" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="details(row)">详情</el-button>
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

    <!-- 弹窗 -->

    <vxe-modal
      :title="`${rowObj.CTEMP_NAME} --- ${rowObj.CTASK_TAG}---${getTime(
        rowObj.CTASK_STAND_TIME_S
      )}~ ${getTime(rowObj.CTASK_STAND_TIME_E)}`"
      v-model="showModal"
      width="1200"
    >
      <template #default>
        <vxe-table show-overflow auto-resize height="600" :data="modalTable">
          <vxe-column sortable title="项目名称">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CITEM_NAME
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="录入值">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CINPUT_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="单位">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CUNIT
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="标准值">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CSTANDARD_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="标准值下限">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CWARM_MIN == -9999 ? "" : row.CWARM_MIN
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="标准值上限">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CWARM_MAX == 9999 ? "" : row.CWARM_MAX
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="预警值下限">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CALARM_MIN == -9999 ? "" : row.CALARM_MIN
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="预警值上限">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CALARM_MAX == 9999 ? "" : row.CALARM_MAX
              }}</span>
            </template>
          </vxe-column>

          <vxe-column sortable title="结果">
            <template #default="{ row }">
              <span v-if="row.CRESULT == 'OK'">合格</span>
              <span v-else-if="row.CRESULT == 'NG'" style="color: red"
                >不合格</span
              >
              <span v-else>不校验</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="录入图片">
            <template #default="{ row }">
              <el-button type="text" @click="getImage(row)">
                {{
                  row.FileLists.length == 0 ? 0 : row.FileLists.length
                }}张图片</el-button
              >
            </template>
          </vxe-column>
        </vxe-table>
      </template>
    </vxe-modal>

    <!-- 查看图片弹窗 -->
    <vxe-modal
      title="查看图片详情"
      v-model="showImgeModal"
      width="800"
      height="500"
    >
      <template #default>
        <div style="display: flex">
          <el-image style="padding: 5px" v-for="item in imageValue" :src="item">
          </el-image>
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
} from "./Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "inspectionAffirm1",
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
        ProcessName: this.workshop,
        WCName: this.device,
        TempName: this.working,
        StartTime: this.dataValue[0],
        EndTime: this.dataValue[1],
        Result: this.Result,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        UserName: getLocalStorageStore("userInfo")?.CUSER_NAME || "00007747", //登录人
        checkName: this.checkName, //点检人
        Classes: 1, //0:全部 1:每班第一次点检
      };
      GetNoCheckTaskLog(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },

    getImage(row) {
      this.showImgeModal = true;
      this.imageValue = row.FileLists.map((item) => {
        return item.CFILE_BASE64;
      });
    },
    setTimeValue() {
      // 获取当前日期和时间
      let currentDate = moment();

      // 获取年、月、日、小时
      let Y = currentDate.year();
      let M = currentDate.month() + 1; // month() 返回的是从 0 开始的月份
      let D = currentDate.date();
      let H = currentDate.hour();

      // 格式化月份和日期
      M = M < 10 ? `0${M}` : M.toString();
      D = D < 10 ? `0${D}` : D.toString();

      // 判断时间点
      if (this.timeDate === "08:00:00") {
        this.dataValue[0] = `${Y}-${M}-${D}`;
        this.dataValue[1] = `${Y}-${M}-${D}`;
      } else {
        // 使用 moment.js 来计算下一天的日期
        let nextDay = currentDate.clone().add(1, "days");
        let nextDayMonth = nextDay.month() + 1;
        let nextDayDate = nextDay.date();

        // 格式化下一天的月份和日期
        nextDayMonth =
          nextDayMonth < 10 ? `0${nextDayMonth}` : nextDayMonth.toString();
        nextDayDate =
          nextDayDate < 10 ? `0${nextDayDate}` : nextDayDate.toString();

        this.dataValue[0] = `${Y}-${M}-${D} `;
        this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate}`;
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

    // 详情
    details(row) {
      this.rowObj = Object.assign({}, row);
      this.showModal = true;
      GetLogDINFO({ HID: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.modalTable = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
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
          HID: item.CID,
          CreateTask: item.CRESULT == "NG" ? true : false,
        }));

        InspectionCheck({
          CheckStatus: "1",
          CheckRemark: this.explain,
          HidArr: selected,
        }).then((res) => {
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
          HID: item.CID,
          CreateTask: item.CRESULT == "NG" ? true : false,
        }));
        InspectionCheck({
          CheckStatus: "2",
          CheckRemark: this.explain,
          HidArr: selected,
        }).then((res) => {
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
.inspectionAffirm1 {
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
