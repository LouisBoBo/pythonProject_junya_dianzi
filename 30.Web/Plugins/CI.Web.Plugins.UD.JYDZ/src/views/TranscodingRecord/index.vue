<template>
  <div class="TranscodingRecord">
    <vxe-form :data="formData" title-align="right" title-colon>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-date-picker style="width:220px" size="mini" v-model="dataValue" value-format="yyyy-MM-dd" type="daterange"
            start-placeholder="开始日期" end-placeholder="结束日期" :clearable="false" align="right">
          </el-date-picker>
        </template>
      </vxe-form-item>
      <vxe-form-item title="班别" field="ShiftNo" :item-render="{}">
        <template #default="{ data }">
          <el-select v-model="data.ShiftNo" size='mini' clearable filterable placeholder="请选择班别">
            <el-option v-for="item in classOptions" :key="item.value" :label="item.label" :value="item.value">
            </el-option>
          </el-select>
        </template>
      </vxe-form-item>

      <vxe-form-item title="打码机" field="PrinterNo" :item-render="{}">
        <template #default="{ data }">
          <el-select v-model="data.PrinterNo" size='mini' clearable filterable placeholder="请选择打码机">
            <el-option v-for="item in machineOptions" :key="item.value" :label="item.CDEVICE_NAME"
              :value="item.CDEVICE_NO">
            </el-option>
          </el-select>
        </template>
      </vxe-form-item>
      <vxe-form-item title="转码方式" field="TransferMode" :item-render="{}">
        <template #default="{ data }">
          <el-select v-model="data.TransferMode" size='mini' clearable filterable placeholder="请选择转码方式">
            <el-option v-for="item in transcodingOptions" :key="item.value" :label="item.label" :value="item.value">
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
      </vxe-form-item>
      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
        </template>
      </vxe-form-item>
      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
        </template>
      </vxe-form-item>
      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button status="primary" size="mini" @click="onShow">显示/隐藏图表</vxe-button>
        </template>
      </vxe-form-item>
    </vxe-form>
    <div style="display: flex;">
      <div style="width: 70%;flex: 1;">

        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
          :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
          <vxe-column type="seq" title="序号" width="80"></vxe-column>
          <vxe-column field="CWORK_DAY" min-width="100" title="日期">
            <template #default="{ row }">
              {{ getTime(row.CWORK_DAY) }}
            </template>
          </vxe-column>
          <vxe-column field="CSHIFT_NO" min-width="100" title="班别"></vxe-column>
          <!-- <vxe-column field="CINSPECT_DATE" width='120' title="日期">

            <template #default="{ row }">
            {{ getTime(row.CINSPECT_DATE) }}
            </template>

        </vxe-column> -->

          <vxe-column field="CPRINT_TIME" width="100" title="打码时间">
          </vxe-column>
          <vxe-column field="CSCAN_BARCODE" min-width="100" title="pnl码">
          </vxe-column>
          <vxe-column field="CUST_CODE" min-width="100" title="客户编号"></vxe-column>
          <vxe-column field="CORDER_NO" min-width="150" title="打码工单"></vxe-column>
          <vxe-column field="CITEM_NO" min-width="120" title="打码产品型号"> </vxe-column>
          <vxe-column field="CTYPE" min-width="100" title="类型">
          </vxe-column>
          <vxe-column field="CMACHINE_NAME" min-width="120" title="打码机">
            <template #default="{ row }">
              {{ machineOptions.find(item => item.CDEVICE_NO == row.CMACHINE_NAME)?.CDEVICE_NAME || row.CMACHINE_NAME }}
            </template>
          </vxe-column>
          <vxe-column field="CTRANSFER_MODE" min-width="100" title="转码方式">
            <template #default="{ row }">
              <span :style="{ color: row.CTRANSFER_MODE == '补码' ? 'red' : '' }">
                {{ row.CTRANSFER_MODE }}
              </span>
            </template>
          </vxe-column>
          <vxe-column field="CFROM_ORDER_NO" min-width="140" title="转码工单">
            <template #default="{ row }">
              <el-button  v-if="row.CITEM_NO.charAt(2)!='2'&&row.CITEM_NO.charAt(2)!='4'" type="text" @click='edit1(row)'>{{ row.CFROM_ORDER_NO }}</el-button>
              <span v-else>{{ row.CFROM_ORDER_NO }}</span>
            </template>
          </vxe-column>
          <vxe-column field="CFROM_ITEM_NO" min-width="140" title="转码型号"></vxe-column>

          <vxe-column field="CVERIFY_TIME" min-width="150" title="验码时间"></vxe-column>
          <vxe-column field="" min-width="100" title="读码记录" fixed="right">
            <template #default="{ row }">
              <el-button type="text" @click='edit(row)'>查看</el-button>
            </template>
          </vxe-column>
        </vxe-table>
        <vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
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
        </vxe-pager>
      </div>
      <div style="width:30%" v-if="show">
        <div id="main" style="width: 100%;height:400px;"></div>
      </div>

    </div>

    <vxe-modal v-model="showEdit" width="90%" height="90%" @close="cancel('form')" showFooter show-zoom>
      <template #title>
        <span>{{ title }}</span>
      </template>

      <template #default>
        <viewDetails :particularsData="particularsData" :tableData1="tableData1" :machineOptions="machineOptions">
        </viewDetails>
      </template>
      <template #footer>
        <div style="text-align: right">
          <el-button type="primary" @click="cancel('form')">关闭</el-button>
          <!-- <el-button type="primary" v-if="title == '查看' ? false : true" @click="submitForm('form')">确定</el-button> -->
        </div>
      </template>
    </vxe-modal>
    <vxe-modal v-model="showEdit1" width="800" height="600" showFooter show-zoom>
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <vxe-table ref="xTable" border align="center" show-overflow keep-source  resizable
          :row-config="{ isHover: true, isCurrent: true }" :data="tableData2">
          <vxe-column type="seq" title="序号" width="80"></vxe-column>
          <vxe-column field="CBARCODE" min-width="100" title="内层条码"></vxe-column>
          <vxe-column field="CORDER_NO" min-width="120" title="工单号">
          </vxe-column>
          <vxe-column field="CITEM_NO" min-width="100" title="产品编号">
          </vxe-column>
          <vxe-column field="CDATETIME_CREATED" min-width="120" title="叠板时间"></vxe-column>
        </vxe-table>
      </template>
      <template #footer>
        <div style="text-align: right">
          <el-button type="primary" @click="showEdit1 = false">关闭</el-button>
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetAllPrinters,
  SearchTransferCodeList,
  GetPnlCodeDetail,
  GetInsideBarocde,
} from "./Api";
import viewDetails from "@/components/viewDetails/index.vue";
export default {
  name: "TranscodingRecord",
  components: {
    viewDetails,
  },
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      tableData2: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      showEdit1: false,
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
    this.GetAllPrinters()
    this.SearchTransferCodeList()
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
    },
    edit1(row) {
      this.title = '内层条码列表'
      let params = {
        "outSideBarcode": row.CSCAN_BARCODE,
      }
      this.tableData2=[]
      GetInsideBarocde(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData2 = res.data.Datas //表格数据
          this.showEdit1 = true
        } else {
          this.$message.error(res.msg)
        }
      })
    },
    exportAllDataEvent() {
      const params = {
        ...this.formData,
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
        PageIndex: 1,
        PageSize: this.pageParams.totalResult
      };
      SearchTransferCodeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.CodeList.length) {
            res.data.Datas.CodeList.forEach(element => {
              element.CWORK_DAY = this.getTime(element.CWORK_DAY)
            });
            this.$refs.xTable.exportData({
              filename: '内外层转码报表',
              type: 'xlsx',
              isHeader: true,
              isFooter: true,
              data: res.data.Datas.CodeList,
              columnFilterMethod: (row,) => {
                if (row.$columnIndex == 0 || row.$columnIndex == 11) {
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
    GetAllPrinters() {
      GetAllPrinters({ kind: '03' }).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.machineOptions = res.data.Datas
        } else {
          this.$message.error(res.msg)
        }
      })
    },
    pageChange() {
      this.SearchTransferCodeList();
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
    SearchTransferCodeList() {

      const params = {
        ...this.formData,
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      SearchTransferCodeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas.CodeList;
          this.rowObj = res.data.Datas
          this.$nextTick(() => {
            this.initChart(res.data.Datas.AddupQty, res.data.Datas.TransferQty)
          })
          // this.initChart(res.data.Datas.AddupQty,res.data.Datas.TransferQty)
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    initChart(AddupQty, TransferQty) {
      let chartDom = document.getElementById('main');
      let myChart = this.$echarts.init(chartDom);
      let option;
      option = {
        title: {
          text: '打码数量',
          left: 'center'
        },
        tooltip: {
          trigger: 'item'
        },
        legend: {
          // orient: 'vertical',
          left: 'center',
          top: '6%'
          // data: ['转码', '补码']
        },
        series: [
          {
            name: '打码数量',
            type: 'pie',
            radius: '50%',
            data: [
              { value: AddupQty, name: '补码' },
              { value: TransferQty, name: '转码' },

            ],
            label: {
              show: true,
              formatter: '{b}:{c}' // b表示name, c表示value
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
      this.SearchTransferCodeList();
    },
    onShow() {
      this.show = !this.show;
      if (this.show) {
        this.$nextTick(() => {
          this.initChart(this.rowObj.AddupQty, this.rowObj.TransferQty)
        })
      }
    },
    //重置
    reset() {

      this.loading = true;
      this.SearchTransferCodeList();
    },

  },
};
</script>
<style lang="scss" scoped>
.TranscodingRecord {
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
