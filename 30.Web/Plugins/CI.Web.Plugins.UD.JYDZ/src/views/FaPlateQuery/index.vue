<template>
  <div class="main-container">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <vxe-form title-align="right" title-colon>
          <vxe-form-item title="日期" :item-render="{}">
            <template #default>
              <el-date-picker style="width: 240px" size="mini" v-model="dataValue" type="daterange" value-format="yyyy-MM-dd" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"></el-date-picker>
            </template>
          </vxe-form-item>
          <vxe-form-item title="完成情况" :item-render="{}">
            <template #default>
              <el-select v-model="formData.FinishStatus" size="mini" style="width: 100px">
                <el-option label="全部" value="2"></el-option>
                <el-option label="未完成" value="0"></el-option>
                <el-option label="已完成" value="1"></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="单号" :item-render="{}">
            <template #default>
              <el-input v-model="formData.BillNo" size="mini" clearable style="width: 150px" placeholder="请输入单号" @keyup.enter.native="onSubmit"></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="生产型号" :item-render="{}">
            <template #default>
              <el-input v-model="formData.ItemNo" size="mini" clearable style="width: 150px" placeholder="请输入产品型号" @keyup.enter.native="onSubmit"></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="客户名称" :item-render="{}">
            <template #default>
              <el-input v-model="formData.CustomerCode" size="mini" clearable style="width: 150px" placeholder="请输入客户名称" @keyup.enter.native="onSubmit"></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="发起人" :item-render="{}">
            <template #default>
              <el-input v-model="formData.ApplyName" size="mini" clearable style="width: 120px" placeholder="请输入发起人" @keyup.enter.native="onSubmit"></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="当前环节" :item-render="{}">
            <template #default>
              <el-select v-model="formData.CurrNode" size="mini" clearable style="width: 140px" placeholder="请选择当前环节">
                <el-option v-for="item in nodes" :key="item" :label="item" :value="item"></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :item-render="{}">
            <template #default>
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>
    <div class="table-area">
      <vxe-table
        size="small"
        height="100%"
        border
        align="center"
        show-overflow
        resizable
        :loading="loading"
        :resize-config="{ refreshDelay: 0 }"
        :row-config="{ keyField: 'CID', isHover: true, isCurrent: true }"
        :data="tableData"
      >
        <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
        <vxe-column field="CBILL_NO" title="单号" min-width="120"></vxe-column>
        <vxe-column field="CITEM_NO" title="生产型号" min-width="140"></vxe-column>
        <vxe-column field="CCUSTOMER_NAME" title="客户名称" min-width="140"></vxe-column>
        <vxe-column field="CAPPLICANT_NAME" title="发起人" min-width="80"></vxe-column>
        <vxe-column field="CAPPLICANT_DEPT" title="发起单位" min-width="120"></vxe-column>
        <vxe-column field="CAPPLY_TIME" title="发起时间" min-width="140">
          <template #default="{ row }">{{ formatTime(row.CAPPLY_TIME) }}</template>
        </vxe-column>
        <vxe-column field="CCURR_NODE" title="当前环节" min-width="100"></vxe-column>
        <vxe-column field="CSTATUS" title="状态" min-width="80"></vxe-column>
        <vxe-column title="操作" width="80" fixed="right">
          <template #default="{ row }">
            <el-button type="text" style="border:0;background:none !important;" @click="openDetail(row)">查看</el-button>
            <!--<el-button size="small" type="text" style="border:0;background:none !important;" @click="exportPdf(row)">导出到Pdf</el-button>-->
          </template>
        </vxe-column>
      </vxe-table>
    </div>
    <div class="pager-area">
      <vxe-pager align="right" size="mini" :current-page.sync="pageParams.currentPage" :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'Sizes', 'Total']" @page-change="onSubmit"></vxe-pager>
    </div>

    <vxe-modal class-name="fa-fill-modal" v-model="showEdit" width="1000" title="查看电镀FA记录表">
      <div class="detail-modal">
        <el-tabs class="detail-tabs" type="border-card" v-model="activeName">
          <el-tab-pane label="基本信息" name="基本信息">
            <FaPlateForm ref="faForm" mode="view"></FaPlateForm>
          </el-tab-pane>
          <el-tab-pane label="流转信息" name="流转信息">
            <div class="log-pane">
              <div style="height:100%;">
                <vxe-table
                  border
                  auto-resize
                  resizable
                  show-overflow
                  align="center"
                  size="small"
                  height="100%"
                  :scroll-y="{ enabled: true, gt: 100 }"
                  :resize-config="{ refreshDelay: 0 }"
                  :row-config="{ isHover: true, isCurrent: false }"
                  :data="logs"
                >
                  <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
                  <vxe-column field="CNODE_NAME" title="环节" min-width="120"></vxe-column>
                  <vxe-column field="CACTION_TYPE" title="动作" width="80"></vxe-column>
                  <vxe-column field="CTO_NODE" title="流向" min-width="120"></vxe-column>
                  <vxe-column field="CACTOR_NAME" title="操作人" width="100"></vxe-column>
                  <vxe-column field="CACTION_TIME" title="时间" width="160">
                    <template #default="{ row }">{{ formatTime(row.CACTION_TIME) }}</template>
                  </vxe-column>
                  <vxe-column field="CREMARK" title="意见" min-width="200"></vxe-column>
                </vxe-table>
              </div>
            </div>
          </el-tab-pane>
        </el-tabs>
        <div class="tab-actions">
          <el-button type="primary" size="mini" icon="el-icon-printer" v-print="printConfig">打印</el-button>
        </div>
      </div>
    </vxe-modal>
  </div>
