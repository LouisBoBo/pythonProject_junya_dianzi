<template>
  <div class="flow-role-manage">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-input
          v-model.trim="query.roleName"
          size="small"
          clearable
          placeholder="角色名称"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-input
          v-model.trim="query.roleUser"
          size="small"
          clearable
          placeholder="角色人员"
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
        <vxe-column field="CROLE_CODE" title="角色编码" min-width="150" />
        <vxe-column field="CROLE_NAME" title="角色名称" min-width="160" />
        <vxe-column field="CROLE_TYPE" title="角色类型" min-width="100" />
        <vxe-column field="CROLE_DESC" title="角色描述" min-width="220" />
        <vxe-column field="CROLE_USERS" title="角色人员" min-width="220" />
        <vxe-column field="CUSER_MODIFIED" title="最后修改人" min-width="120" />
        <vxe-column field="CDATETIME_MODIFIED" title="最后修改时间" min-width="170">
          <template #default="{ row }">{{ formatDateTime(row.CDATETIME_MODIFIED) }}</template>
        </vxe-column>
        <vxe-column title="操作" width="170" fixed="right">
          <template #default="{ row }">
            <template v-if="row.CROLE_TYPE !== '通用'">
              <el-button type="text" size="small" @click.stop="openEdit(row)">编辑</el-button>
              <el-button type="text" size="small" class="danger-text" @click.stop="removeRow(row)">删除</el-button>
              <el-button type="text" size="small" @click.stop="openAssign(row)">配置人员</el-button>
            </template>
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

    <!-- 新增 / 编辑 -->
    <el-dialog :title="dialog.title" :visible.sync="dialog.visible" width="520px" append-to-body>
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px" size="small">
        <el-form-item label="角色编码" prop="CROLE_CODE">
          <el-input v-model="form.CROLE_CODE" placeholder="请输入角色编码" :disabled="!dialog.isAdd" />
        </el-form-item>
        <el-form-item label="角色名称" prop="CROLE_NAME">
          <el-input v-model="form.CROLE_NAME" placeholder="请输入角色名称" />
        </el-form-item>
        <el-form-item label="角色类型" prop="CROLE_TYPE">
          <el-select v-model="form.CROLE_TYPE" placeholder="请选择角色类型" style="width:100%">
            <el-option label="通用" value="通用" />
            <el-option label="非通用" value="非通用" />
          </el-select>
        </el-form-item>
        <el-form-item label="角色描述" prop="CROLE_DESC">
          <el-input v-model="form.CROLE_DESC" type="textarea" :rows="3" placeholder="请输入角色描述" />
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="dialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="saving" @click="saveForm">确定</el-button>
      </div>
    </el-dialog>

    <!-- 配置人员：左右双列表 -->
    <el-dialog title="配置人员" :visible.sync="assignDialog.visible" width="1060px" append-to-body>
      <div style="display:flex;align-items:stretch;gap:8px;">
        <!-- 左：未选择人员 -->
        <div style="flex:1;min-width:0;">
          <div style="font-weight:bold;margin-bottom:6px;">未选择人员</div>
          <div style="display:flex;align-items:center;flex-wrap:nowrap;gap:6px;margin-bottom:6px;">
            <el-input v-model.trim="assignDialog.leftDept" size="small" clearable placeholder="部门" style="width:130px;flex:0 0 130px;" @keyup.enter.native="leftSearch" />
            <el-input v-model.trim="assignDialog.leftKeyword" size="small" clearable placeholder="人员" style="width:130px;flex:0 0 130px;" @keyup.enter.native="leftSearch" />
            <el-button type="primary" size="small" icon="el-icon-search" style="flex:0 0 auto;" @click="leftSearch">查询</el-button>
          </div>
          <vxe-table
            ref="leftTable"
            border
            resizable
            show-overflow
            highlight-hover-row
            size="mini"
            :header-row-config="{ height: 28 }"
            :row-config="{ height: 30, keyField: 'account' }"
            :loading="assignDialog.loading"
            :data="assignDialog.leftRows"
            height="380"
            :checkbox-config="{ reserve: true }"
            @checkbox-change="onLeftSelect"
            @checkbox-all="onLeftSelect"
          >
            <vxe-column type="checkbox" width="45" />
            <vxe-column field="account" title="账号" min-width="110" />
            <vxe-column field="userName" title="姓名" min-width="100" />
            <vxe-column field="deptName" title="部门" min-width="120" />
          </vxe-table>
          <el-pagination
            class="pager mini-pager"
            small
            background
            layout="total, prev, pager, next"
            :current-page="assignDialog.leftPageIndex"
            :page-size="assignDialog.leftPageSize"
            :total="assignDialog.leftTotal"
            @current-change="onLeftPageChange"
            @size-change="onLeftSizeChange"
          />
        </div>
        <!-- 中：穿梭按钮 -->
        <div style="flex:0 0 60px;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:10px;">
          <el-button type="primary" size="small" icon="el-icon-arrow-right" title="加入到角色" @click="moveToRight" />
          <el-button size="small" icon="el-icon-arrow-left" title="从角色去除" @click="moveToLeft" />
        </div>
        <!-- 右：已选择人员 -->
        <div style="flex:1;min-width:0;">
          <div style="font-weight:bold;margin-bottom:6px;">已选择人员</div>
          <div style="display:flex;align-items:center;flex-wrap:nowrap;gap:6px;margin-bottom:6px;">
            <el-input v-model.trim="assignDialog.rightDept" size="small" clearable placeholder="部门" style="width:130px;flex:0 0 130px;" @keyup.enter.native="rightSearch" />
            <el-input v-model.trim="assignDialog.rightKeyword" size="small" clearable placeholder="人员" style="width:130px;flex:0 0 130px;" @keyup.enter.native="rightSearch" />
            <el-button type="primary" size="small" icon="el-icon-search" style="flex:0 0 auto;" @click="rightSearch">查询</el-button>
          </div>
          <vxe-table
            ref="rightTable"
            border
            resizable
            show-overflow
            highlight-hover-row
            size="mini"
            :header-row-config="{ height: 28 }"
            :row-config="{ height: 30, keyField: 'account' }"
            :loading="assignDialog.loading"
            :data="assignDialog.rightRows"
            height="380"
            :checkbox-config="{ reserve: true }"
            @checkbox-change="onRightSelect"
            @checkbox-all="onRightSelect"
          >
            <vxe-column type="checkbox" width="45" />
            <vxe-column field="account" title="账号" min-width="110" />
            <vxe-column field="userName" title="姓名" min-width="100" />
            <vxe-column field="deptName" title="部门" min-width="120" />
          </vxe-table>
          <el-pagination
            class="pager mini-pager"
            small
            background
            layout="total, prev, pager, next"
            :current-page="assignDialog.rightPageIndex"
            :page-size="assignDialog.rightPageSize"
            :total="assignDialog.rightTotal"
            @current-change="onRightPageChange"
            @size-change="onRightSizeChange"
          />
        </div>
      </div>
      <div slot="footer">
        <el-button size="small" @click="assignDialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="assignDialog.saving" @click="confirmAssign">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { GetRoleList, AddRole, UpdateRole, DeleteRole, GetCandidateUsers, GetRoleUsers, SaveRoleUsers } from './api'

