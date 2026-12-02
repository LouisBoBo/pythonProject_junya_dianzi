<template>
  <div class="TestFixtureApplicationQuery">
    <div class="toolbarCla">
      <vxe-form :data="formData" title-align="right" title-colon>
        <vxe-form-item title="申请单号" field="applyNo">
          <template #default>
            <el-input style="width: 150px" size="mini" v-model="formData.applyNo" placeholder="请输入申请单号" clearable />
          </template>
        </vxe-form-item>
        <vxe-form-item title="申请人" field="applyUserName">
          <template #default>
            <el-input style="width: 120px" size="mini" v-model="formData.applyUserName" placeholder="请输入申请人" clearable />
          </template>
        </vxe-form-item>
        <vxe-form-item title="申请时间" field="applyTimes">
          <template #default>
            <el-date-picker
              style="width: 240px"
              size="mini"
              v-model="applyTimes"
              type="daterange"
              start-placeholder="开始日期"
              range-separator="至"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd"
            />
          </template>
        </vxe-form-item>
        <vxe-form-item title="生产型号" field="prodNo">
          <template #default>
            <el-input style="width: 140px" size="mini" v-model="formData.prodNo" placeholder="请输入生产型号" clearable />
          </template>
        </vxe-form-item>
        <vxe-form-item title="客户代码" field="customerCode">
          <template #default>
            <el-input style="width: 120px" size="mini" v-model="formData.customerCode" placeholder="请输入客户代码" clearable />
          </template>
        </vxe-form-item>
        <vxe-form-item title="测试架类型" field="fixtureType">
          <template #default>
            <el-select style="width: 170px" size="mini" v-model="formData.fixtureType" placeholder="全部" clearable>
              <el-option label="全部" value="" />
              <el-option v-for="t in fixtureTypes" :key="t.value" :label="t.label" :value="t.value" />
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="当前节点" field="nodeId">
          <template #default>
            <el-select style="width: 200px" size="mini" v-model="formData.nodeId" placeholder="全部" clearable>
              <el-option label="全部" value="" />
              <el-option v-for="n in nodeOptions" :key="n.value" :label="n.name" :value="n.value" />
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="流程状态" field="flowStatus">
          <template #default>
            <el-select style="width: 120px" size="mini" v-model="formData.flowStatus" placeholder="全部" clearable>
              <el-option label="全部" value="" />
              <el-option label="进行中" value="进行中" />
              <el-option label="已完成" value="已完成" />
              <el-option label="已撤销" value="已撤销" />
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="当前审核人" field="currentHandler">
          <template #default>
            <el-input style="width: 120px" size="mini" v-model="formData.currentHandler" placeholder="请输入审核人" clearable />
          </template>
        </vxe-form-item>
        <vxe-form-item title="完成时间" field="finishTimes">
          <template #default>
            <el-date-picker
              style="width: 240px"
              size="mini"
              v-model="finishTimes"
              type="daterange"
              start-placeholder="开始日期"
              range-separator="至"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd"
            />
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <template #default>
            <div class="btn-group">
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
              <vxe-button size="mini" icon="el-icon-refresh" @click="onReset">重置</vxe-button>
              <vxe-button status="primary" size="mini" icon="el-icon-download" :loading="exporting" @click="exportList">导出</vxe-button>
            </div>
          </template>
        </vxe-form-item>
      </vxe-form>
    </div>

    <vxe-table
      ref="xTable"
      :data="tableData"
      :loading="loading"
      size="mini"
      :header-row-config="{ height: 28 }"
      :row-config="{ height: 30 }"
      border
      stripe
      resizable
      show-overflow
      highlight-hover-row
      align="center"
    >
      <vxe-column type="seq" width="60" title="序号" fixed="left" :export-method="seqExportMethod" />
      <vxe-column field="applyNo" title="申请单号" width="180" fixed="left">
        <template #default="{ row }">
          <vxe-button type="text" status="primary" @click="goView(row)">{{ row.applyNo }}</vxe-button>
        </template>
      </vxe-column>
      <vxe-column field="applyUserName" title="申请人" width="100" />
      <vxe-column field="applyTime" title="申请时间" width="165" :formatter="formatDateTimeCell" />
      <vxe-column field="prodNo" title="生产型号" width="150" />
      <vxe-column field="customerCode" title="客户代码" width="110" />
      <vxe-column field="boardThickness" title="成品板厚(mm)" width="120" />
      <vxe-column field="applicationType" title="申请类型" width="110" :formatter="applyTypeFormatter" />
      <vxe-column field="existFixtureCount" title="现有测试架套数" width="130" />
      <vxe-column field="provideItems" title="骏亚电子提供" width="140" :formatter="provideFormatter" />
      <vxe-column field="testPoints" title="测试点数" width="100" />
      <vxe-column field="unitCount" title="一次测试单元数(套)" width="150" />
      <vxe-column field="orderArea" title="订单面积(㎡)" width="120" />
      <vxe-column field="fixtureCostPayer" title="治具费用支付方" width="140" :formatter="payerFormatter" />
      <vxe-column field="deliveryDate" title="交期" width="110" :formatter="formatDayCell" />
      <vxe-column field="fixtureType" title="测试架类型" width="160" :formatter="fixtureTypeFormatter" />
      <vxe-column field="currentNode" title="当前节点" width="180" />
      <vxe-column field="flowStatus" title="流程状态" width="100" />
      <vxe-column field="currentHandler" title="当前审核人" width="130" />
      <vxe-column field="finishTime" title="完成时间" width="165" :formatter="formatDateTimeCell" />
      <vxe-column title="操作" width="80" fixed="right">
        <template #default="{ row }">
          <vxe-button type="text" status="primary" @click="goView(row)">查看</vxe-button>
        </template>
      </vxe-column>
    </vxe-table>

    <vxe-pager
      align="right"
      size="small"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :total="Number(pageParams.totalResult)"
      :layouts="['PrevJump', 'PrevPage', 'JumpNumber', 'NextPage', 'NextJump', 'Sizes', 'FullJump', 'Total']"
      @page-change="pageChange"
    />
  </div>
