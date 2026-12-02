<template lang="">   
    <div class="excelImport">
      <vxe-modal v-if="showItemModal" v-model="showItemModal" width="800"  @close="close('form')" >
            <template #title>
                <span>产品</span>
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
                             @checkbox-change="selectChangeEvent"
                            :row-config="{isHover: true, isCurrent:true}"
                            :column-config="{ resizable: true }"
                          >      

                          <vxe-column type="checkbox" width="60"></vxe-column>
                            <vxe-column  field="CITEM_NO" title="产品编码" ></vxe-column>
                            <vxe-column  field="CITEM_NAME" title="产品名称" ></vxe-column>
                            <vxe-column  field="CITEM_VERSION" title="版本" ></vxe-column>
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
    GetItemDatas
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
    showItemModal:{
        type:Boolean,
        default:false
    }
  },



  mounted() {

  },
 
  methods: {
    selectChangeEvent(){

    },
      //  产品数据
      GetItemDatas(){
        let params = {
            condition:this.keywords,
            pageIndex:this.pageParams.currentPage,
            pageSize:this.pageParams.pageSize
        }
        GetItemDatas(params).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.tableData = res.data.Datas
                this.pageParams.totalResult = res.data.TotalRows
            }
        })
      },

       // 查询按钮
       queryButton(){
            this.pageParams.currentPage = 1
            this.GetItemDatas()    
       },

       submitForm(){
       //  let currentTable = this.$refs.xTable.getCurrentRecord()
         let selectRecords = this.$refs.xTable.getCheckboxRecords()
         console.log(selectRecords);
        if(selectRecords.length==0){
            this.$message.error('至少选择一个')
            return
        }

         this.$emit("postItemData", selectRecords)

       },
       cancel(){
        this.$emit('showItemModal',false)
       },

        //  重置按钮
        reset(){
            this.keywords = ''
            this.pageParams.currentPage = 1
            this.GetItemDatas()
        },
       //分页
       pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize; 
            this.GetItemDatas()    
         },
  

        // 关闭弹窗
        close(){
           this.$emit('showItemModal',false)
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
  }
  .el-input-group__append{
    background-color:#409EFF
  }
}
</style>
