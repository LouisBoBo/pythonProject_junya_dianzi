<template>
  <div class="SpecialPurchaseOrder">
    <div
      style="
        text-align: center;
        font-size: 18px;
        font-weight: bold;
        color: #000;
      "
    >
      特采申请单
    </div>
    <div>
      <el-row style="margin-bottom: 10px">
        <el-col :span="8">
          <div style="text-align: left">
            <span>申请人：{{ data.CAPPLY_NAME }}</span>
          </div>
        </el-col>
        <el-col :span="8">
          <div style="text-align: left">
            <span>申请时间：{{ data.CAPPLY_DATE }}</span>
          </div>
        </el-col>
        <el-col :span="8">
          <div style="text-align: right">
            <span>表单编号：{{ data.CNO }}</span>
          </div>
        </el-col>
      </el-row>
    </div>
    <el-row style="width: 100%; height: calc(100% - 40px); overflow: hidden">
      <div
        style="display: flex; height: 100%; overflow-y: auto; flex-wrap: wrap"
      >
        <el-col :span="24">
          <el-descriptions title="" direction="vertical" :column="7" border>
            <el-descriptions-item label="客户代码" style="margin-bottom: 10px">
              <vxe-input
                size="mini"
                style="width: 100%"
                v-model="data.CCUSTOMER"
                placeholder=""
                disabled
              ></vxe-input>
            </el-descriptions-item>
            <el-descriptions-item label="申请工序">
              <el-select
                filterable
                remote
                style="width: 100%"
                size="mini"
                disabled
                v-model="data.CAPPLY_PROCESS_NAME"
                value-key="CPROCESS_ID"
                placeholder="请选择申请工序"
              >
                <el-option
                  v-for="item in options2"
                  :key="item.CPROCESS_NO"
                  :label="item.CPROCESS_NAME"
                  :value="item"
                ></el-option>
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="责任工序">
              <el-select
                clearable
                filterable
                remote
                style="width: 100%"
                size="mini"
                disabled
                v-model="data.CRESP_PROCESS_NAME"
                placeholder="请选择责任工序"
              >
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="生产料号">
              <el-select
                clearable
                filterable
                remote
                :filter-method="GetCitemIdItems"
                style="width: 100%"
                size="mini"
                disabled
                v-model="data.CITEM_NO"
                placeholder="请选择生产料号"
              >
                <el-option
                  v-for="item in CLOT_List"
                  :key="item.CITEM_ID"
                  :label="item.CITEM_NO"
                  :value="item.CITEM_NO"
                >
                </el-option>
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="周期">
              <el-input
                v-model="data.CCYCLE"
                style="width: 100%"
                placeholder="周期"
                size="mini"
                disabled
                min="0"
              ></el-input>
            </el-descriptions-item>
            <el-descriptions-item label="不良数量">
              <el-input
                size="mini"
                style="width: 100%"
                v-model="data.CQTY"
                type="number"
                min="40"
                placeholder="不良数量"
                disabled
              >
                <el-select
                  v-model="data.CUNIT"
                  slot="append"
                  style="width: 70px"
                >
                  <el-option label="PNL" value="PNL"></el-option>
                  <el-option label="PCS" value="PCS"></el-option>
                  <el-option label="SET" value="SET"></el-option> </el-select
              ></el-input>
            </el-descriptions-item>
            <el-descriptions-item label="缺陷名称">
              <vxe-input
                size="mini"
                style="width: 100%"
                v-model="data.CNG_NAME"
                placeholder="缺陷名称"
                disabled
              ></vxe-input>
            </el-descriptions-item>
            <el-descriptions-item
              label="缺陷描述"
              style="margin-bottom: 10px"
              :span="7"
            >
              <vxe-textarea
                placeholder="请输入缺陷描述"
                :autosize="{ minRows: 3, maxRows: 5 }"
                v-model="data.CNG_DESC"
                disabled
              ></vxe-textarea>
              <div v-if="AttachList.length > 0" style="margin-top: 10px">
                附件：
                <span
                  v-for="item in filteredAttachList('01')"
                  :key="item.name"
                  @click="edit(item)"
                  style="cursor: pointer; color: #409eff"
                >
                  {{ item.name }}&nbsp;&nbsp;
                </span>
              </div>
            </el-descriptions-item>
            <el-descriptions-item :span="7">
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                  "
                >
                  品质确认
                </div>
              </template>
              <template>
                <div>
                  <div style="margin-bottom: 2px; padding: 4px">
                    责任区不良品处理判定:
                    <el-radio-group
                      v-model="radio"
                      @change="change1"
                      :disabled="disabled.品质审核 || Query.length > 0"
                    >
                      <el-radio label="厂内评估特采放行"
                        >厂内评估特采放行</el-radio
                      >
                      <el-radio label="客户同意让步接收"
                        >客户同意让步接收</el-radio
                      >
                    </el-radio-group>
                  </div>
                  <div style="margin-bottom: 2px; padding: 4px">
                    补充意见：
                    <vxe-textarea
                      placeholder=""
                      :autosize="{ minRows: 2, maxRows: 3 }"
                      v-model="data.CPZ_ADD_COMMENT"
                      :disabled="disabled.品质审核 || Query.length > 0"
                    >
                    </vxe-textarea>
                  </div>
                  <div
                    v-if="data.CCURR_NODE == '品质审核' && !Query.length > 0"
                    style="margin-top: 10px"
                  >
                    附件上传：
                    <el-tag
                      v-for="item in filteredAttachList('02')"
                      @close="close1(item)"
                      :hit="false"
                      closable
                      :key="item.name"
                      effect="plain"
                      style="cursor: pointer; color: #409eff"
                    >
                      <span @click="edit(item)">
                        {{ item.name }}&nbsp;&nbsp;
                      </span>
                    </el-tag>
                    <el-upload
                      action="#"
                      style="margin-top: 10px"
                      :disabled="disabled.品质审核 || Query.length > 0"
                      list-type="picture-card"
                      :on-change="onChange"
                      :before-remove="handleRemove"
                      :file-list="fileList"
                      :auto-upload="false"
                    >
                      <i slot="default" class="el-icon-plus"></i>
                    </el-upload>
                  </div>
                  <div v-else style="margin-top: 10px">
                    附件：
                    <span
                      v-for="item in filteredAttachList('02')"
                      :key="item.name"
                      @click="edit(item)"
                      style="cursor: pointer; color: #409eff"
                    >
                      {{ item.name }}&nbsp;&nbsp;
                    </span>
                  </div>
                  <div style="margin-top: 10px; display: flex; width: 100%">
                    <div style="width: 50%; line-height: 30px">
                      <span>
                        审核人：{{ data.CPZ_MAN }}&nbsp;&nbsp;{{
                          data.CPZ_DATE
                        }}
                      </span>
                    </div>
                  </div>
                </div>
              </template>
            </el-descriptions-item>
            <el-descriptions-item :span="7">
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                  "
                >
                  原因分析（责任部门）
                </div>
              </template>
              <template>
                <div>
                  <div style="margin-bottom: 2px; padding: 4px">
                    <vxe-textarea
                      placeholder=""
                      :autosize="{ minRows: 2, maxRows: 3 }"
                      v-model="data.CGY_REASON_ANALY"
                      :disabled="
                        disabled.原因分析与改善措施 || Query.length > 0
                      "
                    >
                    </vxe-textarea>
                  </div>

                  <div
                    v-if="
                      data.CCURR_NODE == '原因分析与改善措施' &&
                      !Query.length > 0
                    "
                    style="margin-top: 10px"
                  >
                    附件上传：
                    <el-tag
                      v-for="item in filteredAttachList('03')"
                      @close="close1(item)"
                      :hit="false"
                      closable
                      :key="item.name"
                      effect="plain"
                      style="cursor: pointer; color: #409eff"
                    >
                      <span @click="edit(item)">
                        {{ item.name }}&nbsp;&nbsp;
                      </span>
                    </el-tag>
                    <el-upload
                      action="#"
                      style="margin-top: 10px"
                      :disabled="
                        disabled.原因分析与改善措施 || Query.length > 0
                      "
                      list-type="picture-card"
                      :on-change="onChange"
                      :before-remove="handleRemove"
                      :file-list="fileList"
                      :auto-upload="false"
                    >
                      <i slot="default" class="el-icon-plus"></i>
                    </el-upload>
                  </div>
                  <div v-else style="margin-top: 10px">
                    附件：
                    <span
                      v-for="item in filteredAttachList('03')"
                      :key="item.name"
                      @click="edit(item)"
                      style="cursor: pointer; color: #409eff"
                    >
                      {{ item.name }}&nbsp;&nbsp;
                    </span>
                  </div>
                  <div style="margin-top: 10px; display: flex; width: 100%">
                    <div style="width: 25%; line-height: 30px">
                      <span>
                        分析人：{{ data.CGY_MAN_IN }}&nbsp;&nbsp;{{
                          data.CGY_DATE_IN
                        }}
                      </span>
                    </div>
                    <div style="width: 75%; line-height: 30px">
                      <span>
                        责任工序主管：{{ data.CGY_MAN }}&nbsp;&nbsp;{{
                          data.CGY_DATE
                        }}
                      </span>
                    </div>
                  </div>
                </div>
              </template>
            </el-descriptions-item>
            <el-descriptions-item :span="7">
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                  "
                >
                  纠正和预防措施（责任部门）
                </div>
              </template>
              <template>
                <div>
                  <div style="margin-bottom: 2px; padding: 4px">
                    <vxe-textarea
                      placeholder=""
                      :autosize="{ minRows: 2, maxRows: 3 }"
                      v-model="data.CGY_CORR_ACTION"
                      :disabled="
                        disabled.原因分析与改善措施 || Query.length > 0
                      "
                    >
                    </vxe-textarea>
                  </div>

                  <div
                    v-if="
                      data.CCURR_NODE == '原因分析与改善措施' &&
                      !Query.length > 0
                    "
                    style="margin-top: 10px"
                  >
                    附件上传：
                    <el-tag
                      v-for="item in filteredAttachList('04')"
                      @close="close1(item)"
                      :hit="false"
                      closable
                      :key="item.name"
                      effect="plain"
                      style="cursor: pointer; color: #409eff"
                    >
                      <span @click="edit(item)">
                        {{ item.name }}&nbsp;&nbsp;
                      </span>
                    </el-tag>
                    <el-upload
                      action="#"
                      style="margin-top: 10px"
                      :disabled="
                        disabled.原因分析与改善措施 || Query.length > 0
                      "
                      list-type="picture-card"
                      :on-change="onChange1"
                      :before-remove="handleRemove"
                      :file-list="fileList1"
                      :auto-upload="false"
                    >
                      <i slot="default" class="el-icon-plus"></i>
                    </el-upload>
                  </div>
                  <div v-else style="margin-top: 10px">
                    附件：
                    <span
                      v-for="item in filteredAttachList('04')"
                      :key="item.name"
                      @click="edit(item)"
                      style="cursor: pointer; color: #409eff"
                    >
                      {{ item.name }}&nbsp;&nbsp;
                    </span>
                  </div>
                  <div style="margin-top: 10px; display: flex; width: 100%">
                    <div style="width: 25%; line-height: 30px">
                      <span>
                        分析人：{{ data.CGY_MAN_IN }}&nbsp;&nbsp;{{
                          data.CGY_DATE_IN
                        }}
                      </span>
                    </div>
                    <div style="width: 75%; line-height: 30px">
                      <span>
                        责任工序主管：{{ data.CGY_MAN }}&nbsp;&nbsp;{{
                          data.CGY_DATE
                        }}
                      </span>
                    </div>
                  </div>
                </div>
              </template>
            </el-descriptions-item>
            <el-descriptions-item :span="7">
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                  "
                >
                  特采品标识
                </div>
              </template>
              <template>
                <div style="margin-bottom: 2px; padding: 4px">
                  <el-checkbox-group
                    v-model="checkList1"
                    :disabled="disabled.FQA确认 || Query.length > 0"
                  >
                    <el-checkbox label="板边划线"></el-checkbox>
                    <vxe-input
                      style="margin-left: 10px"
                      v-model="data.CPZ_UNDER_LINE_DESC"
                      width="150%"
                      placeholder=""
                      :disabled="
                        !checkList1.includes('板边划线') || Query.length > 0
                      "
                    ></vxe-input>
                    <el-checkbox
                      style="margin-left: 10px"
                      label="成品外箱标识"
                    ></el-checkbox>
                    <vxe-input
                      style="margin-left: 10px"
                      v-model="data.CPZ_OUTER_SIGN_DESC"
                      width="150%"
                      placeholder=""
                      :disabled="
                        !checkList1.includes('成品外箱标识') || Query.length > 0
                      "
                    ></vxe-input>
                  </el-checkbox-group>
                </div>
              </template>
            </el-descriptions-item>
            <el-descriptions-item :span="7">
              <template slot="label">
                <div
                  style="
                    font-size: 16px;
                    font-weight: bold;
                    color: #000;
                    text-align: center;
                  "
                >
                  跟进及效果确认（FQA）
                </div>
              </template>
              <template>
                <div>
                  <div style="margin-bottom: 2px; padding: 4px">
                    <vxe-textarea
                      placeholder=""
                      :autosize="{ minRows: 2, maxRows: 3 }"
                      v-model="data.CFQA_CONFIRM"
                      :disabled="disabled.FQA确认 || Query.length > 0"
                    >
                    </vxe-textarea>
                  </div>
                  <div
                    v-if="data.CCURR_NODE == 'FQA确认' && !Query.length > 0"
                    style="margin-top: 10px"
                  >
                    附件上传：
                    <el-tag
                      v-for="item in filteredAttachList('05')"
                      @close="close1(item)"
                      :hit="false"
                      closable
                      :key="item.name"
                      effect="plain"
                      style="cursor: pointer; color: #409eff"
                    >
                      <span @click="edit(item)">
                        {{ item.name }}&nbsp;&nbsp;
                      </span>
                    </el-tag>
                    <el-upload
                      action="#"
                      style="margin-top: 10px"
                      :disabled="disabled.FQA确认 || Query.length > 0"
                      list-type="picture-card"
                      :on-change="onChange1"
                      :before-remove="handleRemove"
                      :file-list="fileList1"
                      :auto-upload="false"
                    >
                      <i slot="default" class="el-icon-plus"></i>
                    </el-upload>
                  </div>
                  <div v-else style="margin-top: 10px">
                    附件：
                    <span
                      v-for="item in filteredAttachList('05')"
                      :key="item.name"
                      @click="edit(item)"
                      style="cursor: pointer; color: #409eff"
                    >
                      {{ item.name }}&nbsp;&nbsp;
                    </span>
                  </div>
                  <div style="margin-top: 10px; display: flex; width: 100%">
                    <div style="width: 50%; line-height: 30px">
                      <span>
                        确认人：{{ data.CFQA_MAN }}&nbsp;&nbsp;{{
                          data.CFQA_DATE
                        }}
                      </span>
                    </div>
                  </div>
                </div>
              </template>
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
                  部门经理会签
                </div>
              </template>
              <div>
                <vxe-table
                  border
                  :data="data.SignNodeList"
                  align="center"
                  show-overflow
                  height="300px"
                >
                  <vxe-column field="CKIND_NAME" title="部门" width="120">
                  </vxe-column>
                  <vxe-column
                    field="CREAL_NAME"
                    title="会签人"
                    width="100"
                  ></vxe-column>
                  <vxe-column
                    field="CDATETIME_MODIFIED"
                    title="会签时间"
                    width="160"
                  ></vxe-column>
                  <vxe-column field="CDEAL_RESULT" title="会签结果" width="100">
                    <template #default="{ row }">
                      <span v-if="row.CDEAL_RESULT == '1'">同意</span>
                      <span v-if="row.CDEAL_RESULT == '2'">退回</span>
                    </template>
                  </vxe-column>
                  <vxe-column
                    field="CDEAL_CONTENT"
                    title="会签意见"
                    min-width="200"
                  ></vxe-column>
                </vxe-table>
              </div>
            </el-descriptions-item>
          </el-descriptions>
          <el-descriptions title="" :column="6" border>
            <el-descriptions-item
              label="备注说明"
              :span="1"
              :contentStyle="{ padding: '1em', display: 'block' }"
              :labelStyle="{
                width: '200px',
                fontSize: '16p',
                fontWeight: 'bold',
                color: '#000',
              }"
            >
              <div>
                1.特采申请的产品需要进行特殊标示进行区分，品质追溯依据，监督客户上线状况，信息及时反馈。<br />
                2.主要的标识方法可以使用周期区别，包括在周期上作细小的调整以及板边划线等，成品外箱可作相应标识区分。<br />
                3.厂内会签部门由品质部决定，待一致认为可厂内评估特采放行时，通知品质部售后组签核与客户沟通的意见，并在会签部门栏中给出建议。<br />
              </div>
            </el-descriptions-item>
          </el-descriptions>
        </el-col>
      </div>
    </el-row>
  </div>
