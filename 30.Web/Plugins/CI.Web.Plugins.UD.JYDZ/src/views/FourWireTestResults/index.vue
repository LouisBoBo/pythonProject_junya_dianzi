<template>
  <!-- 四线检查结果 -->
  <div class="FourWireTestResults">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <!-- <template #buttons>
        <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="addProject">新增</vxe-button>
      </template> -->
      <template #tools>
        <vxe-form :data="formData" title-align="right" title-colon>
          <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
            <template #default="{ data }">
              <el-date-picker style="width:220px" size="small" v-model="dataValue" format="yyyy-MM-dd"
                type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"
                :clearable="false" value-format="yyyy-MM-dd" align="right">
              </el-date-picker>
            </template>
          </vxe-form-item>
          <vxe-form-item title="关键字" field="condition" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="data.condition" size='mini' placeholder="请输入关键字" clearable></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :item-render="{}">
            <template #default="{ data }">
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
              <vxe-button icon="el-icon-upload" size="mini" @click="exportAllDataEvent">导出</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>
    <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
      :row-config="{ isHover: true, isCurrent: true }" :data="tableData" @current-change="currentChange" height="350">
      <vxe-column type="seq" title="序号" width="80"></vxe-column>
      <vxe-column field="CMACHINE_CODE" min-width="150" title="设备编号">
      </vxe-column>
      <vxe-column field="CORDER_NO" min-width="150" title="工单号"></vxe-column>
      <vxe-column field="CITEM_NO" min-width="150" title="产品型号">
      </vxe-column>
      <vxe-column field="CLOT_NO" width="150" title="批次号">
      </vxe-column>
      <vxe-column field="CBARCODE" min-width="90" title="产品条码"></vxe-column>
      <vxe-column field="COPEN_QTY" min-width="90" title="开路数量"></vxe-column>
      <vxe-column field="CSHORT_QTY" min-width="90" title="短路数量"></vxe-column>
      <vxe-column field="CMICRO_OPEN_QTY" min-width="90" title="微开数量"></vxe-column>
      <vxe-column field="CMICRO_SHORT_QTY" min-width="90" title="微短数量"></vxe-column>
      <vxe-column field="COK_QTY" min-width="90" title="好板数"></vxe-column>
      <vxe-column field="CNG_QTY" min-width="90" title="坏板数"></vxe-column>
      <vxe-column field="CUNCERTAINTY_QTY" min-width="90" title="不确定数量"></vxe-column>
      <vxe-column field="CTHROUGH_RATE" min-width="90" title="直通率"></vxe-column>
      <vxe-column field="CUSER_NAME" min-width="90" title="操作员"></vxe-column>
      <vxe-column field="CTEST_TIME" min-width="150" title="检查时间"></vxe-column>
      <vxe-column field="CRESULT" min-width="90" title="检查结果"></vxe-column>
      <vxe-column field="CINSULATION_VOLT" min-width="90" title="绝缘电压"></vxe-column>
      <vxe-column field="CINSULATION_TH" min-width="90" title="导通阙值"></vxe-column>
      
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
    <vxe-table style="margin-top: 10px" ref="xTable" border align="center" show-overflow keep-source :loading="loading1" resizable
      :row-config="{ isHover: true, isCurrent: true }" :data="tableData1" height="350">
      <vxe-column type="seq" title="序号" width="80"></vxe-column>
      <vxe-column field="CTEST_UNIT" min-width="100" title="检测单元">
      </vxe-column>
      <vxe-column field="CPOINT1" min-width="100" title="第一个点"></vxe-column>
      <vxe-column field="CPOINT2" min-width="100" title="第二个点">
      </vxe-column>
      <vxe-column field="CPOINT3" width="100" title="第三个点">
      </vxe-column>
      <vxe-column field="CPOINT4" min-width="100" title="第四个点"></vxe-column>
      <vxe-column field="CEXPECTED" min-width="100" title="目标值"></vxe-column>
      <vxe-column field="CMEASURED" min-width="100" title="实际值"></vxe-column>
      <vxe-column field="CRESULT" min-width="100" title="结果"></vxe-column>
    </vxe-table>

  </div>
</template>
<script>
import {
  GetAllPrinters,
  Get_Point_UPLOAD_Data,
  Get_Point_UPLOAD_Data_Dtl,
  GetUserRole,
} from "./Api";
import { getLocalStorageStore } from '@/util/setStore'
export default {
  name: "FourWireTestResults",
  components: {
  },
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      loading1: false, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      formData: {
        "condition": ""//查询关键字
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
      data: {},
      rowObj: {},
      permissionsList: [],
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [this.getTime(new Date()), this.getTime(new Date())]
  },
  mounted() {
    // this.getCUstomer();
    this.onSubmit();
  },
  methods: {
    currentChange(row) {
      this.rowObj = row.row
      this.Get_Point_UPLOAD_Data_Dtl()
    },
    Get_Point_UPLOAD_Data_Dtl() {
      this.loading1 = true;
      const params = {
        "CID": this.rowObj.CID,
      };
      this.loading3 = true;
      Get_Point_UPLOAD_Data_Dtl(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading1 = false;
      })
    },
    exportAllDataEvent() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        // ...this.formData,
        'condition': this.formData.condition,
        "startTime": this.dataValue[0],
        "endTime": this.dataValue[1],
        PageIndex: 1,
        PageSize: this.pageParams.totalResult
      };
      Get_Point_UPLOAD_Data(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.length) { 
            this.$refs.xTable.exportData({
              filename: '电测报警报表',
              type: 'xlsx',
              isHeader: true,
              isFooter: true,
              data: res.data.Datas,
              columnFilterMethod: (row,) => {
                if (row.$columnIndex == 0 ) {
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
    Add() {
      this.permissionsList = []
      this.data = {}
      this.title = '不合格品申请'
      this.showEdit = true;
    },
    cancel() {
      this.onSubmit()
      this.showEdit = false;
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
      this.Get_Point_UPLOAD_Data();
    },
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      let Y = dateString.getFullYear();
      let M = (dateString.getMonth() + 1) < 10 ? '0' + (dateString.getMonth() + 1) : (dateString.getMonth() + 1);
      let D = dateString.getDate() < 10 ? '0' + dateString.getDate() : dateString.getDate();
      let h = dateString.getHours() < 10 ? '0' + dateString.getHours() : dateString.getHours();
      let m = dateString.getMinutes() < 10 ? '0' + dateString.getMinutes() : dateString.getMinutes();
      let s = dateString.getSeconds() < 10 ? '0' + dateString.getSeconds() : dateString.getSeconds();

      let FormattedDateTime =
        Y + "-" + M + "-" + D + " " + h + ":" + m + ":" + s;

      return FormattedDateTime;
    },
    Get_Point_UPLOAD_Data() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        // ...this.formData,
        'condition': this.formData.condition,
        "startTime": this.dataValue[0],
        "endTime": this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      Get_Point_UPLOAD_Data(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          if (this.tableData.length) {
            this.rowObj = this.tableData[0]
            this.Get_Point_UPLOAD_Data_Dtl()
          }
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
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
      this.Get_Point_UPLOAD_Data();
    },
    onSubmit1() {
      this.$refs.SubStandardDisposal.onSubmit()
    },
    //重置
    reset() {

      this.loading = true;
      this.Get_Point_UPLOAD_Data();
    },

  },
};
</script>
<style lang="scss" scoped>
.FourWireTestResults {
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
    height: calc(100vh - 350px);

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
