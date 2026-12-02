<template>
  <div class="test-fixture-form">
    <div class="page-header">
      <div class="page-title">测试架采购申请流程</div>
      <div class="top-actions">
        <el-button size="small" icon="el-icon-back" @click="goBack">返回</el-button>
        <el-button v-if="canSubmit" type="primary" size="small" icon="el-icon-check" :loading="submitting" @click="handleSubmit">提交</el-button>
        <template v-else-if="canApprove">
          <el-button type="success" size="small" icon="el-icon-check" :loading="submitting" @click="openApproveDialog('通过')">通过</el-button>
          <el-button type="danger" size="small" icon="el-icon-close" :loading="submitting" @click="openApproveDialog('驳回')">驳回</el-button>
        </template>
      </div>
    </div>

    <div class="form-body" v-loading="loading">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="150px" size="small" class="form-container">
        <!-- 模块1：基本信息 -->
        <el-card shadow="never" class="section-card">
          <div slot="header" class="card-header">基本信息</div>
          <el-row :gutter="16">
            <el-col :span="8">
              <el-form-item label="申请单号" prop="applyNo">
                <el-input v-model="form.applyNo" disabled placeholder="系统自动生成" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="申请人姓名" prop="applyUserName">
                <el-input v-model="form.applyUserName" disabled />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="申请时间" prop="applyTime">
                <el-date-picker v-model="form.applyTime" type="datetime" value-format="yyyy-MM-dd HH:mm:ss" format="yyyy-MM-dd HH:mm:ss" disabled style="width:100%" />
              </el-form-item>
            </el-col>
          </el-row>
        </el-card>

        <!-- 模块2：测试架外发加工要求 -->
        <el-card shadow="never" class="section-card">
          <div slot="header" class="card-header">测试架外发加工要求</div>
          <el-row :gutter="16">
            <el-col :span="8">
              <el-form-item label="生产型号" prop="prodNo">
                <el-input v-model="form.prodNo" placeholder="请输入生产型号" :disabled="!canEditApplicantFields" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客户代码" prop="customerCode">
                <el-input v-model="form.customerCode" placeholder="请输入客户代码" :disabled="!canEditApplicantFields" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="成品板厚(mm)" prop="boardThickness">
                <el-input v-model="form.boardThickness" placeholder="大于0，最多2位小数" :disabled="!canEditApplicantFields" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="测试点数" prop="testPoints">
                <el-input v-model="form.testPoints" placeholder="请输入正整数" :disabled="!canEditApplicantFields" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="一次测试单元数(套)" prop="unitCount">
                <el-input v-model="form.unitCount" placeholder="请输入正整数" :disabled="!canEditApplicantFields" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="申请类型" prop="applicationType">
                <el-select v-model="form.applicationType" placeholder="请选择申请类型" style="width:100%" :disabled="!canEditApplicantFields" @change="onApplicationTypeChange">
                  <el-option v-for="option in applicationTypes" :key="option.value" :label="option.label" :value="option.value" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8" v-if="form.applicationType === 'ADD'">
              <el-form-item label="现有测试架套数" prop="existFixtureCount">
                <el-input v-model="form.existFixtureCount" placeholder="请输入正整数" :disabled="!canEditApplicantFields" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="测试架类型" prop="fixtureType">
                <el-select v-model="form.fixtureType" clearable placeholder="请选择测试架类型" style="width:100%" :disabled="!canEditApplicantFields && !isProductionReview">
                  <el-option v-for="option in fixtureTypes" :key="option.value" :label="option.label" :value="option.value" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="骏亚电子提供" prop="provideItems">
                <el-select v-model="form.provideItems" clearable placeholder="请选择" style="width:100%" :disabled="!canEditApplicantFields">
                  <el-option v-for="option in provideOptions" :key="option.value" :label="option.label" :value="option.value" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="24">
              <el-form-item label="备注" prop="remark">
                <el-input v-model="form.remark" type="textarea" :rows="4" maxlength="2000" show-word-limit placeholder="请输入备注" :disabled="!canEditApplicantFields" />
              </el-form-item>
            </el-col>
          </el-row>
        </el-card>

        <!-- 模块3：订单信息 -->
        <el-card shadow="never" class="section-card">
          <div slot="header" class="card-header">订单信息</div>
          <el-row :gutter="16">
            <el-col :span="8">
              <el-form-item label="订单面积(㎡)" prop="orderArea">
                <el-input v-model="form.orderArea" placeholder="大于0，最多2位小数" :disabled="!isPlanReview" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="治具费用支付方" prop="fixtureCostPayer">
                <el-radio-group v-model="form.fixtureCostPayer" :disabled="!isPlanReview">
                  <el-radio v-for="option in fixtureCostPayers" :key="option.value" :label="option.value">{{ option.label }}</el-radio>
                </el-radio-group>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="交期" prop="deliveryDate">
                <el-date-picker v-model="form.deliveryDate" type="date" value-format="yyyy-MM-dd" format="yyyy-MM-dd" placeholder="请选择交期" style="width:100%" :disabled="!isPlanReview" />
              </el-form-item>
            </el-col>
          </el-row>
        </el-card>

        <!-- 模块4：附件信息 -->
        <el-card shadow="never" class="section-card">
          <div slot="header" class="card-header card-header-flex">
            <span>附件信息</span>
            <el-upload v-if="canEditApplicantFields" :show-file-list="false" :http-request="(o) => handleAttachUpload(o)" accept="*/*">
              <el-button size="small" type="primary">上传</el-button>
            </el-upload>
          </div>
          <vxe-table border resizable show-overflow highlight-hover-row :data="form.attachList">
            <vxe-column title="操作" width="140">
              <template #default="{ row, rowIndex }">
                <el-link v-if="canEditApplicantFields" type="danger" :underline="false" @click="removeRow('attachList', rowIndex)">删除</el-link>
                <el-link type="primary" :underline="false" style="margin-left:8px" @click="downloadRow(row)">下载</el-link>
                <el-link v-if="canPreview(row)" type="primary" :underline="false" style="margin-left:8px" @click="previewRow(row)">预览</el-link>
              </template>
            </vxe-column>
            <vxe-column field="fileName" title="附件名称" min-width="200" />
            <vxe-column field="nodeName" title="上传节点" min-width="140" />
            <vxe-column field="uploadUser" title="上传人" min-width="120" />
            <vxe-column field="uploadTime" title="上传时间" min-width="170" />
          </vxe-table>
        </el-card>

        <!-- 模块5：审批记录 -->
        <el-card shadow="never" class="section-card">
          <div slot="header" class="card-header">审批记录</div>
          <vxe-table border resizable show-overflow highlight-hover-row :data="approveLogs">
            <vxe-column field="nodeName" title="审批节点" min-width="140" />
            <vxe-column field="approveUserName" title="审批人" min-width="120" />
            <vxe-column field="approveTime" title="审批时间" min-width="170" />
            <vxe-column field="action" title="审批动作" min-width="100" />
            <vxe-column field="remark" title="审批备注" min-width="220" />
          </vxe-table>
        </el-card>
      </el-form>
    </div>

    <el-dialog :title="approveDialog.action" :visible.sync="approveDialog.visible" width="420px" append-to-body>
      <el-form :model="approveDialog" :rules="approveDialogRules" ref="approveRef" label-width="80px" size="small">
        <el-form-item label="审核备注" prop="remark">
          <el-input v-model="approveDialog.remark" type="textarea" :rows="4" placeholder="请输入审核备注" />
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button size="small" @click="approveDialog.visible = false">取消</el-button>
        <el-button size="small" type="primary" :loading="submitting" @click="confirmApprove">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { GenerateTestFixtureNo, GetTestFixtureCurrentUser, SubmitTestFixture, ApproveTestFixture, RejectTestFixture, UploadTestFixtureAttach, DeleteTestFixtureAttach, GetTestFixtureApproveLogs, GetTestFixtureById, GetTestFixtureDictionaryOptions, GetTestFixtureDocPreview } from './api'
