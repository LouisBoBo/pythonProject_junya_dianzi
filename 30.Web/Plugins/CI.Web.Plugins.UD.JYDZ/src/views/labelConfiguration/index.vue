<template lang="">

<vxe-modal v-if="showTemplate" v-model="showTemplate"  resize fullscreen  @close="close('form')" >
            <template #title>
                <span>标签配置</span>
            </template>
            <template #default>

              <div class="labelConfiguration">
      <!-- 中间表单  -->
      <div
        class="intermediateForm"
        style="display: flex; justify-content: space-between; width: 100%">
          <div style="width: 100%">
            <!-- 表头 -->
              <vxe-toolbar class="toolbarCla" ref="xToolbar">
                  <template #tools>
                    <el-input
                          style="width: 180px; margin: 0 10px"
                          size="mini"
                          v-model="rightKeyWords"
                          @keyup.enter.native="seachBtn"
                          placeholder="请输入关键字搜索"
                      />
                      <el-button
                          type="primary"
                          size="mini"
                          icon="el-icon-search"
                          @click="seachBtn"
                        >筛选</el-button>
                      <el-button
                        type="primary"
                        size="mini"
                        icon="el-icon-plus"
                        @click="addBtn"
                        >新增</el-button>
                  </template>
              </vxe-toolbar>
              <el-tabs type="border-card" class="righttree"   @tab-click="handleClick">
                <el-tab-pane label="客户">
                  <vxe-table 
                    :data="tableData1" 
                    align="center"   
                    resizable

                    :row-config="{isHover: true, isCurrent:true}">
                    <vxe-column field="CUSTOMER_NO" title="客户编码"></vxe-column>
                    <vxe-column field="CUSTOMER_NAME" title="客户名称"></vxe-column>
                    <vxe-column>
                      <template #header>
                        <el-button type="text" style="color: red" @click="removeAllCustom">全部移除</el-button>
                      </template>
                      <template #default="{ row }">
                        <el-button type="text" style="color: red" @click="delCustom(row)">移除</el-button>
                      </template>
                    </vxe-column>
                  </vxe-table>
                </el-tab-pane>

                <el-tab-pane label="产品">
                  <vxe-table 
                    :data="tableData2" 
                    align="center"   
                    resizable
                    :row-config="{isHover: true, isCurrent:true}">
                    <vxe-column field="CITEM_NO" title="产品编码"></vxe-column>
                    <vxe-column field="CITEM_NAME" title="产品名称"></vxe-column>
                    <vxe-column field="CITEM_VERSION" title="版本"></vxe-column>
                    <vxe-column>
                      <template #header>
                        <el-button type="text" style="color: red" @click="removeItem">全部移除</el-button>
                      </template>
                      <template #default="{ row }">
                        <el-button type="text" style="color: red" @click="delItem(row)">移除</el-button>
                      </template>
                    </vxe-column>
                  </vxe-table>
                </el-tab-pane>

              </el-tabs>
          </div>
      </div>

  

      <!-- 提示 -->
      <el-dialog title="提示" :visible.sync="dialogVisible" width="30%">
          <span class="dialogContent">
            <i class="el-icon-error" style="color: #F56C6C;width: 28px;height: 28px;font-size: 28px;"></i>&nbsp;
            <span>你确定移除当前全部数据？</span> 
          </span>
          <span slot="footer" class="dialog-footer">
            <el-button size="small" @click="dialogVisible = false">取 消</el-button>
            <el-button size="small" type="primary" @click="delOk">确 定</el-button>
          </span>
      </el-dialog>

         <!-- 产品弹窗 -->
         <itemModal
          :showItemModal="showItemModal"
          @showItemModal="showItemModal = false"
          @postItemData="getItemData"
          ref="itemData"
        ></itemModal>
   

        <!-- 客户弹窗 -->
        <customModal
              :showcustomModal="showcustomModal"
              @showcustomModal="showcustomModal = false"
              @postcustomData="getcustomData"
              ref="customData"
          ></customModal>
  </div>

            </template>
    </vxe-modal>

 
</template>

