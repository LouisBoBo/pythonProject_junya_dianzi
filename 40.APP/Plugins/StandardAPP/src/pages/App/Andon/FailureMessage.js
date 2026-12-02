import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin,Tag,Collapse,Modal } from 'antd';
import { Pagination,Icon,View,Card,List } from 'antd-mobile';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件

class Failure extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            equipcode:'',
            isModalOpen: false,
            datas: [],

        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        // if(localStorage.getItem('andonFail')){
        //     let data = JSON.parse(localStorage.getItem('andonFail'))
          
        // }
        let data = []
        data.push(
            {
                factory: 'B3',
                spec: '钻孔',
                equipcode: 'DRL000001',
                equipname: 'DRL 1#',
                fail: '设备故障',
                faildetail: '断刀',
                times: '10/09 14:20',
                autos: 1,
            },
            {
                factory: 'B3',
                spec: '钻孔',
                equipcode: 'DRL000034',
                equipname: 'DRL 34#',
                fail: '物料故障',
                faildetail: '缺钻咀',
                times: '10/09 15:03',
                autos: 1,
            },
            {
                factory: 'B3',
                spec: '钻孔',
                equipcode: 'DRL000013',
                equipname: 'DRL 13#',
                fail: '品质故障',
                faildetail: '其他',
                times: moment().format('MM/DD HH:mm'),
                autos: 0,
            }
        )
        this.setState({datas:data })
    }

    handle = (item) => {
        console.log(item);
    }

    render() {
        return (
            <div style={{fontSize: 17,overflow: 'auto'}}>
               {
                    this.state.datas.length > 0 && this.state.datas.map(item => {
                        return (
                            <Card full={false}>
                                <Card.Header
                                    title={item.fail}
                                    thumb="https://gw.alipayobjects.com/zos/rmsportal/MRhHctKOineMbKAZslML.jpg"
                                    // thumb="../../../assets/icon/message.svg"
                                    extra={<span>{item.times}</span>}
                                />
                                <Card.Body>
                                        <div>
                                            工厂：{item.factory}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        </div>
                                        <div>
                                            工序：{item.spec}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        </div>
                                        <div>
                                            设备：{item.equipname}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        </div>
                                        <div>
                                            异常描述：{item.faildetail}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        </div>
                                </Card.Body>
                                <Card.Footer content={<span style={{color: item.autos == 0? '#FFCC99':'#f50'}}>{item.autos == 0 ?'人工触发':'设备触发'}</span>} extra={<Button type='primary' onClick={this.handle(item)}>处理</Button>} />
                            </Card>
                        )
                    })
               }
            </div>
        )
    }
}

const FailureCom = createForm()(Failure);

export default connect( (arg) => {
    return { ...arg };
})(FailureCom);
