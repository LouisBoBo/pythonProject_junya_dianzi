<template>
  <!-- 不合格品申请 -->
  <div class="backflowCardAdd">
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
        <vxe-form-item title="责任工序" field="processId">
          <template #default>
            <el-select
              style="width: 120px"
              size="mini"
              v-model="formData.processId"
              placeholder="全部"
              clearable
            >
              <el-option label="全部" value=""></el-option>
              <el-option
                v-for="item in processList"
                :key="item.CID"
                :label="item.CPROCESS_NAME"
                :value="item.CID"
              >
              </el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="料号" field="itemId">
          <template #default>
            <el-input
              style="width: 120px"
              size="mini"
              v-model="formData.itemId"
              placeholder="请输入料号"
              clearable
            >
            </el-input>
          </template>
        </vxe-form-item>
        <vxe-form-item title="Lot卡号" field="lotNo">
          <template #default>
            <el-input
              style="width: 150px"
              size="mini"
              v-model="formData.lotNo"
              placeholder="请输入Lot卡号"
              clearable
            >
            </el-input>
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
              <el-option label="全部" value=""></el-option>
              <el-option label="未完成" value="0"></el-option>
              <el-option label="已完成" value="1"></el-option>
            </el-select>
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
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-plus"
                @click="Add"
                >新增</vxe-button
              >
              <vxe-button status="primary" size="mini" @click="viewImage"
                >流程图</vxe-button
              >
            </div>
          </template>
        </vxe-form-item>
      </vxe-form>
    </div>
    <vxe-table
      ref="xTable"
      border
      align="center"
      show-overflow
      keep-source
      :loading="loading"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
    >
      <vxe-column type="seq" title="序号" width="60"></vxe-column>
      <vxe-column field="CNO" title="表单编号" width="160"></vxe-column>
      <vxe-column field="CAPPLY_NAME" title="申请人" width="100"></vxe-column>
      <vxe-column field="CAPPLY_DATE" title="日期" width="160">
        <template #default="{ row }">
          {{ row.CAPPLY_DATE ? row.CAPPLY_DATE.split(" ")[0] : "" }}
        </template>
      </vxe-column>
      <vxe-column field="CCUSTOMER" title="客户名称" width="120"></vxe-column>
      <vxe-column field="CLOT_NO" title="Lot卡号" width="160"></vxe-column>
      <vxe-column field="CITEM_NO" title="生产型号" width="160"></vxe-column>
      <vxe-column
        field="CRESP_PROCESS_NAME"
        title="责任工序"
        width="120"
      ></vxe-column>
      <vxe-column field="CQTY" title="数量" width="80">
        <template #default="{ row }"> {{ row.CQTY }} {{ row.CUNIT }} </template>
      </vxe-column>
      <vxe-column field="CAREA" title="面积" width="80">
        <template #default="{ row }"> {{ row.CAREA }} FT² </template>
      </vxe-column>
      <vxe-column field="CCURR_STATUS" title="当前状态" width="100">
        <template #default="{ row }">
          {{
            row.CCURR_STATUS === 0
              ? "未提交"
              : row.CCURR_STATUS === 1
              ? "审批中"
              : "审批完成"
          }}
        </template>
      </vxe-column>
      <vxe-column field="CCURR_NODE" title="当前环节" width="100"></vxe-column>
      <vxe-column field="CREASON" title="返工原因" min-width="120"></vxe-column>
      <vxe-column title="详情" width="120" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">查看</el-button>
          <el-button
            type="text"
            v-if="row.CCURR_STATUS === 0"
            @click="edit1(row)"
            >提交</el-button
          >
          <el-button
            type="text"
            v-if="row.CCURR_NODE === '审批退回'"
            @click="edit1(row)"
            >重新提交</el-button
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
    <!-- 流程图弹窗 -->
    <vxe-modal
      title="查看流程图"
      v-model="showImgeModal"
      width="800"
      height="400"
    >
      <template #default>
        <el-image
          style="max-height: 100%; margin-right: 10px"
          :src="Imgesrc"
          :preview-src-list="[Imgesrc]"
        >
        </el-image>
      </template>
    </vxe-modal>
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
                :data="data"
                :data1="data1"
                ref="detailPage"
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
        <backflowCardAdd1
          v-if="show == '1'"
          :data="data"
          :data1="data1"
          ref="backflowCardAdd1"
          :permissionsList="permissionsList"
          @cancel="cancel"
        >
        </backflowCardAdd1>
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
  GetAllDefectiveData,
  GetBillDetail,
  GetHasFinishedNodeList,
  GetProcessList,
} from "./Api";
import moment from "moment";
import detailPage from "./detailPage.vue";
import backflowCardAdd1 from "./backflowCardAdd1.vue";
import FlowInfo from "../components/flowInfo.vue";

