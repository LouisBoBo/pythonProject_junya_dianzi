<template>
  <!-- 不合格品待审批审批 -->
  <div class="NonconformingProductApproved">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <!-- <template #buttons>
        <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="addProject">新增</vxe-button>
      </template> -->
      <template #tools>
        <vxe-form :data="formData" title-align="right" title-colon>
          <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
            <template #default="{ data }">
              <el-date-picker
                style="width: 280px"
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
          <vxe-form-item title="发起工序" field="ProcessName" :item-render="{}">
            <template #default="{ data }">
              <el-select
                filterable
                remote
                style="width: 140px"
                size="mini"
                v-model="data.ProcessName"
                placeholder="请选择发起工序"
              >
                <el-option
                  v-for="item in options2"
                  :key="item.CPROCESS_NO"
                  :label="item.CPROCESS_NAME"
                  :value="item.CPROCESS_NAME"
                ></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="料号/批次" field="ItemNo" :item-render="{}">
            <template #default="{ data }">
              <el-input
                v-model="data.ItemNo"
                size="mini"
                style="width: 140px"
                placeholder="请输入料号/批次"
              ></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="Lot卡号" field="LotNo" :item-render="{}">
            <template #default="{ data }">
              <el-input
                v-model="data.LotNo"
                size="mini"
                style="width: 140px"
                placeholder="请输入Lot卡号"
              ></el-input>
            </template>
          </vxe-form-item>
          <!-- <vxe-form-item title="关键字" field="condition" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="data.condition" size='mini' placeholder="请输入工单/型号/pnl码" clearable></vxe-input>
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
              <vxe-button
                icon="el-icon-upload"
                size="mini"
                @click="exportAllDataEvent"
                >导出</vxe-button
              >
              <vxe-button status="primary" size="mini" @click="viewImage"
                >流程图</vxe-button
              >
              <!-- <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="Add">新增</vxe-button> -->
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
      <vxe-column type="seq" title="序号" width="80"></vxe-column>
      <vxe-column
        field="CAPPLICANT_DEPARTMENT"
        min-width="100"
        title="申请单位"
      ></vxe-column>
      <vxe-column
        field="CAPPLICANT_MAN"
        min-width="100"
        title="申请人"
      ></vxe-column>
      <vxe-column
        field="CAPPLICANT_TIME"
        min-width="160"
        title="日期"
      ></vxe-column>
      <vxe-column field="CABNORMAL_TYPE" min-width="100" title="异常类型">
        <template #default="{ row }">
          {{ CNG_TYPE(row.CABNORMAL_TYPE) }}
        </template>
      </vxe-column>
      <vxe-column field="CNG_TYPE" width="100" title="不良类型"> </vxe-column>
      <vxe-column field="CLOT" min-width="100" title="料号/批号"></vxe-column>
      <vxe-column field="CLOT_NO" min-width="130" title="Lot卡号"></vxe-column>
      <vxe-column
        field="CPROCESS_NAME"
        min-width="150"
        title="申请工序"
      ></vxe-column>
      <vxe-column
        field="CHECK_NUMBER"
        min-width="100"
        title="抽检数量"
      ></vxe-column>
      <vxe-column
        field="CNG_NUMBER"
        min-width="100"
        title="不良数量"
      ></vxe-column>
      <vxe-column field="CNG_RATE" min-width="100" title="不良率"></vxe-column>
      <vxe-column field="CIS_FINISH" min-width="100" title="完成情况">
        <template #default="{ row }">
          {{ row.CIS_FINISH == 1 ? "已完成" : "未完成" }}
        </template>
      </vxe-column>
      <vxe-column
        field="CCURR_NODE"
        min-width="100"
        title="当前环节"
      ></vxe-column>
      <vxe-column field="" min-width="100" title="详情" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">处理</el-button>
          <!-- <el-button v-if="row.Flow_NO == '审批意见'" type="text" @click='edit1(row)'>关闭</el-button> -->
        </template>
      </vxe-column>
    </vxe-table>
    <!-- <vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="[
          'PrevJump',
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'NextJump',
          'Sizes',
          'FullJump',
          'Total',
        ]">
    </vxe-pager> -->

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
        <div style="padding: 20px 0" class="boxCard">
          <el-tabs type="border-card" v-model="activeName">
            <el-tab-pane label="基本信息" name="基本信息">
              <div
                style="height: 100%; overflow: auto; width: 100%; display: flex"
              >
                <div style="width: 70%; flex: 1">
                  <SubStandardDisposal
                    :Rowdata="data"
                    :data1="data1"
                    ref="SubStandardDisposal"
                    :permissionsList="permissionsList"
                    @cancel="cancel"
                    @cancel1="cancel1"
                  >
                  </SubStandardDisposal>
                </div>
                <div
                  v-if="
                    data.ExamineNode?.CKIND == 2 &&
                    data.CCURR_NODE != '责任单位主管确认' &&
                    data.CCURR_NODE != '工艺工程师确认'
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
                    <vxe-form-item
                      title="意见"
                      field="DealResult"
                      :item-render="{}"
                    >
                      <template #default="{ data: _data }">
                        <el-radio
                          label="1"
                          v-model="_data.DealResult"
                          @change="_data.ToNodeName = ''"
                          >同意</el-radio
                        >
                        <el-radio label="2" v-model="_data.DealResult"
                          >退回</el-radio
                        >
                        <el-select
                          style="width: 120px"
                          size="mini"
                          v-if="
                            data.CCURR_NODE == '部门经理审批' ||
                            data.CCURR_NODE == '技术总监审批' ||
                            data.CCURR_NODE == '总经理审批'
                          "
                          :disabled="_data.DealResult != '2'"
                          v-model="_data.ToNodeName"
                          placeholder="退回节点"
                        >
                          <el-option
                            v-for="imte in NodeList"
                            :key="imte.CNAME"
                            :label="imte.CNAME"
                            :value="imte.CNAME"
                          ></el-option>
                        </el-select>
                      </template>
                    </vxe-form-item>
                    <!-- 申请审批指派 -->
                    <vxe-form-item
                      title="指派"
                      v-if="
                        formData1.DealResult != '2' &&
                        (data.CCURR_NODE == '申请审批' ||
                          data.CCURR_NODE == '工艺经理指派' ||
                          data.CCURR_NODE == '责任部经理指派')
                      "
                      field="DealResult"
                      :item-render="{}"
                    >
                      <template #default="{ data: _data }">
                        <div>
                          <el-select
                            style="width: 120px"
                            size="mini"
                            value-key="cid"
                            v-model="formData1.NextDealEmp"
                            placeholder="指派处理人"
                          >
                            <el-option
                              v-for="imte in NextDealEmpList"
                              :key="imte.corg_id"
                              :label="imte.cdisplay_name"
                              :value="imte"
                            >
                            </el-option>
                          </el-select>
                        </div>
                      </template>
                    </vxe-form-item>
                  </vxe-form>
                </div>
              </div>
            </el-tab-pane>
            <el-tab-pane label="流转信息" name="流转信息">
              <vxe-table
                ref="xTable"
                border
                align="center"
                show-overflow
                keep-source
                :loading="loading"
                resizable
                :row-config="{ isHover: true, isCurrent: true }"
                :data="tableData1"
              >
                <vxe-column type="seq" title="序号" width="80"></vxe-column>
                <vxe-column
                  field="CNAME"
                  width="160"
                  title="节点名称"
                ></vxe-column>
                <vxe-column
                  field="CDEAL_TIME"
                  width="180"
                  title="处理时间"
                ></vxe-column>
                <vxe-column
                  field="CDEAL_MAN"
                  width="100"
                  title="处理人"
                ></vxe-column>
                <vxe-column field="CDEAL_RESULT" width="100" title="处理结果">
                  <template #default="{ row }">
                    {{ CDEAL_RESULT(row.CDEAL_RESULT) }}
                  </template>
                </vxe-column>
                <vxe-column
                  field="CDEAL_CONTETNT"
                  min-width="120"
                  title="处理意见"
                >
                </vxe-column>
                <vxe-column
                  field="CRETURN_TO_NODE_NAME"
                  width="160"
                  title="退回节点"
                >
                  <template #default="{ row }">
                    <span
                      v-if="
                        row.CDEAL_RESULT == '2' && !row.CRETURN_TO_NODE_NAME
                      "
                    >
                      退回上一环节
                    </span>
                    <span v-else>
                      {{ row.CRETURN_TO_NODE_NAME }}
                    </span>
                  </template>
                </vxe-column>
              </vxe-table>
            </el-tab-pane>
          </el-tabs>
        </div>
      </template>
      <template #footer>
        <div style="text-align: right">
          <!-- <vxe-button type="primary" @click="cancel()">关闭</vxe-button> -->
          <vxe-button
            :disabled="submitFlag"
            status="primary"
            @click="onSubmit1()"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
    <!-- 图片弹窗 -->
    <vxe-modal
      title="查看流程图"
      v-model="showImgeModal"
      width="800"
      height="650"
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
  GetAllPrinters,
  WatingForExaminDefectiveBillForMe,
  UpdateDefectiveData,
  GetPnlCodeDetail,
  GetUserRole,
  GetBillDetail,
  GetRoleAllUser,
  Examine,
  ExamineBill,
  GetReturnNodeList,
  GetHasFinishedNodeList,
  GetEgineerListForIPQA,
  GetEgineerListForGY,
  GetRespEngineerList,
  GetAll,
} from "./Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
import SubStandardDisposal from "../../components/SubStandardDisposal/SubStandardDisposal.vue";
export default {
  name: "NonconformingProductApproved",
  components: {
    SubStandardDisposal,
  },
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      activeNames: ["1"],
      particularsData: {},
      activeName: "基本信息",
      name: "", //搜索框
      title: "",
      data1: "",
      showEdit: false,
      showImgeModal: false,
      Imgesrc: `${process.env.BASE_URL}Images/bhgplct.png`, //
      formData: {
        ProcessName: "", // 发起工序
        ItemNo: "", // 料号/批次
        LotNo: "", // Lot卡号
      },
      formData1: {
        DealContent: "", //
        DealResult: "1", //
        ToNodeName: "", //
        NextDealEmp: "", //
      },

      classOptions: [
        { value: "A", label: "A" },
        { value: "B", label: "B" },
      ],
      machineOptions: [],
      typeOptions: [
        { value: "01", label: "内层" },
        { value: "02", label: "开料" },
        { value: "03", label: "内转外" },
      ],
      transcodingOptions: [
        { value: 0, label: "全部" },
        { value: 1, label: "补码" },
        { value: 4, label: "转码" },
      ],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      data: {},
      permissionsList: [],
      NodeList: [],
      NextDealEmpList: [],
      options2: [],
      submitFlag: false,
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
    // this.getCUstomer();
    this.onSubmit();
    this.GetAll();
  },
  methods: {
    viewImage() {
      // this.Imgesrc= require("../../../public/Images/bhgplct.png")
      // this.Imgesrc=''
      // console.log(this.Imgesrc,'999');
      this.showImgeModal = true;
    },
    GetEgineerListForIPQA() {
      GetEgineerListForIPQA().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.NextDealEmpList = res.data.Datas;
          this.NextDealEmpList.push({
            cdisplay_name: "唐敏",
            cid: "361",
            corg_id: "3",
            corg_name: "PCB-品质部",
            corg_no: "03",
            crole_code: "UN-ENGINEER",
            crole_name: "工程师",
            cuser_name: "00006042",
          });
        } else {
          this.$message.error(res.data.Content);
          this.NextDealEmpList = [];
        }
      });
    },
    GetAll(condition) {
      GetAll(condition || "").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options2 = res.data.Datas;
        } else {
          this.options2 = [];
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    GetEgineerListForGY() {
      GetEgineerListForGY().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.NextDealEmpList = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
          this.NextDealEmpList = [];
        }
      });
    },
    GetRespEngineerList(row) {
      GetRespEngineerList({ id: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.NextDealEmpList = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
          this.NextDealEmpList = [];
        }
      });
    },
    edit(row) {
      this.data = { ...row };
      this.activeName = "基本信息";
      this.NodeList = [];
      if (
        row.CCURR_NODE == "部门经理审批" ||
        row.CCURR_NODE == "技术总监审批" ||
        row.CCURR_NODE == "总经理审批"
      ) {
        this.GetReturnNodeList(row);
      }
      if (row.CCURR_NODE == "申请审批") {
        this.GetEgineerListForIPQA();
      }
      if (row.CCURR_NODE == "工艺经理指派") {
        this.GetEgineerListForGY();
      }
      if (row.CCURR_NODE == "责任部经理指派") {
        this.GetRespEngineerList(row);
      }
      GetBillDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log(res.data.Datas);
          this.data1 = res.data.Datas;
          this.title = "不合格品处理";
          this.formData1 = {
            DealContent: "", // 发起工序
            DealResult: "1", // 料号/批次
            ToNodeName: "", // 驳回节点
            NextDealEmp: "", // 指派人
          };
          this.showEdit = true;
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
    CDEAL_RESULT(val) {
      let obj = {
        0: "未处理",
        1: "同意",
        2: "退回",
        3: "驳回",
      };
      return obj[val];
    },
    edit1(row) {
      GetUserRole(getLocalStorageStore("userInfo")?.CUSER_NAME).then((res) => {
        if (res.code == 200 && res.data.Success) {
          let arr = res.data.Datas.map((imte) => imte.CROLE_CODE);
          if (arr.includes("UN-02")) {
            //提示是否关闭
            this.$confirm("是否关闭该条数据?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning",
            })
              .then(() => {
                let obj = { ...row };
                obj.Flow_NO = "关闭";
                UpdateDefectiveData(obj).then((res) => {
                  if (res.code == 200 && res.data.Success) {
                    this.$message.success("关闭成功");
                    this.onSubmit();
                  } else {
                    this.$message.error(res.data.Content);
                  }
                });
              })
              .catch(() => {});
          } else {
            this.$message.error("没有权限");
          }
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    CNG_TYPE(val) {
      let obj = {
        0: "来料",
        1: "制程",
        2: "FQA",
        3: "客诉",
        4: "退货",
        5: "其他",
      };
      return obj[val];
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
    },

    exportAllDataEvent() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        ...this.formData,
        condition: this.formData.TransferMode,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        PageIndex: 1,
        PageSize: this.pageParams.totalResult,
      };
      WatingForExaminDefectiveBillForMe(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.length) {
            res.data.Datas.forEach((element) => {
              element.CSTATUS == "1"
                ? (element.CSTATUS = "锁定")
                : (element.CSTATUS = "未锁");
            });
            this.$refs.xTable.exportData({
              filename: "不合格品报表",
              type: "xlsx",
              isHeader: true,
              isFooter: true,
              data: res.data.Datas,
              columnFilterMethod: (row) => {
                if (row.$columnIndex == 0 || row.$columnIndex == 11) {
                  return false;
                }
                return true;
              },
            });
          } else {
            this.$message.error("暂无数据导出");
          }
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    Add() {
      GetUserRole(getLocalStorageStore("userInfo")?.CUSER_NAME).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.permissionsList = res.data.Datas.map((imte) => imte.CROLE_CODE);
          this.title = "不合格品处理";
          this.showEdit = true;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    cancel() {
      this.data = {};
      this.onSubmit();
      this.showEdit = false;
      this.submitFlag = false;
    },
    cancel1() {
      this.submitFlag = false;
    },
    GetAllPrinters() {
      GetAllPrinters().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.machineOptions = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    pageChange() {
      this.WatingForExaminDefectiveBillForMe();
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
    WatingForExaminDefectiveBillForMe() {
      // this.formData.TransferMode=this.formData.TransferMode||0

      const params = {
        SDate: this.dataValue[0], // 默认选最近一个月
        EDate: this.dataValue[1],
        // "PageSize": this.pageParams.pageSize,
        // "PageIndex": this.pageParams.currentPage,
        ProcessName: this.formData.ProcessName, // 1:已完成 0：未完成 2：全部
        ItemNo: this.formData.ItemNo, // 1:已完成 0：未完成 2：全部
        LotNo: this.formData.LotNo, // 1:已完成 0：未完成 2：全部
        LoginUserName: getLocalStorageStore("userInfo")?.CUSER_NAME || "00010508", //登录名
      };
      WatingForExaminDefectiveBillForMe(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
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

    onSubmit() {
      this.loading = true;
      this.WatingForExaminDefectiveBillForMe();
    },
    onSubmit1(value) {
      this.submitFlag = true;
      if (this.data.ExamineNode?.CKIND != 2) {
        this.$refs.SubStandardDisposal.onSubmit();
      } else {
        if (this.formData1.DealResult == "2" && !this.formData1.DealContent) {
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
          this.data.CCURR_NODE == "部门经理审批" ||
          this.data.CCURR_NODE == "技术总监审批" ||
          this.data.CCURR_NODE == "总经理审批"
        ) {
          let params = {
            ...this.formData1,
            Id: this.data.CID,
            ToNodeName:
              this.formData1.DealResult == 1 ? "" : this.formData1.ToNodeName,
            NodeId: this.data.ExamineNode?.CID,
            NodeName: this.data.CCURR_NODE,
            Kind: this.data.ExamineNode?.CEXAMINE_KIND,
            UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
            RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
          };
          ExamineBill(params).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success("保存成功");
              this.showEdit = false;
              this.submitFlag = false;
              this.WatingForExaminDefectiveBillForMe();
            } else {
              this.$message.error(res.data.Content);
            }
          });
        } else {
          // 责任部门/工艺部门：左侧文本框填写，意见直接同意
          let DealResult = this.formData1.DealResult;
          let DealContent = this.formData1.DealContent;
          if (
            this.data.CCURR_NODE == "责任单位主管确认" ||
            this.data.CCURR_NODE == "工艺工程师确认"
          ) {
            const childData = this.$refs.SubStandardDisposal?.data || {};
            DealResult = "1";
            DealContent =
              this.data.CCURR_NODE == "责任单位主管确认"
                ? childData.CCONFIG_RESULT_ZRZG
                : childData.CCONFIG_RESULT_GY;
          }
          let params = {
            Id: this.data.CID, // 业务表单ID
            NodeId: this.data.ExamineNode?.CID, //节点ID
            NodeName: this.data.CCURR_NODE, //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺审批/品质部跟进验证审批)
            DealResult: DealResult, //1:同意 2：退回
            DealContent: DealContent, //处理意见
            NextDealEmp: this.formData1.NextDealEmp, //处理意见
            UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
            RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
            UserId: getLocalStorageStore("userInfo")?.CID, //申请人 //处理人姓名
          };

          Examine(params).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success("审批成功");
              this.showEdit = false;
              this.submitFlag = false;
              this.WatingForExaminDefectiveBillForMe();
            } else {
              this.$message.error(res.data.Content);
            }
          });
        }
      }
    },
    //重置
    reset() {
      this.loading = true;
      this.WatingForExaminDefectiveBillForMe();
    },
  },
};
</script>
<style lang="scss" scoped>
.NonconformingProductApproved {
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
  .boxCard {
    :deep(.vxe-table--body-wrapper) {
      height: calc(100vh - 325px);
    }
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
