<template lang="">
    <div class="DrillUpload">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex">
                
                    <el-button 
                      class="pinBtnAddCla" 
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
                   <div style="display:flex;align-items:center">
                    <span>时间：</span>
                    <el-date-picker
                        size="small"
                        v-model="dataValue"
                        format="yyyy-MM-dd HH:mm:ss"
                        type="datetimerange"
                        range-separator="至"
                        start-placeholder="开始日期"
                        end-placeholder="结束日期">
                    </el-date-picker>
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

                  <el-button 
                      size="small" 
                      icon="el-icon-upload"
                      @click="exportAllDataEvent"
                  >导出</el-button>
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
            :row-config="{isHover: true, isCurrent:true}"
            show-overflow
            align="center"
              >
              <vxe-column sortable field="CDATETIME_CREATED" title="上传日期" width="150">
                <template #default="{row}">
                  <span>{{getTime(row.CDATETIME_CREATED)}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CDISPLAY_NAME"  title="上传人" width="120"> </vxe-column>
              <vxe-column sortable field="CITEM_NO" title="厂内料号" width="150"></vxe-column>
              <vxe-column sortable field="CITEM_VERSION" title="版本" width="120"></vxe-column>
              <vxe-column sortable field="CPARAM_X" title="涨缩X" width="120"></vxe-column>
              <vxe-column sortable field="CPARAM_Y" title="涨缩Y" width="120"></vxe-column>
              <vxe-column sortable field="CPROCESS_NAME" title="使用工序" width="160"></vxe-column>
              <vxe-column sortable field="CFILE_NAME" title="文件名称" width="160"></vxe-column>
              <vxe-column sortable field="CSTACK_QTY" title="叠板数量" width="120"></vxe-column>
              <vxe-column sortable field="CDEPTH" title="管位深度" width="120"></vxe-column>
              <vxe-column sortable field="UriString" title="服务器地址" width="230"></vxe-column>
              <vxe-column sortable field="CREMARK" title="备注"width="150"></vxe-column>
              <vxe-column sortable  field="CSTATE" title="状态"  width="130" fixed="right">
                  <template #default="{row}">
                      <el-switch
                        @change="changeCansel(row)"
                        v-model="row.CSTATE"
                        active-value="A"
                        inactive-value="D">
                    </el-switch>
                  </template>
              </vxe-column>
              <vxe-column sortable title="操作"width="150" fixed="right">
                <template #default="{row}">
                   <el-button type="text" @click="editBtn(row)">编辑</el-button>
                   <el-button type="text" @click="downLoad(row)">下载</el-button>
                </template>
              </vxe-column>
            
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

          <!-- 新增或编辑弹窗关闭 -->
          <vxe-modal v-model="showModal" width="700" @close="close('modalForm')" v-if="showModal">
              <template #title>
                <span>{{title}}</span>
              </template>
                <div>
                 
                </div>
              <el-form :model="modalForm" :rules="rules" ref="modalForm" label-width="100px" class="demo-modalForm" >
                  <el-form-item label="钻带文件:">
                    <el-upload
                        :disabled="bool"
                        class="upload-demo"
                        action="#"
                        ref="upload"
                        :auto-upload="false"
                        :on-change="changeFile"
                        :before-remove="beforeRemove"
                         multiple
                         :on-exceed="handleExceed"
                        :limit="20"
                        :file-list="fileList">
                    <el-button size="small" type="primary" :disabled="bool">点击上传</el-button>

                  </el-upload>
                  </el-form-item>
                  <el-form-item label="厂内料号:" prop="CITEM_NO">
                    <el-input 
                    v-model="modalForm.CITEM_NO" 
                    placeholder="请选择厂内料号"
                    @focus="getItem"></el-input>
                  </el-form-item>
                  <el-form-item label="版本:" prop="CITEM_VERSION">
                    <el-input 
                    disabled
                    placeholder="请输入版本"
                    v-model="modalForm.CITEM_VERSION"></el-input>
                  </el-form-item>
                
                  <el-form-item label="工序名称:" prop="CPROCESS_NAME">
                    <el-select 
                         filterable 
                        :filter-method="GetProcessDatas"
                        @focus="GetProcessDatas('')"
                        v-model="modalForm.CPROCESS_NAME" 
                        @change="getProcess"
                        placeholder="请选择工序名称" 
                        style="width:100%">
                        <el-option
                          v-for="item in ProcessData"
                          :key="item.CPROCESS_ID"
                          :label="item.CPROCESS_NAME"
                          :value="item.CPROCESS_ID">
                        </el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item label="涨缩X:" prop="CPARAM_X">
                    <el-input 
                    :disabled="bool"
                    type="number"
                    placeholder="请输入涨缩X"
                    v-model="modalForm.CPARAM_X"
                    ></el-input>
                  </el-form-item>
                  <el-form-item label="涨缩Y:" prop="CPARAM_Y">
                    <el-input 
                    :disabled="bool"
                    type="number"
                    placeholder="请输入涨缩Y"
                    v-model="modalForm.CPARAM_Y"
                    ></el-input>
                  </el-form-item>
                  <el-form-item label="叠板数量:" prop="CSTACK_QTY">
                    <el-input 
                    type="number"
                    placeholder="请输入叠板数量"
                    v-model="modalForm.CSTACK_QTY"></el-input>
                  </el-form-item>
                  <el-form-item label="管位深度:" prop="CDEPTH">
                    <el-input 
                    type="number"
                    placeholder="请输入管位深度"
                    v-model="modalForm.CDEPTH"></el-input>
                  </el-form-item>

                  <el-form-item label="备注:" >
                    <el-input 
                    placeholder="请输入备注"
                    v-model="modalForm.CREMARK"></el-input>
                  </el-form-item>
                 
                  <el-form-item>
                    <el-button type="primary" @click="submitForm('modalForm')">提交</el-button>
                    <el-button @click="resetForm('modalForm')">取消</el-button>
                </el-form-item>
              </el-form>
         </vxe-modal>

     
         <!-- 产品弹窗 -->
        <itemModal
        :showItemModal="showItemModal"
        @showItemModal="showItemModal = false"
        @postItemData="getItemData"
        ref="itemData"
        ></itemModal>
    </div>
  </template> 
  <script>
import {
  GetPageDatas,
  GetProcessDatas,
  CheckDrillFile,
  RepeatCheck,
  AddDrillFile,
  UpdateDrillFile,
  UpdateState,
  GetFileBase64Datas
 } from "@/api/DrillUpload.js";
import moment from "moment";
import itemModal from './itemModal.vue'
export default {
    name: "DrillUpload",
    components: {
      itemModal
    },
    data() {
      return {
        moment,
        keywords:'',  //关键字
        dataValue:[],
        title:'',
        showItemModal:false,
        modalForm:{
          CITEM_NO:'',
          CITEM_VERSION:'',
          CPARAM_X:0,
          CPARAM_Y:0,
          CPROCESS_NAME:'',
          CDEPTH:0,
          CITEM_ID:null,
          CSTACK_QTY:0,
          CFILE_NAME:'',
          CFILE_CONTENT:'',
          CREMARK:'',
        },
        fileList:[],
        rules:{
          CITEM_NO: [
            { required: true, message: '请选择厂内料号'},
          ],
          CPROCESS_NAME: [
            { required: true, message: '请选择工序', }
          ],
        }, //校验规则
        showModal: false, //弹框显示与隐藏
        loading: false, //表格加载中
        loading: false, //加载状态
        tableData: [], //模板列表
        pageParams: {
            currentPage: 1,
            pageSize: 10,
            totalResult: 10,
        }, 
        ProcessData:[], //工序下拉
        fileData:[],
        bool:false,
        rowValue:{},
      };
    },
    computed:{
        timeDate() {
            let timeDate = new Date();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate();
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;
            if (H >= 8 && H < 20) {
            return "08:00:00";
            } else {
            return "20:00:00";
            }
        },
    },
    created() {
        this.setTimeValue()
    },
    mounted() {
      this.GetPageDatas()
    },
    methods: {
        downLoad(row){
          GetFileBase64Datas({id:row.CID}).then(res=>{
            if(res.code == 200 && res.data.Success){
              this.downloadBase64File(res.data.Datas,row.CFILE_NAME)
            }else{
              this.$message.error(res.data.Content || '下载失败')
            }
          })
        },

        // 下载
        downloadBase64File(base64Data, fileName) {
          const byteCharacters = atob(base64Data);
          const byteNumbers = new Array(byteCharacters.length);
          for (let i = 0; i < byteCharacters.length; i++) {
              byteNumbers[i] = byteCharacters.charCodeAt(i);
          }
          const byteArray = new Uint8Array(byteNumbers);
          const blob = new Blob([byteArray], { type: 'application/octet-stream' });

          const downloadLink = document.createElement('a');
          const url = URL.createObjectURL(blob);
          downloadLink.href = url;
          downloadLink.download = fileName;

          document.body.appendChild(downloadLink);
          downloadLink.click();
          document.body.removeChild(downloadLink);

          // 释放对象 URL
          URL.revokeObjectURL(url);
      },
            // 开关
        changeCansel(row){
            if(row.CSTATE == 'A'){
              row.CSTATE = 'D'
            } else if(row.CSTATE == 'D'){
              row.CSTATE = 'A'
            }else {
                row.CSTATE = 'A'
            }  
            this.$confirm(`是否${row.CSTATE == 'A' ? '关闭' : '开启'}状态?`, '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
                if(row.CSTATE == 'A'){
                    row.CSTATE = 'D'
                }else {
                    row.CSTATE = 'A'
                }
                let params = {
                  id:row.CID,
                  state:row.CSTATE
                }
                UpdateState(params).then(res=>{
                  if(res.code == 200 && res.data.Success){
                      this.$message.success(res.data.Content)
                      this.GetPageDatas()
                  }else{
                    this.$message.error(res.data.Content)
                  }
                })
            
            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消同步'
                });          
            });

        },



        //  新增按钮
        addBtn(){
          this.title = '新增钻带文件上传'
          this.showModal = true
          this.bool = false
          this.fileList = []
          this.modalForm = {
            CITEM_NO:'',
            CITEM_VERSION:'',
            CPARAM_X:0,
            CPARAM_Y:0,
            CPROCESS_NAME:'3273661841000049',
            CDEPTH:0,
            CITEM_ID:null,
            CSTACK_QTY:0,
            CREMARK:'',
          }
          this.ProcessData = [{
            CPROCESS_ID:'3273661841000049',
            CPROCESS_NAME:'钻孔'
          }]
          // this.GetProcessDatas('')
        },

        // 编辑按钮
        editBtn(row){
          this.title = '编辑钻带文件上传'
          this.bool = true
          this.modalForm = Object.assign({},row)
          this.rowValue = Object.assign({},row)
          this.showModal = true
          this.fileList = [{name:row.CFILE_NAME}]
          console.log(row);
        },

        // 移除之前
        beforeRemove(file, fileList) {
          // 阻止文件移除
          return false;
        },
        handleExceed(){

        },

        handleExceed(files, fileList) {
          console.log(files, fileList);
          this.$message.warning(`本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`);
      },
     
        // 上传文件
        changeFile(file, fileList){
            this.fileData = []
              this.blobToDataURL(file.raw, base64Url =>{           
                this.fileData.push({
                  CFILE_CONTENT:base64Url,
                  name:file.name
                })
                this.$nextTick(() => {
                    // 在下一次 DOM 更新后再设置 fileList
                    let arr = this.fileData.map(item=>{
                      return{
                        FilePath:item.name
                      }
                    })
                    this.CheckDrillFile(arr)
                    this.$refs.upload.$el.dispatchEvent(new Event('change'));
                    this.fileList = this.fileData;
                });
            })
        },

        // 文件名称检查
        CheckDrillFile(data){
            CheckDrillFile(data).then(res=>{
              if(res.code == 200 && res.data.Success){
                this.$set(this.modalForm,'CITEM_NO', res.data.Datas.CITEM_NO)  
                this.$set(this.modalForm,'CITEM_ID', res.data.Datas.CITEM_ID)  
                this.$set(this.modalForm,'CPARAM_X', res.data.Datas.CPARAM_X)  
                this.$set(this.modalForm,'CPARAM_Y', res.data.Datas.CPARAM_Y)  
                this.$set(this.modalForm,'CITEM_VERSION', res.data.Datas.CITEM_VERSION)
                this.$message.success(res.data.Content)
              }else {
                this.$message.error(res.data.Content)
                this.$set(this.modalForm,'CITEM_NO','')
                this.$set(this.modalForm,'CITEM_VERSION','')
              
                this.fileList = []
                this.fileData = []
              }
            })
        },

        getItemData(data){
          this.$set(this.modalForm,'CITEM_ID',data.CITEM_ID)
          this.$set(this.modalForm,'CITEM_VERSION',data.CITEM_VERSION)
          this.$set(this.modalForm,'CITEM_NO',data.CITEM_NO)
          this.showItemModal = false
        },

        successFile(file,fileList){
          this.fileList = this.fileData
        },
        blobToDataURL(blob, cb){
            let reader = new FileReader();
            reader.onload = function (evt) {
                let base64 = evt.target.result;
                cb(base64);
            };
            reader.readAsDataURL(blob);
        },

        // 选择厂内料号
        getItem(){
            this.showItemModal = true
            this.$refs.itemData.GetItemDatas()
        },

        // 获取工序
        GetProcessDatas(val){
          GetProcessDatas({condition:val}).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.ProcessData = res.data.Datas
            }
          })
        },
        getProcess(val){
          this.$set(this.modalForm,'CPROCESS_ID',val)
          console.log(this.modalForm.CPROCESS_ID);
        },

       
        // 新增编辑弹窗提交按钮
        submitForm(formName){
          console.log(this.fileData);
            this.$refs[formName].validate((valid) => {
              if (valid) {
                //  编辑提交
                if(this.bool){
                  let data = {
                    "CID":this.modalForm.CID,
                    "CITEM_ID": this.modalForm.CITEM_ID,
                    "CPARAM_X": this.modalForm.CPARAM_X,
                    "CPARAM_Y": this.modalForm.CPARAM_Y,
                    "CPROCESS_ID": this.modalForm.CPROCESS_ID == this.rowValue.CPROCESS_ID ?  this.modalForm.CPROCESS_ID :  this.modalForm.CPROCESS_NAME,
                    "CSTACK_QTY":this.modalForm.CSTACK_QTY,
                    "CDEPTH": this.modalForm.CDEPTH,
                    "CREMARK":this.modalForm.CREMARK,
                  }
                  UpdateDrillFile(data).then(res=>{
                    if(res.code == 200 && res.data.Success){
                      this.$message.success(res.data.Content)
                      this.showModal = false
                      this.GetPageDatas()
                    }else {
                      this.$message.error(res.data.Content)
                    }
                  })
                }else {
                  console.log(this.fileData);
                  if(this.fileData.length === 0){
                    this.$message.error('请选择文件上传')
                    return
                  }
                  let data = this.fileData.map(item=>{
                      return {
                          "CITEM_ID":this.modalForm.CITEM_ID,	/*产内料号CID*/
                          "CITEM_NO":this.modalForm.CITEM_NO, //厂内料号
                          "CPARAM_X":this.modalForm.CPARAM_X,	/*涨缩X*/
                          "CPARAM_Y":this.modalForm.CPARAM_Y,	/*涨缩Y*/
                          // "CSTACK_QTY":this.modalForm.CSTACK_QTY,	/*叠板数量*/
                          "CPROCESS_ID":this.modalForm.CPROCESS_NAME,	/*工序CID*/
                          "CSTACK_QTY":this.modalForm.CSTACK_QTY,	/*叠板数量*/
                          "CDEPTH":this.modalForm.CDEPTH,	/*管位深度*/
                          "CFILE_NAME": item.name,
                          "CFILE_CONTENT":item.CFILE_CONTENT,
                          "CREMARK":this.modalForm.CREMARK,

                        }
                      })
                  RepeatCheck(data).then(res=>{
                    if(res.code == 200 && res.data.Success){
                      
                      if(res.data.Content === ''){
                        this.AddDrillFile(data)
                      }
                    }else {
                      if(res.data.Content === '当前产品和涨缩已经上传钻带，是否禁用之前的文件，上传本次钻带文件！'){
                            this.$confirm('当前产品和涨缩已经上传钻带，是否禁用之前的文件，上传本次钻带文件！', '提示', {
                                confirmButtonText: '确定',
                                cancelButtonText: '取消',
                                type: 'warning'
                            }).then(() => {
                                this.AddDrillFile(data)
                            }).catch(() => {
                              this.$message({
                                type: 'info',
                                message: '已取消上传'
                              });          
                            });
                      }else {
                        this.$message.error(res.data.Content)
                      }
                    }
                  })
                }
              
              } else {
                return false;
              }
            });
        },

        // 确认新增
        AddDrillFile(data){
          this.$confirm('是否提交?', '提示', {
              confirmButtonText: '确定',
              cancelButtonText: '取消',
              type: 'warning'
          }).then(() => {
            AddDrillFile(data).then(res=>{
              if(res.code == 200 && res.data.Success){
                  this.$message.success(res.data.Content)
                  this.GetPageDatas()
                  this.showModal = false
              }else {
                  this.$message.error(res.data.Content)
              }
            })
          }).catch(() => {
            this.$message({
              type: 'info',
              message: '已取消'
            });          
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
        // 查询按钮
        queryButton(){
            this.pageParams.currentPage = 1
            this.GetPageDatas() 
        },

        // 获取列表数据
        GetPageDatas(){  
            this.loading = true 
            let params = {
                condition:this.keywords,
                startTime:this.dataValue[0],
                endTime:this.dataValue[1],
                pageIndex:this.pageParams.currentPage,
                pageSize:this.pageParams.pageSize
            }
            GetPageDatas(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                    this.loading = false
                }
            })
        },
        
        // 导出
        exportAllDataEvent(){
          if (this.tableData.length === 0) {
            this.$message.info('没有可以导出的数据')
            return
          }
          let params = {
            condition:this.keywords,
            startTime:this.dataValue[0],
            endTime:this.dataValue[1],
            pageIndex:1,
            pageSize:this.pageParams.totalResult
          }
          GetPageDatas(params).then(res=>{
            if(res.code == 200 && res.data.Success){
            let arr =  res.data.Datas.map(item=>{
                item.CDATETIME_CREATED = this.getTime(item.CDATETIME_CREATED)
                return item
              })
              this.$refs.xTable1.exportData({
                filename: '钻带上传',
                type: 'xlsx',
                isHeader: true,
                isFooter: true,
                data: arr})
              }
          })
        },
        // 默认时间设置
        setTimeValue() {
            let timeDate = new Date();
            let Y = timeDate.getFullYear();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate(); 
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;
            if(this.timeDate === '08:00:00'){
              this.dataValue[0] = moment().subtract(30,'days').format(`YYYY-MM-DD ${this.timeDate}`)
              this.dataValue[1] = `${Y}-${M }-${D} ${this.timeDate === '20:00:00' ? '08:00:00' : '20:00:00'}`
            } else {
              this.dataValue[0] = moment().subtract(30,'days').format(`YYYY-MM-DD ${this.timeDate}`)
              this.dataValue[1] = moment().format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
            }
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
            this.GetPageDatas()    
         },
      
        reset(){
            this.keywords = ''
            this.GetPageDatas()
        },

    },
  };
  </script>
  <style lang="scss">
  .DrillUpload {
      padding: 5px 10px 0px 10px;
      background: #fff;
      margin: 10px;
      height: calc(100vh - 133px);
      .vxe-table--body-wrapper {
        height: calc(100vh - 335px);
      }
      .el-form-item__error {
          color: #F56C6C;
          font-size: 12px;
          line-height: 1;
          padding-top: 0px;
          position: absolute;
          top: 88%;
          left: 0;
      }
  }

  </style>
  