</template>
<script>
import {
  GetByParentCode,
  GetAll,
  GetItemInfo,
  AddDefectiveData,
  UpdateDefectiveData,
  GetRoleAllUser,
  GetCitemIdItems,
  SavePzConfirm,
  UploadAttaches,
  SaveGyReasonAnalyse,
  SaveFQAConfirm,
} from "./Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "SpecialPurchaseOrder",
  props: {
    data: {
      type: Object,
      default: () => {
        return {};
      },
    },
    data1: {
      type: Object,
      default: () => {
        return {};
      },
    },
    NODE: {
      type: Object,
      default: () => {
        return {};
      },
    },
    permissionsList: {
      type: Array,
      default: () => {
        return [];
      },
    },
    Query: {
      type: Array,
      default: () => {
        return [];
      },
    },
  },
  data() {
    return {
      formData: {},
      formData1: {},
      formData2: {},
      formData3: {},
      formData4: {},
      formData5: {},
      formData6: {},
      formData7: {},
      formData8: {},
      checkListpz: ["03", "02", "11", "1401", "12", "0312"],
      checkList1: [],
      radio: "",
      showApprovalForm: false,
      AttachList: [],
      loading: true, //表格加载中
      loading1: false, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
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
      headUnitList: [],
      headUnitList1: [],
      CDEFAULT_TYPEList: [], //缺陷类型
      options2: [], //工序
      CLOT_List: [], //LOT
      options1: [], //产品
      GetRoleAll: [205359627268166, 212468888121414], //权限主管列表
      Flow_NO: [
        "申请中",
        "初步确认",
        "责任归属确认",
        "工艺部跟进",
        "原因分析",
        "纠正和预防措施责任",
        "纠正和预防措施工艺",
        "跟进验证",
        "审批意见",
        "完成",
      ],
      permissions: [
        "UN-01", //不合格品申请人
        "UN-02", //不合格品 品质部主管确认
        // "UN-03",//不合格品品质确认
        // 'UN-04', //不合格品责任工序确认
        // 'UN-06',//不合格品责任工序QE
        // 'UN-07',//不合格品品质审核
        // 'UN-08', //品质部
        // 'UN-09',//生产部
        // 'UN-10',//IQC-供应商
        // 'UN-11',//其他角色
        // 'UN-12',//其他角色
        // 'UN-13',//其他角色
        // 'UN-14',//其他角色
      ],
      disabled: {
        未提交: true,
        品质审核: true,
        原因分析与改善措施: true,
        FQA确认: true,
        工艺审批: true,
        部门会签: true,
        分管领导: true,
        审批: true,
        审批意见: true,
      },
      signNode: {
        "03": "品质部",
        "02": "生产部",
        11: "工艺部",
        1401: "计划部",
        12: "工程部",
        "0312": "品质售后部",
      }, //会签节点
      CKINDLIST: {
        缺陷描述: "01",
        品质审核: "02",
        原因分析: "03",
        纠正改善措施: "04",
        跟进及效果跟进: "05",
      }, //会签节点
      signNodeName: "", //会签节点名称列表
      CPZ_SIGN_DEPT_NOS: "", //会签部门编号
      showEdit1: false, //产品弹窗
      keyword: "", //关键字
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      fileList: [],
      fileList1: [],
    };
  },
  created() {
    this.init();
  },
  mounted() {},
  computed: {},
  watch: {},
  methods: {
    filteredAttachList(node) {
      return this.AttachList.filter((item) => item.CKIND === node);
    },
    change1() {
      if (this.radio == "厂内评估特采放行") {
        this.data.CPZ_LET_OFF = ""; //厂内评估特采放行  Y：是 N：否
        this.data.CPZ_ACCPET = "01"; //客户同意让步接受  Y：是 N：否
      } else {
        this.data.CPZ_LET_OFF = ""; //厂内评估特采放行  Y：是 N：否
        this.data.CPZ_ACCPET = "02"; //客户同意让步接受  Y：是 N：否
      }
    },
    onSubmit(Mode) {
      if (this.data.CCURR_NODE == "品质审核") {
        for (let item of this.checkListpz) {
          if (item.length > 0) {
            this.data.CPZ_SIGN_DEPTS =
              this.data.CPZ_SIGN_DEPTS + this.signNode[item] + ",";
          }
        }
        // 去除最后一个逗号
        if (this.data.CPZ_SIGN_DEPTS.endsWith(",")) {
          this.data.CPZ_SIGN_DEPTS = this.data.CPZ_SIGN_DEPTS.slice(0, -1);
        }
        for (let item of this.checkListpz) {
          if (item.length > 0) {
            this.data.CPZ_SIGN_DEPT_NOS =
              this.data.CPZ_SIGN_DEPT_NOS + item + ",";
          }
        }
        if (this.data.CPZ_SIGN_DEPT_NOS.endsWith(",")) {
          this.data.CPZ_SIGN_DEPT_NOS = this.data.CPZ_SIGN_DEPT_NOS.slice(
            0,
            -1
          );
        }
        this.data.Mode = 2;
        this.data.RealName =
          getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "宋球兵"; //申请人, //处理人账号
        this.data.CUSER_CREATED =
          getLocalStorageStore("userInfo")?.CUSER_NAME || "00007747"; //申请人账号
        const uploadPromises = this.fileList.map((item) => {
          // 将文件对象添加到 FormData 中
          let param = new FormData();
          console.log(item);
          param.append("formFile", item.raw);
          return UploadAttaches(param)
            .then((res) => {
              if (res.code === 200 && res.data.Success) {
                this.data.AttachList.push({
                  CTAB_NAME: "", // 保存关联的表
                  CKIND: "02", //表单的某个部分
                  CPATH: res.data.Datas.CFILE_PATH, // 附件路径（前端只有赋值这个字段，其他字段后端赋值）
                  CBID: 0, // 业务表id
                  CMAIN_ID: 0, // 处理单表ID
                });
              } else {
                this.$message.error(res.data.Content);
              }
            })
            .catch((error) => {
              // 处理上传失败的情况
              return Promise.reject(error);
              // this.$message.error('上传失败: ' + error.message);
            });
        });
        // 等待所有上传请求完成
        Promise.all(uploadPromises)
          .then(() => {
            // 所有文件上传完成后执行的操作
            this.data = {
              ...this.data,
              DealContent: this.NODE.DealContent,
              DealResult: this.NODE.DealResult,
              ToNodeName:
                this.NODE.DealResult == "2" ? this.NODE.ToNodeName : "",
            };
            // console.log("data:", this.data);
            // return;
            SavePzConfirm(this.data).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success("保存成功");
                this.$emit("cancel");
              } else {
                this.data.CPZ_SIGN_DEPT_NOS = [];
                this.data.CPZ_SIGN_DEPTS = [];
                this.$message.error(res.data.Content);
              }
            });
          })
          .catch((error) => {
            // 如果有任何一个请求失败，则会在这里捕获错误
            this.$message.error("上传过程中出现错误: " + error);
          });
      } else if (this.data.CCURR_NODE == "原因分析与改善措施") {
        this.data.Mode = 2;
        this.data.RealName =
          getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "戴全文";
        this.data.CUSER_CREATED =
          getLocalStorageStore("userInfo")?.CUSER_NAME || "00010091";
        const uploadPromises = this.fileList.map((item) => {
          // 将文件对象添加到 FormData 中
          let param = new FormData();
          console.log(item);
          param.append("formFile", item.raw);
          return UploadAttaches(param)
            .then((res) => {
              if (res.code === 200 && res.data.Success) {
                this.data.AttachList.push({
                  CTAB_NAME: "", // 保存关联的表
                  CKIND: "03", //表单的某个部分
                  CPATH: res.data.Datas.CFILE_PATH, // 附件路径（前端只有赋值这个字段，其他字段后端赋值）
                  CBID: 0, // 业务表id
                  CMAIN_ID: 0, // 处理单表ID
                });
              } else {
                this.$message.error(res.data.Content);
              }
            })
            .catch((error) => {
              // 处理上传失败的情况
              return Promise.reject(error);
              // this.$message.error('上传失败: ' + error.message);
            });
        });
        const uploadPromises1 = this.fileList1.map((item) => {
          // 将文件对象添加到 FormData 中
          let param = new FormData();
          console.log(item);
          param.append("formFile", item.raw);
          return UploadAttaches(param)
            .then((res) => {
              if (res.code === 200 && res.data.Success) {
                this.data.AttachList.push({
                  CTAB_NAME: "", // 保存关联的表
                  CKIND: "04", //表单的某个部分
                  CPATH: res.data.Datas.CFILE_PATH, // 附件路径（前端只有赋值这个字段，其他字段后端赋值）
                  CBID: 0, // 业务表id
                  CMAIN_ID: 0, // 处理单表ID
                });
              } else {
                this.$message.error(res.data.Content);
              }
            })
            .catch((error) => {
              // 处理上传失败的情况
              return Promise.reject(error);
              // this.$message.error('上传失败: ' + error.message);
            });
        });
        // 等待所有上传请求完成
        Promise.all(uploadPromises).then(() => {
          Promise.all(uploadPromises1)
            .then(() => {
              // 所有文件上传完成后执行的操作
              console.log("所有文件上传完成", this.data1);
              SaveGyReasonAnalyse(this.data).then((res) => {
                if (res.code == 200 && res.data.Success) {
                  this.$message.success("保存成功");
                  this.$emit("cancel");
                } else {
                  this.$message.error(res.data.Content);
                }
              });
            })
            .catch((error) => {
              this.data.AttachList = null;
              // 如果有任何一个请求失败，则会在这里捕获错误
              this.$message.error("上传过程中出现错误: " + error);
            });
        });
      } else if (this.data.CCURR_NODE == "FQA确认") {
        (this.data.CPZ_UNDER_LINE = this.checkList1.includes("板边划线")
          ? "Y"
          : ""), //板边划线 Y:是 N：否
          (this.data.CPZ_OUTER_SIGN = this.checkList1.includes("成品外箱标识")
            ? "Y"
            : ""), //成品外箱标识 Y:是 N：否
          (this.data.Mode = 2);
        this.data.RealName =
          getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "王倩蓉";
        this.data.CUSER_CREATED =
          getLocalStorageStore("userInfo")?.CUSER_NAME || "00001542";
        const uploadPromises = this.fileList1.map((item) => {
          // 将文件对象添加到 FormData 中
          let param = new FormData();
          console.log("item", item);
          param.append("formFile", item.raw);
          return UploadAttaches(param)
            .then((res) => {
              if (res.code === 200 && res.data.Success) {
                this.data.AttachList.push({
                  CTAB_NAME: "", // 保存关联的表
                  CKIND: "05", //表单的某个部分
                  CPATH: res.data.Datas.CFILE_PATH, // 附件路径（前端只有赋值这个字段，其他字段后端赋值）
                  CBID: 0, // 业务表id
                  CMAIN_ID: 0, // 处理单表ID
                });
              } else {
                this.$message.error(res.data.Content);
              }
            })
            .catch((error) => {
              // 处理上传失败的情况
              return Promise.reject(error);
              // this.$message.error('上传失败: ' + error.message);
            });
        });

        // 等待所有上传请求完成
        Promise.all(uploadPromises)
          .then(() => {
            // 所有文件上传完成后执行的操作
            console.log("所有文件上传完成", this.data);
            SaveFQAConfirm(this.data).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success("保存成功");
                this.$emit("cancel");
              } else {
                this.$message.error(res.data.Content);
              }
            });
          })
          .catch((error) => {
            // 如果有任何一个请求失败，则会在这里捕获错误
            this.$message.error("上传过程中出现错误: " + error);
          });
      }
    },
    init() {
      // 初始化附件列表
      if (this.data?.AttachList?.length) {
        this.AttachList = [...this.data.AttachList];
        this.AttachList.forEach((item) => {
          item.name = item.CPATH.split("/")[item.CPATH.split("/").length - 1];
        });
      }
      this.radio =
        this.data.CPZ_ACCPET == "01"
          ? "厂内评估特采放行"
          : this.data.CPZ_ACCPET == "02"
          ? "客户同意让步接收"
          : "";
      // this.checkListpz = this.data.CPZ_SIGN_DEPT_NOS.split(',')
      this.checkList1 = [
        this.data.CPZ_OUTER_SIGN == "Y" ? "成品外箱标识" : "",
        this.data.CPZ_UNDER_LINE == "Y" ? "板边划线" : "",
      ];
      this.data.AttachList = [];
      this.dataValue = [];

      if (!this.data.Flow_NO) {
        this.data.Flow_NO = this.Flow_NO[0];
        this.orderQuery();
        this.GetAll();
        this.GetCitemIdItems();
      }
      if (this.data.Flow_NO == "审批意见") {
        GetRoleAllUser({ CID: 214466632929350 }).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.headUnitList1 = res.data.Datas;
          } else {
            this.$message.error(res.data.Content || res.msg);
          }
        });
      }
      this.disabled[this.data.CCURR_NODE] = false;
      switch (this.data.CCURR_NODE) {
        case "未提交":
          // 处理 '未提交' 的逻辑
          console.log("当前流程：未提交");
          this.data.CAPPLICANT_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CAPPLICANT_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "品质审核":
          // 处理 '品质确认' 的逻辑
          console.log("当前流程：品质审核");
          this.data.CPZ_MAN = getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CPZ_DATE = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "原因分析与改善措施":
          // 处理 '品质确认' 的逻辑
          console.log("当前流程：原因分析与改善措施");
          this.data.CGY_MAN_IN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CGY_DATE_IN = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "责任工序主管审批":
          // 处理 '工艺部跟进' 的逻辑
          console.log("当前流程：责任工序主管审批");
          this.data.CGY_MAN = getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CGY_DATE = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "FQA确认":
          // 处理 '原因分析' 的逻辑
          console.log("当前流程：责任部门原因分析");
          this.data.CFQA_MAN = getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CFQA_DATE = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        default:
          // 处理未知状态的逻辑
          console.log("未知流程状态");
      }
    },
    // 提交权限判断
    isInputDisabled1(flowNo) {
      // 判断是否禁
      let _show = false;
      const hasPermission = this.JudgmentAuthority(this.data.Flow_NO);
      this.Flow_NO.forEach((item, idx) => {
        if (item == flowNo && hasPermission) {
          _show = true;
        }
      });
      return _show;
    },
    // 拥有权限
    JudgmentAuthority(Flow_NO) {
      //'申请中', '初步确认', '工艺部跟进', '原因分析', '纠正和预防措施', '跟进验证', '审批意见'
      let obj = {
        "UN-01": ["申请中"], //不合格品申请人
        "UN-02": ["跟进验证", "初步确认", "审批意见"], //不合格品 品质部主管确认
        "UN-08": [], //不合格品-工程部
        "UN-09": ["审批意见"], //不合格品-生产部
        "UN-11": [], //不合格品-IQC
        "UN-12": [], //不合格品-其他角色
        "UN-13": [], //不合格品-设备部
        "UN-14": ["工艺部跟进", "纠正和预防措施工艺", "审批意见"], //不合格品-工艺
      };
      //责任归属权限判断
      let CQC_CRES_BELONG = {
        0: "UN-09", //不合格品-生产部
        1: "UN-14", //不合格品 工艺
        2: "UN-13", //不合格品-设备部
        3: "UN-11", //不合格品-生产部
        4: "UN-08", //不合格品-工程部
        5: "UN-12", //不合格品-其他角色
      };
      if (
        this.data.CQC_CRES_BELONG !== "" &&
        this.data.CQC_CRES_BELONG !== null
      ) {
        obj[CQC_CRES_BELONG[this.data.CQC_CRES_BELONG]]?.push("责任归属确认");
        obj[CQC_CRES_BELONG[this.data.CQC_CRES_BELONG]]?.push("原因分析");
        obj[CQC_CRES_BELONG[this.data.CQC_CRES_BELONG]]?.push(
          "纠正和预防措施责任"
        );
      }
      let show = false;
      this.permissions.forEach((item) => {
        if (obj[item]?.includes(Flow_NO)) {
          show = true;
        }
      });
      return show;
    },
    //主管下拉
    SupervisorJudgment() {
      if (
        this.data.Flow_NO == "申请中" ||
        this.data.Flow_NO == "初步确认" ||
        this.data.Flow_NO == "跟进验证"
      ) {
        this.GetRoleAllUser(this.GetRoleAll[0]);
      } else if (
        this.data.Flow_NO == "纠正和预防措施工艺" ||
        this.data.Flow_NO == "工艺部跟进"
      ) {
        this.GetRoleAllUser(this.GetRoleAll[1]);
      } else {
        let obj = {
          "UN-09": 212445923799110, //不合格品-生产部
          "UN-14": 212468888121414, //不合格品 工艺
          "UN-13": 212717359603782, //不合格品-设备部
          "UN-11": 212446014799942, //不合格品-IQC
          "UN-08": 212379418681414, //不合格品-工程部
          "UN-12": 212445983514694, //不合格品-其他角色
        };
        let CQC_CRES_BELONG = {
          0: "UN-09", //不合格品-生产部
          1: "UN-14", //不合格品 工艺
          2: "UN-13", //不合格品-设备部
          3: "UN-11", //不合格品--IQC
          4: "UN-08", //不合格品-工程部
          5: "UN-12", //不合格品-其他角色
        };
        if (
          this.data.CQC_CRES_BELONG !== "" &&
          this.data.CQC_CRES_BELONG !== null
        ) {
          this.GetRoleAllUser(obj[CQC_CRES_BELONG[this.data.CQC_CRES_BELONG]]);
        }
      }
    },
    GetRoleAllUser(CID) {
      GetRoleAllUser({ CID: CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.headUnitList = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    orderQuery() {
      let params = {
        condition: "",
        number: 100,
      };
    },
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
    // 处理附件点击事件
    edit(file) {
      window.open(window.location.origin + "/" + file.CPATH);
    },
    remoteMethod(condition) {
      this.GetAll(condition);
    },
    onok() {
      let obj = this.$refs.xTable3.getRadioRecord();
      if (!obj) {
        this.$message.error("请选择产品");
      }
      this.data.CITEM_NO = obj.CITEM_NO;
      this.data.CAPPLICANT_DEPARTMENT = obj.CUST_CODE;
      this.showEdit1 = false;
    },
    pageChange1() {
      this.loading1 = true;
      this.selectproduce();
    },
    focus() {
      this.options1 = [];
      this.selectproduce();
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
    onSubmit1() {
      this.loading1 = true;
      this.pageParams1.currentPage = 1;
      this.selectproduce();
    },
    reset1() {
      this.loading1 = true;
      this.keyword = "";
      this.pageParams1.currentPage = 1;
      this.selectproduce();
    },
    selectproduce() {
      this.showEdit1 = true;
      const params = {
        condition: this.keyword,
        pageIndex: this.pageParams1.currentPage,
        pageSize: this.pageParams1.pageSize,
      };
      GetItemInfo(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options1 = res.data.Datas;
          this.pageParams1.totalResult = res.data.TotalRows;
        } else {
          this.options1 = [];
          this.$message.error(res.data.Content || res.msg);
        }
        this.loading1 = false;
      });
    },
    handleRemove(file) {
      this.fileList.forEach((item, index) => {
        if (item.uid == file.uid) {
          this.fileList.splice(index, 1);
          index--;
        }
      });
    },
    onChange(file) {
      this.fileList.push(file);
      console.log("0000", this.fileList);
    },
    onChange1(file) {
      this.fileList1.push(file);
      console.log("1111", this.fileList1);
    },
    // 删除已上传的附件
    close1(row) {
      this.AttachList.forEach((item, index) => {
        if (item.name == row.name) {
          this.AttachList.splice(index, 1);
          index--;
        }
      });
    },
  },
};
</script>
<style lang="scss" scoped>
.SpecialPurchaseOrder {
  height: calc(100vh - 180px);
  overflow: hidden;

  /* 全局滚动条样式 */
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

  :deep(.el-descriptions .is-bordered .el-descriptions-item__cell) {
    padding: 0;
  }

  // .vxe-modal--wrapper .vxe-modal--content{
  //   padding: 0 .8em;
  // }
}
</style>
