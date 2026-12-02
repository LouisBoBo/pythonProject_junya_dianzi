<template>
  <div class="test-fixture-my-submit">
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
          v-model.trim="query.prodNo"
          size="small"
          clearable
          placeholder="生产型号"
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
        <el-select
          v-model="query.status"
          size="small"
          clearable
          placeholder="当前状态"
          class="query-select"
        >
          <el-option v-for="item in statusOptions" :key="item.value" :label="item.name" :value="item.value" />
        </el-select>
        <el-button type="primary" size="small" icon="el-icon-search" @click="search">查询</el-button>
        <el-button type="primary" size="small" icon="el-icon-refresh" @click="refresh">刷新</el-button>
        <el-button type="primary" size="small" icon="el-icon-plus" @click="goCreate">发起新流程</el-button>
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
        <vxe-column title="操作" width="160" fixed="left">
          <template #default="{ row }">
            <el-button v-if="row.CAN_CANCEL" type="text" size="small" icon="el-icon-close" @click.stop="cancelFlow(row)">撤销</el-button>
            <el-button v-if="row.CAPPLY_STATUS === '已完成'" type="text" size="small" icon="el-icon-download" @click.stop="downloadPdf(row)">下载PDF</el-button>
          </template>
        </vxe-column>
        <vxe-column field="CAPPLY_NO" title="申请单号" min-width="190" fixed="left">
          <template #default="{ row }">
            <el-button type="text" @click="goView(row)">{{ row.CAPPLY_NO }}</el-button>
          </template>
        </vxe-column>
        <vxe-column field="CPRODUCTION_MODEL" title="生产型号" min-width="150" />
        <vxe-column field="CCUSTOMER_CODE" title="客户代码" min-width="120" />
        <vxe-column field="CFIXTURE_TYPE" title="测试架类型" min-width="160" />
        <vxe-column field="CORDER_AREA" title="订单面积(㎡)" min-width="120" />
        <vxe-column field="CDELIVERY_DATE" title="交期" min-width="120" :formatter="deliveryDateFormatter" />
        <vxe-column field="CAPPLICANT_NAME" title="申请人" min-width="100" />
        <vxe-column field="CDATETIME_CREATED" title="申请时间" min-width="165" />
        <vxe-column field="CAPPLY_STATUS" title="当前状态" min-width="150" />
        <vxe-column field="CCURRENT_NODE_NAME" title="当前节点" min-width="140" />
        <vxe-column field="CCURRENT_APPROVER_NAMES" title="当前处理人" min-width="120" />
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
  </div>
</template>

<script>
import { GetMyTestFixtureList, CancelTestFixture, GetTestFixtureStatusOptions, DownloadTestFixturePdf } from './api'

