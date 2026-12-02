<template>
  <div class="test-fixture-manage">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-input
          v-model.trim="query.productionModel"
          size="small"
          clearable
          placeholder="生产型号"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-input
          v-model.trim="query.location"
          size="small"
          clearable
          placeholder="库位"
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
          v-model.trim="query.applyNo"
          size="small"
          clearable
          placeholder="申请单号"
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
        <vxe-column type="seq" width="60" title="序号" :export-method="seqExportMethod" />
        <vxe-column field="productionModel" title="生产型号" min-width="140" />
        <vxe-column field="location" title="库位" min-width="140" />
        <vxe-column field="stockDate" title="入库日期" min-width="120" :formatter="formatDayCell" :export-method="dayExportMethod" />
        <vxe-column field="applyNo" title="申请单号" min-width="180" />
        <vxe-column field="customerCode" title="客户代码" min-width="110" />
        <vxe-column field="supplier" title="供应商" min-width="140" />
        <vxe-column field="fixtureType" title="测试架类型" min-width="160" :formatter="fixtureTypeFormatter" :export-method="fixtureTypeExportMethod" />
        <vxe-column field="fixturePoints" title="测试架点数" min-width="110" />
        <vxe-column field="lifeCount" title="使用寿命(次)" min-width="120" />
        <vxe-column field="alarmCount" title="预警次数" min-width="110" />
        <vxe-column field="fixtureStatus" title="状态" min-width="100" />
        <vxe-column field="usedCount" title="已使用次数" min-width="110" />
        <vxe-column field="remainCount" title="剩余次数" min-width="110" :formatter="remainFormatter" :export-method="remainExportMethod" />
        <vxe-column title="操作" width="180" fixed="right">
          <template #default="{ row }">
            <el-button type="text" size="small" @click.stop="openEdit(row)">编辑</el-button>
            <el-button type="text" size="small" class="danger-text" @click.stop="confirmDelete(row)">删除</el-button>
            <el-button type="text" size="small" @click.stop="openReport(row)">检验报告</el-button>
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

    <!-- 编辑入库记录弹窗 -->
    <el-dialog title="编辑入库记录" :visible.sync="editDialog.visible" width="640px" append-to-body>
      <el-form ref="editFormRef" :model="editForm" :rules="editRules" label-width="130px" size="small">
        <el-row :gutter="12">
          <el-col :span="12">
            <el-form-item label="入库日期" prop="stockDate">
              <el-date-picker v-model="editForm.stockDate" type="date" value-format="yyyy-MM-dd" format="yyyy-MM-dd" placeholder="请选择入库日期" style="width:100%" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="库位" prop="location">
              <el-input v-model="editForm.location" placeholder="请输入库位" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="生产型号" prop="productionModel">
              <el-input v-model="editForm.productionModel" disabled />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="客户代码" prop="customerCode">
              <el-input v-model="editForm.customerCode" disabled />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="供应商" prop="supplier">
              <el-select v-model="editForm.supplier" placeholder="请选择供应商" style="width:100%">
                <el-option v-for="option in supplierOptions" :key="option.value" :label="option.label" :value="option.value" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="测试架类型" prop="fixtureType">
              <el-select v-model="editForm.fixtureType" disabled placeholder="根据申请单自动带出" style="width:100%">
                <el-option v-for="option in fixtureTypes" :key="option.value" :label="option.label" :value="option.value" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="测试架点数" prop="fixturePoints">
              <el-input v-model="editForm.fixturePoints" placeholder="请输入正整数" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="使用寿命(次)" prop="lifeCount">
              <el-input v-model="editForm.lifeCount" placeholder="请输入正整数" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="报警次数" prop="alarmCount">
              <el-input v-model="editForm.alarmCount" placeholder="请输入正整数" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="验收报告">
              <el-upload
                action="#"
                multiple
                :auto-upload="false"
                :on-change="onFileChange"
                :on-remove="onFileRemove"
                :file-list="fileList"
                list-type="picture-card"
              >
                <i slot="default" class="el-icon-plus"></i>
              </el-upload>
              <div class="el-upload__tip">可保留、删除已上传的检验报告，或继续上传新的文件，保存时统一同步。</div>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="editDialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="editDialog.saving" @click="confirmEdit">确认</el-button>
      </div>
    </el-dialog>

    <!-- 检验报告弹窗 -->
    <el-dialog title="检验报告" :visible.sync="reportDialog.visible" width="760px" append-to-body>
      <el-table v-loading="reportDialog.loading" :data="reportList" border size="small" height="360">
        <el-table-column label="操作" width="140" align="center" fixed="left">
          <template #default="{ row }">
            <el-button type="text" size="small" @click="downloadReport(row)">下载</el-button>
            <el-button type="text" size="small" @click="previewReport(row)">预览</el-button>
          </template>
        </el-table-column>
        <el-table-column type="index" label="序号" width="60" align="center" />
        <el-table-column prop="fileName" label="附件名称" min-width="220" show-overflow-tooltip />
        <el-table-column prop="fileExtension" label="附件类型" width="110" align="center" />
        <el-table-column label="附件大小" width="120" align="center">
          <template #default="{ row }">{{ formatFileSize(row.fileSize) }}</template>
        </el-table-column>
        <el-table-column label="上传时间" width="170" align="center">
          <template #default="{ row }">{{ formatDate(row.createdTime, true) }}</template>
        </el-table-column>
      </el-table>
      <div slot="footer">
        <el-button size="small" @click="reportDialog.visible = false">关闭</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  GetFixtureList,
  GetFixtureListExport,
  UpdateFixtureStock,
  DeleteFixtureStock,
  GetAcceReportList,
  UploadAcceReport,
  GetSupplierOptions,
  GetDictionaryOptions
} from './api'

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
  supplier: ''
})

