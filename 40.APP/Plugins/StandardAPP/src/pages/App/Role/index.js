import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import {
    Tooltip, Table, Input, Button, Space, Cascader, Popconfirm, message, Form,Switch,
    Select, TreeSelect, Drawer, Row, Col, Tree,Modal
} from 'antd';
import { Pagination, Icon,List,Card } from 'antd-mobile';
import * as Rolementdata from '../../../services/rolementdata';
import Inherit from '../Inherit';
import { UserOutlined, AudioOutlined } from '@ant-design/icons';
import Search from 'antd/lib/input/Search';

var that
var bool = false
class Role extends Inherit {
    constructor(props) {
        super(props)
        that = this
        this.state = {

            visible01: false,  //控制新增弹窗
            condition: '',  //角色搜索框
            current: 1,   //角色分页的当前页
            length: 10,   //角色分页的每页数据条数
            data: [],  //存储所有角色
            total: 0,  //角色总个数
            input01: '',   //新增弹窗 --- 角色编号
            input02: '',   //新增弹窗 --- 角色名称
            input03: '',   //新增弹窗 --- 角色描述
            visible03: false, //控制新增权限弹窗
            dataTrees: [],  //新增弹窗 --- 角色权限树
            ModuleCIDlist: [],//新增 --- 角色权限已选菜单CID


            visible02: false,  //控制修改弹窗
            input1: '',   //修改弹窗 --- 角色编号
            input2: '',   //修改弹窗 --- 角色名称
            input3: '',   //修改弹窗 --- 角色描述
            switch: true,  //修改弹窗 --- 角色状态
            visible04: false, //控制修改权限弹窗
            dataTrees1: [],  //修改弹窗 --- 角色权限树
            modulelist1:[],   //修改 --- 角色权限已选菜单信息
            ModuleCIDlist1: [],//修改 --- 角色权限已选菜单CID
            updateobj: {},   //修改 --- 修改的对于角色信息

            visible: false,  //角色成员管理 --- 已拥有成员弹窗控制
            roleID: '',   //角色成员 ---  角色CID
            list: [],    //角色成员   ---  表格数据源
            columns: [   //角色成员  ---   表格列
                {
                    title: <div onClick={() => this.all()} style={{ background: 'hotpink', color: 'white' }}>全部移除</div>,
                    dataIndex: '',
                    key: '',
                    align: 'center',
                    render: (text, record, index) => {
                        return (
                            <div onClick={() => this.remove(record)} style={{ background: 'hotpink', color: 'white' }}>移除</div>
                        )
                    }
                },
                {
                    title: '用户账号',
                    dataIndex: 'CUSER_NAME',
                    key: 'CUSER_NAME',
                    align: 'center',
                },
                {
                    title: '用户名称',
                    dataIndex: 'CDISPLAY_NAME',
                    key: 'CDISPLAY_NAME',
                    align: 'center',
                },
            ],

            visible1: false, //添加用户 ---  控制弹窗
            totaluser: 0,//添加用户 ---  当前页数据总条数
            pageuser: 1,//添加用户 ---  当前页
            lengthuser: 5,//添加用户 ---  每页数据条数
            searchuser: '', //添加用户 --- 搜索用户
            list1: [],  //添加用户  --- 数据源
            selectedRowKeys: [],  //添加用户  --- 存储选择的数据
            columns1:[//添加用户  --- 表格列
                {
                    title: '用户账号',
                    dataIndex: 'CUSER_NAME',
                    key: 'CUSER_NAME',
                    align: 'center',
                },
                {
                    title: '用户名称',
                    dataIndex: 'CDISPLAY_NAME',
                    key: 'CDISPLAY_NAME',
                    align: 'center',
                },
            ],
        }
    }
    //DOM树加载完毕
    componentWillMount() {
        //接收服务中间件IP
        this.ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.FormateData()

        };
        this.initUser(this)
        this.FormateData()
    }

    //加载列表数据
    FormateData = () => {
        let json = {
            condition: this.state.condition,
            PageIndex: this.state.current,
            pageSize:this.state.length
        }
        Rolementdata.GetAllRole(json)
            .then((result) => {
                console.log(result);
                this.setState({
                    data: result.data,
                    total: result.total,
                }, () => {
                })
            })
    }

    //将数据处理成树状数据
    tranListToTreeData(list) {
        // 1. 定义两个中间变量
        const treeList = [], // 最终要产出的树状数据的数组
        map = {}; // 存储映射关系
        list.forEach((item) => {
            item.children = [];
            map[item.CMODULE_CID] = item;
        });
        list.forEach(item => {
            const parent = map[item.CPARENT_MODULE_ID]
            if(parent) {
                parent.children.push(item)
            } else {
                treeList.push(item)
            }
        })

        return treeList
    }


    //新增 --- 弹窗打开
    showDrawer = () => {
        this.setState({visible01: true})
        
    }
    //新增 --- 弹窗中输入框回车
    onPressEnter = (value,value1) => {
        console.log('进入回车')
        console.log(value)
        if (value1 == 'input01') {
            this.autoFocusInst02.focus()
        }
        else if (value1 == 'input02') {
            this.autoFocusInst03.focus()
        }
    }

    //新增 --- 权限配置树状
    GetAllModule = () => {
        console.log('配置权限')
        let json = {
            condition: this.state.condition,
            PageIndex: 1,
            PageSize: 9999
        }
        Rolementdata.GetAllModule(json).then((result) => {
            console.log(result);
            const arr = result.data.filter(item => item.CMODULE_TYPE == 'APP')
          
            console.log(arr);
            arr.forEach(ele => {
                ele.title = ele.CMODULE_NAME
                ele.key = ele.CMODULE_CID
            })
            const treeList = this.tranListToTreeData(arr)
            console.log(treeList);  
            
            this.setState({
                dataTrees: treeList, //新增 --- 权限配置树
                visible03: true,  //新增 --- 权限配置树弹窗打开
            },()=>{
                console.log(treeList);
            })

        }) 
    }

    //新增 --- 选择权限菜单
    onCheck = (moduleCIDarr,v) => {
        console.log(moduleCIDarr,v);
        
        this.setState({ModuleCIDlist: moduleCIDarr })
    }

    //新增 --- 权限配置树弹窗确认
    permisson = () => {
        this.setState({visible03: false})
    }

    //新增 --- 权限配置树弹窗关闭
    onClose2 = () => {
        this.setState({visible03: false})
    }

    //新增 --- 弹窗确认按钮
    Add = () => {
        if (this.state.input01 == '') {
            message.info('请输入角色编号')
        }
        else if (this.state.input02 == '') {
            message.info('请输入角色名称')
        }
        else {
            let moduleslist = []
            if(this.state.ModuleCIDlist.length > 0) {
                this.state.ModuleCIDlist.forEach(item => {
                    moduleslist.push({ModuleCID: item,ModuleRight: 0})
                })
            }
            let json = {
                "CROLE_CODE": this.state.input01,
                "CROLE_NAME": this.state.input02,
                "CROLE_DESC": this.state.input03,
                "CSTATE": 'A',
                "ModuleList": moduleslist
            }
            Rolementdata.AddRole(json)
                .then((result) => {
                    if (result.data.Success == true) {
                        message.info("新增成功", 3)
                        this.onClose()
                    }
                    else {
                        message.info(result.data.msg, 3)
                    }
                    this.FormateData()
                })
        }
    }

    //新增 --- 弹窗关闭
    onClose = () => {
        this.setState({visible01: false,current:1})
    }

    //修改 --- 弹窗打开
    showDrawer1 = (item) => {
        console.log(item);
        this.GetRoleUserModule('Module',item.CID)
        this.setState({
            visible02: true,
            updateobj: item,
           
        },
        () => {
            this.setState({
                input1: item.CROLE_CODE,
                input2: item.CROLE_NAME,
                input3: item.CROLE_DESC,
                switch: item.CSTATE == 'A' ? true: false
            })
        })
    }

    //修改 --- 弹窗中输入框回车
    onPressEnter1 = (value,value1) => {
        console.log('进入回车')
        console.log(value)
        if (value1 == 'input1') {
            this.autoFocusInst2.focus()
        }
        else if (value1 == 'input2') {
            this.autoFocusInst3.focus()
        }
    }

    //修改 --- 角色状态
    changeState = (e) => {
        console.log('状态',e);
    }

    //修改 --- 权限配置树状
    GetAllModule1 = () => {
        console.log('配置权限1')
        let json = {
            condition: this.state.condition,
            PageIndex: 1,
            PageSize: 9999
        }
        Rolementdata.GetAllModule(json).then((result) => {
            console.log(result);
            const arr = result.data.filter(item => item.CMODULE_TYPE == 'APP')
          
            console.log(arr);
            arr.forEach(ele => {
                ele.title = ele.CMODULE_NAME
                ele.key = ele.CMODULE_CID
            })
            const treeList = this.tranListToTreeData(arr)
            console.log(treeList);  
            
            this.setState({
                dataTrees1: treeList,
                visible04: true,
            },()=>{
                console.log('treeList',treeList);
            })

        }) 
    }

    //修改 --- 选择权限菜单
    onCheck1 = (moduleCIDarr,v) => {
        console.log(moduleCIDarr,v);
        
        this.setState({ModuleCIDlist1: moduleCIDarr,modulelist1: v.checkedNodes })
    }

    //修改 --- 权限配置树弹窗确认
    permisson1 = () => {
        this.setState({visible04: false})
    }

    //修改 --- 权限配置树弹窗关闭
    onClose3 = () => {
        this.setState({visible04: false})
    }
    //获取角色已拥有的菜单或成员
    GetRoleUserModule = (Type,RoleID) => {
        let obj = {
            "Type": Type,
            "RoleID": RoleID
        }
        Rolementdata.GetRoleUserModule(obj).then(res => {
            if(res == undefined) return
            console.log('已有菜单',res);
            let list = []
            res.data.forEach(item => {
                list.push(item.CPERMISSION_ID)
            })
            this.setState({ModuleCIDlist1: list})
        })  
    }
    //修改 --- 弹窗确认
    Update = () => {
        let Module = []

        this.state.modulelist1.forEach(item=> {
            Module.push({ModuleCID: item.CMODULE_CID,ModuleRight:item.CPERMISSION_RIGHT ? item.CPERMISSION_RIGHT: 0})
            
        })
        let obj = {
            RoleInfo: {
                ...this.state.updateobj,
                CSTATE: this.state.switch == true?'A':'D',
                CROLE_CODE: this.state.input1,
                CROLE_NAME: this.state.input2,
                CROLE_DESC: this.state.input3
            },
            ModuleList:Module
        }
        Rolementdata.UpdateRole(obj).then(res=> {
            console.log('update',res);
            if(res.data.Success) {
                this.FormateData()
            } 
            this.setState({visible02: false})
            message.info(res.data.Content, 3)
            
        })
        
    }

    //修改 --- 弹窗关闭
    onClose1 = () => {
        this.setState({visible02: false})
    }

 

    //角色分页 --- 上一页或下一页 
    ChangePage = (e) => {
        this.setState({current: e},() => {
            this.FormateData()
        })
    }


    //角色成员管理 --- 已拥有成员弹窗打开并获取已拥有成员
    onConfirm = (item) => {
        this.setState({visible: true,roleID: item.CID},() => {
            let obj = {
                type: 'User',
                RoleID: item.CID
            }
            Rolementdata.GetRoleUserModule(obj).then((result) => {
                if(result == undefined) return
                console.log(result)
                let list = []
                result.data.forEach(item => {
                    list.push({...item,key: item.CID})
                })
                this.setState({
                    list
                })
            })
        })
    }

    //角色成员管理 --- 清楚角色所有成员
    all = () => {
        let objarr = [
            this.state.roleID
        ]
        Rolementdata.ClearRoleUser(objarr).then(res => {
            message.info(res.data.Content, 3)
            let obj = {
                type: 'User',
                RoleID: this.state.roleID
            }
            Rolementdata.GetRoleUserModule(obj).then((result) => {
                if(result == undefined) return
                console.log(result)
                let list1 = []
                if(result.data.length > 0) {
                    result.data.forEach(item => {
                        list1.push({...item,key: item.CID})
                    })
                }
                
                this.setState({
                    list: [...list1]
                })
            })
        })
    }

    //角色成员管理 --- 删除某个成员
    remove = (record) => {
        Rolementdata.DeleteRoleUser([record.CID]).then(res => {
            message.info(res.data.Content, 3)
            let obj = {
                type: 'User',
                RoleID: this.state.roleID
            }
            Rolementdata.GetRoleUserModule(obj).then((result) => {
                if(result == undefined) return
                console.log(result)
                let list1 = []
                if(result.data.length > 0) {
                    result.data.forEach(item => {
                        list1.push({...item,key: item.CID})
                    })
                }
                this.setState({
                    list: [...list1]
                })
            })
        })
    }

    //角色成员管理 --- 已拥有成员弹窗关闭
    onCancel = () => {
        this.setState({visible: false})
    }


    //添加用户 --- 弹窗打开
    addrole = ()  => {
        this.setState({visible1: true},() => {
            this.loddata2()
        })
    }

    //获取点击添加用户按钮时表格渲染的数据
    loddata2 = () => {
        let obj = {"Condition":this.state.searchuser,"PageIndex":this.state.pageuser,"PageSize": this.state.lengthuser}
        Rolementdata.GetAllUser(obj).then((result) => {
            if(result == undefined) return
            console.log(result)
            const arrs = []
            result.data.forEach((item,index) => {
                if( !this.state.list.some(e => e.CUSER_ID == item.CID)){
                    arrs.push({...item,key:item.CID})
                }
                
            })
            this.setState({
                list1: arrs,
                totaluser: result.total
            })
        })
    }

    //添加用户 --- 点击上一页火或下一页
    paging = (e) => {
        this.setState({pageuser: e},() => {
            this.loddata2()
        })
        
    }

    //添加用户 --- checkbox选择变化
    onSelectChange = (keys) => {
        console.log('选择',keys,this.state.selectedRowKeys);
        if(!bool) {
            let selectarr = [...new Set([...this.state.selectedRowKeys,...keys])]
            this.setState({selectedRowKeys: selectarr})
        } else {
            bool = false
        }
        
       
    }

    //添加用户 --- 单选
    onSelect = (record,selected) => {
        console.log('单选',record,selected);
        if(!selected) {
            const index = this.state.selectedRowKeys.findIndex(item => item === record.CID )
            this.setState({
                selectedRowKeys: this.state.selectedRowKeys.splice(index,1)
            })
        }
    }

    //添加用户 --- 全选
    onSelectAll = (selected,selectedRows,changeRows) => {
        console.log('全选',selected,selectedRows,changeRows);
        if(!selected) {
            bool = true
            const unSelectedobj = {}
            for(let item of changeRows){
                unSelectedobj[item.CID] = item.CID
            }
            const selectarr = [...this.state.selectedRowKeys]
            let count = 0
            let len = changeRows.length
            for(let i = 0; i<=selectarr.length;i++) {
                const ele = selectarr[i]
                if(count == len){
                    break
                }
                if(unSelectedobj[ele]){
                    selectarr.splice(i,1)
                    i--
                    count++
                }
            }
            console.log(selectarr);
            this.setState({selectedRowKeys: selectarr})
        }
    }

    //添加用户 --- 弹窗确认
    OK = () => {
        if(this.state.selectedRowKeys.length > 0) {
            let objarr = []
            this.state.selectedRowKeys.forEach(item => {
                objarr.push({CUSER_ID: item,CROLE_ID: this.state.roleID})
            })
            Rolementdata.AddRoleUser(objarr).then(res => {
                if(res == undefined) return
                console.log(res);
                this.setState({visible1:false},() =>{
                    
                })
                let obj = {
                    type: 'User',
                    RoleID: this.state.roleID
                }
                Rolementdata.GetRoleUserModule(obj).then((result) => {
                    if(result == undefined) return
                    console.log(result)
                    let list1 = []
                    if(result.data.length > 0) {
                        result.data.forEach(item => {
                            list1.push({...item,key: item.CID})
                        })
                    }
                    this.setState({
                        list: [...list1]
                    })
                })
                message.info(res.data.Content, 3)
            })
        }
    }

    //添加用户 --- 弹窗关闭
    onCancel1 = () => {
        this.setState({visible1: false,pageuser:1})
    }
    

    



    render() {
        return (
            <div style={{ height: '100%', width: '100%' }} >
                <div style={{ display: 'flex', justifyContent: "left", alignItems: "left" }}>
                    {/* 新增弹窗 */}
                    <div style={{ marginRight: '10px' }}>
                        <Tooltip title="新增角色" color='#436EEE' >
                            <Button style={{marginTop: '10px'}} type='primary' onClick={() => { this.showDrawer() }}>新增</Button>
                        </Tooltip>
                    </div>
                    <Search placeholder="编号或名称"
                        onSearch={(value) => { this.FormateData() }}
                        onChange={(e => {this.setState({condition: e.target.value})})}
                        prefix={<UserOutlined />}
                        allowClear
                        style={{width:'300px',height: '60px',marginTop:'10px'}}
                        enterButton
                    />
                </div>

                <Drawer
                    title={
                        <div style={{ color: '#436EEE', fontWeight: 'bold' }} >添加角色</div>
                    }
                    onClose={() => { this.onClose() }}
                    visible={this.state.visible01}
                    bodyStyle={{ paddingBottom: 80 }}
                    width="80%"
                >
                    <Form
                        labelCol={{ span: 7 }}
                        wrapperCol={{ span: 14 }}
                        layout="horizontal"
                        labelAlign="right"
                        requiredMark="true"
                        size="small"

                    >
                        <div>
                            <Form.Item label="角色编号"
                                required={true}

                            >
                                <Input placeholder="输入角色编号"
                                    value={this.state.input01}
                                    onChange={(e) => {this.setState({input01:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter(value, 'input01') }}
                                    ref={el => this.autoFocusInst01 = el}
                                >
                                </Input>
                            </Form.Item>
                            <Form.Item label="角色名称" required={true}
                            >
                                <Input placeholder="输入角色名称"
                                    value={this.state.input02}
                                    onChange={(e) => {this.setState({input02:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter(value, 'input02') }}
                                    ref={el => this.autoFocusInst02 = el}
                                >
                                </Input>
                            </Form.Item>

                            <Form.Item label="角色描述">
                                <Input placeholder="输入角色描述"
                                    value={this.state.input03}
                                    onChange={(e) => {this.setState({input03:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter(value, 'input03') }}
                                    ref={el => this.autoFocusInst03 = el}
                                >
                                </Input>
                            </Form.Item>

                            {/* <Form.Item label="角色状态">
                                <Switch defaultChecked onChange={this.changeState} />
                            </Form.Item> */}

                            <Form.Item label="角色权限">
                                <Button onClick={e=>this.GetAllModule()} type='primary' style={{background: '#32CD32',}}>配置角色权限</Button>
                            </Form.Item>
                        </div>
                        <div
                            style={{
                                textAlign: 'right'
                            }}
                        >
                            <Button onClick={() => { this.onClose() }} style={{ marginRight: 8 }}>
                                取消
                            </Button>
                            <Button onClick={this.Add} style={{ marginRight: 20 }} type="primary">
                                确认
                            </Button>
                        </div>
                    </Form>
                </Drawer>

                {/* 修改弹窗 */}
                <Drawer
                    title={
                        <div style={{ color: '#436EEE', fontWeight: 'bold' }} >修改角色信息</div>
                    }
                    onClose={() => { this.onClose1() }}
                    visible={this.state.visible02}
                    bodyStyle={{ paddingBottom: 80 }}
                    width="80%"
                >
                    <Form
                        labelCol={{ span: 7 }}
                        wrapperCol={{ span: 14 }}
                        layout="horizontal"
                        labelAlign="right"
                        requiredMark="true"
                        size="small"
                    >
                        <div>
                            <Form.Item label="角色编号"
                                required={true}
                            >
                                <Input placeholder="输入角色编号"
                                    value={this.state.input1}
                                    onChange={(e) => {this.setState({input1:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter1(value, 'input1') }}
                                    ref={el => this.autoFocusInst1 = el}
                                >
                                </Input>
                            </Form.Item>
                            <Form.Item label="角色名称" required={true} >
                                <Input placeholder="输入角色编号"
                                    value={this.state.input2}
                                    onChange={(e) => {this.setState({input2:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter1(value, 'input2') }}
                                    ref={el => this.autoFocusInst2 = el}
                                >
                                </Input>
                            </Form.Item>

                            <Form.Item label="角色描述">
                                <Input placeholder="输入角色编号"
                                    value={this.state.input3}
                                    onChange={(e) => {this.setState({input3:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter1(value, 'input3') }}
                                    ref={el => this.autoFocusInst3 = el}
                                >
                                </Input>
                            </Form.Item>

                            <Form.Item label="角色状态">
                                <Switch 
                                checked={ this.state.switch} 
                                onChange={this.changeState} />
                            </Form.Item>

                            <Form.Item label="角色权限">
                                <Button onClick={e=>this.GetAllModule1()} type='primary' style={{background: '#32CD32',}}>配置角色权限</Button>
                            </Form.Item>

                            
                        </div>
                        <div
                            style={{
                                textAlign: 'right'
                            }}
                        >
                            <Button onClick={() => { this.onClose1() }} style={{ marginRight: 8 }}>
                                取消
                            </Button>
                            <Button onClick={() => { this.Update() }} style={{ marginRight: 20 }} type="primary">
                                确认
                            </Button>
                        </div>
                    </Form>
                </Drawer>

                {/* 角色列表 */}
                <div style={{
                    marginTop: "5px", position: 'absolute', width: '100%',
                    top: '60px', height: 'auto', bottom: '50px', overflowY: 'auto'
                }}
                >
                     <List key='item_list' style={{ width: "100%",height: '320px' }}>
                        {
                            this.state.data.map((item) => {
                                return (
                                    <List.Item key={item.CID}>
                                        <Card>
                                            <Card.Header style={{ backgroundColor: '#1296db' }}
                                                title="角色信息"
                                                extra={<span onClick={() => { this.showDrawer1(item) }} style={{ color: '#fff' }}>{"修改"}</span>}
                                            />
                                            <Card.Body>
                                                <List>
                                                    <List.Item extra={<span style={{color:'#000'}}>{item.CROLE_CODE}</span>}>角色编号：</List.Item>
                                                    <List.Item extra={<span style={{color:'#000'}}>{item.CROLE_NAME}</span>}>角色名称：</List.Item>
                                                    <List.Item extra={<span style={{color:'#000'}}>{item.CROLE_DESCRIPTION}</span>}>角色描述：</List.Item>
                                                    <List.Item 
                                                        extra={<span
                                                            >
                                                                {
                                                                    item.CSTATE == 'A'
                                                                    ?<div>启用</div>
                                                                    :<div>禁用</div>
                                                                }
                                                            </span>
                                                        }
                                                    >角色状态：</List.Item>
                                                    
                                                    <List.Item 
                                                        extra={<span style={{color:'#000'}}>
                                                        <Button type='primary' onClick={e=>this.onConfirm(item)} style={{background: '#32CD32',}}>角色成员管理</Button>
                                                        </span>}
                                                    >角色成员：</List.Item>
                                                </List>
                                            </Card.Body>
                                        </Card>
                                    </List.Item>
                                )
                            })
                        }
                    </List>
                </div>
                {/* 角色分页 */}
                <div className="pagination-container" style={{ position: "fixed", bottom: "0", width: "100%",height:'50px' }}>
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
                {/* 新增权限树 */}
                <div style={{ display: 'flex', justifyContent: "center", alignItems: "center" }}>
                    <div>
                        <Drawer
                            title={
                                <div style={{ color: '#436EEE', fontWeight: 'bold' }} >配置角色权限</div>
                            }
                            onClose={() => { this.onClose2() }}
                            visible={this.state.visible03}
                            bodyStyle={{ paddingBottom: 80 }}
                            width="80%"
                        >

                            <Tree
                                checkable
                                treeData={this.state.dataTrees}
                                onCheck={this.onCheck}
                                checkedKeys={this.state.ModuleCIDlist}
                            />
                            <div
                                style={{
                                    textAlign: 'right',
                                    // alignSelf: 'flex-end'
                                    position: this.state.visible03 == true ?'fixed':'',
                                    bottom: '10px',
                                    right: '10px'
                                }}
                            >
                                <Button onClick={() => { this.onClose2() }} style={{ marginRight: 8 }}>
                                    取消
                                </Button>
                                <Button onClick={() => { this.permisson() }} style={{ marginRight: 20 }} type="primary">
                                    确认
                                </Button>
                            </div>
                        </Drawer>
                    </div>
                </div>
                {/* 修改权限树 */}
                <div style={{ display: 'flex', justifyContent: "center", alignItems: "center" }}>
                    <div>
                        <Drawer
                            title={
                                <div style={{ color: '#436EEE', fontWeight: 'bold' }} >配置角色权限</div>
                            }
                            onClose={() => { this.onClose3() }}
                            visible={this.state.visible04}
                            bodyStyle={{ paddingBottom: 80 }}
                            width="80%"
                        >

                            <Tree
                                checkable
                                treeData={this.state.dataTrees1}
                                onCheck={this.onCheck1}
                                checkedKeys={this.state.ModuleCIDlist1}
                            />
                            <div
                                style={{
                                    textAlign: 'right',
                                    // alignSelf: 'flex-end'
                                    position: this.state.visible04 == true ?'fixed':'',
                                    bottom: '10px',
                                    right: '10px'
                                }}
                            >
                                <Button onClick={() => { this.onClose3() }} style={{ marginRight: 8 }}>
                                    取消
                                </Button>
                                <Button onClick={() => { this.permisson1() }} style={{ marginRight: 20 }} type="primary">
                                    确认
                                </Button>
                            </div>
                        </Drawer>
                    </div>
                </div>
                {/* 角色已拥有的用户 */}
                <div>
                    <Modal
                        title="角色成员"
                        visible={this.state.visible}
                        footer={[]}
                        onCancel={() => this.onCancel()}
                        >
                        <button
                            onClick={() => this.addrole()}
                            style={{ background: '#0074D9', color: 'white', border: 'none', borderRadius: '5px', padding: '5px 10px' }}>
                            添加用户
                        </button>
                        <Table
                            columns={this.state.columns}
                            dataSource={this.state.list}
                            size='small'
                            pagination={false}
                            scroll={{y: 200}}
                            bordered
                        />
                    </Modal>
                    <Modal
                        title="添加用户"
                        visible={this.state.visible1}
                        onOk={this.OK}
                        onCancel={() => this.onCancel1()}
                    >
                        <Table
                            columns={this.state.columns1}
                            dataSource={this.state.list1}
                            size='small'
                            pagination={false}
                            scroll={{y: 200}}
                            bordered
                            rowSelection={{
                                type: 'checkbox',
                                selectedRowKeys: this.state.selectedRowKeys,
                                onChange: (keys)=>this.onSelectChange(keys),
                                onSelect: (record,selected)=>this.onSelect(record,selected),
                                onSelectAll: (e,v,n)=>this.onSelectAll(e,v,n)
                            }}
                        />
                        <Pagination
                            onChange={(e) => this.paging(e)}
                            total={Math.ceil(this.state.totaluser / 5)}
                            current={this.state.pageuser}
                            locale={{
                                prevText: (<span className="arrow-align"><Icon type="left" />上一页</span>),
                                nextText: (<span className="arrow-align">下一页<Icon type="right" /></span>),
                            }}
                        />
                    </Modal>
                    
                </div>
            </div>
        )
    }
}
const RoleComponent = createForm()(Role);
export default connect( (arg) => {
    return { ...arg };
})(RoleComponent);
