
<!-- 研磨完工 -->
<template lang="">
    <div class="DrillComplete">
        <div>
            <div style="display:flex;align-items:center;justify-content:center;margin:20px 0">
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

            <!-- <div style="display:flex;align-items:center;justify-content:center;margin:20px 0">
                <span>钻咀数量：</span>
                <el-input
                    placeholder="请输入钻咀数量"
                    v-model="drillNumber"
                    clearable
                    ref="myInput1"
                    style="width:40%"
                    type="number"
                >
                </el-input>
            </div> -->

            <div style="display:flex;align-items:center;justify-content:center">
                <span>货位编码：</span>
                <el-input
                    placeholder="请输入货位编码"
                    v-model="locationCode"
                    clearable
                    ref="myInput"
                    style="width:40%"
                >
                </el-input>
            </div>
        </div>
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex">
                    <el-button 
                      icon="el-icon-bell" 
                      type="primary" 
                      size="small" 
                      @click="AddGrind"
                    >
                  完工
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
            <vxe-column sortable field="CITEM_NO"  title="物料编码"> </vxe-column>
            <vxe-column sortable field="CITEM_NAME"  title="物料名称"> </vxe-column>
            <vxe-column sortable field="CSUPPLIER_NAME"  title="供应商"> </vxe-column>
            <vxe-column sortable field="CBALANCE_QTY"  title="钻咀数量" > </vxe-column>
            <vxe-column sortable field="CGRIND_NUMBER"  title="研磨次数" > </vxe-column>
           
        </vxe-table> 

    </div>
  </template> 
  <script>
    import {
        GetDrillBarcodeInfo,
        AddGrind
    } from "./Api";
    import moment from "moment";
    export default {
        name: "DrillComplete",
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
            drillNumber:0,
            locationCode:'', //货位编码
        };
        },
        computed:{
            
        },
        created() {
            this.$nextTick(() => {
              this.$refs.myInput.select();
            });
        },
        mounted() {
        },
        methods: {
            // 扫描条码
            GetDrillBarcodeInfo(){
                GetDrillBarcodeInfo({barcode:this.barcode,type:'complete'}).then(res=>{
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
       

            // 报废按钮
            AddGrind(){
                if(this.tableData.length == 0){
                    this.$message.error('请先选择钻咀条码')
                    return
                }
              
                let data = this.tableData.map(item=>{
                    return {
                        "CBARCODE": item.CBARCODE,
	                	"CQTY":item.CBALANCE_QTY,
                        "CLOCATION_SERIALNUMBER":this.locationCode, //货位编码
                    }
                })
                AddGrind(data).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.$message.success(res.data.Content)
                        this.tableData = []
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
    .DrillComplete {
        padding: 5px 10px 0px 10px;
        background: #fff;
        margin: 10px;
        height: calc(100vh - 133px);
        .vxe-table--body-wrapper {
            height: calc(100vh - 525px);
        }

    }

    </style>
  