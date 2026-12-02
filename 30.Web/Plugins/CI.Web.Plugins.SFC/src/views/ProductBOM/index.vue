
<!-- 产品BOM -->
<template lang="">
    <div class="ProductBOM">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex">
                  
                    <div style="display:flex;align-items:center;margin:0 10px">
                       
                        <el-input
                            style="width: 180px; margin: 0 10px"
                            size="small"
                            clearable
                            v-model="keywords"
                            @keyup.enter.native="queryButton"
                            placeholder="回车关键字查询"
                        />
                   
                        <el-button 
                            type="primary" 
                            size="small" 
                            icon="el-icon-search" 
                            @click="GetItemDatas"
                        >查询</el-button>
                        <el-button 
                            type="info" 
                            @click="reset" 
                            size="small" 
                            icon="el-icon-refresh-right"
                        >重置</el-button> 
                        <el-button 
                            class="pinBtnAddCla" 
                            icon="el-icon-download" 
                            type="primary" 
                            size="small" 
                            @click="importExcel"
                            >
                            导入
                        </el-button>
                    </div>
            </div>
          </template>
        </vxe-toolbar>

      
      
          <div
            style="display: flex; justify-content: space-between; width: 100%">
            <div style="width:40%">
                <vxe-table 
                    border 
                    ref="xTable1" 
                    :data="tableData"
                    :loading="loading"
                    :export-config="{}"
                    resizable
                    @cell-dblclick="handleTableRow"
                    :row-config="{isHover: true, isCurrent:true}"
                    show-overflow
                    align="center"
                    >
                    <vxe-column field="CITEM_NO"  title="产品编码"> </vxe-column>
                    <vxe-column field="CITEM_NAME" title="产品名称"></vxe-column>
                    <vxe-column field="CITEM_VERSION" title="版本" width="100"></vxe-column>
                    <vxe-column title="操作"width="150" fixed="right"> 
                        <template #default="{row}">
                            <el-button type="text" @click="GetItemBom(row)">物料清单</el-button>
                            <el-button type="text" @click="AddItemBom(row)">新增</el-button>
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
                        
            </div>
                      
           <div style="width: 59%"  class="boxCard">
            <el-tabs type="border-card" >
                <el-tab-pane label="物料清单">
                    <div class="topTable">
                        <vxe-table
                            show-overflow
                            border
                            ref="tableData2"
                            :data="tableData2" 
                            :loading="loading2"
                            align="center" 
                            resizable
                            :row-config="{isHover: true, isCurrent:true}">
                            <vxe-column field="CPROCESS_NO" title="工序编码" ></vxe-column>
                            <vxe-column field="CPROCESS_NAME" title="工序名称" > </vxe-column>
                            <vxe-column field="CITEM_NO" title="物料编码" ></vxe-column>
                            <vxe-column field="CITEM_NAME" title="物料名称" ></vxe-column>
                            <vxe-column field="CITEM_SPEC" title="规格型号"  ></vxe-column>
                            <vxe-column  title="操作" width="180">
                                <template #default="{row}">
                                    <el-button type="text" @click="GetItemBomReplace(row)">替代料</el-button>
                                    <el-button type="text" @click="AddItemBomReplace(row)">新增</el-button>
                                    <el-button type="text" @click="DeleteItemBom(row)" style="color:red">移除</el-button>
                                </template>
                            </vxe-column>
                        </vxe-table>
                    </div>
               
                </el-tab-pane>
              </el-tabs>
          
              <el-tabs type="border-card">
                <el-tab-pane label='替代料'>
                    <div class="bottomTable">
                        <vxe-table 
                            border
                            :data="tableData1" 
                            align="center" 
                            :loading="loading1"  
                            resizable
                            :row-config="{isHover: true, isCurrent:true}">
                            <vxe-column field="CITEM_NO" title="物料编码" ></vxe-column>
                            <vxe-column field="CITEM_NAME" title="物料名称" > </vxe-column>
                            <vxe-column field="CITEM_SPEC" title="规格型号" ></vxe-column>
                            <vxe-column title="操作" width="100">
                                <template #default="{row}">
                                    <el-button type="text" size="small" style="color:red" @click="removeBtn(row)">移除</el-button>
                                </template>
                            </vxe-column>
                        
                        </vxe-table>
                    </div>
                 
                </el-tab-pane>
              </el-tabs>
              
          </div>
      </div>

            <!-- 新增或编辑弹窗关闭 -->
            <vxe-modal v-model="showModal" width="700" @close="close('modalForm')" v-if="showModal" title="新增物料">
           
              <el-form :model="modalForm" :rules="rules" ref="modalForm" label-width="100px" >
                 
                  <el-form-item label="产品编码:" prop="CITEM_NO">
                    <el-input 
                        disabled
                        v-model="modalForm.CITEM_NO" 
                        placeholder="请选择产品编码"
                       ></el-input>
                    </el-form-item>
                  
                    <el-form-item label="产品名称:" prop="CITEM_NAME">
                        <el-input 
                        disabled
                        placeholder="请输入产品名称"
                        v-model="modalForm.CITEM_NAME"></el-input>
                    </el-form-item>
                    <el-form-item label="产品版本:" prop="CITEM_VERSION">
                        <el-input 
                        disabled
                        placeholder="请输入产品版本"
                        v-model="modalForm.CITEM_VERSION"></el-input>
                    </el-form-item>

                
                    <el-form-item label="使用工序:" prop="CPROCESS_NAME">
                        <el-select 
                           :disabled="!bool"
                            filterable 
                            :filter-method="GetAllProcessDatas"
                            @focus="GetAllProcessDatas('')"
                            v-model="modalForm.CPROCESS_NAME" 
                            placeholder="请选择使用工序" 
                            style="width:100%"
                        >
                            <el-option
                                v-for="item in ProcessData"
                                :key="item.CPROCESS_ID"
                                :label="item.CPROCESS_NAME"
                                :value="item.CPROCESS_ID">
                            </el-option>
                        </el-select>
                    </el-form-item>

                    <el-form-item label="主物料:" prop="CITEM_NAME" v-if='!bool'>
                        <el-input 
                            disabled
                            placeholder="请输入主物料"
                            v-model="modalForm.CITEM_NAME"
                        ></el-input>
                    </el-form-item>
                    <el-form-item :label="bool ? '物料名称:' : '替代料'" prop="materialName">
                        <el-input 
                            v-model="modalForm.materialName" 
                            placeholder="请选择物料名称"
                            @focus="getMaterial"></el-input>
                    </el-form-item>
                    <el-form-item label="使用位置:" prop="UsePosition" v-if='bool'>
                        <el-input 
                            placeholder="请输入使用位置"
                            v-model="modalForm.UsePosition"
                        ></el-input>
                    </el-form-item>

                 
                    <el-form-item>
                        <el-button type="primary" @click="submitForm('modalForm')">提交</el-button>
                        <el-button @click="resetForm('modalForm')">取消</el-button>
                    </el-form-item>
              </el-form>
         </vxe-modal>

         <!-- 产品弹窗 -->
         <itemModal
            :showItemModal="showItemModal"
            @showItemModal="showItemModal = false"
            @postItemData="getItemData"
            ref="itemData"
        ></itemModal>


        <materialsModal
            :showMaterialsModal="showMaterialsModal"
            :modalForm='rowObj'
            @showMaterialsModal="showMaterialsModal = false"
            ref="MaterialData">
        </materialsModal>


        <excelImport
          v-if="showExcelModal"
          :showExcelModal="showExcelModal" 
          @showExcelModal="showExcelModal = false"
        ></excelImport>
         
    </div>
  </template> 
  <script>
