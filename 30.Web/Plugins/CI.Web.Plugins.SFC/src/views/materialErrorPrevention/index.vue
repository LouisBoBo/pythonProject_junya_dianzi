<template lang="">
    <div class="materialErrorPrevention">
        <!-- 表头 -->
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #tools>
                <div style="display:flex;">
                    <div style="display:flex;align-items:center">
                        <span>工序：</span>
                        <el-select
                          clearable
                          filterable
                          style="width: 70%"
                          v-model="proceValue"
                          size="mini"
                        >
                          <el-option
                              v-for="item in procedure"
                              :key="item.CPROCESS_ID"
                              :label="item.CPROCESS_NAME"
                              :value="item.CPROCESS_ID"
                          >
                          </el-option>
                        </el-select>
                  </div>
                  <div style="display:flex;align-items:center">
                        <span>设备：</span>
                        <el-input 
                            style="width:65%"
                            placeholder="输入设备搜索" 
                            size="mini" 
                            v-model="device"
                        ></el-input>
                        <!-- <el-select
                          :filter-method="getDeviceDataByValue"
                          filterable clearable
                          style="width: 70%"
                          size="mini"
                          v-model="device"
                          >
                            <el-option
                                v-for="item in equipment"
                                :key="item.CID"
                                :label="item.CWC_NAME"
                                :value="item.CWC_NO"
                            >
                            </el-option>
                        </el-select> -->
                  </div>
                  <div style="display:flex;align-items:center">
                        <span>产品：</span>
                        <el-input 
                            style="width:65%"
                            placeholder="输入产品搜索" 
                            size="mini" 
                            v-model="produce"
                        ></el-input>
                        <!-- <el-select clearable
                          :filter-method="getProductData"
                          filterable
                          style="width: 70%"
                          size="mini"
                          v-model="produce"
                        >
                            <el-option
                                v-for="item in product"
                                :key="item.CID"
                                :label="item.CITEM_NO"
                                :value="item.CITEM_NO"
                            >
                            </el-option>
                        </el-select> -->
                  </div>
                  <div style="display:flex;align-items:center">
                        <span>类型：</span>
                        <el-select 
                            clearable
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
              
                  <div style="display:flex;align-items:center;margin-right:5px;width:20%">
                      <span style="width:25%">关键词：</span>
                      <el-input 
                          style="width:65%"
                          placeholder="输入关键词搜索" 
                          size="mini" 
                          v-model="keyword"
                      ></el-input>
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
                </div>
            </template>
        </vxe-toolbar>
        <!-- 表单 -->
        <vxe-table border ref="xTable1"
            :export-config="{}"
            :data="tableData"
            :loading="loading"
            resizable
            :row-config="{isHover: true, isCurrent:true}"
            :edit-config="{trigger: 'click', mode: 'row'}"
            resizable show-overflow>
          <vxe-column field="CPROOF_TYPE" title="类型" ></vxe-column>

          <vxe-column field="CPROCESS_NAME" title="工序" width="100"></vxe-column>
          <vxe-column field="CWO" title="工单号"></vxe-column>
          <vxe-column field="CITEM_NO" title="产品型号"></vxe-column>
          <vxe-column field="CBARCODE" title="物料条码"></vxe-column>
          <vxe-column field="CSERIAL_NO" title="物料型号"></vxe-column>  
          <vxe-column field="CACTUAL_CODE" title="批次号"></vxe-column> 
          <vxe-column field="CVENDOR_NO" title="供应商编码"></vxe-column>
          <vxe-column field="CSUPPLIER_NAME" title="供应商名称"></vxe-column>
          <vxe-column field="CDISPLAY_NAME" title="操作人"></vxe-column>
          <vxe-column field="CDATETIME_CREATED" title="操作时间" show-overflow width="180">
            <template #default="{row}">
                <span>{{getTime(row.CDATETIME_CREATED)}}</span>
            </template>
        </vxe-column>
        <vxe-column field="CWC_NAME" title="设备"></vxe-column>

        <!-- <vxe-column field="CPROOF_TYPE" title="类型" width="100">
            <template #default="{row}">
            <span>{{row.CPROOF_TYPE == 'GM' ? '干膜' :(row.CPROOF_TYPE == 'YM' ? '油墨' : (row.CPROOF_TYPE == 'BC' ? '板材' : (row.CPROOF_TYPE == 'PP' ? 'PP' : '')))}}</span>
            </template>
        </vxe-column>
     -->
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
    GetProcessDatas,GetAll
  } from "./Api";
  import moment from 'moment'
  export default {
    name: "materialErrorPrevention",
    components: {},
    data() {
      return {
        moment,
        loading:false,
        timer: "", //计时器
        proceValue: '', // 工序
        device: '', //设备
        produce: '', //产品
        list: "", //工单
        dataValue:[],
        typeValue:'',
        typeData:[
          {Name:'板材',Code:'BC'},
          {Name:'PP',Code:'PP'},
          {Name:'油墨',Code:'YM'},
          {Name:'干膜',Code:'GM'}],
        tableData: [], // 中间表单
        keyword:'',
        pageParams: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        }, //分页
        procedure: [], //工序
        equipment: [], //设备
        product: [], //产品
        showModal: false, //弹窗
        modalTable: [], //弹窗表格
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
      this.GetProcessDatas() 
    
    },
    mounted() {},
    methods: {    
        // 导出 
      exportAllDataEvent(){
        this.loading = true       
        let params = {
              condition:this.keyword,
              type:this.typeValue,
              processId:this.proceValue == '' ? '0' : this.proceValue,
              wcNo:this.device,
              itemNo:this.produce,
              startTime:this.dataValue[0],
              endTime:this.dataValue[1],
              pageIndex:1,
              pageSize:this.pageParams.totalResult
          }
          GetAll(params).then(res=>{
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
                     filename: '物料防错',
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
    //   时间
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
            this.dataValue[1] =  moment(`${Y}-${M}-${D}`).add(+1,'day').format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
        }
      },
      // 模糊搜索获取工序数据   
      GetProcessDatas() {
        GetProcessDatas().then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.procedure = res.data.Datas;
          } else {
            this.$message.error(res.message.msg);
          }
        });
      },
  
    
      reset(){
        this.proceValue = ''
        this.device = '' 
        this.typeValue = ''
        this.produce = '' 
        this.list = ''
        this.keyword = ''
        this.setTimeValue()
        this.$set(this.dataValue)
        this.GetAll()
      },
      // 模糊搜索产品编码获取数据  

    
      // 查询按钮 
      queryButton() {
        this.loading = true
        this.pageParams.currentPage = 1
        this.GetAll()
      },
    //   列表数据
      GetAll(){
          let params = {
              condition:this.keyword,
              type:this.typeValue,
              processId:this.proceValue == '' ? '0' : this.proceValue,
              wcNo:this.device,
              itemNo:this.produce,
              startTime:this.dataValue[0],
              endTime:this.dataValue[1],
              pageIndex:this.pageParams.currentPage,
              pageSize:this.pageParams.pageSize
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
        console.log(val);
        this.loading = true;
        this.pageParams.currentPage = val.currentPage;
        this.pageParams.pageSize = val.pageSize;
        this.GetAll();
      },
   
    },
  };
  </script>
  <style lang="scss">
  .materialErrorPrevention {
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
  