import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { SearchOutlined } from '@ant-design/icons';
import { Button,Input, message,DatePicker,Table,Image,Select,Tabs,Card } from 'antd';
import * as PhyInputdata from '../../../services/PhyInput';

import Inherit from '../Inherit';
import * as echarts from 'echarts';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(30,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
const { TabPane } = Tabs
class ProcessPassRete extends Inherit {

    constructor(props) {
        super(props)
        this.state = {
            myChart: null,      
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            process: '', //工序
            processOption:[], //工序下拉
            processList:[],//
            testItems:'',//     
            data:[],
            columns:[
                {
                title: '序号',
                dataIndex: 'NUM',
                key:'NUM',
                width:'100',
                align:'left'},

                {
                title: '工序',
                dataIndex: 'CPROCESS_NAME',
                key:'CPROCESS_NAME',
                width:'100',
                align:'left'},

                {
                title: '检验次数',
                dataIndex: 'CSUM_QTY',
                key:'CSUM_QTY',
                width:'100',
                align:'left'},

                {
                title: '合格次数',
                dataIndex: 'CQTY2',
                key:'CQTY2',
                width:'100',
                align:'left'},

                {
                title: '不良次数',
                dataIndex: 'CQTY1',
                key:'CQTY1',
                width:'100',
                align:'left'},
                
                {
                title: '不合格率(%)',
                dataIndex: 'CRATE',
                key:'CRATE',
                width:'100',
                align:'left'},

                {
                title: '合格率(%)',
                dataIndex: 'CSTANDART_RATE',
                key:'CSTANDART_RATE',
                width:'100',
                align:'left'},
            ] ,  
            cardsinfo:[],
            keyVaule:''
        }
    }

    //DOM加载完成s
    componentDidMount() {
        window.addEventListener('resize', () => {
            console.log('resize')
            let {myChart} = this.state
            myChart && myChart.resize()
        })

        

        this.initUser(this)  
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetProcessList(this.state.process,100) 
            this.GetData()
        };
        // this.GetProcessList(this.state.process,100)   //工序
        this.setState({startTime:moment().subtract(1, 'weeks').startOf('week').add(6, 'days').format('YYYY-MM-DD 08:00:00'),endTime:moment().startOf('week').add(6, 'days').format('YYYY-MM-DD 08:00:00')},()=>{
            ReciveIp = (ip) => {
                global.constants.serverip = ip;
                this.GetProcessList(this.state.process,100) 
                this.GetData()
            };
        })
        
    }

    // 获取工序
    GetProcessList = (val,num) =>{
        PhyInputdata.GetSubmissionProcess(val,num).then(res=>{
            if(res.Success){
                this.setState({processOption:res.data})           
            }
        })
    }

    handleSearch=(e)=>{
      this.GetProcessList(e,20)
    }
    // 工序
    ChangeSelect=(e)=>{
      if(e == null || e == undefined){
        e = ''
      }
      this.setState({process:e},()=>{
        this.GetData()
      })
    }

    ChangeSelect1=(e)=>{
        if(e == null || e == undefined){
          e = ''
        }
        this.setState({analysis:e},()=>{
          this.GetData()
        })
      }

    //获取记录
    GetData = () => {
        PhyInputdata.GetProcessInspection(
            this.state.process == '' ? '0' : this.state.process,
            moment(this.state.startTime).format('YYYY-MM-DD'),
            moment(this.state.endTime).format('YYYY-MM-DD'),                    
        ).then((res)=>{
            if(res.Success){
              
                // let head = [
                //     {
                //     title: '序号',
                //     dataIndex: 'NUM',
                //     key:'NUM',
                //     width:'10%',
                //     align:'left'},

                //     {
                //     title: '工序',
                //     dataIndex: 'CPROCESS_NAME',
                //     key:'CPROCESS_NAME',
                //     width:'15%',
                //     align:'left'},

                //     {
                //     title: '检验次数',
                //     dataIndex: 'CSUM_QTY',
                //     key:'CSUM_QTY',
                //     width:'15%',
                //     align:'left'},

                //     {
                //     title: '合格次数',
                //     dataIndex: 'CQTY2',
                //     key:'CQTY2',
                //     width:'15%',
                //     align:'left'},

                //     {
                //     title: '不良次数',
                //     dataIndex: 'CQTY1',
                //     key:'CQTY1',
                //     width:'15%',
                //     align:'left'},
                    
                //     {
                //     title: '不合格率(%)',
                //     dataIndex: 'CRATE',
                //     key:'CRATE',
                //     width:'15%',
                //     align:'left'},

                //     {
                //     title: '合格率(%)',
                //     dataIndex: 'CSTANDART_RATE',
                //     key:'CSTANDART_RATE',
                //     width:'15%',
                //     align:'left'},
                // ]    
                
                let datas = []
                let n = 1
                res.data.forEach(item=>{
                    datas.push({
                        NUM : n++,
                        CPROCESS_NAME : item.CPROCESS_NAME,
                        CSUM_QTY : item.CSUM_QTY,
                        CQTY2 : item.CQTY2,
                        CQTY1 : item.CQTY1,
                        CRATE : item.CRATE,
                        CSTANDART_RATE : item.CSTANDART_RATE,
                    })
                })
                let countsum = 0
                let count_cqty2 = 0
                let count_cqty1 = 0
                res.data.forEach(item=>{
                    countsum += item.CSUM_QTY,
                    count_cqty2 += item.CQTY2,
                    count_cqty1 += item.CQTY1
                })

                datas.push({
                    NUM : "统计",
                    CPROCESS_NAME : "",
                    CSUM_QTY : countsum,
                    CQTY2 : count_cqty2,
                    CQTY1 : count_cqty1,
                    CRATE : isNaN((count_cqty1/countsum*100).toFixed(2)*100/100)? 0 :(count_cqty1/countsum*100).toFixed(2)*100/100,
                    CSTANDART_RATE : isNaN((count_cqty2/countsum*100).toFixed(2)*100/100)? 0 :(count_cqty2/countsum*100).toFixed(2)*100/100
                })

                this.setState({data:datas})
           
          
                const chart = document.getElementById('single');
                if (chart) {
                    const mchart = echarts.init(chart,null,{width:'auto',height:'auto'});
                    
                    let  option = {
                        title: {
                            text:'检验合格率',
                            left:'center'
                        },

                        tooltip: {
                            trigger: 'axis',
                            show:true
                        },
                        legend: {
                            data: ['合格率'],
                            orient:'vertical',
                            y:'left',
                            x:'right'
                        },
                        grid: {
                            left: '3%',
                            right: '15%',
                            bottom: '3%',
                            containLabel: true
                        },
                                            
                        xAxis: {
                            type: 'category',
                            boundaryGap: false,
                            data:  res.data.map(row =>{
                                return row.CINSPECT_TIME
                            }),
                          
                        },
                       
                        yAxis: {
                               
                            type: 'value',
                            scale: true,
                            axisLabel: {
                                formatter: "{value}%"
                            },
                            min:0
                        }, 

                            series: [
                               
                                {
                                    name: '合格率',
                                    type: 'line',
                                    yAxisIndex: 0,
                                    data: res.data.map(row =>{
                                        return row.CSTANDART_RATE
                                    }),
                                    tooltip: {
                                        valueFormatter: function (value) {
                                        return value;
                                        }
                                    },
                                },
                               
                        ],

                    };
                    this.setState({myChart: mchart}, () => {
                        let {myChart} = this.state
                        myChart.setOption(option)
                        myChart.on('click',this.pointclick)
                    })                       
                }

                
            } else {
             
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
        this.setState({startTime: moment(value).format('YYYY-MM-DD')},() => {
            this.GetData()
        })
    }
    //确定选择的结束时间
    onOK1 = (value) => {
        this.setState({endTime: moment(value).format('YYYY-MM-DD')},() => {
            this.GetData()
        })
    }
    
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetData()
        })
    }


    // 搜索按钮
    searchBtn = () => {  
        this.GetData()
        this.handleSearch("")
    }

    // 切换子页面
    OnChange1 = (key,e) =>{
        console.log(key,e);
        this.setState({
            keyVaule:key
        })
        
        this.GetData()
        let {myChart} = this.state
        myChart && myChart.resize()
    }


    render() {
        return (
            <div style={{fontSize: 17}}>
                 <div
                    style={{
                    display: "flex",
                    justifyContent: "space-around",
                    alignItems: "center",
                    }}
                >
                    从:
                    <DatePicker
                        placeholder="开始时间"
                        onChange={(value, dateString) =>
                            this.onChange1(value, dateString)
                        }
                    
                        value={moment(this.state.startTime, dateFormat)}
                        onOk={ this.onOK }
                        allowClear={false}
                        format={dateFormat}
                        showTime={{
                            format: 'HH:mm',
                        }}
                    />
                    到:
                    <DatePicker
                        placeholder="结束时间"
                        showTime={{
                            format: 'HH:mm',
                        }}
                        onOk={ this.onOK1 }
                        onChange={(value, dateString) =>
                            this.onChange2(value, dateString)
                        }
                 
                        value={moment(this.state.endTime, dateFormat)}
                        format={dateFormat}
                        allowClear={false}
                    />
                </div>

                <div style={{paddingTop: 10}}>
                    <span>工序：</span>
                    <Select
                        allowClear
                        showSearch
                        placeholder="请选择工序"
                        value={this.state.process}
                        optionFilterProp="children"
                        style={{width: '75%'}}
                        onChange={ e => this.ChangeSelect(e)}
                        onSearch={ e => this.handleSearch("")}
                        onClick={ e => this.handleSearch("")}
                        filterOption={(input, option) =>{                        
                                return option.children.includes(input)
                            }  
                        }                   
                    >
                        {
                            this.state.processOption.length > 0 && this.state.processOption.map((ele,index) => {
                                return  <Option key={ele.CPROCESS_ID} value={ele.CPROCESS_ID}>{ele.CPROCESS_NAME}</Option>
                            }) 
                        }
                    </Select>
                    <Button type="primary"  icon={<SearchOutlined />} onClick={this.searchBtn}/>
                </div>


                <div style={{paddingTop: 20}}>

                <Table
                    columns={this.state.columns}
                    dataSource={this.state.data}
                    pagination={false}
                    bordered
                    scroll={{x:1000}}
                />
                  
                </div>
                           
            </div>
        )
    }
}



const ProcessPassReteCom = createForm()(ProcessPassRete);

export default connect( (arg) => {
    return { ...arg };
})(ProcessPassReteCom);