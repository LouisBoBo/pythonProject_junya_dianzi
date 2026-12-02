<template>
  <!-- 内层与层压FA审批 -->
  <div class="FaPressApprove">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <vxe-form title-align="right" title-colon>
          <vxe-form-item title="日期" :item-render="{}">
            <template #default>
              <el-date-picker style="width: 240px" size="mini" v-model="dataValue" type="daterange" value-format="yyyy-MM-dd" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"></el-date-picker>
            </template>
          </vxe-form-item>
          <vxe-form-item title="料号" :item-render="{}">
            <template #default>
              <el-input v-model="formData.ItemNo" size="mini" style="width: 140px" placeholder="请输入料号" @keyup.enter.native="onSubmit"></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="FA型号" :item-render="{}">
            <template #default>
              <el-input v-model="formData.FaNo" size="mini" style="width: 140px" placeholder="请输入FA型号" @keyup.enter.native="onSubmit"></el-input>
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
    <vxe-table border align="center" show-overflow :loading="loading" resizable :data="tableData">
      <vxe-column type="seq" title="序号" width="60"></vxe-column>
      <vxe-column field="CBILL_NO" title="单号" min-width="150"></vxe-column>
      <vxe-column field="CFA_NO" title="FA型号" min-width="140"></vxe-column>
      <vxe-column field="CITEM_NO" title="料号" min-width="140"></vxe-column>
      <vxe-column field="CFA_DATE" title="日期" min-width="120">
        <template #default="{ row }">{{ formatDate(row.CFA_DATE) }}</template>
      </vxe-column>
      <vxe-column field="CAPPLICANT_NAME" title="发起人" min-width="100"></vxe-column>
      <vxe-column field="CCURR_NODE" title="当前环节" min-width="130"></vxe-column>
      <vxe-column title="操作" width="90" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="openDetail(row)">处理</el-button>
        </template>
      </vxe-column>
    </vxe-table>
    <vxe-pager align="right" size="small" :current-page.sync="pageParams.currentPage" :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'Sizes', 'Total']" @page-change="onSubmit"></vxe-pager>
    <vxe-modal v-model="showEdit" width="92%" height="90%" show-zoom title="办理内层与层压FA制作记录">
      <FaPressForm ref="faForm" mode="approve"></FaPressForm>
      <div style="margin-top: 8px; text-align: right">
        <el-input v-if="isReview" v-model="remark" size="mini" style="width: 320px; margin-right: 8px" placeholder="审核意见"></el-input>
        <el-button size="mini" type="danger" @click="openReject">驳回</el-button>
        <el-button size="mini" type="primary" @click="pass">{{ isReview ? "通过" : "提交" }}</el-button>
      </div>
    </vxe-modal>
    <vxe-modal v-model="showReject" width="420" title="驳回" show-footer>
      <el-form size="mini" label-width="90px">
        <el-form-item label="退回环节">
          <el-select v-model="returnNode" style="width: 100%">
            <el-option v-for="item in returnNodes" :key="item" :label="item" :value="item"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="驳回意见">
          <el-input v-model="rejectRemark" type="textarea"></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button size="mini" @click="showReject = false">取消</el-button>
        <el-button size="mini" type="danger" @click="reject">确定驳回</el-button>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import moment from "moment";
import FaPressForm from "../components/FaPressForm.vue";
import { GetApproveList, GetDetail, Approve, Reject, GetPrograms } from "./Api";

/**
 * 内层与层压FA审批页。化验室、品质、工艺和三个部门经理在这里办理自己的环节。
 */
export default {
  name: "FaPressApprove",
  components: { FaPressForm },
  data() {
    return {
      loading: false,
      tableData: [],
      dataValue: [],
      formData: { ItemNo: "", FaNo: "" },
      pageParams: { currentPage: 1, pageSize: 10, totalResult: 0 },
      showEdit: false,
      showReject: false,
      programs: [],
      currentId: 0,
      currentNode: "",
      remark: "",
      returnNode: "",
      rejectRemark: "",
      nodes: ["IPQC", "化验室填写", "介质厚度确认", "工艺填写", "可靠性外观检查", "生产部审核", "工艺部审核", "品质部审核"],
    };
  },
  computed: {
    /** 三个部门经理环节显示通过，前面的填写环节显示提交 */
    isReview() {
      return ["生产部审核", "工艺部审核", "品质部审核"].includes(this.currentNode);
    },
    /** 当前环节之前的环节，作为驳回目标 */
    returnNodes() {
      const index = this.nodes.indexOf(this.currentNode);
      return index > 0 ? this.nodes.slice(0, index) : [];
    },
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
     * 查询当前角色待办。
     */
    onSubmit() {
      this.loading = true;
      GetApproveList({
        StartTime: this.dataValue[0],
        EndTime: this.dataValue[1],
        ItemNo: this.formData.ItemNo,
        FaNo: this.formData.FaNo,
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
     * 打开待办明细。
     * @param {Object} row 列表行
     */
    openDetail(row) {
      GetDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.currentId = row.CID;
          this.currentNode = res.data.Datas.CCURR_NODE;
          this.remark = "";
          this.showEdit = true;
          this.$nextTick(() => this.$refs.faForm.setData(res.data.Datas, this.programs));
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    /**
     * 提交当前环节。经理节点记为通过。
     */
    pass() {
      this.$confirm(this.isReview ? "确认通过？" : "确认提交？", "提示", { type: "warning" })
        .then(() => {
          const data = this.$refs.faForm.getData();
          data.CID = this.currentId;
          data.CREMARK = this.remark;
          Approve(data).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success(res.data.Content || "提交成功");
              this.showEdit = false;
              this.onSubmit();
            } else {
              this.$message.error(res.data.Content || res.msg);
            }
          });
        })
        .catch(() => {});
    },
    /**
     * 打开驳回窗口。
     */
    openReject() {
      this.returnNode = this.returnNodes.length ? this.returnNodes[this.returnNodes.length - 1] : "";
      this.rejectRemark = "";
      this.showReject = true;
    },
    /**
     * 驳回到选定环节。
     */
    reject() {
      Reject({ CID: this.currentId, CRETURN_NODE: this.returnNode, CREMARK: this.rejectRemark }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content || "已驳回");
          this.showReject = false;
          this.showEdit = false;
          this.onSubmit();
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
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
.FaPressApprove {
  height: calc(100vh - 125px);
}
</style>
