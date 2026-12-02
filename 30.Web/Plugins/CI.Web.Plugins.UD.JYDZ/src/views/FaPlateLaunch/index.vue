<template>
  <div class="main-container">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <vxe-form :data="formData" title-align="right" title-colon>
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
          <vxe-form-item :item-render="{}">
            <template #default>
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
              <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="addRow">申请</vxe-button>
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
        <vxe-column title="操作" width="100" fixed="right">
          <template #default="{ row }">
            <el-button v-if="row.CCURR_NODE == '工艺部申请'" type="text" style="border:0;background:none !important;" @click="openDetail(row, true)">编辑</el-button>
            <el-button type="text" style="border:0;background:none !important;" @click="openDetail(row, false)">查看</el-button>
          </template>
        </vxe-column>
      </vxe-table>
    </div>
    <div class="pager-area">
      <vxe-pager align="right" size="mini" :current-page.sync="pageParams.currentPage" :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'Sizes', 'Total']" @page-change="onSubmit"></vxe-pager>
    </div>

    <vxe-modal class-name="fa-fill-modal" v-model="showApply" width="1000" title="发起电镀FA记录">
      <div style="display:flex;flex-direction:column;height:100%;">
        <FaPlateForm style="flex:1;" ref="applyForm" mode="launch"></FaPlateForm>
        <div class="detail-actions">
          <el-button size="small" @click="save(false, 'applyForm')">保存</el-button>
          <el-button size="small" type="primary" @click="save(true, 'applyForm')">提交</el-button>
        </div>
      </div>
    </vxe-modal>

    <vxe-modal class-name="fa-fill-modal" v-model="showDetail" width="1000" :title="editable ? '编辑电镀FA记录表' : '查看电镀FA记录表'">
      <div class="detail-modal">
        <el-tabs class="detail-tabs" type="border-card" v-model="activeName">
          <el-tab-pane label="基本信息" name="基本信息">
            <FaPlateForm ref="detailForm" :mode="editable ? 'launch' : 'view'"></FaPlateForm>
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
        <div v-if="editable" class="detail-actions">
          <el-button size="small" @click="save(false, 'detailForm')">保存</el-button>
          <el-button size="small" type="primary" @click="save(true, 'detailForm')">提交</el-button>
        </div>
      </div>
    </vxe-modal>
  </div>
</template>

<script>
import moment from "moment";
import FaPlateForm from "@/components/FaPlateRecord/FaPlateForm.vue";
import { GetMyList, GetDetail, SaveLaunch } from "./Api";

/**
 * 电镀FA申请页。点申请只打开表单；点已有记录才看流转信息。
 */
export default {
  name: "FaPlateLaunch",
  components: { FaPlateForm },
  data() {
    return {
      loading: false,
      tableData: [],
      dataValue: [],
      formData: { FinishStatus: "2" },
      pageParams: { currentPage: 1, pageSize: 20, totalResult: 0 },
      showApply: false,
      showDetail: false,
      editable: false,
      activeName: "基本信息",
      logs: [],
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
     * 查询我申请的记录。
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
      GetMyList({
        StartTime: startTime,
        EndTime: endTime,
        FinishStatus: this.formData.FinishStatus,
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
     * 打开空白申请表，不带流转选项卡。
     */
    addRow() {
      this.showApply = true;
      this.$nextTick(() => this.$refs.applyForm.setData(null));
    },
    /**
     * 打开已有记录。工艺部申请节点可以继续改。
     * @param {Object} row 列表行
     * @param {Boolean} edit 是否编辑
     */
    openDetail(row, edit) {
      GetDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.editable = edit;
          this.logs = res.data.Datas.Logs || [];
          this.activeName = "基本信息";
          this.showDetail = true;
          this.$nextTick(() => this.$refs.detailForm.setData(res.data.Datas));
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    /**
     * 保存草稿或提交到电镀IPQC。
     * @param {Boolean} submit 是否提交
     * @param {String} refName 表单引用
     */
    save(submit, refName) {
      const run = () => {
        const data = this.$refs[refName].getData();
        data.Submit = submit;
        SaveLaunch(data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content || "成功");
            this.showApply = false;
            this.showDetail = false;
            this.onSubmit();
          } else {
            this.$message.error(res.data.Content);
          }
        });
      };
      if (!submit) {
        run();
        return;
      }
      this.$confirm("确认提交到电镀IPQC？", "提示", { type: "warning" })
        .then(run)
        .catch(() => {});
    },
    /**
     * 格式化时间。
     * @param {String} value 时间
     * @returns {String} yyyy-MM-dd HH:mm:ss
     */
    formatTime(value) {
      return value ? moment(value).format("YYYY-MM-DD HH:mm:ss") : "";
    },
  },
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
  display: flex;
  flex-direction: column;
  height: 100%;
  overflow: hidden;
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
.detail-actions {
  text-align: right;
  padding: 8px 15px;
  border-top: 1px solid #ebebeb;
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