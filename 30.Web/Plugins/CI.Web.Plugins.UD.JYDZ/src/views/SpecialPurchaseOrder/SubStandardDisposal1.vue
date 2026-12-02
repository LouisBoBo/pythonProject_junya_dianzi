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
      特采申请单
    </div>
    <div>
      <el-row style="margin-bottom: 10px">
        <el-col :span="8">
          <div>
            申请日期：<el-date-picker
              disabled
              v-model="data.CAPPLY_DATE"
              type="datetime"
              :clearable="false"
              size="mini"
              placeholder="选择日期时间"
            >
            </el-date-picker>
          </div>
        </el-col>
      </el-row>
    </div>
    <el-row style="width: 100%; height: calc(100% - 80px); overflow: hidden">
      <div
        style="display: flex; height: 100%; overflow-y: auto; flex-wrap: wrap"
      >
        <el-col :span="24">
          <el-descriptions direction="vertical" :column="7" border>
            <el-descriptions-item label="客户代码" style="margin-bottom: 10px">
              <vxe-input
                size="mini"
                style="width: 120px"
                v-model="data.CCUSTOMER"
                placeholder="请输入客户代码"
                :disabled="disabled.未提交"
              ></vxe-input>
            </el-descriptions-item>
            <el-descriptions-item label="申请工序">
              <el-select
                filterable
                remote
                style="width: 160px"
                size="mini"
                :disabled="disabled.未提交"
                v-model="data.CAPPLY_PROCESS_NO"
                placeholder="请选择申请工序"
              >
                <el-option
                  v-for="item in options2"
                  :key="item.CPROCESS_NO"
                  :label="item.CPROCESS_NAME"
                  :value="item.CPROCESS_NO"
                ></el-option>
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="责任工序">
              <el-select
                clearable
                filterable
                remote
                style="width: 140px"
                size="mini"
                :disabled="disabled.未提交"
                v-model="data.CRESP_PROCESS_NAME"
                @change="
                  (e) => {
                    this.options.forEach((item) => {
                      if (item.CPROCESS_NAME == e) {
                        this.data.CRESP_PROCESS_ID = item.CID;
                      }
                    });
                  }
                "
                placeholder="请选择责任工序"
              >
                <el-option
                  v-for="item in options"
                  :key="item.CID"
                  :label="item.CPROCESS_NAME"
                  :value="item.CPROCESS_NAME"
                ></el-option>
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="生产料号">
              <el-select
                clearable
                filterable
                remote
                :filter-method="GetCitemIdItems"
                style="width: 140px"
                size="mini"
                :disabled="disabled.未提交"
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
                style="width: 120px"
                placeholder="请输入周期"
                size="mini"
                :disabled="disabled.未提交"
                min="0"
              ></el-input>
            </el-descriptions-item>
            <el-descriptions-item label="不良数量">
              <el-input
                size="mini"
                style="width: 180px"
                v-model="data.CQTY"
                type="number"
                min="0"
                placeholder="请输入不良数量"
                :disabled="disabled.未提交"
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
                placeholder="请输入缺陷名称"
                :disabled="disabled.未提交"
              ></vxe-input>
            </el-descriptions-item>
            <el-descriptions-item
              :span="6"
              labelStyle="{ 'fontSize': '16p',fontWeight: 'bold',color: '#000', }"
            >
              <template slot="label">
                <span> 缺陷描述： </span>
              </template>
              <!-- 使用默认插槽来自定义内容 -->
              <template>
                <vxe-textarea
                  placeholder="请输入缺陷描述"
                  :autosize="{ minRows: 5, maxRows: 5 }"
                  v-model="data.CNG_DESC"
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
                      申请人： {{ data.CAPPLY_NAME }}&nbsp;&nbsp;{{
                        data.CAPPLY_DATE
                      }}
                    </span>
                  </div>
                </div>
              </template>
            </el-descriptions-item>
            <el-descriptions-item
              label="备注说明"
              :span="1"
              :contentStyle="{ padding: '1em' }"
              :labelStyle="{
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
  UpdateDefectiveData,
  GetRoleAllUser,
  UploadAttaches,
  GetProcessList,
  SaveApplyBill,
  GetAll,
  GetCitemIdItems,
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
        CFINISH_TIME: "", // 完成时间
        CSHIFT_NO: "", //班别，由接口生成
        CRESP_PROCESS_NAME: "", //责任工序名称
        CPROCESS_NO: "", //工序编号
        CAPPLY_PROCESS_NO: "", //申请工序编号
        CAPPLY_PROCESS_NAME: "", //申请工序名称
        CCYCLE: "", //周期
        CQTY: null, //数量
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
      AttachList: [],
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
        未提交: false,
        品质部判断: true,
        责任归属确认: true,
        工艺部跟进: true,
        原因分析: true,
        纠正和预防措施责任: true,
        纠正和预防措施工艺: true,
        跟进验证: true,
        审批意见: true,
      },
      options: [], //责任工序列表
      options2: [], //申请工序列表
      CLOT_List: [], //生产料号列表
      fileList: [],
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
      this.GetProcessList();
      this.GetAll();
      this.GetCitemIdItems();
      this.dataValue = [];
      if (this.Rowdata) {
        this.data = {
          ...this.data,
          ...this.Rowdata,
        };
      }
      if (this.data1) {
        this.data = {
          ...this.data,
          ...this.data1,
        };
        // this.data.CAPPLY_PROCESS_NAME = {
        //   CPROCESS_NO: this.data1.CAPPLY_PROCESS_NO, //申请工序编号
        //   CPROCESS_NAME: this.data1.CAPPLY_PROCESS_NAME, //申请工序名称
        // };
      }
      // 从不合格品单新增特采：Rowdata.CID 为 0，不能被 data1（不合格单）CID 覆盖，否则后台走更新不插入
      if (this.Rowdata && Number(this.Rowdata.CID) === 0) {
        this.data.CID = 0;
        this.data.CCURR_NODE = "";
      }
      // 申请工序 value 绑编号，无编号时用不合格单/行数据的工序编号回填
      if (!this.data.CAPPLY_PROCESS_NO) {
        this.data.CAPPLY_PROCESS_NO = this.Rowdata?.CPROCESS_NO || this.data1?.CPROCESS_NO || this.data.CPROCESS_NO;
      }
      //console.log("this.data", this.data);
      if (this.data1?.AttachList?.length) {
        this.AttachList = [...this.data1?.AttachList];
        this.AttachList.forEach((item) => {
          item.name = item.CPATH.split("/")[item.CPATH.split("/").length - 1];
        });
      }
      if (this.data?.CPROCESS_NO) {
        this.data.CPROCESS_NAME = {
          CPROCESS_NO: this.data.CPROCESS_NO,
          CPROCESS_NAME: this.data.CPROCESS_NAME,
        };
      }
      this.permissions = [...this.permissions, ...this.permissionsList];
      if (!this.data.CCURR_NODE) {
        this.data.CCURR_NODE = this.CCURR_NODE[0];
        this.GetCitemIdItems();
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
      //'未提交', '品质部判断', '工艺部跟进', '原因分析', '纠正和预防措施', '跟进验证', '审批意见'
      switch (this.data.CCURR_NODE) {
        case "未提交":
          // 处理 '未提交' 的逻辑
          console.log("当前流程：未提交");
          this.data.CAPPLY_NAME =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "刘浩"; //申请人, //处理人账号
          (this.data.CUSER_CREATED =
            getLocalStorageStore("userInfo")?.CUSER_NAME || "lh"), //申请人账号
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
    change1(e) {
      this.options.forEach((item) => {
        if (item.CPROCESS_NAME == e) {
          this.data.CRESP_PROCESS_ID = item.CID;
        }
      });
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
    //获取所有申请工序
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
    //获取责任工序
    GetProcessList(e) {
      GetProcessList(e || "").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas;
        } else {
          this.options = [];
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    onSubmit(Mode) {
      if (this.data.CCUSTOMER.length <= 0) {
        this.$message.error("请输入客户代码");
        return;
      }
      if (!this.data.CAPPLY_PROCESS_NO) {
        this.$message.error("请选择申请工序");
        return;
      }
      if (this.data.CITEM_NO.length <= 0) {
        this.$message.error("请输入生产料号");
        return;
      }
      if (this.data.CCYCLE.length <= 0) {
        this.$message.error("请输入周期");
        return;
      }
      if (!(this.data.CQTY > 0)) {
        this.$message.error("请输入不良数量");
        return;
      }
      if (this.data.CNG_NAME.length <= 0) {
        this.$message.error("请输入缺陷名称");
        return;
      }
      if (this.data.CNG_DESC.length <= 0) {
        this.$message.error("请输入缺陷描述");
        return;
      }
      //if (this.data.CCURR_NODE == "未提交") {
        let _data = {
          // 新增（Rowdata.CID===0）必须传 0；不能用不合格单 merge 后的 CID，否则后台 Update 不 Insert
          CID: Number(this.Rowdata?.CID) === 0 ? 0 : this.data.CID || 0,
          CCUSTOMER: this.data.CCUSTOMER, //客户代码
          CITEM_NO: this.data.CITEM_NO, //产品型号
          CRESP_PROCESS_ID: this.data.CRESP_PROCESS_ID, //责任工序ID
          CAPPLY_NAME: this.data.CAPPLY_NAME, // 申请人姓名
          CAPPLY_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), //申请日期
          CNO: this.data?.CNO || "", //编号，由接口生成
          CCURR_STATUS: 0, //0:未提交 1:审批中 2：审批完成
          CCURR_NODE_ID: 0, //当前节点ID
          CCURR_NODE: "", //当前节点名称
          CIS_FINISH: 0, //0:未完成 1：已完成（结案）
          CFINISH_TIME: "0001-01-01 00:00:00", // 完成时间
          CSHIFT_NO: "", //班别，由接口生成
          CRESP_PROCESS_NAME: this.data.CRESP_PROCESS_NAME, //责任工序名称
          CPROCESS_NO: this.data.CPROCESS_NO, //工序编号
          CAPPLY_PROCESS_NO: this.data.CAPPLY_PROCESS_NO, //申请工序编号
          CAPPLY_PROCESS_NAME: (this.options2 || []).find(item => item.CPROCESS_NO === this.data.CAPPLY_PROCESS_NO)?.CPROCESS_NAME, //申请工序名称
          CCYCLE: this.data.CCYCLE, //周期
          CQTY: this.data.CQTY, //数量
          CUNIT: this.data.CUNIT, //默认值
          CNG_NAME: this.data.CNG_NAME, //缺陷名称
          CNG_DESC: this.data.CNG_DESC, //缺陷描述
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
          Mode: Mode, // 1：保存不提交 2：保存并提交
          RealName: this.data.CAPPLY_NAME, //当前登录人真实姓名（在审核环节必须赋值）
          CUSER_CREATED: this.data.CUSER_CREATED, //当前登录人（在审核环节必须赋值）
          AttachList: [...this.AttachList],
          SignNodeList: null,
          CDEFECTIVE_ID: this.data1.CID //不合格单CID
        };
        // console.log("_data", _data);
        // return;
        const uploadPromises = this.fileList?.map((item) => {
          if (!item.CPATH) {
            // 将文件对象添加到 FormData 中
            let param = new FormData();
            param.append("formFile", item.raw);
            return UploadAttaches(param).then((res) => {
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
        // console.log("data", _data);
        // return;
        if (uploadPromises?.length) {
          // 等待所有上传请求完成
          Promise.all(uploadPromises)
            .then(() => {
              // 所有文件上传完成后执行的操作
              SaveApplyBill(_data).then((res) => {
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
          SaveApplyBill(_data).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success("保存成功");
              this.$emit("cancel");
            } else {
              this.$message.error(res.data.Content);
            }
          });
        }
      /*} else {
        let _data = { ...this.data };
        if (this.data.CCURR_NODE == "跟进验证" && this.data.CQC_FOLLOW_UP == "1") {
        }
        UpdateDefectiveData(_data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }*/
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
      console.log(this.fileList, "0000");
    },
    // 处理附件点击事件
    edit(file) {
      window.open(window.location.origin + "/" + file.CPATH);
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
