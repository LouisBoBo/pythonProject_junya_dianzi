import Inherit from "../Inherit";
import styles from "./ApplicationList.less";
import { Modal, View, Pagination, Icon } from "antd-mobile";
import * as Api from "./Api";
import { Input, Button, Spin, Select, message, Table } from "antd";
const { Option } = Select;

window.Refresh = function () {
  // APP关闭页面时调用，刷新列表
  if (window.callback != undefined) {
    window.callback.Refresh();
  }
}

export default class TestFixtureApplicationMySubmit extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      applyNo: '',
      prodNo: '',
      status: '',
      statusOptions: [],
      fixtureTypeMap: {},
      dataList: [],
      current: 1,
      length: 10,
      total: 0,
      display: 'none',
      // 撤销对话框
      cancelVisible: false,
      cancelRow: null,
      cancelComment: '',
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
  init = () => {
    this.loadOptions();
    this.loadData();
  }
  Refresh = () => {
    this.setState({ current: 1 }, () => this.loadData());
  }
  loadOptions = () => {
    Api.GetStatusOptions().then(res => {
      if (res && res.Success) {
        this.setState({ statusOptions: res.data || [] });
      }
    });
    Api.GetDictionaryOptions('TestFixtureType').then(res => {
      if (res && res.Success) {
        const map = {};
        (res.data || []).forEach(o => { map[o.value] = o.label; });
        this.setState({ fixtureTypeMap: map });
      }
    });
  }
  formatDate = (value) => {
    if (value == null || value === '') return '';
    const text = String(value).trim();
    const matched = text.match(/^(\d{4})-(\d{2})-(\d{2})/);
    if (!matched) return text;
    return `${matched[1]}-${matched[2]}-${matched[3]}`;
  }
  formatMsg = (raw) => {
    const text = String(raw || '')
      .replace(/^(System\.)?Exception:\s*/i, '')
      .split(/\r?\n/)[0]
      .split(/\s+at\s+/)[0]
      .trim();
    return text || '操作失败';
  }
  fixtureTypeName = (code) => {
    if (code == null || code === '') return '';
    const m = this.state.fixtureTypeMap[code];
    return m != null ? m : String(code);
  }
  loadData = () => {
    const params = {
      applyNo: this.state.applyNo,
      prodNo: this.state.prodNo,
      status: this.state.status,
      pageIndex: this.state.current,
      pageSize: this.state.length,
    };
    this.setState({ display: 'flex' });
    Api.GetMyTestFixtureList(params).then(res => {
      this.setState({ display: 'none' });
      if (res && res.Success) {
        this.setState({ dataList: res.data || [], total: res.total || 0 });
      } else {
        this.setState({ dataList: [], total: 0 });
        message.error(this.formatMsg(res && res.msg));
      }
    }).catch(() => this.setState({ display: 'none' }));
  }
  search = () => {
    this.setState({ current: 1 }, () => this.loadData());
  }
  ChangePage = (e) => {
    this.setState({ current: e }, () => this.loadData());
  }
  // 打开表单页面（新建/查看），通过 URL 查询参数切换页面，兼容移动端页面
  gotoFormPage = (extraQuery) => {
    const path = '/App/TestFixtureApplicationForm' + (extraQuery ? ('?' + extraQuery) : '');
    if (process.env.NODE_ENV == 'development') {
      const base = window.location.href.split('?')[0];
      window.location.href = base + '?' + path;
    } else {
      this.goToSecondPage("测试架申请", path);
    }
  }
  // 新建申请单
  goCreate = () => {
    try {
      localStorage.removeItem('TestFixtureApplicationFormData');
      localStorage.removeItem('TestFixtureApplicationFormData1');
    } catch (e) { }
    this.gotoFormPage('');
  }
  // 查看申请单
  goView = (row) => {
    try {
      localStorage.setItem('TestFixtureApplicationFormData', JSON.stringify({ id: row.CID }));
    } catch (e) { }
    this.gotoFormPage('id=' + row.CID);
  }
  openCancel = (row) => {
    this.setState({ cancelVisible: true, cancelRow: row, cancelComment: '' });
  }
  confirmCancel = () => {
    const comment = String(this.state.cancelComment || '').trim();
    if (!comment) { message.warning('请输入撤销原因'); return; }
    this.setState({ display: 'flex' });
    Api.CancelTestFixture({ CID: this.state.cancelRow.CID, comment }).then(res => {
      this.setState({ display: 'none' });
      if (res && res.Success) {
        message.success('撤销成功');
        this.setState({ cancelVisible: false });
        this.loadData();
      } else {
        message.error(this.formatMsg(res && res.msg));
      }
    }).catch(() => this.setState({ display: 'none' }));
  }
  BackUser = (user) => {
    var data = user.split(",");
    global.constants.userName = data[0];
    this.UserName = data[1];
    this.UserCode = data[0];
  };

  render() {
    const s = this.state;
    const columns = [
      {
        title: '操作', width: 80, fixed: 'left', render: (_, row) => (
          row.CAN_CANCEL
            ? <a onClick={() => this.openCancel(row)} style={{ color: '#f56c6c' }}>撤销</a>
            : null
        )
      },
      {
        title: '申请单号', width: 130, dataIndex: 'CAPPLY_NO', render: (text, row) => (
          <a onClick={() => this.goView(row)} style={{ color: '#1890ff' }}>{text}</a>
        )
      },
      { title: '生产型号', width: 110, dataIndex: 'CPRODUCTION_MODEL' },
      { title: '测试架类型', width: 120, dataIndex: 'CFIXTURE_TYPE', render: (v) => this.fixtureTypeName(v) },
      { title: '申请时间', width: 100, dataIndex: 'CDATETIME_CREATED', render: (v) => this.formatDate(v) },
      { title: '当前状态', width: 90, dataIndex: 'CAPPLY_STATUS' },
      { title: '当前节点', width: 110, dataIndex: 'CCURRENT_NODE_NAME' },
      { title: '当前审批人', width: 100, dataIndex: 'CCURRENT_APPROVER_NAMES' },
    ];
    return (
      <div className={styles.container}>
        <div className={styles.box}>
          <View className={styles.flex}>
            <Input placeholder="申请单号" value={s.applyNo} onChange={e => this.setState({ applyNo: e.target.value })} style={{ flex: 1, marginRight: 4 }} />
            <Input placeholder="生产型号" value={s.prodNo} onChange={e => this.setState({ prodNo: e.target.value })} style={{ flex: 1 }} />
          </View>
          <View className={styles.flex}>
            <Select placeholder="当前状态" allowClear value={s.status || undefined} onChange={v => this.setState({ status: v || '' })} style={{ flex: 1 }}>
              {s.statusOptions.map(o => <Option key={o.value} value={o.value}>{o.name}</Option>)}
            </Select>
          </View>
          <View className={styles.flex} style={{ marginTop: 6 }}>
            <Button type="primary" onClick={this.search} style={{ marginRight: 8 }}>查询</Button>
            <Button onClick={this.goCreate}>新建申请单</Button>
          </View>
          <View className={styles.tableWrap}>
            <Table columns={columns} dataSource={s.dataList} size="small" pagination={false} scroll={{ x: 900, y: 380 }} bordered rowKey={(r, i) => i} />
          </View>
          <View>
            <Pagination
              className={styles.pagination}
              total={Math.ceil((s.total || 0) / s.length)}
              current={s.current}
              onChange={this.ChangePage}
              pageSize={s.length}
              locale={{ prevText: (<span><Icon type="left" />上一页</span>), nextText: (<span>下一页<Icon type="right" /></span>) }}
            />
          </View>

          {/* 撤销对话框 */}
          <Modal
            visible={s.cancelVisible}
            transparent
            style={{ width: 'calc(100vw - 40px)', maxWidth: 'none' }}
            onClose={() => this.setState({ cancelVisible: false })}
            title="撤销申请"
            footer={[
              { text: '取消', onPress: () => this.setState({ cancelVisible: false }) },
              { text: '确认', onPress: () => this.confirmCancel() },
            ]}
          >
            <View className={styles.formRow}>
              <span className={styles.formLabel}>撤销原因</span>
              <Input.TextArea
                rows={4}
                value={s.cancelComment}
                onChange={e => this.setState({ cancelComment: e.target.value })}
                placeholder="请输入撤销原因"
                style={{ flex: 1 }}
              />
            </View>
          </Modal>

          {s.display === 'flex' && (
            <div style={{ position: 'absolute', top: 0, left: 0, right: 0, bottom: 0, display: 'flex', justifyContent: 'center', alignItems: 'center', background: 'rgba(0,0,0,0.3)' }}>
              <Spin tip="加载中,请稍后..." />
            </div>
          )}
        </div>
      </div>
    );
  }
}
