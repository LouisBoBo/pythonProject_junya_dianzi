<template>
  <!-- 不合格品申请 -->
  <div class="backflowCardAdd">
    <div
      style="
        margin-top: 20px;
        display: flex;
        justify-content: flex-end;
        align-items: center;
      "
    >
      <vxe-form :data="formData" title-align="right" title-colon align="right">
        <vxe-form-item title="审核状态" field="lotNo">
          <template #default>
            <el-select
              style="width: 180px"
              size="mini"
              v-model="result"
              placeholder="请选择"
              clearable
            >
              <el-option value="-1" label="全部">全部</el-option>
              <el-option value="ACC" label="已审核">已审核</el-option>
              <el-option value="REJ" label="待审核">待审核</el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <!-- 关键字输入框 -->
        <vxe-form-item title="模版" field="lotNo">
          <template #default>
            <el-select
              style="width: 180px"
              size="mini"
              v-model="temType"
              placeholder="请选择模版"
              clearable
            >
              <el-option value="0" label="IQC检验报告">IQC检验报告</el-option>
              <el-option value="1" label="IQC PP 检验报告"
                >IQC PP 检验报告</el-option
              >
              <el-option value="2" label="IQC板材检验报告"
                >IQC板材检验报告</el-option
              >
              <el-option value="3" label="IQC油墨检查报告"
                >IQC油墨检查报告</el-option
              >
              <el-option value="4" label="IQC钻咀/槽刀/锣刀检验报告"
                >IQC钻咀/槽刀/锣刀检验报告</el-option
              >
              <el-option value="5" label="翻磨钻咀/锣刀检查报告"
                >翻磨钻咀/锣刀检查报告</el-option
              >
              <el-option value="6" label="IQC 铜箔检验报告"
                >IQC 铜箔检验报告</el-option
              >
              <el-option value="7" label="IQC 垫板检验报告"
                >IQC 垫板检验报告</el-option
              >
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
                检验
              </vxe-button>
              <vxe-button
                size="mini"
                icon="el-icon-upload"
                @click="exportAllDataEvent"
                >导出</vxe-button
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
      <vxe-column
        field="TEMPLATE_NAME"
        title="IQC报表名称"
        width="160"
      ></vxe-column>
      <vxe-column
        field="CINSPECT_USER_NAME"
        title="检验人"
        width="100"
      ></vxe-column>
      <vxe-column
        field="CINSPECT_TIME"
        title="检验时间"
        width="160"
      ></vxe-column>
      <vxe-column field="CMATERIAL" title="物料" width="120"></vxe-column>
      <vxe-column field="CSPEC" title="规格" width="120"></vxe-column>
      <vxe-column field="CINCOMING_DATE" title="来料日期" width="160">
        <template #default="{ row }">
          {{ row.CINCOMING_DATE ? row.CINCOMING_DATE.split(" ")[0] : "" }}
        </template>
      </vxe-column>
      <vxe-column field="CSUPPLIER" title="供应商" width="160"></vxe-column>
      <vxe-column field="CQUANTITY" title="数量" width="80"></vxe-column>
      <vxe-column field="CBATCH_NO" title="批次号" width="180"></vxe-column>
      <vxe-column field="CRESULT" title="检验结果" width="100"></vxe-column>
      <vxe-column field="STATUS" title="当前状态" width="100"></vxe-column>
      <vxe-column
        field="CAPPROVED_USER_NAME"
        title="审核人"
        width="100"
      ></vxe-column>
      <vxe-column
        field="CAPPROVED_TIME"
        title="审核时间"
        min-width="120"
      ></vxe-column>
      <vxe-column title="操作" width="250" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">修改</el-button>
          <el-button type="text" @click="detail(row)">详情</el-button>
          <el-button type="text" size="mini" @click="export_part(row, 'Excel')"
            >导出Excel</el-button
          >
          <el-button type="text" size="mini" @click="export_part(row, 'Pdf')"
            >导出pdf</el-button
          >
          <el-button type="text" @click="del(row)">删除</el-button>
        </template>
      </vxe-column>
    </vxe-table>
    <vxe-pager
      align="right"
      size="small"
      @page-change="pageChange"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :page-sizes="[10, 20, 50, 100, 1000]"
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
      width="300px"
      height="360px"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>IQC检验报表选择</span>
      </template>
      <el-radio-group v-model="IQCType">
        <el-radio :label="0">IQC检验报告</el-radio>
        <el-radio :label="1">IQC PP 检验报告</el-radio>
        <el-radio :label="2">IQC板材检验报告</el-radio>
        <el-radio :label="3">IQC油墨检查报告</el-radio>
        <el-radio :label="4">IQC钻咀/槽刀/锣刀检验报告</el-radio>
        <el-radio :label="5">翻磨钻咀/锣刀检查报告</el-radio>
        <el-radio :label="6">IQC 铜箔检验报告</el-radio>
        <el-radio :label="7">IQC 垫板检验报告</el-radio>
      </el-radio-group>

      <template #footer>
        <div>
          <vxe-button status="primary" @click="onSubmit1(IQCType)"
            >确定</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
    <!--检验录入弹窗  -->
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
        <span>IQC检验</span>
      </template>
      <template #default>
        <IQCInspectAdd1
          v-if="show == '1'"
          ref="IQCInspectAdd1"
          :IQCType="IQCType"
          :IQCTypeName="IQCTypeList[IQCType]"
          @cancel="cancel"
        >
        </IQCInspectAdd1>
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
    <!--检验记录详情及修改弹窗  -->
    <vxe-modal
      v-model="showEdit2"
      v-if="showEdit2"
      width="90%"
      height="90%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>IQC检验详情</span>
      </template>
      <template #default>
        <IQCInspectDetail
          ref="IQCInspectDetail"
          :detailData="detailData"
          :editFlag="editFlag"
          :IQCType="IQCType"
          @cancel="cancel"
        >
        </IQCInspectDetail>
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
  GetIQCData,
  DelInspectRecordById,
  GetModificationData,
  ExportExcel,
  ExportPdf,
} from "./Api";
import moment from "moment";
import IQCInspectDetail from "./IQCInspectDetail.vue";
import IQCInspectAdd1 from "./IQCInspectAdd1.vue";
import FlowInfo from "../components/flowInfo.vue";

