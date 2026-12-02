<!-- 包装条码查询 -->
<template lang="">
    <div class="packageCodeQuery">
      <!-- 表头 -->
      <vxe-toolbar class="toolbarCla" ref="xToolbar">
       <template #buttons>
        <div style="display:flex;width:100%">
           <div class="headerItem">
            <span style="width:40%">客户编码：</span>
             <el-input placeholder="输入客户编码搜索" size="mini" v-model="GetAllPackageDatas" @keyup.enter.native="GetAllDatas"></el-input>
           </div>         
          
           <div class="headerItem" style="width:35%">
            <span>时间：</span>
            <el-date-picker
             style="width:85%;"
              size="mini"
              v-model="dataValue"
              value-format="yyyy-MM-dd"
              type="datetimerange"
              range-separator="至"
              align="right"
            >
            </el-date-picker>
          </div>
          
          <div class="headerItem">
            <span style="width:40%">关键字：</span>
             <el-input placeholder="输入关键字搜索" size="mini" v-model="condition" @keyup.enter.native="GetAllDatas"></el-input>
           </div>
        </div>

       </template>
        <template #tools>         
          <div style="margin-right:5px;display:flex;align-items:center">
            <vxe-button
            size="mini"
              status="primary"
              content="查询"
              icon="el-icon-search" 
              @click="GetAllDatas"
            ></vxe-button>
        </div>
        </template>
      </vxe-toolbar>  
      <!-- 表单 -->
      <vxe-table border ref="xTable1"
        :export-config="{}"
        :data="tableData"
        :loading="loading"
        align="center" 
        resizable
        show-footer
        :footer-method="footerMethod"
        :row-config="{isHover: true, isCurrent:true}"
        :edit-config="{trigger: 'click', mode: 'row'}"
        resizable 
        @cell-click="handleTableRow"
        @checkbox-change="selectChangeEvent"
        show-overflow>
        <vxe-column title="操作" width="180">
          <template #default="{ row }">           
            <el-button type='text'   title="查看内包" @click="GetInsideDatas(row)">
              查看内包
            </el-button>
            <el-button type='text'   title="查看Set码" @click="GetSETDatas(row)">
              查看Set码
            </el-button>
          </template> 
        </vxe-column>
        <vxe-column field="CBARCODE" title="包装条码" width="180"></vxe-column>
        <vxe-column field="CORDER_NO" title="工单号" width="150"></vxe-column>
        <vxe-column field="NCCUSTOMER_CODE" title="客户编码" width="80"></vxe-column>
        <vxe-column field="CSALES ORDER" title="销售订单" width="80"></vxe-column>
        <vxe-column field="CMO_LOT" title="批次号" width="70"></vxe-column>
        <vxe-column field="CITEM_NO" title="产品型号"  width="110"></vxe-column>
        <vxe-column field="CQTY" title="数量" width="58"></vxe-column>
        <vxe-column field="CCUSTOMER_MODEL" title="客户型号"  width="150"></vxe-column>
        <vxe-column field="CCUSTOMER_ITEM NO" title="客户料号" width="80"></vxe-column>
        <vxe-column field="PRINT_NAME" title="打印人"  width="80"></vxe-column>
        <vxe-column field="CPACKING_TIME" title="打印时间" width="160"></vxe-column>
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
     

      <!-- 查看内包弹窗 -->
    <vxe-modal v-model="showPackage" v-if="showPackage" width="100%" height="80%" title="查看内包">
      <template #default>  
        <vxe-table
          ref="table1"
          show-overflow
          auto-resize
          height="400"
          :row-config="{isHover: true, isCurrent:true, keyFiled: 'CPROCESS_ID'}"
          :radio-config="{labelField: 'CWC_NO', highlight: true}" 
          :data="tableData1">
          <vxe-column sortable field="CBARCODE" title="包装条码"></vxe-column>
          <vxe-column sortable field="CORDER_NO" title="工单号"></vxe-column>
          <vxe-column sortable field="NCCUSTOMER_CODE" title="客户编码"></vxe-column>
          <vxe-column sortable field="CSALES_ORDER" title="销售订单"></vxe-column>
          <vxe-column sortable field="CITEM NO" title="产品型号"></vxe-column>
          <vxe-column sortable field="CQTY" title="数量"></vxe-column>
          <vxe-column sortable field="CCUSTOMER_MODEL" title="客户型号"></vxe-column>
          <vxe-column sortable field="CCUSTOMER_ITEM_NO" title="客户料号"></vxe-column>
          <vxe-column sortable field="PRINT NAME" title="打印人"></vxe-column>
          <vxe-column sortable field="CPACKING_TIME" title="打印时间"></vxe-column>         
        </vxe-table>
      </template>
    </vxe-modal>

    <!-- 查看Set码弹窗 -->
    <vxe-modal v-model="showSet" v-if="showSet" width="100%" height="80%" title="查看内包">
      <template #default> 
        <vxe-table
          ref="table1"
          show-overflow
          auto-resize
          height="400"
          :row-config="{isHover: true, isCurrent:true, keyFiled: 'CPROCESS_ID'}"
          :radio-config="{labelField: 'CWC_NO', highlight: true}"
          :data="tableData2">
          <vxe-column sortable field="CBARCODE" title="SET码"></vxe-column>
          <vxe-column sortable field="CLOT ID" title="工单号"></vxe-column>
          <vxe-column sortable field="CITEM NO" title="产品型号"></vxe-column>
          <vxe-column sortable field="CITEM VERSION" title="版本号"></vxe-column>
          <vxe-column sortable field="CCUST_CODE" title="客户编码"></vxe-column>
          <vxe-column sortable field="CCYLE_CODE" title="周期"></vxe-column>
          <vxe-column sortable field="CCLEAR CODE" title="明码"></vxe-column>
         <vxe-column sortable field="CPACKING_TIME" title="打印时间"></vxe-column>       
        </vxe-table>
      </template>
    </vxe-modal>
    </div>
  </template>
  <script>
  import {
    GetAllDatas,
    GetInsideDatas,
    GetSETDatas
  } from "./Api";
  import moment from 'moment'
  import { getCookie } from "@/util/setStore";
  export default {
    name: "PackageInquiry",
    components: {},
    data() {
      return {
        showPackage:false,
        showSet:false,
        moment,
        loading:false,
        timer: "", //计时器
        keyword:'',
        orderNo:'',
        cardNo:'',
        model:'',
        dataValue:[],
        tableData:[],//存放所有包装信息
        tableData1:[],//存放内包信息
        tableData2:[],//存放SET码
        innerBox:'',
        outBox:'',
        pageParams: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 0,
        }, //分页
        GetAllPackageDatas:null, //客户编码
        condition:'',//关键字
        CTEMPLATE_NAME:{}, //关联部门
        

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
      this.setTimeValue()
      this.GetAllDatas()
    },
    mounted() {},
    methods: { 
          
            meanNum (list, field) {
              let count = 0
              list.forEach(item => {
                count += Number(item[field])
              })
              return count / list.length
            },
            sumNum (list, field) {
              console.log(list, field);
              let count = 0
              list.forEach(item => {
                count += Number(item[field])
              })
              return count
            },
            footerMethod ({ columns, data }) {
              return [
                columns.map((column, columnIndex) => {
                  if (columnIndex === 0) {
                    return '数量'
                  }
                  if (['CQTY'].includes(column.property)) {
                    return this.sumNum(data, column.property)
                  }

                  if (['OUTER_BOX'].includes(column.property)) {
                    return data.filter(item=> item.OUTER_BOX !== null && item.OUTER_BOX != '').length
                  }

                  if (['INNER_BOX'].includes(column.property)) {
                    return data.filter(item=> item.INNER_BOX !== null && item.INNER_BOX != '').length
                  }

                  return null
                })
              ]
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
        this.dataValue[0] = `${Y}-${M}-${D} `
        this.dataValue[1] = `${Y}-${M }-${D}`
      },
      //  查询全部包装信息
      GetAllDatas(){
            this.loading = true
            let params = {
              condition:this.condition,
              GetAllPackageDatas:this.GetAllPackageDatas,
              startTime:this.dataValue[0],
              endTime:this.dataValue[1],
              pageIndex:1,
              pageSize:10
            }
            GetAllDatas(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                    this.loading = false
                }
                this.loading = false
            })
        },       
      // 查询包内按钮 
      GetInsideDatas(row){
        this.showPackage =true;
        Object.assign( this.CTEMPLATE_NAME,row)
        console.log( this.CTEMPLATE_NAME);
            this.loading = true
            let params = {
              CID:this.CTEMPLATE_NAME.CID
            }
            GetInsideDatas(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData1 = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                    this.loading = false
                }
                this.loading = false
            })
            this.pageParams.currentPage = 1
        }, 
        //查询SET码
      GetSETDatas(row){
        this.showSet =true;
        Object.assign( this.CTEMPLATE_NAME,row)
        console.log( this.CTEMPLATE_NAME);
            this.loading = true
            let params = {CID:this.CTEMPLATE_NAME.CID}
            GetSETDatas(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData2 = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                    this.loading = false
                }
                this.loading = false
            })
            this.pageParams.currentPage = 1
        }, 
   
      //  分页
      pageChange(val) {
        this.loading = true;
        this.pageParams.currentPage = val.currentPage;
        this.pageParams.pageSize = val.pageSize;
        this.GetAllDatas();
      },
   
    },
  };
  </script>
  <style lang="scss">
  .packageCodeQuery {
    padding: 5px 10px 0px 10px;
    background: #fff;
    height: calc(100vh - 119px);
    .vxe-table--body-wrapper {
      height: calc(100vh - 345px);
    }
    .headerItem{
        display: flex; 
        justify-self: start;
        align-items: center;
        margin: 0 5px;
    }
  }

  
.packageCodeQuery1 {
    height: calc(100vh - 30px);
    .vxe-table--body-wrapper {
        height: calc(100vh - 125px);
    }
}
  </style>