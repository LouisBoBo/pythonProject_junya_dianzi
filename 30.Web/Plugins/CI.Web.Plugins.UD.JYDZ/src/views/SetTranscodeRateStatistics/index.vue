<template>
  <div class="SetTranscodeRateStatistics">
    <vxe-form :data="formData" title-align="right" title-colon>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-date-picker style="width:220px" size="mini" v-model="dataValue" value-format="yyyy-MM-dd" type="daterange"
            start-placeholder="开始日期" end-placeholder="结束日期" :clearable="false" align="right">
          </el-date-picker>
        </template>
      </vxe-form-item>
      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
        </template>
      </vxe-form-item>
      <!-- <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
        </template>
      </vxe-form-item> -->
    </vxe-form>
    <div style="display: flex;">
      <div style="width: 40%;flex: 1;">

        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
          :row-config="{ isHover: true, isCurrent: true }" :data="tableData" :footer-method="footerMethod" show-footer>
          <vxe-column type="seq" title="序号" width="80"></vxe-column>
          <vxe-column field="WorkDayStr" min-width="120" title="日期">
          </vxe-column>
          <vxe-column field="SetCount" min-width="70" title="转码数"></vxe-column>
          <vxe-column field="TransferLot" min-width="70" title="Lot转"></vxe-column>
          <vxe-column field="TransferLotRate" width="70" title="占比(%)">
          </vxe-column>
          <vxe-column field="TransferPnl" width="70" title="Pnl转">
          </vxe-column>
          <vxe-column field="TransferPnlRate" min-width="70" title="占比(%)">
          </vxe-column>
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
      <div style="width:calc(60% - 15px) ;margin-left:15px; border: 1px solid #e8eaec;" v-if="show">
        <div id="main" style="width: 100%;height:280px;"></div>
        <div id="main1" style="width: 100%;height:280px;"></div>
      </div>

    </div>

  </div>
</template>
<script>
import {
  GetAllCodeReaders,
  Search,
  GetPnlCodeDetail,
  StatReaderReadRate,
} from "./Api";
export default {
  name: "SetTranscodeRateStatistics",
  components: {
  },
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
        "ShiftNo": "", // 班别：A、B
        "CodeType": "03", //pnl码类型：01：内层 02：开料 03：内转外
        "PrinterNo": "", //打码机编号
        "TransferMode": 0, //1：补码 4：转码 0:全部（整型）
        "CustCode": "",//客户编号
        "SearchKey": "" //查询关键字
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
    this.dataValue = [this.getTime(new Date()), this.getTime(new Date())]
    this.GetAllCodeReaders()
    this.Search()
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
    edit(row) {
      this.title = '查看详情'
      let params = {
        "id": row.CID,
        "printType": row.CPRINT_TYPE,
      }
      GetPnlCodeDetail(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.particularsData = res.data.Datas
          this.tableData1 = res.data.Datas.CodeReadList //表格数据
          this.showEdit = true
        } else {
          this.$message.error(res.msg)
        }
      })
      // this.form = JSON.parse(JSON.stringify(row))
      // this.showEdit = true;
    },
    exportAllDataEvent() {
      const params = {
        ...this.formData,
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
        PageIndex: 1,
        PageSize: this.pageParams.totalResult
      };
      Search(params).then((res) => {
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
    footerMethod({ columns, data }) {
      let SetCount = 0;
      let TransferLot = 0;
      let TransferLotRate = 0;
      let TransferPnl = 0;
      let TransferPnlRate = 0;
      data.forEach(item => {
        SetCount += +item.SetCount
        TransferLot += +item.TransferLot
        TransferLotRate += +item.TransferLotRate
        TransferPnl += +item.TransferPnl
        TransferPnlRate += +item.TransferPnlRate
      })
      if (TransferLotRate) {
        TransferLotRate = (TransferLotRate / SetCount).toFixed(0) * 100;
      }
      if (TransferPnlRate) {
        TransferPnlRate = (TransferPnlRate / SetCount).toFixed(0) * 100;
      }

      let means = ['', '合计', SetCount, TransferLot, TransferLotRate, TransferPnl, TransferPnlRate,]
      return [means]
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
      this.Search();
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
    Search() {
      const params = {
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
      };
      Search(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.rowObj = res.data.Datas
          this.show = true
          let xdata=[], LotData=[],PnlData=[]
          let  LotData1=[],PnlData1=[]
          res.data.Datas.forEach(imte=>{
            xdata.push(imte.WorkDayStr)
            LotData.push(imte.TransferLot)
            PnlData.push(imte.TransferPnl)
            LotData1.push(imte.TransferLotRate)
            PnlData1.push(imte.TransferPnlRate)
          })
          this.$nextTick(() => {
            this.initChart(xdata,LotData,PnlData,'转码量曲线图','main',)
            this.initChart(xdata,LotData1,PnlData1,'转码率曲线图','main1')
          })
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    initChart(xdata, LotData,PnlData,title,ID) {
      let chartDom = document.getElementById(ID);
      let myChart = this.$echarts.init(chartDom);
      // let myChart = echarts.init(chartDom);
      let option;
      option = option = {
        title: {
          text:title
        },
        tooltip: {
          trigger: 'axis'
        },
        legend: {
          data: ['Lot转', 'Pnl转',]
        },
        grid: {
          left: '3%',
          right: '4%',
          bottom: '3%',
          containLabel: true
        },
        toolbox: {
          feature: {
            saveAsImage: {}
          }
        },
        xAxis: {
          type: 'category',
          boundaryGap: false,
          data: xdata
        },
        yAxis: {
          type: 'value'
        },
        series: [
          {
            name: 'Lot转',
            type: 'line',
            stack: 'Total',
            data: LotData,
          },
          {
            name: 'Pnl转',
            type: 'line',
            stack: 'Total',
            data: PnlData,
          },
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
      this.Search();
    },
    //重置
    reset() {

      this.loading = true;
      this.Search();
    },

  },
};
</script>
<style lang="scss" scoped>
.SetTranscodeRateStatistics {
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
