<template lang="">
    <div class="materialBinding">
        <!-- 表头 -->
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #tools>
                <div style="display:flex;">      
                    <div style="display:flex;align-items:center;margin:0 15px;">
                        <span style="width:40%">设备：</span>
                        <el-input 
                            placeholder="输入设备搜索" 
                            size="mini" 
                            
                            v-model="device"
                        ></el-input>
                    </div>
            
                    <div style="display:flex;align-items:center">
                        <span>类型：</span>
                        <el-select clearable
                            style="width: 70%"
                            size="mini"
                            placeholder="请选择类型"
                            v-model="typeValue"
                        >
                            <el-option
                                v-for="item in typeData"
                                :key="item.Code"
                                :label="item.Name"
                                :value="item.Code"
                            >
                            </el-option>
                        </el-select>
                    </div>
              
                    <div style="display:flex;align-items:center;margin-right:10px;">
                        <span style="width:40%">关键词：</span>
                        <el-input placeholder="输入关键词搜索" size="mini" v-model="keyword"></el-input>
                    </div>
      
                    <div style="width:35%;display:flex;  align-items:center">
                        <span>时间：</span>
                        <el-date-picker
                            style="width:85%;"
                            size="mini"
                            v-model="dataValue"
                            value-format="yyyy-MM-dd HH:mm:ss"
                            type="datetimerange"
                            align="right"
                            :default-time="[
                              timeDate,
                              timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
                            ]"
                          >
                        </el-date-picker>
                    </div>
                    <div style="margin-right:5px;display:flex;align-items:center">
                        <el-button
                            size="mini"
                            type="primary"
                            icon="el-icon-search" 
                            @click="queryButton"
                        >
                        查询</el-button>
                        <el-button 
                            type="info" 
                            @click="reset" 
                            size="mini" 
                            icon="el-icon-refresh-right"
                        >重置</el-button>
                        <el-button     
                            size="mini"
                            icon="el-icon-upload"
                            @click="exportAllDataEvent"
                          >导出</el-button>
                    </div>
            </div>
          </template>
        </vxe-toolbar>
        <!-- 表单 -->
        <vxe-table 
            border 
            ref="xTable1"
            :export-config="{}"
            resizable
            :row-config="{isHover: true, isCurrent:true}"
            :data="tableData"
            :loading="loading"
            :edit-config="{trigger: 'click', mode: 'row'}"
            resizable 
            show-overflow
          >
          <vxe-column field="CPROOF_TYPE" title="类型" width="100">
            <template #default="{row}">
            <span>{{row.CPROOF_TYPE == 'YM' ? '油墨' : (row.CPROOF_TYPE == 'GM' ? '干膜' :'')}}</span>
            </template>
          </vxe-column>
          <vxe-column field="CWC_NO" title="设备编号"></vxe-column>
          <vxe-column field="CWC_NAME" title="设备名称"></vxe-column>
          <vxe-column field="CSERIAL_NO" title="物料型号"></vxe-column>  
          <vxe-column field="CACTUAL_CODE" title="批次号"></vxe-column>  
          <vxe-column field="CBARCODE" title="物料条码"></vxe-column>
          <vxe-column field="CVENDOR_NO" title="供应商编号" width="120"></vxe-column>
          <vxe-column field="CSUPPLIER_NAME" title="供应商名称"></vxe-column>
          <vxe-column field="CDISPLAY_NAME" title="操作人"></vxe-column>      
          <vxe-column field="CDATETIME_CREATED" title="操作时间" width="180" >
              <template #default="{row}">
                  <span>{{getTime(row.CDATETIME_CREATED)}}</span>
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
    
    </div>
