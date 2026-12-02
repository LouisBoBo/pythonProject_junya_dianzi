import Inherit from "../Inherit";
import styles from "./ApplicationList.less";
import { Modal, View, Pagination, Icon } from "antd-mobile";
import * as Api from "./Api";
import { Input, Button, Spin, Select, message, Table } from "antd";
const { Option } = Select;

const emptyForm = () => ({ CID: 0, location: '', productionModel: '', useCount: '' });

export default class TestFixtureUseRecord extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      dataList: [],
      current: 1,
      length: 10,
      total: 0,
      display: 'none',
      // 新增/编辑弹窗
      dialogVisible: false,
      dialogTitle: '新增使用记录',
      isAdd: true,
      saving: false,
      locationFixtures: [],
      warnedFixtures: [],
      form: emptyForm(),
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
    this.loadData();
  }
  formatDate = (value, withTime) => {
    if (value == null || value === '') return '';
    const text = String(value).trim();
    const matched = text.match(/^(\d{4})-(\d{2})-(\d{2})(?:[T\s](\d{2}):(\d{2}))?/);
    if (!matched) return text;
    if (!withTime || !matched[4]) return `${matched[1]}-${matched[2]}-${matched[3]}`;
    return `${matched[1]}-${matched[2]}-${matched[3]} ${matched[4]}:${matched[5]}`;
  }
  formatMsg = (raw) => {
    const text = String(raw || '')
      .replace(/^(System\.)?Exception:\s*/i, '')
      .split(/\r?\n/)[0]
      .split(/\s+at\s+/)[0]
      .trim();
    return text || '操作失败';
  }
  loadData = () => {
    const params = {
      pageIndex: this.state.current,
      pageSize: this.state.length,
    };
    this.setState({ display: 'flex' });
    Api.GetUseRecordList(params).then(res => {
      this.setState({ display: 'none' });
      if (res && res.Success) {
        this.setState({ dataList: res.data || [], total: res.total || 0 });
      } else {
        this.setState({ dataList: [], total: 0 });
        message.error(this.formatMsg(res && res.msg));
      }
    }).catch(() => this.setState({ display: 'none' }));
  }
  ChangePage = (e) => {
    this.setState({ current: e }, () => this.loadData());
  }
  openAdd = () => {
    this.setState({
      dialogVisible: true,
      dialogTitle: '新增使用记录',
      isAdd: true,
      saving: false,
      locationFixtures: [],
      warnedFixtures: [],
      form: emptyForm(),
    });
  }
  openEdit = (row) => {
    this.setState({
      dialogVisible: true,
      dialogTitle: '编辑使用记录',
      isAdd: false,
      saving: false,
      locationFixtures: [],
      warnedFixtures: [],
      form: {
        CID: row.CID,
        location: row.location || '',
        productionModel: row.productionModel || '',
        useCount: row.useCount == null ? '' : String(row.useCount),
      },
    }, () => this.loadLocationFixtures(true));
  }
  onChangeForm = (e, field) => {
    const value = e && e.target ? e.target.value : e;
    if (field === 'useCount') {
      const cleaned = String(value == null ? '' : value).replace(/[^\d]/g, '').replace(/^0+/, '');
      this.setState(prev => ({ form: { ...prev.form, useCount: cleaned } }));
      return;
    }
    if (field === 'location') {
      // 库位变化后清空生产型号，避免残留上一个库位的型号
      this.setState(prev => ({ form: { ...prev.form, location: value, productionModel: '' }, locationFixtures: [] }));
      return;
    }
    this.setState(prev => ({ form: { ...prev.form, [field]: value } }));
  }
  // 加载库位上的测试架作为生产型号下拉；只有一个状态正常时自动选中
  loadLocationFixtures = (silent) => {
    const location = String(this.state.form.location || '').trim();
    if (!location) return Promise.resolve(null);
    return Api.GetLocationFixtureInfo({ location }).then(res => {
      if (res && res.Success) {
        const info = res.data || {};
        const fixtures = info.fixtures || [];
        this.setState({ locationFixtures: fixtures });
        const normals = fixtures.filter(x => x.fixtureStatus === '正常');
        if (normals.length === 1 && !this.state.form.productionModel) {
          this.setState(prev => ({ form: { ...prev.form, productionModel: normals[0].productionModel || '' } }));
        }
        return info;
      }
      if (!silent) message.warning(this.formatMsg(res && res.msg));
      return null;
    }).catch(() => {
      if (!silent) message.warning('库位校验失败，请稍后重试');
      return null;
    });
  }
  checkLocation = () => {
    const location = String(this.state.form.location || '').trim();
    if (!location) return;
    this.loadLocationFixtures(false).then(info => {
      if (!info) return;
      const normals = this.state.locationFixtures.filter(x => x.fixtureStatus === '正常');
      if (!normals.length) {
        const text = info.fixtureStatus
          ? `库位[${location}]的测试架状态为[${info.fixtureStatus}]，请确认库位是否正确`
          : `库位[${location}]未关联测试架，请确认库位是否正确`;
        message.warning(text);
        return;
      }
      if (normals.length > 1 && !this.state.form.productionModel) {
        message.info(`库位[${location}]存在多个测试架，请选择生产型号`);
        return;
      }
      this.warnSelectedFixture();
    });
  }
  // 已使用次数超过预警次数时仅提示，不阻断保存
  warnSelectedFixture = () => {
    const { form, locationFixtures, warnedFixtures } = this.state;
    const location = String(form.location || '').trim();
    const model = String(form.productionModel || '').trim();
    const fixture = locationFixtures.find(x => String(x.productionModel || '').trim() === model);
    if (!fixture || fixture.fixtureStatus !== '正常') return;
    const key = `${location}|${model}`;
    if (warnedFixtures.includes(key)) return;
    if (Number(fixture.usedCount) > Number(fixture.alarmCount)) {
      this.setState({ warnedFixtures: warnedFixtures.concat(key) });
      Modal.alert(
        '预警提示',
        `库位[${location}]生产型号[${model || '无型号'}]的测试架已使用次数(${fixture.usedCount})已超过预警次数(${fixture.alarmCount})，请注意`,
        [{ text: '知道了' }]
      );
    }
  }
  saveForm = () => {
    const f = this.state.form;
    if (!String(f.location || '').trim()) { message.warning('请输入库位号'); return; }
    if (!String(f.productionModel || '').trim()) { message.warning('请选择生产型号'); return; }
    if (!(Number(f.useCount) > 0)) { message.warning('使用次数必须为大于0的正整数'); return; }
    const payload = {
      CID: f.CID || 0,
      location: String(f.location || '').trim(),
      productionModel: String(f.productionModel || '').trim(),
      useCount: Number(f.useCount),
    };
    this.setState({ saving: true, display: 'flex' });
    const api = this.state.isAdd ? Api.AddUseRecord : Api.UpdateUseRecord;
    api(payload).then(res => {
      this.setState({ display: 'none', saving: false });
      if (res && res.Success) {
        message.success(this.state.isAdd ? '新增成功' : '保存成功');
        this.setState({ dialogVisible: false });
        this.loadData();
      } else {
        message.error(this.formatMsg(res && res.msg));
      }
    }).catch(() => this.setState({ display: 'none', saving: false }));
  }
  removeRow = (row) => {
    Modal.alert(
      '提示',
      `是否确认删除库位「${row.location}」生产型号「${row.productionModel || '无型号'}」的这条使用记录？删除后测试架已使用次数将同步扣减。`,
      [
        { text: '取消' },
        {
          text: '确定',
          onPress: () => {
            this.setState({ display: 'flex' });
            Api.DeleteUseRecord({ CID: row.CID }).then(res => {
              this.setState({ display: 'none' });
              if (res && res.Success) {
                message.success('删除成功');
                this.loadData();
              } else {
                message.error(this.formatMsg(res && res.msg));
              }
            }).catch(() => this.setState({ display: 'none' }));
          }
        },
      ]
    );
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
          <span>
            <a onClick={() => this.openEdit(row)} style={{ color: '#1890ff', marginRight: 8 }}>编辑</a>
            <a onClick={() => this.removeRow(row)} style={{ color: '#f56c6c' }}>删除</a>
          </span>
        )
      },
      { title: '序号', width: 50, render: (_, __, index) => index + 1 + (s.current - 1) * s.length },
      { title: '库位', width: 100, dataIndex: 'location' },
      { title: '生产型号', width: 110, dataIndex: 'productionModel' },
      { title: '使用人', width: 90, dataIndex: 'useUser' },
      { title: '使用次数', width: 80, dataIndex: 'useCount' },
      { title: '使用日期', width: 150, dataIndex: 'useDate', render: (v) => this.formatDate(v, false) },
    ];
    return (
      <div className={styles.container}>
        <div className={styles.box}>
          <View className={styles.flex}>
            <Button type="primary" onClick={this.openAdd}>新增</Button>
          </View>
          <View className={styles.tableWrap}>
            <Table columns={columns} dataSource={s.dataList} size="small" pagination={false} scroll={{ x: 700, y: 380 }} bordered rowKey={(r, i) => i} />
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

          {/* 新增/编辑弹窗 */}
          <Modal
            visible={s.dialogVisible}
            transparent
            style={{ width: 'calc(100vw - 40px)', maxWidth: 'none' }}
            onClose={() => this.setState({ dialogVisible: false })}
            title={s.dialogTitle}
            footer={[
              { text: '取消', onPress: () => this.setState({ dialogVisible: false }) },
              { text: '确定', onPress: () => this.saveForm() },
            ]}
          >
            <View className={styles.formRow}>
              <span className={styles.formLabel}>库位号：</span>
              <Input
                value={s.form.location}
                onChange={e => this.onChangeForm(e, 'location')}
                onBlur={this.checkLocation}
                placeholder="请输入库位号"
                style={{ flex: 1 }}
              />
            </View>
            <View className={styles.formRow}>
              <span className={styles.formLabel}>生产型号：</span>
              <Select
                placeholder="请选择生产型号"
                allowClear
                value={s.form.productionModel || undefined}
                onChange={v => this.onChangeForm(v, 'productionModel')}
                onFocus={() => this.loadLocationFixtures(true)}
                style={{ flex: 1 }}
              >
                {s.locationFixtures.map(item => (
                  <Option key={item.fixtureId} value={item.productionModel || ''} disabled={item.fixtureStatus !== '正常'}>
                    {(item.productionModel || '无型号') + (item.fixtureStatus === '正常' ? '' : '（' + item.fixtureStatus + '）')}
                  </Option>
                ))}
              </Select>
            </View>
            <View className={styles.formRow}>
              <span className={styles.formLabel}>使用次数：</span>
              <Input value={s.form.useCount} onChange={e => this.onChangeForm(e, 'useCount')} placeholder="请输入大于0的正整数" style={{ flex: 1 }} />
            </View>
          </Modal>

          {s.display === 'flex' && (
            <div style={{ position: 'absolute', top: 0, left: 0, right: 0, bottom: 0, display: 'flex', justifyContent: 'center', alignItems: 'center', background: 'rgba(0,0,0,0.3)' }}>
              <Spin tip="处理中,请稍后..." />
            </div>
          )}
        </div>
      </div>
    );
  }
}
