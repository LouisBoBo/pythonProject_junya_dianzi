<template lang="">
  <div :class="isCilent ? 'inspectionNoCheck inspectionNoCheck1' : 'inspectionNoCheck'">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display:flex;margin-right:10px;">
          <el-button type="success" size="mini" @click="adopt" icon="el-icon-warning-outline">异常维护</el-button>         
        </div>
      </template>
<template #tools>
  <div style="display: flex">
    <div style="display: flex; align-items: center; justify-content: center">
      <span style="width: 50px">车间：</span>
      <el-select
        v-model="workShop"
        placeholder="请选择车间"
        size="mini"
        filterable
        clearable
      >
        <el-option
          v-for="item in workShopData"
          :key="item.Code"
          :label="item.Name"
          :value="item.Code"
        >
        </el-option>
      </el-select>
    </div>
    
    <div style="display: flex; align-items: center; justify-content: center">
      &nbsp;&nbsp;&nbsp;
    <span style="width: 50px">设备:</span>
      <el-select
        v-model="nameCode"
        size="mini"
        clearable
        filterable
        @focus="filterCWC"
        :filter-method="filterFormWork"
        placeholder="请选择设备"
      >
        <el-option
          v-for="(item, i) in CWCOptions"
          :key="item.Name"
          :label="item.Name"
          :value="item.Name"
        >
        </el-option>
      </el-select>
    </div>
    <!-- 时间 -->
    <div style="display: flex; align-items: center; width: 40%">
      &nbsp;&nbsp;&nbsp;
      <span>时间：</span>
      <el-date-picker
        style="width: 85%"
        size="mini"
        v-model="dataValue"
        value-format="yyyy-MM-dd HH:mm:ss"
        type="datetimerange"
        align="right"
        :default-time="[
          timeDate,
          timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
        ]"
      >
      </el-date-picker>
    </div>
    <div style="display: flex; align-items: center">
      <el-button
        size="mini"
        type="primary"
        content="查询"
        icon="el-icon-search"
        @click="screenBtn"
      ></el-button>
      <el-button
        type="info"
        content="重置"
        @click="reset"
        size="mini"
        icon="el-icon-refresh-right"
      ></el-button>
      <el-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent"
        >导出</el-button
      >
    </div>
  </div>
</template>
</vxe-toolbar>

<vxe-table border ref="xTable1" :data="tableData" show-overflow resizable @cell-click="handleTableRow"
    :row-config="{isHover: true, isCurrent:true}" :export-config="{}" @checkbox-change="selectChangeEvent"
    :loading="loading">
    <vxe-column sortable type="checkbox" width="60" align="center">
    </vxe-column>
    <vxe-column sortable type="seq" title="序号" width="80"></vxe-column>
    <vxe-column sortable field="CWORKSHOP_NAME" title="车间名称"></vxe-column>
    <vxe-column sortable field="CWORKSHOP_NO" title="车间编号"></vxe-column>
    <vxe-column sortable field="CWC_NAME" title="设备名称"></vxe-column>
    <vxe-column sortable field="CWC_NO" title="设备编号"></vxe-column>
    <vxe-column sortable field="CTEMP_NAME" title="任务模板名称"></vxe-column>

    <vxe-column sortable field="CTASK_TAG" title="任务" show-overflow></vxe-column>
    <vxe-column sortable title="任务有效时间" field="CTASK_STAND_TIME_S" show-overflow>
        <template #default="{row}">
          <span>{{getTime(row.CTASK_STAND_TIME_S)}}~{{getTime(row.CTASK_STAND_TIME_E)}}</span>
          </template>
    </vxe-column>


