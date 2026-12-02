
<!-- 钻咀修改 -->
<template lang="">
    <div class="DrillUpdate">

        <el-form label-position="left" label-width="100px" :model="modalForm" :rules="rules" ref="modalForm">
            <el-form-item label="钻咀条码:" prop="CBARCODE">
                <el-input v-model="modalForm.CBARCODE" ref="myInput" @keyup.native.enter="GetDrillBarcodeInfo"></el-input>
            </el-form-item>
            <el-form-item label="物料编码:">
                <span>{{modalForm.CITEM_NO}}</span>
            </el-form-item>
            <el-form-item label="物料名称:">
                <span>{{modalForm.CITEM_NAME}}</span>
            </el-form-item>
            <el-form-item label="供应商:">
                <el-input v-model="modalForm.CSUPPLIER_NAME" ref="input2" @keyup.native.enter="$refs.input3.select()"></el-input>
            </el-form-item>
            <el-form-item label="钻咀数量:" prop="CBALANCE_QTY">
                <el-input v-model="modalForm.CBALANCE_QTY" ref="input3" type="number" @keyup.native.enter="$refs.input4.select()"></el-input>
            </el-form-item>
            <el-form-item label="研磨次数:">
                <el-input v-model="modalForm.CGRIND_NUMBER" ref="input4" type="number"></el-input>
            </el-form-item>
            <el-form-item >
                <el-button @click="cancel('modalForm')">取消</el-button>
               <el-button type="primary" @click="submitForm('modalForm')">提交</el-button>
            </el-form-item>
        </el-form>
   

    </div>
  </template> 
  <script>
    import {
        GetDrillBarcodeInfo,
        AddChange
    } from "./Api";
    import moment from "moment";
    export default {
        name: "DrillUpdate",
        components: {
        
        },
        data() {
        return {
            moment,
            loading: false, //加载状态
            tableData: [], //
            barcode:'', //钻咀条码
            modalForm:{
                CBARCODE:'',
                CITEM_NO:'',
                CITEM_NAME:'',
                CSUPPLIER_NAME:'',
                CBALANCE_QTY:0,
                CGRIND_NUMBER:''
            },
            rules:{
                CBARCODE: [
                    { required: true, message: '钻咀条码不能为空', trigger: 'blur' },
                ],
                CBALANCE_QTY: [
                    { required: true, message: '钻咀数量', trigger: 'change' },
                    {
                        validator: (rule, value, callback) => {
                            if (value === 0) {
                            callback(new Error('钻咀数量装数量不能为0'));
                            } else {
                            callback();
                            }
                        },
                        trigger: 'blur',
                    }
                ],
            }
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
                GetDrillBarcodeInfo({barcode:this.modalForm.CBARCODE,type:'update'}).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.modalForm = JSON.parse(JSON.stringify(res.data.Datas))
                        this.$refs.input2.select()
                       
                    }else{
                        this.$message.error(res.data.Content)
                    }
                })
            },
            // 取消
            cancel(formName){
                this.$refs[formName].resetFields();
                this.modalForm = {
                    CBARCODE:'',
                    CITEM_NO:'',
                    CITEM_NAME:'',
                    CSUPPLIER_NAME:'',
                    CBALANCE_QTY:'',
                    CGRIND_NUMBER:''
                }
            },

            // 提交
            submitForm(formName){
                this.$refs[formName].validate((valid) => {
                if (valid) {
                    AddChange(this.modalForm).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.$message.success(res.data.Content)
                        this.cancel('modalForm')
                    }else{
                        this.$message.error(res.data.Content)
                    }
                })
                } else {
                    console.log('error submit!!');
                    return false;
                }
                });
          
            },


            // 报废按钮
            AddChange(){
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
                AddChange(data).then(res=>{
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
    .DrillUpdate {
        padding:5% 30%;
        background: #fff;
        margin: 10px;
        height: calc(100vh - 300px);
    
    }

    </style>
  