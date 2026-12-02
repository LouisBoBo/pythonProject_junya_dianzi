<template lang="">
  <div class="MaintenancePlansAudit">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex; flex-wrap: wrap">
          <div style="margin: 5px 0">
            <span>车间：</span>
            <el-select
              v-model="workShop"
              clearable
              placeholder="请选择车间"
              size="mini"
              style="width: 70%"
            >
              <el-option
                v-for="item in workShops"
                :key="item.Name"
                :label="item.Name"
                :value="item.Name"
              >
              </el-option>
            </el-select>
          </div>
          <div style="margin: 5px 0">
            <span>设备类型：</span>
            <el-select
              v-model="faultType"
              clearable
              placeholder="请选择设备类型"
              size="mini"
              style="width: 120px"
            >
              <el-option label="设备设施" value="设备设施"> </el-option>
              <el-option label="厂房设施" value="厂房设施"> </el-option>
            </el-select>
          </div>
          <div style="margin: 5px 0">
            <span>关键字：</span>
            <el-input
              v-model="condition"
              clearable
              size="mini"
              style="width: 70%"
              placeholder="请输入设备名称搜索"
            ></el-input>
          </div>
          <div style="margin: 5px 0">
            <span>时间：</span>
            <el-date-picker
              style="width: 85%"
              size="mini"
              v-model="dataValue"
              value-format="yyyy-MM-dd"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              align="right"
            ></el-date-picker>
          </div>
          <div style="margin: 5px 0; margin-right: 20px; display: flex">
            <vxe-button
              size="mini"
              status="primary"
              content="查询"
              icon="el-icon-search"
              @click="queryButton"
            ></vxe-button>
            <!-- <vxe-button
              status="primary"
              content="审批"
              @click="deletes1(true)"
              size="mini"
            ></vxe-button>
            <vxe-button
              size="mini"
              status="danger"
              content="驳回"
              @click="deletes1(false)"
            ></vxe-button> -->
            <vxe-button
              status="info"
              content="重置"
              icon="el-icon-refresh-right"
              @click="reset"
              size="mini"
            ></vxe-button>
            <vxe-button
              size="mini"
              icon="el-icon-upload"
              @click="exportAllDataEvent"
              >导出</vxe-button
            >
          </div>
        </div>
      </template>
    </vxe-toolbar>

    <vxe-table
      :loading="loading"
      border
      ref="xTable"
      align="center"
      show-overflow
      :data="tableData"
      :export-config="{}"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
    >
      <!-- <vxe-column sortable type="checkbox" width="55"></vxe-column> -->
      <vxe-column sortable type="seq" width="55" title="序号"></vxe-column>
      <vxe-column sortable field="CPROJECT_NAME" title="区域名称"></vxe-column>
      <vxe-column sortable field="CPROJECT_PERSON" title="制作人"></vxe-column>
      <vxe-column sortable field="CPROJECT_MONTH" title="计划月份"></vxe-column>
      <!-- <vxe-column sortable field="CCLOSE_ISCLOSE" width="140" title="是否停机">
      <template v-slot="{ row }">
        {{ row.CIS_PRODUCT_ZH=='Y' ? '是':'否'}}
      </template>
     </vxe-column> -->
      <vxe-column
        sortable
        field="CREMARK"
        width="200"
        title="备注"
      ></vxe-column>
      <vxe-column sortable width="120" title="操作" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="detail(row)">详情</el-button>
          <el-button type="text" @click="plansAudit(row)">审批</el-button>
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

    <!--保养计划详情及修改弹窗  -->
    <vxe-modal
      v-model="showEdit2"
      v-if="showEdit2"
      width="100%"
      height="100%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>保养计划</span>
      </template>
      <template #default>
        <MaintenancePlansDetail
          ref="MaintenancePlansDetail"
          :detailData="detailData"
          :planInfo="planInfo"
          :editFlag="editFlag"
          @cancel="cancel"
        >
        </MaintenancePlansDetail>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button v-if="!editFlag" status="primary" @click="onSubmit1('2')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>

    <!-- 审批弹窗 -->
    <vxe-modal
      v-model="showModal"
      v-if="showModal"
      width="680"
      title="保养计划审批"
    >
      <template #default>
        <!-- <div>
        <h3 style="color: #4d7a05" v-if="title == '通过'">审核通过</h3>
        <h3 style="color: #d9001b" v-else>审核驳回</h3>
    </div> -->
        <vxe-textarea
          v-model="Remark"
          placeholder="请输入审核说明"
          size="medium"
          maxlength="600"
          showWordCount
          resize="none"
          rows="10"
          cols="90"
        ></vxe-textarea>
        <div style="text-align: right; margin-top: 10px; margin-right: 20px">
          <vxe-button
            type="submit"
            status="primary"
            @click="Approval(1)"
            text-align="right"
            >通过</vxe-button
          >
          <vxe-button
            status="danger"
            content="驳回"
            @click="Approval(2)"
          ></vxe-button>
          <vxe-button type="reset" @click="cancel" style="text-align: right"
            >取消</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetWorkShop,
  GettAssetManagerProjectList,
  GetErrorCode,
  GetRepairStatus,
  UpdateRepairClose_Web,
  UpdateRepairReject_Web,
  GetDetailsList,
  AssetManagerCheck,
  GettDepartmentalProjectList,
  DepartmentalCheck,
  GettCheckProjectList,
  TotalCheck,
  GetRoleAllUser,
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";
import MaintenancePlansDetail from "../MaintenancePlans/MaintenancePlansDetail.vue";
export default {
  name: "MaintenancePlansAudit",
  components: {
    MaintenancePlansDetail,
  },
  data() {
    return {
      loading: true,
      condition: "",
      dataValue: [moment().format("YYYY-MM-DD"), moment().format("YYYY-MM-DD")],
      tableData: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      serviceStatus: "", //维修状态
      options: [], //维修下拉框
      faultType: "", //设备类型
      faultDatas: [],
      workShops: [], //下拉车间
      workShop: "", //选择车间
      showImgeModal: false,
      imageValue: [],
      showEdit2: false,
      showModal: false,
      Remark: "",
      rowCID: null,
      user: null,
      Department: null,
    };
  },

  created() {
    this.user = getLocalStorageStore("userInfo")?.CUSER_NAME || "00009368";
    // if (this.user == "00010186") {
    //   this.Department = "设备部";
    // } else if (this.user == "00010328") {
    //   this.Department = "生产部";
    // } else if (this.user == "00002516") {
    //   this.Department = "计划部";
    // } else if (this.user == "00008477") {
    //   this.Department = "工艺部";
    // } else if (this.user == "00009368") {
    //   this.Department = "分管领导";
    // }
  },
  mounted() {
    this.GetWorkShop();
    this.getTime();
    this.GetRepairStatus();
    this.GetErrorCode();
    this.getList();
  },
  methods: {
    //获取审核数据
    GetRoleAllUser() {
      return GetRoleAllUser({ CID: "216338895994950" }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          res.data.Datas.forEach((item) => {
            if (this.user === item.CUSER_NAME) {
              const match = item.CORG_NAME.match(/^PCB-(.+)$/);
              this.Department = match[1];
              if (match[1] === "计划") {
                this.Department = "计划部";
              }
            }
          });
          if (this.user == "00009368") {
            this.Department = "分管领导";
          }
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    //获取审核数据
    async getList() {
      await this.GetRoleAllUser();
      const params = {
        condition: this.condition,
        startTime: this.dataValue[0] || "",
        endTime: this.dataValue[1] || "",
        REPAIR_TYPE: this.faultType,
        workshop: this.workShop,
        Status: this.serviceStatus,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        departmental: this.Department,
      };
      if (this.Department == "设备部") {
        this.GettAssetManagerProjectList(params);
      } else if (this.Department == "分管领导") {
        this.GettCheckProjectList(params);
      } else {
        this.GettDepartmentalProjectList(params);
      }
    },
    //获取设备经理未审核数据
    GettAssetManagerProjectList(params) {
      GettAssetManagerProjectList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        } else {
          this.loading = false;
          this.$message.error(res.data.Content);
        }
      });
    },
    //获取各部门经理未会签数据
    GettDepartmentalProjectList(params) {
      GettDepartmentalProjectList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        } else {
          this.loading = false;
          this.$message.error(res.data.Content);
        }
      });
    },
    //获取分管领导未审核的数据
    GettCheckProjectList(params) {
      GettCheckProjectList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        } else {
          this.loading = false;
          this.$message.error(res.data.Content);
        }
      });
    },
    //审批
    Approval(type) {
      let params = {
        CID: this.rowCID,
        Account: this.user,
        Department: this.Department,
        status: type,
        Remark: this.Remark,
      };
      //   console.log("params", params);
      //   return;
      if (this.Department == "设备部") {
        //设备经理审批会签
        AssetManagerCheck(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content || res.msg);
            this.getList();
            this.cancel();
          } else {
            this.$message.error(res.data.Content || res.msg);
            this.cancel();
          }
          this.loading = false;
        });
      } else if (this.Department == "分管领导") {
        //各部门经理会签
        TotalCheck(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content || res.msg);
            this.getList();
            this.cancel();
          } else {
            this.$message.error(res.data.Content || res.msg);
            this.cancel();
          }
          this.loading = false;
        });
      } else {
        //各部门经理会签
        DepartmentalCheck(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content || res.msg);
            this.getList();
            this.cancel();
          } else {
            this.$message.error(res.data.Content || res.msg);
            this.cancel();
          }
          this.loading = false;
        });
      }
    },
    detail(row) {
      this.editFlag = true;
      this.planInfo = {
        CPROJECT_NAME: row.CPROJECT_NAME,
        CPROJECT_MONTH: row.CPROJECT_MONTH,
        CPROJECT_PERSON: row.CPROJECT_PERSON,
      };
      GetDetailsList({ cid: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData = res.data.Datas;
          if (this.detailData != null) {
            this.showEdit2 = true;
          } else {
          }
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
        this.loading = false;
      });
    },
    plansAudit(row) {
      this.rowCID = row.CID;
      this.showModal = true;
    },

    // 获取车间信息下拉
    GetWorkShop() {
      GetWorkShop("").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workShops = res.data.Datas;
        }
      });
    },
    // 获取设备类型下拉
    GetErrorCode() {
      GetErrorCode().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.faultDatas = res.data.Datas;
        }
      });
    },

    // 获取维修状态下拉框
    GetRepairStatus() {
      GetRepairStatus().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas;
        }
      });
    },
    deletes1(show) {
      let data = this.$refs.xTable.getCheckboxRecords(true).map((item) => {
        let { CSCORE, CREMARK, CREPAIR_DESC, CCAUSE, CAUDIT_USERNAME, CID } =
          item;
        let obj = {
          CSCORE,
          CREMARK,
          CREPAIR_DESC,
          CCAUSE,
          CAUDIT_USERNAME,
          CID,
        };
        return obj;
      });
      if (show) {
        UpdateRepairClose_Web(data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("审核成功");
            this.getList();
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else {
        this.$confirm("驳回选中的数据, 是否继续?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        })
          .then(() => {
            UpdateRepairReject_Web(data).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success("驳回成功");
                this.getList();
              } else {
                this.$message.error(res.data.Content);
              }
            });
          })
          .catch(() => {
            this.$message({
              type: "info",
              message: "已取消驳回",
            });
          });
      }
    },
    calculateDuration(date1, date2) {
      const startDate = moment(date1, "YYYY-MM-DD HH:mm:ss");
      const endDate = moment(date2, "YYYY-MM-DD HH:mm:ss");

      const diffYears = endDate.diff(startDate, "years");
      const diffMonths = endDate.diff(startDate, "months");
      const diffDays = endDate.diff(startDate, "days");
      const diffHours = endDate.diff(startDate, "hours");
      const diffMinutes = endDate.diff(startDate, "minutes");
      const diffSeconds = endDate.diff(startDate, "seconds");

      let years = 0;
      let months = 0;
      let days = 0;
      let hours = 0;
      let minutes = 0;
      let seconds = 0;

      // 调整月份和天数，因为moment.js的diff方法可能会返回负数
      if (diffYears > 0) {
        years = diffYears;
        months = diffMonths % 12;
        days = diffDays % 30; // 简化处理，实际月份天数可能不同
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffMonths > 0) {
        months = diffMonths;
        days = diffDays % 30; // 简化处理
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffDays > 0) {
        days = diffDays;
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffHours > 0) {
        hours = diffHours;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffMinutes > 0) {
        minutes = diffMinutes;
        seconds = diffSeconds % 60;
      } else {
        seconds = diffSeconds;
      }

      // 构建输出字符串
      let output = "";
      if (years > 0) {
        output += `${years}年`;
      }
      if (months > 0) {
        output += `${months}月`;
      }
      if (days > 0) {
        output += `${days}天`;
      }
      if (hours > 0) {
        output += `${hours}小时`;
      }
      if (minutes > 0) {
        output += `${minutes}分钟`;
      }
      if (seconds > 0) {
        output += `${seconds}秒`;
      }
      return output || "0秒";
    },

    setTime(value) {
      // 将日期字符串转换为日期对象
      var date = new Date(value);
      // 获取年、月、日、小时、分钟、秒
      var year = date.getFullYear();
      var month = ("0" + (date.getMonth() + 1)).slice(-2);
      var day = ("0" + date.getDate()).slice(-2);
      var hours = ("0" + date.getHours()).slice(-2);
      var minutes = ("0" + date.getMinutes()).slice(-2);
      var seconds = ("0" + date.getSeconds()).slice(-2);
      // 拼接成想要的格式
      var formattedDate = year + "-" + month + "-" + day;
      return formattedDate;
    },
    getTime() {
      // 获取当前日期和时间
      var currentDate = new Date();

      // 获取当前日期的时间戳（以毫秒为单位）
      var currentTimestamp = currentDate.getTime();

      // 计算一周前的时间戳（7天前）
      var oneWeekAgoTimestamp = currentTimestamp - 7 * 24 * 60 * 60 * 1000;

      // 使用计算出的时间戳创建开始日期和结束日期的 Date 对象
      var startDate = new Date(oneWeekAgoTimestamp);
      var endDate = currentDate;

      // 设置开始日期的时分秒为当前时间的时分秒
      startDate.setHours(currentDate.getHours());
      startDate.setMinutes(currentDate.getMinutes());
      startDate.setSeconds(currentDate.getSeconds());

      // 设置结束日期的时分秒为当前时间的时分秒
      endDate.setHours(currentDate.getHours());
      endDate.setMinutes(currentDate.getMinutes());
      endDate.setSeconds(currentDate.getSeconds());

      this.dataValue = [this.setTime(startDate), this.setTime(endDate)];
    },

    // 导出
    exportAllDataEvent() {
      const params = {
        condition: this.condition,
        startTime: this.dataValue[0] || "",
        endTime: this.dataValue[1] || "",
        REPAIR_TYPE: this.faultType,
        workshop: this.workShop,
        Status: this.serviceStatus,
        pageIndex: 1,
        pageSize: this.pageParams.totalResult,
      };
      GettAssetManagerProjectList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          setTimeout(() => {
            this.$refs.xTable.exportData({
              filename: "维修",
              type: "xlsx",
              isHeader: true,
              isFooter: true,
              data: res.data.Datas,
            });
            this.loading = false;
          }, 100);
        } else {
          this.loading = false;
          this.$message.error(res.data.Content);
        }
      });
    },
    queryButton() {
      this.pageParams.currentPage = 1;
      this.getList();
    },
    reset() {
      this.condition = "";
      this.getTime();
      this.pageParams.currentPage = 1;
      this.getList();
    },
    pageChange(val) {
      console.log(val);
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.getList();
    },
    cancel() {
      //   this.PlansType = null;
      //   this.data = {};
      //   this.onSubmit();
      //   this.showEdit = false;
      //   this.showEdit1 = false;
      this.Remark = "";
      this.showModal = false;
      this.showEdit2 = false;
    },
  },
};
</script>
<style lang="scss">
.MaintenancePlansAudit {
  margin-top: 10px;
  height: calc(100vh - 140px);
  padding: 5px 10px 10px 10px;
  background: #fff;

  .vxe-table--body-wrapper {
    height: calc(100vh - 335px);
  }

  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .vxe-body--column {
    // cursor: move;
    font-size: 12px;
  }
}
</style>
