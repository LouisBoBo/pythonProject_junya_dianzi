<!-- 产品档案 -->
<template>
    <div class="productArchives">
      <div class="containerCla">
        <div class="tree_left">
            <div class="departmentCla">产品类型</div>
            <el-input
                style="width:98%;margin-bottom:5px"
                size="small"
                placeholder="输入关键字进行过滤"
                @input="changetree"
                v-model="filterText"
            >
            </el-input>
            <el-tree class="main-select-el-tree" ref="selectTree" :data="datas" node-key="CID" :highlight-current="true"
                :current-node-key="currentkey" :props="defaultProps" :expand-on-click-node="expandOnClickNode"
                @node-click="nodeClick">
                <span class="custom-tree-node" slot-scope="{ node, data }">
                <i class=""></i> {{ data.CITEM_TYPE_NAME }}</span>
            </el-tree>

        </div>
        <div class="tree_right">
            <vxe-toolbar class="toolbarCla" ref="xToolbar">
                <template #buttons>
                <el-button 
                    class="pinBtnAddCla" 
                    icon="el-icon-plus" type="primary" size="small" 
                    @click="addProject">
                    新增
                </el-button>
                </template>
                <template #tools>
                <span style="color: #333; font-size: 14px">关键词</span>
                <el-input style="width: 180px; margin: 0 10px" size="mini"
                    v-model="name"  placeholder="请输入关键词"
                    @keyup.enter.native="onSubmit"
                />
                <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
            <vxe-button status="info" content="重置" @click="reset" size="mini" icon="el-icon-refresh-right"></vxe-button>
                </template>
            </vxe-toolbar>
            <vxe-table
                ref="xTable"
                border align="center"
                show-overflow
                keep-source
                :loading="loading"
                resizable
              :row-config="{isHover: true, isCurrent:true}"
                :data="tableData"
            >
                <!-- <vxe-column width="60" type="checkbox" title=""/> -->
                <vxe-column width="60" type="seq" title="序号" class="drag-btn"></vxe-column>
                <vxe-column field="CITEM_NO" title="编号" align="left" tree-node></vxe-column>
                <vxe-column field="CITEM_NAME" title="名称" align="left"></vxe-column>
                <vxe-column field="CITEM_VERSION" title="版本" align="left"></vxe-column>
                <vxe-column    field="CITEM_DESC" title="描述" align="left"></vxe-column>
                <vxe-column    field="CITEM_SPEC" title="规格" align="left"></vxe-column>
                <vxe-column field="CSTATE" title="状态">
                    <template #default="{ row }">
                    <el-switch v-model="row.CSTATE" active-value="A" inactive-value="D"/>
                    </template>
                </vxe-column>
                <vxe-column field="address" width="195" fixed="right"  title="操作">
                  <template #default="{ row }">
                    <el-button type="text" @click="peizhi(row)">配置</el-button>
                    <el-button type="text" @click="edit(row)"> 编辑 </el-button>
                </template>
                </vxe-column>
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
        </div>
      </div>
      <vxe-modal v-model="showEdit" width="800" @close="close('form')">
          <template #title>
              <span>{{title}}</span>
          </template>
  
          <template #default>
              <div style="display:flex;">
                  <div style="width: 30%;">
                    <el-input
                      style="width:98%;margin-bottom:5px"
                      size="small"
                      placeholder="输入关键字进行过滤"
                      @input="changetree"
                      v-model="filterText"
                    >
                    </el-input>
          
                    <el-tree
                      style="height: 300px;overflow: auto;"
                      class="main-select-el-tree1"
                      ref="selecteltree1"
                      :data="datas"
                      node-key="CID"
                      :highlight-current="true"
                      :props="defaultProps"
                      @node-click="handleNodeClick"
                      :current-node-key="value"
                      :expand-on-click-node="expandOnClickNode"
                      :filter-node-method="filterNode"
                    
                    >
                      <span class="custom-tree-node" slot-scope="{ node, data }">
                        <i class=""></i> {{ data.CITEM_TYPE_NAME }}</span>
                    </el-tree>
                  </div>
                  <div style="width: 70%;">
                    <el-form
                        size="small"
                        class="el_form"
                        :rules="rules"
                        ref="form"
                        :model="form"
                        label-width="90px"
                    >
                      <div style="display:flex;flex-flow: wrap;align-content: center;justify-content: space-between;">
                        <el-form-item style="width: 50%" label="编号">
                            <el-input
                            v-model="form.CITEM_NO"
                            placeholder="请输入编号"
                            ></el-input>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="名称">
                            <el-input
                            v-model="form.CITEM_NAME"
                            placeholder="请输入名称"
                            ></el-input>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="版本">
                            <el-input
                            v-model="form.CITEM_VERSION"
                            placeholder="请输入版本"
                            ></el-input>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="描述">
                            <el-input
                            v-model="form.CITEM_DESC"
                            placeholder="请输入描述"
                            ></el-input>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="规格">
                            <el-input
                            v-model="form.CITEM_SPEC"
                            placeholder="请输入规格"
                            ></el-input>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="条码">
                            <el-input
                            v-model="form.CITEM_BARCODE"
                            placeholder="请输入条码"
                            ></el-input>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="分类">
                          <el-input
                            :disabled="true"
                            v-model="PARENT"
                            placeholder="根目录"
                          ><el-button slot="append" @click="clear">X</el-button></el-input>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="批次数量">
                            <el-input
                            v-model="form.CLOT_QTY"
                            placeholder="请输入批次数量"
                            ></el-input>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="工艺路线">
                          <el-select clearable style="width: 100%"  v-model="form.CROUTE_ID">
                            <el-option
                              v-for="item in formOptions1"
                              :key="item.CID"
                              :label="item.CROUTE_NAME"
                              :value="item.CID"
                            />
                          </el-select>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="物料来源">
                          <el-select clearable style="width: 100%"  v-model="form.CITEM_SOURCE">
                            <el-option key="M" value="M" label="自制" />
                            <el-option key="P" value="P" label="采购" />
                          </el-select>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="管控方式">
                          <el-select clearable style="width: 100%"  v-model="form.CITEM_CONTROL_TYPE">
                            <el-option
                              v-for="item in formOptions"
                              :key="item.CID"
                              :label="item.CDIC_NAME"
                              :value="item.CID"
                            />
                          </el-select>
                        </el-form-item>
                        <el-form-item style="width: 50%" label="状态">
                            <el-switch
                            v-model="form.CSTATE"
                            active-value="A"
                            inactive-value="D"
                            ></el-switch>
                        </el-form-item>
                        
                      </div>
                      <el-form-item style="text-align: right">
                          <el-button @click="cancel('form')">取消</el-button>
                          <el-button type="primary" @click="submitForm('form')">确定</el-button>
                      </el-form-item>
                    </el-form>
                  </div>
              </div>
          </template>
      </vxe-modal>
      <productConfiguration ref="childent"></productConfiguration>
    </div>
  </template>
  
  <script>
  import { GetAll, GetItemAll, Add, Update, GetTypes, GetRoute  } from "./Api";
  import  productConfiguration from "../productConfiguration/index.vue";

  export default {
    name: "productArchives",
    components: {
      productConfiguration
    },
    data() {
      return {
        currentkey: '',//默认选择目录
        datas: [], // 树形
        TreeCode: 0,//选择
        expandOnClickNode: false, //展开目录
        loading: false,
        tableData: [], //
        tableDatas:[],
        filterText:'',
        name:'',
        showEdit:false,
        bool: 0,
        defaultProps: {
          children: "children",
          label: "CWC_NAME",
        },
        title:'新增产品档案',
        form:{
          CITEM_NO:'',
          CITEM_NAME:'',
          CITEM_VERSION:'',
          CITEM_DESC:'',
          CITEM_SPEC:'',
          CITEM_BARCODE:'',
          CLOT_QTY:0,
          CROUTE_ID:null,
          CITEM_CONTROL_TYPE:null,
          CITEM_SOURCE:'',
          CITEM_TYPE_ID:null,
          CSTATE:'A',
        },
        PARENT:'',
        value:'',
        formOptions:[],
        formOptions1:[],
        rules:{},
        pageParams: {
            currentPage: 1,
            pageSize: 10,
            totalResult: 10,
        },
      };
    },
    created() {
      this.$nextTick(() => {
        // 手动将表格和工具栏进行关联
  
      });
    },
    mounted() {
      this.gettree()
      this.GetItemAll()
      this.GetTypes()
      this.GetRoute()
    },
    methods: {
      clear(){
        this.form.CITEM_TYPE_ID= ''
        this.PARENT = ''
      },
      // tree节点过滤
      filterNode(value, data) {
          if (!value) return true
          return data.CITEM_TYPE_NAME.indexOf(value) !== -1
      },
      //根据父节点找name
      filterName(value) {
        var text = "";
        
        if (value == null) {
        } else {
          var arr = this.tableDatas.find((item) => item.CID == value);
          console.log(arr);
          text = arr.CITEM_TYPE_NAME;
        }
        return text;
      },
      //点击树节点
      handleNodeClick(node) {
        this.form.CNAME_PATH = '';
        this.form.CITEM_TYPE_ID = node.CID;
        this.PARENT =this.filterName(node.CID)
      },
      changetree() {
         
        if(this.filterText==''){
          this.datas=this.tranListToTreeData(this.tableDatas);
        }else{
          var arr=this.tableDatas.filter(item=>item.CITEM_TYPE_NAME.indexOf(this.filterText)>-1)   
        this.datas = this.tranListToTreeData(arr);
        }
        
      },
      // 树形结构数据整合
      tranListToTreeData(list) {
        console.log(list, 'list');
        const treeList = [
  
        ],
          map = {}; // 存储映射关系
  
        list.forEach((item) => {
          item.children = [];
          map[item.CID] = item;
        });
        list.forEach((item) => {
          const parent = map[item.CITEM_TYPE_ID];
          if (parent) {
            parent.children.push(item);
          } else {
            treeList.push(item);
          }
        });
        console.log(treeList, 'treeList');
        return treeList;
      },
      // 点击树形节点请求右侧列表数据
      nodeClick(data, node, child) {
        console.log(data, node, child, 'data, node, child ');
        this.TreeCode = data.CID
        this.GetItemAll()
      },
      //获取管控方式
      GetTypes(){
        GetTypes().then(res => {
          this.formOptions = res.data.Datas
        })
      },
      peizhi(row){
        this.$refs.childent.open(row)
      },
      //获取工艺流程
      GetRoute(){
        let params = {
            condition:'',
            pageIndex:1,
            pageSize:10000,
        }
        GetRoute(params).then(res => {
          this.formOptions1 = res.data.Datas
        })
      },
      //获取树
      gettree() {
        let params = {
          condition: this.filterText,
          pageIndex: 1,
          pageSize: 10000
        }
        GetAll(params).then(res => {
          this.tableDatas = res.data.Datas
          this.datas =  this.tranListToTreeData(res.data.Datas)
        })
      },
      //获取产品档案
      GetItemAll(){
        let params = {
          itemTypeId:this.TreeCode,
          condition: this.name,
          pageIndex: this.pageParams.currentPage,
          pageSize: this.pageParams.pageSize
        }
        GetItemAll(params).then(res => {
          if(res.code == 200 && res.data.Success){
            this.tableData = res.data.Datas
          this.pageParams.totalResult = res.data.TotalRows;
          } else {
            this.$message.error(res.data.Content)
          }    
          this.loading = false
        })
      },
      //分页
        pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage=val.currentPage
            this.pageParams.pageSize=val.pageSize
            this.GetItemAll();
        },
      //查询
      onSubmit() {       
        this.loading = true;
        this.pageParams.currentPage = 1
        this.GetItemAll();
      },
      //重置
      reset() {
          this.name = "";
          this.loading = true;
          this.TreeCode = 0
          this.filterText = ''
          this.gettree()
          this.GetItemAll();
      },
      //新增
      addProject(){
          this.form={
            CITEM_NO:'',
            CITEM_NAME:'',
            CITEM_VERSION:'',
            CITEM_DESC:'',
            CITEM_SPEC:'',
            CITEM_BARCODE:'',
            CLOT_QTY:0,
            CROUTE_ID:null,
            CITEM_CONTROL_TYPE:null,
            CITEM_SOURCE:'',
            CITEM_TYPE_ID:null,
            CSTATE:'A',
          },
          this.PARENT = ''
          this.showEdit = true
          this.bool = 0
      },
      //编辑
      edit(row){
        this.form =JSON.parse(JSON.stringify(row)) 
        this.PARENT =this.filterName(row.CITEM_TYPE_ID)
        this.showEdit = true
        this.title = '编辑产品档案'
        this.bool = 1
      },
      //新增或编辑弹窗关闭
      close(){
        this.showEdit = false
      },
      //新增或编辑弹窗关闭
      cancel(){
        this.showEdit = false
      },
      //新增或编辑弹窗确定
      submitForm(formName){
        if(this.bool == 0) {
          Add(this.form).then(res => {
            if (res.code == 200 && res.data.Success) {
              this.$message({
                message: "新增成功",
                type: "success",
              });
              this.showEdit = false;
                this.GetItemAll();
            }else {
              this.$message({
                message: res.data.Content,
                type: "error",
              });
            }
          })
        } else {
            Update(this.form).then(res => {
            if (res.code == 200 && res.data.Success) {
              this.$message({
                message: "修改成功",
                type: "success",
              });
              this.showEdit = false;
              this.GetItemAll();
            }else {
              this.$message({
                message: res.data.Content,
                type: "error",
              });
            }
          })
        }
      },
    }
  };
  </script>
  <style lang="scss">
  .productArchives {
    .vxe-table--render-default .vxe-body--column>.vxe-cell {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      line-height: 3;
    }
    .containerCla {
      display: flex;
  
      .tree_left {
        flex-direction: column;
        background: #fff;
  
        .departmentCla {
          width: 100%;
          height: 16px;
          font-size: 16px;
          font-weight: 500;
          color: #666666;
          line-height: 16px;
          padding-top: 16px;
          padding-bottom: 16px;
          border-bottom: 1px solid #F1F1F1
        }
        height: calc(100vh - 137px);
        padding: 5px 10px 10px 10px;
        margin-right: 10px;
        width: 280px;
  
        .main-select-el-tree {
          margin-top: 15px;
          height: calc(100vh - 247px);
          overflow-y: auto;
          background: #fff;
        }
      }
  
      .tree_right {
        width: 100%;
        padding: 5px 10px 0px 10px;
        background: #fff;
  
        .toolbarCla {
          .demo-form-inline {
            background: #fff;
            padding-left: 10px;
            height: 60px;
  
            .el-form-item {
              margin: 12px;
            }
          }
        }
  
        .vxe-table--body-wrapper {
          height: calc(100vh - 280px);
        }
      }
    }
  }
  </style>
  ./Api