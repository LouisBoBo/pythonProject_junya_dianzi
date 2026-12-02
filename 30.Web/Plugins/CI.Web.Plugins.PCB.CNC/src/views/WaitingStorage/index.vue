
<!-- 待入库钻咀信息 -->
<template lang="">
    <div class="WaitingStorage">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex;align-items:center">
                        <span>货位条码：</span>
                        <el-input 
                            style="width: 180px; margin: 0 10px"
                            size="small"
                            readonly 
                            placeholder="请选择货位条码"
                            v-model="locationBarcode"
                            @focus="getlocation" 
                            suffix-icon="el-icon-search"
                           ></el-input>
                    </div>
                <div style="display:flex">
                 
                    <el-button 
                      class="pinBtnAddCla" 
                      icon="el-icon-folder-opened" 
                      type="primary" 
                      size="small" 
                      @click="Warehousing"
                    >
                    钻咀入库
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
                        format="yyyy-MM-dd"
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
              <vxe-column sortable type="checkbox" width="60"></vxe-column>
              <vxe-column sortable field="CBARCODE"  title="钻咀条码" width="180"> </vxe-column>
              <vxe-column sortable field="CITEM_NO" title="物料编码" width="150"></vxe-column>
              <vxe-column sortable field="CITEM_NAME" title="物料名称" width="120"></vxe-column>
              <vxe-column sortable field="CREMARK" title="物料规格" width="120"></vxe-column>
              <vxe-column sortable field="CSUPPLIER_NO" title="供应商编码" width="120"></vxe-column>
              <vxe-column sortable field="CSUPPLIER_NAME" title="供应商名称" width="160"></vxe-column>
              <vxe-column sortable field="CQTY" title="数量" width="120"></vxe-column>
              <vxe-column sortable field="CGRIND_NUMBER" title="研磨次数" width="120"></vxe-column>
              <vxe-column sortable field="CDM_CHECKED" title="是否镀膜" width="120">
                <template #default="{row}">
                    <span>{{row.CDM_CHECKED ? '是' : '否'}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CDIAMETER" title="钻咀直径" width="120"></vxe-column>
              <vxe-column sortable field="CDRILLLENGTH" title="钻咀长度"width="150"></vxe-column>
              <vxe-column sortable field="CLOT_NO" title="批次号"width="150"></vxe-column>
              <vxe-column sortable field="CPRODUCTION_DATETIME" title="生产日期"width="150">
                <template #default="{row}">
                 <span>{{moment(row.CPRODUCTION_DATETIME).format('YYYY-MM-DD')}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CDISPLAY_NAME" title="打印人"width="150"></vxe-column>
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


            <!-- 货位条码弹窗显示 -->
            <locationModal
                :showlocationModal="showlocationModal"
                @showlocationModal="showlocationModal = false"
                @postlocationData="getlocationData"
                ref="locationData"
           ></locationModal>

        
    </div>
  </template> 
  <script>
import {
    GetWaitingStorage,
    BarcodeWarehousing
 } from './Api';
 import locationModal from '@/views/WaitingStorage/locationModal'
import moment from "moment";
export default {
    name: "WaitingStorage",
    components: {
        locationModal
    },
    data() {
      return {
        moment,
        keywords:'',  //关键字
        dataValue:[
            moment().subtract('30','days').format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')
        ],
        CLOC_ID:0,
        loading:false,
        tableData: [], //列表
        pageParams: {
            currentPage: 1,
            pageSize: 10,
            totalResult: 10,
        }, 
        bool:false,
        locationBarcode:'',
        showlocationModal:false, //货位条码弹窗
      };
    },
    computed:{
    
    },
    created() {
    },
    mounted() {
        this.GetWaitingStorage()
    },
    methods: {

        // 选择货位条码
        getlocation(){
            this.showlocationModal = true
            this.$refs.locationData.GetDrillLocationDatas()
        },

        // 接收货位条码数据
        getlocationData(data){
            this.locationBarcode = data.CLOCATION_NAME
            this.CLOC_ID = data.CLOCATION_ID
            this.showlocationModal = false
        },
        // 获取列表信息
        GetWaitingStorage(){
            let params = {
                condition:this.keywords,
                startTime:moment(this.dataValue[0]).format('YYYY-MM-DD'),
                endTime:moment(this.dataValue[1]).format('YYYY-MM-DD'),
                pageIndex:this.pageParams.currentPage,
                pageSize:this.pageParams.pageSize
            }
            GetWaitingStorage(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                }
            })
        },

        Warehousing(){
            let selectRecords = this.$refs.xTable1.getCheckboxRecords()
            if (selectRecords.length === 0) {
                this.$message.error('请先选择钻咀条码')
                return
            }
            let data = selectRecords.map(item=>{
                return {
                    "CID": item.CID,
		            "CLOC_ID":this.CLOC_ID
                }
            })
            BarcodeWarehousing(data).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.$message.success(res.data.Content)
                    this.GetWaitingStorage()
                    this.reset()
                }else {
                    this.$message.error(res.data.Content)
                }
            })
        },

        // 查询按钮
        queryButton(){
          this.pageParams.currentPage = 1
          this.GetWaitingStorage()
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
            this.GetWaitingStorage()    
         },
      
        reset(){
            this.keywords = ''
            this.locationBarcode = ''
            this.dataValue = [
                moment().subtract('30','days').format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')
            ],
            this.GetWaitingStorage()
        },

    },
  };
  </script>
  <style lang="scss">
  .WaitingStorage {
      padding: 5px 10px 0px 10px;
      background: #fff;
      margin: 10px;
      height: calc(100vh - 133px);
      .vxe-table--body-wrapper {
        height: calc(100vh - 335px);
      }
    
  }

  </style>
  