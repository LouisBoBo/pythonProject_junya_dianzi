<template>
  <div class="CheckEquipmentStatistics">
    <div style="display: flex">
      <!-- 左侧车间列表 -->
      <div style="width: 33%; padding-right: 10px">
        <vxe-table
          ref="wcTable"
          :key="'wc-' + wcTableKey"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          :data="wcTableData"
        >
          <vxe-column type="seq" title="序号" width="60" resizable></vxe-column>
          <vxe-column
            field="WcNo"
            title="车间编号"
            min-width="100"
            resizable
          ></vxe-column>
          <vxe-column
            field="WcName"
            title="车间名称"
            min-width="120"
            resizable
          ></vxe-column>
          <vxe-column field="EqmCount" title="设备数" min-width="80" resizable>
            <template #default="{ row }">
              <el-button
                type="text"
                size="mini"
                @click="handleEqmCountClick(row)"
                >{{ row.EqmCount }}</el-button
              >
            </template>
          </vxe-column>
          <vxe-column
            field="TemCount"
            title="配置模板"
            min-width="80"
            resizable
          >
            <template #default="{ row }">
              <el-button
                type="text"
                size="mini"
                @click="handleTemCountClick(row)"
                >{{ row.TemCount }}</el-button
              >
            </template>
          </vxe-column>
        </vxe-table>
      </div>
      <!-- 中间列表 -->
      <div style="width: 33%; padding-right: 10px">
        <vxe-table
          ref="middleTable"
          :key="'middle-' + middleTableKey"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading1"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          :data="middleTableData"
        >
          <vxe-column type="seq" title="序号" width="60" resizable></vxe-column>
          <template v-if="showEquipment">
            <vxe-column
              field="EqmNo"
              title="设备编号"
              min-width="120"
              resizable
            ></vxe-column>
            <vxe-column
              field="EqmName"
              title="设备名称"
              min-width="150"
              resizable
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  size="mini"
                  @click="handleEqmNameClick(row)"
                  >{{ row.EqmName }}</el-button
                >
                <el-button type="text" size="mini" @click="StartDevice(row)"
                  >开线</el-button
                >
              </template>
            </vxe-column>
          </template>
          <template v-else>
            <vxe-column
              field="TemNo"
              title="模板编号"
              min-width="120"
              resizable
            ></vxe-column>
            <vxe-column
              title="模板名称"
              field="TemName"
              min-width="250"
              resizable
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  size="mini"
                  @click="handleTemNameClick(row)"
                  >{{ row.TemName }}</el-button
                >
              </template>
            </vxe-column>
          </template>
        </vxe-table>
      </div>
      <!-- 右侧列表 -->
      <div style="width: 33%">
        <vxe-table
          ref="rightTable"
          :key="'right-' + rightTableKey"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading2"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          :data="rightTableData"
        >
          <vxe-column type="seq" title="序号" width="60" resizable></vxe-column>
          <template v-if="showEquipment">
            <vxe-column field="TemNo" :visible="false"></vxe-column>
            <vxe-column
              field="TemVersion"
              title="文控编号"
              min-width="120"
              resizable
            ></vxe-column>
            <vxe-column
              field="TemName"
              title="模板名称"
              min-width="250"
              resizable
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  size="mini"
                  @click="handleRightTemNameClick(row)"
                  >{{ row.TemName }}</el-button
                >
              </template>
            </vxe-column>
          </template>
          <template v-else>
            <vxe-column field="TemNo" :visible="false"></vxe-column>
            <vxe-column
              field="EqmNo"
              title="设备编号"
              min-width="120"
              resizable
            ></vxe-column>
            <vxe-column
              field="EqmName"
              title="设备名称"
              min-width="150"
              resizable
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  size="mini"
                  @click="handleRightEqmNameClick(row)"
                  >{{ row.EqmName }}</el-button
                >
              </template>
            </vxe-column>
          </template>
        </vxe-table>
      </div>
    </div>

    <!-- 添加弹窗 -->
    <vxe-modal
      v-model="dialogVisible"
      maskClosable
      :title="dialogTitle"
      width="90%"
      height="90%"
    >
      <EquipCheckDetails
        :dialogTableData="dialogTableData"
        :currentEqmInfo="currentEqmInfo"
        :pageInfo="pageInfo"
      ></EquipCheckDetails>
    </vxe-modal>
  </div>
</template>

