<template>
  <div class="SpecialPurchaseOrder">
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
                @click="Search"
                >查询</vxe-button
              >
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-plus"
                @click="exportAllDataEvent"
                >新增</vxe-button
              >
              <vxe-button status="primary" size="mini" @click="viewImage"
                >流程图</vxe-button
              >
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>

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
      <vxe-column field="" min-width="160" title="详情" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">查看</el-button>
          <el-button
            type="text"
            v-if="row.CCURR_NODE == '审批退回'"
            @click="edit1(row)"
            >重新提交</el-button
          >
          <el-button
            type="text"
            v-if="row.CCURR_NODE == '未提交'"
            @click="edit1(row)"
            >提交</el-button
          >
        </template>
      </vxe-column>
    </vxe-table>
    <vxe-pager
      align="right"
      size="small"
      @page-change="Search"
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
      v-model="showEdit1"
      v-if="showEdit1"
      width="70%"
      height="70%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>特采申请单</span>
      </template>
      <template #default>
        <SubStandardDisposal1
          :data="data"
          :Rowdata="data"
          :data1="data1"
          ref="SubStandardDisposal1"
          :permissionsList="permissionsList"
          @cancel="cancel"
        >
        </SubStandardDisposal1>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button
            status="primary"
            :disabled="loadingSubmit"
            @click="onSubmit1('1')"
            >保存</vxe-button
          >
          <vxe-button
            status="primary"
            :disabled="loadingSubmit"
            @click="onSubmit1('2')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>

    <vxe-modal
      v-model="showEdit"
      v-if="showEdit"
      width="70%"
      height="70%"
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
                :Rowdata="data"
                :data1="data1"
                ref="SubStandardDisposal"
                :Query="Query"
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
  </div>
