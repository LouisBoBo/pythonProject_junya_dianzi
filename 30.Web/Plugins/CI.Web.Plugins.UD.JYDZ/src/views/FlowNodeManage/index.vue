<template>
  <div class="flow-node-manage">
    <vxe-toolbar class="toolbarCla">
      <template #buttons>
        <el-input
          v-model.trim="query.flowName"
          size="small"
          clearable
          placeholder="所属流程"
          class="query-input"
          @keyup.enter.native="search"
        />
        <el-input
          v-model.trim="query.nodeName"
          size="small"
          clearable
          placeholder="节点名称"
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
        <vxe-column field="CFLOW_NAME" title="所属流程" min-width="180" />
        <vxe-column field="CNODE_SEQ" title="节点顺序" width="90" />
        <vxe-column field="CNODE_NAME" title="节点名称" min-width="160" />
        <vxe-column field="CNODE_TYPE" title="节点类型" min-width="100" />
        <vxe-column field="CROLE_NAMES" title="审批角色" min-width="220" />
        <vxe-column field="CNODE_DESC" title="节点描述" min-width="220" />
        <vxe-column field="CUSER_MODIFIED" title="最后修改人" min-width="120" />
        <vxe-column field="CDATETIME_MODIFIED" title="最后修改时间" min-width="170">
          <template #default="{ row }">{{ formatDateTime(row.CDATETIME_MODIFIED) }}</template>
        </vxe-column>
        <vxe-column title="操作" width="170" fixed="right">
          <template #default="{ row }">
            <el-button type="text" size="small" @click.stop="openEdit(row)">编辑</el-button>
            <el-button type="text" size="small" class="danger-text" @click.stop="removeRow(row)">删除</el-button>
            <el-button type="text" size="small" @click.stop="openAssign(row)">配置角色</el-button>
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
    <el-dialog :title="dialog.title" :visible.sync="dialog.visible" width="560px" append-to-body>
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px" size="small">
        <el-form-item label="所属流程" prop="CFLOW_ID">
          <el-select v-model="form.CFLOW_ID" placeholder="请选择所属流程" style="width:100%">
            <el-option
              v-for="f in flowOptions"
              :key="f.cid"
              :label="f.flowName"
              :value="f.cid"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="节点顺序" prop="CNODE_SEQ">
          <el-input-number v-model="form.CNODE_SEQ" :min="1" placeholder="请输入节点顺序" style="width:100%" />
        </el-form-item>
        <el-form-item label="节点名称" prop="CNODE_NAME">
          <el-input v-model="form.CNODE_NAME" placeholder="请输入节点名称" />
        </el-form-item>
        <el-form-item label="节点类型" prop="CNODE_TYPE">
          <el-select v-model="form.CNODE_TYPE" placeholder="请选择节点类型" style="width:100%">
            <el-option label="串行" value="串行" />
            <el-option label="并行" value="并行" />
          </el-select>
        </el-form-item>
        <el-form-item label="节点描述" prop="CNODE_DESC">
          <el-input v-model="form.CNODE_DESC" type="textarea" :rows="3" placeholder="请输入节点描述" />
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="dialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="saving" @click="saveForm">确定</el-button>
      </div>
    </el-dialog>

    <!-- 配置角色：左右双列表 -->
    <el-dialog title="配置角色" :visible.sync="assignDialog.visible" width="1060px" append-to-body>
      <div style="display:flex;align-items:stretch;gap:8px;">
        <!-- 左：未选择角色 -->
        <div style="flex:1;min-width:0;">
          <div style="font-weight:bold;margin-bottom:6px;">未选择角色</div>
          <div style="display:flex;align-items:center;flex-wrap:nowrap;gap:6px;margin-bottom:6px;">
            <el-input v-model.trim="assignDialog.leftKeyword" size="small" clearable placeholder="角色名称" style="width:160px;flex:0 0 160px;" @keyup.enter.native="leftSearch" />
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
            :row-config="{ height: 30, keyField: 'CID' }"
            :loading="assignDialog.loading"
            :data="assignDialog.leftRows"
            height="380"
            :checkbox-config="{ reserve: true }"
            @checkbox-change="onLeftSelect"
            @checkbox-all="onLeftSelect"
          >
            <vxe-column type="checkbox" width="45" />
            <vxe-column field="CROLE_CODE" title="角色编码" min-width="120" />
            <vxe-column field="CROLE_NAME" title="角色名称" min-width="140" />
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
          <el-button type="primary" size="small" icon="el-icon-arrow-right" title="加入到节点" @click="moveToRight" />
          <el-button size="small" icon="el-icon-arrow-left" title="从节点去除" @click="moveToLeft" />
        </div>
        <!-- 右：已选择角色 -->
        <div style="flex:1;min-width:0;">
          <div style="font-weight:bold;margin-bottom:6px;">已选择角色</div>
          <div style="display:flex;align-items:center;flex-wrap:nowrap;gap:6px;margin-bottom:6px;">
            <el-input v-model.trim="assignDialog.rightKeyword" size="small" clearable placeholder="角色名称" style="width:160px;flex:0 0 160px;" @keyup.enter.native="rightSearch" />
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
            :row-config="{ height: 30, keyField: 'CID' }"
            :loading="assignDialog.loading"
            :data="assignDialog.rightRows"
            height="380"
            :checkbox-config="{ reserve: true }"
            @checkbox-change="onRightSelect"
            @checkbox-all="onRightSelect"
          >
            <vxe-column type="checkbox" width="45" />
            <vxe-column field="CROLE_CODE" title="角色编码" min-width="120" />
            <vxe-column field="CROLE_NAME" title="角色名称" min-width="140" />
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
import { GetNodeList, AddNode, UpdateNode, DeleteNode, GetFlowOptions, GetCandidateRoles, GetNodeRoles, SaveNodeRoles } from './api'

