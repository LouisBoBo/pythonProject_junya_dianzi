
<!-- 钻咀报废 -->
<template lang="">
    <div class="Drillscrap">

        <div>
            <div style="display:flex;align-items:center;justify-content:center">
                <span>钻咀条码：</span>
                <el-input
                    placeholder="请输入钻咀条码"
                    v-model="barcode"
                    clearable
                    ref="myInput"
                    style="width:40%"
                    @keyup.native.enter="GetDrillBarcodeInfo"
                >
                </el-input>
            </div>

            <div style="display:flex;align-items:center;justify-content:center;margin:20px 0">
                <span>报废原因：</span>
                <el-select 
                    v-model="scrapReason" 
                    filterable 
                    clearable 
                    style="width:40%"
                    placeholder="请选择报废原因">
                    <el-option
                        v-for="(item,index) in reasonOptions"
                        :key="index"
                        :label="item.CDIC_NAME"
                        :value="item.CDIC_NAME">
                    </el-option>
                </el-select>
            </div>
        </div>
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex">
                    <el-button 
                      icon="el-icon-scissors" 
                      type="warning" 
                      size="small" 
                      @click="AddScrap"
                    >
                  报废
                    </el-button>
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
            <vxe-column sortable field="CBARCODE"  title="钻咀条码"> </vxe-column>
            <vxe-column sortable field="CBALANCE_QTY"  title="钻咀数量" > </vxe-column>
            <vxe-column sortable field="CGRIND_NUMBER" title="研磨次数"></vxe-column>
           
        </vxe-table> 

    </div>
  </template> 
  <script>
    import {
        GetDrillBarcodeInfo,
        GetDictionaryDatas,
        AddScrap
    } from "./Api";
    import moment from "moment";
    export default {
        name: "Drillscrap",
        components: {
        
        },
        data() {
        return {
            moment,
            loading: false, //加载状态
            tableData: [], //
            barcode:'', //钻咀条码
            scrapReason:'', //报废原因
            reasonOptions:[], 
        };
        },
        computed:{
            
        },
        created() {
            this.$nextTick(() => {
              this.$refs.myInput.select();
            });
            this.GetDictionaryDatas() //报废原因
        },
        mounted() {
        },
        methods: {
            // 扫描条码
            GetDrillBarcodeInfo(){
                GetDrillBarcodeInfo({barcode:this.barcode,type:'scrap'}).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        if(this.tableData.length > 0){
                            let arr = this.tableData.filter(item=>item.CBARCODE === res.data.Datas.CBARCODE)
                            if(arr.length > 0){
                                this.$message.error('请勿重复扫描条码！')
                                this.barcode = ''
                                return
                            }
                        }
                        this.tableData.push(res.data.Datas)
                        this.barcode = ''
                        this.$refs.myInput.select();
                    }else{
                        this.$message.error(res.data.Content)
                    }
                })
            },
       

            // 报废原因下拉框接口
            GetDictionaryDatas(){
                GetDictionaryDatas({parent:'DRILL_BIT_SCRAP'}).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.reasonOptions = res.data.Datas
                    }
                })
            },
       

            // 报废按钮
            AddScrap(){
                if(this.tableData.length == 0){
                    this.$message.error('请先扫描钻咀条码')
                    return
                }
                if(this.scrapReason == ''){
                    this.$message.error('请选择钻咀原因')
                    return
                }
                let data = this.tableData.map(item=>{
                    return {
                        "CBARCODE": item.CBARCODE,
	                	"CSCRAP_REASON":this.scrapReason
                    }
                })
                AddScrap(data).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.$message.success(res.data.Content)
                        this.tableData = []
                        this.scrapReason = ''
                    }else{
                        this.$message.error(res.data.Content)
                    }
                })

            },
        

            // 清空按钮
            reset(){
                this.tableData = []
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
    .Drillscrap {
        padding: 5px 10px 0px 10px;
        background: #fff;
        margin: 10px;
        height: calc(100vh - 133px);
        .vxe-table--body-wrapper {
            height: calc(100vh - 525px);
        }

    }

    </style>
  