<template>
  <div class="PointExecutionStatistics">
    <vxe-form  title-align="right" title-colon>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-button 
            type="primary" 
            icon="el-icon-caret-left"
            size="mini"
            @click="dayBefore"
          ></el-button>
          <el-date-picker style="width:220px" size="mini" v-model="dataValue" value-format="yyyy-MM-dd" type="date"
            :clearable="false" align="right">
          </el-date-picker>
          <el-button 
            type="primary" 
            icon="el-icon-caret-right"
            size="mini"
            @click="dayAfter"
          ></el-button>
        </template>
      </vxe-form-item>

      <vxe-form-item :item-render="{}">
        <template #default="{ data }">
          <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
        </template>
      </vxe-form-item>
      <!-- <vxe-form-item :item-render="{}" >
        <template #default="{ data }">
          <vxe-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
        </template>
      </vxe-form-item> -->
    </vxe-form>
    <vxe-table ref="xTable" border align="center" :span-method="rowspanMethod" show-overflow keep-source
      :loading="loading" resizable :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
      <vxe-column type="seq" title="序号" fixed="left" width="60"></vxe-column>
      <vxe-column field="CWC_NAME" width="160" title="车间" fixed="left">
      </vxe-column>
      <vxe-colgroup title="白班">
        <vxe-column field="CQTY" title="点检任务" width="130">
          <!-- <template #default="{ row }">
            <el-button type="text" @click="print(row, 'A')">{{ row.PrintQtyA }}</el-button>
          </template> -->
        </vxe-column>
        <vxe-column field="CQTY" title="9点前待检数" width="120">
          <template #default="{ row }">
            <span>
              {{ row.CINSPECT_QTY +  row.CNOT_INSPECT_QTY}}
            </span>
          </template>
        </vxe-column>
        <vxe-column field="CINSPECT_QTY" title="9点前点检数" width="110">
          <!-- <template #default="{ row }">
            <el-button type="text" @click="print(row, 'A',true)">{{ row.VerifyQtyA }}</el-button>
          </template> -->
        </vxe-column>
        <vxe-column field="CNOT_INSPECT_QTY" title="未点检数" width="100">
        </vxe-column>
        <vxe-column field="CRATE" title="9点前点检率" width="120">
          <template #default="{ row }">
            <span>
              {{ row.CRATE }}%
            </span>
            <!-- <span style="color: red;">
              {{ row.CRATE }}%
            </span> -->
          </template>
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="晚班">
        <vxe-column field="CQTY1" title="点检任务" width="130">
        </vxe-column>
        <vxe-column field="CQTY1" title="9点前待检数" width="120">
          <template #default="{ row }">
            <span>
              {{ row.CINSPECT_QTY1 +  row.CNOT_INSPECT_QTY1}}
            </span>
          </template>
        </vxe-column>
        <vxe-column field="CINSPECT_QTY1" title="9点前点检数" width="130">
        </vxe-column>
        <vxe-column field="CNOT_INSPECT_QTY1" title="未点检数" width="130">
        </vxe-column>
        <vxe-column field="CRATE1" title="9点前点检率" width="120">
          <template #default="{ row }">
            <span>
              {{ row.CRATE1 }}%
            </span>
            <!-- <span style="color: red;">
              {{ row.CRATE1 }}%
            </span> -->
          </template>
        </vxe-column>
      </vxe-colgroup>
    </vxe-table>

    <vxe-modal v-model="showEdit" width="90%" height="90%" @close="cancel('form')" showFooter show-zoom >
      <template #title>
        <span>{{ '打码详情' }}</span>
      </template>

      <template #default>
        <div style="margin-bottom: 10px;">
          <vxe-input v-model="formData.SearchKey" size='mini' placeholder="请输入工单/型号/pnl码" clearable></vxe-input>
          <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit1">查询</vxe-button>
        </div>
        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
          :row-config="{ isHover: true, isCurrent: true }" :data="tableData1" height="86%">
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
          <vxe-column field="CSCAN_BARCODE" min-width="100" title="pnl码">
          </vxe-column>
          <vxe-column field="CPRINT_TIME" width="100" title="打码时间">
          </vxe-column>

          <vxe-column field="CORDER_NO" min-width="150" title="工单"></vxe-column>
          <vxe-column field="CITEM_NO" min-width="120" title="产品型号"> </vxe-column>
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
      </template>
      <template #footer>
        <div style="text-align: right">
          <el-button type="primary" @click="cancel('form')">关闭</el-button>
          <!-- <el-button type="primary" v-if="title == '查看' ? false : true" @click="submitForm('form')">确定</el-button> -->
        </div>
      </template>
    </vxe-modal>
    <vxe-modal v-model="showEdit1" width="90%" height="90%" @close="cancel1('form')" showFooter show-zoom >
      <template #title>
        <span>{{ '查看打码详情' }}</span>
      </template>

      <template #default>
        
        <viewDetails :particularsData="particularsData" :tableData1="tableData2" :machineOptions="machineOptions">
        </viewDetails>
      </template>
      <template #footer>
        <div style="text-align: right">
          <el-button type="primary" @click="cancel1('form')">关闭</el-button>
          <!-- <el-button type="primary" v-if="title == '查看' ? false : true" @click="submitForm('form')">确定</el-button> -->
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  StatInpectionTastDoRate,
  SearchPrintCodeList,
  GetAllPrinters,
  GetPnlCodeDetail
} from "./Api";
import moment from 'moment';
import viewDetails from "@/components/viewDetails/index.vue";
export default {
  name: "PointExecutionStatistics",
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
      dataValue: "",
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
    this.dataValue = this.getPreviousDay(new Date())
    this.GetAllPrinters()
    this.StatInpectionTastDoRate()
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
    dayBefore() {
      this.dataValue =this.getPreviousDay(this.dataValue)
      this.StatInpectionTastDoRate()
    },
    dayAfter() {
      this.dataValue =this.getNextDay(this.dataValue)
      this.StatInpectionTastDoRate()
    },
    SearchPrintCodeList() {
      const params = {
        ...this.formData,
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      SearchPrintCodeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.showEdit=true
          this.tableData1 = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    edit(row) {
      this.title = '查看打码详情'
      let params={
        "id": row.CID,
        "printType": row.CPRINT_TYPE,
      }
      GetPnlCodeDetail(params).then(res=>{
        if(res.code == 200 && res.data.Success){
          this.particularsData = res.data.Datas
          this.tableData2= res.data.Datas.CodeReadList //表格数据
          this.showEdit1 = true
        }else{
          this.$message.error(res.msg)
        }
      })
      // this.form = JSON.parse(JSON.stringify(row))
      // this.showEdit = true;
    },
    exportAllDataEvent() {
      const params = {
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
      };
      StatInpectionTastDoRate(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.length) {
            res.data.Datas.forEach(element => {
              element.CWORK_DAY = this.getTime(element.CWORK_DAY)
            });
            this.$refs.xTable.exportData({
              filename: '打码机打码统计',
              type: 'xlsx',
              isHeader: true,
              isFooter: true,
              data: res.data.Datas,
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
    print(row, type,Z) {
      this.formData = {
        "ShiftNo": type, // 班别：A、B
        "CodeType": row.Kind, //pnl码类型：01：内层 02：开料 03：内转外
        "PrinterNo": row.PrinterNo, //打码机编号
        "TransferMode": 0, //1：补码 4：转码 0:全部（整型）
        "SearchKey": "" //查询关键字
      };
      console.log(row,Z);
      if(Z){
        this.formData.VerifyKind='Y'
      }
      console.log(this.formData.VerifyKind);
      this.SearchPrintCodeList()
    },
    cancel() {
      this.tableData1 = []
      this.particularsData = {}
      this.showEdit = false;
    },
    cancel1() {
      this.tableData2 = []
      this.particularsData = {}
      this.showEdit1 = false;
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
    GetAllPrinters() {
      GetAllPrinters().then(res => {
        if (res.code == 200 && res.data.Success) {
          this.machineOptions = res.data.Datas
        } else {
          this.$message.error(res.msg)
        }
      })
    },
    pageChange() {
      this.SearchPrintCodeList();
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
    StatInpectionTastDoRate() {
      if (moment(this.dataValue).isAfter(moment())) {
        this.dataValue =moment().format('YYYY-MM-DD')
        this.$message.error('时间不能大于今天')
        this.loading = false;
        return
      }
      this.loading = true;
      const params = {
        "date": this.dataValue
      };
      StatInpectionTastDoRate(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },

    rowspanMethod({ row, _rowIndex, column, visibleData }) {
      const fields = ['KindName']
      const cellValue = row[column.property]
      if (fields.includes(column.property)) {
        const prevRow = visibleData[_rowIndex - 1]
        let nextRow = visibleData[_rowIndex + 1]
        if (prevRow && prevRow[column.property] === cellValue) {
          return { rowspan: 0, colspan: 0 }
        } else {
          let countRowspan = 1
          while (nextRow && nextRow[column.property] === cellValue) {
            nextRow = visibleData[++countRowspan + _rowIndex]
          }
          if (countRowspan > 1) {
            return { rowspan: countRowspan, colspan: 1 }
          }
        }
      }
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
      this.StatInpectionTastDoRate();
    },
    onSubmit1() {
      this.loading = true;
      this.SearchPrintCodeList();
    },
    //重置
    reset() {

      this.loading = true;
      this.StatInpectionTastDoRate();
    },

  },
};
</script>
<style lang="scss" scoped>
.PointExecutionStatistics {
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
    height: calc(100vh - 325px);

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
