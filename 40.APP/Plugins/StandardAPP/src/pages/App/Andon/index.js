import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin,Tag,Collapse,Modal } from 'antd';
import { Pagination,Icon,View } from 'antd-mobile';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
import scanurl from '../../../assets/img/scan.png'
const { Panel } = Collapse;
window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        // alert(barcode)
        window.callback.UpLoadBarCodeText(barcode);
    }
};
class Andon extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            equipcode:'',
            isModalOpen: false,
            datas: [],
            fail: '',
            faildetail: '',
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        this.ShowRightText("历史记录", "PressRight");
    }

    PressRight(url) {
        this.goToSecondPage("历史记录", "/App/Andon/Record");
    }

    handleEquipEnter = (e) => {
        console.log(e);
        let data = [
            {
                title: '设备故障',
                children: [
                    {
                        name: '断刀',
                        color: '#55acee'
                    },
                    {
                        name: '测刀不过',
                        color: "#f50"
                    },
                    {
                        name: '来回测刀',
                        color: "#f50"
                    },
                    {
                        name: '压脚刮花铝片',
                        color: "#3b5999"
                    },
                    {
                        name: '压脚不平',
                        color: "#3b5999"
                    },
                    {
                        name: '钻偏孔',
                        color: "#3b5999"
                    },
                    {
                        name: '钻孔未穿',
                        color: "#f50"
                    },
                   
                    
                    
                   
                ]
            },
            {
                title: '物料异常',
                children:[
                    {
                        name: '缺底板',
                        color: '#55acee'
                    },
                    {
                        name: '缺铝片',
                        color: "#3b5999"
                    },
                    {
                        name: '缺钻咀',
                        color: "#87d068"
                    },
                    {
                        name: '来料异常',
                        color: "#f50"
                    },
                    {
                        name: '其他',
                        color: "#87d068"
                    },
                ],
            },
            {
                title: '品质异常',
                children:[
                    
                    {
                        name: '品质',
                        color: "#87d068"
                    },
                    {
                        name: '其他',
                        color: "#87d068"
                    },
                ],
            },
            {
                title: '工艺异常',
                children:[
                    
                    {
                        name: '工艺',
                        color: "#87d068"
                    },
                    {
                        name: '其他',
                        color: "#87d068"
                    },
                ],
            }
        ]
        this.setState({
            datas: data
        })
    }

    //扫描二维码，通过APP壳调用摄像头
	onscan=()=>{
        let platform = navigator.platform.toString().toLowerCase();
        if (platform.indexOf('linux') >= 0) {
            //安卓设备
            window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
        } else if (platform.indexOf('iphone') >= 0) {
            //iOS设备
            window.webkit.messageHandlers.ReactNativeWebView.postMessage(obj);
        } else {
            notification.error({
                message: '该操作系统下暂时不支持扫描二维码的功能！'
            })
        }
    }

    UpLoadBarCodeText = (barcode) => {
        let data = [
            {
                title: '设备故障',
                children: [
                    {
                        name: '断刀',
                        color: '#55acee'
                    },
                    {
                        name: '测刀不过',
                        color: "#f50"
                    },
                    {
                        name: '来回测刀',
                        color: "#f50"
                    },
                    {
                        name: '压脚刮花铝片',
                        color: "#3b5999"
                    },
                    {
                        name: '压脚不平',
                        color: "#3b5999"
                    },
                    {
                        name: '钻偏孔',
                        color: "#3b5999"
                    },
                    {
                        name: '钻孔未穿',
                        color: "#f50"
                    },
                   
                    
                    
                   
                ]
            },
            {
                title: '物料异常',
                children:[
                    {
                        name: '缺底板',
                        color: '#55acee'
                    },
                    {
                        name: '缺铝片',
                        color: "#3b5999"
                    },
                    {
                        name: '缺钻咀',
                        color: "#87d068"
                    },
                    {
                        name: '来料异常',
                        color: "#f50"
                    },
                    {
                        name: '其他',
                        color: "#87d068"
                    },
                ],
            },
            {
                title: '品质异常',
                children:[
                    
                    {
                        name: '品质',
                        color: "#87d068"
                    },
                    {
                        name: '其他',
                        color: "#87d068"
                    },
                ],
            },
            {
                title: '工艺异常',
                children:[
                    
                    {
                        name: '工艺',
                        color: "#87d068"
                    },
                    {
                        name: '其他',
                        color: "#87d068"
                    },
                ],
            }
        ]
        console.log(barcode);
        this.setState({
            datas: data
        })
    }

    onChange = (e) => {
        // console.log(e);
    }

    tagClick = (item,ele) => {
        console.log(item,ele);
        this.setState({isModalOpen: true,fail: item.title,faildetail: ele.name})
    }

    handleOk = () => {
        let data = []
        if(localStorage.getItem('andonFail')){
            data = JSON.parse(localStorage.getItem('andonFail'))
        }
        data.unshift({
            equipcode: this.state.equipcode,
            equipname:  this.state.equipcode == 'DRL000001' 
                        ? 'DRL 1#'
                        : this.state.equipcode == 'DRL000002'
                            ?'DRL 2#'
                            :this.state.equipcode == 'DRL000003' 
                                ? 'DRL 3#'
                                : 'DRL 4#',
            fail: this.state.fail,
            faildetail: this.state.faildetail,
            times: moment().format('MM/DD mm:ss'),
            autos: 0,
        })
        localStorage.setItem('andonFail',JSON.stringify(data))
        this.setState({isModalOpen: false})
    }

    render() {
        return (
            <div style={{fontSize: 17}}>
                <View style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'center',padding:10,}}>
                    <View style={{  width: "30%",fontSize:18 }} >设备编号：</View>
                    <Input
                        // disabled
                        style={{ width: "70%", }}
                        value={this.state.equipcode}
                        ref={ref => this.EquipCodeInput = ref}
                        placeholder="设备编号"
                        onBlur={(e) => this.handleEquipEnter(e)}
                        onPressEnter={(e) => this.handleEquipEnter(e)}
                        onChange={e => this.setState({equipcode: e.target.value})}
                        allowClear
                        id={'EquipCodeInput'}
                        suffix={<img src={scanurl} width="25" height="25"
                            onClick={() => { this.onscan() }} />}
                    />
                </View>
                <Collapse defaultActiveKey={[0]} onChange={this.onChange}>
                    {/* <Panel header="设备故障" key="1">
                        <div style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'space-around',flexWrap: 'wrap'}}>
                            <Tag onClick={()=>this.tagClick(1)} color="#55acee">
                                断刀
                            </Tag>
                            <Tag onClick={()=>this.tagClick(2)} color="#cd201f">
                                铝片刮花
                            </Tag>
                            <Tag onClick={()=>this.tagClick(3)} color="#3b5999">
                                压脚不平
                            </Tag>
                            <Tag onClick={()=>this.tagClick(4)} color="#87d068">
                                偏空
                            </Tag>
                            <Tag onClick={()=>this.tagClick(5)} color="#f50">
                                钻不穿
                            </Tag>
                        </div>
                    </Panel>
                    <Panel header="物料异常" key="2">
                        
                    </Panel>
                    <Panel header="品质异常" key="3">
                        
                    </Panel> */}
                    {
                        this.state.datas.length > 0 && this.state.datas.map((item,index) => {
                            return (
                                <Panel header={item.title} key={index}>
                                    <div style={{width: '100%',display: 'flex',alignItems:'center',justifyContent: 'space-around',flexWrap: 'wrap'}}>
                                        {
                                            item.children.length > 0 && item.children.map(ele => {
                                                return (
                                                    <div style={{height:'5vh',lineHeight: '5vh', marginTop: '1vh' }}>
                                                        <Tag  onClick={()=>this.tagClick(item,ele)} color={ele.color}>
                                                            {ele.name}
                                                        </Tag>
                                                    </div>
                                                )
                                            })
                                        }
                                    </div>
                                </Panel>
                            )
                        })
                    }
                </Collapse>
                <Modal
                    title={<span>是否报障</span>}
                    visible={this.state.isModalOpen}
                    width='70%'
                    centered={true}
                    // onOk={this.handleOk}
                    onCancel={()=>this.setState({isModalOpen: false})}
                    footer={
                        [
                            <Button onClick={()=>this.setState({isModalOpen: false})}>取消</Button>,
                            <Button type='primary' onClick={this.handleOk}>确定</Button>,

                        ]
                    }
                >
                    <View style={{display: 'flex',justifyContent:'center',alignItems: 'center'}}>{this.state.equipcode}:{this.state.fail}({this.state.faildetail})</View>
                </Modal>
            </div>
        )
    }
}



const AndonCom = createForm()(Andon);

export default connect( (arg) => {
    return { ...arg };
})(AndonCom);