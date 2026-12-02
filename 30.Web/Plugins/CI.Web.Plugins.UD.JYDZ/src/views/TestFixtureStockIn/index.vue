<template>
  <div class="test-fixture-stock-in">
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
          v-model.trim="query.applyUserName"
          size="small"
          clearable
          placeholder="申请人"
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
        <el-input
          v-model.trim="query.prodNo"
          size="small"
          clearable
          placeholder="生产型号"
          class="query-input"
          @keyup.enter.native="search"
        />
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
        <vxe-column field="applyNo" title="申请单号" min-width="180" />
        <vxe-column field="applyUserName" title="申请人" min-width="100" />
        <vxe-column field="applyTime" title="申请时间" min-width="165" :formatter="formatDateTimeCell" />
        <vxe-column field="prodNo" title="生产型号" min-width="150" />
        <vxe-column field="customerCode" title="客户代码" min-width="110" />
        <vxe-column field="boardThickness" title="成品板厚(mm)" min-width="120" />
        <vxe-column field="provideItems" title="骏亚电子提供" min-width="180" :formatter="provideFormatter" />
        <vxe-column field="testPoints" title="测试点数" min-width="100" />
        <vxe-column field="unitCount" title="一次测试单元数(套)" min-width="150" />
        <vxe-column field="orderArea" title="订单面积(㎡)" min-width="120" />
        <vxe-column field="existFixtureCount" title="现有测试架套数" min-width="130" />
        <vxe-column field="applicationType" title="申请类型" min-width="110" :formatter="applicationTypeFormatter" />
        <vxe-column field="deliveryDate" title="交期" min-width="120" :formatter="formatDayCell" />
        <vxe-column field="fixtureType" title="测试架类型" min-width="160" :formatter="fixtureTypeFormatter" />
        <vxe-column title="操作" width="100" fixed="right">
          <template #default="{ row }">
            <el-button type="text" size="small" @click.stop="openStockIn(row)">入库</el-button>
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

    <!-- 入库弹窗 -->
    <el-dialog title="测试架入库" :visible.sync="stockDialog.visible" width="640px" append-to-body>
      <el-form ref="stockFormRef" :model="stockForm" :rules="stockRules" label-width="130px" size="small">
        <el-row :gutter="12">
          <el-col :span="12">
            <el-form-item label="入库日期" prop="stockDate">
              <el-date-picker v-model="stockForm.stockDate" type="date" value-format="yyyy-MM-dd" format="yyyy-MM-dd" placeholder="请选择入库日期" style="width:100%" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="库位" prop="location">
              <el-input v-model="stockForm.location" placeholder="请输入库位" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="生产型号" prop="productionModel">
              <el-input v-model="stockForm.productionModel" disabled placeholder="根据申请单自动带出" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="客户代码" prop="customerCode">
              <el-input v-model="stockForm.customerCode" disabled placeholder="根据申请单自动带出" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="供应商" prop="supplier">
              <el-select v-model="stockForm.supplier" placeholder="请选择供应商" style="width:100%">
                <el-option v-for="option in supplierOptions" :key="option.value" :label="option.label" :value="option.value" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="测试架类型" prop="fixtureType">
              <el-select v-model="stockForm.fixtureType" disabled placeholder="根据申请单自动带出" style="width:100%">
                <el-option v-for="option in fixtureTypes" :key="option.value" :label="option.label" :value="option.value" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="测试架点数" prop="fixturePoints">
              <el-input v-model="stockForm.fixturePoints" placeholder="请输入正整数" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="使用寿命(次)" prop="lifeCount">
              <el-input v-model="stockForm.lifeCount" placeholder="请输入正整数" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="报警次数" prop="alarmCount">
              <el-input v-model="stockForm.alarmCount" placeholder="请输入正整数" />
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
              <div class="el-upload__tip">支持上传多个文件，保存时统一上传并关联到本次入库记录。</div>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="stockDialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="stockDialog.saving" @click="confirmStockIn">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  GetStockInApplies,
  GetStockInAppliesExport,
  AddFixtureStock,
  GetSupplierOptions,
  GetDictionaryOptions,
  UploadAcceReport
} from './api'

const pad = (n) => String(n).padStart(2, '0')
const today = () => {
  const d = new Date()
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
}

const emptyStockForm = () => ({
  stockDate: today(),
  location: '',
  productionModel: '',
  customerCode: '',
  supplier: '',
  fixtureType: '',
  fixturePoints: '',
  lifeCount: 200000,
  alarmCount: 180000
})

