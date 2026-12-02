import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import localStorage from '../../../utils/localStorage';
import { Button,Input,message,Divider,Select,Progress,Radio,Tooltip,Spin,Modal,DatePicker,InputNumber} from 'antd';
import {  View, List,Card,Modal as Modal1 } from 'antd-mobile';
// import { NavBar, Space, Toast } from 'antd-mobile-v5'
import * as productionRecordEdit from '../../../services/ProductionRecordEdit';
// import debounce from 'lodash.debounce';
import Inherit from '../Inherit';
import moment from 'moment'
var key = '1'
window.UpLoadBarCodeText = function(barcode) { //加载RN传过来的扫描数据
    if(window.callback!= undefined) {
        // alert(barcode)
        window.callback.UpLoadBarCodeText(barcode);
    }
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
window.PressRight = function (url) { //历史记录
    if (window.callback != undefined) {
        window.callback.PressRight(url);
    }
};

window.Refresh = function () {
    //刷新页面
    if (window.callback != undefined) {
        window.callback.Refresh();
    }
};



class ProduceEdit extends Inherit {

    constructor(props) {
        super(props)
     
        this.state = {
            localObj:{},
            data:[],
            dataAll:[],
            itemnum:0,
            option:[],
            search:'',
            spinning: false,
            namelist:[],//必填未填项
            open: false,
            groupList:[],
            group:'',
            remark:'',
            flag: false,
            rowValue:{},
            worknum: 0,
            users:'',
            startTime: moment().format('YYYY-MM-DD HH:mm:ss')
        }
    }

    //接收用户数据
    BackUser = (user) => {
        var data = user.split(",");
        global.constants.userName = data[0];
        //当前用户名
        this.UserName = data[1];
        this.UserCode = data[0];
    };


    //DOM加载完成
    componentDidMount() {
        this.initUser(this)
        let code = localStorage.get('processInformation')||{}
        console.log(code,'code')
            this.setState({ localObj: code ,remark:code.CREMARK}, () => {
                //接收服务中间件IP
                ReciveIp = (ip) => {
                    global.constants.serverip = ip;
                    this.GetWsLogItem()
                };
            this.GetWsLogItem()
        }) 
        
    }
    //根据任务id获取点检项目
    GetWsLogItem = () => {
        let {localObj} = this.state
        console.log(localObj)
        productionRecordEdit.GetProject(localObj.CID).then(res=>{
            if(res == undefined) return
             console.log(res.data)   
            this.setState({data: res.data,worknum: localObj.CWORK_NUMBER,users: localObj.CSTART_USER_NAME,startTime: localObj.CSTART_TIME})
        })
    }
    //录入值修改
    ChangeInput = (e,item,type) => {
        console.log(e, type)
        var arr = this.state.data

        if([4, 6, 5,2].includes(type)) {
            this.setState({data:arr.map(obj => {
                if(obj.CID === item.CID) {
                    if(Array.isArray(e)) {
                        item.CINPUT_VALUE = e.join(';')
                    }else {
                        item.CINPUT_VALUE = e
                    }
                }
                return obj
            })})
        }else {
            this.setState({data:arr.map(obj => {
                if(obj.CID === item.CID) {
                    item.CINPUT_VALUE = e.target.value
                }
                return obj
            })})
        }
    }

    //录入值后失焦
    onBlur = (e,item,index) => {
    
    }


    //下拉框新增 --- 存储输入值
    ChangeSearchAdd = (e,item) => {
        if(e){
            this.setState({option:e})
        } 
       
        
        
    }
    //下拉框新增 --- 焦点离开
    ChangeBlurAdd = (e,item) => {
    
    }
    //多选框新增 --- 存储输入值
    ChangeSearchAdd1 = (e,item) => {
     
    }
    //多选框新增 --- 焦点离开
    ChangeBlurAdd1 = (e,item) => {
   
    }

    // //备注
    ChangeRemark = (e) => {
       console.log(e.target.value);
    } 


    
    //提交数据
    confirm = () => {
        if(!this.state.flag){
            this.setState({flag: true})
            setTimeout(() => {
                this.setState({flag: false})
            }, 5000);
        }
        let params = []
        let Array = this.state.data
        let arr = []
        let namelist = []
        Array.forEach(ele => {
            
            if(ele.CIS_MUST == 'Y') {
                if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                    namelist.push(ele.CTEMPLATE_ITEM_NAME)
                } 
            }
            if(ele.CRESULT == null) {
                ele.CRESULT = 'OK'
            }
            
            if(ele.CRESULT == 'NG') {
                arr.push(ele.CTEMPLATE_ITEM_NAME)
            }
            if(ele.CRESULT == 'OK') {
                ele.CRESULT = 1
            } else {
                ele.CRESULT = 0
            }
            params.push(ele)
        })
        if(namelist.length > 0) {
            //存在必填未填项
            this.setState({namelist,open: true})
            return
        }
        if(arr.length > 0) {
            //存在结果为NG
            Modal1.alert('提示',
                <div>
                    <div>存在NG数据,请确认是否提交</div>
                    <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap'}}>
                        {
                            arr.length > 0 && arr.map(item => {
                                return <div style={{color:'#669999'}}>{item}</div>
                            })
                            
                        }
                    </div>
                </div>,
                [
                    {text: '取消',onPress:()=>{return}},
                    {text: '确定',onPress:()=>{this.Postdata(params)}},
                    
                ]
            )
        } else {
            this.Postdata(params)
        }
  
      
    }
    //上传数据
    Postdata = (params) => {
        console.log(params);
        let json = {
            "LogInfo": {
                CID:this.state.localObj.CID,
                CWC_ID:this.state.localObj.CWC_ID,
                CSTART_TIME:this.state.startTime,
                CREMARK:this.state.remark,
                CSTART_USER_NAME: this.state.users,
                CWORK_NUMBER: this.state.worknum,
                CTEMPLATE_ID:this.state.localObj.CTEMPLATE_ID,
                CUNIT: this.state.localObj.CUNIT,
                CPROCESS_ID: this.state.localObj.CPROCESS_ID,
                CSCAN_BARCODE: this.state.localObj.CSCAN_BARCODE,
                CUSER_MODIFIED: this.state.localObj.CUSER_MODIFIED
            },
            "LogItems": params
        }
        this.setState({spinning:true})

        if(this.state.localObj.ADDOREDIT == 1){
            productionRecordEdit.Update(json).then(res => {
                this.setState({spinning:false})
                if(res == undefined) return
                if(res.Success) {
                    message.success(res.msg || '提交成功')
                    this.setState({
                        worknum:'',
                        users:'',
                        remark:''
                    })
                    setTimeout(() => {
                        this.goBack() 
                        this.refrehFront();//刷新上一页
                    }, 500)
                }
            })
        } else if(this.state.localObj.ADDOREDIT == 2){
            productionRecordEdit.AddLog(json).then(res => {
                this.setState({spinning:false})
                if(res.Success) {
                    message.success(res.msg)
                    this.setState({
                        worknum:'',
                        users:'',
                        remark:''
                    })
                    setTimeout(() => {
                        this.goBack() 
                        this.refrehFront();//刷新上一页
                    }, 500)
                }
            })
        }
        

    }

    //搜索
    ChangeSearch = (e) => {
      let filterSearch = this.state.data.filter(item=>{
            return item.CTEMPLATE_ITEM_NAME.includes(e)
        })
      this.setState({data:filterSearch})
      if(e =='' ){
        this.GetWsLogItem()
      }
      
    }
    //未填弹窗关闭
    onCancel = () => {
        this.setState({open: false})
    }
    //未填弹窗确定
    Mustno = () => {
      
    }
    //选择分组
    changeGroup = (value) => {
     
    }
    //日期框
    ChangeDate = (date,item,type) => {
        
    }

    render() {
        const { localObj } =this.state
         
         
        return (
           
            <div>
                <div style={{height: '100%'}}
                    // style={{
                    //     width:'100%',
                    //     bottom:'58%',
                    //     // display:'flex',
                    //     // height: '200px',
                    //     position: "fixed",
                    // }}
                >
                    <Card style={{height: '100%'}}>
                            <Card.Body>
                                <div>
                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            // paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >工序名称:</View>
                                        <View style={{  width: "65%", color:'#669999' }} >{localObj.CPROCESS_NAME}</View>
                                    </View>

                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            // paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >工单编号:</View>
                                        <View style={{  width: "65%", color:'#669999' }} >{localObj.CSCAN_BARCODE}</View>
                                    </View>

                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            // paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >产品型号:</View>
                                        <View style={{  width: "65%",color:'#669999' }} >{localObj.CITEM_NO}</View>
                                    </View>

                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            // paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >设备名称:</View>
                                        <View style={{  width: "65%",color:'#669999' }} >{localObj.CWC_NAME}</View>
                                    </View>


                                     
                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            // paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >开工时间:</View>
                                        <DatePicker
                                            placeholder="开始时间"
                                            onChange={(value, dateString) =>
                                                // this.onChange1(value, dateString)
                                                this.setState({startTime: dateString})
                                            }
                                            // disabledDate={(startValue) => this.disabledStartDate(startValue)}
                                            value={moment(this.state.startTime, 'YYYY-MM-DD HH:mm:ss')}
                                            onOk={ value => this.setState({startTime: moment(value).format('YYYY-MM-DD HH:mm:ss')}) } 
                                            allowClear={false}
                                            format={'YYYY-MM-DD HH:mm:ss'}
                                            showTime={{
                                                format: 'HH:mm',
                                            }}
                                        />
                                    </View>

                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >报工数量:</View>
                                        <InputNumber
                                            disabled
                                            // id="input"
                                            formatter={(value) => `${value}`}
                                            parser={(value) =>  /^\d+$/.test(value)?value:0}
                                            min={0}
                                            style={{ width: "70%", }}
                                            value={this.state.worknum}
                                            ref={ref => this.WorkNumInput = ref}
                                            placeholder="请输入本次报工数量"
                                            onChange={event => this.setState({
                                                worknum: event
                                            })}
                                            allowClear
                                        />
                                    </View>

                                    
                                    <View 
                                        style={{
                                            width: '100%',
                                            display: 'flex',
                                            alignItems:'center',
                                            justifyContent: 'left',
                                            paddingTop:5
                                        }}
                                    >
                                        <View style={{  width: "25%", }} >报工人员:</View>
                                        <Input 
                                            disabled
                                            value={this.state.users}
                                            style={{width: '70%'}}
                                            onChange={(e) => this.setState({users: e.target.value}) }
                                        />
                                    </View>



                                    
                                </div>
                                <div>
                                 
                           
                                {/* <div 
                                    style={{
                                        width: '100%',
                                        height: 20,
                                        marginTop: 20,
                                        // paddingLeft: 20,
                                        display: 'flex',
                                        justifyContent:'center',
                                        alignItems: 'center'
                                    }}
                                > */}
                                    {/* <div style={{width: '20%'}}>
                                        分组:
                                    </div>
                                    <div style={{width: '80%'}}>
                                    <Select 
                                        style={{width: '100%'}} 
                                        placeholder='项目分组'
                                        onChange={this.changeGroup} 
                                        getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                    > */}
                                        {/* {
                                            this.state.groupList.length > 0 && this.state.groupList.map(ele => {
                                                return  <Option key={ele} value={ele}>{ele}</Option>
                                            })
                                        } */}
                                    {/* </Select>

                                    </div> */}
                                {/* </div> */}
                                <div style={{paddingTop: 5}}>
                                    <Input.TextArea 
                                        value={this.state.remark}
                                        placeholder='备注'
                                        style={{width: '100%'}}
                                        onChange={(e) => this.setState({remark: e.target.value})}
                                        // autoSize={{
                                        //     maxRows: 5,
                                        // }}
                                    />
                                </div>
                                <View style={{width: '100%',height: 20,paddingTop: 5}}>
                                    <Progress status="active"
                                        strokeWidth= {5}
                                        trailColor='lightgray'
                                        type="line" 
                                        percent={((this.state.data.filter(item => item.CINPUT_VALUE.length > 0).length/this.state.data.length)*100).toFixed(0)} 
                                        format={(percent) => `${this.state.data.filter(item => item.CINPUT_VALUE.length > 0).length}/${this.state.data.length}`} 
                                    />
                                </View>
                                
                                </div>
                                <Divider style={{borderBottom:'1px solid #000000'}} />
                                
                                

                            </Card.Body>
                    </Card>
                </div>
                
                <div 
                    style={{
                        overflow: 'scroll',
                        position: "fixed",
                        bottom: "10%", 
                        width: "100%",
                        top:'43%',
                        display:'flex',
                        flexWrap: 'wrap'
                    }}
                 >
                    
                    {
                       this.state.data.map((item,index) => {
                            return (
                                    <Card style={{flex: '50%'}} key={index}>
                                        <Card.Header
                                            style={{ backgroundColor: '#F5F5F5',color: '#fff',}}
                                            title={item.CTEMPLATE_ITEM_NAME}
                                        />
                                        <Card.Body style={{height:'20px'}}>
                                            {/* {
                                                item.CIS_SHOW_STANDARD == 'Y'
                                                ? <div><span>标准值：</span><span style={{color: '#669999'}}>{item.CSTANDARD_VALUE}</span></div>
                                                : ''
                                            } */}
                                            {
                                                item.CINPUT_TYPE == 1
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                <Tooltip
                                                    color={
                                                        item.CIS_CHECK_RESULT == 'Y'
                                                        ?(item.CRESULT == 'NG'?'#FF0000':'#99CC33')
                                                        :'#99CC33'
                                                    }       
                                                    autoAdjustOverflow 
                                                    title={<span>
                                                        {
                                                            `范围值：${item.CALARM_MIN_VALUE}~${item.CALARM_MAX_VALUE}`
                                                            + 
                                                            (
                                                                item.CIS_CHECK_RESULT == 'Y'
                                                                ? (item.CRESULT == 'NG' ? '【录入值不在范围值内】':'【录入值符合范围值】')
                                                                : '【录入值不需要结果校验】'
                                                            )
                                                        }
                                                        </span>
                                                    }
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                >
                                                    <Input 
                                                        // formatter={(value) => `${value}`}
                                                        // parser={(value) =>  /^-?\d+(\.\d{1,6})?/.test(value)?value:null}
                                                        value={item.CINPUT_VALUE}
                                                        // placeholder='录入值'
                                                        style={{width: '90%',color:item.CRESULT == 'NG'?'#FF0000':'green'}}
                                                        onBlur={(e) =>this.onBlur(e,item)}
                                                        onChange={(e) => this.ChangeInput(e,item,1)}
                                                    />
                                                </Tooltip>
                                                </span>
                                                : item.CINPUT_TYPE == 0
                                                ?
                                                <span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }

                                                    <Input 
                                                        value={item.CINPUT_VALUE}
                                                        style={{width: '90%'}}
                                                        // placeholder='录入值'
                                                        onBlur={(e) =>this.onBlur(e,item)}
                                                        onChange={(e) => this.ChangeInput(e,item,0)}
                                                    />
                                                {/* </Tooltip> */}
                                                </span>
                                                : item.CINPUT_TYPE == 8
                                                ?
                                                <span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                <Radio.Group 
                                                    style={{width:'100%'}} 
                                                    buttonStyle="solid" 
                                                    size="large" 
                                                    onChange={(e) => this.ChangeInput(e,item,8)}
                                                >
                                                    {
                                                        item.CLIST_SOURCE.split(';').map(ele => {
                                                            return <Radio.Button 
                                                                    style={{width:'50%',textAlign:'center',}} 
                                                                    key={ele} 
                                                                    value={ele}
                                                                >
                                                                    {ele}
                                                                </Radio.Button>
                                                        })
                                                    }
                                                    
                                                </Radio.Group>
                                                </span>
                                                : item.CINPUT_TYPE == 4
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                 <Select 
                                                    style={{width: '90%'}} 
                                                    placeholder='录入值'
                                                    onChange={(e) => this.ChangeInput(e,item,4)} 
                                                    value={item.CINPUT_VALUE}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                >
                                                    {
                                                        item.CLIST_SOURCE.split(';').map(ele => {
                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                        })
                                                    }
                                                </Select>
                                                </span>
                                                :item.CINPUT_TYPE == 6
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                 <Select 
                                                    showSearch={false}
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    mode='multiple' 
                                                    placeholder='录入值'
                                                    style={{width: '90%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,6)} 
                                                    value={
                                                        (item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') 
                                                        ?(item.CINPUT_VALUE.split(';').filter(value=>value != null || value != ''))
                                                        :undefined
                                                    }
                                                >
                                                    {
                                                        item.CLIST_SOURCE.split(';').map(ele => {
                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                        })
                                                    }
                                                </Select>
                                                </span>
                                                :item.CINPUT_TYPE == 5
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                } 
                                                <Select 
                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                    allowClear
                                                    showSearch
                                                    placeholder='录入值'
                                                    style={{width: '90%'}} 
                                                    onChange={(e) => this.ChangeInput(e,item,5)} 
                                                    onSearch={(e) => this.ChangeSearchAdd(e,item)}
                                                    onBlur={(e) => this.ChangeBlurAdd(e,item)}
                                                    value={item.CINPUT_VALUE}
                                                >
                                                    {
                                                        
                                                        item.CLIST_SOURCE.split(';').map(ele => {
                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                        })
                                                    }
                                                </Select> 
                                                </span> 
                                                :item.CINPUT_TYPE == 2
                                                ?<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                }
                                                <DatePicker style={{width: '90%'}} allowClear={false} value={moment(item.CINPUT_VALUE)} format={'YYYY/MM/DD'} onChange={(e) => this.ChangeDate(e,item,2)} />
                                                </span>
                                                :<span>{
                                                    item.CIS_MUST == 'Y' ? <span style={{color:'red',}}>*</span>:''
                                                } 
                                                    <Select 
                                                        getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                        mode='multiple' 
                                                        allowClear
                                                        showSearch
                                                        placeholder='录入值'
                                                        style={{width: '90%'}} 
                                                        onChange={(e) => this.ChangeInput(e,item,7)} 
                                                        onSearch={(e) => this.ChangeSearchAdd1(e,item)}
                                                        onBlur={(e) => this.ChangeBlurAdd1(e,item)}
                                                        value={
                                                            (item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') 
                                                            ?(item.CINPUT_VALUE.split(';').filter(value=>value != null || value != ''))
                                                            :undefined
                                                        }
                                                    >
                                                        {
                                                            
                                                            item.CLIST_SOURCE.split(';').map(ele => {
                                                                return  <Option key={ele} value={ele}>{ele}</Option>
                                                            })
                                                        }
                                                    </Select>  
                                                </span>
                                            }
                                           <span>{item.CUNIT}</span>
                                        </Card.Body>
                                    </Card>
                            )
                        })
                    }
                </div>

                <Modal
                    title={<span style={{color: 'red'}}>必填未填</span>}
                    visible={this.state.open}
                    style={{
                        width: '70%',
                    }}
                    bodyStyle={{height: '300px', overflowY: 'auto'}}
                    // onOk={this.Mustno}
                    onCancel={() => this.onCancel()}
                    footer={
                        [
                            <Button onClick={this.onCancel}>确定</Button>
                        ]
                    }
                 >
                    <div style={{color:'red'}}>存在必填未填项目共<sapn style={{color:'red'}}>{this.state.namelist.length}</sapn>项,请先填完再提交</div>
                    <div>具体未填项目名称如下：</div>
                    <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap'}}>
                        {
                            this.state.namelist.length > 0 && this.state.namelist.map(item => {
                                return <div style={{color:'#669999'}}>{item}</div>
                            })
                            
                        }
                    </div>
                </Modal>

                <div 
                    style={{position: 'absolute',
                        top: '40%', 
                        left: '42%'}}
                 >
                    <Spin spinning={this.state.spinning} tip="加载中,请稍后..." />
                </div>
                   
                <div 
                    style={{ 
                        position: "fixed", 
                        bottom: "0", 
                        width: "100%",
                        height:'50px',
                        display:'flex',
                        flexWrap: 'wrap',
                        justifyContent:'space-around' 
                        }}
                    >
                    <Button type='primary' disabled={this.state.flag}  style={{height:'50px',width: '100%'}} block onClick={this.confirm}>提交</Button>
                </div>
            </div>
        )
    }
}


const ProduceEditCom = createForm()(ProduceEdit);

export default connect( (arg) => {
    return { ...arg };
})(ProduceEditCom)