<template lang="">
    <div class="AVIInspectionResult">
        <!-- 表头 -->
        <vxe-toolbar class="toolbarCla" ref="xToolbar">  
            <template #buttons>
                <div style="display:flex;width:100%">
                    <div style="display:flex;align-items:center">
                        <span>设&nbsp;&nbsp;&nbsp; 备：</span>
                        <el-select
                            filterable 
                            clearable
                            style="width: 70%"
                            size="mini"
                            v-model="device"
                        >
                            <el-option
                                v-for="item in equipment"
                                :key="item.CWC_ID"
                                :label="item.CWC_NAME"
                                :value="item.CWC_NO"
                            >
                            </el-option>
                        </el-select>
                     </div>

                     <div style="display:flex;align-items:center">
                        <span>类型：</span>
                        <el-select 
                            clearable
                            filterable
                            placeholder="AVI检测类型"
                            style="width: 70%"
                            size="mini"
                            v-model="type"
                        >
                            <el-option key="1" label="全部" value="全部"></el-option>
                            <el-option key="2" label="合格" value="合格"></el-option>
                            <el-option key="3" label="不良" value="不良"></el-option>
                        </el-select>
                    </div>



                    <div style="display:flex;align-items:center">
                        <span>VRS设备：</span>
                        <el-input 
                            clearable
                            filterable
                            placeholder="VRS设备"
                            style="width: 70%"
                            size="mini"
                            v-model="VRSEquipment"
                        >
                        </el-input>
                    </div>
                

                    <div style="width:400px;display:flex;align-items:center">
                        <span>时间：</span>
                        <el-date-picker
                          style="width:80%;"
                          size="mini"
                          v-model="dataValue"
                          value-format="yyyy-MM-dd"
                          type="daterange"
                          align="right"
                        >
                        </el-date-picker>
                    </div>
                    <el-checkbox v-model="confirm">VRS确认</el-checkbox>

               </div>
        
            </template>
            <template #tools>
                <div style="margin-right: 20px;display:flex;">
                    <vxe-button
                        size="mini"
                        status="primary"
                        content="查询"
                        icon="el-icon-search" 
                        @click="queryButton"
                    ></vxe-button>
                    <vxe-button 
                        status="info" 
                        content="重置" 
                        @click="reset" 
                        size="mini" 
                        icon="el-icon-refresh-right"
                    ></vxe-button>
                    <vxe-button     
                        size="mini"
                        icon="el-icon-upload"
                      @click="exportAllDataEvent"
                      >导出</vxe-button>
                </div>
            </template>
        </vxe-toolbar>

        <vxe-toolbar class="toolbarCla" ref="xToolbar">   
            <template #buttons>
                <div style="display:flex;">
                    <div style="display:flex;align-items:center">
                        <span>批次号：</span>
                        <el-input 
                            clearable
                            filterable
                            placeholder="批次号"
                            style="width: 70%"
                            size="mini"
                            v-model="batch"
                        >
                        </el-input>
                    </div>
                    <div style="display:flex;align-items:center">
                        <span>型号：</span>
                        <el-input 
                            clearable
                            filterable
                            placeholder="请输入产品型号"
                            style="width: 70%"
                            size="mini"
                            v-model="model"
                        >
                        </el-input>
                    </div>  

                    <div style="display:flex;align-items:center">
                        <span>工单：</span>
                        <el-input 
                            clearable
                            filterable
                            placeholder="请输入工单号"
                            style="width: 70%"
                            size="mini"
                            v-model="workOrder"
                        >
                        </el-input>
                    </div>  

                    <div style="display:flex;align-items:center">
                        <span>Set码：</span>
                        <el-input 
                            clearable
                            filterable
                            placeholder="请输入Set码"
                            style="width: 70%"
                            size="mini"
                            v-model="setCode"
                        >
                        </el-input>
                    </div>  


                    <div style="display:flex;align-items:center">
                        <span>不良内容：</span>
                        <el-input 
                            clearable
                            filterable
                            placeholder="请输入不良内容"
                            style="width: 70%"
                            size="mini"
                            v-model="badContent"
                        >
                        </el-input>
                    </div>  
                    
                    
              
                </div> 
            </template>
      
        </vxe-toolbar>
      <!-- 表单 -->
     
                <vxe-table 
                  border 
                  ref="xTable1"
                  :export-config="{}"
                  :data="tableData"
                  :loading="loading"
                  show-footer
                  resizable
                  :row-config="{isHover: true, isCurrent:true}" 
                  show-overflow
              >
              <vxe-colgroup align="center" title="基本信息">
                <vxe-column title="操作" width="100" fixed="left">
                   <template #default="{row}">
                      <el-button type="text" @click="infoBtn(row)">不良信息</el-button>
                   </template>
                </vxe-column>
                <vxe-column sortable field="RowIndex" title="序号" width="70"></vxe-column>
                <vxe-column sortable field="CMACHINE_CODE" title="设备编码" width="150"></vxe-column>
                <vxe-column sortable field="CORDER_NO" title="工单" width="120"></vxe-column>
                <vxe-column sortable field="CITEM_NO" title="产品" width="120"></vxe-column>
                <vxe-column sortable field="CLOT_NO" title="批次" width="120"></vxe-column>
                <vxe-column sortable field="CPRINT_CODE" title="喷印码" width="100"></vxe-column>
                <vxe-column sortable field="CBARCODE" title="SET条码" width="120"></vxe-column>
                <vxe-column sortable field="CDATA_TYPE" title="面别" width="120"></vxe-column>
               
              </vxe-colgroup>
              <vxe-colgroup align="center" title="AVI检测">
                <vxe-column sortable field="CTOTAL_QTY" title="缺陷数" width="100"></vxe-column>
                <vxe-column sortable field="CRESULT" title="检测结果" width="120"></vxe-column>
                <vxe-column sortable field="CTEST_TIME" title="检测时间" width="150">
                   <template #default="{row}">
                      <span>{{getTime(row.CTEST_TIME)}}</span>
                   </template>
                </vxe-column>
              
              </vxe-colgroup>
              <vxe-colgroup align="center" title="VRS确认">
                <vxe-column sortable field="CQTY" title="真点数" width="100"></vxe-column>
                <vxe-column sortable field="CVRS_START_TIME" title="检验开始时间" width="150">
                  <template #default="{row}">
                      <span>{{row.CVRS_START_TIME ? getTime(row.CVRS_START_TIME) : '未确认'}}</span>
                   </template>
                </vxe-column>
                <vxe-column sortable field="CVRS_END_TIME" title="检验结束时间" width="150">
                  <template #default="{row}">
                      <span>{{row.CVRS_END_TIME ? getTime(row.CVRS_END_TIME) : '未确定'}}</span>
                   </template>
                </vxe-column>
                <vxe-column sortable field="CMACHINE_CODE_VRS" title="检验机台" width="120"></vxe-column>
                <vxe-column sortable field="CUSER_MODIFIED" title="检验人" width="120"></vxe-column>
              </vxe-colgroup>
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
     

              
       <vxe-modal 
          v-model="showEdit" 
          width="1200" 
          height="600"
          title="不良信息"
        >
          <template #default>
            <div style="display:flex">
                  <div style="width:70%">
                      <vxe-table 
                        border 
                        ref="xTable1"
                        :export-config="{}"
                        :data="tableData1"
                        :loading="loading1"
                        show-footer
                        @cell-click="handleClick"
                        resizable
                        :row-config="{isHover: true, isCurrent:true}" 
                        show-overflow
                        height="500"
                    >
                    <vxe-colgroup align="center" title="AVI信息">
                      
                      <vxe-column sortable type="seq" title="序号" width="80"></vxe-column>
                      <vxe-column sortable field="CLAYER" title="面别" width="120"></vxe-column>
                      <vxe-column sortable field="COORDINATE" title="不良坐标" width="120"></vxe-column>
                      <vxe-column sortable field="CPOSITION" title="单元位置" width="120"></vxe-column>
                      <vxe-column sortable field="CNG_NO" title="不良代码" width="120"></vxe-column>
                      <vxe-column sortable field="CNG_CONTENT" title="不良内容" width="120"></vxe-column>
                    </vxe-colgroup>
                    <vxe-colgroup align="center" title="VRS确认">
                      <vxe-column sortable field="CIS_FLAG" title="真假点" width="120">
                        <template #default="{row}">
                          <span>{{row.CIS_FLAG === -1 ? '未确认' : (row.CIS_FLAG === 0 ? '假点' : '真点') }}</span>
                        </template>
                      </vxe-column>
                      <vxe-column sortable field="CDEFECT_TYPE" title="缺陷类型" width="120"></vxe-column>
                    </vxe-colgroup>
                  </vxe-table>
                
                  </div>

                  <div style="width:28%">
                      <el-image 
                          v-if="images"
                          :src="images"
                        >
                      </el-image>
                  <div style="margin-top:10px">{{imagePath}}</div>

                  </div>

                  
            </div>

          </template>
        </vxe-modal>
  
    </div>
