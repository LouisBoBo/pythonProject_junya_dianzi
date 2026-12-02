<template>
  <div class="abnormal-data">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-date-picker
          v-model="query.times"
          size="small"
          type="daterange"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          value-format="yyyy-MM-dd"
          class="query-date"
        />
        <el-select
          v-model="query.abnormalType"
          size="small"
          clearable
          placeholder="异常类型"
          class="query-select"
        >
          <el-option label="设备异常" :value="0" />
          <el-option label="药水异常" :value="1" />
        </el-select>
        <el-select
          v-model="query.handleState"
          size="small"
          clearable
          placeholder="处理状态"
          class="query-select"
        >
          <el-option label="未处理" :value="0" />
          <el-option label="已处理" :value="1" />
        </el-select>
        <el-select
          v-model="query.itemNo"
          size="small"
          clearable
          filterable
          :filter-method="filterQueryItems"
          placeholder="生产料号"
          class="query-select-wide"
          @change="onQueryItemChange"
        >
          <el-option
            v-for="item in queryItemOptions"
            :key="item.CITEM_ID"
            :label="item.CITEM_NO"
            :value="item.CITEM_NO"
          />
        </el-select>
        <el-select
          v-model="query.lotNo"
          size="small"
          clearable
          filterable
          :filter-method="filterQueryLots"
          placeholder="LOT卡号"
          class="query-select-wide"
        >
          <el-option
            v-for="item in queryLotOptions"
            :key="item.CORDER_NO"
            :label="item.CORDER_NO"
            :value="item.CORDER_NO"
          />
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
        <vxe-column field="abnormalType" title="异常类型" width="110" :formatter="abnormalTypeFormatter" />
        <vxe-column field="abnormalDesc" title="异常简介" min-width="240" />
        <vxe-column field="handleUser" title="处理人" width="110" />
        <vxe-column field="handleState" title="处理状态" width="100" :formatter="handleStateFormatter" />
        <vxe-column field="relateSoftwareMethod" title="涉及软件评估处理方案" min-width="260" />
        <vxe-column field="influenceLotNo" title="受影响LOT号" min-width="160" />
        <vxe-column field="influenceItemNo" title="受影响生产料号" min-width="160" />
        <vxe-column title="操作" width="100" fixed="right">
          <template #default="{ row }">
            <el-button
              v-if="String(row.handleState) === '0'"
              type="text"
              size="small"
              class="handle-link"
              @click.stop="openHandle(row)"
              >处理</el-button
            >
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

    <!-- 处理弹窗 -->
    <el-dialog
      title="设备故障|药水异常涉及嫌疑产品处理"
      :visible.sync="handleDialog.visible"
      width="560px"
      append-to-body
    >
      <el-form
        ref="handleFormRef"
        :model="handleForm"
        :rules="handleRules"
        label-position="top"
        size="small"
      >
        <el-form-item label="受影响生产料号" prop="influenceItemNo">
          <el-select
            v-model="handleForm.influenceItemNo"
            clearable
            filterable
            :filter-method="filterDialogItems"
            placeholder="请选择受影响生产料号"
            style="width: 100%"
            @change="onDialogItemChange"
          >
            <el-option
              v-for="item in dialogItemOptions"
              :key="item.CITEM_ID"
              :label="item.CITEM_NO"
              :value="item.CITEM_NO"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="受影响LOT卡号" prop="influenceLotNo">
          <el-select
            v-model="handleForm.influenceLotNo"
            clearable
            filterable
            :filter-method="filterDialogLots"
            placeholder="请选择受影响LOT卡号"
            style="width: 100%"
          >
            <el-option
              v-for="item in dialogLotOptions"
              :key="item.CORDER_NO"
              :label="item.CORDER_NO"
              :value="item.CORDER_NO"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="涉及软件评估处理方案" prop="relateSoftwareMethod">
          <el-input
            v-model="handleForm.relateSoftwareMethod"
            type="textarea"
            :rows="5"
            maxlength="1000"
            show-word-limit
            placeholder="请输入涉及软件评估处理方案"
          />
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="cancelHandle">取消</el-button>
        <el-button size="small" type="primary" :loading="handleDialog.saving" @click="confirmHandle">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  GetAbnormalDataList,
  GetAbnormalDataListExport,
  FinishHandleAbnormalData,
  GetItemOptions,
  GetLotNoOptions
} from './api'

const emptyQuery = () => ({
  times: [],
  abnormalType: '',
  handleState: '',
  itemNo: '',
  lotNo: ''
})

const emptyHandleForm = () => ({
  influenceItemNo: '',
  influenceLotNo: '',
  relateSoftwareMethod: ''
})