import { getLocalStorageStore, getCookie } from '@/util/setStore'
import * as XLSX from 'xlsx'

const isPositiveInt = (v) => /^[1-9]\d*$/.test(String(v))
const isMoney2 = (v) => /^(0\.\d{1,2}|[1-9]\d*(\.\d{1,2})?)$/.test(String(v)) && Number(v) > 0

// 流程节点序号约定，与主表 CCURRENT_NODE_SEQ / 节点 CNODE_SEQ 对应（需与数据库流程节点配置保持一致）
const NODE_SEQ = {
  ENGINEERING: 10, // 工程部审核
  PLAN: 20, // 计划部审核
  PRODUCTION: 30, // 生产部审核
  DIRECTOR: 40, // 制造总监审核
  TECH_DIRECTOR: 50, // 技术总监审核
  GENERAL_MANAGER: 60 // 总经理审核（仅“二+四线测试架”需要）
}

const emptyForm = () => ({
  applyNo: '',
  applyUserName: '',
  applyTime: '',
  applicationType: '',
  prodNo: '',
  customerCode: '',
  boardThickness: '',
  provideItems: '',
  testPoints: '',
  unitCount: '',
  orderArea: '',
  existFixtureCount: '',
  fixtureCostPayer: '',
  deliveryDate: '',
  fixtureType: '',
  remark: '',
  attachList: []
})

