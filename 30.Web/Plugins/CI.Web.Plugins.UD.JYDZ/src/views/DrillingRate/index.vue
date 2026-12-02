<!-- 成型状态 -->
<template>
    <div class="DrillingRate">

        <el-tabs type="border-card" v-model="activeName" @tab-click="handleClick" class="card">
            <el-tab-pane label="日期维度" name="first">
                <vxe-toolbar class="toolbarCla" ref="xToolbar">
                    <template #tools>
                        <div style="display:flex;align-items:center">
                            <div style="display:flex;align-items:center;margin:0 15px">
                                <span style="width:60px">设备：</span>
                                <el-select size="small" v-model="device" clearable filterable @change="changeDevice"
                                    placeholder="请选择设备">
                                    <el-option v-for="item in deviceData" :key="item.CWC_ID" :label="item.CWC_NAME"
                                        :value="item.CWC_NO">
                                    </el-option>
                                </el-select>

                            </div>
                            <div style="display:flex;align-items:center">
                                <span>日期：</span>
                                <el-date-picker size="small" v-model="dataValue" format="yyyy-MM-dd"
                                    type="daterange" range-separator="至" start-placeholder="开始日期"
                                    end-placeholder="结束日期">
                                </el-date-picker>
                            </div>

                        </div>
                        <div style="display:flex;margin:0 15px">
                            <el-button type="primary" size="small" icon="el-icon-search"
                                @click="queryButton">查询</el-button>
                            <el-button type="info" @click="reset" size="small"
                                icon="el-icon-refresh-right">重置</el-button>
                            <el-button type="info" @click="exportAllDataEvent" size="small"
                                icon="el-icon-upload">导出</el-button>
                        </div>
                    </template>
                </vxe-toolbar>
                <div style="display:flex;justify-content:space-between;">
                    <div style="width:30%">
                        <!-- :footer-method="footerMethod" -->
                        <vxe-table border ref="xTable1" :data="tableData" :loading="loading" :export-config="{}"
                            show-footer resizable :footer-method="footerMethod"
                            :row-config="{ isHover: true, isCurrent: true }" show-overflow align="center">
                            <vxe-column sortable field="CX_NAME" title="日期" width="120"> </vxe-column>
                            <vxe-column sortable field="CY_VALUE1" title="白班稼动率"> </vxe-column>
                            <vxe-column sortable field="CY_VALUE2" title="晚班稼动率"></vxe-column>
                            <vxe-column sortable field="CY_VALUE3" title="日稼动率"></vxe-column>
                        </vxe-table>
                    </div>
                    <div style="width:68%">
                        <vxe-toolbar class="toolbarCla" ref="xToolbar">
                            <template #tools>
                                <el-radio-group v-model="checkDate" @change="changeData" size="medium">
                                    <el-radio-button label="DAY">日</el-radio-button>
                                    <el-radio-button label="WEEK">周</el-radio-button>
                                    <el-radio-button label="MONTH">月</el-radio-button>
                                </el-radio-group>
                            </template>
                        </vxe-toolbar>
                        <div id="single" ref="chart" style="width: 100%;height:450px;padding-top: 10px"></div>
                    </div>

                </div>
            </el-tab-pane>
            <el-tab-pane label="设备维度" name="second">
                <vxe-toolbar class="toolbarCla" ref="xToolbar">
                    <template #tools>
                        <div style="display:flex;align-items:center">
                            <div style="display:flex;align-items:center;margin:0 15px">
                                <span style="width:60px">设备：</span>
                                <el-select size="small" v-model="device1" clearable filterable @change="changeDevice"
                                    placeholder="请选择设备">
                                    <el-option v-for="item in deviceData" :key="item.CWC_ID" :label="item.CWC_NAME"
                                        :value="item.CWC_NO">
                                    </el-option>
                                </el-select>

                            </div>
                            <div style="display:flex;align-items:center">
                                <span>时间：</span>
                                <el-date-picker size="small" v-model="dataValue1" format="yyyy-MM-dd HH:mm:ss"
                                    type="datetimerange" range-separator="至" start-placeholder="开始日期"
                                    end-placeholder="结束日期">
                                </el-date-picker>
                            </div>

                        </div>
                        <div style="display:flex;margin:0 15px">
                            <el-button type="primary" size="small" icon="el-icon-search"
                                @click="queryButton">查询</el-button>
                            <el-button type="info" @click="reset" size="small"
                                icon="el-icon-refresh-right">重置</el-button>
                            <el-button type="info" @click="exportAllDataEvent" size="small"
                                icon="el-icon-upload">导出</el-button>
                        </div>
                    </template>
                </vxe-toolbar>
                <div style="display:flex;justify-content:space-between;">
                    <div style="width:30%">
                        <vxe-table border ref="xTable2" :data="tableData1" :loading="loading1" :export-config="{}"
                            resizable :row-config="{ isHover: true, isCurrent: true }" show-overflow show-footer
                            :footer-method="footerMethod" align="center">
                            <vxe-column sortable field="CX_NAME" title="设备"> </vxe-column>
                            <vxe-column sortable field="CY_VALUE1" title="白班稼动率"></vxe-column>
                            <vxe-column sortable field="CY_VALUE2" title="晚班稼动率"></vxe-column>
                            <vxe-column sortable field="CY_VALUE3" title="日稼动率"></vxe-column>
                        </vxe-table>
                    </div>
                    <div style="width:68%">

                        <div id="single" ref="chart1" style="width: 100%;height:450px;padding-top: 10px"></div>
                    </div>

                </div>
            </el-tab-pane>
            <el-tab-pane label="日期(小时)维度" name="third">
                <vxe-toolbar class="toolbarCla" ref="xToolbar">
                    <template #tools>
                        <div style="display:flex;align-items:center">
                            <div style="display:flex;align-items:center;margin:0 15px">
                                <span style="width:60px">设备：</span>
                                <el-select size="small" v-model="device2" clearable filterable @change="changeDevice"
                                    placeholder="请选择设备">
                                    <el-option v-for="item in deviceData" :key="item.CWC_ID" :label="item.CWC_NAME"
                                        :value="item.CWC_NO">
                                    </el-option>
                                </el-select>

                            </div>
                            <div style="display:flex;align-items:center">
                                <span>时间：</span>
                                <el-date-picker size="small" v-model="dataValue2" format="yyyy-MM-dd HH:mm:ss"
                                    type="datetimerange" range-separator="至" start-placeholder="开始日期"
                                    end-placeholder="结束日期">
                                </el-date-picker>
                            </div>

                        </div>
                        <div style="display:flex;margin:0 15px">
                            <el-button type="primary" size="small" icon="el-icon-search"
                                @click="queryButton">查询</el-button>
                            <el-button type="info" @click="reset" size="small"
                                icon="el-icon-refresh-right">重置</el-button>
                            <el-button type="info" @click="exportAllDataEvent" size="small"
                                icon="el-icon-upload">导出</el-button>
                        </div>
                    </template>
                </vxe-toolbar>
                <div style="display:flex;justify-content:space-between;">
                    <div style="width:30%">
                        <!-- :footer-method="footerMethod" -->

                        <vxe-table border ref="xTable3" :data="tableData2" :loading="loading2" :export-config="{}"
                            resizable :footer-method="footerMethod" show-footer
                            :row-config="{ isHover: true, isCurrent: true }" show-overflow align="center">
                            <vxe-column sortable field="CX_NAME" title="时间"> </vxe-column>
                            <vxe-column sortable field="CY_VALUE1" title="稼动时间"></vxe-column>
                            <vxe-column sortable field="CY_VALUE2" title="稼动率"></vxe-column>
                        </vxe-table>
                    </div>
                    <div style="width:68%">

                        <div id="single" ref="chart2" style="width: 100%;height:450px;padding-top: 10px"></div>
                    </div>
                </div>
            </el-tab-pane>
        </el-tabs>


    </div>
