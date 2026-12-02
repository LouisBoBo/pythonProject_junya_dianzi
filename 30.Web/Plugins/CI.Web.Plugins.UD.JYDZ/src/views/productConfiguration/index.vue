<template>

  <vxe-modal v-if="showTemplate" v-model="showTemplate" resize fullscreen >
    <template #title>
      <span>产品配置</span>
    </template>
    <template #default>

      <div class="labelConfiguration">
        <!-- 中间表单  -->
        <div class="intermediateForm" style="display: flex; justify-content: space-between; width: 100%">
          <div style="width: 100%">
            <!-- 表头 -->
            <vxe-toolbar class="toolbarCla" ref="xToolbar">
           
              <template #tools>
                <el-input style="width: 180px; margin: 0 10px" size="mini" v-model="rightKeyWords"
                  @keyup.enter.native="seachBtn" placeholder="请输入关键字搜索" />
                <el-button type="primary" size="mini" icon="el-icon-search" @click="seachBtn">筛选</el-button>
                <el-button type="primary" size="mini" icon="el-icon-plus" @click="addBtn">新增</el-button>
              </template>
            </vxe-toolbar>
            <el-tabs type="border-card" class="righttree" @tab-click="handleClick">
              <el-tab-pane label="包装规则">
                <vxe-table :data="tableData1" align="center" resizable :row-config="{ isHover: true, isCurrent: true }">
                  <!-- <vxe-column field="CUSTOMER_NO" title="规则编码"></vxe-column> -->
                  <vxe-column field="CRULE_NAME" title="规则名称"></vxe-column>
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

              <el-tab-pane label="编码规则">
                <vxe-table :data="tableData2" align="center" resizable :row-config="{ isHover: true, isCurrent: true }">
                  <vxe-column field="CRULE_NO" title="规则编码"></vxe-column>
                  <vxe-column field="CRULE_NAME" title="规则名称"></vxe-column>
                  <vxe-column field="CDIC_NAME" title="规则类型"></vxe-column>
                  <!-- <vxe-column field="CITEM_VERSION" title="版本"></vxe-column> -->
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
              <el-tab-pane label="包装模板">
                <vxe-table :data="tableData3" align="center" resizable :row-config="{ isHover: true, isCurrent: true }">
                  <vxe-column field="CTEMPLATE_NO" title="模板编码"></vxe-column>
                  <vxe-column field="CTEMPLATE_NAME" title="模板名称"></vxe-column>
                  <vxe-column>
                    <template #header>
                      <el-button type="text" style="color: red" @click="removeAllTemplate">全部移除</el-button>
                    </template>
                    <template #default="{ row }">
                      <el-button type="text" style="color: red" @click="delTemplate(row)">移除</el-button>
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

        <!-- 包装弹窗 -->
        <itemModal :showItemModal="showItemModal"  @showItemModal="showItemModal = false" @postItemData="getItemData"
          ref="itemData"></itemModal>


        <!-- 客户弹窗 -->
        <customModal :showcustomModal="showcustomModal"  @showcustomModal="showcustomModal = false"
          @postcustomData="getcustomData" ref="customData"></customModal>


        <!-- 模板弹窗 -->
        <templateItem  :showtemplateModal="showtemplateModal"  @showtemplateModal="showtemplateModal = false"
          @posttemplateData="gettemplateData" ref="templateData"></templateItem>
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
  DeleteItem,
  GetTemplateItem1,
  AddTemplateItemList,
  DeleteTemplateItem,
} from "./Api";
import itemModal from './itemModal.vue'
import customModal from './customModal.vue'
import templateItem  from './templateItem.vue'