<script>
import {
  GetWcToEqmToTem,
  GetEqmByWcNo,
  GetTemByWcNo,
  GetLogIpqc,
  GetLogDINFO,
  PostInspectionDatas,
  StartDevice,
} from "./Api";
import moment from "moment";
import EquipCheckDetails from "../../components/EquipCheckDetails/EquipCheckDetails.vue";
import { getLocalStorageStore } from "@/util/setStore";
export default {
  name: "CheckEquipmentStatistics",
  components: { EquipCheckDetails },
  data() {
    return {
      loading: false,
      loading1: false,
      loading2: false,
      wcTableData: [], // 车间列表数据
      middleTableData: [], // 中间表格数据
      rightTableData: [], // 右侧表格数据
      showEquipment: true, // true显示设备列表，false显示模板列表
      currentWcNo: "", // 当前选中的车间编号
      currentEqmNo: "", // 当前选中的设备编号
      currentTemNo: "", // 当前选中的模板编号
      isInitialized: false, // 添加初始化标志
      wcTableKey: 0, // 车间表格key
      middleTableKey: 0, // 中间表格key
      rightTableKey: 0, // 右侧表格key
      dataValue: [
        moment().subtract(7, "days").format("YYYY-MM-DD"),
        moment().format("YYYY-MM-DD"),
      ],
      dialogVisible: false,
      dialogTitle: "",
      dialogLoading: false,
      dialogTableData: [],
      total: 0,
      pageInfo: {
        WCName: "",
        Parent_Wc_No: "",
        taskStatus: 0,
        StartTime: "",
        EndTime: "",
        PageIndex: 1,
        pageSize: 10,
        ProcessName: "",
        result: "",
        Condition: "",
      },
      // 添加弹窗查询表单数据
      dialogSearchForm: {
        dateRange: null,
      },
      // 添加当前设备信息
      currentEqmInfo: {
        EqmNo: "",
        EqmName: "",
        TemNo: "",
        TemName: "",
        type: true, //表示车间关联设备页面
      },
      // 添加日期选择器配置
      pickerOptions: {
        shortcuts: [
          {
            text: "最近一周",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            },
          },
          {
            text: "最近一个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setMonth(start.getMonth() - 1);
              picker.$emit("pick", [start, end]);
            },
          },
        ],
      },
      detailsDialogVisible: false,
      detailsDialogTitle: "点检详情",
      modalTable: [],
      showImgeModal: false,
      imageValue: [], // 修改变量名并初始化
    };
  },
  created() {},
  mounted() {
    // 等待 DOM 渲染完成后加载数据
    this.$nextTick(() => {
      this.initData();
    });
  },

  watch: {
    // 修改中间表格数据变化的监听逻辑
    middleTableData: {
      handler(newVal, oldVal) {
        if (newVal && newVal.length > 0) {
          this.$nextTick(() => {
            this.middleTableKey++;
            // 自动点击第一条数据
            const firstRow = newVal[0];
            if (firstRow) {
              if (this.showEquipment) {
                this.handleEqmNameClick(firstRow);
              } else {
                this.handleTemNameClick(firstRow);
              }
              // 设置第一行为选中状态
              this.$refs.middleTable.setCurrentRow(firstRow);
            }
          });
        }
      },
      deep: true,
    },

    // 监听右侧表格数据变化
    rightTableData: {
      handler(newVal) {
        if (newVal && newVal.length > 0) {
          this.$nextTick(() => {
            this.rightTableKey++;
          });
        }
      },
      deep: true,
    },
  },

  methods: {
    // 设备开线
    StartDevice(row) {
      let data = {
        CDEVICE_NO: row.EqmNo, //设备编号，必填
      };
      //   console.log(data);
      //   return;
      StartDevice(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("开线成功");
          //   this.tableData = res.data.Datas;
          //   this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.msg || res.data.Content);
        }
        this.loading = false;
      });
    },
    // 初始化数据时只更新车间表格
    async initData() {
      if (this.loading) return;

      this.loading = true;
      this.middleTableData = [];
      this.rightTableData = [];

      try {
        const res = await GetWcToEqmToTem();
        if (res.code === 200) {
          this.wcTableData = res.data.Datas.map((item) => ({
            WcNo: item.WcNo,
            WcName: item.WcName,
            EqmCount: item.EqmQty,
            TemCount: item.TemQty,
          }));
          this.isInitialized = true;
          this.wcTableKey++;

          // 如果有数据，自动点击第一条数据的设备数
          if (this.wcTableData.length > 0) {
            this.$nextTick(() => {
              const firstRow = this.wcTableData[0];
              // 默认点击设备数
              this.handleEqmCountClick(firstRow);
              // 设置第一行为选中状态
              this.$refs.wcTable.setCurrentRow(firstRow);
            });
          }
        }
      } catch (error) {
        console.error("初始化数据失败:", error);
        this.wcTableData = [];
      } finally {
        this.loading = false;
      }
    },

    // 处理车间表格单元格点击
    handleWcCellClick() {
      // 删除此方法
    },

    handleMiddleTableClick() {
      // 删除此方法
    },

    // 点击设备数
    async handleEqmCountClick(row) {
      if (this.loading1) return;

      this.currentWcNo = row.WcNo;
      this.showEquipment = true;
      this.middleTableData = []; // 清空中间表格数据
      this.rightTableData = []; // 清空右侧表格数据
      await this.getEquipmentList(row.WcNo);
    },

    // 点击配置模板数
    async handleTemCountClick(row) {
      if (this.loading2) return;

      this.currentWcNo = row.WcNo;
      this.showEquipment = false;
      this.middleTableData = []; // 清空中间表格数据
      this.rightTableData = []; // 清空右侧表格数据
      await this.getTemplateList(row.WcNo);
    },

    // 点击设备名称
    async handleEqmNameClick(row) {
      if (this.showEquipment) {
        this.currentEqmNo = row.EqmNo;
        // 修改为调用接口获取模板数据
        await this.getTemplateList(this.currentWcNo, row.EqmNo);
      }
    },

    // 点击模板名称
    async handleTemNameClick(row) {
      if (!this.showEquipment) {
        this.currentTemNo = row.TemNo;
        // 修改为调用接口获取设备数据，传入正确的参数
        await this.getEquipmentList(this.currentWcNo, row.TemNo);
      }
    },

    // 获取设备列表
    async getEquipmentList(wcNo, temNo = "") {
      this.loading2 = true;
      try {
        const res = await GetEqmByWcNo({ WcNo: wcNo, TemNo: temNo });
        if (res.code === 200) {
          const data = res.data.Datas || [];

          if (temNo) {
            // 如果是通过模板查询设备，只更新右侧列表
            this.rightTableData = data.map((item) => ({
              TemNo: item.TemNo,
              EqmNo: item.EqmNo,
              EqmName: item.EqmName,
            }));
          } else {
            // 如果查询车间的所有设备，更新中间列表
            const equipmentMap = new Map();
            data.forEach((item) => {
              const key = item.EqmNo;
              if (!equipmentMap.has(key)) {
                equipmentMap.set(key, {
                  WcNo: item.WcNo,
                  EqmNo: item.EqmNo,
                  EqmName: item.EqmName,
                });
              }
            });

            const processedData = Array.from(equipmentMap.values());
            this.middleTableData = processedData;
          }
        }
      } catch (error) {
        console.error("获取设备列表失败:", error);
        if (temNo) {
          this.rightTableData = [];
        } else {
          this.middleTableData = [];
        }
      } finally {
        this.loading2 = false;
      }
    },

    // 获取模板列表
    async getTemplateList(wcNo, eqmNo = "") {
      this.loading2 = true;
      try {
        const res = await GetTemByWcNo({ WcNo: wcNo, EqmNo: eqmNo });
        if (res.code === 200) {
          const data = res.data.Datas || [];
          if (eqmNo) {
            // 如果是通过设备查询模板，只更新右侧列表
            this.rightTableData = data.map((item) => ({
              TemNo: item.TemNo,
              TemVersion: item.TemVersion,
              TemName: item.TemName,
            }));
          } else {
            // 如果是查询车间的所有模板，更新中间列表
            const templateMap = new Map();
            data.forEach((item) => {
              const key = item.TemNo;
              if (!templateMap.has(key)) {
                templateMap.set(key, {
                  WcNo: item.WcNo,
                  TemNo: item.TemNo,
                  TemName: item.TemName,
                });
              }
            });

            const processedData = Array.from(templateMap.values());
            this.middleTableData = processedData;
          }
        }
      } catch (error) {
        console.error("获取模板列表失败:", error);
        if (eqmNo) {
          this.rightTableData = [];
        } else {
          this.middleTableData = [];
        }
      } finally {
        this.loading2 = false;
      }
    },

    // 处理右侧模板名称点击
    async handleRightTemNameClick(row) {
      this.dialogTitle = `模板详情 - ${row.TemName}`;
      this.currentEqmInfo = {
        EqmNo: this.currentEqmNo,
        EqmName:
          this.middleTableData.find((item) => item.EqmNo === this.currentEqmNo)
            ?.EqmName || "",
        TemNo: row.TemNo,
        TemName: row.TemName,
        type: true,
      };
      // console.log('row:',row)
      // 设置默认时间范围为最近一周
      const end = new Date();
      const start = new Date();
      start.setDate(start.getDate() - 7);
      this.dialogSearchForm.dateRange = [start, end];

      // 更新查询参数
      this.pageInfo = {
        ...this.pageInfo,
        WCName: this.currentEqmNo, // 设置设备编号
        Parent_Wc_No: this.currentWcNo, // 设置车间编号
        ProcessName: row.TemName, // 设置模板名称
        StartTime: this.formatDate(start, "start"),
        EndTime: this.formatDate(end, "end"),
        PageIndex: 1,
      };

      this.dialogVisible = true;
      await this.loadDialogData();
    },

    // 处理右侧设备名称点击
    async handleRightEqmNameClick(row) {
      this.dialogTitle = `设备详情 - ${row.EqmName}`;
      this.currentEqmInfo = {
        EqmNo: row.EqmNo,
        EqmName: row.EqmName,
        TemNo: row.TemNo,
        TemName:
          this.middleTableData.find((item) => item.TemNo === this.currentTemNo)
            ?.TemName || "",
        type: true,
      };
      // console.log('currentEqmInfo:',this.currentEqmInfo)
      // 设置默认时间范围为最近一周
      const end = new Date();
      const start = new Date();
      start.setDate(start.getDate() - 7);
      this.dialogSearchForm.dateRange = [start, end];

      this.pageInfo = {
        ...this.pageInfo,
        WCName: this.currentWcNo,
        ProcessName: row.EqmName,
        StartTime: this.formatDate(start, "start"),
        EndTime: this.formatDate(end, "end"),
      };

      this.dialogVisible = true;
      await this.loadDialogData();
    },

    // 处理日期范围变化
    handleDateRangeChange(dates) {
      if (dates && dates.length === 2) {
        this.pageInfo.StartTime = this.formatDate(dates[0], "start");
        this.pageInfo.EndTime = this.formatDate(dates[1], "end");
      }
    },

    // 处理弹窗查询
    async handleDialogSearch() {
      if (
        !this.dialogSearchForm.dateRange ||
        this.dialogSearchForm.dateRange.length !== 2
      ) {
        this.$message.warning("请选择时间范围");
        return;
      }

      const [start, end] = this.dialogSearchForm.dateRange;
      this.pageInfo.StartTime = start;
      this.pageInfo.EndTime = end;
      this.pageInfo.PageIndex = 1;
      await this.loadDialogData();
    },

    // 加载弹窗数据
    async loadDialogData() {
      try {
        const params = {
          EqmNo: this.currentEqmInfo.EqmNo, // 设备编码(工作中心编码)
          TemNo: this.currentEqmInfo.TemNo, // 点检模板编码
          startTime: this.dataValue[0] || "", //查询开始时间
          EndTime: this.dataValue[1] || "", //查询结束时间
        };
        const res = await PostInspectionDatas(params);
        if (res.code === 200) {
          this.dialogTableData = res.data.Datas || [];
          this.total = res.data.Total || 0;
        }
      } catch (error) {
        console.error("获取日志数据失败:", error);
        this.$message.error("获取数据失败");
      } finally {
        this.dialogLoading = false;
      }
    },

    // 处理分页变化
    async handlePageChange({ currentPage, pageSize }) {
      this.pageInfo.PageIndex = currentPage;
      this.pageInfo.pageSize = pageSize;
      await this.loadDialogData();
    },

    // 处理弹窗关闭
    handleDialogClose() {
      this.dialogVisible = false;
      this.dialogTableData = [];
      this.total = 0;
    },

    // 格式化日期
    formatDate(date, type) {
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, "0");
      const day = String(date.getDate()).padStart(2, "0");
      return type === "start"
        ? `${year}-${month}-${day} 08:00:00`
        : `${year}-${month}-${day} 20:00:00`;
    },

    // 获取状态文本
    getStatusText(status) {
      const statusMap = {
        0: "待处理",
        1: "已处理",
        2: "处理中",
        // 根据实际状态码添加更多映射
      };
      return statusMap[status] || "未知状态";
    },

    getStatusType(status) {
      const statusMap = {
        0: "warning", // 待执行
        1: "success", // 已完成
        2: "primary", // 执行中
      };
      return statusMap[status] || "info";
    },

    // 处理查看详情
    async details(row) {
      try {
        const res = await GetLogDINFO({ HID: row.InspectionId });
        if (res.code === 200) {
          this.modalTable = res.data.Datas || [];
          this.detailsDialogVisible = true;
        } else {
          this.$message.error(res.msg || "获取详情失败");
        }
      } catch (error) {
        console.error("获取详情失败:", error);
        this.$message.error("获取详情失败");
      }
    },

    getTime(time) {
      if (!time) return "";
      return time.substring(0, 19);
    },

    // 行样式判断
    rowClassName(row, index) {
      if (
        row.row.Minute == "1" &&
        (row.row.CTASK_STATUS_ZH == "待执行" ||
          row.row.CTASK_STATUS_ZH == "未执行")
      ) {
        console.log("red-row", row, index);
        return "red-row";
      }
    },

    // 修改图片预览方法
    getImage(row) {
      this.showImgeModal = true;
      this.imageValue = row.FileLists.map((item) => {
        return item.CFILE_BASE64;
      });
    },
  },
};
</script>
<style lang="scss" scoped>
.CheckEquipmentStatistics {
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

  padding: 0 10px 10px 10px;
  background: #fff;

  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 290px);
    overflow-y: auto;
  }

  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 1.5;
  }

  .vxe-body--column {
    cursor: pointer;
    font-size: 12px;
  }

  .dialogContent {
    height: 100%;
    display: flex;
    flex-direction: column;
    background-color: #f5f7fa;

    .dialog-header {
      background-color: #fff;
      margin-bottom: 16px;
      border-radius: 4px;
      box-shadow: 0 1px 4px rgba(0, 0, 0, 0.1);
      flex-shrink: 0; // 防止头部被压缩

      .search-form {
        padding: 16px;
        border-bottom: 1px solid #ebeef5;

        .el-form-item {
          margin-bottom: 0;
          margin-right: 16px;
        }
      }

      .info-card {
        margin: 0 16px;
        padding: 12px 0;
        border-top: 1px solid #ebeef5;

        .device-info {
          display: flex;
          align-items: center;
          background-color: #f8fafc;
          padding: 16px 24px;
          border-radius: 6px;
          border: 1px solid #e2e8f0;

          .info-item {
            display: flex;
            align-items: center;
            flex: 1 1 33.33%; // 平均分配空间
            min-width: 0; // 防止文本溢出
            padding: 0 8px; // 添加内部间距

            .label {
              color: #333; // 更深的颜色
              font-size: 14px;
              font-weight: 500; // 加粗标签文字
              margin-right: 8px;
              white-space: nowrap;
            }

            .value {
              color: #000; // 更黑的颜色
              font-size: 14px;
              font-weight: 600; // 加粗值的文字
              overflow: hidden;
              text-overflow: ellipsis;
              white-space: nowrap;
              line-height: 1.5;
            }
          }

          .divider {
            width: 1px;
            height: 16px;
            background-color: #d1d5db; // 稍微深一点的分隔线颜色
            margin: 0 24px;
            flex: 0 0 auto; // 防止分隔线被压缩
          }
        }
      }
    }

    .table-container {
      flex-shrink: 0; // 防止表格容器被压缩
      background-color: #fff;
      border-radius: 4px;
      padding: 16px;
      margin-bottom: 16px;
      box-shadow: 0 1px 4px rgba(0, 0, 0, 0.1);

      :deep(.vxe-table) {
        // 设置表格容器高度
        .vxe-table--main-wrapper {
          height: 550px !important;
        }

        // 固定表头
        .vxe-table--header-wrapper {
          position: sticky;
          top: 0;
          z-index: 1;
        }

        // 设置表格体的高度和滚动
        .vxe-table--body-wrapper {
          height: calc(550px - 40px) !important; // 减去表头高度
          overflow-y: auto;
        }
      }
    }

    .pager-container {
      background-color: #fff;
      border-radius: 4px;
      padding: 12px 16px;
      display: flex;
      justify-content: flex-end;
      box-shadow: 0 1px 4px rgba(0, 0, 0, 0.1);
      flex-shrink: 0; // 防止分页被压缩
    }
  }

  .clickable-cell {
    color: #409eff;
    cursor: pointer;
    display: inline-block;

    &:hover {
      text-decoration: underline;
      opacity: 0.8;
    }
  }

  // 添加加载状态的样式
  :deep(.vxe-table--loading) {
    background-color: rgba(255, 255, 255, 0.9);
  }

  // 添加弹窗样式
  :deep(.vxe-modal--wrapper) {
    .vxe-modal--box {
      border-radius: 8px;
      overflow: hidden;

      .vxe-modal--header {
        background-color: #fff;
        padding: 16px 20px;
        border-bottom: 1px solid #ebeef5;

        .vxe-modal--title {
          font-size: 16px;
          font-weight: 500;
          color: #303133;
        }
      }

      .vxe-modal--body {
        padding: 16px;
        background-color: #f5f7fa;
        height: calc(800px - 52px) !important; // 减去头部高度
        overflow-y: hidden; // 防止出现双滚动条
      }
    }
  }

  // 修改表格单元格样式
  :deep(.vxe-table) {
    .vxe-body--column {
      .vxe-cell {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
    }

    // 为可点击的单元格添加特殊样式
    .clickable-cell {
      color: #409eff;
      cursor: pointer;
      display: block; // 改为 block 以充满整个单元格
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;

      &:hover {
        text-decoration: underline;
        opacity: 0.8;
      }
    }
  }

  // 弹窗表格样式
  .dialog-content {
    .table-container {
      :deep(.vxe-table) {
        .vxe-body--column {
          .vxe-cell {
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            max-width: 100%;
          }
        }
      }
    }
  }
}

