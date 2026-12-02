<template>
  <!-- 不合格品申请 -->
  <div class="DispositionNonconformity">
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
          <vxe-form-item
            title="完成情况"
            field="FinishStatus"
            :item-render="{}"
          >
            <template #default="{ data }">
              <el-select
                filterable
                remote
                style="width: 140px"
                size="mini"
                v-model="data.FinishStatus"
                placeholder="请选择完成情况"
              >
                <el-option label="全部" value="2"></el-option>
                <el-option label="未完成" value="0"></el-option>
                <el-option label="已完成" value="1"></el-option>
              </el-select>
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
              <!-- <vxe-button icon="el-icon-upload" size="mini" @click="exportAllDataEvent">导出</vxe-button> -->
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-plus"
                @click="Add"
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
      <vxe-column field="" min-width="130" title="详情" fixed="right">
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
      @page-change="pageChange"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :total="pageParams.totalResult"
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
        <span>{{ title }}</span>
      </template>
      <template #default>
        <div style="padding: 20px 0" class="boxCard" v-if="show == '2'">
          <el-tabs type="border-card" v-model="activeName">
            <el-tab-pane label="基本信息" name="基本信息">
              <SubStandardDisposal
                :Rowdata="data"
                :data1="data1"
                ref="SubStandardDisposal"
                :permissionsList="permissionsList"
                @cancel="cancel"
              >
              </SubStandardDisposal>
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
        <SubStandardDisposal1
          v-if="show == '1'"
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
            v-if="show == '1'"
            status="primary"
            @click="onSubmit1('1')"
            >保存</vxe-button
          >
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit1('2')"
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
  GetAllDefectiveData,
  UpdateDefectiveData,
  GetPnlCodeDetail,
  GetUserRole,
  GetBillDetail,
  GetRoleAllUser,
  GetHasFinishedNodeList,
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";
import SubStandardDisposal1 from "./SubStandardDisposal1.vue";
import SubStandardDisposal from "@/components/SubStandardDisposal/SubStandardDisposal.vue";
export default {
  name: "DispositionNonconformity",
  components: {
    SubStandardDisposal,
    SubStandardDisposal1,
  },
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      activeName: "基本信息",
      dataValue: [],
      data1: [],
      particularsData: {},
      name: "", //搜索框
      show: "", //
      title: "",
      showEdit: false,
      showImgeModal: false,
      Imgesrc: `${process.env.BASE_URL}Images/bhgplct.png`, //
      formData: {
        condition: "", //查询关键字
        FinishStatus: "2", //查询关键字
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
  },
  methods: {
    edit(row) {
      this.data = row;
      this.activeName = "基本信息";
      GetBillDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // this.permissionsList = res.data.Datas.map(imte => imte.CROLE_CODE)
          this.data1 = res.data.Datas;
          this.data.CCURR_NODE = "1";
          this.title = "不合格品处理";
          this.show = "2";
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
    edit1(row) {
      this.data = row;
      this.activeName = "基本信息";
      GetBillDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // this.permissionsList = res.data.Datas.map(imte => imte.CROLE_CODE)
          this.data1 = res.data.Datas;
          this.data.CCURR_NODE = "";
          this.title = "不合格品处理";
          this.show = "1";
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
    CDEAL_RESULT(val) {
      let obj = {
        0: "未处理",
        1: "同意",
        2: "退回",
        3: "驳回",
      };
      return obj[val];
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
      GetAllDefectiveData(params).then((res) => {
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
      this.data = {};
      this.data1 = {};
      // this.data
      this.title = "不合格品处理";
      this.show = "1";
      this.showEdit = true;
    },
    cancel() {
      this.data = {};
      this.onSubmit();
      this.showEdit = false;
    },
    viewImage() {
      // this.Imgesrc=window.location.origin + "/" + 'common/images/bhgplct.png'
      // this.Imgesrc='http://192.168.64.84:6682' + "/" + 'common/images/bhgplct.png'
      console.log(this.Imgesrc);
      this.showImgeModal = true;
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
    GetAllDefectiveData() {
      // this.formData.TransferMode=this.formData.TransferMode||0

      const params = {
        SDate: this.dataValue[0], // 默认选最近一个月
        EDate: this.dataValue[1],
        PageSize: this.pageParams.pageSize,
        PageIndex: this.pageParams.currentPage,
        FinishStatus: this.formData.FinishStatus, // 1:已完成 0：未完成 2：全部
        LoginUserName: getLocalStorageStore("userInfo")?.CUSER_NAME || "lh", //登录名
      };
      GetAllDefectiveData(params).then((res) => {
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
      this.GetAllDefectiveData();
    },
    onSubmit1(Mode) {
      this.$refs.SubStandardDisposal1.onSubmit(Mode);
    },
    //重置
    reset() {
      this.loading = true;
      this.GetAllDefectiveData();
    },
  },
};
</script>
<style lang="scss" scoped>
.DispositionNonconformity {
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
