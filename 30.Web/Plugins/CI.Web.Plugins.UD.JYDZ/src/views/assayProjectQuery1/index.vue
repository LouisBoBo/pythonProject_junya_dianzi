<template lang="">
  <div :class="isCilent ? 'assayProjectQuery1 assayProjectQuery11' : 'assayProjectQuery1'">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display: flex;justify-content: flex-start;align-items: center; flex-wrap: wrap;">       
          <div style="display:flex;align-items:center;padding: 1vh 0">
              <span>工作中心：</span>
              <el-select
                  @focus="remoteGetWcLikeData('')"
                  :filter-method="remoteGetWcLikeData" 
                  placeholder="请选择工作中心"
                  filterable
                  clearable
                  style="width: 60%"
                  v-model="workCenter"
                  size="mini"
              >
                <el-option
                    v-for="item in workCenterTemp"
                    :key="item.CID"
                    :label="item.CWC_NAME"
                    :value="item.CID"
                >
                </el-option>
              </el-select>
          </div>
          <div style="display:flex;align-items:center;padding: 1vh 0">
              <span style="margin-right:4px;">班次: </span>
              <el-select 
                  clearable
                  v-model="classes"
                  style="width: 70%" 
                  filterable placeholder="请选择班次" 
                  size="small"
                >
                  <el-option
                      v-for="(item,index) in classOption"
                      :key="index"
                      :label="item.value"
                      :value="item.value">
                  </el-option>
              </el-select>
          </div>
          <div style="display:flex;align-items:center;padding: 1vh 0">
              <span>药水缸：</span>
              <el-select
                  :filter-method="getMedicineByValue"
                  @focus="getMedicineByValue('')"
                  @change="getTestItem"
                  filterable
                  clearable
                  style="width: 70%"
                  size="mini"
                  v-model="medicine"
              >
                <el-option
                    v-for="item in allMedicine"
                    :key="item.CID"
                    :label="item.CMEDICINE_TANK_NAME"
                    :value="item.CID"
                >
                </el-option>
              </el-select>
          </div>
          <div style="display:flex;align-items:center;padding: 1vh 0">
              <span>化验项目：</span>
              <el-select
                  clearable
                  filterable
                  placeholder="请选择化验项目"
                  style="width: 70%"
                  size="mini"
                  v-model="testItems"
                >
                <el-option
                    v-for="item in testOptions"
                    :key="item.CID"
                    :label="item.CTEMPLATE_ITEM_NAME"
                    :value="item.CTEMPLATE_ITEM_NAME"
                >
                </el-option>
              </el-select>              
          </div>
          <div style="display:flex;align-items:center;padding: 1vh 0">
              <span>化验结果：</span>
              <el-select
                  filterable
                  clearable
                  style="width: 60%"
                  size="mini"
                  v-model="result"
              >
                <el-option
                    v-for="item in allResult"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                >
                </el-option>
              </el-select>
          </div>
        
        </div>
      </template>
          
    </vxe-toolbar>
    <vxe-toolbar class="toolbarCla" ref="xToolbar" custom>
      <template #tools>
       <div style="display:flex">    
          <div style="display:flex;align-items:center;margin-left: 20px;padding: 1vh 0 ">
            <span>时间：</span>
            <el-date-picker
              style="width:84%;"
              size="mini"
              value-format="yyyy-MM-dd HH:mm:ss"
              v-model="dataValue"
              type="datetimerange"
              align="right"
              :default-time="[timeDate, timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
              ]">
          </el-date-picker>
          </div>
          <div style="margin-right: 20px; display: flex;padding: 1vh 0">
            <vxe-button
              size="mini"
              status="primary"
              content="查询"
              @click="queryButton"
              icon="el-icon-search"
            ></vxe-button>
            <vxe-button
              status="info"
              content="重置"
              @click="reset"
              icon="el-icon-refresh-right"
              size="mini"
            ></vxe-button>
            <vxe-button     
              size="mini"
              icon="el-icon-upload"   
              @click="exportAllDataEvent"  
            >导出</vxe-button>
          </div>
        </div>
      </template>
    </vxe-toolbar>
    <!-- 表单 -->

      <vxe-table border ref="xTable1" 
            resizable
            :loading="loading"
            show-overflow
            resizable
            :export-config="{}"
            @cell-dblclick="handleTableRow"
            :row-config="{isHover: true, isCurrent:true}"
            :data="tableData" >
            <vxe-column sortable 
            title="工作中心编码" 
            field="CWC_NO" 
            width="130" 
            fixed="left">
              <template #default="{row}">
                <span>{{row.CWC_NO}}</span>
              </template>
          </vxe-column>
         

            <vxe-column sortable 
            field="CWC_NAME" 
            title="工作中心名称" 
            width="130" 
            fixed="left"> 
              <template #default="{row}">
                <span>
                  {{row.CWC_NAME}}
                </span>
              </template>
          </vxe-column>

          <vxe-column sortable 
            field="CMEDICINE_TANK_NO" 
            title="药水缸编码" 
            width="120">
              <template #default="{row}">
                <span>
                  {{row.CMEDICINE_TANK_NO}}
                </span>
              </template>
          </vxe-column>
          <vxe-column sortable 
              field="CMEDICINE_TANK_NAME" 
              title="药水缸名称" 
              width="180">
                <template #default="{row}">
                  <span>
                    {{row.CMEDICINE_TANK_NAME}}
                  </span>
                </template>
          </vxe-column>
          <vxe-column sortable 
              field="CTEMPLATE_ITEM_NAME" 
              title="化验项目" 
              width="120">
                <template #default="{row}">
                  <span>
                    {{row.CTEMPLATE_ITEM_NAME}}
                  </span>
                </template>
          </vxe-column>
          <vxe-column sortable 
              field="CINPUT_VALUE" 
              title="化验值" 
              width="100">
                <template #default="{row}">
                  <span  :style="{color:row.CRESULTSTATUS == 0 ? '' : (row.CRESULTSTATUS == 1 ? 'orange' : row.CRESULTSTATUS == 2 ? 'red' :'')}">
                    {{row.CINPUT_VALUE}}
                  </span>
                </template>
          </vxe-column>

          <vxe-column sortable  
            title="复测值" 
            field="CRETEST_VALUE" 
            width="100">
              <template #default="{row}">
                  <span  :style="{color:row.CRESULTSTATUS == 0 ? '' : (row.CRESULTSTATUS == 1 ? 'orange' : row.CRESULTSTATUS == 2 ? 'red' :'')}">
                    {{row.CRETEST_VALUE}}
                  </span>
                </template>
          </vxe-column>
          <vxe-column sortable  
              title="管控范围" 
              width="120" 
              field="CSTANDARD_MIN_VALUE">
                <template #default="{ row }">
                    <span>
                      {{ row.CALARM_MIN_VALUE }}-{{ row.CALARM_MAX_VALUE }}
                      </span>
              </template>
          </vxe-column>
          <vxe-column sortable 
              field="CALARM_MIN_VALUE" 
              title="工艺范围" 
              width="120">
              <template #default="{ row }">
                <span>
                  {{row.CSTANDARD_MIN_VALUE}}-{{row.CSTANDARD_MAX_VALUE}}
                </span>
            </template>
          </vxe-column>

          <vxe-column sortable  
            title="补加量" 
            field="CREPLENISHMENT" 
            width="100">
              <template #default="{row}">
                  <span>
                    {{row.CREPLENISHMENT}}
                  </span>
                </template>
          </vxe-column>
          <vxe-column sortable 
              field="CRESULT" 
              title="化验结果" 
              width="120" 
              >
                <template #default="{ row }">
                <span  :style="{color:row.CRESULTSTATUS == 0 ? '' : (row.CRESULTSTATUS == 1 ? 'orange' : row.CRESULTSTATUS == 2 ? 'red' :'')}">{{row.CRETEST_RESULT===0?  '异常': row.CRETEST_RESULT===1?'正常': row.CRESULT == '0' ? '异常' :(row.CRESULT == '1' ? '正常' : '')}}</span>
                </template>
          </vxe-column>


          <vxe-column sortable 
              field="CASSAY_TIME" 
              title="化验时间" 
              width="140">
                  <template #default="{row}">
                      <span>{{ getTime(row.CASSAY_TIME)}}</span>
                  </template>
          </vxe-column>

          <vxe-column sortable 
              field="CSHIFT" 
              title="化验班次" 
              width="120">
                <template #default="{row}">
                  <span>
                    {{row.CSHIFT}}
                  </span>
                </template>
          </vxe-column>
          <vxe-column sortable 
            field="CASSAY_USER_NAME" 
            title="化验员" 
            width="100">
              <template #default="{row}">
                <span>
                  {{row.CASSAY_USER_NAME}}
                </span>
              </template>
          </vxe-column>

          <vxe-column sortable 
              field="CSTART_VALUE" 
              title="始值" 
              width="100">
                <template #default="{row}">
                  <span>
                    {{row.CSTART_VALUE}}
                  </span>
                </template>
          </vxe-column>

          <vxe-column sortable 
              field="CEND_VALUE" 
              title="终值" 
              width="90">
                <template #default="{row}">
                  <span>
                    {{row.CEND_VALUE}}
                  </span>
                </template>
          </vxe-column>
          <vxe-column sortable 
              field="CTITRATION_VALUE" 
              title="滴定值" 
              width="90">
                <template #default="{row}">
                  <span>
                    {{row.CTITRATION_VALUE}}
                  </span>
                </template>
          </vxe-column>
         
          <vxe-column sortable 
              field="CCHECK_USER" 
              title="审核人" 
              width="90">
                <template #default="{row}">
                  <span>
                    {{row.CCHECK_USER}}
                  </span>
                </template>
          </vxe-column>

          <vxe-column sortable 
              field="CCHECK_TIME" 
              title="审核时间" 
              width="140">
                <template #default="{row}">
                  <span>
                    {{getTime(row.CCHECK_TIME)}}
                  </span>
                </template>
          </vxe-column>
          <vxe-column sortable 
              field="CCHECK_STATUS" 
              title="审核状态" 
              width="120"
              fixed='right'
              
              >
                <template #default="{row}">
                  <span>
                    {{row.CCHECK_STATUS == '0' ? '待审核' : (row.CCHECK_STATUS == '1' ? '通过' : '驳回')}}
                  </span>
                </template>
          </vxe-column>
         

          <vxe-column sortable 
              field="CREMARK" 
              title="备注" 
              width="100">
                <template #default="{row}">
                  <span>
                    {{row.CREMARK}}
                  </span>
                </template>
          </vxe-column>
     
         
          <!-- <vxe-column sortable  
              title="操作" 
              width="150" 
              fixed="right">
                <template #default="{ row }">
                
                  <el-button type="text" @click="testBtn(row)">复测</el-button>
                </template>
                
          </vxe-column> -->
        </vxe-table>     
               <!-- 分页 -->
        <vxe-pager
            align="right"
            size="small"
            @page-change="pageChange"
            :current-page.sync="pageParams.currentPage"
            :page-size.sync="pageParams.pageSize"
            :total="pageParams.totalResult"
            :layouts="[
                'PrevJump',
                'PrevPage',
                'JumpNumber',
                'NextPage',
                'NextJump',
                'Sizes',
                'FullJump',
                'Total',
            ]"
            >
        </vxe-pager> 

  
  </div>
