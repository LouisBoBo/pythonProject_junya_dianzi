<template lang="">
    <div class="equipmentBrand">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex">
                  <el-button 
                      class="pinBtnAddCla" 
                      icon="el-icon-download" 
                      type="primary" 
                      size="small" 
                      @click="importExcel"
                    >
                    导入
                    </el-button>

                    <el-button 
                      class="pinBtnAddCla" 
                      icon="el-icon-plus" 
                      type="primary" 
                      size="small" 
                      @click="importExcel"
                    >
                    新增
                    </el-button>
            </div>
          </template>
          <template #tools>
            <div style="display:flex;align-items:center">
                    <span>关键词：</span>
                    <el-input
                        style="width: 180px; margin: 0 10px"
                        size="small"
                        v-model="keywords"
                        @keyup.enter.native="queryButton"
                        placeholder="请输入关键词搜索"
                    />
                </div>
              <div style="display:flex">
                  <el-button 
                      type="primary" 
                      size="small" 
                      icon="el-icon-search" 
                      @click="queryButton"
                  >查询</el-button>
                  <el-button 
                      type="info" 
                      @click="reset" 
                      size="small" 
                      icon="el-icon-refresh-right"
                  >重置</el-button>
              </div>
        </template>
        </vxe-toolbar>
          <vxe-table 
            border 
            ref="xTable1" 
            :data="tableData"
            :loading="loading"
            :export-config="{}"
            resizable
            :row-config="{isHover: true, isCurrent:true}"
            show-overflow
            align="center"
              >
              <vxe-column sortable field="CINSPECTION_QTY" title="编码" width="120"> </vxe-column>
              <vxe-column sortable  title="名称" width="120" field="CPASS_QTY"> </vxe-column>
              <vxe-column sortable field="CPASS_RATE" title="描述" ></vxe-column>
              <vxe-column sortable field="CBLL2" title="品牌分类"></vxe-column>
              <vxe-column sortable field="CCOPPER_RESIDUE" title="企业"></vxe-column>
              <vxe-column sortable  field="CIS_PM_CANCEL" title="状态" align="left" width="150">
                  <template #default="{row}">
                      <el-switch
                        @change="changeCansel(row)"
                        v-model="row.CIS_PM_CANCEL"
                        active-value="N"
                        inactive-value="Y">
                    </el-switch>
                  </template>
              </vxe-column>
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

          <!-- 新增或编辑弹窗关闭 -->
          <vxe-modal v-model="showModal" width="600" @close="close('modalForm')" v-if="showModal">
              <template #title>
                <span>{{title}}</span>
              </template>

              <el-form :model="modalForm" :rules="rules" ref="modalForm" label-width="100px" class="demo-modalForm">
                  <el-form-item label="编码:" prop="name">
                    <el-input v-model="modalForm.name"></el-input>
                  </el-form-item>
                  <el-form-item label="名称:" prop="name">
                    <el-input v-model="modalForm.name"></el-input>
                  </el-form-item>
                  <el-form-item label="描述:" prop="name">
                    <el-input  
                        type="textarea"
                        :rows="4" 
                        v-model="modalForm.name"></el-input>
                  </el-form-item>
                  <el-form-item label="活动区域:" prop="region">
                    <el-select v-model="modalForm.region" placeholder="请选择活动区域" style="width:100%">
                      <el-option label="区域一" value="shanghai"></el-option>
                      <el-option label="区域二" value="beijing"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item label="企业:" prop="name">
                    <el-input v-model="modalForm.name"></el-input>
                  </el-form-item>
                  <el-form-item label="状态:" prop="name">
                    <el-checkbox v-model="modalForm.name"></el-checkbox>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="submitForm('modalForm')">提交</el-button>
                    <el-button @click="resetForm('modalForm')">取消</el-button>
                </el-form-item>
              </el-form>
         </vxe-modal>

        <excelImport
          v-if="showExcelModal"
          :showExcelModal="showExcelModal" 
          @showExcelModal="showExcelModal = false"
        ></excelImport>
    </div>
  </template> 
  <script>
