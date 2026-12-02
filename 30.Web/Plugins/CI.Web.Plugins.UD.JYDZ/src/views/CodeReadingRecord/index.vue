<template>
  <div class="CodeReadingRecord">
    <vxe-form :data="formData" title-align="right" title-colon>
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

      <vxe-form-item title="读码器" field="PrinterNo" :item-render="{}">
        <template #default="{ data }">
          <el-select
            v-model="data.PrinterNo"
            size="mini"
            clearable
            filterable
            placeholder="请选择读码器"
          >
            <el-option
              v-for="item in machineOptions"
              :key="item.CREADER_NO"
              :label="item.CREADER_NAME"
              :value="item.CREADER_NO"
            >
            </el-option>
          </el-select>
        </template>
      </vxe-form-item>
      <vxe-form-item title="客户编号" field="CustCode" :item-render="{}">
        <template #default="{ data }">
          <vxe-input
            v-model="data.CustCode"
            size="mini"
            placeholder="请输入客户编号"
            clearable
          ></vxe-input>
        </template>
      </vxe-form-item>

      <vxe-form-item title="关键字" field="SearchKey" :item-render="{}">
        <template #default="{ data }">
          <vxe-input
            v-model="data.SearchKey"
            size="mini"
            placeholder="请输入工单/型号/pnl码"
            clearable
          ></vxe-input>
        </template>
      </vxe-form-item>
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
      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button
            size="mini"
            icon="el-icon-upload"
            @click="exportAllDataEvent"
            >导出</vxe-button
          >
        </template>
      </vxe-form-item>
    </vxe-form>
    <div style="display: flex">
      <div style="width: 70%; flex: 1">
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
          <vxe-column type="seq" title="序号" width="80"></vxe-column>
          <vxe-column field="CDATETIME_CREATED" min-width="150" title="时间">
          </vxe-column>
          <vxe-column
            field="CCONTENT"
            min-width="100"
            title="pnl码"
          ></vxe-column>
          <vxe-column
            field="CUST_CODE"
            min-width="100"
            title="客户编号"
          ></vxe-column>
          <vxe-column field="CORDER_NO" width="150" title="工单"> </vxe-column>
          <vxe-column field="CITEM_NO1" min-width="150" title="产品型号">
            <template #default="{ row }">
              {{ row.CITEM_NO + "" + row.CITEM_VERSION }}
            </template>
          </vxe-column>
          <vxe-column
            field="CMACHINE_NAME"
            min-width="150"
            title="读码器"
          ></vxe-column>
        </vxe-table>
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
      </div>
      <div
        style="
          width: calc(30% - 15px);
          margin-left: 15px;
          border: 1px solid #e8eaec;
        "
        v-if="show"
      >
        <vxe-table
          ref="xTable1"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          :data="tableData1"
          height="250"
        >
          <!-- <vxe-column type="seq" title="序号" width="80"></vxe-column> -->
          <vxe-column field="label" min-width="100" title=""> </vxe-column>
          <vxe-column field="value" min-width="100" title=""></vxe-column>
        </vxe-table>
        <div id="main" style="width: 100%; height: 400px"></div>
      </div>
    </div>
  </div>
