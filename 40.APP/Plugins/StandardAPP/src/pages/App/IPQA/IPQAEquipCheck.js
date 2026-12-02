import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import Inherit from '../Inherit';
import { Button,Input,Select,Popover,Progress,Modal,message,Radio,Spin,Tooltip,InputNumber,DatePicker    } from 'antd';
import { Toast, Flex, View, List,Card,Pagination,Icon,ImagePicker,Modal as Modal1 } from 'antd-mobile';
import * as equipcheckdata from "../../../services/IPQAEntry"
import debounce from 'lodash.debounce';
import * as Utils from '../../../utils/util';
import * as MD5 from '../../../utils/md5';
import moment from 'moment'

var key = '0'
let NGARR = []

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

class EquipChecks extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            CGROUP_NO:'',  //选择的分组
            grouplist: [], // 分组下拉框选项
            data: [], //当前页IPQA项目
            datagroup: [], //对应分组下面的IPQA项目
            NOdata: [], //未填数据项
            search: '', // 搜索框输入值
            searchdata: [], // 搜索获取的集合
            dataAll: [], //IPQA项目
            current: 1, //当前页
            length: 10, //每页展示数据条数
            total: 0,   // 数据总条数
            itemnum: 0, //进度条填了多少项
            isModalOpen: false, // 点击提交数据弹窗
            Modaldata: [], //点击提交数据弹窗数据
            faughtnum: 0, //合格项
            rightnum: 0, // 不合格项
            mustnum: 0,  //必填未填项
            resultAll:[],  //所有的IPQA项目
            open: false, //控制录入值异常弹窗
            abnormal: [], //录入值异常IPQA项目集合
            open1: false, //必填未填弹窗
            mustnodata: [], //必填未填IPQA项目集合
            option: '',//新增下拉选项
            spinning: false,
            flag:false,
        }
        this.ChangeSearchAdd = debounce(this.ChangeSearchAdd, 800);
        this.ChangeSearchAdd1 = debounce(this.ChangeSearchAdd1, 800);
        this.ChangeSearchAdd = debounce(this.ChangeInput, 800);
    }

      //接收服务中间件IP
      ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetList()
    };

    //DOM加载完成
    componentDidMount() {
        this.initUser(this)

        // pc端调试
        if(process.env.NODE_ENV == 'development'){
            this.GetList()
        }
      
    }

    

    //获取所有IPQA项目
    GetList = () => {
        let Manual = []
        let implement = []
        let All = []
        let defalutval = []
        let pararr = JSON.parse(localStorage.getItem('equipcheckimplement'))

        // localStorage.removeItem('equipcheckimplement')
        console.log(pararr);
        if(pararr.length <= 0) return
        pararr.forEach(item => {
            if(item.includes(';')){
                Manual.push(item)
                
            } else {
                implement.push(item)
            }
        })
        
      
        let arr = []
        let group = []
        implement =  [...new Set(implement)] //数组去重
        Manual = [...new Set(Manual)] //数组去重
        this.setState({spinning:true,})
        if(Manual.length > 0) {
            
            equipcheckdata.GetWcTempItems(localStorage.getItem('equipcheckcode'),localStorage.getItem('equipcheckusercode'),Manual).then(res => {
                if(res == undefined) return
                if(res.Success) {
                     //将所有任务的IPQA项目合并到一个数组
                    
                     res.data.forEach(item => {
                        let brr = []
                        //给每个项目增加对应的模板名称
                        if(item.ItemsInfo.length > 0) {
                            item.ItemsInfo.forEach(ele => {
                                ele.CTEMP_NAME=item.CTEMP_NAME
                                ele.visible = false
                                ele.visible1 = false
                                ele.visible2 = false
                                ele.TempName = ele.CTEMPLATE_ITEM_NAME
                                brr.push(ele)
                            })
                        }
                       
                        
                        arr = arr.concat(brr)
                        All.push(item)
                    })
                    if(implement.length > 0) {
                        equipcheckdata.GetTaskItems(implement.join(',')).then(res => {
                            this.setState({spinning:false})
                            if(res == undefined) return
                            if(res.Success) {
                                //将所有任务的IPQA项目合并到一个数组
                                res.data.forEach(item => {
                                    let brr = []
                                    //给每个项目增加对应的模板名称
                                    if(item.ItemsInfo.length > 0) {
                                        item.ItemsInfo.forEach(ele => {
                                            ele.visible = false
                                            ele.CTEMP_NAME=item.CTEMP_NAME
                                            ele.visible1 = false
                                            ele.visible2 = false
                                            ele.TempName = ele.CTEMPLATE_ITEM_NAME
                                            brr.push(ele)
                                        })
                                    }
                                    arr = arr.concat(brr)
                                    All.push(item)
                                })
                                 //将合并后的数组按CSEQ进行排序
                                arr = arr.sort((a,b) => {
                                    return a.CSEQ - b.CSEQ
                                })
                                //所有IPQA项目共有多少个分组，组成数组作为分组下拉框的选项
                                arr.forEach(ele => {
                                    group.push(ele.CITEM_TAG)
                                    ele.content = 0//控制提示范围是否显示
                                    ele.CINPUT_VALUE = ele.CDEFAULT_VALUE
                                    ele.files = []
                                    if(ele.CIS_MUST=='Y') {
                                        if(ele.CIS_CHECK_RESULT=='Y') {
                                            if(ele.CINPUT_TYPE == 1) {
                                                if(ele.CINPUT_VALUE >= ele.CSTANDARD_MIN_VALUE && ele.CINPUT_VALUE <= ele.CSTANDARD_MAX_VALUE) {
                                                    ele.CRESULT = 1
                                                } else {
                                                    ele.CRESULT = 0
                                                }
                                            }
                                            if(ele.CINPUT_TYPE == 8){
                                                if('√' == ele.CINPUT_VALUE || ele.CINPUT_VALUE == 'OK' || ele.CINPUT_VALUE == '是' || ele.CINPUT_VALUE=='已做'){
                                                    ele.CRESULT = 1
                                                } else {
                                                    if(ele.CSTANDARD_VALUE == ele.CINPUT_VALUE) {
                                                        ele.CRESULT = 1
                                                    } else {
                                                        ele.CRESULT = 0
                                                    }
                                                }
                                            }
                                            if(ele.CINPUT_TYPE ==2) {
                                                ele.CRESULT = 1
                                            }
                                        } else {
                                            ele.CRESULT = 1
                                        }
                                    }
                                    if(ele.CDEFAULT_VALUE != null && ele.CDEFAULT_VALUE.indexOf('$')!= -1) {
                                        defalutval.push(ele.CDEFAULT_VALUE)
                                    }
                                    if(ele.CINPUT_TYPE == 'MULTICOMBOX' || ele.CINPUT_TYPE ==  4) {
                                        console.log(ele.CLIST_SOURCE);
                                        if(ele.CLIST_SOURCE != null && ele.CLIST_SOURCE !=''){
                                            if(ele.CLIST_SOURCE.indexOf('$LIST') != -1) {
                                                defalutval.push(ele.CLIST_SOURCE)
                                            }
                                        }
                                    }
                                    if(ele.CINPUT_TYPE != 1 && ele.CINPUT_TYPE != 0){
                                        if(ele.CLIST_SOURCE != null && ele.CLIST_SOURCE !=''){
                                            ele.selectList = ele.CLIST_SOURCE.split(';')
                                        }
                                        
                                    }
                                })
                                if(defalutval.length > 0) {
                                    let json ={
                                        "CWC_ID": localStorage.getItem('equipcheckwcid'),
                                        "CTEMP_NO": localStorage.getItem('equipchecktempno'),
                                        "CUSER_CODE": localStorage.getItem('equipcheckusercode'),
                                        "CUSER_NAME": localStorage.getItem('equipcheckusername'),
                                        "PARAM_ARRAY": defalutval
                                    }
                                    //获取动态参数（默认值）
                                    equipcheckdata.GetDynamicParam(json).then(res => {
                                        if(res == undefined) return
                                        if(res.Success) {
                                            arr.forEach(ele => {
                                                if(Object.keys(res.data).includes(ele.CDEFAULT_VALUE)){
                                                    ele.CINPUT_VALUE = res.data[ele.CDEFAULT_VALUE]
                                                } else {
                                                    ele.CINPUT_VALUE = ele.CDEFAULT_VALUE
                                                }
                                                if(ele.CLIST_SOURCE != null &&ele.CLIST_SOURCE.indexOf('$LIST') != -1) {
                                                    if(Object.keys(res.data).includes(ele.CLIST_SOURCE)) {
                                                        ele.selectList = res.data[ele.CLIST_SOURCE].split(';')
                                                    } 
                                                }
                                            })
                                        }
                                        console.log(group,'group1');
                                        this.setState({resultAll: arr,total: arr.length,data: arr.slice(0,10),grouplist: new Set((group)),dataAll: All})
                                    })
                                } else {
                                    console.log(group,'group');
                                    this.setState({resultAll: arr,total: arr.length,data: arr.slice(0,10),grouplist:new Set((group)),dataAll: All})
                                }
                            }
                        })
                
                    }else {
                        this.setState({spinning:false})
                        //将合并后的数组按CSEQ进行排序
                        arr = arr.sort((a,b) => {
                            return a.CSEQ - b.CSEQ
                        })
                        //所有IPQA项目共有多少个分组，组成数组作为分组下拉框的选项
                        arr.forEach(ele => {
                            group.push(ele.CITEM_TAG)
                            ele.content = 0
                            ele.files = []
                            ele.CINPUT_VALUE = ele.CDEFAULT_VALUE
                            if(ele.CIS_MUST=='Y') {
                                if(ele.CIS_CHECK_RESULT=='Y') {
                                    if(ele.CINPUT_TYPE == 1) {
                                        if(ele.CINPUT_VALUE >= ele.CSTANDARD_MIN_VALUE && ele.CINPUT_VALUE <= ele.CSTANDARD_MAX_VALUE) {
                                            ele.CRESULT = 1
                                        } else {
                                            ele.CRESULT = 0
                                        }
                                    }
                                    if(ele.CINPUT_TYPE == 8){
                                        if('√' == ele.CINPUT_VALUE || ele.CINPUT_VALUE == 'OK' || ele.CINPUT_VALUE == '是' || ele.CINPUT_VALUE=='已做'){
                                            ele.CRESULT = 1
                                        } else {
                                            if(ele.CSTANDARD_VALUE == ele.CINPUT_VALUE) {
                                                ele.CRESULT = 1
                                            } else {
                                                ele.CRESULT = 0
                                            }
                                        }
                                    }
                                } else {
                                    ele.CRESULT = 1
                                }
                            }
                            if( ele.CDEFAULT_VALUE != null && ele.CDEFAULT_VALUE.indexOf('$')!= -1) {
                                defalutval.push(ele.CDEFAULT_VALUE)
                            }
                            if(ele.CINPUT_TYPE == 'MULTICOMBOX' || ele.CINPUT_TYPE ==  4) {
                                if(ele.CLIST_SOURCE != null && ele.CLIST_SOURCE !=''){
                                    if( ele.CLIST_SOURCE.indexOf('$LIST') != -1) {
                                        defalutval.push(ele.CLIST_SOURCE)
                                    }
                                }
                            }
                            if(ele.CINPUT_TYPE != 1 && ele.CINPUT_TYPE != 0){
                                if(ele.CLIST_SOURCE != null && ele.CLIST_SOURCE !=''){
                                    ele.selectList = ele.CLIST_SOURCE.split(';')
                                }
                            }
                        })
                        if(defalutval.length > 0) {
                            let json ={
                                "CWC_ID": localStorage.getItem('equipcheckwcid'),
                                "CTEMP_NO": localStorage.getItem('equipchecktempno'),
                                "CUSER_CODE": localStorage.getItem('equipcheckusercode'),
                                "CUSER_NAME": localStorage.getItem('equipcheckusername'),
                                "PARAM_ARRAY": defalutval
                            }
                            //获取动态参数（默认值）
                            equipcheckdata.GetDynamicParam(json).then(res => {
                                if(res == undefined) return
                                console.log(res);
                                if(res.Success) {
                                    arr.forEach(ele => {
                                        if(Object.keys(res.data).includes(ele.CDEFAULT_VALUE)){
                                            ele.CINPUT_VALUE = res.data[ele.CDEFAULT_VALUE]
                                        } else {
                                            ele.CINPUT_VALUE = ele.CDEFAULT_VALUE
                                        }
                                        if(ele.CLIST_SOURCE != null &&ele.CLIST_SOURCE.indexOf('$LIST') != -1) {
                                            if(Object.keys(res.data).includes(ele.CLIST_SOURCE)) {
                                                ele.selectList = res.data[ele.CLIST_SOURCE].split(';')
                                            } 
                                        }
                                    })
                                }
                                console.log(group,'group2');
                                this.setState({resultAll: arr,total: arr.length,data: arr.slice(0,10),grouplist: new Set((group)),dataAll: All})
                            })
                        } else {
                            console.log(group,'group3');
                            this.setState({resultAll: arr,total: arr.length,data: arr.slice(0,10),grouplist: new Set((group)),dataAll: All})
                        }
                    }
                 
                }
            })
    
        } else {
            equipcheckdata.GetTaskItems(implement.join(',')).then(res => {
                this.setState({spinning:false})
                if(res == undefined) return
                if(res.Success) {
                    JSON.stringify(res.data)
                    console.log(res.data,'aaaa');
                     //将所有任务的IPQA项目合并到一个数组
                     res.data.forEach(item => {
                        let brr = []
                        //给每个项目增加对应的模板名称
                        if(item.ItemsInfo.length > 0) {
                            item.ItemsInfo.forEach(ele => {
                                ele.visible = false
                                ele.visible1 = false
                                ele.visible2 = false
                                ele.CTEMP_NAME=item.CTEMP_NAME
                                ele.TempName = ele.CTEMPLATE_ITEM_NAME
                                brr.push(ele)
                            })
                        }
                        arr = arr.concat(brr)
                        All.push(item)
                    })

                     //将合并后的数组按CSEQ进行排序
                    arr = arr.sort((a,b) => {
                        return a.CSEQ - b.CSEQ
                    })
                    //所有IPQA项目共有多少个分组，组成数组作为分组下拉框的选项
                    arr.forEach(ele => {
                        group.push(ele.CITEM_TAG)
                        ele.content = 0
                        ele.files = []
                        ele.CINPUT_VALUE = ele.CDEFAULT_VALUE
                        if(ele.CIS_MUST=='Y') {
                            if(ele.CIS_CHECK_RESULT=='Y') {
                                if(ele.CINPUT_TYPE == 1) {
                                    if(ele.CINPUT_VALUE >= ele.CSTANDARD_MIN_VALUE && ele.CINPUT_VALUE <= ele.CSTANDARD_MAX_VALUE) {
                                        ele.CRESULT = 1
                                    } else {
                                        ele.CRESULT = 0
                                    }
                                }
                                if(ele.CINPUT_TYPE == 8){
                                    if('√' == ele.CINPUT_VALUE || ele.CINPUT_VALUE == 'OK' || ele.CINPUT_VALUE == '是' || ele.CINPUT_VALUE=='已做'){
                                        ele.CRESULT = 1
                                    } else {
                                        if(ele.CSTANDARD_VALUE == ele.CINPUT_VALUE) {
                                            ele.CRESULT = 1
                                        } else {
                                            ele.CRESULT = 0
                                        }
                                    }
                                }
                            } else {
                                ele.CRESULT = 1
                            }
                        }
                        if(ele.CDEFAULT_VALUE != null &&  ele.CDEFAULT_VALUE.indexOf('$') != -1) {
                            defalutval.push(ele.CDEFAULT_VALUE)
                        }
                        if(ele.CINPUT_TYPE ==2) {
                            ele.CRESULT = 1
                        }
                        if(ele.CINPUT_TYPE == 'MULTICOMBOX' || ele.CINPUT_TYPE ==  4) {
                            console.log(ele.CLIST_SOURCE);
                            if(ele.CLIST_SOURCE != null && ele.CLIST_SOURCE !=''){
                                if(ele.CLIST_SOURCE.indexOf('$LIST') != -1) {
                                    defalutval.push(ele.CLIST_SOURCE)
                                }
                            }
                        }
                        if(ele.CINPUT_TYPE != 1 && ele.CINPUT_TYPE != 0){
                            if(ele.CLIST_SOURCE != null && ele.CLIST_SOURCE !='')
                            {
                                    ele.selectList = ele.CLIST_SOURCE.split(';')
                            }
                        }
                       
                    })
                    if(defalutval.length > 0) {
                        let json ={
                            "CWC_ID": localStorage.getItem('equipcheckwcid'),
                            "CTEMP_NO": localStorage.getItem('equipchecktempno'),
                            "CUSER_CODE": localStorage.getItem('equipcheckusercode'),
                            "CUSER_NAME": localStorage.getItem('equipcheckusername'),
                            "PARAM_ARRAY": defalutval
                        }
                        //获取动态参数（默认值）
                        equipcheckdata.GetDynamicParam(json).then(res => {
                            if(res == undefined) return
                            console.log(res);
                            if(res.Success) {
                                arr.forEach(ele => {
                                    if(Object.keys(res.data).includes(ele.CDEFAULT_VALUE)){
                                        ele.CINPUT_VALUE = res.data[ele.CDEFAULT_VALUE]
                                    } else {
                                        ele.CINPUT_VALUE = ele.CDEFAULT_VALUE
                                    }
                                    if(ele.CLIST_SOURCE != null && ele.CLIST_SOURCE.indexOf('$LIST') != -1) {
                                        if(Object.keys(res.data).includes(ele.CLIST_SOURCE)) {
                                            
                                            ele.selectList = res.data[ele.CLIST_SOURCE].split(';')
                                        } 
                                    }
                                })
                            }
                            console.log(group,'group3');
                            this.setState({resultAll: arr,total: arr.length,data: arr.slice(0,10),grouplist: new Set((group)),dataAll: All},()=>{
                                console.log(this.state.grouplist,'this.state.grouplist');
                            })
                        })
                    } else {
                        console.log(group,'group4');
                        this.setState({resultAll: arr,total: arr.length,data: arr.slice(0,10),grouplist: new Set((group)),dataAll: All},()=>{
                            console.log(this.state.grouplist,'this.state.grouplist1');
                        })
                    }
                    
                }
            })
        }
       
    }

   

    //点击上一页或上一页
    ChangePage = (e) => {
        this.setState({current: e},() => {
            this.CurrentData(e,this.state.CGROUP_NO,this.state.search)
        })
    }
    //当前页展示
    CurrentData = (page,group,search) => {
        console.log(page,group,search);
        console.log(this.state.resultAll,'this.state.resultAll');
        let Array = this.state.resultAll
        //将当前分组的IPQA项目筛选出来
        if(Array.length > 0) {
            if(group != null && group != '') {
                Array = Array.filter(item => group == item.CITEM_TAG)  
            }
            
        }
        //将当前分组IPQA项目中的搜索项目筛选出来
        if(Array.length > 0){
            if(search != null && search != '') {
                Array = Array.filter(item => item.TempName.includes(search) === true)
            }
        }
        
        //展示当前页的10条数据
        let arr = Array.slice(
            (page-1)*10,
            page*10 < Array.length
            ? page * 10
            : Array.length
        )
        console.log(arr,'arr')
        this.setState({data: arr,total: Array.length})
    }
    //选择分组
    onChangeGroup = (e) => {
        this.setState({CGROUP_NO: e},() => {
            this.CurrentData(1,e,this.state.search)
        })
    }

    //搜索
    ChangeSearch = (e) => {
        this.setState({search: e},() => {
            this.CurrentData(1,this.state.CGROUP_NO,e)
        })
    }
    //焦点离开
    onBlur = (e,item) => {
        
        if(item.CINPUT_TYPE == 1 && !/^-?\d+(\.\d{1,6})?$/.test(item.CINPUT_VALUE)) {
            message.error(`${item.TempName}---录入值---${item.CINPUT_VALUE}不是规范数字，请输入规范数字`)
            item.CINPUT_VALUE = ''
        }
        this.setblueData(e,item,0)
        
    }

    setblueData = (e,item,index) => {
        console.log(item);
        let result = []
        this.state.resultAll.forEach(ele => {
            //哪个IPQA项目
            if(item.CID == ele.CID) {
                // if(index == 0) {
                //     ele.visible = false    //隐藏输入框的错误提示
                // } else if(index == 1){
                //     ele.visible1 = false    //隐藏输入框的错误提示
                // } else if(index == 2){
                //     ele.visible2 = false    //隐藏输入框的错误提示
                // } else if(index == 3){
                //     ele.visible3 = false    //隐藏输入框的错误提示
                // }
                ele.CINPUT_VALUE = item.CINPUT_VALUE
                if(ele.CIS_SERVICE_CHECK) {
                
                    let json = {
                        "CHECK_URL": ele.CSERVICE,
                        "CHECK_PARAM": {INPUT_VALUE: ele.CINPUT_VALUE,INPUT_OBJ_JSON: this.state.dataAll}
                    }
                    equipcheckdata.ItemInputCheck(json).then(res => {
                        console.log(res);
                        if(res.Success) {
                            message.success(res.msg)
                        } else {
                          ele.CINPUT_VALUE = res.data
                          e.target.value = res.data
                        }
                    })
                }
              
            }
            result.push(ele)
        })
       

        this.setState({resultAll: result },() => {
            this.CurrentData(this.state.current,this.state.CGROUP_NO,this.state.search)
        })
    }

    //录入值异常弹窗 --- 焦点离开
    onBlur1 = (e,item) => {
        if(item.CINPUT_TYPE == 1 && !/^-?\d+(\.\d{1,6})?/.test(item.CINPUT_VALUE)) {
            message.error(`${item.TempName}--录入值---${item.CINPUT_VALUE}不是规范数字，请输入规范数字`)
            item.CINPUT_VALUE = ''
        }
        this.setblueData(e,item,1)
    }

    //必填未填弹窗 --- 焦点离开
    onBlur2 = (e,item) => {
        if(item.CINPUT_TYPE == 1 && !/^-?\d+(\.\d{1,6})?/.test(item.CINPUT_VALUE)) {
            message.error(`${item.TempName}--录入值---${item.CINPUT_VALUE}不是规范数字，请输入规范数字`)
            item.CINPUT_VALUE = ''
        }
        this.setblueData(e,item,2)
    }

    //文本框 --- 焦点离开
    onBlur3 = (e,item) => {
        this.setblueData(e,item,3)
    }

    //数字框录入
    ChangeInput = (e,item) => {
        console.log(e);
        this.setData(e.target.value,item)
    }
    //文本框录入
    ChangeInput3 = (e,item) => {
        this.setData(e.target.value,item)
    }
    //复选框
    ChangeCheckbox = (e,item) => {
        this.setData(e.target.value,item)
    }
    //下拉框
    ChangeSelect = (e,item) => {
        this.setData(e,item)
    }

    //多选框
    ChangeMulty = (e,item) => {
        console.log(e);
        let value = e.join(';')
        console.log('selessdjifgi',value);
        this.setData(value,item)
    }
    //下拉框新增 --- 输入值
    ChangeSelectAdd = (e,item) => {
        this.setData(e,item)
    }
    //下拉框新增 --- 存储输入值
    ChangeSearchAdd = (e,item) => {
        this.setState({option:e})
        if(e == ''){
            return
        }
        this.state.resultAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(ele.CINPUT_TYPE == 5) {
                    ele.selectList.push(e)
                }
            }
        })
    }
    //下拉框新增 --- 焦点离开
    ChangeBlurAdd = (item) => {
        //console.log(this.state.option);
        if(this.state.option != ''){
            this.ChangeSelectAdd(this.state.option,item)
        }
        
        
    }
    //日期框
    ChangeDate = (date,item) => {
        this.setData(moment(date).format('YYYY/MM/DD'),item)
    }

    //多选框新增 --- 输入值
    ChangeSelectAdd1 = (e,item) => {
        if(e == null) return
        console.log(e);
        let value 
        if(typeof e == 'string'){
           value = e.replace(',',';')   
        } else{
            value = e.join(';')
        }
        
        this.setData(value,item)
    }
    //多选框新增 --- 存储输入值
    ChangeSearchAdd1 = (e,item) => {
        if(e == '' || e==null){
            return
        }
        this.state.resultAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(ele.CINPUT_TYPE == 5 || ele.CINPUT_TYPE == 'MULTYCOMBOX_ADD') {
                    ele.selectList.push(e)
                    if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == ''){
                        ele.CINPUT_VALUE = e
                    } else {
                        ele.CINPUT_VALUE += `;${e}`
                    }
                }
            }
        })
    }
    //多选框新增 --- 焦点离开
    ChangeBlurAdd1 = (item) => {
        this.state.resultAll.forEach(ele => {
            if(item.CID == ele.CID) {
                if(ele.CINPUT_TYPE == 'MULTYCOMBOX_ADD') {
                    this.ChangeSelectAdd1(ele.CINPUT_VALUE,ele)
                }
            }
        })
       
    }

    //录入值处理
    setData = (value,item) => {
        console.log(value);
        let num = 0 //填写了多少项
        let result = []
        this.state.resultAll.forEach(ele => {
            ele.visible = false
            //哪个IPQA项目
            if(item.CID == ele.CID) {
                //数字框
                if(ele.CINPUT_TYPE == 1){
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.content = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.content = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                            
                        } else {
                            ele.CRESULT = 1
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.content = 0
                        // ele.visible = true
                        // ele.content = 1
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                            if(value == null) {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    }

                    
                   
                    
                }
                //文本框
                if(ele.CINPUT_TYPE == 0) {
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.content = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.content = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }

                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                       
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.content = 0
                        // ele.visible = true
                        // ele.content = 1
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                            if(value == null) {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    }
                }
                //复选框
                if(ele.CINPUT_TYPE == 8) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if('√' == value || value == 'OK' || value == '是' || value=='已做'){
                            ele.CRESULT = 1
                        } else {
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                        }
                        
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //下拉框
                if(ele.CINPUT_TYPE == 4) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if(ele.CSTANDARD_VALUE == value ) {
                            ele.CRESULT = 1
                        } else {
                            ele.CRESULT = 0
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //多选框
                if(ele.CINPUT_TYPE == 6) {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 1
                }
                //可新增下拉框
                if(ele.CINPUT_TYPE == 5) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 1
                        } else {
                            ele.CRESULT = 0
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //可新增多选框
                if(ele.CINPUT_TYPE == 2) {
                    console.log();
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 1
                }
            }
            //进度条，未填多少项
            if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                num++
            } 
            console.log(num,'num');
            result.push(ele)
        })
       

        this.setState({resultAll: result,itemnum: result.length - num },() => {
            this.CurrentData(this.state.current,this.state.CGROUP_NO,this.state.search)
        })
    }

    //录入值异常弹窗 --- 数字框录入
    ChangeInput1 = (e,item) => {
        this.setData1(e.target.value,item)
    }

    //录入值异常弹窗 --- 录入值处理
    setData1 = (value,item) => {
        let num = 0 //填写了多少项
        let arr = this.state.abnormal
        let result = []
        this.state.resultAll.forEach(ele => {
            ele.visible1 = false
            //哪个IPQA项目
            if(item.CID == ele.CID) {
                //数字框
                if(ele.CINPUT_TYPE == 1){
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.content = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.content = 1  //判断是否存在不符合正则校验的
                        }
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible1 = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.content = 0
                        // ele.visible1 = true
                        // ele.content = 1
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible1 = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                                ele.visible1 = false
                            } else {
                                ele.CRESULT = 0 
                            }
                            if(value == null) {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    }
                }
                 //文本框
                 if(ele.CINPUT_TYPE == 0) {
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.content = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.content = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible1 = true
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.content = 0
                        // ele.visible = true
                        // ele.content = 1
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible1 = true
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                            if(value == null) {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    }
                    
                }
                //复选框
                if(ele.CINPUT_TYPE == 8) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if('√' == value || value == 'OK' || value == '是' || value=='已做'){
                            ele.CRESULT = 1
                        } else {
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //下拉框
                if(ele.CINPUT_TYPE == 4) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 1
                        } else {
                            ele.CRESULT = 0
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //多选框
                if(ele.CINPUT_TYPE == 6) {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 1
                }
                //可新增下拉框
                if(ele.CINPUT_TYPE == 5) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 1
                        } else {
                            ele.CRESULT = 0
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //可新增多选框
                if(ele.CINPUT_TYPE == 'MULTYCOMBOX_ADD') {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 1
                }
               
            }
            //进度条，未填多少项
            if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                num++
            } 
            result.push(ele)
        })
         //录入值异常 --- 录入值展示数据
        arr.forEach(ele => {
            ele.visible1 = false
            //哪个IPQA项目
            if(item.CID == ele.CID) {
               //数字框
                if(ele.CINPUT_TYPE == 1){
                   //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.content = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.content = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible1 = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.content = 0
                        //    ele.visible1 = true
                        //    ele.content = 1
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible1 = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                            if(value == null) {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    }
                    
                }
                //文本框
                if(ele.CINPUT_TYPE == 0) {
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.content = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.content = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible1 = true
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.content = 0
                        // ele.visible = true
                        // ele.content = 1
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible1 = true
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                            if(value == null) {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    }
                    
                    
                }
                //复选框
                if(ele.CINPUT_TYPE == 8) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if('√' == value || value == 'OK' || value == '是' || value=='已做'){
                            ele.CRESULT = 1
                        } else {
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //下拉框
                if(ele.CINPUT_TYPE == 4) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 1
                        } else {
                            ele.CRESULT = 0
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //多选框
                if(ele.CINPUT_TYPE == 6) {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 1
                }
                //可新增下拉框
                if(ele.CINPUT_TYPE == 5) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 1
                        } else {
                            ele.CRESULT = 0
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //可新增多选框
                if(ele.CINPUT_TYPE == 'MULTYCOMBOX_ADD') {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 1
                }
              
           }
       })
       this.setState({resultAll: result,itemnum: result.length - num,abnormal: arr})

        
    }

    //必填未填弹窗 --- 数字框录入
    ChangeInput2 = (e,item) => {
        this.setData2(e.target.value,item)
    }

    //必填未填弹窗 --- 录入值处理
    setData2 = (value,item) => {
        let num = 0 //填写了多少项
        let arr = []
        let result = []
        this.state.resultAll.forEach(ele => {
            ele.visible2 = false
            //哪个IPQA项目
            if(item.CID == ele.CID) {
                //数字框
                if(ele.CINPUT_TYPE == 1){
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.content = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.content = 1  //判断是否存在不符合正则校验的
                        }
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible2 = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.content = 0
                        // ele.visible2 = true
                        // ele.content = 1
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible2 = true
                            //判断录入值是否符合上下限，符合则结果为OK
                            if(ele.CSTANDARD_MAX_VALUE >= Number(value) && Number(value) >= ele.CSTANDARD_MIN_VALUE) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0 
                            }
                            if(value == null) {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    }
                  
                }
                //文本框
                if(ele.CINPUT_TYPE == 0) {
                    //是否需要正则校验
                    if(ele.CIS_REGULAR){ 
                        let reg = new RegExp(ele.CREGULAR)//存储后端返回的正则表达式
                        //test方法判断输入的值是否匹配正则表达式
                        if(reg.test(value)) {
                            ele.CINPUT_VALUE = value
                            ele.content = 0  
                        } else {
                            ele.CINPUT_VALUE = value //将录入值赋值到数据源中
                            ele.content = 1  //点击确定提交时判断是否存在不符合正则校验的
                        }
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible2 = true
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    } else {
                        ele.CINPUT_VALUE = value
                        ele.content = 0
                        // ele.visible = true
                        // ele.content = 1
                        if(ele.CIS_CHECK_RESULT=='Y') {
                            ele.visible2 = true
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                            if(value == null) {
                                ele.CRESULT = 0 
                            }
                        } else {
                            ele.CRESULT = 1
                        }
                    }
                    
                    
                }
                //复选框
                if(ele.CINPUT_TYPE == 8) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if('√' == value || value == 'OK' || value == '是' || value=='已做'){
                            ele.CRESULT = 1
                        } else {
                            if(ele.CSTANDARD_VALUE == value) {
                                ele.CRESULT = 1
                            } else {
                                ele.CRESULT = 0
                            }
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //下拉框
                if(ele.CINPUT_TYPE == 4) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 1
                        } else {
                            ele.CRESULT = 0
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //多选框
                if(ele.CINPUT_TYPE == 6) {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 1
                }
                //可新增下拉框
                if(ele.CINPUT_TYPE == 5) {
                    ele.CINPUT_VALUE = value
                    if(ele.CIS_CHECK_RESULT=='Y') {
                        if(ele.CSTANDARD_VALUE == value) {
                            ele.CRESULT = 1
                        } else {
                            ele.CRESULT = 0
                        }
                    } else {
                        ele.CRESULT = 1
                    }
                }
                //可新增多选框
                if(ele.CINPUT_TYPE == 'MULTYCOMBOX_ADD') {
                    ele.CINPUT_VALUE = value
                    ele.CRESULT = 1
                }
            }
            //进度条，未填多少项
            if(ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == '') {
                num++
            } 
            result.push(ele)
        })

        this.setState({resultAll: result,itemnum: result.length - num})
    }

    //提交数据
    confirm = () => {
        if(!this.state.flag){
            this.setState({flag: true})
            setTimeout(() => {
                this.setState({flag: false})
            }, 5000);
        }
        let result = []
        let arr = []
        let ngresult = []
        let MUSTnodata = []
        let Array = this.state.resultAll
        console.log(this.state.dataAll,'dataAll');

        if(Array.length > 0) {
            Array.forEach(item => {
                //将不符合正则表达式的IPQA项目挑出来
                if(item.content == 1){
                    arr.push(item)
                }
                //将必填未填的IPQA项目挑出来
                if(item.CIS_MUST=='Y' && (item.CINPUT_VALUE == null || item.CINPUT_VALUE == '')) {
                    MUSTnodata.push(item)
                }
                if(item.CRESULT == 0) {
                    ngresult.push(item.TempName)
                }
            })
            //是否存在不符合正则校验的
            if(arr.length > 0) {
                this.setState({open: true,abnormal: arr, mustnodata: MUSTnodata,resultAll: Array})
                return
            } else {
            console.log(MUSTnodata)
                //是否存在必填未填项
                if(MUSTnodata.length > 0) {
                    this.setState({open1: true,mustnodata: MUSTnodata})
                    return
                } else {
                    //将每个任务的IPQA项目归到同一个数组中
                    result = Object.values(Array.reduce((pre,cur)=>{
                        pre[cur.CHID]?pre[cur.CHID].push(cur):pre[cur.CHID] = [cur]
                        return pre
                    },{}))
                    //将每个任务的IPQA项目重新赋值到每个任务的ItemsInfo
                    let dataAll = this.state.dataAll
                    dataAll.forEach((item,index) => {
                        if(item.ItemsInfo[0].CHID == result[index][0].CHID){
                            item.ItemsInfo = result[index]
                        }
                    })
                    if(ngresult.length > 0) {
                        //存在结果为NG
                        Modal1.alert('提示',
                            <div>
                                <div>存在NG数据,请确认是否提交</div>
                                <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap'}}>
                                    {
                                        ngresult.map(item => {
                                            return <div style={{color:'#669999'}}>{item}</div>
                                        })
                                        
                                    }
                                </div>
                            </div>,
                            [
                                {text: '取消',onPress:()=>{return}},
                                {text: '确定',onPress:()=>{this.Postdata(dataAll)}},
                                
                            ]
                        )
                    } else {
                        this.Postdata(dataAll)
                    }


                    // this.Postdata(dataAll)
                }
            }
            
           
        }
        
    }
    //录入值异常弹窗 --- 关闭
    onCancel1 =() => {
        this.setState({open: false})
    }
    //录入值异常弹窗 --- 确认
    Normal = () => {
        let arr = []
        let ngresult = []
        this.state.resultAll.forEach(item => {
            //将不符合正则表达式的IPQA项目挑出来
            if(item.content == 1){
                arr.push(item)
            }
            if(item.CRESULT == 0) {
                ngresult.push(item.TempName)
            }
        })
        if(arr.length > 0) {
            message.error('录入值存在异常未解决')
            return
        }
        //是否存在必填未填项
        if(this.state.mustnodata.length > 0) {
            this.setState({open: false,open1: true})
            return
        } else {
            let Array = this.state.resultAll
            //将每个任务的IPQA项目归到同一个数组中
            let result = Object.values(Array.reduce((pre,cur)=>{
                pre[cur.CHID]?pre[cur.CHID].push(cur):pre[cur.CHID] = [cur]
                return pre
            },{}))
            //将每个任务的IPQA项目重新赋值到每个任务的ItemsInfo
            let dataAll = this.state.dataAll
            dataAll.forEach((item,index) => {
                
                if(item.ItemsInfo[0].CHID == result[index][0].CHID){
                    item.ItemsInfo = result[index]
                }
            })
            this.setState({open: false})
            if(ngresult.length > 0) {
                //存在结果为NG
                Modal1.alert('提示',
                    <div>
                        <div>存在NG数据,请确认是否提交</div>
                        <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap'}}>
                            {
                                ngresult.map(item => {
                                    return <div style={{color:'#669999'}}>{item}</div>
                                })
                                
                            }
                        </div>
                    </div>,
                    [
                        {text: '取消',onPress:()=>{return}},
                        {text: '确定',onPress:()=>{this.Postdata(dataAll)}},
                        
                    ]
                )
            } else {
                this.Postdata(dataAll)
            }
            
        }
       
    } 
    
    //必填未填弹窗 --- 关闭
    onCancel2 =() => {
        this.setState({open1: false})
    }
    //必填未填弹窗 --- 确认
    Mustno = () => {
        let arr = []
        let ngresult = []
        this.state.resultAll.forEach(item => {
            //将必填未填的IPQA项目挑出来
            if(item.CIS_MUST=='Y' && (item.CINPUT_VALUE == null || item.CINPUT_VALUE == '')) {
                arr.push(item)
            }
            if(item.CRESULT == 0) {
                ngresult.push(item.TempName)
            }
        })
        if(arr.length > 0) {
            message.error('必填项存在未填')
            return
        }
        let Array = this.state.resultAll
        //将每个任务的IPQA项目归到同一个数组中
        let result = Object.values(Array.reduce((pre,cur)=>{
            pre[cur.CHID]?pre[cur.CHID].push(cur):pre[cur.CHID] = [cur]
            return pre
        },{}))
        //将每个任务的IPQA项目重新赋值到每个任务的ItemsInfo
        let dataAll = this.state.dataAll
        dataAll.forEach((item,index) => {
            if(item.ItemsInfo[0].CHID == result[index][0].CHID){
                item.ItemsInfo = result[index]
            }
        })
        this.setState({open1: false})
        if(ngresult.length > 0) {
            //存在结果为NG
            Modal1.alert('提示',
                <div>
                    <div>存在NG数据,请确认是否提交</div>
                    <div style={{display:'flex',justifyContent:'space-around',flexWrap:'wrap'}}>
                        {
                            ngresult.map(item => {
                                return <div style={{color:'#669999'}}>{item}</div>
                            })
                            
                        }
                    </div>
                </div>,
                [
                    {text: '取消',onPress:()=>{return}},
                    {text: '确定',onPress:()=>{this.Postdata(dataAll)}},
                    
                ]
            )
        } else {
            this.Postdata(dataAll)
        }
    }


    Postdata = (params) => {
        //上传数据的参数
        params.forEach(item => {
            item.TempInfo.CRESULT = 1
            item.TempInfo.CEMPOLYEE_NO =  localStorage.getItem('equipcheckusercode')
            item.TempInfo.CEMPOLYEE_NAME =  localStorage.getItem('equipcheckusername')
            item.ItemsInfo.forEach(ele => {
                if(ele.CRESULT == null) {
                    ele.CRESULT = 1
                }
                if(ele.CRESULT == 0){
                    item.TempInfo.CRESULT = 0
                }
            })
        })
        this.setState({spinning:true})
        equipcheckdata.InspectionCommit(params).then(res => {
            this.setState({spinning:false})
            if(res.Success) {
                message.success(res.msg)
                setTimeout(() => {
                   
                    this.goBack();//返回上一页
                    this.refrehFront();//刷新上一页
                }, 1000)
            }
        })

    }
    //上传图片
    ChangeImage = (files,type,index,item) => {
        //console.log(files,type,index,item);
        //Modal1.alert('1',files[0].file.lastModified)
        if(type == 'add') {
            //获取图片压缩后的文件
            let imgFiles = [];
            let arr = this.state.resultAll
            files.forEach(file => {
                let url = file.url;
                let lastModified=(file.file.lastModified)//.substring(0,10)
                let timestamp=(new Date().getTime())//.substring(0,10)
                //alert(lastModified)
                // console.log('shi',file.file.lastModified);
                // console.log('jin',new Date().getTime());
                if((timestamp-lastModified)>60000){
                    return Toast.info('当前图片选择错误,请选择现场拍照后上传')
                }
                Utils.compress(url, 800, 0.7).then(data => {
                    imgFiles.push({
                        ...file,
                        url: data,
                        CHID: item.CHID,
                        CDID: item.CID,
                        CFILE_SUFF: file.file.type.slice(6),
                        CMD5: MD5.MD5Crypto(data),
                        CFILE_BASE64: data
                    })
                    
                    arr.forEach(ele => {
                        if(item.CID == ele.CID){
                            ele.files = imgFiles
                        }
                    })
                    
                    this.setState({resultAll: arr})
                    
                })
            });
        } else {
            let arr = this.state.resultAll
            arr.forEach(ele => {
                if(item.CID == ele.CID){
                    ele.files.splice(index,1)
                }
            })
            console.log(arr);
            this.setState({resultAll: arr})
        }
       
        
        
    }

    ChangeRecord = (e,item) => {
        let arr = this.state.resultAll
        arr.forEach(ele => {
            if(ele.CID == item.CID) {
                ele.CREMARK = e.target.value
            }
        })
        this.setState({resultAll: arr})
    } 




    render() {
        return (
            <div style={{fontSize: 14,paddingTop:10}}>
                <div style={{width: '100%'}}>
                    <div style={{width: '100%',height: 20,paddingLeft: 10,display: 'flex',justifyContent:'center',alignItems: 'center'}}>
                        <div style={{width: '60%'}}>
                            <span>设备编号:</span>
                            <span>{localStorage.getItem('equipcheckcode')}</span>
                        </div>
                        <div style={{width: '40%'}}>
                            <span>录入人：</span>
                            <span>{localStorage.getItem('equipcheckusername')}</span>
                        </div>
                    </div>
                   <div>
                    <div style={{width: '100%',height: 20,paddingTop: 10,paddingLeft: 10,display: 'flex',justifyContent:'center',alignItems: 'center'}}>
                        <div style={{width: '20%'}}>
                            分组:
                        </div>
                        <div style={{width: '80%'}}>
                            <Select 
                                size={'small'} 
                                defaultValue='' 
                                value={this.state.CGROUP_NO} 
                                style={{ width: "90%" }}
                                onChange={this.onChangeGroup}
                            >
                                <Option id={'001'} style={{ width: '100%' }} value='' key={'001'} >全部</Option>
                                {
                                    
                                    this.state.grouplist.length > 0 && this.state.grouplist.map(item => {
                                        return (
                                            <Option id={item} style={{ width: '100%' }} value={item} key={item}>{item}</Option>
                                        )
                                    })
                                }   
                            </Select>
                        </div>
                    </div>
                    <div style={{width: '100%',height: 20,marginTop: 20,paddingLeft: 10,display: 'flex',justifyContent:'center',alignItems: 'center'}}>
                        <div style={{width: '20%'}}>
                            搜索:
                        </div>
                        <div style={{width: '80%'}}>
                            <Input.Search 
                                value={this.state.search} 
                                style={{ width: "90%" }} 
                                allowClear 
                                placeholder="请输入IPQA项目名称" 
                                onSearch={this.ChangeSearch}  
                                onChange={(e) => this.setState({search: e.target.value})}
                            />
                        </div>
                    </div>
                   </div>
                    <div style={{width: '100%',height: 20,paddingTop: 10,paddingLeft: 10}}>
                        <Progress status="active"
                            strokeWidth= {5}
                            trailColor='lightgray'
                            type="line" 
                            percent={((this.state.itemnum/this.state.resultAll.length)*100).toFixed(0)} 
                            format={(percent) => `${this.state.itemnum}/${this.state.resultAll.length}`} 
                        />
                    </div>
                </div>


                   
                <div style={{
                    marginTop: "10px", position: 'absolute', width: '100%',
                    top: '110px', height: 'auto', bottom: '110px', overflowY: 'auto'
                    }}
                    >
                    {
                         this.state.data.length > 0 && 
                         this.state.data.map(item => {
                            return (
                                <Card key={item.CID}>
                                    <Card.Header 
                                        
                                        style={{ backgroundColor: '#F5F5F5',color: '#fff' }}
                                        title={item.TempName}
                                    />
                                    <Card.Body>
                                        <div style={{width: '100%'}}>
                                           <div style={{width: '100%',height: 50}}>
                                                <span>模板：</span>
                                                <span>{`${item.CTEMP_NAME}`}</span>
                                            </div>
                                            {
                                                item.CIS_SHOW_STANDARD 
                                                ? <div>
                                                    {/* <div style={{width: '100%',height: 30}}>
                                                        <div style={{width: '50%',float: 'left'}}>
                                                            <span>下限值：</span>
                                                            <span>{item.CSTANDARD_MIN_VALUE}</span>
                                                        </div>
                                                        <div style={{width: '50%',float: 'left'}}>
                                                            <span>上限值：</span>
                                                            <span>{item.CSTANDARD_MAX_VALUE}</span>
                                                        </div>
                                                    </div> */}
                                                    <div style={{width: '100%',height: 30,}}>
                                                        <span>标准值：</span>
                                                        <span style={{color:'#669999'}}>{item.CSTANDARD_VALUE}</span>
                                                    </div>
                                                </div>
                                                :''
                                            }
                                            <div style={{width: '100%',height: 70,paddingTop: 10,color:'blue'}}>
                                                <span style={{width: '20%',color: 'blue'}}>
                                                    录入值:
                                                </span>
                                               
                                                {
                                                    item.CINPUT_TYPE == 1
                                                    ? <span style={{width: '80%',}}>
                                                        {
                                                            item.CIS_MUST=='Y' ? <span style={{color:'red',}}>*</span>:''
                                                        }
                                                            <Tooltip
                                                                visible={item.visible}
                                                                color={
                                                                    item.CIS_CHECK_RESULT=='Y'
                                                                    ?(item.CRESULT == 0?'#FF0000':'green')
                                                                    :'green'
                                                                }
                                                                autoAdjustOverflow 
                                                                title={<span>
                                                                    {item.CIS_CHECK_RESULT=='Y' 
                                                                    ?
                                                                        (`范围值：${item.CSTANDARD_MIN_VALUE}~${item.CSTANDARD_MAX_VALUE}`+    (item.CRESULT == 0
                                                                        ?(item.content == 1 ?`【${item.CREGULAR_TIPS},录入值不在范围内】`: '【录入值不在范围内】' )
                                                                        :(item.content == 1?`【${item.CREGULAR_TIPS}】`:'')))
                                                                    :'录入值不做结果校验'
                                                                    }
                                                                    </span>
                                                                }
                                                                getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                            >
                                                                <Input
                                                                    value={item.CINPUT_VALUE}
                                                                    style={{width: '80%',color:item.CRESULT == 0?'#FF0000':'green'}}
                                                                    onBlur={(e) =>this.onBlur(e,item)}
                                                                    onChange={(e) => this.ChangeInput(e,item)}
                                                                />
                                                            </Tooltip>
                                                    </span>
                                                    : (
                                                        item.CINPUT_TYPE == 0
                                                        ? <span style={{width: '80%',}}>
                                                            {
                                                                item.CIS_MUST=='Y' ? <span style={{color:'red',}}>*</span>:''
                                                            }
                                                                <Tooltip
                                                                    visible={item.visible}
                                                                    color={
                                                                        item.CIS_CHECK_RESULT=='Y'
                                                                        ?(item.CRESULT == 0?'#FF0000':'green')
                                                                        :'green'
                                                                    }
                                                                    autoAdjustOverflow 
                                                                    title={<span>
                                                                        {
                                                                        (`范围值：${item.CSTANDARD_MIN_VALUE}~${item.CSTANDARD_MAX_VALUE}`+    (item.CRESULT == 0
                                                                        ?(item.content == 1 ?`【${item.CREGULAR_TIPS},录入值不在范围内】`: '【录入值不在范围内】' )
                                                                        :(item.content == 1?`【${item.CREGULAR_TIPS}】`:'')))
                                                                        }
                                                                        </span>
                                                                    }
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                >
                                                                <Input 
                                                                    value={item.CINPUT_VALUE}
                                                                    style={{width: '80%',color:item.CRESULT == 0?'#FF0000':'green'}}
                                                                    onBlur={(e) =>this.onBlur3(e,item)}
                                                                    onChange={(e) => this.ChangeInput3(e,item)}
                                                                />
                                                                </Tooltip>
                                                        </span>
                                                        : (
                                                            item.CINPUT_TYPE == 8
                                                            ? <Radio.Group buttonStyle="solid" size="large" onChange={(e) => this.ChangeCheckbox(e,item)} value={item.CINPUT_VALUE}>
                                                                {
                                                                    item.selectList.length > 0 && item.selectList.map(ele => {
                                                                        return  <Radio.Button style={{marginLeft: 20}} key={ele} value={ele}>{ele}</Radio.Button>
                                                                    })
                                                                }
                                                            </Radio.Group>
                                                            : (
                                                                item.CINPUT_TYPE == 4
                                                                ? <Select 
                                                                    style={{width: '80%'}} 
                                                                    onChange={(e) => this.ChangeSelect(e,item)} 
                                                                    value={item.CINPUT_VALUE}
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                >
                                                                    {
                                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                                        })
                                                                    }
                                                                </Select>
                                                                : (
                                                                    item.CINPUT_TYPE == 6
                                                                    ? <Select 
                                                                        showSearch={false}
                                                                        getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                        mode='multiple' 
                                                                        style={{width: '80%'}} 
                                                                        onChange={(e) => this.ChangeMulty(e,item)} 
                                                                        value={(item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') ?(item.CINPUT_VALUE.split(';').filter(value=>value != null || value != '')):undefined}
                                                                    >
                                                                        {
                                                                            item.selectList.length > 0 && item.selectList.map(ele => {
                                                                                return  <Option key={ele} value={ele}>{ele}</Option>
                                                                            })
                                                                        }
                                                                    </Select>
                                                                    :(
                                                                        
                                                                        item.CINPUT_TYPE == 5
                                                                        ? <Select 
                                                                            getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                            allowClear
                                                                            showSearch
                                                                            style={{width: '80%'}} 
                                                                            onChange={(e) => this.ChangeSelectAdd(e,item)} 
                                                                            onSearch={(e) => this.ChangeSearchAdd(e,item)}
                                                                            onBlur={() => this.ChangeBlurAdd(item)}
                                                                            value={item.CINPUT_VALUE}
                                                                        >
                                                                            {
                                                                                
                                                                                item.selectList.length > 0 && item.selectList.map(ele => {
                                                                                    return  <Option key={ele} value={ele}>{ele}</Option>
                                                                                })
                                                                            }
                                                                        </Select>  
                                                                        :(item.CINPUT_TYPE == 2
                                                                        ? 
                                                                            (<DatePicker  style={{width: '70%'}} allowClear={false} value={item.CINPUT_VALUE?moment(item.CINPUT_VALUE):''} format={'YYYY/MM/DD'} onChange={(e) => this.ChangeDate(e,item)} />)
                                                                         :<Select 
                                                                            getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                            mode='multiple' 
                                                                            allowClear
                                                                            showSearch
                                                                            style={{width: '80%'}} 
                                                                            onChange={(e) => this.ChangeSelectAdd1(e,item)} 
                                                                            onSearch={(e) => this.ChangeSearchAdd1(e,item)}
                                                                            onBlur={() => this.ChangeBlurAdd1(item)}
                                                                            value={(item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') ?(item.CINPUT_VALUE.split(';').filter(value=>value != null || value != '')):undefined}
                                                                        >
                                                                            {
                                                                                
                                                                                item.selectList?.length > 0 && item.selectList.map(ele => {
                                                                                    return  <Option key={ele} value={ele}>{ele}</Option>
                                                                                })
                                                                            }
                                                                        </Select>)
                                                                           
                                                                    )
                                                                )
                                                            )
                                                        )
                                                    )
                                                }
                                                <span>{item.CUNIT}</span>
                                            </div>
                                            <div style={{width: '100%',height: 30}}>
                                                <span >备注：&nbsp;&nbsp;</span>
                                                <Input 
                                                    value={item.CREMARK}
                                                    style={{width: '80%'}}
                                                    onChange={(e) => this.ChangeRecord(e,item)}
                                                />
                                            </div>
                                           
                                        </div>
                                    </Card.Body>
                                </Card>
                            )
                        })
                    }
                </div>
                <div style={{ position: "fixed", bottom: "60px", width: "100%",height:'50px' }}>
                    <Pagination
                        defaultCurrent={1}
                        total={Math.ceil(this.state.total / 10)}
                        onChange={this.ChangePage}
                        pageSize={this.state.length}
                        current={this.state.current}
                        locale={{
                            prevText: (<span className="arrow-align" ><Icon type="left" />上一页</span>),
                            nextText: (<span className="arrow-align" >下一页<Icon type="right" /></span>),
                        }}
                    />
                </div>
                <div style={{ position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
                    <Button type='primary' disabled={this.state.flag} style={{height:'50px'}} block onClick={this.confirm}>提交数据</Button>
                </div>
                <Modal
                    title={<span style={{color: 'red'}}>录入值异常</span>}
                    visible={this.state.open}
                    onOk={this.Normal}
                    onCancel={() => this.onCancel1()}
                >
                    {
                        this.state.abnormal.length > 0 && 
                        this.state.abnormal.map(item => {
                            return (
                                <Card key={item.CID}>
                                    <Card.Header 
                                        style={{ backgroundColor: '#F5F5F5',color: '#fff' }}
                                        title={item.TempName}
                                    />
                                    <Card.Body>
                                        <div style={{width: '100%'}}>
                                           <div style={{width: '100%',height: 50}}>
                                                <span>模板：</span>
                                                <span>{`${item.CTEMP_NAME}`}</span>
                                            </div>
                                            {
                                                item.CIS_SHOW_STANDARD 
                                                ? <div>
                                                    {/* <div style={{width: '100%',height: 30}}>
                                                        <div style={{width: '50%',float: 'left'}}>
                                                            <span>下限值：</span>
                                                            <span>{item.CSTANDARD_MIN_VALUE}</span>
                                                        </div>
                                                        <div style={{width: '50%',float: 'left'}}>
                                                            <span>上限值：</span>
                                                            <span>{item.CSTANDARD_MAX_VALUE}</span>
                                                        </div>
                                                    </div> */}
                                                    <div style={{width: '100%',height: 30}}>
                                                        <span>标准值：</span>
                                                        <span style={{color:'#669999'}}>{item.CSTANDARD_VALUE}</span>
                                                    </div>
                                                </div>
                                                :''
                                            }
                                            <div style={{width: '100%',height: 70,paddingTop: 10,color:'blue'}}>
                                                <span style={{width: '20%'}}>
                                                    录入值:
                                                </span>
                                               
                                                {
                                                    item.CINPUT_TYPE == 1
                                                    ? <span style={{width: '80%'}}>
                                                        {
                                                            item.CIS_MUST=='Y' ? <span style={{color:'red',}}>*</span>:''
                                                        }
                                                      
                                                            <Tooltip
                                                                visible={item.visible1}
                                                                color={
                                                                    item.CIS_CHECK_RESULT=='Y'
                                                                    ?(item.CRESULT == 0?'#FF0000':'green')
                                                                    :'green'
                                                                }       
                                                                autoAdjustOverflow 
                                                                title={<span>
                                                                    {item.CIS_CHECK_RESULT=='Y' 
                                                                    ?
                                                                        (`范围值：${item.CSTANDARD_MIN_VALUE}~${item.CSTANDARD_MAX_VALUE}`+    (item.CRESULT == 0
                                                                        ?(item.content == 1 ?`【${item.CREGULAR_TIPS},录入值不在范围内】`: '【录入值不在范围内】' )
                                                                        :(item.content == 1?`【${item.CREGULAR_TIPS}】`:'')))
                                                                    :'录入值不做结果校验'
                                                                    }
                                                                    </span>
                                                                }
                                                                getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                            >
                                                            <Input  
                                                                alue={item.CINPUT_VALUE}
                                                                style={{width: '70%',color:item.CRESULT == 0?'#FF0000':'green'}}
                                                                onBlur={(e) =>this.onBlur1(e,item)}
                                                                onChange={(e) => this.ChangeInput1(e,item)}
                                                            />
                                                            </Tooltip>
                                                    </span>
                                                    :  (
                                                        item.CINPUT_TYPE == 0
                                                        ? <span style={{width: '80%'}}>
                                                            {
                                                                item.CIS_MUST=='Y' ? <span style={{color:'red',}}>*</span>:''
                                                            }
                                                            
                                                                <Tooltip
                                                                    visible={item.visible1}
                                                                    color={
                                                                        item.CIS_CHECK_RESULT=='Y'
                                                                        ?(item.CRESULT == 0?'#FF0000':'green')
                                                                        :'green'
                                                                    }       
                                                                    autoAdjustOverflow 
                                                                    title={<span>
                                                                        {`范围值：${item.CSTANDARD_MIN_VALUE}~${item.CSTANDARD_MAX_VALUE}`+    (item.CRESULT == 0
                                                                        ?(item.content == 1 ?`【${item.CREGULAR_TIPS},录入值不在范围内】`: '【录入值不在范围内】' )
                                                                        :(item.content == 1?`【${item.CREGULAR_TIPS}】`:''))
                                                                        }
                                                                        </span>
                                                                    }
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                >
                                                                <Input 
                                                                    value={item.CINPUT_VALUE}
                                                                    style={{width: '70%',color:item.CRESULT == 0?'#FF0000':'green'}}
                                                                    onBlur={(e) =>this.onBlur3(e,item)}
                                                                    onChange={(e) => this.ChangeInput3(e,item)}
                                                                />
                                                                </Tooltip>
                                                        </span>
                                                        : (
                                                            item.CINPUT_TYPE == 8
                                                            ? <Radio.Group buttonStyle='soild' onChange={(e) => this.ChangeCheckbox(e,item)} value={item.CINPUT_VALUE}>
                                                                {
                                                                    item.selectList.length > 0 && item.selectList.map(ele => {
                                                                        return  <Radio.Button style={{marginLeft: 20}} key={ele} value={ele}>{ele}</Radio.Button>
                                                                    })
                                                                }
                                                            </Radio.Group>
                                                            : (
                                                                item.CINPUT_TYPE == 4
                                                                ? <Select 
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode} 
                                                                    style={{width: '70%'}} onChange={(e) => this.ChangeSelect(e,item)} 
                                                                    value={item.CINPUT_VALUE}
                                                                >
                                                                    {
                                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                                        })
                                                                    }
                                                                </Select>
                                                                : (
                                                                    item.selectList.length > 0 && item.CINPUT_TYPE == 6
                                                                    ? <Select 
                                                                        getPopupContainer={(triggerNode) => triggerNode.parentNode} 
                                                                        showSearch={false}
                                                                        mode='multiple' 
                                                                        style={{width: '70%'}} 
                                                                        onChange={(e) => this.ChangeMulty(e,item)} 
                                                                        value={(item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') ?item.CINPUT_VALUE.split(';'):undefined}
                                                                    >
                                                                        {
                                                                            item.selectList.length > 0 && item.selectList.map(ele => {
                                                                                return  <Option key={ele} value={ele}>{ele}</Option>
                                                                            })
                                                                        }
                                                                    </Select>
                                                                    :(
                                                                        item.CINPUT_TYPE == 5
                                                                        ? <Select 
                                                                            getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                            allowClear
                                                                            showSearch
                                                                            style={{width: '70%'}} 
                                                                            onChange={(e) => this.ChangeSelectAdd(e,item)} 
                                                                            onSearch={(e) => this.ChangeSearchAdd(e,item)}
                                                                            onBlur={() => this.ChangeBlurAdd(item)}
                                                                            value={item.CINPUT_VALUE}
                                                                        >
                                                                            {
                                                                                item.selectList.length > 0 && item.selectList.map(ele => {
                                                                                    return  <Option key={ele} value={ele}>{ele}</Option>
                                                                                })
                                                                            }
                                                                        </Select>  
                                                                        :(
                                                                        item.CINPUT_TYPE == 2
                                                                        ? 
                                                                            <DatePicker  style={{width: '70%'}} allowClear={false} value={moment(item.CINPUT_VALUE)} format={'YYYY/MM/DD'} onChange={(e) => this.ChangeDate(e,item)} />
                                                                        : <Select 
                                                                            getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                            mode='multiple' 
                                                                            allowClear
                                                                            showSearch
                                                                            style={{width: '70%'}} 
                                                                            onChange={(e) => this.ChangeSelectAdd1(e,item)} 
                                                                            onSearch={(e) => this.ChangeSearchAdd1(e,item)}
                                                                            onBlur={() => this.ChangeBlurAdd1(item)}
                                                                            value={(item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') ?(item.CINPUT_VALUE.split(';').filter(value=>value != null || value != '')):undefined}
                                                                        >
                                                                            {
                                                                                item.selectList.length > 0 && item.selectList.map(ele => {
                                                                                    return  <Option key={ele} value={ele}>{ele}</Option>
                                                                                })
                                                                            }
                                                                        </Select> 
                                                                        ) 
                                                                    )
                                                                )
                                                            )
                                                        )
                                                    )
                                                }
                                                <span>{item.CUNIT}</span>
                                            </div>
                                            <div style={{width: '100%',height: 30}}>
                                                <span>备注：&nbsp;&nbsp;</span>
                                                <span>
                                                    <Input 
                                                        value={item.CREMARK}
                                                        style={{width: '70%'}}
                                                        onChange={(e) => this.ChangeRecord(e,item)}
                                                    />
                                                </span>
                                               
                                            </div>
                                           
                                        </div>
                                    </Card.Body>
                                </Card>
                            )
                        })
                    }
                </Modal>
                <Modal
                    title={<span style={{color: 'red'}}>必填未填</span>}
                    visible={this.state.open1}
                    style={{
                        top: 10,
                    }}
                    bodyStyle={{height: '400px', overflowY: 'auto'}}
                    onOk={this.Mustno}
                    onCancel={() => this.onCancel2()}
                >
                    {
                        this.state.mustnodata?.length > 0 && 
                        this.state.mustnodata.map(item => {
                            return (
                                <Card key={item.CID}>
                                    <Card.Header 
                                        style={{ backgroundColor: '#F5F5F5',color: '#fff' }}
                                        title={item.TempName}
                                    />
                                    <Card.Body>
                                        <div style={{width: '100%'}}>
                                            
                                           
                                           <div style={{width: '100%',height: 50}}>
                                                <span>模板：</span>
                                                <span>{`${item.CTEMP_NAME}`}</span>
                                            </div>
                                            {
                                                item.CIS_SHOW_STANDARD 
                                                ? <div>
                                                    {/* <div style={{width: '100%',height: 30}}>
                                                        <div style={{width: '50%',float: 'left'}}>
                                                            <span>下限值：</span>
                                                            <span>{item.CSTANDARD_MIN_VALUE}</span>
                                                        </div>
                                                        <div style={{width: '50%',float: 'left'}}>
                                                            <span>上限值：</span>
                                                            <span>{item.CSTANDARD_MAX_VALUE}</span>
                                                        </div>
                                                    </div> */}
                                                    <div style={{width: '100%',height: 30}}>
                                                        <span>标准值：</span>
                                                        <span style={{color:'#669999'}}>{item.CSTANDARD_VALUE}</span>
                                                    </div>
                                                </div>
                                                :''
                                            }
                                            {/* <div style={{width: '100%',height: 30}}>
                                                <span>频次：</span>
                                                <span>{item.CFREQ}</span>
                                            </div> */}
                                            <div style={{width: '100%',height: 70,paddingTop: 10,color:'blue'}}>
                                                <span style={{width: '20%'}}>
                                                    录入值:
                                                </span>
                                            
                                                {
                                                    item.CINPUT_TYPE == 1
                                                    ? <span style={{width: '80%'}}>
                                                        {
                                                            item.CIS_MUST=='Y' ? <span style={{color:'red',}}>*</span>:''
                                                        }
                                                       
                                                            <Tooltip
                                                                visible={item.visible2}
                                                                color={
                                                                    item.CIS_CHECK_RESULT=='Y'
                                                                    ?(item.CRESULT == 0?'#FF0000':'green')
                                                                    :'green'
                                                                }       
                                                                autoAdjustOverflow 
                                                                title={<span>
                                                                    {item.CIS_CHECK_RESULT=='Y' 
                                                                    ?
                                                                        (`范围值：${item.CSTANDARD_MIN_VALUE}~${item.CSTANDARD_MAX_VALUE}`+    (item.CRESULT == 0
                                                                        ?(item.content == 1 ?`【${item.CREGULAR_TIPS},录入值不在范围内】`: '【录入值不在范围内】' )
                                                                        :(item.content == 1?`【${item.CREGULAR_TIPS}】`:'')))
                                                                    :'录入值不做结果校验'
                                                                    }
                                                                    </span>
                                                                }
                                                                getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                            >
                                                            <Input 
                                                                value={item.CINPUT_VALUE}
                                                                style={{width: '70%',color:item.CRESULT == 0?'#FF0000':'green'}}
                                                                onBlur={(e) =>this.onBlur2(e,item)}
                                                                onChange={(e) => this.ChangeInput2(e,item)}
                                                            />
                                                            </Tooltip>
                                                    </span>
                                                    :  (
                                                        item.CINPUT_TYPE == 0
                                                        ? <span style={{width: '80%'}}>
                                                            {
                                                                item.CIS_MUST=='Y' ? <span style={{color:'red',}}>*</span>:''
                                                            }
                                                                <Tooltip
                                                                    visible={item.visible2}
                                                                    color={
                                                                        item.CIS_CHECK_RESULT=='Y'
                                                                        ?(item.CRESULT == 0?'#FF0000':'green')
                                                                        :'green'
                                                                    }       
                                                                    autoAdjustOverflow 
                                                                    title={<span>
                                                                        {`范围值：${item.CSTANDARD_MIN_VALUE}~${item.CSTANDARD_MAX_VALUE}`+    (item.CRESULT == 0
                                                                        ?(item.content == 1 ?`【${item.CREGULAR_TIPS},录入值不在范围内】`: '【录入值不在范围内】' )
                                                                        :(item.content == 1?`【${item.CREGULAR_TIPS}】`:''))
                                                                        }
                                                                        </span>
                                                                    }
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                >
                                                                <Input 
                                                                    value={item.CINPUT_VALUE}
                                                                    style={{width: '70%',color:item.CRESULT == 0?'#FF0000':'green'}}
                                                                    onBlur={(e) =>this.onBlur3(e,item)}
                                                                    onChange={(e) => this.ChangeInput3(e,item)}
                                                                />
                                                                </Tooltip>
                                                        </span>
                                                        : (
                                                            item.CINPUT_TYPE == 8
                                                            ? <Radio.Group buttonStyle='soild' size='large' onChange={(e) => this.ChangeCheckbox(e,item)} value={item.CINPUT_VALUE}>
                                                                {
                                                                    item.selectList.length > 0 && item.selectList.map(ele => {
                                                                        return  <Radio.Button style={{marginLeft: 20}} key={ele} value={ele}>{ele}</Radio.Button>
                                                                    })
                                                                }
                                                            </Radio.Group>
                                                            : (
                                                                item.CINPUT_TYPE == 4
                                                                ? <Select 
                                                                    getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                    style={{width: '70%'}} onChange={(e) => this.ChangeSelect(e,item)} 
                                                                    value={item.CINPUT_VALUE}
                                                                >
                                                                    {
                                                                        item.selectList.length > 0 && item.selectList.map(ele => {
                                                                            return  <Option key={ele} value={ele}>{ele}</Option>
                                                                        })
                                                                    }
                                                                </Select>
                                                                : (
                                                                    item.CINPUT_TYPE == 6
                                                                    ? <Select 
                                                                        getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                        showSearch={false}
                                                                        mode='multiple' 
                                                                        style={{width: '70%'}} 
                                                                        onChange={(e) => this.ChangeMulty(e,item)} 
                                                                        value={(item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') ?item.CINPUT_VALUE.split(';'):undefined}
                                                                    >
                                                                        {
                                                                            item.selectList.length > 0 && item.selectList.map(ele => {
                                                                                return  <Option key={ele} value={ele}>{ele}</Option>
                                                                            })
                                                                        }
                                                                    </Select>
                                                                    :(
                                                                        item.CINPUT_TYPE == 5
                                                                        ? <Select 
                                                                            getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                            allowClear
                                                                            showSearch
                                                                            style={{width: '70%'}} 
                                                                            onChange={(e) => this.ChangeSelectAdd(e,item)} 
                                                                            onSearch={(e) => this.ChangeSearchAdd(e,item)}
                                                                            onBlur={() => this.ChangeBlurAdd(item)}
                                                                            value={item.CINPUT_VALUE}
                                                                        >
                                                                            {
                                                                                item.selectList.length > 0 && item.selectList.map(ele => {
                                                                                    return  <Option key={ele} value={ele}>{ele}</Option>
                                                                                })
                                                                            }
                                                                        </Select>  
                                                                        : (
                                                                        item.CINPUT_TYPE == 2
                                                                        ? 
                                                                            <DatePicker  style={{width: '70%'}} allowClear={false} value={moment(item.CINPUT_VALUE)} format={'YYYY/MM/DD'} onChange={(e) => this.ChangeDate(e,item)} />
                                                                        :
                                                                        <Select 
                                                                            getPopupContainer={(triggerNode) => triggerNode.parentNode}
                                                                            mode='multiple' 
                                                                            allowClear
                                                                            showSearch
                                                                            style={{width: '70%'}} 
                                                                            onChange={(e) => this.ChangeSelectAdd1(e,item)} 
                                                                            onSearch={(e) => this.ChangeSearchAdd1(e,item)}
                                                                            onBlur={() => this.ChangeBlurAdd1(item)}
                                                                            value={(item.CINPUT_VALUE != null && item.CINPUT_VALUE != '') ?(item.CINPUT_VALUE.split(';').filter(value=>value != null || value != '')):undefined}
                                                                        >
                                                                            {
                                                                                item.selectList?.length > 0 && item.selectList.map(ele => {
                                                                                    return  <Option key={ele} value={ele}>{ele}</Option>
                                                                                })
                                                                            }
                                                                        </Select> 
                                                                        ) 
                                                                    )
                                                                )
                                                            )
                                                        )
                                                    )
                                                }
                                                <span>{item.CUNIT}</span>
                                            </div>
                                            <div style={{width: '100%',height: 20}}>
                                                <span>备注：&nbsp;&nbsp;</span>
                                                <span>
                                                    <Input 
                                                        value={item.CREMARK}
                                                        style={{width: '70%'}}
                                                        onChange={(e) => this.ChangeRecord(e,item)}
                                                    />
                                                </span>
                                            </div>
                                          
                                           
                                        </div>
                                    </Card.Body>
                                </Card>
                            )
                        })
                    }
                </Modal>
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


const EquipChecksCom = createForm()(EquipChecks);

export default connect( (arg) => {
    return { ...arg };
})(EquipChecksCom);