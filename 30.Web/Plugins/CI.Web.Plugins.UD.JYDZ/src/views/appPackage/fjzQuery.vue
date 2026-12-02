<template>
  <div class="main-container">
    <!-- 左侧包装信息区域 -->
    <div class="left-container">
      <vxe-toolbar class="toolbarCla" style="padding-right: 5px;" ref="xToolbar">
        <template #buttons>
          <span>选择日期：</span>
          <el-date-picker
            v-model="dateRange"
            type="daterange"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            style="width: 260px; margin-right: 10px;"
            size="small"
          ></el-date-picker>
          <span>关键字：</span>
          <el-input
            style="width: 240px; margin-right: 10px;"
            clearable
            size="small"
            v-model="leftkeyword"
            @keyup.enter.native.prevent="screenBtn"
            placeholder="请输入设备/工单/产品/二维码搜索"
          />
          <el-button 
            type="primary" 
            size="small" 
            icon="el-icon-search" 
            @click="screenBtn"
          >查询</el-button>
          <el-button 
            type="info" 
            @click="reset" 
            size="small" 
            icon="el-icon-refresh-right"
          >重置</el-button>
        </template>
      </vxe-toolbar>
      <div class="table-area" style="padding-right: 5px;">
        <vxe-table
          ref="tableData"
          height="100%"
          :loading="loading"
          :data="tableData"
          align="center"
          border
          resizable
          @cell-click="cellClickEvent"
          show-overflow
          size="small"
          :row-config="{ keyField: 'CID', isHover: true, isCurrent: true }">
          <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
          <vxe-column field="MachineCode" title="设备编码" min-width="140"></vxe-column>
          <vxe-column field="OrderNo" title="工单号" min-width="100"></vxe-column>
          <vxe-column field="ItemNo" title="产品型号" min-width="120"></vxe-column>
          <vxe-column field="DateCode" title="周期" width="80"></vxe-column>
          <vxe-column field="SortingQRCode" title="二维码" min-width="180"></vxe-column>
          <vxe-column field="SortingTime" title="分拣时间" width="150"></vxe-column>
          <vxe-column field="PCS_OK" title="好板数" width="80"></vxe-column>
          <vxe-column field="PCS_NG" title="差板数" width="80"></vxe-column>
          <vxe-column field="Fail" title="分拣叉位" width="90"></vxe-column>
          <vxe-column title="操作" width="80" fixed="right">
            <template #default="{ row }">
              <el-button type="text" style="border:0;background:none !important;" @click="handleEdit(row)">添加FJZ</el-button>
            </template>
          </vxe-column>
        </vxe-table>
      </div>
      <div class="pager-area" style="padding-right: 5px;">
        <vxe-pager
          align="right"
          size="mini"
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
    </div>

    <!-- 右侧SET码区域 -->
    <div class="right-container">
      <vxe-toolbar class="toolbarCla" style="padding-left: 5px;" ref="xToolbar2">
        <template #buttons>
          <div style="display: flex; align-items: center;">
            <span>关键字：</span>
            <el-input
              style="flex: 1; margin-right: 10px;"
              clearable
              size="small"
              v-model="rightkeyword"
              @keyup.enter.native="queryRight"
              placeholder="请输入关键字搜索"
            />
            <el-button 
              type="primary" 
              size="small" 
              icon="el-icon-search" 
              @click="queryRight"
            ></el-button>
            <!-- <el-button 
              type="info" 
              @click="resetRight"
              size="small" 
              icon="el-icon-refresh-right"
            >重置</el-button> -->
          </div>
        </template>
      </vxe-toolbar>
      <div class="table-area" style="padding-left: 5px;">
        <vxe-table
          height="100%"
          :loading="loading1"
          border
          resizable
          show-overflow
          :data="tableData1" 
          align="center" 
          size="small"
          :scroll-y="{ enabled: true, gt: 100 }"
          :row-config="{ isHover: true, isCurrent: true }"
        >
          <vxe-column field="SETCODE" title="SET码"></vxe-column>
        </vxe-table>
      </div>
      <!--<div class="pager-area">
        <vxe-pager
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
      </div>-->
    </div>

    <!-- 添加FJZ弹窗 -->
    <vxe-modal v-model="showEdit" width="450px" show-footer title="添加FJZ">
      <template #default>
        <vxe-form :data="addFjzForm" title-align="right" title-width="80">
          <vxe-form-item title="工单号" :span="24" :item-render="{}">
            <template #default="{ data }">
              <el-input size="small" :value="data.orderNo" disabled />
            </template>
          </vxe-form-item>
          <vxe-form-item title="产品编号" :span="24" :item-render="{}">
            <template #default="{ data }">
              <el-input size="small" :value="data.itemNo" disabled />
            </template>
          </vxe-form-item>
          <vxe-form-item title="Set条码" :span="24" :item-render="{}">
            <template #default="{ data }">
              <el-input size="small" v-model="data.code" placeholder="请输入set条码" />
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
      <template #footer>
        <el-button size="small" type="danger" @click="showEdit = false">取消</el-button>
        <el-button size="small" type="primary" @click="submitAddFjz">确定</el-button>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import { 
  GetFJZList,
  GetFJZItemList,
  addFJZItem
} from './Api';

// 格式化日期为 YYYY-MM-DD，避免时区/时分秒干扰
const formatDate = (date) => {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
};

// 格式化日期为 YYYY-MM-DD 00:00:00
const formatStartDate = (date) => {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day} 00:00:00`;
};

// 格式化日期为 YYYY-MM-DD 23:59:59
const formatEndDate = (date) => {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day} 23:59:59`;
};

