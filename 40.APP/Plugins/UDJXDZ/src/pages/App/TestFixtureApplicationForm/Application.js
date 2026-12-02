import Inherit from "../Inherit";
import styles from "./Application.less";
import scanurl from "../../../assets/img/scan.png";
import { Modal, View, Toast, ImagePicker } from "antd-mobile";
import * as Api from "./Api";
import { Input, Button, Spin, DatePicker, Select, Radio, InputNumber, message, Table } from "antd";
import moment from 'moment';
const { TextArea } = Input;
const { Option } = Select;
var key = '1'
const imgData = [];
const Alert = Modal.alert;
window.PressRight = () => {
  if (window.callback != undefined) {
    window.callback.PressRight();
  }
};
window.UpLoadBarCodeText = function (barcode) {
  window.callback.UpLoadBarCodeText(barcode);
};
window.Refresh = function () {
  if (window.callback != undefined) {
    window.callback.Refresh();
  }
};
const startFormat = "YYYY-MM-DD HH:mm:ss";
const dateFormat = 'YYYY-MM-DD';
export default class TestFixtureApplicationForm extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      loading: false,
      submitting: false,
      applyId: 0,
      applyNo: '',
      applyUserName: '',
      applyTime: moment().format('YYYY-MM-DD HH:mm:ss'),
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
      attachList: [],
      reportList: [],
      approveLogs: [],
      currentNodeSeq: 0,
      applyStatus: '',
      applicantAccount: '',
      currentApproverAccounts: '',
      currentUserAccount: '',
      applicationTypes: [],
      fixtureTypes: [],
      provideOptions: [],
      fixtureCostPayers: [],
      approveDialogVisible: false,
      approveAction: '通过',
      approveRemark: '',
      files: [],
      display: 'none',
    };
  }
  ReciveIp = (ip) => {
    global.constants.serverip = ip;
    this.init();
  };
  componentDidMount() {
    this.initUser(this);
    if (process.env.NODE_ENV == 'development') {
      this.init();
    }
  }
  init = async () => {
    const user = this.UserName || '系统';
    this.setState({ applyUserName: user });
    this.setState({ applyTime: moment().format('YYYY-MM-DD HH:mm:ss') });
    try {
      const userRes = await Api.GetCurrentUserInfo();
      if (userRes && userRes.Success && userRes.data) {
        if (userRes.data.userName) this.setState({ applyUserName: userRes.data.userName });
        if (userRes.data.account) this.setState({ currentUserAccount: userRes.data.account });
      }
    } catch (e) { }
    // load dictionaries
    try {
      const [a, b, c, d] = await Promise.all([
        Api.GetDictionaryOptions('TestFixtureApplyType'),
        Api.GetDictionaryOptions('TestFixtureType'),
        Api.GetDictionaryOptions('JYDZProvide'),
        Api.GetDictionaryOptions('FixtureCostPayer'),
      ]);
      this.setState({
        applicationTypes: (a && a.Success) ? (a.data || []) : [],
        fixtureTypes: (b && b.Success) ? (b.data || []) : [],
        provideOptions: (c && c.Success) ? (c.data || []) : [],
        fixtureCostPayers: (d && d.Success) ? (d.data || []) : [],
      });
    } catch (e) { }
    // load detail if id present
    let id = 0;
    try {
      const stored = localStorage.getItem('TestFixtureApplicationFormData');
      if (stored) {
        const obj = JSON.parse(stored);
        id = obj.id || 0;
      }
    } catch (e) { }
    if (!id) {
      // try url param
      try { id = Number(this.urlGetParam('id')) || 0; } catch (e) { id = 0; }
    }
    if (id > 0) {
      await this.loadDetail(id);
    } else {
      try {
        const noRes = await Api.GenerateTestFixtureNo();
        if (noRes && noRes.Success) this.setState({ applyNo: noRes.data || '' });
      } catch (e) { }
    }
  }
  loadDetail = async (id) => {
    try {
      const res = await Api.GetTestFixtureById({ id });
      if (!res || !res.Success) { message.error(this.formatMsg(res && res.msg)); return; }
      const detail = res.data || {};
      // detail may be {apply, currentNodeName, attachments, audits} but app GetTestFixtureById returns data = Datas which is object with apply etc.
      // The proxy unwraps Datas into data. So res.data = {apply, currentNodeName, attachments, audits}
      const apply = detail.apply || detail || {};
      const attachments = detail.attachments || [];
      const audits = detail.audits || [];
      this.setState({
        applyId: apply.CID || id,
        applyNo: apply.CAPPLY_NO || '',
        applyUserName: apply.CAPPLICANT_NAME || this.state.applyUserName,
        applyTime: apply.CDATETIME_CREATED || this.state.applyTime,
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
        currentNodeSeq: Number(apply.CCURRENT_NODE_SEQ || 0),
        applyStatus: apply.CAPPLY_STATUS || '',
        applicantAccount: apply.CAPPLICANT_ACCOUNT || '',
        currentApproverAccounts: apply.CCURRENT_APPROVER_ACCOUNTS || '',
        attachList: attachments.filter(x => x.CATTACHMENT_TYPE !== '测试报告').map(this.mapAttachment),
        reportList: attachments.filter(x => x.CATTACHMENT_TYPE === '测试报告').map(this.mapAttachment),
        approveLogs: Array.isArray(audits) ? audits.map(a => ({
          handled: !!(a.CACTOR_ACCOUNT),
          nodeName: a.CNODE_NAME,
          approveUser: a.CACTOR_NAME || a.CASSIGNED_NAMES || a.CACTOR_ACCOUNT,
          approveTime: a.CACTION_TIME,
          action: a.CACTION_TYPE,
          remark: a.CAUDIT_COMMENT,
        })) : [],
      });
      // fetch approve logs separately for full data
      try {
        const logsRes = await Api.GetApproveLogs({ id: apply.CID || id });
        if (logsRes && logsRes.Success) {
          const logs = logsRes.data;
          if (Array.isArray(logs)) {
            this.setState({
              approveLogs: logs.map(l => ({
                handled: l.handled,
                nodeName: l.nodeName,
                approveUser: l.approveUser,
                approveTime: l.approveTime,
                action: l.action,
                remark: l.remark,
              }))
            });
          }
        }
      } catch (e) { }
    } catch (e) {
      message.error((e && e.message) || '加载失败');
    }
  }
  mapAttachment = (row) => ({
    CID: row.CID,
    fileName: row.CFILENAME || '',
    fileUrl: row.CFILE_PATH || '',
    attachmentType: row.CATTACHMENT_TYPE || '',
    fileSize: row.CFILE_SIZE || 0,
    fileExtension: row.CFILE_EXTENSION || '',
    uploadAccount: row.CUPLOAD_ACCOUNT || '',
    uploadName: row.CUPLOAD_NAME || '',
    uploadTime: row.CUPLOAD_TIME || '',
    uploadNode: row.CUPLOAD_NODE || '',
    nodeName: row.CUPLOAD_NODE || '',
    uploadUser: row.CUPLOAD_NAME || '',
  })
  // 后端异常以 ex.ToString() 返回，这里只取第一行可读消息，避免把异常类型和堆栈直接展示给用户
  formatMsg = (raw) => {
    const text = String(raw || '')
      .replace(/^(System\.)?Exception:\s*/i, '')
      .split(/\r?\n/)[0]
      .split(/\s+at\s+/)[0]
      .trim();
    return text || '操作失败';
  }
  onChange = (e, type) => {
    let text = e?.target ? e.target.value : e;
    this.setState({ [type]: text });
  }
  onApplicationTypeChange = (value) => {
    if (value === 'NEW') this.setState({ existFixtureCount: '' });
  }
  // computed helpers
  isClosed = () => ['已撤销', '已完成', '已取消'].includes(this.state.applyStatus);
  isApproving = () => this.state.applyStatus === '审批中';
  isCurrentHandler = () => {
    const me = (this.state.currentUserAccount || '').toLowerCase();
    if (!this.state.applyId) return true;
    if (['草稿', '驳回', '已驳回', ''].includes(this.state.applyStatus)) {
      return !this.state.applicantAccount || this.state.applicantAccount.toLowerCase() === me;
    }
    const approvers = (this.state.currentApproverAccounts || '').split(',').map(x => x.trim().toLowerCase()).filter(Boolean);
    return approvers.includes(me);
  }
  canSubmit = () => this.isCurrentHandler() && !this.isClosed() && ['草稿', '驳回', '已驳回', ''].includes(this.state.applyStatus);
  canApprove = () => this.isCurrentHandler() && !this.isClosed() && !this.canSubmit();
  canEditApplicantFields = () => this.isCurrentHandler() && !this.isClosed() && ['草稿', '驳回', '已驳回', ''].includes(this.state.applyStatus);
  isPlanReview = () => this.isApproving() && this.isCurrentHandler() && this.state.currentNodeSeq === 20;
  isProductionReview = () => this.isApproving() && this.isCurrentHandler() && this.state.currentNodeSeq === 30;
  isReportUploadNode = () => this.isApproving() && this.isCurrentHandler() && this.state.currentNodeSeq === 50;

  // 与电脑端一致的正数/正整数校验
  isPositiveInt = (v) => /^[1-9]\d*$/.test(String(v));
  isMoney2 = (v) => /^(0\.\d{1,2}|[1-9]\d*(\.\d{1,2})?)$/.test(String(v)) && Number(v) > 0;

  handleSubmit = async () => {
    // basic validation
    if (!this.state.applicationType) { message.error('请选择申请类型'); return; }
    if (this.state.applicationType === 'ADD' && !this.isPositiveInt(this.state.existFixtureCount)) { message.error('现有测试架套数须为正整数'); return; }
    if (!this.state.prodNo) { message.error('请输入生产型号'); return; }
    if (!this.state.customerCode) { message.error('请输入客户代码'); return; }
    if (!this.state.boardThickness) { message.error('请输入成品板厚'); return; }
    if (!this.isMoney2(this.state.boardThickness)) { message.error('成品板厚须为大于0的数，最多2位小数'); return; }
    if (!this.state.provideItems) { message.error('请选择骏亚电子提供'); return; }
    if (!this.state.testPoints) { message.error('请输入测试点数'); return; }
    if (!this.isPositiveInt(this.state.testPoints)) { message.error('测试点数须为正整数'); return; }
    if (!this.state.unitCount) { message.error('请输入一次测试单元数'); return; }
    if (!this.isPositiveInt(this.state.unitCount)) { message.error('一次测试单元数须为正整数'); return; }
    this.setState({ submitting: true, display: 'flex' });
    try {
      const payload = {
        CID: this.state.applyId || 0,
        applyNo: this.state.applyNo,
        applicationType: this.state.applicationType,
        prodNo: this.state.prodNo,
        customerCode: this.state.customerCode,
        boardThickness: this.state.boardThickness,
        provideItems: this.state.provideItems,
        testPoints: this.state.testPoints,
        unitCount: this.state.unitCount,
        orderArea: this.state.orderArea === '' ? null : Number(this.state.orderArea),
        existFixtureCount: this.state.existFixtureCount === '' ? null : Number(this.state.existFixtureCount),
        fixtureCostPayer: this.state.fixtureCostPayer || null,
        deliveryDate: this.state.deliveryDate || null,
        fixtureType: this.state.fixtureType || null,
        attachList: this.state.attachList,
        reportList: this.state.reportList,
      };
      const res = await Api.SubmitTestFixture(payload);
      this.setState({ display: 'none' });
      if (res && res.Success) {
        message.success(res.msg || '提交成功');
        this.goBack();
        this.refrehFront();
      } else {
        message.error(this.formatMsg(res && res.msg));
      }
    } catch (e) {
      this.setState({ display: 'none' });
      message.error((e && e.message) || '提交失败');
    } finally {
      this.setState({ submitting: false });
    }
  }
  openApproveDialog = (action) => {
    if (action === '通过' && this.isProductionReview() && !this.state.fixtureType) {
      message.warning('请先选择测试架类型，再提交审批');
      return;
    }
    if (action === '通过' && this.isReportUploadNode()) {
      const has = (this.state.reportList || []).some(x => x && (x.CID || x.fileUrl));
      if (!has) { message.warning('请先上传测试报告，再提交审批'); return; }
    }
    this.setState({ approveDialogVisible: true, approveAction: action, approveRemark: '' });
  }
  confirmApprove = async () => {
    const action = this.state.approveAction;
    if (action === '驳回' && !this.state.approveRemark) {
      message.error('驳回时审核备注必填');
      return;
    }
    if (action === '通过' && this.isPlanReview()) {
      if (!this.state.orderArea || !this.state.fixtureCostPayer || !this.state.deliveryDate) {
        message.warning('请先完善订单信息（订单面积、治具费用支付方、交期）');
        return;
      }
    }
    if (action === '通过' && this.isProductionReview() && !this.state.fixtureType) {
      message.warning('请先选择测试架类型，再提交审批');
      return;
    }
    if (action === '通过' && this.isReportUploadNode()) {
      const has = (this.state.reportList || []).some(x => x && (x.CID || x.fileUrl));
      if (!has) { message.warning('请先上传测试报告，再提交审批'); return; }
    }
    this.setState({ submitting: true, display: 'flex' });
    try {
      const api = action === '驳回' ? Api.RejectTestFixture : Api.ApproveTestFixture;
      const payload = {
        CID: this.state.applyId,
        approveRemark: this.state.approveRemark,
        orderArea: this.state.orderArea === '' ? null : Number(this.state.orderArea),
        fixtureCostPayer: this.state.fixtureCostPayer || null,
        deliveryDate: this.state.deliveryDate || null,
        fixtureType: this.state.fixtureType || null,
      };
      const res = await api(payload);
      this.setState({ display: 'none' });
      if (res && res.Success) {
        message.success(action === '驳回' ? '驳回成功' : '审核成功');
        this.setState({ approveDialogVisible: false });
        this.goBack();
        this.refrehFront();
      } else {
        message.error(this.formatMsg(res && res.msg));
      }
    } catch (e) {
      this.setState({ display: 'none' });
      message.error((e && e.message) || '操作失败');
    } finally {
      this.setState({ submitting: false });
    }
  }
  handleAttachUpload = async (file, listKey) => {
    const isReport = listKey === 'reportList';
    const fd = new FormData();
    fd.append('formFile', file);
    fd.append('applyId', this.state.applyId || 0);
    fd.append('attachmentType', isReport ? '测试报告' : '申请附件');
    this.setState({ display: 'flex' });
    try {
      const res = await Api.UploadAttach(fd);
      this.setState({ display: 'none' });
      if (!res || !res.Success) { message.error(this.formatMsg(res && res.msg)); return; }
      const data = res.data || {};
      const url = data.CFILE_PATH || data.filePath || '';
      if (!url) { message.error('上传接口未返回文件地址'); return; }
      const row = {
        CID: data.CID,
        fileName: file.name,
        fileUrl: url,
        attachmentType: data.CATTACHMENT_TYPE || (isReport ? '测试报告' : '申请附件'),
        fileSize: data.CFILE_SIZE || 0,
        fileExtension: data.CFILE_EXTENSION || '',
        uploadAccount: data.CUPLOAD_ACCOUNT || '',
        uploadName: data.CUPLOAD_NAME || '',
        uploadTime: data.CUPLOAD_TIME || moment().format('YYYY-MM-DD HH:mm:ss'),
        uploadNode: data.CUPLOAD_NODE || (isReport ? '上传测试报告' : '申请提交'),
        nodeName: data.CUPLOAD_NODE || (isReport ? '上传测试报告' : '申请提交'),
        uploadUser: data.CUPLOAD_NAME || '',
      };
      this.setState(prev => ({ [listKey]: [...prev[listKey], row] }));
      message.success('上传成功');
    } catch (e) {
      this.setState({ display: 'none' });
      message.error((e && e.message) || '上传失败');
    }
  }
  removeRow = async (listKey, idx) => {
    const row = this.state[listKey][idx];
    if (row.CID) {
      try {
        const res = await Api.DeleteAttach({ CID: row.CID });
        if (!res || !res.Success) { message.error(this.formatMsg(res && res.msg)); return; }
      } catch (e) { message.error((e && e.message) || '删除失败'); return; }
    }
    this.setState(prev => {
      const arr = [...prev[listKey]];
      arr.splice(idx, 1);
      return { [listKey]: arr };
    });
  }
  downloadRow = (row) => {
    if (row.fileUrl) window.open(row.fileUrl, '_blank');
    else message.warning('附件地址不可用');
  }
  goBack = () => {
    if (process.env.NODE_ENV == 'development') {
      if (window.history.length > 1) window.history.back();
      return;
    }
    try { super.refrehFront(); } catch (e) { }
    super.goBack();
  }
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    this.UserName = data[1];
    this.UserCode = data[0];
  };

  render() {
    const s = this.state;
    const canSubmit = this.canSubmit();
    const canApprove = this.canApprove();
    const canEditApplicant = this.canEditApplicantFields();
    const isPlan = this.isPlanReview();
    const isProd = this.isProductionReview();
    const isReport = this.isReportUploadNode();
    return (
      <div className={styles.container}>
        <div className={styles.box}>
          <View>
            <View className={styles.flex} style={{ justifyContent: 'space-between', alignItems: 'center' }}>
              <Button size="small" onClick={() => this.goBack()}>返回</Button>
              <span style={{ fontWeight: 700 }}>测试架采购申请流程</span>
              <span></span>
            </View>
            <View className={styles.flex} style={{ marginTop: 8 }}>
              {canSubmit && <Button type="primary" size="small" onClick={() => this.handleSubmit()} disabled={s.submitting}>提交</Button>}
              {canApprove && <>
                <Button type="primary" size="small" onClick={() => this.openApproveDialog('通过')} disabled={s.submitting} style={{ marginLeft: 8, background: '#52c41a', borderColor: '#52c41a' }}>通过</Button>
                <Button danger size="small" onClick={() => this.openApproveDialog('驳回')} disabled={s.submitting} style={{ marginLeft: 8 }}>驳回</Button>
              </>}
            </View>
          </View>

          {/* 基本信息 */}
          <View className={styles.section}>
            <View className={styles.sectionTitle}>基本信息</View>
            <View className={styles.flex}><span className={styles.label}>申请单号：</span><Input value={s.applyNo} disabled style={{ flex: 1 }} /></View>
            <View className={styles.flex}><span className={styles.label}>申请人姓名：</span><Input value={s.applyUserName} disabled style={{ flex: 1 }} /></View>
            <View className={styles.flex}><span className={styles.label}>申请时间：</span><Input value={s.applyTime} disabled style={{ flex: 1 }} /></View>
          </View>

          {/* 测试架外发加工要求 */}
          <View className={styles.section}>
            <View className={styles.sectionTitle}>测试架外发加工要求</View>
            <View className={styles.flex}><span className={styles.label}>生产型号：</span><Input value={s.prodNo} disabled={!canEditApplicant} onChange={e => this.onChange(e, 'prodNo')} style={{ flex: 1 }} /></View>
            <View className={styles.flex}><span className={styles.label}>客户代码：</span><Input value={s.customerCode} disabled={!canEditApplicant} onChange={e => this.onChange(e, 'customerCode')} style={{ flex: 1 }} /></View>
            <View className={styles.flex}><span className={styles.label}>成品板厚(mm)：</span><Input value={s.boardThickness} placeholder="大于0，最多2位小数" disabled={!canEditApplicant} onChange={e => this.onChange(e, 'boardThickness')} style={{ flex: 1 }} /></View>
            <View className={styles.flex}><span className={styles.label}>测试点数：</span><Input value={s.testPoints} placeholder="请输入正整数" disabled={!canEditApplicant} onChange={e => this.onChange(e, 'testPoints')} style={{ flex: 1 }} /></View>
            <View className={styles.flex}><span className={styles.label}>一次测试单元数(套)：</span><Input value={s.unitCount} placeholder="请输入正整数" disabled={!canEditApplicant} onChange={e => this.onChange(e, 'unitCount')} style={{ flex: 1 }} /></View>
            <View className={styles.flex}><span className={styles.label}>申请类型：</span>
              <Select value={s.applicationType || undefined} disabled={!canEditApplicant} onChange={v => { this.onChange(v, 'applicationType'); this.onApplicationTypeChange(v); }} style={{ flex: 1 }}>
                {s.applicationTypes.map(o => <Option key={o.value} value={o.value}>{o.label}</Option>)}
              </Select>
            </View>
            {s.applicationType === 'ADD' && (
              <View className={styles.flex}><span className={styles.label}>现有测试架套数：</span><Input value={s.existFixtureCount} placeholder="请输入正整数" disabled={!canEditApplicant} onChange={e => this.onChange(e, 'existFixtureCount')} style={{ flex: 1 }} /></View>
            )}
            <View className={styles.flex}><span className={styles.label}>测试架类型：</span>
              <Select value={s.fixtureType || undefined} disabled={!canEditApplicant && !isProd} onChange={v => this.onChange(v, 'fixtureType')} style={{ flex: 1 }} allowClear>
                {s.fixtureTypes.map(o => <Option key={o.value} value={o.value}>{o.label}</Option>)}
              </Select>
            </View>
            <View className={styles.flex}><span className={styles.label}>骏亚电子提供：</span>
              <Select value={s.provideItems || undefined} disabled={!canEditApplicant} onChange={v => this.onChange(v, 'provideItems')} style={{ flex: 1 }}>
                {s.provideOptions.map(o => <Option key={o.value} value={o.value}>{o.label}</Option>)}
              </Select>
            </View>
          </View>

          {/* 订单信息 */}
          <View className={styles.section}>
            <View className={styles.sectionTitle}>订单信息</View>
            <View className={styles.flex}><span className={styles.label}>订单面积(㎡)：</span><Input value={s.orderArea} disabled={!isPlan} onChange={e => this.onChange(e, 'orderArea')} style={{ flex: 1 }} /></View>
            <View className={styles.flex}><span className={styles.label}>治具费用支付方：</span>
              <Select value={s.fixtureCostPayer || undefined} disabled={!isPlan} onChange={v => this.onChange(v, 'fixtureCostPayer')} style={{ flex: 1 }}>
                {s.fixtureCostPayers.map(o => <Option key={o.value} value={o.value}>{o.label}</Option>)}
              </Select>
            </View>
            <View className={styles.flex}><span className={styles.label}>交期：</span>
              <DatePicker
                style={{ flex: 1 }}
                value={s.deliveryDate ? moment(s.deliveryDate, 'YYYY-MM-DD') : null}
                format="YYYY-MM-DD"
                disabled={!isPlan}
                onChange={(date) => this.setState({ deliveryDate: date ? date.format('YYYY-MM-DD') : '' })}
              />
            </View>
          </View>

          {/* 附件信息 */}
          <View className={styles.section}>
            <View className={styles.sectionTitle}>附件信息</View>
            {canEditApplicant && (
              <View style={{ marginBottom: 8 }}>
                <Button size="small" type="primary" onClick={() => this.fileInputAttach && this.fileInputAttach.click()}>上传</Button>
                <input type="file" style={{ display: 'none' }} ref={r => this.fileInputAttach = r} onChange={e => { if (e.target.files && e.target.files[0]) this.handleAttachUpload(e.target.files[0], 'attachList'); e.target.value = ''; }} />
              </View>
            )}
            <Table size="small" pagination={false} dataSource={s.attachList} rowKey={(r, i) => i} columns={[
              { title: '操作', width: 120, render: (_, row, idx) => (
                <span>
                  {canEditApplicant && <a onClick={() => this.removeRow('attachList', idx)} style={{ color: 'red', marginRight: 8 }}>删除</a>}
                  <a onClick={() => this.downloadRow(row)}>下载</a>
                </span>
              )},
              { title: '附件名称', dataIndex: 'fileName' },
              { title: '上传节点', dataIndex: 'nodeName' },
              { title: '上传人', dataIndex: 'uploadUser' },
              { title: '上传时间', dataIndex: 'uploadTime' },
            ]} />
          </View>

          {/* 测试报告 */}
          <View className={styles.section}>
            <View className={styles.sectionTitle}>测试报告</View>
            {isReport && (
              <View style={{ marginBottom: 8 }}>
                <Button size="small" type="primary" onClick={() => this.fileInputReport && this.fileInputReport.click()}>上传</Button>
                <input type="file" style={{ display: 'none' }} ref={r => this.fileInputReport = r} onChange={e => { if (e.target.files && e.target.files[0]) this.handleAttachUpload(e.target.files[0], 'reportList'); e.target.value = ''; }} />
              </View>
            )}
            <Table size="small" pagination={false} dataSource={s.reportList} rowKey={(r, i) => i} columns={[
              { title: '操作', width: 120, render: (_, row, idx) => (
                <span>
                  {isReport && <a onClick={() => this.removeRow('reportList', idx)} style={{ color: 'red', marginRight: 8 }}>删除</a>}
                  <a onClick={() => this.downloadRow(row)}>下载</a>
                </span>
              )},
              { title: '附件名称', dataIndex: 'fileName' },
              { title: '上传节点', dataIndex: 'nodeName' },
              { title: '上传人', dataIndex: 'uploadUser' },
              { title: '上传时间', dataIndex: 'uploadTime' },
            ]} />
          </View>

          {/* 审批记录 */}
          <View className={styles.section}>
            <View className={styles.sectionTitle}>审批记录</View>
            <Table size="small" pagination={false} dataSource={s.approveLogs} rowKey={(r, i) => i} columns={[
              { title: '审批节点', dataIndex: 'nodeName' },
              { title: '审批人', dataIndex: 'approveUser' },
              { title: '审批时间', dataIndex: 'approveTime' },
              { title: '审批动作', dataIndex: 'action' },
              { title: '审批备注', dataIndex: 'remark' },
            ]} />
          </View>

          {s.display === 'flex' && (
            <div style={{ position: 'absolute', top: 0, left: 0, right: 0, bottom: 0, display: 'flex', justifyContent: 'center', alignItems: 'center', background: 'rgba(0,0,0,0.3)' }}>
              <Spin tip="处理中,请稍后..." />
            </div>
          )}
        </div>

        {/* 审批弹窗 */}
        <Modal
          visible={s.approveDialogVisible}
          transparent
          onClose={() => this.setState({ approveDialogVisible: false })}
          title={s.approveAction}
          footer={[
            { text: '取消', onPress: () => this.setState({ approveDialogVisible: false }) },
            { text: '确认', onPress: () => this.confirmApprove() },
          ]}
        >
          <TextArea rows={4} value={s.approveRemark} onChange={e => this.setState({ approveRemark: e.target.value })} placeholder="请输入审核备注" />
        </Modal>
      </div>
    );
  }
}
