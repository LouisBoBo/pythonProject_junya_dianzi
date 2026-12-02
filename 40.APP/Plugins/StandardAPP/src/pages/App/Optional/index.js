import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { List, Checkbox, Icon, NavBar, Toast } from 'antd-mobile';
import * as Gon from '../../../services/Gon';
import Inherit from '../Inherit';
const CheckboxItem = Checkbox.CheckboxItem;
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
var arr = [];//存储钻机自选的本地数据
var art = [];//存储锣机自选的本地数据
class Optionaling extends Inherit {
    constructor(props) {
        super(props);
        this.state = {
            data: [],
            code: ''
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
    }
    lodcomp = () => {
        //keys代表的是从哪一个页面跳转过来的，keys=1，就是从钻机(Monitor)页面跳转过来的，
        //keys=2，就是从锣机(Gong)页面跳过来的

        //let keys = this.props.routing.location.keys;
        let keys = localStorage.getItem("gongCode");
        try {
            if (localStorage.getItem("gongType") == 'Luoji') {
                let test = localStorage.getItem('gonglistapp');
                console.log(test)
                if (test !== null && test.length > 0) {
                    art = JSON.parse(test);
                }
                Gon.getwhole(localStorage.getItem("gongType")).then((result) => {
                    this.setState({
                        data: result.data
                    })
                })
            } else {
                let test = localStorage.getItem('gonglistadd');
                if (test !== null && test.length > 0) {
                    arr = JSON.parse(test);
                }
                Gon.getwhole(localStorage.getItem("gongType")).then((result) => {
                    this.setState({
                        data: result.data
                    })
                })
                // Moni.getwhole().then((result) => {
                //     this.setState({
                //         data: result.data
                //     })
                // })
            }
        }
        catch (ex) {
            Toast.info(ex, 3);
        }
        localStorage.setItem('gongchk', 1);
    }
    //读取存储在本地的数据，使本地已经有的数据在页面渲染初期就是被选中状态
    abt = (e) => {
        let re = false;
        //let keys = this.props.routing.location.keys;
        if (localStorage.getItem("gongType") == 'Luoji') {
            if (art == null) {
                re = false
            } else {
                for (let i = 0; i < art.length; i++) {
                    if (art[i].CMACHINE_NAME == e) {
                        re = true;
                    }
                }
            }
        } else {
            if (arr == null) {
                re = false
            } else {
                for (let i = 0; i < arr.length; i++) {
                    if (arr[i].CMACHINE_NAME == e) {
                        re = true;
                    }
                }
            }
        }

        return re;
    }
    //选中的时候将数据添加到本地存储，不被选中的时候，判断本地存储有没有这条数据，
    //如果有，就删除这条数据
    onChange = (e, index) => {
        //let keys = this.props.routing.location.keys;
        if (localStorage.getItem("gongType") == "Luoji") {
            if (e.target.checked) {
                art.push(this.state.data[index])
            } else {
                for (let i = 0; i < art.length; i++) {
                    if (art[i].CMACHINE_NAME == this.state.data[index].CMACHINE_NAME) {
                        art.splice(i, 1);
                        break;
                    }
                }
            }
            localStorage.setItem('gonglistapp', JSON.stringify(art));
        } else {
            if (e.target.checked) {
                arr.push(this.state.data[index])
            } else {
                for (let i = 0; i < arr.length; i++) {
                    if (arr[i].CMACHINE_NAME == this.state.data[index].CMACHINE_NAME) {
                        arr.splice(i, 1);
                        break;
                    }
                }
            }
            localStorage.setItem('gonglistadd', JSON.stringify(arr));
        }

    }
    render() {
        return (
            <div>
                {/* <div style={{ position: "fixed", top: '0', zIndex: '10', width: '100%' }}>
                    <NavBar
                        style={{ height: '50px' }}
                        mode="dark"
                        icon={<Icon type="left" />}
                        leftContent="返回"
                        onLeftClick={() => this.onLeftClick()}
                    >自选添加
                    </NavBar>
                </div> */}
                <div style={{ marginTop: "50px" }}>
                    {this.state.data.map((item, index) => (
                        <List>
                            <CheckboxItem onChange={(e) => this.onChange(e, index)}
                                defaultChecked={this.abt(item.CMACHINE_NAME)}>
                                {item.CMACHINE_NAME}
                            </CheckboxItem>
                        </List>
                    ))
                    }
                </div>
            </div>
        )
    }
}
const Optional = createForm()(Optionaling);
export default connect(function (arg) {
    return { ...arg };
})(Optional);