// 获取n天前的日期（参数2 = 最近3天）
const getBeforeNDays = (n) => {
  const date = new Date();
  date.setDate(date.getDate() - n);
  return new Date(formatDate(date));
};

export default {
  name: 'fjzQuery',
  data(){
    return {
        showEdit: false,
        loading: false,
        loading1: false,
        leftkeyword:'',    // 左侧关键字
        rightkeyword:'',   // 右侧关键字
        dateRange: [getBeforeNDays(2), new Date(formatDate(new Date()))], // 默认最近3天
        tableData: [],
        tableData1: [],
        pageParams: {          
          currentPage: 1,
          pageSize: 20,
          totalResult: 0
        },
        pageParams1: {        
          currentPage: 1,
          pageSize: 100,
          totalResult: 0
        },
        MainID: null,
        addFjzForm: { cid: null, orderNo: '', itemNo: '', code: '' }
    };
  },

  created() {
    this.getFJZList()
  },

  methods: {
    getFJZList() {
      this.loading = true

      // 处理日期参数
      let startDate = null
      let endDate = null
      if(this.dateRange != null) {
        if(this.dateRange.length > 0) {
          startDate = formatStartDate(this.dateRange[0])
        }
        if(this.dateRange.length > 1) {
          endDate = formatEndDate(this.dateRange[1])
        }
      }
        
      const params = {
        startDate: startDate,
        endDate: endDate,
        condition: this.leftkeyword,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize
      }
      GetFJZList(params).then(res => {
        if (res.code === 200 && res.data.Success) {
          this.tableData = res.data.Datas || []
          this.pageParams.totalResult = res.data.TotalRows
          // 默认选中第一行
          if (this.tableData && this.tableData.length > 0) {
            const firstRow = this.tableData[0]
            this.$refs.tableData.setCurrentRow(firstRow)
            if(this.MainID != firstRow.CID) {
              this.MainID = firstRow.CID
              this.getFJZItemList() // 加载对应SET码
            }
          }
          else {
            this.MainID = null
            this.tableData1 = []
          }
        }
        else {
          this.$message.error(res.data.Content)
        }
      }).finally(() => {
        this.loading = false
      })
    },

    screenBtn() {
      this.pageParams.currentPage = 1
      this.getFJZList()
    },

    reset() {
      this.leftkeyword = ''
      this.dateRange = [getBeforeNDays(2), new Date(formatDate(new Date()))]
      this.pageParams.currentPage = 1
      this.pageParams.pageSize = 20
      this.getFJZList()
    },

    pageChange(val) {
      this.pageParams.currentPage = val.currentPage
      this.pageParams.pageSize = val.pageSize
      this.getFJZList()
    },

    // 左侧行点击事件
    cellClickEvent({ row }) {
      this.MainID = row.CID
      this.getFJZItemList() // 加载对应SET码
    },

    // 获取右侧SET表
    getFJZItemList() {
      if (!this.MainID) {
        this.$message.warning('请先选择左侧列表数据！')
        return
      }

      this.loading1 = true

      const params = {
        mainId: this.MainID,
        condition: this.rightkeyword
      }
      GetFJZItemList(params).then(res => {
        if (res.code === 200 && res.data.Success) {
          this.tableData1 = res.data.Datas || []
        }
        else {
          this.$message.error(res.data.Content)
        }
      }).finally(() => {
        this.loading1 = false
      })
    },

    queryRight() {
      this.getFJZItemList()
    },

    resetRight() {
      this.rightkeyword = ''
      this.getFJZItemList()
    },

    handleEdit(row) {
      this.addFjzForm.cid = row.CID
      this.addFjzForm.orderNo = row.OrderNo
      this.addFjzForm.itemNo = row.ItemNo
      this.addFjzForm.code = ''
      this.showEdit = true
    },

    submitAddFjz() {
      if (!this.addFjzForm.code || this.addFjzForm.code.trim() === '') {
        this.$message.warning("请输入Set条码！");
        return
      }

      const data = {
        CMAIN_ID: this.addFjzForm.cid,
        SETCODE: this.addFjzForm.code.trim()
      }
      addFJZItem(data).then(res => {
        if (res.code === 200 && res.data.Success) {
          this.$message.success(res.data.Content)
          this.showEdit = false
          this.getFJZItemList()
        }
        else {
          this.$message.error(res.data.Content)
        }
      }).catch(err => {
        this.$message.error("接口异常：" + err.message)
      })
    }
  }
}
</script>

<style lang="scss" scoped>
  ::v-deep .vxe-table--header-border-line {
    border-width: 0 !important;
  }

  ::v-deep .vxe-toolbar .vxe-tools--wrapper,
  ::v-deep .vxe-toolbar .vxe-buttons--wrapper {
    gap: 6px 0;
  }

  .vxe-modal--wrapper .vxe-modal--footer {
    padding: .4em 1.8em 1.3em 1em;
  }

  .main-container {
    display: flex;
    align-items: stretch;
    height: calc(100vh - 122px);
    background: #fff;
    overflow: hidden;

    .left-container {
      width: 10%;
      flex: 1;
      display: flex;
      flex-direction: column;
    }

    .right-container {
      width: 20%;
      display: flex;
      flex-direction: column;
      padding-bottom: 10px;
    }

    .toolbarCla {
      padding: 10px;
      .vxe-toolbar--wrapper,
      .vxe-toolbar--buttons,
      .vxe-toolbar--tools {
        flex-wrap: wrap;
      }
    }

    .table-area {
      flex: 1;
      min-height: 0;
      padding: 0 10px;
    }

    .pager-area {
      height: auto;
      padding: 2px 10px;
    }
  }
</style>