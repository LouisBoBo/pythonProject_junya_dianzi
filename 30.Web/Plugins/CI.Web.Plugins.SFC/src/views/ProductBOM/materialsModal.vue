<template lang="">   
    <div class="Materials">
        <vxe-modal v-if="showMaterialsModal" v-model="showMaterialsModal" width="800"  @close="close('form')" title="新增替代料">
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
                    <el-input 
                           disabled
                           v-model="modalForm.CPROCESS_NAME" 
                           placeholder="使用工序"
                          ></el-input>
                   </el-form-item>
                   <el-form-item label="主物料:" prop="materialName">
                       <el-input 
                           v-model="modalForm.materialName" 
                           placeholder="请选择主物料"
                           @focus="getMaterial"></el-input>
                   </el-form-item>
                   <el-form-item label="替代料:" prop="UsePosition">
                       <el-input 
                           placeholder="请输入替代料"
                           v-model="modalForm.UsePosition"
                       ></el-input>
                   </el-form-item>
                
                   <el-form-item>
                       <el-button type="primary" @click="submitForm('modalForm')">提交</el-button>
                       <el-button @click="resetForm('modalForm')">取消</el-button>
                   </el-form-item>
             </el-form>

            </vxe-modal>
            <vxe-modal v-if="showItemModal1" v-model="showItemModal1" width="800"  @close="close('form')" >
                    <template #title>
                        <span>替代料</span>
                    </template>
                    <template #default>
                        <vxe-toolbar class="toolbarCla" ref="xToolbar">
                            <template #tools>
                                <div style="display:flex;align-items:center">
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


                                </div>
                            </template>
                    </vxe-toolbar>
                            
                                <vxe-table
                                    border
                                    resizable
                                    show-overflow
                                    ref="xTable"
                                    align="center"
                                    :data="tableData"
                                    :row-config="{isHover: true, isCurrent:true}"
                                    :column-config="{ resizable: true }"
                                >      

                                    <vxe-column  field="CITEM_NO" title="物料编码" ></vxe-column>
                                    <vxe-column  field="CITEM_NAME" title="物料名称" ></vxe-column>
                                    <vxe-column  field="CITEM_SPEC" title="规格型号" ></vxe-column>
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

                        

                            <div style="text-align:right;padding-top: 20px" >

                                <el-button @click="cancel('form')">取消</el-button>

                                <el-button type="primary" @click="submitForm('form')" :disabled="isDisabled">提交</el-button>

                            </div>

                    </template>
            </vxe-modal>
            
    </div>
</template>
<script>
import { 
    GetMaterialDatas
 } from './Api'
export default {
  name: "Materials",
  data() {
    return {
      editLoading:false,
      isDisabled:false,
      tableValue:[],
      tableData:[],
      pageParams: {
          currentPage: 1, 
          pageSize: 10,
          totalResult: 10,
      },
      keywords:'', //关键字查询
      showItemModal1:false,
      rules:{},
    };
  },
  props:{
    showMaterialsModal:{
        type:Boolean,
        default:false
    },
    modalForm:{
        type:Object,
        default: function () {
          return {}; // 或者 []
        }
    },
  },



  mounted() {
  
  },
 
  methods: {

      // 取消物料弹窗
      resetForm(formName){
            this.$refs[formName].resetFields();
            this.$emit('showMaterialsModal',false)
        },

        // 关闭物料弹窗
        close(formName){
            this.$refs[formName].resetFields();
            this.$emit('showMaterialsModal',false)
        },

      //  产品数据
      GetMaterialDatas(){
        let params = {
            condition:this.keywords,
            pageIndex:this.pageParams.currentPage,
            pageSize:this.pageParams.pageSize
        }
        GetMaterialDatas(params).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.tableData = res.data.Datas
                this.pageParams.totalResult = res.data.TotalRows
            }
        })
      },

      getMaterial(){
        this.showItemModal = true
        this.GetMaterialDatas()
      },
       // 查询按钮
       queryButton(){
            this.pageParams.currentPage = 1
            this.GetMaterialDatas()    
       },

       submitForm(){
         let currentTable = this.$refs.xTable.getCurrentRecord()
        //  this.$emit("postItemData", currentTable)
         this.cancel()

       },
       cancel(){
        this.$emit('showItemModal',false)
       },

        //  重置按钮
        reset(){
            this.keywords = ''
            this.pageParams.currentPage = 1
            this.GetMaterialDatas()
        },
       //分页
       pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize; 
            this.GetMaterialDatas()    
         },
  

        // 关闭弹窗
        close(){
           this.$emit('showItemModal',false)
        },
 
  
  },
};
</script>
<style lang="scss">
.Materials {
  .vxe-table--render-default .vxe-body--column>.vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }
  .el-input-group__append{
    background-color:#409EFF
  }
}
</style>
