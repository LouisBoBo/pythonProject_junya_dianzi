<template>
  <div class="SpecialPurchaseOrderApproval">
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
          <el-button type="text" @click="edit(row)">处理</el-button>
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
              <div
                style="height: 100%; overflow: auto; width: 100%; display: flex"
              >
                <div style="width: 70%; flex: 1">
                  <SubStandardDisposal
                    :data="data"
                    :data1="data1"
                    :NODE="formData1"
                    ref="SubStandardDisposal"
                    :permissionsList="permissionsList"
                    @cancel="cancel"
                  >
                  </SubStandardDisposal>
                </div>
                <div
                  v-if="
                    [
                      '是否同意特采审批',
                      '品质审核',
                      '责任工序主管审批',
                      //   'FQA确认',
                      '部门经理及分管领导会签',
                      '分管领导审批',
                      '总经理审批',
                    ].includes(data.CCURR_NODE)
                  "
                  style="width: 30%; margin-left: 20px"
                >
                  <div
                    style="
                      text-align: center;
                      color: #000;
                      font-weight: bold;
                      font-size: 18px;
                    "
                  >
                    审批意见
                  </div>
                  <div style="margin: 10px 0">
                    当前节点：{{ data.CCURR_NODE }}
                  </div>
                  <vxe-form
                    :data="formData1"
                    title-align="right"
                    title-colon
                    :span="24"
                  >
                    <vxe-form-item
                      title="原因"
                      field="DealContent"
                      :item-render="{}"
                    >
                      <template #default="{ data }">
                        <vxe-textarea
                          style="width: 100%"
                          :autosize="{ minRows: 3, maxRows: 5 }"
                          placeholder="请输入原因"
                          v-model="data.DealContent"
                        >
                        </vxe-textarea>
                      </template>
                    </vxe-form-item>
                    <!-- <vxe-form-item
                      title="是否需要总经理审批"
                      field="IsNeedManagerAudit"
                      :item-render="{}"
                      v-if="
                        ['部门经理及分管领导会签'].includes(data.CCURR_NODE)
                      "
                    >
                      <template #default>
                        <el-radio
                          :label="true"
                          v-model="formData1.IsNeedManagerAudit"
                          >需要</el-radio
                        >
                        <el-radio
                          label="false"
                          v-model="formData1.IsNeedManagerAudit"
                          >不需要</el-radio
                        >
                      </template>
                    </vxe-form-item> -->
                    <vxe-form-item
                      title="意见"
                      field="DealResult"
                      :item-render="{}"
                    >
                      <template #default>
                        <el-radio label="1" v-model="formData1.DealResult"
                          >同意</el-radio
                        >
                        <el-radio label="2" v-model="formData1.DealResult"
                          >退回</el-radio
                        >
                        <el-radio
                          label="3"
                          v-if="data.CCURR_NODE == '总经理审批'"
                          v-model="formData1.DealResult"
                          >不同意</el-radio
                        >
                      </template>
                    </vxe-form-item>
                    <vxe-form-item
                      title="退回节点"
                      v-if="
                        formData1.DealResult === '2' &&
                        [
                          '品质审核',
                          'FQA确认',
                          '责任工序主管审批',
                          '部门经理及分管领导会签',
                          '分管领导审批',
                          '总经理审批',
                        ].includes(data.CCURR_NODE)
                      "
                      field="ToNodeName"
                      :item-render="{}"
                    >
                      <template #default>
                        <el-select
                          style="width: 100%"
                          size="mini"
                          v-model="formData1.ToNodeName"
                          placeholder="请选择退回节点"
                          clearable
                        >
                          <el-option
                            v-for="item in NodeList"
                            :key="item.CNAME"
                            :label="item.CNAME"
                            :value="item.CNAME"
                          ></el-option>
                        </el-select>
                      </template>
                    </vxe-form-item>
                  </vxe-form>
                </div>
              </div>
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
            status="primary"
            :disabled="submitLoading"
            @click="onSubmit1('1')"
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
  </div>