const emptyForm = () => ({ CID: 0, CROLE_CODE: '', CROLE_NAME: '', CROLE_TYPE: '非通用', CROLE_DESC: '' })

export default {
  name: 'FlowRoleManage',
  data() {
    return {
      loading: false,
      saving: false,
      tableData: [],
      query: { roleName: '', roleUser: '' },
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      dialog: { visible: false, title: '新增角色', isAdd: true },
      form: emptyForm(),
      rules: {
        CROLE_CODE: [{ required: true, message: '请输入角色编码', trigger: 'blur' }],
        CROLE_NAME: [{ required: true, message: '请输入角色名称', trigger: 'blur' }],
        CROLE_TYPE: [{ required: true, message: '请选择角色类型', trigger: 'change' }]
      },
      assignDialog: {
        visible: false, loading: false, saving: false, row: null,
        allCandidates: [], selected: [],
        leftDept: '', leftKeyword: '', leftRows: [], leftTotal: 0, leftPageIndex: 1, leftPageSize: 10,
        rightDept: '', rightKeyword: '', rightRows: [], rightTotal: 0, rightPageIndex: 1, rightPageSize: 10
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
      GetRoleList({
        roleName: this.query.roleName,
        roleUser: this.query.roleUser,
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
    refresh() { this.query = { roleName: '', roleUser: '' }; this.page.pageIndex = 1; this.loadData() },
    openAdd() {
      this.dialog = { visible: true, title: '新增角色', isAdd: true }
      this.form = emptyForm()
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    openEdit(row) {
      this.dialog = { visible: true, title: '编辑角色', isAdd: false }
      this.form = { CID: row.CID, CROLE_CODE: row.CROLE_CODE, CROLE_NAME: row.CROLE_NAME, CROLE_TYPE: row.CROLE_TYPE || '非通用', CROLE_DESC: row.CROLE_DESC }
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    saveForm() {
      this.$refs.formRef.validate(async (valid) => {
        if (!valid) return
        this.saving = true
        try {
          const api = this.dialog.isAdd ? AddRole : UpdateRole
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
      this.$confirm(`是否确认删除角色「${row.CROLE_NAME}」？`, '提示', { type: 'warning' }).then(async () => {
        try {
          const res = await DeleteRole({ CID: row.CID })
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
    // ============ 配置人员（左右双列表） ============
    matchUser(u, dept, keyword) {
      if (dept && !(u.deptName || '').includes(dept)) return false
      if (keyword && !((u.account || '').includes(keyword) || (u.userName || '').includes(keyword))) return false
      return true
    },
    openAssign(row) {
      this.assignDialog = {
        visible: true, loading: true, saving: false, row,
        allCandidates: [], selected: [],
        leftDept: '', leftKeyword: '', leftRows: [], leftTotal: 0, leftPageIndex: 1, leftPageSize: 10,
        rightDept: '', rightKeyword: '', rightRows: [], rightTotal: 0, rightPageIndex: 1, rightPageSize: 10
      }
      // 一次取全量候选人 + 该角色已配置人员，左右列表本地筛选分页
      Promise.all([
        GetCandidateUsers({ dept: '', keyword: '', pageIndex: 1, pageSize: 10000 }),
        GetRoleUsers({ roleCode: row.CROLE_CODE })
      ]).then(([candRes, roleRes]) => {
        if (!this.ok(candRes)) {
          this.$message.error(this.msg(candRes))
          return
        }
        this.assignDialog.allCandidates = candRes.data.Datas || []
        const existingAccounts = new Set(this.ok(roleRes) ? (roleRes.data.Datas || []).map(u => u.account) : [])
        const candMap = new Map(this.assignDialog.allCandidates.map(u => [u.account, u]))
        this.assignDialog.selected = [...existingAccounts]
          .map(a => candMap.get(a) || { account: a, userName: '', deptName: '' })
          .map(u => ({ ...u }))
        this.refreshLists()
      }).catch((e) => {
        this.$message.error((e && e.message) || '查询失败')
      }).finally(() => {
        this.assignDialog.loading = false
      })
    },
    refreshLeft() {
      const d = this.assignDialog
      const selectedAccounts = new Set(d.selected.map(u => u.account))
      const base = d.allCandidates.filter(u => !selectedAccounts.has(u.account) && this.matchUser(u, d.leftDept, d.leftKeyword))
      d.leftTotal = base.length
      d.leftRows = base.slice((d.leftPageIndex - 1) * d.leftPageSize, d.leftPageIndex * d.leftPageSize)
      this.$nextTick(() => this.$refs.leftTable && this.$refs.leftTable.clearCheckboxRow())
    },
    refreshRight() {
      const d = this.assignDialog
      const base = d.selected.filter(u => this.matchUser(u, d.rightDept, d.rightKeyword))
      d.rightTotal = base.length
      d.rightRows = base.slice((d.rightPageIndex - 1) * d.rightPageSize, d.rightPageIndex * d.rightPageSize)
      this.$nextTick(() => this.$refs.rightTable && this.$refs.rightTable.clearCheckboxRow())
    },
    refreshLists() { this.refreshLeft(); this.refreshRight() },
    leftSearch() { this.assignDialog.leftPageIndex = 1; this.refreshLeft() },
    rightSearch() { this.assignDialog.rightPageIndex = 1; this.refreshRight() },
    onLeftSelect() {},
    onRightSelect() {},
    onLeftPageChange(v) { this.assignDialog.leftPageIndex = v; this.refreshLeft() },
    onLeftSizeChange(v) { this.assignDialog.leftPageSize = v; this.assignDialog.leftPageIndex = 1; this.refreshLeft() },
    onRightPageChange(v) { this.assignDialog.rightPageIndex = v; this.refreshRight() },
    onRightSizeChange(v) { this.assignDialog.rightPageSize = v; this.assignDialog.rightPageIndex = 1; this.refreshRight() },
    getChecked(refName) {
      const table = this.$refs[refName]
      return (table && table.getCheckboxRecords ? table.getCheckboxRecords() : []) || []
    },
    // 左边选到右边：加入审批角色
    moveToRight() {
      const checked = this.getChecked('leftTable')
      if (!checked.length) {
        this.$message.warning('请先在左侧勾选要加入的人员')
        return
      }
      const selectedAccounts = new Set(this.assignDialog.selected.map(u => u.account))
      checked.forEach(u => {
        if (!selectedAccounts.has(u.account)) {
          selectedAccounts.add(u.account)
          this.assignDialog.selected.push({ ...u })
        }
      })
      this.assignDialog.leftPageIndex = 1
      this.assignDialog.rightPageIndex = 1
      this.refreshLists()
    },
    // 右边去除：从审批角色移除，回到左边
    moveToLeft() {
      const checked = this.getChecked('rightTable')
      if (!checked.length) {
        this.$message.warning('请先在右侧勾选要去除的人员')
        return
      }
      const removeAccounts = new Set(checked.map(u => u.account))
      this.assignDialog.selected = this.assignDialog.selected.filter(u => !removeAccounts.has(u.account))
      this.assignDialog.leftPageIndex = 1
      this.assignDialog.rightPageIndex = 1
      this.refreshLists()
    },
    async confirmAssign() {
      this.assignDialog.saving = true
      try {
        const users = this.assignDialog.selected.map(u => ({ account: u.account, userName: u.userName, deptName: u.deptName }))
        const res = await SaveRoleUsers({ roleCode: this.assignDialog.row.CROLE_CODE, users })
        if (this.ok(res)) {
          this.$message.success(this.msg(res))
          this.assignDialog.visible = false
          this.loadData()
        } else {
          this.$message.error(this.msg(res))
        }
      } catch (e) {
        this.$message.error((e && e.message) || '保存失败')
      } finally {
        this.assignDialog.saving = false
      }
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss" scoped>
.flow-role-manage {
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
  .mini-pager { border-top: none; padding: 6px 0 0; }
  .danger-text { color: #f56c6c; }
}
</style>
