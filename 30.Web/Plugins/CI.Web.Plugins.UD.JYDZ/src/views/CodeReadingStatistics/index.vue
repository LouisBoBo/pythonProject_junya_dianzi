<template>
  <div class="CodeReadingStatistics">
    <vxe-form :data="formData" title-align="right" title-colon>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-date-picker style="width:220px" size="mini" v-model="dataValue" value-format="yyyy-MM-dd" type="daterange"
            start-placeholder="开始日期" end-placeholder="结束日期" :clearable="false" align="right">
          </el-date-picker>
        </template>
      </vxe-form-item>


      <vxe-form-item title="读码器" field="PrinterNo" :item-render="{}">
        <template #default="{ data }">
          <el-select v-model="data.PrinterNo" size='mini' clearable filterable placeholder="请选择读码器">
            <el-option v-for="item in machineOptions" :key="item.CREADER_NO" :label="item.CREADER_NAME"
              :value="item.CREADER_NO">
            </el-option>
          </el-select>
        </template>
      </vxe-form-item>
      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
        </template>
      </vxe-form-item>
      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button status="primary" type="text" @click="dayBefore">上一天</vxe-button>
          <vxe-button status="primary" type="text" @click="dayAfter">下一天</vxe-button>
        </template>
      </vxe-form-item>
      <!-- <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
        </template>
      </vxe-form-item> -->
      <!-- <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button status="primary" size="mini" @click="onShow">显示/隐藏图表</vxe-button>
        </template>
      </vxe-form-item> -->
    </vxe-form>
    <div style="width: 100%;display: flex; height: calc(100% - 50px);">
      <div style="flex: 1;border: 1px solid #e8eaec;display: flex;
      height: 100%;width: 100%;">
        <div style="width: 50%;">
          <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
            :row-config="{ isHover: true, isCurrent: true }" :data="tableData" @current-change="currentChange"
            height="100%">
            <vxe-column type="seq" title="序号" width="80" fixed="left"></vxe-column>
            <vxe-column field="CREADER_NAME" min-width="170" title="读码器">
              <template #default="{ row }">
                <span style="color: #409EFF;cursor: pointer;" @click="onClick(row)">{{ row.CREADER_NAME }}</span>
              </template>
            </vxe-column>
            <vxe-column field="CQTY" min-width="80" title="总读码数"></vxe-column>
            <vxe-column field="CREAD_QTY" width="80" title="OK数">
            </vxe-column>
            <vxe-column field="CNG_QTY" min-width="80" title="NG数">
            </vxe-column>
            <vxe-column field="CREAD_RATE" min-width="80" title="读码率%"></vxe-column>
            <!-- <vxe-column field="CREAD_RATE" min-width="80" title="操作">
              <template #default="{ row }">
                <el-button type="text" style="z-index: 9999;" @click="onClick(row)">查看</el-button>
              </template>
            </vxe-column> -->
          </vxe-table>
        </div>
        <div style="width: 50%;flex: 1;">
          <div id="main1" style="width: 100%;height:100%;"></div>
        </div>
      </div>
    </div>
    <el-drawer title="读码记录" :visible.sync="drawer" size="68%" :show-close="true">
      <div style="margin-left:15px; border: 1px solid #e8eaec;display: flex;
          height: 95%;">
        <div style="flex:1;width: 70%">
          <vxe-table ref="xTable1" border align="center" show-overflow keep-source :loading="loading1" resizable
            :row-config="{ isHover: true, isCurrent: true }" :data="tableData1" height="92%">
            <vxe-column type="seq" title="序号" width="80" fixed="left"></vxe-column>
            <vxe-column field="CDATETIME_CREATED" min-width="150" title="时间">
            </vxe-column>
            <vxe-column field="CCONTENT" min-width="100" title="pnl码"></vxe-column>
            <vxe-column field="CORDER_NO" min-width="150" title="工单"></vxe-column>
            <vxe-column field="CCONTENT" min-width="150" title="产品型号">
              <template #default="{ row }">
                {{ row.CITEM_NO + "" + row.CITEM_VERSION }}
              </template>
            </vxe-column>
          </vxe-table>
          <vxe-pager align="right" style="margin-top: 10px;" size="small" @page-change="pageChange"
            :current-page.sync="pageParams.currentPage" :page-size.sync="pageParams.pageSize"
            :total="pageParams.totalResult" :layouts="[
      'PrevJump',
      'PrevPage',
      'JumpNumber',
      'NextPage',
      'NextJump',
      'Sizes',
      'FullJump',
      'Total',
    ]">
          </vxe-pager>
        </div>
        <div id="main" v-if="show" style="width: 30%;height:350px;transform: scale(1.4);"></div>
      </div>
    </el-drawer>
  </div>