export default {
  name: 'TestFixtureApplicationForm',
  data() {
    const validateThickness = (rule, value, cb) => {
      if (value === '' || value == null) return cb(new Error('请输入成品板厚'))
      if (!isMoney2(value)) return cb(new Error('须为大于0的数，最多2位小数'))
      cb()
    }
    const validateInt = (msg) => (rule, value, cb) => {
      if (value === '' || value == null) return cb(new Error(msg))
      if (!isPositiveInt(value)) return cb(new Error('须为正整数'))
      cb()
    }
    return {
      loading: false,
      submitting: false,
      currentNode: '',
      currentNodeSeq: 0,
      applyStatus: '',
      applyId: 0,
      currentUserAccount: '',
      applicantAccount: '',
      currentApproverAccounts: '',
      form: emptyForm(),
      applicationTypes: [],
      fixtureTypes: [],
      provideOptions: [],
      fixtureCostPayers: [],
      approveLogs: [],
      approveDialog: { visible: false, action: '通过', remark: '' },
      approveDialogRules: { remark: [] },
      rules: {
        prodNo: [{ required: true, message: '请输入生产编号', trigger: 'blur' }],
        customerCode: [{ required: true, message: '请输入客户代码', trigger: 'blur' }],
        boardThickness: [{ required: true, validator: validateThickness, trigger: 'blur' }],
        provideItems: [{ required: true, message: '请选择骏亚电子提供方式', trigger: 'change' }],
        testPoints: [{ required: true, validator: validateInt('请输入测试点数'), trigger: 'blur' }],
        unitCount: [{ required: true, validator: validateInt('请输入一次测试单元数'), trigger: 'blur' }],
        orderArea: [{ validator: (rule, value, cb) => {
          if (!this.isPlanReview) return cb()
          if (value === '' || value == null) return cb(new Error('请输入订单面积'))
          if (!isMoney2(value)) return cb(new Error('须为大于0的数，最多2位小数'))
          cb()
        }, trigger: 'blur' }],
        applicationType: [{ required: true, message: '请选择申请类型', trigger: 'change' }],
        existFixtureCount: [{ validator: (rule, value, cb) => {
          if (this.form.applicationType !== 'ADD') return cb()
          if (!isPositiveInt(value)) return cb(new Error('请输入正整数'))
          cb()
        }, trigger: 'blur' }],
        fixtureCostPayer: [{ validator: (rule, value, cb) => {
          if (!this.isPlanReview) return cb()
          if (!value) return cb(new Error('请选择治具费用支付方'))
          cb()
        }, trigger: 'change' }],
        deliveryDate: [{ validator: (rule, value, cb) => {
          if (!this.isPlanReview) return cb()
          if (!value) return cb(new Error('请选择交期'))
          cb()
        }, trigger: 'change' }],
        fixtureType: [{ validator: (rule, value, cb) => {
          if (this.isProductionReview && !value) return cb(new Error('生产部审核时必须选择测试架类型'))
          cb()
        }, trigger: 'change' }]
      }
    }
  },
  computed: {
    isClosed() { return ['已撤销', '已完成', '已取消'].includes(this.applyStatus) },
    // 只有审批中的单据才处于流程流转中（已驳回/已撤销/已完成等终态一律只读）
    isApproving() { return this.applyStatus === '审批中' },
    // 当前操作人是否为流程当前处理人；新单（无申请人）默认允许提交
    isCurrentHandler() {
      const me = (this.currentUserAccount || '').toLowerCase()
      if (!this.applyId) return true
      if (['草稿', '驳回', '已驳回', ''].includes(this.applyStatus)) {
        // 草稿/驳回阶段的处理人是申请人
        return !this.applicantAccount || this.applicantAccount.toLowerCase() === me
      }
      const approvers = (this.currentApproverAccounts || '').split(',').map(x => x.trim().toLowerCase()).filter(Boolean)
      return approvers.includes(me)
    },
    canSubmit() { return this.isCurrentHandler && !this.isClosed && ['草稿', '驳回', '已驳回', ''].includes(this.applyStatus) },
    canApprove() { return this.isCurrentHandler && !this.isClosed && !this.canSubmit },
    canEditApplicantFields() { return this.isCurrentHandler && !this.isClosed && ['草稿', '驳回', '已驳回', ''].includes(this.applyStatus) },
    // 终态单据全表单只读，仅保留下载等非编辑操作
    // 只有处于审批中、且当前节点是计划部审核、且操作人正是该节点审批人时，订单信息才可编辑；
    // 其他节点、已驳回、已撤销、非本节点审批人一律只读
    isPlanReview() { return this.isApproving && this.isCurrentHandler && this.currentNodeSeq === NODE_SEQ.PLAN },
    isProductionReview() { return this.isApproving && this.isCurrentHandler && this.currentNodeSeq === NODE_SEQ.PRODUCTION },
  },
  created() { this.init() },
  watch: {
    // 同一路由下切换单据（查看已撤销单 -> 发起新流程）不会重建组件，需要按查询参数重新初始化
    '$route.query': {
      handler() {
        this.resetState()
        this.init()
      }
    }
  },
  methods: {
    ok(res) { return res && res.code === 200 && res.data && res.data.Success },
    // 后端业务异常以 ex.ToString() 返回，这里只取第一行可读内容，避免把异常类型和堆栈直接弹给用户
    msg(res) {
      const raw = (res && res.data && res.data.Content) || ''
      const text = String(raw)
        .replace(/^(System\.)?Exception:\s*/i, '')
        .split(/\r?\n/)[0]
        .split(/\s+at\s+/)[0]
        .trim()
      return text || '操作失败'
    },
    getUserInfo() { return getLocalStorageStore('userInfo') || getCookie('userInfo') || {} },
    formatDateTime(v) {
      if (!v) return ''
      const d = new Date(v)
      if (Number.isNaN(d.getTime())) return v
      const p = (n) => String(n).padStart(2, '0')
      return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())} ${p(d.getHours())}:${p(d.getMinutes())}:${p(d.getSeconds())}`
    },
    // 清空上一次打开的单据残留数据，回到空白表单
    resetState() {
      this.form = emptyForm()
      this.applyId = 0
      this.currentNode = ''
      this.currentNodeSeq = 0
      this.applyStatus = ''
      this.applicantAccount = ''
      this.currentApproverAccounts = ''
      this.approveLogs = []
      this.approveDialog.visible = false
      this.approveDialog.action = '通过'
      this.approveDialog.remark = ''
      this.$refs.formRef && this.$refs.formRef.clearValidate()
    },
    async init() {
      this.loading = true
      // 申请人姓名优先从后端按当前登录账号取，取不到再回退到本地缓存的用户信息
      const user = this.getUserInfo()
      if (user.CDISPLAY_NAME || user.name) this.form.applyUserName = user.CDISPLAY_NAME || user.name
      this.form.applyTime = this.formatDateTime(new Date())
      try {
        const userRes = await GetTestFixtureCurrentUser()
        if (this.ok(userRes) && userRes.data.Datas) {
          if (userRes.data.Datas.userName) this.form.applyUserName = userRes.data.Datas.userName
          if (userRes.data.Datas.account) this.currentUserAccount = userRes.data.Datas.account
        }
      } catch (e) {
        // 取当前用户失败不阻断表单初始化
      }
      try {
        const [applyTypeRes, fixtureTypeRes, provideRes, payerRes] = await Promise.all([
          GetTestFixtureDictionaryOptions('TestFixtureApplyType'),
          GetTestFixtureDictionaryOptions('TestFixtureType'),
          GetTestFixtureDictionaryOptions('JYDZProvide'),
          GetTestFixtureDictionaryOptions('FixtureCostPayer')
        ])
        this.applicationTypes = this.ok(applyTypeRes) ? (applyTypeRes.data.Datas || []) : []
        this.fixtureTypes = this.ok(fixtureTypeRes) ? (fixtureTypeRes.data.Datas || []) : []
        this.provideOptions = this.ok(provideRes) ? (provideRes.data.Datas || []) : []
        this.fixtureCostPayers = this.ok(payerRes) ? (payerRes.data.Datas || []) : []
      } catch (e) {
        this.$message.error((e && e.message) || '初始化数据失败')
      }

      const id = Number(this.$route.query.id || 0)
      if (id > 0) {
        await this.loadDetail(id)
      } else {
        try {
          const noRes = await GenerateTestFixtureNo()
          if (this.ok(noRes)) this.form.applyNo = noRes.data.Datas || noRes.data.Content || ''
        } catch (e) {
          this.$message.error((e && e.message) || '生成单号失败')
        }
      }
      this.loading = false
    },
    // 按申请单ID回填表单、附件、当前节点和审批记录
    async loadDetail(id) {
      try {
        const res = await GetTestFixtureById({ id })
        if (!this.ok(res)) {
          this.$message.error(this.msg(res))
          return
        }
        const detail = res.data.Datas || {}
        const apply = detail.apply || {}
        const attachments = detail.attachments || []
        

        this.applyId = apply.CID || id
        // 当前节点名称由后端单独查询返回（apply 上没有该字段），取不到时兼容旧字段名；节点判断以序号为准
        this.currentNode = detail.currentNodeName || apply.CCURRENT_NODE_NAME || ''
        this.currentNodeSeq = Number(apply.CCURRENT_NODE_SEQ || 0)
        this.applyStatus = apply.CAPPLY_STATUS || ''
        this.applicantAccount = apply.CAPPLICANT_ACCOUNT || ''
        this.currentApproverAccounts = apply.CCURRENT_APPROVER_ACCOUNTS || ''
        Object.assign(this.form, {
          applyNo: apply.CAPPLY_NO || '',
          applyUserName: apply.CAPPLICANT_NAME || '',
          applyTime: apply.CDATETIME_CREATED || '',
          applicationType: apply.CAPPLICATION_TYPE || '',
          prodNo: apply.CPRODUCTION_MODEL || '',
          customerCode: apply.CCUSTOMER_CODE || '',
          boardThickness: apply.CBOARD_THICKNESS == null ? '' : String(apply.CBOARD_THICKNESS),
          provideItems: apply.CJYDZ_PROVIDE || '',
          testPoints: apply.CTEST_POINTS == null ? '' : String(apply.CTEST_POINTS),
          unitCount: apply.CUNIT_COUNT == null ? '' : String(apply.CUNIT_COUNT),
          orderArea: apply.CORDER_AREA == null ? '' : String(apply.CORDER_AREA),
          existFixtureCount: apply.CEXISTING_FIXTURE_COUNT == null ? '' : String(apply.CEXISTING_FIXTURE_COUNT),
          fixtureCostPayer: apply.CFIXTURE_COST_PAYER || '',
          deliveryDate: apply.CDELIVERY_DATE ? String(apply.CDELIVERY_DATE).substring(0, 10) : '',
          fixtureType: apply.CFIXTURE_TYPE || '',
          remark: apply.CREMARK || ''
        })
        this.form.attachList = attachments.filter(x => x.CATTACHMENT_TYPE !== '测试报告').map(this.mapAttachment)
        const logsRes = await GetTestFixtureApproveLogs({ id: this.applyId })
        const logs = this.ok(logsRes) ? logsRes.data.Datas : null
        this.approveLogs = Array.isArray(logs)
          ? logs.map(log => ({ ...log, approveUserName: log.CDISPLAY_NAME || log.approveUserName || log.approveUser || '' }))
          : []
      } catch (e) {
        this.$message.error((e && e.message) || '加载单据详情失败')
      }
    },
    mapAttachment(row) {
      return {
        CID: row.CID,
        fileName: row.CFILENAME || '',
        fileUrl: row.CFILE_PATH || '',
        attachmentType: row.CATTACHMENT_TYPE || '',
        fileSize: row.CFILE_SIZE || 0,
        fileExtension: String(row.CFILE_EXTENSION || '').replace(/^\./, ''),
        uploadAccount: row.CUPLOAD_ACCOUNT || '',
        uploadName: row.CUPLOAD_NAME || '',
        uploadTime: row.CUPLOAD_TIME || '',
        uploadNode: row.CUPLOAD_NODE || '',
        nodeName: row.CUPLOAD_NODE || this.currentNode,
        uploadUser: row.CUPLOAD_NAME || ''
      }
    },
    onApplicationTypeChange(value) {
      if (value === 'NEW') this.form.existFixtureCount = ''
      this.$refs.formRef && this.$refs.formRef.validateField('existFixtureCount')
    },
    async removeRow(list, idx) {
      const row = this.form[list][idx]
      if (row.CID) {
        try {
          const res = await DeleteTestFixtureAttach({ CID: row.CID })
          if (!this.ok(res)) {
            this.$message.error(this.msg(res))
            return
          }
        } catch (e) {
          this.$message.error((e && e.message) || '删除附件失败')
          return
        }
      }
      this.form[list].splice(idx, 1)
    },
    downloadRow(row) {
      if (row.fileUrl) window.open(row.fileUrl, '_blank')
      else this.$message.warning('附件地址不可用')
    },
    canPreview(row) {
      const extension = String(row.fileExtension || row.fileName || '').split('.').pop().toLowerCase()
      return ['doc', 'docx', 'pdf', 'xls', 'xlsx', 'ppt', 'pptx', 'jpeg', 'jpg', 'png', 'bmp'].includes(extension)
    },
    async previewRow(row) {
      if (!row.fileUrl) {
        this.$message.warning('附件地址不可用')
        return
      }
      const extension = String(row.fileExtension || row.fileName || '').split('.').pop().toLowerCase()
      if (['xls', 'xlsx'].includes(extension)) {
        await this.previewExcel(row)
        return
      }
      if (extension === 'doc' || extension === 'docx') {
        await this.previewWord(row)
        return
      }
      window.open(row.fileUrl, '_blank', 'noopener')
    },
    openPreviewWindow() {
      const previewWindow = window.open('', '_blank')
      if (!previewWindow) this.$message.warning('预览窗口被浏览器拦截，请允许打开新窗口后重试')
      return previewWindow
    },
    // 浏览器不会直接渲染 Excel，读取文件后转换为 HTML 表格，在新窗口中展示
    async previewExcel(row) {
      const previewWindow = this.openPreviewWindow()
      if (!previewWindow) return
      try {
        const response = await fetch(row.fileUrl)
        if (!response.ok) throw new Error('附件读取失败')
        const workbook = XLSX.read(await response.arrayBuffer(), { type: 'array' })
        const sheets = workbook.SheetNames.map(name => {
          const html = XLSX.utils.sheet_to_html(workbook.Sheets[name], { editable: false })
          return `<section><h3>${this.escapeHtml(name)}</h3>${html}</section>`
        }).join('')
        previewWindow.document.write(`<!doctype html><html><head><meta charset="utf-8"><title>${this.escapeHtml(row.fileName || 'Excel预览')}</title><style>body{margin:20px;font:14px Arial;color:#303133}h3{margin:18px 0 8px}table{border-collapse:collapse;min-width:600px}td,th{border:1px solid #dcdfe6;padding:6px 10px;white-space:pre-wrap}tr:nth-child(even){background:#f5f7fa}</style></head><body>${sheets}</body></html>`)
        previewWindow.document.close()
      } catch (e) {
        previewWindow.close()
        this.$message.error((e && e.message) || 'Excel预览失败')
      }
    },
    // Word(.doc/.docx) 交给后端 Spire.Doc 解析为段落 HTML，在新窗口展示，前端无需引入解析库
    async previewWord(row) {
      const previewWindow = this.openPreviewWindow()
      if (!previewWindow) return
      try {
        // 已保存附件按 CID 取文件；新上传未保存的附件（CID 为 0）用上传返回的临时地址预览
        const params = row.CID
          ? { CID: row.CID }
          : { url: row.fileUrl, fileName: row.fileName, extension: String(row.fileExtension || row.fileName || '').split('.').pop() }
        const res = await GetTestFixtureDocPreview(params)
        if (!this.ok(res)) {
          previewWindow.close()
          this.$message.error(this.msg(res))
          return
        }
        previewWindow.document.write(`<!doctype html><html><head><meta charset="utf-8"><title>${this.escapeHtml(row.fileName || 'Word预览')}</title><style>body{margin:0;padding:20px;background:#f0f2f5;font:14px/1.8 'Microsoft YaHei',Arial;color:#303133}.doc-page{max-width:900px;margin:0 auto;background:#fff;padding:32px 40px;box-shadow:0 1px 4px rgba(0,0,0,.12)}p{margin:4px 0;white-space:pre-wrap}</style></head><body><div class="doc-page">${res.data.Datas || '<p>文档内容为空。</p>'}</div></body></html>`)
        previewWindow.document.close()
      } catch (e) {
        previewWindow.close()
        this.$message.error((e && e.message) || 'Word预览失败')
      }
    },
    escapeHtml(value) {
      return String(value == null ? '' : value)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;')
    },
    handleAttachUpload(option) {
      const fd = new FormData()
      fd.append('formFile', option.file)
      fd.append('applyId', this.applyId || 0)
      fd.append('attachmentType', '申请附件')
      UploadTestFixtureAttach(fd).then((res) => {
        if (!this.ok(res)) {
          this.$message.error(this.msg(res))
          return
        }
        const data = (res.data && res.data.Datas) || {}
        const url = data.CFILE_PATH || data.filePath || ''
        if (!url) {
          this.$message.error('上传接口未返回文件地址')
          return
        }
        this.form.attachList.push({
          CID: data.CID,
          fileName: option.file.name,
          fileUrl: url,
          attachmentType: data.CATTACHMENT_TYPE || '申请附件',
          fileSize: data.CFILE_SIZE || 0,
          fileExtension: String(data.CFILE_EXTENSION || '').replace(/^\./, ''),
          uploadAccount: data.CUPLOAD_ACCOUNT || '',
          uploadName: data.CUPLOAD_NAME || '',
          uploadTime: data.CUPLOAD_TIME || this.formatDateTime(new Date()),
          uploadNode: data.CUPLOAD_NODE || '申请提交',
          nodeName: data.CUPLOAD_NODE || '申请提交',
          uploadUser: data.CUPLOAD_NAME || ''
        })
        this.$message.success('上传成功')
      }).catch((e) => {
        this.$message.error((e && e.message) || '上传失败')
      })
    },
    handleSubmit() {
      this.$refs.formRef.validate(async (valid) => {
        if (!valid) return
        this.submitting = true
        try {
          this.form.applyTime = this.form.applyTime || this.formatDateTime(new Date())
          const res = await SubmitTestFixture({ ...this.form, CID: this.applyId || 0 })
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            // 提交成功后关闭表单页返回我的发起，并触发列表刷新
            this.$router.push({ path: '/TestFixtureApplicationMySubmit', query: { refresh: Date.now() } })
          } else this.$message.error(this.msg(res))
        } catch (e) { this.$message.error((e && e.message) || '提交失败') }
        finally { this.submitting = false }
      })
    },
    openApproveDialog(action) {
      // 生产部审核点「通过」时先校验测试架类型，避免弹窗遮挡表单导致无法选择
      if (action === '通过' && this.isProductionReview && !this.form.fixtureType) {
        if (this.$refs.formRef) this.$refs.formRef.validateField('fixtureType', () => {})
        this.$message.warning('请先选择测试架类型，再提交审批')
        return
      }
      this.approveDialog.action = action
      this.approveDialog.remark = action === '通过' ? '通过' : ''
      this.approveDialogRules.remark = action === '驳回'
        ? [{ required: true, message: '驳回时审核备注必填', trigger: 'blur' }]
        : []
      this.approveDialog.visible = true
      this.$nextTick(() => this.$refs.approveRef && this.$refs.approveRef.clearValidate())
    },
    // 校验订单信息（订单面积、治具费用支付方、交期）是否填写完整，并回显行内错误
    validateOrderFields() {
      const fields = ['orderArea', 'fixtureCostPayer', 'deliveryDate']
      if (this.$refs.formRef) this.$refs.formRef.validateField(fields, () => {})
      const area = this.form.orderArea
      const areaValid = area !== '' && area != null && isMoney2(area)
      return areaValid && !!this.form.fixtureCostPayer && !!this.form.deliveryDate
    },
    confirmApprove() {
      this.$refs.approveRef.validate(async (valid) => {
        if (!valid) return
        // 计划部审核通过前，订单信息（订单面积、治具费用支付方、交期）必须填写完整
        if (this.approveDialog.action === '通过' && this.isPlanReview) {
          const orderValid = await this.validateOrderFields()
          if (!orderValid) {
            this.$message.warning('请先完善订单信息（订单面积、治具费用支付方、交期）')
            return
          }
        }
        // 生产部审核通过前，测试架类型必填
        if (this.approveDialog.action === '通过' && this.isProductionReview && !this.form.fixtureType) {
          if (this.$refs.formRef) this.$refs.formRef.validateField('fixtureType', () => {})
          this.$message.warning('请先选择测试架类型，再提交审批')
          return
        }
        this.submitting = true
        try {
          const api = this.approveDialog.action === '驳回' ? RejectTestFixture : ApproveTestFixture
          const payload = {
            CID: this.applyId,
            approveRemark: this.approveDialog.remark,
            orderArea: this.form.orderArea === '' || this.form.orderArea == null ? null : Number(this.form.orderArea),
            fixtureCostPayer: this.form.fixtureCostPayer || null,
            deliveryDate: this.form.deliveryDate || null,
            fixtureType: this.form.fixtureType || null
          }
          const res = await api(payload)
          if (this.ok(res)) {
            this.$message.success(this.msg(res))
            this.approveDialog.visible = false
            // 审批成功后关闭表单页返回我的待审，并触发列表刷新
            const from = this.$route.query.from
            if (from === 'pending') {
              this.$router.push({ path: '/TestFixtureApplicationMyPending', query: { refresh: Date.now() } })
            } else {
              this.$router.back()
            }
          } else this.$message.error(this.msg(res))
        } catch (e) { this.$message.error((e && e.message) || '操作失败') }
        finally { this.submitting = false }
      })
    },
    goBack() { this.$router.back() }
  }
}
</script>

