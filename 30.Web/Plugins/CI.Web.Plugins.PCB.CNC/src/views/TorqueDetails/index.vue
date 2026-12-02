
<!-- 夹头扭力详情 -->
<template lang="">
    <div class="TorqueDetails">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
          <template #tools>
               <div style="display:flex;align-items:center">
                   <div style="display:flex;align-items:center">
                        <span>关键词：</span>
                        <el-input
                            style="width: 180px; margin: 0 10px"
                            size="small"
                            clearable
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
                        type="info" 
                        @click="exportAllDataEvent" 
                        size="small" 
                        icon="el-icon-upload"
                    >导出</el-button>
              </div>
        </template>
        </vxe-toolbar>
        <div>

            <!-- 上面表单 -->
            <vxe-table 
                border 
                ref="xTable1" 
                :data="tableData"
                :loading="loading"
                :export-config="{}"
                resizable
                @cell-click="handleClick"
                :row-config="{isHover: true, isCurrent:true}"
                show-overflow
                align="center"
              >
              <vxe-column sortable field="CWC_NO"  title="设备编码"> </vxe-column>
              <vxe-column sortable field="CWC_NAME"  title="设备名称" > </vxe-column>
              <vxe-column sortable field="CUSER_CREATED" title="记录人"></vxe-column>
              <vxe-column sortable field="CSTANDARD_VALUE" title="标准值"></vxe-column>
              <!-- <vxe-column sortable field="CNumberofaxes" title="轴数" width="160"></vxe-column> -->
              <vxe-column sortable field="NUM" title="数量" width="160"></vxe-column>
              <vxe-column sortable field="CRESULT" title="测试结果" >
                <template #default="{row}">
                   <span :style="{color:row.CRESULT === '合格' ? 'green' : 'red'}">{{row.CRESULT}}</span>
                </template>
              </vxe-column>
           </vxe-table> 



            <!-- 下面表单 -->
           <vxe-table 
                border 
                ref="xTable1" 
                :data="tableData1"
                :loading="loading1"
                :export-config="{}"
                resizable
                height="250"
                :row-config="{isHover: true, isCurrent:true}"
                show-overflow
                align="center"
              >
              <vxe-column sortable field="CWC_NO"  title="设备编号" width="180"> </vxe-column>
              <!-- <vxe-column sortable field="CWC_NAME"  title="设备名称" width="140"> </vxe-column> -->
              <vxe-column sortable field="CSTANDARD_VALUE" title="标准值" width="130"></vxe-column>
              <vxe-column sortable field="CSP1" title="SP1" width="130"></vxe-column>
              <vxe-column sortable field="CSP2" title="SP2" width="130"></vxe-column>
              <vxe-column sortable field="CSP3" title="SP4" width="130"></vxe-column>
              <vxe-column sortable field="CSP4" title="SP4" width="130"></vxe-column>
              <vxe-column sortable field="CSP5" title="SP5" width="130"></vxe-column>
              <vxe-column sortable field="CSP6" title="SP6" width="130"></vxe-column>
              <vxe-column sortable field="CSP7" title="SP7" width="130"></vxe-column>
              <vxe-column sortable field="CSP8" title="SP8" width="130"></vxe-column>
              <vxe-column sortable field="CSP9" title="SP9" width="130"></vxe-column>
              <vxe-column sortable field="CSP10" title="SP10" width="130"></vxe-column>
              <vxe-column sortable field="CSP11" title="SP11" width="130"></vxe-column>
              <vxe-column sortable field="CSP12" title="SP12" width="130"></vxe-column>
              <vxe-column sortable field="CNumberofaxes" title="轴数" width="130"></vxe-column>
              <vxe-column sortable field="CUSER_CREATED" title="记录人" width="130"></vxe-column>
              <vxe-column sortable field="CDATETIME_CREATED" title="记录时间" width="160">
                <template #default="{row}">
                  <span>{{getTime(row.CDATETIME_CREATED)}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CRESULT" title="判定结果"width="150">
                <template #default="{row}">
                   <span :style="{color:row.CRESULT === '合格' ? 'green' : 'red'}">{{row.CRESULT}}</span>
                </template>
              </vxe-column>
              <vxe-column sortable field="CREMARK" title="备注"width="150"></vxe-column>
           </vxe-table> 
        </div>
    </div>
  </template> 
  <script>
    import {
        GetDrillTwistingForce
    } from "./Api";
    import moment from "moment";
    export default {
        name: "TorqueDetails",
        components: {
        
        },
        data() {
        return {
            moment,
            keywords:'',  //关键字
            dataValue:[],
            loading: false, //加载状态
            tableData: [], //上面表单
            tableData1:[], //下面表单
            loading1:false,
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
            this.GetAllData()
        },
        mounted() {
        },
        methods: {
            // 点击请求下图
            handleClick({row}){
                this.loading1 = true
                let params = {
                    condition:'',
                    startDt:this.getTime(this.dataValue[0]),
                    endDt:this.getTime(this.dataValue[1]),
                    wcNo:row.CWC_NO,
                }
                GetDrillTwistingForce(params).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.tableData1 = res.data.Datas
                        this.loading1 = false
                    }else {
                        this.$message.error(res.data.Content)
                    }
                })
            },
       
            // 查询按钮
            queryButton(){
                this.GetAllData()
            },

            // 清空
            reset(){
              this.keywords = ''
              this.tableData1 = []
              this.GetAllData()
            },
            // 获取列表数据
            GetAllData(){  
                this.loading = true 
                let params = {
                    condition:this.keywords,
                    startDt:this.getTime(this.dataValue[0]),
                    endDt:this.getTime(this.dataValue[1]),
                    wcNo:'',
                }
                GetDrillTwistingForce(params).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.tableData = res.data.Datas
                        this.loading = false
                    }else{
                        this.tableData = []
                        this.$message.error(res.data.Content)
                        this.loading = false
                    }
                })
            },

            // 导出
            exportAllDataEvent(){
                this.$refs.xTable1.exportData({
                    filename: '夹头扭力详情',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.tableData})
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
        },
    };
    </script>
    <style lang="scss">
    .TorqueDetails {
        padding: 5px 10px 0px 10px;
        background: #fff;
        margin: 10px;
        height: calc(100vh - 133px);
        .vxe-table--body-wrapper {
            height: calc(100vh - 525px);
        }

    }

    </style>
  