<!-- 水平碎片图 -->
<template lang="">
    <div class="horizontalLineChart">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex;align-items:center">
                   <div style="display:flex;align-items:center;margin:0 15px">
                        <span style="width:60px">服务器：</span>
                        <el-select 
                            size="small"
                            v-model="server" 
                            clearable 
                            filterable 
                            @change="GetWcByStation"
                            placeholder="请选择服务器"
                         >
                            <el-option
                                v-for="item in serverData"
                                :key="item.CSTATION_ID"
                                :label="item.CSTATION_NAME"
                                :value="item.CID">
                            </el-option>
                        </el-select>
                    </div>

                    <div style="display:flex;align-items:center;margin:0 15px">
                        <span style="width:60px">水平线：</span>
                        <el-select 
                            size="small"
                            v-model="line" 
                            clearable 
                            filterable 
                            placeholder="请选择水平线"
                         >
                            <el-option
                                v-for="item in lineData"
                                :key="item.CDEVICE_NO"
                                :label="item.CDEVICE_NAME"
                                :value="item.CDEVICE_NO">
                            </el-option>
                        </el-select>
                    </div>
                </div>
            </template>
          <template #tools>
               <div style="display:flex;align-items:center">
                  
                   <div style="display:flex;align-items:center">
                    <span>时间：</span>
                    <el-date-picker
                        size="small"
                        v-model="dataValue"
                        format="yyyy-MM-dd HH:mm:ss"
                        type="datetimerange"
                        range-separator="至"
                        start-placeholder="开始日期"
                        end-placeholder="结束日期">
                    </el-date-picker>
                   </div>

                </div>
              <div style="display:flex;margin:0 15px">
                  <el-button 
                      type="primary" 
                      size="small" 
                      icon="el-icon-search" 
                      @click="queryButton"
                  >查询</el-button>
          
              </div>
        </template>
        </vxe-toolbar>
        <div style="width:100%">
            <div ref="chart1" style="width:100%; height: 150px; box-sizing: border-box;display: block;"></div>
            <div>

                <vxe-table 
                        border 
                        ref="xTable1" 
                        :data="tableData"
                        :loading="loading"
                        :export-config="{}"
                        resizable
                        :row-config="{isHover: true, isCurrent:true}"
                        show-overflow
                        align="center"
                    >
                 
                    <vxe-column sortable field="CITEM_NO"  title="产品型号" > </vxe-column>
                    <vxe-column sortable field="ST_TI" title="开始时间" >
                        <template #default="{row}">
                        <span>{{getTime(row.ST_TI)}}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="ED_TI" title="结束时间">
                        <template #default="{row}">
                        <span>{{getTime(row.ED_TI)}}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CQTY" title="生产数量" ></vxe-column>
                </vxe-table>  
            </div>
          
           <div style="display:flex;justify-content:space-between;">
                <div ref="pieChart" style="width:50%;margin-top:25px;"></div>
                <div style="width:50%">
                    <vxe-table 
                        border 
                        ref="xTable1" 
                        :data="tableData1"
                        resizable
                        height="250"
                        :row-config="{isHover: true, isCurrent:true}"
                        show-overflow
                        align="center"
                    >
                        <vxe-column sortable field="CREAL_STATUS"  title="设备状态" >
                        </vxe-column>
                        <vxe-column sortable field="CTIME" title="日统计时长"></vxe-column>
                </vxe-table>  
                </div>
           </div>   

        </div>

    
    
    </div>
  </template> 
  <script>
import {
    GetStationDatas,
    GetWcByStation,
    GetDateTimeStatus
 } from "./Api";
