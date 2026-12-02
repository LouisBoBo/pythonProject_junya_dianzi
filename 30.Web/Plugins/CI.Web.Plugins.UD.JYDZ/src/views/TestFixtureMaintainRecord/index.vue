<template>
  <div class="test-fixture-maintain-record">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-input
          v-model.trim="query.location"
          size="small"
          clearable
          placeholder="库位"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-input
          v-model.trim="query.productionModel"
          size="small"
          clearable
          placeholder="生产型号"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-date-picker
          v-model="query.maintainDate"
          size="small"
          type="date"
          placeholder="保养日期"
          value-format="yyyy-MM-dd"
          class="query-date-single"
        />
        <el-button type="primary" size="small" icon="el-icon-search" @click="search">查询</el-button>
        <el-button size="small" icon="el-icon-refresh" @click="refresh">重置</el-button>
        <el-button type="primary" size="small" icon="el-icon-download" :loading="exporting" @click="exportList">导出</el-button>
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
        <vxe-column field="location" title="库位" min-width="150" fixed="left" />
        <vxe-column field="productionModel" title="生产型号" min-width="160" />
        <vxe-column field="fixtureType" title="测试架类型" min-width="160" :formatter="fixtureTypeFormatter" :export-method="fixtureTypeExportMethod" />
        <vxe-column field="maintainUser" title="保养人员" min-width="120" />
        <vxe-column field="maintainTime" title="保养时间" min-width="165" :formatter="formatDateTimeCell" :export-method="maintainTimeExportMethod" />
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
import { GetMaintainRecordList, GetMaintainRecordListExport, GetDictionaryOptions } from './api'

const emptyQuery = () => ({
  location: '',
  productionModel: '',
  maintainDate: ''
})

export default {
  name: 'TestFixtureMaintainRecord',
  data() {
    return {
      loading: false,
      exporting: false,
      tableData: [],
      fixtureTypes: [],
      dicts: { fixtureType: {} },
      query: emptyQuery(),
      page: { pageIndex: 1, pageSize: 10, total: 0 }
    }
  },
  created() {
    this.loadOptions()
    this.loadData()
  },
  methods: {
    ok(res) { return res && res.code === 200 && res.data && res.data.Success },
    msg(res) {
      const raw = (res && res.data && res.data.Content) || (res && res.errMsg) || ''
      const text = String(raw)
        .replace(/^(System\.)?Exception:\s*/i, '')
        .split(/\r?\n/)[0]
        .split(/\s+at\s+/)[0]
        .trim()
      return text || '操作失败'
    },
    formatDate(value, withTime) {
      if (value == null || value === '') return ''
      const text = String(value).trim()
      const matched = text.match(/^(\d{4})-(\d{2})-(\d{2})(?:[T\s](\d{2}):(\d{2}))?/)
      if (!matched) return text
      if (!withTime || !matched[4]) return `${matched[1]}-${matched[2]}-${matched[3]}`
      return `${matched[1]}-${matched[2]}-${matched[3]} ${matched[4]}:${matched[5]}`
    },
    formatDateTimeCell({ cellValue }) { return this.formatDate(cellValue, true) },
    maintainTimeExportMethod({ row }) { return this.formatDate(row.maintainTime, true) },
    toMap(options) {
      return (options || []).reduce((map, item) => {
        map[item.value] = item.label
        return map
      }, {})
    },
    fixtureTypeName(code) {
      if (code == null || code === '') return ''
      const name = this.dicts.fixtureType[code]
      return name != null ? name : String(code)
    },
    fixtureTypeFormatter({ cellValue }) { return this.fixtureTypeName(cellValue) },
    fixtureTypeExportMethod({ row }) { return this.fixtureTypeName(row.fixtureType) },
    loadOptions() {
      GetDictionaryOptions('TestFixtureType').then(res => {
        if (!this.ok(res)) return
        this.fixtureTypes = res.data.Datas || []
        this.dicts.fixtureType = this.toMap(this.fixtureTypes)
      }).catch(() => {})
    },
    buildQueryParams() {
      const q = this.query
      return {
        location: q.location,
        productionModel: q.productionModel,
        maintainDate: q.maintainDate || ''
      }
    },
    loadData() {
      this.loading = true
      GetMaintainRecordList({
        ...this.buildQueryParams(),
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
      }).catch(() => {
        this.tableData = []
        this.page.total = 0
        this.$message.error('查询失败')
      }).finally(() => {
        this.loading = false
      })
    },
    search() { this.page.pageIndex = 1; this.loadData() },
    refresh() {
      this.query = emptyQuery()
      this.page.pageIndex = 1
      this.loadData()
    },
    // 导出全部符合查询条件的数据（不受分页限制），由后端一次性返回后前端生成 Excel
    exportList() {
      this.exporting = true
      GetMaintainRecordListExport(this.buildQueryParams()).then(res => {
        if (!this.ok(res)) {
          this.$message.error(this.msg(res))
          return
        }
        const rows = res.data.Datas || []
        if (!rows.length) {
          this.$message.warning('暂无数据导出')
          return
        }
        this.$refs.xTable.exportData({
          filename: '测试架保养记录',
          type: 'xlsx',
          isHeader: true,
          data: rows
        })
      }).catch(() => {
        this.$message.error('导出失败')
      }).finally(() => {
        this.exporting = false
      })
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss" scoped>
.test-fixture-maintain-record {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 140px; margin-right: 8px; }
  .query-date-single { width: 150px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
}
</style>
