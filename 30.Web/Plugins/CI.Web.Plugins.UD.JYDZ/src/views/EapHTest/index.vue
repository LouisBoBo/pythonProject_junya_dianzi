<template>
  <div class="main-container">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <span>选择日期：</span>
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          size="small"
          style="width: 260px; margin-right: 10px;"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
        />
        <span>关键字：</span>
        <el-input
          v-model="condition"
          clearable
          size="small"
          style="width: 240px; margin-right: 10px;"
          placeholder="请输入设备/工单/料号/PNL码搜索"
          @keyup.enter.native.prevent="findList"
        />
        <el-button type="primary" size="small" icon="el-icon-search" @click="findList">查询</el-button>
        <el-button type="info" size="small" icon="el-icon-refresh-right" @click="handleReset">重置</el-button>
        <el-button size="small" icon="el-icon-upload" @click="handleExport">导出</el-button>
      </template>
    </vxe-toolbar>

    <div class="table-area">
      <vxe-table
        ref="xTable"
        border
        stripe
        auto-resize
        size="small"
        resizable
        show-overflow
        height="100%"
        :loading="loading"
        :data="tableData"
        :row-config="{ keyField: 'CID', isHover: true, isCurrent: true }"
      >
        <vxe-column type="seq" title="序号" width="60" align="center" fixed="left" />
        <vxe-column field="CMACHINE_CODE" title="设备编码" min-width="100" align="center" fixed="left" />
        <vxe-column field="CORDER_NO" title="工单号" min-width="120" align="center" />
        <vxe-column field="CITEM_NO" title="料号" min-width="120" align="center" />
        <vxe-column field="CBARCODE" title="PNL码" min-width="120" align="center" />
        <vxe-column field="CTEST_MODEL" title="测试架型号" min-width="120" align="center" />
        <vxe-column field="CTEST_QTY" title="测试数量" min-width="90" align="center" />
        <vxe-column field="COPEN_QTY" title="开路数量" min-width="90" align="center" />
        <vxe-column field="CSHORT_QTY" title="短路数量" min-width="90" align="center" />
        <vxe-column field="COPEN_SHORT_QTY" title="开短路数量" min-width="100" align="center" />
        <vxe-column field="CMICIRO_OPEN_QTY" title="微开数量" min-width="90" align="center" />
        <vxe-column field="CMICRO_SHORT_QTY" title="微短数量" min-width="90" align="center" />
        <vxe-column field="CPOOR_FOURTH_LINE_QTY" title="四线不良数量" min-width="110" align="center" />
        <vxe-column field="CPASS_QTY" title="合格数量" min-width="90" align="center" />
        <vxe-column field="CYIELD_RETE" title="合格率" min-width="80" align="center" />
        <vxe-column field="CTEST_VOLT" title="测试电压" min-width="90" align="center" />
        <vxe-column field="CINSULATION_RESIST" title="绝缘电阻" min-width="90" align="center" />
        <vxe-column field="CCONDUCTION_RESIST" title="导通电阻" min-width="90" align="center" />
        <vxe-column field="CSTART_TIME" title="测试开始时间" min-width="150" align="center" :formatter="formatTime" />
        <vxe-column field="CEND_TIME" title="测试结束时间" min-width="150" align="center" :formatter="formatTime" />
        <vxe-column field="CRESULT" title="测试结果" min-width="90" align="center" />
        <vxe-column field="CDATETIME_CREATED" title="上传时间" min-width="150" align="center" :formatter="formatTime" />
        <vxe-column title="操作" width="80" align="center" fixed="right">
          <template #default="{ row }">
            <el-button type="text" style="border:0;background:none !important;" @click="handleDetail(row)">查看详情</el-button>
          </template>
        </vxe-column>
      </vxe-table>
    </div>

    <div class="pager-area">
      <vxe-pager
        align="right"
        size="mini"
        :current-page.sync="pageParams.pageIndex"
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
        @page-change="pageChange"
      />
    </div>

    <vxe-modal title="查看详细测试数据" width="950px" height="550px" v-model="showDetail">
      <template>
        <div style="height: 100%; overflow: hidden;">
          <vxe-table
            border
            stripe
            auto-resize
            size="small"
            resizable
            show-overflow
            height="100%"
            :loading="detailLoading"
            :data="detailList"
            :scroll-y="{ enabled: true, gt: 100 }"
            :row-config="{ keyField: 'CID', isHover: true, isCurrent: false }"
          >
            <vxe-column type="seq" title="序号" width="60" align="center" fixed="left" />
            <vxe-column field="CMACHINE_CODE" title="设备编码" min-width="120" align="center" />
            <vxe-column field="CCOORDINATE" title="坐标" min-width="120" align="center" />
            <vxe-column field="CTARGET" title="目标值" min-width="100" align="center" />
            <vxe-column field="CVALUE" title="测试值" min-width="100" align="center" />
            <vxe-column field="CRESULT" title="结果" min-width="80" align="center" />
            <vxe-column field="CUNIT" title="单元号" min-width="100" align="center" />
          </vxe-table>
        </div>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import moment from 'moment'
