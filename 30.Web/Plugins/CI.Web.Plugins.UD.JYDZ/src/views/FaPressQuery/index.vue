<template>
  <!-- 内层与层压FA查询 -->
  <div class="FaPressQuery">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <vxe-form title-align="right" title-colon>
          <vxe-form-item title="日期" :item-render="{}">
            <template #default>
              <el-date-picker style="width: 240px" size="mini" v-model="dataValue" type="daterange" value-format="yyyy-MM-dd" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"></el-date-picker>
            </template>
          </vxe-form-item>
          <vxe-form-item title="完成情况" :item-render="{}">
            <template #default>
              <el-select v-model="formData.FinishStatus" size="mini" clearable style="width: 100px">
                <el-option label="全部" value="2"></el-option>
                <el-option label="未完成" value="0"></el-option>
                <el-option label="已完成" value="1"></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="料号" :item-render="{}">
            <template #default>
              <el-input v-model="formData.ItemNo" size="mini" style="width: 130px" @keyup.enter.native="onSubmit"></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="FA型号" :item-render="{}">
            <template #default>
              <el-input v-model="formData.FaNo" size="mini" style="width: 130px" @keyup.enter.native="onSubmit"></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="发起人" :item-render="{}">
            <template #default>
              <el-input v-model="formData.ApplyName" size="mini" style="width: 110px" @keyup.enter.native="onSubmit"></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="当前环节" :item-render="{}">
            <template #default>
              <el-select v-model="formData.CurrNode" size="mini" clearable style="width: 140px">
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
    <vxe-table border align="center" show-overflow :loading="loading" resizable :data="tableData">
      <vxe-column type="seq" title="序号" width="60"></vxe-column>
      <vxe-column field="CBILL_NO" title="单号" min-width="150"></vxe-column>
      <vxe-column field="CFA_NO" title="FA型号" min-width="140"></vxe-column>
      <vxe-column field="CITEM_NO" title="料号" min-width="140"></vxe-column>
      <vxe-column field="CFA_DATE" title="日期" min-width="110">
        <template #default="{ row }">{{ formatDate(row.CFA_DATE) }}</template>
      </vxe-column>
      <vxe-column field="CAPPLICANT_NAME" title="发起人" min-width="90"></vxe-column>
      <vxe-column field="CPROGRAM_NO" title="程序号" min-width="100"></vxe-column>
      <vxe-column field="CRESULT" title="结论" width="80">
        <template #default="{ row }">{{ row.CRESULT == "ACC" ? "合格" : row.CRESULT == "REJ" ? "不合格" : "" }}</template>
      </vxe-column>
      <vxe-column field="CCURR_NODE" title="当前环节" min-width="120"></vxe-column>
      <vxe-column field="CIS_FINISH" title="完成情况" width="90">
        <template #default="{ row }">{{ row.CIS_FINISH == 1 ? "已完成" : "未完成" }}</template>
      </vxe-column>
      <vxe-column title="操作" width="130" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="openDetail(row)">查看</el-button>
          <el-button type="text" @click="exportRow(row)">导出</el-button>
        </template>
      </vxe-column>
    </vxe-table>
    <vxe-pager align="right" size="small" :current-page.sync="pageParams.currentPage" :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'Sizes', 'Total']" @page-change="onSubmit"></vxe-pager>
    <vxe-modal v-model="showEdit" width="92%" height="90%" show-zoom title="内层与层压FA制作记录">
      <FaPressForm ref="faForm" mode="view"></FaPressForm>
    </vxe-modal>
  </div>
</template>

<script>
import moment from "moment";
import FaPressForm from "../components/FaPressForm.vue";
import { GetQueryList, GetDetail, ExportRecord } from "./Api";

/**
 * 内层与层压FA查询页。查看全部记录，并按 CA-FW-ME070-01 原表导出。
 */
export default {
  name: "FaPressQuery",
  components: { FaPressForm },
  data() {
    return {
      loading: false,
      tableData: [],
      dataValue: [],
      formData: { FinishStatus: "2", ItemNo: "", FaNo: "", ApplyName: "", CurrNode: "" },
      pageParams: { currentPage: 1, pageSize: 10, totalResult: 0 },
      showEdit: false,
      nodes: ["IPQC", "化验室填写", "介质厚度确认", "工艺填写", "可靠性外观检查", "生产部审核", "工艺部审核", "品质部审核", "已完成"],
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
      GetQueryList({
        StartTime: this.dataValue[0],
        EndTime: this.dataValue[1],
        FinishStatus: this.formData.FinishStatus,
        ItemNo: this.formData.ItemNo,
        FaNo: this.formData.FaNo,
        ApplyName: this.formData.ApplyName,
        CurrNode: this.formData.CurrNode,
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
     * 查看明细，不能修改。
     * @param {Object} row 列表行
     */
    openDetail(row) {
      GetDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.showEdit = true;
          this.$nextTick(() => this.$refs.faForm.setData(res.data.Datas, []));
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    /**
     * 按原表导出当前行。Datas 是 xls 的 base64。
     * @param {Object} row 列表行
     */
    exportRow(row) {
      ExportRecord(row.CID)
        .then((res) => {
          if (!(res.code == 200 && res.data && res.data.Success && res.data.Datas)) {
            this.$message.error((res.data && res.data.Content) || res.msg || "导出失败");
            return;
          }
          const fileName = res.data.Content || "内层与层压FA制作记录表_" + (row.CBILL_NO || row.CID) + ".xls";
          this.saveBlob(this.base64ToExcel(res.data.Datas), fileName);
          this.$message.success("导出成功");
        })
        .catch((error) => {
          this.$message.error(error && error.message ? error.message : error || "导出失败");
        });
    },
    /**
     * 把接口返回的 base64 转成 xls。只接受标准 base64，避免把乱码文本拿去解码。
     * @param {String} text base64
     * @returns {Blob} xls 文件
     */
    base64ToExcel(text) {
      const base64 = String(text).replace(/^data:.*?;base64,/, "").replace(/\s/g, "");
      const binary = atob(base64);
      const bytes = new Uint8Array(binary.length);
      for (let i = 0; i < binary.length; i++) bytes[i] = binary.charCodeAt(i);
      return new Blob([bytes], { type: "application/vnd.ms-excel" });
    },
    /**
     * 用原始窗口触发下载。子应用里直接点链接时，浏览器会把 data 地址原文存成文件。
     * @param {Blob} blob 文件内容
     * @param {String} fileName 文件名
     */
    saveBlob(blob, fileName) {
      const rawWindow = window.__WUJIE_RAW_WINDOW__ || window;
      const url = rawWindow.URL.createObjectURL(blob);
      const link = rawWindow.document.createElement("a");
      link.style.display = "none";
      link.href = url;
      link.download = fileName;
      rawWindow.document.body.appendChild(link);
      link.click();
      rawWindow.document.body.removeChild(link);
      rawWindow.URL.revokeObjectURL(url);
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
.FaPressQuery {
  height: calc(100vh - 125px);
}
</style>
