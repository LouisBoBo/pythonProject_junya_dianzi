<template lang="">
  <div class="wsLogQuery2">
    <!-- 骏亚生产记录查询 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display: flex; width: 100%">
          <div>
            <span>车间：</span>
            <el-select
              clearable
              filterable
              clearable
              placeholder="请选择车间"
              style="width: 70%"
              v-model="framwork"
              size="mini"
              @change="framworkChange"
              @focus="prodCode('')"
              :filter-method="prodCode"
            >
              <el-option
                v-for="item in procedure"
                :key="item.CPARENT_WC_ID"
                :label="item.Name"
                :value="item.CPARENT_WC_ID"
              >
              </el-option>
            </el-select>
          </div>

          <!-- <div>

              <span>模板：</span>
              <el-select
                  :filter-method="filterTemplate"
                  filterable                  
                  style="width: 70%"
                  v-model="BOARD_TYPE"
                  size="mini"
                  clearable
                  @focus="GetTemplateByWc"
                  placeholder="请选择模板"
                >
                  <el-option
                    v-for="item in templateValue"
                    :key="item.CTEMPLATE_ID"
                    :label="item.CTEMPLATE_NAME"
                    :value="item.CTEMPLATE_ID"
                  >
                  </el-option>
              </el-select>
            </div> -->
          <div style="display: flex; align-items: center">
            <span>设备：</span>
            <el-select
              :filter-method="getDeviceDataByValue"
              filterable
              clearable
              style="width: 70%"
              size="mini"
              @focus="GetDataByWc"
              v-model="device"
            >
              <el-option
                v-for="item in equipment"
                :key="item.CWC_ID"
                :label="item.CWC_NAME"
                :value="item.CWC_ID"
              >
              </el-option>
            </el-select>
          </div>

          <div style="width: 400px; display: flex; align-items: center">
            <span>时间：</span>
            <el-date-picker
              style="width: 80%"
              :picker-options="pickerOptions"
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
          <div style="display: flex; align-items: center; margin-right: 30px">
            <el-button
              type="primary"
              size="mini"
              icon="el-icon-caret-left"
              @click="dateLeft"
            ></el-button>
            <el-button
              type="primary"
              size="mini"
              @click="dataRight"
              icon="el-icon-caret-right"
            ></el-button>
          </div>
        </div>
      </template>
      <template #tools>
        <div style="margin-right: 20px; display: flex">
          <vxe-button
            size="mini"
            status="primary"
            content="查询"
            icon="el-icon-search"
            @click="queryButton"
          ></vxe-button>
          <vxe-button
            status="info"
            content="重置"
            @click="reset"
            size="mini"
            icon="el-icon-refresh-right"
          ></vxe-button>
          <vxe-button
            size="mini"
            icon="el-icon-upload"
            @click="exportAllDataEvent"
            >导出</vxe-button
          >
        </div>
      </template>
    </vxe-toolbar>
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display: flex">
          <div style="display: flex; align-items: center">
            <span>产品：</span>
            <el-select
              clearable
              :filter-method="getProductData"
              filterable
              style="width: 70%"
              size="mini"
              v-model="producetion"
            >
              <el-option
                v-for="item in product"
                :key="item.CITEM_ID"
                :label="item.CITEM_NO"
                :value="item.CITEM_ID"
              >
              </el-option>
            </el-select>
          </div>
          <!-- <div style="display:flex;align-items:center">
          <span>工单：</span>
          <el-select clearable
            :filter-method="getWorkOrder"
            filterable
            style="width: 70%"
            size="mini"
            v-model="list"
          >
            <el-option
              v-for="item in workOrder"
              :key="item.CSCAN_BARCODE"
              :label="item.CSCAN_BARCODE"
              :value="item.CSCAN_BARCODE"
            >
            </el-option>
          </el-select>
         </div>    -->
          <div style="display: flex; align-items: center; margin-right: 20px">
            <span>流程卡号：</span>
            <!-- <el-select clearable
            @focus="getWorkCmo('')"
            :filter-method="getWorkCmo"
            filterable
            style="width:70%"
            size="mini"
            v-model="listP"
          >
            <el-option
              v-for="item in workCmo"
              :key="item.CID"
              :label="item.CMO_LOT"
              :value="item.CMO_LOT"
            >
            </el-option>
          </el-select> -->
            <vxe-input
              v-model="listP"
              size="mini"
              placeholder="请输入流程卡号"
              clearable
            ></vxe-input>
          </div>
          <div style="display: flex; align-items: center; margin-right: 20px">
            <span>客户编号：</span>
            <vxe-input
              v-model="CUST_CODE"
              size="mini"
              placeholder="请输入客户编号"
              clearable
            ></vxe-input>
          </div>
        </div>
      </template>
    </vxe-toolbar>
    <!-- 表单 -->
    <vxe-table
      border
      ref="xTable1"
      :export-config="{}"
      :data="tableData"
      :loading="loading"
      show-footer
      :footer-method="footerMethod"
      :edit-config="{ trigger: 'click', mode: 'row' }"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      show-overflow
    >
      <vxe-column
        sortable
        field="CPROCESS_NO"
        title="工序编码"
        width="120"
        fixed="left"
      >
      </vxe-column>
      <vxe-column
        sortable
        field="CPROCESS_NAME"
        title="工序"
        width="120"
        fixed="left"
      >
      </vxe-column>
      <vxe-column
        sortable
        field="CPARENT_WC_NAME"
        title="车间"
        width="120"
        fixed="left"
      >
      </vxe-column>
      <!-- <vxe-column sortable field="CTEMPLATE_NAME" title="模板名称" width="120"></vxe-column> -->
      <vxe-column
        sortable
        field="BOARD_TYPE"
        title="板类型"
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CWC_NO"
        title="设备编码"
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CWC_NAME"
        title="设备"
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CITEM_NO"
        title="产品型号"
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CUST_CODE"
        title="客户编码"
        width="120"
      ></vxe-column>
      <!-- <vxe-column sortable field="CSCAN_BARCODE" title="工单" width="120"></vxe-column> -->
      <vxe-column
        sortable
        field="CMO_LOT"
        title="流程卡号"
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CWORK_NUMBER"
        width="120"
        title="报工数量"
        show-overflow
        :edit-render="{ autofocus: '.vxe-input--inner' }"
      >
        <template #edit="{ row }">
          <vxe-input
            v-model="row.CWORK_NUMBER"
            type="text"
            disabled
            @input="updateFooterEvent"
          ></vxe-input>
        </template>
      </vxe-column>

      <vxe-column sortable field="CUNIT" title="单位" width="100"></vxe-column>

      <vxe-column
        sortable
        field="CSTART_DISPLAY_NAME"
        width="120"
        title="开工作业员"
        show-overflow
      ></vxe-column>
      <vxe-column
        sortable
        field="CSTART_TIME"
        title="开工时间"
        show-overflow
        width="180"
      >
        <template #default="{ row }">
          <span>{{ getTime(row.CSTART_TIME) }}</span>
        </template>
      </vxe-column>

      <vxe-column
        sortable
        field="CEND_TIME"
        title="完工时间"
        show-overflow
        width="180"
      >
        <template #default="{ row }">
          <span>{{ getTime(row.CEND_TIME) }}</span>
        </template>
      </vxe-column>

      <vxe-column
        sortable
        field="CREMARK"
        width="120"
        title="备注"
        show-overflow
      ></vxe-column>
      <vxe-column
        sortable
        field="CSTATUS"
        width="120"
        title="状态"
        show-overflow
      >
        <template #default="{ row }">
          <!-- <span>{{row.CSTATUS === 0 ? '待审核' :row.CSTATUS === 1 ? '已通过' : '已驳回'}}</span> -->
          <span v-if="row.CSTATUS === 1">已通过</span>
          <span v-else-if="row.CSTATUS === 2">已驳回</span>
          <span v-else>待审核</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CCHECK_DISPLAY_NAME"
        width="120"
        title="确认人"
        show-overflow
      ></vxe-column>
      <vxe-column
        sortable
        field="CCHECK_TIME"
        title="确认时间"
        show-overflow
        width="180"
      >
        <template #default="{ row }">
          <span>{{ getTime(row.CCHECK_TIME) }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CCHECK_REMARK"
        width="120"
        title="确认描述"
        show-overflow
      ></vxe-column>
      <!-- <vxe-column sortable title="操作" show-overflow width="130" align="center" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="details(row)">项目详情</el-button>

        </template>
      </vxe-column> -->
    </vxe-table>
    <!-- 分页 -->
    <vxe-pager
      align="right"
      size="small"
      @page-change="pageChange"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :total="pageParams.totalResult"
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
    <!--详情 弹窗 -->
    <vxe-modal
      :title="`${rowObj.CITEM_NO ? rowObj.CITEM_NO : ''} --- ${
        rowObj.CMO_LOT ? rowObj.CMO_LOT : ''
      }--- ${rowObj.CPROCESS_NAME}--- ${rowObj.CWC_NAME}--- ${
        rowObj.CTEMPLATE_NAME
      }`"
      v-model="showModal"
      width="900"
    >
      <template #default>
        <vxe-table
          show-overflow
          resizable
          border
          :row-config="{ isHover: true, isCurrent: true }"
          height="400"
          :data="modalTable"
        >
          <vxe-column sortable field="CSEQ" width="80" title="排序">
          </vxe-column>
          <vxe-column sortable title="项目名称" field="CTEMPLATE_ITEM_NAME">
          </vxe-column>
          <vxe-column sortable title="录入值" field="CINPUT_VALUE">
          </vxe-column>

          <vxe-column sortable title="单位">
            <template #default="{ row }">
              <span>{{ row.CUNIT }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="标准值">
            <template #default="{ row }">
              <span>{{ row.CSTANDARD_VALUE }}</span>
            </template>
          </vxe-column>
          <vxe-column sortable title="标准值范围">
            <template #default="{ row }">
              <span
                >{{ row.CSTANDARD_MAX_VALUE }}-{{
                  row.CSTANDARD_MIN_VALUE
                }}</span
              >
            </template>
          </vxe-column>
          <vxe-column sortable title="预警值范围">
            <template #default="{ row }">
              <span>{{ row.CALARM_MAX_VALUE }}-{{ row.CALARM_MIN_VALUE }}</span>
            </template>
          </vxe-column>
        </vxe-table>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetWsLogAll,
  GetDataByWc,
  productCode,
  workOrder,
  GetWsLogItem,
  GetWsWc,
  workCmo,
  GetTemplateByWc,
  GetWsLogExport,
} from "./Api.js";
import moment from "moment";
export default {
  name: "wsLogQuery2",
  components: {},
  data() {
    return {
      producetion: "",
      loading1: false,
      showEdit: false, //编辑弹窗
      loading: false,
      timer: "", //计时器
      BOARD_TYPE: "", //模板
      templateValue: [], //模板
      editModal: false, //编辑弹窗
      framwork: "", // 工序
      device: "", //设备
      produce: "", //产品
      CUST_CODE: "", //客户
      list: "", //工单
      listP: "", //流程卡号
      dataValue: [],
      tableData1: [],
      farmOptions: [],
      eidtForm: {},
      tableData: [], // 中间表单
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }, //分页
      procedure: [], //车间
      equipment: [], //设备
      product: [], //产品
      workOrder: [], //工单
      workCmo: [], //流程卡号
      showModal: false, //弹窗
      rowObj: {},
      modalTable: [], //弹窗表格
      pickerOptions: {
        shortcuts: [
          {
            text: "早班",
            onClick(picker) {
              let timeDate = new Date();
              let Y = timeDate.getFullYear();
              let M = timeDate.getMonth() + 1;
              let D = timeDate.getDate();
              M = M < 10 ? "0" + M : M;
              D = D < 10 ? "0" + D : D;
              const start = `${Y}-${M}-${D} 08:00:00`;
              const end = `${Y}-${M}-${D} 20:00:00`;
              picker.$emit("pick", [start, end]);
            },
          },
          {
            text: "晚班",
            onClick(picker) {
              let timeDate = new Date();
              let Y = timeDate.getFullYear();
              let M = timeDate.getMonth() + 1;
              let D = timeDate.getDate();
              M = M < 10 ? "0" + M : M;
              D = D < 10 ? "0" + D : D;
              const start = `${Y}-${M}-${D} 20:00:00`;
              const end = `${Y}-${M}-${D - 0 + 1} 08:00:00`;
              picker.$emit("pick", [start, end]);
            },
          },
        ],
      },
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
    this.setTimeValue();
    this.productCode(); //产品
    this.orderQuery(); //工单
    this.cmoQuery(); //流程卡号
    this.GetWsLogAll(); //表单
    this.GetWsWc(); //车间
  },
  mounted() {},
  methods: {
    dateLeft() {
      this.changeTime(false);
    },
    dataRight() {
      this.changeTime(true);
    },
    changeTime(flag) {
      let startTime = new Date(this.dataValue[0]);
      let endTime = new Date(this.dataValue[1]);
      let startTimestamp = startTime.getTime();
      let endTimestamp = endTime.getTime();
      let time = 12 * 60 * 60 * 1000; //12小时
      console.log(this.formatTime(startTimestamp + time));
      if (flag) {
        // 后一班次
        this.dataValue = [
          this.formatTime(startTimestamp + time),
          this.formatTime(endTimestamp + time),
        ];
      } else {
        // 前一班次
        this.dataValue = [
          this.formatTime(startTimestamp - time),
          this.formatTime(endTimestamp - time),
        ];
      }
    },
    formatTime(time) {
      let date = new Date(time);
      let y = date.getFullYear();
      let m =
        date.getMonth() + 1 < 10
          ? 0 + (date.getMonth() + 1)
          : date.getMonth() + 1;
      let d = date.getDate() < 10 ? 0 + date.getDate() : date.getDate();
      let h = date.getHours() < 10 ? 0 + date.getHours() : date.getHours();
      return y + "-" + m + "-" + d + " " + h + ":00:00";
    },
    // 在值发生改变时更新表尾合计
    updateFooterEvent() {
      const $table = this.$refs.xTable1;
      $table.updateFooter();
    },
    meanNum(list, field) {
      let count = 0;
      list.forEach((item) => {
        count += Number(item[field]);
      });
      return count / list.length;
    },
    sumNum(list, field) {
      console.log(list, field);
      let count = 0;
      list.forEach((item) => {
        count += Number(item[field]);
      });
      return count;
    },
    footerMethod({ columns, data }) {
      return [
        columns.map((column, columnIndex) => {
          if (columnIndex === 0) {
            return "和值";
          }
          if (["CWORK_NUMBER"].includes(column.property)) {
            return this.sumNum(data, column.property);
          }
          return null;
        }),
      ];
    },
    //  导出

    exportAllDataEvent() {
      this.loading = true;
      let params = {
        parentWcNo: this.framwork === "" ? "0" : this.framwork, //车间 1
        templateId: this.BOARD_TYPE === "" ? "0" : this.BOARD_TYPE, // 2
        wcNo: this.device === "" ? "0" : this.device, //6
        itemNo: this.producetion === "" ? "0" : this.producetion, //3
        moNo: this.list, //4
        CUST_CODE: this.CUST_CODE, //4
        cmoLot: this.listP, //5
        startDt: this.dataValue[0], //7
        endDt: this.dataValue[1], //8
        pageIndex: 1, //9
        pageSize: this.pageParams.totalResult, //10
      };
      GetWsLogAll(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          res.data.Datas.forEach((item) => {
            if (item.CSTART_TIME === null) {
              item.CSTART_TIME = "";
            } else {
              item.CSTART_TIME = moment(item.CSTART_TIME).format(
                "YYYY-MM-DD HH:mm:ss"
              );
            }
            if (item.CEND_TIME === null) {
              item.CEND_TIME = "";
            } else {
              item.CEND_TIME = moment(item.CEND_TIME).format(
                "YYYY-MM-DD HH:mm:ss"
              );
            }
            if (item.CSTATUS === 1) {
              item.CSTATUS = "已通过";
            } else if (item.CSTATUS === 2) {
              item.CSTATUS = "已驳回";
            } else {
              item.CSTATUS = "待审核";
            }
          });
          this.$refs.xTable1.exportData({
            filename: "生产记录查询",
            type: "xlsx",
            isHeader: true,
            isFooter: true,
            data: res.data.Datas,
          });
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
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
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${M}-${D} 20:00:00`;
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
        this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 08:00:00`;
      }
    },
    // 车间
    GetWsWc() {
      let params = {
        condition: this.framwork,
        number: 100,
      };
      GetWsWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.procedure = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    reset() {
      this.framwork = "";
      this.BOARD_TYPE = "";
      this.device = ""; //设备
      this.templateValue = [];
      this.equipment = [];
      this.producetion = ""; //产品
      (this.workingTemp = ""), //模板
        (this.list = ""); //工单
      this.CUST_CODE = ""; //
      this.listP = ""; //流程卡号
      this.setTimeValue();
      this.$set(this.dataValue);
      this.GetWsLogAll();
    },
    // 模糊搜索产品编码获取数据
    productCode() {
      let params = {
        condition: "",
        number: 100,
      };
      productCode(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    // 模糊搜索获取工单数据
    orderQuery() {
      let params = {
        condition: "",
        number: 100,
      };
      workOrder(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workOrder = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    // 模糊搜索获取流程卡号数据
    cmoQuery() {
      let params = {
        condition: "",
        number: 100,
      };
      workCmo(params).then((res) => {
        console.log(res);
        if (res.code == 200 && res.data.Success) {
          this.workCmo = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    // 查询按钮
    queryButton() {
      this.loading = true;
      this.pageParams.currentPage = 1;
      this.GetWsLogAll();
    },
    // 生产记录查询
    //  parentWcNo=5823406103855109&templateId=291&itemNo=0&moNo=&cmoLot=&wcNo=0&startDt=2023-04-01+08:00:00&endDt=2023-04-20+20:00:00&pageIndex=1&pageSize=10
    GetWsLogAll() {
      let params = {
        parentWcNo: this.framwork === "" ? "0" : this.framwork, //车间 1
        templateId: this.BOARD_TYPE === "" ? "0" : this.BOARD_TYPE, // 2
        wcNo: this.device === "" ? "0" : this.device, //6
        itemNo: this.producetion === "" ? "0" : this.producetion, //3
        moNo: this.list, //4
        CUST_CODE: this.CUST_CODE, //4
        cmoLot: this.listP, //5
        startDt: this.dataValue[0], //7
        endDt: this.dataValue[1], //8
        pageIndex: this.pageParams.currentPage, //9
        pageSize: this.pageParams.pageSize, //10
      };
      console.log(this.producetion, params);

      GetWsLogAll(params).then((res) => {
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
    framworkChange() {
      this.BOARD_TYPE = "";
      this.device = "";
    },

    prodCode(val) {
      let params = {
        condition: val,
        number: 100,
      };
      GetWsWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.procedure = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    // 设备下拉框
    getDeviceDataByValue(val) {
      if (this.framwork == "") return;
      GetDataByWc({
        parentWcId: this.framwork,
        contition: val,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.equipment = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    getProductData(val) {
      productCode({
        condition: val || "",
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
          //this.produce=val
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    getWorkOrder(val) {
      workOrder({
        condition: val,
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workOrder = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    getWorkCmo(val) {
      workCmo({
        condition: val,
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workCmo = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    //  分页
    pageChange(val) {
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetWsLogAll();
    },

    filterTemplate(val) {
      if (this.framwork == "") return;
      let params = {
        parentWcId: this.framwork,
        contition: val,
      };
      GetTemplateByWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.templateValue = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 模板下拉
    GetTemplateByWc() {
      if (this.framwork.length == "0") return;
      let params = {
        parentWcId: this.framwork,
        contition: "",
      };
      GetTemplateByWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.templateValue = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 设备下拉框
    GetDataByWc() {
      if (this.framwork.length === 0) return;
      let params = {
        parentWcId: this.framwork,
        contition: this.device,
      };
      GetDataByWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.equipment = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    // 项目详情
    details(row) {
      this.rowObj = Object.assign({}, row);
      this.showModal = true;
      GetWsLogItem({ wsId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.modalTable = res.data.Datas;
          const red = this.modalTable.map((item) => {
            return item.CRESULT;
          });
          console.log(red);
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
  },
};
</script>
<style lang="scss">
.wsLogQuery2 {
  padding: 5px 10px 0px 10px;
  background: #fff;
  // height: calc(100vh - 119px);
  .vxe-table--body-wrapper {
    height: calc(100vh - 355px);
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
  .el-form-item__error {
    top: 80%;
  }
  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }
}
</style>
