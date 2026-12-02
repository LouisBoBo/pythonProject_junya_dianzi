<!-- 成型加工碎片图 -->
<template lang="">
    <div class="DrillMap">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
          <template #tools>
               <div style="display:flex;align-items:center">
                   <div style="display:flex;align-items:center;margin:0 15px">
                        <span>设备：</span>
                        <el-select 
                            size="small"
                            v-model="device" 
                            clearable 
                            filterable 
                            placeholder="请选择设备"
                         >
                            <el-option
                                v-for="item in deviceData"
                                :key="item.CWC_ID"
                                :label="item.CWC_NAME"
                                :value="item.CWC_NO">
                            </el-option>
                        </el-select>
                    </div>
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
                  <!-- <el-button 
                      type="info" 
                      @click="reset" 
                      size="small" 
                      icon="el-icon-refresh-right"
                  >重置</el-button> -->
                  <!-- <el-button 
                      type="info" 
                      @click="exportAllDataEvent" 
                      size="small" 
                      icon="el-icon-upload"
                  >导出</el-button> -->
              </div>
        </template>
        </vxe-toolbar>
        <div style="width:100%">
            <div ref="chart1" style="width:100%; height: 150px; box-sizing: border-box;display: block;"></div>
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
                :scroll-y="{ enabled: true, gt: 100 }"
              >
              <vxe-column sortable field="DRILL_FILE_NAME"  title="产品编号"></vxe-column>
              <vxe-column sortable field="CMACHINE_NAME" title="设备编号"></vxe-column>
              <vxe-column sortable field="CSTATUS" title="设备状态">
                <template #default="{row}">
                 <span>{{row.CSTATUS == 'WORK' ? '工作' : (row.CSTATUS == 'STOP' ? '停机' : '')}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CSTART_TIME" title="开始时间" >
                <template #default="{row}">
                  <span>{{getTime(row.CSTART_TIME)}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CEND_TIME" title="结束时间">
                <template #default="{row}">
                  <span>{{getTime(row.CEND_TIME)}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CUSING_TIME" title="耗时时长(秒)" ></vxe-column>
           </vxe-table>  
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
                        <vxe-column sortable field="CREAL_STATUS"  title="设备状态" > </vxe-column>
                        <vxe-column sortable field="CTIME_STRIING" title="日统计时长"></vxe-column>
                </vxe-table>  
                </div>
           </div>   

        </div>

    
    
    </div>
  </template> 
  <script>
import {
    GetWcInfo,
    GetDateTimeStatus
 } from "./Api";
import moment from "moment";
export default {
    name: "DrillMap",
   
    data() {
      return {
        moment,
        keywords:'',  //关键字
        dataValue:[], //默认时间
        loading: false, //加载状态
        tableData: [], //日期列表列表
        deviceData:[],
        device:'',
        tableData1:[],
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
        this.GetWcInfo() //设备
        // this.GetDateTimeStatus() //加工信息
    },
    methods: {

        // 获取加工信息
        GetDateTimeStatus(){
            this.loading = true
            let params = {
                charting:'BARDATA',
                drillno:this.device,
                startTime:moment( this.dataValue[0]).format('YYYY-MM-DD HH:mm:ss'),
                endTime:moment(this.dataValue[1]).format('YYYY-MM-DD HH:mm:ss')
            }
            GetDateTimeStatus(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData = res.data.Datas
                    this.loading = false
                }else {
                    this.$message.error(res.data.Content)
                }
            })
        },


        // 获取碎片图
        GetDateTimeStatus2(){
            this.loading = true
            let params = {
                charting:'BAR',
                drillno:this.device,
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
                        // console.log(startTimestamp,endTimestamp);
                        return [startTimestamp, endTimestamp, item.CSTATUS, item.CTIME_STRIING,item.CSTART_TIME, index];
                    });

                    const  option = {
                        animation: false,
                        xAxis: {
                            type: 'time',
                            maxInterval: 3600 * 1000, // 1小时间隔
                            boundaryGap: false,
                            //interval:3600 * 1000
                            axisLabel: {
                                formatter: function (value) {
                                    return moment(value).format('HH:mm');
                                }
                            }
                        },
                        title: {
                            text: `${moment(this.dataValue[0]).format('YYYY-MM-DD HH:mm:ss')}---${moment(this.dataValue[1]).format('YYYY-MM-DD HH:mm:ss')} ${this.device}钻机工作状态展示`,
                            left: 'center'
                        },
                        yAxis: {
                            type: 'value',
                            show: false
                        },
                        grid: {
                            left: '1%',
                            right: '0%',
                            // 其他配置...
                        },
                        tooltip: {
                            trigger: 'item',
                            show: true,
                            formatter: function (params) {
                                const status = params.value[2]
                                const time  = moment(params.value[4]).format('YYYY-MM-DD HH:mm:ss') 
                                const value = params.value[3];
                                return [
                                    '状态: ' + status,
                                    '持续时间: ' + value,
                                    '开始时间: ' + time
                                ].join('<br>');
                            }
                        },
                        series: [{
                            type: 'custom',
                            renderItem: (params, api) => {
                                const startTimestamp = api.value(0);
                                const endTimestamp = api.value(1);
                                const value = api.value(2);
                                const width = api.size([endTimestamp - startTimestamp, 0])[0];
                                //const width = api.coord([endTimestamp, 0])[0] - api.coord([startTimestamp, 0])[0];
                                const height = 50; // 柱状图的高度
                                const pos = api.coord([startTimestamp, 0]);
                                const x = pos[0];
                                const y = pos[1] - height;
                                //const isHighlighted = params.dataIndex === api.currentIndex;
                                const fillColor = value === 'WORK' ? '#335279' : '#9b413e';

                                let tooltip = api.value(3)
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
                                }
                            },
                            data: barData
                        }]
                    };
                    myChart1.setOption(option, true)

                    //由于网格布局拖拽放大缩小图表不能自适应，这里设置一个定时器使得echart加载为一个异步过程
                    this.$nextTick(() => {
                        myChart1.resize();
                    });
                }
            })
        },

            // 时间格式化
            getTime1(date) {
               if (date == null) {
                 return;
               }
              var dateString = new Date(date);
              let Hour = dateString.getHours();
    //           M = M < 10 ? "0" + M : M;
    //           D = D < 10 ? "0" + D : D;
              Hour = Hour < 10 ? "0" + Hour : Hour;
    //           Min = Min < 10 ? "0" + Min : Min;
    //           Second = Second < 10 ? "0" + Second : Second;
              let FormattedDateTime ='2023-10-01 ' + 
              Hour + ':' + '00' + ':00'
             return FormattedDateTime;
           },
        // 获取状态分布
        GetDateTimeStatus1(){
            let params = {
                charting:'PIE',
                drillno:this.device,
                startTime:moment( this.dataValue[0]).format('YYYY-MM-DD HH:mm:ss'),
                endTime:moment(this.dataValue[1]).format('YYYY-MM-DD HH:mm:ss')
            }
            GetDateTimeStatus(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData1 = res.data.Datas
                    const pieChart = this.$refs.pieChart
                    if (pieChart) {
                            const myChart = this.$echarts.init(pieChart);
                              // 处理数据格式
                            const legendData = res.data.Datas.map(item => item.CREAL_STATUS);
                            const seriesData = res.data.Datas.map(item => ({ value: item.CTIME, name: item.CREAL_STATUS }));
                            let option = {
                                color: [ '#9e423f','#35577f',],
                                title: {
                                    text: `${this.device}号钻机状态分布`,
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
            if(this.device == ''){
                this.$message.info('请选择设备查询')
                return
            }
            this.GetDateTimeStatus()
            this.GetDateTimeStatus1()
            this.GetDateTimeStatus2()
        },

        // 获取设备
        GetWcInfo(){
            GetWcInfo({type:'ZK'}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.deviceData = res.data.Datas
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
           this.device = ''
        //    this.GetOeeReport()
        },

    },
  };
  </script>
  <style lang="scss">
  .DrillMap {
      padding: 5px 10px 0px 10px;
      background: #fff;
      margin: 10px;
      height: calc(100vh - 123px);
      .vxe-table--body-wrapper {
        height: calc(100vh - 645px);
      }

  }

  </style>
  