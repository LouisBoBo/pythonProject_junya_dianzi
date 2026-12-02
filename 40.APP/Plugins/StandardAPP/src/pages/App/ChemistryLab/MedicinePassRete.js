import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { SearchOutlined } from '@ant-design/icons';
import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import * as Liquid from '../../../services/liquid';

import Inherit from '../Inherit';
import * as echarts from 'echarts';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(30,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
class MedicinePassRete extends Inherit {

    constructor(props) {
        super(props)
        this.state = {
            myChart: null,      
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            analysis:'1',  //
            medicine: '', //药水缸
            medicineOption:[], //药水缸下拉
            medicineList:[],//
            testItems:'',//     
            data:[],
            columns:[],  
                        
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
            this.GetMtLikeData(this.state.medicine,100)   //药水缸
        };
        // this.GetMtLikeData(this.state.medicine,100)   //药水缸
        this.setState({startTime:moment().subtract(1, 'weeks').startOf('week').add(6, 'days').format('YYYY-MM-DD 08:00:00'),endTime:moment().startOf('week').add(6, 'days').format('YYYY-MM-DD 08:00:00')},()=>{
            ReciveIp = (ip) => {
                global.constants.serverip = ip;
                this.GetData()
            };
            // this.GetData()
        })
    }

    // 获取药水缸
    GetMtLikeData = (val,num) =>{
        Liquid.GetMtLikeData(val,num).then(res=>{
            if(res.Success){
                this.setState({medicineOption:res.data})           
            }
        })
    }

    handleSearch=(e)=>{
      this.GetMtLikeData(e,20)
    }
    // 药水缸
    ChangeSelect=(e)=>{
      if(e == null || e == undefined){
        e = ''
      }
      this.setState({medicine:e},()=>{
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
        Liquid.GetPassRate(
            this.state.medicine == '' ? '0' : this.state.medicine,
            this.state.analysis,        
            moment(this.state.startTime).format('YYYY-MM-DD'),
            moment(this.state.endTime).format('YYYY-MM-DD'),                    
        ).then((res)=>{
            if(res.Success && res.data.length > 0){
                this.setState({medicineName:res.data[0].Cmedicine_NAME})
                let medicineObj = {}
                let medicineObj1 = {}
                let medicineObj2 = {}
                let medicineObj3 = {}
              
                let head = [{
                    title: '日期',
                    dataIndex: 'name',
                    key:'name',
                    width:100,
                    align:'left'}]             
                    medicineObj['name'] = '分析次数'
                    medicineObj1['name'] = '不良次数'
                    medicineObj2['name'] = '目标'
                    medicineObj3['name'] = '不合格率'
            
                res.data.forEach(item => {

                    medicineObj[`${item.CASSAY_TIME}`] = item.CSUM_QTY
                    medicineObj1[`${item.CASSAY_TIME}`] = item.CQTY1
                    medicineObj2[`${item.CASSAY_TIME}`] = item.CTARGET
                    medicineObj3[`${item.CASSAY_TIME}`] = item.CRATE
                         
                    head.push({
                        title: item.CASSAY_TIME,
                        dataIndex: item.CASSAY_TIME,
                        key:item.CASSAY_TIME,
                        align:'left', 
                        width:100         
                    })
                })
              
                this.setState({data:[medicineObj,medicineObj1,medicineObj2,medicineObj3],columns:head})
           
          
                const chart = document.getElementById('single');
                if (chart) {
                    const mchart = echarts.init(chart);
                    let  option = {
                        title: {
                            text:'药水分析合格率',
                            left:'center'
                        },

                        tooltip: {
                            trigger: 'axis',
                            show:true
                        },
                        legend: {
                            data: ['目标','不合格率'],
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
                                return row.CASSAY_TIME
                            }),
                          
                        },
                       
                        yAxis:  {
                               
                            type: 'value',
                            scale: true,
                            axisLabel: {
                                formatter: "{value}%"
                            },
                            min:0
                        }, 


                       
                            series: [
                                {
                                    name: '目标',
                                    type: 'line',
                                    data: res.data.map(row =>row.CTARGET),
                                    // yAxisIndex: 1,
                                    tooltip: {
                                        valueFormatter: function (value) {
                                        return value;
                                        }
                                    },
                                },
                                {
                                    name: '不合格率',
                                    type: 'line',
                                    // yAxisIndex: 0,
                                    data: res.data.map(row =>{
                                        return row.CRATE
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
                    <span>类型：</span>
                    <Select
                        allowClear
                        value={this.state.analysis}
                        style={{width: '80%'}}
                        onChange={e=>this.ChangeSelect1(e)
                        }
                                       
                    >
                        <Option key={1} value="1" > 常规分析</Option>
                        <Option key={2} value="2">开线前分析</Option>
                       
                    </Select>
                  

                </div>
                <div style={{paddingTop: 10}}>
                    <span>药水缸：</span>
                    <Select
                        allowClear
                        showSearch
                        placeholder="请选择药水缸"
                        value={this.state.medicine}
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
                            this.state.medicineOption.length > 0 && this.state.medicineOption.map((ele,index) => {
                                return  <Option key={ele.CID} value={ele.CID}>{ele.CMEDICINE_TANK_NAME}</Option>
                            })
                        }
                    </Select>
                    {/* <Button type="primary"  icon={<SearchOutlined />} onClick={this.searchBtn}/> */}
                </div>
                <Button style={{width: '100%',marginTop: '2vh'}} type="primary"  icon={<SearchOutlined />} onClick={this.searchBtn}/>


                <div style={{paddingTop: 20}}>
        
                    <Table 
                        dataSource={this.state.data} 
                        columns={this.state.columns} 
                        size="middle" 
                        scroll={{x: 2000,y: 450}}
                        pagination={false}
                    />
                </div>
                <div id="single" ref={ref => this.chart = ref} style={{width: '95%',height:350,paddingTop:10, margin: 'auto'}}></div>
                           
            </div>
        )
    }
}



const MedicinePassReteCom = createForm()(MedicinePassRete);

export default connect( (arg) => {
    return { ...arg };
})(MedicinePassReteCom);