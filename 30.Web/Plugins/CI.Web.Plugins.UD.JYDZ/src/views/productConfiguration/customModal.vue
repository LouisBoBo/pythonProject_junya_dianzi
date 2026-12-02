<template lang="">   
    <div class="excelImport">
      <vxe-modal v-if="showcustomModal" v-model="showcustomModal" width="800"  @close="close('form')" :top="100">
            <template #title>
                <span>选择编码规则</span>
            </template>
            <template #default>
                <vxe-toolbar class="toolbarCla" ref="xToolbar">
                  <template #buttons>
                    <span>规则类型：</span>
                  <el-select :popper-append-to-body="false" size="small" v-model="ruleType" filterable remote
                    >
                    <el-option v-for=" item  in  classOptions " :key="item.CID" :value="item.CID"
                      :label="item.CDIC_NAME"></el-option>
                  </el-select>
                </template>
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
                            <vxe-column field="CRULE_NO" title="规则编码" ></vxe-column>
                            <vxe-column field="CRULE_NAME" title="规则名称" ></vxe-column>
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
    GetAllCustomerDatas,
    GetRuleType
 } from './Api'
export default {
  name: "excelImport",
  data() {
    return {
      editLoading:false,
      isDisabled:false,
      tableValue:[],
      classOptions:[],
      tableData:[],
      ruleType:'',
      pageParams: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 10,
        },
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
    this.GetRuleType()
  },
 
  methods: {
    GetRuleType(){
      GetRuleType().then(res=>{
        if(res.code == 200 && res.data.Success){
            this.classOptions = res.data.Datas
        }else{
          this.$message.error(res.message.msg)
        }
      })
    },
      //  物料条码
      GetAllCustomerDatas(){
        let params = {
            condition:this.keywords,
            pageIndex:this.pageParams.currentPage,
            pageSize:this.pageParams.pageSize
        }
        GetAllCustomerDatas(params).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.tableData = res.data.Datas
                this.pageParams.totalResult = res.data.TotalRows
            }
        })
      },

       // 查询按钮
       queryButton(){


            this.GetAllCustomerDatas()    
       },
//分页
       pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize; 
            this.GetAllCustomerDatas()    
         },
       submitForm(){
        let currentTable = this.$refs.xTable.getCheckboxRecords().map(item=>{
            return {
              "ruleType": this.ruleType,
              ...item,
            }
        })

        if(currentTable.length==0){
            this.$message.error('至少选择一个')
            return
        }
        if(!this.ruleType){
            this.$message.error('请选择规则类型')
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
