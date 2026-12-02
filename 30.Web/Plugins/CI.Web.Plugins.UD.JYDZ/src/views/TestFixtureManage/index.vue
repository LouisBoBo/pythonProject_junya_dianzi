<template>
  <div class="test-fixture-manage">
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
        <el-date-picker
          v-model="query.stockTimes"
          size="small"
          type="daterange"
          range-separator="至"
          start-placeholder="入库开始日期"
          end-placeholder="入库结束日期"
          value-format="yyyy-MM-dd"
          class="query-date"
        />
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
        <el-select
          v-model="query.fixtureStatus"
          size="small"
          clearable
          placeholder="测试架状态"
          class="query-select"
        >
          <el-option label="正常" value="正常" />
          <el-option label="已报修" value="已报修" />
          <el-option label="已报废" value="已报废" />
        </el-select>
        <el-input
          v-model.trim="query.customerCode"
          size="small"
          clearable
          placeholder="客户代码"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-select
          v-model="query.fixtureType"
          size="small"
          clearable
          placeholder="测试架类型"
          class="query-select"
        >
          <el-option v-for="t in fixtureTypes" :key="t.value" :label="t.label" :value="t.value" />
        </el-select>
        <el-input
          v-model.trim="query.supplier"
          size="small"
          clearable
          placeholder="供应商"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-date-picker
          v-model="query.lastUsedTime"
          size="small"
          type="date"
          placeholder="使用截止日期"
          value-format="yyyy-MM-dd"
          class="query-date-single"
        />
        <el-date-picker
          v-model="query.lastMaintainTime"
          size="small"
          type="date"
          placeholder="保养截止日期"
          value-format="yyyy-MM-dd"
          class="query-date-single"
        />
        <el-button type="primary" size="small" icon="el-icon-search" @click="search">查询</el-button>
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
        <vxe-column type="seq" width="60" title="序号" fixed="left" :export-method="seqExportMethod" />
        <vxe-column field="applyNo" title="申请单号" min-width="180" fixed="left" />
        <vxe-column field="stockDate" title="入库日期" min-width="120" :formatter="formatDayCell" :export-method="dayExportMethod" />
        <vxe-column field="location" title="库位" min-width="140" />
        <vxe-column field="productionModel" title="生产型号" min-width="140" />
        <vxe-column field="customerCode" title="客户代码" min-width="110" />
        <vxe-column field="supplier" title="供应商" min-width="140" />
        <vxe-column field="fixtureType" title="测试架类型" min-width="160" :formatter="fixtureTypeFormatter" :export-method="fixtureTypeExportMethod" />
        <vxe-column field="fixturePoints" title="测试架点数" min-width="110" />
        <vxe-column field="lifeCount" title="使用寿命(次)" min-width="120" />
        <vxe-column field="alarmCount" title="预警次数" min-width="110" />
        <vxe-column field="fixtureStatus" title="状态" min-width="100" />
        <vxe-column field="usedCount" title="已使用次数" min-width="110" />
        <vxe-column field="remainCount" title="剩余次数" min-width="110" :formatter="remainFormatter" :export-method="remainExportMethod" />
        <vxe-column field="lastUsedTime" title="最后使用时间" min-width="165" :formatter="formatDateTimeCell" :export-method="lastUsedExportMethod" />
        <vxe-column field="lastMaintainTime" title="最后保养时间" min-width="165" :formatter="formatDateTimeCell" :export-method="lastMaintainExportMethod" />
        <vxe-column title="操作" width="130" fixed="right">
          <template #default="{ row }">
            <el-button v-if="row.fixtureStatus === '正常'" type="text" size="small" @click.stop="openRepair(row)">报修</el-button>
            <el-button v-if="row.fixtureStatus !== '已报废'" type="text" size="small" class="danger-text" @click.stop="confirmScrap(row)">报废</el-button>
          </template>
        </vxe-column>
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

    <!-- 报修弹窗 -->
    <el-dialog title="测试架报修" :visible.sync="repairDialog.visible" width="520px" append-to-body>
      <el-form ref="repairFormRef" :model="repairForm" :rules="repairRules" label-width="110px" size="small">
        <el-form-item label="库位">
          <el-input :value="repairDialog.row && repairDialog.row.location" disabled />
        </el-form-item>
        <el-form-item label="生产型号">
          <el-input :value="repairDialog.row && repairDialog.row.productionModel" disabled placeholder="无" />
        </el-form-item>
        <el-form-item label="异常发生时间" prop="abnormalTime">
          <el-date-picker v-model="repairForm.abnormalTime" type="date" value-format="yyyy-MM-dd" format="yyyy-MM-dd" placeholder="请选择异常发生时间" style="width:100%" />
        </el-form-item>
        <el-form-item label="异常描述" prop="abnormalDesc">
          <el-input v-model="repairForm.abnormalDesc" type="textarea" :rows="4" placeholder="请输入异常描述" />
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="repairDialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="repairDialog.saving" @click="confirmRepair">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { GetFixtureList, GetFixtureListExport, RepairFixture, ScrapFixture, GetDictionaryOptions } from './api'