</template>
<script>
import {
  GetBillIsMyLauch,
  GetAllPrinters,
  UpdateDefectiveData,
  GetUserRole,
  GetHasFinishedNodeList,
  GetProcessList,
  GetBillDetail,
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";
import SubStandardDisposal from "./SubStandardDisposal.vue";
import SubStandardDisposal1 from "./SubStandardDisposal1.vue";
import FlowInfo from "../components/flowInfo.vue";
export default {
  name: "SpecialPurchaseOrder",
  components: {
    SubStandardDisposal,
    SubStandardDisposal1,
    FlowInfo,
  },
  data() {
    return {
      activeName: "基本信息", //弹窗选项卡
      CCUSTOMER: "", //客户代码
      CNG_NAME: "", //缺陷名称
      CRESP_PROCESS_NAME: "", //责任工序名称
      showEdit: false,
      showEdit1: false,
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      data: {
        CID: 0, // 如果是新增，必须将该字段置为0
        CCUSTOMER: "", //客户代码
        CITEM_NO: "", //产品型号
        CRESP_PROCESS_ID: 0, //责任工序ID
        CAPPLY_NAME: "蒋国良", // 申请人姓名
        CAPPLY_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), //申请日期
        CNO: "", //编号，由接口生成
        CCURR_STATUS: 0, //0:未提交 1:审批中 2：审批完成
        CCURR_NODE_ID: 0, //当前节点ID
        CCURR_NODE: "", //当前节点名称
        CIS_FINISH: 0, //0:未完成 1：已完成（结案）
        CFINISH_TIME: "0001-01-01 00:00:00", // 完成时间
        CSHIFT_NO: "", //班别，由接口生成
        CRESP_PROCESS_NAME: "", //责任工序名称
        CPROCESS_NO: "", //申请工序编号
        CAPPLY_PROCESS_NAME: "", //申请工序名称
        CCYCLE: "", //周期
        CQTY: 0, //数量
        CUNIT: "PNL", //默认值
        CNG_NAME: "", //缺陷名称
        CNG_DESC: "", //缺陷描述
        CPZ_LET_OFF: "0", //厂内评估特采放行  Y：是 N：否
        CPZ_ACCPET: "0", //客户同意让步接受  Y：是 N：否
        CPZ_ADD_COMMENT: "", //补充意见
        CPZ_USER_NAME: "", //品质审核人
        CPZ_MAN: "", //品质审核人姓名
        CPZ_DATE: null, //品质审核日期
        CGY_REASON_ANALY: "", //工艺部原因分析
        CGY_CORR_ACTION: "", //纠正和改进措施
        CFQA_CONFIRM: "", // FQA确认
        CPZ_UNDER_LINE: "", //板边划线 Y:是 N：否
        CPZ_UNDER_LINE_DESC: "", //板边划线
        CPZ_OUTER_SIGN: "", //成品外箱标识 Y:是 N：否
        CPZ_OUTER_SIGN_DESC: "", //成品外箱标识
        CFQA_MAN: "", //FQA确认人姓名
        CFQA_DATE: null, //FQA确认日期
        CFQA_USER_NAME: "", //FQA确认人
        CGY_MAN: "", //工艺确认人姓名
        CGY_DATE: null, //工艺确认日期
        CGY_USER_NAME: "", //工艺确认人
        CPZ_SIGN_DEPTS: "", //品质制定会签部门名称，用逗号分开
        CPZ_SIGN_DEPT_NOS: "", //品质制定会签部门编号，用逗号分开：03：品质部 02：生产部  11:工艺部 1401:计划 12：工程部 0312:品质售后 FGLD:分管领导 01：总经理
        CPZ_USER_NAME_IN: "", //品质确认录入人（跟品质审核人相同）
        CPZ_MAN_IN: "", //品质确认录入人
        CPZ_DATE_IN: null, //品质确认录入时间
        CGY_USER_NAME_IN: "", //工艺录入人（与工艺确认人不同）
        CGY_MAN_IN: "", //工艺录入
        CGY_DATE_IN: null, //工艺录入时间
        CFQA_USER_NAME_IN: "", //fqa录入人
        CFQA_MAN_IN: "", //fqa录入人
        CFQA_DATE_IN: null, //fqa录入时间
        CRESULT: "", //特采单审批结果OK/NG
        CRESULT_DESC: "", //结果描述
        ExamineNode: null, //当前审核节点（只在审批环节有用）
        Mode: 1, // 1：保存不提交 2：保存并提交
        RealName: "", //当前登录人真实姓名（在审核环节必须赋值）
        CUSER_CREATED: "JGL", //当前登录人（在审核环节必须赋值）
        AttachList: null, //附件，每个环节都需要
        SignNodeList: null, // 会签节点03：品质部 02：生产部  11:工艺部 1401:计划 12：工程部 0312:品质售后 FGLD:分管领导 01：总经理
      },
      data1: {},
      permissionsList: [],
      CAPPLICANT_TIME: [],
      ProcessName: "", //责任工序
      ProcessList: [], //责任工序列表
      ItemNo: "", //生产料号
      Cycle: "", //周期
      NgName: "", //缺陷名称
      Customer: "", // 客户代码
      dataValue: [],
      tableData: [],
      loading: false,
      Query: [1, 2], //查询跳转标识
      loadingSubmit: false,
      showImgeModal: false, //流程图特采弹窗
      Imgesrc: `${process.env.BASE_URL}Images/特采流程图.png`, //流程图地址
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [
      moment().subtract(1, "months").format("YYYY-MM-DD"),
      moment().format("YYYY-MM-DD"),
    ];
  },
  mounted() {
    this.GetProcessList();
    this.Search();
  },
  methods: {
    viewImage() {
      this.showImgeModal = true;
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
    //获取我的申请单
    GetBillIsMyLauch() {
      const params = {
        SDate: this.dataValue[0],
        EDate: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        FinishStatus: 2, // 1:已完成 0：未完成 2：全部
        LoginUserName:
          getLocalStorageStore("userInfo")?.CUSER_NAME || "00010508", //登录名
        ProcessName: this.ProcessName, //责任工序名称
        ItemNo: this.ItemNo, // 料号/批次
        NgName: this.NgName, //缺陷名称
        ApplyProcessName: this.ApplyProcessName, //申请工序
        Cycle: this.Cycle, // 周期
      };
      GetBillIsMyLauch(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    edit(row) {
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
      this.data = row;
      this.activeName = "基本信息";
      GetBillDetail({ id: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.data1 = res.data.Datas;
          this.data.CCURR_NODE = "";
          this.title = "特采申请单";
          this.show = "1";
          this.showEdit1 = true;
        } else {
          this.$message.error(res.msg);
        }
      });
      GetHasFinishedNodeList({ billId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    exportAllDataEvent() {
      this.showEdit1 = true;
      this.data = {};
      this.Rowdata = {};
      this.data1 = {};
    },
    Add() {
      GetUserRole(getLocalStorageStore("userInfo")?.CUSER_NAME).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.permissionsList = res.data.Datas.map((imte) => imte.CROLE_CODE);
          this.title = "特采申请单";
          this.showEdit = true;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    cancel() {
      this.data = {};
      this.Search();
      this.showEdit = false;
      this.showEdit1 = false;
      this.activeName = "基本信息";
      this.loadingSubmit = false;
    },
    pageChange() {
      this.GetAllDefectiveData();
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
    GetAllDefectiveData() {},
    getCUstomer() {
      GetCustomerAlDatas().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    Search() {
      this.loading = true;

      this.GetBillIsMyLauch();
      this.loading = false;
    },
    onSubmit1(Mode) {
      this.loadingSubmit = true;
      this.$refs.SubStandardDisposal1.onSubmit(Mode);
    },
  },
};
</script>
<style lang="scss" scoped>
.SpecialPurchaseOrder {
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
