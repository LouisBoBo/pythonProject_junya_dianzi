<template>
  <!-- 不合格品申请 -->
  <div class="MaintenancePlans">
    <div
      style="
        margin-top: 20px;
        display: flex;
        justify-content: flex-end;
        align-items: center;
      "
    >
      <vxe-form :data="formData" title-align="right" title-colon align="right">
        <!-- 关键字输入框 -->
        <vxe-form-item title="保养计划" field="lotNo">
          <template #default>
            <el-select
              style="width: 180px"
              size="mini"
              v-model="temType"
              placeholder="请选择要制作的保养计划"
              clearable
            >
              <el-option
                v-for="item in areaData"
                :key="item.CID"
                :label="item.CAREA_NAME"
                :value="item.CID"
              ></el-option>
            </el-select>
          </template>
        </vxe-form-item>

        <!-- 关键字输入框 -->
        <vxe-form-item title="关键字" field="lotNo">
          <template #default>
            <el-input
              style="width: 180px"
              size="mini"
              v-model="condition"
              placeholder="请输入查询关键字"
              clearable
            ></el-input>
          </template>
        </vxe-form-item>

        <!-- 日期选择器 -->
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
            ></el-date-picker>
          </template>
        </vxe-form-item>

        <!-- 按钮组 -->
        <vxe-form-item>
          <template #default>
            <div
              class="btn-group"
              style="display: flex; justify-content: flex-end"
            >
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-search"
                @click="onSubmit"
              >
                查询
              </vxe-button>
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-plus"
                @click="Add"
              >
                制作
              </vxe-button>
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
      <vxe-column
        field="CPROJECT_NAME"
        title="区域"
        min-width="160"
      ></vxe-column>
      <vxe-column
        field="CPROJECT_PERSON"
        title="制作人"
        min-width="100"
      ></vxe-column>
      <vxe-column
        field="CDATETIME_CREATED"
        title="制作时间"
        min-width="160"
      ></vxe-column>
      <vxe-column
        field="CPROJECT_MONTH"
        title="计划时间"
        min-width="120"
      ></vxe-column>
      <vxe-column
        field="CASSET_MANAGER_STATUS"
        title="当前状态"
        min-width="100"
      >
        <template #default="{ row }">
          <span v-if="row.CASSET_MANAGER_STATUS">已审核</span>
          <span v-else>未审核</span>
        </template>
      </vxe-column>
      <vxe-column
        field="CASSET_MANAGER_PERSON"
        title="设备审核"
        min-width="100"
      >
      </vxe-column>
      <vxe-column field="CPRODUCT_DEPARTMENT" title="生产审核" min-width="210"
        ><template #default="{ row }">
          {{ Audit(row.CPRODUCT_DEPARTMENT, row.CPRODUCT_DEPARTMENT_TIME) }}
        </template></vxe-column
      >
      <vxe-column
        field="CENGINEERING_DEPARTMENT"
        title="工艺审核"
        min-width="210"
        ><template #default="{ row }">
          {{
            Audit(row.CENGINEERING_DEPARTMENT, row.CENGINEERING_DEPARTMENT_TIME)
          }}
        </template></vxe-column
      >
      <vxe-column field="CPLANNING_DEPARTMENT" title="计划审核" min-width="210"
        ><template #default="{ row }">
          {{ Audit(row.CPLANNING_DEPARTMENT, row.CPLANNING_DEPARTMENT_TIME) }}
        </template>
      </vxe-column>
      <vxe-column field="CMANAGER_NAME" title="分管领导审核" min-width="210"
        ><template #default="{ row }">
          {{ Audit(row.CMANAGER_NAME, row.CMANAGER_CHECK_TIME) }}
        </template></vxe-column
      >
      <vxe-column title="操作" width="200" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">修改</el-button>
          <el-button type="text" @click="detail(row)">详情</el-button>
          <el-button
            v-if="condition === '生成任务'"
            type="text"
            size="mini"
            @click="GenerateTaskByProjectId(row)"
            >生成任务</el-button
          >
          <el-button type="text" size="mini" @click="export_part(row, 'Excel')"
            >导出计划</el-button
          >
          <!-- <el-button type="text" @click="del(row)">删除</el-button> -->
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
    <!-- IQC检验报表选择选择 -->
    <vxe-modal
      v-model="showEdit1"
      v-if="showEdit1"
      width="180px"
      height="130px"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>保养计划选择</span>
      </template>
      <el-select
        clearable
        filterable
        style="width: 150px"
        v-model="PlansType"
        size="mini"
        placeholder="请选择区域"
        @change="Selected"
      >
        <el-option
          v-for="item in areaData"
          :key="item.CID"
          :label="item.CAREA_NAME"
          :value="item.CID"
        >
        </el-option>
      </el-select>
      <template #footer>
        <div>
          <vxe-button status="primary" @click="onSubmit1(PlansType)"
            >确定</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
    <!--检验录入弹窗  -->
    <vxe-modal
      v-model="showEdit"
      v-if="showEdit"
      width="100%"
      height="100%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>保养计划</span>
      </template>
      <template #default>
        <MaintenancePlans1
          v-if="show == '1'"
          ref="MaintenancePlans1"
          :PlansType="PlansType"
          :detailData="detailData"
          :PlansTypeName="PlansTypeName"
          :Month="Month"
          @cancel="cancel"
        >
        </MaintenancePlans1>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit1('1')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
    <!--保养计划详情及修改弹窗  -->
    <vxe-modal
      v-model="showEdit2"
      v-if="showEdit2"
      width="100%"
      height="100%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>保养计划</span>
      </template>
      <template #default>
        <MaintenancePlansDetail
          ref="MaintenancePlansDetail"
          :detailData="detailData"
          :planInfo="planInfo"
          :editFlag="editFlag"
          @cancel="cancel"
        >
        </MaintenancePlansDetail>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button v-if="!editFlag" status="primary" @click="onSubmit1('2')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetProjectList,
  GenerateTaskByProjectId,
  GetModificationData,
  ExportExcel,
  ExportPdf,
  DeleteProjectByCId,
  GetAreList,
  GetDetailsList,
  UpdateProject,
} from "./Api";
import moment from "moment";
import MaintenancePlansDetail from "./MaintenancePlansDetail.vue";
import MaintenancePlans1 from "./MaintenancePlans1.vue";
import FlowInfo from "../components/flowInfo.vue";

