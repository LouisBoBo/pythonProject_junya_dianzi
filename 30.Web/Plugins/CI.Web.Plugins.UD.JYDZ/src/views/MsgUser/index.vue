<template>
  <div class="msg-user-manage">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-input v-model.trim="query.account" size="small" clearable placeholder="推送账号" class="query-input" @keyup.enter.native="search" />
        <el-input v-model.trim="query.userName" size="small" clearable placeholder="姓名" class="query-input" @keyup.enter.native="search" />
        <el-select v-model="query.userType" size="small" clearable filterable placeholder="类型" class="query-input">
          <el-option v-for="item in typeOptions" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
        <el-button type="primary" size="small" icon="el-icon-search" @click="search">查询</el-button>
        <el-button size="small" icon="el-icon-refresh" @click="refresh">重置</el-button>
        <el-button type="primary" size="small" icon="el-icon-plus" @click="openAdd">新增</el-button>
      </template>
    </vxe-toolbar>

    <div class="table-wrapper">
      <vxe-table border resizable show-overflow highlight-hover-row height="100%" size="mini"
        :header-row-config="{ height: 28 }" :row-config="{ isHover: true, keyField: 'CID', height: 30 }"
        :loading="loading" :data="tableData">
        <vxe-column type="seq" width="60" title="序号" />
        <vxe-column field="CACCOUNT" title="推送账号" min-width="160" />
        <vxe-column field="CUSER_NAME" title="姓名" min-width="140" />
        <vxe-column field="CUSER_TYPE" title="类型" min-width="140">
          <template #default="{ row }">{{ getTypeName(row.CUSER_TYPE) }}</template>
        </vxe-column>
        <vxe-column field="CSYS_USER_NAME" title="系统账号" min-width="180" />
        <vxe-column title="操作" width="130" fixed="right">
          <template #default="{ row }">
            <el-button type="text" size="small" @click.stop="openEdit(row)">编辑</el-button>
            <el-button type="text" size="small" class="danger-text" @click.stop="removeRow(row)">删除</el-button>
          </template>
        </vxe-column>
      </vxe-table>
    </div>

    <el-pagination class="pager" small background layout="total, prev, pager, next, sizes"
      :current-page="page.pageIndex" :page-size="page.pageSize" :page-sizes="[10, 20, 50]" :total="page.total"
      @current-change="onPageChange" @size-change="onSizeChange" />

    <el-dialog :title="dialog.title" :visible.sync="dialog.visible" width="520px" append-to-body>
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px" size="small">
        <el-form-item label="推送账号" prop="CACCOUNT">
          <el-input v-model.trim="form.CACCOUNT" maxlength="100" placeholder="请输入推送账号" />
        </el-form-item>
        <el-form-item label="姓名" prop="CUSER_NAME">
          <el-input v-model.trim="form.CUSER_NAME" maxlength="100" placeholder="请输入姓名" />
        </el-form-item>
        <el-form-item label="类型" prop="CUSER_TYPE">
          <el-select v-model="form.CUSER_TYPE" filterable placeholder="请选择类型" style="width: 100%">
            <el-option v-for="item in typeOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="系统账号" prop="CUSER_ID">
          <el-select v-model="form.CUSER_ID" filterable clearable placeholder="请输入姓名筛选系统人员" style="width: 100%">
            <el-option v-for="item in userOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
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
import { GetMsgUserList, GetMsgUserOptions, AddMsgUser, UpdateMsgUser, DeleteMsgUser } from './api'

const emptyForm = () => ({ CID: 0, CACCOUNT: '', CUSER_NAME: '', CUSER_TYPE: '', CUSER_ID: null })

export default {
  name: 'MsgUser',
  data() {
    return {
      loading: false,
      saving: false,
      tableData: [],
      typeOptions: [],
      userOptions: [],
      query: { account: '', userName: '', userType: '' },
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      dialog: { visible: false, title: '新增推送人员', isAdd: true },
      form: emptyForm(),
      rules: {
        CACCOUNT: [{ required: true, message: '请输入推送账号', trigger: 'blur' }],
        CUSER_NAME: [{ required: true, message: '请输入姓名', trigger: 'blur' }],
        CUSER_TYPE: [{ required: true, message: '请选择类型', trigger: 'change' }]
      }
    }
  },
  created() {
    this.loadOptions()
    this.loadData()
  },
  methods: {
    ok(res) { return res && res.code === 200 && res.data && res.data.Success },
    msg(res) { return (res && res.data && res.data.Content) || '操作失败' },
    loadOptions() {
      GetMsgUserOptions().then(res => {
        if (this.ok(res)) {
          this.typeOptions = res.data.Datas.types || []
          this.userOptions = res.data.Datas.users || []
        } else this.$message.error(this.msg(res))
      }).catch(e => this.$message.error((e && e.message) || '加载选项失败'))
    },
    loadData() {
      this.loading = true
      GetMsgUserList({ ...this.query, pageIndex: this.page.pageIndex, pageSize: this.page.pageSize })
        .then(res => {
          if (this.ok(res)) {
            this.tableData = res.data.Datas || []
            this.page.total = res.data.TotalRows || 0
          } else this.$message.error(this.msg(res))
        }).catch(e => this.$message.error((e && e.message) || '查询失败'))
        .finally(() => { this.loading = false })
    },
    getTypeName(code) {
      const option = this.typeOptions.find(item => item.value === code)
      return option ? option.label : code
    },
    search() { this.page.pageIndex = 1; this.loadData() },
    refresh() { this.query = { account: '', userName: '', userType: '' }; this.search() },
    openAdd() {
      this.dialog = { visible: true, title: '新增推送人员', isAdd: true }
      this.form = emptyForm()
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    openEdit(row) {
      this.dialog = { visible: true, title: '编辑推送人员', isAdd: false }
      this.form = { CID: row.CID, CACCOUNT: row.CACCOUNT, CUSER_NAME: row.CUSER_NAME, CUSER_TYPE: row.CUSER_TYPE, CUSER_ID: row.CUSER_ID || null }
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    saveForm() {
      this.$refs.formRef.validate(async valid => {
        if (!valid) return
        this.saving = true
        try {
          const api = this.dialog.isAdd ? AddMsgUser : UpdateMsgUser
          const res = await api({ ...this.form, CUSER_ID: this.form.CUSER_ID || null })
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.dialog.visible = false
            this.loadData()
          } else this.$message.error(this.msg(res))
        } catch (e) {
          this.$message.error((e && e.message) || '保存失败')
        } finally { this.saving = false }
      })
    },
    removeRow(row) {
      this.$confirm(`是否确认删除推送账号「${row.CACCOUNT}」？`, '提示', { type: 'warning' }).then(async () => {
        try {
          const res = await DeleteMsgUser({ CID: row.CID })
          if (this.ok(res)) { this.$message.success(this.msg(res)); this.loadData() }
          else this.$message.error(this.msg(res))
        } catch (e) { this.$message.error((e && e.message) || '删除失败') }
      }).catch(() => {})
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss" scoped>
.msg-user-manage {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 180px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
  .danger-text { color: #f56c6c; }
}
</style>