export default {
  name: "IQCInspectAdd2",
  components: {
    IQCInspectDetail,
    IQCInspectAdd1,
    FlowInfo,
  },
  data() {
    return {
      IQCTypeList: [
        "IQC检验报告",
        "IQC PP 检验报告",
        "IQC板材检验报告",
        "IQC油墨检查报告",
        "IQC钻咀/槽刀/锣刀检验报告",
        "翻磨钻咀/锣刀检查报告",
        "IQC 铜箔检验报告",
        "IQC 垫板检验报告",
      ],
      IQCType: null,
      loading: false,
      tableData: [],
      tableData1: [],
      activeName: "基本信息",
      dataValue: [
        moment().subtract(1, "months").format("YYYY-MM-DD"),
        moment().add(1, "day").format("YYYY-MM-DD"),
      ],
      data1: {},
      show: "",
      title: "",
      showEdit: false,
      showEdit1: false,
      showEdit2: false,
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
      result: "ACC",
    };
  },
  created() {
    // this.$nextTick(() => {
    //   this.$refs.xTable.connect(this.$refs.xToolbar);
    // });
  },
  mounted() {
    this.onSubmit();
  },
  methods: {
    // 导出
    exportAllDataEvent() {
      const params = {
        startDt: this.dataValue[0],
        endDt: this.dataValue[1],
        pageSize: this.pageParams.pageSize,
        pageIndex: this.pageParams.currentPage,
        condition: this.condition,
        temType: this.temType,
        result: this.result,
      };
      GetIQCData(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          setTimeout(() => {
            this.$refs.xTable.exportData({
              filename: "IQC报表",
              type: "xlsx",
              isHeader: true,
              isFooter: true,
              data: res.data.Datas.map((item) => {
                if (item.CCONFIRM_RESULT == 0) {
                  item.CCONFIRM_RESULT = "未确认";
                }
                if (item.CCONFIRM_RESULT == 1) {
                  item.CCONFIRM_RESULT = "已解决";
                }
                if (item.CCONFIRM_RESULT == 2) {
                  item.CCONFIRM_RESULT = "未解决";
                }
                if (item.CIS_OVERTIME_ACCP == 1) {
                  item.CIS_OVERTIME_ACCP = "是";
                } else {
                  item.CIS_OVERTIME_ACCP = "否";
                }
                return item;
              }),
              columnFilterMethod: (row) => {
                if (row.$columnIndex == 0 || row.column.title == "操作") {
                  return false;
                }
                return true;
              },
            });
            this.loading = false;
          }, 100);
        } else {
          this.loading = false;
          this.$message.error(res.data.Content);
        }
      });
    },
    export_part(row, type) {
      // var obj = {}
      // this.filterData.forEach(element => {
      //   obj[element.desc == '' ? element.key : element.desc] = element.value
      // });
      const params = {
        Parameter: {
          id: row.CID,
        },
        TemplateNo: row.TEMPLATE_NAME,
      };
      const isExcel = type == "Excel";
      const exportApi = isExcel ? ExportExcel : ExportPdf;
      const mimeType = isExcel
        ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        : "application/pdf";
      const fileExt = isExcel ? ".xlsx" : ".pdf";
      exportApi(params)
        .then(async (res) => {
          // 后端匹配不到模板时返回的是 JSON 错误信息而不是文件，直接当文件下载会得到一个内容是 JSON 的Excel
          if (res && res.type && res.type.indexOf("json") > -1) {
            let msg = type + "导出失败";
            try {
              const body = JSON.parse(await res.text());
              msg = body?.data?.Content || body?.message || msg;
            } catch (e) {}
            this.$message.error(msg);
            return;
          }
          const blob = new Blob([res], { type: mimeType });
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement("a");
          link.download = row.TEMPLATE_NAME + fileExt;
          link.href = url;
          link.click();
          window.URL.revokeObjectURL(url);
          this.$message.success("成功");
        })
        .catch((error) => {
          this.$message.error(error);
        });
    },
    detail(row) {
      this.editFlag = true;
      GetModificationData({ CID: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData = res.data.Datas;
          // console.log('this.detailData', this.detailData)
          if (this.detailData != null) {
            this.showEdit2 = true;
            // console.log('this.22222222222')
          } else {
            // console.log('this.1111111111111')
          }
        } else {
          this.$message.error(res.data.Content || res.msg);
        }

        this.loading = false;
      });
    },
    edit(row) {
      this.editFlag = false;
      GetModificationData({ CID: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData = res.data.Datas;
          // console.log('this.detailData', this.detailData)
          if (this.detailData != null) {
            this.showEdit2 = true;
            // console.log('this.22222222222')
          } else {
            // console.log('this.1111111111111')
          }
        } else {
          this.$message.error(res.data.Content || res.msg);
        }

        this.loading = false;
      });
    },
    del(row) {
      DelInspectRecordById({ CID: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("删除成功");
          this.GetIQCData();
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
      this.IQCType = null;
      this.data = {};
      this.onSubmit();
      this.showEdit = false;
      this.showEdit1 = false;
      this.showEdit2 = false;
    },
    pageChange() {
      this.GetIQCData();
    },
    GetIQCData() {
      const params = {
        startDt: this.dataValue[0],
        endDt: this.dataValue[1],
        pageSize: this.pageParams.pageSize,
        pageIndex: this.pageParams.currentPage,
        condition: this.condition,
        temType: this.temType,
        result: this.result,
      };
      GetIQCData(params).then((res) => {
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
      this.GetIQCData();
    },
    onSubmit1(Mode) {
      this.showEdit1 = true;
      this.showEdit = true;
      if (Mode == "1") {
        this.$refs.IQCInspectAdd1.submitData(Mode);
      } else if (Mode == "2") {
        this.$refs.IQCInspectDetail.submitData(Mode);
      }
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
