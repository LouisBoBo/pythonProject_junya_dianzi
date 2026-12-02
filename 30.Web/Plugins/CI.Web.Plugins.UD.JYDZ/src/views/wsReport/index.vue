<template lang="">
    <div class="wsReport">
      <!-- 表头 -->
      <vxe-toolbar class="toolbarCla" ref="xToolbar">  
        <template #buttons>
         <div style="display:flex;">  
            <div>
              <span>车间：</span>
              <el-select
                clearable
                filterable
                clearable
                placeholder="请选择车间"
                style="width: 70%"
                v-model="framwork"
                size="mini"
                @change="framworkChange"
                @focus="prodCode('')"
                :filter-method="prodCode"
              >
              <el-option
                v-for="item in procedure"
                :key="item.CPARENT_WC_ID"
                :label="item.Name"
                :value="item.CPARENT_WC_ID"
              >
              </el-option>
             </el-select>
            </div> 

            <div>
              <span>模板：</span>
              <el-select
                  :filter-method="filterTemplate"
                  filterable                  
                  style="width: 70%"
                  v-model="working"
                  size="mini"
                  clearable
                  @focus="GetTemplateByWc"
                  placeholder="请选择模板"
                >
                  <el-option
                    v-for="item in templateValue"
                    :key="item.CTEMPLATE_ID"
                    :label="item.CTEMPLATE_NAME"
                    :value="item.CTEMPLATE_ID"
                  >
                  </el-option>
              </el-select>
            </div>
            <div style="display:flex;align-items:center">
            <span>设备：</span>
            <el-select
              :filter-method="getDeviceDataByValue"
              filterable clearable
              style="width: 70%"
              size="mini"
              @focus="GetDataByWc"
              v-model="device"
            >
              <el-option
                v-for="item in equipment"
                :key="item.CWC_ID"
                :label="item.CWC_NAME"
                :value="item.CWC_ID"
              >
              </el-option>
            </el-select>
           </div>

          
              
            <div style="display:flex;align-items:center">
              <span>时间：</span>
              <el-date-picker
                style="width:87%;"
                size="mini"
                v-model="dataValue"
                :picker-options="pickerOptions"
                value-format="yyyy-MM-dd HH:mm:ss"
                type="datetimerange"
                align="right"
                :default-time="[
                  timeDate,
                  timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
                ]"
              >
                </el-date-picker>
            </div>
            <div style="display:flex;align-items:center">
              <el-button type="primary" 
              size="mini" icon="el-icon-caret-left"
              @click="dateLeft"></el-button>
              <el-button type="primary" size="mini" 
              @click="dataRight" icon="el-icon-caret-right"></el-button>
            </div>      
        </div>
        </template>
        <template #tools>
          <div style="margin:0 20px;display:flex;align-items:center">           
              <vxe-button
              size="mini"
                status="primary"
                content="查询"
                icon="el-icon-search" 
                @click="queryButton"
              ></vxe-button>
              <vxe-button status="info" content="重置" @click="reset" size="mini"
              icon="el-icon-refresh-right"></vxe-button>         
              <vxe-button     
                size="mini"
                icon="el-icon-upload"
              @click="exportAllDataEvent"
              >导出</vxe-button>
            </div>
        </template>
      </vxe-toolbar>
      <vxe-toolbar class="toolbarCla" ref="xToolbar">
        <template #buttons>
          <div style="display:flex;align-items:center">
              <span>产品：</span>
              <el-select clearable
              :filter-method="getProductData"
              filterable
              style="width: 70%"
              size="mini"
              v-model="produce"
              >
              <el-option
                v-for="item in product"
                :key="item.CITEM_NO"
                :label="item.CITEM_NO"
                :value="item.CITEM_ID"
              >
              </el-option>
              </el-select>
            </div>
         
          <div style="display:flex;align-items:center">
              <span>工单号：</span>
              <el-select clearable
                :filter-method="getWorkOrder"
                filterable
                style="width:70%"
                size="mini"
                v-model="listCode"
              >
             <el-option
              v-for="item in workOrder"
              :key="item.CSCAN_BARCODE"
              :label="item.CSCAN_BARCODE"
              :value="item.CSCAN_BARCODE"
             >
              </el-option>
             </el-select>
          </div>

          <div style="display:flex;align-items:center">
            <div>
              <span>客户代码：</span>
              <el-input
                      style="width: 180px; margin: 0 10px"
                      size="mini"
                      v-model="keywords"
                      placeholder="请输入客户代码"
                  />
            </div>
          </div>
                    
        </template>
      </vxe-toolbar>
      <!-- 表单 -->
      <vxe-table border
       ref="xTable1" 
       :data="tableData"   
       keep-source 
       :export-config="{}"
       show-overflow
       class="mytable-scrollbar"
    
       resizable
      :row-config="{isHover: true, isCurrent:true}"
       show-footer
       :footer-method="footerMethod"
       :loading="loading">
       <vxe-column
          v-for="(config,index) in tableColumn"
          :key="index"
          :field="config.field"
          :title="config.title"
          :width="config.width"
          :fixed="config.fixed"
          >
        </vxe-column>
          <!-- 分页 -->
      </vxe-table>
      <vxe-pager
        align="right"
        size="small"
        @page-change="pageChange"
        :current-page.sync="pageParams.currentPage"
        :page-size.sync="pageParams.pageSize"
        :total="pageParams.totalResult"
        :page-sizes=[10,15,20,50,100,1000]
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
import {GetTemplateByWc, GetWsLogAll, GetWsWc,workOrder,productCode,GetDataByWc} from "./Api";
import { exportByExcel } from "@/util/common"
import moment from 'moment'
  export default {
    name: "wsReport",
    components: {},
    data() {
      return {
        keywords:'',//搜索关键词
        equipment:[],
        device:'',
        pickerOptions: {
          shortcuts: [{
            text: '早班',
            onClick(picker) {
              let timeDate = new Date();
              let Y = timeDate.getFullYear();
              let M = timeDate.getMonth() + 1;
              let D = timeDate.getDate();
              M = M < 10 ? "0" + M : M;
              D = D < 10 ? "0" + D : D;
              const start = `${Y}-${M}-${D} 08:00:00`
              const end = `${Y}-${M}-${D} 20:00:00`
              picker.$emit('pick', [start, end]);      
            }
          }, {
            text: '晚班',
            onClick(picker) {
              let timeDate = new Date();
              let Y = timeDate.getFullYear();
              let M = timeDate.getMonth() + 1;
              let D = timeDate.getDate();
              M = M < 10 ? "0" + M : M;
              D = D < 10 ? "0" + D : D;
              const start = `${Y}-${M}-${D} 20:00:00`
              const end = `${Y}-${M}-${D - 0 + 1} 08:00:00`
              picker.$emit('pick', [start, end]);  
            }
          }]
        },
        procedure:[],
        loading:false,
        timer: "", //计时器
        produce: '', //产品
        product: [], //产品
        templateValue:[],
        working: '', //
        dataValue:[],
        tableData: [], // 中间表单
        processId:[],
        tableColumn : [],
        framwork:'',
        workOrder:[], //流程卡号
        listCode:'',//流程卡号
        templateId:[],
        pageParams: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        }, //分页     
      };
    },
    computed: {
      timeDate() {
        let timeDate = new Date();
        let Y = timeDate.getFullYear();
        let H = timeDate.getHours();
        let M = timeDate.getMonth() + 1;
        let D = timeDate.getDate();
        // console.log(H, M, D);
        M = M < 10 ? "0" + M : M;
        D = D < 10 ? "0" + D : D;
        if (H >= 8 && H < 20) {
          return '08:00:00';
        } else {
          return '20:00:00';
        }
      },
    },
    created() {
      this.setTimeValue()
      this.GetWsWc(),
      this.orderQuery();  //流程卡号
      this.productCode(); //产品
    },
    mounted() {
       
    },
    methods: {
     
       GetDataByWc() {
        if(this.framwork == '') return
        let params = {
          parentWcId: this.framwork, 
          contition:this.device   
        };
        GetDataByWc(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.equipment = res.data.Datas;
          } else {
            this.$message.error(res.message.msg);
          }
        });
      },
      getDeviceDataByValue(val) {
        if(this.framwork == '') return
        GetDataByWc({
          parentWcId: this.framwork, 
          contition:val  
        }).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.equipment = res.data.Datas;
          } else {
            this.$message.error(res.message.msg);
          }
        });
      },
      dateLeft(){
        this.changeTime(false)
      },
      dataRight(){
        this.changeTime(true)
      },
      changeTime(flag) {
        let startTime = new Date(this.dataValue[0])
        let endTime = new Date(this.dataValue[1])
        let startTimestamp = startTime.getTime()
        let endTimestamp = endTime.getTime()
        let time = 12 * 60 *60 * 1000  //12小时
        // console.log(this.formatTime(startTimestamp + time))
        if(flag) {
          // 后一班次
          this.dataValue = [this.formatTime(startTimestamp + time), this.formatTime(endTimestamp + time)]
        }else {
          // 前一班次
          this.dataValue = [this.formatTime(startTimestamp - time), this.formatTime(endTimestamp - time)]
        }
      },
      formatTime(time) {
        let date = new Date(time)
        let y = date.getFullYear()
        let m = date.getMonth() + 1 < 10 ? 0 + (date.getMonth() + 1) : date.getMonth() + 1
        let d = date.getDate() < 10 ? 0 + date.getDate() : date.getDate()
        let h = date.getHours() < 10 ? 0 + date.getHours() : date.getHours()
        return y + '-' + m + '-' + d + ' ' + h + ':00:00'
      },
      // 导出
      exportAllDataEvent(){
        if(this.working == ''){
          this.$message.info('请选择你要导出的模板')
          return
        }
        this.loading = true  
        let params = {
          parentWcNo:this.framwork,
          templateId:this.working === '' ? '0' : this.working,
          wcNo:this.device === '' ? '0' :this.device,
          cmoLot:this.listCode,
          itemNo:this.produce === '' ? '0' : this.produce,
          customerCode:this.keywords,
          startDt:this.dataValue[0],
          endDt:this.dataValue[1],
          pageIndex:1,
          pageSize:this.pageParams.totalResult
        }
        GetWsLogAll(params).then(res=>{
            if(res.code == 200 && res.data.Success){
                   res.data.Datas.forEach(item =>
                   {         
                    item.开工时间 = this.getTime(item.开工时间)
                    delete item.CID                          
                   }
                  )              
                  exportByExcel(res.data.Datas, Object.keys(res.data.Datas[0]),'生产记录报表.xls')               
                   this.loading = false
            } else {
              this.$message.error(res.data.Content)
            }
            this.loading = false
        })            
       
      },
      
  
      sumNum (list, field) {
        let count = 0
        list.forEach(item => {
          count += Number(item[field])
        })
        count = count.toFixed(2)
        return count
      },
      footerMethod ({ columns, data }) {
          const sums = []
          columns.forEach((column, columnIndex) => {
            if (columnIndex === 0) {              
              sums.push('和值')            
            } else {       
              let sumCell = null         
              switch (column.property) {
                case '报工数量':
                  sumCell = this.sumNum(data, column.property)
                  break
              }    
              switch (column.property) {
                case '净面积':
                  sumCell = this.sumNum(data, column.property)
                  break
              }   
              switch (column.property) {
                case '1#65':
                  sumCell = this.sumNum(data, column.property)
                  break
              }         
              sums.push(sumCell)
            }
          })
          // 返回一个二维数组的表尾合计
          return  [sums]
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
      // 车间
      GetWsWc(){
        let params = {
          condition:this.framwork,
          number:50,
        }
        GetWsWc(params).then(res=>{
          if(res.code == 200 && res.data.Success){
            this.procedure = res.data.Datas
          } else {
            this.$message.error(res.data.Content)
          }
        })
      },
      // 车间模糊搜索
      prodCode(val){
        let params = {
          condition:val,
          number:50
        }
        GetWsWc(params).then(res=>{
          if(res.code == 200 && res.data.Success){
            this.procedure = res.data.Datas
          } else {
            this.$message.error(res.data.Content)
          }
        })
      },
      //  列表
      GetWsLogAll(){
        this.loading = true
        let params = {
          parentWcNo:this.framwork,
          templateId:this.working === '' ? '0' : this.working,
          wcNo:this.device === '' ? '0' :this.device,
          cmoLot:this.listCode,
          itemNo:this.produce === '' ? '0' : this.produce,
          customerCode:this.keywords,
          startDt:this.dataValue[0],
          endDt:this.dataValue[1],
          pageIndex:this.pageParams.currentPage,
          pageSize:this.pageParams.pageSize
        }
        GetWsLogAll(params).then(res =>{
          if(res.code == 200 && res.data.Success){
            this.pageParams.totalResult = res.data.TotalRows
             res.data.Datas.forEach(item=>
             {
              item.开工时间 = this.getTime(item.开工时间)
              // item.完工时间 = this.getTime(item.完工时间)
              
              delete item.CID
            })       
        
           this.tableData = res.data.Datas      
            for(const key in res.data.Datas[0]){  
            // this.getTime(res.data.Datas[0].完工时间)
              this.tableColumn.push({
                field:key,
                title:key,
                width:'120',             
              })
            }
            if(this.tableColumn.length === 0){
              this.$message.info('该模板没有数据')
            }
            this.loading = false
          }else {
            this.$message.error(res.data.Content)
          }
          this.loading = false
        })
      },
          // 分页
      pageChange(val) {
        this.loading = true;
        this.pageParams.currentPage = val.currentPage
        this.pageParams.pageSize = val.pageSize
        this.tableColumn=[]
        this.GetWsLogAll()
      },
      reset(){
       this.working = ''
       this.framwork = ''
       this.device = ''
       this.listCode = ''
       this.produce = '' //产品
       this.equipment = []
       this.tableColumn=[]
       this.templateValue = []
       this.keywords = ''
       this.setTimeValue()
       this.$set(this.dataValue)
      //  this.GetWsLogAll()
      },

          // 模糊搜索产品编码获取数据  itemNo=1093&number=20
    productCode() {
      let params = {
        condition: "",
        number: 20,
      };
      productCode(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
      
      queryButton(){
        if(this.working == ''){
          this.$message.info('请选择你要查询的模板')
          return
        }
        this.tableColumn=[]
        this.loading = true
        this.pageParams.currentPage = 1
        this.GetWsLogAll()
     
      },

    // 模糊搜索获取流程卡号数据  condition=000&number=20
    orderQuery() {
      let params = {
        condition: "",
        number: 20,
      };
      workOrder(params).then((res) => {
        console.log(res);
        if (res.code == 200 && res.data.Success) {
          this.workOrder = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    getProductData(val) {
      productCode({
        condition: val,
        number: 20,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.product = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    getWorkOrder(val){
      workOrder({
        condition: val,
        number: 20,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workOrder = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      })
    },
      // 模板下拉
      GetTemplateByWc(){
        if(this.framwork == '') return
        let params = {
          parentWcId: this.framwork,
          contition:this.working
        }
        GetTemplateByWc(params).then(res =>{
          if(res.code == 200 && res.data.Success){
            this.templateValue = res.data.Datas
          }else {
            this.$message.error(res.data.Content)
          }
        })
      },
      framworkChange() {
        this.working = ''
        this.device = ''
      },


      filterTemplate(val){
        if(this.framwork == '') return
        let params = {
          parentWcId: this.framwork,
          contition:val
        }
        GetTemplateByWc(params).then(res =>{
          if(res.code == 200 && res.data.Success){
            this.templateValue = res.data.Datas
          }else {
            this.$message.error(res.data.Content)
          }
        })
      },
      setTimeValue() {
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
          let nextDay = currentDate.clone().add(1, 'days');
          let nextDayMonth = nextDay.month() + 1;
          let nextDayDate = nextDay.date();
          nextDayMonth = nextDayMonth < 10 ? `0${nextDayMonth}` : nextDayMonth.toString();
          nextDayDate = nextDayDate < 10 ? `0${nextDayDate}` : nextDayDate.toString();
          this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
          this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 08:00:00`;
        }
      },

    },
  };
  </script>
  <style lang="scss">
  .wsReport { 
     
   height: calc(100vh - 157px);
    padding: 5px 10px 0px 10px;
    background: #fff;

    .vxe-table--body-wrapper {
    height: calc(100vh - 435px);
  }
      /*滚动条整体部分*/
      .mytable-scrollbar ::-webkit-scrollbar {
          width: 12px;
          height: 12px;
        }
        /*滚动条的轨道*/
        .mytable-scrollbar ::-webkit-scrollbar-track {
          background-color: #FFFFFF;
        }
        /*滚动条里面的小方块，能向上向下移动*/
        .mytable-scrollbar ::-webkit-scrollbar-thumb {
          background-color:#dddee0;
          border-radius: 5px;
          border: 1px solid #F1F1F1;
          // box-shadow: inset 0 0  #f8f8f9;
        }
        .mytable-scrollbar ::-webkit-scrollbar-thumb:hover {
          background-color: #A8A8A8;
        }
        .mytable-scrollbar ::-webkit-scrollbar-thumb:active {
          background-color: #dddee0;
        }
        /*边角，即两个滚动条的交汇处*/
        .mytable-scrollbar ::-webkit-scrollbar-corner {
          background-color: #FFFFFF;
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
  </style>
  