import { getResultData, getResultLogData } from './Api'

export default {
  name: 'EapHTest',
  data() {
    return {
      loading: false,
      detailLoading: false,
      condition: '',
      dateRange: [moment().subtract(2, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
      tableData: [],
      detailList: [],
      pageParams: {
        pageIndex: 1,
        pageSize: 20,
        totalResult: 0
      },
      showDetail: false
    }
  },
  mounted() {
    this.findList()
  },
  methods: {
    // 格式化时间显示
    formatTime({ cellValue }) {
      if (!cellValue) return ''
      return moment(cellValue).format('YYYY-MM-DD HH:mm:ss')
    },

    // 查询列表
    findList() {
      this.loading = true

      let sDate = null
      let eDate = null
      if(Array.isArray(this.dateRange)) {
        if(this.dateRange.length > 0) {
          sDate = this.dateRange[0]
        }
        if(this.dateRange.length > 1) {
          eDate = this.dateRange[1]
        }
      }

      getResultData({
        condition: this.condition,
        sDate: sDate,
        eDate: eDate,
        pageIndex: this.pageParams.pageIndex,
        pageSize: this.pageParams.pageSize
      }).then(res => {
        if (res.code === 200 && res.data.Success) {
          this.tableData = res.data.Datas || []
          this.pageParams.totalResult = parseInt(res.data.TotalRows) || 0
        }
        else {
          this.$message.error(res.data.Content || '查询失败')
        }
      }).finally(() => {
        this.loading = false
      })
    },

    // 重置查询条件并刷新列表
    handleReset() {
      this.condition = ''
      this.dateRange = [moment().subtract(2, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')]
      this.pageParams.pageIndex = 1
      this.findList()
    },

    // 导出
    handleExport() {
      this.loading = true

      let sDate = null
      let eDate = null
      if(Array.isArray(this.dateRange)) {
        if(this.dateRange.length > 0) {
          sDate = this.dateRange[0]
        }
        if(this.dateRange.length > 1) {
          eDate = this.dateRange[1]
        }
      }

      getResultData({
        condition: this.condition,
        sDate: sDate,
        eDate: eDate,
        pageIndex: 1,
        pageSize: this.pageParams.totalResult
      }).then(res => {
        if (res.code === 200 && res.data.Success) {
          const arr = res.data.Datas || []

          if(arr.length === 0) {
            this.$message.warning('暂无数据，无法导出！')
            return
          }

          this.$refs.xTable.exportData({
            filename: '电测试机设备检测结果',
            type: 'xlsx',
            mode: 'all',
            isHeader: true,
            isFooter: true,
            isMerge: true,
            data: arr
          })
        }
        else {
          this.$message.error(res.data.Content || '查询失败')
        }
      }).finally(() => {
        this.loading = false
      })
    },

    // 分页变化
    pageChange(val) {
      this.pageParams.pageIndex = val.currentPage
      this.pageParams.pageSize = val.pageSize
      this.findList()
    },

    // 详情弹框
    handleDetail(row) {
      this.detailLoading = true
      this.showDetail = true

      getResultLogData({
        cid: row.CID
      }).then(res => {
        if (res.code === 200 && res.data.Success) {
          this.detailList = res.data.Datas || []
        }
        else {
          this.$message.error(res.data.Content || '查询失败')
        }
      }).finally(() => {
        this.detailLoading = false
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

  .main-container {
    display: flex;
    flex-direction: column;
    height: calc(100vh - 122px);
    background: #fff;
    overflow: hidden;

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