<script>
    import {
      GetTemplateCustomer,
      GetAllTemplateDatas,
      GetTemplateItem,
      DelItemById,
      AddCustomer,
      AddItem,
      DeleteCustomer,
      DeleteItem
    } from "./Api";
   import itemModal from './itemModal.vue'
   import customModal from './customModal.vue'

    
    export default {
      name: "labelConfiguration",
      components: {
        itemModal,
        customModal
      },
      data() {
        return {
          isDisabled:false,
          dialogVisible: false,
          rightKeyWords:'', // 右边关键字查询
          showModal: false, //弹框显示与隐藏
          loading: false, //表格加载中
          keyword: "", // 关键字搜索
          loading: false, //加载状态
          tableData: [], //模板列表
          tableData1: [], //客户
          templateId: "",
          tableData2:[], //产品
          input:'', //弹窗输入框
          checkboxValue:[] , //弹框选中值
          tempObj:{}, //配置
          labelValue:'客户',
          showItemModal:false,
          showcustomModal:false,
          showTemplate:false
        };
      },
      computed: {
        
      },
      created() {
        //  this.GetAllTemplateDatas();
      },
      mounted() {},
      methods: {
        open(row){
          this.showTemplate=true
          this.relationBtn(row)
        },
        // 移除全部产品
        removeItem(){
          this.$confirm('确定是否全部移除产品, 是否继续?', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
              let data =this.tableData2.map(item=>{
                return {
                  "CPACKAGE_RULE_ID": this.templateId,
                  "CID": item.CID,
                  "CITEM_ID": 0,
                  "CCUSTOMER_ID":  item.CCUSTOMER_ID,
                  "CREMARK": "",
                }
              })
              DeleteItem(data).then(res=>{
                if(res.code == 200 && res.data.Success){
                  this.$message.success(res.data.Content)
                  this.GetTemplateItem()
                }else {
                  this.$message.error(res.data.Content)
                }
              })
            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消删除'
                })          
            })    

        },


        delItem(row){
          this.$confirm('确定是否移除该产品, 是否继续?', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
              let data = {
                  "CPACKAGE_RULE_ID": this.templateId,
                  "CID": row.CID,
                  "CITEM_ID":  row.CITEM_ID,
                  "CCUSTOMER_ID": 0,
                  "CREMARK": "",
                }
              DeleteItem([data]).then(res=>{
                if(res.code == 200 && res.data.Success){
                  this.$message.success(res.data.Content)
                  this.GetTemplateItem()
                }else {
                  this.$message.error(res.data.Content)
                }
              })
            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消删除'
                })          
            })    
        },
        // 移除全部客户
        removeAllCustom(){
          this.$confirm('确定是否全部移除客户, 是否继续?', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
              
              let data =this.tableData1.map(item=>{
                return {
                  "CPACKAGE_RULE_ID": this.templateId,
                  "CID": item.CID,
                  "CITEM_ID": 0,
                  "CCUSTOMER_ID":  item.CCUSTOMER_ID,
                  "CREMARK": "",
                }
              })
              DeleteCustomer(data).then(res=>{
                if(res.code == 200 && res.data.Success){
                  this.$message.success(res.data.Content)
                  this.GetTemplateCustomer()
                }else {
                  this.$message.error(res.data.Content)
                }
              })
            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消删除'
                })          
            })    
        },

        // 移除单个客户
        delCustom(row){
          console.log(row,'3333333')
          this.$confirm('确定移除该客户, 是否继续?', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
              let data = {
                "CPACKAGE_RULE_ID": this.templateId,
                "CID": row.CID,
                "CITEM_ID": 0,
                "CCUSTOMER_ID":  row.CCUSTOMER_ID,
                "CREMARK": "",
              }
              DeleteCustomer([data]).then(res=>{
                if(res.code == 200 && res.data.Success){
                  this.$message.success(res.data.Content)
                  this.GetTemplateCustomer()
                }else {
                  this.$message.error(res.data.Content)
                }
              })
            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消删除'
                })          
            })    
        },



        // 产品弹窗提交
        getItemData(data){
          var arr=[]
          data.forEach(element => {
            let arr1 = this.tableData2.filter(item=> item.CITEM_ID == element.CID)
            if(arr1.length==0){
              arr.push({
              "CPACKAGE_RULE_ID": this.templateId,
              "CITEM_ID": element.CID,
              "CCUSTOMER_ID": 0,
              "CREMARK": "",
              "CID": 0,
       
            })
            }
          });
            if(arr.length==0){
              this.$message.error('勾选数据已存在')
              return
            }
            AddItem(arr).then(res=>{
              if(res.code == 200 && res.data.Success){
                 this.$message.success(res.data.Content)
                 this.showItemModal = false
                 this.GetTemplateItem()
              }else {
                this.$message.error(res.data.Content)
              }
            })
        },

        // 客户弹窗提交
        getcustomData(data){
          var arr=[]
          console.log(this.tableData1,data);
          data.forEach(element => {
            let arr1 = this.tableData1.filter(item=> item.CCUSTOMER_ID == element.CUSTOMER_ID)
            console.log(arr1,'arr1')
            if(arr1.length==0){
              arr.push({
              "CPACKAGE_RULE_ID": this.templateId,
              "CITEM_ID": 0,
              "CCUSTOMER_ID":element.CUSTOMER_ID,
              "CREMARK": "",
              "CID": 0,
       
            })
            }
          });
            if(arr.length==0){
              this.$message.error('勾选数据已存在')
              return
            }
            AddItem(arr).then(res=>{
              if(res.code == 200 && res.data.Success){
                  this.$message.success(res.data.Content)
                  this.showcustomModal = false
                  this.GetTemplateCustomer()
              }else {
                  this.$message.error(res.data.Content)
              }
          })

        },

        // 右边查询按钮
        seachBtn(){
          if( this.labelValue == '产品'){
            this.GetTemplateItem()
          }else {
            this.GetTemplateCustomer()
          }
        },
        //  切换tab栏
        handleClick(val){
          if(this.templateId == '') return
          if(val.label == '产品'){
              this.labelValue = '产品'
              this.GetTemplateItem()
          } else {
             this.labelValue = '客户'
             this.GetTemplateCustomer()
          }
        },

        // 获取客户列表
        GetTemplateCustomer(){
          let params = {
              packId:this.templateId,
              condition:this.rightKeyWords,
              pageIndex:1,
              pageSize:10000,
              type:1,
          }
          GetTemplateCustomer(params).then((res) => {
                if (res.code === 200 && res.data.Success) {
                     this.tableData1 = res.data.Datas;
                } else {
                     this.$message(res.message.msg);
                }
          
            });
        },
        
        // 获取产品列表
        GetTemplateItem(){
            let params = {
              packId:this.templateId,
              condition:this.rightKeyWords,
              pageIndex:1,
              pageSize:10000,
              type:0,
            }
            GetTemplateItem(params).then(res=>{
              if(res.code == 200 && res.data.Success){
                this.tableData2 = res.data.Datas
              }
            })
        },

        // 移除单个
        delBtn(row){         
            this.$confirm('确定是否删除该条数据, 是否继续?', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
                let params = {
                  templateId: this.templateId,
                  wcId:row.CWC_ID,
                }
                DelItemById(params).then((res) => {
                    if (res.code == 200 && res.data.Success) {
                        this.$message.success(res.data.Content)
                        this.relationBtn({CTEMPLATE_ID:this.templateId})
                    } else {
                       this.$message.error(res.data.Content)
                    }  
                })
            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消删除'
                })          
            })    
        },
        
     

        // 全部移除
        removeAllBtn() {   
            if(this.tableData1.length==0){
               this.$message.error('当前没有可删除的数据！')
            } else {
               this.dialogVisible = true  
            }
        },

        // 重置
        reset(){
            this.keyword = ''
            this.screenBtn()
        },

        // 删除
        delOk(){
            let params = {
              templateId: this.templateId,
              wcId: 0,
            };
            DelItemById(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.$message.success("删除成功");
                    this.relationBtn({CTEMPLATE_ID:this.templateId})
                } else if(res.data.Datas.length===0) {
                    this.$message.error("没有可删除的数据");
                } else {
                     this.$message.error("删除失败！");
                }
            }); 
            this.dialogVisible = false;
        },

        // 配置
        relationBtn(row) {
            Object.assign(this.tempObj,row)
            // let index  =  this.tableData.findIndex(item => item.CTEMPLATE_ID === row.CTEMPLATE_ID)
            // this.$refs.tableData.setCurrentRow(this.tableData[index])  
            this.templateId = row.CID;
            let params1 = {
              packId:this.templateId,
              condition:this.rightKeyWords,
              pageIndex:1,
              pageSize:10000,
              type:1,
            }
            // 获取客户列表
            GetTemplateCustomer(params1).then((res) => {
                if (res.code === 200 && res.data.Success) {
                     this.tableData1 = res.data.Datas;
                } else {
                     this.$message(res.message.msg);
                }
          
            });
            let params = {
              packId:this.templateId,
              condition:this.rightKeyWords,
              pageIndex:1,
              pageSize:10000,
              type:0,
            }
            // 获取产品
            GetTemplateItem(params).then(res=>{
              if(res.code == 200 && res.data.Success){
                this.tableData2 = res.data.Datas
              }
            })
          },

        // 标签列表
        GetAllTemplateDatas() {
            let params = {
              condition: this.keyword,
            }
          GetAllTemplateDatas(params).then((res) => {
              if (res.code === 200 && res.data.Success) {
                this.tableData = res.data.Datas
              } else {
                this.$message(res.message.msg || res.data.Content)
              }
            })
        },

        //导入
        addMedicine(){
            this.showExcelModal = true
        },
        
        // 筛选按钮
        screenBtn() {
            this.GetAllTemplateDatas()
        },
     
        // 新增
        addBtn() {
            if(this.templateId == ''){
              this.$message.error('请先选择标签')
              return
            } 
          
            if(this.labelValue == '产品'){
              this.showItemModal = true
              this.$refs.itemData.GetItemDatas()
            }else {
              this.showcustomModal = true
              this.$refs.customData.GetAllCustomerDatas()
            }
          },
      },
};
</script>
<style lang="scss">
.labelConfiguration {
 
  padding: 5px 10px 0px 10px;
  background: #fff;
  margin: 10px;
  height: calc(100vh - 119px);
  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .vxe-body--column {
    cursor: move;
    font-size: 12px;
  }

  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }
  .vxe-table--body-wrapper {
    height: calc(100vh - 345px);
  }
  .righttree{
    .vxe-table--body-wrapper {
    height: calc(100vh - 307px);
  }
  }
}

</style>
