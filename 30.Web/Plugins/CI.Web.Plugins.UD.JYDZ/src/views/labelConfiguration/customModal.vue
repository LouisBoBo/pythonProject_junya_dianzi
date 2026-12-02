<template lang="">   
    <div class="excelImport">
      <vxe-modal v-if="showcustomModal" v-model="showcustomModal" width="800"  @close="close('form')" :top="100">
            <template #title>
                <span>选择客户</span>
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
                            <vxe-column type="checkbox" width="60"></vxe-column>
                            <vxe-column field="CUSTOMER_NO" title="客户编码" ></vxe-column>
                            <vxe-column field="CUSTOMER_NAME" title="客户名称" ></vxe-column>
                        </vxe-table>
                   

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
    GetAllCustomerDatas
 } from './Api'
export default {
  name: "excelImport",
  data() {
    return {
      editLoading:false,
      isDisabled:false,
      tableValue:[],
      tableData:[],
      keywords:'', //关键字查询
    };
  },
  props:{
    showcustomModal:{
        type:Boolean,
        default:false
    }
  },
  mounted() {
  },
 
  methods: {
      //  物料条码
      GetAllCustomerDatas(){
        let params = {
            condition:this.keywords,
        }
        GetAllCustomerDatas(params).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.tableData = res.data.Datas
            }
        })
      },

       // 查询按钮
       queryButton(){


            this.GetAllCustomerDatas()    
       },

       submitForm(){
        let currentTable = this.$refs.xTable.getCheckboxRecords()
        if(currentTable.length==0){
            this.$message.error('至少选择一个')
            return
        }
         this.$emit("postcustomData", currentTable)

       },
       cancel(){
        this.$emit('showcustomModal',false)
       },

        //  重置按钮
        reset(){
            this.keywords = ''
            this.GetAllCustomerDatas()
        },
       //分页
       pageChange(val) {
            this.loading = true;
            this.GetAllCustomerDatas()    
         },
  

        // 关闭弹窗
        close(){
           this.$emit('showcustomModal',false)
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
