
<!-- 钻咀研次寿命 -->
<template lang="">
    <div class="DrillLifeType">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex">
                    <el-button 
                      icon="el-icon-plus" 
                      type="primary" 
                      size="small" 
                      @click="addBtn"
                    >
                   新增
                    </el-button>
            </div>
          </template>
          <template #tools>
               <div style="display:flex;align-items:center">
<!--                   
                   <div style="display:flex;align-items:center;margin:0 10px">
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
                  >重置</el-button> -->
                  <!-- <el-button 
                      type="info" 
                      @click="exportAllDataEvent" 
                      size="small" 
                      icon="el-icon-upload"
                  >导出</el-button> -->

              </div>
        </template>
        </vxe-toolbar>
          <vxe-table 
            border 
            ref="xTable1" 
            :data="tableData"
            :loading="loading"
            :export-config="{}"
            resizable
            @cell-click="handleTableRow"
            :row-config="{isHover: true, isCurrent:true}"
            show-overflow
            align="center"
              >

              <vxe-column sortable field="CTYPE_NO"  title="类型编号"> </vxe-column>
              <vxe-column sortable field="CTYPE_NAME" title="类型名称"></vxe-column>
              <vxe-column sortable field="CREMARKS" title="备注" ></vxe-column>

              <vxe-column sortable title="操作"width="150" fixed="right"> 
                <template #default="{row}">
                    <el-button type="text" @click="editBtn(row)" >编辑</el-button>
                </template>            
              </vxe-column>
         </vxe-table>     
       
          <div
        class="intermediateForm"
        style="display: flex; justify-content: space-between; width: 100%">
        
          <div style="width: 49.5%">
            <!-- 表头 -->
              <vxe-toolbar class="toolbarCla" ref="xToolbar">
                  <template #tools>
                      <vxe-button
                        status="primary"
                        size="small"
                        @click="saveDrill"
                        >确认保存</vxe-button>
                  </template>
              </vxe-toolbar>
              <el-tabs type="border-card" class="righttree">
                <el-tab-pane label="已关联钻咀刀径">
                  <vxe-table 
                    :data="tableData1" 
                    align="center" 
                    :loading="loading1"  
                    resizable
                    height="250"
                    :row-config="{isHover: true, isCurrent:true}">
                    <vxe-column sortable type="seq" title="排序" width="60"></vxe-column>
                    <vxe-column sortable field="CDM_CHECKED" title="是否镀膜">
                        <template #default="{row}">
                            <span>{{row.CDM_CHECKED ? '是' : '否'}}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CKnifeDiameter" title="刀径"></vxe-column>
                    <vxe-column sortable field="CDRILLLENGTH" title="钻咀长度">
                       <template #default="{row}">
                          <vxe-input v-model="row.CDRILLLENGTH" type="number"></vxe-input>
                       </template>
                    </vxe-column>
                    <vxe-column sortable field="CGRIND" title="研磨次数">
                        <template #default="{row}">
                          <vxe-input v-model="row.CGRIND" type="number"></vxe-input>
                       </template>
                    </vxe-column>
                    <vxe-column sortable field="CLIFE" title="寿命">
                        <template #default="{row}">
                          <vxe-input v-model="row.CLIFE" type="number"></vxe-input>
                       </template>
                    </vxe-column>
                    <vxe-column sortable title="操作">
                        <template #default="{row}">
                            <el-button type="danger" size="small" @click="removeBtn(row)">移除</el-button>
                        </template>
                    </vxe-column>
                   
                  </vxe-table>
                </el-tab-pane>
              </el-tabs>
          </div>

          <div style="width: 49.5%">
              <vxe-toolbar class="toolbarCla" ref="xToolbar">
                  <template #tools>
                      <el-input
                          style="width: 180px; margin: 0 10px"
                          size="mini"
                          clearable
                          v-model="seachWords"
                          @keyup.enter.native="GetKnifedidmeterDatas"
                          placeholder="请输入关键字搜索"
                      />
                      <el-button
                          type="primary"
                          size="small"
                          icon="el-icon-search"
                          @click="GetKnifedidmeterDatas"
                        >查询</el-button>
                   
                  </template>
              </vxe-toolbar>
              <el-tabs type="border-card" >
                <el-tab-pane label="未关联钻咀刀径">
                  <vxe-table
                    show-overflow
                    ref="tableData2"
                    :data="tableData2" 
                    :loading="loading2"
                    align="center" 
                    height="250"
                    resizable
                    :row-config="{isHover: true, isCurrent:true}">

                    <vxe-column sortable  title="操作">
                        <template #default="{row}">
                            <el-button type="primary" icon="el-icon-arrow-left" size="small" @click="addDrill(row)">添加</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CDRILL_NO" title="钻咀编号"></vxe-column>
                    <vxe-column sortable field="CDM_CHECKED" title="是否镀膜" >
                        <template #default="{row}">
                            <span>{{row.CDM_CHECKED ? '是' : '否'}}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CKnifeDiameter" title="刀径"></vxe-column>
                    <vxe-column sortable field="CREMARKS" title="备注"></vxe-column>
                   
                  </vxe-table>
                </el-tab-pane>
              </el-tabs>
          </div>
      </div>

            <vxe-modal v-model="showModal" width="600" @close="close('modalForm')" v-if="showModal" title="钻咀寿命">
              <el-form :model="modalForm" :rules="rules" ref="modalForm" label-width="100px" >
                  <el-form-item label="类型编号:" prop="CTYPE_NO">
                    <el-input v-model="modalForm.CTYPE_NO"></el-input>
                  </el-form-item>
                  <el-form-item label="类型名称:" prop="CTYPE_NAME">
                    <el-input v-model="modalForm.CTYPE_NAME"></el-input>
                  </el-form-item>
                  <el-form-item label="备注:">
                    <el-input  
                        type="textarea"
                        :rows="4" 
                        v-model="modalForm.CREMARKS"></el-input>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="submitForm('modalForm')">提交</el-button>
                    <el-button @click="resetForm('modalForm')">取消</el-button>
                </el-form-item>
              </el-form>
         </vxe-modal>
    </div>
  </template> 
  <script>
