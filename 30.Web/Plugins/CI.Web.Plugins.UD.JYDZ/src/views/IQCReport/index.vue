<template>
  <div class="IQCReport">
    <vxe-form title-align="right" title-colon>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default>
          <el-date-picker
            style="width: 100%"
            size="mini"
            v-model="dataValue"
            value-format="yyyy-MM-dd HH:mm:ss"
            type="datetimerange"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            :clearable="false"
            align="right"
            :default-time="[
              timeDate,
              timeDate === '23:59:59' ? '00:00:00' : '23:59:59',
            ]"
          >
          </el-date-picker>
        </template>
      </vxe-form-item>

      <vxe-form-item :item-render="{}">
        <template #default>
          <vxe-button
            status="primary"
            size="mini"
            icon="el-icon-search"
            @click="onSubmit"
            >查询</vxe-button
          >
          <!-- <vxe-button status="primary" type="text" @click="dayBefore"
            >上一天</vxe-button
          >
          <vxe-button status="primary" type="text" @click="dayAfter"
            >下一天</vxe-button
          > -->
        </template>
      </vxe-form-item>
    </vxe-form>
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
      :footer-method="footerMethod"
      show-footer
    >
      <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
      <vxe-column
        field="TemplateName"
        title="IQC报表名称"
        fixed="left"
      ></vxe-column>
      <vxe-column field="TotalRecords" title="检验批数">
        <template #default="{ row }">
          <el-button type="text" @click="showDetail(row, 0, '', [5])">{{
            row.TotalRecords
          }}</el-button>
        </template>
      </vxe-column>
      <vxe-column field="QualifiedQty" title="合格批数">
        <template #default="{ row }">
          <el-button type="text" @click="showDetail(row, 0, 'ACC', [5])">{{
            row.QualifiedQty
          }}</el-button>
        </template>
      </vxe-column>
      <vxe-column field="UnqualifiedQty" title="不合格批数">
        <template #default="{ row }">
          <el-button
            type="text"
            @click="showDetail(row, 0, 'REJ', [1, 3, 4])"
            >{{ row.UnqualifiedQty }}</el-button
          >
        </template>
      </vxe-column>
      <vxe-column field="QualifiedRate" title="检验合格率"> </vxe-column>
    </vxe-table>

    <!-- 详情弹窗 -->
    <vxe-modal
      v-model="detailDialogVisible"
      width="90%"
      height="80%"
      :title="detailForm.workshop"
      :mask-closable="false"
      :show-zoom="true"
      :show-footer="false"
      @close="handleDetailDialogClose"
    >
      <div class="detail-container">
        <el-form :inline="true" class="detail-form">
          <el-form-item label="日期">
            <el-date-picker
              style="width: 100%"
              size="mini"
              v-model="dataValue"
              value-format="yyyy-MM-dd HH:mm:ss"
              type="datetimerange"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              :clearable="false"
              align="right"
              :default-time="[
                timeDate,
                timeDate === '23:59:59' ? '00:00:00' : '23:59:59',
              ]"
            >
            </el-date-picker>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" size="mini" @click="handleDetailSearch"
              >查询</el-button
            >
          </el-form-item>
        </el-form>
        <div class="table-container">
          <vxe-table
            border
            align="center"
            show-overflow
            resizable
            :loading="detailLoading"
            height="100%"
            :data="detailData"
          >
            <vxe-column type="seq" title="序号" width="60"></vxe-column>
            <vxe-column
              field="TEMPLATE_NAME"
              title="IQC报表名称"
              width="160"
            ></vxe-column>
            <vxe-column
              field="CINSPECT_USER_NAME"
              title="检验人"
              width="100"
            ></vxe-column>
            <vxe-column
              field="CINSPECT_TIME"
              title="检验时间"
              width="160"
            ></vxe-column>
            <vxe-column field="CMATERIAL" title="物料" width="120"></vxe-column>
            <vxe-column field="CSPEC" title="规格" width="120"></vxe-column>
            <vxe-column field="CINCOMING_DATE" title="来料日期" width="160">
              <template #default="{ row }">
                {{ row.CINCOMING_DATE ? row.CINCOMING_DATE.split(" ")[0] : "" }}
              </template>
            </vxe-column>
            <vxe-column
              field="CSUPPLIER"
              title="供应商"
              width="160"
            ></vxe-column>
            <vxe-column field="CQUANTITY" title="数量" width="80"></vxe-column>
            <vxe-column
              field="CBATCH_NO"
              title="批次号"
              width="180"
            ></vxe-column>
            <vxe-column
              field="CRESULT"
              title="检验结果"
              width="100"
            ></vxe-column>
            <vxe-column
              field="STATUS"
              title="当前状态"
              width="100"
            ></vxe-column>
            <vxe-column
              field="CAPPROVED_USER_NAME"
              title="审核人"
              width="100"
            ></vxe-column>
            <vxe-column
              field="CAPPROVED_TIME"
              title="审核时间"
              min-width="120"
            ></vxe-column>
            <vxe-column title="详情" width="80" fixed="right">
              <template #default="{ row }">
                <el-button type="text" @click="detail1(row)">详情</el-button>
              </template>
            </vxe-column>
          </vxe-table>
        </div>
      </div>
    </vxe-modal>
    <!-- 设备点检项目详情弹窗 -->
    <vxe-modal title="设备保养项目详情" v-model="showModal2" width="1200">
      <vxe-table
        border
        show-overflow
        auto-resize
        height="450"
        :column-config="{ resizable: true }"
        :edit-config="{ trigger: 'dblclick', mode: 'cell' }"
        :data="modalTable"
      >
        <vxe-column sortable type="seq" title="序号" width="60"></vxe-column>
        <vxe-column sortable title="项目名称">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CITEM_NAME
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable :title="getColumnTitle(row, 1)">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CINPUT_VALUE
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable :title="getColumnTitle(row, 2)">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CABNORMITY
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable :title="getColumnTitle(row, 3)">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CSPARE_PART_SWAP
            }}</span>
          </template>
        </vxe-column>
        <vxe-column v-if="getColumnTitle(row, 4)" sortable title="配件型号">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.PART_MODEL
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable title="标准值">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CSTANDARD_VALUE
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable title="标准值下限">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CALARM_MIN == -9999 ? "" : row.CALARM_MIN
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable title="标准值上限">
          <template #default="{ row }">
            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
              row.CALARM_MAX == 9999 ? "" : row.CALARM_MAX
            }}</span>
          </template>
        </vxe-column>
        <vxe-column sortable title="结果">
          <template #default="{ row }">
            <span v-if="row.CRESULT == 'OK'">合格</span>
            <span v-else-if="row.CRESULT == 'NG'" style="color: red"
              >不合格</span
            >
            <span v-else>不校验</span>
          </template>
        </vxe-column>
        <vxe-column sortable title="录入图片">
          <template #default="{ row }">
            <el-button type="text" @click="getImage(row)">
              {{
                row.FileLists.length == 0 ? 0 : row.FileLists.length
              }}张图片</el-button
            >
          </template>
        </vxe-column>
      </vxe-table>
      <div
        style="
          margin-top: 20px;
          display: flex;
          align-items: center;
          /* justify-content: flex-end; */
        "
      >
        <span>保养人：</span>
        <el-input
          v-model="Inspection"
          style="width: 150px; margin-right: 10px"
        ></el-input>
        <span>生产确认人：</span>
        <el-input
          v-model="Production"
          style="width: 150px; margin-right: 10px"
        ></el-input>
        <span>品质确认人：</span>
        <el-input
          v-model="ConfirmQuality"
          style="width: 150px; margin-right: 10px"
        ></el-input>
        <span>工艺确认人：</span>
        <el-input
          v-model="ConfirmQuality"
          style="width: 150px; margin-right: 10px"
        ></el-input>
        <!-- <el-button type="primary" @click="Updata"> 确定 </el-button> -->
      </div>
    </vxe-modal>

    <!-- 图片预览弹窗 -->
    <vxe-modal
      title="查看图片详情"
      v-model="showImgeModal"
      width="600"
      height="350"
    >
      <template #default>
        <div style="display: flex">
          <el-image
            v-for="(url, index) in imageValue"
            :key="index"
            :src="url"
            style="width: 250px; margin-right: 10px; height: 200px"
            :preview-src-list="imageValue"
          >
          </el-image>
        </div>
      </template>
    </vxe-modal>
    <!--检验记录详情及修改弹窗  -->
    <vxe-modal
      v-model="showEdit2"
      v-if="showEdit2"
      width="90%"
      height="90%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>IQC检验详情</span>
      </template>
      <template #default>
        <IQCInspectDetail
          ref="IQCInspectDetail"
          :detailData="detailData1"
          :editFlag="editFlag"
          :IQCType="Number(temType)"
          @cancel="cancel"
        >
        </IQCInspectDetail>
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
  </div>
