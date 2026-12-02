<template>
  <div class="test-fixture-repair">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-input
          v-model.trim="query.reportUser"
          size="small"
          clearable
          placeholder="报修人"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-date-picker
          v-model="query.repairTimes"
          size="small"
          type="daterange"
          range-separator="至"
          start-placeholder="报修开始日期"
          end-placeholder="报修结束日期"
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
          v-model="query.fixStatus"
          size="small"
          clearable
          placeholder="维修状态"
          class="query-select"
        >
          <el-option label="未维修" value="未维修" />
          <el-option label="已维修" value="已维修" />
        </el-select>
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
        <vxe-column type="seq" width="60" title="序号" :export-method="seqExportMethod" />
        <vxe-column field="location" title="库位" min-width="140" fixed="left" />
        <vxe-column field="productionModel" title="生产型号" min-width="150" />
        <vxe-column field="reportUser" title="报修人" min-width="110" />
        <vxe-column field="reportTime" title="报修时间" min-width="165" :formatter="formatDateTimeCell" :export-method="reportTimeExportMethod" />
        <vxe-column field="abnormalDesc" title="异常描述" min-width="240" />
        <vxe-column field="fixStatus" title="维修状态" min-width="110" />
        <vxe-column field="fixUser" title="维修人" min-width="110" />
        <vxe-column field="fixTime" title="维修时间" min-width="165" :formatter="formatDateTimeCell" :export-method="fixTimeExportMethod" />
        <vxe-column field="abnormalReason" title="异常原因" min-width="240" />
        <vxe-column field="handleMeasure" title="处理措施" min-width="240" />
        <vxe-column title="操作" width="100" fixed="right">
          <template #default="{ row }">
            <el-button v-if="row.fixStatus !== '已维修'" type="text" size="small" @click.stop="openFix(row)">维修</el-button>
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

    <!-- 维修弹窗 -->
    <el-dialog title="测试架维修" custom-class="fixture-repair-dialog" :visible.sync="fixDialog.visible" width="560px" append-to-body>
      <el-form ref="fixFormRef" :model="fixForm" :rules="fixRules" label-width="100px" size="small">
        <el-form-item label="异常描述">
          <el-input :value="fixDialog.row && fixDialog.row.abnormalDesc" type="textarea" :rows="3" disabled placeholder="无" />
        </el-form-item>
        <el-form-item label="异常原因" prop="abnormalReason">
          <el-input v-model="fixForm.abnormalReason" type="textarea" :rows="4" placeholder="请输入异常原因" />
        </el-form-item>
        <el-form-item label="处理措施" prop="handleMeasure">
          <el-input v-model="fixForm.handleMeasure" type="textarea" :rows="4" placeholder="请输入处理措施" />
        </el-form-item>
        <div class="fixture-count-row">
          <el-form-item label="使用寿命">
            <el-input :value="fixForm.lifeCount" disabled />
          </el-form-item>
          <el-form-item label="已使用次数" prop="usedCount">
            <el-input-number v-model="fixForm.usedCount" :min="0" :precision="0" :controls="false" placeholder="请输入已使用次数" />
          </el-form-item>
        </div>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="fixDialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="fixDialog.saving" @click="confirmFix">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { GetRepairList, GetRepairListExport, FinishRepair } from './api'

const emptyQuery = () => ({
  reportUser: '',
  repairTimes: [],
  location: '',
  productionModel: '',
  fixStatus: '未维修'
})

export default {
  name: 'TestFixtureRepair',
  data() {
    return {
      loading: false,
      exporting: false,
      tableData: [],
      query: emptyQuery(),
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      fixDialog: { visible: false, saving: false, row: null },
      fixForm: { abnormalReason: '', handleMeasure: '', lifeCount: null, usedCount: null },
      fixRules: {
        abnormalReason: [{ required: true, message: '请输入异常原因', trigger: 'blur' }],
        handleMeasure: [{ required: true, message: '请输入处理措施', trigger: 'blur' }],
        usedCount: [{ required: true, message: '请输入已使用次数', trigger: 'change' }]
      }
    }
  },
  created() {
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
    reportTimeExportMethod({ row }) { return this.formatDate(row.reportTime, true) },
    fixTimeExportMethod({ row }) { return this.formatDate(row.fixTime, true) },
    seqExportMethod({ row }) { return row._exportIndex },
    buildQueryParams() {
      const q = this.query
      return {
        reportUser: q.reportUser,
        location: q.location,
        productionModel: q.productionModel,
        fixStatus: q.fixStatus,
        repairStartDate: (q.repairTimes || [])[0] || '',
        repairEndDate: (q.repairTimes || [])[1] || ''
      }
    },
    loadData() {
      this.loading = true
      GetRepairList({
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
      // 重置后恢复默认：仅显示未维修
      this.query = emptyQuery()
      this.page.pageIndex = 1
      this.loadData()
    },
    // 导出全部符合查询条件的数据（不受分页限制），由后端一次性返回后前端生成 Excel
    exportList() {
      this.exporting = true
      GetRepairListExport(this.buildQueryParams()).then(res => {
        if (!this.ok(res)) {
          this.$message.error(this.msg(res))
          return
        }
        const rows = (res.data.Datas || []).map((row, index) => ({ ...row, _exportIndex: index + 1 }))
        if (!rows.length) {
          this.$message.warning('暂无数据导出')
          return
        }
        this.$refs.xTable.exportData({
          filename: '测试架维修记录',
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
    openFix(row) {
      this.fixDialog = { visible: true, saving: false, row }
      this.fixForm = {
        abnormalReason: row.abnormalReason || '',
        handleMeasure: row.handleMeasure || '',
        lifeCount: row.lifeCount,
        usedCount: row.usedCount
      }
      this.$nextTick(() => this.$refs.fixFormRef && this.$refs.fixFormRef.clearValidate())
    },
    confirmFix() {
      this.$refs.fixFormRef.validate(async (valid) => {
        if (!valid) return
        this.fixDialog.saving = true
        try {
          const res = await FinishRepair({
            repairId: this.fixDialog.row.CID,
            abnormalReason: this.fixForm.abnormalReason,
            handleMeasure: this.fixForm.handleMeasure,
            usedCount: this.fixForm.usedCount
          })
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.fixDialog.visible = false
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error('维修失败')
        } finally {
          this.fixDialog.saving = false
        }
      })
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss">
.test-fixture-repair {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 150px; margin-right: 8px; }
  .query-date { width: 300px; margin-right: 8px; }
  .query-select { width: 150px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
}
.fixture-repair-dialog .fixture-count-row { display: flex; flex-wrap: nowrap; width: 100%; }
.fixture-repair-dialog .fixture-count-row > .el-form-item { flex: 0 0 50%; width: 50%; min-width: 0; box-sizing: border-box; padding-right: 12px; }
.fixture-repair-dialog .fixture-count-row > .el-form-item:last-child { padding-right: 0; padding-left: 12px; }
.fixture-repair-dialog .fixture-count-row .el-form-item__content { min-width: 0; }
.fixture-repair-dialog .fixture-count-row .el-input,
.fixture-repair-dialog .fixture-count-row .el-input-number { width: 100%; }
</style>