import {
    GetDrillLifeTypeDatas,
    GetDrillLifeByType,
    GetKnifedidmeterDatas,
    SavetDrillLife,
    AddDrillLifeType,
    UpdateDrillLifeType
 } from './Api';
 import { nanoid } from 'nanoid'
import moment from "moment";
export default {
    name: "DrillLifeType",
 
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
        rules: {
            CTYPE_NO: [
            { required: true, message: '请输入类型编号', trigger: 'blur' },
          ],
          CTYPE_NAME: [
            { required: true, message: '请选择类型名称', trigger: 'blur' }
          ],
        },
        bool:false,
        status:'', 
        showModal:false, //弹窗
        tableData1:[], //已关联
        loading1:false,
        tableData2:[], //未关联
        loading2:false, //未关联加载状态
        seachWords:'', //未关联关键字查询
        CTYPE_NO:'', //
        modalForm:{
            CTYPE_NO:'', //钻咀寿命
            CTYPE_NAME:'', //类型名称
            CREMARKS:'', //备注
        },
      };
    },
    computed:{
    
    },
    created() {
        this.GetDrillLifeTypeDatas() //产品类型列表
        this.GetKnifedidmeterDatas()  //未关联钻咀刀径
    },
    mounted() {
       
    },
    methods: {

        // 确认保存
        saveDrill(){
            if(this.tableData1.length===0){
                this.$message.error('请添加关联钻咀刀径数据')
                return
            }
            let data = this.tableData1.map(item=>{
                return {
                    "CTYPE_NO": item.CTYPE_NO, /*产品类型编号*/
                    "CKNIFEDIDMETER_ID": item.CKNIFEDIDMETER_ID, /*刀径CID*/
                    "CDRILLLENGTH": item.CDRILLLENGTH,
                    "CGRIND": item.CGRIND, /*研磨次数*/
                    "CLIFE":item.CLIFE/*寿命*/
                }
            })
            SavetDrillLife(data).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.$message.success(res.data.Content)
                    this.tableData1 = []
                    this.CTYPE_NO = ''
                    this.GetDrillLifeTypeDatas()
                }else{
                    this.$message.error(res.data.Content)
                }
            })
        },

        // 移除按钮
        removeBtn(row){
            let index = this.tableData1.findIndex(item=> item.id === row.id)
            this.tableData1.splice(index,1)
        },

        // 添加按钮
        addDrill(row){
            if(this.CTYPE_NO === ''){
                this.$message.error('请先选择需要添加的产品类型')
                return
            }
            this.tableData1.push({
                CDM_CHECKED:row.CDM_CHECKED,
                CTYPE_NO:this.CTYPE_NO,
                CKnifeDiameter:row.CKnifeDiameter,
                CKNIFEDIDMETER_ID:row.CKNIFEDIDMETER_ID,
                CDRILLLENGTH:0,
                CGRIND:0,
                CLIFE:0,
                id:nanoid()
            })
        },
 
        // 未关联钻咀刀径
        GetKnifedidmeterDatas(){
            this.loading2 = true
            GetKnifedidmeterDatas({condition:this.seachWords}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData2 = res.data.Datas
                    this.loading2 = false
                }else {
                    this.$message.error(res.data.Content)
                }
            })
        },
     
        handleTableRow({row,column}){
            this.loading1 = true
            this.CTYPE_NO = row.CTYPE_NO
            GetDrillLifeByType({typeNo:row.CTYPE_NO}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    res.data.Datas.forEach(item=>{
                        item.CTYPE_NO = row.CTYPE_NO
                        item.id = nanoid()
                    })
                    this.tableData1 = res.data.Datas
                    console.log(this.tableData1);
                    this.loading1 = false
                }else {
                    this.$message.error(res.data.Content)
                }
            })
        },
        // 编辑按钮
        editBtn(row){
            this.modalForm = Object.assign({},row)
            this.showModal = true
        },
      
        // 查询按钮
        queryButton(){
            this.CTYPE_NO = ''
            this.tableData1 = []
            this.GetDrillLifeTypeDatas() //产品类型列表
        },

        // 新增类型按钮
        addBtn(){
            this.modalForm = {
                CTYPE_NO:'', //钻咀寿命
                CTYPE_NAME:'', //类型名称
                CREMARKS:'', //备注
            },
           this.showModal = true
        },

        // 拆码提交
        submitForm(formName){
            this.$refs[formName].validate((valid) => {
                if (valid) {
                    if(this.modalForm.CID){
                        // 更新
                        UpdateDrillLifeType(this.modalForm).then(res=>{
                            if(res.code == 200 && res.data.Success){
                                this.$message.success(res.data.Content)
                                this.showModal = false
                                this.GetDrillLifeTypeDatas()
                            }else {
                                this.$message.error(res.data.Content)
                            }
                        })  

                    }else {
                        AddDrillLifeType(this.modalForm).then(res=>{
                            if(res.code == 200 && res.data.Success){
                                this.$message.success(res.data.Content)
                                this.showModal = false
                                this.GetDrillLifeTypeDatas()
                            }else {
                                this.$message.error(res.data.Content)
                            }
                        })  
                    }
                } else {
                    console.log('error submit!!');
                    return false;
                }
                });
        },

        // 取消弹窗
        resetForm(formName){
            this.$refs[formName].resetFields();
            this.showModal = false
        },


        // 关闭弹窗
        close(formName){
            this.$refs[formName].resetFields();
            this.showModal = false
        },
        //  导出
        exportAllDataEvent(){
            this.$refs.xTable1.exportData({
                filename: '钻咀条码查询',
                type: 'xlsx',
                isHeader: true,
                isFooter: true,
                data: res.data.Datas
            }) 
        },
     
        // 获取列表数据
        GetDrillLifeTypeDatas(){
            this.loading = true
            GetDrillLifeTypeDatas().then(res=>{
                if(res.code == 200 && res.data.Success){
                   this.tableData = res.data.Datas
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
      
         //分页
         pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize; 
            this.GetDrillLifeTypeDatas()    
         },
      
        reset(){
            this.keywords = ''
            this.CTYPE_NO = ''
            this.tableData1 = []
            this.GetDrillLifeTypeDatas() //产品类型列表

        },

    },
  };
  </script>
  <style lang="scss">
  .DrillLifeType {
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
        height: calc(100vh - 609px);
      }
    
  }

  </style>
  