import {
    GetItemDatas,
    GetItemBom,
    DeleteItemBom,
    GetItemBomReplace,
    DeleteItemBomReplace,
    GetAllProcessDatas,
    AddItemBom,
    AddItemBomReplace
 } from './Api';
import moment from "moment";
import itemModal from './itemModal'
import materialsModal from './materialsModal.vue';
import excelImport from './excelImport.vue'
export default {
    name: "ProductBOM",
    components:{
        itemModal,
        materialsModal,
        excelImport
    },
    data() {
      return {
        moment,
        keywords:'',  //关键字
        loading:false,
        tableData: [], //列表
        pageParams: {
            currentPage: 1,
            pageSize: 10,
            totalResult: 10,
        }, 
        bool:true,
        showModal:false, //弹窗
        tableData1:[], //替代料
        loading1:false,
        tableData2:[], //物料清单
        loading2:false,
        showModal:false, //物料弹窗
        modalForm:{
            materialName:'', //物料名称
            UsePosition:'', //使用位置
            CPROCESS_NAME:'', //工序
            CCHILD_ID:'' , //物料ID
            CREPLACE_ITEM_ID:'',
        },
     
        rules:{
            materialName: [
                { required: true, message: '请选择物料名称'},
            ],
            CPROCESS_NAME: [
                { required: true, message: '请选择工序', }
            ],
        }, //校验规则
        ProcessData:[], //使用工序下拉框
        showItemModal:false, //物料弹窗
        showMaterialsModal:false, //替代料弹窗
        rowValue:'',
        rowObj:{},
        rowValue1:{},
        showExcelModal:false, //导入弹窗
      };
    },
    computed:{
    
    },
    created() {
        this.GetItemDatas() //产品信息列表
    },
    mounted() {
       
    },
    methods: {
        // 导入按钮
        importExcel(){
            this.showExcelModal = true
        },

        // 移除替代料
        removeBtn(row){
            console.log(row);
            DeleteItemBomReplace({replaceId:row.CREPLACE_ID}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.GetItemBomReplace( this.rowValue1 )
                    this.$message.success(res.data.Content)
                }else{
                    this.$message.error(res.data.Content)
                }
            })
        },

        // 新增替代料按钮
        AddItemBomReplace(row){
          this.bool = false
          
        //   row.CITEM_VERSION = this.rowValue.CITEM_VERSION
        //   row.CITEM_NO =  this.rowValue.CITEM_NO
        //   row.CITEM_NAME =  this.rowValue.CITEM_NAME
          this.modalForm = Object.assign({},row)
          this.$set(this.modalForm,'CITEM_VERSION',this.rowValue.CITEM_VERSION)
          this.$set(this.modalForm,'CITEM_NO',this.rowValue.CITEM_NO)
        //   this.$set(this.modalForm,'CITEM_NAME',this.rowValue.CITEM_NAME)
          this.showModal = true
        },
        // 获取子组件传递过来的信息
        getItemData(data){
            this.$set(this.modalForm, 'materialName', data.CITEM_NAME) 
            if(this.bool){
                this.$set(this.modalForm, 'CCHILD_ID', data.CCHILD_ID)  
            }else{
                this.$set(this.modalForm, 'CREPLACE_ITEM_ID', data.CCHILD_ID)            
            }
        },

        getMaterial(){
            this.showItemModal = true
            this.$refs.itemData.GetMaterialDatas()
        },

        // 新增物料条码
        AddItemBom(row){  
            this.bool = true       
            let data = Object.assign({},row)
            this.modalForm = Object.assign({},data)
            this.showModal = true
        },

        // 工序下拉框
        GetAllProcessDatas(val){
            GetAllProcessDatas({condition:val}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.ProcessData = res.data.Datas
                }
            })
        },
        // 新增编辑弹窗提交按钮
        submitForm(formName){
            this.$refs[formName].validate((valid) => {
              if (valid) {
                if(this.bool){
                    let data = {
                    "CITEM_ID":this.modalForm.CITEM_ID, /*产品ID*/
                    "CPORCESS_ID": this.modalForm.CPROCESS_NAME, /*工序ID：下拉框、必填*/
                    "CCHILD_ID": this.modalForm.CCHILD_ID, /*物料ID：弹窗、必填*/
                    "CPOSITION": this.modalForm.UsePosition /*非必填*/
                    }
                    AddItemBom(data).then(res=>{
                        if(res.code == 200 && res.data.Success){
                            this.$message.success(res.data.Content)
                            this.showModal = false
                            this.GetItemBom(this.modalForm) 
                        }else {
                            this.$message.error(res.data.Content)
                        }
                    })
                }else {
                    let data = {
                        "CITEM_BOM_ID": this.modalForm.CID, /*物料ID*/
	                    "CREPLACE_ITEM_ID":this.modalForm.CREPLACE_ITEM_ID, /*替代料ID：弹窗、必填*/
                    }
                    AddItemBomReplace(data).then(res=>{
                       if(res.code == 200 && res.data.Success){
                        this.$message.success(res.data.Content)
                        this.GetItemBomReplace(this.modalForm)
                        this.showModal = false
                       }else {
                        this.$message.error(res.data.Content)
                       }
                    })
                }
             
              } else {
                return false;
              }
            });
        },

        // 取消物料弹窗
        resetForm(formName){
            this.$refs[formName].resetFields();
            this.showModal = false
        },

        // 关闭物料弹窗
        close(formName){
            this.$refs[formName].resetFields();
            this.showModal = false
        },

        // 获取替代料
        GetItemBomReplace(row){
            this.rowValue1 = row
            GetItemBomReplace({childId:row.CID}).then(res=>{
                if(res.code == 200 &&res.data.Success){
                    this.tableData1 = res.data.Datas
                }
            })
        },

        // 获取物料清单
        GetItemBom(row){
            this.rowValue = row
            this.loading2 = true
            this.tableData1 = []
            this.tableData2 = []
            GetItemBom({itemId:row.CITEM_ID}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.loading2 = false
                    this.tableData2 = res.data.Datas
                }else{
                    this.$message.error(res.data.Content)
                }
            })
        },
     
     

        // 移除按钮
        DeleteItemBom(row){
            DeleteItemBom({childId:row.CID}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.$message.success(res.data.Content)
                    this.GetItemBom(this.rowValue)
                }else{
                    this.$message.error(res.data.Content)
                }
            })
        },


 
     
     
        // 双击显示物料清单
        handleTableRow({row,column}){
           this.GetItemBom(row)  
        },



         //分页
         pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize; 
            this.GetItemDatas()    
         },

      

        // 查询按钮
        queryButton(){
           this.tableData2 = []
            this.tableData1 = []
            this.GetItemDatas() //产品类型列表
        },


    
        //  导出
        exportAllDataEvent(){
            if (this.tableData.length == 0) {
                this.$message.error('当前没有可导出的数据')
                return
            }
            let params = {
                condition:this.keywords,
                pageIndex:1,
                pageSize:this.pageParams.totalResult
            }
            GetItemDatas(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.$refs.xTable1.exportData({
                        filename: '产品信息',
                        type: 'xlsx',
                        isHeader: true,
                        isFooter: true,
                        data:this.tableData
                    }) 
                } else {
                   this.$message.error(res.data.Content)
                }
            })
          
        },
     
        // 获取列表数据
        GetItemDatas(){
            this.loading = true
            let params = {
                condition:this.keywords,
                pageIndex:this.pageParams.currentPage,
                pageSize:this.pageParams.pageSize
            }
            GetItemDatas(params).then(res=>{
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
      
        reset(){
            this.keywords = ''
            this.tableData2 = []
            this.tableData1 = []
            this.GetItemDatas() //产品类型列表

        },

    },
  };
  </script>
  <style lang="scss">
  .ProductBOM {
      padding: 5px 10px 0px 10px;
      background: #fff;
      margin: 10px;
      height: calc(100vh - 133px);
      .el-form-item__error {
            color: #F56C6C;
            font-size: 12px;
            line-height: 1;
            padding-top: 4px;
            position: absolute;
            top: 82%;
            left: 0;
        }
      .vxe-table--body-wrapper {
        height: calc(100vh - 325px);
      }
      .boxCard {
        height: calc(100vh - 168px);
        .topTable{
            .vxe-table--body-wrapper {
                height: calc(100vh - 618px);
            }
        }
        .bottomTable{
            .vxe-table--body-wrapper {
                height: calc(100vh - 700px);
            }
        }
       
      }
    
  }

  </style>
  