const emptyForm = () => ({ CID: 0, CFLOW_ID: null, CNODE_SEQ: null, CNODE_NAME: '', CNODE_TYPE: '', CNODE_DESC: '' })

export default {
  name: 'FlowNodeManage',
  data() {
    return {
      loading: false,
      saving: false,
      tableData: [],
      flowOptions: [],
      query: { flowName: '', nodeName: '' },
      page: { pageIndex: 1, pageSize: 10, total: 0 },
      dialog: { visible: false, title: '新增节点', isAdd: true },
      form: emptyForm(),
      rules: {
        CFLOW_ID: [{ required: true, message: '请选择所属流程', trigger: 'change' }],
        CNODE_SEQ: [{ required: true, message: '请输入节点顺序', trigger: 'blur' }],
        CNODE_NAME: [{ required: true, message: '请输入节点名称', trigger: 'blur' }],
        CNODE_TYPE: [{ required: true, message: '请选择节点类型', trigger: 'change' }]
      },
      assignDialog: {
        visible: false, loading: false, saving: false, row: null,
        allCandidates: [], selected: [],
        leftKeyword: '', leftRows: [], leftTotal: 0, leftPageIndex: 1, leftPageSize: 10,
        rightKeyword: '', rightRows: [], rightTotal: 0, rightPageIndex: 1, rightPageSize: 10
      }
    }
  },
  created() {
    this.loadFlowOptions()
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
    loadFlowOptions() {
      GetFlowOptions().then(res => {
        if (this.ok(res)) this.flowOptions = res.data.Datas || []
      }).catch(() => {})
    },
    loadData() {
      this.loading = true
      GetNodeList({
        flowName: this.query.flowName,
        nodeName: this.query.nodeName,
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
    refresh() { this.query = { flowName: '', nodeName: '' }; this.page.pageIndex = 1; this.loadData() },
    openAdd() {
      this.dialog = { visible: true, title: '新增节点', isAdd: true }
      this.form = emptyForm()
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    openEdit(row) {
      this.dialog = { visible: true, title: '编辑节点', isAdd: false }
      this.form = { CID: row.CID, CFLOW_ID: row.CFLOW_ID, CNODE_SEQ: row.CNODE_SEQ, CNODE_NAME: row.CNODE_NAME, CNODE_TYPE: row.CNODE_TYPE, CNODE_DESC: row.CNODE_DESC }
      this.$nextTick(() => this.$refs.formRef && this.$refs.formRef.clearValidate())
    },
    saveForm() {
      this.$refs.formRef.validate(async (valid) => {
        if (!valid) return
        this.saving = true
        try {
          const api = this.dialog.isAdd ? AddNode : UpdateNode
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
      this.$confirm(`是否确认删除节点「${row.CNODE_NAME}」？`, '提示', { type: 'warning' }).then(async () => {
        try {
          const res = await DeleteNode({ CID: row.CID })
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
    // ============ 配置角色（左右双列表） ============
    matchRole(r, keyword) {
      if (keyword && !((r.CROLE_NAME || '').includes(keyword))) return false
      return true
    },
    openAssign(row) {
      this.assignDialog = {
        visible: true, loading: true, saving: false, row,
        allCandidates: [], selected: [],
        leftKeyword: '', leftRows: [], leftTotal: 0, leftPageIndex: 1, leftPageSize: 10,
        rightKeyword: '', rightRows: [], rightTotal: 0, rightPageIndex: 1, rightPageSize: 10
      }
      // 一次取全量角色 + 该节点已配置角色，左右列表本地筛选分页
      Promise.all([
        GetCandidateRoles({ roleName: '', roleUser: '', pageIndex: 1, pageSize: 10000 }),
        GetNodeRoles({ nodeId: row.CID })
      ]).then(([candRes, nodeRes]) => {
        if (!this.ok(candRes)) {
          this.$message.error(this.msg(candRes))
          return
        }
        this.assignDialog.allCandidates = candRes.data.Datas || []
        const existingIds = new Set(this.ok(nodeRes) ? (nodeRes.data.Datas || []).map(u => u.roleId) : [])
        const candMap = new Map(this.assignDialog.allCandidates.map(r => [r.CID, r]))
        this.assignDialog.selected = [...existingIds]
          .map(id => candMap.get(id) || { CID: id, CROLE_CODE: '', CROLE_NAME: '' })
          .map(r => ({ ...r }))
        this.refreshLists()
      }).catch((e) => {
        this.$message.error((e && e.message) || '查询失败')
      }).finally(() => {
        this.assignDialog.loading = false
      })
    },
    refreshLeft() {
      const d = this.assignDialog
      const selectedIds = new Set(d.selected.map(r => r.CID))
      const base = d.allCandidates.filter(r => !selectedIds.has(r.CID) && this.matchRole(r, d.leftKeyword))
      d.leftTotal = base.length
      d.leftRows = base.slice((d.leftPageIndex - 1) * d.leftPageSize, d.leftPageIndex * d.leftPageSize)
      this.$nextTick(() => this.$refs.leftTable && this.$refs.leftTable.clearCheckboxRow())
    },
    refreshRight() {
      const d = this.assignDialog
      const base = d.selected.filter(r => this.matchRole(r, d.rightKeyword))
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
    // 左边选到右边：加入审批节点
    moveToRight() {
      const checked = this.getChecked('leftTable')
      if (!checked.length) {
        this.$message.warning('请先在左侧勾选要加入的角色')
        return
      }
      const selectedIds = new Set(this.assignDialog.selected.map(r => r.CID))
      checked.forEach(r => {
        if (!selectedIds.has(r.CID)) {
          selectedIds.add(r.CID)
          this.assignDialog.selected.push({ ...r })
        }
      })
      this.assignDialog.leftPageIndex = 1
      this.assignDialog.rightPageIndex = 1
      this.refreshLists()
    },
    // 右边去除：从审批节点移除，回到左边
    moveToLeft() {
      const checked = this.getChecked('rightTable')
      if (!checked.length) {
        this.$message.warning('请先在右侧勾选要去除的角色')
        return
      }
      const removeIds = new Set(checked.map(r => r.CID))
      this.assignDialog.selected = this.assignDialog.selected.filter(r => !removeIds.has(r.CID))
      this.assignDialog.leftPageIndex = 1
      this.assignDialog.rightPageIndex = 1
      this.refreshLists()
    },
    async confirmAssign() {
      this.assignDialog.saving = true
      try {
        const roleIds = this.assignDialog.selected.map(r => r.CID)
        const res = await SaveNodeRoles({ nodeId: this.assignDialog.row.CID, roleIds })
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
.flow-node-manage {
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
