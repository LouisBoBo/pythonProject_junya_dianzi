<template lang="">   
    <div class="excelImport">
      <vxe-modal v-if="showsupplierModal" v-model="showsupplierModal" width="800"  @close="close('form')" :top="100">
            <template #title>
                <span>供应商选择</span>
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

                        <vxe-column sortable  field="CSUPPLIER_NO" title="供应商编码" ></vxe-column>
                        <vxe-column sortable  field="CSUPPLIER_SHORT" title="供应商简称" ></vxe-column>
                        <vxe-column sortable  field="CSUPPLIER_NAME" title="供应商名称" ></vxe-column>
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
    GetSupplierDatas
 } from './Api'
export default {
  name: "excelImport",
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
    };
  },
  props:{
    showsupplierModal:{
        type:Boolean,
        default:false
    }
  },
  mounted() {
  },
 
  methods: {
      //  物料条码
      GetSupplierDatas(){
        let params = {
            condition:this.keywords,
            pageIndex:this.pageParams.currentPage,
            pageSize:this.pageParams.pageSize
        }
        GetSupplierDatas(params).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.tableData = res.data.Datas
                this.pageParams.totalResult = res.data.TotalRows
            }
        })
      },

       // 查询按钮
       queryButton(){
            this.pageParams.currentPage = 1
            this.GetSupplierDatas()    
       },

       submitForm(){
         let currentTable = this.$refs.xTable.getCurrentRecord()
         this.$emit("postsupplierData", currentTable)

       },
       cancel(){
        this.$emit('showsupplierModal',false)
       },

        //  重置按钮
        reset(){
            this.keywords = ''
            this.pageParams.currentPage = 1
            this.GetSupplierDatas()
        },
       //分页
       pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize; 
            this.GetSupplierDatas()    
         },
  

        // 关闭弹窗
        close(){
           this.$emit('showsupplierModal',false)
        },
 
  
  },
};
</script>
<style lang="scss">
.excelImport {
  .vxe-table--render-default .vxe-body--column>.vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
    font-size: 12px;
  }
  .el-input-group__append{
    background-color:#409EFF
  }
}
</style>
