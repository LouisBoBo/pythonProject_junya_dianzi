<template>
  <!-- 内层与层压FA发起 -->
  <div class="FaPressLaunch">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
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
              <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="addRow">新增</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>
    <vxe-table ref="xTable" border align="center" show-overflow :loading="loading" resizable :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
      <vxe-column type="seq" title="序号" width="60"></vxe-column>
      <vxe-column field="CBILL_NO" title="单号" min-width="150"></vxe-column>
      <vxe-column field="CFA_NO" title="FA型号" min-width="140"></vxe-column>
      <vxe-column field="CITEM_NO" title="料号" min-width="140"></vxe-column>
      <vxe-column field="CFA_DATE" title="日期" min-width="120">
        <template #default="{ row }">{{ formatDate(row.CFA_DATE) }}</template>
      </vxe-column>
      <vxe-column field="CAPPLICANT_NAME" title="发起人" min-width="100"></vxe-column>
      <vxe-column field="CCURR_NODE" title="当前环节" min-width="120"></vxe-column>
      <vxe-column field="CIS_FINISH" title="完成情况" min-width="90">
        <template #default="{ row }">{{ row.CIS_FINISH == 1 ? "已完成" : "未完成" }}</template>
      </vxe-column>
      <vxe-column title="操作" width="140" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="openDetail(row, false)">查看</el-button>
          <el-button v-if="row.CCURR_NODE == 'IPQC' || row.CCURR_NODE == '未提交'" type="text" @click="openDetail(row, true)">{{ row.CBILL_NO ? "编辑" : "提交" }}</el-button>
        </template>
      </vxe-column>
    </vxe-table>
    <vxe-pager align="right" size="small" :current-page.sync="pageParams.currentPage" :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'Sizes', 'Total']" @page-change="onSubmit"></vxe-pager>
    <vxe-modal v-model="showEdit" width="92%" height="90%" show-zoom :title="title">
      <FaPressForm ref="faForm" :mode="editable ? 'launch' : 'view'"></FaPressForm>
      <div v-if="editable" style="text-align: right; margin-top: 8px">
        <el-button size="mini" @click="save(false)">保存</el-button>
        <el-button size="mini" type="primary" @click="save(true)">提交</el-button>
      </div>
    </vxe-modal>
  </div>
</template>

<script>
import moment from "moment";
import FaPressForm from "../components/FaPressForm.vue";
import { GetMyList, GetDetail, SaveLaunch, GetPrograms } from "./Api";

/**
 * 内层与层压FA发起页。IPQC 维护基础资料、压板厚度和压板结构图片。
 */
export default {
  name: "FaPressLaunch",
  components: { FaPressForm },
  data() {
    return {
      loading: false,
      tableData: [],
      dataValue: [],
      formData: { FinishStatus: "2" },
      pageParams: { currentPage: 1, pageSize: 10, totalResult: 0 },
      showEdit: false,
      editable: false,
      title: "",
      programs: [],
    };
  },
  created() {
    this.dataValue = [moment().subtract(1, "months").format("YYYY-MM-DD"), moment().format("YYYY-MM-DD")];
  },
  mounted() {
    this.onSubmit();
    GetPrograms().then((res) => {
      if (res.code == 200 && res.data.Success) this.programs = res.data.Datas || [];
    });
  },
  methods: {
    /**
     * 按日期和完成情况查询我发起的记录。
     */
    onSubmit() {
      this.loading = true;
      GetMyList({
        StartTime: this.dataValue[0],
        EndTime: this.dataValue[1],
        FinishStatus: this.formData.FinishStatus,
        PageIndex: this.pageParams.currentPage,
        PageSize: this.pageParams.pageSize,
      })
        .then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.tableData = res.data.Datas || [];
            this.pageParams.totalResult = parseInt(res.data.TotalRows);
          } else {
            this.$message.error(res.data.Content || res.msg);
          }
        })
        .finally(() => {
          this.loading = false;
        });
    },
    /**
     * 打开空白发起单。
     */
    addRow() {
      this.editable = true;
      this.title = "发起内层与层压FA制作记录";
      this.showEdit = true;
      this.$nextTick(() => this.$refs.faForm.setData(null, this.programs));
    },
    /**
     * 打开已有记录。IPQC 环节允许继续编辑。
     * @param {Object} row 列表行
     * @param {Boolean} edit 是否编辑
     */
    openDetail(row, edit) {
      GetDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.editable = edit;
          this.title = edit ? "编辑内层与层压FA制作记录" : "查看内层与层压FA制作记录";
          this.showEdit = true;
          this.$nextTick(() => this.$refs.faForm.setData(res.data.Datas, this.programs));
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    /**
     * 保存草稿或提交到化验室。提交前需要确认。
     * @param {Boolean} submit 是否提交
     */
    save(submit) {
      const run = () => {
        const data = this.$refs.faForm.getData();
        data.Submit = submit;
        SaveLaunch(data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content || "成功");
            this.showEdit = false;
            this.onSubmit();
          } else {
            this.$message.error(res.data.Content || res.msg);
          }
        });
      };
      if (!submit) {
        run();
        return;
      }
      this.$confirm("确认提交到化验室？", "提示", { type: "warning" })
        .then(run)
        .catch(() => {});
    },
    /**
     * 格式化日期。
     * @param {String} value 日期
     * @returns {String} yyyy-MM-dd
     */
    formatDate(value) {
      return value ? moment(value).format("YYYY-MM-DD") : "";
    },
  },
};
</script>

<style scoped>
.FaPressLaunch {
  height: calc(100vh - 125px);
}
</style>
