<template lang="">
  <div class="MaintenanceAffirm1">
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
            type="success"
            size="mini"
            @click="adopt"
            icon="el-icon-check"
            >审核</el-button
          >
        </div>
      </template>
    </vxe-toolbar>

    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div class="hearder">
          <span>保养人：</span>
          <el-input
            v-model="checkName"
            size="mini"
            placeholder="请输入点检人查询"
            style="width: 65%"
          ></el-input>
        </div>
      </template>
      <template #tools>
        <!-- <el-button
          type="success"
          size="mini"
          @click="adopt"
          icon="el-icon-check"
          >审核</el-button
        > -->
        <!-- <el-button
          type="danger"
          size="mini"
          @click="refuse"
          icon="el-icon-close"
          >驳回</el-button
        > -->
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
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            row.CWC_PROCESS_NAME
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CWC_NAME"
        title="设备"
        fixed="left"
        width="100"
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            row.CWC_NAME
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CTEMP_NAME"
        title="模板名称"
        fixed="left"
        width="170"
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            row.CTEMP_NAME
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CTASK_TYPE"
        title="任务类型"
        fixed="left"
        width="120"
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            row.CTASK_TYPE
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CTASK_TAG"
        title="任务"
        show-overflow
        width="150"
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            row.CTASK_TAG
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CTASK_STATUS_ZH"
        title="执行状态"
        show-overflow
        width="100"
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            row.CTASK_STATUS_ZH
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CEMPOLYEE_NAME"
        title="点检人"
        show-overflow
        width="120"
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            row.CEMPOLYEE_NAME
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CCHANGE_TIME"
        title="任务有效时间"
        show-overflow
        width="200"
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }"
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
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            row.CREMARK
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CINSPECTION_TIME"
        title="点检时间"
        show-overflow
        width="150"
      >
        <template #default="{ row }">
          <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
            getTime(row.CDATETIME_MODIFIED)
          }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CRESULT"
        title="结果"
        show-overflow
        width="100"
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
          <h3 style="color: #4d7a05" v-if="title == '审核'">审核</h3>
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

    <!-- 钻机详情弹窗 -->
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
          <vxe-column sortable title="判定">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CINPUT_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="SP1-SP6">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CABNORMITY
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="备注">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CSPARE_PART_SWAP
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
    <!-- 非钻机详情弹窗 -->
    <vxe-modal
      :title="`${rowObj.CTEMP_NAME} --- ${rowObj.CTASK_TAG}---${getTime(
        rowObj.CTASK_STAND_TIME_S
      )}~ ${getTime(rowObj.CTASK_STAND_TIME_E)}`"
      v-model="showModal1"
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
          <vxe-column sortable title="正常">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CINPUT_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="异常">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CABNORMITY
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="更换配件">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.CSPARE_PART_SWAP
              }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="配件型号">
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                row.PART_MODEL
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
} from "./Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "MaintenanceAffirm1",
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
      farm: "", //产品
      list: "", //工单
      title: "",
      dataValue: [],
      tableData: [], // 中间表单
      loading: false,
      // procedure: [], //工序
      equipment: [], //设备
      product: [], //产品
      workOrder: [], //工单
      showModal: false, //钻机弹窗
      showModal1: false, //非钻机弹窗
      modalTable: [], //弹窗表格
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }, //分页
      rowObj: {},
      checkName: "", //保养人
      Result: "",
      workshop: "", //车间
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
        return "00:00:00";
      } else {
        return "23:59:59";
      }
    },
  },
  created() {
    this.setTimeValue();
    // this.GetLikeData(); //工序
    // this.productData(); //设备
    this.productCode(); //车间
    this.queryButton();
    //   this.setTimeValue()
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
      if (this.timeDate === "00:00:00") {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${M}-${D} 23:59:59`;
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

        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 00:00:00`;
      }
    },

    reset() {
      this.working = "";
      this.device = ""; //设备
      this.farm = ""; //产品
      this.list = ""; //工单
      this.setTimeValue();
      this.pageParams.currentPage = 1;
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
        UserName: getLocalStorageStore("userInfo")?.CUSER_NAME || "00010847", //登录人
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
      if (row.CWC_NAME.includes("钻机") || row.CWC_NAME.includes("锣机")) {
        this.showModal = true;
      } else {
        this.showModal1 = true;
      }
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
    // 审核
    adopt() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      if (records.length == 0) {
        return this.$message.error("请选择模板类型");
      } else {
        this.showProModal = true;
        this.title = "审核";
      }
    },
    // 提交
    submitForm() {
      const records = this.$refs.xTable1.getCheckboxRecords();

      if (this.title == "审核") {
        const selected = records.map((item) => ({
          HID: item.CID,
          CreateTask: false,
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
          CreateTask: true,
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
.MaintenanceAffirm1 {
  padding: 5px 10px 10px 10px;
  background: #fff;

  .vxe-table--body-wrapper {
    height: calc(100vh - 270px);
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
