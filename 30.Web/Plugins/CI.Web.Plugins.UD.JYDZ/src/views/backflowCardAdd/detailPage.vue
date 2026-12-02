<template>
  <div class="detailPage">
    <div
      style="
        text-align: center;
        font-size: 18px;
        font-weight: bold;
        color: #000;
      "
    >
      返工流程卡申请单
    </div>
    <div>
      <el-row style="margin-bottom: 10px">
        <el-col :span="8">
          <div style="line-height: 28px">
            申请人：{{ data.CAPPLICANT_MAN_NAME || data.CAPPLY_NAME }}
          </div>
        </el-col>
        <el-col :span="8">
          <div style="line-height: 28px">
            申请时间：{{ data.CAPPLY_DATE || data.CAPPLICANT_TIME }}
          </div>
        </el-col>
        <el-col :span="8">
          <div style="line-height: 28px">
            表单编号：{{ data.CFORM_NO || data.CNO }}
          </div>
        </el-col>
      </el-row>
    </div>
    <el-row style="width: 100%; height: calc(100% - 60px); overflow: hidden">
      <div
        style="display: flex; height: 96%; overflow-y: auto; flex-wrap: wrap"
      >
        <el-col :span="24">
          <el-descriptions title="" direction="vertical" :column="1" border>
            <!-- 基本信息 -->
            <el-descriptions-item>
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                  "
                >
                  基本信息
                </div>
              </template>
              <el-descriptions
                title=""
                direction="vertical"
                :column="6"
                border
                size="small"
              >
                <el-descriptions-item label="客户名称">
                  <div style="line-height: 28px">{{ data.CCUSTOMER }}</div>
                </el-descriptions-item>
                <el-descriptions-item label="生产型号">
                  <div style="line-height: 28px">{{ data.CITEM_NO }}</div>
                </el-descriptions-item>
                <el-descriptions-item label="Lot卡号">
                  <div style="line-height: 28px">{{ data.CLOT_NO }}</div>
                </el-descriptions-item>
                <el-descriptions-item label="责任工序">
                  <div style="line-height: 28px">
                    {{ data.CRESP_PROCESS_NAME }}
                  </div>
                </el-descriptions-item>
                <el-descriptions-item label="数量">
                  <div style="line-height: 28px">
                    {{ data.CQTY }} {{ data.CUNIT }}
                  </div>
                </el-descriptions-item>
                <el-descriptions-item label="面积">
                  <div style="line-height: 28px">{{ data.CAREA }} FT²</div>
                </el-descriptions-item>
              </el-descriptions>
              <div style="margin: 10px 0">
                <div style="font-weight: bold">返工原因：</div>
                <div style="line-height: 28px; padding: 0 10px">
                  {{ data.CREASON }}
                </div>
              </div>
              <div v-if="AttachList.length > 0" style="margin-top: 10px">
                附件：
                <span
                  v-for="item in AttachList"
                  :key="item.name"
                  @click="edit(item)"
                  style="cursor: pointer; color: #409eff"
                >
                  {{ item.name }}&nbsp;&nbsp;
                </span>
              </div>
            </el-descriptions-item>

            <!-- 返工流程 -->
            <el-descriptions-item v-if="data.CCURR_NODE !== '未提交'" :span="2">
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                  "
                >
                  <span style="flex: 1; text-align: center">返工流程</span>
                  <el-button
                    v-if="
                      isProcessDesign && $route.name === 'backflowCardAppend'
                    "
                    type="primary"
                    size="mini"
                    @click="addReworkFlow"
                    >新增</el-button
                  >
                </div>
              </template>
              <div>
                <vxe-table
                  border
                  align="center"
                  :data="reworkFlowList"
                  height="auto"
                  :edit-config="{
                    trigger: 'click',
                    mode: 'cell',
                    showStatus: true,
                  }"
                >
                  <vxe-column title="序号" type="seq" width="60"></vxe-column>
                  <vxe-column
                    field="CGY_FLOW"
                    title="工艺流程"
                    :edit-render="
                      isEditable
                        ? {
                            name: 'input',
                            attrs: {
                              placeholder: '请输入工艺流程',
                            },
                          }
                        : null
                    "
                  ></vxe-column>
                  <vxe-column
                    field="CREWORK_FLOW"
                    title="返工责任工序"
                    :edit-render="
                      isEditable
                        ? {
                            name: 'input',
                            attrs: {
                              placeholder: '请输入返工责任工序',
                            },
                          }
                        : null
                    "
                  ></vxe-column>
                  <vxe-column
                    field="CPARAMS"
                    title="返工参数说明"
                    width="300"
                    :edit-render="
                      isEditable
                        ? {
                            name: 'input',
                            attrs: {
                              placeholder: '请输入返工参数说明',
                            },
                          }
                        : null
                    "
                  ></vxe-column>
                  <vxe-column
                    field="CRISK"
                    title="风险"
                    :edit-render="
                      isEditable
                        ? {
                            name: 'input',
                            attrs: {
                              placeholder: '请输入风险',
                            },
                          }
                        : null
                    "
                  ></vxe-column>
                  <vxe-column
                    field="CSEND_QTY"
                    title="送板数量"
                    width="90"
                    :edit-render="
                      isEditable
                        ? {
                            name: 'input',
                            attrs: {
                              // type: 'number',
                              // min: '0',
                              placeholder: '请输入送板数量',
                            },
                          }
                        : null
                    "
                  ></vxe-column>
                  <vxe-column
                    field="CREC_QTY"
                    title="收板数量"
                    width="90"
                    :edit-render="
                      isEditable
                        ? {
                            name: 'input',
                            attrs: {
                              // type: 'number',
                              // min: '0',
                              placeholder: '请输入收板数量',
                            },
                          }
                        : null
                    "
                  ></vxe-column>
                  <vxe-column
                    field="CFINISH_DATE"
                    title="完成时间"
                    width="140"
                    :edit-render="
                      isEditable
                        ? {
                            name: 'input',
                            // props: {
                            //   type: 'date',
                            //   clearable: false,
                            //   format: 'yyyy-MM-dd',
                            //   'value-format': 'yyyy-MM-dd'
                            // },
                            attrs: {
                              placeholder: '请输入完成时间',
                            },
                          }
                        : null
                    "
                  ></vxe-column>
                  <vxe-column
                    field="CNG_RECORD"
                    title="不良记录"
                    :edit-render="
                      isEditable
                        ? {
                            name: 'input',
                            attrs: {
                              placeholder: '请输入不良记录',
                            },
                          }
                        : null
                    "
                  ></vxe-column>
                  <vxe-column v-if="showQAColumn" field="CQA" title="QA确认">
                    <template #default="{ row, rowIndex }">
                      <template v-if="isIPQAConfirm">
                        <vxe-input
                          v-model="row.CQA"
                          placeholder="请输入QA确认"
                        ></vxe-input>
                      </template>
                      <template v-else>
                        {{ row.CQA }}
                      </template>
                    </template>
                  </vxe-column>
                  <vxe-column v-if="isEditable" title="操作" width="120">
                    <template #default="{ row }">
                      <el-button
                        type="text"
                        style="color: #f56c6c"
                        @click="removeReworkFlow(row)"
                        >删除</el-button
                      >
                    </template>
                  </vxe-column>
                </vxe-table>
                <div
                  style="
                    display: flex;
                    justify-content: space-between;
                    margin-top: 10px;
                    color: #606266;
                    font-size: 14px;
                  "
                >
                  <div v-if="processDesignInfo">
                    工艺制定：{{ processDesignInfo.name }}
                    {{ processDesignInfo.time }}
                  </div>
                  <div v-if="ipqaInfo">
                    IPQC：{{ ipqaInfo.name }} {{ ipqaInfo.time }}
                  </div>
                </div>
              </div>
            </el-descriptions-item>

            <!-- 返工流程审核 -->
            <el-descriptions-item>
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                  "
                >
                  返工流程审核
                </div>
              </template>
              <div class="form-section">
                <div
                  v-if="
                    ['SC_SIGN', 'ZJ_SIGN', 'IPQA_CONFIRM'].includes(
                      data.CCURR_NODE
                    )
                  "
                  style="
                    font-size: 14px;
                    font-weight: bold;
                    margin-bottom: 10px;
                    color: #303133;
                  "
                >
                  计划完成时间: {{ planFinishTime }}
                </div>
                <vxe-table
                  border
                  :data="auditList"
                  align="center"
                  show-overflow
                >
                  <vxe-column field="node" title="环节" width="120">
                    <template #default="{ row }">
                      {{ row.node }}
                    </template>
                  </vxe-column>
                  <vxe-column
                    field="name"
                    title="审核人"
                    width="100"
                  ></vxe-column>
                  <vxe-column
                    field="time"
                    title="审核时间"
                    width="160"
                  ></vxe-column>
                  <vxe-column field="result" title="审核结果" width="100">
                    <template #default="{ row }">
                      <span
                        :style="{
                          color: row.result === '同意' ? '' : '#F56C6C',
                        }"
                        >{{ row.result }}</span
                      >
                    </template>
                  </vxe-column>
                  <vxe-column
                    field="content"
                    title="审核意见"
                    min-width="200"
                  ></vxe-column>
                </vxe-table>
              </div>
            </el-descriptions-item>

            <!-- 返工流程会签 -->
            <el-descriptions-item>
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                  "
                >
                  返工流程会签
                </div>
              </template>
              <div class="form-section">
                <div
                  v-if="showPlanFinishTime"
                  style="
                    font-size: 14px;
                    font-weight: bold;
                    margin-bottom: 10px;
                    color: #303133;
                  "
                >
                  计划完成时间: {{ planFinishTime }}
                </div>
                <vxe-table border :data="signList" align="center" show-overflow>
                  <vxe-column field="node" title="环节" width="120">
                    <template #default="{ row }">
                      {{ row.node }}
                    </template>
                  </vxe-column>
                  <vxe-column
                    field="name"
                    title="会签人"
                    width="100"
                  ></vxe-column>
                  <vxe-column
                    field="time"
                    title="会签时间"
                    width="160"
                  ></vxe-column>
                  <vxe-column field="result" title="会签结果" width="100">
                    <template #default="{ row }">
                      <span
                        :style="{
                          color: row.result === '同意' ? '' : '#F56C6C',
                        }"
                        >{{ row.result }}</span
                      >
                    </template>
                  </vxe-column>
                  <vxe-column
                    field="content"
                    title="会签意见"
                    min-width="200"
                  ></vxe-column>
                </vxe-table>
              </div>
            </el-descriptions-item>

            <!-- 审批意见表单 -->
            <div v-if="showApprovalForm" style="margin-top: 20px">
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
              <div style="margin: 10px 0">当前节点：{{ data.CCURR_NODE }}</div>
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
                <vxe-form-item
                  v-if="data.CCURR_NODE === '生产/计划经理会签'"
                  title="计划完成时间"
                  field="dateTime"
                  :item-render="{}"
                >
                  <template #default>
                    <el-date-picker
                      v-model="formData1.dateTime"
                      type="datetime"
                      size="mini"
                      style="width: 100%"
                      value-format="yyyy-MM-dd HH:mm:ss"
                      placeholder="请选择计划完成时间"
                    >
                    </el-date-picker>
                  </template>
                </vxe-form-item>
                <vxe-form-item
                  title="意见"
                  field="DealResult"
                  :item-render="{}"
                >
                  <template #default="{ data }">
                    <el-radio label="1" v-model="data.DealResult"
                      >同意</el-radio
                    >
                    <el-radio label="2" v-model="data.DealResult"
                      >退回</el-radio
                    >
                    <el-select
                      style="width: 120px"
                      size="mini"
                      v-if="data.DealResult === '2'"
                      v-model="data.ToNodeName"
                      placeholder="退回节点"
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
          </el-descriptions>
        </el-col>
      </div>
    </el-row>
    <div style="text-align: right; margin-top: 10px">
      <vxe-button type="primary" @click="$emit('cancel')">关闭</vxe-button>
      <vxe-button
        v-if="isEditable"
        status="primary"
        :loading="submitLoading"
        :disabled="submitLoading"
        @click="onSubmit"
      >
        {{ submitLoading ? "提交中..." : "提交" }}
      </vxe-button>
    </div>
  </div>
