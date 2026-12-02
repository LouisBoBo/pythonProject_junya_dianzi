<template>
  <div class="HorizontalLineQuery">
    <vxe-toolbar>
      <template #tools>
        <div style="text-align: right">
          <vxe-form
            :data="formData"
            title-align="right"
            title-colon
            custom-layout
          >
            <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
              <template #default="{ data }">
                <el-date-picker
                  style="width: 280px"
                  size="mini"
                  v-model="dataValue"
                  :clearable="false"
                  type="datetimerange"
                  start-placeholder="开始日期"
                  range-separator="至"
                  end-placeholder="结束日期"
                  value-format="yyyy-MM-dd HH:mm:ss"
                >
                </el-date-picker>
              </template>
            </vxe-form-item>
            <vxe-form-item title="线体" field="PrinterNo" :item-render="{}">
              <template #default="{ data }">
                <el-select
                  v-model="data.PrinterNo"
                  size="mini"
                  clearable
                  filterable
                  placeholder="请选择线体"
                >
                  <el-option
                    v-for="item in machineOptions"
                    :key="item.CDEVICE_ID"
                    :label="item.CDEVICE_NAME"
                    :value="item.CDEVICE_ID"
                  >
                  </el-option>
                </el-select>
              </template>
            </vxe-form-item>

            <!-- <vxe-form-item title="关键字" field="SearchKey" :item-render="{}">
              <template #default="{ data }">
                <vxe-input v-model="data.SearchKey" size='mini' placeholder="请输入工单/型号/pnl码" clearable></vxe-input>
              </template>
            </vxe-form-item> -->
            <vxe-form-item :item-render="{}" style="padding-right: 0">
              <template #default="{ data }">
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
        </div>
      </template>
    </vxe-toolbar>
    <el-tabs @tab-click="tabClick" type="border-card" v-model="group">
      <el-tab-pane label="参数" name="参数">
        <div style="display: flex; height: calc(100vh - 260px)">
          <div style="width: 50%; flex: 1">
            <vxe-table
              ref="xTable"
              border
              align="center"
              @current-change="currentChange"
              show-overflow
              keep-source
              :loading="loading"
              resizable
              :row-config="{ isHover: true, isCurrent: true }"
              :data="tableData"
              height="87%"
            >
              <vxe-column type="seq" title="序号" width="80"></vxe-column>
              <vxe-column
                field="CDATETIME_MODIFIED"
                min-width="150"
                title="日期时间"
              >
              </vxe-column>
              <vxe-column field="CTAG_NAME" min-width="150" title="点位名称">
              </vxe-column>
              <vxe-column
                field="CVALUE"
                min-width="100"
                title="值"
              ></vxe-column>
              <vxe-column field="CVALUE_TYPE" width="150" title="单位">
              </vxe-column>
            </vxe-table>
            <vxe-pager
              style="margin-top: 20px"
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
          </div>
          <div
            style="
              width: calc(50% - 15px);
              margin-left: 15px;
              border: 1px solid #e8eaec;
            "
          >
            <vxe-table
              ref="xTable1"
              border
              align="center"
              show-overflow
              keep-source
              :loading="loading1"
              resizable
              :row-config="{ isHover: true, isCurrent: true }"
              :data="tableData1"
              height="87%"
            >
              <vxe-column type="seq" title="序号" width="80"></vxe-column>
              <vxe-column
                field="CDATETIME_CREATED"
                min-width="100"
                title="采集时间"
              >
              </vxe-column>
              <vxe-column field="CVALUE" min-width="100" title="值">
              </vxe-column>
              <vxe-column
                field="CUNIT"
                min-width="100"
                title="单位"
              ></vxe-column>
            </vxe-table>
            <vxe-pager
              style="margin-top: 20px"
              align="right"
              size="small"
              @page-change="pageChange1"
              :current-page.sync="pageParams1.currentPage"
              :page-size.sync="pageParams1.pageSize"
              :total="pageParams1.totalResult"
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
          </div>
        </div>
      </el-tab-pane>
      <el-tab-pane label="设定" name="设定">
        <div style="display: flex; height: calc(100vh - 260px)">
          <div style="width: 50%; flex: 1">
            <vxe-table
              ref="xTable"
              border
              align="center"
              @current-change="currentChange"
              show-overflow
              keep-source
              :loading="loading"
              resizable
              :row-config="{ isHover: true, isCurrent: true }"
              :data="tableData"
              height="87%"
            >
              <vxe-column type="seq" title="序号" width="80"></vxe-column>
              <vxe-column
                field="CDATETIME_MODIFIED"
                min-width="150"
                title="日期时间"
              >
              </vxe-column>
              <vxe-column field="CTAG_NAME" min-width="150" title="点位名称">
              </vxe-column>
              <vxe-column
                field="CVALUE"
                min-width="100"
                title="值"
              ></vxe-column>
              <vxe-column field="CVALUE_TYPE" width="150" title="单位">
              </vxe-column>
            </vxe-table>
            <vxe-pager
              style="margin-top: 20px"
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
          </div>
          <div
            style="
              width: calc(50% - 15px);
              margin-left: 15px;
              border: 1px solid #e8eaec;
            "
          >
            <vxe-table
              ref="xTable1"
              border
              align="center"
              show-overflow
              keep-source
              :loading="loading1"
              resizable
              :row-config="{ isHover: true, isCurrent: true }"
              :data="tableData1"
              height="87%"
            >
              <vxe-column type="seq" title="序号" width="80"></vxe-column>
              <vxe-column
                field="CDATETIME_CREATED"
                min-width="100"
                title="采集时间"
              >
              </vxe-column>
              <vxe-column field="CVALUE" min-width="100" title="值">
              </vxe-column>
              <vxe-column
                field="CUNIT"
                min-width="100"
                title="单位"
              ></vxe-column>
            </vxe-table>
            <vxe-pager
              style="margin-top: 20px"
              align="right"
              size="small"
              @page-change="pageChange1"
              :current-page.sync="pageParams1.currentPage"
              :page-size.sync="pageParams1.pageSize"
              :total="pageParams1.totalResult"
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
          </div>
        </div>
      </el-tab-pane>
      <el-tab-pane label="报警" name="报警">
        <div
          style="
            display: flex;
            height: calc(100vh - 260px);
            border: 1px solid #e8eaec;
          "
        >
          <div style="width: 50%; flex: 1">
            <vxe-table
              ref="xTable"
              border
              align="center"
              @current-change="currentChange"
              show-overflow
              keep-source
              :loading="loading"
              resizable
              :row-config="{ isHover: true, isCurrent: true }"
              :data="tableData"
              height="87%"
            >
              <vxe-column type="seq" title="序号" width="80"></vxe-column>
              <vxe-column
                field="CDATETIME_MODIFIED"
                min-width="150"
                title="日期时间"
              >
              </vxe-column>
              <vxe-column field="CTAG_NAME" min-width="150" title="点位名称">
              </vxe-column>
              <vxe-column field="CVALUE" min-width="100" title="值">
                <template #default="{ row }">
                  <span>{{ row.CVALUE == "1" ? "报警中" : "未报警" }}</span>
                </template>
              </vxe-column>
              <vxe-column field="CVALUE_TYPE" width="150" title="单位">
              </vxe-column>
            </vxe-table>
            <vxe-pager
              style="margin-top: 20px"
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
          </div>
          <div
            style="
              width: calc(50% - 15px);
              margin-left: 15px;
              border: 1px solid #e8eaec;
            "
          >
            <vxe-table
              ref="xTable1"
              border
              align="center"
              show-overflow
              keep-source
              :loading="loading1"
              resizable
              :row-config="{ isHover: true, isCurrent: true }"
              :data="tableData1"
              height="87%"
            >
              <vxe-column type="seq" title="序号" width="80"></vxe-column>
              <vxe-column
                field="CDATETIME_CREATED"
                min-width="100"
                title="采集时间"
              >
              </vxe-column>
              <vxe-column field="CVALUE" min-width="100" title="值">
              </vxe-column>
              <vxe-column
                field="CUNIT"
                min-width="100"
                title="单位"
              ></vxe-column>
            </vxe-table>
            <vxe-pager
              style="margin-top: 20px"
              align="right"
              size="small"
              @page-change="pageChange1"
              :current-page.sync="pageParams1.currentPage"
              :page-size.sync="pageParams1.pageSize"
              :total="pageParams1.totalResult"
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
          </div>
        </div>
      </el-tab-pane>
    </el-tabs>
  </div>