const emptyEditForm = () => ({
  stockDate: today(),
  location: '',
  productionModel: '',
  customerCode: '',
  supplier: '',
  fixtureType: '',
  fixturePoints: '',
  lifeCount: '',
  alarmCount: ''
})

export default {
  name: 'TestFixtureStockInRecord',
  data() {
    const intRule = (msg) => (rule, value, cb) => {
      if (value === '' || value == null) return cb(new Error(msg))
      if (!/^[1-9]\d*$/.test(String(value))) return cb(new Error('须为正整数'))
      cb()
    }
    return {
      loading: false,
      exporting: false,
      tableData: [],
      fixtureTypes: [],
      dicts: { fixtureType: {} },
      query: emptyQuery(),
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      supplierOptions: [],
      editDialog: { visible: false, saving: false, row: null },
      editForm: emptyEditForm(),
      fileList: [],
      reportDialog: { visible: false, loading: false, row: null },
      reportList: [],
      editRules: {
        stockDate: [{ required: true, message: '请选择入库日期', trigger: 'change' }],
        location: [{ required: true, message: '请输入库位', trigger: 'blur' }],
        supplier: [{ required: true, message: '请选择供应商', trigger: 'change' }],
        fixturePoints: [{ required: true, validator: intRule('请输入测试架点数'), trigger: 'blur' }],
        lifeCount: [{ required: true, validator: intRule('请输入使用寿命'), trigger: 'blur' }],
        alarmCount: [{ required: true, validator: intRule('请输入报警次数'), trigger: 'blur' }]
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
    formatDayCell({ cellValue }) { return this.formatDate(cellValue, false) },
    dayExportMethod({ row }) { return this.formatDate(row.stockDate, false) },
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
      GetSupplierOptions().then(res => {
        if (this.ok(res)) this.supplierOptions = res.data.Datas || []
      }).catch(() => {})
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
        stockEndDate: (q.stockTimes || [])[1] || ''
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
    onFileChange(file, fileList) { this.fileList = fileList },
    onFileRemove(file, fileList) { this.fileList = fileList },
    async uploadAcceReports() {
      const files = this.fileList || []
      const reports = await Promise.all(files.map(async (file) => {
        if (file.CFILE_PATH) {
          return {
            CFILE_PATH: file.CFILE_PATH,
            CFILENAME: file.CFILENAME || file.name,
            CFILE_SIZE: file.CFILE_SIZE || null,
            CFILE_EXTENSION: file.CFILE_EXTENSION || ''
          }
        }
        const formData = new FormData()
        formData.append('formFile', file.raw)
        const res = await UploadAcceReport(formData)
        if (!this.ok(res)) throw new Error(this.msg(res))
        const data = (res.data && res.data.Datas) || {}
        return {
          CFILE_PATH: data.CFILE_PATH,
          CFILENAME: data.CFILENAME || file.name,
          CFILE_SIZE: data.CFILE_SIZE || (file.raw ? file.raw.size : null),
          CFILE_EXTENSION: data.CFILE_EXTENSION || ''
        }
      }))
      return reports.filter(x => x.CFILE_PATH)
    },
    async openEdit(row) {
      this.editDialog = { visible: true, saving: false, row }
      this.fileList = []
      this.editForm = {
        ...emptyEditForm(),
        stockDate: this.formatDate(row.stockDate, false) || today(),
        location: row.location || '',
        productionModel: row.productionModel || '',
        customerCode: row.customerCode || '',
        supplier: row.supplierCode || '',
        fixtureType: row.fixtureType || '',
        fixturePoints: row.fixturePoints != null ? row.fixturePoints : '',
        lifeCount: row.lifeCount != null ? row.lifeCount : '',
        alarmCount: row.alarmCount != null ? row.alarmCount : ''
      }
      this.$nextTick(() => this.$refs.editFormRef && this.$refs.editFormRef.clearValidate())
      try {
        const res = await GetAcceReportList({ stockId: row.CID })
        if (this.ok(res)) {
          this.fileList = (res.data.Datas || []).map(item => ({
            name: item.fileName,
            url: item.filePath,
            CFILE_PATH: item.filePath,
            CFILENAME: item.fileName,
            CFILE_SIZE: item.fileSize,
            CFILE_EXTENSION: item.fileExtension
          }))
        }
      } catch (e) {}
    },
    confirmEdit() {
      this.$refs.editFormRef.validate(async (valid) => {
        if (!valid) return
        this.editDialog.saving = true
        try {
          const acceReports = await this.uploadAcceReports()
          const payload = {
            CID: this.editDialog.row.CID,
            stockDate: this.editForm.stockDate,
            location: this.editForm.location,
            supplier: this.editForm.supplier,
            fixturePoints: Number(this.editForm.fixturePoints),
            lifeCount: Number(this.editForm.lifeCount),
            alarmCount: Number(this.editForm.alarmCount),
            acceReports
          }
          const res = await UpdateFixtureStock(payload)
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.editDialog.visible = false
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error(e && e.message ? e.message : '编辑失败')
        } finally {
          this.editDialog.saving = false
        }
      })
    },
    confirmDelete(row) {
      this.$confirm(`是否确认删除库位「${row.location}」生产型号「${row.productionModel || '无型号'}」的入库记录？删除后不可恢复。`, '提示', { type: 'warning' }).then(async () => {
        try {
          const res = await DeleteFixtureStock({ CID: row.CID })
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error('删除失败')
        }
      }).catch(() => {})
    },
    async openReport(row) {
      this.reportDialog = { visible: true, loading: true, row }
      this.reportList = []
      try {
        const res = await GetAcceReportList({ stockId: row.CID })
        if (this.ok(res)) {
          this.reportList = res.data.Datas || []
        } else {
          this.$message.error(this.msg(res))
        }
      } catch (e) {
        this.$message.error('查询检验报告失败')
      } finally {
        this.reportDialog.loading = false
      }
    },
    formatFileSize(size) {
      const bytes = Number(size)
      if (!bytes || bytes <= 0) return '-'
      if (bytes < 1024) return `${bytes} B`
      if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`
      return `${(bytes / 1024 / 1024).toFixed(2)} MB`
    },
    downloadReport(row) {
      if (!row.filePath) {
        this.$message.warning('附件地址不可用')
        return
      }
      const link = document.createElement('a')
      link.href = row.filePath
      link.download = row.fileName || ''
      link.target = '_blank'
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
    },
    previewReport(row) {
      if (!row.filePath) {
        this.$message.warning('附件地址不可用')
        return
      }
      window.open(row.filePath, '_blank', 'noopener')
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
  .query-select { width: 160px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
  .danger-text { color: #f56c6c; }
}
</style>