<style lang="scss" scoped>
.test-fixture-form {
  min-height: calc(100vh - 130px);
  padding: 5px 10px 10px;
  background: #fff;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  overflow: visible;
  .page-header {
    position: sticky;
    top: 0;
    z-index: 50;
    flex-shrink: 0;
    width: 100%;
    background: #fff;
    padding: 8px 10px 4px;
    border-bottom: 1px solid #ebeef5;
    margin-bottom: 0;
    box-sizing: border-box;
  }
  .page-title {
    text-align: center;
    font-size: 17px;
    font-weight: 700;
    color: #303133;
    line-height: 12px;
    margin-bottom: 2px;
    height: 12px;
  }
  .top-actions {
    display: flex;
    align-items: center;
    gap: 8px;
    justify-content: flex-start;
    margin-bottom: 0;
  }
  .form-body { flex: 1; min-height: 0; overflow: visible; padding-top: 5px; }
  .form-container {
    .section-card { margin-bottom: 10px; }
    .section-card ::v-deep .el-card__header { padding: 4px 16px; }
    .card-header { font-weight: 600; color: #303133; line-height: 14px; }
    .card-header-flex { display: flex; align-items: center; justify-content: space-between; }
    .report-toolbar { display: flex; align-items: center; gap: 12px; }
    .provide-group { display: flex; flex-wrap: nowrap; white-space: nowrap; }
    .provide-group ::v-deep .el-checkbox { margin-right: 12px; }
    .provide-group ::v-deep .el-checkbox__label { padding-left: 6px; }
  }
  .status-dot {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 20px;
    height: 20px;
    border-radius: 50%;
    color: #fff;
    font-size: 12px;
    &.done { background: #67c23a; }
    &.pending { background: #e6a23c; }
  }
}
</style>