export default {
  name: "labelConfiguration",
  components: {
    itemModal,
    customModal,
    templateItem,
  },
  data() {
    return {
      isDisabled: false,
      dialogVisible: false,
      rightKeyWords: '', // 右边关键字查询
      showModal: false, //弹框显示与隐藏
      loading: false, //表格加载中
      keyword: "", // 关键字搜索
      loading: false, //加载状态
      tableData: [], //模板列表
      tableData1: [], //客户
      tableData3: [], //客户
      templateId: "",
      tableData2: [], //包装
      input: '', //弹窗输入框
      checkboxValue: [], //弹框选中值
      tempObj: {}, //配置
      labelValue: '包装规则',
      showItemModal: false,
      showcustomModal: false,
      showtemplateModal: false,
      showTemplate: false
    };
  },
  computed: {

  },
  created() {
    //  this.GetAllTemplateDatas();
  },
  mounted() { },
  methods: {
    open(row) {
      const initialData = this.$options.data.call(this);
    
    // 使用 Object.assign 或者展开运算符（...）来替换现有 data 中的属性
    // Object.assign 方法会覆盖现有属性值为初始值
      Object.assign(this.$data, initialData);
      this.showTemplate = true
      this.relationBtn(row)
    },
    // 移除全部包装
    removeItem() {
      this.$confirm('确定是否全部移除包装规则, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        let data = this.tableData2.map(item => {
          return {
              "CID":item.CID,
              "CITEM_ID":  item.CITEM_ID,
              "CITEM_RULE_TYPE": item.CITEM_RULE_TYPE,
              "CRULE_ID": item.CRULE_ID,
              "CITEM_TYPE": item.CITEM_TYPE,
              "CSEQ": item.CSEQ,
              "CQTY": item.CQTY,
              "CREMARK":item.CREMARK,
          }
        })
        DeleteCustomer(data).then(res => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content)
            this.GetTemplateCustomer()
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
    
    delItem(row) {
      this.$confirm('确定是否移除该编码规则, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        let data = {
              "CID":row.CID,
              "CITEM_ID":  row.CITEM_ID,
              "CITEM_RULE_TYPE": row.CITEM_RULE_TYPE,
              "CRULE_ID": row.CRULE_ID,
              "CITEM_TYPE": row.CITEM_TYPE,
              "CSEQ": row.CSEQ,
              "CQTY": row.CQTY,
              "CREMARK":row.CREMARK,
          }
        DeleteCustomer([data]).then(res => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content)
            this.GetTemplateCustomer()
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
    // 移除全部包装规则
    removeAllCustom() {
      this.$confirm('确定是否全部移除包装规则, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {

        let data = this.tableData1.map(item => {
          return {
            "CPACKAGE_RULE_ID": this.CPACKAGE_RULE_ID,
            "CID": item.CID,
            "CITEM_ID": this.templateId,
            "CCUSTOMER_ID": 0,
            "CREMARK": "",
          }
        })
        DeleteItem(data).then(res => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content)
            this.GetTemplateItem()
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

    // 移除单个客户
    delCustom(row) {
      console.log(row, '3333333')
      this.$confirm('确定移除该客户, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        let data = {
          "CPACKAGE_RULE_ID":row.CPACKAGE_RULE_ID ,
          "CID": row.CID,
          "CITEM_ID":this.templateId,
          "CCUSTOMER_ID": 0,
          "CREMARK": "",
        }
        DeleteItem([data]).then(res => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content)
            this.GetTemplateItem()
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
    // 移除全部包装
    removeAllTemplate() {
      this.$confirm('确定是否全部移除包装模板, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        let data = this.tableData3.map(item => {
          return {
            "CTEMPLATE_ID":item.CTEMPLATE_ID,
            "CITEM_ID":  item.CITEM_ID,
            "CCUSTOMER_ID": item.CCUSTOMER_ID,
            "CREMARK": item.CREMARK,
            "CID": item.CID,
          }
        })
        DeleteTemplateItem(data).then(res => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content)
            this.GetTemplateItem1()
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


    delTemplate(row) {
      this.$confirm('确定是否移除该包装模板, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        let data = {
            "CTEMPLATE_ID":row.CTEMPLATE_ID,
            "CITEM_ID":  row.CITEM_ID,
            "CCUSTOMER_ID": row.CCUSTOMER_ID,
            "CREMARK": row.CREMARK,
            "CID": row.CID,
          }
          DeleteTemplateItem([data]).then(res => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content)
            this.GetTemplateItem1()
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



    // 包装规则弹窗提交
    getItemData(data) {
      var arr = []
      data.forEach(element => {
        let arr1 = this.tableData1.filter(item => item.CPACKAGE_RULE_ID == element.CID)
        if (arr1.length == 0) {
          arr.push({
            "CPACKAGE_RULE_ID":element.CID,
            "CITEM_ID":  this.templateId,
            "CCUSTOMER_ID": 0,
            "CREMARK": "",
            "CID": 0,

          })
        }
      });
      if (arr.length == 0) {
        this.$message.error('勾选数据已存在')
        return
      }
      AddItem(arr).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content)
          this.showItemModal = false
          this.GetTemplateItem()
        } else {
          this.$message.error(res.data.Content)
        }
      })
    },
    // 包装规则弹窗提交
    gettemplateData(data) {
      var arr = []
      data.forEach(element => {
        let arr1 = this.tableData3.filter(item => item.CTEMPLATE_ID == element.CID)
        if (arr1.length == 0) {
          arr.push({
            "CTEMPLATE_ID":element.CID,
            "CITEM_ID":  this.templateId,
            "CCUSTOMER_ID": 0,
            "CREMARK": "",
            "CID": 0,
          }
          )
        }
      });
      if (arr.length == 0) {
        this.$message.error('勾选数据已存在')
        return
      }
      AddTemplateItemList(arr).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content)
          this.showtemplateModal = false
          this.GetTemplateItem1()
        } else {
          this.$message.error(res.data.Content)
        }
      })
    },

    // 客户弹窗提交
    getcustomData(data) {
      var arr = []
      data.forEach(element => {
        let arr1 = this.tableData2.filter(item => item.CRULE_ID == element.CID&&item.CITEM_RULE_TYPE==element.ruleType)
        if (arr1.length == 0) {
          arr.push(
          {
              "CID": 0,
              "CITEM_ID":  this.templateId,
              "CITEM_RULE_TYPE": element.ruleType,
              "CRULE_ID": element.CID,
              "CITEM_TYPE": 2,
              "CSEQ": 0,
              "CQTY": 0,
              "CREMARK": "",
          }
          )
        }
      });
      if (arr.length == 0) {
        this.$message.error('勾选数据已存在')
        return
      }
      AddCustomer(arr).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content)
          this.showcustomModal = false
          this.$refs.customData.ruleType=''
          this.GetTemplateCustomer()
        } else {
          this.$message.error(res.data.Content)
        }
      })

    },

    // 右边查询按钮
    seachBtn() {
      if (this.labelValue == '包装规则') {
        this.GetTemplateItem()
      } else if (this.labelValue == '编码规则') {
        this.GetTemplateCustomer()
      }else if (this.labelValue == '包装模板') {
        this.GetTemplateItem1()
      }
    },
    //  切换tab栏
    handleClick(val) {
      if (this.templateId == '') return
      if (val.label == '包装规则') {
        this.labelValue = '包装规则'
        this.GetTemplateItem()
      } else if (val.label == '编码规则'){
        this.labelValue = '编码规则'
        this.GetTemplateCustomer()
      }else if (val.label  == '包装模板') {
        this.labelValue = '包装模板'
        this.GetTemplateItem1()
      }
    },

    // 获取客户列表
    GetTemplateCustomer() {
      let params = {
        itemId: this.templateId,
        condition: this.rightKeyWords,
        pageIndex: 1,
        pageSize: 10000,
        type: 1,
      }
      GetTemplateCustomer(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData2 = res.data.Datas;
        } else {
          this.$message(res.message.msg);
        }

      });
    },

    // 获取包装规则列表
    GetTemplateItem() {
      let params = {
        itemId: this.templateId,
        condition: this.rightKeyWords,
        pageIndex: 1,
        pageSize: 10000,
        type: 0,
      }
      GetTemplateItem(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas
        }
      })
    },
    // 获取包装规则列表
    GetTemplateItem1() {
      let params = {
        itemId: this.templateId,
        condition: this.rightKeyWords,
        pageIndex: 1,
        pageSize: 10000,
        type: 0,
      }
      GetTemplateItem1(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData3 = res.data.Datas
        }
      })
    },

    // 移除单个
    delBtn(row) {
      this.$confirm('确定是否删除该条数据, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        let params = {
          templateId: this.templateId,
          wcId: row.CWC_ID,
        }
        DelItemById(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content)
            this.relationBtn({ CTEMPLATE_ID: this.templateId })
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
      if (this.tableData1.length == 0) {
        this.$message.error('当前没有可删除的数据！')
      } else {
        this.dialogVisible = true
      }
    },

    // 重置
    reset() {
      this.keyword = ''
      this.screenBtn()
    },

    // 删除
    delOk() {
      let params = {
        templateId: this.templateId,
        wcId: 0,
      };
      DelItemById(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("删除成功");
          this.relationBtn({ CTEMPLATE_ID: this.templateId })
        } else if (res.data.Datas.length === 0) {
          this.$message.error("没有可删除的数据");
        } else {
          this.$message.error("删除失败！");
        }
      });
      this.dialogVisible = false;
    },

    // 配置
    relationBtn(row) {
      Object.assign(this.tempObj, row)
      // let index  =  this.tableData.findIndex(item => item.CTEMPLATE_ID === row.CTEMPLATE_ID)
      // this.$refs.tableData.setCurrentRow(this.tableData[index])  
      this.templateId = row.CID;
      let params1 = {
        itemId: this.templateId,
        condition: this.rightKeyWords,
        pageIndex: 1,
        pageSize: 10000,
        type: 0,
      }
      // 获取客户列表
      GetTemplateItem(params1).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message(res.message.msg);
        }

      });
      let params = {
        packId: this.templateId,
        condition: this.rightKeyWords,
        pageIndex: 1,
        pageSize: 10000,
        type: 0,
      }
      // 获取包装
      GetTemplateItem(params).then(res => {
        if (res.code == 200 && res.data.Success) {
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
    addMedicine() {
      this.showExcelModal = true
    },

    // 筛选按钮
    screenBtn() {
      this.GetAllTemplateDatas()
    },

    // 新增
    addBtn() {
      if (this.templateId == '') {
        this.$message.error('请先选择标签')
        return
      }
      console.log(this.labelValue);

      if (this.labelValue == '包装规则') {
        this.showItemModal = true
        this.$refs.itemData.GetItemDatas()
      } else if(this.labelValue == '编码规则') {
        this.showcustomModal = true
        this.$refs.customData.GetAllCustomerDatas()
      }else if(this.labelValue == '包装模板') {
        this.showtemplateModal = true
        this.$refs.templateData.GetAllTemplate()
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

  .vxe-table--render-default .vxe-body--column>.vxe-cell {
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

  .righttree {
    .vxe-table--body-wrapper {
      height: calc(100vh - 307px);
    }
  }
}
</style>
