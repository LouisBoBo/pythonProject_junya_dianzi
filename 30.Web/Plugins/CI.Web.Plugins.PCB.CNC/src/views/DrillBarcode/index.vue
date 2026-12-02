
<!-- 钻咀条码查询 -->
<template lang="">
    <div class="DrillBarcode">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex">
                    <el-button 
                      class="pinBtnAddCla" 
                      icon="el-icon-folder-opened" 
                      type="primary" 
                      size="small" 
                      @click="patchWork"
                    >
                   补打
                    </el-button>
            </div>
          </template>
          <template #tools>
               <div style="display:flex;align-items:center">
                   <div style="display:flex;align-items:center">
                        <span>条码状态：</span>
                        <el-select 
                         v-model="status"
                         filterable 
                         size="small"
                         placeholder="请选择条码状态">
                            <el-option
                                v-for="item in statusValue"
                                :key="item.CDIC_CODE"
                                :label="item.CDIC_NAME"
                                :value="item.CDIC_CODE">
                            </el-option>
                        </el-select>
                    </div>
                   <div style="display:flex;align-items:center;margin:0 10px">
                        <span>关键词：</span>
                        <el-input
                            style="width: 180px; margin: 0 10px"
                            size="small"
                            v-model="keywords"
                            @keyup.enter.native="queryButton"
                            placeholder="请输入关键词搜索"
                        />
                    </div>
                   <div style="display:flex;align-items:center">
                    <span>时间：</span>
                    <el-date-picker
                        size="small"
                        v-model="dataValue"
                        format="yyyy-MM-dd"
                        type="datetimerange"
                        range-separator="至"
                        start-placeholder="开始日期"
                        end-placeholder="结束日期">
                    </el-date-picker>
                   </div>

                </div>
              <div style="display:flex;margin:0 15px">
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
                  <el-button 
                      type="info" 
                      @click="exportAllDataEvent" 
                      size="small" 
                      icon="el-icon-upload"
                  >导出</el-button>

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

              <vxe-column sortable type="checkbox" width="60"></vxe-column>
              <vxe-column sortable field="CBARCODE"  title="钻咀条码" width="150"> </vxe-column>
              <vxe-column sortable field="CITEM_NO" title="物料编码" width="170"></vxe-column>
              <vxe-column sortable field="CITEM_NAME" title="物料名称" width="170"></vxe-column>
              <vxe-column sortable field="CREMARK" title="物料规格" width="160"></vxe-column>
              <vxe-column sortable field="CSUPPLIER_NO" title="供应商编码" width="150"></vxe-column>
              <vxe-column sortable field="CSUPPLIER_NAME" title="供应商名称" width="160"></vxe-column>
              <vxe-column sortable field="CQTY" title="数量" width="120"></vxe-column>
              <vxe-column sortable field="CGRIND_NUMBER" title="研磨次数" width="120"></vxe-column>
              <vxe-column sortable field="CDM_CHECKED" title="是否镀膜" width="120">
                <template #default="{row}">
                    <span>{{row.CDM_CHECKED ? '是' : '否'}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CDIAMETER" title="钻咀直径" width="120"></vxe-column>
              <vxe-column sortable field="CDRILLLENGTH" title="钻咀长度"width="120"></vxe-column>
              <vxe-column sortable field="CLOT_NO" title="批次号"width="150"></vxe-column>
              <vxe-column sortable field="CPRODUCTION_DATETIME" title="生产日期"width="150">
                <template #default="{row}">
                 <span>{{moment(row.CPRODUCTION_DATETIME).format('YYYY-MM-DD')}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CSTATUS_NAME" title="状态"width="150"></vxe-column>
              <vxe-column sortable field="CDISPLAY_NAME" title="打印人"width="150"></vxe-column>
              <vxe-column sortable field="CDATETIME_CREATED" title="打印时间"width="150">
                <template #default="{row}">
                  <span>{{moment(row.CDATETIME_CREATED).format('YYYY-MM-DD HH:mm:ss')}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CSTOCK_DATE" title="入库时间"width="150">
                <template #default="{row}">
                  <span>{{row.CSTOCK_DATE ? moment(row.CSTOCK_DATE).format('YYYY-MM-DD HH:mm:ss') : ''}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CSCRAP_DATE" title="报废时间"width="150">  
                <template #default="{row}">
                  <span>{{row.CSCRAP_DATE ? moment(row.CSCRAP_DATE).format('YYYY-MM-DD HH:mm:ss') : ''}}</span>
                </template>           
              </vxe-column>
              <vxe-column sortable title="操作"width="150" fixed="right"> 
                <template #default="{row}">
                    <el-button type="text" @click="removeCard(row)" :disabled="row.CQTY <= '0'">拆码</el-button>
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

            <vxe-modal v-model="showModal" width="600" @close="close('modalForm')" v-if="showModal" title="拆码">
              <el-form :model="modalForm" :rules="rules" ref="modalForm" label-width="100px" >
                  <el-form-item label="被拆条码:" >
                    <el-input v-model="modalForm.CBARCODE" disabled></el-input>
                  </el-form-item>
                  <el-form-item label="被拆数量:">
                    <el-input v-model="modalForm.CQTY" disabled></el-input>
                  </el-form-item>
                  <el-form-item label="拆卡数量:" prop="region">
                    <el-input v-model="modalForm.cardNumber" type="number"></el-input>
                  </el-form-item>
                  <el-form-item label="拆码备注:">
                    <el-input  
                        type="textarea"
                        :rows="4" 
                        v-model="modalForm.remark"></el-input>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="submitForm('modalForm')">提交</el-button>
                    <el-button @click="resetForm('modalForm')">取消</el-button>
                </el-form-item>
              </el-form>
         </vxe-modal>
    </div>
  </template> 
  <script>
import {
    GetDictionaryDatas,
    GetDrillBarcode,
    SplitBarcode,
    GetTemplateByCode
 } from './Api';
import moment from "moment";
import { hiprint,defaultElementTypeProvider,autoConnect } from 'vue-plugin-hiprint'

export default {
    name: "DrillBarcode",
 
    data() {
      return {
        moment,
        keywords:'',  //关键字
        dataValue:[
            moment().subtract('30','days').format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')
        ],
        CLOC_ID:0,
        loading:false,
        tableData: [], //列表
        pageParams: {
            currentPage: 1,
            pageSize: 10,
            totalResult: 10,
        }, 
        rules:{},
        bool:false,
        status:'', 
        statusValue:[], //条码状态下拉框
        showModal:false, //弹窗
        modalForm:{
            CBARCODE:'', //被拆条码
            CQTY:'', //被拆数量
            cardNumber:0, //拆卡数量
            remark:'', //拆码备注
        },
      };
    },
    computed:{
    
    },
    created() {
      this.GetDrillBarcode()
      this.GetDictionaryDatas()
    },
    mounted() {
       
        // 初始化 provider
        autoConnect()
        hiprint.init({
            providers: [defaultElementTypeProvider()]
        })
    },
    methods: {
        // 拆卡按钮
        removeCard(row){
            console.log(row);
           if(row.CSTATUS_NAME == '在库' || row. CSTATUS_NAME == '研磨完成'){
                this.modalForm.CBARCODE = row.CBARCODE
                this.modalForm.CQTY = row.CQTY
                this.showModal = true
           } else {
               this.$message.error('状态必须是在库或者研磨完成条码拆码')
           }
         
        },

        GetTemplateByCode(records){
                let param ={
                    code: 'DRILL_PRINTING'
                }
                GetTemplateByCode(param).then(res => {
                  console.log(res);
                    if(res?.data?.Success){
                        let data = JSON.parse(res.data.Datas.CCONTENT)
                        if(data.panels[0].printElements.length > 0){
                            data.panels[0].printElements.map(item => {
                                if(item.options?.field){
                                    item.options.field = item.options.field.replace(/%/g,'')
                                }
                               
                                return item
                            })
                        }
                        // 创建模板对象 详见 "模板" 文档
                        let hiprintTemplate = new hiprint.PrintTemplate({ template: data });
                        hiprint.print2({
                            templates: [
                                { template: hiprintTemplate, data: records },
                            ],
                    
                        });
                    } else {
                        this.$message({
                            message: res.data.Content,
                            type: "error",
                        });
                    }
                })
            },
      
        // 查询按钮
        queryButton(){
          this.pageParams.currentPage = 1
          this.GetDrillBarcode()
        },

        // 补打按钮
        patchWork(){
          let records = this.$refs.xTable1.getCheckboxRecords()
          this.GetTemplateByCode(records)
        },

        // 拆码提交
        submitForm(formName){
        
            if(this.modalForm.cardNumber <=0 || this.modalForm.cardNumber >= this.modalForm.CQTY){
                this.$message.error('拆卡数量必须大于0并且小于被拆数量')
                return
            }
            this.$refs[formName].validate((valid) => {
              if (valid) {
                let params = {
                    barcode:this.modalForm.CBARCODE,
                    qty:this.modalForm.cardNumber,
                    remark:this.modalForm.remark
                }
                SplitBarcode(params).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.$message.success(res.data.Content)
                        this.showModal = false
                        this.GetDrillBarcode()
                    }else {
                        this.$message.error(res.data.Content)
                    }
                })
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
        //  导出
        exportAllDataEvent(){
            let params = {
                condition:this.keywords,
                status:this.status,
                startTime:this.dataValue[0],
                endTime:this.dataValue[1],
                pageIndex:1,
                pageSize:this.pageParams.totalResult
            }
            GetDrillBarcode(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    res.data.Datas.forEach(item => {
                      item.CDATETIME_CREATED = moment(item.CDATETIME_CREATED).format('YYYY-MM-DD HH:mm:ss')
                      item.CPRODUCTION_DATETIME = moment(item.CPRODUCTION_DATETIME).format('YYYY-MM-DD')
                    });
                    this.$refs.xTable1.exportData({
                        filename: '钻咀条码查询',
                        type: 'xlsx',
                        isHeader: true,
                        isFooter: true,
                        data: res.data.Datas
                    }) 
                } 
            })
        },
        // 获取条码状态
        GetDictionaryDatas(){
            GetDictionaryDatas({parent:'DRILL_BIT_BARCODE_STATUS'}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.statusValue = res.data.Datas
                }
            })
        },
        // 获取列表数据
        GetDrillBarcode(){
            this.loading = true
            let params = {
                condition:this.keywords,
                status:this.status,
                startTime:this.dataValue[0],
                endTime:this.dataValue[1],
                pageIndex:this.pageParams.currentPage,
                pageSize:this.pageParams.pageSize
            }
            GetDrillBarcode(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                   this.tableData = res.data.Datas
                  this.pageParams.totalResult = res.data.TotalRows
                   this.loading = false
                } else {
                   this.$message.error(res.data.Content)
                }
            })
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
      
         //分页
         pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize; 
            this.GetDrillBarcode()    
         },
      
        reset(){
            this.keywords = ''
            this.status = ''
            this.dataValue = [
                moment().subtract('30','days').format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')
            ],
            this.GetDrillBarcode()
        },

    },
  };
  </script>
  <style lang="scss">
  .DrillBarcode {
      padding: 5px 10px 0px 10px;
      background: #fff;
      margin: 10px;
      height: calc(100vh - 133px);
      .vxe-table--body-wrapper {
        height: calc(100vh - 335px);
      }
    
  }

  </style>
  