</template>
<script>
import {
  GetAllCodeReaders,
  SearchReadCodeList,
  GetPnlCodeDetail,
  StatReaderReadRate,
} from "./Api";
export default {
  name: "CodeReadingRecord",
  components: {},
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      show: false,
      formData: {
        ShiftNo: "", // 班别：A、B
        CodeType: "03", //pnl码类型：01：内层 02：开料 03：内转外
        PrinterNo: "", //打码机编号
        TransferMode: 0, //1：补码 4：转码 0:全部（整型）
        CustCode: "", //客户编号
        SearchKey: "", //查询关键字
      },

      classOptions: [
        { value: "A", label: "A" },
        { value: "B", label: "B" },
      ],
      machineOptions: [],
      typeOptions: [
        { value: "01", label: "内层" },
        { value: "02", label: "开料" },
        { value: "03", label: "内转外" },
      ],
      transcodingOptions: [
        { value: 0, label: "全部" },
        { value: 1, label: "补码" },
        { value: 4, label: "转码" },
      ],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      rowObj: {},
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      // this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [this.getTime(new Date()), this.getTime(new Date())];
    this.GetAllCodeReaders();
    this.SearchReadCodeList();
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
    edit(row) {
      this.title = "查看详情";
      let params = {
        id: row.CID,
        printType: row.CPRINT_TYPE,
      };
      GetPnlCodeDetail(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.particularsData = res.data.Datas;
          this.tableData1 = res.data.Datas.CodeReadList; //表格数据
          this.showEdit = true;
        } else {
          this.$message.error(res.msg);
        }
      });
      // this.form = JSON.parse(JSON.stringify(row))
      // this.showEdit = true;
    },
    exportAllDataEvent() {
      const params = {
        ...this.formData,
        SDate: this.dataValue[0],
        EDate: this.dataValue[1],
        PageIndex: 1,
        PageSize: this.pageParams.totalResult,
      };
      SearchReadCodeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.CodeList.length) {
            this.$refs.xTable.exportData({
              filename: "读码报表",
              type: "xlsx",
              isHeader: true,
              isFooter: true,
              data: res.data.Datas.CodeList.map((item) => {
                if (item.CITEM_NO != null) {
                  item.CITEM_NO1 = item.CITEM_NO + item.CITEM_VERSION;
                }
                return item;
              }),
              columnFilterMethod: (row) => {
                if (row.$columnIndex == 0) {
                  return false;
                }
                return true;
              },
            });
          } else {
            this.$message.error("暂无数据导出");
          }
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    cancel() {
      this.tableData1 = [];
      this.particularsData = {};
      this.showEdit = false;
    },
    GetAllCodeReaders() {
      GetAllCodeReaders().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.machineOptions = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    pageChange() {
      this.SearchReadCodeList();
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
    SearchReadCodeList() {
      const params = {
        ...this.formData,
        SDate: this.dataValue[0],
        EDate: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      SearchReadCodeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas.CodeList;
          this.rowObj = res.data.Datas;
          this.show = res.data.Datas.ShowBar;
          this.tableData1 = [
            { label: "读码成功", value: res.data.Datas.OKQty },
            { label: "读码失败", value: res.data.Datas.NGQty },
            { label: "总读码次数", value: res.data.Datas.TotalQty },
            { label: "读码率", value: res.data.Datas.OKRate },
          ];
          this.$nextTick(() => {
            this.initChart(res.data.Datas.OKQty, res.data.Datas.NGQty);
          });
          // this.initChart(res.data.Datas.OKQty,res.data.Datas.NGQty)
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
      // StatReaderReadRate(params).then(res => {
      //   if (res.code == 200 && res.data.Success) {
      //     // this.show=res.data.Datas.ShowBar
      //     this.$nextTick(() => {
      //         this.initChart(res.data.Datas.OKQty,res.data.Datas.NGQty)
      //     })
      //   } else {
      //     this.$message.error(res.data.Content);
      //   }

      // })
    },
    initChart(OKQty, NGQty) {
      let chartDom = document.getElementById("main");
      let myChart = this.$echarts.init(chartDom);
      // let myChart = echarts.init(chartDom);
      let option;
      option = {
        title: {
          text: "读码率",
          left: "center",
          top: "6%",
        },
        tooltip: {
          trigger: "item",
        },
        legend: {
          // orient: 'vertical',
          left: "center",
          top: "12%",
          // data: ['转码', '补码']
        },
        series: [
          {
            name: "读码率",
            type: "pie",
            radius: "50%",
            data: [
              { value: OKQty, name: "读码成功率" },
              { value: NGQty, name: "读码失败率" },
            ],
            label: {
              show: true,
              position: "inside", // 设置label显示在饼图内部
              formatter: function (params) {
                if (OKQty + NGQty) {
                  var percent =
                    ((params.value / (OKQty + NGQty)) * 100).toFixed(2) + "%";
                  return params.name + "\n" + percent;
                } else {
                  return params.name + "\n" + "0%";
                }
              },
            },
            labelLine: {
              show: false, // 隐藏label连接线
            },
            tooltip: {
              trigger: "item",
              formatter: function (params) {
                if (OKQty + NGQty) {
                  var percent =
                    ((params.value / (OKQty + NGQty)) * 100).toFixed(2) + "%";
                  return params.name + "\n" + percent;
                } else {
                  return params.name + "\n" + "0%";
                }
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
      this.SearchReadCodeList();
    },
    //重置
    reset() {
      this.loading = true;
      this.SearchReadCodeList();
    },
  },
};
</script>
<style lang="scss" scoped>
.CodeReadingRecord {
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
    height: calc(100vh - 330px);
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