export default {
  name: 'AbnormalData',
  data() {
    return {
      loading: false,
      exporting: false,
      tableData: [],
      query: emptyQuery(),
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      queryItemOptions: [],
      queryLotOptions: [],
      dialogItemOptions: [],
      dialogLotOptions: [],
      handleDialog: { visible: false, saving: false, row: null },
      handleForm: emptyHandleForm(),
      handleRules: {
        influenceItemNo: [{ required: true, message: '请选择受影响生产料号', trigger: 'change' }],
        influenceLotNo: [{ required: true, message: '请选择受影响LOT卡号', trigger: 'change' }],
        relateSoftwareMethod: [{ required: true, message: '请输入涉及软件评估处理方案', trigger: 'blur' }]
      }
    }
  },
  created() {
    this.loadItemOptions('query', '')
    this.loadItemOptions('dialog', '')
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
    abnormalTypeFormatter({ cellValue }) {
      if (cellValue == null || cellValue === '') return ''
      if (String(cellValue) === '0') return '设备异常'
      if (String(cellValue) === '1') return '药水异常'
      return String(cellValue)
    },
    handleStateFormatter({ cellValue }) {
      if (cellValue == null || cellValue === '') return ''
      if (String(cellValue) === '0') return '未处理'
      if (String(cellValue) === '1') return '已处理'
      return String(cellValue)
    },
    seqExportMethod({ row }) { return row._exportIndex },
    // 生产料号下拉：与不合格品处理单新增弹窗一致，输入关键字远程查询
    loadItemOptions(target, condition) {
      GetItemOptions({ condition: condition || '', number: 200 }).then(res => {
        let list = this.ok(res) ? (res.data.Datas || []) : []
        const current = target === 'dialog' ? this.handleForm.influenceItemNo : this.query.itemNo
        if (current && !list.some(x => x.CITEM_NO === current)) {
          list = [{ CITEM_ID: 0, CITEM_NO: current }, ...list]
        }
        if (target === 'dialog') this.dialogItemOptions = list
        else this.queryItemOptions = list
      }).catch(() => {
        if (target === 'dialog') this.dialogItemOptions = []
        else this.queryItemOptions = []
      })
    },
    // LOT卡号下拉：按所选生产料号联动，传入itemId查询
    loadLotOptions(target, itemId, condition) {
      const current = target === 'dialog' ? this.handleForm.influenceLotNo : this.query.lotNo
      if (!itemId) {
        const list = current ? [{ CORDER_NO: current }] : []
        if (target === 'dialog') this.dialogLotOptions = list
        else this.queryLotOptions = list
        return
      }
      GetLotNoOptions({ itemId, condition: condition || '', number: 200 }).then(res => {
        let list = this.ok(res) ? (res.data.Datas || []) : []
        if (current && !list.some(x => x.CORDER_NO === current)) {
          list = [{ CORDER_NO: current }, ...list]
        }
        if (target === 'dialog') this.dialogLotOptions = list
        else this.queryLotOptions = list
      }).catch(() => {
        if (target === 'dialog') this.dialogLotOptions = []
        else this.queryLotOptions = []
      })
    },
    findItemId(options, itemNo) {
      if (!itemNo) return 0
      const matched = (options || []).find(x => x.CITEM_NO === itemNo)
      return matched ? matched.CITEM_ID : 0
    },
    filterQueryItems(value) { this.loadItemOptions('query', value) },
    filterDialogItems(value) { this.loadItemOptions('dialog', value) },
    filterQueryLots(value) {
      this.loadLotOptions('query', this.findItemId(this.queryItemOptions, this.query.itemNo), value)
    },
    filterDialogLots(value) {
      this.loadLotOptions('dialog', this.findItemId(this.dialogItemOptions, this.handleForm.influenceItemNo), value)
    },
    onQueryItemChange(value) {
      this.query.lotNo = ''
      this.loadLotOptions('query', this.findItemId(this.queryItemOptions, value), '')
    },
    onDialogItemChange(value) {
      this.handleForm.influenceLotNo = ''
      this.loadLotOptions('dialog', this.findItemId(this.dialogItemOptions, value), '')
    },
    buildQueryParams() {
      const q = this.query
      return {
        startDate: (q.times || [])[0] || '',
        endDate: (q.times || [])[1] || '',
        abnormalType: q.abnormalType === '' || q.abnormalType == null ? undefined : q.abnormalType,
        handleState: q.handleState === '' || q.handleState == null ? undefined : q.handleState,
        itemNo: q.itemNo || '',
        lotNo: q.lotNo || ''
      }
    },
    loadData() {
      this.loading = true
      GetAbnormalDataList({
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
      this.queryLotOptions = []
      this.loadItemOptions('query', '')
      this.page.pageIndex = 1
      this.loadData()
    },
    // 导出全部符合查询条件的数据（不受分页限制），由后端一次性返回后前端生成 Excel
    exportList() {
      this.exporting = true
      GetAbnormalDataListExport(this.buildQueryParams()).then(res => {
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
          filename: '设备药水异常处理',
          type: 'xlsx',
          isHeader: true,
          data: rows,
          columnFilterMethod: ({ column }) => column.title !== '操作'
        })
      }).catch(() => {
        this.$message.error('导出失败')
      }).finally(() => {
        this.exporting = false
      })
    },
    openHandle(row) {
      const itemNo = row.influenceItemNo || ''
      this.handleDialog = { visible: true, saving: false, row }
      this.handleForm = {
        influenceItemNo: itemNo,
        influenceLotNo: row.influenceLotNo || '',
        relateSoftwareMethod: row.relateSoftwareMethod || ''
      }
      this.dialogLotOptions = []
      const itemId = this.findItemId(this.dialogItemOptions, itemNo)
      this.loadItemOptions('dialog', '')
      this.loadLotOptions('dialog', itemId, '')
      this.$nextTick(() => this.$refs.handleFormRef && this.$refs.handleFormRef.clearValidate())
    },
    cancelHandle() {
      this.handleDialog.visible = false
    },
    confirmHandle() {
      this.$refs.handleFormRef.validate(async (valid) => {
        if (!valid) return
        this.handleDialog.saving = true
        try {
          const res = await FinishHandleAbnormalData({
            id: this.handleDialog.row.CID,
            influenceItemNo: this.handleForm.influenceItemNo,
            influenceLotNo: this.handleForm.influenceLotNo,
            relateSoftwareMethod: this.handleForm.relateSoftwareMethod
          })
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.handleDialog.visible = false
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error('处理失败')
        } finally {
          this.handleDialog.saving = false
        }
      })
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss" scoped>
.abnormal-data {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-date { width: 300px; margin-right: 8px; }
  .query-select { width: 140px; margin-right: 8px; }
  .query-select-wide { width: 170px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .handle-link { padding: 0; color: #409eff; text-decoration: underline; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
}
</style>