import { } from "@/api/equipmentBrand.js";
import excelImport from "./excelImport.vue";
import moment from "moment";
export default {
    name: "equipmentBrand",
    components: {
      excelImport
    },
    data() {
      return {
        moment,
        keywords:'',  //关键字
        dataValue:[],
        title:'',
        showExcelModal:false,
        modalForm:{},
        rules:{}, //校验规则
        showModal: true, //弹框显示与隐藏
        loading: false, //表格加载中
        loading: false, //加载状态
        tableData: [], //模板列表
        pageParams: {
            currentPage: 1,
            pageSize: 10,
            totalResult: 10,
        }, 
      };
    },
    computed:{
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
    created() {
        this.setTimeValue()
    },
    mounted() {},
    methods: {
        // 导入按钮
        importExcel(){
            this.showExcelModal = true
        },

        // 新增编辑弹窗提交按钮
        submitForm(formName){
            this.$refs[formName].validate((valid) => {
              if (valid) {
              } else {
                return false;
              }
            });
        },
        // 取消弹窗
        resetForm(formName){
          this.$refs[formName].resetFields();
          this.showModal = false
        },

        // 关闭弹窗
        close(formName){
          this.$refs[formName].resetFields();
          this.showModal = false
        },
        // 查询按钮
        queryButton(){
            this.pageParams.currentPage = 1
            this.GetPageData() 
        },

        // 获取列表数据
        GetPageData(){  
            this.loading = true 
            let params = {
                customerNo:this.customerCode,
                itemNo:this.modelNo,
                moLot:this.cardNo,
                process:this.keywords,
                startTime:this.dataValue[0],
                endTime:this.dataValue[1],
                pageIndex:this.pageParams.currentPage,
                pageSize:this.pageParams.pageSize
            }
            GetPageData(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                    this.loading = false
                }
            })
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
              this.dataValue[1] =moment(`${Y}-${M}-${D}`).add(+1,'day').format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
            }
      },

      // 时间格式化
      getTime(date) {
          if (date == null) {
            return;
          }
          var dateString = new Date(date); // 注意js里面的getMonth是从0开始的
          let H =
            dateString.getHours() < 10
              ? "0" + dateString.getHours()
              : dateString.getHours();
          let M =
            dateString.getMinutes() < 10
              ? "0" + dateString.getMinutes()
              : dateString.getMinutes();
          let S =
            dateString.getSeconds() < 10
              ? "0" + dateString.getSeconds()
              : dateString.getSeconds();
          let FormattedDateTime =
            dateString.getFullYear() +
            "-" +
            (dateString.getMonth() + 1) +
            "-" +
            dateString.getDate() +
            " " +
            H +
            ":" +
            M +
            ":" +
            S;
          return FormattedDateTime;
        },


        // 开关
        changeCansel(row){
            if(row.CIS_PM_CANCEL == 'Y'){
              row.CIS_PM_CANCEL = 'N'
            } else if(row.CIS_PM_CANCEL == 'N'){
              row.CIS_PM_CANCEL = 'Y'
            }else {
                row.CIS_PM_CANCEL = 'Y'
            }  
            // let str = row.CIS_PM_CANCEL == 'Y' ? '开启' : '关闭'
            this.$confirm(`是否${row.CIS_PM_CANCEL == 'Y' ? '开启' : '关闭'}设备点检?`, '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
                if(row.CIS_PM_CANCEL == 'Y'){
                    row.CIS_PM_CANCEL = 'N'
                }else {
                    row.CIS_PM_CANCEL = 'Y'
                }
            
            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消同步'
                });          
            });

        },
         //分页
         pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize; 
            this.GetPageData()    
         },
      
        reset(){
            this.keywords = ''
            this.GetPageData()
        },

    },
  };
  </script>
  <style lang="scss">
  .equipmentBrand {
      padding: 5px 10px 0px 10px;
      background: #fff;
      margin: 10px;
      height: calc(100vh - 133px);
      .vxe-table--body-wrapper {
        height: calc(100vh - 335px);
      }
  }

  </style>
  