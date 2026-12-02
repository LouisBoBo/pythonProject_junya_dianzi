import Inherit from "../Inherit";
import styles from "./ApplicationList.less";
import { Modal, View, Pagination, Icon } from "antd-mobile";
import * as Api from "./Api";
import { Input, Button, Spin, Select, DatePicker, message, Table } from "antd";
import moment from 'moment';
const { Option } = Select;
const dateFormat = 'YYYY-MM-DD';

const todayStr = () => moment().format(dateFormat);

export default class TestFixtureStockIn extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      prodNo: '',
      fixtureType: '',
      fixtureTypes: [],
      fixtureTypeMap: {},
      supplierOptions: [],
      dataList: [],
      current: 1,
      length: 10,
      total: 0,
      display: 'none',
      // 入库弹窗
      stockVisible: false,
      stockSaving: false,
      stockRow: null,
      stockForm: {
        stockDate: todayStr(),
        location: '',
        productionModel: '',
        customerCode: '',
        supplier: '',
        fixtureType: '',
        fixturePoints: '',
        lifeCount: 200000,
        alarmCount: 180000,
      },
      // 入库明细弹窗
      detailVisible: false,
      detailLoading: false,
      detailRows: [],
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
  loadOptions = () => {
    Api.GetDictionaryOptions('TestFixtureType').then(res => {
      if (res && res.Success) {
        const options = res.data || [];
        const map = {};
        options.forEach(o => { map[o.value] = o.label; });
        this.setState({ fixtureTypes: options, fixtureTypeMap: map });
      }
    });
    Api.GetSupplierOptions().then(res => {
      if (res && res.Success) {
        this.setState({ supplierOptions: res.data || [] });
      }
    });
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
  fixtureTypeName = (code) => {
    if (code == null || code === '') return '';
    const m = this.state.fixtureTypeMap[code];
    return m != null ? m : String(code);
  }
  loadData = () => {
    const params = {
      prodNo: this.state.prodNo,
      fixtureType: this.state.fixtureType,
      pageIndex: this.state.current,
      pageSize: this.state.length,
    };
    this.setState({ display: 'flex' });
    Api.GetStockInApplies(params).then(res => {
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
  reset = () => {
    this.setState({ prodNo: '', fixtureType: '', current: 1 }, () => this.loadData());
  }
  ChangePage = (e) => {
    this.setState({ current: e }, () => this.loadData());
  }
  // 打开入库弹窗
  openStockIn = (row) => {
    this.setState({
      stockVisible: true,
      stockSaving: false,
      stockRow: row,
      stockForm: {
        stockDate: todayStr(),
        location: '',
        productionModel: row.prodNo || '',
        customerCode: row.customerCode || '',
        supplier: '',
        fixtureType: row.fixtureType || '',
        fixturePoints: row.testPoints != null ? String(row.testPoints) : '',
        lifeCount: 200000,
        alarmCount: 180000,
      },
    });
  }
  onChangeStock = (e, field) => {
    const text = e && e.target ? e.target.value : e;
    this.setState(prev => ({ stockForm: { ...prev.stockForm, [field]: text } }));
  }
  confirmStockIn = () => {
    const f = this.state.stockForm;
    if (!f.stockDate) { message.error('请选择入库日期'); return; }
    if (!f.location) { message.error('请输入库位'); return; }
    if (!f.supplier) { message.error('请选择供应商'); return; }
    if (!/^[1-9]\d*$/.test(String(f.fixturePoints))) { message.error('测试架点数须为正整数'); return; }
    if (!/^[1-9]\d*$/.test(String(f.lifeCount))) { message.error('使用寿命须为正整数'); return; }
    if (!/^[1-9]\d*$/.test(String(f.alarmCount))) { message.error('报警次数须为正整数'); return; }
    const payload = {
      applyId: this.state.stockRow.CID,
      stockDate: f.stockDate,
      location: f.location,
      supplier: f.supplier,
      fixturePoints: Number(f.fixturePoints),
      lifeCount: Number(f.lifeCount),
      alarmCount: Number(f.alarmCount),
    };
    this.setState({ stockSaving: true, display: 'flex' });
    Api.AddFixtureStock(payload).then(res => {
      this.setState({ display: 'none', stockSaving: false });
      if (res && res.Success) {
        message.success('入库成功');
        this.setState({ stockVisible: false });
        this.loadData();
      } else {
        message.error(this.formatMsg(res && res.msg));
      }
    }).catch(() => this.setState({ display: 'none', stockSaving: false }));
  }
  // 打开入库明细
  openDetail = (row) => {
    this.setState({ detailVisible: true, detailLoading: true, detailRows: [] });
    Api.GetFixtureStockList({ applyId: row.CID }).then(res => {
      this.setState({ detailLoading: false });
      if (res && res.Success) {
        this.setState({ detailRows: res.data || [] });
      } else {
        message.error(this.formatMsg(res && res.msg));
      }
    }).catch(() => this.setState({ detailLoading: false }));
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
        title: '操作', width: 100, fixed: 'left', render: (_, row) => (
          <span>
            <a onClick={() => this.openStockIn(row)} style={{ color: '#1890ff', marginRight: 8 }}>入库</a>
            <a onClick={() => this.openDetail(row)} style={{ color: '#1890ff' }}>入库明细</a>
          </span>
        )
      },
      { title: '申请单号', width: 130, dataIndex: 'applyNo' },
      { title: '生产型号', width: 110, dataIndex: 'prodNo' },
      { title: '测试架类型', width: 120, dataIndex: 'fixtureType', render: (v) => this.fixtureTypeName(v) },
      { title: '已入库数', width: 80, dataIndex: 'stockedCount' },
      { title: '申请人', width: 80, dataIndex: 'applyUserName' },
      { title: '申请时间', width: 150, dataIndex: 'applyTime', render: (v) => this.formatDate(v, true) },
    ];
    const detailColumns = [
      { title: '序号', width: 50, render: (_, __, index) => index + 1 },
      { title: '入库日期', width: 100, dataIndex: 'stockDate', render: (v) => this.formatDate(v, false) },
      { title: '库位', width: 100, dataIndex: 'location' },
      { title: '生产型号', width: 110, dataIndex: 'productionModel' },
      { title: '供应商', width: 120, dataIndex: 'supplier' },
      { title: '测试架类型', width: 120, dataIndex: 'fixtureType', render: (v) => this.fixtureTypeName(v) },
    ];
    return (
      <div className={styles.container}>
        <div className={styles.box}>
          <View className={styles.flex}>
            <Input placeholder="生产型号" value={s.prodNo} onChange={e => this.setState({ prodNo: e.target.value })} style={{ flex: 1, marginRight: 4 }} />
            <Select placeholder="测试架类型" allowClear value={s.fixtureType || undefined} onChange={v => this.setState({ fixtureType: v || '' })} style={{ flex: 1 }}>
              {s.fixtureTypes.map(o => <Option key={o.value} value={o.value}>{o.label}</Option>)}
            </Select>
          </View>
          <View className={styles.flex} style={{ marginTop: 6 }}>
            <Button type="primary" onClick={this.search} style={{ marginRight: 8 }}>查询</Button>
            <Button onClick={this.reset}>重置</Button>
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

          {/* 入库弹窗 */}
          <Modal
            visible={s.stockVisible}
            transparent
            onClose={() => this.setState({ stockVisible: false })}
            title="测试架入库"
            footer={[
              { text: '取消', onPress: () => this.setState({ stockVisible: false }) },
              { text: '确认', onPress: () => this.confirmStockIn() },
            ]}
          >
            <div className={styles.formBox}>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>入库日期：</span>
                <DatePicker value={s.stockForm.stockDate ? moment(s.stockForm.stockDate, dateFormat) : null} format={dateFormat} onChange={(d) => this.setState(prev => ({ stockForm: { ...prev.stockForm, stockDate: d ? d.format(dateFormat) : '' } }))} style={{ flex: 1 }} />
              </View>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>库位：</span>
                <Input value={s.stockForm.location} onChange={e => this.onChangeStock(e, 'location')} placeholder="请输入库位" style={{ flex: 1 }} />
              </View>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>生产型号：</span>
                <Input value={s.stockForm.productionModel} disabled style={{ flex: 1 }} />
              </View>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>客户代码：</span>
                <Input value={s.stockForm.customerCode} disabled style={{ flex: 1 }} />
              </View>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>供应商：</span>
                <Select placeholder="请选择供应商" value={s.stockForm.supplier || undefined} onChange={v => this.onChangeStock(v, 'supplier')} style={{ flex: 1 }}>
                  {s.supplierOptions.map(o => <Option key={o.value} value={o.value}>{o.label}</Option>)}
                </Select>
              </View>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>测试架类型：</span>
                <Select value={s.stockForm.fixtureType || undefined} disabled style={{ flex: 1 }}>
                  {s.fixtureTypes.map(o => <Option key={o.value} value={o.value}>{o.label}</Option>)}
                </Select>
              </View>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>测试架点数：</span>
                <Input value={s.stockForm.fixturePoints} onChange={e => this.onChangeStock(e, 'fixturePoints')} placeholder="请输入正整数" style={{ flex: 1 }} />
              </View>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>使用寿命(次)：</span>
                <Input value={s.stockForm.lifeCount} onChange={e => this.onChangeStock(e, 'lifeCount')} placeholder="请输入正整数" style={{ flex: 1 }} />
              </View>
              <View className={styles.formRow}>
                <span className={styles.formLabel}>报警次数：</span>
                <Input value={s.stockForm.alarmCount} onChange={e => this.onChangeStock(e, 'alarmCount')} placeholder="请输入正整数" style={{ flex: 1 }} />
              </View>
            </div>
          </Modal>

          {/* 入库明细弹窗 */}
          <Modal
            visible={s.detailVisible}
            transparent
            style={{ width: 'calc(100vw - 40px)', maxWidth: 'none' }}
            onClose={() => this.setState({ detailVisible: false })}
            title="入库明细"
            footer={[{ text: '关闭', onPress: () => this.setState({ detailVisible: false }) }]}
          >
            <Spin spinning={s.detailLoading}>
              <div style={{ height: 300, overflow: 'hidden' }}>
                <Table columns={detailColumns} dataSource={s.detailRows} size="small" pagination={false} scroll={{ x: 620, y: 300 }} bordered rowKey={(r, i) => i} />
              </div>
            </Spin>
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