</template>
<script>
import {
  ExecCountInspTaskPro,
  PostinspectionDetailDatas,
  GetLogDINFO,
  EditInfo,
  ExecCountInspTaskProNew,
  GetIQCData,
  GetModificationData,
} from "./Api";
import moment from "moment";
import EquipCheckDetails from "../../components/EquipCheckDetails/EquipCheckDetails.vue";
import IQCInspectDetail from "../IQCInspectAdd/IQCInspectDetail.vue";
export default {
  name: "IQCReport",
  components: {
    EquipCheckDetails,
    IQCInspectDetail,
  },
  data() {
    return {
      showModal2: false, //点检详情弹窗
      showEdit2: false, //详情弹窗
      showImgeModal: false, //点检详情弹窗
      loading: true, //表格加载中
      tableData: [], //表格数据
      dataValue: [],
      detailDialogVisible: false,
      detailLoading: true,
      detailForm: {
        workshop: "",
        shift: null,
        date: "",
        detailTitle: "",
        state: [],
        isProduceconfirm: null,
        isQualityconfirm: null,
        isGyconfirm: null,
        wcNO: "",
      },
      detailData: [],
      detailData1: [],
      modalTable: [], //点检详情
      showEdit: false,
      CHID: null, //点检任务id
      Inspection: null, //点检人
      Production: null, //生产确认人
      ConfirmQuality: null, //品质确认人
      row: {},
      temType: "",
      result: "",
    };
  },
  computed: {
    timeDate() {
      let timeDate = new Date();
      let Y = timeDate.getFullYear();
      let H = timeDate.getHours();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();

      M = M < 10 ? "0" + M : M;
      D = D < 10 ? "0" + D : D;
      if (H >= 8 && H < 20) {
        return "00:00:00";
      } else {
        return "23:59:59";
      }
    },
  },
  created() {
    this.setTimeValue();
    this.StatPrintCodeByPrinter();
  },

  methods: {
    detail1(row) {
      this.editFlag = true;
      GetModificationData({ CID: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData1 = res.data.Datas;
          // console.log('this.detailData', this.detailData)
          if (this.detailData1 != null) {
            this.showEdit2 = true;
            // console.log('this.22222222222')
          } else {
            // console.log('this.1111111111111')
          }
        } else {
          this.$message.error(res.data.Content || res.msg);
        }

        this.loading = false;
      });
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
      if (this.timeDate === "00:00:00") {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${M}-${D} 23:59:59`;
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
        this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 00:00:00`;
      }
    },
    // 检查设备是否为钻机
    getColumnTitle(row, type) {
      switch (type) {
        case 1:
          return row.EqmName && row.EqmName.includes("钻机") ? "判定" : "正常";
        case 2:
          return row.EqmName && row.EqmName.includes("钻机")
            ? "SP1-SP6"
            : "异常";
        case 3:
          return row.EqmName && row.EqmName.includes("钻机")
            ? "备注"
            : "更换配件";
        case 4:
          return row.EqmName && row.EqmName.includes("钻机") ? false : true;
      }
    },
    Updata() {
      let data = [];
      this.modalTable.forEach((item) => {
        data.push({
          CID: item.CID,
          CINPUT_VALUE: item.CINPUT_VALUE,
          CHID: this.CHID,
          Inspection: this.Inspection,
          Production: this.Production,
          ConfirmQuality: this.ConfirmQuality,
        });
      });
      // console.log('data1111', data)
      // return
      EditInfo(data).then((res) => {
        if (res.code === 200) {
          this.modalTable = res.data.Datas || [];
          // this.detailsDialogVisible = true;
          this.showModal2 = false;
          this.$message.success(res.msg || "修改成功");
          // this.showEdit=true
        } else {
          this.$message.error(res.msg || "修改失败");
        }
      });
      this.isEditable = true;
    },
    getImage(row) {
      this.showImgeModal = true;
      this.imageValue = row.FileLists.map((item) => {
        return item.CFILE_BASE64;
      });
    },
    cancel() {
      this.modalTable = [];
      //this.onSubmit()
      this.showEdit = false;
    },
    // 处理查看详情
    details(row) {
      this.row = row;
      this.CHID = row.InspectionId;
      this.Inspection = row.Inspection
        ? row.Inspection.split("--")[0].trim()
        : "";
      this.Production = row.Production
        ? row.Production.split("--")[0].trim()
        : "";
      this.ConfirmQuality = row.ConfirmQuality
        ? row.ConfirmQuality.split("-")[0].trim()
        : "";
      GetLogDINFO({ HID: row.InspectionId }).then((res) => {
        if (res.code === 200) {
          this.modalTable = res.data.Datas || [];
          // this.detailsDialogVisible = true;
          this.showModal2 = true;
          // this.showEdit=true
        } else {
          this.$message.error(res.msg || "获取详情失败");
        }
      });
    },
    dayBefore() {
      this.dataValue = this.getPreviousDay(this.dataValue);
      this.StatPrintCodeByPrinter();
    },
    dayAfter() {
      this.dataValue = this.getNextDay(this.dataValue);
      this.StatPrintCodeByPrinter();
    },
    getPreviousDay(dateString) {
      const date = moment(dateString);
      const previousDay = date.subtract(1, "days");
      return previousDay.format("YYYY-MM-DD");
    },
    getNextDay(dateString) {
      const date = moment(dateString);
      const nextDay = date.add(1, "days");
      return nextDay.format("YYYY-MM-DD");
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
      let FormattedDateTime = Y + "-" + M + "-" + D;
      return FormattedDateTime;
    },
    StatPrintCodeByPrinter() {
      if (moment(this.dataValue).isAfter(moment())) {
        this.dataValue = moment().format("YYYY-MM-DD");
        this.$message.error("日期不能大于今天");
        this.loading = false;
        return;
      }
      this.loading = true;
      const params = {
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
      };
      ExecCountInspTaskProNew(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    onSubmit() {
      this.loading = true;
      this.StatPrintCodeByPrinter();
    },

    showDetail(row, workshopIndex, clickType, value, value2) {
      // 根据点击的数据设置查询条件
      this.detailForm = {
        workshop: row.TemplateName,
        shift: workshopIndex,
        date: this.dataValue,
        detailTitle: "",
        state: [1], // 默认全部
        isProduceconfirm: 2, // 默认全部
        isQualityconfirm: 3, // 默认全部
        isGyconfirm: 3, // 默认全部
        wcNO: row.CWC_NO,
        temType: this.temType,
        result: this.result,
      };
      if (row.TemplateName == "IQC检验报告") {
        this.temType = 0;
      } else if (row.TemplateName == "IQC PP 检验报告") {
        this.temType = 1;
      } else if (row.TemplateName == "IQC板材检验报告") {
        this.temType = 2;
      } else if (row.TemplateName == "IQC油墨检查报告") {
        this.temType = 3;
      } else if (row.TemplateName == "IQC钻咀/槽刀/锣刀检验报告") {
        this.temType = 4;
      } else if (row.TemplateName == "翻磨钻咀/锣刀检查报告") {
        this.temType = 5;
      } else if (row.TemplateName == "IQC 铜箔检验报告") {
        this.temType = 6;
      } else if (row.TemplateName == "IQC 垫板检验报告") {
        this.temType = 7;
      }
      this.result = clickType;
      this.loadDetailData();
      this.detailDialogVisible = true;
    },

    // 加载详情数据
    loadDetailData() {
      const params = {
        time: this.detailForm.date[0],
        classes: this.detailForm.shift,
        state: this.detailForm.state,
        isProduceconfirm: this.detailForm.isProduceconfirm,
        isQualityconfirm: this.detailForm.isQualityconfirm,
        isGyconfirm: this.detailForm.isGyconfirm,
        wcNO: this.detailForm.wcNO,
      };

      const params1 = {
        startDt: this.dataValue[0],
        endDt: this.dataValue[1],
        pageSize: 1000,
        pageIndex: 1,
        condition: this.condition,
        temType: this.temType,
        result: this.result,
      };
      this.detailLoading = true;
      GetIQCData(params1).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
        this.detailLoading = false;
      });
    },

    // 处理详情查询
    handleDetailSearch() {
      this.loadDetailData();
    },

    handleDetailDialogClose() {
      this.detailDialogVisible = false;
      this.detailData = [];
      // 重置表单
      this.detailForm = {
        workshop: "",
        shift: null,
        date: "",
        detailTitle: "",
        state: null,
        isProduceconfirm: null,
        isQualityconfirm: null,
        isGyconfirm: null,
        wcNO: "",
      };
    },
    footerMethod({ columns, data }) {
      const sums = {
        TemplateName: "合计",
        TotalRecords: 0,
        QualifiedQty: 0,
        UnqualifiedQty: 0,
        QualifiedRate: 0,
      };

      data.forEach((item) => {
        Object.keys(sums).forEach((key) => {
          if (key !== "TemplateName" && item[key] !== undefined) {
            sums[key] += Number(item[key]);
          }
        });
      });

      // 计算合计行的确认率
      if (sums.QualifiedQty > 0) {
        sums.QualifiedRate =
          ((sums.QualifiedQty / sums.TotalRecords) * 100).toFixed(2) + "%";
      } else {
        sums.QualifiedRate = "0%";
      }
      return [
        [
          "", // 序号列
          sums.TemplateName, // 车间
          sums.TotalRecords, // 设备数
          sums.QualifiedQty, // 白班-点检任务
          sums.UnqualifiedQty, // 白班-已点检
          sums.QualifiedRate, // 白班-未点检
        ],
      ];
    },
  },
};
</script>
<style lang="scss" scoped>
.IQCReport {
  padding: 5px 10px 10px 10px;
  background: #fff;

  // 主表格的高度设置
  .vxe-table {
    :deep(.vxe-table--body-wrapper) {
      height: calc(100vh - 325px);
    }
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

  .dialog-title {
    font-size: 16px;
    font-weight: bold;
    color: #000;
  }

  // // 弹窗内容样式
  .detail-container {
    height: 100%;
    display: flex;
    flex-direction: column;

    // .detail-form {
    //   flex: none;
    //   display: flex;
    //   justify-content: flex-end;
    //   margin-bottom: 10px;

    //   .el-form-item {
    //     margin-right: 10px;
    //     margin-bottom: 0;

    //     &:last-child {
    //       margin-right: 0;
    //     }
    //   }
    // }

    // // 弹窗表格样式
    // :deep(.vxe-table) {
    //   flex: 1;

    //   .vxe-table--main-wrapper {
    //     height: calc(100vh - 280px);
    //   }
    // }
  }

  .detail-form {
    flex-shrink: 0;
    /* 表单部分不收缩 */
  }

  .table-container {
    flex: 1;
    /* 表格容器自动填充剩余空间 */
    overflow: hidden;
    /* 防止内容溢出 */
  }

  :deep(.vxe-modal--header) {
    font-size: 16px;
    font-weight: bold;
    color: #000;
  }

  :deep(.vxe-modal--body) {
    padding: 10px 20px;
  }
}
</style>
