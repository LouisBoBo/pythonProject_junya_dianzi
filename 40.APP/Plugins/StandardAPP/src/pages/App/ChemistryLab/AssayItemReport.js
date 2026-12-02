import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import { SearchOutlined } from '@ant-design/icons';
import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import * as ChemistryLab from '../../../services/chemistryLab';
import Inherit from '../Inherit';
import * as echarts from 'echarts';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
class AssayItemReport extends Inherit {

    constructor(props) {
        super(props)

        this.state = {
            myChart: null, 
            startTime: sday, //开始日期
            endTime: eday, //结束日期
            analysis:'1',  //
            medicine: '', //
            analysisOption:[
                {
                    value:'1',
                    label:'常规分析'
                },
                 {
                    value:'2',
                    label:'开线前分析'
                },
            ],
            medicineList:[],//
            testItems:'',//       
            testItemsList:[],
                 
        }
    }
      // this.GetMtLikeData()
      ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetMtLikeData()
    };

    //DOM加载完成s
    componentDidMount() {

        console.log(window)
        window.addEventListener('resize', () => {
            console.log('resize')
            let {myChart} = this.state
            myChart && myChart.resize()
        })
        this.initUser(this)
        if(new Date().getHours() >=8 && new Date().getHours() <= 20){
            this.setState({startTime: moment().subtract(7,'day').format('YYYY-MM-DD'),endTime:moment().format('YYYY-MM-DD')},()=>{
              
            })
        } else if(new Date().getHours() <=8 && new Date().getHours() >= 0){
            this.setState({
                startTime: moment().subtract(7,'day').format('YYYY-MM-DD'),
                endTime:moment().format('YYYY-MM-DD')
            },()=>{
              
               
            })
        } else if(new Date().getHours() > 20){
            this.setState({
                startTime:moment().subtract(7,'day').format('YYYY-MM-DD'),
                endTime:moment().format('YYYY-MM-DD')
            },()=>{
                    
            })
        }     
    }




    //获取记录
    GetData = () => {
        if(this.state.testItems == '' || this.state.testItems == undefined) return
        ChemistryLab.GetAssayItemReport(
            this.state.testItems,
            moment(this.state.startTime).format('YYYY-MM-DD'),
            moment(this.state.endTime).format('YYYY-MM-DD'),         
            this.state.analysis
        ).  then((res)=>{
            if(res.Success){
                console.log(res);
                const chart = document.getElementById('single');
                if (chart) {
                    const mchart = echarts.init(chart);
                    let  option = {
                        title: {
                            text:'药水趋势走势图',
                            left:'center'
                        },

                        tooltip: {
                            trigger: 'axis',
                            show:true
                        },
                        legend: {
                            data: ['走势图','最大值', '最小值', '中值'],
                            orient:'vertical',
                            y:'center',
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
                            data: res.data.ChartsDatas.map(item=>item.CTIME ),
                            boundaryGap:false
                        },
                       
                        yAxis: {
                            type: 'value',
                            scale: true,
                            axisTick:{
                                show: false
                            },
                            splitLine:{
                                show:false
                            }
                        },


                        series: [
                            {
                            name:'走势图',
                            data:res.data.ChartsDatas.map(item=>item.CINPUT_VALUE),
                            type: 'line',
                            smooth: true,
                            itemStyle: {
                                    normal:{
                                        color:'black',
                                        lineStyle:{
                                            color:'black'
                                        } 
                                    }
                                },
                            },

                            {
                                name: '最大值',
                                type: 'line',
                                data: new Array(res.data.ChartsDatas.length).fill(res.data.MaxData + '') ,
                                itemStyle: {
                                    normal:{
                                        color:'red',
                                        lineStyle:{
                                            color:'red'
                                        } 
                                    }
                                },
                                symbol: "none",
                            },

                            {
                                name: '最小值',
                                type: 'line',
                                data:new Array(res.data.ChartsDatas.length).fill(res.data.MinData + ''),
                                itemStyle: {
                                    normal:{
                                        color:'red',
                                        lineStyle:{
                                            color:'red'
                                        } 
                                    }
                                },
                                symbol: "none",
                            },

                            {
                                name: '中值',
                                type: 'line',
                                data:new Array(res.data.ChartsDatas.length).fill(res.data.CentreData + ''),
                                itemStyle: {
                                    normal:{
                                        color:'blue',
                                        lineStyle:{
                                            color:'blue'
                                        } 
                                    }
                                },
                                symbol: "none",
                            },


                        ],

                    };
                    this.setState({myChart: mchart}, () => {
                        let {myChart} = this.state
                        myChart.setOption(option)
                        myChart.on('click',this.pointclick)
                    })

                   
                    // setTimeout(() => {
                    //     //由于网格布局拖拽放大缩小图表不能自适应，这里设置一个定时器使得echart加载为一个异步过程
                    //     this.$nextTick(() => {
                    //         myChart.resize();
                    //     });

                    
                    // }, 0);
                }

                
            } else {
                // this.$message.error(res.message.msg || res.data.Content)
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
    
    // 设置开始日期不能选择的时间
    disabledStartDate = (current) => {
        if (this.state.endTime) {
        return (
            current > Date.now() || current > new Date(this.state.endTime).getTime()
        );
        } else {
        return current > Date.now();
        }
    };

    // 设置结束不能选择的时间
    disabledEndDate = (current) => {
        return (
        current < new Date(this.state.startTime).getTime() || current > Date.now()
        );
    };
    //点击上/下一页
    ChangePage = (e) => {
        this.setState({current: e},()=> {
            this.GetData()
        })
    }


    // 搜索按钮
    searchBtn = () => {
        if(this.state.testItems == '' || this.state.testItems == undefined){
            message.error('请选择化验项目') 
            return
        }
        this.GetData()
    }
    //工序下拉框搜索输入
    ChangeSearch = (e) => {
        console.log(e);
    }
    // 选择药水缸
    ChangeSelect (e) {
        if(e == undefined) {
            e == 0
        }  
        this.setState({analysis:e})
    }

    // 获取药水缸
    GetMtLikeData=()=>{
        ChemistryLab.GetMtLikeData(this.state.medicine,5000).then(res=>{
            if(res == undefined) return
            if(res.Success){
                this.setState({medicineList:res.data},()=>{
                    this.GetItemDataByMt()
                })
            }
        }) 
    }
    // 选择药水缸
    ChangeMedicine (e) {
       if(e == undefined) {
          e == 0
       }  
       this.setState({medicine:e},()=>{
        this.GetItemDataByMt()
       })
    }

    // 获取化验项目
    GetItemDataByMt = () => {
        if(this.state.medicine == '') return
        ChemistryLab.GetItemDataByMt(this.state.testItems,this.state.medicine).then(res=>{
            if(res == undefined) return
            if(res.Success){
                this.setState({testItemsList:res.data})
            }
        }) 
    }

    // 化验项目
    ChangeTestItems(e){
        if(e == undefined) {
            e==0
        }
       this.setState({testItems:e})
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
                        disabledDate={(startValue) => this.disabledStartDate(startValue)}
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
                        disabledDate={(endValue) => this.disabledEndDate(endValue)}
                        value={moment(this.state.endTime, dateFormat)}
                        format={dateFormat}
                        allowClear={false}
                    />
                </div>
                <div style={{paddingTop: 10}}>
                    <span >化验类型：</span>
                    <Select
                        allowClear
                        showSearch
                        value={this.state.analysis}
                        optionFilterProp="children"
                        style={{width: '80%'}}
                        onChange={e=>this.ChangeSelect(e)}
                        filterOption={(input, option) =>{
                            console.log(option.children.includes(input));
                                return option.children.includes(input)
                            }  
                        }
                        onSearch={this.ChangeSearch}
                    >
                        {
                            this.state.analysisOption.length > 0 && this.state.analysisOption.map((ele,index) => {
                                return  <Option key={index} value={ele.value}>{`${ele.label}`}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >药&nbsp;&nbsp;水&nbsp;&nbsp;缸：</span>
                    <Select
                        allowClear
                        showSearch
                        value={this.state.medicine}
                        optionFilterProp="children"
                        style={{width: '80%'}}
                        onChange={e=>this.ChangeMedicine(e)}
                        onFocus={e=>{this.setState({testItems:''})}}
                        filterOption={(input, option) =>{
                            console.log(option.children.includes(input));
                                return option.children.includes(input)
                            }  
                        }
                       
                    >
                        {
                            this.state.medicineList.length > 0 && this.state.medicineList.map((ele,index) => {
                                return  <Option key={index} value={ele.CID}>{ele.CMEDICINE_TANK_NAME}</Option>
                            })
                        }
                    </Select>
                </div>
                <div style={{paddingTop: 10}}>
                    <span >化验项目：</span>
                    <Select
                        value={this.state.testItems}
                        style={{width: '75%'}}
                        showSearch
                        allowClear
                        optionFilterProp="children"
                        onChange={e=>this.ChangeTestItems(e)}
                    >
                         {
                            this.state.testItemsList.length > 0 && this.state.testItemsList.map((ele,index) => {
                                return  <Option key={index} value={ele.CTEMPLATE_ITEM_CODE}>{ele.CTEMPLATE_ITEM_NAME}</Option>
                            })
                        }
                    </Select>
                    {/* <Button type="primary"  icon={<SearchOutlined />} onClick={this.searchBtn}/> */}
                </div>
                <Button style={{width: '100%',marginTop: '2vh'}} type="primary"  icon={<SearchOutlined />} onClick={this.searchBtn}/>

                <div id="single" ref={ref => this.chart = ref} style={{width: '80%',height:350,paddingTop:10, margin: 'auto'}}></div>
                           
            </div>
        )
    }
}



const AssayItemReportCom = createForm()(AssayItemReport);

export default connect( (arg) => {
    return { ...arg };
})(AssayItemReportCom);