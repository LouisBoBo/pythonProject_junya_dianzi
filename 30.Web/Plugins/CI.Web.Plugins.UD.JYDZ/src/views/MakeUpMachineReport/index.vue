<template lang="">
    <div :class="isCilent ? 'MakeUpMachineReport MakeUpMachineReport1' : 'MakeUpMachineReport'">
      <vxe-toolbar class="toolbarCla" ref="xToolbar">
        <template #tools>
          <div style="display:flex;">  
                   
  
                    
                  <div style="margin:0 20px;display:flex;align-items:center;justify-content:center">
                      <span style="width:100px">设备编号：</span>
                      <el-input
                        style="width:150px"
                          size="mini"
                          placeholder="请输入设备编号"
                          v-model="device"
                          clearable>
                      </el-input>
                  </div>
        
                <div class="block" style="margin-right:10px">
                    <span>&nbsp;&nbsp;开始时间：</span>
                    <el-date-picker
                        size="mini"
                        v-model="value2"
                        format="yyyy-MM-dd"
                        value-format="yyyy-MM-dd"
                        type="date"
                        placeholder="选择日期时间">
                    </el-date-picker>
                    <span>&nbsp;&nbsp;&nbsp;&nbsp;结束时间：</span>
                    <el-date-picker
                        size="mini"
                        v-model="value1"
                        format="yyyy-MM-dd"
                        value-format="yyyy-MM-dd"
                        type="date"
                        placeholder="选择日期时间">
                    </el-date-picker>
                </div>
                <vxe-button
                        status="primary"
                        size="mini"
                        icon="el-icon-search"
                        @click="onSubmit"
                        >搜索</vxe-button
                      >
                      <vxe-button     
                      size="mini"
                      icon="el-icon-upload"    
                      @click="exportAllDataEvent" 
                    >导出</vxe-button> 
                    <!-- <vxe-button status="info" content="重置" @click="reset" size="mini" icon="el-icon-refresh-right"></vxe-button> -->            
                </div>
        </template>
      </vxe-toolbar>
  
  
           <vxe-table
                border
                show-footer          
                class="mytable-scrollbar"
                align="center"      
                :loading="loading"
                :print-config="{}"
                :column-config="{ resizable: true, width: 90 }"
                :export-config="{}"
                ref="xTable"
                :scroll-y="{enabled: false}"
                :data="tableData"
              >
                  <vxe-colgroup  :title="item" v-for="(item,index) in weekList" :key="index">
                    <vxe-column type="seq" title="序号" width="80"></vxe-column>
                    <vxe-column :field="`CFACTORY${item}`" title="厂商" width="110">                 
                    </vxe-column>
                    <vxe-column :field="`CDEVICE_NO${item}`" title="设备编码" width="140">                 
                    </vxe-column>
                    <vxe-column :field="`CDEVICE_NAME${item}`" title="设备名称" width="140">                 
                    </vxe-column>
                    <vxe-column :field="`CAXLE_ONE_OEE_RATE_TXT${item}`" title="1#主轴" width="120">
                    </vxe-column>
                    <vxe-column :field="`CAXLE_TWO_OEE_RATE_TXT${item}`" title="2#主轴" width="120">
                    </vxe-column>
                    <vxe-column :field="`CAXLE_THREE_OEE_RATE_TXT${item}`" title="3#主轴" width="120">
                    </vxe-column>
                    <vxe-column :field="`CAXLE_FOUR_OEE_RATE_TXT${item}`" title="4#主轴" width="120">
                    </vxe-column>
                    <vxe-column :field="`CAXLE_FIVE_OEE_RATE_TXT${item}`" title="5#主轴" width="120">
                    </vxe-column>
                    <vxe-column :field="`CAXLE_SIX_OEE_RATE_TXT${item}`" title="6#主轴" width="120">
                    </vxe-column>
                    <vxe-column :field="`CAXLE_AVG_OEE_RATE_TXT${item}`" title="平均稼动率" width="120">
                    </vxe-column>
                
                  </vxe-colgroup>
  
              </vxe-table>  
    </div>
  </template>
  <script>
  import { GetDrillEachAxleOeeWc } from "./Api";
  import { ElMapExportTable } from "table-excel";
  import { getCookie } from "@/util/setStore";
  import moment from "moment";
  export default {
      name: "MakeUpMachineReport",
      data() {
          return {
              moment,
              loading: false, //表格加载中
              tableData: [], //表格数据
              tableColumn: [],
              value1:moment().format('YYYY-MM-DD'),
              value2:moment().subtract(1,'days').format('YYYY-MM-DD'),
              device:'', //设备
              bool: 0,
              column:[],
              weekList: [],
              factory:'',
              factoryValue:[
                  {
                    value:'全部'
                  },{
                    value:'M1'
                  },{
                    value:'M2'
                  },{
                    value:'M3'
                  },{
                    value:'东进工厂'
                  }
              ],
              types:'成型机',
              typesValue:[
                  {
                    value:'全部',
                  },{
                    value:'钻机',
                  },{
                    value:'成型机',
                  }
              ],
            };
      },
  
      computed: {
        isCilent() {
            return getCookie("client") ? true : false;
        },
      },
  
      created() {
        this.GetDrillEachAxleOeeWc();
      },
      mounted() {},
      methods: {
        onSubmit(){
          this.loading = true
          this.GetDrillEachAxleOeeWc()
        },
  
        // // 通用行合并函数（将相同多列数据合并为一行）
        // mergeRowMethod ({ row, _rowIndex, column, visibleData }) {
        //   // console.log(row);
        //   let rowMerge =  Object.keys(row).filter(item=>item.includes('CDEVICE_NO'))
        //   let field = ['CDEVICE_NO','CAXLE_ONE_OEE_RATE_TXT', 'CAXLE_TWO_OEE_RATE_TXT','CRATE']
        //   let fields = []
        //   this.weekList.forEach(item =>{
        //       field.forEach(filedItem => fields.push(`${filedItem + item}`))
        //   })     
        //   const cellValue = row[column.property]
        //   if (cellValue && fields.includes(column.property)) {
        //     const prevRow = visibleData[_rowIndex - 1]
        //     let nextRow = visibleData[_rowIndex + 1]
        //     if (prevRow && prevRow[column.property] === cellValue  &&  prevRow[rowMerge[0]] ===  row[rowMerge[0]] ) {
        //       return { rowspan: 0, colspan: 0 }
        //     } else {
        //       let countRowspan = 1
        //       while (nextRow && nextRow[column.property] === cellValue  && nextRow[rowMerge[0]] === row[rowMerge[0]] ) {
        //         nextRow = visibleData[++countRowspan + _rowIndex]
        //       } 
  
        //       if (countRowspan > 1) {
        //         this.loading = false
        //         return { rowspan: countRowspan, colspan: 1 }
        //       }
        //     }
        //   }
        //   this.loading = false
        // },
        //  获取列表数据
        GetDrillEachAxleOeeWc() {
        this.loading = true
          let params = {
            type:this.types === '全部' ? '' : this.types,
            factory:this.factory,
            condition:this.device,
            startTime: this.value2,
            endTime: this.value1,
          };
          GetDrillEachAxleOeeWc(params).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.weekList = this.filterweek(res.data.Datas);
              this.tableData = this.processData(res.data.Datas, this.weekList)        
              this.loading = false
            }
          });
        },
      
        exportAllDataEvent(){ 
          this.$refs.xTable.exportData({
              filename: '钻锣机稼动率(设备)2',
              type: 'xlsx',
              isHeader: true,
              isFooter: true,
              data: this.tableData})
  
          // let header = {
          //     'CDEVICE_NO':'设备编号', 
          //     'CDEVICE_NAME':'设备名称', 
          //     'CAXLE_ONE_OEE_RATE_TXT':'白班稼动率(%)',
          //     'CAXLE_TWO_OEE_RATE_TXT':'晚班稼动率(%)',
          //     'CRATE':'全天稼动率(%)',
          //     'CAXLE_FOUR_OEE_RATE_TX':'白班理论稼动率(%)',
          //     'CAXLE_FIVE_OEE_RATE_TXT':'晚班理论稼动率(%)',
          //     'CAXLE_SIX_OEE_RATE_TXT':'全天理论稼动率(%)',
             
          //  }
          //       //  数据处理   
          //   let column = this.weekList.map(week => {
          //     return {
          //         title: week,
          //         children: Object.keys(header).map(key => {
          //             return {
          //                 title: header[key],
          //                 dataIndex: `${key}${week}`
          //             };
          //         })
          //     };
          //  });
           
          //   let data = this.tableData
          //   const instance = new ElMapExportTable(
          //   { column, data },
          // );
          // instance.download("钻锣机稼动率(设备)2");
        },
  
        // 处理数据
        processData(data, weeklist) {
          let maxlength = Math.max(...weeklist.map(item => data.filter(obj => obj.CSHIFT_DATE_TXT === item ).length))
          let res= []
            for(let i = 0; i < maxlength; i++){
            let currentRow =  weeklist.map(week => {
              let weekData = data.filter(item => item.CSHIFT_DATE_TXT === week)
              let currData = weekData[i] ? weekData[i] : {}
              if(weekData[i]){
                return {
                    [`CFACTORY${week}`]:currData.CFACTORY,  
                    [`CDEVICE_NO${week}`]:currData.CDEVICE_NO,  
                    [`CDEVICE_NAME${week}`]:currData.CDEVICE_NAME,  
                    [`CAXLE_ONE_OEE_RATE_TXT${week}`]:currData.CAXLE_ONE_OEE_RATE_TXT,
                    [`CAXLE_TWO_OEE_RATE_TXT${week}`]:currData.CAXLE_TWO_OEE_RATE_TXT,
                    [`CAXLE_THREE_OEE_RATE_TXT${week}`]:currData.CAXLE_THREE_OEE_RATE_TXT,        
                    [`CAXLE_FOUR_OEE_RATE_TXT${week}`]:currData.CAXLE_FOUR_OEE_RATE_TXT,        
                    [`CAXLE_FIVE_OEE_RATE_TXT${week}`]:currData.CAXLE_FIVE_OEE_RATE_TXT,        
                    [`CAXLE_SIX_OEE_RATE_TXT${week}`]:currData.CAXLE_SIX_OEE_RATE_TXT,        
                    [`CAXLE_AVG_OEE_RATE_TXT${week}`]:currData.CAXLE_AVG_OEE_RATE_TXT,        
                    [`CREMARK${week}`]:currData.CREMARK,        
                  
                }
              }else {
                return {}
              }
            })
            let templateRow = {}
            currentRow.forEach(row => {
              templateRow = {
                ...templateRow,
                ...row
              }
            })
            res.push(templateRow)     
          }
          return res
        },
        //过滤出来一共有多少周
        filterweek(data) {
          var week = [];
          var item=[]
          data.forEach((element) => {
            if (week.indexOf(element.CSHIFT_DATE_TXT) > -1) {
            } else {
              week.push( element.CSHIFT_DATE_TXT);
            }
          });
          return  week;
        },
      
  
          //页面初始化时加载
          onload (){
            // 当前日期 
            let today = new Date();  
            //构建当前日期
            let year = today.getFullYear(); //本年 
            let month = today.getMonth()+1; //本月
            let day = today.getDate(); //本日
            let newDate = new Date(year+"-"+month+"-"+day); //年月日拼接
            let nowTime  = newDate.getTime(); //当前的时间戳
            let weekDay = newDate.getDay(); //当前星期 0.1.2.3.4.5.6 【0 = 周日】
            let oneDayTime = 24*60*60*1000; //一天的总ms
            let saturdayTime = (6-weekDay) * oneDayTime + nowTime; //本周六的时间戳
            let lastSaturdayTime = nowTime - (weekDay+1)*oneDayTime; //上周六的时间戳     
            this.value2 = this.getTime(lastSaturdayTime)
            this.value1 = this.getTime(saturdayTime)
                  
          },
  
      
            //   时间格式化
            getTime(date) {
                if (date == null) {
                  return;
                }
                var dateString = new Date(date); // 注意js里面的getMonth是从0开始的
                let FormattedDateTime =
                `${dateString.getFullYear()}-${(dateString.getMonth() + 1)}-${dateString.getDate()}` 
                return FormattedDateTime;
            },
      },
  };
  </script>
  <style lang="scss">
  .MakeUpMachineReport {
    height: calc(100vh - 125px);
    padding: 5px 10px 0px 10px;
    background: #fff;
    
    .vxe-table--body-wrapper {
    
      height: calc(100vh - 300px);
    }
  }
  
  
  .MakeUpMachineReport1 {
      height: calc(100vh - 30px);
      .vxe-table--body-wrapper {
          height: calc(100vh - 200px);
      }
  }
  </style>
  