</template>

<script>
import moment from "moment";
import FaPlateForm from "@/components/FaPlateRecord/FaPlateForm.vue";
import { GetQueryList, GetDetail } from "./Api";

/**
 * 电镀FA查询。整张表只读，和流转信息分开展示。
 */
export default {
  name: "FaPlateQuery",
  components: { FaPlateForm },
  data() {
    return {
      loading: false,
      tableData: [],
      dataValue: [],
      formData: { FinishStatus: "2", ItemNo: "", BillNo: "", CustomerCode: "", ApplyName: "", CurrNode: "" },
      pageParams: { currentPage: 1, pageSize: 20, totalResult: 0 },
      showEdit: false,
      activeName: "基本信息",
      logs: [],
      nodes: ["工艺部申请", "电镀IPQC", "化验室", "蚀刻IPQC", "中测AOI", "工艺工程师审核", "品质工程师确认", "已完成"],
      printConfig: {
        id: 'printArea',
        standard: 'html5',
        extraHead: `
          <style>
            @media print {
              @page {
                size: auto;
                margin: 0mm;
              }
              body {
                margin: 0;
                padding: 0;
              }
              .fa-sheet {
                border: none !important;
              }
            }
          </style>
        `
      }
    };
  },
  created() {
    this.dataValue = [moment().subtract(1, "months").format("YYYY-MM-DD"), moment().format("YYYY-MM-DD")];
  },
  mounted() {
    this.onSubmit();
  },
  methods: {
    /**
     * 按条件查询全部记录。
     */
    onSubmit() {
      this.loading = true;

      let startTime = null;
      let endTime = null;
      if(Array.isArray(this.dataValue)) {
        if(this.dataValue.length > 0) {
          startTime = this.dataValue[0];
        }
        if(this.dataValue.length > 1) {
          endTime = this.dataValue[1];
        }
      }
      GetQueryList({
        StartTime: startTime,
        EndTime: endTime,
        FinishStatus: this.formData.FinishStatus,
        ItemNo: this.formData.ItemNo,
        BillNo: this.formData.BillNo,
        CustomerCode: this.formData.CustomerCode,
        ApplyName: this.formData.ApplyName,
        CurrNode: this.formData.CurrNode,
        PageIndex: this.pageParams.currentPage,
        PageSize: this.pageParams.pageSize,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas || [];
          this.pageParams.totalResult = parseInt(res.data.TotalRows);
        } else {
          this.$message.error(res.data.Content);
        }
      }).finally(() => {
        this.loading = false;
      });
    },
    /**
     * 查看整张表的填写情况，不能修改。
     * @param {Object} row 列表行
     */
    openDetail(row) {
      GetDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.logs = res.data.Datas.Logs || [];
          this.activeName = "基本信息";
          this.showEdit = true;
          this.$nextTick(() => this.$refs.faForm.setData(res.data.Datas));
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    /**
     * 导出到Pdf
     * @param {Object} row 列表行
     */
    exportPdf(row) {

    },
    /**
     * 格式化时间。
     * @param {String} value 时间
     * @returns {String} yyyy-MM-dd HH:mm:ss
     */
    formatTime(value) {
      return value ? moment(value).format("YYYY-MM-DD HH:mm:ss") : "";
    }
  }
};
</script>

<style lang="scss" scoped>
::v-deep .vxe-table--header-border-line {
  border-width: 0 !important;
}

::v-deep .fa-fill-modal .vxe-modal--box {
  height: calc(100% - 30px);
}
::v-deep .fa-fill-modal .vxe-modal--content {
  padding: 0;
}
::v-deep .fa-fill-modal .vxe-modal--body {
  min-height: 0;
  overflow: hidden;
}
::v-deep .fa-fill-modal .vxe-modal--content {
  height: 100%;
  min-height: 0;
  overflow: hidden !important;
}
.detail-modal {
  position: relative;
  display: flex;
  flex-direction: column;
  height: 100%;
  overflow: hidden;
}
.tab-actions {
  position: absolute;
  right: 26px;
  top: 15px;
  height: 39px;
  display: flex;
  align-items: center;
}
.detail-tabs {
  flex: 1;
  min-height: 0;
  margin: 15px;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}
::v-deep .detail-tabs > .el-tabs__header {
  flex: none;
}
::v-deep .detail-tabs > .el-tabs__content {
  flex: 1;
  min-height: 0;
  padding: 0;
  overflow: hidden;
}
::v-deep .detail-tabs .el-tab-pane {
  height: 100%;
  overflow: hidden;
}
.log-pane {
  height: 100%;
  padding: 12px;
  box-sizing: border-box;
  overflow: hidden;
}

::v-deep .vxe-form .vxe-form--wrapper {
  gap: 6px 0;
}
::v-deep .vxe-form .vxe-form--item {
  padding: 0 10px 0 0;
}
::v-deep .vxe-form .vxe-form--item-inner {
  min-height: 0;
}

.main-container {
  display: flex;
  flex-direction: column;
  height: calc(100vh - 122px);
  background: #fff;
  overflow: hidden;

  .toolbarCla {
    padding: 10px;
    .vxe-toolbar--wrapper,
    .vxe-toolbar--buttons,
    .vxe-toolbar--tools {
      flex-wrap: wrap;
    }
  }

  .table-area {
    flex: 1;
    min-height: 0;
    padding: 0 10px;
  }

  .pager-area {
    height: auto;
    padding: 2px 10px;
  }
}
</style>