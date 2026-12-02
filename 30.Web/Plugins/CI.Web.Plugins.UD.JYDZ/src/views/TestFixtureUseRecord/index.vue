<template>
  <div class="test-fixture-use-record">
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
          v-model="query.useTimes"
          size="small"
          type="daterange"
          range-separator="至"
          start-placeholder="使用开始日期"
          end-placeholder="使用结束日期"
          value-format="yyyy-MM-dd"
          class="query-date"
        />
        <el-button type="primary" size="small" icon="el-icon-search" @click="search">查询</el-button>
        <el-button size="small" icon="el-icon-refresh" @click="refresh">重置</el-button>
        <el-button type="primary" size="small" icon="el-icon-plus" @click="openAdd">新增</el-button>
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
        <vxe-column field="location" title="库位" min-width="150" fixed="left" />
        <vxe-column field="productionModel" title="生产型号" min-width="150" />
        <vxe-column field="useUser" title="使用人" min-width="120" />
        <vxe-column field="useCount" title="使用次数" min-width="110" />
        <vxe-column field="useDate" title="使用日期" min-width="165" :formatter="formatDateTimeCell" :export-method="useDateExportMethod" />
        <vxe-column title="操作" width="130" fixed="right">
          <template #default="{ row }">
            <el-button type="text" size="small" @click.stop="openEdit(row)">编辑</el-button>
            <el-button type="text" size="small" class="danger-text" @click.stop="removeRow(row)">删除</el-button>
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

    <!-- 新增 / 编辑：字段少，弹窗窄，一行一个字段 -->
    <el-dialog :title="dialog.title" :visible.sync="dialog.visible" width="420px" append-to-body>
      <el-form ref="formRef" :model="form" :rules="rules" label-width="90px" size="small">
        <el-form-item label="库位号" prop="location">
          <el-input
            v-model.trim="form.location"
            placeholder="请输入库位号"
            @input="onLocationInput"
            @blur="checkLocation"
            @keyup.enter.native="checkLocation"
          />
        </el-form-item>
        <el-form-item label="生产型号" prop="productionModel">
          <el-select
            v-model="form.productionModel"
            placeholder="请选择生产型号"
            clearable
            style="width:100%"
            @change="onProductionModelChange"
          >
            <el-option
              v-for="item in locationFixtures"
              :key="item.fixtureId"
              :label="(item.productionModel || '无型号') + (item.fixtureStatus === '正常' ? '' : '（' + item.fixtureStatus + '）')"
              :value="item.productionModel || ''"
              :disabled="item.fixtureStatus !== '正常'"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="使用次数" prop="useCount">
          <el-input
            :value="form.useCount"
            placeholder="请输入大于0的正整数"
            @input="onUseCountInput"
          />
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="dialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="saving" @click="saveForm">确定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { GetUseRecordList, GetUseRecordListExport, AddUseRecord, UpdateUseRecord, DeleteUseRecord, GetLocationFixtureInfo } from './api'

const emptyQuery = () => ({ location: '', productionModel: '', useTimes: [] })
const emptyForm = () => ({ CID: 0, location: '', productionModel: '', useCount: '' })