import moment from "moment";
export default {
    name: "horizontalLineChart",
   
    data() {
      return {
        moment,
        keywords:'',  //关键字
        dataValue:[], //默认时间
        loading: false, //加载状态
        tableData: [], //日期列表列表
        serverData:[],
        server:'',
        tableData1:[],
        line:'', //水平线
        lineData:[], // 水平线下拉框

      };
    },
    computed:{
        timeDate() {
            let timeDate = new Date();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate();
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;
            if (H >= 8 && H < 20) {
               return "08:00:00";
            } else {
               return "20:00:00";
            }
        },
    },
    created() {
        this.setTimeValue()
      
    },
    mounted() {
        this.GetStationDatas() //服务器
    },
    methods: {

        // 获取加工信息
        GetDateTimeStatus(){
            this.loading = true
            let params = {
                charting:'BARDATA',
                deviceNo:this.line,
                startTime:moment( this.dataValue[0]).format('YYYY-MM-DD HH:mm:ss'),
                endTime:moment(this.dataValue[1]).format('YYYY-MM-DD HH:mm:ss')
            }
            GetDateTimeStatus(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData = res.data.Datas
                }else {
                    this.$message.error(res.data.Content)
                }
                this.loading = false
            })
        },


        // 获取碎片图
        GetDateTimeStatus2(){
            // this.loading = true
            let params = {
                charting:'BAR',
                deviceNo:this.line,
                startTime:moment( this.dataValue[0]).format('YYYY-MM-DD HH:mm:ss'),
                endTime:moment(this.dataValue[1]).format('YYYY-MM-DD HH:mm:ss')
            }
            GetDateTimeStatus(params).then(res=>{
            
                const chart1 = this.$refs.chart1
                if (chart1) {
                    const myChart1 = this.$echarts.init(chart1);
                    const barData = res.data.Datas.map((item, index) => {
                        const startTimestamp = new Date(item.CSTART_TIME).getTime();
                        let endTime = res.data.Datas[index + 1]?.CSTART_TIME || item.CSTART_TIME
                        const endTimestamp = new Date(endTime).getTime();
                        return [startTimestamp, endTimestamp, item.CREAL_STATUS, item.CTIME_STRIING,item.CSTART_TIME,item.CDURATION, index];
                        });

                    let  option = {

                        xAxis: {
                            type: 'time',
                            maxInterval: 60 * 60 * 1000, // 1小时间隔
                            boundaryGap: false,
                            // interval:3600 * 1000
                            axisLabel: {
                                formatter: function (value) {
                                    return moment(value).format('HH:mm');
                                }
                            }
                        },
                        title: {
                            text: `${moment(this.dataValue[0]).format('YYYY-MM-DD HH:mm:ss')}---${moment(this.dataValue[1]).format('YYYY-MM-DD HH:mm:ss')} ${res.data.Datas[0].CMACHINE_NAME}工作状态展示`,
                            left: 'center'
                        },
                        yAxis: {
                            type: 'value',
                            show:false
                        },
                        grid: {
                            left: '2%',
                            right: '0%',
                            // 其他配置...
                        },
                        tooltip: {
                            trigger: 'item',
                            show:true,
                            formatter: function (params) {
                                const status = params.value[2]
                                const time  = moment(params.value[4]).format('YYYY-MM-DD HH:mm:ss') 
                                const value = params.value[5];
                                return [
                                    '状态: ' + status,
                                    '持续时间: ' + value,
                                    '开始时间: ' + time
                                ].join('<br>');
                            }
                        },
                        series: [
                            {
                            type: 'custom',
                            renderItem: (params, api) => {
                                const categoryIndex = api.value(4);
                                const startTimestamp = api.value(0);
                                const endTimestamp = api.value(1);
                                const value = api.value(2);
                                let width = api.coord([endTimestamp, 0])[0] - api.coord([startTimestamp, 0])[0];
                                // console.log(api.coord([endTimestamp, 0])[1],api.coord([startTimestamp, 0])[0], width)
                                const height = 50; // 柱状图的高度
                                const x = api.coord([startTimestamp, 0])[0];
                                const y = api.coord([categoryIndex, 0])[1] - height;
                                let index = api.value(4)
                                const isHighlighted = params.dataIndex === api.currentIndex;
                                let fillColor = value === 'WORK' ? '#335279' : '#9b413e'

                                let tooltip = api.value(3)
                                var start = api.coord([api.value(0), categoryIndex]);
                                return {
                                type: 'rect',
                                shape: {
                                    x: x,
                                    y: y,
                                    width: width,
                                    height: height
                                },
                                style: {
                                    fill: fillColor, // 设置柱状图颜色
                                  
                                },
                                emphasis: {
                                    itemStyle: {
                                    shadowBlur: 10,
                                    shadowOffsetX: 0,
                                    shadowColor: 'rgba(0, 0, 0, 0.5)'
                                    }
                                },
                                extra: {
                                    tooltip: {
                                    startTime: startTimestamp,
                                    endTime: endTimestamp,
                                    value: tooltip
                                    }
                                }
                                };
                            },
                            data: barData,
                            }
                            
                        ]
                        };
                    
                       myChart1.setOption(option)
                        setTimeout(() => {
                            //由于网格布局拖拽放大缩小图表不能自适应，这里设置一个定时器使得echart加载为一个异步过程
                            this.$nextTick(() => {
                                myChart1.resize();
                        });
                    }, 0);
                }
            })
        },


        // 获取状态分布
        GetDateTimeStatus1(){
            let params = {
                charting:'PIE',
                deviceNo:this.line,
                startTime:moment( this.dataValue[0]).format('YYYY-MM-DD HH:mm:ss'),
                endTime:moment(this.dataValue[1]).format('YYYY-MM-DD HH:mm:ss')
            }
            GetDateTimeStatus(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    res.data.Datas.forEach(item=>{
                        if(item.CREAL_STATUS == 'WORK'){
                            item.CREAL_STATUS = '工作'
                        }else if(item.CREAL_STATUS == 'STOP'){
                            item.CREAL_STATUS = '停机'
                        }
                    })
                    this.tableData1 = res.data.Datas
                    const pieChart = this.$refs.pieChart
                    let str = this.lineData.filter(item=>item.CDEVICE_NO === this.line)
                    console.log(str,this.line);
                    if (pieChart) {
                            const myChart = this.$echarts.init(pieChart);
                              // 处理数据格式
                            const legendData = res.data.Datas.map(item => item.CREAL_STATUS);
                            const seriesData = res.data.Datas.map(item => ({ value: item.CTIME, name: item.CREAL_STATUS }));
                            let option = {
                                color: [ '#335279', '#9b413e'],
                                title: {
                                    text: `${moment(this.dataValue[0]).format('YYYY-MM-DD HH:mm:ss')}---${moment(this.dataValue[1]).format('YYYY-MM-DD HH:mm:ss')} ${str[0].CDEVICE_NAME}全天工作状态`,
                                    left: 'center'
                                },
                                tooltip: {
                                    trigger: 'item',
                                    formatter: '{b}: {c} ({d}%)', // 提示框内容格式，{b} 表示数据项名称，{c} 表示数值，{d} 表示百分比
                                },
                                legend: {
                                    orient: 'vertical',
                                    left: 'left',
                                    data:legendData,
                                },
                                series: [
                                    {
                                    name: '',
                                    type: 'pie',
                                    radius: '50%',
                                    data: seriesData,
                                    center: ['40%', '50%'], // 调整 x 轴位置

                                      // 显示百分比
                                    label: {
                                        show: true,
                                        formatter: '{b}: {d}%',
                                    },
                                    emphasis: {
                                        itemStyle: {
                                        shadowBlur: 10,
                                        shadowOffsetX: 0,
                                        shadowColor: 'rgba(0, 0, 0, 0.5)'
                                        }
                                    }
                                    }
                                ]
                                };
                            myChart.setOption(option)
                            setTimeout(() => {
                                //由于网格布局拖拽放大缩小图表不能自适应，这里设置一个定时器使得echart加载为一个异步过程
                                this.$nextTick(() => {
                                    myChart.resize();
                                });

                            
                            }, 0);
                    }
                }else {
                    this.$message.error(res.data.Content)
                }
            })
        },

        // 查询按钮
        queryButton(){
            if(this.server == ''){
                this.$message.info('请选择服务器查询')
                return
            }
            this.GetDateTimeStatus()  //加工信息
            this.GetDateTimeStatus1()
            this.GetDateTimeStatus2()
        },

        // 获取服务器
        GetStationDatas(){
            GetStationDatas().then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.serverData = res.data.Datas
                }
            })
        },


        // 水平线下拉框
        GetWcByStation(val){
            if(this.server == ''){
                this.lineData = []
                return
            }
            this.line = ''
            GetWcByStation({stationId:val}).then(res=>{
                if(res.code == 200 && res.data.Datas){
                    this.lineData = res.data.Datas
                }
            })
        },

        // 默认时间设置
        setTimeValue() {
            let timeDate = new Date();
            let Y = timeDate.getFullYear();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate(); 
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;
            if(this.timeDate === '08:00:00'){
              this.dataValue[0] = moment().format(`YYYY-MM-DD ${this.timeDate}`)
              this.dataValue[1] = `${Y}-${M }-${D} ${this.timeDate === '20:00:00' ? '08:00:00' : '20:00:00'}`
            } else {
              this.dataValue[0] = moment().format(`YYYY-MM-DD ${this.timeDate}`)
              this.dataValue[1] = moment().add(+1,'days').format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
            }
        },

        // 时间格式化
        getTime(date) {
               if (date == null) {
                 return;
               }
              var dateString = new Date(date);
              let Y = dateString.getFullYear();
              let M = dateString.getMonth() + 1;
              let D = dateString.getDate();
              let Hour = dateString.getHours();
              let Min = dateString.getMinutes();
              let Second = dateString.getSeconds();
              M = M < 10 ? "0" + M : M;
              D = D < 10 ? "0" + D : D;
              Hour = Hour < 10 ? "0" + Hour : Hour;
              Min = Min < 10 ? "0" + Min : Min;
              Second = Second < 10 ? "0" + Second : Second;
              let FormattedDateTime =
              Y + '-'+ M + '-' + D + ' '+  Hour + ':' + Min + ':' + Second
             return FormattedDateTime;
           },


      
      
        reset(){
           this.server = ''
        //    this.GetOeeReport()
        },

    },
  };
  </script>
  <style lang="scss">
  .horizontalLineChart {
      padding: 5px 10px 0px 10px;
      background: #fff;
      margin: 10px;
      height: calc(100vh - 123px);
      .vxe-table--body-wrapper {
        height: calc(100vh - 645px);
      }

  }

  </style>
  