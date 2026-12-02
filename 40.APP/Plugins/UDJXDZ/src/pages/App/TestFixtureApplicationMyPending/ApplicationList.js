import Inherit from "../Inherit";
import styles from "./ApplicationList.less";
import { Modal, View, Toast, Pagination, Icon } from "antd-mobile";
import * as Api from "../TestFixtureApplicationForm/Api";
import { Input, Button, Spin, Select, message, Table } from "antd";
window.Refresh = function () {
  // 返回本页时由APP壳调用，刷新列表
  if (window.callback != undefined) {
    window.callback.Refresh();
  }
}
export default class TestFixtureApplicationMyPending extends Inherit {
  constructor(props) {
    super(props);
    this.state = {
      dataList: [],
      current: 1,
      length: 20,
      total: 0,
      applyNo: '',
      prodNo: '',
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
  init = () => {
    this.onSubmit();
  }
  Refresh = () => {
    this.setState({ current: 1, dataList: [], total: 0, applyNo: '', prodNo: '' }, () => this.init());
  }
  open = (row) => {
    Api.GetTestFixtureById({ id: row.CAPPLY_ID || row.CID }).then(res => {
      if (res && res.Success) {
        try {
          localStorage.setItem('TestFixtureApplicationFormData', JSON.stringify({ id: row.CAPPLY_ID || row.CID }));
          localStorage.setItem('TestFixtureApplicationFormData1', JSON.stringify(res.data));
        } catch (e) { }
        if (process.env.NODE_ENV == 'development') {
          this.gotoFormPage('/App/TestFixtureApplicationForm');
        } else {
          this.goToSecondPage("测试架申请审批", "/App/TestFixtureApplicationForm");
        }
      } else {
        message.error(res && res.msg || '加载失败');
      }
    });
  }
  ChangePage = (e) => {
    this.setState({ current: e }, () => this.onSubmit());
  }
  onSubmit = () => {
    const params = {
      applyNo: this.state.applyNo,
      prodNo: this.state.prodNo,
      pageIndex: this.state.current,
      pageSize: this.state.length,
    };
    this.setState({ display: 'flex' });
    Api.GetMyPendingTestFixtureList(params).then(res => {
      this.setState({ display: 'none' });
      if (res && res.Success) {
        this.setState({ dataList: res.data || [], total: res.total || 0 });
      } else {
        this.setState({ dataList: [] });
        message.error(res && res.msg || '查询失败');
      }
    }).catch(() => this.setState({ display: 'none' }));
  }
  // 开发环境（浏览器调试）通过 URL 查询参数切换页面，避免依赖未注入的 router 属性
  gotoFormPage = (url) => {
    const base = window.location.href.split('?')[0];
    window.location.href = base + '?' + url;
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
      { title: '申请单号', width: 130, dataIndex: 'CAPPLY_NO', render: (text, row) => (
        <a onClick={() => this.open(row)} style={{ color: '#1890ff' }}>{text}</a>
      )},
      { title: '生产型号', width: 110, dataIndex: 'CPRODUCTION_MODEL' },
      { title: '测试架类型', width: 120, dataIndex: 'CFIXTURE_TYPE' },
      { title: '申请人', width: 80, dataIndex: 'CAPPLICANT_NAME' },
      { title: '申请时间', width: 150, dataIndex: 'CDATETIME_CREATED' },
    ];
    return (
      <div className={styles.container}>
        <div className={styles.box}>
          <View className={styles.flex}>
            <Input placeholder="申请单号" value={s.applyNo} onChange={e => this.setState({ applyNo: e.target.value })} style={{ flex: 1, marginRight: 4 }} />
            <Input placeholder="生产型号" value={s.prodNo} onChange={e => this.setState({ prodNo: e.target.value })} style={{ flex: 1 }} />
          </View>
          <View className={styles.flex} style={{ marginTop: 6 }}>
            <Button onClick={this.onSubmit}>查询</Button>
          </View>
          <View className={styles.tableWrap}>
            <Table columns={columns} dataSource={s.dataList} size="small" pagination={false} scroll={{ y: 400 }} bordered rowKey={(r, i) => i} />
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
          {s.display === 'flex' && (
            <div style={{ position: 'absolute', top: 0, left: 0, right: 0, bottom: 0, display: 'flex', justifyContent: 'center', alignItems: 'center', background: 'rgba(0,0,0,0.3)' }}>
              <Spin tip="加载中..." />
            </div>
          )}
        </div>
      </div>
    );
  }
}