</template>
<script>
import {
    GetWcInfo,
    GetOeeReport
} from "./Api";
import moment from "moment";
export default {
    name: "DrillingRate",

    data() {
        return {
            moment,
            keywords: '',  //关键字
            dataValue: [], //默认时间
            dataValue1: [], //默认时间
            dataValue2: [], //默认时间
            loading: false, //加载状态
            tableData: [

            ], //日期列表列表
            showItemModal: false,
            device: '', //设备
            device1: '', //设备
            device2: '', //设备
            deviceData: [], //设备下拉框
            activeName: 'first',
            checkDate: 'DAY',
            tableData1: [
                {
                    "CX_NAME": "88.397.000006/1-DRL001",
                    "CY_VALUE1": "2.00",
                    "CY_VALUE2": "0.000",
                    "CY_VALUE3": 24.9418
                },
                {
                    "CX_NAME": "88.397.000006/1-DRL002",
                    "CY_VALUE1": "0.00",
                    "CY_VALUE2": "0.000",
                    "CY_VALUE3": 27.4017
                },
                {
                    "CX_NAME": "88.397.000006/1-DRL003",
                    "CY_VALUE1": "0.000",
                    "CY_VALUE2": "0.000",
                    "CY_VALUE3": 0
                },
            ], //设备维度列表数据
            loading1: false, //设备维度加载状态
            tableData2: [], //日期(小时)维度
            loading2: false, //加载状态
        };
    },
    computed: {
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
        this.GetOeeReport()
    },
    methods: {


        // meanNum (list, field) {
        //     let count = 0
        //     list.forEach(item => {
        //         if (Number(item[field]).toFixed(2) !== 0.00) {
        //            count += Number(item[field])
        //         }
        //     })
        //     return (count / list.length).toFixed(2)
        // },

        meanNum(data, property) {
            const values = data.map(row => row[property]);
            const filteredValues = values.filter(value => Number(value) !== 0);
            if (filteredValues.length === 0) {
                return 0;
            }
            const sum = filteredValues.reduce((acc, curr) => Number(acc) + Number(curr), 0);
            console.log(sum, 'sum');
            return (sum / filteredValues.length).toFixed(2)
        },


        // 表尾求和
        footerMethod({ columns, data }) {
            return [
                columns.map((column, columnIndex) => {
                    if (columnIndex === 0) {
                        return '平均值'
                    }
                    if (['CY_VALUE1', 'CY_VALUE2', 'CY_VALUE3'].includes(column.property)) {
                        return this.meanNum(data, column.property)
                    }
                    return null
                }),

            ]
        },
        // 切换tab栏
        handleClick(val) {
            if (val.label === '设备维度') {
                this.GetOeeReport1()
                this.$nextTick(() => {
                    this.$refs.xTable2.updateFooter();
                });
            } else if (val.label === '日期维度') {
                this.GetOeeReport()
            } else if (val.label === '日期(小时)维度') {
                this.GetOeeReport2()

            }
        },

        changeDevice(val) {
            if (this.activeName === 'first') {
                this.GetOeeReport() //日期维度稼动率
            } else if (this.activeName === 'second') {
                this.GetOeeReport1() //设备维度
            } else if (this.activeName === 'third') {
                this.GetOeeReport2() //时间(小时)维度
            }

        },

        // 导出
        exportAllDataEvent() {
            if (this.activeName === 'first') {
                if (this.tableData.length === 0) {
                    this.$message.error('日期维度没有数据可导出')
                    return
                }
                this.$refs.xTable1.exportData({
                    filename: '日期维度',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.tableData
                })
            } else if (this.activeName === 'second') {
                if (this.tableData1.length === 0) {
                    this.$message.error('设备维度没有数据可导出')
                    return
                }
                this.$refs.xTable2.exportData({
                    filename: '设备维度',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.tableData1
                })
            } else if (this.activeName === 'third') {
                if (this.tableData2.length === 0) {
                    this.$message.error('日期(小时)维度没有数据可导出')
                    return
                }
                this.$refs.xTable3.exportData({
                    filename: '日期(小时)维度',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.tableData2
                })
            }
        },

        // 查询按钮
        queryButton() {
            if (this.activeName === 'first') {
                this.GetOeeReport() //日期维度稼动率
            } else if (this.activeName === 'second') {
                this.GetOeeReport1() //设备维度
            } else if (this.activeName === 'third') {
                this.GetOeeReport2() //时间(小时)维度
            }
        },
        changeData(val) {
            this.GetOeeReport()
        },

        // 获取日期稼动率
        GetOeeReport() {
            this.loading = true
            let params = {
                type: 'DATE_OEE_NEW',
                condition: `ST:${this.dataValue[0]};ET:${this.dataValue[1]};WN:ZK;DT:${this.checkDate};DN:${this.device}`
            }
            GetOeeReport(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas
                    const chart = this.$refs.chart;
                    if (chart) {
                        console.log(this.$echarts);
                        const myChart = this.$echarts.init(chart);
                        let option = {
                            title: {
                                text: '日期维度',
                                left: 'center'
                            },

                            tooltip: {
                                trigger: 'axis'
                            },

                            legend: {
                                data: ['全天', '晚班', '白班'],
                                orient: 'vertical',
                                y: 'center',
                                x: 'right'
                            },
                            grid: {
                                left: '3%',
                                right: '15%',
                                bottom: '3%',
                                containLabel: true
                            },

                            xAxis: {
                                type: 'category',
                                data: res.data.Datas.map(item => item.CX_NAME),
                                boundaryGap: false
                            },

                            yAxis: {
                                type: 'value',
                                scale: true,
                                axisTick: {
                                    show: false
                                },
                                splitLine: {
                                    show: true
                                }
                            },


                            series: [
                                {
                                    name: '全天',
                                    data: res.data.Datas.map(item => item.CY_VALUE3),
                                    type: 'line',
                                    //smooth: true,
                                    symbol: "none",
                                    itemStyle: {
                                        normal: {
                                            color: 'black',
                                            lineStyle: {
                                                color: 'black'
                                            }
                                        }
                                    },
                                },

                                {
                                    name: '晚班',
                                    type: 'line',
                                    data: res.data.Datas.map(item => item.CY_VALUE2),
                                    symbol: "none",
                                },

                                {
                                    name: '白班',
                                    type: 'line',
                                    data: res.data.Datas.map(item => item.CY_VALUE1),
                                    symbol: "none",
                                },

                            ],

                        };
                        myChart.setOption(option)
                        setTimeout(() => {
                            //由于网格布局拖拽放大缩小图表不能自适应，这里设置一个定时器使得echart加载为一个异步过程
                            this.$nextTick(() => {
                                myChart.resize();
                            });


                        }, 0);
                    }
                    this.loading = false
                }
            })
        },

        // 获取设备稼动率
        GetOeeReport1() {
            this.loading1 = true
            let params = {
                type: 'MACHINE_OEE_NEW',
                condition: `ST:${this.getTime(this.dataValue1[0])};ET:${this.getTime(this.dataValue1[1])};WN:ZK;DT:${this.checkDate};DN:${this.device1}`
            }
            GetOeeReport(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData1 = res.data.Datas
                    const chart1 = this.$refs.chart1;
                    if (chart1) {
                        console.log(this.$echarts);
                        const myChart1 = this.$echarts.init(chart1);
                        let option = {
                            title: {
                                text: '设备维度',
                                left: 'center'
                            },

                            tooltip: {
                                trigger: 'axis'
                            },

                            legend: {
                                data: ['晚班', '白班'],
                                orient: 'vertical',
                                y: 'center',
                                x: 'right'
                            },
                            grid: {
                                left: '3%',
                                right: '15%',
                                bottom: '3%',
                                containLabel: true
                            },

                            xAxis: {
                                type: 'category',
                                data: res.data.Datas.map(item => item.CX_NAME),
                                boundaryGap: false,
                                axisLabel: {
                                    rotate: 90, // 设置旋转角度
                                    interval: 1 // 设置标签全部显示
                                }
                            },

                            yAxis: {
                                type: 'value',
                                scale: true,
                                axisTick: {
                                    show: false
                                },
                                splitLine: {
                                    show: true
                                },
                                min: 0,   // 设置纵坐标轴的最小值
                                max: 100, // 设置纵坐标轴的最大值
                            },


                            series: [
                                {
                                    name: '晚班',
                                    type: 'bar',
                                    data: res.data.Datas.map(item => item.CY_VALUE2),
                                    symbol: "none",
                                },

                                {
                                    name: '白班',
                                    type: 'bar',
                                    data: res.data.Datas.map(item => item.CY_VALUE1),
                                    symbol: "none",
                                },

                            ],

                        };
                        myChart1.setOption(option)
                        setTimeout(() => {
                            //由于网格布局拖拽放大缩小图表不能自适应，这里设置一个定时器使得echart加载为一个异步过程
                            this.$nextTick(() => {
                                myChart1.resize();
                            });


                        }, 0);
                    }
                    this.loading1 = false
                }
            })
        },

        // 日期小时维度
        GetOeeReport2() {
            this.loading2 = true
            let params = {
                type: 'HOURS_OEE_NEW',
                condition: `ST:${this.getTime(this.dataValue2[0])};ET:${this.getTime(this.dataValue2[1])};WN:ZK;DT:${this.checkDate};DN:${this.device2}`
            }
            GetOeeReport(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData2 = res.data.Datas
                    const chart2 = this.$refs.chart2;
                    if (chart2) {
                        console.log(this.$echarts);
                        const myChart2 = this.$echarts.init(chart2);
                        let option = {
                            title: {
                                text: '日期(小时)维度',
                                left: 'center'
                            },

                            tooltip: {
                                trigger: 'axis'
                            },

                            legend: {
                                data: ['时间',],
                                orient: 'vertical',
                                y: 'center',
                                x: 'right'
                            },
                            grid: {
                                left: '3%',
                                right: '15%',
                                bottom: '3%',
                                containLabel: true
                            },

                            xAxis: {
                                type: 'category',
                                data: res.data.Datas.map(item => item.CX_NAME),
                                boundaryGap: true,

                            },

                            yAxis: {
                                type: 'value',
                                scale: true,
                                axisTick: {
                                    show: false
                                },
                                splitLine: {
                                    show: true
                                }
                            },


                            series: [
                                {
                                    name: '时间',
                                    type: 'bar',
                                    data: res.data.Datas.map(item => item.CY_VALUE1),
                                    symbol: "none",
                                },
                            ],
                        };
                        myChart2.setOption(option)
                        setTimeout(() => {
                            //由于网格布局拖拽放大缩小图表不能自适应，这里设置一个定时器使得echart加载为一个异步过程
                            this.$nextTick(() => {
                                myChart2.resize();
                            });


                        }, 0);
                    }
                    this.loading2 = false
                }
            })
        },


        // 获取设备
        GetWcInfo() {
            GetWcInfo({ type: 'ZK' }).then(res => {
                if (res.code == 200 && res.data.Success) {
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
            if (this.timeDate === '08:00:00') {
                this.dataValue[0] = moment().add(-1, 'days').format(`YYYY-MM-DD`)
                this.dataValue[1] = moment().format(`YYYY-MM-DD`)
                this.dataValue1[0] = moment().format(`YYYY-MM-DD ${this.timeDate}`)
                this.dataValue1[1] = `${Y}-${M}-${D} ${this.timeDate === '20:00:00' ? '08:00:00' : '20:00:00'}`
                this.dataValue2[0] = moment().format(`YYYY-MM-DD ${this.timeDate}`)
                this.dataValue2[1] = `${Y}-${M}-${D} ${this.timeDate === '20:00:00' ? '08:00:00' : '20:00:00'}`
            } else {
                this.dataValue[0] = moment().add(-1, 'days').format(`YYYY-MM-DD`)
                this.dataValue[1] = moment().format(`YYYY-MM-DD`)
                this.dataValue1[0] = moment().format(`YYYY-MM-DD ${this.timeDate}`)
                this.dataValue1[1] = moment().add(+1, 'days').format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
                this.dataValue2[0] = moment().format(`YYYY-MM-DD ${this.timeDate}`)
                this.dataValue2[1] = moment().add(+1, 'days').format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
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
                Y + '-' + M + '-' + D + ' ' + Hour + ':' + Min + ':' + Second
            return FormattedDateTime;
        },



        //分页
        pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize;
            this.GetAllData()
        },

        reset() {
            this.device = ''
            this.activeName = 'first',
                this.GetOeeReport()
        },

    },
};
</script>
<style lang="scss">
.DrillingRate {
    padding: 5px 10px 0px 10px;
    background: #fff;
    margin: 10px;
    height: calc(100vh - 133px);

    .vxe-table--body-wrapper {
        height: calc(100vh - 355px);
    }

}
</style>