export default {
  name: 'TestFixtureUseRecord',
  data() {
    return {
      loading: false,
      exporting: false,
      saving: false,
      tableData: [],
      query: emptyQuery(),
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      dialog: { visible: false, title: '新增使用记录', isAdd: true },
      warnedFixtures: [],
      locationFixtures: [],
      form: emptyForm(),
      rules: {
        location: [{ required: true, message: '请输入库位号', trigger: 'blur' }],
        productionModel: [{ required: true, message: '请选择生产型号', trigger: 'change' }],
        useCount: [
          { required: true, message: '请输入使用次数', trigger: 'blur' },
          { pattern: /^[1-9]\d*$/, message: '使用次数必须为大于0的正整数', trigger: 'blur' }
        ]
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
    useDateExportMethod({ row }) { return this.formatDate(row.useDate, true) },
    seqExportMethod({ row }) { return row._exportIndex },
    buildQueryParams() {
      const q = this.query
      return {
        location: q.location,
        productionModel: q.productionModel,
        startDate: (q.useTimes || [])[0] || '',
        endDate: (q.useTimes || [])[1] || ''
      }
    },
    loadData() {
      this.loading = true
      GetUseRecordList({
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
      GetUseRecordListExport(this.buildQueryParams()).then(res => {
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
          filename: '测试架使用记录',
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
    openAdd() {
      this.dialog = { visible: true, title: '新增使用记录', isAdd: true }
      this.warnedFixtures = []
      this.locationFixtures = []
      this.form = emptyForm()
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    openEdit(row) {
      this.dialog = { visible: true, title: '编辑使用记录', isAdd: false }
      this.warnedFixtures = []
      this.locationFixtures = []
      this.form = {
        CID: row.CID,
        location: row.location || '',
        productionModel: row.productionModel || '',
        useCount: row.useCount == null ? '' : String(row.useCount)
      }
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
      // 编辑时静默加载库位上的测试架，保证生产型号下拉有可选项
      this.loadLocationFixtures(true)
    },
    // 使用次数只允许输入大于0的正整数
    onUseCountInput(value) {
      this.form.useCount = String(value == null ? '' : value).replace(/[^\d]/g, '').replace(/^0+/, '')
    },
    // 库位变化后清空已选生产型号，避免残留上一个库位的型号
    onLocationInput() {
      this.locationFixtures = []
      this.form.productionModel = ''
    },
    // 加载库位上的测试架，作为生产型号下拉选项；只有一个状态正常时自动选中
    loadLocationFixtures(silent) {
      const location = String(this.form.location || '').trim()
      this.locationFixtures = []
      if (!location) return Promise.resolve(null)
      return GetLocationFixtureInfo({ location }).then(res => {
        if (!this.ok(res)) {
          if (!silent) this.$message.warning(this.msg(res))
          return null
        }
        const info = res.data.Datas || {}
        this.locationFixtures = info.fixtures || []
        const normals = this.locationFixtures.filter(x => x.fixtureStatus === '正常')
        if (normals.length === 1 && !this.form.productionModel) {
          this.form.productionModel = normals[0].productionModel || ''
        }
        return info
      }).catch(() => {
        if (!silent) this.$message.warning('库位校验失败，请稍后重试')
        return null
      })
    },
    // 库位失焦/回车：校验库位是否关联状态正常的测试架，并提示需要按生产型号选择
    checkLocation() {
      const location = String(this.form.location || '').trim()
      if (!location) return
      this.loadLocationFixtures(false).then(info => {
        if (!info) return
        const normals = this.locationFixtures.filter(x => x.fixtureStatus === '正常')
        if (!normals.length) {
          const text = info.fixtureStatus
            ? `库位[${location}]的测试架状态为[${info.fixtureStatus}]，请确认库位是否正确`
            : `库位[${location}]未关联测试架，请确认库位是否正确`
          this.$message.warning(text)
          return
        }
        if (normals.length > 1 && !this.form.productionModel) {
          this.$message.info(`库位[${location}]存在多个测试架，请选择生产型号`)
          return
        }
        this.warnSelectedFixture()
      })
    },
    onProductionModelChange() {
      this.warnSelectedFixture()
    },
    // 已使用次数超过预警次数时仅提示，不阻断保存
    warnSelectedFixture() {
      const location = String(this.form.location || '').trim()
      const model = String(this.form.productionModel || '').trim()
      const fixture = this.locationFixtures.find(x => String(x.productionModel || '').trim() === model)
      if (!fixture || fixture.fixtureStatus !== '正常') return
      const key = `${location}|${model}`
      if (this.warnedFixtures.includes(key)) return
      if (Number(fixture.usedCount) > Number(fixture.alarmCount)) {
        this.warnedFixtures.push(key)
        this.$alert(
          `库位[${location}]生产型号[${model || '无型号'}]的测试架已使用次数(${fixture.usedCount})已超过预警次数(${fixture.alarmCount})，请注意`,
          '预警提示',
          { type: 'warning' }
        ).catch(() => {})
      }
    },
    saveForm() {
      this.$refs.formRef.validate(async (valid) => {
        if (!valid) return
        const payload = {
          CID: this.form.CID || 0,
          location: String(this.form.location || '').trim(),
          productionModel: String(this.form.productionModel || '').trim(),
          useCount: Number(this.form.useCount)
        }
        if (!payload.productionModel) {
          this.$message.warning('请选择生产型号')
          return
        }
        if (!(payload.useCount > 0)) {
          this.$message.warning('使用次数必须为大于0的正整数')
          return
        }
        this.saving = true
        try {
          const api = this.dialog.isAdd ? AddUseRecord : UpdateUseRecord
          const res = await api(payload)
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.dialog.visible = false
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error('保存失败')
        } finally {
          this.saving = false
        }
      })
    },
    removeRow(row) {
      this.$confirm(`是否确认删除库位「${row.location}」生产型号「${row.productionModel || '无型号'}」的这条使用记录？删除后测试架已使用次数将同步扣减。`, '提示', { type: 'warning' }).then(async () => {
        try {
          const res = await DeleteUseRecord({ CID: row.CID })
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
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss" scoped>
.test-fixture-use-record {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 150px; margin-right: 8px; }
  .query-date { width: 300px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
  .danger-text { color: #f56c6c; }
}
</style>