</template>
<script>
import {
  GetAllCodeReaders,
  SearchReadCodeList,
  GetPnlCodeDetail,
  StatReaderReadRate,
} from "./Api";
import moment from 'moment';
export default {
  name: "CodeReadingStatistics",
  components: {
  },
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      loading1: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      drawer: false,
      show: true,
      formData: {
        "PrinterNo": "", //打码机编号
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
      PrinterNo: "",
      rowObj: {},
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      // this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [this.getTime(new Date()), this.getTime(new Date())]
    this.GetAllCodeReaders()
    this.StatReaderReadRate()
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
    exportAllDataEvent() {
      const params = {
        "PrinterNo": this.PrinterNo, //打码机编号
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
      };
      StatReaderReadRate(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.CodeList.length) {
            this.$refs.xTable.exportData({
              filename: '读码报表',
              type: 'xlsx',
              isHeader: true,
              isFooter: true,
              data: res.data.Datas.CodeList,
              columnFilterMethod: (row,) => {
                if (row.$columnIndex == 0) {
                  return false
                }
                return true
              }
            })
          } else {
            this.$message.error('暂无数据导出')
          }

        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    cancel() {
      this.tableData1 = []
      this.particularsData = {}
      this.showEdit = false;
    },
    GetAllCodeReaders() {
      GetAllCodeReaders().then(res => {
        if (res.code == 200 && res.data.Success) {
          this.machineOptions = res.data.Datas
        } else {
          this.$message.error(res.msg)
        }
      })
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
      let Y = dateString.getFullYear()
      let M = (dateString.getMonth() + 1) < 10 ? '0' + (dateString.getMonth() + 1) : (dateString.getMonth() + 1)
      let D = dateString.getDate() < 10 ? '0' + dateString.getDate() : dateString.getDate()
      let FormattedDateTime =
        Y +
        "-" +
        M +
        "-" +
        D
      return FormattedDateTime;
    },
    StatReaderReadRate() {
      this.loading = true;
      const params = {
        ...this.formData,
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
      };
      StatReaderReadRate(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas
          if (res.data.Datas.length) {
            this.PrinterNo = res.data.Datas[0].CREADER_NO
            this.SearchReadCodeList()
          }

          let xData = []
          let yData = []
          this.tableData.forEach(imte => {
            xData.push(imte.CREADER_NAME)
            yData.push(imte.CREAD_RATE)
          })
          this.$nextTick(() => {
            this.initChart1(xData, yData)
          })
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });

    },
    dayBefore() {
      this.dataValue = [this.getPreviousDay(this.dataValue[0]), this.getPreviousDay(this.dataValue[0])]
      this.StatReaderReadRate()
    },
    dayAfter() {
      this.dataValue = [this.getNextDay(this.dataValue[1]), this.getNextDay(this.dataValue[1])]
      this.StatReaderReadRate()
    },
    getPreviousDay(dateString) {
      const date = moment(dateString);
      const previousDay = date.subtract(1, 'days');
      return previousDay.format('YYYY-MM-DD');
    },
    getNextDay(dateString) {
      const date = moment(dateString);
      const nextDay = date.add(1, 'days');
      return nextDay.format('YYYY-MM-DD');
    },
    SearchReadCodeList() {
      this.loading1 = true;
      const params = {
        "PrinterNo": this.PrinterNo,
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      SearchReadCodeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas.CodeList;
          this.rowObj = res.data.Datas
          // this.show=res.data.Datas.ShowBar
          this.$nextTick(() => {
            this.initChart(res.data.Datas.OKQty, res.data.Datas.NGQty)
          })
          // this.initChart(res.data.Datas.OKQty,res.data.Datas.NGQty)
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading1 = false;
      });

    },
    currentChange(row) {
      this.PrinterNo = row.row.CREADER_NO
      this.SearchReadCodeList()
    },
    initChart(OKQty, NGQty) {
      let chartDom = document.getElementById('main');
      let myChart = this.$echarts.init(chartDom);
      // let myChart = echarts.init(chartDom);
      let option;
      option = {
        title: {
          text: '读码率',
          left: 'center',
          top: '6%'
        },
        tooltip: {
          trigger: 'item'
        },
        legend: {
          // orient: 'vertical',
          left: 'center',
          top: '14%'
          // data: ['转码', '补码']
        },
        series: [
          {
            name: '读码率',
            type: 'pie',
            radius: '50%',
            data: [
              { value: OKQty, name: '读码成功率' },
              { value: NGQty, name: '读码失败率' },

            ],
            label: {
              show: true,
              position: 'inside', // 设置label显示在饼图内部
              formatter: function (params) {
                if (OKQty + NGQty) {
                  var percent = (params.value / (OKQty + NGQty) * 100).toFixed(2) + '%';
                  return params.name + '\n' + percent;
                } else {
                  return params.name + '\n' + '0%';
                }

              }
            },
            labelLine: {
              show: false // 隐藏label连接线
            },
            tooltip: {
              trigger: 'item',
              formatter: function (params) {
                if (OKQty + NGQty) {
                  var percent = (params.value / (OKQty + NGQty) * 100).toFixed(2) + '%';
                  return params.name + '\n' + percent;
                } else {
                  return params.name + '\n' + '0%';
                }
              }
            },
            emphasis: {
              itemStyle: {
                shadowBlur: 10,
                shadowOffsetX: 0,
                shadowColor: 'rgba(0, 0, 0, 0.5)'
              }
            }
          }
        ]
      };
      option && myChart.setOption(option);
    },
    initChart1(xData, yData) {
      let chartDom = document.getElementById('main1');
      let myChart = this.$echarts.init(chartDom);
      // let myChart = echarts.init(chartDom);
      let option;

      option = {
        xAxis: {
          type: 'category',
          data: xData,
          axisLabel: {
            interval: 0, // 确保显示所有标签
            rotate: 45, // 设置标签文本旋转角度，例如45度
            // 根据需要调整字体大小等其他样式
          },
          
          // axisLabel: {
          //   interval: 0, // 确保显示所有标签
          //   formatter: function (value) {
          //     // 将文本分割成字符数组，然后用'\n'连接每个字符，形成垂直显示的效果
          //     return value.split('').join('\n');
          //   },
          //   // 调整样式以优化垂直显示的视觉效果，比如减小行间距
          //   // 根据实际需要调整这些样式
          //   margin: 12,
          //   rich: {
          //     lineheight: {
          //       lineHeight: 20, // 控制行高，以适应垂直排列
          //     },
          //   },
          //   // 使用rich来应用上面定义的行高样式
          //   rich: {
          //     text: {
          //       lineHeight: 20,
          //     },
          //   },
          // },
        },
        grid: {
            left: '10%',
            bottom: '10%',
            containLabel: true, // 添加这一行来启用自动包含坐标轴标签的功能
          },
        yAxis: {
          type: 'value'
        },
        title: {
          text: '读码器读码率图表',
          left: 'center',
          top: '6%'
        },
        tooltip: {
          trigger: 'item'
        },
        series: [
          {
            data: yData,
            type: 'bar',
            showBackground: true,
            backgroundStyle: {
              color: 'rgba(180, 180, 180, 0.2)'
            }
          }
        ]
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
      this.StatReaderReadRate();
    },
    onShow() {
      this.show = !this.show;
      if (this.show) {
        this.$nextTick(() => {
          let xData = []
          let yData = []
          this.tableData.forEach(imte => {
            xData.push(imte.CREADER_NAME)
            yData.push(imte.CREAD_RATE)
          })
          this.initChart1(xData, yData)
          this.initChart(this.rowObj.OKQty, this.rowObj.NGQty)


        })
      }


    },
    onClick(row) {
      this.drawer = true
      // this.show=false
      setTimeout(() => {
        // this.show=true
        this.initChart(this.rowObj.OKQty, this.rowObj.NGQty)
      }, 100)
    },
    //重置
    reset() {

      this.loading = true;
      this.StatReaderReadRate();
    },

  },
};
</script>
<style lang="scss" scoped>
.CodeReadingStatistics {
  padding: 5px 10px 10px 10px;
  background: #fff;
  height: calc(100vh - 150px);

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



  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: 100%;

  }

  .vxe-table--render-default .vxe-body--column>.vxe-cell {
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