</template>
<script>
import {
  GetUserRole,
  GetReturnNodeList,
  GetProcessList,
  GetBillDetail,
  WatingForExaminBillForMe,
  GetHasFinishedNodeList,
  Examine,
  ExamineGY,
} from "../SpecialPurchaseOrder/Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";
import SubStandardDisposal from "../SpecialPurchaseOrder/SubStandardDisposal.vue";
import SubStandardDisposal1 from "../SpecialPurchaseOrder/SubStandardDisposal1.vue";
import FlowInfo from "../components/flowInfo.vue";
import { getWhatMonth } from "xe-utils";
export default {
  name: "SpecialPurchaseOrderApproval",
  components: {
    SubStandardDisposal,
    SubStandardDisposal1,
    FlowInfo,
  },
  data() {
    return {
      loading: true, //表格加载中
      activeName: "基本信息", //表格加载中
      tableData: [], //表格数据
      dataValue: [],
      showEdit: false,
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      formData1: {
        DealContent: "", //
        DealResult: "1", //
        ToNodeName: "", //
        NextDealEmp: "", //
        dateTime: moment().format("YYYY-MM-DD HH:mm:ss"), // 默认使用当前日期时间
        IsNeedManagerAudit: false, //是否需要总经理审批：true/false
      },
      data: {},
      data1: {},
      permissionsList: [],
      showEdit1: false,
      ProcessName: "", //责任工序
      ProcessList: [], //责任工序列表
      ItemNo: "", //生产料号
      Cycle: "", //周期
      NgName: "", //缺陷名称
      Customer: "", // 客户代码
      ExamineNode: {}, //当前审核节点（待审批列表有该字段）
      NodeList: [], //退回节点
      submitLoading: false,
      signNode: {
        "03": "品质部",
        "02": "生产部",
        11: "工艺部",
        1401: "计划部",
        12: "工程部",
        "0312": "品质售后部",
      }, //会签节点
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
    this.GetAllDefectiveData();
  },
  methods: {
    viewImage() {
      this.showImgeModal = true;
    },
    Search() {
      const params = {
        LoginUserName:
          getLocalStorageStore("userInfo")?.CUSER_NAME || "00000803", //登录名
        ProcessName: this.ProcessName, //责任工序名称
        ItemNo: this.ItemNo, // 料号/批次
        NgName: this.NgName, //缺陷名称
        ApplyProcessName: "", //申请工序
        Cycle: this.Cycle, // 周期
        Customer: this.Customer, // 客户代码
        ApplyProcessName: "", //申请工序
      };
      WatingForExaminBillForMe(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    }, //按条件查找特采单
    GetAllDefectiveData() {
      this.GetProcessList();
      this.Search();
    },
    GetProcessList(e) {
      GetProcessList(e || "").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.ProcessList = res.data.Datas;
        } else {
          this.ProcessList = [];
          this.$message.error(res.data.Content || res.msg);
        }
      });
    }, //获取责任工序
    exportAllDataEvent() {
      this.showEdit1 = true;
    },
    Add() {
      GetUserRole(getLocalStorageStore("userInfo")?.CUSER_NAME).then((res) => {
        if (res.code == 200 && res.data.Success) {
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
    },
    pageChange() {
      this.GetAllDefectiveData();
    },
    edit(row) {
      this.formData1 = {
        DealContent: "",
        DealResult: "1",
        ToNodeName: "",
        NextDealEmp: "",
        dateTime: moment().format("YYYY-MM-DD HH:mm:ss"),
      };
      this.NodeList = [];
      this.NextDealEmpList = [];
      this.data = row;
      this.activeName = "基本信息";
      // 获取退回节点列表
      this.GetReturnNodeList(row);

      if (row.CCURR_NODE == "申请审批") {
        this.GetEgineerListForIPQA();
      }
      if (row.CCURR_NODE == "工艺经理指派") {
        this.GetEgineerListForGY();
      }
      if (row.CCURR_NODE == "责任部经理指派") {
        this.GetRespEngineerList(row);
      }
      GetHasFinishedNodeList({ billId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
      GetBillDetail({ id: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.data.AttachList = res.data.Datas.AttachList;
          this.data.SignNodeList = res.data.Datas.SignNodeList;
          this.showEdit = true;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    async onSubmit1() {
      if (this.submitLoading) return;
      this.submitLoading = true;
      try {
        if (
          ["品质审核", "原因分析与改善措施", "FQA确认"].includes(
            this.data.CCURR_NODE
          )
        ) {
          await this.$refs.SubStandardDisposal.onSubmit();
        } else {
          if (this.formData1.DealResult != "1" && !this.formData1.DealContent) {
            this.$message.error("请输入处理意见");
            return;
          }
          if (
            this.formData1.DealResult == "1" &&
            !this.formData1.NextDealEmp &&
            (this.data.CCURR_NODE == "申请审批" ||
              this.data.CCURR_NODE == "工艺经理指派")
          ) {
            this.$message.error("请选择下一节点处理人");
            return;
          }
          if (
            this.data.CCURR_NODE === "计划经理会签" &&
            !this.formData1.dateTime
          ) {
            this.$message.error("请选择计划完成时间");
            return;
          }

          const params = {
            DealContent: this.formData1.DealContent,
            DealResult: this.formData1.DealResult,
            ToNodeName:
              this.formData1.DealResult == "2" ? this.formData1.ToNodeName : "",
            Id: this.data.CID,
            NodeId: this.data.ExamineNode?.CID,
            NodeName: this.data.CCURR_NODE,
            UserName:
              getLocalStorageStore("userInfo")?.CUSER_NAME || "00008467",
            RealName:
              getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "宋永平",
            Kind:
              this.data.ExamineNode?.CEXAMINE_KIND == "00"
                ? "01"
                : this.data.ExamineNode?.CEXAMINE_KIND || "",
            dateTime: this.formData1.dateTime,
            IsNeedManagerAudit: this.formData1.IsNeedManagerAudit, //是否需要总经理审批：true/false
          };
          if (this.data.CCURR_NODE == "分管领导审批") {
            params.Kind = "FGLD";
          }
          //   console.log("params", params);
          //   return;
          const res = await Examine(params);
          if (res.code == 200 && res.data.Success) {
            this.$message.success("审批成功");
            this.showEdit = false;
            this.Search();
          } else {
            this.$message.error(res.data.Content);
          }
        }
      } catch (error) {
        console.error("提交失败:", error);
        this.$message.error("提交失败");
      } finally {
        this.submitLoading = false;
      }
    },
    GetReturnNodeList(row) {
      let params = {
        billId: row.CID,
      };
      GetReturnNodeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.NodeList = res.data.Datas;
        } else {
          this.$message.error(
            res?.msg || res.data.Content || "回退节点获取数据失败"
          );
        }
      });
    }, //获取退回节点
  },
};
</script>
<style lang="scss" scoped>
.SpecialPurchaseOrderApproval {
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