</template>

<script>
import {
  GetByParentCode,
  GetAll,
  GetItemInfo,
  AddDefectiveData,
  Examine,
  GetRoleAllUser,
  workOrder,
  GetCitemIdItems,
  UploadAttaches,
} from "../../views/DispositionNonconformity/Api";

import {
  SaveReworkRecord,
  ExamineConfirmIPQC,
} from "../../views/backflowCardAppend/Api";

import {
  SaveQualityConfirm,
  ExamineBill,
  SaveFollowUp,
  SaveReasonAnaly,
  SavePrecaution,
  SaveVerify,
  GetEgineerListForGY,
  GetProcessList,
} from "../../views/NonconformingProductApproved/Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";

export default {
  name: "detailPage",
  props: {
    data: {
      type: Object,
      default: () => ({}),
    },
    data1: {
      type: Object,
      default: () => ({}),
    },
    permissionsList: {
      type: Array,
      default: () => [],
    },
  },
  data() {
    return {
      loading: false,
      tableData: [],
      tableData1: [],
      activeName: "基本信息",
      dataValue: [],
      particularsData: {},
      name: "",
      title: "",
      showEdit: false,
      show: false,
      unit: "PNL",
      machineOptions: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      rowObj: {},
      checkList: "",
      headUnitList: [],
      headUnitList1: [],
      AttachList: [],
      reworkAuditList: [],
      reworkFlowList: [],
      // 审批表单数据
      formData1: {
        DealContent: "",
        DealResult: "1",
        ToNodeName: "",
        NextDealEmp: null,
      },
      submitLoading: false,
      auditList: [
        { node: "工艺审核", name: "", time: "", result: "", content: "" },
        { node: "品质审核", name: "", time: "", result: "", content: "" },
        { node: "技术总监批准", name: "", time: "", result: "", content: "" },
      ],
      signList: [
        { node: "计划会签", name: "", time: "", result: "", content: "" },
        { node: "生产会签", name: "", time: "", result: "", content: "" },
        { node: "生产总监会签", name: "", time: "", result: "", content: "" },
        { node: "总经理审批", name: "", time: "", result: "", content: "" },
      ],
    };
  },
  computed: {
    isProcessDesign() {
      return this.data.CCURR_NODE === "工艺制定";
    },
    isIPQAConfirm() {
      return (
        this.$route.name === "backflowCardAppend" &&
        this.data.CCURR_NODE === "IPQC主管确认"
      );
    },
    // 判断是否显示 QA 列
    showQAColumn() {
      if (!this.reworkFlowList || this.reworkFlowList.length === 0)
        return false;
      // 当环节为 IPQA 确认或最后一行有 QA 确认值时显示
      return (
        this.data.CCURR_NODE === "IPQC主管确认" ||
        this.reworkFlowList[this.reworkFlowList.length - 1]?.CQA
      );
    },
    // 判断是否显示返工流程列表
    showReworkFlow() {
      return (
        this.isEditable ||
        (this.reworkFlowList && this.reworkFlowList.length > 0)
      );
    },
    // 判断是否可编辑（只有在backflowCardAppend页面且当前环节为工艺制定时可编辑）
    isEditable() {
      const currentRoute = this.$route.name;
      return (
        currentRoute === "backflowCardAppend" &&
        this.data.CCURR_NODE === "工艺制定"
      );
    },
    // 判断是否显示审批意见表单
    showApprovalForm() {
      return this.data?.ExamineNode?.CKIND === 2;
    },
    // 判断是否显示计划完成时间
    showPlanFinishTime() {
      const showNodes = ["生产/计划经理会签", "生产总监会签", "IPQC主管确认"];
      return showNodes.includes(this.data.CCURR_NODE);
    },
    // 获取计划完成时间
    planFinishTime() {
      const jhSignNodes =
        this.data1.ReworkNodeList?.filter((item) => item.CKIND === "JH_SIGN") ||
        [];
      return jhSignNodes.length > 0
        ? jhSignNodes[jhSignNodes.length - 1].CFINISH_TIME
        : "";
    },
    // 获取工艺制定信息
    processDesignInfo() {
      const gyNodes =
        this.data1.ReworkNodeList?.filter((item) => item.CKIND === "GY") || [];
      if (gyNodes.length === 0) return null;
      const lastGY = gyNodes[gyNodes.length - 1];
      return {
        name: lastGY.CREAL_NAME,
        time: lastGY.CFINISH_TIME,
      };
    },
    // 获取IPQA信息
    ipqaInfo() {
      const ipqaNodes =
        this.data1.ReworkNodeList?.filter(
          (item) => item.CKIND === "IPQA_CONFIRM"
        ) || [];
      if (ipqaNodes.length === 0) return null;
      const lastIPQA = ipqaNodes[ipqaNodes.length - 1];
      return {
        name: lastIPQA.CREAL_NAME,
        time: lastIPQA.CFINISH_TIME,
      };
    },
  },
  watch: {
    "data.CCURR_NODE": {
      handler(newVal) {
        if (
          this.isEditable &&
          (!this.reworkFlowList || this.reworkFlowList.length === 0)
        ) {
          // 如果是可编辑状态且列表为空，添加两条默认数据
          this.initDefaultReworkFlow();
        }
      },
      immediate: true,
    },
    "data1.ReworkNodeList": {
      handler(newVal) {
        if (newVal && newVal.length) {
          // 按 CKIND 分组并取最后一条记录
          const recordMap = newVal.reduce((acc, record) => {
            acc[record.CKIND] = record;
            return acc;
          }, {});

          // 处理审核列表数据
          const auditNodes = {
            GY_APPR: { index: 0, label: "工艺审核" },
            PZ_APPR: { index: 1, label: "品质审核" },
            CTO_APPR: { index: 2, label: "技术总监批准" },
          };

          // 处理会签列表数据
          const signNodes = {
            JH_SIGN: { index: 0, label: "计划会签" },
            SC_SIGN: { index: 1, label: "生产会签" },
            PTO_SIGN: { index: 2, label: "生产总监会签" },
            GM_SIGN: { index: 3, label: "总经理审批" },
          };

          // 重置列表数据
          this.auditList = [
            { node: "工艺审核", name: "", time: "", result: "", content: "" },
            { node: "品质审核", name: "", time: "", result: "", content: "" },
            {
              node: "技术总监批准",
              name: "",
              time: "",
              result: "",
              content: "",
            },
          ];

          this.signList = [
            { node: "计划会签", name: "", time: "", result: "", content: "" },
            { node: "生产会签", name: "", time: "", result: "", content: "" },
            {
              node: "生产总监会签",
              name: "",
              time: "",
              result: "",
              content: "",
            },
            { node: "总经理审批", name: "", time: "", result: "", content: "" },
          ];

          // 更新审核列表数据
          Object.entries(auditNodes).forEach(([kind, config]) => {
            const record = recordMap[kind];
            if (record) {
              this.auditList[config.index] = {
                node: config.label,
                name: record.CREAL_NAME || "",
                time: record.CFINISH_TIME || "",
                result: record.CDEAL_RESULT || "",
                content: record.CCONTENT || "",
              };
            }
          });

          // 更新会签列表数据
          Object.entries(signNodes).forEach(([kind, config]) => {
            const record = recordMap[kind];
            if (record) {
              this.signList[config.index] = {
                node: config.label,
                name: record.CREAL_NAME || "",
                time: record.CFINISH_TIME || "",
                result: record.CDEAL_RESULT || "",
                content: record.CCONTENT || "",
              };
            }
          });
        }
      },
      immediate: true,
      deep: true,
    },
  },
  created() {
    this.init();
  },
  methods: {
    init() {
      // 初始化附件列表
      if (this.data1?.AttachList?.length) {
        this.AttachList = [...this.data1.AttachList];
        this.AttachList.forEach((item) => {
          item.name = item.CPATH.split("/")[item.CPATH.split("/").length - 1];
        });
      }

      // 初始化审核列表
      this.reworkAuditList = this.data1.RecordList || [];

      // 初始化返工流程列表
      this.reworkFlowList = this.data1.RecordList || [];

      // 如果是工艺制定环节且列表为空,则添加两条默认记录
      if (
        this.isEditable &&
        (!this.reworkFlowList || this.reworkFlowList.length === 0)
      ) {
        this.initDefaultReworkFlow();
      }

      // 初始化审批表单
      if (this.showApprovalForm) {
        this.formData1 = {
          DealContent: this.data?.ExamineNode?.CDEAL_CONTETNT || "",
          DealResult: this.data?.ExamineNode?.CDEAL_RESULT?.toString() || "1",
          ToNodeName: this.data?.ExamineNode?.CRETURN_TO_NODE_NAME || "",
          NextDealEmp: null,
        };
      }
    },
    // 处理附件点击事件
    edit(file) {
      // 在新窗口中打开文件
      window.open(window.location.origin + "/" + file.CPATH);
    },
    initDefaultReworkFlow() {
      this.reworkFlowList = [
        this.getDefaultReworkFlow(),
        this.getDefaultReworkFlow(),
      ];
    },
    getDefaultReworkFlow() {
      return {
        CGY_FLOW: "",
        CREWORK_FLOW: "",
        CPARAMS: "",
        CRISK: "",
        CSEND_QTY: "",
        CREC_QTY: "",
        CFINISH_DATE: "",
        CNG_RECORD: "",
        CQA: "",
      };
    },
    addReworkFlow() {
      this.reworkFlowList.push({
        CGY_FLOW: "",
        CREWORK_FLOW: "",
        CPARAMS: "",
        CRISK: "",
        CSEND_QTY: "",
        CREC_QTY: "",
        CFINISH_DATE: "",
        CNG_RECORD: "",
        CQA: "",
      });
    },
    removeReworkFlow(row) {
      const index = this.reworkFlowList.indexOf(row);
      if (index > -1) {
        this.reworkFlowList.splice(index, 1);
      }
    },
    isLastRow($index) {
      return $index === this.reworkFlowList.length - 1;
    },
    async onSubmit() {
      if (this.submitLoading) return;
      this.submitLoading = true;

      try {
        if (this.isIPQAConfirm) {
          // IPQC主管确认环节的特殊处理
          const lastRecord =
            this.reworkFlowList[this.reworkFlowList.length - 1];
          if (!lastRecord.CQA) {
            this.$message.error("请填写最后一行的QA确认");
            return;
          }

          const params = {
            CID: this.data.CID,
            Mode: 2,
            CAPPLY_NAME:
              getLocalStorageStore("userInfo")?.CUSER_NAME || "00006042",
            RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "唐敏",
            RecordList: this.reworkFlowList,
          };

          const res = await ExamineConfirmIPQC(params);
          if (res.code === 200 && res.data.Success) {
            this.$message.success("提交成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content || res.msg);
          }
        } else {
          // 原有的提交逻辑
          if (this.isEditable) {
            // 工艺制定环节的提交逻辑
            const params = {
              CID: this.data.CID || 0,
              CCUSTOMER: this.data.CCUSTOMER,
              CLOT_NO: this.data.CLOT_NO,
              CITEM_NO: this.data.CITEM_NO,
              CRESP_PROCESS_ID: this.data.CRESP_PROCESS_ID,
              CQTY: this.data.CQTY,
              CUNIT: this.data.CUNIT,
              CAREA: this.data.CAREA,
              CAPPLY_NAME: this.data.CAPPLY_NAME,
              CAPPLY_DATE: this.data.CAPPLY_DATE,
              CNO: this.data.CNO,
              CRESP_PROCESS_NAME: this.data.CRESP_PROCESS_NAME,
              CREASON: this.data.CREASON,
              Mode: "2",
              AttachList: this.AttachList || [],
              RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME,
              RecordList: this.reworkFlowList,
              ExamineNode: this.data.ExamineNode,
            };

            const res = await SaveReworkRecord(params);
            if (res.code === 200 && res.data.Success) {
              this.$message.success("提交成功");
              this.$emit("cancel");
            } else {
              this.$message.error(res.data.Content || res.msg);
            }
          }
        }
      } catch (error) {
        console.error("提交失败:", error);
        this.$message.error("提交失败");
      } finally {
        this.submitLoading = false;
      }
    },
    getResultText(result) {
      switch (result) {
        case "1":
          return "同意";
        case "2":
          return "退回";
        case "3":
          return "不同意";
        default:
          return "";
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.detailPage {
  height: calc(100vh - 275px);
  overflow: hidden;

  /* 全局滚动条样式 */
  ::v-deep {
    .el-upload--picture-card {
      width: 100px;
      height: 100px;
      line-height: 100px;
    }

    .vxe-table--body-wrapper {
      height: auto !important;
    }

    .el-upload-list--picture-card .el-upload-list__item {
      width: 100px;
      height: 100px;
    }
  }

  ::-webkit-scrollbar {
    height: 15px !important;
  }

  ::-webkit-scrollbar {
    height: 10px !important;
  }

  ::-webkit-scrollbar {
    width: 7px;
    height: 7px;
  }

  ::-webkit-scrollbar,
  ::-webkit-scrollbar-track-piece {
    background-color: transparent;
  }

  ::-webkit-scrollbar-thumb {
    border-radius: 5px;
    background-color: hsla(225, 4%, 58%, 0.3);
  }

  ::-webkit-scrollbar,
  ::-webkit-scrollbar-track-piece {
    background-color: transparent;
  }

  // .vxe-modal--wrapper .vxe-modal--content{
  //   padding: 0 .8em;
  // }

  .editable {
    color: #409eff;
    cursor: pointer;
  }
}

.form-section {
  margin-bottom: 20px;

  .section-title {
    font-size: 14px;
    font-weight: bold;
    margin-bottom: 10px;
    color: #303133;
  }
}
</style>
