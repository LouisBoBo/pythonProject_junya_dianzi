<template>
  <div class="SubStandardDisposal1">
    <div
      style="
        text-align: center;
        font-size: 18px;
        font-weight: bold;
        color: #000;
      "
    >
      不合格品处理单
    </div>
    <div>
      <el-row style="margin-bottom: 10px">
        <!-- <el-col :span="8">
          <span>
            申请单位：
          </span>
        
          <el-select filterable remote @change="onChange1" style="width:180px" size="mini" :disabled=disabled.未提交
            v-model="data.CAPPLICANT_DEPT_NO" placeholder="请选择申请单位">
              <el-option  label="ET"
              value="ET"></el-option>
              <el-option  label="IPQC"
              value="IPQC"></el-option>
              <el-option  label="FQC"
              value="FQC"></el-option>
              <el-option  label="FQA"
              value="FQA"></el-option>
              <el-option  label="中测"
              value="中测"></el-option>
          </el-select>
        </el-col> -->
        <el-col :span="8">
          <div>
            日期：{{ data.CAPPLICANT_TIME }}
            <!-- <el-date-picker
              v-model="data.CAPPLICANT_TIME"
              type="datetime"
              :clearable="false"
              size="mini"
              placeholder="选择日期时间">
            </el-date-picker> -->
          </div>
        </el-col>
        <!-- <el-col :span="8">
          <span>编号：</span>
          <vxe-input size="mini" style="width:130px" v-model="data.CNG_NO" placeholder=""
            :disabled=disabled.未提交></vxe-input>
        </el-col> -->
      </el-row>
    </div>
    <el-row style="width: 100%; height: calc(100% - 80px); overflow: hidden">
      <div
        style="display: flex; height: 100%; overflow-y: auto; flex-wrap: wrap"
      >
        <el-col :span="24">
          <el-descriptions title="" direction="vertical" :column="7" border>
            <el-descriptions-item label="" :span="7">
              <div style="margin-bottom: 2px; padding: 4px">
                异常类型:
                <el-radio
                  label="0"
                  :value="0"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >来料</el-radio
                >
                <el-radio
                  label="1"
                  :value="1"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >制程</el-radio
                >
                <el-radio
                  label="2"
                  :value="2"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >FQA</el-radio
                >
                <el-radio
                  label="3"
                  :value="3"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >客诉</el-radio
                >
                <el-radio
                  label="4"
                  :value="4"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >退货</el-radio
                >
                <el-radio
                  label="5"
                  :value="5"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >其它：</el-radio
                >
                <vxe-input
                  size="mini"
                  style="width: 150px"
                  v-model="data.CABNORMAL_OHTER"
                  placeholder="其它"
                  :disabled="!(data.CABNORMAL_TYPE == '5') || disabled.未提交"
                ></vxe-input>
              </div>
            </el-descriptions-item>
            <el-descriptions-item label="不良类型" style="margin-bottom: 10px">
              <vxe-input
                size="mini"
                style="width: 120px"
                v-model="data.CNG_TYPE"
                placeholder=""
                :disabled="disabled.未提交"
              ></vxe-input>
              <!-- <el-select style="width:100%" size="mini" v-model="data.CNG_TYPE" placeholder="请选择不良类型"
                :disabled=disabled.未提交>
                <el-option v-for="item in CNG_TYPEList" :key="item.CID" :label="item.CDIC_NAME"
                  :value="item.CDIC_NAME"></el-option>
              </el-select> -->
            </el-descriptions-item>
            <!-- <el-descriptions-item label="产品型号">
              <el-input suffix-icon="el-icon-search" @focus="focus" style="width:150px" size="mini"
                v-model="data.CITEM_NO" placeholder="请选择产品型号" :disabled=disabled.未提交>
              </el-input>
            </el-descriptions-item> -->
            <el-descriptions-item label="料号/批号">
              <!-- <vxe-input size="mini" style="width:100%" v-model="data.CLOT" placeholder="料号/批号"
                :disabled=disabled.未提交></vxe-input> -->
              <el-select
                clearable
                filterable
                :filter-method="GetCitemIdItems"
                @change="onChange2"
                style="width: 180px"
                size="mini"
                :disabled="disabled.未提交"
                v-model="data.CLOT"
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
            <el-descriptions-item label="Lot卡号">
              <!-- <vxe-input size="mini" style="width:100%" v-model="data.CLOT_NO" placeholder="Lot卡号"
                :disabled=disabled.未提交></vxe-input> -->
              <el-select
                clearable
                filterable
                :filter-method="getWorkOrder"
                style="width: 180px"
                size="mini"
                :disabled="disabled.未提交"
                v-model="data.CLOT_NO"
              >
                <el-option
                  v-for="item in workOrder"
                  :key="item.CORDER_NO"
                  :label="item.CORDER_NO"
                  :value="item.CORDER_NO"
                >
                </el-option>
              </el-select>
            </el-descriptions-item>
            <!-- <el-descriptions-item label="客户代码">
               <vxe-input size="mini" style="width:100px" v-model="data.CAPPLICANT_DEPARTMENT" placeholder="客户代码" 
                :disabled=disabled.未提交></vxe-input>
            </el-descriptions-item> -->
            <el-descriptions-item label="发生工序">
              <el-select
                filterable
                remote
                style="width: 140px"
                size="mini"
                :disabled="disabled.未提交"
                v-model="data.CPROCESS_NAME"
                value-key="CPROCESS_ID"
                placeholder="请选择工序"
              >
                <el-option
                  v-for="item in options2"
                  :key="item.CPROCESS_NO"
                  :label="item.CPROCESS_NAME"
                  :value="item"
                ></el-option>
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="抽查数量">
              <el-input
                v-model="data.CHECK_NUMBER"
                style="width: 180px"
                placeholder="抽查数量"
                size="mini"
                :disabled="disabled.未提交"
                type="number"
                min="0"
              >
                <el-select
                  v-model="data.CUNIT"
                  slot="append"
                  style="width: 80px"
                >
                  <el-option label="PNL" value="PNL"></el-option>
                  <el-option label="PCS" value="PCS"></el-option>
                  <el-option label="SET" value="SET"></el-option>
                </el-select>
              </el-input>
            </el-descriptions-item>
            <el-descriptions-item label="不良数量">
              <vxe-input
                size="mini"
                style="width: 120px"
                v-model="data.CNG_NUMBER"
                type="number"
                min="0"
                placeholder="不良数量"
                :disabled="disabled.未提交"
              ></vxe-input>
            </el-descriptions-item>
            <el-descriptions-item label="不良率">
              <vxe-input
                size="mini"
                style="width: 120px"
                v-model="data.CNG_RATE"
                placeholder="不良率"
                :disabled="disabled.未提交"
              ></vxe-input
              >%
            </el-descriptions-item>
            <el-descriptions-item
              :span="5"
              labelStyle="{ 'fontSize': '16p',fontWeight: 'bold',color: '#000', }"
            >
              <template slot="label">
                <span> 问题点描述： </span>
              </template>
              <!-- 使用默认插槽来自定义内容 -->
              <template>
                <vxe-textarea
                  placeholder="请输入问题点描述"
                  :autosize="{ minRows: 5, maxRows: 5 }"
                  v-model="data.ERROR_MSG"
                  :disabled="disabled.未提交"
                ></vxe-textarea>
                <div style="margin-top: 10px">
                  附件上传：
                  <el-tag
                    v-for="item in AttachList"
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
                  <!-- <span v-for="item in AttachList" :key="item.name"  @click='edit(item)' style="cursor:pointer;color:#409EFF">
                    {{item.name}}&nbsp;&nbsp;
                  </span> -->
                </div>
                <el-upload
                  action="#"
                  style="margin-top: 10px"
                  :disabled="disabled.未提交"
                  list-type="picture-card"
                  :on-change="onChange"
                  :before-remove="handleRemove"
                  :file-list="fileList"
                  :auto-upload="false"
                >
                  <i slot="default" class="el-icon-plus"></i>
                </el-upload>
                <div style="margin-top: 10px; display: flex; width: 100%">
                  <div style="width: 50%; line-height: 30px">
                    <span>
                      申请人： {{ data.CAPPLICANT_MAN }}&nbsp;&nbsp;{{
                        data.CAPPLICANT_TIME
                      }}
                    </span>
                  </div>
                  <!-- <div style="width: 50%;">
                        <span>
                          单位主管：
                          <el-select filterable remote style="width:120px" size="mini" :disabled=disabled.未提交
                            v-model="data.CSUPERVISE_MAN" placeholder="请选择单位主管">
                            <el-option v-for="item in headUnitList" :key="item.CID" :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"></el-option>
                          </el-select>
                        </span>
                      </div> -->
                </div>
              </template>
            </el-descriptions-item>
            <el-descriptions-item
              label="备注说明"
              :span="2"
              :contentStyle="{ padding: '1em' }"
              :labelStyle="{
                fontSize: '16p',
                fontWeight: 'bold',
                color: '#000',
              }"
            >
              <div>
                1、由发现异常工序开出不合格品处理单给品质部初步判定；<br />
                2、品质部进行判定确认，确认不良板的可重工性、严重度和责任归属并给出处理意见；<br />
                3、工艺部对品质部做出的判断做进一步的纠正及改进提出，有效控制问题的再发生；<br />
                4、责任部门分析发生的原因；供应商来料问题由IQC要求供应商分析。<br />
                5.责任部门提供纠正预防措施后，工艺部再次确认。<br />
                6、品质部跟进纠正预防措施的有效性直至问题关闭。<br />
                7、工序在未接到核准单之前，不良板一律不允许私自处理，重工板须做好重工记录。<br />
                8、中度以上问题点必须由品质经理或其授权人审批；如问题较大必须由总经理审批。<br />
                9、轻微和特采问题点视情况可不用原因分析和改善对策详细定义和流程参照《不合格品处理程序》<br />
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
  workOrder,
  GetCitemIdItems,
  UploadAttaches,
  GetDictionaryByParentCode,
} from "./Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "SubStandardDisposal1",
  props: {
    Rowdata: {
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
    permissionsList: {
      type: Array,
      default: () => {
        return [];
      },
    },
  },
  data() {
    return {
      condition: "",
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
      checkList: "",
      headUnitList: [],
      headUnitList1: [],
      fileList: [], //工单
      data: {
        // 工序名称
        CUNIT: "PNL",
        CPROCESS_NAME: null,
        // 申请单位
        // CAPPLICANT_DEPARTMENT: null,
        CAPPLICANT_DEPT_NO: null,
        // 问题描述
        ERROR_MSG: null,

        // 申请人姓名
        CAPPLICANT_MAN: null,
        // 申请人账号
        CUSER_CREATED: null,
        // 申请时间
        CAPPLICANT_TIME: null,

        // 主管确认
        CSUPERVISE_MAN: null,

        // 主管确认时间
        CSUPERVISE_TIME: null,

        // 责任工序
        CDISPOSAL_OPINION: null,

        // 品质确认人
        CQC_Confirm_MAN: null,

        // 品质确认时间
        CQC_Confirm_TIME: null,

        // 原因分析
        CCAUSE_ANALYSIS: null,

        // 改善措施
        CACTION: null,

        // 品质审核人
        CQC_AUDIT_MAN: null,

        // 品质审核时间
        CQC_AUDIT_TIME: null,

        // 生产部审批意见
        CAUDITMSG_SC: null,

        // 工艺部审批意见
        CAUDITMSG_GY: null,

        // 品质部审批意见
        CAUDITMSG_PZ: null,

        // 总经办审批意见
        CAUDITMSG_ZJB: null,

        // 不良类型描述(不良类型其他)
        CABNORMAL_OHTER: null,

        // 不良类型
        CABNORMAL_TYPE: null,

        // 料号/批号
        CLOT: null,

        // Lot卡号
        CLOT_NO: null,

        // 抽查数量
        CHECK_NUMBER: null,

        // 不良数量
        CNG_NUMBER: null,

        // 不良率
        CNG_RATE: null,

        // 品质部判定
        CQC_RULE: null,

        // 严重程度(品质部认为的严重程度)
        CQC_LEVEL: null,

        // 责任归属
        CQC_CRES_BELONG: null,

        // 责任归属其他描述
        CQC_CRES_BELONG_OTHER: null,

        // 处理意见
        CQC_VIEW: null,

        // 品质审核人意见
        CQC_CONFIRM_REMARK: null,

        // 品质主管确认
        CQC_CSUPERVISE_MAN: null,

        // 品质主管确认时间
        CQC_CSUPERVISE_TIME: null,

        // 工艺部跟进：(含返修方法)
        GY_REMARK: null,

        // 工艺部确认人(工艺工程师)
        GY_CONFIRM_MAN: null,

        // 工艺部确认时间
        GY_CONFIRM_TIME: null,

        // 工艺部主管确认
        GY_CSUPERVISE_MAN: null,

        // 工艺部主管确认时间
        GY_CSUPERVISE_TIME: null,

        // 分析人(责任部门(原因分析))
        CRES_CONFIRM_MAN: null,

        // 分析人确认时间(责任部门(原因分析))
        CRES_CONFIRM_TIME: null,

        // 改善措施确定(纠正和预防措施)
        CACTION_RULE: null,

        // 责任工序主管(改善措施确定)
        CACTION_CRES_SUPERVISE: null,

        // 责任工序主管确认时间(改善措施确定)
        CACTION_CRES_SUPERVISE_TIME: null,

        // 工艺部(改善措施确定)
        CACTION_GY_SUPERVISE: null,

        // 工艺部确认时间(改善措施确定)
        CACTION_GY_SUPERVISE_TIME: null,

        // 时间(改善措施确定)
        CACTION_TIME: null,

        // 责任工序经理(改善措施确定)
        CACTION_CRES_MANAGE: null,

        // 责任工序经理确认时间(改善措施确定)
        CACTION_CRES_MANAGE_TIME: null,

        // 跟进验证（品质部）
        CQC_FOLLOW_UP: null,

        // 编号(跟进验证（品质部）)
        CQC_FOLLOW_UP_NO: null,

        // 描述(跟进验证（品质部）)
        CQC_FOLLOW_UP_REMARK: null,

        // 跟进人（品质部）
        CQC_FOLLOW_UP_MAN: null,

        // 跟进人确认（品质部）
        CQC_FOLLOW_UP_MAN_TIME: null,

        // 单位主管（跟进验证，品质部）
        CQC_FOLLOW_UP_SUPERVISE: null,

        // 单位主管确认时间（跟进验证，品质部）
        CQC_FOLLOW_UP_SUPERVISE_TIME: null,

        // 跟进验证日期
        CQC_FOLLOW_UP_TIME: null,

        // 计划部审批意见
        CAUDITMSG_JH: null,

        // 采购部审批意见
        CAUDITMSG_CG: null,

        // 记录保存年数
        SAVE_TIME: null,

        // 不合格品表单编号
        CNG_NO: null,
        // 当前流程
        CCURR_NODE: null,
        // 不良类型
        CNG_TYPE: null,
        // 责任主管(原因分析）
        CRES_SUPERVISE: null,
        // 责任归属人
        CRES_HAVE_MAN: null,
        // 责任归属人确认时间
        CRES_HAVE_MAN_TIME: null,
        // 责任归属人主管
        CRES_HAVE_SUPERVISE: null,
      },

      CNG_TYPEList: [], //不良类型
      options2: [], //工序
      options3: [], //工序
      workOrder: [], //工单
      AttachList: [], //工单
      CLOT_List: [], //LOT
      options1: [], //产品
      GetRoleAll: [205359627268166, 212468888121414], //权限主管列表
      CCURR_NODE: [
        "未提交",
        "品质部判断",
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
        品质部判断: true,
        责任归属确认: true,
        工艺部跟进: true,
        原因分析: true,
        纠正和预防措施责任: true,
        纠正和预防措施工艺: true,
        跟进验证: true,
        审批意见: true,
      },
      showEdit1: false, //产品弹窗
      keyword: "", //关键字
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
    };
  },
  created() {
    this.init();
  },
  mounted() {},
  computed: {},
  watch: {
    "data.CABNORMAL_TYPE": function (val) {
      if (val != "5") {
        this.data.CABNORMAL_OHTER = "";
      }
    },
    "data.CQC_CRES_BELONG": function (val) {
      if (val != "5") {
        this.data.CQC_CRES_BELONG_OTHER = "";
      }
    },
    "data.CHECK_NUMBER": function (val) {
      if (this.data.CCURR_NODE == "未提交") {
        if (val && this.data.CNG_NUMBER) {
          //计算不良率、保留两位小数
          this.data.CNG_RATE = (
            (this.data.CNG_NUMBER / this.data.CHECK_NUMBER) *
            100
          ).toFixed(2);
        } else {
          this.data.CNG_RATE = "";
        }
      }
    },
    "data.CNG_NUMBER": function (val) {
      if (this.data.CCURR_NODE == "未提交") {
        if (val && this.data.CNG_NUMBER) {
          //计算不良率、保留两位小数
          this.data.CNG_RATE = (
            (this.data.CNG_NUMBER / this.data.CHECK_NUMBER) *
            100
          ).toFixed(2);
        } else {
          this.data.CNG_RATE = "";
        }
      }
    },
  },
  methods: {
    init() {
      // GetByParentCode().then(res => {
      //   if (res.code == 200 && res.data.Success) {
      //     this.CNG_TYPEList = res.data.Datas
      //   } else {
      //     this.CNG_TYPEList = []
      //     this.$message.error(res.data.Content || res.msg)
      //   }
      // })
      this.dataValue = [];
      if (this.Rowdata) {
        this.data = {
          ...this.data,
          ...this.Rowdata,
        };
      }
      if (this.data1?.AttachList?.length) {
        this.AttachList = [...this.data1?.AttachList];
        this.AttachList.forEach((item) => {
          item.name = item.CPATH.split("/")[item.CPATH.split("/").length - 1];
        });
      }
      // if(this.data1?.AttachList?.length){
      //   this.fileList = this.Rowdata?.AttachList?.map(item => {
      //     return {
      //       url: item.CPATH,
      //       name: item.CPATH,
      //       // CPATH: item.CPATH,
      //     };
      //   })
      // }
      if (this.data?.CPROCESS_NO) {
        this.data.CPROCESS_NAME = {
          CPROCESS_NO: this.data.CPROCESS_NO,
          CPROCESS_NAME: this.data.CPROCESS_NAME,
        };
      }
      this.permissions = [...this.permissions, ...this.permissionsList];
      this.GetAll();
      if (!this.data.CCURR_NODE) {
        this.data.CCURR_NODE = this.CCURR_NODE[0];
        this.orderQuery();
        this.GetCitemIdItems();
        // this.GetDictionaryByParentCode()
      }
      if (this.data.CCURR_NODE == "审批意见") {
        GetRoleAllUser({ CID: 214466632929350 }).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.headUnitList1 = res.data.Datas;
          } else {
            this.$message.error(res.data.Content || res.msg);
          }
        });
      }
      this.isInputDisabled(this.data.CCURR_NODE);
      this.SupervisorJudgment();
      //'未提交', '品质部判断', '工艺部跟进', '原因分析', '纠正和预防措施', '跟进验证', '审批意见'
      switch (this.data.CCURR_NODE) {
        case "未提交":
          // 处理 '未提交' 的逻辑
          console.log("当前流程：未提交");
          this.data.CAPPLICANT_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          (this.data.CUSER_CREATED =
            getLocalStorageStore("userInfo")?.CUSER_NAME || "00002111"), //申请人账号
            (this.data.CAPPLICANT_TIME = moment().format(
              "YYYY-MM-DD HH:mm:ss"
            ));
          break;
        case "品质部判断":
          // 处理 '品质部判断' 的逻辑
          console.log("品质部判断");
          this.data.CQC_Confirm_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CQC_Confirm_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "责任归属确认":
          // 处理 '品质部判断' 的逻辑
          console.log("当前流程：责任归属确认");
          this.data.CRES_HAVE_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CRES_HAVE_MAN_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "工艺部跟进":
          // 处理 '工艺部跟进' 的逻辑
          console.log("当前流程：工艺部跟进");
          this.data.GY_CONFIRM_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.GY_CONFIRM_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        // case '最终确认':
        //   // 处理 '最终确认' 的逻辑
        //   console.log('当前流程：最终确认');
        //   this.data.CFINAL_CONFIRM_MAN = getLocalStorageStore('userInfo')?.CDISPLAY_NAME || "张思豪"
        //   this.data.CFINAL_CONFIRM_TIME = moment().format('YYYY-MM-DD HH:mm:ss')
        //   break;
        case "原因分析":
          // 处理 '原因分析' 的逻辑
          console.log("当前流程：原因分析");
          this.data.CRES_CONFIRM_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CRES_CONFIRM_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "纠正和预防措施责任":
          // 处理 '纠正和预防措施' 的逻辑
          console.log("当前流程：纠正和预防措施责任");
          this.data.CACTION_CRES_SUPERVISE =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CACTION_CRES_SUPERVISE_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          break;
        case "纠正和预防措施工艺":
          // 处理 '纠正和预防措施' 的逻辑
          console.log("当前流程：纠正和预防措施工艺");
          this.data.CACTION_GY_SUPERVISE =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CACTION_GY_SUPERVISE_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          this.data.CACTION_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "跟进验证":
          // 处理 '跟进验证' 的逻辑
          console.log("当前流程：跟进验证");
          this.data.CQC_FOLLOW_UP_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CQC_FOLLOW_UP_MAN_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          this.data.CQC_FOLLOW_UP_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "审批意见":
          // 处理 '审批意见' 的逻辑
          // this.data.CRES_SUPERVISE = getLocalStorageStore('userInfo')?.CDISPLAY_NAME || "张思豪"
          // this.data.CRES_SUPERVISE_TIME = moment().format('YYYY-MM-DD HH:mm:ss')
          break;
        default:
          // 处理未知状态的逻辑
          console.log("未知流程状态");
      }
    },
    // 禁用权限判断
    isInputDisabled(flowNo) {
      // 判断是否禁
      const hasPermission = this.JudgmentAuthority(this.data.CCURR_NODE);
      this.CCURR_NODE.forEach((item, idx) => {
        if (item == flowNo && hasPermission) {
          this.disabled[item] = false;
        }
      });
    },
    // 提交权限判断
    isInputDisabled1(flowNo) {
      // 判断是否禁
      let _show = false;
      const hasPermission = this.JudgmentAuthority(this.data.CCURR_NODE);
      this.CCURR_NODE.forEach((item, idx) => {
        if (item == flowNo && hasPermission) {
          _show = true;
        }
      });
      return _show;
    },
    // 拥有权限
    JudgmentAuthority(CCURR_NODE) {
      //'未提交', '品质部判断', '工艺部跟进', '原因分析', '纠正和预防措施', '跟进验证', '审批意见'
      let obj = {
        "UN-01": ["未提交"], //不合格品申请人
        "UN-02": ["跟进验证", "品质部判断", "审批意见"], //不合格品 品质部主管确认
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
        if (obj[item]?.includes(CCURR_NODE)) {
          show = true;
        }
      });
      return show;
    },
    //主管下拉
    SupervisorJudgment() {
      if (
        this.data.CCURR_NODE == "未提交" ||
        this.data.CCURR_NODE == "品质部判断" ||
        this.data.CCURR_NODE == "跟进验证"
      ) {
        this.GetRoleAllUser(this.GetRoleAll[0]);
      } else if (
        this.data.CCURR_NODE == "纠正和预防措施工艺" ||
        this.data.CCURR_NODE == "工艺部跟进"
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
        itemId: 0,
        number: 100,
      };
      workOrder(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workOrder = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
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
    getWorkOrder(val) {
      this.CLOT_List.forEach((imte) => {
        if (this.data.CLOT == imte.CITEM_NO) {
          workOrder({
            condition: val,
            itemId: imte.CITEM_ID || 0,
            number: 100,
          }).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.workOrder = res.data.Datas;
            } else {
              this.$message.error(res.message.msg);
            }
          });
        }
      });
      // workOrder({
      //   condition: val,
      //   number: 100,
      // }).then((res) => {
      //   if (res.code == 200 && res.data.Success) {
      //     this.workOrder = res.data.Datas;
      //   } else {
      //     this.$message.error(res.message.msg);
      //   }
      // });
    },

    remoteMethod(condition) {
      this.GetAll(condition);
    },
    onChange(file) {
      console.log("fileList", this.fileList);
      this.fileList.push(file);
    },
    onChange1(value) {
      // this.data.CAPPLICANT_DEPARTMENT = value
      // this.options2.forEach(item => {
      //   if (item.CPROCESS_NO == value) {
      this.data.CAPPLICANT_DEPARTMENT = item.CPROCESS_NAME;
      //   }
      // })
    },
    onChange2(value) {
      this.CLOT_List.forEach((imte) => {
        if (value == imte.CITEM_NO) {
          workOrder({
            condition: "",
            itemId: imte.CITEM_ID || 0,
            number: 100,
          }).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.workOrder = res.data.Datas;
            } else {
              this.$message.error(res.message.msg);
            }
          });
        }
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
    onSubmit(Mode) {
      if (this.disabled.未提交) {
        this.$message.error("不可重复提交");
        return;
      }
      if (!this.data.CPROCESS_NAME?.CPROCESS_NO) {
        this.$message.error("请选择工序");
        return;
      }
      if (this.data.CCURR_NODE == "未提交") {
        let _data = {
          CID: this.data.CID || 0, // 新增时，必须填0，修改不要赋值
          // // "CAPPLICANT_DEPARTMENT": this.data.CAPPLICANT_DEPARTMENT, // 申请单位
          // "CAPPLICANT_DEPT_NO": this.data.CAPPLICANT_DEPT_NO, // 申请单位
          CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
          CAPPLICANT_MAN: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人
          CUSER_CREATED: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人账号

          CABNORMAL_TYPE: this.data.CABNORMAL_TYPE, //异常类型
          CNG_TYPE: this.data.CNG_TYPE, //不良类型
          CLOT: this.data.CLOT, //料号
          CLOT_NO: this.data.CLOT_NO, //Lot卡号
          // 工序名称
          CPROCESS_NAME: this.data.CPROCESS_NAME?.CPROCESS_NAME,
          CPROCESS_NO: this.data.CPROCESS_NAME?.CPROCESS_NO,
          CHECK_NUMBER: this.data.CHECK_NUMBER, //抽检数量
          CNG_NUMBER: this.data.CNG_NUMBER, //不良数量
          CNG_RATE: this.data.CNG_RATE, //不良率
          ERROR_MSG: this.data.ERROR_MSG, //问题描述
          CUNIT: this.data.CUNIT, // 单位
          CSUPERVISE_MAN: "", // 单位
          CDEAL_CONTETNT: "", // 单位
          CNG_NO: this.data.CNG_NO, //处理单编号
          Mode: Mode,
          CABNORMAL_OHTER: this.data.CABNORMAL_OHTER, //异常类型（其他
          AttachList: [...this.AttachList],
        };

        // console.log("_data：", _data);
        // return;
        const uploadPromises = this.fileList?.map((item) => {
          if (!item.CPATH) {
            // 将文件对象添加到 FormData 中
            let param = new FormData();
            param.append("formFile", item.raw);
            return UploadAttaches(param)
              .then((res) => {
                if (res.code === 200 && res.data.Success) {
                  _data.AttachList.push({
                    CTAB_NAME: "", // 保存关联的表
                    CKIND: "01", //表单的某个部分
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
          }
        });
        if (uploadPromises?.length) {
          // 等待所有上传请求完成
          Promise.all(uploadPromises)
            .then(() => {
              // 所有文件上传完成后执行的操作
              AddDefectiveData(_data).then((res) => {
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
        } else {
          AddDefectiveData(_data).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success("保存成功");
              this.$emit("cancel");
            } else {
              this.$message.error(res.data.Content);
            }
          });
        }
      } else {
        let _data = { ...this.data };
        if (
          this.data.CCURR_NODE == "跟进验证" &&
          this.data.CQC_FOLLOW_UP == "1"
        ) {
        }
        UpdateDefectiveData(_data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }

      console.log("data:", this.data);
    },

    // remoteMethod(condition) {
    //   this.GetAll(condition)
    // },
    focus() {
      this.options1 = [];
      this.selectproduce();
    },
    edit(row) {
      //创建a标签新窗口打开row的文件路径
      window.open(window.location.origin + "/" + row.CPATH);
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
    GetDictionaryByParentCode() {
      GetDictionaryByParentCode({ parentCode: "DeptForDefectiveBillI" }).then(
        (res) => {
          if (res.code == 200 && res.data.Success) {
            this.options3 = res.data.Datas;
          } else {
            this.options3 = [];
            this.$message.error(res.data.Content || res.msg);
          }
        }
      );
    },

    close1(row) {
      this.AttachList.forEach((item, index) => {
        if (item.name == row.name) {
          //删除该行
          this.AttachList.splice(index, 1);
          index--;
        }
      });
      console.log("AttachList", this.AttachList);
    },
  },
};
</script>
<style lang="scss" scoped>
.SubStandardDisposal1 {
  height: calc(100vh - 210px);
  overflow: hidden;

  /* 全局滚动条样式 */
  ::v-deep {
    .el-upload--picture-card {
      width: 100px;
      height: 100px;
      line-height: 100px;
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
}
</style>
