<template lang="">
    <div :class="isCilent ? 'PmMonthDetailReport PmMonthDetailReport1' : 'PmMonthDetailReport'" ref="PmMonthDetailReport">
       
      <!-- 表头 -->
      <vxe-toolbar class="toolbarCla" ref="xToolbar">
          <template #tools>
              <div style="display:flex;" class="hidden" >
                <div style="display:flex;align-items:center;justify-content:center" class="hidden">
                      <span style="width:50px;">车间：</span>
                      <el-select v-model="workshop" 
                          size="small"
                          clearable
                          filterable
                          @focus="productCode()"
                          :filter-method="filterFormWork"
                          filterable placeholder="请选择车间">
                      <el-option
                          v-for="(item,i) in workshopOptions"
                          :label="item.Name"
                          :value="item.Code">
                      </el-option>
                      </el-select>
                  </div>

                  <div style="margin:0 20px;display:flex;align-items:center;justify-content:center" class="hidden">
                      <span style="width:50px;">设备：</span>
                      <el-select 
                          v-model="equipment" 
                          clearable
                          filterable 
                          placeholder="请选择设备"
                          @focus="GetAll"
                          size="small">
                          <el-option
                              v-for="item in equipmentOptions"
                              :key="item.CWC_ID"
                              :label="item.CWC_NAME"
                              :value="item.CWC_ID">
                          </el-option>
                      </el-select>
                  </div>

                  <div style="display:flex;align-items:center;justify-content:center" class="hidden">
                      <span style="width:50px;">模板：</span>
                      <el-select v-model="formWork" 
                          size="small"
                          clearable
                          filterable
                          @focus="filterFormWork('')"
                          :filter-method="filterFormWork"
                          filterable placeholder="请选择模板">
                      <el-option
                          v-for="(item,i) in formWorkOptions"
                          :key="item.CID"
                          :label="item.CTEMP_NAME"
                          :value="item.CTEMP_NO">
                      </el-option>
                      </el-select>
                  </div>
                
                  
                
                  <div  class="hidden">
                      <span>月份：</span>
                      <el-date-picker
                        v-model="monthValue"
                        type="month"
                        value-format="yyyy-MM"
                        placeholder="选择月"
                        style="width:70%"
                        size="mini">
                      </el-date-picker>
                  </div>   

                  <div style="margin-right: 20px;display:flex;">
                      <el-button
                          size="mini"
                          type="primary"
                          class="hidden"
                          content="查询"
                          icon="el-icon-search"
                          @click="queryButton"
                      ></el-button>
                      <el-button 
                         type="info" 
                          content="重置" 
                          @click="reset" 
                          size="mini" 
                          icon="el-icon-refresh-right"
                          class="hidden"
                      ></el-button>
                      <el-button     
                          size="mini"
                          class="hidden"
                          icon="el-icon-upload"
                          @click="exportAllDataEvent"
                      >导出</el-button>
                  </div>
              </div>
          </template>
      </vxe-toolbar>

      <!-- :span-method="colspanMethod" -->
      <vxe-table
          border
          ref="xTable"
          resizable
          :row-config="{isHover: true, isCurrent:true}"
          show-overflow
          :export-config="{}"
          :loading ="loading"
          :span-method="colspanMethod"
          :data="tableData"
     
              >
            <vxe-column field="CITEM_NAME" title="检验项目" width="8%"></vxe-column>
            <vxe-column field="CTASK_TAG" title="频率" width="6%"></vxe-column>
            <vxe-column field="CSTANDARD_VALUE" title="检验标准"  width="8%"></vxe-column>
            <vxe-column
              v-for="(config,index) in tableColumn"
              :key="index"
              :field="config.field"
              :title="config.title"
              :width="config.width"
              :fixed="config.fixed"
              >
            </vxe-column>
          </vxe-table>
        
    </div>
  </template>
  <script>
    import { GetPMMonthDetailData,GetWcByTemp,GetTemp,GetFileTempInfo,GetWcData,GetAll} from "./Api.js";
    import { getCookie } from "@/util/setStore";
    import { ElMapExportTable } from "table-excel";
    import debounce from 'lodash/debounce';

    export default {
        name: "PmMonthDetailReport",
        components: {},  
        directives: {
          print
        },
      data() {
        return {
            farm:'',
            loading:false,
            tableColumn: [],  
            farmCode:[],      
            timer: "", //计时器
            device: '', //设备
            formWork:'',// 模板
            workshop:'',// 车间
            formWorkOptions:[],// 模板列表
            workshopOptions:[],//车间列表
            deviceOptions:[], //设备列表
            monthValue:'', // 月份
            classes:'', //班次
            produce: '', //产品
            list: "", //工单
            tableData: [], // 中间表单
            equipment: '', //设备
            equipmentOptions:[],
            workOrder: [], //工单
            showModal: false, //弹窗
            modalTable: [], //弹窗表格
       
            sheetName:'',                 
          };
      },
      computed: {
            isCilent() {
              return getCookie("client") ? true : false;
            },
        },
      created() {
          let getMouth = new Date()
          let Y = getMouth.getFullYear()
          let M = getMouth.getMonth() + 1
          M =  M < 10 ? '0' + M : M
          this.monthValue = `${Y}-${M}`
        },
      mounted() {},
      methods: {
        // 模糊搜索车间编码获取数据  
        productCode() {
          console.log("1111")
            GetWcData().then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.workshopOptions = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg||res.data.Content);
                }
            });
            this.GetAll()
        },
        // 车间模糊查询
        workShop(val) {
            GetWcData(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                     this.farmCode = res.data.Datas;
                } else {
                     this.$message.error(res.message.msg);
                }
            });
        },

        // 获取点检月度详情
        GetAll(){    
            let params = {
                ProcessName:this.workshop,
                StartDate:`${this.monthValue+'-01'}`
            }
            this.loading = true
            GetAll(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.deviceOptions = res.data.Datas.filter(item=>item.CSHIFT_NO == "白")
                    this.loading = false
                }else {
                  this.$message.error(res.message.msg||res.data.Content);
                  this.loading = false
                }
            }) 
        }, 
           colspanMethod ({row,column, rowIndex, columnIndex }) {     
            if (columnIndex === 0 || columnIndex === 1) {
              if (row.CITEM_NAME === '点检人' && row.CSTANDARD_VALUE === '点检人') {
                if (columnIndex === 0) {
                  return {
                    rowspan: 1,
                    colspan: 2
                  };
                }
                if (columnIndex === 1) {
                  return {
                    rowspan: 0,
                    colspan: 0
                  };
                }
              }else if (row.CITEM_NAME === '说明' && row.CSTANDARD_VALUE === '说明') {
                if (columnIndex === 0) {
                  return {
                    rowspan: 1,
                    colspan: 2
                  };
                }
                if (columnIndex === 1) {
                  return {
                    rowspan: 0,
                    colspan: 0
                  };
                }
              }
            } 
            return {
              rowspan: 1,
              colspan: 1
            };
            },



          // 模糊搜索模板下拉
            filterFormWork: debounce(function(val) {
                this.equipment = ''
                let params ={
                    condition:val,
                    number:200
                }
                GetTemp(params).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.formWorkOptions = res.data.Datas
                    }else {
                        this.$message.error(res.data.Content)
                    }
                })
            }, 300),

          // 模板下拉框
          GetTemp(){
              let params = {
                condition:this.formWork,
                number:20
              }
              GetTemp(params).then(res=>{
                  if(res.code == 200 && res.data.Success){
                      this.formWorkOptions = res.data.Datas
                  }else {
                      this.$message.error(res.data.Content)
                  }
                })
            },

            // 设备下拉框
            GetWcByTemp(){
                if(this.formWork == '') return
                let arr =  this.formWorkOptions.filter(item=>item.CTEMP_NO === this.formWork)
                let params = {
                    condition:'',
                    TempId:arr[0].CID,
                    number:20
                }
                GetWcByTemp(params).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.equipmentOptions = res.data.Datas
                    }else {
                        this.$message.error(res.data.Content)
                    }
                })
              },

            filterEquipment(val){
                if(this.formWork == '') return
                let arr =  this.formWorkOptions.filter(item=>item.CTEMP_NO === this.formWork)
                let params = {
                  condition:val,
                  TempId:arr[0].CID,
                  number:20
                }
                GetWcByTemp(params).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.equipmentOptions = res.data.Datas
                    }else {
                        this.$message.error(res.data.Content)
                    }
                 })
            },


             compare(attr, rev){
              rev = (rev || typeof rev === 'undefined') ? 1 : -1;
              return (a, b) => {
                a = a[attr];
                b = b[attr];
                if (a < b) { return rev * -1; }
                if (a > b) { return rev * 1; }
                return 0;
              };
            },

           
            exportAllDataEvent(){   
              if(this.tableColumn.length === 0){
                this.$message.error('请选择需要导出的模板！') 
                return
              }    
              this.tableColumn.sort(this.compare("title", true)); // 降序          
              const column = [
                {title:'检验项目',dataIndex:'CITEM_NAME'},
                {title:'检验标准',dataIndex:'CSTANDARD_VALUE'},
                  ...this.tableColumn.map(item=>{
                return { title:item.title,dataIndex:item.field}
                })
              ]
              const data = [...this.tableData,...this.tableColumn]
              this.loading = true       
              setTimeout(() => {                   
                const instance = new ElMapExportTable(
                { 
                  column, data,
                   spanMethod: ({ row, column, rowIndex, columnIndex }) => {
                      if ((columnIndex === 0  && column === 'CITEM_NAME') || (columnIndex === 1  && column === 'CSTANDARD_VALUE')) {
                        console.log(row,column);
                        if(row.CITEM_NAME == '点检人' || row.CITEM_NAME == '说明'){
                          return {
                            rowspan: 1,
                            colspan: 2,
                          };
                        }
                         
                      }
                    },
            
               
              },
          
          );
          instance.download(this.sheetName);            
          this.loading = false
              }, 100)
        },

        reset(){
          this.equipment = ''  //设备
          this.formWork = '' //模板
          this.tableColumn = []
          this.tableData = []
          this.loading = false
          this.tempInfo = {
              CREMARK:'',
              CFILE_NO:'',
              CFILE_VERSION:''
            } 
        },
    
        // 查询按钮 
        queryButton() {
          if(this.formWork == ''){
            this.$message.info('请选择你要查询的模板')
            return
          }
          if(this.equipment == ''){
            this.$message.info('请选择设备')
            return
          }
          
          this.loading = true
          this.tableColumn=[]
          this.GetPMMonthDetailData()
        },

        //   获取此模板数据 
        GetPMMonthDetailData(){  
          this.loading = true
          let params = {
            tempid:this.formWork,
            deviceid:this.equipment,
            month:this.monthValue
            }
            GetPMMonthDetailData(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                  if (res.data.Datas == null) {
                    res.data.Datas = []
                  }
                    this.tableData = res.data.Datas
                    this.loading = false
                    if (res.data.Datas.length > 0 ) {
                        this.sheetName = res.data.Datas[0].CTEMP_NAME
                      
                    }
                    
                    // 实例  对象转数组取表头 
                    this.tableColumn=[]              
                      for (const key in res.data.Datas[0])  {                   
                          if(key.startsWith(this.monthValue)){
                            this.tableColumn.push({
                              field: key,
                              title:key,
                              width: '5%',   
                            })
                          }                                           
                      }  
                      
                    this.tableColumn.sort(this.compare("title", true)); // 降序
                     
                }
            })  
        },      
      },
    };
  </script>
  <style lang="scss">
    .PmMonthDetailReport {
        margin-top: 10px;
        height: calc(100vh - 129px);
        padding: 5px 10px 0px 10px;
        background: #fff;
        .vxe-table--body-wrapper {
            width: 100%!important;
            height: calc(100vh - 375px);
        }
        @media print {
        .hidden {
            display: none;
        }
      }
    }

    .PmMonthDetailReport1 {
      height: calc(100vh - 30px);
      .vxe-table--body-wrapper {
          height: calc(100vh - 125px);
      }
   }
  </style>