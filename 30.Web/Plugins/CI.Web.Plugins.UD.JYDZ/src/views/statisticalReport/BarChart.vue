<template>
    <div>
      <div ref="chart" style=" height: 300px;"></div>
    </div>
  </template>
  
  <script>

  
  export default {
    name: 'BarChart',
    props:['barData'],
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
        this.changeWork(this.barData)
    })
  
    },
    methods:{
      changeWork(data){
          this.xAxisData(data?data:this.barData)
          setTimeout(() => {
            this.getEcharbar()
          }, 1000);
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
          yAxis: {
            yAxis: {
                type: "value",
                name: "次",
                
              },
          },
          legend: {
              itemHeight: "2",
              left: 'center',
              top: 'top'
          },
          series: [{
            name: '合格(次)',
            type: 'bar',
            data: this.value1,
            barWidth: 20,
            label:{
              normal:{
                show:true,
                position:'top',
              }
            },
          
          },
          {
            name: '不合格(次)',
            type: 'bar',
            data: this.value2,
            barWidth: 20,
            label:{
              normal:{
                show:true,
                position:'top',
              }
            },
            
          }
    ]
    })
    }
  
      }
    }
  }
  </script>
  <style lang="scss">
  
  </style>