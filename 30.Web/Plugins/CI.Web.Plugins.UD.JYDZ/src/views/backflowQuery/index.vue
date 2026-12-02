<template>
  <!-- 不合格品申请 -->
  <div class="backflowQuery">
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
              <el-option label="全部" value="2"></el-option>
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
      <vxe-column title="详情" width="160" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">查看</el-button>
          <el-button type="text" @click="edit1(row)">关联</el-button>
          <!-- <el-button type="text" size="mini" @click="export_part(row, 'Excel')">导出Excel</el-button> -->
          <el-button type="text" size="mini" @click="export_part(row, 'Pdf')">导出pdf</el-button>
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
                :data="data"
                :data1="data1"
                ref="detailPage"
                :permissionsList="permissionsList"
                @cancel="cancel"
              >
              </detailPage>
            </el-tab-pane>
            <el-tab-pane label="流转信息" name="流转信息">
              <flow-info :bill-id="data.CID" ref="FlowInfo"></flow-info>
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
    <!-- 不合格品单弹窗 -->
    <vxe-modal
      v-model="showEdit1"
      v-if="showEdit1"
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
        <div style="padding: 20px 0" class="boxCard">
          <el-tabs type="border-card" v-model="activeName">
            <el-tab-pane label="基本信息" name="基本信息">
              <SubStandardDisposal
                :Rowdata="data1"
                :data1="data1"
                ref="SubStandardDisposal"
                :permissionsList="permissionsList"
                @cancel="cancel"
              >
              </SubStandardDisposal>
            </el-tab-pane>
            <el-tab-pane label="流转信息" name="流转信息">
              <flow-info :bill-id="data1.CID" ref="FlowInfo"></flow-info>
            </el-tab-pane>
          </el-tabs>
        </div>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <!-- <vxe-button status="primary" @click="onSubmit1('form')">提交</vxe-button> -->
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetBillDetail,
  GetBillDetail1,
  GetHasFinishedNodeList,
  GetProcessList,
  GetAllDefectiveData,
  ExportExcel,
  ExportPdf,
} from "./Api";
import moment from "moment";
import detailPage from "../backflowCardAdd/detailPage.vue";
import SubStandardDisposal from "../../components/SubStandardDisposal/SubStandardDisposal.vue";
import FlowInfo from "../components/flowInfo.vue";

export default {
  name: "backflowQuery",
  components: {
    detailPage,
    SubStandardDisposal,
    FlowInfo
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
      showEdit1: false, //不合格品单弹窗
      processList: [],
      formData: {
        processId: "",
        itemId: "",
        lotNo: "",
        finishStatus: "2",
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
    export_part(row, type) {
      const params = {
        Parameter: {
          id: row.CID,
        },
        TemplateNo: "返工流程卡",
      };
      // if (row.CSTATUS === 1) {
      //     this.$message.error('检验结果待审核,请审核后再导出该检验记录')
      // } else
      if (type == "Excel") {
        ExportExcel(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/vnd.ms-excel" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = "返工流程卡" + ".xls";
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
            link.download = "返工流程卡" + ".pdf";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      }
    },
    async getProcessList() {
      try {
        const res = await GetProcessList();
        if (res.code === 200 && res.data.Success) {
          this.processList = res.data.Datas;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      } catch (error) {
        console.error("获取工序列表失败:", error);
        this.$message.error("获取工序列表失败");
      }
    },
    edit(row) {
      // 重置弹窗数据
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
          const detailData = res.data.Datas;

          // 设置基础数据
          this.data = {
            CAPPLICANT_MAN_NAME: detailData.CAPPLY_NAME, // 申请人
            CAPPLICANT_TIME: detailData.CAPPLY_DATE, // 申请时间
            CFORM_NO: detailData.CNO, // 表单编号
            CCUSTOMER: detailData.CCUSTOMER, // 客户名称
            CITEM_NO: detailData.CITEM_NO, // 生产型号
            CLOT_NO: detailData.CLOT_NO, // Lot卡号
            CRESP_PROCESS_NAME: detailData.CRESP_PROCESS_NAME, // 责任工序
            CQTY: detailData.CQTY, // 数量
            CUNIT: detailData.CUNIT?.toUpperCase() || "PNL", // 单位
            CAREA: detailData.CAREA, // 面积
            CREASON: detailData.CREASON, // 返工原因
            CCURR_NODE: detailData.CCURR_NODE, // 当前节点
            CCURR_STATUS: detailData.CCURR_STATUS, // 当前状态
            CID: detailData.CID, // ID
            ExamineNode: detailData.ExamineNode, // 审核节点信息
          };

          // 设置完整数据
          this.data1 = {
            ...detailData,
            AttachList: detailData.AttachList || [], // 附件列表
            RecordList: detailData.RecordList || [], // 流转记录
            ReworkNodeList: detailData.ReworkNodeList || [], // 返工节点列表
          };

          // 处理附件列表
          if (this.data1.AttachList.length > 0) {
            this.data1.AttachList.forEach((item) => {
              item.name =
                item.CPATH.split("/")[item.CPATH.split("/").length - 1];
            });
          }

          // 设置流转记录
          this.tableData1 = this.data1.RecordList;

          // 设置返工流程列表
          this.reworkProcessList = this.data1.ReworkNodeList;

          this.title = "返工流程卡申请单";
          this.show = "2";
          this.showEdit = true;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    edit1(row) {
      this.data = { ...row };
      this.tableData1 = [];
      this.activeName = "基本信息";
      //console.log(row.CDEFECTIVE_ID)
      GetBillDetail1(row.CDEFECTIVE_ID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // this.permissionsList = res.data.Datas.map(imte => imte.CROLE_CODE)
          this.data1 = res.data.Datas;
          this.title = "不合格品处理";
          this.data.CCURR_NODE = 1;
          this.showEdit1 = true;
        } else {
          this.$message.error(res.data.Content);
        }
      });
      GetHasFinishedNodeList({ billId: row.CDEFECTIVE_ID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    cancel() {
      this.data = {};
      this.showEdit = false;
      this.showEdit1 = false;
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
        FinishStatus: this.formData.finishStatus,
        LoginUserName: localStorage.getItem("userInfo")
          ? JSON.parse(localStorage.getItem("userInfo")).CUSER_NAME
          : "",
        ProcessName: this.formData.processId
          ? this.processList.find((p) => p.CID === this.formData.processId)
              ?.CPROCESS_NAME || ""
          : "",
        ItemNo: this.formData.itemId,
        LotNo: this.formData.lotNo,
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
.backflowQuery {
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
