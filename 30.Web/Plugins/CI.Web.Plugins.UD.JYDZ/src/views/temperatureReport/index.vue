<template lang="">
  <div class="temperatureReport">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <span style="color: #333; font-size: 12px">车间：</span>
        <el-select
        
          filterable
          style="width: 180px; margin: 0 10px"
          size="mini"
          v-model="farm"
        >
          <el-option
            v-for="(item, index) in product"
            :key="index"
            :label="item.addressName"
            :value="item.addressCode"
          >
          </el-option>
        </el-select>
        <span style="color: #333; font-size: 14px">日期:</span>
        <el-date-picker
          v-model="value1"
          size="mini"
          type="date"
          value-format="yyyy-MM-dd"
        
        >
        </el-date-picker>&nbsp;
        <vxe-button
          size="mini"
          @click="prevDay"
        >上一天</vxe-button>&nbsp;
        <vxe-button
          size="mini"
          @click="nextDay"
        >下一天</vxe-button>&nbsp;
        <vxe-button
          status="primary"
          size="mini"
          icon="el-icon-search"
          @click="onSubmit"
          >查询</vxe-button
        >
      </template>
</vxe-toolbar>
<div class="charts_main">
  <div ref="chart1" style="width: 100%; height: 50%"></div>
  <div ref="chart2" style="width: 100%; height: 50%"></div>
