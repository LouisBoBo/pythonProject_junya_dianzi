<template lang="">
    <div class="ProductionHistory">
          <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
            
            

              <el-button 
                icon="el-icon-s-finance"
                size="small"
                type="primary"
                @click="Overcounting"
              >生产过数</el-button>

              <el-button 
                icon="el-icon-download"
                type="primary"
                size="small"
                @click="receive"
              >批量接收</el-button> 

                <el-button 
                icon="el-icon-upload2"
                size="small"
                v-if="process=='FQC' || process=='FQC1'"
                type="primary"
                @click="outGoing"
              >部分转出</el-button>

            </template>
            <template #tools>
                 <div>
                    <span>工序：</span>
                    <el-select
                        filterable
                        style="width: 70%"
                        size="small"
                        v-model="process"
                        @change="rememberProcess"
                        :filter-method="GetProcessDatas"
                        @focus="GetProcessDatas('')"
                    >
                    <el-option
                        v-for="(item,index) in processData"
                        :key="item.CPROCESS_NO"
                        :label="item.CPROCESS_NAME"
                        :value="item.CPROCESS_NO"
                    >
                    </el-option>
                    </el-select>
                 </div>
                <div>
                    <span>关键字：</span>
                    <el-input
                        style="width: 180px; margin: 0 10px"
                        size="small"
                        v-model="keywords"
                        @keyup.enter.native="onSubmit"
                        placeholder="请输入关键词搜索"
                    />
                </div> 
                                   
                <el-button
                    type="primary"
                    size="small"
                    icon="el-icon-search"
                    @click="onSubmit"
                  >搜索</el-button
                >
                <el-button 
                    type="info" 
                    @click="reset" 
                    size="small" 
                    icon="el-icon-refresh-right"
                >重置</el-button>
            </template>
          </vxe-toolbar>    
          <vxe-table
            ref="xTable"
            border
            align="center"
            show-overflow
            keep-source
            :loading="loading"
            :column-config="{ resizable: true }"
            :row-config="{isHover: true, isCurrent:true}"
            :data="tableData"
          >
            <vxe-column field="CORDER_NO" title="工单编号" />
            <vxe-column field="CITEM_NO" title="产品编码"></vxe-column>
            <vxe-column field="CWIP_PNL" title="PNL数量"></vxe-column>
            <vxe-column field="CWIP_PCS" title="SET数量"></vxe-column>
            <vxe-column field="CZCPNL" title="转出PNL数"></vxe-column>
            <vxe-column field="CZCPCS" title="转出PCS数"></vxe-column>
            <vxe-column field="CUNIT" title="单位"></vxe-column>
            <vxe-column field="CPROCESS_NAME" title="当前工艺"></vxe-column>
            <vxe-column field="CNEXT_PROCESS_NAME" title="下一工艺"></vxe-column>
            <vxe-column field="CWO_DATE" title="时间"></vxe-column>
           
          </vxe-table>
      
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


          <!-- 接收 -->
        <vxe-modal v-model="showModal" width="1100" title="接收" >  
          <template #default>
              <vxe-toolbar class="toolbarCla" ref="xToolbar">
                  <template #tools>
                        <span style="width:70px">关键字：</span>
                        <el-input
                            style="width:260px"
                            size="small"
                            placeholder="请输入关键字"
                            @keyup.enter.native="GetBatchReceive"
                            v-model="receiveName"
                            clearable>
                        </el-input>
                        &nbsp;&nbsp;&nbsp;
                        <el-button
                          type="primary"
                          size="small"
                          icon="el-icon-search"
                          @click="GetBatchReceive"
                        >搜索</el-button
                      >
                  </template>
              </vxe-toolbar>
              <vxe-table
                show-overflow
                auto-resize
                 ref="xTable1"
                :loading="loading1"
                border
                align="center"
                resizable
                height="400"
                :data="tableData1">
                  <vxe-column type="checkbox" width="80" fixed="left"/>
                  <vxe-column field="CORDER_NO" title="工单编号" width="120"/>
                  <vxe-column field="CITEM_NO" title="产品编码" width="120"></vxe-column>
                  <vxe-column field="CWIP_PNL" title="PNL数量" width="120"></vxe-column>
                  <vxe-column field="CWIP_PCS" title="SET数量" width="120"></vxe-column>
                  <vxe-column field="CZCPNL" title="转出PNL数" width="120"></vxe-column>
                  <vxe-column field="CZCPCS" title="转出PCS数" width="120"></vxe-column>
                  <vxe-column field="CUNIT" title="单位" width="120"></vxe-column>
                  <vxe-column field="CPROCESS_NAME" title="当前工艺" width="120"></vxe-column>
                  <vxe-column field="CNEXT_PROCESS_NAME" title="下一工艺" width="120"></vxe-column>
                  <vxe-column field="CWO_DATE" title="时间"  width="120"></vxe-column>
              </vxe-table>
              <vxe-pager
                align="right"
                size="small"
                @page-change="pageChange1"
                :current-page.sync="pageParams1.currentPage"
                :page-size.sync="pageParams1.pageSize"
                :total="pageParams1.totalResult"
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


              <div style="display:flex;justify-content:flex-end;margin-top:10px">
                  <el-button type="primary" @click="SaveBtn(1)" :loading="saveloading">提交</el-button>
                  <el-button @click="close">取消</el-button>
              </div>
       
          </template>
        </vxe-modal>



        <!-- 转出 -->
        <vxe-modal v-model="showModal1" width="1000" title="转出" >  
          <template #default>
              <vxe-toolbar class="toolbarCla" ref="xToolbar">
                  <template #buttons>
                    <div style="display:flex;justify-content:space-around">
                        <div style="display:flex;align-items:center;width:200px">
                          <span>当前工序:&nbsp;&nbsp;&nbsp; {{processName[0]?.CPROCESS_NAME}}</span>
                        </div>
                        <div style="display:flex;align-items:center;">
                            <span style="width:70px">工单：</span>
                            <el-input
                               style="width:260px"
                               size="small"
                                placeholder="请输入工单"
                                v-model="workOrder"
                                clearable>
                            </el-input>
                        </div>
                        <div  style="display:flex;align-items:center; margin:0 20px">
                         转出数量：
                         <el-input-number 
                           size="small"
                            v-model="countNum" 
                            :min="1" 
                              label="描述文字"
                          ></el-input-number>
                        </div>
                        <el-button
                          type="primary"
                          size="small"
                          @click="QtyCount"
                        >确认转出</el-button>

                    </div>
                     
                  </template>
              </vxe-toolbar>

              <vxe-table
                show-overflow
                auto-resize
                resizable
                :loading="loading2"
                border
                align="center"
                height="400"
                :data="tableData2">
                <vxe-column field="CORDER_NO" title="工单编号" width="200"/>
                <vxe-column field="CITEM_NO" title="产品编码" width="150"></vxe-column>
                <vxe-column field="CWIP_PNL" title="PNL数量"></vxe-column>
                <vxe-column field="CWIP_PCS" title="SET数量"></vxe-column>
                <vxe-column field="CUNIT" title="单位"></vxe-column>
                <vxe-column field="CPROCESS_NAME" title="当前工艺"></vxe-column>
                <!-- <vxe-column title="操作" width="100">
                  <template #default="{row}">
                    <el-button 
                    type="danger" 
                    size="small"
                    icon="el-icon-delete"
                    @click="Delete(row,2)"
                   >移除</el-button>
                  </template>
                </vxe-column> -->
              </vxe-table>
              <!-- <div style="display:flex;justify-content:flex-end;margin-top:10px">
                  <el-button type="primary" @click="SaveBtn(2)" :loading="saveloading">提交</el-button>
                  <el-button @click="close">取消</el-button>
              </div> -->
          </template>
        </vxe-modal>


        <!-- 生产过数 -->
        <vxe-modal v-model="showModal2" width="1200" title="生产过数" >  
          <template #default>
              <vxe-toolbar class="toolbarCla" ref="xToolbar">
                  <template #buttons>
                    <div style="display:flex;justify-content:space-around;width:100%">
                        <div style="display:flex;align-items:center;width:200px">
                          当前工序:&nbsp;&nbsp;&nbsp; {{processName[0]?.CPROCESS_NAME}}
                        </div>
                        <div style="display:flex;align-items:center;">
                            <span style="width:70px">工单：</span>
                            <el-input
                               style="width:360px"
                                placeholder="请扫描工单"
                                @keyup.enter.native="SacnMoCount"
                                v-model="workOrder"
                                clearable>
                            </el-input>
                        </div>
                        <div  style="display:flex;align-items:center; margin:0 20px">
                            <el-radio-group v-model="radio">
                                <el-radio label="N">接收</el-radio>
                                <el-radio label="Y">转出</el-radio>
                            </el-radio-group>
                        </div>

                 

                    </div>
                     
                  </template>
              </vxe-toolbar>

              <vxe-table
                show-overflow
                auto-resize
                resizable
                :loading="loading2"
                border
                align="center"
                height="400"
                :data="tableData3">
                <vxe-column field="CORDER_NO" title="工单编号" width="200"/>
                <vxe-column field="CITEM_NO" title="产品编码" width="150"></vxe-column>
                <vxe-column field="CWIP_PNL" title="PNL数量"></vxe-column>
                <vxe-column field="CWIP_PCS" title="SET数量"></vxe-column>
                <vxe-column field="CWO_DATE" title="时间">
                  <template #default="{row}">
                      <span>{{getTime(row.CWO_DATE)}}</span>
                  </template>
                </vxe-column>
                <vxe-column field="CCOUNT_TYPE" title="类型" width="70"></vxe-column>

                <vxe-column field="CREMARK" title="过数结果"></vxe-column>
              
              </vxe-table>
             
          </template>
        </vxe-modal>


    </div>
  </template>
  <script>
      import {
        GetProcessDatas,
        GetAll,
        GetMoInfo,
        AddCount,
        SacnMoCount,
        GetBatchReceive,
        SaveBatchReceive
      } from "./Api.js";
      export default {
          name: "ProductionHistory",
          data() {
            return {
                time: '',
                tableData1:[],
                processData:[],
                pageParams: {
                  currentPage: 1,
                  pageSize: 10,
                  totalResult: 10,
                },

                pageParams1: {
                  currentPage: 1,
                  pageSize: 10,
                  totalResult: 10,
                },

                process:'',
                loading: false, //表格加载中
                tableData: [], //表格数据
                keywords: "", //搜索框
                showModal: false, //新增或编辑弹窗
                loading1:false,
                workOrder:'', //工单
                saveloading:false,
                CIS_FINISH:'', 
                showModal1:false,
                tableData2:[],
                processName:[],
                showModal2:false,
                tableData3:[],
                radio:'N',
                receiveName:'',
                countNum:1,
                loading2:false
            
            };
          },
          computed: {
          
          },
        
          created() {
            console.log(localStorage.getItem('process'));
            
            if(localStorage.getItem('process') != null){
               this.process = localStorage.getItem('process')
            }
            this.GetProcessDatas('')
              // this.GetProcessDatas()
              this.GetAll()
          },
          mounted() {
            
          },
          methods: {
            rememberProcess(val){
              localStorage.setItem('process',this.process)
            },


            QtyCount(){
              let params = {
                processNo:this.process,
                orderNo:this.workOrder,
                qty:this.countNum,
              }
              QtyCount(params).then(res=>{
                if (res.code == 200 && res.data.Success) {
                  this.$message.success(res.data.Content)
                  this.tableData2 = res.data.Datas
                }else{
                  this.$message.error(res.data.Content)
                }
              })
            },
            // 生产过数回车
            SacnMoCount(){
              let params = {
                  processNo:this.process,
                  orderNo:this.workOrder,
                  isFinish:this.radio,
                }
                SacnMoCount(params).then(res=>{
                  if (res.code == 200 && res.data.Success) {
                    // let arr = this.tableData3.filter(item=>item.CORDER_ID === res.data.Datas.CORDER_ID)  
                    // if (arr.length > 0) {
                    //     this.$message.error('工单已存在，请不要重复扫描')
                    //     return
                    // }
                      this.$message.success(res.data.Content)
                      this.tableData3.push(res.data.Datas)
                    }else {
                      this.$message.error(res.data.Content)
                    }
                }).finally(()=>{
                  this.workOrder = ''
                })
            },
            // 接收回车
            GetMoInfo(){
                let params = {
                  processNo:this.process,
                  orderNo:this.workOrder,
                  isFinish:this.CIS_FINISH,
                }
                GetMoInfo(params).then(res=>{
                  if (res.code == 200 && res.data.Success) {
                    // let arr = this.tableData1.filter(item=>item.CORDER_ID === res.data.Datas.CORDER_ID)  
                    // if (arr.length > 0) {
                    //     this.$message.error('工单已存在，请不要重复扫描')
                    //     return
                    // }
                    this.$message.success(res.data.Content)
                      this.tableData1.push(res.data.Datas)
                    }else {
                      this.$message.error(res.data.Content)
                    }
                }).finally(()=>{

                  this.workOrder = ''
                })
            },

            // 转出回车
            GetMoInfo1(){
                let params = {
                  processNo:this.process,
                  orderNo:this.workOrder,
                  isFinish:this.CIS_FINISH,
                }
                GetMoInfo(params).then(res=>{
                  if (res.code == 200 && res.data.Success) {
                  // let arr = this.tableData2.filter(item=>item.CORDER_ID === res.data.Datas.CORDER_ID)  
                  // if (arr.length > 0) {
                  //     this.$message.error('工单已存在，请不要重复扫描')
                  //     return
                  // }
                  this.$message.success(res.data.Content)
                    this.tableData2.push(res.data.Datas)
                  }else {
                    this.$message.error(res.data.Content)
                  }
                }).finally(()=>{
                
                  this.workOrder = ''
                })
            },

            // 提交
            SaveBtn(index){
                if (index === 1) {
                    SaveBatchReceive(this.$refs.xTable1.getCheckboxRecords()).then(res=>{
                      if (res.code == 200 && res.data.Success) {
                        this.$message.success(res.data.Content)
                        this.showModal = false
                        this.GetAll()
                      }else{
                        this.$message.error(res.data.Content)
                      }
                    }).finally(()=>{
                    })
                }else if (index === 2) {
                    if (this.tableData2.length === 0) {
                        this.$message.error('请先扫描工单进行提交')
                        return
                      }
                    let data = this.tableData2.map(item=>{
                        item.CIS_FINISH = this.CIS_FINISH /*接收:N、转出:Y*/
                        return item
                    })
                    AddCount(data).then(res=>{
                      if (res.code == 200 && res.data.Success) {
                        this.$message.success(res.data.Content)
                        this.showModal1 = false
                        this.GetAll()
                      }else{
                        this.$message.error(res.data.Content)
                      }
                    }).finally(()=>{
                      this.saveloading = false
                    })
                }
            },

            close(){
              this.showModal = false
              this.showModal1 = false
            },


            //接收
            receive(){
              // this.processName = ''
              // this.workOrder = ''
              this.tableData1 = []
              if (!this.process) {
                this.$message.error('请先选择工序')
                return
              }
              //   this.processName  = this.processData.filter(item=>item.CPROCESS_NO == this.process)
              //   this.CIS_FINISH = 'N'
               this.GetBatchReceive()
                this.showModal = true
                
            },

            GetBatchReceive(){
                let params = {
                   condition:this.receiveName,
                   processNo:this.process,
                   pageIndex:this.pageParams1.currentPage,
                   pageSize:this.pageParams1.pageSize
                }
                GetBatchReceive(params).then(res=>{
                  if (res.code == 200 && res.data.Success) {
                     this.tableData1 = res.data.Datas
                     this.pageParams1.totalResult = res.data.TotalRows* 1
                  }else{
                    this.$message.error(res.data.Content)
                  }
                })
            },

            // 移除
            Delete(row,index){
              if (index === 1) {
                 this.tableData1 = this.tableData1.filter(item=>item.CORDER_ID != row.CORDER_ID)
              }else {
                this.tableData2 = this.tableData2.filter(item=>item.CORDER_ID != row.CORDER_ID)
              }
            },


            // 转出
            outGoing(){
              this.processName = ''
              this.workOrder = ''
              this.tableData2 = []
              if (!this.process) {
                this.$message.error('请先选择工序')
                return
              }
              this.processName  = this.processData.filter(item=>item.CPROCESS_NO == this.process)
               this.CIS_FINISH = 'Y'
               this.showModal1 = true
            },


            // 生产过数
            Overcounting(){
              this.processName = ''
              this.workOrder = ''
              this.tableData3 = []
              if (!this.process) {
                this.$message.error('请先选择工序')
                return
              }
              this.processName  = this.processData.filter(item=>item.CPROCESS_NO == this.process)
               this.showModal2 = true
            },


              // 工序下拉框
              GetProcessDatas(val){         
                  GetProcessDatas({condition:val}).then(res=>{
                      if(res.code == 200 && res.data.Success){
                          this.processData = res.data.Datas
                      } else {
                          this.$message.error(res.data.Content)
                      }
                  })
              },


              //分页
              pageChange(val) {
                  this.loading = true
                  this.pageParams.currentPage = val.currentPage
                  this.pageParams.pageSize = val.pageSize
                  this.GetAll()
              },


              //分页
              pageChange1(val) {
                  this.loading = true
                  this.pageParams1.currentPage = val.currentPage
                  this.pageParams1.pageSize = val.pageSize
                  this.GetBatchReceive()
              },
        
              GetAll() {
                  let params = {
                      condition: this.keywords,
                      processNo:this.process,
                      pageIndex:this.pageParams.currentPage,
                      pageSize:this.pageParams.pageSize,
                  }
                  GetAll(params).then((res) => {
                      if(res.code == 200 && res.data.Success){
                          this.tableData = res.data.Datas
                          this.pageParams.totalResult = res.data.TotalRows* 1
                          this.loading = false
                      } else {
                          this.$message.error(res.data.Content)
                      }      
                  })
              },

              reset(){
                  this.keywords = ''
                  this.process = ''
                  this.GetAll()
              },

              //查询
              onSubmit() {
                  this.loading = true
                  this.pageParams.currentPage =1
                  this.GetAll()
              },

             getTime(date) {
                if (date == null) {
                  return
                }
                var dateString = new Date(date)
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
                  dateString.getSeconds()
                return FormattedDateTime
              },
      },
  }
  </script>
  <style lang="scss">
  .ProductionHistory {
    height: calc(100vh - 130px);
    padding: 5px 10px 0px 10px;
    background: #fff;
    //用表格高度去撑起
    .vxe-table--body-wrapper {
      height: calc(100vh - 255px);
    }
  }
  </style>
  