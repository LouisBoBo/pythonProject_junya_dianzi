<!-- 成型机状态监控 -->
<template lang="">
    <div class='MachineStatus'>
      <div style="margin:10px 15px">
        <el-row :gutter="20">
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title=""
                    >
                        <template slot="formatter">
                          <div style="opacity:0">111</div>
                          <div>实际</div>
                          <div style="margin:5px 0">目标</div>
                        </template>
                  </el-statistic>
              </div>
          </el-col>
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="稼动率"
                    >
                        <template slot="formatter">
                           <div>{{(countValue[0].CWHOLE_OEE * 100).toFixed(2)}}%</div>
                           <div style="margin:5px 0">{{countValue[0].BASE_OEE_STR}}</div>
                        </template>
                  </el-statistic>
              </div>
          </el-col>
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="开动率"
                    >
                        <template slot="formatter">
                          <div> {{(countValue[0].CWHOLE_START_RATE * 100).toFixed(2)}}%</div>
                          <div style="margin:5px 0">{{countValue[0].BASE_START_STR}}</div>
                        </template>
                  </el-statistic>
              </div>
          </el-col>
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="生产型号"
                    >
                        <template slot="formatter">
                           {{countValue[0].CITEM_COUNTS}}
                        </template>
                  </el-statistic>
              </div>
          </el-col>
      
       
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="工作中"
                    >
                        <template slot="formatter">
                           {{working.length}}
                        </template>
                  </el-statistic>
              </div>
          </el-col>
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="停机中"
                    >
                        <template slot="formatter">
                           {{stopping.length}}
                        </template>
                  </el-statistic>
              </div>
          </el-col>
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="报警中"
                    >
                        <template slot="formatter">
                           {{alarm.length}}
                        </template>
                  </el-statistic>
              </div>
          </el-col>
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="离线中"
                    >
                        <template slot="formatter">
                           {{offline.length}}
                        </template>
                  </el-statistic>
              </div>
          </el-col>
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="待机中"
                    >
                        <template slot="formatter">
                           {{Standby.length}}
                        </template>
                  </el-statistic>
              </div>
          </el-col>
          <el-col :span="2">
              <div style="display:flex;">
                    <el-statistic
                      :precision="2"
                      title="合计"
                    >
                        <template slot="formatter">
                           {{working.length+stopping.length+Standby.length+alarm.length+offline.length}}
                        </template>
                  </el-statistic>
              </div>
          </el-col>
        </el-row>
      </div>
        <!-- 表头 -->
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #tools>
              <vxe-toolbar>
          <template #buttons>
            <vxe-input v-model="filterName1" type="search" placeholder="全表搜索" @keyup="searchEvent1" ></vxe-input>
          </template>
            </vxe-toolbar>
                    <div style="margin-right:5px;display:flex;align-items:center">
                        <vxe-button
                            size="mini"
                            status="primary"
                            content="刷新"
                            icon="el-icon-search" 
                            @click="queryButton"
                        ></vxe-button>
                        <vxe-button     
                            size="mini"
                            icon="el-icon-upload"
                            @click="exportAllDataEvent"
                          >导出</vxe-button>
                    </div>
            </template>
        </vxe-toolbar>
      <!-- 表单 -->
      <vxe-table 
          border 
          ref="xTable1"
          :export-config="{}"
          resizable
          :row-config="{isHover: true, isCurrent:true}"
          :data="tableData3"
          :loading="loading"
          :edit-config="{trigger: 'click', mode: 'row'}"
          resizable 
          :scroll-y="{enabled: true}"
          @cell-dblclick="handleTableRow"
          show-overflow
         >
         <vxe-column sortable type="seq" width="55" title="序号"></vxe-column>
        <vxe-column sortable field="CEQUIPMENT_CODE" title="设备编码">
          <template #default="{row}">
              <span :style="{color:row.CREAL_STATUS === '工作中' ?  '#8bc24c' : (row.CREAL_STATUS === '停机中' ? '#FFD800' : (row.CREAL_STATUS === '报警中' ? 'red' : (row.CREAL_STATUS === '离线中' ? '#dadada' :(row.CREAL_STATUS === '待机中' ? '#80d4f6' : ''))))}">{{row.CEQUIPMENT_CODE}}</span>
          </template>
        </vxe-column>
        <vxe-column sortable field="CMACHINE_TIME" title="最后上线时间">
          <template #default="{row}">
              <span :style="{color:row.CREAL_STATUS === '工作中' ?  '#8bc24c' : (row.CREAL_STATUS === '停机中' ? '#FFD800' : (row.CREAL_STATUS === '报警中' ? 'red' : (row.CREAL_STATUS === '离线中' ? '#dadada' :(row.CREAL_STATUS === '待机中' ? '#80d4f6' : ''))))}">{{row.CMACHINE_TIME}}</span>
          </template>
        </vxe-column>
        <vxe-column sortable field="CITEM_NO" title="生产型号">
          <template #default="{row}">
              <span :style="{color:row.CREAL_STATUS === '工作中' ?  '#8bc24c' : (row.CREAL_STATUS === '停机中' ? '#FFD800' : (row.CREAL_STATUS === '报警中' ? 'red' : (row.CREAL_STATUS === '离线中' ? '#dadada' :(row.CREAL_STATUS === '待机中' ? '#80d4f6' : ''))))}">{{row.CITEM_NO}}</span>
          </template>
        </vxe-column>
       
        <vxe-column sortable field="CPROGRESS" title="当趟进度">
          <template #default="{row}">
              <span :style="{color:row.CREAL_STATUS === '工作中' ?  '#8bc24c' : (row.CREAL_STATUS === '停机中' ? '#FFD800' : (row.CREAL_STATUS === '报警中' ? 'red' : (row.CREAL_STATUS === '离线中' ? '#dadada' :(row.CREAL_STATUS === '待机中' ? '#80d4f6' : ''))))}">{{`${(row.CPROGRESS * 100).toFixed(2)}%`}}</span>
          </template>
        </vxe-column> 

        <vxe-column sortable field="COEE" title="稼动率">
          <template #default="{row}">
              <span :style="{color:row.CREAL_STATUS === '工作中' ?  '#8bc24c' : (row.CREAL_STATUS === '停机中' ? '#FFD800' : (row.CREAL_STATUS === '报警中' ? 'red' : (row.CREAL_STATUS === '离线中' ? '#dadada' :(row.CREAL_STATUS === '待机中' ? '#80d4f6' : ''))))}">{{`${(row.COEE * 100).toFixed(2)}%`}}</span>
          </template>
        </vxe-column>

     
        <vxe-column sortable field="AlarmTime" title="累计停机时长(分)">
          <template #default="{row}">
              <span :style="{color:row.CREAL_STATUS === '工作中' ?  '#8bc24c' : (row.CREAL_STATUS === '停机中' ? '#FFD800' : (row.CREAL_STATUS === '报警中' ? 'red' : (row.CREAL_STATUS === '离线中' ? '#dadada' :(row.CREAL_STATUS === '待机中' ? '#80d4f6' : ''))))}">{{row.AlarmTime}}</span>
          </template>
        </vxe-column>

        <vxe-column sortable field="SumAlarm" title="累计报警时长(分)">
          <template #default="{row}">
              <span :style="{color:row.CREAL_STATUS === '工作中' ?  '#8bc24c' : (row.CREAL_STATUS === '停机中' ? '#FFD800' : (row.CREAL_STATUS === '报警中' ? 'red' : (row.CREAL_STATUS === '离线中' ? '#dadada' :(row.CREAL_STATUS === '待机中' ? '#80d4f6' : ''))))}">{{row.SumAlarm}}</span>
          </template>
        </vxe-column> 
        
        <vxe-column sortable field="CREAL_STATUS" title="设备状态">
          <template #default="{row}">
              <span :style="{color:row.CREAL_STATUS === '工作中' ?  '#8bc24c' : (row.CREAL_STATUS === '停机中' ? '#FFD800' : (row.CREAL_STATUS === '报警中' ? 'red' : (row.CREAL_STATUS === '离线中' ? '#dadada' :(row.CREAL_STATUS === '待机中' ? '#80d4f6' : ''))))}">{{row.CREAL_STATUS}}</span>
          </template>
        </vxe-column> 
        <vxe-column sortable width="120" title="操作">
          <template #default="{row}">
            <el-button type="text" @click="viewBtn(row)">查看详情</el-button>
          </template>
        </vxe-column>
      </vxe-table>

      <!-- 详情弹窗 -->

         <vxe-modal v-model="showModal" height="700" width="1000" v-if="showModal">
              <template #title>
                <span>详情</span>
              </template>

              <template #default>
                <vxe-table
                    border
                    resizable
                    show-overflow
                    height="90%"
                    :row-config="{isHover: true, isCurrent:true}"
                    :scroll-y="{enabled: true}"
                    :data="tableData1"
                    :loading="loading1"
                   >
                    <vxe-column sortable field="CMACHINE_NAME" title="设备名称"></vxe-column>
                    <vxe-column sortable field="CMACHINE_TIME" title="时间" ></vxe-column>
                    <vxe-column sortable field="CREAL_STATUS" title="状态" >
                      <template #default="{row}">
                      <span>{{row.CREAL_STATUS == 'WORK' ? '生产' : (row.CREAL_STATUS == 'OFFLINE' ? '离线' : (row.CREAL_STATUS == 'ALAM' ? '报警' : (row.CREAL_STATUS == 'STOP' ? '停机' : (row.CREAL_STATUS == 'IDLE' ? '待机' : ''))))}}</span>
                      </template>
                    </vxe-column>
                    <vxe-column sortable field="CITEM_NO" title="生产型号" ></vxe-column>
                    <vxe-column sortable field="CVERSION" title="版本" ></vxe-column>
                    <vxe-column sortable field="CSCREEN_TEXT" title="机器信息" ></vxe-column>
                  </vxe-table>
              </template>
         </vxe-modal>
    
    
    </div>
  </template>
  <script>
  import {
    GetDeviceStatusBySp3
  } from "./Api";
  import { getCookie } from "@/util/setStore";
  import XEUtils from 'xe-utils'
  import moment from 'moment'
  export default {
    name: "MachineStatus",
    components: {},
    data() {
      return {
        filterName1:'',
        filterName: '', //全局搜索
        tableData3: [],
        moment,
        loading:true,
        timer: "", //计时器  
        typeValue:'',
        tableData: [], // 中间表单
        value1:'',
        keyword:'',
        Drilling:'',  //钻锣机状态
        DrillingValue:[],
        countValue:[
          {
            CWHOLE_OEE:0,
            CWHOLE_START_RATE:0,
            CITEM_COUNTS:0,
            BASE_OEE_STR:0,
            BASE_START_STR:0
          }
        ], //状态统计
        working:0,
        stopping:0,
        alarm:0,
        offline:0,
        Standby:0,
        tableData1:[], 
        showModal:false, //详情弹窗
        loading1:false,
      }
    },
    computed: {
      isCilent() {
       return getCookie("client") ? true : false;
      },
    },
    created() {
      // this.$nextTick(() => {
      //   // 手动将表格和工具栏进行关联
      //   this.$refs.xTable1.connect(this.$refs.xToolbar) 
      // })
 
    },
    mounted() {
      this.GetDeviceStatusBySp3() //列表数据
      this.GetDeviceStatusBySp31() //统计数据
    },
    methods: {
      //全表搜索
      searchEvent1() {
       const filterName = XEUtils.toValueString(this.filterName1).trim().toLowerCase();
        if (filterName) {
          console.log(filterName);
          const searchProps = [
           "CEQUIPMENT_CODE",
           "CMACHINE_TIME",
           "CITEM_NO",
            "CTEMP_NAME",
           "CPROGRESS",
            "COEE",
           "SumAlarm",
           "AlarmTime",
            "CREAL_STATUS",
         ];
         const rest = this.tableData.filter((item) => {
            return searchProps.some((key) => {
            const value = XEUtils.toValueString(item[key]).toLowerCase();
              return value.includes(filterName);
           });
         });
         this.tableData3 = rest.map((row) => {
           const item = Object.assign({}, row);
            searchProps.forEach((key) => {
             item[key] = XEUtils.toValueString(item[key]);
            });
            return item;
          });
       } else {
          this.tableData3 = this.tableData;
        }
      },      
        // 导出 
        exportAllDataEvent(){
          let params = {
              type:'MONITOR',
              condition:'PI:1;PS:1000;WN:ZK'
            }
            GetDeviceStatusBySp3(params).then(res=>{
              if(res.code == 200 && res.data.Success){
                
                res.data.Datas.forEach(item => {
                   item.CPROGRESS = `${(item.CPROGRESS * 100).toFixed(2)}%`
                   item.COEE = `${(item.COEE * 100).toFixed(2)}%`
                })
                this.$refs.xTable1.exportData({
                    filename: '成型状态监控',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data:res.data.Datas
                })
              }
            })
        },

        // 双击弹窗
        handleTableRow({row}){
          this.viewBtn(row)
        },

        // 查看按钮
        viewBtn(row){
            this.loading1 = true
            this.showModal = true
            let params = {
              type:'EAP_RECORD',
              condition:`PI:1;PS:99999;DN:${row.CEQUIPMENT_CODE}`
            }
            GetDeviceStatusBySp3(params).then(res=>{
              if(res.code == 200 && res.data.Success){
                this.tableData3 = res.data.Datas
                this.tableData1 = res.data.Datas
                this.loading1 = false
              }
            })
        },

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
          Y + '-'+ M + '-' + D + ' '+  Hour + ':' + Min + ':' + Second
         return FormattedDateTime;
       },


        // 查询按钮 
        queryButton() {
            this.loading = true
            this.GetDeviceStatusBySp3()
             this.GetDeviceStatusBySp31() //统计数据

        },


        //   列表数据  
        GetDeviceStatusBySp3(){

            let params = {
              type:'MONITOR',
              condition:'PI:1;PS:1000;WN:CX'
            }
            GetDeviceStatusBySp3(params).then(res=>{
                if(res.code==200 && res.data.Success){
                    this.tableData3 = res.data.Datas
                    this.tableData = res.data.Datas
                    this.working = []
                    this.stopping = []
                    this.alarm = []
                    this.offline = []
                    this.Standby = []
                    res.data.Datas.forEach(item=>{
                        if (item.CREAL_STATUS === '工作中') {
                            this.working.push(item)
                        }else if (item.CREAL_STATUS === '停机中') {
                            this.stopping.push(item)
                        }else if (item.CREAL_STATUS === '报警中') {
                            this.alarm.push(item)
                        }else if (item.CREAL_STATUS === '离线中') {
                             this.offline.push(item)
                        }else if (item.CREAL_STATUS === '待机中') {
                             this.Standby.push(item)
                        }
                    })
                    //  this.working = res.data.Datas.filter(item=> item.CREAL_STATUS === '工作中').length
                    //  this.stopping = res.data.Datas.filter(item=> item.CREAL_STATUS === '停机中').length
                    //  this.alarm = res.data.Datas.filter(item=> item.CREAL_STATUS === '报警中').length
                    //  this.offline = res.data.Datas.filter(item=> item.CREAL_STATUS === '离线中').length
                    //  this.Standby = res.data.Datas.filter(item=> item.CREAL_STATUS === '待机中').length
                     this.loading = false
                } else {
                    this.$message.error(res.data.Content)
                }
            }).finally(()=>{
              this.loading = false

            })  
        },

        // 获取统计数据
        GetDeviceStatusBySp31(){
            let params = {
              type:'WHOLE',
              condition:'PI:1;PS:1000;WN:CX'
            }
            GetDeviceStatusBySp3(params).then(res=>{
                if(res.code==200 && res.data.Success){
                    this.countValue[0].CWHOLE_OEE = res.data.Datas[0].CWHOLE_OEE
                    this.countValue[0].CWHOLE_START_RATE = res.data.Datas[0].CWHOLE_START_RATE
                    this.countValue[0].CITEM_COUNTS = res.data.Datas[0].CITEM_COUNTS
                    this.countValue[0].BASE_OEE_STR = res.data.Datas[0].BASE_OEE_STR
                    this.countValue[0].BASE_START_STR = res.data.Datas[0].BASE_START_STR
                } else {
                    this.$message.error(res.data.Content)
                }
                   
            })  
        },
    },
  };
  </script>
  <style lang="scss">
  .MachineStatus {
    padding: 5px 10px 0px 10px;
    background: #fff;
    height: calc(100vh - 119px);
    .vxe-table--body-wrapper {
      height: calc(100vh - 320px);
    }
  }

  </style>
  