import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import Inherit from '../Inherit';

class Test1 extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            service: '',
        }
    }

    //接收App壳传过来的用户信息
    Readinfor = (information) => {
        // let std = information.substring(information.indexOf('$$'))
        // let str = std.substring(0, std.indexOf('_'))
        // this.setState({service: std})
        // global.constants.codeto = information
    };

    //接收用户数据
    BackUser = (user) => {
        alert(JSON.stringify(user));
        // var data = user.split(",");
        // global.constants.userName = data[0];
        // //当前用户名
        // this.UserName = data[0];
    };

    componentDidMount(){
        this.initUser(this)
        //从本地存储中获取工站信息
        this.ReadFromLocal("serverstrinfo", "ReadDataCallback");
        
    }
         

    ReadDataCallback(data) {
        alert(JSON.stringify(data))
        // if (data != '' || data != undefined) {
        //     let obj = JSON.parse(data);
        //     alert(obj);
        //     if (obj.CWORK_STATION_NO) {
        //         this.setState({ WorkStation: obj.CWORK_STATION_NO }, () => {
        //             this.GetStationInfo(obj.CWORK_STATION_NO);
        //         })
        //     }
        // } else {
        //     //直接用初始的工站提交
        //     this.GetStationInfo(this.state.WorkStation);
        // }
    }


    render(){
        return (
            <div id="page" style={{height: '100vh',fontSize: 16}}>
                <div id="hd" style={{height: '30vh'}}></div>
                <div id="bd" style={{height: '60vh',textAlign: 'center'}}>
                    {this.state.service}
                </div>
                <div id="ft" style={{height: '10vh'}}></div>
            </div>
        )
    }
}

const Test1Com = createForm()(Test1);

export default connect( (arg) => {
    return { ...arg };
})(Test1Com);