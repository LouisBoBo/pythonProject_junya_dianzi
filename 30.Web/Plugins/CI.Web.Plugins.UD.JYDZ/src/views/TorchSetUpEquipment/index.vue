<template>
  <!-- 四线检查结果 -->
  <div class="TorchSetUpEquipment">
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
      <vxe-column field="CMACHINE_AOI" min-width="150" title="AOI设备编号">
      </vxe-column>
      <vxe-column field="CMACHINE_CODE" min-width="150" title="复测机编号"></vxe-column>
      <vxe-column field="CITEM_NO" min-width="150" title="料号">
      </vxe-column>
      <vxe-column field="CSTAGE" width="150" title="类别">
      </vxe-column>
      <vxe-column field="CLOT" min-width="90" title="批次"></vxe-column>
      <vxe-column field="CLAYER" min-width="90" title="层别"></vxe-column>
      <vxe-column field="CLAYERS" min-width="90" title="正反面层别"></vxe-column>
      <vxe-column field="CBARCODE" min-width="90" title="板二维码"></vxe-column>
      <vxe-column field="CBOARDCOUNT" min-width="90" title="批次数量"></vxe-column>
      <vxe-column field="CBOARDIDX" min-width="90" title="板序号"></vxe-column>
      <vxe-column field="CSTARTTIME" min-width="90" title="开始检板时间"></vxe-column>
      <vxe-column field="CENDTIME" min-width="90" title="检板结束时间"></vxe-column>
      <vxe-column field="SETCOUNT" min-width="90" title="Set数量"></vxe-column>
      <vxe-column field="PCSCOUNT" min-width="90" title="Pcs数量"></vxe-column>
      <vxe-column field="ISLAYERA" min-width="150" title="是否A面">
        <template #default="{ row }">
          <span v-if="row.ISLAYERA == 1">否</span>
          <span v-else>是</span>
        </template>
      </vxe-column>
      <vxe-column field="ISSCRAP" min-width="90" title="是否报废">
        <template #default="{ row }">
          <span v-if="row.ISSCRAP == 1">否</span>
          <span v-else>是</span>
        </template>
      </vxe-column>
      <vxe-column field="DUAL" min-width="90" title="是否双面">
        <template #default="{ row }">
          <span v-if="row.DUAL == 1">否</span>
          <span v-else>是</span>
        </template>
      </vxe-column>
      <vxe-column field="CUSER_NAME" min-width="90" title="操作人员"></vxe-column>
      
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
      <vxe-column field="AOIID" min-width="100" title="缺陷ID">
      </vxe-column>
      <vxe-column field="AOICODE" min-width="100" title="AOI缺陷代码"></vxe-column>
      <vxe-column field="USERCODE" min-width="100" title="操作员确认的缺陷代码">
      </vxe-column>
      <vxe-column field="USERTEXT" width="100" title="操作员确认的缺陷名称">
      </vxe-column>
      <vxe-column field="STRIPIDTXT" min-width="100" title="缺陷所在SetID"></vxe-column>
      <vxe-column field="PIECEIDTXT" min-width="100" title="缺陷所在PcsID"></vxe-column>
      <vxe-column field="X" min-width="100" title="缺陷坐标X"></vxe-column>
      <vxe-column field="Y" min-width="100" title="缺陷坐标Y"></vxe-column>
      <vxe-column field="CONFIRMTIME" min-width="100" title="缺陷确认时间"></vxe-column>
      <vxe-column min-width="100" fixed="right" title="操作">
        <vxe-button status="primary" type="text" size="mini" @click="viewImage(row)">查看图片</vxe-button>
      </vxe-column>
    </vxe-table>
 <!-- 图片弹窗 -->
 <vxe-modal
                title="查看图片详情"
                v-model="showImgeModal"
                width="800" 
                height="550">
                <template #default>
                  <div style="display:flex;">
                    <el-image
                      style="width: calc(100% - 1.1em);margin-left: 1.1em;"
                      :src="imageValue"
                      :preview-src-list="[imageValue]"
                      >
                    </el-image>
                  </div>   
                </template>
          </vxe-modal>
  </div>
</template>
<script>
import {
  GetAllPrinters,
  Get_Overhaul_Data,
  Get_verhaul_Data_Dtl,
  GetUserRole,
} from "./Api";
import { getLocalStorageStore } from '@/util/setStore'
export default {
  name: "TorchSetUpEquipment",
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
      imageValue: false,
      showImgeModal:false,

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
      this.Get_verhaul_Data_Dtl()
    },
    Get_verhaul_Data_Dtl() {
      this.loading1 = true;
      const params = {
        "CID": this.rowObj.CID,
      };
      this.loading3 = true;
      Get_verhaul_Data_Dtl(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading1 = false;
      })
    },
    //  查看图片
    viewImage(row){
      this.showImgeModal = true
      this.imageValue = row.IMGPATH     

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
      Get_Overhaul_Data(params).then((res) => {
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
      this.Get_Overhaul_Data();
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
    Get_Overhaul_Data() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        // ...this.formData,
        'condition': this.formData.condition,
        "startTime": this.dataValue[0],
        "endTime": this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      Get_Overhaul_Data(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          if (this.tableData.length) {
            this.rowObj = this.tableData[0]
            this.Get_verhaul_Data_Dtl()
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
      this.Get_Overhaul_Data();
    },
    onSubmit1() {
      this.$refs.SubStandardDisposal.onSubmit()
    },
    //重置
    reset() {

      this.loading = true;
      this.Get_Overhaul_Data();
    },

  },
};
</script>
<style lang="scss" scoped>
.TorchSetUpEquipment {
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