</template>
<script>
import { GetListById, GetListByDataSetId, GetListByDataSet } from "./Api";
import moment from "moment";
export default {
  name: "HorizontalLineQuery",
  components: {},
  data() {
    return {
      condition: "",
      group: "参数",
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
      formData: {
        PrinterNo: "", //打码机编号
      },

      machineOptions: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      rowObj: {},
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      // this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [
      moment().subtract(1, "days").format("YYYY-MM-DD HH:mm:ss"),
      this.getTime(new Date()),
    ];
    this.GetListById();
    this.GetListByDataSetId();
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
    GetListByDataSet(row) {
      const params = {
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        tagId: row.CTAG_ID,
        pageIndex: this.pageParams1.currentPage,
        pageSize: this.pageParams1.pageSize,
      };

      this.loading1 = true;
      GetListByDataSet(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.pageParams1.totalResult = res.data.TotalRows;
          this.tableData1 = res.data.Datas; //表格数据
        } else {
          this.$message.error(res.msg || res.data.Content);
        }
        this.loading1 = false;
      });
    },
    exportAllDataEvent() {
      const params = {
        deviceid: this.formData.PrinterNo || 0,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: 1,
        pageSize: this.pageParams.totalResult,
      };
      GetListByDataSetId(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.CodeList.length) {
            this.$refs.xTable.exportData({
              filename: "读码报表",
              type: "xlsx",
              isHeader: true,
              isFooter: true,
              data: res.data.Datas.CodeList,
              columnFilterMethod: (row) => {
                if (row.$columnIndex == 0) {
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
    cancel() {
      this.tableData1 = [];
      this.particularsData = {};
      this.showEdit = false;
    },
    GetListById() {
      GetListById().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.machineOptions = res.data.Datas;
        } else {
          this.$message.error(res.msg || res.data.Content);
        }
      });
    },

    pageChange() {
      this.GetListByDataSetId();
    },
    pageChange1() {
      this.GetListByDataSet(this.rowObj);
    },
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = date;
      // 注意js里面的getMonth是从0开始的
      let Y = dateString.getFullYear();
      let M =
        dateString.getMonth() + 1 < 10
          ? "0" + (dateString.getMonth() + 1)
          : dateString.getMonth() + 1;
      let D =
        dateString.getDate() < 10
          ? "0" + dateString.getDate()
          : dateString.getDate();
      let H =
        dateString.getHours() < 10
          ? "0" + dateString.getHours()
          : dateString.getHours();
      let Min =
        dateString.getMinutes() < 10
          ? "0" + dateString.getMinutes()
          : dateString.getMinutes();
      let S =
        dateString.getSeconds() < 10
          ? "0" + dateString.getSeconds()
          : dateString.getSeconds();
      let FormattedDateTime =
        Y + "-" + M + "-" + D + " " + H + ":" + Min + ":" + S;
      return FormattedDateTime;
    },
    tabClick() {
      this.GetListByDataSetId();
    },
    GetListByDataSetId() {
      const params = {
        deviceid: this.formData.PrinterNo || 0,
        group: this.group,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      (this.pageParams1 = {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }),
        (this.tableData1 = []);
      this.tableData = [];
      GetListByDataSetId(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if (res.data.Datas.length) {
            this.rowObj = res.data.Datas[0];
            this.GetListByDataSet(res.data.Datas[0]);
          }
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    currentChange(row) {
      this.rowObj = row.row;
      (this.pageParams1 = {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }),
        this.GetListByDataSet(row.row);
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
      this.GetListByDataSetId();
    },
    //重置
    reset() {
      this.loading = true;
      this.GetListByDataSetId();
    },
  },
};
</script>
<style lang="scss" scoped>
.HorizontalLineQuery {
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

  .vxe-toolbar {
    padding: 0;
  }

  padding: 5px 10px 10px 10px;
  background: #fff;

  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 330px);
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
