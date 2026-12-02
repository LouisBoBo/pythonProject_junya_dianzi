import React from 'react';
import { Tabs, Table } from 'antd';
import { Toast } from 'antd-mobile';
import { connect } from 'dva';
import { routerRedux } from 'dva/router';
import { createForm } from 'rc-form';
import * as Gon from '../../../services/Gon';
import Title from 'antd/lib/skeleton/Title';
import Inherit from '../Inherit'
const { TabPane } = Tabs;
window.setCallback = function (callback) {
    window.callback = callback;
};
window.ReciveIp = function (ip) {//加载RN传过来的用户数据
    if (window.callback != undefined) {
        window.callback.ReciveIp(ip);
    }
};
window.Readinfor = function (information) {//加载RN传过来的用户信息
    if (window.callback != undefined) {
        window.callback.Readinfor(information);
    }
};
var DrGong = ''
var that
var timer
class Monitoring extends Inherit {
    constructor(props) {
        super(props);
        that = this
        this.state = {
            key: '2',//存储当前页面的标识
            type: '',
            data: [],
            data1:[],
            defaultActive: localStorage.getItem("gongchk") == 1 ? "2" : "1",
            loading: true,
            recordTitle: {},
            columns: [
                {
                    title: '编号',
                    dataIndex: 'CMACHINE_NAME',
                    align: 'center',
                    sorter: (a, b) => {
                        let num1 = a.CMACHINE_NAME.substring(0, a.CMACHINE_NAME.lastIndexOf('#'));
                        let num2 = b.CMACHINE_NAME.substring(0, b.CMACHINE_NAME.lastIndexOf('#'));
                        return (
                            num1 - num2
                        )
                    },
                    render: (text, record, index) => {
                        return (localStorage.getItem("gongType") == "Drill" ? text.substring(text.length - 2, text.length) : text.substring(text.length - 2, text.length)) + "#"
                    }
                },
                {
                    title: '进度',
                    dataIndex: 'CBAR_DATA',
                    align: 'center',
                    sorter: (a, b) => {
                        return (
                            a.CBAR_DATA - b.CBAR_DATA
                        )
                    },
                    render: (text, record, index) => {
                        return (
                            <div>{Math.round(text)}%</div>
                        )
                    }
                },
                {
                    title: 'OEE',
                    dataIndex: 'OEE',
                    align: 'center',
                    sorter: (a, b) => a.OEE - b.OEE,
                    render: (text, record, index) => {
                        return (
                            <div>{text.toFixed(1)}%</div>
                        )
                    }
                },
                {
                    title: '状态',
                    dataIndex: 'CSTATUS',
                    align: 'center',
                    sorter: (a, b) => a.CSTATUS.localeCompare(b.CSTATUS),
                    render: (text, record, index) => {
                        if (text == 'WORK') {
                            return (<div style={{ background: "Lightgreen", color: 'white' }}>生产</div>)
                        } else if (text == 'OFFLINE') {
                            return (<div style={{ background: "lightgray", color: 'white' }}>离线</div>)
                        } else if (text == 'ALAM') {
                            return (<div style={{ background: "red", color: 'white' }}>报警</div>)
                        } else if (text == 'STOP') {
                            return (<div style={{ background: "yellow", color: 'white' }}>停止</div>)
                        } else if (text == 'WAIT') {
                            return (<div style={{ background: "Lightblue", color: 'white' }}>待机</div>)
                        }
                    }
                },
            ],
        }
        if (localStorage.getItem("gongchk") == 1) {
            localStorage.removeItem("gongchk");
        }
    }
    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.lodcomp()
    };

    componentDidMount() {
        this.initUser(this);
        if (process.env.NODE_ENV == 'development') {
            this.lodcomp();
        }
        //每隔5秒，刷新数据
        timer = setInterval(
        function () {
            that.Loddata(DrGong)
            that.Lodheader(DrGong)
        }, 5000)
        // that.Loddata(DrGong)
        // that.Lodheader(DrGong)
    }

    componentWillUnmount() {
        clearInterval(timer)
    }

    lodcomp = () => {
        //调用app壳所自带的头部组件
        // let obj =
        // {
        //     "type": "hidetitle",
        //     "hide": "0"
        // };
        //window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
        var pathurl = '';
        var pathdata = '';
        //判断是移动端还是电脑端
        if (navigator.platform.toString().toLowerCase().indexOf('linux') >= 0) {
            //如果是移动端，则获取参数
            pathurl = this.props.router.location.search;    //a=?/App/Demo?parameter=888
            pathdata = pathurl.substring(pathurl.indexOf('=') + 1, pathurl.length);  //字符串截取自己需要的参数部分，c=888

        } else {
            //如果是电脑端则获取相应的参数
            console.log(this.props)
            pathurl = this.props.router.location.search;
            pathdata = pathurl.substring(pathurl.indexOf('=') + 1, pathurl.length);
        }
        localStorage.setItem("gongType", pathdata);

        if (this.state.defaultActive == "1") {
            this.Loddata(pathdata)
        } else {
            if (localStorage.getItem("gongType") == "Luoji") {
                this.setState({
                    data1: JSON.parse(localStorage.getItem("gonglistapp")),
                    loading: false
                })
            } else {
                this.setState({
                    data1: JSON.parse(localStorage.getItem("gonglistadd")),
                    loading: false
                })
            }
        }

        // var gongchk = localStorage.getItem('gongchk');
        // if (gongchk == 1) {
        //     this.setState({
        //         //app: JSON.parse(localStorage.getItem("app"))
        //         defaultActive:"2"
        //     })
        //     console.log("eeeeeeeeeeeeeee"+gongchk);
        //     //localStorage.removeItem('app');
        // }
        DrGong = pathdata
        this.setState({
            type: pathdata,
        })

        this.Lodheader(pathdata)
    }
    //获取头部的数据
    Lodheader = (pathdata) => {
        Gon.GetDrillSummary(pathdata).then((result) => {
            if(result == undefined) return
            console.log(result.data[0])
            this.setState({
                recordTitle: result.data[0]
            })
        })
    }
    //全部页面数据渲染
    Loddata = (pathdata) => {
        var test = pathdata;
        Gon.getwhole(test).then((result) => {
            console.log(result)
            if(result == undefined) {
                return
            }
            if (result.total !== 0) {
                this.setState({
                    data: result.data,
                    loading: false
                })
            }
        })
    }
    // 选中行跳转相应的页面
    onClickRow = (record, index) => {
        //console.log(this.state.type)
        return {
            onClick: () => {
                console.log(this.props)
                //                 var obj = 
                //                         {
                //                             "type": "openlocalurl",
                //                             "url":'/App/Device?name='+record.CMACHINE_NAME+'&keys='+this.state.key
                //                         };
                //                  this.SendDataToDevice(obj);
                localStorage.setItem("gongname", record.CMACHINE_NAME);
                localStorage.setItem("gongkeys", this.state.key);
                //判断是移动端还是电脑端运行
                //如果是移动端
                if (navigator.platform.toString().toLowerCase().indexOf('linux') >= 0) {
                    let obj = {
                        "type": "openlocalurl",
                        "url": '/App/Device?name=' + record.CMACHINE_NAME + '&keys=' + this.state.key
                    };
                    window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
                } else {
                    var path = this.props.routing.location.pathname;
                    if (path.indexOf('?') >= 0) {
                        path = '/';
                    }
                    this.props.dispatch(routerRedux.push({
                        pathname: path + '?/App/Device',
                        name: record.CMACHINE_NAME,
                        keys: this.state.key
                    }))
                }
            },

        };
    }
    //点击小图标，跳转到自选页面
    Optional = () => {
        //         var obj = 
        //         {
        //         "type": "openlocalurl",
        //         "url":'/App/Optional?keys='+this.state.key
        //         };
        //this.props.routing.location.search  子页面获取传递的参数就用这句话
        //         this.SendDataToDevice(obj);

        //判断是移动端还是电脑端运行
        //如果是移动端
        localStorage.setItem("gongCode", this.state.key);
        //localStorage.setItem("gongType", this.state.type);
        if (navigator.platform.toString().toLowerCase().indexOf('linux') >= 0) {
            let obj = {
                "type": "openlocalurl",
                "url": '/App/Optional?keys=' + this.state.key
            };
            window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
        } else {
            var path = this.props.routing.location.pathname;
            if (path.indexOf('?') >= 0) {
                path = '/';
            }
            this.props.dispatch(routerRedux.push({
                pathname: path + '?/App/Optional',
                keys: this.state.key
            }))
        }

    }
    //切换‘全选’  ‘自选’时触发的事件，重新获取数据
    onTabClick = (Key) => {
        //Toast.info(localStorage.getItem("gongType"),3);
        console.log(JSON.parse(localStorage.getItem("gonglistapp")));
        
        if (Key == '1') {
            this.setState({
                loading: true
            })
            
            this.Loddata(this.state.type);
        } 
        if(Key == '2') {
            if (localStorage.getItem("gongType") == "Luoji") {
                this.setState({
                    data1: JSON.parse(localStorage.getItem("gonglistapp")) ? JSON.parse(localStorage.getItem("gonglistapp")) : [],
                    loading: false
                })
            } else {
                this.setState({
                    data1: JSON.parse(localStorage.getItem("gonglistadd")) ? JSON.parse(localStorage.getItem("gonglistadd")) : [],
                    loading: false
                })
            }
        }
    }
    //点击刷新按钮
    Refresh = () => {
        //获取头部数据
        Gon.GetDrillSummary(DrGong).then((result) => {
            console.log(result.data[0])
            this.setState({
                recordTitle: result.data[0]
            })
        })
        //全部页面数据渲染
        Gon.getwhole(DrGong).then((result) => {
            console.log(result)
            if (result.total !== 0) {
                this.setState({
                    data: result.data,
                    loading: false
                })
                Toast.info('刷新成功', 2)
            } else {
                Toast.info('刷新失败', 2)
            }
        })
    }
    render() {

        return (
            <div>
                <div style={{ position: 'absolute', left: "20px", top: "10px", zIndex: "1", background: '#0074D9', color: 'white', border: 'none', borderRadius: '5px', padding: '5px 10px' }} onClick={() => this.Refresh()}>刷新</div>
                <div style={{ position: 'absolute', right: "10px", top: "10px", zIndex: "1" }} onClick={() => this.Optional()}><img src={require("../../../assets/img/timg.jpg")} style={{ width: "20px" }} /></div>
                <div style={{ textAlign: "center" }}>
                    <Tabs centered defaultActiveKey={ "1" } onChange={(key) => this.onTabClick(key)}>
                        <TabPane tab="全部" key="1" >
                        <div style={{ display: "flex", background: "lightgray", justifyContent: "space-around" }}>
                            <div>
                                <div style={{ fontSize: "20px", color: "green" }}>{(this.state.recordTitle.WORK_PERCENT * 100).toFixed(2)}%</div>
                                <div>开动率</div>
                            </div>
                            <div>
                                <div style={{ fontSize: "20px", color: "green" }}>{(this.state.recordTitle.OEE * 100).toFixed(2)}%</div>
                                <div>稼动率</div>
                            </div>
                            <div>
                                <div style={{ fontSize: "20px", color: "green" }}>{this.state.recordTitle.PRODUCT_NUM}</div>
                                <div>款数</div>
                            </div>
                        </div>
                            <Table
                                columns={this.state.columns}
                                dataSource={this.state.data}
                                loading={this.state.loading}
                                pagination={false}
                                scroll={{ y: 490 }}
                                onRow={this.onClickRow}
                            />
                        </TabPane>
                        <TabPane tab="自选" key="2">
                        <div style={{ display: "flex", background: "lightgray", justifyContent: "space-around" }}>
                            <div>
                                <div style={{ fontSize: "20px", color: "green" }}>{this.state.recordTitle.WORK_PERCENT * 100}%</div>
                                <div>开动率</div>
                            </div>
                            <div>
                                <div style={{ fontSize: "20px", color: "green" }}>{this.state.recordTitle.OEE * 100}%</div>
                                <div>稼动率</div>
                            </div>
                            <div>
                                <div style={{ fontSize: "20px", color: "green" }}>{this.state.recordTitle.PRODUCT_NUM}</div>
                                <div>款数</div>
                            </div>
                        </div>
                            <Table
                                columns={this.state.columns}
                                dataSource={this.state.data1}
                                loading={this.state.loading}
                                pagination={false}
                                scroll={{ y: 490 }}
                                onRow={this.onClickRow}
                            />
                        </TabPane>
                    </Tabs>
                    
                    {/* <div>
                        <Table
                            columns={this.state.columns}
                            dataSource={this.state.data}
                            loading={this.state.loading}
                            pagination={false}
                            scroll={{ y: 490 }}
                            onRow={this.onClickRow}
                        />
                    </div> */}

                </div>
            </div>
        )
    }
}
const Monitor = createForm()(Monitoring);
export default connect(function (arg) {
    return { ...arg };
})(Monitor);