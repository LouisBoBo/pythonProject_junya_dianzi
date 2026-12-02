<template>
  <div class="FQAReport">
    <vxe-form :data="formData" title-align="right" title-colon>
      <vxe-form-item title="类型" field="CustCode" :item-render="{}">
        <template #default="{ data }">
          <el-radio-group v-model="type">
            <el-radio label="Day">日报</el-radio>
            <el-radio label="Week">周报</el-radio>
            <el-radio label="Month">月报</el-radio>
          </el-radio-group>
        </template>
      </vxe-form-item>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-date-picker
            style="width: 220px"
            size="mini"
            v-model="dataValue"
            value-format="yyyy-MM-dd"
            type="daterange"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            :clearable="false"
            align="right"
          >
          </el-date-picker>
        </template>
      </vxe-form-item>
      <vxe-form-item title="模版" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-select
            filterable
            style="width: 150px"
            clearable
            v-model="templateId"
            size="mini"
          >
            <el-option
              v-for="item in formworkOption"
              :key="item.CTEMPLATE_ID"
              :label="item.CTEMPLATE_NAME"
              :value="item.CTEMPLATE_ID"
            >
            </el-option>
          </el-select>
        </template>
      </vxe-form-item>
      <vxe-form-item title="班次" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-select
            filterable
            style="width: 90px"
            clearable
            v-model="CSHIFT"
            size="mini"
          >
            <el-option label="白班" value="白班"></el-option>
            <el-option label="晚班" value="晚班"></el-option>
          </el-select>
        </template> </vxe-form-item
      >>
      <!-- 表面处理 -->
      <vxe-form-item title="表面处理" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-select
            filterable
            style="width: 90px"
            clearable
            v-model="surfaceTreatment"
            size="mini"
          >
            <el-option
              v-for="item in surfaceTreatmentOption"
              :key="item"
              :label="item"
              :value="item"
            >
            </el-option>
          </el-select>
        </template> </vxe-form-item
      >>

      <!-- 板型 -->
      <vxe-form-item title="板型" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-select
            filterable
            style="width: 100px"
            clearable
            v-model="model"
            size="mini"
          >
            <el-option
              v-for="item in modelOption"
              :key="item"
              :label="item"
              :value="item"
            >
            </el-option>
          </el-select>
        </template> </vxe-form-item
      >>
      <!-- 检验类型 -->
      <vxe-form-item title="检验类型" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-select
            filterable
            style="width: 90px"
            clearable
            v-model="checkType"
            size="mini"
          >
            <el-option
              v-for="item in checkTypeOption"
              :key="item"
              :label="item"
              :value="item"
            >
            </el-option>
          </el-select>
        </template> </vxe-form-item
      >>

      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button
            status="primary"
            size="mini"
            icon="el-icon-search"
            @click="onSubmit"
            >查询</vxe-button
          >
        </template>
      </vxe-form-item>
    </vxe-form>
    <div style="display: flex">
      <div style="width: 50%; flex: 1">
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
        >
          <vxe-column
            type="seq"
            title="序号"
            width="60"
            fixed="left"
          ></vxe-column>
          <vxe-column
            field="CTEMPLATE_NAME"
            fixed="left"
            min-width="150"
            title="模版"
          >
            <template #default="{ row }">
              <el-button type="text" size="mini" @click="rowClick(row)">{{
                row.CTEMPLATE_NAME
              }}</el-button>
            </template>
          </vxe-column>
          <template>
            <vxe-column
              v-for="(item, index) in columnData"
              :key="item.field"
              :field="item.field"
              min-width="80"
              :title="item.title"
            >
              <template #default="{ row }">
                <!-- 传递行数据 row 和列信息 item -->
                <el-button
                  type="text"
                  size="mini"
                  @click="handleClick(row, item)"
                >
                  {{ row[item.field] }}%
                </el-button>
              </template>
            </vxe-column>
          </template>
        </vxe-table>
      </div>
      <div
        style="
          width: calc(50% - 15px);
          margin-left: 15px;
          border: 1px solid #e8eaec;
        "
      >
        <div id="main" style="width: 100%; height: 100%"></div>
      </div>
    </div>
    <!-- 批退率详情弹窗 -->
    <vxe-modal
      v-model="showEdit"
      v-if="showEdit"
      width="1250"
      @close="cancel('form')"
      :title="templateName"
    >
      <template #default>
        <!-- 检验结果 -->
        <div style="display: flex; align-items: center; margin-bottom: 10px">
          <span>检验结果：</span>
          <el-select
            v-model="valueJG"
            style="width: 120px"
            filterable
            clearable
            placeholder="检验结果"
            size="mini"
            @change="handleClick()"
          >
            <el-option label="合格" value="1"> </el-option>
            <el-option label="不合格" value="0"> </el-option>
          </el-select>
        </div>
        <vxe-table border ref="xTable1" show-overflow :data="datas1" resizable>
          <vxe-column
            align="center"
            field="seq"
            type="seq"
            title="序号"
            width="50"
            fixed="left"
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CRESULT"
            title="检验结果"
            show-overflow
            width="100"
          >
            <template #default="{ row }">
              <span v-if="row.CRESULT == 1">合格</span>
              <span v-else style="color: red">不合格</span>
            </template>
          </vxe-column>
          <vxe-column
            align="center"
            sortable
            field="DEFECT_AND_QUANTITY"
            title="缺陷名称及数量"
            width="140"
            show-overflow
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            field="JUDGE"
            title="返检判定"
            width="100"
            show-overflow
          >
            <template #default="{ row }">
              <span v-if="row.JUDGE == 'ACC'" style="color: green">已返OK</span>
              <span v-if="row.JUDGE == 'REJ'" style="color: red"
                >已返不合格</span
              >
              <span v-if="row.JUDGE == '/'">/</span>
            </template>
          </vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CINSPECT_TIME"
            title="检验时间"
            show-overflow
            width="150"
          >
            <template #default="{ row }">
              <span>{{ getTime(row.CINSPECT_TIME) }}</span>
            </template>
          </vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CITEM_NO"
            title="产品型号"
            width="100"
            show-overflow
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CTEMPLATE_NAME"
            title="模板名称"
            width="180"
            show-overflow
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CSCAN_BARCODE"
            title="工单"
            width="150"
            show-overflow
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CUSTOMER_CODE"
            title="客户代码"
            width="100"
            show-overflow
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CSHIFT"
            title="班次"
            width="70"
            show-overflow
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CDISPLAY_NAME"
            title="检验人"
            width="90"
            show-overflow
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CSTATUS"
            title="审核状态"
            show-overflow
            width="100"
          >
            <template #default="{ row }">
              <span v-if="row.CSTATUS == 0">待检验</span>
              <span v-else-if="row.CSTATUS == 1">待审核</span>
              <span v-else-if="row.CSTATUS == 2">审核通过</span>
              <span v-else-if="row.CSTATUS == 3" style="color: red"
                >审核不通过</span
              >
              <span v-else-if="row.CSTATUS == 4">物理实验室待审核</span>
            </template>
          </vxe-column>
          <vxe-column
            align="center"
            sortable
            field="CREMARK"
            title="备注"
            width="120"
            show-overflow
          ></vxe-column>
          <vxe-column
            align="center"
            sortable
            title="操作"
            show-overflow
            width="60"
            fixed="right"
          >
            <template #default="{ row }">
              <el-button type="text" @click="edit(row)">详情</el-button>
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
          :page-sizes="pageParams.pageSizes"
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
        <span
          >不合格记录：{{ countNG }}条,总记录：{{
            pageParams.totalResult
          }}条</span
        >
      </template>
    </vxe-modal>
    <!-- 项目详情弹窗 -->
    <vxe-modal
      v-model="showEdit1"
      v-if="showEdit1"
      width="1100"
      :title="row.CTEMPLATE_NAME"
    >
      <template #default>
        <vxe-table
          ref="xTable2"
          border
          align="center"
          height="600"
          show-overflow
          keep-source
          :column-config="{ resizable: true }"
          :row-config="{ isHover: true }"
          :data="tableData1"
        >
          <vxe-column
            sortable
            align="left"
            width="70"
            field="CSEQ"
            title="排序"
            fixed="left"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CCOLOR }">{{ row.CSEQ }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="33%"
            field="CTEMPLATE_ITEM_NAME"
            title="项目名称"
            fixed="left"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CCOLOR }">{{
                row.CTEMPLATE_ITEM_NAME
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="60%"
            field="CINPUT_VALUE"
            title="录入值"
          >
            <template #default="{ row }">
              <div
                v-if="Array.isArray(row.CINPUT_VALUE)"
                :style="{
                  display: 'flex',
                  flexWrap: 'wrap',
                  color: row.CCOLOR,
                }"
              >
                <el-input
                  :disabled="true"
                  style="width: 16%"
                  v-for="(item, index) in row.CINPUT_VALUE"
                  :value="item"
                  :key="index"
                />
              </div>
              <span v-else :style="{ color: row.CCOLOR }">{{
                row.CINPUT_VALUE
              }}</span>
            </template>
          </vxe-column>
        </vxe-table>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetRepairDetails_Day,
  GetRepairDetails_Week,
  GetRepairDetails_Month,
  GetIpqcTemp,
  GetRecordDetails,
  GetInspectItem,
} from "./Api";
import moment from "moment";
export default {
  name: "FQAReport",
  components: {},
  data() {
    return {
      countNG: 0, //不合格记录计数
      condition: "",
      type: "Day",
      loading: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      columnData: [], //表格数据
      dataValue: [],
      dataValue1: [],
      row: {},
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      showEdit1: false,
      show: true,
      CTEMPLATE_NAME: "", //模版名称
      columnItem: null,
      pageParams: {
        currentPage: 1,
        pageSize: 500,
        totalResult: 0,
        pageSizes: [50, 100, 500, 1000],
      },

      formData: {},
      rowObj: {},
      CSHIFT: "",
      templateId: "",
      formworkOption: [],
      model: "",
      modelOption: [
        "汽车板",
        "非汽车板",
        "样板",
        "修理板",
        "叉板",
        "394",
        "396",
      ],
      checkType: "",
      checkTypeOption: ["机检", "人工检", "首板", "批量板"],
      surfaceTreatment: "",
      surfaceTreatmentOption: [
        "沉金板",
        "OSP板",
        "沉锡板",
        "喷锡板",
        "样板",
        "返工板",
      ],
      datas1: null,
      templateName: "",
      valueJG: "",
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      // this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [
      moment().subtract(7, "days").format("YYYY-MM-DD"),
      moment().format("YYYY-MM-DD"),
    ];
    //获取当前年月
    this.dataValue1 = [
      moment().subtract(6, "months").format("YYYY-MM"),
      moment().format("YYYY-MM"),
    ];
    // this.GetAllCodeReaders()
    this.GetRepairDetails_Day();
    this.GetIpqcTemp();
  },
  mounted() {},
  methods: {
    //分页
    pageChange(val) {
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.handleClick();
    },
    handleClick(row, columnItem) {
      if (row != null) {
        console.log("row", row);
        this.templateName = row.CTEMPLATE_NAME;
        this.columnItem = columnItem.title;
      }
      let params = {
        classes: this.type,
        time: this.columnItem,
        templateName: this.templateName,
        CSHIFT: this.CSHIFT,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        model: this.model,
        checkType: this.checkType,
        surfaceTreatment: this.surfaceTreatment,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        CRESULT: this.valueJG,
      };
      GetRecordDetails(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // console.log(res);
          this.datas1 = res.data.Datas.datas;
          const countNG = this.datas1.filter(
            (item) => item.CRESULT !== 1
          ).length;
          this.countNG = countNG;
          console.log("countNG", countNG);
          this.pageParams.totalResult = res.data.TotalRows;
          if (this.datas1 != null) {
            this.showEdit = true;
          }
          console.log("this.showEdit", this.showEdit);
          // console.log('this.datas1', this.datas1);
        } else {
          this.$message.error("获取数据失败");
        }
      });
    },
    //FQA模板
    GetIpqcTemp() {
      let params = {
        condition: this.formwork,
        number: 100,
      };
      GetIpqcTemp(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log(res);
          this.formworkOption = res.data.Datas;
        } else {
          this.$message.error("获取数据失败");
        }
      });
    },
    edit(row) {
      this.row = row;
      this.showEdit1 = true;
      this.title = "查看详情";
      GetInspectItem({ inspectId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log(res);
          if (res.data.Datas?.length > 0) {
            res.data.Datas.map((item) => {
              if (item.CINPUT_VALUE?.includes(";")) {
                item.CINPUT_VALUE = item.CINPUT_VALUE.split(";");
              }
              return item;
            });
          }
          this.tableData1 = res.data.Datas;
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
          this.tableData1 = [];
          this.loading = false;
        }
      });
    },
    cancel() {
      this.tableData1 = [];
      this.particularsData = {};
      this.showEdit = false;
      this.loading = false;
      this.valueJG = null;
      this.pageParams.currentPage = 1;
      this.pageParams.pageSize = 500;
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
      let FormattedDateTime = Y + "-" + M + "-" + D;
      return FormattedDateTime;
    },
    GetRepairDetails_Day() {
      const params = {
        templateId: this.templateId,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        CSHIFT: this.CSHIFT,
        classes: this.type,
        CSHIFT: this.CSHIFT,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        model: this.model,
        checkType: this.checkType,
        surfaceTreatment: this.surfaceTreatment,
      };
      this.columnData = [];
      GetRepairDetails_Day(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if (res.data.Datas.length) {
            Object.keys(res.data.Datas[0]).forEach((item) => {
              if (item != "CTEMPLATE_NAME" && item != "REPAIR_TYPE") {
                this.columnData.push({
                  field: item,
                  title: moment(item, "YYYY-MM-DD").format("MM-DD"),
                });
              }
            });
          } else {
            this.columnData = [];
          }

          if (res.data.Datas.length) {
            let xData = [];
            let Ydata = [];
            let legData = res.data.Datas[0].CTEMPLATE_NAME;
            let REPAIR_TYPE = res.data.Datas[0].REPAIR_TYPE;
            Object.keys(res.data.Datas[0]).forEach((item) => {
              if (item != "CTEMPLATE_NAME" && item != "REPAIR_TYPE") {
                xData.push(item);
                Ydata.push(res.data.Datas[0][item]);
              }
            });
            this.initChart(xData, Ydata, legData, REPAIR_TYPE);
          }
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    GetRepairDetails_Week() {
      const params = {
        templateId: this.templateId,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        CSHIFT: this.CSHIFT,
        classes: this.type,
        CSHIFT: this.CSHIFT,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        model: this.model,
        checkType: this.checkType,
        surfaceTreatment: this.surfaceTreatment,
      };
      this.columnData = [];
      GetRepairDetails_Week(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if (res.data.Datas.length) {
            Object.keys(res.data.Datas[0]).forEach((item) => {
              if (item != "CTEMPLATE_NAME" && item != "REPAIR_TYPE") {
                this.columnData.push({
                  field: item,
                  title: item,
                });
              }
            });
          } else {
            this.columnData = [];
          }

          if (res.data.Datas.length) {
            let xData = [];
            let Ydata = [];
            let legData = res.data.Datas[0].CTEMPLATE_NAME || "";
            let REPAIR_TYPE = res.data.Datas[0].REPAIR_TYPE || "";
            Object.keys(res.data.Datas[0]).forEach((item) => {
              if (item != "CTEMPLATE_NAME" && item != "REPAIR_TYPE") {
                xData.push(item);
                Ydata.push(res.data.Datas[0][item]);
              }
            });
            this.initChart(xData, Ydata, legData, REPAIR_TYPE);
          }
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    GetRepairDetails_Month() {
      const params = {
        templateId: this.templateId,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        CSHIFT: this.CSHIFT,
        classes: this.type,
        CSHIFT: this.CSHIFT,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        model: this.model,
        checkType: this.checkType,
        surfaceTreatment: this.surfaceTreatment,
      };
      this.columnData = [];
      GetRepairDetails_Month(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if (res.data.Datas.length) {
            Object.keys(res.data.Datas[0]).forEach((item) => {
              if (item != "CTEMPLATE_NAME" && item != "REPAIR_TYPE") {
                this.columnData.push({
                  field: item,
                  title: item,
                });
              }
            });
          } else {
            this.columnData = [];
          }

          if (res.data.Datas.length) {
            let xData = [];
            let Ydata = [];
            let legData = res.data.Datas[0].CTEMPLATE_NAME || "";
            let REPAIR_TYPE = res.data.Datas[0].REPAIR_TYPE || "";
            Object.keys(res.data.Datas[0]).forEach((item) => {
              if (item != "CTEMPLATE_NAME" && item != "REPAIR_TYPE") {
                xData.push(item);
                Ydata.push(res.data.Datas[0][item]);
              }
            });
            this.initChart(xData, Ydata, legData, REPAIR_TYPE);
          }
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    rowClick(row) {
      console.log(row);
      let xData = [];
      let Ydata = [];
      let legData = row.CTEMPLATE_NAME;
      Object.keys(row).forEach((item) => {
        if (item != "CTEMPLATE_NAME" && item != "_X_ROW_KEY") {
          xData.push(item);
          Ydata.push(row[item]);
        }
      });
      // console.log('666666', xData, Ydata, legData);
      this.initChart(xData, Ydata, legData);
    },
    initChart(xdata, Ydata, legData) {
      let chartDom = document.getElementById("main");
      let myChart = this.$echarts.init(chartDom); //打包
      //   let myChart = echarts.init(chartDom); //调试
      let option;
      option = {
        title: {
          text: legData + "批退率统计图表",
          left: "center",
          top: "6%",
        },
        legend: {
          data: [legData, legData + "趋势线"], // 添加图例
          top: "10%",
        },
        grid: {
          left: "3%",
          right: "4%",
          bottom: "3%",
          top: "20%",
          containLabel: true,
        },
        tooltip: {
          trigger: "item",
        },
        xAxis: {
          type: "category",
          data: xdata,
          axisLabel: {
            rotate: 45, // 标签倾斜45度
            // 通过interval设置为0来强制显示所有标签
            interval: 0,
            // 使用回调函数来逐字符分割标签
            // formatter: function (value) {
            //     return value.split("").join("\n");
            // },
            textStyle: {
              fontSize: 16, // 设置字体大小
            },
          },
        },
        yAxis: {
          type: "value",
          interval: 10, // 设置y轴的刻度间隔为1
        },
        series: [
          {
            name: legData,
            type: "bar",
            data: Ydata,
            label: {
              show: true, // 显示标签
              // position: "top", // 标签位置设置在柱子上方
              position: "insideTop", // 标签显示在柱子内部
              formatter: function (params) {
                return params.value + "%"; // 返回数值
              },
            },
            emphasis: {
              itemStyle: {
                shadowBlur: 10,
                shadowOffsetX: 0,
                shadowColor: "rgba(0, 0, 0, 0.5)",
              },
            },
          },
          // 折线图
          {
            name: legData + "趋势线",
            type: "line",
            data: Ydata,
            label: {
              show: true,
              position: "top",
              formatter: "{c}%", // 折线标签加%
            },
            itemStyle: {
              color: "#ee6666", // 折线颜色
              type: "dashed", // 虚线折线
            },
            lineStyle: {
              width: 2,
            },
            symbol: "circle", // 数据点形状
            symbolSize: 8,
          },
        ],
      };
      option && myChart.setOption(option);
    },
    getCUstomer() {
      GetCustomerAlDatas().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },

    onSubmit() {
      this.loading = true;
      if (this.type == "Day") {
        this.GetRepairDetails_Day();
      } else if (this.type == "Week") {
        this.GetRepairDetails_Week();
      } else if (this.type == "Month") {
        this.GetRepairDetails_Month();
      }
    },
    //重置
    reset() {
      this.loading = true;
      this.GetRepairDetails_Day();
    },
    sumNum(list, field) {
      let count = 0;
      list.forEach((item) => {
        count += Number(item[field]);
      });
      return count;
    },
  },
};
</script>
<style lang="scss" scoped>
.FQAReport {
  .el-form-item__error {
    top: 55%;
  }

  .formItem {
    font-size: 16px;
    font-weight: bold;
    color: #000;
  }

  .tree_left {
    height: 300px;
    width: 400px;
    overflow-y: auto;
  }

  .tree_right {
    height: 400px;
    width: 300px;
    overflow-y: auto;
  }

  padding: 5px 10px 10px 10px;
  background: #fff;

  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 290px);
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

/* 自定义底部单元格样式 */
.custom-footer-cell {
  font-weight: bold;
  background-color: #f5f7fa;
  color: #606266;
}
</style>
