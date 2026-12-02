<template>
  <div class="qmTemplateLink">
    <!-- 中间表单  -->
    <div
      class="intermediateForm"
      style="display: flex; justify-content: space-between; width: 100%">
      <div style="width: 49.5%">
        <!-- 表头 -->
        <!-- <vxe-toolbar class="toolbarCla" ref="xToolbar">
          <template #tools>
           
            <el-input
              style="width: 180px; margin: 0 10px"
              size="mini"
              v-model="keyword"
              @keyup.enter.native="screenBtn"
              placeholder="关键字查询"
            />
            <el-button
              type="primary"
              size="mini"
              icon="el-icon-search"
              @click="screenBtn"
              >查询</el-button
            >
          </template>
        </vxe-toolbar> -->
        <el-tabs type="border-card" >
          <el-tab-pane label="车间列表">
            <vxe-table
               ref="tableData"
               border
              :data="tableData" 
              align="center" 
              resizable
              :row-config="{isHover: true, isCurrent:true}">
              <!-- <vxe-column sortable field="CTEMPLATE_CODE" title="模板编码"></vxe-column> -->
              <vxe-column sortable type="seq" title="序号" width="70"></vxe-column>

              <vxe-column sortable field="CWC_NO" title="车间编号"></vxe-column>
              <vxe-column sortable field="CWC_NAME" title="车间名称"></vxe-column>
              <vxe-column sortable title="操作">
                <template #default="{ row }">
                  
                  <el-button type='text'   title="关联部门" @click="relationBtn(row)"
                    >
                    关联部门
                  </el-button>
                 
                </template>
              </vxe-column>
            </vxe-table>

          </el-tab-pane>
        </el-tabs>
      </div>
      <div style="width: 49.5%">
        <!-- 表头 -->
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
          <template #tools>
            <el-button
              type="primary"
              size="mini"
              icon="el-icon-plus"
              @click="addBtn"
              >新增</el-button
            >
          </template>
        </vxe-toolbar>
        <el-tabs type="border-card" class="righttree">
          <el-tab-pane label="车间关联部门">
            <vxe-table :data="tableData1" align="center"   resizable
    :row-config="{isHover: true, isCurrent:true}">
              <vxe-column sortable type="seq" title="序号"></vxe-column>
              <vxe-column sortable field="CORG_NO" title="部门编号"></vxe-column>
              <vxe-column sortable field="CORG_NAME" title="部门名称"></vxe-column>
              <vxe-column sortable title="操作">
                  <template #default="{ row }">
                    <el-button type="text" style="color: red" @click="delBtn(row)">移除</el-button>
                  </template>
                </vxe-column>
            </vxe-table>
            <!-- 分页 -->
            <!-- <vxe-pager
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
            </vxe-pager> -->
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>

    <!-- 弹窗 -->
    <vxe-modal v-model="showModal" v-if="showModal" width="700" height="600" title="车间绑定部门">
      <template #default>
      <div style="display:flex;margin-bottom:5px;">
        <span style="display:block;width:13%;margin-top:3px;">车间名称：</span> 
          <el-input
            v-model="CTEMPLATE_NAME.CWC_NAME"
            readonly
            size="mini">
        </el-input>
     </div>
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
          <template #tools>
            <el-input
              class="changeBackgroundColor"
              style="width: 180px; margin: 0 10px"
              size="mini"
              v-model="name"
              placeholder="请输入关键词搜索"
            />
            <el-button
              type="primary"
              size="small"
              icon="el-icon-search"
              @click="onSubmit"
              >筛选</el-button
            >
          </template>
        </vxe-toolbar>  
        <!-- CPARENT_WC_ID  5823363772514309-->
          <!-- :row-id="CPROCESS_ID" -->
        <vxe-table
          ref="table1"
          show-overflow

          auto-resize
          height="400"
          :row-config="{isHover: true, isCurrent:true, keyFiled: 'CPROCESS_ID'}"
          :radio-config="{labelField: 'CWC_NO', highlight: true}"
          @checkbox-change="getCheckboxIndeterminateRecords"  
          :data="tableData2">
          <vxe-column sortable type="checkbox" title="选择" >
          </vxe-column>
          <vxe-column sortable field="CORG_NO" title="编号"></vxe-column>
          <vxe-column sortable field="CORG_NAME" title="名称"></vxe-column>
        </vxe-table>
          <div style="text-align:right;margin-top:10px">
              <el-button  @click="cancel" style="text-align:right">取消</el-button> 
              <el-button  type="primary" @click="submitForm" text-align="right">提交</el-button>     
          </div>     
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import {
  GetItemById,
  getAll,
  DelItemById,
  GetProcessList,
  Save,
} from "./Api";

