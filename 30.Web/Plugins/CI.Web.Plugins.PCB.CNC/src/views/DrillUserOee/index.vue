
<!-- 值机员稼动率 -->
<template lang="">
    <div class="DrillUserOee">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
          <template #tools>
               <div style="display:flex;align-items:center">
                    <div>
                        <span>班次：</span>
                        <el-select 
                            size="small"
                            v-model="classes" 
                            clearable 
                            placeholder="请选择班次">
                            <el-option
                            v-for="item in classValue"
                            :key="item.value"
                            :label="item.label"
                            :value="item.value">
                            </el-option>
                        </el-select>
                    </div>
                   <div style="display:flex;align-items:center;margin:0 15px">
                        <span>时间：</span>
                        <el-date-picker
                            size="small"
                            v-model="dataTime"
                            format="yyyy-MM-dd"
                            type="date"
                            placeholder="选择日期">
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
           <vxe-table 
                border 
                ref="xTable1" 
                :data="tableData"
                :loading="loading"
                :export-config="{}"
                resizable
                :row-config="{isHover: true, isCurrent:true}"
                show-overflow
                :span-method="mergeRowMethod"
                align="center"
              >
              <vxe-column sortable field="CNUMBER"  title="排名" width="100"> </vxe-column>
              <vxe-column sortable field="CUSER_NAME" title="员工账号" width="180"></vxe-column>
              <vxe-column sortable field="CDISPLAY_NAME" title="员工姓名" width="180"></vxe-column>
              <vxe-column sortable field="COEE" title="稼动率(%)" width="150"></vxe-column>
              <vxe-column sortable field="CWC_NO" title="设备编号" ></vxe-column>
              <vxe-column sortable field="CWC_NAME" title="设备名称" ></vxe-column>
              <vxe-column sortable field="COEE_WC" title="设备稼动率(%)" width="150"></vxe-column>
           
           </vxe-table> 
    </div>
  </template> 
  <script>
    import {
        GetDrillUserOee
    } from "./Api";
    import moment from "moment";
    export default {
        name: "DrillUserOee",
        components: {
        
        },
        data() {
        return {
            moment,
            keywords:'',  //关键字
            dataValue:[],
            loading: false, //加载状态
            tableData: [], //上面表单
            dataTime:moment().format('YYYY-MM-DD'),
            classes:'', //班次
            classValue:[{
                value:'',
                label:'全天'
            },{
                value:'A',
                label:'白班'
            },{
                value:'B',
                label:'晚班'
            }],
        };
        },
        computed:{
        
        },
        created() {
            this.GetDrillUserOee()
        },
        mounted() {
        },
        methods: {

           // 通用行合并函数（将相同多列数据合并为一行）
           mergeRowMethod ({ row, _rowIndex, column, visibleData }) {
              const fields = ['CNUMBER','CUSER_NAME','CDISPLAY_NAME','COEE']
              const cellValue = row[column.property]
              if (cellValue && fields.includes(column.property)) {
                const prevRow = visibleData[_rowIndex - 1]
                let nextRow = visibleData[_rowIndex + 1]
                if (prevRow && prevRow[column.property] === cellValue) {
                  return { rowspan: 0, colspan: 0 }
                } else {
                  let countRowspan = 1
                  while (nextRow && nextRow[column.property] === cellValue) {
                    nextRow = visibleData[++countRowspan + _rowIndex]
                  }
                  if (countRowspan > 1) {
                    return { rowspan: countRowspan, colspan: 1 }
                  }
                }
              }
            },
            // 获取表单数据
            GetDrillUserOee(){
                this.loading = true
                let params = {
                    wcNo:'ZK',
                    date:moment(this.dataTime).format('YYYY-MM-DD') ,
                    shiftNo:this.classes
                }
                GetDrillUserOee(params).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.tableData = res.data.Datas
                        this.loading = false
                    }else {
                        this.$message.error(res.data.Content)
                    }
                })
            },
         
            // 查询按钮
            queryButton(){
                this.GetDrillUserOee()
            },

            // 清空
            reset(){
             this.classes = ''
             this.dataTime = moment().format('YYYY-MM-DD')
             this.GetDrillUserOee()
            },
        
            // 导出
            exportAllDataEvent(){
                this.$refs.xTable1.exportData({
                    filename: '值机员稼动率',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.tableData})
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
    .DrillUserOee {
        padding: 5px 10px 0px 10px;
        background: #fff;
        margin: 10px;
        height: calc(100vh - 133px);
        .vxe-table--body-wrapper {
            height: calc(100vh - 245px);
        }

    }

    </style>
  