export default {
  name: "MaintenancePlans",
  components: {
    MaintenancePlansDetail,
    MaintenancePlans1,
    FlowInfo,
  },
  data() {
    return {
      planInfo: {}, //保养计划信息
      areaData: [], //区域列表
      PlansTypeName: "", //计划名称
      PlansType: null,
      loading: false,
      tableData: [],
      tableData1: [],
      activeName: "基本信息",
      dataValue: [
        moment().subtract(1, "months").format("YYYY-MM-DD"),
        moment().add(7, "day").format("YYYY-MM-DD"),
      ],
      Month: moment().add(1, "month").format("YYYY-MM"),
      data1: {},
      show: "",
      title: "",
      showEdit: false, //保养计划制作弹窗
      showEdit1: false, //保养计划选择弹窗
      showEdit2: false, //保养计划详情弹窗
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
      condition: "",
      detailData: null,
      editFlag: true,
      temType: "",
    };
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
  },
  mounted() {
    this.onSubmit();
  },
  methods: {
    //按保养计划生成保养任务
    GenerateTaskByProjectId(row) {
      let params = {
        projectId: row.CID,
      };
      GenerateTaskByProjectId(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.$message.success("保养任务生成成功！");
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
    },
    Audit(approverId, time, type) {
      const idNameMap = {
        "00009499": "刘浩来",
        "00009368": "范金勇",
        "00002516": "刘丽红",
        "00008477": "龙解危",
        "00010328": "陈新华",
        "00011256": "邵胜修", // 扩展其他映射
      };
      if (approverId) {
        if (approverId != "00009499") {
          return idNameMap[approverId] + "--" + time || "未审核";
        } else {
          return idNameMap[approverId] || "未审核";
        }
      } else {
        return "未审核";
      }
    },
    //区域查询
    GetAreList() {
      let params = {
        condition: "",
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAreList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.areaData = res.data.Datas;
          // console.log(this.CAREA_CID)
          this.loading = false;
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
    },
    //选中计划区域
    Selected(value) {
      this.PlansTypeName =
        this.areaData?.find((i) => i.CID === value)?.CAREA_NAME || "未选择";
      //   if (this.PlansType == "289235173843014") {
      //     this.PlansTypeName = "干区";
      //   } else if (this.PlansType == "289221650489414") {
      //     this.PlansTypeName = "湿区";
      //   } else if (this.PlansType == "289248398331974") {
      //     this.PlansTypeName = "厂务";
      //   } else if (this.PlansType == "289245487779910") {
      //     this.PlansTypeName = "钻锣组";
      //   }
    },
    export_part(row, type) {
      const params = {
        Parameter: {
          cid: row.CID,
        },
        TemplateNo: row.CPROJECT_NAME + "保养计划",
      };
      if (row.CSTATUS === 1) {
        this.$message.error("检验结果待审核,请审核后再导出该检验记录");
      } else if (type == "Excel") {
        ExportExcel(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/vnd.ms-excel" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = row.CPROJECT_NAME + "保养计划" + ".xls";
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
            link.download = row.CPROJECT_NAME + "保养计划" + ".pdf";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      }
    },
    detail(row) {
      this.editFlag = true;
      this.planInfo = {
        CPROJECT_NAME: row.CPROJECT_NAME,
        CPROJECT_MONTH: row.CPROJECT_MONTH,
        CPROJECT_PERSON: row.CPROJECT_PERSON,
        CPROJECT_AREA_CID: row.CPROJECT_AREA_CID,
        CDATETIME_CREATED: row.CDATETIME_CREATED,
        CID: row.CID,
      };
      GetDetailsList({ cid: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData = res.data.Datas;
          if (this.detailData != null) {
            this.showEdit2 = true;
          } else {
          }
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
        this.loading = false;
      });
    },
    edit(row) {
      this.editFlag = false;
      this.planInfo = {
        CPROJECT_NAME: row.CPROJECT_NAME,
        CPROJECT_MONTH: row.CPROJECT_MONTH,
        CPROJECT_PERSON: row.CPROJECT_PERSON,
        CPROJECT_AREA_CID: row.CPROJECT_AREA_CID,
        CDATETIME_CREATED: row.CDATETIME_CREATED,
        CID: row.CID,
      };
      GetDetailsList({ CID: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData = res.data.Datas;
          if (this.detailData != null) {
            this.showEdit2 = true;
          } else {
          }
        } else {
          this.$message.error(res.data.Content || res.msg);
        }

        this.loading = false;
      });
    },
    del(row) {
      DeleteProjectByCId({ CID: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("删除成功");
          this.GetProjectList();
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
        this.loading = false;
      });
    },
    Add() {
      this.data = {};
      this.data1 = {};
      this.title = "IQC检验报表选择";
      this.show = "1";
      this.showEdit1 = true;
    },
    cancel() {
      this.PlansType = null;
      this.data = {};
      this.onSubmit();
      this.showEdit = false;
      this.showEdit1 = false;
      this.showEdit2 = false;
    },
    pageChange() {
      this.GetProjectList();
    },
    GetProjectList() {
      const params = {
        startDt: this.dataValue[0],
        endDt: this.dataValue[1],
        pageSize: this.pageParams.pageSize,
        pageIndex: this.pageParams.currentPage,
        condition: this.condition === "生成任务" ? "" : this.condition, // 关键字
        temType: this.temType,
      };
      GetProjectList(params).then((res) => {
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
      this.GetProjectList();
      this.GetAreList();
    },
    onSubmit1(Mode) {
      this.showEdit1 = true;
      this.showEdit = true;
      if (Mode == "1") {
        this.$refs.MaintenancePlans1.submitData(Mode);
      } else if (Mode == "2") {
        this.$refs.MaintenancePlansDetail.submitData(Mode);
      }
    },
  },
};
</script>
<style lang="scss" scoped>
.MaintenancePlans {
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

      /* 让按钮组靠右对齐 */
      .btn-group {
        display: flex;
        justify-content: flex-end;
        /* 右对齐 */
        gap: 8px;
        /* 按钮间距（可选） */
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