</template>
<script>
    import {
     GetBindingDatas
    } from "./Api.js";
    import moment from 'moment'
    export default {
        name: "materialBinding",
        components: {},
        data() {
          return {
              moment,
              loading:false,
              timer: '', //计时器   
              device:'', //设备      
              list: '', //工单
              dataValue:[],
              typeValue:'',
              typeData:[
                  {Name:'油墨',Code:'YM'},
                  {Name:'干膜',Code:'GM'}],
              tableData: [], // 中间表单
              keyword:'',
              pageParams: {
                  currentPage: 1,
                  pageSize: 10,
                  totalResult: 0,
              }, //分页     
              equipment: [], //设备
          };
        },
        computed: {
            timeDate() {
              let timeDate = new Date();
              let Y = timeDate.getFullYear();
              let H = timeDate.getHours();
              let M = timeDate.getMonth() + 1;
              let D = timeDate.getDate();
              console.log(H, M, D);
              M = M < 10 ? "0" + M : M;
              D = D < 10 ? "0" + D : D;
              if (H >= 8 && H < 20) {
                return '08:00:00';
              } else {
                return '20:00:00';
              }
            },
        },
        created() {
            this.$nextTick(() => {
              // 手动将表格和工具栏进行关联
              this.$refs.xTable1.connect(this.$refs.xToolbar) 
            })
            this.setTimeValue()
            this.GetBindingDatas()
        },
        mounted() {},
        methods: {    
            // 导出 
          exportAllDataEvent(){
            this.loading = true       
            let params = {
                  condition:this.keyword,
                  type:this.typeValue,       
                  wcNo:this.device,       
                  startTime:this.dataValue[0],
                  endTime:this.dataValue[1],
                  pageIndex:this.pageParams.currentPage,
                  pageSize:this.pageParams.pageSize
              }
              GetBindingDatas(params).then(res=>{
                  if(res.code == 200 && res.data.Success){
                        res.data.Datas.forEach(item =>
                        {             
                          if(item.CDATETIME_CREATED === null){
                            item.CDATETIME_CREATED =''
                          } else {
                            item.CDATETIME_CREATED = moment(item.CDATETIME_CREATED).format('YYYY-MM-DD HH:mm:ss')
                          }
                        }
                        )                 
                    this.$refs.xTable1.exportData({
                        filename: '物料绑定',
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
          //  时间
          setTimeValue() {
            let timeDate = new Date();
            let Y = timeDate.getFullYear();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate(); 
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;
            if(this.timeDate === '08:00:00'){
                this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`
                this.dataValue[1] = `${Y}-${M }-${D} ${this.timeDate === '20:00:00' ? '08:00:00' : '20:00:00'}`
            } else {    
                this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`
                this.dataValue[1] = moment(`${Y}-${M}-${D}`).add(+1,'day').format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
            }
          },
      
      
          // 设备   
       

          reset(){
              this.device = ''
              this.typeValue = ''
              this.keyword = ''
              this.setTimeValue()
              this.$set(this.dataValue)
              this.GetBindingDatas()
          },
      
          // 查询按钮 
          queryButton() {
              this.loading = true
              this.pageParams.currentPage = 1
              this.GetBindingDatas()
          },
          // 列表数据  
          GetBindingDatas(){
              let params = {
                  condition:this.keyword,
                  type:this.typeValue,       
                  wcNo:this.device,       
                  startTime:this.dataValue[0],
                  endTime:this.dataValue[1],
                  pageIndex:this.pageParams.currentPage,
                  pageSize:this.pageParams.pageSize
              }
              GetBindingDatas(params).then(res=>{
                  if(res.code == 200 && res.data.Success){
                      this.tableData = res.data.Datas
                      this.pageParams.totalResult = res.data.TotalRows
                      this.loading = false
                  } else {
                     this.$message.error(res.data.Content)
                  }
                  this.loading = false
              })
      
          },
          //    设备
       
          //  分页
          pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize;
            this.GetBindingDatas();
          },
      
        },
    };
</script>
  <style lang="scss">
      .materialBinding {
        padding: 5px 10px 0px 10px;
        background: #fff;
        height: calc(100vh - 119px);
        .vxe-table--body-wrapper {
          height: calc(100vh - 255px);
        }
        .vxe-table--render-default .vxe-body--column > .vxe-cell {
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
          line-height: 3;
        }
      }

  </style>
  