</div>
</div>
</template>
<script>
import { GetWcData, GetDatas, GetAllDatas } from "./Api";
import { getEcharts } from "@/util/echarts";
export default {
  name: "temperatureReport",
  data() {
    return {
      condition: "",
      product: [],
      farm: "",
      value1: []
    };
  },

  created() { },
  mounted() {
    this.value1 = this.getDateMinusSevenDays(0)

    this.workShop();
  },
  methods: {
    GetDatas() {
      const params = {
        addressCode: this.farm,
        timesDate: this.value1,
        jctype:'温度',
      }
      const params1 = {
        addressCode: this.farm,
        timesDate: this.value1,
        jctype:'湿度',
      }
      GetDatas(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.get_chart1(res.data.Datas)
          // this.get_chart2(res.data.Datas)
        } else {
          this.$message.error(res.data.Content)
        }
      })
      GetDatas(params1).then(res => {
        if (res.code == 200 && res.data.Success) {
          // this.get_chart1(res.data.Datas)
          this.get_chart2(res.data.Datas)
        } else {
          this.$message.error(res.data.Content)
        }
      })
    },
    workShop() {
      GetWcData().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    onSubmit() {
      if (!this.farm) {
        this.$message.warning('请选择车间')
        return
      }
      this.GetDatas()
    },
    prevDay() {
      const date = new Date(this.value1)
      date.setDate(date.getDate() - 1)
      this.value1 = this.formatDate(date)
      this.onSubmit()
    },
    nextDay() {
      const date = new Date(this.value1)
      date.setDate(date.getDate() + 1)
      this.value1 = this.formatDate(date)
      this.onSubmit()
    },
    formatDate(date) {
      const year = date.getFullYear()
      const month = (date.getMonth() + 1).toString().padStart(2, '0')
      const day = date.getDate().toString().padStart(2, '0')
      return `${year}-${month}-${day}`
    },
    async get_chart1(data) {
      const chart = this.$refs.chart1;
      let echarts;
      try {
        echarts = await getEcharts(this.$echarts);
      } catch (e) {
        this.$message.error("图表库加载失败");
        return;
      }
      if (!echarts) {
        this.$message.error("图表库未加载，无法渲染图表");
        return;
      }
      var myChart = echarts.init(chart);
      // var myChart = echarts.init(chart);
      
      // 数据处理
      let times = []
      let equipmentValue = []
      let equipmentMax = []
      let equipmentMin = []
      let specMax = []
      let specMin = []

      if (data && data.length > 0) {
        times = data.map(item => item.times)
        equipmentValue = data.map(item => item.equipmentValue)
        equipmentMax = data.map(item => item.equipmentMax)
        equipmentMin = data.map(item => item.equipmentMin)
        specMax = data.map(item => item.specMax)
        specMin = data.map(item => item.specMin)
      }

      let max = Math.max(...equipmentMax, ...specMax) + 5
      let min = Math.min(...equipmentMin, ...specMin) - 5

      var option = {
        title: {
          text: `${data[0]?.addressName || ''}-温度报表`,
          left: "45%",
          textStyle: {
            fontWeight: 'normal',
            fontSize: 28
          }
        },
        legend: {
          top: '10%',
          data: ['温度', '温度报警上限', '温度报警下限', '温度预警上限', '温度预警下限'],
          textStyle: {
            fontSize: 14
          },
          itemWidth: 25,
          itemHeight: 14,
          itemGap: 30,
        },
        tooltip: {
          trigger: "axis"
        },
        grid: {
          top: '25%',
          left: '2%',
          right: '2%',
          bottom: '2%',
          containLabel: true
        },
        xAxis: {
          type: "category",
          boundaryGap: false,
          data: times,
          axisLabel: {
            interval: 0,
            rotate: 0,
            fontSize: 16
          },
          axisLine: { // 添加 axisLine 配置
            show: true, // 显示 Y 轴实线
            lineStyle: {
                color: '#000', // 设置线条颜色
                width: 2 // 设置线条宽度
            }
          },
          axisTick: {
            show: true
          }
        },
        yAxis: {
          type: 'value',
          name: '单位：摄氏度',
          min: min,
          max: max,
          interval: 4,
          axisTick: {
            show: true
          },
          axisLine: { // 添加 axisLine 配置
            show: true, // 显示 Y 轴实线
            lineStyle: {
                color: '#000', // 设置线条颜色
                width: 2 // 设置线条宽度
            }
          },
          splitLine: {
            show: false
          }
        },
        series: [
          {
            name: "温度",
            type: "line",
            smooth: 0.5,
            data: equipmentValue,
            label: {
              show: true,
              position: 'top',
              fontSize: '12',
              color: 'rgb(1,191,236)'
            },
            itemStyle: {
              normal: {
                color: 'rgb(1,191,236)'
              }
            }
          },
          {
            name: "温度报警上限",
            type: "line",
            data: specMax,
            itemStyle: {
              normal: {
                color: "#F00000",
                lineStyle: {
                  width: 2,
                  type: 'solid'
                }
              }
            }
          },
          {
            name: "温度报警下限",
            type: "line",
            data: specMin,
            itemStyle: {
              normal: {
                color: "#F00000",
                lineStyle: {
                  width: 2,
                  type: 'solid'
                }
              }
            }
          },
          {
            name: "温度预警上限",
            type: "line",
            data: equipmentMax,
            itemStyle: {
              normal: {
                color: "#F1CA04",
                lineStyle: {
                  width: 2,
                  type: 'solid'
                }
              }
            }
          },
          {
            name: "温度预警下限",
            type: "line",
            data: equipmentMin,
            itemStyle: {
              normal: {
                color: "#F1CA04",
                lineStyle: {
                  width: 2,
                  type: 'solid'
                }
              }
            }
          }
        ]
      };

      option && myChart.setOption(option);
    },
    async get_chart2(data) {
      const chart = this.$refs.chart2;
      let echarts;
      try {
        echarts = await getEcharts(this.$echarts);
      } catch (e) {
        this.$message.error("图表库加载失败");
        return;
      }
      if (!echarts) {
        this.$message.error("图表库未加载，无法渲染图表");
        return;
      }
      var myChart = echarts.init(chart);
      // var myChart = echarts.init(chart);
      

      // 数据处理
      let times = []
      let equipmentValue = []
      let equipmentMax = []
      let equipmentMin = []
      let specMax = []
      let specMin = []

      if (data && data.length > 0) {
        times = data.map(item => item.times)
        equipmentValue = data.map(item => item.equipmentValue)
        equipmentMax = data.map(item => item.equipmentMax)
        equipmentMin = data.map(item => item.equipmentMin)
        specMax = data.map(item => item.specMax)
        specMin = data.map(item => item.specMin)
      }
      
      let max = Math.max(...equipmentMax, ...specMax) + 5
      let min = Math.min(...equipmentMin, ...specMin) - 5

      var option = {
        title: {
          text: `${data[0]?.addressName || ''}-湿度报表`,
          left: "45%",
          textStyle: {
            fontWeight: 'normal',
            fontSize: 28
          }
        },
        legend: {
          top: '10%',
          data: ['湿度', '湿度报警上限', '湿度报警下限', '湿度预警上限', '湿度预警下限'],
          textStyle: {
            fontSize: 14
          },
          itemWidth: 25,
          itemHeight: 14,
          itemGap: 30,
        },
        tooltip: {
          trigger: "axis"
        },
        grid: {
          top: '25%',
          left: '2%',
          right: '2%',
          bottom: '2%',
          containLabel: true
        },
        xAxis: {
          type: "category",
          boundaryGap: false,
          data: times,
          axisLabel: {
            interval: 0,
            rotate: 0,
            fontSize: 16
          },
          axisLine: { // 添加 axisLine 配置
            show: true, // 显示 Y 轴实线
            lineStyle: {
                color: '#000', // 设置线条颜色
                width: 2 // 设置线条宽度
            }
          },
          axisTick: {
            show: true
          }
        },
        yAxis: {
          type: 'value',
          name: '单位：%RH',
          min: min,
          max: max,
          interval: 4,
          axisTick: {
            show: true
          },
          axisLine: { // 添加 axisLine 配置
            show: true, // 显示 Y 轴实线
            lineStyle: {
                color: '#000', // 设置线条颜色
                width: 2 // 设置线条宽度
            }
          },
          splitLine: {
            show: false
          }
        },
        series: [
          {
            name: "湿度",
            type: "line",
            smooth: 0.5,
            data: equipmentValue,
            label: {
              show: true,
              position: 'top',
              fontSize: '12',
              color: 'rgb(1,191,236)'
            },
            itemStyle: {
              normal: {
                color: 'rgb(1,191,236)'
              }
            }
          },
          {
            name: "湿度报警上限",
            type: "line",
            data: specMax,
            itemStyle: {
              normal: {
                color: "#F00000",
                lineStyle: {
                  width: 2,
                  type: 'solid'
                }
              }
            }
          },
          {
            name: "湿度报警下限",
            type: "line",
            data: specMin,
            itemStyle: {
              normal: {
                color: "#F00000",
                lineStyle: {
                  width: 2,
                  type: 'solid'
                }
              }
            }
          },
          {
            name: "湿度预警上限",
            type: "line",
            data: equipmentMax,
            itemStyle: {
              normal: {
                color: "#F1CA04",
                lineStyle: {
                  width: 2,
                  type: 'solid'
                }
              }
            }
          },
          {
            name: "湿度预警下限",
            type: "line",
            data: equipmentMin,
            itemStyle: {
              normal: {
                color: "#F1CA04",
                lineStyle: {
                  width: 2,
                  type: 'solid'
                }
              }
            }
          }
        ]
      };

      option && myChart.setOption(option);
    },
    getDateMinusSevenDays(value) {
      const date = new Date();
      date.setDate(date.getDate() - value);
      const year = date.getFullYear();
      const month = (date.getMonth() + 1).toString().padStart(2, '0');
      const day = date.getDate().toString().padStart(2, '0');
      return `${year}-${month}-${day}`;
    }
  },
};
</script>
<style lang="scss">
.temperatureReport {
  background: #fff;
  padding: 10px;

  .charts_main {
    height: calc(100vh - 150px);
    box-sizing: border-box;
    margin-top: 10px;
    border-top: 1px solid#eeeeee;
    padding-top: 10px;
  }
}
</style>
