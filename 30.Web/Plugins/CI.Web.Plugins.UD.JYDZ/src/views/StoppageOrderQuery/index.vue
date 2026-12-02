<template>
  <!-- 不合格品申请 -->
  <div class="StoppageOrderQuery">
    <div class="toolbarCla">
      <vxe-form :data="formData" title-align="right" title-colon>
        <vxe-form-item title="日期" field="date">
          <template #default>
            <el-date-picker
              style="width: 240px"
              size="mini"
              v-model="dataValue"
              :clearable="false"
              type="daterange"
              start-placeholder="开始日期"
              range-separator="至"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd"
            >
            </el-date-picker>
          </template>
        </vxe-form-item>
        <vxe-form-item title="发生部门" field="occurProcessName">
          <template #default>
            <el-select
              style="width: 120px"
              size="mini"
              v-model="formData.occurProcessName"
              placeholder="全部"
              clearable
            >
              <el-option label="全部" value=""></el-option>
              <el-option
                v-for="item in deptList"
                :key="item.CID"
                :label="item.CORG_NAME"
                :value="item.CORG_NAME"
              >
              </el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="生产料号" field="itemNo">
          <template #default>
            <el-input
              style="width: 120px"
              size="mini"
              v-model="formData.itemNo"
              placeholder="请输入料号"
              clearable
            >
            </el-input>
          </template>
        </vxe-form-item>
        <vxe-form-item title="暂停种类" field="category">
          <template #default>
            <el-select
              style="width: 120px"
              size="mini"
              v-model="formData.category"
              placeholder="全部"
              clearable
            >
              <el-option label="全部" value=""></el-option>
              <el-option
                v-for="item in defectiveClassList"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="完成情况" field="finishStatus">
          <template #default>
            <el-select
              style="width: 120px"
              size="mini"
              v-model="formData.finishStatus"
              placeholder="全部"
              clearable
            >
              <el-option label="全部" value="2"></el-option>
              <el-option label="未完成" value="0"></el-option>
              <el-option label="已完成" value="1"></el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="发生原因" field="stopDesc">
          <template #default>
            <el-input
              style="width: 120px"
              size="mini"
              v-model="formData.stopDesc"
              placeholder="请输入发生原因"
              clearable
            >
            </el-input>
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <template #default>
            <div class="btn-group">
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-search"
                @click="onSubmit"
                >查询</vxe-button
              >
            </div>
          </template>
        </vxe-form-item>
      </vxe-form>
    </div>
    <vxe-table
      ref="xTable"
      :data="tableData"
      :loading="loading"
      :checkbox-config="{ reserve: true }"
      :edit-config="{ trigger: 'click', mode: 'cell' }"
      align="center"
      border
      stripe
      highlight-hover-row
      show-overflow
    >
      <vxe-column type="seq" width="60" title="序号"></vxe-column>
      <vxe-column field="CNO" title="表单编号" width="160"></vxe-column>
      <vxe-column field="CAPPLY_NAME" title="申请人" width="100"></vxe-column>
      <vxe-column field="CAPPLY_DATE" title="日期" width="160">
        <template #default="{ row }">
          {{ row.CAPPLY_DATE ? row.CAPPLY_DATE.split(" ")[0] : "" }}
        </template>
      </vxe-column>
      <vxe-column field="CCURR_NODE" title="当前环节" width="120"></vxe-column>
      <vxe-column
        field="CCATEGORY_NAME"
        title="暂停种类"
        width="100"
      ></vxe-column>
      <vxe-column
        field="COCCUR_PROCESS_NAME"
        title="发生部门"
        width="120"
      ></vxe-column>
      <vxe-column
        field="CITEM_NOS"
        title="受影响生产产品"
        width="200"
      ></vxe-column>
      <vxe-column field="CQTY" title="批量数" width="100"></vxe-column>
      <vxe-column field="CNG_QTY" title="不良数" width="100"></vxe-column>
      <vxe-column field="CNG_RATE" title="不良率" width="100">
        <template #default="{ row }"> {{ row.CNG_RATE }}% </template>
      </vxe-column>
      <vxe-column field="CIS_FINISH" title="完成情况" width="100">
        <template #default="{ row }">
          {{ row.CIS_FINISH === 0 ? "未完成" : "已完成" }}
        </template>
      </vxe-column>
      <vxe-column title="详情" width="120" fixed="right">
        <template #default="{ row }">
          <vxe-button type="text" status="primary" @click="handleDetail(row)"
            >查看</vxe-button
          >
          <el-button type="text" size="mini" @click="export_part(row, 'Pdf')"
            >导出pdf</el-button
          >
        </template>
      </vxe-column>
    </vxe-table>

    <vxe-pager
      align="right"
      size="small"
      @page-change="pageChange"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :total="Number(pageParams.totalResult)"
      :layouts="[
        'PrevJump',
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'NextJump',
        'Sizes',
        'FullJump',
        'Total',
      ]"
    >
    </vxe-pager>

    <vxe-modal
      v-model="showEdit"
      v-if="showEdit"
      width="90%"
      height="90%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <div style="padding: 20px 0" class="boxCard" v-if="show == '2'">
          <el-tabs type="border-card" v-model="activeName">
            <el-tab-pane label="基本信息" name="基本信息">
              <detailPage
                :formData="{
                  basicInfo: data,
                  detailInfo: data1,
                  attachments: data1?.AttachList || [],
                  flowInfo: {
                    NodeList: data1?.NodeList || [],
                  },
                }"
                :permissionsList="permissionsList"
                @cancel="cancel"
              >
              </detailPage>
            </el-tab-pane>
            <el-tab-pane label="流转信息" name="流转信息">
              <flow-info :bill-id="data.CID"></flow-info>
            </el-tab-pane>
          </el-tabs>
        </div>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit1('1')"
            >保存</vxe-button
          >
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit1('2')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetBillDetail,
  GetHasFinishedNodeList,
  GetAllDefectiveData,
  ExportExcel,
  ExportPdf,
} from "./Api";
import { GetAllOrganization } from "../StoppageOrderAdd/Api";
import moment from "moment";
import detailPage from "../StoppageOrderAdd/detailPage.vue";
import FlowInfo from "../components/flowInfo.vue";
export default {
  name: "StoppageOrderQuery",
  components: {
    detailPage,
    FlowInfo,
  },
  data() {
    return {
      loading: false,
      tableData: [],
      activeName: "基本信息",
      dataValue: [
        moment().subtract(1, "months").format("YYYY-MM-DD"),
        moment().format("YYYY-MM-DD"),
      ],
      data: {},
      data1: {},
      show: "",
      title: "",
      showEdit: false,
      deptList: [],
      formData: {
        occurProcessName: "",
        itemNo: "",
        stopDesc: "",
        category: "",
        finishStatus: "2",
      },
      defectiveClassList: [
        { value: "01", label: "参数异常" },
        { value: "02", label: "品质异常" },
        { value: "03", label: "设备异常" },
        { value: "04", label: "客户原因" },
      ],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      permissionsList: [],
    };
  },
  created() {
    this.getDeptList();
  },
  mounted() {
    this.onSubmit();
  },
  methods: {
    export_part(row, type) {
      const params = {
        Parameter: {
          id: row.CID,
        },
        TemplateNo: "停产通知单",
      };
      if (type == "Excel") {
        ExportExcel(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/vnd.ms-excel" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = "停产通知单" + ".xls";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      } else {
        ExportPdf(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/pdf" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = "停产通知单" + ".pdf";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      }
    },
    async getDeptList() {
      try {
        const res = await GetAllOrganization({ condition: "" });
        if (res.code === 200) {
          this.deptList = res.data.Datas || [];
        }
      } catch (error) {
        console.error("获取部门列表失败:", error);
      }
    },
    async handleDetail(row) {
      try {
        const [detailRes, nodeRes] = await Promise.all([
          GetBillDetail(row.CID),
          GetHasFinishedNodeList({ billId: row.CID }),
        ]);

        if (detailRes.code === 200 && detailRes.data.Success) {
          this.data = detailRes.data.Datas;
          this.data1 = detailRes.data.Datas;
          this.title = "基本信息";
          this.show = "2";
          this.showEdit = true;
        } else {
          this.$message.error(detailRes.data.Content || detailRes.msg);
        }
      } catch (error) {
        console.error("获取详情失败:", error);
        this.$message.error("获取详情失败");
      }
    },
    edit(row) {
      this.resetFormData();
      this.handleDetail(row);
    },
    resetFormData() {
      this.formData = {
        occurProcessName: "",
        itemNo: "",
        stopDesc: "",
        category: "",
        finishStatus: "2",
      };
      this.data = {};
      this.data1 = {};
      this.activeName = "基本信息";
    },
    cancel() {
      this.resetFormData();
      this.onSubmit();
      this.showEdit = false;
    },
    pageChange() {
      this.GetAllDefectiveData();
    },
    GetAllDefectiveData() {
      const params = {
        SDate: this.dataValue[0],
        EDate: this.dataValue[1],
        FinishStatus: this.formData.finishStatus,
        PageSize: this.pageParams.pageSize,
        PageIndex: this.pageParams.currentPage,
        ProcessName: this.formData.occurProcessName,
        ItemNo: this.formData.itemNo,
        StopDesc: this.formData.stopDesc,
        Category: this.formData.category,
      };

      GetAllDefectiveData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
        this.loading = false;
      });
    },
    onSubmit() {
      this.loading = true;
      this.GetAllDefectiveData();
    },
  },
};
</script>
<style lang="scss" scoped>
.StoppageOrderQuery {
  padding: 5px 10px 10px 10px;
  background: #fff;

  .toolbarCla {
    padding: 4px;
    background: #fff;
    margin-bottom: 8px;

    :deep(.vxe-form) {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 4px;

      .vxe-form--item {
        margin: 0;
        padding: 0 4px;

        .vxe-form--item-title {
          padding-right: 4px;
          color: #606266;
        }
      }

      .btn-group {
        display: flex;
        gap: 8px;
        margin-left: 8px;
      }
    }

    :deep(.el-input__inner) {
      height: 28px;
      line-height: 28px;
    }

    :deep(.el-range-editor--mini) {
      .el-range-input {
        height: 26px;
        line-height: 26px;
      }
    }
  }

  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 350px);
  }

  .boxCard {
    :deep(.vxe-table--body-wrapper) {
      height: calc(100vh - 325px);
    }
  }

  :deep(.vxe-modal--wrapper .vxe-modal--content) {
    padding: 0 1em;
  }

  .vxe-table--render-default .vxe-body--column > .vxe-cell {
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
