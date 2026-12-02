import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import {
    Tooltip, Table, Input, Button, Space, Cascader, Popconfirm, message, Form,Switch,
    Select, TreeSelect, Drawer, Row, Col, Tree,Modal as Modal2
} from 'antd';
import { Pagination, Icon, Modal as Modal1,List,Card } from 'antd-mobile';
import * as UserService from '../../../services/Userservices';
import Inherit from '../Inherit';
import { UserOutlined, AudioOutlined } from '@ant-design/icons';
import Search from 'antd/lib/input/Search';

var that
class User extends Inherit {
    constructor(props) {
        super(props)
        that = this
        this.state = {

            visible01: false,  //控制新增弹窗
            condition: '',  //用户搜索框
            current: 1,   //用户分页的当前页
            length: 10,   //用户分页的每页数据条数
            data: [],  //存储所有用户
            total: 0,  //用户总个数
            input01: '',   //新增弹窗 --- 用户账号
            input02: '',   //新增弹窗 --- 用户名称
            input03: '',   //新增弹窗 --- 电子邮箱
            input04: '',   //新增弹窗 --- 手机号
            CGENDER: '',   //新增弹窗 --- 性别
            CUSER_TYPE: '',  //新增弹窗 --- 用户类型
            visible03: false, //控制新增权限弹窗
            dataTrees: [],  //新增弹窗 --- 用户权限树
            ModuleCIDlist: [],//新增 --- 用户权限已选菜单CID


            visible02: false,  //控制修改弹窗
            input1: '',   //修改弹窗 --- 用户账号
            input2: '',   //修改弹窗 --- 用户名称
            input3: '',   //修改弹窗 --- 电子邮箱
            input4: '',   //修改弹窗 --- 手机号
            CGENDER1: '',   //修改弹窗 --- 性别
            CUSER_TYPE1: '',  //修改弹窗 --- 用户类型
            switch: true,  //修改弹窗 --- 用户状态
            visible04: false, //控制修改权限弹窗
            dataTrees1: [],  //修改弹窗 --- 用户权限树
            modulelist1:[],   //修改 --- 用户权限已选菜单信息
            ModuleCIDlist1: [],//修改 --- 用户权限已选菜单CID
            updateobj: {},   //修改 --- 修改的对于用户信息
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
        UserService.GetAllUser(json)
            .then((result) => {
                if(result == undefined) return
                //console.log(result);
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

    //新增 --- 弹窗中下拉框
    onSelectform = (value,value1) => {
        //console.log('性别',value);
        if(value1 == 'CGENDER') {
            this.setState({CGENDER: value})
        } else if(value1 == 'CUSER_TYPE') {
            this.setState({CUSER_TYPE: value})
        }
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
        else if (value1 == 'input03') {
            this.autoFocusInst04.focus()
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
        UserService.GetAllModule1(json).then((result) => {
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
            message.info('请输入用户账号')
        }
        else if (this.state.input02 == '') {
            message.info('请输入用户名称')
        }
        else {
            let moduleslist = []
            if(this.state.ModuleCIDlist.length > 0) {
                this.state.ModuleCIDlist.forEach(item => {
                    moduleslist.push({ModuleCID: item,ModuleRight: 0})
                })
            }
            let json = {
                "CUSER_TYPE": this.state.CUSER_TYPE,
                "CUSER_NAME": this.state.input01,
                "CDISPLAY_NAME": this.state.input02,
                "CGENDER": this.state.CGENDER,
                "CEMAIL": this.state.input03,
                "CMOBILEPHONE": this.state.input04,
                "CSTATE":'A',
                "ModuleList": moduleslist
            }
            UserService.AddUser(json)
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
        this.setState({visible01: false})
    }

    //修改 --- 弹窗打开
    showDrawer1 = (item) => {
        console.log(item);
        this.GetUserModule(item.CID)
        this.setState({
            visible02: true,
            updateobj: item,
           
        },
        () => {
            this.setState({
                input1: item.CUSER_NAME,
                input2: item.CDISPLAY_NAME,
                input3: item.CEMAIL,
                input4: item.CMOBILEPHONE,
                CGENDER1: item.CGENDER,
                CUSER_TYPE1: item.CUSER_TYPE,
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
        else if (value1 == 'input3') {
            this.autoFocusInst4.focus()
        }
        
    }

    //修改 --- 弹窗中下拉框
    onSelectform1 = (value,value1) => {
        console.log('性别',value);
        if(value1 == 'CGENDER') {
            this.setState({CGENDER1: value})
        } else if(value1 == 'CUSER_TYPE') {
            this.setState({CUSER_TYPE1: value})
        }
    }

    //修改 --- 权限配置树状
    GetAllModule1 = () => {
        console.log('配置权限1')
        let json = {
            condition: this.state.condition,
            PageIndex: 1,
            PageSize: 9999
        }
        UserService.GetAllModule1(json).then((result) => {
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
    //获取用户已拥有的菜单
    GetUserModule = (UserID) => {
        UserService.GetUserModule([UserID]).then(res => {
            if(res == undefined) return
            console.log('已有菜单',res);
            let list = []
            res.data[0].UserModule.forEach(item => {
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
            UserInfo: {
                ...this.state.updateobj,
                CUSER_NAME: this.state.input1,
                CDISPLAY_NAME: this.state.input2,
                CEMAIL: this.state.input3,
                CMOBILEPHONE: this.state.input4,
                CGENDER: this.state.CGENDER1,
                CUSER_TYPE: this.state.CUSER_TYPE1,
            },
            ModuleList:Module
        }
        UserService.UpdateUser(obj).then(res=> {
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

    //重置密码
    onConfirm = (item) => {
        UserService.ResetUserPwd([item.CID])
        .then((result) => {
            console.log(result);
            if(result == undefined) return
            message.info(result.data.Content, 3)
        })
    }

    //用户分页 --- 上一页或下一页 
    ChangePage = (e) => {
        this.setState({current: e},() => {
            this.FormateData()
        })
    }

    

    



    render() {
        return (
            <div style={{ height: '100%', width: '100%' }} >
                <div style={{ display: 'flex', justifyContent: "left", alignItems: "left" }}>
                    {/* 新增弹窗 */}
                    <div style={{ marginRight: '10px' }}>
                        <Tooltip title="新增用户" color='#436EEE' >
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
                        <div style={{ color: '#436EEE', fontWeight: 'bold' }} >添加新用户</div>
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
                            <Form.Item label="用户账号"
                                required={true}

                            >
                                <Input placeholder="输入用户账号"
                                    value={this.state.input01}
                                    onChange={(e) => {this.setState({input01:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter(value, 'input01') }}
                                    ref={el => this.autoFocusInst01 = el}
                                >
                                </Input>
                            </Form.Item>
                            <Form.Item label="用户名称" required={true}
                            >
                                <Input placeholder="输入用户名称"
                                    value={this.state.input02}
                                    onChange={(e) => {this.setState({input02:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter(value, 'input02') }}
                                    ref={el => this.autoFocusInst02 = el}
                                >
                                </Input>
                            </Form.Item>

                            <Form.Item label="性别" >
                                <Select defaultValue="男" onChange={(value, value1) => { this.onSelectform(value, 'CGENDER') }}>
                                    <Select.Option value="男">男</Select.Option>
                                    <Select.Option value="女">女</Select.Option>
                                </Select>
                            </Form.Item>

                            <Form.Item label="电子邮箱">
                                <Input placeholder="输入电子邮箱"
                                    value={this.state.input03}
                                    onChange={() => {this.setState({input03:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value, value1) => { this.onPressEnter(value, 'input03') }}
                                    ref={el => this.autoFocusInst03 = el}
                                >
                                </Input>
                            </Form.Item>
                            <Form.Item label="手机号">
                                <Input placeholder="输入手机号"
                                    value={this.state.input04}
                                    onChange={() => {this.setState({input04:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value, value1) => { this.onPressEnter(value, 'input04') }}
                                    ref={el => this.autoFocusInst04 = el}
                                >
                                </Input>
                            </Form.Item>

                            <Form.Item label="用户类型">
                                <Select defaultValue="System" onChange={(value, value1) => { this.onSelectform(value, 'CUSER_TYPE') }}>
                                    <Select.Option value="System">系统账户</Select.Option>
                                    <Select.Option value="Supplier">供应商账户</Select.Option>
                                    <Select.Option value="Customer">客户账户</Select.Option>
                                </Select>
                            </Form.Item>

                            <Form.Item label="用户权限">
                                <Button onClick={e=>this.GetAllModule()} type='primary' style={{background: '#32CD32',}}>配置用户权限</Button>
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
                        <div style={{ color: '#436EEE', fontWeight: 'bold' }} >修改用户信息</div>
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
                            <Form.Item label="用户账号"
                                required={true}

                            >
                                <Input placeholder="输入用户账号"
                                    value={this.state.input1}
                                    onChange={(e) => {this.setState({input1:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter1(value, 'input1') }}
                                    ref={el => this.autoFocusInst1 = el}
                                >
                                </Input>
                            </Form.Item>
                            <Form.Item label="用户名称" required={true}
                            >
                                <Input placeholder="输入用户名称"
                                    value={this.state.input2}
                                    onChange={(e) => {this.setState({input2:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value) => { this.onPressEnter1(value, 'input2') }}
                                    ref={el => this.autoFocusInst2 = el}
                                >
                                </Input>
                            </Form.Item>

                            <Form.Item label="性别" >
                                <Select defaultValue="男" onChange={(value, value1) => { this.onSelectform1(value, 'CGENDER') }}>
                                    <Select.Option value="男">男</Select.Option>
                                    <Select.Option value="女">女</Select.Option>
                                </Select>
                            </Form.Item>

                            <Form.Item label="电子邮箱">
                                <Input placeholder="输入电子邮箱"
                                    value={this.state.input3}
                                    onChange={() => {this.setState({input3:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value, value1) => { this.onPressEnter1(value, 'input3') }}
                                    ref={el => this.autoFocusInst3 = el}
                                >
                                </Input>
                            </Form.Item>
                            <Form.Item label="手机号">
                                <Input placeholder="输入手机号"
                                    value={this.state.input4}
                                    onChange={() => {this.setState({input4:e.target.value})}}
                                    allowClear
                                    onPressEnter={(value, value1) => { this.onPressEnter1(value, 'input4') }}
                                    ref={el => this.autoFocusInst4 = el}
                                >
                                </Input>
                            </Form.Item>

                            <Form.Item label="用户类型">
                                <Select defaultValue="System" onChange={(value, value1) => { this.onSelectform1(value, 'CUSER_TYPE') }}>
                                    <Select.Option value="System">系统账户</Select.Option>
                                    <Select.Option value="Supplier">供应商账户</Select.Option>
                                    <Select.Option value="Customer">客户账户</Select.Option>
                                </Select>
                            </Form.Item>

                            <Form.Item label="用户权限">
                                <Button onClick={e=>this.GetAllModule1()} type='primary' style={{background: '#32CD32',}}>配置用户权限</Button>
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

                {/* 用户列表 */}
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
                                                title="用户信息"
                                                extra={<span onClick={() => { this.showDrawer1(item) }} style={{ color: '#fff' }}>{"修改"}</span>}
                                            />
                                            <Card.Body>
                                                <List>
                                                    <List.Item extra={<span style={{color:'#000'}}>{item.CUSER_NAME}</span>}>用户账号：</List.Item>
                                                    <List.Item extra={<span style={{color:'#000'}}>{item.CDISPLAY_NAME}</span>}>用户名称：</List.Item>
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
                                                    >账号状态：</List.Item>
                                                    <List.Item extra={<span style={{color:'#000'}}>{item.CMOBILEPHONE}</span>}>通讯号码：</List.Item>
                                                    <List.Item 
                                                        extra={<span style={{color:'#000'}}>
                                                        <Button type='primary' onClick={e=>this.onConfirm(item)} style={{background: '#32CD32',}}>密码重置</Button>
                                                        </span>}
                                                    >重置密码：</List.Item>
                                                </List>
                                            </Card.Body>
                                        </Card>
                                    </List.Item>
                                )
                            })
                        }
                    </List>
                </div>
                {/* 用户分页 */}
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
                                <div style={{ color: '#436EEE', fontWeight: 'bold' }} >配置用户权限</div>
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
                                <div style={{ color: '#436EEE', fontWeight: 'bold' }} >配置用户权限</div>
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
            </div>
        )
    }
}
const UserComponent = createForm()(User);
export default connect( (arg) => {
    return { ...arg };
})(UserComponent);
