<template>
  <div class="RepairStatistics">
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

      <!-- <vxe-form-item title="读码器"  field="PrinterNo" :item-render="{}">
            <template #default="{ data }">
              <el-select v-model="data.PrinterNo" size='mini' clearable filterable placeholder="请选择读码器">
                <el-option v-for="item in machineOptions" :key="item.CREADER_NO" :label="item.CREADER_NAME"
                  :value="item.CREADER_NO">
                </el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="客户编号" field="CustCode" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="data.CustCode" size='mini' placeholder="请输入客户编号" clearable></vxe-input>
            </template>
          </vxe-form-item>
   
          <vxe-form-item title="关键字" field="SearchKey" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="data.SearchKey" size='mini' placeholder="请输入工单/型号/pnl码" clearable></vxe-input>
            </template>
          </vxe-form-item> -->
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
      <!-- <vxe-form-item :item-render="{}" >
            <template #default="{ data }">
              <vxe-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
            </template>
          </vxe-form-item> -->
    </vxe-form>
    <div style="display: flex">
      <div style="width: 40%; flex: 1">
        <vxe-table
          ref="xTable"
          border
          align="center"
          show-overflow
          keep-source
          show-footer
          :footer-method="footerMethod"
          :loading="loading"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          :data="tableData"
        >
          <vxe-column type="seq" title="序号" width="60"></vxe-column>
          <vxe-column field="CSTATION_NAME" min-width="120" title="车间">
          </vxe-column>
          <vxe-column
            field="设备设施"
            min-width="90"
            title="设备设施"
          ></vxe-column>
          <vxe-column
            field="厂房设施"
            min-width="90"
            title="厂房设施"
          ></vxe-column>
          <vxe-column field="数量" width="80" title="数量"> </vxe-column>
          <!-- <vxe-column field="CITEM_VERSION" min-width="150" title="产品型号">
            <template #default="{ row }">
              {{ row.CITEM_NO+''+row.CITEM_VERSION }}
            </template>
          </vxe-column>
          <vxe-column field="CMACHINE_NAME" min-width="150" title="读码器"></vxe-column> -->
        </vxe-table>
        <!-- <vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
          :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="[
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
      <div
        style="
          width: calc(60% - 15px);
          margin-left: 15px;
          border: 1px solid #e8eaec;
        "
      >
        <div id="main" style="width: 100%; height: 100%"></div>
      </div>
    </div>
  </div>
</template>
<script>
import {
  GetAllCodeReaders,
  GetRepairCount,
  GetPnlCodeDetail,
  StatReaderReadRate,
} from "./Api";
export default {
  name: "RepairStatistics",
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
      show: true,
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
    // this.GetAllCodeReaders()
    this.GetRepairCount();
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
    // exportAllDataEvent() {
    //   const params = {
    //     ...this.formData,
    //     "SDate": this.dataValue[0],
    //     "EDate": this.dataValue[1],
    //     PageIndex: 1,
    //     PageSize: this.pageParams.totalResult
    //   };
    //   GetRepairCount(params).then((res) => {
    //     if (res.code == 200 && res.data.Success) {
    //       if (res.data.Datas.CodeList.length) {
    //         this.$refs.xTable.exportData({
    //           filename: '读码报表',
    //           type: 'xlsx',
    //           isHeader: true,
    //           isFooter: true,
    //           data: res.data.Datas.CodeList,
    //           columnFilterMethod: (row,) => {
    //             if (row.$columnIndex == 0 ) {
    //               return false
    //             }
    //             return true
    //           }
    //         })
    //       } else {
    //         this.$message.error('暂无数据导出')
    //       }

    //     } else {
    //       this.$message.error(res.data.Content);
    //     }
    //     this.loading = false;
    //   });
    // },
    cancel() {
      this.tableData1 = [];
      this.particularsData = {};
      this.showEdit = false;
    },
    footerMethod({ columns, data }) {
        return [
            columns.map((column, columnIndex) => {
                if (columnIndex === 0) {
                    return '和值'
                }
                if (!['CSTATION_NAME',].includes(column.property)) {
                    return this.sumNum(data, column.property)
                }
                return null
            })
        ]
    },
    sumNum(list, field) {
        let count = 0
        list.forEach(item => {
            count += Number(item[field])
        })
        return count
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
      this.GetRepairCount();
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
    GetRepairCount() {
      const params = {
        // ...this.formData,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        // pageIndex: this.pageParams.currentPage,
        // pageSize: this.pageParams.pageSize,
      };
      GetRepairCount(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.rowObj = res.data.Datas;
          // this.show=res.data.Datas.ShowBar
          // this.tableData1=[
          //   {label:'读码成功',value:res.data.Datas.OKQty},
          //   {label:'读码失败',value:res.data.Datas.NGQty},
          //   {label:'总读码次数',value:res.data.Datas.TotalQty},
          //   {label:'读码率',value:res.data.Datas.OKRate},
          // ]
          // this.$nextTick(() => {
          //     this.initChart(res.data.Datas.OKQty,res.data.Datas.NGQty)
          // })
          let workshop = [];
          let SBdata = [];
          let CFdata = [];
          res.data.Datas.forEach((item) => {
            workshop.push(item.CSTATION_NAME);
            SBdata.push(item.设备设施);
            CFdata.push(item.厂房设施);
          });
          this.initChart(workshop, SBdata, CFdata);
          // this.pageParams.totalResult = res.data.TotalRows;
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
    initChart(xdata, SBdata, CFdata) {
      let chartDom = document.getElementById("main");
      let myChart = this.$echarts.init(chartDom);
      // let myChart = echarts.init(chartDom);
      let option;
      option = {
        title: {
          text: "设备维修统计",
          left: "center",
          top: "6%",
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
        legend: {
          left: "center",
          top: "12%",
          data: ["设备设施", "厂房设施"],
        },
        xAxis: {
          type: "category",
          data: xdata,
          axisLabel: {
            // 通过interval设置为0来强制显示所有标签
            interval: 0,
            // 使用回调函数来逐字符分割标签
            formatter: function (value) {
              return value.split("").join("\n");
            },
          },
        },
        yAxis: {
          type: "value",
          interval: 10, // 设置y轴的刻度间隔为1
        },
        series: [
          {
            name: "设备设施",
            type: "bar",
            data: SBdata,
            label: {
              show: true, // 显示标签
              position: "top", // 标签位置设置在柱子上方
              formatter: function (params) {
                return params.value; // 返回数值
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
          {
            name: "厂房设施",
            type: "bar",
            data: CFdata,
            label: {
              show: true, // 显示标签
              position: "top", // 标签位置设置在柱子上方
              formatter: function (params) {
                return params.value; // 返回数值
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
      this.GetRepairCount();
    },
    //重置
    reset() {
      this.loading = true;
      this.GetRepairCount();
    },
  },
};
</script>
<style lang="scss" scoped>
.RepairStatistics {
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
</style>
