<template>
  <div class="personnelQualification">
    <!-- <vxe-form :data="formData" title-align="right" title-colon>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default="{ data }">
          <el-date-picker style="width:220px" size="mini" v-model="dataValue" value-format="yyyy-MM-dd" type="daterange"
            start-placeholder="开始日期" end-placeholder="结束日期" :clearable="true" align="right">
          </el-date-picker>
        </template>
</vxe-form-item>
<vxe-form-item title="类型" field="CodeType" :item-render="{}">
  <template #default="{ data }">
          <el-select v-model="data.CodeType" size='mini' clearable filterable placeholder="请选择类型">
            <el-option v-for="item in typeOptions" :key="item.value" :label="item.label" :value="item.value">
            </el-option>
          </el-select>
        </template>
</vxe-form-item>
<vxe-form-item title="客户编号" field="CustCode" :item-render="{}">
  <template #default="{ data }">
              <vxe-input v-model="data.CustCode" size='mini' placeholder="请输入客户编号" clearable></vxe-input>
            </template>
</vxe-form-item>
<vxe-form-item title="工单或产品型号" field="SearchKey" :item-render="{}">
  <template #default="{ data }">
          <vxe-input v-model="data.SearchKey" size='mini' placeholder="请输入工单/型号" clearable></vxe-input>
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
</vxe-form> -->
    <div style="display: flex;">
      <div style="width: 49%;">
        <vxe-table ref="xTable" border align="center" show-overflow keep-source resizable
          :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
          <vxe-column type="seq" title="序号" width="55"></vxe-column>
          <vxe-column field="CORG_NAME" min-width="150" title="车间"></vxe-column>
          <vxe-column field="上岗资格证" min-width="140" title="上岗资格证">
            <template #default="{ row }">
              <el-button type="text" @click='edit1(row, "上岗资格证")'>{{ row.上岗资格证 }}</el-button>
            </template>
          </vxe-column>
          <vxe-column field="关键岗位资格证" min-width="140" title="关键岗位资格证">
            <template #default="{ row }">
              <el-button type="text" @click='edit1(row, "关键岗位资格证")'>{{ row.关键岗位资格证 }}</el-button>
            </template>
          </vxe-column>
        </vxe-table>
      </div>
      <div style="width: 49%;margin-left: 15px;">
        <vxe-table ref="xTable" border align="center" show-overflow keep-source resizable :loading="loading" 
          :row-config="{ isHover: true, isCurrent: true }" :data="tableData1">
          <vxe-column type="seq" title="序号" width="55"></vxe-column>
          <vxe-column field="CWC_NAME" min-width="150" title="车间">
          </vxe-column>
          <vxe-column field="CDISPLAY_NAME" min-width="140" title="姓名"></vxe-column>
          <vxe-column field="CQUALIFICATION" min-width="140" title="资格证"></vxe-column>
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
    </div>
  </div>
</template>
<script>
import {
  GetAllPrinters,
  Get_QUALIFICATION_COUNT,
  GetPrintCodeListByLot,
  Get_QUALIFICATION_Detail
} from "./Api";
export default {
  name: "personnelQualification",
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
      showEdit1: false,
      show: false,
      formData: {
        "CodeType": "", //pnl码类型：01：内层 02：开料 03：内转外
        "CustCode": "",//客户编号
        "SearchKey": "" //查询关键字
      },
      rowObj: {},
      rowObj1: {},
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      // this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [this.getTime(new Date()), this.getTime(new Date())]
    // this.GetAllPrinters()
    this.Get_QUALIFICATION_COUNT()
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
    edit(row) {
      this.title = '查看详情'
      let params = {
        "orderNo": row.CORDER_NO,
        "codeType": row.CTYPE,
      }
      this.particularsData = row
      GetPrintCodeListByLot(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas //表格数据
          this.showEdit = true
        } else {
          this.$message.error(res.msg)
        }
      })
      // this.form = JSON.parse(JSON.stringify(row))
      // this.showEdit = true;
    },
    edit1(row, title) {
      this.title = title
      this.rowObj = row
      this.Get_QUALIFICATION_Detail(row, title)
    },
    Get_QUALIFICATION_Detail(row, title) {
      this.loading = true;
      let params = {
        "CORG_NAME": row.CORG_NAME,
        "CQUALIFICATION": title,
        "pageIndex": this.pageParams.currentPage,
        "pageSize": this.pageParams.pageSize,
      }
      Get_QUALIFICATION_Detail(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas //表格数据
          this.pageParams.totalResult = res.data.TotalRows;
          this.showEdit1 = true
        } else {
          this.$message.error(res.msg)
        }
        this.loading = false;
      })
    },
    exportAllDataEvent() {
      if (this.formData.SearchKey == '' && !this.dataValue?.length) {
        //提示
        this.$message.error('请输入日期或工单')
      }
      if (!this.dataValue?.length) {
        this.dataValue = ['', '']
      }
      const params = {
        ...this.formData,
        "SDate": this.dataValue[0],
        "EDate": this.dataValue[1],
        PageIndex: 1,
        PageSize: this.pageParams.totalResult
      };
      Get_QUALIFICATION_COUNT(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.CodeList.length) {
            res.data.Datas.CodeList.forEach(element => {
              element.CWORK_DAY = this.getTime(element.CWORK_DAY)
            });
            this.$refs.xTable.exportData({
              filename: '工单打码报表',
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
    cancel1() {
      this.showEdit1 = false;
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
      this.Get_QUALIFICATION_Detail(this.rowObj,this.title, );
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
    Get_QUALIFICATION_COUNT() {


      Get_QUALIFICATION_COUNT().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    initChart(AddupQty, TransferQty) {
      let chartDom = document.getElementById('main');
      console.log(chartDom)
      let myChart = this.$echarts.init(chartDom);
      console.log(echarts)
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
      this.Get_QUALIFICATION_COUNT();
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
      this.Get_QUALIFICATION_COUNT();
    },

  },
};
</script>
<style lang="scss" scoped>
.personnelQualification {

  padding: 5px 10px 10px 10px;
  background: #fff;

  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 220px);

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
