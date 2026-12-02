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
class MedicinePassRete extends Inherit {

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
            columns:[],  
            cardsinfo:[],
            keyVaule:'',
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
        PhyInputdata.GetProcessList(val,num).then(res=>{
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
        PhyInputdata.GetPassRate(
            this.state.process == '' ? '0' : this.state.process,
            moment(this.state.startTime).format('YYYY-MM-DD'),
            moment(this.state.endTime).format('YYYY-MM-DD'),                    
        ).then((res)=>{
            if(res.Success){
                let processObj = {}
                let processObj1 = {}
                let processObj2 = {}
                let processObj3 = {}
             
                let card_list = []
                res.data.forEach(item=>{
                    card_list.push({
                        'CINSPECT_TIME' : item.CINSPECT_TIME,
                        'CSUM_QTY' : item.CSUM_QTY,
                        'CQTY1' : item.CQTY1,
                        'CRATE' : item.CRATE,
                        'CSTANDART_RATE' : item.CSTANDART_RATE
                    })
                })

                this.setState({cardsinfo:card_list})
              
                let head = [{
                    title: '日期',
                    dataIndex: 'name',
                    key:'name',
                    width:10,
                    align:'left'}]    

                    processObj['name'] = '检验次数'
                    processObj1['name'] = '不良次数'
                    processObj2['name'] = '不合格率'
                    processObj3['name'] = '合格率'
            
                res.data.forEach(item => {

                    processObj[`${item.CINSPECT_TIME}`] = item.CSUM_QTY
                    processObj1[`${item.CINSPECT_TIME}`] = item.CQTY1
                    processObj2[`${item.CINSPECT_TIME}`] = item.CRATE
                    processObj3[`${item.CINSPECT_TIME}`] = item.CSTANDART_RATE
                         
                    head.push({
                        title: item.CINSPECT_TIME,
                        dataIndex: item.CINSPECT_TIME,
                        key:item.CINSPECT_TIME,
                        align:'left', 
                        width:10         
                    })
                })
              
                this.setState({data:[processObj,processObj1,processObj2,processObj3],columns:head})
           
          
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
    
    // // 设置开始日期不能选择的时间
    // disabledStartDate = (current) => {
    //     if (this.state.endTime) {
    //     return (
    //         current > Date.now() || current > new Date(this.state.endTime).getTime()
    //     );
    //     } else {
    //     return current > Date.now();
    //     }
    // };

    // // 设置结束不能选择的时间
    // disabledEndDate = (current) => {
    //     return (
    //     current < new Date(this.state.startTime).getTime() || current > Date.now()
    //     );
    // };
    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetData()
        })
    }


    // 搜索按钮
    searchBtn = () => {  
        this.GetData()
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
                        onChange={e=>this.ChangeSelect(e)}
                        onSearch={ e => this.handleSearch(e)}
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

                <Tabs centered defaultActiveKey={ "1" } onChange={(e)=>this.OnChange1(e)}>
                    <TabPane tab="表格" key="1" forceRender >
                    <div>{this.state.cardsinfo.map((item)=>
                        <Card title={"日期："+item.CINSPECT_TIME} size='small'>
                            <p>
                            检验次数: {item.CSUM_QTY}<br/>
                            不良次数: {item.CQTY1}<br/>
                            不合格率: {item.CRATE}%<br/>
                            合格率: {item.CSTANDART_RATE}%
                            </p>
                        </Card>
                    )}
                    </div>
                    
                    </TabPane>
                    <TabPane tab="图表" key="2" forceRender  > 
                        {
                           this.state.keyVaule == 2 ?  <div id="single" ref={ref => this.chart = ref} style={{width: '95%',height:350,paddingTop:10, margin: 'auto'}}></div>  : ''
                        }
                      
                    </TabPane>
                </Tabs>
                  
                </div>
                           
            </div>
        )
    }
}



const MedicinePassReteCom = createForm()(MedicinePassRete);

export default connect( (arg) => {
    return { ...arg };
})(MedicinePassReteCom);