:deep(.el-date-editor.el-input) {
  width: 360px;

  .el-range__icon {
    color: #909399;
  }

  .el-range-separator {
    padding: 0 8px;
    color: #909399;
  }

  .el-range-input {
    color: #606266;

    &::placeholder {
      color: #c0c4cc;
    }
  }
}

:deep(.vxe-modal--wrapper) {
  .vxe-modal--box {
    border-radius: 6px;
    box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);

    .vxe-modal--header {
      background-color: #fff;
      padding: 16px 20px;
      border-bottom: 1px solid #ebeef5;

      .vxe-modal--title {
        font-size: 16px;
        font-weight: 500;
        color: #303133;
      }
    }

    .vxe-modal--body {
      padding: 0;
      background-color: #f5f7fa;
    }
  }
}

.modal-container {
  height: 100%;
  display: flex;
  flex-direction: column;
  background-color: #f6f8fa;

  .modal-header {
    padding: 16px 20px;
    background: #fff;
    border-radius: 8px;
    box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
    margin-bottom: 16px;

    .search-form {
      margin-bottom: 16px;
      display: flex;
      justify-content: flex-end;

      .el-form-item {
        margin-bottom: 0;
        margin-right: 16px;

        &:last-child {
          margin-right: 0;
        }
      }

      :deep(.el-form-item__label) {
        color: #606266;
        font-weight: normal;
      }
    }

    .info-card {
      width: 100%;

      .info-row {
        display: flex;
        justify-content: space-between;
        background: #f8fafc;
        padding: 16px 24px;
        border-radius: 6px;
        border: 1px solid #e5e7eb;

        .info-item {
          flex: 1;
          display: flex;
          align-items: center;
          padding: 0 16px;

          &:not(:last-child) {
            border-right: 1px solid #e5e7eb;
          }

          .label {
            color: #4b5563;
            font-size: 14px;
            font-weight: 500;
            margin-right: 12px;
            white-space: nowrap;
          }

          .value {
            color: #111827;
            font-size: 14px;
            font-weight: 600;
            flex: 1;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
          }
        }
      }
    }
  }

  .modal-body {
    flex: 1;
    background: #fff;
    border-radius: 8px;
    padding: 16px;
    box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
    margin-bottom: 16px;
    min-height: 0;
    display: flex;
    flex-direction: column;

    :deep(.vxe-table) {
      flex: 1;

      .el-tag {
        border-radius: 4px;
      }
    }
  }

  .modal-footer {
    padding: 12px 16px;
    background: #fff;
    border-radius: 8px;
    box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
    display: flex;
    justify-content: flex-end;
  }
}

// 日期选择器样式
:deep(.el-date-editor) {
  width: 360px;
}
:deep(.red-row) {
  color: red !important;
  background-color: #ffebeb !important;
}

.details-modal-container {
  padding: 16px;

  :deep(.vxe-table) {
    .vxe-body--row {
      .vxe-cell {
        display: flex;
        align-items: center;
        justify-content: center;
      }
    }
  }
}

.image-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
  padding: 16px;

  .el-image {
    border-radius: 4px;
    box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
  }
}
</style>
