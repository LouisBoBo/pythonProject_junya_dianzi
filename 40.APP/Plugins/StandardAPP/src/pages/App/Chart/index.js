import React from 'react';
import ReactEcharts from 'echarts-for-react';
import { connect } from 'dva';
import { createForm } from 'rc-form';
import * as HomeService from '../../../services/home';
import moment from "moment";
import Inherit from '../Inherit';        //引入继承的类
import { Carousel, Accordion } from 'antd-mobile';
var that;
class Chart extends Inherit {
    constructor(props) {
        super(props);
        that = this;
        this.state = {
            option: {},//钻机状态分布
            options: {},//锣机状态分布
            optiont: {},//钻机车间日产量分布
            option1: {},
            option2: {},
            option3: {},
            option4: {},
            // option5:{},
            activeKeys: ['0', '1','2']
        }
    }
    componentWillMount() {
        this.initUser(this);
        //接收服务中间件IP
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.LoadAllData();
        };
    }
    componentDidMount() {
        //PC端调试
        if (process.env.NODE_ENV == 'development') {
            this.LoadAllData();
            // this.loadARData();
        }
    }

    // loadARData() {
    //     let formdata = {
    //         developerId: '391',
    //         appId: '387',
    //         arpackageId: '633',
    //         name: '测试创建',
    //         status: 'released',
    //         labels: '{creator: "devbrq", operatorList: [{operatorRealName: "龙南人1", operator: "LNJY01"}]}',
    //         annotations: '{"taskId":"55"}'
    //     }
    //     HomeService.getARPackage(formdata).then(response => {
    //         console.log("---getARPackage---", response.data);
    //     }).catch(error => {
    //         console.log(error);
    //     });
    // }

    LoadAllData() {
        this.LodEchart()
        this.getDrillData();
        this.getGongData();
        // this.getSteelSheetData();
    }
    //图表配置代码
    LodEchart = () => {
        //内层线路
        let option1 = {
            tooltip: {
                trigger: 'axis',
                axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                    type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                }
            },
            color: ['#3398DB', 'orange'],
            legend: {
                data: ['运行', '停机']
            },
            grid: {
                left: '3%',
                right: '4%',
                bottom: '3%',
                containLabel: true
            },
            xAxis: [
                {
                    type: 'category',
                    data: ['前处理线', '曝光机', '显影蚀刻退膜线']
                }
            ],
            yAxis: [
                {
                    type: 'value'
                }
            ],
            series: [
                {
                    name: '运行',
                    type: 'bar',
                    stack: '状态',
                    barWidth: 50,
                    data: [1, 2, 1],
                    itemStyle: {
                        normal: {
                            label: {
                                show: true, //开启显示
                                position: '', //在上方显示
                                textStyle: { //数值样式
                                    color: 'black',
                                    fontSize: 10
                                }
                            }
                        }
                    },
                },
                {
                    name: '停机',
                    type: 'bar',
                    stack: '状态',
                    barWidth: 50,
                    data: [0, 0, 0],
                    itemStyle: {
                        normal: {
                            label: {
                                show: true, //开启显示
                                position: '', //在上方显示
                                textStyle: { //数值样式
                                    color: 'black',
                                    fontSize: 10
                                }
                            }
                        }
                    },
                }
            ]
        };
        //沉铜电镀
        let option2 = {
            tooltip: {
                trigger: 'axis',
                axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                    type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                }
            },
            color: ['#3398DB', 'orange'],
            legend: {
                data: ['运行', '停机']
            },
            grid: {
                left: '3%',
                right: '4%',
                bottom: '3%',
                containLabel: true
            },
            xAxis: [
                {
                    type: 'category',
                    data: ['前处理磨板', '水平沉铜', 'VCP']
                }
            ],
            yAxis: [
                {
                    type: 'value'
                }
            ],
            series: [
                {
                    name: '运行',
                    type: 'bar',
                    stack: '状态',
                    barWidth: 50,
                    data: [2, 2, 3],
                    itemStyle: {
                        normal: {
                            label: {
                                show: true, //开启显示
                                position: '', //在上方显示
                                textStyle: { //数值样式
                                    color: 'black',
                                    fontSize: 10
                                }
                            }
                        }
                    },
                },
                {
                    name: '停机',
                    type: 'bar',
                    stack: '状态',
                    barWidth: 50,
                    data: [0, 0, 0],
                    itemStyle: {
                        normal: {
                            label: {
                                show: true, //开启显示
                                position: '', //在上方显示
                                textStyle: { //数值样式
                                    color: 'black',
                                    fontSize: 10
                                }
                            }
                        }
                    },
                }
            ]
        }
        //外层线路
        let option3 = {
            tooltip: {
                trigger: 'axis',
                axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                    type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                }
            },
            color: ['#3398DB', 'orange'],
            legend: {
                data: ['运行', '停机']
            },
            grid: {
                left: '3%',
                right: '4%',
                bottom: '3%',
                containLabel: true
            },
            xAxis: [
                {
                    type: 'category',
                    data: ['前处理线', '曝光机', '显影蚀刻退膜线']
                }
            ],
            yAxis: [
                {
                    type: 'value'
                }
            ],
            series: [
                {
                    name: '运行',
                    type: 'bar',
                    stack: '状态',
                    barWidth: 50,
                    data: [3, 3, 2],
                    itemStyle: {
                        normal: {
                            label: {
                                show: true, //开启显示
                                position: '', //在上方显示
                                textStyle: { //数值样式
                                    color: 'black',
                                    fontSize: 10
                                }
                            }
                        }
                    },
                },
                {
                    name: '停机',
                    type: 'bar',
                    stack: '状态',
                    barWidth: 50,
                    data: [0, 0, 0],
                    itemStyle: {
                        normal: {
                            label: {
                                show: true, //开启显示
                                position: '', //在上方显示
                                textStyle: { //数值样式
                                    color: 'black',
                                    fontSize: 10
                                }
                            }
                        }
                    },
                }
            ]
        }
        //电测试
        let option4 = {
            color: ['#3398DB', 'orange'],
            tooltip: {
                trigger: 'item',
                formatter: '{a} <br/>{b} : {c} ({d}%)'
            },
            legend: {
                data: ['停机', '运行']
            },
            series: [
                {
                    name: '百分比',
                    type: 'pie',
                    radius: '55%',
                    center: ['50%', '60%'],
                    data: [
                        { value: 0, name: '停机' },
                        { value: 14, name: '运行' },
                    ],
                    emphasis: {
                        itemStyle: {
                            shadowBlur: 10,
                            shadowOffsetX: 0,
                            shadowColor: 'rgba(0, 0, 0, 0.5)'
                        }
                    }
                }
            ]
        }
        this.setState({
            option1: option1,
            option2: option2,
            option3: option3,
            option4: option4
        })
    }
    //获取钻机状态图
    getDrillData = () => {
        Promise.all([
            HomeService.GetDrill()
        ])
            .then((content) => {
                console.log('---GetDrill--', content);
                if (content !== undefined) {
                    let arr = []
                    let color = []
                    let art = []
                    let data = content[0].data
                    // for (let i = 0; i < data.length; i++) {
                    //     arr.push(data[i].CSTATUS_NAME)
                    //     art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                    // }
                    for (let i = 0; i < data.length; i++) {
                        if(data[i].CSTATUS_NAME == '离线中'){
                            arr.push(data[i].CSTATUS_NAME)
                            color.push('#FEBF00')
                            art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                        }
                        if(data[i].CSTATUS_NAME == '工作中'){
                            arr.push(data[i].CSTATUS_NAME)
                            color.push('#9BBB56')
                            art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                        }
                        if(data[i].CSTATUS_NAME == '停机中'){
                            arr.push(data[i].CSTATUS_NAME)
                            color.push('#8165A2')
                            art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                        }
                        if(data[i].CSTATUS_NAME == '报警中'){
                            arr.push(data[i].CSTATUS_NAME)
                            color.push('#BF5150')
                            art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                        }
                        if(data[i].CSTATUS_NAME == '待机中'){
                            arr.push(data[i].CSTATUS_NAME)
                            color.push('#507FBD')
                            art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                        }
                        
                    }
                    // function getCount(arr) {
                    //     console.log(arr);
                    //     let obj = {}, k;
                    //     for (let i = 0; i < arr.length; i++) {
                    //         k = arr[i];
                    //         if (obj[k])
                    //             obj[k]++;
                    //         else
                    //             obj[k] = 1;
                    //     }
                    //     //保存结果{el-'元素'，count-出现次数}
                    //     let value1 = 0, value2 = 0, value3 = 0, value4 = 0, value5 = 0;
                    //     for (var key in obj) {
                    //         if (key == '离线中') value1 = obj[key];
                    //         if (key == '工作中') value2 = obj[key];
                    //         if (key == '停机中') value3 = obj[key];
                    //         if (key == '报警中') value4 = obj[key];
                    //         if (key == '待机中') value5 = obj[key];
                    //     }
                    //     return [
                    //         { name: '离线中', value: value1 },
                    //         { name: '工作中', value: value2 },
                    //         { name: '停机中', value: value3 },
                    //         { name: '报警中', value: value4 },
                    //         { name: '待机中', value: value5 },
                    //     ];
                    // }
                    // let art = getCount(arr)
                    

                    console.log('getDrillData,art', art);
                    let option = {
                        title: {
                            text: '钻机状态分布',
                            left: 'center'
                        },
                        tooltip: {
                            trigger: 'item',
                            formatter: '{a} <br/>{b} : {c} ({d}%)'
                        },
                        legend: {
                            top: '10%',
                            left: 'center',
                            data: arr
                        },
                        series: [
                            {
                                name: '百分比',
                                type: 'pie',
                                radius: '64%',
                                center: ['50%', '60%'],
                                // color: ['#FEBF00', '#9BBB56', '#8165A2', '#BF5150', '#507FBD', '#FEBF00'],
                                color: color,
                                itemStyle: {
                                    // borderRadius: 3,
                                    borderColor: '#fff',
                                    borderWidth: 0.5
                                },
                                emphasis: {
                                    label: {
                                        show: true,
                                        fontSize: '16',
                                    }
                                },
                                data: art,
                            }
                        ]
                    };
                    this.setState({ option: option })
                }
            })
    }
    //获取锣机状态图
    getGongData = () => {
        HomeService.GetGong().then((result) => {
            console.log("---GetGong---", result)
            let arr = []
            let color = []
            let art = []
            let data = result?.data
            for (let i = 0; i < data.length; i++) {
                if(data[i].CSTATUS_NAME == '离线中'){
                    arr.push(data[i].CSTATUS_NAME)
                    color.push('#FEBF00')
                    art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                }
                if(data[i].CSTATUS_NAME == '工作中'){
                    arr.push(data[i].CSTATUS_NAME)
                    color.push('#9BBB56')
                    art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                }
                if(data[i].CSTATUS_NAME == '停机中'){
                    arr.push(data[i].CSTATUS_NAME)
                    color.push('#8165A2')
                    art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                }
                if(data[i].CSTATUS_NAME == '报警中'){
                    arr.push(data[i].CSTATUS_NAME)
                    color.push('#BF5150')
                    art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                }
                if(data[i].CSTATUS_NAME == '待机中'){
                    arr.push(data[i].CSTATUS_NAME)
                    color.push('#507FBD')
                    art.push({name:data[i].CSTATUS_NAME,value: data[i].CNT })
                }
                
            }
            // function getCount(arr) {
            //     let obj = {}, k;
            //     for (let i = 0; i < arr.length; i++) {
            //         k = arr[i];
            //         if (obj[k])
            //             obj[k]++;
            //         else
            //             obj[k] = 1;
            //     }
            //     console.log('--getGongData,obj--', obj);
            //     //保存结果{el-'元素'，count-出现次数}
            //     let value1 = 0, value2 = 0, value3 = 0, value4 = 0, value5 = 0;
            //     for (var key in obj) {
            //         if (key == '离线中') value1 = obj[key];
            //         if (key == '工作中') value2 = obj[key];
            //         if (key == '停机中') value3 = obj[key];
            //         if (key == '报警中') value4 = obj[key];
            //         if (key == '待机中') value5 = obj[key];
            //     }
            //     return [
            //         { name: '离线中', value: value1 },
            //         { name: '工作中', value: value2 },
            //         { name: '停机中', value: value3 },
            //         { name: '报警中', value: value4 },
            //         { name: '待机中', value: value5 },
            //     ];
            // }
            // let art = getCount(arr)
            console.log('getGongData,art', art);
            let options = {
                title: {
                    text: '锣机状态分布',
                    left: 'center'
                },
                tooltip: {
                    trigger: 'item',
                    formatter: '{a} <br/>{b} : {c} ({d}%)'
                },
                legend: {
                    top: '10%',
                    left: 'center',
                    data: arr
                },
                series: [
                    {
                        name: '百分比',
                        type: 'pie',
                        radius: '64%',
                        center: ['50%', '60%'],
                        // color: ['#FEBF00', '#9BBB56', '#8165A2', '#BF5150', '#507FBD', '#FEBF00'],
                        color: color,
                        itemStyle: {
                            // borderRadius: 3,
                            borderColor: '#fff',
                            borderWidth: 0.5
                        },
                        emphasis: {
                            label: {
                                show: true,
                                fontSize: '16',
                            }
                        },
                        data: art,
                    }
                ]
            };
            this.setState({ options: options })
        })
    }
    getSteelSheetData = () => {
        Promise.all([
            HomeService.GetDataBySp1(
            "SP_EAP_TBL_EAP_REINFORCE_query",
            "ALL_EAP_GP_SBZT",
            ""
          ),
        ]).then((content) => {
          console.log("---GetDrill--", content);
          if (content !== undefined) {
            let arr = [];
            let data = content[0].data;
            for (let i = 0; i < data.length; i++) {
              arr.push(data[i].CSTATUS);
            }
            function getCount(arr) {
              let obj = {},
                k;
              for (let i = 0; i < arr.length; i++) {
                k = arr[i];
                if (obj[k]) obj[k]++;
                else obj[k] = 1;
              }
              //保存结果{el-'元素'，count-出现次数}
              let value1 = 0,
                value2 = 0,
                value3 = 0,
                value4 = 0,
                value5 = 0;
              for (var key in obj) {
                if (key == "工作") value1 = obj[key];
                if (key == "待机") value2 = obj[key];
                if (key == "报警") value3 = obj[key];
                if (key == "离线") value4 = obj[key];
                if (key == "停机") value5 = obj[key];
              }
              return [
                { name: "工作中", value: value1 },
                { name: "待机中", value: value2 },
                { name: "报警中", value: value3 },
                { name: "离线中", value: value4 },
                { name: "停机中", value: value5 },
              ];
            }
            let art = getCount(arr);
            console.log("getDrillData,art", art);
            let option5 = {
              title: {
                text: "钢片机状态分布",
                left: "center",
              },
              tooltip: {
                trigger: "item",
                formatter: "{a} <br/>{b} : {c} ({d}%)",
              },
              series: [
                {
                  name: "百分比",
                  type: "pie",
                  radius: "64%",
                  center: ["50%", "60%"],
                  color: [
                    "#9BBB56",
                    "#507FBD",
                    "#BF5150",
                    "#8165A2",
                    "#FEBF00"
                  ],
                  itemStyle: {
                    // borderRadius: 3,
                    borderColor: "#fff",
                    borderWidth: 0.5,
                  },
                  emphasis: {
                    label: {
                      show: true,
                      fontSize: "16",
                    },
                  },
                  data: art,
                },
              ],
            };
            this.setState({ option5: option5 });
          }
        });
      };
    getPNLData = () => {
        Promise.all([
            HomeService.getPNLData(
                moment().subtract(6, 'days').format('YYYY-MM-DD'),
                moment().format('YYYY-MM-DD')
            )
        ])
            .then((result) => {
                if (result !== undefined) {
                    console.log("result:" + JSON.stringify(result))
                    let c1 = result[0].data;
                    console.log("data:" + JSON.stringify(result[0].data))
                    let xData = result[0].data[0].CSTANDARD_QTY;//data[0].CSTANDARD_QTY
                    let Data = [];//xAxis-data
                    let data = [];
                    let data1 = []
                    c1.map(a => {
                        Data.push(a.DT);

                        data.push(a.B);
                        data1.push(a.A)
                    });


                    let optiont = {
                        title: {
                            text: "钻机车间日产量(PNL)",
                            textStyle: { color: "#6a6f77" }
                        },
                        tooltip: {
                            trigger: 'axis',
                            axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                                type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                            }
                        },
                        legend: {
                            top: 30,
                            data: ['白班', '晚班']
                        },
                        xAxis: [
                            {
                                type: 'category',
                                // data: data.map(d => d.DT)
                                data: Data
                            }
                        ],
                        yAxis: [
                            {
                                type: 'value'
                            }
                        ],
                        color: ["#5A96A6", "#3E6594"],
                        grid: { right: "10%", left: "12%" },
                        series: [
                            {
                                name: '白班',
                                type: 'bar',
                                stack: '时段',
                                // data: data.map(d => d.A),
                                data: data1,
                                barWidth: 35,
                                markLine: {
                                    data: [{
                                        lineStyle: {
                                            color: "#DB5252",
                                            width: 2
                                        },
                                        // yAxis: data[0].CSTANDARD_QTY
                                        yAxis: xData
                                    }]
                                }
                            },
                            {
                                name: '晚班',
                                type: 'bar',
                                stack: '时段',
                                // data: data.map(d => d.B)
                                data: data
                            }
                        ]
                    };

                    this.setState({ optiont: optiont })
                }
            })
    }
    render() {
        return (
            <div style={{ height: '90%' }}>
                <div style={{ width: '100%', overflow: 'hidden' }}>
                    <Accordion className="my-accordion" activeKey={this.state.activeKeys} onChange={(key) => {
                        console.log('--key--', key);
                        this.setState({ activeKeys: key });
                    }}>
                        <Accordion.Panel header="钻机状态分布" className="pad" key='0'>
                            <ReactEcharts option={this.state.option} style={{ height: '280px', width: '100%' }} />
                        </Accordion.Panel>
                        <Accordion.Panel header="锣机状态分布" className="pad" key='1'>
                            <ReactEcharts option={this.state.options} style={{ height: '280px', width: '100%' }} />
                        </Accordion.Panel>
                        {/* <Accordion.Panel header="钢片机状态分布" className="pad" key='2'>
                            <ReactEcharts option={this.state.option5} style={{ height: '280px', width: '100%' }} />
                        </Accordion.Panel> */}
                        {/* <Accordion.Panel header="内层线路" className="pad">
                            <ReactEcharts option={this.state.option1} style={{ height: '280px', width: '100%' }} />
                        </Accordion.Panel>
                        <Accordion.Panel header="压合" className="pad"></Accordion.Panel>
                        <Accordion.Panel header="沉铜电镀" className="pad">
                            <ReactEcharts option={this.state.option2} style={{ height: '280px', width: '100%' }} />
                        </Accordion.Panel>
                        <Accordion.Panel header="外层线路" className="pad">
                            <ReactEcharts option={this.state.option3} style={{ height: '280px', width: '100%' }} />
                        </Accordion.Panel>
                        <Accordion.Panel header="防焊文字" className="pad"></Accordion.Panel>
                        <Accordion.Panel header="电测试" className="pad">
                            <ReactEcharts option={this.state.option4} style={{ height: '280px', width: '100%' }} />
                        </Accordion.Panel> */}
                    </Accordion >
                    {/* <Accordion defaultActiveKey="0" className="my-accordion" >
                        <Accordion.Panel header="钻机状态分布">
                            <ReactEcharts option={this.state.option} style={{ height: '280px', width: '100%' }} accordion={true} />
                        </Accordion.Panel>
                    </Accordion>
                    <Accordion defaultActiveKey="0" className="my-accordion" >
                        <Accordion.Panel header="锣机状态分布" className="pad">
                            <ReactEcharts option={this.state.options} style={{ height: '280px', width: '100%' }} accordion={false} />
                        </Accordion.Panel>
                    </Accordion > 
                    <ReactEcharts option={this.state.optiont} style={{ height: '280px', width: '100%' }} />  */}
                </div>
            </div>
        )
    }
}
const ChatComponent = createForm()(Chart);
export default connect(function (arg) {
    return { ...arg };
})(ChatComponent);