export default {
  name: 'TestFixtureApplicationMySubmit',
  data() {
    return {
      loading: false,
      tableData: [],
      statusOptions: [],
      query: { applyNo: '', prodNo: '', applyTimes: [], status: null },
      page: { pageIndex: 1, pageSize: 10, total: 0 }
    }
  },
  created() {
    this.loadOptions()
    this.loadData()
  },
  watch: {
    '$route.query.refresh': {
      handler() { this.loadData() }
    }
  },
  methods: {
    ok(res) { return res && res.code === 200 && res.data && res.data.Success },
    // 后端业务异常以 ex.ToString() 返回，只取可读内容避免把异常类型和堆栈弹给用户
    msg(res) {
      const raw = (res && res.data && res.data.Content) || ''
      const text = String(raw)
        .replace(/^(System\.)?Exception:\s*/i, '')
        .split(/\r?\n/)[0]
        .split(/\s+at\s+/)[0]
        .trim()
      return text || '操作失败'
    },
    // 交期非空时按 yyyy-MM-dd 展示，空值保持为空
    deliveryDateFormatter({ cellValue }) {
      if (cellValue == null || cellValue === '') return ''
      const text = String(cellValue).trim()
      const matched = text.match(/^(\d{4})-(\d{2})-(\d{2})/)
      if (matched) return `${matched[1]}-${matched[2]}-${matched[3]}`
      const d = new Date(text)
      if (Number.isNaN(d.getTime())) return text
      const p = (n) => String(n).padStart(2, '0')
      return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}`
    },
    loadOptions() {
      GetTestFixtureStatusOptions().then(res => {
        if (this.ok(res)) this.statusOptions = res.data.Datas || []
      }).catch(() => { this.statusOptions = [] })
    },
    loadData() {
      this.loading = true
      const times = this.query.applyTimes || []
      GetMyTestFixtureList({
        applyNo: this.query.applyNo,
        prodNo: this.query.prodNo,
        status: this.query.status,
        startDate: times[0] || '',
        endDate: times[1] || '',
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
      }).catch(e => {
        this.tableData = []
        this.page.total = 0
        this.$message.error((e && e.message) || '查询失败')
      }).finally(() => {
        this.loading = false
      })
    },
    search() { this.page.pageIndex = 1; this.loadData() },
    refresh() {
      this.query = { applyNo: '', prodNo: '', applyTimes: [], status: null }
      this.page.pageIndex = 1
      this.loadData()
    },
    goCreate() {
      this.$router.push({ path: '/TestFixtureApplicationForm', query: { action: 'add', from: 'submit' } })
    },
    goView(row) {
      this.$router.push({ path: '/TestFixtureApplicationForm', query: { action: 'view', id: row.CID, from: 'submit' } })
    },
    cancelFlow(row) {
      this.$prompt('请输入撤销原因', '撤销流程', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        inputType: 'textarea',
        inputPlaceholder: '请输入撤销原因',
        inputValidator: (v) => (v && v.trim() ? true : '撤销原因不能为空')
      }).then(({ value }) => {
        return CancelTestFixture({ CID: row.CID, comment: value }).then(res => {
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.loadData()
          } else {
            this.$message.error(this.msg(res))
          }
        })
      }).catch(() => {})
    },
    downloadPdf(row) {
      DownloadTestFixturePdf({ id: row.CID }).then(res => {
        if (!this.ok(res)) {
          this.$message.error(this.msg(res))
          return
        }
        const datas = res.data && res.data.Datas
        if (!datas || !datas.fileBase64) {
          this.$message.error('下载失败：未收到PDF内容')
          return
        }
        const bytes = atob(datas.fileBase64)
        const arr = new Uint8Array(bytes.length)
        for (let i = 0; i < bytes.length; i++) {
          arr[i] = bytes.charCodeAt(i)
        }
        const blob = new Blob([arr], { type: 'application/pdf' })
        const url = window.URL.createObjectURL(blob)
        const link = document.createElement('a')
        link.href = url
        link.download = datas.fileName || `测试架采购申请单_${row.CAPPLY_NO || row.CID}.pdf`
        document.body.appendChild(link)
        link.click()
        document.body.removeChild(link)
        window.URL.revokeObjectURL(url)
      }).catch(e => {
        this.$message.error((e && e.message) || '下载PDF失败')
      })
    },
    onPageChange(value) { this.page.pageIndex = value; this.loadData() },
    onSizeChange(value) { this.page.pageSize = value; this.page.pageIndex = 1; this.loadData() }
  }
}
</script>

<style lang="scss">
.test-fixture-my-submit {
  height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  .query-input { width: 180px; margin-right: 8px; }
  .query-date { width: 320px; margin-right: 8px; }
  .query-select { width: 200px; margin-right: 8px; }
  .table-wrapper { flex: 1; min-height: 0; overflow: hidden; display: flex; flex-direction: column; }
  .table-wrapper .vxe-table { flex: 1; min-height: 0; }
  .table-wrapper .vxe-table.size--mini .vxe-body--column > .vxe-cell,
  .table-wrapper .vxe-table.size--mini .vxe-header--column > .vxe-cell { padding: 2px 6px; line-height: 20px; font-size: 12px; }
  .pager { flex-shrink: 0; padding: 9px 8px; text-align: right; border-top: 1px solid #e8eaec; }
}
</style>
