<template lang="">
    <div class="BatchProcess">
          <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
              <el-button 
                icon="el-icon-download"
                type="primary"
                size="small"
                @click="receive"
              >批量接收</el-button> 
              <el-button 
                icon="el-icon-upload2"
                size="small"
                type="primary"
                @click="outGoing"
              >批量转出</el-button>

              <!-- <el-button 
                icon="el-icon-s-finance"
                size="small"
                type="primary"
                @click="Overcounting"
              >生产过数</el-button> -->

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
            <vxe-column type="checkbox" width="80"/>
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


        </vxe-modal>


    </div>
  </template>
  <script>
      import {
        GetProcessDatas,
        GetAll,
        BatchTransfer,
        BatchReceive
      } from "./Api.js";
      export default {
          name: "BatchProcess",
          data() {
            return {
                time: '',
                tableData1:[],
                processData:[],
                pageParams: {
                  currentPage: 1,
                  pageSize: 100,
                  totalResult: 10,
                },
                process:'',
                loading: false, //表格加载中
                tableData: [], //表格数据
                keywords: "", //搜索框
            
            };
          },
          computed: {
          
          },
        
          created() {
            
            if(localStorage.getItem('process2') != null){
               this.process = localStorage.getItem('process2')
            }
            this.GetProcessDatas('')
              this.GetAll()
          },
          mounted() {
            
          },
          methods: {
            rememberProcess(val){
              localStorage.setItem('process2',this.process)
            },



            //接收
            receive(){
                let records = this.$refs.xTable.getCheckboxRecords()
                if (records.length === 0) {
                  this.$message.error('请选择接收数据')
                  return
                }
                this.$confirm('是否接收?', '提示', {
                    confirmButtonText: '确定',
                    cancelButtonText: '取消',
                    type: 'warning'
                }).then(() => {
                  BatchReceive(records).then(res=>{
                      if (res.code == 200 && res.data.Success) {
                        this.$message.success(res.data.Content || res.msg)
                        this.GetAll()
                      }else{
                        this.$message.error(res.data.Content || tes.msg)
                      }
                    })
                }).catch(() => {
                  this.$message({
                    type: 'info',
                    message: '已取消'
                  });          
                });

            },



            // 转出
            outGoing(){
              let records = this.$refs.xTable.getCheckboxRecords()
              if (records.length === 0) {
                this.$message.error('请选择转出数据')
                return
              }
              this.$confirm('是否转出?', '提示', {
                  confirmButtonText: '确定',
                  cancelButtonText: '取消',
                  type: 'warning'
              }).then(() => {
                  BatchTransfer(records).then(res=>{
                    if (res.code == 200 && res.data.Success) {
                      this.$message.success(res.data.Content || res.msg)
                      this.GetAll()
                    }else{
                      this.$message.error(res.data.Content || tes.msg)
                    }
                  })
              }).catch(() => {
                this.$message({
                  type: 'info',
                  message: '已取消'
                });          
              });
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
  .BatchProcess {
    height: calc(100vh - 130px);
    padding: 5px 10px 0px 10px;
    background: #fff;
    //用表格高度去撑起
    .vxe-table--body-wrapper {
      height: calc(100vh - 255px);
    }
  }
  </style>
  