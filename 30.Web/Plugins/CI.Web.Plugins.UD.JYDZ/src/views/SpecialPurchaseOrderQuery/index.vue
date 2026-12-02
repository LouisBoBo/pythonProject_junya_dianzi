<template>
  <div class="SpecialPurchaseOrderQuery">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <vxe-form title-align="right" title-colon>
          <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
            <template #default="{ data }">
              <el-date-picker
                style="width: 220px"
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
          <vxe-form-item title="责任工序" field="ProcessName" :item-render="{}">
            <template #default="{ data }">
              <el-select
                filterable
                clearable
                remote
                v-model="ProcessName"
                style="width: 140px"
                size="mini"
                placeholder="请选择责任工序"
              >
                <el-option
                  v-for="item in ProcessList"
                  :key="item.CID"
                  :label="item.CPROCESS_NAME"
                  :value="item.CPROCESS_NAME"
                ></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="生产料号" field="" :item-render="{}">
            <template #default="{ data }">
              <vxe-input
                v-model="ItemNo"
                size="mini"
                style="width: 140px"
                placeholder="请输入生产料号"
                clearable
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="缺陷名称" field="" :item-render="{}">
            <template #default="{ data }">
              <vxe-input
                v-model="NgName"
                size="mini"
                style="width: 140px"
                placeholder="请输入缺陷名称"
                clearable
              ></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="周期" field="" :item-render="{}">
            <template #default="{ data }">
              <vxe-input
                v-model="Cycle"
                size="mini"
                style="width: 140px"
                placeholder="请输入周期"
                clearable
              ></vxe-input>
            </template>
          </vxe-form-item>
          <!-- <vxe-form-item title="客户代码" field="" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="Customer" size='mini' style="width:140px" placeholder="请输入客户代码" clearable></vxe-input>
            </template>
          </vxe-form-item> -->
          <vxe-form-item :item-render="{}">
            <template #default="{ data }">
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
              <vxe-button
                v-if="Cycle == '删除按钮'"
                status="danger"
                size="mini"
                @click="Delete"
                >删除</vxe-button
              >
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>
    <vxe-table
      ref="xTable1"
      border
      align="center"
      show-overflow
      keep-source
      :loading="loading"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
    >
      <vxe-column
        v-if="this.Cycle === '删除按钮'"
        type="checkbox"
        width="60"
        align="center"
        fixed="left"
      ></vxe-column>
      <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
      <vxe-column field="CNO" min-width="180" title="表单编号"></vxe-column>
      <vxe-column
        field="CAPPLY_NAME"
        min-width="90"
        title="申请人"
      ></vxe-column>
      <vxe-column field="CAPPLY_DATE" width="180" title="日期"></vxe-column>
      <vxe-column
        field="CCURR_NODE"
        min-width="100"
        title="当前环节"
      ></vxe-column>
      <vxe-column
        field="CCUSTOMER"
        min-width="120"
        title="客户代码"
      ></vxe-column>
      <vxe-column field="CAPPLY_PROCESS_NAME" min-width="120" title="申请工序">
      </vxe-column>
      <vxe-column
        field="CRESP_PROCESS_NAME"
        min-width="120"
        title="责任工序"
      ></vxe-column>
      <vxe-column
        field="CITEM_NO"
        min-width="140"
        title="生产料号"
      ></vxe-column>
      <vxe-column field="CCYCLE" min-width="100" title="周期"></vxe-column>
      <vxe-column field="CQTY" min-width="80" title="不良数量"></vxe-column>
      <vxe-column
        field="CNG_NAME"
        min-width="120"
        title="缺陷名称"
      ></vxe-column>
      <vxe-column v-if="this.Cycle === '客户展示'" field="CSHOWCASE" width="90" title="客户展示" fixed="right">
        <template #default="{ row }">
          <el-switch
            v-model="row.CSHOWCASE"
            :active-value="true"
            :inactive-value="false"
            @change="onShowcaseChange(row)"
          ></el-switch>
        </template>
      </vxe-column>
      <vxe-column title="详情" width="160" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="GetBillDetail(row)">查看</el-button>
          <el-button type="text" @click="edit1(row)">关联</el-button>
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
        <span>特采申请单</span>
      </template>
      <template #default>
        <div style="padding: 20px 0" class="boxCard">
          <el-tabs type="border-card" v-model="activeName">
            <el-tab-pane label="基本信息" name="基本信息">
              <SubStandardDisposal
                :data="data"
                :Query="Query"
                ref="SubStandardDisposal"
                :permissionsList="permissionsList"
                @cancel="cancel"
              >
              </SubStandardDisposal>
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
              <SubStandardDisposal1
                :Rowdata="data1"
                :data1="data1"
                ref="SubStandardDisposal1"
                :permissionsList="permissionsList"
                @cancel="cancel"
              >
              </SubStandardDisposal1>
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
  Search,
  GetCitemIdItems,
  GetProcessList,
  GetBillDetail,
  ExportExcel,
  ExportPdf,
  DeleteBill,
  GetBillDetail1,
  GetHasFinishedNodeList,
  UpdateShowcase,
} from "../SpecialPurchaseOrder/Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";
import SubStandardDisposal from "../SpecialPurchaseOrder/SubStandardDisposal.vue";
import SubStandardDisposal1 from "../../components/SubStandardDisposal/SubStandardDisposal.vue";
//import SubStandardDisposal1 from "../SpecialPurchaseOrder/SubStandardDisposal1.vue";
import FlowInfo from "../components/flowInfo.vue";
export default {
  name: "SpecialPurchaseOrderQuery",
  components: {
    SubStandardDisposal,
    SubStandardDisposal1,
    FlowInfo
  },
  data() {
    return {
      Query: [1, 2],
      permissionsList: [],
      data: {},
      activeName: "基本信息", //弹窗选项卡
      loading: false, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //流转信息表格数据
      showEdit: false,
      showEdit1: false,
      title: "",
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      ProcessName: "", //责任工序
      ProcessList: [], //责任工序列表
      ItemNo: "", //生产料号
      Cycle: "", //周期
      NgName: "", //缺陷名称
      Customer: "", //客户代码
      dataValue: [],
      showImgeModal: false, //流程图特采弹窗
      Imgesrc: `${process.env.BASE_URL}Images/特采流程图.png`, //流程图地址
    };
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable1.connect(this.$refs.xToolbar);
    });
    this.dataValue = [
      moment().subtract(1, "months").format("YYYY-MM-DD"),
      moment().format("YYYY-MM-DD"),
    ];
  },
  mounted() {
    this.Search();
    this.GetProcessList();
  },
  methods: {
    onShowcaseChange(row) {
      const oldValue = !row.CSHOWCASE;
      UpdateShowcase({
        CID: row.CID,
        CSHOWCASE: row.CSHOWCASE
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(row.CSHOWCASE ? "已开启客户展示" : "已关闭客户展示");
        } else {
          row.CSHOWCASE = oldValue;
          this.$message.error(res.data.Content || "保存失败");
        }
      }).catch(() => {
        row.CSHOWCASE = oldValue;
        this.$message.error("保存失败");
      });
    },
    viewImage() {
      this.showImgeModal = true;
    },
    Delete() {
      // 确保表格引用存在
      if (!this.$refs.xTable1) {
        this.$message.error("表格未初始化，请稍后重试");
        return;
      }

      // 获取选中记录
      const records = this.$refs.xTable1.getCheckboxRecords();

      if (records.length === 0) {
        this.$message.error("请勾选要删除的数据");
        return;
      }

      // 显示二次确认弹窗
      this.$confirm(this.getDeleteConfirmMessage(records), "删除确认", {
        confirmButtonText: "确定删除",
        cancelButtonText: "取消",
        type: "warning",
        dangerouslyUseHTMLString: true,
        customClass: "delete-confirm-dialog",
        beforeClose: (action, instance, done) => {
          if (action === "confirm") {
            // instance.confirmButtonLoading = true;
            instance.confirmButtonText = "删除中...";
            // 执行删除操作
            this.executeDelete(records);
            done();
          } else {
            done();
          }
        },
      }).catch(() => {
        this.$message.info("已取消删除操作");
      });
    },
    // 生成确认消息
    getDeleteConfirmMessage(records) {
      return `确定要删除选中的 <strong style="color: red;">${records.length}</strong> 条记录吗？<br>此操作不可撤销！`;
    },
    // 执行删除操作
    async executeDelete(records) {
      this.loading = true;

      try {
        // 准备参数
        const params = {
          CID: records
            .map((item) => {
              const cid = Number(item.CID);
              return isNaN(cid) ? null : cid;
            })
            .filter((id) => id !== null),
        };

        // 检查有效CID
        if (params.CID.length === 0) {
          throw new Error("选中的记录没有有效CID");
        }

        // 调用API
        const res = await DeleteBill(params.CID);

        if (res.code == 200 && res.data.Success) {
          this.$message.success({
            message: `成功删除 ${params.CID.length} 条记录`,
            duration: 3000,
            showClose: true,
          });
          this.Search(); // 刷新数据
        } else {
          throw new Error(res.msg || "删除失败");
        }
      } catch (error) {
        console.error("删除操作失败:", error);

        // 更友好的错误提示
        let errorMessage = "删除请求失败";
        if (error.message.includes("没有有效CID")) {
          errorMessage = "选中的记录包含无效ID，无法删除";
        }

        this.$message.error({
          message: errorMessage,
          duration: 5000,
        });
      } finally {
        this.loading = false;
      }
    },
    export_part(row, type) {
      const params = {
        Parameter: {
          id: row.CID,
        },
        TemplateNo: "特采申请单",
      };
      if (type == "Excel") {
        ExportExcel(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/vnd.ms-excel" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = "特采申请单" + ".xls";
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
            link.download = "特采申请单" + ".pdf";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      }
    },
    //获取生产料号
    GetCitemIdItems(val) {
      let params = {
        condition: val,
        number: 100,
      };
      GetCitemIdItems(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.CLOT_List = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    //按条件查找特采单
    Search() {
      this.loading = true;

      const params = {
        SDate: this.dataValue[0],
        EDate: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        FinishStatus: 2, // 1:已完成 0：未完成 2：全部
        LoginUserName: getLocalStorageStore("userInfo")?.CUSER_NAME || "JGL", //登录名
        ProcessName: this.ProcessName, //责任工序名称
        ItemNo: this.ItemNo, // 料号/批次
        NgName: this.NgName, //缺陷名称
        ApplyProcessName: "", //申请工序
        Cycle: (this.Cycle === "删除按钮" || this.Cycle === "客户展示") ? "" : this.Cycle, // 周期
        Customer: this.Customer, // 客户代码
      };
      Search(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }
      }).finally(() => {
        this.loading = false;
      });
    },
    //获取责任工序
    GetProcessList(e) {
      GetProcessList(e || "").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.ProcessList = res.data.Datas;
        } else {
          this.ProcessList = [];
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    CNG_TYPE(val) {
      let obj = {
        "01": "来料",
        "02": "制程",
      };
      return obj[val];
    },
    GetBillDetail(row) {
      GetBillDetail({ id: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.data = res.data.Datas;
          this.showEdit = true;
        } else {
          this.$message.error(res.msg);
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
      //this.onSubmit();
      this.showEdit = false;
      this.showEdit1 = false;
      this.activeName = "基本信息";
    },
    pageChange() {
      this.Search();
    },
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      let Y = dateString.getFullYear();
      let M =
        dateString.getMonth() + 1 < 10
          ? "0" + (dateString.getMonth() + 1)
          : dateString.getMonth() + 1;
      let D =
        dateString.getDate() < 10
          ? "0" + dateString.getDate()
          : dateString.getDate();
      let h =
        dateString.getHours() < 10
          ? "0" + dateString.getHours()
          : dateString.getHours();
      let m =
        dateString.getMinutes() < 10
          ? "0" + dateString.getMinutes()
          : dateString.getMinutes();
      let s =
        dateString.getSeconds() < 10
          ? "0" + dateString.getSeconds()
          : dateString.getSeconds();

      let FormattedDateTime =
        Y + "-" + M + "-" + D + " " + h + ":" + m + ":" + s;

      return FormattedDateTime;
    },
    getCUstomer() {
      GetCustomerAlDatas().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    onSubmit() {
      this.pageParams.currentPage = 1;
      this.Search();
    },
    onSubmit1(Mode) {
      this.$refs.SubStandardDisposal1.onSubmit(Mode);
    },
    //重置
    reset() {
      this.GetAllDefectiveData();
    },
    exportAllDataEvent() {},
  },
};
</script>
<style lang="scss" scoped>
.SpecialPurchaseOrderQuery {
  .el-form-item__error {
    top: 55%;
  }

  .formItem {
    font-size: 16px;
    font-weight: bold;
    color: #000;
  }

  .tree_left {
    height: 300px;
    width: 400px;
    overflow-y: auto;
  }

  .tree_right {
    height: 400px;
    width: 300px;
    overflow-y: auto;
  }

  padding: 5px 10px 10px 10px;
  background: #fff;

  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 350px);
  }
  //用表格高度去撑起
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
