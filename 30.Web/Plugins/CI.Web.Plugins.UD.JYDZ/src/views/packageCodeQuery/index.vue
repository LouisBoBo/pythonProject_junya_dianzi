<!-- 包装条码查询 -->
<template lang="">
  <div class="packageCodeQuery">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display: flex; width: 100%">
          <div class="headerItem">
            <span style="width: 40%">流程卡号：</span>
            <el-input
              placeholder="输入流程卡号搜索"
              size="mini"
              v-model="orderNo"
              @keyup.enter.native="queryButton"
            ></el-input>
          </div>
          <div class="headerItem">
            <span style="width: 40%">产品型号：</span>
            <el-input
              placeholder="输入产品型号搜索"
              size="mini"
              v-model="itemNo"
              @keyup.enter.native="queryButton"
            ></el-input>
          </div>
          <div class="headerItem">
            <span style="width: 17%">时间：</span>
            <el-date-picker
              style="width: 70%"
              size="mini"
              v-model="dataValue[0]"
              value-format="yyyy-MM-dd"
              type="date"
              align="center"
              @change="GetAllDatas"
            >
            </el-date-picker>
          </div>
          <div class="headerItem">
            <span style="width: 17%; margin-right: 6px; margin-left: -30px"
              >——</span
            >
            <el-date-picker
              style="width: 84%"
              size="mini"
              v-model="dataValue[1]"
              value-format="yyyy-MM-dd"
              type="date"
              @change="GetAllDatas"
              align="center"
            >
            </el-date-picker>
          </div>
        </div>
      </template>
      <template #tools>
        <div style="margin-right: 5px; display: flex; align-items: center">
          <vxe-button
            size="mini"
            status="primary"
            content="查询"
            icon="el-icon-search"
            @click="queryButton"
          ></vxe-button>
          <vxe-button
            status="info"
            content="重置"
            @click="reset"
            size="mini"
            icon="el-icon-refresh-right"
          ></vxe-button>
          <vxe-button
            size="mini"
            icon="el-icon-upload"
            @click="exportAllDataEvent"
            >导出</vxe-button
          >
        </div>
      </template>
    </vxe-toolbar>
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display: flex; width: 100%">
          <div class="headerItem">
            <span style="width: 40%">客户编号：</span>
            <el-input
              @keyup.enter.native="queryButton"
              placeholder="输入客户编号搜索"
              size="mini"
              v-model="customerCode"
            ></el-input>
          </div>
          <div class="headerItem">
            <span style="width: 40%">客户料号：</span>
            <el-input
              @keyup.enter.native="queryButton"
              placeholder="输入客户料号搜索"
              size="mini"
              v-model="customerItemNo"
            ></el-input>
          </div>
          <div class="headerItem">
            <span style="width: 25%">周期：</span>
            <el-input
              @keyup.enter.native="queryButton"
              placeholder="输入周期搜索"
              size="mini"
              v-model="cycle"
            ></el-input>
          </div>
          <div class="headerItem">
            <span style="width: 25%">条码：</span>
            <el-input
              @keyup.enter.native="queryButton"
              placeholder="输入条码搜索"
              size="mini"
              v-model="barcode"
            ></el-input>
          </div>
          <div class="headerItem">
            <span style="width: 25%">内外箱：</span>
            <el-select v-model="level" size="mini" style="width: 30%">
              <el-option label="全部" value="0"></el-option>
              <el-option label="内箱" value="1"></el-option>
              <el-option label="外箱" value="2"></el-option>
            </el-select>
          </div>
        </div>
      </template>
    </vxe-toolbar>
    <!-- 表单 -->
    <vxe-table
      border
      ref="xTable1"
      :export-config="{}"
      :data="tableData"
      :loading="loading"
      resizable
      show-footer
      :footer-method="footerMethod"
      :row-config="{ isHover: true, isCurrent: true }"
      :edit-config="{ trigger: 'click', mode: 'row' }"
      resizable
      show-overflow
    >
      <vxe-column align="center" type="seq" title="序号" width="60">
      </vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CLEVEL"
        title="类型"
        width="70"
      >
        <template #default="{ row }">
          <span>{{ row.CLEVEL == "1" ? "内箱" : "外箱" }}</span>
        </template>
      </vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CORDER_NO"
        title="流程卡号"
        width="160"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CITEM_NO"
        title="产品型号"
        width="110"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CITEM_VERSION"
        title="版本号"
        width="90"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CCUSTOMER_CODE"
        title="客户编号"
        width="110"
      ></vxe-column>
      <vxe-column
        <vxe-column
        align="center"
        sortable
        field="CCYCLE"
        title="周期"
        width="70"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CQTY"
        title="单包数量"
        width="110"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CPACKING_TIME"
        title="打印时间"
        width="150"
      >
        <template #default="{ row }">
          <span>{{ getTime(row.CPACKING_TIME) }}</span>
        </template>
      </vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CDISPLAY_NAME"
        title="打印人"
        width="90"
      ></vxe-column>
      <vxe-column
        sortable
        align="center"
        field="CBARCODE"
        title="二维码条码"
        width="180"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        title="详情"
        show-overflow
        width="80"
        fixed="right"
      >
        <template #default="{ row }">
          <el-button type="text" @click="detail(row)">详情</el-button>
        </template>
      </vxe-column>
    </vxe-table>
    <!-- 分页 -->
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
    ></vxe-pager>

    <!-- 内包装标签详情弹窗 -->
    <vxe-modal
      v-model="showEdit1"
      v-if="showEdit1"
      width="720"
      height="700"
      @close="close('form')"
    >
      <template #title>
        <span>内包装标签详情</span>
      </template>
      <template #default>
        <vxe-table
          ref="xTable2"
          border
          align="center"
          height="90%"
          show-overflow
          keep-source
          :loading="loading1"
          :column-config="{ resizable: true }"
          :row-config="{ isHover: true }"
          :data="tableData1"
        >
          <vxe-column
            sortable
            align="center"
            width="70"
            type="seq"
            title="序号"
            fixed="left"
          >
          </vxe-column>
          <vxe-column
            sortable
            align="center"
            width="200"
            field="CFUNCTION_NAME"
            title="参数名称"
            fixed="left"
          >
          </vxe-column>
          <vxe-column
            sortable
            align="center"
            width="200"
            field="CFUNCTION_PARAMETER"
            title="参数编号"
            fixed="left"
          >
          </vxe-column>
          <vxe-column
            sortable
            align="center"
            width="200"
            field="CFUNCTION_VALUE"
            title="参数值"
            fixed="left"
          >
          </vxe-column>
        </vxe-table>
      </template>
    </vxe-modal>
    <!-- 外包装标签详情弹窗 -->
    <vxe-modal
      v-model="showEdit2"
      v-if="showEdit2"
      width="800"
      height="700"
      @close="close('form')"
    >
      <template #title>
        <span>外包装标签详情</span>
      </template>
      <template #default>
        <vxe-table
          ref="xTable3"
          border
          align="center"
          height="90%"
          show-overflow
          keep-source
          :loading="loading1"
          :column-config="{ resizable: true }"
          :row-config="{ isHover: true }"
          :data="tableData2"
        >
          <vxe-column
            align="center"
            width="50"
            type="seq"
            title="序号"
            fixed="left"
          >
          </vxe-column>
          <vxe-column
            sortable
            align="center"
            width="430"
            field="CBARCODE"
            title="包装二维码"
            fixed="left"
          >
          </vxe-column>
          <vxe-column
            sortable
            align="center"
            width="110"
            field="CIS_END_BOX"
            title="是否尾箱"
            fixed="left"
          >
            <template #default="{ row }">
              <span v-if="row.CIS_END_BOX == 1">是</span>
              <span v-if="row.CIS_END_BOX == 0">否</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="center"
            width="110"
            field="CQTY"
            title="内包数量"
            fixed="left"
          >
          </vxe-column>
          <vxe-column
            align="center"
            width="60"
            field="CFUNCTION_VALUE"
            title="操作"
            fixed="right"
          >
            <template #default="{ row }">
              <el-button type="text" @click="detail(row, 1)">详情</el-button>
            </template>
          </vxe-column>
        </vxe-table>
        <div></div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import { GetAllDatas, GetAllDatas1, GetPackeDetails } from "./Api";