</template>

<script>
import {
  SearchTestFixture,
  GetTestFixtureExportList,
  GetTestFixtureNodeOptions,
  GetTestFixtureDictionaryOptions,
} from './api'

const pad = (n) => String(n).padStart(2, '0')
const fmt = (d) => `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`

export default {
  name: 'TestFixtureApplicationQuery',
  data() {
    return {
      loading: false,
      exporting: false,
      tableData: [],
      applyTimes: [],
      finishTimes: [],
      fixtureTypes: [],
      nodeOptions: [],
      dicts: { applyType: {}, fixtureType: {}, provide: {}, payer: {} },
      formData: {
        applyNo: '',
        applyUserName: '',
        prodNo: '',
        customerCode: '',
        fixtureType: '',
        nodeId: '',
        flowStatus: '',
        currentHandler: ''
      },
      pageParams: { currentPage: 1, pageSize: 10, totalResult: 0 }
    }
  },
  created() {
    this.loadOptions()
  },
  mounted() {
    this.onSubmit()
  },
  methods: {
    ok(res) { return res && res.code === 200 && res.data && res.data.Success },
    // 后端业务异常以 ex.ToString() 返回，只取可读内容避免把异常类型和堆栈弹给用户
    msg(res) {
      const raw = (res && res.data && res.data.Content) || (res && res.errMsg) || ''
      const text = String(raw)
        .replace(/^(System\.)?Exception:\s*/i, '')
        .split(/\r?\n/)[0]
        .split(/\s+at\s+/)[0]
        .trim()
      return text || '操作失败'
    },
    // 日期/时间格式化：yyyy-MM-dd 或 yyyy-MM-dd HH:mm:ss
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
    // 字典编码 -> 名称；查询不到时原样展示，避免丢数据
    dictName(key, code) {
      if (code == null || code === '') return ''
      const map = this.dicts[key] || {}
      return map[code] != null ? map[code] : String(code)
    },
    applyTypeFormatter({ cellValue }) { return this.dictName('applyType', cellValue) },
    fixtureTypeFormatter({ cellValue }) { return this.dictName('fixtureType', cellValue) },
    provideFormatter({ cellValue }) { return this.dictName('provide', cellValue) },
    payerFormatter({ cellValue }) { return this.dictName('payer', cellValue) },
    // 加载测试架类型下拉与当前节点下拉（取数据库实际配置，避免节点名称写死失效）
    loadOptions() {
      Promise.all([
        GetTestFixtureDictionaryOptions('TestFixtureType').then(res => {
          this.fixtureTypes = this.ok(res) ? (res.data.Datas || []) : []
        }),
        GetTestFixtureNodeOptions().then(res => {
          this.nodeOptions = this.ok(res) ? (res.data.Datas || []) : []
        }),
        GetTestFixtureDictionaryOptions('TestFixtureApplyType').then(res => {
          this.dicts.applyType = this.ok(res) ? this.toMap(res.data.Datas) : {}
        }),
        GetTestFixtureDictionaryOptions('TestFixtureType').then(res => {
          this.dicts.fixtureType = this.ok(res) ? this.toMap(res.data.Datas) : {}
        }),
        GetTestFixtureDictionaryOptions('JYDZProvide').then(res => {
          this.dicts.provide = this.ok(res) ? this.toMap(res.data.Datas) : {}
        }),
        GetTestFixtureDictionaryOptions('FixtureCostPayer').then(res => {
          this.dicts.payer = this.ok(res) ? this.toMap(res.data.Datas) : {}
        })
      ]).catch(() => {
        this.$message.error('获取下拉选项失败')
      })
    },
    toMap(options) {
      return (options || []).reduce((acc, item) => {
        acc[item.value] = item.label
        return acc
      }, {})
    },
    buildParams() {
      return {
        ApplyNo: this.formData.applyNo,
        ApplyUserName: this.formData.applyUserName,
        ApplyStartDate: (this.applyTimes || [])[0] || null,
        ApplyEndDate: (this.applyTimes || [])[1] || null,
        ProdNo: this.formData.prodNo,
        CustomerCode: this.formData.customerCode,
        FixtureType: this.formData.fixtureType || null,
        NodeId: this.formData.nodeId || null,
        FlowStatus: this.formData.flowStatus,
        CurrentHandler: this.formData.currentHandler,
        FinishStartDate: (this.finishTimes || [])[0] || null,
        FinishEndDate: (this.finishTimes || [])[1] || null,
        PageSize: this.pageParams.pageSize,
        PageIndex: this.pageParams.currentPage
      }
    },
    fetchList() {
      this.loading = true
      SearchTestFixture(this.buildParams()).then(res => {
        if (this.ok(res)) {
          this.tableData = res.data.Datas || []
          this.pageParams.totalResult = res.data.TotalRows || 0
        } else {
          this.tableData = []
          this.pageParams.totalResult = 0
          this.$message.error(this.msg(res))
        }
      }).catch(() => {
        this.tableData = []
        this.pageParams.totalResult = 0
        this.$message.error('查询失败')
      }).finally(() => {
        this.loading = false
      })
    },
    // 导出序号列取值：导出的是外部传入的数据集，type=seq 列在导出时拿不到行号，改为按数据顺序赋值
    seqExportMethod({ row }) {
      return row._exportIndex
    },
    // 导出全部符合查询条件的数据（不分页），由后端一次性返回后前端生成 Excel
    exportList() {
      this.exporting = true
      GetTestFixtureExportList(this.buildParams()).then(res => {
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
          filename: '测试架申请单查询',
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
    onSubmit() {
      this.pageParams.currentPage = 1
      this.fetchList()
    },
    onReset() {
      this.formData = { applyNo: '', applyUserName: '', prodNo: '', customerCode: '', fixtureType: '', nodeId: '', flowStatus: '', currentHandler: '' }
      this.applyTimes = []
      this.finishTimes = []
      this.onSubmit()
    },
    pageChange() {
      this.fetchList()
    },
    goView(row) {
      this.$router.push({ path: '/TestFixtureApplicationForm', query: { action: 'view', id: row.CID, from: 'query' } })
    }
  }
}
</script>

<style lang="scss" scoped>
.TestFixtureApplicationQuery {
  padding: 5px 10px 10px 10px;
  background: #fff;
  .toolbarCla {
    padding: 4px;
    background: #fff;
    margin-bottom: 8px;
    :deep(.vxe-form) {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 4px;
      .vxe-form--item { margin: 0; padding: 0 4px; }
      .vxe-form--item-title { padding-right: 4px; color: #606266; }
      .btn-group { display: flex; gap: 8px; margin-left: 8px; }
    }
    :deep(.el-input__inner) { height: 28px; line-height: 28px; }
    :deep(.el-range-editor--mini) {
      .el-range-input { height: 26px; line-height: 26px; }
    }
  }
  :deep(.vxe-table--body-wrapper) { height: calc(100vh - 350px); }
  :deep(.vxe-table.size--mini .vxe-body--column > .vxe-cell),
  :deep(.vxe-table.size--mini .vxe-header--column > .vxe-cell) { padding: 2px 6px; line-height: 20px; font-size: 12px; }
}
</style>
