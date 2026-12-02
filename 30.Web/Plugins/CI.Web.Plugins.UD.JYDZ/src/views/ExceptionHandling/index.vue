<template lang="">
  <div class="ExceptionHandling">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex">
          <!-- 工单号 -->
          <!-- <div style="display:flex;align-items:center;width:70%">
            <span>工单：</span>
            <el-input
            clearable
              style="width:65%; margin: 0 5px"
              size="mini"
              v-model="orderValue"
              @keyup.enter.native="screenBtn"
              placeholder="工单号"
            />
          </div>  -->
          <!-- 时间 -->
          <div style="display: flex; align-items: center; width: 100%">
            <span>时间：</span>
            <el-date-picker
              style="width: 80%"
              size="mini"
              v-model="dataValue"
              value-format="yyyy-MM-dd"
              type="datetime"
              align="right"
            >
            </el-date-picker>
          </div>
          <div style="display: flex; align-items: center">
            <el-button
              size="mini"
              type="primary"
              content="查询"
              icon="el-icon-refresh-right"
              @click="Updata"
              >过数</el-button
            >
            <el-button
              size="mini"
              type="primary"
              content="查询"
              icon="el-icon-search"
              @click="GetAllLotNotVerify"
              >查询</el-button
            >
            <el-button
              type="primary"
              content="新增"
              @click="Add"
              size="mini"
              icon="el-icon-plus"
              >新增</el-button
            >
          </div>
        </div>
      </template>
    </vxe-toolbar>

    <vxe-table
      border
      ref="xTable1"
      :loading="loading"
      :data="tableData"
      :row-config="{ isHover: true, isCurrent: true }"
    >
      <!-- <vxe-column sortable type="checkbox" width="60" align="center"></vxe-column> -->
      <vxe-column type="seq" title="序号" width="60" resizable></vxe-column>
      <!-- <vxe-column sortable field="id" width="50" title="ID号"></vxe-column> -->
      <vxe-column
        sortable
        field="lot_no"
        title="不需要过数的LOT卡号"
      ></vxe-column>
      <vxe-column sortable field="date_created" title="添加时间"></vxe-column>
      <vxe-column sortable title="操作" show-overflow width="150">
        <template #default="{ row }">
          <el-button type="text" @click="Delete(row)">删除</el-button>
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

    <!-- 新增弹窗 -->
    <vxe-modal
      v-model="showEdit1"
      v-if="showEdit1"
      width="400"
      @close="close1('form')"
    >
      <template #title>
        <span>新增弹窗</span>
      </template>
      <template #default>
        <template>
          <div style="display: flex; margin-right: 10px">
            <el-input
              v-model="newLot"
              placeholder="请输入要添加的LOT卡号"
            ></el-input>
            <el-button type="primary" size="mini" @click="save">添加</el-button>
          </div>
        </template>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetAllLotNotVerify,
  DeleteLotNoNotVerify,
  InsertLotNoNotVerify,
  SyncProductRecord,
} from "./Api";
import moment from "moment";
export default {
  name: "ExceptionHandling",
  components: {},
  data() {
    return {
      newLot: "",
      tableData: [],
      tableData2: [],
      showEdit1: false,
      dataValue: "",
      formworkOption: [],
      showModal: false, //弹窗
      valueMI: "", //检验类型
      formwork: "", //工序
      orderValue: "", //工单号
      typeValue: "", //产品型号
      //  templateType: [], //下拉框值
      keyword: "", //关键词搜索
      tableData: [], //表单数据
      showEdit: false, //弹窗
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      }, //分页
      typeId: [], //检验类型
      id: 0, //post提交
      title: "",
      explain: "", //文本域
      loading1: false,
      loading: false,
      tableData1: [],
      Records: [], //复选框
      rowObj: {},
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
    this.GetAllLotNotVerify();
    this.setTimeValue();
  },
  mounted() {},
  methods: {
    //过数异常处理
    Updata() {
      let params = {
        startDate: this.dataValue,
      };
      console.log("params:", params);
      SyncProductRecord(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("已处理！");
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    //获取所有不需要过数工单
    GetAllLotNotVerify() {
      GetAllLotNotVerify().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas.sort((a, b) => {
            return new Date(b.date_created) - new Date(a.date_created); // 对于日期排序
          });
          this.loading = false;
        }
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
      let timeDate = new Date();
      // 获取2天前的日期
      timeDate.setDate(timeDate.getDate() - 2);

      let Y = timeDate.getFullYear();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();

      M = M < 10 ? "0" + M : M;
      D = D < 10 ? "0" + D : D;

      this.dataValue = `${Y}-${M}-${D}`;
    },
    // 删除工单
    Delete(row) {
      DeleteLotNoNotVerify({ lotNo: row.lot_no }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("删除成功！");
          this.loading = true;
          this.GetAllLotNotVerify();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    //新增或编辑弹窗关闭
    close() {
      this.showEdit = false;
    },
    close1() {
      this.showEdit1 = false;
    },
    // 新增不需要过数验证的工单
    Add() {
      this.showEdit1 = true;
    },
    save() {
      InsertLotNoNotVerify({ lotNo: this.newLot }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("添加成功！");
          this.showEdit1 = false;
          this.newLot = "";
          this.loading = true;
          this.GetAllLotNotVerify();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    //分页
    pageChange(val) {
      // console.log(val);
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetAuditData();
    },
  },
};
</script>
<style lang="scss">
.ExceptionHandling {
  .text {
    font-size: 14px;
  }

  .item {
    margin-bottom: 18px;
  }

  .clearfix:before,
  .clearfix:after {
    display: table;
    content: "";
  }
  .clearfix:after {
    clear: both;
  }

  .box-card {
    width: 100%;
  }
  padding: 5px 10px 0px 10px;
  background: #fff;
  height: calc(100vh - 128px);
  .vxe-table--body-wrapper {
    height: calc(100vh - 260px);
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
