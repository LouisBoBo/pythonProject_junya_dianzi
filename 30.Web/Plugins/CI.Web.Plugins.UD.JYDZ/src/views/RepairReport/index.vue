<template>
  <div class="RepairReport">
    <vxe-form :data="formData" title-align="right" title-colon>
      <vxe-form-item title="类型" field="CustCode" :item-render="{}">
            <template #default="{ data }">
              <el-radio-group v-model="type">
                <el-radio label="Day">日报</el-radio>
                <el-radio label="Month">月报</el-radio>
              </el-radio-group>
            </template>
          </vxe-form-item>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-date-picker
            style="width: 220px"
            size="mini"
            v-if="type == 'Day'"
            v-model="dataValue"
            value-format="yyyy-MM-dd"
            type="daterange"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            :clearable="false"
            align="right"
          >
          </el-date-picker>
          <el-date-picker
            value-format="yyyy-MM"
            v-if="type == 'Month'"
            size="mini"
            :clearable="false"
            style="width: 220px"
            v-model="dataValue1"
            type="monthrange"
            range-separator="至"
            start-placeholder="开始月份"
            end-placeholder="结束月份">
          </el-date-picker>
        </template>
      </vxe-form-item>
      <vxe-form-item title="车间" field="CSTATION_NAME" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="data.CSTATION_NAME" size='mini' placeholder="请输入车间名称" clearable></vxe-input>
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
      <!-- <vxe-form-item :item-render="{}" >
            <template #default="{ data }">
              <vxe-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
            </template>
          </vxe-form-item> -->
    </vxe-form>
    <div style="display: flex">
      <div style="width: 50%; flex: 1">
        <vxe-table
          ref="xTable"
          border
          align="center"
          show-overflow
          show-footer
          :footer-method="footerMethod"
          keep-source
          :loading="loading"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          :data="tableData"
        >
          <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
          <vxe-column field="CSTATION_NAME" fixed="left" min-width="100" title="车间">
            <template #default="{ row }">
              <el-button type="text" size="mini" @click="rowClick(row)">{{ row.CSTATION_NAME }}</el-button>
            </template>
          </vxe-column>
          <vxe-column
            field="REPAIR_TYPE"
            min-width="90"
            fixed="left"
            title="类型"
          ></vxe-column>
          <template >
            <vxe-column
            v-for="(item, index) in columnData"
            :key="item.field"
            :field="item.field"
            min-width="80"
            :title="item.title"
          ></vxe-column>

          </template>
          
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
          width: calc(50% - 15px);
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
  GetRepairDetails_Day,
  GetRepairDetails_Month,
} from "./Api";
import moment from "moment";
export default {
  name: "RepairReport",
  components: {},
  data() {
    return {
      condition: "",
      type: "Day",
      loading: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      columnData: [], //表格数据
      dataValue: [],
      dataValue1:[],
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      show: true,
      formData: {
        CSTATION_NAME: "", // 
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
    this.dataValue = [ moment().subtract(7, 'days').format("YYYY-MM-DD"), moment().format("YYYY-MM-DD")];
    //获取当前年月
    this.dataValue1 = [moment().subtract(6, 'months').format("YYYY-MM"),moment().format("YYYY-MM")]
    // this.GetAllCodeReaders()
    this.GetRepairDetails_Day();
  },
  mounted() {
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
    //   GetRepairDetails_Day(params).then((res) => {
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
        // ...this.formData,
        "CSTATION_NAME": this.formData.CSTATION_NAME,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        // pageIndex: this.pageParams.currentPage,
        // pageSize: this.pageParams.pageSize,
      };
      this.columnData=[]
      GetRepairDetails_Day(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if(res.data.Datas.length){
            Object.keys(res.data.Datas[0]).forEach(item=>{
              if(item!='CSTATION_NAME'&&item!='REPAIR_TYPE'){
                this.columnData.push({
                  field:item,
                  title: moment(item, 'YYYY-MM-DD').format('MM-DD')
                })
              }
          })
          }else{
            this.columnData=[]
          }
          
          if(res.data.Datas.length){
            let xData = [];
            let Ydata = [];
            let legData = res.data.Datas[0].CSTATION_NAME;
            let REPAIR_TYPE = res.data.Datas[0].REPAIR_TYPE;
            Object.keys(res.data.Datas[0]).forEach(item=>{
                if(item!='CSTATION_NAME'&&item!='REPAIR_TYPE'){
                  xData.push(item)
                  Ydata.push(res.data.Datas[0][item])
                }
            })
            this.initChart(xData, Ydata, legData,REPAIR_TYPE);
          }
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    GetRepairDetails_Month() {
      const params = {
        // ...this.formData,
        "CSTATION_NAME": this.formData.CSTATION_NAME,
        startTime: this.dataValue1[0],
        endTime: this.dataValue1[1],
        // pageIndex: this.pageParams.currentPage,
        // pageSize: this.pageParams.pageSize,
      };
      this.columnData=[]
      GetRepairDetails_Month(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if(res.data.Datas.length){
            Object.keys(res.data.Datas[0]).forEach(item=>{
              if(item!='CSTATION_NAME'&&item!='REPAIR_TYPE'){
                this.columnData.push({
                  field:item,
                  title:item
                })
              }
          })
          }else{
            this.columnData=[]
          }
          
          if(res.data.Datas.length){
            let xData = [];
            let Ydata = [];
            let legData = res.data.Datas[0].CSTATION_NAME||'';
            let REPAIR_TYPE = res.data.Datas[0].REPAIR_TYPE||'';
            Object.keys(res.data.Datas[0]).forEach(item=>{
                if(item!='CSTATION_NAME'&&item!='REPAIR_TYPE'){
                  xData.push(item)
                  Ydata.push(res.data.Datas[0][item])
                }
            })
            this.initChart(xData, Ydata, legData,REPAIR_TYPE);
          }
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    rowClick(row){
      console.log(row);
      let xData = [];
      let Ydata = [];
      let legData = row.CSTATION_NAME;
      let REPAIR_TYPE = row.REPAIR_TYPE;
      Object.keys(row).forEach(item=>{
          if(item!='CSTATION_NAME'&&item!='REPAIR_TYPE'&&item!='_X_ROW_KEY'){
            xData.push(item)
            Ydata.push(row[item])
          }
      })
      this.initChart(xData, Ydata, legData,REPAIR_TYPE);
    },
    initChart(xdata, Ydata, legData,REPAIR_TYPE) {
      let chartDom = document.getElementById("main");
      let myChart = this.$echarts.init(chartDom);
      // let myChart = echarts.init(chartDom);
      let option;
      option = {
        title: {
          text: legData+"设备报修统计图表",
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
          data: [REPAIR_TYPE],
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
            name: REPAIR_TYPE,
            type: "bar",
            data: Ydata,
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
      if (this.type=='Day') {
        this.GetRepairDetails_Day();
      }else{
        this.GetRepairDetails_Month();
      }
    },
    //重置
    reset() {
      this.loading = true;
      this.GetRepairDetails_Day();
    },
    footerMethod({ columns, data }) {
        return [
            columns.map((column, columnIndex) => {
                if (columnIndex === 0) {
                    return '和值'
                }
                if (!['CSTATION_NAME', 'REPAIR_TYPE',].includes(column.property)) {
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
  },
};
</script>
<style lang="scss" scoped>
.RepairReport {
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