export default {
  name: "backflowCardAdd",
  components: {
    detailPage,
    backflowCardAdd1,
    FlowInfo,
  },
  data() {
    return {
      loading: false,
      tableData: [],
      tableData1: [],
      activeName: "基本信息",
      dataValue: [
        moment().subtract(1, "months").format("YYYY-MM-DD"),
        moment().format("YYYY-MM-DD"),
      ],
      data1: {},
      show: "",
      title: "",
      showEdit: false,
      processList: [],
      formData: {
        processId: "",
        itemId: "",
        lotNo: "",
        finishStatus: "",
      },
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      data: {},
      permissionsList: [],
      Imgesrc: `${process.env.BASE_URL}Images/返工流程图.png`, //流程图地址
      showImgeModal: false,
    };
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.getProcessList();
  },
  mounted() {
    this.onSubmit();
  },
  methods: {
    viewImage() {
      this.showImgeModal = true;
    },
    getProcessList() {
      GetProcessList("").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.processList = res.data.Datas;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    edit(row) {
      this.formData = {
        processId: "",
        itemId: "",
        lotNo: "",
      };
      this.data = {};
      this.data1 = {};
      this.NodeList = [];
      this.activeName = "基本信息";

      GetBillDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.data1 = res.data.Datas;
          this.data = {
            ...this.data,
            ...res.data.Datas,
          };
          this.title = "返工流程卡申请单";
          this.show = "2";
          this.showEdit = true;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
      GetHasFinishedNodeList({ billId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    edit1(row) {
      this.data = row;
      this.activeName = "基本信息";
      GetBillDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          const detailData = res.data.Datas;
          // 构造表单需要的数据结构
          const formData = {
            CID: detailData.CID,
            CFORM_NO: detailData.CNO,
            CCUSTOMER_NAME: detailData.CCUSTOMER,
            CLOT_NO: detailData.CLOT_NO,
            CPRODUCT_MODEL: detailData.CITEM_NO,
            CPROCESS_NAME: detailData.CRESP_PROCESS_NAME,
            NQTY: detailData.CQTY,
            CUNIT: detailData.CUNIT?.toUpperCase() || "PNL",
            NAREA: detailData.CAREA,
            CRETURN_REASON: detailData.CREASON,
            CAPPLICANT_MAN_NAME: detailData.CAPPLY_NAME,
            CAPPLICANT_TIME: detailData.CAPPLY_DATE,
            CCURR_NODE: "",
            CCURR_STATUS: detailData.CCURR_STATUS,
          };

          this.data = formData;
          this.data1 = {
            ...detailData,
            AttachList: detailData.AttachList || [],
          };

          this.title = "返工流程卡申请单";
          this.show = "1";
          this.showEdit = true;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
      GetHasFinishedNodeList({ billId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    Add() {
      this.data = {};
      this.data1 = {};
      this.title = "返工流程卡申请";
      this.show = "1";
      this.showEdit = true;
    },
    cancel() {
      this.data = {};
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
        PageSize: this.pageParams.pageSize,
        PageIndex: this.pageParams.currentPage,
        FinishStatus: this.formData.finishStatus || "2",
        LoginUserName: localStorage.getItem("userInfo")
          ? JSON.parse(localStorage.getItem("userInfo")).CUSER_NAME
          : "",
        ProcessName: this.formData.processId
          ? this.processList.find((p) => p.CID === this.formData.processId)
              ?.CPROCESS_NAME || ""
          : "",
        ItemNo: this.formData.itemId || "",
        LotNo: this.formData.lotNo || "",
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
    onSubmit1(Mode) {
      this.$refs.backflowCardAdd1.onSubmit(Mode);
    },
  },
};
</script>
<style lang="scss" scoped>
.backflowCardAdd {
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
