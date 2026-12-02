import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select,Spin } from 'antd';
import { Pagination,Icon,Modal } from 'antd-mobile';
import * as ProcessInspectdata from '../../../services/ProcessInspectdata';
import Inherit from '../Inherit';
import scanurl from '../../../assets/img/scan.png'
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input

window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        window.callback.UpLoadBarCodeText(barcode);
    }
};
let key = 0
class ProcessInspect extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: '',  //工序
            equip: '', //设备
            temp:'', //模板
            workshop:'1',//车间
            optionList:[],//车间下拉框选项数组
            spinning: false,
            current: 1, //当前页
            length: 20, // 每页条数
            total: 0,//总条数
            localObj:{},
            remark:'',
            data:[], //表格数据
            columns:[
                {
                    title: '项目名称',
                    dataIndex: 'CITEM_NAME',
                    key: 'CITEM_NAME',
                    align: 'center',
                },
                {
                    title: '录入值',
                    dataIndex: 'CINPUT_VALUE',
                    key: 'CINPUT_VALUE',
                    align: 'center',
                },
                {
                    title: '单位',
                    dataIndex: 'CUNIT',
                    key: 'CUNIT',
                    align: 'center',
                },
                {
                    title: '标准值',
                    dataIndex: 'CSTANDARD_VALUE',
                    key: 'CSTANDARD_VALUE',
                    align: 'center',
                },
                {
                    title: '标准值下限',
                    dataIndex: 'CWARM_MIN',
                    key: 'CWARM_MIN',
                    align: 'center',
                },
                {
                    title: '标准值上限',
                    dataIndex: 'CWARM_MAX',
                    key: 'CWARM_MAX',
                    align: 'center',
                },
                {
                    title: '预警值下限',
                    dataIndex: 'CALARM_MIN',
                    key: 'CALARM_MIN',
                    align: 'center',
                },
                {
                    title: '预警值上限',
                    dataIndex: 'CALARM_MAX',
                    key: 'CALARM_MAX',
                    align: 'center',
                },
                {
                    title: '结果',
                    dataIndex: 'CRESULT',
                    key: 'CRESULT',
                    align: 'center',
                    render: (text,record) => <span style={{color:record.CRESULT =='NG' ? 'red' :'green'}}>{record.CRESULT}</span>,
                  
                },
                // {
                //     title: '附加图片',
                //     dataIndex: 'FileLists',
                //     key: 'FileLists',
                //     align: 'center',
                //     render: (text,record) => {
                //         return (
                //             <span>
                //                 {
                //                     text.length > 0 && text.map((item,index) => {
                //                         return<Image
                //                             style={{ padding: 3 }}
                //                             key={index}
                //                             width={80}
                //                             height={80}
                //                             src={item.CFILE_BASE64}
                //                         />
                //                     })
                                    
                //                 }
                //             </span>
                //         )
                //     }
                // },
             
            ]
        }
    }

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
         //接收服务中间件IP
         ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetData()
        };
        console.log(this.state.localObj);
    }


    //获取记录
    GetData = () => {
        this.setState({spinning:true})
        ProcessInspectdata.GetLogDINFO(
            this.state.localObj.CID).then(res => {
            this.setState({spinning:false})
            if(res == undefined) return
            if(res.Success) {
                let arr = []
                if(res.data.length > 0) {
                    res.data.forEach(element => {
                        arr.push({...element,key: element.CID})
                    });
                }
                this.setState({data: arr,total:res.total})
            }
        })
    }

    //获取开始时间
    onChange1 = (value, dateString) => {
        this.setState({startTime: dateString},() => {
            this.GetData()
        })
    };
    //获取结束时间
    onChange2 = (value, dateString) => {
        this.setState({endTime: dateString},() => {
            this.GetData()
        })
    };
    //确定选择的开始时间
    onOK = (value) => {
        this.setState({startTime: moment(value).format('YYYY-MM-DD HH:mm:ss'),current: 1},() => {
            this.GetData()
        })
    }
    //确定选择的结束时间
    onOK1 = (value) => {
        this.setState({endTime: moment(value).format('YYYY-MM-DD HH:mm:ss'),current:1},() => {
            this.GetData()
        })
    }

    //选择车间回调函数
    ChangeSelect = (e)=>{
        if(e ==undefined){
            e=''
        }
        console.log('workshop',e);
        this.setState({workshop: e,current: 1},()=>{
            this.GetData()

        })
    }
    //车间下拉框可搜索时输入的内容
    SelectSearch = (e) => {
        console.log('selectsearch',e);
    } 

    ChangeModal = (e) => {
        console.log(e);
        if(e == undefined || e == null || e == '') {
            e=0
        }
        this.setState({process: e},()=>{
           
            this.GetData()
        })
    }
    ChangeModalSearch = () => {

    }

    //扫描二维码，通过APP壳调用摄像头
	onscan=(index)=>{
        if(index=='1'){
            key = '1'
        }else  if(index == '2'){
            key = '2'
        }
        let obj = {
            "type": "scanbarcode"
        };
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

    //接收扫描条码数据
    UpLoadBarCodeText = (barcode) => {
        if(key == '1'){
            this.setState({equip: barcode,current: 1},()=>{
                this.GetData()
            })
        } else {
            this.setState({temp: barcode,current: 1},()=>{
                this.GetData()
            })
        }
      
    }

    // //备注
    ChangeRemark = (e) => {
       this.setState({remark: e.target.value})
    } 

    componentWillMount() {
        this.setState({localObj: JSON.parse(localStorage.getItem('updateid'))})
    }

    //查询
    confirm = () =>{
      if(!this.state.workshop) {
        message.error('请选择确认结果')
        return
      } 
      let data = {
        CheckRemark:this.state.remark,
        CheckStatus:this.state.workshop,
        HidArr:[{HID:this.state.localObj.CID,CreateTask:this.state.localObj.CRESULT == 'NG'? true: false}]
      }
      ProcessInspectdata.InspectionCheck(data).then(res=>{
        if(res.Success){
            message.success(res.msg)
            this.setState({
                remark:'',
                workshop:'1' 
            })


            setTimeout(() => {
                // this.RedirectTo('/App/ProcessInspect');
                this.goBack();//返回上一页
                this.refrehFront();//刷新上一页
            }, 1000)
        }
      })
      console.log(data);
    }

    render() {

        const expandable = {
            expandedRowRender: (record, index, indent, expanded) => {
                console.log(record,index);
              return (
                <div style={{ margin: 0, width: '80%' }}>
                    <span>
                        {
                            record.FileLists.length > 0 && record.FileLists.map((item,index) => {
                                return<Image
                                    style={{ padding: 3 }}
                                    key={index}
                                    width={80}
                                    height={80}
                                    src={item.CFILE_BASE64}
                                />
                            })
                            
                        }
                    </span>
                </div>
              )
            },
            rowExpandable: (record) => {
                return true;
            },
            fixed:'left',
            columnWidth: 32,
            expandIconColumnIndex: 0
        }
      
        return (
            <div id="page" style={{height: '100vh',fontSize: 16}}>
                <div id="hd" style={{marginBottom:'10px'}}>
                
                    <div style={{paddingTop: '8px'}}>
                        <span >设备编号：</span>
                        <span>{this.state.localObj.CWC_NO}</span>
                    </div>

                    <div style={{paddingTop: '8px'}}>
                        <span >设备名称：</span>
                        <span>{this.state.localObj.CWC_NAME}</span>
                    </div>

                    <div style={{paddingTop: '8px'}}>
                        <span >点检模板：</span>
                        <span>{this.state.localObj.CTEMP_NAME}</span>
                    </div>

                  
                </div>
                <div id="bd" >
                    <Table
                        columns={this.state.columns}
                        dataSource={this.state.data}
                        size='small'
                        pagination={false}
                        scroll={{y: '40vh',x:800}}
                        bordered
                        expandable={expandable}
                    />
                </div>

                <div style={{paddingTop: '3vh'}}>
                    <div  style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                        <span style={{width:'90px'}}> 确认结果：</span>
                            <Select
                                allowClear
                                showSearch
                                value={this.state.workshop}
                                optionFilterProp="children"
                                placeholder="请选择"
                                style={{width: '87%'}}
                                onChange={e=>this.ChangeSelect(e)}
                                filterOption={(input, option) =>{
                                    console.log(option.children.includes(input));
                                        return option.children.includes(input)
                                    }  
                                }
                                onSearch={this.SelectSearch}
                            >
                                <Select.Option key='1' value='1' >通过</Select.Option>
                                <Select.Option key='2' value='2' >驳回</Select.Option>
                            </Select>
                    </div>

                    <div style={{display:'flex',alignItems:'center',marginTop:'10px'}}>
                    <span style={{width:'90px'}}> 备&nbsp;&nbsp;&nbsp;&nbsp;注：</span>
                        <Input.TextArea
                            id="remark" 
                            style={{width: '87%'}}
                            value={this.state.remark}
                            placeholder='备注'
                            onChange={(e) => this.ChangeRemark(e)}
                        />
                    </div>
                 
                </div>

                <div style={{ position: "fixed", bottom: "0", width: "100%",height:'50px', }}>
                    
                    <Button type='primary' style={{height:'50px'}} block onClick={this.confirm}>
                        提交
                    </Button>
                </div> 
                <div 
                    style={{position: 'absolute',
                        top: '40%', 
                        left: '42%'}}
                >
                    <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
                </div>
            </div>
        )
    }
}


const ProcessInspectCom = createForm()(ProcessInspect);

export default connect( (arg) => {
    return { ...arg };
})(ProcessInspectCom);