export default {
  name: "WorkshopLink",
  components: {
  },
  data() {
    return {
      dialogVisible: false,
      name: "",
      showModal: false, //弹框显示与隐藏
      loading: false, //表格加载中
      keyword: "", // 关键字搜索
      loading: false, //加载状态
      tableData: [], //车间列表
      tableData1: [], //关联部门
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
        
      }, //分页
      templateId: "",
      tableData2:[], //弹框数据
      input:'', //弹窗输入框
      checkboxValue:[] , //弹框选中值
      CTEMPLATE_NAME:{}, //关联部门
      aaa:{},
      
    };
  },

  created() {
    this.getAll();
    this.getAddList()
  },
  mounted() {},
  methods: {
    getCheckboxIndeterminateRecords(isFull){   
               const records = this.$refs.table1.getCheckboxRecords()
              // console.log(records);

               this.checkboxValue=records//记得for循环取ID
            //    var arr=[]
            //    this.checkboxValue.forEach(ele => {
            //    arr.push(item.ID)
            //  });类似这样
              console.info(`勾选${records.length}个树形节点`, records)  
    },
    // 取消
    cancel(){
      this.showModal = false
    },
    getAddList() {
      this.loading = true
      GetProcessList({condition:this.name}).then(res=>{
        if (res.code == 200 && res.data.Success) {
        this.tableData2 = res.data.Datas
        console.log(this.tableData2);
        }else {
          this.$message.error(res.data.Content)
        }
      }).catch(err=>{
          console.log(err);
      })
    },
    onSubmit(){
      this.getAddList()
    },
    // 弹窗提交
    submitForm(){
      const records = this.$refs.table1.getCheckboxRecords()
      console.log(records);
      console.log(this.CTEMPLATE_NAME.CWC_ID);
      let arr =  records.map(item => ({ CWC_ID: this.CTEMPLATE_NAME.CWC_ID,CORG_ID:item.CID,CORG_NAME:item.CORG_NAME}))
      // let arr =  records.map(item => ({CTEMPLATE_ID: this.templateId, CPROCESS_ID: item.CPROCESS_ID}))
      Save(arr).then(res=>{
        // console.log(res);
        if(res.code == 200 && res.data.Success){
          this.$message.success(res.data.Content)
          // this.relationBtn({CTEMPLATE_ID:this.templateId})
          GetItemById({ CWC_ID: this.CTEMPLATE_NAME.CWC_ID }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
          console.log(this.tableData1)
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
     
      });
        } else {
          this.$message.error(res.data.Content)
        }      
      })
      this.showModal = false
    },
    // 移除单个
      delBtn(row){  
        Object.assign( this.aaa,row)
        console.log( this.aaa);
        this.$confirm('是否删除该条数据, 是否继续?', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        }).then(() => {
          let params = {
             CWC_ID: this.CTEMPLATE_NAME.CWC_ID,
             CORG_ID:row.CORG_ID,
        };
        DelItemById(params).then((res) => {
          // console.log(res);
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content);
            this.relationBtn({CTEMPLATE_ID:this.templateId})
            GetItemById({ CWC_ID: this.CTEMPLATE_NAME.CWC_ID }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
          console.log(this.tableData1)
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
     
      });
          } else {
            this.$message.error(res.data.Content);
          }  
        });
        
        }).catch(() => {
          this.$message({
            type: 'info',
            message: '已取消删除'
          });          
        });

      },
    // 全部移除
    removeAllBtn() {   
      if(this.tableData1.length == 0){
        this.$message.error('当前没有可删除的数据！')
      } else {
        this.dialogVisible = true  
      }
     
    },
    reset(){
      this.keyword = ''
      this.screenBtn()
    },
    // 关联设备
    relationBtn(row) {
      Object.assign( this.CTEMPLATE_NAME,row)
      console.log( this.CTEMPLATE_NAME);
      // console.log(this.CTEMPLATE_NAME.CWC_ID);
      // this.CTEMPLATE_NAME = row.CTEMPLATE_NAME
      let index = this.tableData.findIndex(item => item.CTEMPLATE_ID === row.CTEMPLATE_ID)
      console.log(index)
      this.$refs.tableData.setCurrentRow(this.tableData[index])
      this.templateId = row.CTEMPLATE_ID;
      GetItemById({ CWC_ID: row.CWC_ID }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
          console.log(this.tableData1)
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
     
      });
    },
    // 获取模板关联列表数据 
    getAll() {
      let params = {
        condition: this.keyword,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      getAll(params)
        .then((res) => {
          if (res.code === 200 && res.data.Success) {
            this.tableData = res.data.Datas;
            console.log(this.tableData);
            this.pageParams.totalResult = res.data.TotalRows;
          } else {
            this.$message(res.message.msg);
          }
        })
        .catch((err) => {
          console.log(err);
        });
    },   
    // 筛选按钮
    screenBtn() {
      let params = {
        condition: this.keyword,
        pageIndex: 1,
        pageSize: this.pageParams.pageSize,
      };
      getAll(params)
        .then((res) => {
          if (res.code === 200 && res.data.Success) {
            this.tableData = res.data.Datas;
            console.log(this.tableData);
            this.pageParams.totalResult = res.data.TotalRows;
          } else {
            this.$message(res.message.msg);
          }
        })
        .catch((err) => {
          console.log(err);
        });
    },
    //分页
    pageChange(val) {
      console.log(val);
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.getAll();
    },
    // 新增
    addBtn() {
      if(this.templateId == ''){
      this.$message.error('请先选择关联设备')
      } else {
        this.showModal= true
      }  
      this.name = ''
      this.getAddList()   
    },
  },
};
</script>
<style lang="scss">
.qmTemplateLink {
 
  .tree_left {
  
    width: 400px;
    overflow-y: auto;
    margin-bottom: 10px;
  }

  .tree_right {
   
    width: 300px;
    overflow-y: auto;
  }

  padding: 5px 10px 0px 10px;
  background: #fff;
 
  height: calc(100vh - 127px);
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