</template>
<script>
    import {
      GetAviWc,
      GetAll,
      GetAllAviDefectsData
    } from "./Api";
    import moment from 'moment'
    export default {
        name: "AVIInspectionResult",
        components: {},
        data() {
          return {
              type:'', //类型
              VRSEquipment:'', //vrs设备
              confirm:false,
              batch:'', //批次号
              model:'', //产品型号
              workOrder: [], //工单
              setCode:'', //Set
              badContent:'',
              dataValue:[moment().format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')],
              loading:false,
              device: '', //设备
              tableData: [], // 中间表单
              pageParams: {
                  currentPage: 1,
                  pageSize: 10,
                  totalResult: 0,
              }, //分页
              images:'', //图片
              equipment: [], //设备
              tableData1:[],
              loading1:false,
              showEdit:false,
              imagePath:'',
              
          };
        },
    
        created() {
            // this.$nextTick(() => {
            //   // 手动将表格和工具栏进行关联
            //   this.$refs.xTable1.connect(this.$refs.xToolbar) 
            // })
            this.GetAviWc()
            this.GetAll()
        },
      mounted() {},
      methods: {
        handleClick({row,column,event}){
          if (row.CPIC_IS_UPLOAD === 1 || row.CPIC_IS_UPLOAD === 2) {
            this.images =`${window.location.origin}/images/${row.CIMG_PATH}` 
            this.imagePath = row.CIMG_PATH
          }
        },

          // 获取设备下拉框
          GetAviWc(){
            GetAviWc({condition:this.device}).then(res=>{
              if (res.code == 200 && res.data.Success) {
                this.equipment = res.data.Datas
              }
            })
          },
      
          //  导出

          exportAllDataEvent(){
            this.loading = true       
            let params = {
                  LotNo: this.batch,//批次号
                  ItemNo:this.model, //产品型号
                  OrderNO:this.workOrder,//工单号
                  SetNo: this.setCode,//SET码
                  VrsSetNo:this.VRSEquipment,//VRS设备
                  VrsConfirm: this.confirm ? 1 : 0,//VRS确认
                  MachineType:this.device, //设备
                  dataType:this.type, //AVI类型
                  ngContent:this.badContent, //不良内容
                  staDate:this.dataValue[0], 
                  endDate:this.dataValue[1],
                  PageIndex:1, 
                  PageSize:this.pageParams.totalResult 
              }
              GetAll(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                
                  this.$refs.xTable1.exportData({
                      filename: 'AVI',
                      type: 'xlsx',
                      isHeader: true,
                      isFooter: true,
                      data: res.data.Datas})
                      this.loading = false
                } else {
                  this.$message.error(res.data.Content)
                }
                this.loading = false
            })                 
          },
          getTime(date) {
                if (date == null) {
                  return;
                }
                var dateString = new Date(date);
                // 注意js里面的getMonth是从0开始的
                let Y = dateString.getFullYear()
                let M = (dateString.getMonth() + 1) < 10 ? '0'+(dateString.getMonth() + 1) : (dateString.getMonth() + 1)
                let D = dateString.getDate() < 10 ? '0' + dateString.getDate() : dateString.getDate()
                let H =  dateString.getHours() < 10 ? '0' +  dateString.getHours() :  dateString.getHours()
                let Min =  dateString.getMinutes() < 10 ? '0'+  dateString.getMinutes() :  dateString.getMinutes()
                let S = dateString.getSeconds() < 10 ? '0' + dateString.getSeconds() : dateString.getSeconds()
                let FormattedDateTime =
                  Y +
                  "-" +
                  M +
                  "-" +
                  D +
                  " " +
                  H +
                  ":" +
                  Min +
                  ":" +
                  S 
                return FormattedDateTime;
              },
        
      
          reset(){
              this.type = '', //类型
              this.device = ''
              this.VRSEquipment = '', //vrs设备
              this.confirm = false,
              this.batch = '', //批次号
              this.model = '', //产品型号
              this.workOrder =  [], //工单
              this.setCode = '', //Set
              this.badContent = '',
              this.dataValue = [moment().format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')],
              this.GetAll()
          },

        // 查询按钮 
          queryButton() {
              this.loading = true
              this.pageParams.currentPage = 1
              this.GetAll()
          },
          infoBtn(row){
            GetAllAviDefectsData({
              cid:row.CID,
              testTime:this.getTime(row.CTEST_TIME)
            }).then(res=>{
              if (res.code == 200 && res.data.Success) {
                this.tableData1 = res.data.Datas
                this.showEdit = true
              }else {
                this.$message.error(res.data.Content)
              }
            })
          },

          // 列表
        
          GetAll(){
              let params = {
                  LotNo: this.batch,//批次号
                  ItemNo:this.model, //产品型号
                  OrderNO:this.workOrder,//工单号
                  SetNo: this.setCode,//SET码
                  VrsSetNo:this.VRSEquipment,//VRS设备
                  VrsConfirm: this.confirm ? 1 : 0,//VRS确认
                  MachineType:this.device, //设备
                  dataType:this.type, //AVI类型
                  ngContent:this.badContent, //不良内容
                  staDate:this.dataValue[0], 
                  endDate:this.dataValue[1],
                  PageIndex:this.pageParams.currentPage, 
                  PageSize:this.pageParams.pageSize 
              }
          
              GetAll(params).then(res=>{
                  if(res.code==200 && res.data.Success){
                      this.tableData = res.data.Datas
                      this.pageParams.totalResult = res.data.TotalRows
                      this.loading = false
                  } else {
                    this.$message.error(res.data.Content)
                  }
                  this.loading = false
              })
      
          },


          //  分页
          pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize;
            this.GetAll();
          },


      
      },
    };
</script>
<style lang="scss">
.AVIInspectionResult {
  padding: 5px 10px 0px 10px;
  background: #fff;
 // height: calc(100vh - 119px);
  .vxe-table--body-wrapper {
    height: calc(100vh - 355px);
  }

}
</style>
