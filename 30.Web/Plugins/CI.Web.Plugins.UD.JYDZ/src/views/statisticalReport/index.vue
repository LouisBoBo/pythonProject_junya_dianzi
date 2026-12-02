<template>
  <div style="height: 100%">
    <div :class="isCilent ? 'statisticalReport statisticalReport1' : 'statisticalReport'">
        <vxe-toolbar>
          <template #buttons>
              <el-button 
                  title="刷新" 
                  size="mini" 
                  type="primary" 
                  icon="el-icon-refresh" 
                  @click="onSubmit">
                刷新</el-button>

              <el-button 
                  title="" 
                  size="mini" 
                  type="primary" 
                  icon="el-icon-refresh" 
                  @click="open">
                  {{ flag ? '展开' : '收起' }}</el-button>
          </template>


          <template #tools>
              <div style="margin-right: 20px;width:350px;display:flex;align-items:center">
                  <span style="font-size:12px; widows: 50px;">时间：</span>
                  <el-date-picker 
                      style="width:89%;" 
                      size="mini" 
                      v-model="dataValue" 
                      value-format="yyyy-MM-dd HH:mm:ss"
                      type="datetimerange" 
                      start-placeholder="开始日期" 
                      end-placeholder="结束日期" 
                      :clearable="false" 
                      align="right"
                      :default-time="[
                        timeDate,
                        timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
                      ]">
                  </el-date-picker>
              </div>


              <el-button 
                  title="查询" 
                  size="mini" 
                  type="primary" 
                  icon="el-icon-search" 
                  @click="onSubmit"
                  >
              </el-button>
              <el-button 
                  title="重置" 
                  size="mini" 
                  type="primary" 
                  icon="el-icon-refresh-right" 
                  @click="reset"
              >
              </el-button>
          </template>
        </vxe-toolbar>

        <el-tabs 
            v-loading="loadings" 
            element-loading-text="拼命加载中" 
            element-loading-spinner="el-icon-loading"
            element-loading-background="rgba(0, 0, 0, 0.8)" 
            type="border-card" 
            @tab-click="handleClick"
            v-model="activeName">
          <el-tab-pane label="检验统计数据量" name="first">
            <BarChart   
              :class="flag ? 'show' : ''" 
              :barData="tableData" 
              ref="BarChart" />
            <vxe-toolbar>
              <template #buttons>
                <el-button title="刷新" size="mini" type="primary" icon="el-icon-refresh" @click="export1">
                  导出</el-button>



              </template>


            </vxe-toolbar>
            <div :style="{ height: flag ? 'calc(100vh - 240px)' : 'calc(100vh - 540px)', overflow: 'hidden',flex:1, }">
              <vxe-table 
                  ref="xTable1" border 
                  :loading="loading" 
                  align="center"
                  :row-config="{ isHover: true, isCurrent: true }" 
                  show-overflow 
                  height="100%"
                  keep-source
                  :key=tableIndex
                  :data="tableData"
                  >
                <vxe-column type="seq" width="60" title="序号"> </vxe-column>
                <vxe-column field="CWORKSHOP_NAME" title="车间"></vxe-column>
                <vxe-column field="CACC_NUM" title="合格(次)" sortable></vxe-column>
                <vxe-column field="CNG_NUM" title="不合格(次)" sortable> </vxe-column>
                <vxe-column field="CACTUAL_CHECK_NUM" title="实际次数" sortable></vxe-column>
                <vxe-column field="CREQUIRE_NUM" title="要求次数(白/晚)" sortable></vxe-column>
                <vxe-column field="CCONFORMITY_RATE" title="合格率(%)" sortable></vxe-column>
                <vxe-column field="CMAINTENANCE_NUM" title="点检详情" sortable>
                  <template #default="{ row }">
                    <el-button type="text" size="mini" @click='weihunum(row)'>详情</el-button>
                  </template>
                </vxe-column>
                <vxe-column field="CEXECUTION_RATE" title="点检执行率(%)" sortable></vxe-column>
              </vxe-table>
            </div>

          </el-tab-pane>
          <el-tab-pane label="检验统计合格率" name="second">
            <PieChart :class="flag ? 'show' : ''" ref="PieChart" :linerData="tableData" />
                <vxe-toolbar>
                    <template #buttons>
                        <el-button 
                            title="刷新" 
                            size="mini" 
                            type="primary" 
                            icon="el-icon-refresh" 
                            @click="export2">
                          导出</el-button>
                    </template>
                </vxe-toolbar>
            <div :style="{ height: flag ? 'calc(100vh - 240px)' : 'calc(100vh - 540px)', overflow: 'hidden',flex:1 }">
              <vxe-table ref="xTable2" border :loading="loading" align="center"
                :row-config="{ isHover: true, isCurrent: true }" show-overflow keep-source :data="tableData"
                height="100%">
                <vxe-column field="CWORKSHOP_NAME" title="车间" sortable>
                </vxe-column>

                <vxe-column field="CACC_NUM" title="合格(次)" sortable>
                </vxe-column>
                <vxe-column field="CNG_NUM" title="不合格(次)" sortable> </vxe-column>

                <vxe-column field="CACTUAL_CHECK_NUM" title="实际次数" sortable>

                </vxe-column>

                <vxe-column field="CREQUIRE_NUM" title="要求次数(白/晚)" sortable>
                
                </vxe-column>
                <vxe-column field="CMAINTENANCE_NUM" title="维护次数" sortable>


                </vxe-column>
                <vxe-column field="CCONFORMITY_RATE" title="合格率(%)" sortable>
                </vxe-column>
                <vxe-column field="CEXECUTION_RATE" title="点检执行率(%)" sortable>
                </vxe-column>

              </vxe-table>
            </div>


          </el-tab-pane>

        </el-tabs>

        <vxe-modal v-model="showModal" v-if="showModal" width="1000" title="详情">
            <template #default>
        
              <vxe-table 
              ref="xTable" 
                border 
                      :loading="loading1"
                      align="center"
                    :row-config="{ isHover: true, isCurrent: true }"
                    show-overflow keep-source
                      :data="tableData1"
                    >
                    <vxe-column type="seq" width="60" title="序号"> </vxe-column>
                    <vxe-column field="CWC_PROCESS_NAME" min-width="80" title="车间名称" >
                    </vxe-column>

                    <vxe-column field="CWC_NAME" min-width="100" title="设备编码" >
                    </vxe-column>
                    <vxe-column field="CWC_NO" min-width="100" title="设备名称" > </vxe-column>
                    <vxe-column field="CTASK_NO" min-width="120" title="任务编号" > </vxe-column>
                    <vxe-column field="CTASK_CREATED_TIME" min-width="120" title="执行时间" >
                      <template #default="{ row }">
                      {{ getTime(row.CTASK_CREATED_TIME) }}
                      </template>
                      
                    </vxe-column>
                    <vxe-column field="CEMPOLYEE_NAME" min-width="80" title="点检人" > </vxe-column>
                    <vxe-column field="CTASK_TYPE" min-width="100" title="任务类别" > </vxe-column>
                    </vxe-table>

              <div style="text-align: right; margin-top: 10px; margin-right: 20px">
              
                <vxe-button type="reset" @click="cancel" style="text-align: right"
                  >关闭</vxe-button
                >
              </div>
            </template>
        </vxe-modal>


    </div>

  </div>