export default {
  name: 'TestFixtureStockIn',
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
      supplierOptions: [],
      dicts: { applyType: {}, fixtureType: {}, provide: {} },
      query: { applyNo: '', applyUserName: '', applyTimes: [], prodNo: '', customerCode: '', fixtureType: '' },
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      stockDialog: { visible: false, saving: false, row: null },
      stockForm: emptyStockForm(),
      fileList: [],
      stockRules: {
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
    toMap(options) {
      return (options || []).reduce((map, item) => {
        map[item.value] = item.label
        return map
      }, {})
    },
    dictName(key, code) {
      if (code == null || code === '') return ''
      const map = this.dicts[key] || {}
      return map[code] != null ? map[code] : String(code)
    },
    applicationTypeFormatter({ cellValue }) { return this.dictName('applyType', cellValue) },
    provideFormatter({ cellValue }) { return this.dictName('provide', cellValue) },
    fixtureTypeFormatter({ cellValue }) { return this.dictName('fixtureType', cellValue) },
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
    seqExportMethod({ row }) { return row._exportIndex },
    loadOptions() {
      Promise.all([
        GetSupplierOptions().then(res => {
          this.supplierOptions = this.ok(res) ? (res.data.Datas || []) : []
        }),
        GetDictionaryOptions('TestFixtureType').then(res => {
          this.fixtureTypes = this.ok(res) ? (res.data.Datas || []) : []
          this.dicts.fixtureType = this.toMap(this.fixtureTypes)
        }),
        GetDictionaryOptions('TestFixtureApplyType').then(res => {
          this.dicts.applyType = this.ok(res) ? this.toMap(res.data.Datas) : {}
        }),
        GetDictionaryOptions('JYDZProvide').then(res => {
          this.dicts.provide = this.ok(res) ? this.toMap(res.data.Datas) : {}
        })
      ])
    },
    buildQueryParams() {
      return {
        applyNo: this.query.applyNo,
        applyUserName: this.query.applyUserName,
        prodNo: this.query.prodNo,
        customerCode: this.query.customerCode,
        fixtureType: this.query.fixtureType,
        startDate: this.query.applyTimes && this.query.applyTimes[0] ? this.query.applyTimes[0] : '',
        endDate: this.query.applyTimes && this.query.applyTimes[1] ? this.query.applyTimes[1] : ''
      }
    },
    loadData() {
      this.loading = true
      GetStockInApplies({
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
      this.query = { applyNo: '', applyUserName: '', applyTimes: [], prodNo: '', customerCode: '', fixtureType: '' }
      this.page.pageIndex = 1
      this.loadData()
    },
    openStockIn(row) {
      this.stockDialog = { visible: true, saving: false, row }
      this.fileList = []
      this.stockForm = {
        ...emptyStockForm(),
        productionModel: row.prodNo || '',
        customerCode: row.customerCode || '',
        fixtureType: row.fixtureType || '',
        fixturePoints: row.testPoints != null ? row.testPoints : ''
      }
      this.$nextTick(() => this.$refs.stockFormRef && this.$refs.stockFormRef.clearValidate())
    },
    onFileChange(file, fileList) {
      this.fileList = fileList
    },
    onFileRemove(file, fileList) {
      this.fileList = fileList
    },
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
    confirmStockIn() {
      this.$refs.stockFormRef.validate(async (valid) => {
        if (!valid) return
        this.stockDialog.saving = true
        try {
          const acceReports = await this.uploadAcceReports()
          const payload = {
            applyId: this.stockDialog.row.CID,
            stockDate: this.stockForm.stockDate,
            location: this.stockForm.location,
            supplier: this.stockForm.supplier,
            fixturePoints: Number(this.stockForm.fixturePoints),
            lifeCount: Number(this.stockForm.lifeCount),
            alarmCount: Number(this.stockForm.alarmCount),
            acceReports
          }
          const res = await AddFixtureStock(payload)
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.stockDialog.visible = false
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error(e && e.message ? e.message : '入库失败')
        } finally {
          this.stockDialog.saving = false
        }
      })
    },
    exportList() {
      this.exporting = true
      GetStockInAppliesExport(this.buildQueryParams()).then(res => {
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
          filename: '测试架入库',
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
.test-fixture-stock-in {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 160px; margin-right: 8px; }
  .query-date { width: 300px; margin-right: 8px; }
  .query-select { width: 180px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
}
</style>