const pad = (n) => String(n).padStart(2, '0')
const today = () => {
  const d = new Date()
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
}

const emptyQuery = () => ({
  applyNo: '',
  stockTimes: [],
  location: '',
  productionModel: '',
  fixtureStatus: '',
  customerCode: '',
  fixtureType: '',
  supplier: '',
  lastUsedTime: '',
  lastMaintainTime: ''
})

export default {
  name: 'TestFixtureManage',
  data() {
    return {
      loading: false,
      exporting: false,
      tableData: [],
      fixtureTypes: [],
      dicts: { fixtureType: {} },
      query: emptyQuery(),
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      repairDialog: { visible: false, saving: false, row: null },
      repairForm: { abnormalTime: today(), abnormalDesc: '' },
      repairRules: {
        abnormalTime: [{ required: true, message: '请选择异常发生时间', trigger: 'change' }],
        abnormalDesc: [{ required: true, message: '请输入异常描述', trigger: 'blur' }]
      }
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
    formatDayCell({ cellValue }) { return this.formatDate(cellValue, false) },
    dayExportMethod({ row }) { return this.formatDate(row.stockDate, false) },
    lastUsedExportMethod({ row }) { return this.formatDate(row.lastUsedTime, true) },
    lastMaintainExportMethod({ row }) { return this.formatDate(row.lastMaintainTime, true) },
    seqExportMethod({ row }) { return row._exportIndex },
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
    remainCount(row) {
      return Math.max(Number(row.lifeCount || 0) - Number(row.usedCount || 0), 0)
    },
    remainFormatter({ row }) { return this.remainCount(row) },
    remainExportMethod({ row }) { return this.remainCount(row) },
    // 列表与导出共用：补充剩余次数，保证两种数据源展示一致
    normalizeRows(rows) {
      return (rows || []).map(row => ({ ...row, remainCount: this.remainCount(row) }))
    },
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
        applyNo: q.applyNo,
        location: q.location,
        productionModel: q.productionModel,
        fixtureStatus: q.fixtureStatus,
        customerCode: q.customerCode,
        fixtureType: q.fixtureType,
        supplier: q.supplier,
        stockStartDate: (q.stockTimes || [])[0] || '',
        stockEndDate: (q.stockTimes || [])[1] || '',
        lastUsedTime: q.lastUsedTime || '',
        lastMaintainTime: q.lastMaintainTime || ''
      }
    },
    loadData() {
      this.loading = true
      GetFixtureList({
        ...this.buildQueryParams(),
        pageIndex: this.page.pageIndex,
        pageSize: this.page.pageSize
      }).then(res => {
        if (this.ok(res)) {
          this.tableData = this.normalizeRows(res.data.Datas)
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
      GetFixtureListExport(this.buildQueryParams()).then(res => {
        if (!this.ok(res)) {
          this.$message.error(this.msg(res))
          return
        }
        const rows = this.normalizeRows(res.data.Datas).map((row, index) => ({ ...row, _exportIndex: index + 1 }))
        if (!rows.length) {
          this.$message.warning('暂无数据导出')
          return
        }
        this.$refs.xTable.exportData({
          filename: '测试架清单',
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
    openRepair(row) {
      this.repairDialog = { visible: true, saving: false, row }
      this.repairForm = { abnormalTime: today(), abnormalDesc: '' }
      this.$nextTick(() => this.$refs.repairFormRef && this.$refs.repairFormRef.clearValidate())
    },
    confirmRepair() {
      this.$refs.repairFormRef.validate(async (valid) => {
        if (!valid) return
        this.repairDialog.saving = true
        const payload = {
          fixtureId: this.repairDialog.row.CID,
          abnormalTime: this.repairForm.abnormalTime,
          abnormalDesc: this.repairForm.abnormalDesc
        }
        try {
          const res = await RepairFixture(payload)
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.repairDialog.visible = false
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error('报修失败')
        } finally {
          this.repairDialog.saving = false
        }
      })
    },
    confirmScrap(row) {
      this.$confirm(`是否确认将库位「${row.location}」生产型号「${row.productionModel || '无型号'}」的测试架设置为报废？`, '提示', { type: 'warning' }).then(async () => {
        try {
          const res = await ScrapFixture({ fixtureId: row.CID })
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error('报废失败')
        }
      }).catch(() => {})
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss" scoped>
.test-fixture-manage {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 140px; margin-right: 8px; }
  .query-date { width: 240px; margin-right: 8px; }
  .query-date-single { width: 150px; margin-right: 8px; }
  .query-select { width: 160px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
  .danger-text { color: #f56c6c; }
}
</style>