import moment from "moment";
import { getCookie } from "@/util/setStore";
export default {
  name: "packageCodeQuery",
  components: {},
  data() {
    return {
      loading1: false,
      moment,
      loading: false,
      timer: "", //计时器
      level: "0", //内外箱
      keyword: "",
      orderNo: "", //流程卡号
      customerItemNo: "", //客户料号
      customerCode: "", //客户编号
      cycle: "", //周期
      barcode: "", //条码
      itemNo: "", //料号
      dataValue: [],
      tableData: [],
      showEdit1: false, //内包弹窗
      tableData1: [], //内包装标签详情数据
      showEdit2: false, //外包弹窗
      tableData2: [], //外包装标签详情数据
      outBox: "",
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }, //分页
    };
  },
  computed: {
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
    this.GetAllDatas();
  },
  mounted() {},
  methods: {
    detail(row, type) {
      if (type == 1) {
        row.CLEVEL = 1;
      }
      if (row.CLEVEL == 1) {
        this.showEdit1 = true;
        this.loading1 = true;
      } else {
        this.showEdit2 = true;
        this.loading2 = true;
      }
      this.GetPackeDetails(row);
    },
    GetPackeDetails(row) {
      let params = {
        lever: row.CLEVEL,
        id: row.CID,
        pageIndex: 1,
        pageSize: 100,
      };

      GetPackeDetails(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log("res.data", res.data);
          if (row.CLEVEL == 1) {
            this.tableData1 = res.data.Datas;
            this.loading1 = false;
          } else {
            this.tableData2 = res.data.Datas;
            this.loading2 = false;
          }
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },

    meanNum(list, field) {
      let count = 0;
      list.forEach((item) => {
        count += Number(item[field]);
      });
      return count / list.length;
    },
    sumNum(list, field) {
      //   console.log(list, field);
      let count = 0;
      list.forEach((item) => {
        count += Number(item[field]);
      });
      return count;
    },
    footerMethod({ columns, data }) {
      return [
        columns.map((column, columnIndex) => {
          if (columnIndex === 0) {
            return "数量";
          }
          if (["CQTY"].includes(column.property)) {
            return this.sumNum(data, column.property);
          }

          if (["OUTER_BOX"].includes(column.property)) {
            return data.filter(
              (item) => item.OUTER_BOX !== null && item.OUTER_BOX != ""
            ).length;
          }

          if (["INNER_BOX"].includes(column.property)) {
            return data.filter(
              (item) => item.INNER_BOX !== null && item.INNER_BOX != ""
            ).length;
          }

          return null;
        }),
      ];
    },
    // 单击选中复选框
    handleTableRow({ row, column }) {
      if (column.type == "checkbox") {
        this.$refs.xTable1.toggleCheckboxRow(row);
        return;
      }
    },
    GetAllDatas() {
      this.loading = true;
      let params = {
        orderNo: this.orderNo,
        itemNo: this.itemNo,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        customerCode: this.customerCode,
        customerItemNo: this.customerItemNo,
        cycle: this.cycle,
        barcode: this.barcode,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        level: this.level,
      };
      GetAllDatas1(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        }
        this.loading = false;
      });
    },
    // 导出
    exportAllDataEvent() {
      this.loading = true;
      let params = {
        orderNo: this.orderNo,
        moLot: "",
        itemNo: this.itemNo,
        outerBox: this.outBox,
        customerCode: this.customerCode,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: 1,
        pageSize: this.pageParams.totalResult,
      };
      GetAllDatas(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          res.data.Datas.forEach((item) => {
            if (item.CPACKING_TIME === null) {
              item.CPACKING_TIME = "";
            } else {
              item.CPACKING_TIME = moment(item.CPACKING_TIME).format(
                "YYYY-MM-DD HH:mm:ss"
              );
            }
          });
          this.$refs.xTable1.exportData({
            filename: "包装条码查询",
            type: "xlsx",
            isHeader: true,
            isFooter: true,
            data: res.data.Datas,
          });
          this.loading = false;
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
    //   时间
    setTimeValue() {
      let timeDate = new Date();
      let Y = timeDate.getFullYear();
      let H = timeDate.getHours();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();
      M = M < 10 ? "0" + M : M;
      D = D < 10 ? "0" + D : D;
      if (this.timeDate === "08:00:00") {
        this.dataValue[0] = `${Y}-${M}-${D}`;
        this.dataValue[1] = `${Y}-${M}-${D}`;
      } else {
        this.dataValue[0] = `${Y}-${M}-${D}`;
        this.dataValue[1] = moment(`${Y}-${M}-${D}`)
          .add(+1, "day")
          .format(`YYYY-MM-DD`);
      }
    },
    reset() {
      this.orderNo = "";
      this.cardNo = "";
      this.model = "";
      this.customerCode = "";
      this.outBox = "";
      this.setTimeValue();
      this.$set(this.dataValue);
      this.GetAllDatas();
    },
    // 查询按钮
    queryButton() {
      this.pageParams.currentPage = 1;
      this.GetAllDatas();
    },
    //  分页
    pageChange(val) {
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetAllDatas();
    },
  },
};
</script>
<style lang="scss">
.packageCodeQuery {
  padding: 5px 10px 0px 10px;
  background: #fff;
  height: calc(100vh - 119px);
  .vxe-table--body-wrapper {
    height: calc(100vh - 345px);
  }
  .headerItem {
    display: flex;
    justify-self: start;
    align-items: center;
    margin: 0 5px;
  }
}

.packageCodeQuery1 {
  height: calc(100vh - 30px);
  .vxe-table--body-wrapper {
    height: calc(100vh - 125px);
  }
}
</style>
