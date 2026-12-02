<template>
  <!-- WIP查询 -->
  <div class="WIPQuery">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <vxe-form  :data="formData" title-align="right"  title-colon  >
          <vxe-form-item title="关键字" field="condition" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="data.condition" size='mini' placeholder="请输入工单/型号/pnl码" clearable></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :item-render="{}" style="padding-right: 0;" >
            <template #default="{ data }">
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
              <vxe-button     
                        size="small"
                        icon="el-icon-upload"
                        @click="exportAllDataEvent"
                >导出</vxe-button>
              <!-- <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">手工同步</vxe-button> -->
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>
    <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
      :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
      <vxe-column type="seq" title="序号" width="60" fixed="left" ></vxe-column >
      <vxe-column field="客户简称" min-width="120" title="客户简称">
      </vxe-column>
      <vxe-column field="销售订单" min-width="120" title="销售订单"></vxe-column>
      <vxe-column field="公司型号" min-width="120" title="公司型号">
      </vxe-column>
      <vxe-column field="客户型号" width="120" title="客户型号">
      </vxe-column>

      <vxe-column field="客户物料号" min-width="100" title="客户物料号"></vxe-column>
      <vxe-column field="下单日期" min-width="100" title="下单日期"></vxe-column>
      <vxe-column field="交货日期" min-width="120" title="交货日期"> </vxe-column>
      <vxe-column field="订单数" min-width="100" title="订单数">
      </vxe-column>
      <vxe-column field="备品数" min-width="120" title="备品数">
      </vxe-column>
      <vxe-column field="当日出货数量" min-width="100" title="当日出货数量">
      </vxe-column>
      <vxe-column field="累计出货数量" min-width="100" title="累计出货数量"></vxe-column>
      <vxe-column field="出货备品数量" min-width="100" title="出货备品数量"></vxe-column>
      <vxe-column field="未交数" min-width="100" title="未交数"></vxe-column>
      <vxe-column field="累计报废" min-width="100" title="累计报废"></vxe-column>
      <vxe-column field="当日入库" min-width="100" title="当日入库"></vxe-column>
      <vxe-column field="累计入库" min-width="100" title="累计入库"></vxe-column>
      <vxe-column field="成仓库存" min-width="100" title="成仓库存"></vxe-column>
      <vxe-column field="投产日期" min-width="100" title="投产日期"></vxe-column>
      <vxe-column field="PNL尺寸" min-width="100" title="PNL尺寸"></vxe-column>
      <vxe-column field="长" min-width="100" title="长"></vxe-column>
      <vxe-column field="宽" min-width="100" title="宽"></vxe-column>
      <vxe-column field="PCSPNL" min-width="100" title="PCS/PNL"></vxe-column>
      <vxe-column field="投产PNL" min-width="100" title="投产PNL"></vxe-column>
      <vxe-column field="投产数量" min-width="100" title="投产数量"></vxe-column>
      <vxe-column field="单PCS面积" min-width="100" title="单PCS面积"></vxe-column>
      <vxe-column field="AB" min-width="100" title="AB"></vxe-column>
      <vxe-column field="so_no" min-width="100" title="so_no"></vxe-column>
      <!-- <vxe-column field="内层开料" min-width="100" title="内层开料"></vxe-column>
      <vxe-column field="AOI测试" min-width="100" title="AOI测试"></vxe-column>
      <vxe-column field="压合部" min-width="100" title="压合部"></vxe-column>
      <vxe-column field="钻孔部" min-width="100" title="钻孔部"></vxe-column>
      <vxe-column field="全板电镀" min-width="100" title="全板电镀"></vxe-column>
      <vxe-column field="干菲林" min-width="100" title="干菲林"></vxe-column>
      <vxe-column field="中测" min-width="100" title="中测"></vxe-column>
      <vxe-column field="网板印刷" min-width="100" title="网板印刷"></vxe-column>
      <vxe-column field="字符" min-width="100" title="字符"></vxe-column>
      <vxe-column field="成型" min-width="100" title="成型"></vxe-column>
      <vxe-column field="测试" min-width="100" title="测试"></vxe-column>
      <vxe-column field="FQC" min-width="100" title="FQC"></vxe-column>
      <vxe-column field="包装" min-width="100" title="包装"></vxe-column>
      <vxe-column field="外协" min-width="100" title="外协"></vxe-column>
      <vxe-column field="HF测试" min-width="100" title="HF测试"></vxe-column> -->
      <!-- <vxe-column field="负片贴膜" min-width="100" title="负片贴膜"></vxe-column> -->
      <vxe-column field="板材类型" min-width="100" title="板材类型"></vxe-column>
      <vxe-column field="板材厚度" min-width="100" title="板材厚度"></vxe-column>
      <vxe-column field="板材规格" min-width="100" title="板材规格"></vxe-column>
      <vxe-column field="板材铜厚" min-width="100" title="板材铜厚"></vxe-column>
      <vxe-column field="板材颜色" min-width="100" title="板材颜色"></vxe-column>
      <vxe-column field="板材TG" min-width="100" title="板材TG"></vxe-column>
      <vxe-column field="板材卤素" min-width="100" title="板材卤素"></vxe-column>
      <vxe-column field="板材指定厂" min-width="100" title="板材指定厂"></vxe-column>
      <vxe-column field="其他要求" min-width="100" title="其他要求"></vxe-column>
      <vxe-column field="绿油油墨型号" min-width="100" title="绿油油墨型号"></vxe-column>
      <vxe-column field="字符油墨型号" min-width="100" title="字符油墨型号"></vxe-column>
      <vxe-column field="大料PNLA拼板数" min-width="100" title="大料PNLA拼板数"></vxe-column>
      <vxe-column field="PNLA中的PCS数" min-width="100" title="PNLA中的PCS数"></vxe-column>
      <vxe-column field="大料PNLB拼板数" min-width="100" title="大料PNLB拼板数"></vxe-column>
      <vxe-column field="PNLB中的PCS数" min-width="100" title="PNLB中的PCS数"></vxe-column>
      <vxe-column field="交货利用率" min-width="100" title="交货利用率"></vxe-column>
      <vxe-column field="开料利用率" min-width="100" title="开料利用率"></vxe-column>
      <vxe-column field="PNL宽" min-width="100" title="PNL宽"></vxe-column>
      <vxe-column field="PNL长" min-width="100" title="PNL长"></vxe-column>
      <vxe-column field="单元_PNL" min-width="100" title="单元_PNL"></vxe-column>
      <vxe-column field="叠片TB" min-width="100" title="叠片TB"></vxe-column>
      <vxe-column field="叠片PP" min-width="100" title="叠片PP"></vxe-column>
      <vxe-column field="最小钻咀" min-width="100" title="最小钻咀"></vxe-column>
      <vxe-column field="锣程" min-width="100" title="锣程"></vxe-column>
      <vxe-column field="金厚" min-width="100" title="金厚"></vxe-column>
      <vxe-column field="沉金面积" min-width="100" title="沉金面积"></vxe-column>
      <vxe-column field="沉镍面积" min-width="100" title="沉镍面积"></vxe-column>
      <vxe-column field="阻焊颜色" min-width="100" title="阻焊颜色"></vxe-column>
      <vxe-column field="字符颜色" min-width="100" title="字符颜色"></vxe-column>
      <vxe-column field="TL菲林最小线宽线距" min-width="100" title="TL菲林最小线宽线距"></vxe-column>
      <vxe-column field="板料要求" min-width="100" title="板料要求"></vxe-column>
      <vxe-column field="压合PP" min-width="100" title="压合PP"></vxe-column>
      <vxe-column field="外层铜箔_OZ" min-width="100" title="外层铜箔_OZ"></vxe-column>
      <vxe-column field="外层铜箔_um" min-width="100" title="外层铜箔_um"></vxe-column>
      <vxe-column field="压合厚度" min-width="100" title="压合厚度"></vxe-column>
      <vxe-column field="沉铜次数" min-width="100" title="沉铜次数"></vxe-column>
      <vxe-column field="成品板厚" min-width="100" title="成品板厚"></vxe-column>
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

    <vxe-modal v-model="showEdit" width="90%" height="90%" @close="cancel('form')" showFooter show-zoom >
      <template #title>
        <span>{{title}}</span>
      </template>

      <template #default>
        <viewDetails :particularsData="particularsData" :tableData1="tableData1" :machineOptions="machineOptions"></viewDetails>
      </template>
      <template #footer>
        <div style="text-align: right">
          <el-button type="primary" @click="cancel('form')">关闭</el-button>
          <!-- <el-button type="primary" v-if="title == '查看' ? false : true" @click="submitForm('form')">确定</el-button> -->
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetAllPrinters,
  GetAllWipQueryData,
  GetPnlCodeDetail,
} from "./Api";
import viewDetails from "@/components/viewDetails/index.vue";
export default {
  name: "WIPQuery",
  components: {
    viewDetails,
  },
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue:[],
      particularsData:{},
      name: "", //搜索框
      columnList:[], //搜索框
      title: "",
      showEdit: false,
      formData: {
        "condition": ""//查询关键字
      },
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
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue=[this.getTime(new Date()),this.getTime(new Date())]
    this.GetAllPrinters()
    this.GetAllWipQueryData()
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
    edit(row) {
      this.title = '查看详情'
      let params={
        "id": row.CID,
        "printType": row.CPRINT_TYPE,
      }
      GetPnlCodeDetail(params).then(res=>{
        if(res.code == 200 && res.data.Success){
          this.particularsData = res.data.Datas
          this.tableData1= res.data.Datas.CodeReadList //表格数据
          this.showEdit = true
        }else{
          this.$message.error(res.msg)
        }
      })
      // this.form = JSON.parse(JSON.stringify(row))
      // this.showEdit = true;
    },
    exportAllDataEvent(){
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        ...this.formData,
        PageIndex:1,
        PageSize:this.pageParams.totalResult
      };
      GetAllWipQueryData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if(res.data.Datas.length){
            res.data.Datas.forEach(element => {
              element.CWORK_DAY=this.getTime(element.CWORK_DAY)
            }); 
              this.$refs.xTable.exportData({
                filename: 'WIP报表',
                type: 'xlsx',
                isHeader: true,
                isFooter: true,
                data: res.data.Datas,
                columnFilterMethod:(row, )=>{
                  if(row.$columnIndex==0||row.$columnIndex==11){
                    return false
                  }
                  return true
                }
            })
          }else{
            this.$message.error('暂无数据导出')
          }
          
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    cancel() {
      this.tableData1=[]
      this.particularsData={}
      this.showEdit = false;
    },
    GetAllPrinters(){
      GetAllPrinters().then(res=>{
        if(res.code == 200 && res.data.Success){
          this.machineOptions = res.data.Datas
        }else{
          this.$message.error(res.msg)
        }
      })
    },
    pageChange() {
      this.GetAllWipQueryData();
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
    GetAllWipQueryData() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        ...this.formData,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAllWipQueryData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if (res.data.Datas.length) {
            Object.keys(res.data.Datas[0]).forEach((item) => {
              let obj = {
                field: item,
                title: item,
                width: 120,
                align: "center",
              };
              this.columnList.push(obj);
            });
          }
          this.pageParams.totalResult = res.data.TotalRows;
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
      this.GetAllWipQueryData();
    },
    //重置
    reset() {

      this.loading = true;
      this.GetAllWipQueryData();
    },
   
  },
};
</script>
<style lang="scss" scoped>
.WIPQuery {
  .el-form-item__error {
    top: 55%;
  }
  .formItem{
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
