<template lang="">
  <div class="temperatureHumidityLineChart">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <span style="color: #333; font-size: 12px">车间：</span>
        <el-select
          filterable
          style="width: 220px; margin: 0 10px"
          size="mini"
          v-model="farm"
          placeholder="请选择车间"
        >
          <el-option
            v-for="(item, index) in product"
            :key="index"
            :label="item.addressName"
            :value="item.addressCode"
          >
          </el-option>
        </el-select>

        <span style="color: #333; font-size: 14px">日期：</span>
        <el-date-picker
          v-model="dateRange"
          size="mini"
          type="daterange"
          value-format="yyyy-MM-dd"
          format="yyyy-MM-dd"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          style="margin: 0 10px"
        >
        </el-date-picker>

        <span style="color: #333; font-size: 14px">时间：</span>
        <el-select
          style="width: 120px; margin: 0 10px"
          size="mini"
          v-model="hourLabel"
          placeholder="请选择时间"
        >
          <el-option
            v-for="hour in hourOptions"
            :key="hour"
            :label="hour"
            :value="hour"
          >
          </el-option>
        </el-select>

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
      <div ref="chart1" class="chart_box"></div>
      <div ref="chart2" class="chart_box"></div>
    </div>
  </div>
</template>
<script>
import { GetWcData, GetLineChartData } from "./Api";
import { getEcharts } from "@/util/echarts";
export default {
  name: "TemperatureHumidityLineChart",
  data() {
    return {
      product: [],
      farm: "", // 车间编码，默认取下拉数据源第一条
      dateRange: [], // 日期区间 [开始, 结束]
      hourLabel: "08:00", // 默认08:00
      hourOptions: [], // 00:00 ~ 23:00
    };
  },
  created() {
    this.initHourOptions();
    this.initDefaultDateRange();
  },
  mounted() {
    this.workShop();
  },
  methods: {
    // 初始化时间下拉：00:00 ~ 23:00
    initHourOptions() {
      const list = [];
      for (let i = 0; i < 24; i++) {
        list.push((i < 10 ? "0" + i : i) + ":00");
      }
      this.hourOptions = list;
    },
    // 默认近一个月（含今天）
    initDefaultDateRange() {
      const end = new Date();
      const start = new Date();
      start.setMonth(start.getMonth() - 1);
      this.dateRange = [this.formatDate(start), this.formatDate(end)];
    },
    formatDate(date) {
      const year = date.getFullYear();
      const month = (date.getMonth() + 1).toString().padStart(2, "0");
      const day = date.getDate().toString().padStart(2, "0");
      return `${year}-${month}-${day}`;
    },
    // 获取车间下拉数据
    workShop() {
      GetWcData().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas || [];
          // 默认选中下拉数据源第一条
          if (this.product.length > 0) {
            this.farm = this.product[0].addressCode;
          }
          // 查询条件加载完毕后，默认查询一次
          this.GetDatas();
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    onSubmit() {
      if (!this.farm) {
        this.$message.warning("请选择车间");
        return;
      }
      if (!this.dateRange || this.dateRange.length !== 2 || !this.dateRange[0] || !this.dateRange[1]) {
        this.$message.warning("请选择日期区间");
        return;
      }
      if (!this.hourLabel) {
        this.$message.warning("请选择时间");
        return;
      }
      this.GetDatas();
    },
    GetDatas() {
      const hour = parseInt(this.hourLabel.split(":")[0], 10);
      const baseParams = {
        addressCode: this.farm,
        startTime: this.dateRange[0],
        endTime: this.dateRange[1],
        hour: hour,
      };

      // 温度
      GetLineChartData({ ...baseParams, jctype: "温度" }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.renderChart(this.$refs.chart1, res.data.Datas, "温度", "单位：摄氏度");
        } else {
          this.$message.error(res.data.Content);
        }
      });

      // 湿度
      GetLineChartData({ ...baseParams, jctype: "湿度" }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.renderChart(this.$refs.chart2, res.data.Datas, "湿度", "单位：%RH");
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    async renderChart(el, data, typeName, unit) {
      if (!el) return;
      // 优先用主应用注入的 echarts，独立运行时按需懒加载（仅独立运行才会走 CDN）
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
      const myChart = echarts.getInstanceByDom(el) || echarts.init(el);

      let dates = [];
      let values = [];
      let addressName = "";

      if (data && data.length > 0) {
        addressName = data[0].addressName || "";
        dates = data.map((item) => item.date);
        values = data.map((item) => {
          const v = parseFloat(item.equipmentValue);
          return isFinite(v) ? v : null;
        });
      }

      // 仅用有效数值计算坐标轴范围，并取整，避免出现 0.000000001 这类超长小数刻度
      const validVals = values.filter((v) => v !== null && isFinite(v));
      const max = validVals.length > 0 ? Math.ceil(Math.max(...validVals)) + 5 : undefined;
      const min = validVals.length > 0 ? Math.floor(Math.min(...validVals)) - 5 : undefined;

      // 温度折线红色，湿度保持青色
      const lineColor = typeName === "温度" ? "#FF0000" : "rgb(1,191,236)";

      const option = {
        title: {
          text: `${addressName ? addressName + "-" : ""}${typeName}日线图（${this.hourLabel}）`,
          left: "center",
          textStyle: {
            fontWeight: "normal",
            fontSize: 16,
          },
        },
        tooltip: {
          trigger: "axis",
        },
        grid: {
          top: 70,
          left: 80,
          right: 40,
          bottom: 55,
          containLabel: false,
        },
        xAxis: {
          type: "category",
          boundaryGap: false,
          data: dates,
          axisLabel: {
            interval: 0,
            rotate: 30,
            fontSize: 12,
            formatter: (value) => {
              // 只显示月份和日期，如 11-01
              return value ? value.slice(5) : value;
            },
          },
          axisLine: {
            show: true,
            lineStyle: { color: "#000", width: 2 },
          },
          axisTick: { show: true },
        },
        yAxis: {
          type: "value",
          name: unit,
          min: min,
          max: max,
          axisTick: { show: true },
          axisLabel: {
            formatter: (value) => {
              const v = Number(value);
              return isFinite(v) ? String(Math.round(v * 100) / 100) : value;
            },
          },
          axisLine: {
            show: true,
            lineStyle: { color: "#000", width: 2 },
          },
          splitLine: { show: false },
        },
        series: [
          {
            name: typeName,
            type: "line",
            smooth: 0.5,
            data: values,
            label: {
              show: true,
              position: "top",
              fontSize: "12",
              color: lineColor,
            },
            itemStyle: { color: lineColor },
          },
        ],
      };

      myChart.setOption(option, true);
      setTimeout(() => {
        this.$nextTick(() => {
          myChart.resize();
        });
      }, 0);
    },
  },
};
</script>
<style lang="scss">
.temperatureHumidityLineChart {
  background: #fff;
  padding: 10px;

  .charts_main {
    height: calc(100vh - 150px);
    box-sizing: border-box;
    margin-top: 10px;
    border-top: 1px solid #eeeeee;
    padding-top: 10px;
    display: flex;
    flex-direction: column;
    gap: 20px;
  }

  .chart_box {
    width: 100%;
    flex: 1 1 0;
    min-height: 0;
  }
}
</style>