</template>
<script>
import {
  GetItemData,
  GetWcLikeData, 
  GetMtLikeData,
  GetAssayItem
} from "./Api";
import { getCookie } from "@/util/setStore";
import debounce from 'lodash/debounce';
import moment from "moment";
export default {
  name: "assayProjectQuery1",
  components: {},
  data() {
    return {
        moment,
        timer: "", //计时器
        workCenter: "", // 打码方式
        medicine: "", 
        result: "-1", 
        allMedicine:[],
        dataValue: [],
        testOptions:[], //化验项目
        CID:'',
        tableData: [],
        testItems:'',
        classes:'',
        classOption:[
            {value:'白班'},
            {value:'晚班'}
        ],
        loading:false,
        pageParams: {
            currentPage: 1,
            pageSize: 10,
            totalResult: 0,
        }, //分页
        workCenterTemp: [], //工作中心      
        allResult: [
            {
              label:'全部',
              value:'-1'
            },{
                label:'异常',
                value:'0'
            },{
                label:'正常',
                value:'1'
            }], //化验结果   
    }
  },
  computed: {
    isCilent() {
     return getCookie("client") ? true : false;
    },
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
watch:{
  tableData: {
    deep: true,
    handler(newValue) {
      let emptyArr =  newValue.filter(item => {
        return  item.CINPUT_VALUE < item.CALARM_MIN_VALUE || item.CINPUT_VALUE > item.CALARM_MAX_VALUE
      })
       this.emptyValueRows = emptyArr.map(item => item.CID)
    }

  },
},
  created() {
      this.setTimeValue()
      this.GetItemData()
      this.GetWcLikeData() // 工作中心
      // this.GetMtLikeData()  //药水缸下拉
      this.GetAssayItem()  //化验项目
      this.result = this.allResult[0].value
  },
  mounted() {},
  methods: {
    handleTableRow(){

    },
    // 模糊搜索药水缸下拉框
    getMedicineByValue: debounce(function(val) {
        if(this.workCenter === '')  return
        let params = {
            wcId:this.workCenter,
            condition:val,
            number:20
        }
        GetMtLikeData(params).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.allMedicine = res.data.Datas
                this.GetAssayItem()
            } else {
                this.$message.error(res.data.Content)
            }
        })
     }, 300),



    getTestItem(val){
      this.GetAssayItem()
    },

    // 获取化验项目
    GetAssayItem(){
      let params = {
        medicineTankId:this.medicine == '' ? '0' : this.medicine
      }
      GetAssayItem(params).then(res=>{
        if(res.code == 200 && res.data.Success){
          this.testOptions = res.data.Datas
        }
      })
    },

    // 药水缸下拉框
    GetMtLikeData(){
       if(this.workCenter === '') return
        let params = {
            wcId:this.workCenter ,
            condition:this.medicine,
            number:20
        }
        GetMtLikeData(params).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.allMedicine = res.data.Datas
            } else {
                this.$message.error(res.data.Content)
            }
        })
    },

    // 模糊搜索工作中心
    remoteGetWcLikeData(val){
        clearTimeout(this.timer);
        setTimeout(() => {
            let params ={
            condition:val,
            number:20
        }
        GetWcLikeData(params).then(res=>{        
            if(res.code == 200 && res.data.Success){
                this.workCenterTemp = res.data.Datas              
            } else {
                this.$message.error(res.data.Content)
            }
        })
        }, 300);
    },

    // 工作中心数据获取
    GetWcLikeData(){
        let params = {
            condition:this.workCenter,
            number:20
        }
        GetWcLikeData(params).then(res=>{        
            if(res.code == 200 && res.data.Success){
                this.workCenterTemp = res.data.Datas              
            } else {
                this.$message.error(res.data.Content)
            }
        })
    },
    // 导出
    exportAllDataEvent(){
      this.loading = true
      let params = {
          wcId:this.workCenter == '' ? 0 : this.workCenter,
          mtId:this.medicine == '' ? 0 : this.medicine,
          result:this.result == '' ? -1 : this.result,
          shift:this.classes,
          itemName:this.testItems,
          startDt:this.dataValue[0],
          endDt:this.dataValue[1],
          pageIndex:1,
          pageSize:this.pageParams.totalResult
        }
      GetItemData(params).then(res=> {
        if(res.code == 200 && res.data.Success){
          res.data.Datas.forEach(item=>{
            if(item.CASSAY_TIME == null){
                item.CASSAY_TIME = ''
            } else {
                item.CASSAY_TIME = this.getTime( item.CASSAY_TIME)
            }
            if(item.CRESULT == '0'){
                item.CRESULT = '异常'
            } else if (item.CRESULT == '1'){
                item.CRESULT = '正常'
            } else {
                item.CRESULT = ''
            }
            item.CALARM_MIN_VALUE = `${item.CALARM_MIN_VALUE}--${item.CALARM_MAX_VALUE}`
            item.CSTANDARD_MIN_VALUE = `${item.CSTANDARD_MIN_VALUE}--${item.CSTANDARD_MAX_VALUE}`
          })
          this.$refs.xTable1.exportData({
                filename: '化验项目',
                type: 'xlsx',
                isHeader: true,
                isFooter: true,
                data: res.data.Datas})
                this.loading = false
        } else {
             this.$message.error(res.data.Content)
        }
      })
         this.loading = false
     },


    // 获取列表数据  
    GetItemData(){
      let params = {
          wcId:this.workCenter == '' ? 0 : this.workCenter,
          mtId:this.medicine == '' ? 0 : this.medicine,
          result:this.result == '' ? -1 : this.result,
          shift:this.classes,
          itemName:this.testItems,
          startDt:this.dataValue[0],
          endDt:this.dataValue[1],
          pageIndex:this.pageParams.currentPage,
          pageSize:this.pageParams.pageSize
        }
      GetItemData(params).then(res => {
        if(res.code == 200 && res.data.Success){
            this.tableData = res.data.Datas     
            this.pageParams.totalResult = res.data.TotalRows
            this.loading = false   
        } else {
            this.$message.error(res.data.Content)
        }
        this.loading = false
      })
    },

    // 时间格式化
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
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`
        this.dataValue[1] = `${Y}-${M }-${D} ${this.timeDate === '20:00:00' ? '08:00:00' : '20:00:00'}`
      } else {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`
        this.dataValue[1] = moment(`${Y}-${M}-${D}`).add(+1,'day').format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
      }
    },

    // 重置
    reset() {
        this.workCenter = ''
        this.medicine = ''
        this.result = ''
        this.setTimeValue()
        this.$set(this.dataValue)
        this.GetItemData()
    },
 
    // 查询按钮
    queryButton() {
        this.loading = true
        this.pageParams.currentPage = 1
        this.GetItemData()
    },

    //  分页
    pageChange(val) {
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetItemData();
    },
  
  },
};
</script>
<style lang="scss">
.assayProjectQuery1 {
    margin-top: 10px;
  .tree_left {
    height: 300px;
    width: 400px;
    overflow-y: auto;
    margin-bottom: 10px;

  }

  .tree_right {
    height: 400px;
    width: 300px;
    overflow-y: auto;
  }

  padding: 5px 10px 0px 10px;
  background: #fff;
  height: calc(100vh - 129px);
  .vxe-table--body-wrapper {
    height: calc(100vh - 407px);
  }
  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .vxe-body--column {
    cursor: move;
    font-size: 12px;
  }

  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }
}
.assayProjectQuery11{
    height: calc(100vh - 29px);
        //用表格高度去撑起
   .vxe-table--body-wrapper {
    height: calc(100vh - 245px);
  }
}
</style>
