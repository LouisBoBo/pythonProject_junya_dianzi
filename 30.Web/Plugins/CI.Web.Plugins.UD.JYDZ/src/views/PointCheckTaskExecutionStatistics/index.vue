<template>
  <div class="main-container">
    <vxe-form title-align="right" title-colon>
      <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
        <template #default>
          <el-button
            type="primary"
            icon="el-icon-caret-left"
            size="mini"
            @click="dayBefore"
          ></el-button>
          <el-date-picker
            style="width: 150px"
            size="mini"
            v-model="dataValue"
            value-format="yyyy-MM-dd"
            type="date"
            :clearable="false"
            align="right"
          >
          </el-date-picker>
          <el-button
            type="primary"
            icon="el-icon-caret-right"
            size="mini"
            @click="dayAfter"
          ></el-button>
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
        </template>
      </vxe-form-item>
    </vxe-form>
    <div class="table-area">
      <vxe-table
        ref="xTable"
        border
        align="center"
        show-overflow
        keep-source
        :loading="loading"
        resizable
        height="100%"
        :row-config="{ isHover: true, isCurrent: true }"
        :data="tableData"
      >
        <vxe-column
          type="seq"
          title="序号"
          fixed="left"
          min-width="60"
        ></vxe-column>
        <vxe-column field="CWC_NAME" min-width="160" title="车间" fixed="left">
        </vxe-column>
        <vxe-colgroup title="白班">
          <vxe-colgroup title="9点前点检情况">
            <vxe-column field="CQTY" title="点检任务" min-width="100">
              <template #default="{ row }">
                <el-button type="text" @click="showDetail(row, 0, 'all', [2])">{{
                  row.CQTY
                }}</el-button>
              </template>
            </vxe-column>
            <vxe-column field="CINSPECT_QTY" title="已点检数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="showDetail(row, 0, 'state', [1])"
                  >{{ row.CINSPECT_QTY }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CNOT_INSPECT_QTY" title="未点检数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="showDetail(row, 0, 'state', [0])"
                  >{{ row.CNOT_INSPECT_QTY }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CRATE" title="点检率" min-width="100">
              <template #default="{ row }">
                <span>{{ row.CRATE }}%</span>
              </template>
            </vxe-column>
          </vxe-colgroup>
          <vxe-colgroup title="10:30前生产确认情况">
            <vxe-column
              field="CNEED_PROCUTION_QTY"
              title="需确认数"
              min-width="100"
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(0, 1, row, 0, '生产需确认数', 0, 0, 0)"
                  >{{ row.CNEED_PROCUTION_QTY }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column
              field="CFINISH_PROCUTION_QTY"
              title="已确认数"
              min-width="100"
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(0, 1, row, 0, '生产已确认数', 0, 1, 0)"
                  >{{ row.CFINISH_PROCUTION_QTY }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column
              field="CNOT_PROCUTION_QTY"
              title="未确认数"
              min-width="100"
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(0, 1, row, 0, '生产未确认数', 0, 2, 0)"
                  >{{ row.CNOT_PROCUTION_QTY }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column
              field="CPROCUTION_RATE"
              title="生产确认率"
              min-width="100"
            >
              <template #default="{ row }">
                <span>{{ row.CPROCUTION_RATE + "%" }}</span>
              </template>
            </vxe-column>
          </vxe-colgroup>
          <vxe-colgroup title="12点前品质确认情况">
            <vxe-column field="CNEED_PZ_QTY" title="需确认数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(0, 2, row, 0, '品质需确认数', 0, 0, 1)"
                  >{{ row.CNEED_PZ_QTY }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CFINISH_PZ_QTY" title="已确认数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(0, 2, row, 0, '品质已确认数', 0, 0, 2)"
                  >{{ row.CFINISH_PZ_QTY }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CNOT_PZ_QTY" title="未确认数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(0, 2, row, 0, '品质未确认数', 0, 0, 3)"
                  >{{ row.CNOT_PZ_QTY }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CPZ_RATE" title="品质确认率" min-width="100">
              <template #default="{ row }">
                <span>{{ row.CPZ_RATE + "%" }}</span>
              </template>
            </vxe-column>
          </vxe-colgroup>
        </vxe-colgroup>
        <vxe-colgroup title="晚班">
          <vxe-colgroup title="21点前点检任务">
            <vxe-column field="CQTY1" title="点检任务" min-width="100">
              <template #default="{ row }">
                <el-button type="text" @click="showDetail(row, 1, 'all', [2])">{{
                  row.CQTY1
                }}</el-button>
              </template>
            </vxe-column>
            <vxe-column field="CINSPECT_QTY1" title="已点检数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="showDetail(row, 1, 'state', [1])"
                  >{{ row.CINSPECT_QTY1 }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column
              field="CNOT_INSPECT_QTY1"
              title="未点检数"
              min-width="100"
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="showDetail(row, 1, 'state', [0])"
                  >{{ row.CNOT_INSPECT_QTY1 }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CRATE1" title="点检率" min-width="100">
              <template #default="{ row }">
                <span>{{ row.CRATE1 }}%</span>
              </template>
            </vxe-column>
          </vxe-colgroup>
          <vxe-colgroup title="22:30前生产确认情况">
            <vxe-column
              field="CNEED_PROCUTION_QTY1"
              title="需确认数"
              min-width="100"
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(1, 1, row, 1, '生产需确认数', 0, 0, 0)"
                  >{{ row.CNEED_PROCUTION_QTY1 }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column
              field="CFINISH_PROCUTION_QTY1"
              title="已确认数"
              min-width="100"
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(1, 1, row, 1, '生产已确认数', 0, 1, 0)"
                  >{{ row.CFINISH_PROCUTION_QTY1 }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column
              field="CNOT_PROCUTION_QTY1"
              title="未确认数"
              min-width="100"
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(1, 1, row, 1, '生产未确认数', 0, 2, 0)"
                  >{{ row.CNOT_PROCUTION_QTY1 }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column
              field="CPROCUTION_RATE1"
              title="生产确认率"
              min-width="100"
            >
              <template #default="{ row }">
                <span>{{ row.CPROCUTION_RATE1 }}%</span>
              </template>
            </vxe-column>
          </vxe-colgroup>
          <vxe-colgroup title="24点前品质确认情况">
            <vxe-column field="CNEED_PZ_QTY1" title="需确认数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(1, 2, row, 1, '品质需确认数', 0, 0, 1)"
                  >{{ row.CNEED_PZ_QTY1 }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CFINISH_PZ_QTY1" title="已确认数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(1, 2, row, 1, '品质已确认数', 0, 0, 2)"
                  >{{ row.CFINISH_PZ_QTY1 }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CNOT_PZ_QTY1" title="未确认数" min-width="100">
              <template #default="{ row }">
                <el-button
                  type="text"
                  @click="loadDetailData1(1, 2, row, 1, '品质未确认数', 0, 0, 3)"
                  >{{ row.CNOT_PZ_QTY1 }}</el-button
                >
              </template>
            </vxe-column>
            <vxe-column field="CPZ_RATE1" title="品质确认率" min-width="100">
              <template #default="{ row }">
                <span>{{ row.CPZ_RATE1 }}%</span>
              </template>
            </vxe-column>
          </vxe-colgroup>
        </vxe-colgroup>
      </vxe-table>
    </div>

    <!-- 详情弹窗 -->
    <vxe-modal
      v-model="detailDialogVisible"
      width="90%"
      height="80%"
      :title="
        detailForm.workshop +
        ' ' +
        (detailForm.shift === 0 ? '白班' : '晚班') +
        detailForm.detailTitle
      "
      :mask-closable="false"
      :show-zoom="true"
      :show-footer="false"
      @close="handleDetailDialogClose"
    >
      <div class="detail-container">
        <!-- <el-form :inline="true" class="detail-form">
          <el-form-item label="日期">
            <el-date-picker
              v-model="detailForm.date"
              size="mini"
              style="width: 150px"
              value-format="yyyy-MM-dd"
              type="date"
              placeholder="选择日期"
              @change="handleDetailSearch"
            >
            </el-date-picker>
          </el-form-item>
          <el-form-item label="班次">
            <el-select
              v-model="detailForm.shift"
              placeholder="请选择班次"
              @change="handleDetailSearch"
              size="mini"
              style="width: 120px"
            >
              <el-option label="白班" :value="0"></el-option>
              <el-option label="晚班" :value="1"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="生产确认">
            <el-select
              v-model="detailForm.isProduceconfirm"
              placeholder="请选择生产确认"
              @change="handleDetailSearch"
              size="mini"
              style="width: 120px"
            >
              <el-option label="全部" :value="2"></el-option>
              <el-option label="未确认" :value="0"></el-option>
              <el-option label="已确认" :value="1"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="品质确认">
            <el-select
              v-model="detailForm.isQualityconfirm"
              placeholder="请选择品质确认"
              @change="handleDetailSearch"
              size="mini"
              style="width: 120px"
            >
              <el-option label="全部" :value="3"></el-option>
              <el-option label="需确认" :value="0"></el-option>
              <el-option label="已确认" :value="1"></el-option>
              <el-option label="未确认" :value="2"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" size="mini" @click="handleDetailSearch"
              >查询</el-button
            >
          </el-form-item>
        </el-form> -->
        <div class="table-container">
          <vxe-table
            border
            show-overflow
            resizable
            :loading="detailLoading"
            height="100%"
            :data="detailData"
            :scroll-y="{ enabled: true, gt: 100 }"
          >
            <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
            <vxe-column
              sortable
              field="EqmNo"
              title="设备编号"
              width="120"
            ></vxe-column>
            <vxe-column
              sortable
              field="EqmName"
              title="设备名称"
              width="150"
            ></vxe-column>
            <vxe-column
              sortable
              field="TemName"
              title="点检模板"
              width="200"
            ></vxe-column>
            <vxe-column
              sortable
              field="TaskType"
              title="任务类型"
              width="100"
            ></vxe-column>
            <vxe-column
              sortable
              field="TaskTag"
              title="任务"
              width="120"
            ></vxe-column>
            <vxe-column
              sortable
              field="CreatedTime"
              title="任务生成时间"
              width="150"
            >
              <template #default="{ row }">
                <span>{{ getTime(row.CreatedTime) }}</span>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="dateTime"
              title="有效时间"
              width="200"
            ></vxe-column>
            <vxe-column sortable field="TaskState" title="状态" width="70">
              <template #default="{ row }">
                <span
                  :style="{
                    color:
                      row.TaskState == '已执行'
                        ? 'green'
                        : row.TaskState == '超时'
                        ? 'red'
                        : row.TaskState == '待执行'
                        ? 'orange'
                        : '',
                  }"
                  >{{ row.TaskState }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="Inspection"
              title="点检信息"
              width="150"
            >
              <template #default="{ row }">
                <span>{{ row.Inspection || "-" }}</span>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="Production"
              title="生产确认"
              width="150"
            >
              <template #default="{ row }">
                <span>{{ row.Production || "-" }}</span>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="ConfirmQuality"
              title="品质确认"
              width="150"
            >
              <template #default="{ row }">
                <span>{{ row.ConfirmQuality || "-" }}</span>
              </template>
            </vxe-column>
            <vxe-column title="操作" width="60" fixed="right">
              <template #default="{ row }">
                <el-button type="text" @click="details(row)">详情</el-button>
              </template>
            </vxe-column>
          </vxe-table>
        </div>
      </div>
    </vxe-modal>

    <!-- 设备点检项目详情弹窗 -->
    <vxe-modal title="设备点检项目详情" v-model="showModal2" width="1200">
      <vxe-table
        border
        show-overflow
        auto-resize
        height="450"
        :column-config="{ resizable: true }"
        :data="modalTable"
      >
        <vxe-column sortable type="seq" title="序号" width="60"></vxe-column>
        <vxe-column sortable title="项目名称">
          <template #default="{ row }">
            <span
              :style="{
                color: row.CRESULT === 'NG' ? 'red' : '',
              }"
              >{{ row.CITEM_NAME }}</span
            >
          </template>
        </vxe-column>
        <vxe-column sortable title="录入值">
          <template #default="{ row }">
            <span
              :style="{
                color: row.CRESULT === 'NG' ? 'red' : '',
              }"
              >{{ row.CINPUT_VALUE }}</span
            >
          </template>
        </vxe-column>
        <vxe-column sortable title="单位">
          <template #default="{ row }">
            <span
              :style="{
                color: row.CRESULT === 'NG' ? 'red' : '',
              }"
              >{{ row.CUNIT }}</span
            >
          </template>
        </vxe-column>
        <vxe-column sortable title="标准值">
          <template #default="{ row }">
            <span
              :style="{
                color: row.CRESULT === 'NG' ? 'red' : '',
              }"
              >{{ row.CSTANDARD_VALUE }}</span
            >
          </template>
        </vxe-column>
        <vxe-column sortable title="标准值下限">
          <template #default="{ row }">
            <span
              :style="{
                color: row.CRESULT === 'NG' ? 'red' : '',
              }"
              >{{ row.CALARM_MIN == -9999 ? "" : row.CALARM_MIN }}</span
            >
          </template>
        </vxe-column>
        <vxe-column sortable title="标准值上限">
          <template #default="{ row }">
            <span
              :style="{
                color: row.CRESULT === 'NG' ? 'red' : '',
              }"
              >{{ row.CALARM_MAX == 9999 ? "" : row.CALARM_MAX }}</span
            >
          </template>
        </vxe-column>
        <vxe-column sortable title="预警值下限">
          <template #default="{ row }">
            <span
              :style="{
                color: row.CRESULT === 'NG' ? 'red' : '',
              }"
              >{{ row.CWARM_MIN == -9999 ? "" : row.CWARM_MIN }}</span
            >
          </template>
        </vxe-column>
        <vxe-column sortable title="预警值上限">
          <template #default="{ row }">
            <span
              :style="{
                color: row.CRESULT === 'NG' ? 'red' : '',
              }"
              >{{ row.CWARM_MAX == 9999 ? "" : row.CWARM_MAX }}</span
            >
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
    </vxe-modal>
  </div>
</template>
<script>
import {
  PostInspectionDetailDatas,
  StatInpectionTastDoRate,
  GetLogDINFO,
  PostDetailDatas,
} from "./Api";
import moment from "moment";
import viewDetails from "@/components/viewDetails/index.vue";
export default {
  name: "PointCheckTaskExecutionStatistics",
  components: {
    viewDetails,
  },
  data() {
    return {
      loading: true, //表格加载中
      tableData: [], //表格数据
      detailData: [],
      modalTable: [],
      detailLoading: false,
      dataValue: "",
      showModal2: false,
      detailDialogVisible: false,
      detailForm: {
        statementType: 1,
        workshop: "",
        shift: null,
        date: "",
        detailTitle: "",
        state: null,
        isProduceconfirm: null,
        isQualityconfirm: null,
        wcNO: "",
      },
    };
  },

  created() {
    this.dataValue = this.getPreviousDay(new Date());
    this.StatInpectionTastDoRate();
  },

  methods: {
    // 处理查看详情
    details(row) {
      GetLogDINFO({ HID: row.InspectionId }).then((res) => {
        if (res.code === 200) {
          this.modalTable = res.data.Datas || [];
          // this.detailsDialogVisible = true;
          this.showModal2 = true;
        } else {
          this.$message.error(res.msg || "获取详情失败");
        }
      });
    },
    showDetail(row, workshopIndex, clickType, value) {
      // 根据点击的数据设置查询条件
      this.detailForm = {
        workshop: row.CWC_NAME,
        shift: workshopIndex,
        date: this.dataValue,
        detailTitle: "",
        state: [5], // 默认全部
        isProduceconfirm: 2, // 默认全部
        isQualityconfirm: 3, // 默认全部
        wcNO: row.CWC_NO,
      };

      // 根据点击类型设置对应参数
      switch (clickType) {
        case "state":
          this.detailForm.state = value;
          this.detailForm.detailTitle =
            value[0] === 1 ? "已点检情况" : "未点检情况";
          break;
        case "produce":
          this.detailForm.isProduceconfirm = value;
          this.detailForm.detailTitle =
            value === 1 ? "生产已确认情况" : "生产未确认情况";
          break;
        case "quality":
          this.detailForm.isQualityconfirm = value;
          switch (value) {
            case 0:
              this.detailForm.detailTitle = "待品质确认情况";
              break;
            case 1:
              this.detailForm.detailTitle = "品质已确认情况";
              break;
            case 2:
              this.detailForm.detailTitle = "品质未确认情况";
              break;
          }
          break;
        default:
          this.detailForm.detailTitle = "点检任务情况";
          this.detailForm.state = value;
          break;
      }

      this.loadDetailData();
    },
    // 加载详情数据
    loadDetailData1(
      classes,
      types,
      row,
      shift,
      detailTitle,
      inspectionType,
      productionType,
      pzType
    ) {
      this.detailForm = {
        workshop: row.CWC_NAME,
        shift: shift, //0:白班，1：晚班
        detailTitle: detailTitle,
      };
      const params = {
        wcNo: row.CWC_NO,
        time: this.dataValue,
        classes: classes, //0：白班，1：晚班
        types: [types], //0：点检数据，1：生产确认，:2：品质确认
        inspectionType: inspectionType, //点检情况---0：全部，1：已点检，2：未点检
        productionType: productionType, //生产情况--- 0：全部，1：已确认，2：未确认
        pzType: pzType //品质情况--- 0：全部，1：需要确认，2：已确认，3：未确认
      };

      this.detailDialogVisible = true;
      this.detailLoading = true;
      PostDetailDatas(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData = res.data.Datas;
        }
        else {
          this.$message.error(res.data.Content);
        }
      }).finally(() => {
        this.detailLoading = false;
      });
    },
    // 加载详情数据
    loadDetailData() {
      const params = {
        statementType: 1,
        time: this.detailForm.date,
        classes: this.detailForm.shift,
        state: this.detailForm.state,
        isProduceconfirm: this.detailForm.isProduceconfirm,
        isQualityconfirm: this.detailForm.isQualityconfirm,
        wcNO: this.detailForm.wcNO,
      };

      this.detailDialogVisible = true;
      this.detailLoading = true;
      PostInspectionDetailDatas(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.detailData = res.data.Datas;
        }
        else {
          this.$message.error(res.data.Content);
        }
      }).finally(() => {
        this.detailLoading = false;
      });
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
        wcNO: "",
      };
    },

    // 处理详情查询
    handleDetailSearch() {
      this.loadDetailData();
    },
    
    dayBefore() {
      this.dataValue = this.getPreviousDay(this.dataValue);
      this.StatInpectionTastDoRate();
    },
    dayAfter() {
      this.dataValue = this.getNextDay(this.dataValue);
      this.StatInpectionTastDoRate();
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
    StatInpectionTastDoRate() {
      if (moment(this.dataValue).isAfter(moment())) {
        this.dataValue = moment().format("YYYY-MM-DD");
        this.$message.error("时间不能大于今天");
        this.loading = false;
        return;
      }
      this.loading = true;
      const params = {
        date: this.dataValue,
      };
      StatInpectionTastDoRate(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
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
    onSubmit() {
      this.loading = true;
      this.StatInpectionTastDoRate();
    },
  },
};
</script>
<style lang="scss" scoped>
.main-container {
  display: flex;
  flex-direction: column;
  height: calc(100vh - 122px);
  padding: 0 10px;
  background: #fff;
  overflow: hidden;

  .table-area {
    flex: 1;
    min-height: 0;
    padding: 0 0 10px 0;
  }

  // 弹窗内容样式
  .detail-container {
    height: 100%;
    display: flex;
    flex-direction: column;
  }
  .detail-form {
    flex-shrink: 0; /* 表单部分不收缩 */
  }
  .table-container {
    flex: 1; /* 表格容器自动填充剩余空间 */
    overflow: hidden; /* 防止内容溢出 */
  }
}
</style>
