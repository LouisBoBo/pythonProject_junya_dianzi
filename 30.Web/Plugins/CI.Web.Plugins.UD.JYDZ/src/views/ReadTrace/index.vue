<template>
  <div class="ReadTrace">
    <vxe-form :data="formData"  title-align="right" title-colon>
          <vxe-form-item title="工单号或pnl码" field="pnlCodeOrLotNo" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="data.pnlCodeOrLotNo" size='mini' placeholder="请输入工单号或pnl码" clearable></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :item-render="{}" >
            <template #default="{ data }">
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
    <div style="display: flex;">
      <div style="width: 70%;flex: 1;">
        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
          :row-config="{ isHover: true, isCurrent: true }" :data="tableData" @current-change="currentChange">
          <vxe-colgroup title="读码器记录">
            <vxe-column type="seq" title="序号" width="80"></vxe-column>
            <vxe-column field="CMACHINE_NAME" min-width="160" title="读码器">
            </vxe-column>
            <vxe-column field="CUST_CODE" min-width="100" title="客户编号"></vxe-column>
            <vxe-column field="CORDER_NO" min-width="150" title="工单号"></vxe-column>
            <vxe-column field="CITEM_NO" width="120" title="产品型号">
            </vxe-column>
            <vxe-column field="CSTART_TIME" min-width="150" title="开始时间">
            </vxe-column>
            <vxe-column field="CEND_TIME" min-width="150" title="结束时间"></vxe-column>
            <vxe-column field="CUSE_TIMES" min-width="70" title="用时m"></vxe-column>
            <vxe-column field="CQTY" min-width="70" title="pnl数"> </vxe-column>
            <vxe-column field="CREAD_QTY" min-width="70" title="读码数"></vxe-column>
            <vxe-column field="CRATE" min-width="70" title="读码率">
            </vxe-column>
          </vxe-colgroup>
        </vxe-table>
      </div>
      <div style="width:calc(30% - 15px); margin-left: 15px;" >
        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading1" resizable
          :row-config="{ isHover: true, isCurrent: true }" :data="tableData1">
          <vxe-colgroup title="读码记录">
            <vxe-column type="seq" title="序号" width="80"></vxe-column>
            <vxe-column field="CDATETIME_CREATED" min-width="150" title="时间">
            </vxe-column>
            <vxe-column field="CCONTENT" min-width="100" title="pnl码"></vxe-column>
          </vxe-colgroup>
        </vxe-table>
      </div>
    </div>
  </div>
</template>
<script>
import {
  GetPnlListByLotNoInReader,
  PnlCodeTraceBack,
  GetPnlCodeDetail,
} from "./Api";
export default {
  name: "ReadTrace",
  components: {
  },
  props: {
    CORDER_NO: { type: String, default: "" },
  },
  data() {
    return {
      condition: "",
      loading: false, //表格加载中
      loading1: false, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      show: false,
      formData: {
        "pnlCodeOrLotNo": "" //查询关键字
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
      rowObj:{},
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      // this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    // this.dataValue = [this.getTime(new Date()), this.getTime(new Date())]
    // this.GetAllPrinters()
    if(this.CORDER_NO){
      this.formData.pnlCodeOrLotNo=this.CORDER_NO
      this.PnlCodeTraceBack()
    }
    
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  watch:{
    // $route: {
    //   immediate: true,
    //   handler() {
    //     if(this.$route.query?.CORDER_NO){
    //       this.formData.pnlCodeOrLotNo=this.$route.query.CORDER_NO
    //       this.PnlCodeTraceBack()
    //     }
    //   },
    //   deep: true,
    // },
  },
  methods: {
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
    currentChange(row) {
      this.rowObj = row.row
      this.GetPnlListByLotNoInReader()
    },
    PnlCodeTraceBack() {
      this.tableData1=[]
      PnlCodeTraceBack(this.formData).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas
          if(this.tableData.length){
            this.rowObj=this.tableData[0]
            this.GetPnlListByLotNoInReader()
          }
        } else {
          this.tableData=[]
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    GetPnlListByLotNoInReader(){
      const params = {
       "lotNo":this.rowObj.CORDER_NO,
       "readerNo":this.rowObj.CMACHINE_NO,
      };
      this.loading1 = true;
      GetPnlListByLotNoInReader(params).then(res=>{
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading1 = false;
      })
    },
  

    onSubmit() {
      this.loading = true;
      this.PnlCodeTraceBack();
    },
   
  },
};
</script>
<style lang="scss" scoped>
.ReadTrace {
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
