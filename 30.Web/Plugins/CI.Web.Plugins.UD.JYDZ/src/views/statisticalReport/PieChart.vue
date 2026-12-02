<template>
  <div>
    <div ref="chart" style=" height: 300px;"></div>
  </div>
</template>

<script>


export default {
  name: 'PieChart',
  props:['linerData'],
  data(){
    return{
      value:[],
    value1:[],
    value2:[]
    }
  },
  mounted() {
    window.addEventListener('resize',  ()=> {
    // 当前窗口宽度
    this.changeWork()
    })

  },
  methods:{
    changeWork(data){
      this.xAxisData(data?data:this.linerData)
          setTimeout(() => {
            this.getEcharbar()
          }, 500);
    },

    xAxisData(data){
      this.value1=[]
      this.value=[]
      this.value2=[]
      data.forEach(element => {
        this.value.push(element.CWORKSHOP_NAME)
        this.value1.push(element.CACC_NUM)
        this.value2.push(element.CNG_NUM)
      });
    },

    getEcharbar(){
      
      const chart = this.$refs.chart;

if (chart) {
  const myChart = this.$echarts.init(chart);
  //  let chart = echarts.init(this.$refs.chart)
    myChart.setOption({
      title: {
        text: ''
      },
      tooltip: {},
      grid: { // 控制图的大小，调整下面这些值就可以，
	             x: 40,
	             x2: 100,
	             y2: 100,// y2可以控制 X轴跟Zoom控件之间的间隔，避免以为倾斜后造成 label重叠到zoom上
	         },
      xAxis: {
        data: this.value,
        axisLabel: {
      rotate: 45, // 设置标签倾斜角度，单位为度
    },
      },
      legend: {
            itemHeight: "2",
            left: 'center',
          top: 'top'
          },
      yAxis: {},
      series: [{
        name: '合格',
        type: 'line',
        barWidth:20,
        label:{
          normal:{
show:true,
position:'top',

          }
        },
        data: this.value1
      },
    
      {
        name: '不合格',
        type: 'line',
        barWidth:20,
        label:{
          normal:{
show:true,
position:'top',

          }
        },
        data: this.value2
      }]
    })
  }

    }
  }
}
</script>
<style lang="scss">

</style>