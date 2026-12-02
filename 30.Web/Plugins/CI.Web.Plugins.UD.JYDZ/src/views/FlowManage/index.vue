<template>
  <div class="flow-manage">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-input
          v-model.trim="query.flowName"
          size="small"
          clearable
          placeholder="流程名称"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-button type="primary" size="small" icon="el-icon-search" @click="search">查询</el-button>
        <el-button size="small" icon="el-icon-refresh" @click="refresh">重置</el-button>
        <el-button type="primary" size="small" icon="el-icon-plus" @click="openAdd">新增</el-button>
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
        <vxe-column type="seq" width="60" title="序号" />
        <vxe-column field="CFLOW_NAME" title="流程名称" min-width="200" />
        <vxe-column field="CFLOW_PREFIX" title="流程单号前缀" min-width="140" />
        <vxe-column field="CFLOW_DESC" title="流程描述" min-width="260" />
        <vxe-column field="CUSER_MODIFIED" title="最后修改人" min-width="120" />
        <vxe-column field="CDATETIME_MODIFIED" title="最后修改时间" min-width="170">
          <template #default="{ row }">{{ formatDateTime(row.CDATETIME_MODIFIED) }}</template>
        </vxe-column>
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

    <el-dialog :title="dialog.title" :visible.sync="dialog.visible" width="520px" append-to-body>
      <el-form ref="formRef" :model="form" :rules="rules" label-width="110px" size="small">
        <el-form-item label="流程名称" prop="CFLOW_NAME">
          <el-input v-model="form.CFLOW_NAME" placeholder="请输入流程名称" />
        </el-form-item>
        <el-form-item label="流程单号前缀" prop="CFLOW_PREFIX">
          <el-input v-model="form.CFLOW_PREFIX" placeholder="请输入流程单号前缀" />
        </el-form-item>
        <el-form-item label="描述" prop="CFLOW_DESC">
          <el-input v-model="form.CFLOW_DESC" type="textarea" :rows="3" placeholder="请输入描述" />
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
import { GetFlowList, AddFlow, UpdateFlow, DeleteFlow } from './api'

const emptyForm = () => ({ CID: 0, CFLOW_NAME: '', CFLOW_PREFIX: '', CFLOW_DESC: '' })

export default {
  name: 'FlowManage',
  data() {
    return {
      loading: false,
      saving: false,
      tableData: [],
      query: { flowName: '' },
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      dialog: { visible: false, title: '新增流程', isAdd: true },
      form: emptyForm(),
      rules: {
        CFLOW_NAME: [{ required: true, message: '请输入流程名称', trigger: 'blur' }],
        CFLOW_PREFIX: [{ required: true, message: '请输入流程单号前缀', trigger: 'blur' }]
      }
    }
  },
  created() {
    this.loadData()
  },
  methods: {
    ok(res) { return res && res.code === 200 && res.data && res.data.Success },
    msg(res) { return (res && res.data && res.data.Content) || '操作失败' },
    formatDateTime(v) {
      if (!v) return ''
      const d = new Date(v)
      if (Number.isNaN(d.getTime())) return v
      const p = (n) => String(n).padStart(2, '0')
      return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())} ${p(d.getHours())}:${p(d.getMinutes())}:${p(d.getSeconds())}`
    },
    loadData() {
      this.loading = true
      GetFlowList({
        flowName: this.query.flowName,
        pageIndex: this.page.pageIndex,
        pageSize: this.page.pageSize
      }).then(res => {
        if (this.ok(res)) {
          this.tableData = res.data.Datas || []
          this.page.total = res.data.TotalRows || 0
        } else {
          this.$message.error(this.msg(res))
        }
      }).catch((e) => {
        this.$message.error((e && e.message) || '查询失败')
      }).finally(() => {
        this.loading = false
      })
    },
    search() { this.page.pageIndex = 1; this.loadData() },
    refresh() { this.query.flowName = ''; this.page.pageIndex = 1; this.loadData() },
    openAdd() {
      this.dialog = { visible: true, title: '新增流程', isAdd: true }
      this.form = emptyForm()
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    openEdit(row) {
      this.dialog = { visible: true, title: '编辑流程', isAdd: false }
      this.form = JSON.parse(JSON.stringify(row))
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    saveForm() {
      this.$refs.formRef.validate(async (valid) => {
        if (!valid) return
        this.saving = true
        try {
          const api = this.dialog.isAdd ? AddFlow : UpdateFlow
          const res = await api(this.form)
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.dialog.visible = false
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error((e && e.message) || '保存失败')
        } finally {
          this.saving = false
        }
      })
    },
    removeRow(row) {
      this.$confirm(`是否确认删除流程「${row.CFLOW_NAME}」？`, '提示', { type: 'warning' }).then(async () => {
        try {
          const res = await DeleteFlow({ CID: row.CID })
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        } catch (e) {
          this.$message.error((e && e.message) || '删除失败')
        }
      }).catch(() => {})
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss" scoped>
.flow-manage {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 200px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
  .danger-text { color: #f56c6c; }
}
</style>