</template>
<script>
import PieChart from "./PieChart.vue";
import BarChart from './BarChart.vue'
import {
  GetWaitingTasks,
  GetExecutedTaskList,
} from "./Api";
import moment from "moment";
import { getCookie} from "@/util/setStore";
export default {
  name: "statisticalReport",
  components: {
    PieChart,
    BarChart
  },
  data() {

    return {
      showModal:false,
      loading1:true,
      tableData1:[],
      flag: true,
      loadings: true,
      tableData: [],
      dataValue: [],
      activeName: 'first',
      loading: true,
      tableIndex:1,
      // formData: {
      //   Date: [new Date(new Date().getFullYear(), new Date().getMonth(), 1),  new Date()],
      // },


    };
  },
  computed: {
    timeDate() {
      let timeDate = new Date();
      let Y = timeDate.getFullYear();
      let H = timeDate.getHours();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();
      M = M < 10 ? "0" + M : M;
      D = D < 10 ? "0" + D : D;
      if (H >= 8 && H < 20) {
        return '08:00:00';
      } else {
        return '20:00:00';
      }
    },

    isCilent() {
      return getCookie("client") ? true : false;
    },


  },

  mounted() {

  },
  created() {
    this.setTimeValue()
    this.GetWaitingTasks()

  },
  methods: {
    weihunum(row){
      const params={
        wcId:row.CID,
        condition:'',
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex:1,
        pageSize:10000,
      }
      GetExecutedTaskList(params).then(res=>{
        if(res.code==200&&res.data.Success){
           this.tableData1=res.data.Datas
           this.showModal=true
        }else{
          this.$message.error(res.data.Content)
        }
        this.loading1=false
      })
    },
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      // 注意js里面的getMonth是从0开始的
      let FormattedDateTime =
        dateString.getFullYear() +
        "-" +
        (dateString.getMonth() + 1) +
        "-" +
        dateString.getDate() +
        " " +
        dateString.getHours() +
        ":" +
        dateString.getMinutes() +
        ":" +
        dateString.getSeconds();
      return FormattedDateTime;
    },
    cancel(){
      this.showModal=false
    },
    open() {
      this.flag = !this.flag
      this.tableIndex += 1
      setTimeout(() => {
        if (this.activeName == 'first') {
    
            this.$refs.BarChart.changeWork(this.tableData)
          } else {
            console.log(this.tableData);
            this.$refs.PieChart.changeWork(this.tableData)
          }    
      }, 1000);
    },
    handleChange(val) {

    },
    // 导出
    export1() {
      this.$refs.xTable1.exportData({ type: 'xlsx' })
    },

    export2() {
      this.$refs.xTable2.exportData({ type: 'xlsx' })
    },

    reset() {
      this.setTimeValue()
      this.$set(this.dataValue)
      // this.formData.Date= [new Date(new Date().getFullYear(), new Date().getMonth(), 1),  new Date()],
      this.GetWaitingTasks()
    },


    setTimeValue() {
       // 获取当前日期和时间
        let currentDate = moment();

      // 获取年、月、日、小时
      let Y = currentDate.year();
      let M = currentDate.month() + 1; // month() 返回的是从 0 开始的月份
      let D = currentDate.date();
      let H = currentDate.hour();

      // 格式化月份和日期
      M = M < 10 ? `0${M}` : M.toString();
      D = D < 10 ? `0${D}` : D.toString();

      // 判断时间点
      if (this.timeDate === '08:00:00') {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${M}-${D} 20:00:00`;
      } else {
        // 使用 moment.js 来计算下一天的日期
        let nextDay = currentDate.clone().add(1, 'days');
        let nextDayMonth = nextDay.month() + 1;
        let nextDayDate = nextDay.date();

        // 格式化下一天的月份和日期
        nextDayMonth = nextDayMonth < 10 ? `0${nextDayMonth}` : nextDayMonth.toString();
        nextDayDate = nextDayDate < 10 ? `0${nextDayDate}` : nextDayDate.toString();

        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 08:00:00`;
      }
    },


    GetWaitingTasks() {
      let params = {
        parentWcNo: '',
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: 1,
        pageSize: 100000,
      };

      GetWaitingTasks(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.loadings = false
          this.loading = false;
          if (this.activeName == 'first') {
            this.$refs.BarChart.changeWork(this.tableData)
          } else {
            console.log(this.tableData);
            this.$refs.PieChart.changeWork(this.tableData)
          }

        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
        this.loadings = false
      });
    },

    onSubmit() {
      this.loadings = true
      this.GetWaitingTasks()
    },

    handleClick() {
      if (this.activeName == 'first') {
        this.$refs.BarChart.changeWork(this.tableData)
      } else {
        this.$refs.PieChart.changeWork(this.tableData)

      }
    }

  },
};
</script>
<style lang="scss">
.statisticalReport {

  padding: 0px 10px 10px 10px;

  // height: calc(100vh - 126px);
  .el-tabs--border-card {
    height: calc(100vh - 162px);
  }

  background: #fff;

  .vxe-table--body-wrapper {
    height: calc(100vh - 350px);
  }

  .vxe-toolbar {
    padding: 0;
  }

  .show {
    height: 0;
  }
}

.statisticalReport1 {
  .vxe-table--body-wrapper {
    height: calc(100vh - 476px);

  }

}
</style>
