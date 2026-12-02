<template>
  <div class="test-fixture-my-pending">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-input
          v-model.trim="query.applyNo"
          size="small"
          clearable
          placeholder="申请单号"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-input
          v-model.trim="query.prodNo"
          size="small"
          clearable
          placeholder="生产型号"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-date-picker
          v-model="query.applyTimes"
          size="small"
          type="daterange"
          range-separator="至"
          start-placeholder="申请开始日期"
          end-placeholder="申请结束日期"
          value-format="yyyy-MM-dd"
          class="query-date"
        />
        <el-select
          v-model="query.nodeId"
          size="small"
          clearable
          placeholder="待审节点"
          class="query-select"
        >
          <el-option v-for="item in nodeOptions" :key="item.value" :label="item.name" :value="item.value" />
        </el-select>
        <el-button type="primary" size="small" icon="el-icon-search" @click="search">查询</el-button>
        <el-button type="primary" size="small" icon="el-icon-refresh" @click="refresh">刷新</el-button>
      </template>
    </vxe-toolbar>

    <div class="table-wrapper">
      <vxe-table
        ref="xTable"
        border
        resizable
        show-overflow
        highlight-hover-row
        height="100%"
        size="mini"
        :header-row-config="{ height: 28 }"
        :row-config="{ isHover: true, keyField: 'CID', height: 30 }"
        :loading="loading"
        :data="tableData"
      >
        <vxe-column title="操作" width="130" fixed="left">
          <template #default="{ row }">
            <el-button type="text" size="small" icon="el-icon-check" @click.stop="goApprove(row)">审核</el-button>
          </template>
        </vxe-column>
        <vxe-column field="CAPPLY_NO" title="申请单号" min-width="190" fixed="left">
          <template #default="{ row }">
            <el-button type="text" @click="goView(row)">{{ row.CAPPLY_NO }}</el-button>
          </template>
        </vxe-column>
        <vxe-column field="CPRODUCTION_MODEL" title="生产型号" min-width="150" />
        <vxe-column field="CCUSTOMER_CODE" title="客户代码" min-width="120" />
        <vxe-column field="CFIXTURE_TYPE" title="测试架类型" min-width="160" />
        <vxe-column field="CAPPLICANT_NAME" title="申请人" min-width="100" />
        <vxe-column field="CDATETIME_CREATED" title="申请时间" min-width="165" />
        <vxe-column field="NODE_NAME" title="当前待审节点" min-width="180" />
        <vxe-column field="CURRENT_HANDLER" title="当前处理人" min-width="120" />
        <vxe-column field="TASK_CREATED_TIME" title="待审开始时间" min-width="165" />
      </vxe-table>
    </div>

    <el-pagination
      class="pager"
      small
      background
      layout="total, prev, pager, next, sizes"
      :current-page="page.pageIndex"
      :page-size="page.pageSize"
      :page-sizes="[10, 20, 50]"
      :total="page.total"
      @current-change="onPageChange"
      @size-change="onSizeChange"
    />
  </div>
</template>

<script>
import { GetMyPendingTestFixtureList, GetTestFixtureNodeOptions } from './api'

export default {
  name: 'TestFixtureApplicationMyPending',
  data() {
    return {
      loading: false,
      tableData: [],
      nodeOptions: [],
      query: { applyNo: '', prodNo: '', applyTimes: [], nodeId: null },
      page: { pageIndex: 1, pageSize: 10, total: 0 }
    }
  },
  created() {
    this.loadOptions()
    this.loadData()
  },
  watch: {
    '$route.query.refresh': {
      handler() { this.loadData() }
    }
  },
  methods: {
    ok(res) { return res && res.code === 200 && res.data && res.data.Success },
    // 后端业务异常以 ex.ToString() 返回，只取可读内容避免把异常类型和堆栈弹给用户
    msg(res) {
      const raw = (res && res.data && res.data.Content) || ''
      const text = String(raw)
        .replace(/^(System\.)?Exception:\s*/i, '')
        .split(/\r?\n/)[0]
        .split(/\s+at\s+/)[0]
        .trim()
      return text || '操作失败'
    },
    loadOptions() {
      GetTestFixtureNodeOptions().then(res => {
        if (this.ok(res)) this.nodeOptions = res.data.Datas || []
      }).catch(() => { this.nodeOptions = [] })
    },
    loadData() {
      this.loading = true
      const times = this.query.applyTimes || []
      GetMyPendingTestFixtureList({
        applyNo: this.query.applyNo,
        prodNo: this.query.prodNo,
        nodeId: this.query.nodeId,
        startDate: times[0] || '',
        endDate: times[1] || '',
        pageIndex: this.page.pageIndex,
        pageSize: this.page.pageSize
      }).then(res => {
        if (this.ok(res)) {
          this.tableData = res.data.Datas || []
          this.page.total = res.data.TotalRows || 0
        } else {
          this.tableData = []
          this.page.total = 0
          this.$message.error(this.msg(res))
        }
      }).catch(e => {
        this.tableData = []
        this.page.total = 0
        this.$message.error((e && e.message) || '查询失败')
      }).finally(() => {
        this.loading = false
      })
    },
    search() { this.page.pageIndex = 1; this.loadData() },
    refresh() {
      this.query = { applyNo: '', prodNo: '', applyTimes: [], nodeId: null }
      this.page.pageIndex = 1
      this.loadData()
    },
    goView(row) {
      this.$router.push({ path: '/TestFixtureApplicationForm', query: { action: 'view', id: row.CAPPLY_ID, from: 'pending' } })
    },
    goApprove(row) {
      this.$router.push({ path: '/TestFixtureApplicationForm', query: { action: 'approve', id: row.CAPPLY_ID, from: 'pending' } })
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss" scoped>
.test-fixture-my-pending {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 180px; margin-right: 8px; }
  .query-date { width: 320px; margin-right: 8px; }
  .query-select { width: 220px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
}
</style>
