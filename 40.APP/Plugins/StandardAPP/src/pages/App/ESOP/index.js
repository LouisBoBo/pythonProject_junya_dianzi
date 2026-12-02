import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import { Pagination,Icon,Modal,ImagePicker } from 'antd-mobile';
import * as ESOPdata from '../../../services/esop';
import Pdf from './pdf.js'
import Iamge from './imgas.js'
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
class ESOP extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            equip: '', //设备
            workshop:'',//车间
            itemno:'',//产品
            optionList:[],//车间下拉框选项数组
            itemList:[],//产品下拉框

            modal:false,
            file: [],
            type:2,

            current: 1, //当前页
            length: 5, // 每页条数
            total: 0,//总条数
            data:[], //表格数据
            columns:[
                {
                    title: '文件名称',
                    dataIndex: 'CFILE_NAME',
                    key: 'CFILE_NAME',
                    align: 'center',
                    
                },
                {
                    title: '文件信息',
                    dataIndex: 'CFILE_NO',
                    key: 'CFILE_NO',
                    align: 'center',
                    render: (text,record) => {
                        return (
                            <div >
                                <div style={{textAlign:'left'}}>文件编码：<span style={{color:'#669999'}}>{record.CFILE_NO}</span></div>
                                <div style={{textAlign:'left'}}>文件层级：<span style={{color:'#669999'}}>{record.CFILE_LEVEL}</span></div>
                                <div style={{textAlign:'left'}}>版本编号：<span style={{color:'#669999'}}>{record.CFILE_VERSION}</span></div>
                                <div style={{textAlign:'left'}}>文件类型：<span style={{color:'#669999'}}>{record.CFILE_TYPE_NAME}</span></div>
                                <div style={{textAlign:'left'}}>产品型号：<span style={{color:'#669999'}}>{record.CITEM_NO}</span></div>
                                <div style={{textAlign:'left'}}>车间设备：<span style={{color:'#669999'}}>{record.CWC_NAME}</span></div>
                            </div>
                        )
                    }
                },
                {
                    title: '操作',
                    dataIndex: 'CFILE_NAME',
                    key: 'CFILE_NAME',
                    width: 70,
                    align: 'center',
                    render:(text,record) => {
                        return <Button type='link' onClick={e=>this.fileReader(record)}>预览</Button>
                    }
                },
            ]
        }
    }
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetWork()
        this.GetData()
        this.GetLikeData()
    };

    //DOM加载完成s
    componentDidMount() {
        this.initUser(this)
        
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetWork()
            this.GetData()
            this.GetLikeData()
        };
        
        // document.getElementById('img').addEventListener("touchstart", function(e) {
        //     alert(e)
        //     if(e.touches.length >= 2) { //判断是否有两个点在屏幕上
        //         // istouch = true;
        //         // start = e.touches; //得到第一组两个点
        //         // e.target.dispatchEvent(gesturestart);
        //     };
        // }, false);
    }
    //获取车间选项
    GetWork() {

        ESOPdata.GetWcData().then(res => {
            if(res == undefined) return
            if(res.Success) {
                console.log('车间',res);
                this.setState({optionList: res.data})
            }else {

            }
        })
    }
    //获取产品选项
    GetLikeData() {
        ESOPdata.GetLikeData(this.state.itemno,100).then(res => {
            if(res == undefined) return
            if(res.Success) {
                console.log('产品',res);
                this.setState({itemList: res.data})
            }else {

            }
        })
    }
    //获取记录
    GetData = () => {
        ESOPdata.GetAll(this.state.equip,this.state.current,this.state.length).then(res => {
            if(res == undefined) return
            console.log(res);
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
    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetData()
        })
    }
    //点击行
    rowClick = (e,record) => {
        // this.setState({modal: true},() => {
        //     this.GetRecordData(record.CID)
        // })
    }

    //选择车间回调函数
    ChangeSelect = (e)=>{
        console.log('workshop',e);
        this.setState({workshop: e},()=>{
            this.GetData()
        })
    }
    //车间下拉框可搜索时输入的内容
    SelectSearch = (e) => {
        console.log('selectsearch',e);
    } 

    //选择产品回调函数
    ChangeSelectItem = (e)=>{
        console.log('itemno',e);
        this.setState({itemno: e},()=>{
            this.GetData()
        })
    }

    //产品下拉框可搜索时输入的内容
    SelectSearchItem = (e) => {
        console.log('selectsearch',e);
    }

    fileReader = (record) => {
        console.log(record);
        if(record.CFILE_EXTENDED == 'pdf') {
            this.setState({modal:true,type:1},()=>{
                // this.GetESOP(6422220126814213)
                this.GetESOP(record.CID,1)
            })
        } else {
            this.setState({modal:true,type:2,},()=>{
                this.GetESOP(record.CID,2)
            })
        }
        // this.setState({modal:true,},()=>{
        //     this.GetESOP(record.CFILE_ID)
        // })

    }

    GetESOP(id,type){
        ESOPdata.GetESOP(id).then(res => {
            if(res.Success){
                let arr = []
                if(res.data.length  >0) {
                    res.data.forEach(item=>{
                        if(type == 1){
                            arr.push(`data:application/pdf;base64,${item}`)
                        } else if(type == 2){
                            arr.push(`data:image/png;base64,${item}`)
                            
                        }
                    })
                    this.setState({file: arr})
                }
            }
           
            // console.log();
            // this.setState({file:`data:application/pdf;base64,${res.data}` })
        })
    }

    onClose = () =>{
        this.setState({modal:false})
    }

    start = (e) => {
        // this.startY=e.touches[0].clientY;
        this.setState({endY:0})
    }

    move(e){
        this.setState({endY:e.touches[0].clientY})
        
    }

    end(e){
        // console.log(this.startY,this.endY)
        // if(this.endY>this.startY){  
        //     console.log("说明这是下滑事件")
        // }
        // if(this.startY>this.endY){
        //     console.log("说明这是上滑事件")
        // }
        if(this.state.endY!=0){  //说明是滑动事件
            e.stopPropagation();  //阻止事件传播,
        }
    }


    render() {
        return (
            <div style={{fontSize: 17}}>
                {/* <div style={{paddingTop: 10,fontSize: 18}}>
                    <span > 车间：</span>
                    <span>
                        <Select
                            allowClear
                            showSearch
                            optionFilterProp="children"
                            style={{width: '80%'}}
                            onChange={e=>this.ChangeSelect(e)}
                            filterOption={(input, option) =>{
                                console.log(option.children.includes(input));
                                    return option.children.includes(input)
                                }  
                            }
                            onSearch={this.SelectSearch}
                        >
                            {
                                this.state.optionList.length > 0 && this.state.optionList.map((item,index) => {
                                    return <Select.Option key={index} value={item.Code} >{item.Name}</Select.Option>
                                })
                            }
                        </Select>
                    </span>
                </div>
                
                <div style={{paddingTop: 10,fontSize: 18}}>
                    <span > 产品：</span>
                    <span>
                        <Select
                            allowClear
                            showSearch
                            style={{width: '80%'}}
                            onChange={e=>this.ChangeSelectItem(e)}
                            onSearch={this.SelectSearchItem}
                        >
                            {
                                this.state.itemList.length > 0 && this.state.itemList.map((item,index) => {
                                    return <Select.Option key={index} value={item.CID} >{item.CITEM_NO}</Select.Option>
                                })
                            }
                        </Select>
                    </span>
                </div> */}
                <div style={{paddingTop: 10}}>
                    <span >搜索：</span>
                    <span>
                        <Search placeholder="编号或名称"
                            onSearch={(value) => { this.GetData() }}
                            onChange={(e => {this.setState({equip: e.target.value})})}
                            allowClear
                            style={{width:'80%'}}
                            enterButton
                        />
                    </span>
                </div>
                <Table
                    columns={this.state.columns}
                    dataSource={this.state.data}
                    size='small'
                    pagination={false}
                    scroll={{y: 500}}
                    bordered
                    onRow={record => {
                        return {
                            onClick: event => {this.rowClick(event,record)}
                        }
                    }}
                />
                <div style={{ position: "fixed", bottom: "0px", width: "100%",height:'50px' }}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total / 5)}
                        onChange={this.ChangePage}
                        pageSize={this.state.length}
                        current={this.state.current}
                        locale={{
                            prevText: (<span className="arrow-align" ><Icon type="left" />上一页</span>),
                            nextText: (<span className="arrow-align" >下一页<Icon type="right" /></span>),
                        }}
                    />
                </div>
                <Modal
                    popup
                    visible={this.state.modal}
                    onClose={this.onClose}
                    className='CSSMODAL'
                    animationType="slide-up"
                >

                    {
                        
                        this.state.type == 2
                        ?<div style={{width:'100%',height: '600px'}}>
                        {this.state.file.length  >0 && this.state.file.map(item => {
                            return (
                                
                                    <Image
                                        id='img'
                                        width={'80%'}
                                        src={item}
                                        // onTouchStartCapture={(e)=>{this.start(e)}}
                                        // onTouchMoveCapture={(e)=>{this.move(e)}}
                                        // onTouchEndCapture={(e)=>this.end(e)}
                                        preview={
                                            {
                                                scaleStep:1,
                                            }
                                        }
                                    />
                                    // <Iamge file={item} index={index}/>

                                    // <img
                                    //     width={'80%'}
                                    //     src={item}
                                    //     preview={
                                    //         {
                                    //             scaleStep:0.5,
                                    //         }
                                    //     }
                                    // />
                               
                            )
                        })}
                        </div>
                        
                        :<div style={{width:'100%',height: '600px'}}>
                        {this.state.file.length  >0 && this.state.file.map(item => {
                            return (
                                
                                <Pdf src= {this.state.file} />
                               
                            )
                        })}
                        </div>
                        
                    }
                </Modal>
            </div>
        )
    }
}



const ESOPCom = createForm()(ESOP);

export default connect( (arg) => {
    return { ...arg };
})(ESOPCom);