</vxe-table>
<!-- 分页 -->
<vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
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
</vxe-pager>
<!-- 审核弹窗 -->
<vxe-modal v-model="showModal" v-if="showModal" width="600" :title="title">
    <template #default>
  <div
    style="
      display: flex;
      height: 100px;
      align-items: center;
      justify-content: center;
    "
  >
    <span style="width: 13%">选择原因：</span>
    <el-select
      v-model="reason"
      style="width: 50%"
      placeholder="请选择原因"
      size="mini"
    >
      <el-option
        v-for="item in reasonData"
        :key="item.CDIC_CODE"
        :label="item.CDIC_NAME"
        :value="item.CDIC_CODE"
      >
      </el-option>
    </el-select>
  </div>
  <div
    style="
      text-align: right;
      margin-top: 20px;
      margin-right: 20px;
      margin-bottom: 10px;
    "
  >
    <vxe-button
      type="submit"
      status="primary"
      @click="submitForm"
      text-align="right"
      >提交</vxe-button
    >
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
    GetUnExecutedTasksReason,
    GetByParentCodeReason,
    SubmitRemark,
    GetWcData,
    GetWcLowerDatas,
} from "./Api";
import moment from "moment";
import { exportByExcel } from "@/util/common";
import { getLocalStorageStore } from "@/util/setStore";
import { getCookie } from "@/util/setStore";
export default {
    name: "inspectionNoCheck",
    components: {},
    data() {
        return {
            CWCOptions: [],//设备选项
            moment,
            dataValue: [],
            showModal: false, //弹窗
            tableData: [], //表单数据
            showEdit: false, //弹窗
            reason: "",
            reasonData: [],
            nameCode: "",
            workShop: "",
            workShopData: [], //车间
            title: "",
            loading: false,
            Records: [], //复选框
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 10,
            }, //分页
        };
    },
    computed: {
        isCilent() {
            return getCookie("client") ? true : false;
        },
        timeDate() {
            let timeDate = new Date();
            let Y = timeDate.getFullYear();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate();
            //   console.log(H, M, D);
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;
            if (H >= 8 && H < 20) {
                return "08:00:00";
            } else {
                return "20:00:00";
            }
        },
    },
    created() {
        this.setTimeValue();
        this.GetUnExecutedTasksReason();
        this.GetWcData();
    },
    mounted() { },
    methods: {
        // 通过车间查找设备
        filterCWC() {
            let params = {
                wcNo: this.workShop
            }
            GetWcLowerDatas(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.CWCOptions = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        },

        // 点击一整行显示弹窗
        handleTableRow({ row, column }) {
            if (column.type == "checkbox") {
                this.$refs.xTable1.toggleCheckboxRow(row);
            }
        },
        selectChangeEvent({ checked, row }) {
            // const records = this.$refs.xTable1.getCheckboxRecords()
            this.$refs.xTable1.toggleCheckboxRow(checked);
        },
        // 车间
        GetWcData() {
            GetWcData().then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.workShopData = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        },


        exportAllDataEvent() {
            this.loading = true;
            let params = {
                condition: this.nameCode,
                parentWcNo: this.workShop,
                startTime: this.dataValue[0],
                endTime: this.dataValue[1],
                pageIndex: 1,
                pageSize: this.pageParams.totalResult,
            };
            GetUnExecutedTasksReason(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    res.data.Datas.forEach((item) => {
                        if (item.CTASK_STAND_TIME_S == null) {
                            item.CTASK_STAND_TIME_S = "";
                        } else {
                            item.CTASK_STAND_TIME_S = `${this.getTime(
                                item.CTASK_STAND_TIME_S
                            )} ~ ${this.getTime(item.CTASK_STAND_TIME_E)}`;
                        }
                    });
                    this.$refs.xTable1.exportData({
                        columnFilterMethod: function (column, $columnIndex) {
                            return !(column.$columnIndex === 0);
                            // 0是复选框 不导出
                        },
                        filename: "点检未执行",
                        type: "xlsx",
                        isHeader: true,
                        isFooter: true,
                        data: res.data.Datas,
                    });
                    this.loading = false;
                }
            });
        },
        // 列表
        GetUnExecutedTasksReason() {
            let params = {
                condition: this.nameCode,
                parentWcNo: this.workShop,
                startTime: this.dataValue[0],
                endTime: this.dataValue[1],
                pageIndex: this.pageParams.currentPage,
                pageSize: this.pageParams.pageSize,
            };
            GetUnExecutedTasksReason(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas;
                    this.pageParams.totalResult = res.data.TotalRows;
                    this.loading = false;
                } else {
                    this.$message.error(res.data.content);
                }
                this.loading = false;
            });
        },
        getTime(date) {
            if (date == null) {
                return;
            }
            var dateString = new Date(date); // 注意js里面的getMonth是从0开始的
            let H =
                dateString.getHours() < 10
                    ? "0" + dateString.getHours()
                    : dateString.getHours();
            let M =
                dateString.getMinutes() < 10
                    ? "0" + dateString.getMinutes()
                    : dateString.getMinutes();
            let S =
                dateString.getSeconds() < 10
                    ? "0" + dateString.getSeconds()
                    : dateString.getSeconds();
            let FormattedDateTime =
                dateString.getFullYear() +
                "-" +
                (dateString.getMonth() + 1) +
                "-" +
                dateString.getDate() +
                " " +
                H +
                ":" +
                M +
                ":" +
                S;
            return FormattedDateTime;
        },
        setTimeValue() {
            // 获取当前日期和时间
            let currentDate = moment();

            // 获取年、月、日、小时
            let Y = currentDate.year();
            let M = currentDate.month() + 1; // month() 返回的是从 0 开始的月份
            let D = currentDate.date();
            let H = currentDate.hour();

            // 格式化月份和日期
            M = M < 10 ? `0${M}` : M.toString();
            D = D < 10 ? `0${D}` : D.toString();

            // 判断时间点
            if (this.timeDate === "08:00:00") {
                this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
                this.dataValue[1] = `${Y}-${M}-${D} 20:00:00`;
            } else {
                // 使用 moment.js 来计算下一天的日期
                let nextDay = currentDate.clone().add(1, "days");
                let nextDayMonth = nextDay.month() + 1;
                let nextDayDate = nextDay.date();

                // 格式化下一天的月份和日期
                nextDayMonth =
                    nextDayMonth < 10 ? `0${nextDayMonth}` : nextDayMonth.toString();
                nextDayDate =
                    nextDayDate < 10 ? `0${nextDayDate}` : nextDayDate.toString();

                this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
                this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 08:00:00`;
            }
        },

        adopt() {
            this.title = "异常维护";
            const records = this.$refs.xTable1.getCheckboxRecords();
            if (records.length == 0) {
                this.$message.info("请先选择需要维护的设备");
                return;
            }
            console.log(records);
            GetByParentCodeReason({ parentCode: "PM_UN_EXCUTE_REASON" }).then(
                (res) => {
                    if (res.code == 200 && res.data.Success) {
                        this.reasonData = res.data.Datas;
                    } else {
                        this.$message.error(res.data.Content);
                    }
                }
            );
            this.showModal = true;
        },
        // 重置
        reset() {
            this.loading = true;
            this.workShop = "";
            this.nameCode = "";
            this.setTimeValue();
            this.$set(this.dataValue);
            this.GetUnExecutedTasksReason();
        },
        // 提交
        submitForm() {
            this.loading = false;
            const records = this.$refs.xTable1.getCheckboxRecords();
            // console.log(records);
            SubmitRemark(
                records.map((item) => ({
                    CID: item.CID,
                    CREMARK: this.reason,
                    CREAL_NAME: getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "系统", //申请人 //处理人姓名
                }))
            ).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.$message.success(res.data.Content);
                    this.GetUnExecutedTasksReason();
                    this.loading = false;
                } else {
                    this.$message.error(res.data.Datas);
                }
                this.loading = false;
            });

            this.showModal = false;
        },

        // 关闭
        cancel() {
            this.showModal = false;
        },
        // 筛选
        screenBtn() {
            this.pageParams.currentPage = 1;
            this.GetUnExecutedTasksReason();
        },
        //分页
        pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize;
            this.GetUnExecutedTasksReason();
        },
    },
};
</script>
<style lang="scss">
.inspectionNoCheck {
    padding: 5px 10px 0px 10px;
    background: #fff;
    height: calc(100vh - 127px);

    .vxe-table--body-wrapper {
        height: calc(100vh - 275px);
    }

    .vxe-table--render-default .vxe-body--column>.vxe-cell {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        line-height: 3;
    }

    .vxe-body--column {
        cursor: move;
        font-size: 12px;
    }
}

.inspectionNoCheck1 {
    height: calc(100vh - 29px);

    .vxe-table--body-wrapper {
        height: calc(100vh - 145px);
    }
}
</style>
