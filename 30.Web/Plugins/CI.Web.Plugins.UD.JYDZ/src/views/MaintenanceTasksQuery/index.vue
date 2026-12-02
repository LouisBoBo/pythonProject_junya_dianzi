<template>
  <div class="MaintenanceTasksQuery">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex">
          <div style="display: flex; align-items: center">
            <span style="font-size: 12px">区域：</span>
            <el-select
              style="width: 70%"
              size="mini"
              v-model="CAREA_CID"
              placeholder="请选择区域"
              clearable
            >
              <el-option
                v-for="item in areaData"
                :key="item.CID"
                :label="item.CAREA_NAME"
                :value="item.CID"
              ></el-option>
            </el-select>
          </div>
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
                v-for="(item, index) in product"
                :key="item.Code"
                :label="item.Name"
                :value="item.Code"
              >
              </el-option>
            </el-select>
          </div>

          <div style="display: flex; align-items: center">
            <span style="font-size: 12px">设备：</span>
            <el-input
              clearable
              style="width: 70%"
              size="mini"
              v-model="device"
              @keyup.enter.native="queryButton"
              placeholder="请输入设备名称搜索"
            />
          </div>
          <div style="display: flex; align-items: center">
            <span style="font-size: 12px">模板：</span>
            <el-input
              clearable
              filterable
              style="width: 70%"
              size="mini"
              v-model="working"
              @keyup.enter.native="queryButton"
              placeholder="请输入模板名称搜索"
            />
          </div>

          <div style="display: flex; align-items: center">
            <span style="font-size: 12px">任务状态：</span>
            <el-select
              filterable
              clearable
              style="width: 60%"
              size="mini"
              v-model="status"
              placeholder="请选择任务状态"
            >
              <el-option
                v-for="item in allStatus"
                :key="item.label"
                :value="item.label"
                :label="item.value"
              >
              </el-option>
            </el-select>
          </div>

          <div style="display: flex; align-items: center">
            <span style="font-size: 12px">保养结果：</span>
            <el-select
              filterable
              clearable
              style="width: 60%"
              size="mini"
              v-model="result"
              placeholder="请选择保养结果"
            >
              <el-option
                v-for="item in allResult"
                :key="item.CID"
                :value="item.CDIC_NAME"
                :label="item.CDIC_NAME"
              >
              </el-option>
            </el-select>
          </div>

          <div style="display: flex; align-items: center">
            <span style="font-size: 12px">时间：</span>
            <el-date-picker
              style="width: 79%"
              size="mini"
              v-model="dataValue"
              value-format="yyyy-MM-dd HH:mm:ss"
              type="datetimerange"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              :clearable="false"
              align="right"
              :default-time="[
                timeDate,
                timeDate === '23:59:59' ? '00:00:00' : '23:59:59',
              ]"
            >
            </el-date-picker>
          </div>

          <div style="display: flex; align-items: center">
            <el-button
              size="mini"
              type="primary"
              title="查询"
              icon="el-icon-search"
              @click="queryButton"
            ></el-button>
            <el-button
              type="primary"
              title="重置"
              @click="reset"
              size="mini"
              icon="el-icon-refresh-right"
            ></el-button>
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
      ref="xTable5"
      :data="tableData"
      :export-config="{}"
      keep-source
      align="center"
      :row-config="{ isHover: true, isCurrent: true }"
      :column-config="{ resizable: true }"
      :cell-class-name="rowClassName"
      :loading="loading"
    >
      <vxe-column
        sortable
        title="车间名称"
        field="CWC_PROCESS_NAME"
        fixed="left"
        width="150"
      ></vxe-column>
      <vxe-column
        sortable
        title="设备编号"
        field="CWC_NO"
        fixed="left"
        width="150"
      ></vxe-column>
      <vxe-column
        sortable
        field="CWC_NAME"
        title="设备"
        fixed="left"
        width="150"
      ></vxe-column>
      <vxe-column
        sortable
        field="CTEMP_NAME"
        title="任务模板"
        fixed="left"
        width="150"
      ></vxe-column>
      <vxe-column
        sortable
        field="CTASK_TYPE"
        title="任务类型"
        fixed="left"
        width="150"
      ></vxe-column>
      <vxe-column
        sortable
        field="CTASK_TAG"
        title="任务"
        width="150"
      ></vxe-column>
      <vxe-column sortable field="CTASK_STATUS_ZH" title="执行状态" width="110">
        <template #default="{ row }">
          <span
            :style="{
              color:
                row.CTASK_STATUS_ZH == '已执行'
                  ? 'green'
                  : row.CTASK_STATUS_ZH == '未执行'
                  ? 'red'
                  : '',
            }"
            >{{ row.CTASK_STATUS_ZH }}</span
          >
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CEMPOLYEE_NAME"
        title="保养人"
        width="110"
      ></vxe-column>
      <vxe-column sortable title="任务有效时间" width="220">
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
        field="CREMARK_ZH"
        title="备注"
        show-overflow
        width="110"
      ></vxe-column>

      <!-- <vxe-column sortable
          field="CCHECK_REMARK"
          title="确认备注"
          show-overflow
          width="150"
        ></vxe-column> -->
      <vxe-column
        sortable
        field="CINSPECTION_TIME"
        title="保养时间"
        show-overflow
        width="200"
      >
        <template #default="{ row }">
          <span>{{ getTime(row.CINSPECTION_TIME) }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CRESULT"
        title="保养结果"
        show-overflow
        width="120"
      >
        <template #default="{ row }">
          <span
            :style="{
              color:
                row.CRESULT == 'OK'
                  ? 'green'
                  : row.CRESULT == 'NG'
                  ? 'red'
                  : '',
            }"
            >{{ row.CRESULT }}</span
          >
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CCHECK_STATUS_ZH"
        title="确认状态"
        show-overflow
        width="110"
      ></vxe-column>
      <vxe-column
        sortable
        field="CCHECK_USER_NAME"
        title="确认人"
        show-overflow
        width="100"
      ></vxe-column>

      <vxe-column
        sortable
        field="CCHECK_TIME"
        title="保养确认时间"
        show-overflow
        width="170"
      ></vxe-column>
      <vxe-column
        sortable
        field="CIPQC_CHECK_USER_NAME"
        title="品质确认人"
        show-overflow
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CIPQC_CHECK_TIME"
        title="品质确认时间"
        show-overflow
        width="160"
      ></vxe-column>
      <vxe-column
        sortable
        field="CENGINEERING_CHECK_USER"
        title="工艺确认人"
        show-overflow
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CENGINEERING_CHECK_TIME"
        title="工艺确认时间"
        show-overflow
        width="160"
      ></vxe-column>
      <vxe-column
        sortable
        field="CIPQC_CHECK_STATUS_ZH"
        title="品质保养确认状态"
        show-overflow
        width="160"
      ></vxe-column>
      <vxe-column
        sortable
        field="CDISPATCH_REMARK"
        title="调度备注"
        show-overflow
        width="110"
      ></vxe-column>

      <vxe-column sortable title="操作" show-overflow fixed="right" width="120">
        <template #default="{ row }">
          <el-button type="text" @click="details(row)">详情</el-button>
          <el-button
            v-if="row.CTASK_STATUS_ZH != '已执行'"
            type="text"
            @click="dispatch(row)"
            >调度</el-button
          >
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
    <!-- 弹窗 -->

    <vxe-modal title="设备保养项目详情" v-model="showModal" width="1200">
      <vxe-table
        border
        show-overflow
        auto-resize
        height="450"
        :column-config="{ resizable: true }"
        :data="modalTable"
      >
        <vxe-column sortable type="seq" title="序号" width="60"></vxe-column>
        <vxe-column sortable title="项目名称">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CITEM_NAME
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable :title="getColumnTitle(row, 1)">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CINPUT_VALUE
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable :title="getColumnTitle(row, 2)">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CABNORMITY
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable :title="getColumnTitle(row, 3)">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CSPARE_PART_SWAP
            }}</span>
          </template>
        </vxe-column>
        <vxe-column v-if="getColumnTitle(row, 4)" sortable title="配件型号">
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
        <vxe-column sortable title="标准值下限">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CALARM_MIN == -9999 ? "" : row.CALARM_MIN
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable title="标准值上限">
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
    </vxe-modal>

    <!-- 任务调度弹窗 -->
    <vxe-modal title="任务调度" v-model="showModal1" width="420" height="270">
      <template #default>
        <div>
          <div>
            <span>请选择任务调度日期：</span>
            <el-date-picker
              v-model="timer"
              type="date"
              value-format="yyyy-MM-dd"
              placeholder="选择日期"
              :picker-options="pickerOptions"
            >
            </el-date-picker>
          </div>
          <div>
            <span>任务调度原因:</span>
          </div>
          <div>
            <el-input
              type="textarea"
              :rows="4"
              placeholder="请输入任务调度原因"
              v-model="taskRemark"
            >
            </el-input>
          </div>
          <div style="text-align: right; margin-top: 10px">
            <vxe-button
              type="submit"
              status="primary"
              @click="SubmitChangeTime"
              text-align="right"
              >提交</vxe-button
            >
            <vxe-button type="reset" @click="cancel" style="text-align: right"
              >取消</vxe-button
            >
          </div>
        </div>
      </template>
    </vxe-modal>
    <!-- 图片弹窗 -->
    <vxe-modal
      title="查看图片详情"
      v-model="showImgeModal"
      width="600"
      height="350"
    >
      <template #default>
        <div style="display: flex">
          <el-image
            style="width: 250px; margin-right: 10px; height: 200px"
            v-for="item in imageValue"
            :src="item"
          >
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
  GetLog,
  GetExportDatas,
  GetByParentCode,
  SubmitChangeTime,
  GetAreList,
} from "./Api";
import { exportByExcel } from "@/util/common";
import moment from "moment";
export default {
  name: "MaintenanceTasksQuery",
  components: {},
  data() {
    return {
      loading: true,
      showImgeModal: false,
      imageValue: [],
      result: "", //任务状态
      status: "",
      allStatus: [
        {
          label: -1,
          value: "全部",
        },
        {
          label: 0,
          value: "待执行",
        },
        {
          label: 1,
          value: "已执行",
        },
        // {
        //   label: 2,
        //   value: "未执行",
        // },
        // {
        //   label: 3,
        //   value: "不执行",
        // },
      ],
      timer: "", //调度时间
      pickerOptions: {
        disabledDate: this.disabledDate,
      },
      working: "", //
      device: "", //设备
      farm: "", //产品
      list: "", //工单
      dataValue: [],
      tableData: [], // 中间表单
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }, //分页
      allResult: [], //执行状态
      product: [], //产品
      workOrder: [], //工单
      showModal: false, //弹窗
      showModal1: false, //任务调度弹窗
      taskRemark: "", //任务调度备注
      modalTable: [], //弹窗表格
      rowCID: "", //任务CID
      row: {},
      CAREA_CID: "", //区域ID
      areaData: [], //区域列表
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
    this.productCode(); //车间
    this.GetByParentCode();
    this.GetAreList(); //查询区域
    this.status = this.allStatus[0].label;
    // this.queryButton();
  },
  mounted() {
    this.GetLog();
  },
  methods: {
    //区域查询
    GetAreList() {
      let params = {
        condition: "",
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAreList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.areaData = res.data.Datas;
          this.loading = false;
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
    },
    // 获取日期偏移
    getDateOffset(offsetDays, baseDate = null) {
      const date = baseDate ? new Date(baseDate) : new Date();
      date.setDate(date.getDate() + offsetDays);
      return date;
    },
    // Element UI 禁用日期函数
    disabledDate(time) {
      if (!this.timer1) {
        // 如果没有选择日期，允许选择今天前后3天
        const today = new Date();
        const minDate = this.getDateOffset(-3);
        const maxDate = this.getDateOffset(3);

        return (
          time.getTime() < minDate.getTime() ||
          time.getTime() > maxDate.getTime()
        );
      }

      const selectedDate = new Date(this.timer1);
      const minDate = this.getDateOffset(-4, this.timer1);
      const maxDate = this.getDateOffset(3, this.timer1);

      return (
        time.getTime() < minDate.getTime() || time.getTime() > maxDate.getTime()
      );
    },
    // 检查设备是否为钻机
    getColumnTitle(row, type) {
      switch (type) {
        case 1:
          return (row.CWC_NAME && row.CWC_NAME.includes("钻机")) ||
            (row.CWC_NAME && row.CWC_NAME.includes("锣机"))
            ? "判定"
            : "正常";
        case 2:
          return (row.CWC_NAME && row.CWC_NAME.includes("钻机")) ||
            (row.CWC_NAME && row.CWC_NAME.includes("锣机"))
            ? "SP1-SP6"
            : "异常";
        case 3:
          return (row.CWC_NAME && row.CWC_NAME.includes("钻机")) ||
            (row.CWC_NAME && row.CWC_NAME.includes("锣机"))
            ? "备注"
            : "更换配件";
        case 4:
          return (row.CWC_NAME && row.CWC_NAME.includes("钻机")) ||
            (row.CWC_NAME && row.CWC_NAME.includes("锣机"))
            ? false
            : true;
      }
    },
    // 任务调度
    dispatch(row) {
      this.showModal1 = true;
      this.rowCID = row.CID;
      this.timer = row.CTASK_STAND_TIME_S.split(" ")[0];
      this.timer1 = row.CTASK_STAND_TIME_S.split(" ")[0];
      this.disabledDate();
    },
    SubmitChangeTime() {
      let data = {
        CID: this.rowCID,
        StartTime: this.timer + " 00:00:00",
        EndTime: this.timer + " 23:59:59",
        CDISPATCH_REMARK: this.taskRemark,
      };
      SubmitChangeTime(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("调度成功");
          this.GetLog();
          this.cancel();
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    // 点检结果下拉框
    GetByParentCode() {
      GetByParentCode().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.allResult = res.data.Datas;
        }
      });
    },
    exportAllDataEvent() {
      this.loading = true;
      let data = {
        ProcessName: this.working,
        WCName: this.device,
        Parent_Wc_No: this.farm,
        taskStatus: this.status === "" ? -1 : this.status,
        StartTime: this.dataValue[0],
        EndTime: this.dataValue[1],
      };
      GetExportDatas(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.length > 0) {
            exportByExcel(
              res.data.Datas,
              Object.keys(res.data.Datas[0]),
              "点检任务查询.xls"
            );
          } else {
            this.$message.error("当前没有数据可导出");
          }
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
        }
      });
      this.loading = false;
    },
    getImage(row) {
      this.showImgeModal = true;
      this.imageValue = row.FileLists.map((item) => {
        return item.CFILE_BASE64;
      });
    },
    rowClassName(row, index) {
      if (
        row.row.Minute == "1" &&
        (row.row.CTASK_STATUS_ZH == "待执行" ||
          row.row.CTASK_STATUS_ZH == "未执行")
      ) {
        return "red-row";
      }
    },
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
      this.status = "";
      this.result = "";
      this.setTimeValue();
      this.$set(this.dataValue);
      this.queryButton();
    },
    //
    productCode() {
      GetWcData().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    GetLog() {
      let data = {
        WCName: this.device,
        Parent_Wc_No: this.farm,
        taskStatus: this.status === "" ? -1 : this.status,
        StartTime: this.dataValue[0],
        EndTime: this.dataValue[1],
        PageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        ProcessName: this.working,
        result: this.result,
        Condition: "",
        CAREA_CID: this.CAREA_CID,
      };
      GetLog(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },

    // 查询按钮
    queryButton() {
      this.pageParams.currentPage = 1;
      this.GetLog();
    },

    workShop(val) {
      GetWcData({
        Name: "",
        Code: val,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.message.msg || res.data.Content);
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
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    //  分页
    pageChange(val) {
      // console.log(val);
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetLog();
    },
    //
    details(row) {
      // console.log(row);  // row.CID
      this.row = row;
      this.showModal = true;
      GetLogDINFO({ HID: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.modalTable = res.data.Datas;
        }
      });
    },
    cancel() {
      //   this.PlansType = null;
      //   this.data = {};
      //   this.onSubmit();
      //   this.showEdit = false;
      //   this.showEdit1 = false;
      this.showModal = false;
      this.showModal1 = false;
      this.showImgeModal = false;
      this.taskRemark = "";
    },
  },
};
</script>
<style lang="scss">
.MaintenanceTasksQuery {
  padding: 5px 10px 0px 10px;
  background: #fff;

  .vxe-table--body-wrapper {
    height: calc(100vh - 260px);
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

  .red-row {
    color: red;
  }
}
</style>
