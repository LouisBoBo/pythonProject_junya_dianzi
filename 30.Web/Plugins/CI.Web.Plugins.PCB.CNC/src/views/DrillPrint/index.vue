<!-- 钻咀条码生成 -->
<template>
    <div class="DrillPrint">
      
           <!-- 物料条码弹窗 -->
           <itemModal
                :showItemModal="showItemModal"
                @showItemModal="showItemModal = false"
                @postItemData="getmaterialData"
                ref="itemData"
           ></itemModal>

           <!-- 供应商名称弹窗 -->
           <supplierModal
                :showsupplierModal="showsupplierModal"
                @showsupplierModal="showsupplierModal = false"
                @postsupplierData="getsupplierData"
                ref="supplierData"
           ></supplierModal>

           <!-- 货位条码弹窗显示 -->
           <locationModal
                :showlocationModal="showlocationModal"
                @showlocationModal="showlocationModal = false"
                @postlocationData="getlocationData"
                ref="locationData"
           ></locationModal>
       
        <el-form ref="form" style="background: #fff;padding: 10px" :model="form" :rules="rules" label-width="120px">
           
            <el-row>
                <el-col :span="8">
                    <el-form-item label="物料编码:" prop="materialCode">
                        <el-input 
                        v-model="form.materialCode" 
                        suffix-icon="el-icon-search"
                        @focus="getmaterial"
                        ></el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="8">
                    <el-form-item label="本厂名称:">
                        <span>{{ form.factoryName }}</span>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="8">
                    <el-form-item label="供应商编号:" prop="supplierCode">
                        <el-input 
                        v-model="form.supplierCode" 
                        suffix-icon="el-icon-search"
                        @focus="getsupplier"></el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="8">
                    <el-form-item label="供应商名称:">
                        <span>{{ form.supplierName }}</span>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="8">
                    <el-form-item label="批次号:">
                        <el-input v-model="form.batchNumber" ></el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="8">
                    <el-form-item label="钻咀直径:" prop="drillDiameter">
                        <el-input v-model="form.drillDiameter" type="number"></el-input>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="8">
                    <el-form-item label="钻咀长度:">
                        <el-input v-model="form.drillLength" type="number"></el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="8">
                    <el-form-item label="是否镀膜:">
                        <el-checkbox v-model="form.coated"></el-checkbox>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="8">
                    <el-form-item label="最小包装数量:" prop="minPackage">
                        <el-input v-model="form.minPackage" type="number"></el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="8">
                    <el-form-item label="钻咀总数:" prop="drillTotol">
                        <el-input  type="number" v-model="form.drillTotol" min="0"></el-input>
                    </el-form-item>
                </el-col>
              
            </el-row>
            <el-row>
                <el-col :span="8">
                    <el-form-item label="研磨次数:">
                        <el-input v-model="form.Grinding" type="number"></el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="8">
                    <el-form-item label="生产日期:">
                        <el-date-picker
                        v-model="form.dateTime"
                        type="date"
                        placeholder="选择日期">
                        </el-date-picker>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
            </el-row>
            <el-row>
                <el-col :span="8">
                    <el-form-item label="货位条码:">
                        <div style="display: flex;">
                            <el-input 
                            v-model="form.locationBarcode"
                            @focus="getlocation" 
                            suffix-icon="el-icon-search"
                            style="margin-right: 10px;"
                           ></el-input>
                            <el-checkbox v-model="form.warehouse">是否自动入库</el-checkbox>
                        </div>
                    </el-form-item>
                </el-col>
                <el-col :span="8">
                    <el-form-item label="备注:">
                        <el-input type="textarea" v-model="form.remark"></el-input>
                    </el-form-item>
                </el-col>
              
            </el-row>
            <el-row>
                <el-form-item >
                    <el-col :span="8">
                        <el-button 
                        @click="comboxDrillPrint('form')" 
                        type="primary" 
                        icon="el-icon-printer"
                        size="small"
                        >打印入库</el-button>
                </el-col>
                </el-form-item>
            </el-row>
        </el-form>




        <el-card class="box-card">
           
            <vxe-table
                border
                resizable
                show-overflow
                ref="xTable"
                align="center"
                :data="tableData"
                :row-config="{isHover: true, isCurrent:true}"
                :column-config="{ resizable: true }"
                >    

                <vxe-column sortable  field="CBARCODE" title="钻咀条码" ></vxe-column>
                <vxe-column sortable  field="CITEM_NO" title="物料编码" ></vxe-column>
                <vxe-column sortable  field="CITEM_NAME" title="物料名称" ></vxe-column>
                <vxe-column sortable  field="CSUPPLIER_NAME" title="供应商名称" ></vxe-column>
                <vxe-column sortable  field="CQTY" title="条码数量" ></vxe-column>
                <vxe-column sortable  field="CLOT_NO" title="批次号" ></vxe-column>
                <vxe-column sortable  field="CDIAMETER" title="钻咀直径" ></vxe-column>
                <vxe-column sortable  field="CDRILLLENGTH" title="钻咀长度" ></vxe-column>
                <vxe-column sortable  field="CGRIND_NUMBER" title="研磨次数" ></vxe-column>
            </vxe-table>
        </el-card>


    </div>
</template>

<script>
    import { SaveDrillBarcode,GetTemplateByCode } from "./Api";
    import moment from 'moment'
    import itemModal from '@/views/DrillPrint/itemModal'
    import supplierModal from '@/views/DrillPrint/supplierModal'
    import locationModal from '@/views/DrillPrint/locationModal'
    import { hiprint,defaultElementTypeProvider,autoConnect } from 'vue-plugin-hiprint'
    export default {
        name: 'DrillPrint',
        components: {
            itemModal,
            supplierModal,
            locationModal
        },
        data(){
            return {
                moment,
                showItemModal:false, //物料条码弹窗显示
                showsupplierModal:false, //供应商弹窗显示
                showlocationModal:false, //货位条码弹窗显示
                tableData:[],
                form:{
                    CITEM_ID:'', //物料ID
                    materialCode:'', //物料编码
                    factoryName:'', //本厂名称
                    supplierCode:'', //供应商编号
                    CSUPPLIER_ID:'', //供应商ID
                    supplierName:'', //供应商名称
                    batchNumber:'', //批次号
                    drillDiameter:0, //钻咀直径
                    drillLength:0, //钻咀长度
                    coated:false,//是否镀膜
                    minPackage:0,
                    drillTotol:0, //钻咀总数
                    Grinding:0, //研磨次数
                    dateTime:moment().format('YYYY-MM-DD'),
                    locationBarcode:'',// 货位条码
                    CLOC_ID:0, //货位条码ID
                    warehouse:"", //是否自动入库
                    remark:'', //备注
                },
                rules: {
                    materialCode: [
                        { required: true, message: '请选择物料编码', trigger: 'blur' },
                    ],
                    supplierCode: [
                        { required: true, message: '请选择供应商编号', trigger: 'blur' }
                    ],
                    minPackage:[  { required: true, message: '最小包装数量不能为空', trigger: 'blur' },
                    {
                        validator: (rule, value, callback) => {
                            if (value === 0) {
                            callback(new Error('最小包装数量不能为0'));
                            } else {
                            callback();
                            }
                        },
                        trigger: 'blur',
                        },
                    ],
                    drillDiameter:[  { required: true, message: '钻咀直径不能为空', trigger: 'blur' },
                    {
                        validator: (rule, value, callback) => {
                            if (value === 0) {
                            callback(new Error('钻咀直径数量不能为0'));
                            } else {
                            callback();
                            }
                        },
                        trigger: 'blur',
                        },
                    ],
                    drillTotol:[  { required: true, message: '钻咀总数不能为空', trigger: 'blur' },
                    {
                        validator: (rule, value, callback) => {
                            if (value === 0) {
                            callback(new Error('钻咀总数数量不能为0'));
                            } else {
                            callback();
                            }
                        },
                        trigger: 'blur',
                        },
                    ],
                  
                },
               
            }
        },
        mounted(){
             // 初始化 provider
            autoConnect()
            hiprint.init({
                providers: [defaultElementTypeProvider()]
            })
        
        },
        computed: {

        },
        methods: {
            validateUsername(){

            },

            // 选择物料条码
            getmaterial(){
                this.showItemModal = true
                this.$refs.itemData.GetMaterialDatas()
            },

            // 选择供应商
            getsupplier(){
                this.showsupplierModal = true
                this.$refs.supplierData.GetSupplierDatas()
            },

            // 选择货位条码
            getlocation(){
                this.showlocationModal = true
                this.$refs.locationData.GetDrillLocationDatas()
            },

            // 接受物料条码弹窗数据
            getmaterialData(data){
                this.$set(this.form,'factoryName', data.CITEM_NAME)
                this.$set(this.form,'materialCode', data.CITEM_NO)
                this.$set(this.form,'CITEM_ID', data.CITEM_ID)
                this.showItemModal = false
            },
            // 接收货位条码数据
            getlocationData(data){
                this.$set(this.form,'locationBarcode', data.CLOCATION_SERIALNUMBER)
                this.$set(this.form,'CLOC_ID', data.CLOC_ID)
                this.showlocationModal = false
            },

            // 供应商名称
            getsupplierData(data){
              this.$set(this.form,'supplierName', data.CSUPPLIER_NAME)
              this.$set(this.form,'supplierCode', data.CSUPPLIER_NO)
              this.$set(this.form,'CSUPPLIER_ID', data.CSUPPLIER_ID) 
              this.showsupplierModal = false  
            },
            getTime(date) {
                  if (date == null) {
                    return;
                  }
                  var dateString = new Date(date);
                  // 注意js里面的getMonth是从0开始的
                let H = dateString.getHours() < 10 ? '0'+ dateString.getHours() : dateString.getHours()
                let M =  dateString.getMinutes() < 10 ? '0' + dateString.getMinutes() : dateString.getMinutes()
                let S =  dateString.getSeconds() < 10 ? '0' + dateString.getSeconds() : dateString.getSeconds()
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
         
            confirm(){
           
            },
          
            Enter(){
                this.GetAllPo()
            },
            onSubmit(){
                this.GetAllPo()
            },
            reset(){
                this.tableDataShow = []
                this.showname = ''
                this.pagObj.currentPage = 1
                this.pagObj.pageSize = 10
                this.pagObj.totalResult = 0
                this.GetAllPo()
            },

            comboxDrillPrint(formName){
                this.$refs[formName].validate((valid) => {
                    if (valid) {
                        let data = {
                            "CITEM_ID":this.form.CITEM_ID, /*物料ID*/
                            "CSUPPLIER_ID": this.form.CSUPPLIER_ID, /*供应商ID*/
                            "CLOT_NO": this.form.batchNumber,
                            "CDIAMETER":this.form.drillDiameter, /*钻咀直径*/
                            "CDRILLLENGTH":this.form.drillLength, /*钻咀长度*/
                            "CDM_CHECKED": this.form.coated, /*是否镀膜*/
                            "CQTY": this.form.minPackage, /*最小包装数量*/
                            "CPRINT_QTY": this.form.drillTotol, /*钻咀总数*/
                            "CGRIND_NUMBER": this.form.Grinding, /*研磨次数*/
                            "CPRODUCTION_DATETIME":this.form.dateTime, /*生产日期：默认当天*/
                            "CLOC_ID": this.form.CLOC_ID, /*货位条码ID，没有传0*/
                            "CREMARK":this.form.remark
                        }
                        SaveDrillBarcode(data).then(res=>{
                            if(res.code == 200 && res.data.Success){
                                this.$message.success(res.data.Content)
                                this.tableData = res.data.Datas
                                setTimeout(() => {
                                   this.GetTemplateByCode(res.data.Datas)
                                }, 800);
                                this.form = {
                                    CITEM_ID:'', //物料ID
                                    materialCode:'', //物料编码
                                    factoryName:'', //本厂名称
                                    supplierCode:'', //供应商编号
                                    CSUPPLIER_ID:'', //供应商ID
                                    supplierName:'', //供应商名称
                                    batchNumber:'', //批次号
                                    drillDiameter:'', //钻咀直径
                                    drillLength:'', //钻咀长度
                                    coated:false,//是否镀膜
                                    minPackage:0,
                                    drillTotol:0, //钻咀总数
                                    Grinding:0, //研磨次数
                                    dateTime:moment().format('YYYY-MM-DD'),
                                    locationBarcode:'',// 货位条码
                                    CLOC_ID:0, //货位条码ID
                                    warehouse:"", //是否自动入库
                                    remark:'', //备注
                                }
                            } else {
                                this.$message.error(res.data.Content)
                            }
                        })
                    } else {
                        console.log('error submit!!');
                        return false;
                    }
                    });                                                        
            },



            GetTemplateByCode(records){
                let param ={
                    code: 'DRILL_PRINTING'
                }
                GetTemplateByCode(param).then(res => {
                  console.log(res);
                    if(res?.data?.Success){
                        let data = JSON.parse(res.data.Datas.CCONTENT)
                        if(data.panels[0].printElements.length > 0){
                            data.panels[0].printElements.map(item => {
                                if(item.options?.field){
                                    item.options.field = item.options.field.replace(/%/g,'')
                                }
                               
                                return item
                            })
                        }
                        // 创建模板对象 详见 "模板" 文档
                        let hiprintTemplate = new hiprint.PrintTemplate({ template: data });
                        hiprint.print2({
                            templates: [
                                { template: hiprintTemplate, data: records },
                            ],
                    
                        });
                    } else {
                        this.$message({
                            message: res.data.Content,
                            type: "error",
                        });
                    }
                })
            },
        
            print(data){
                console.log(this.template);
                let arr = [] //物料
                let brr = [] //包装
                data.forEach(element => {
                    element.CPRODUCTION_DATETIME = new Date(element.CPRODUCTION_DATETIME).getFullYear() + '-' +
                            (new Date(element.CPRODUCTION_DATETIME).getMonth()+1) + '-' + new Date(element.CPRODUCTION_DATETIME).getDate()
                    element.CEXPIRATION_TIME = new Date(element.CEXPIRATION_TIME).getFullYear() + '-' +
                            (new Date(element.CEXPIRATION_TIME).getMonth()+1) + '-' + new Date(element.CEXPIRATION_TIME).getDate()
                    if(element.CIS_BARCODE_TYPE == 'item'){
                        arr.push(element)
                    } else {
                        brr.push(element)
                    }
                });
                // 创建模板对象 详见 "模板" 文档
                let hiprintTemplate = new hiprint.PrintTemplate({ template: this.template });
                let hiprintTemplate1 = new hiprint.PrintTemplate({ template: this.template1 });
            
                if(this.form.bool){
                    hiprint.print2({
                        templates: [
                            { template: hiprintTemplate, data: arr },
                            { template: hiprintTemplate1, data: brr },
                        ],
                        
                    });
                    return
                }
                hiprint.print2({
                    templates: [
                        { template: hiprintTemplate, data: arr },
                    ],
                    
                },
                (data) => {
                    console.log('printSuccess', data)
                    this.$message({
                        message: data,
                        type: "success",
                    });
                }, (e) => {
                    console.log('printError', e)
                    this.$message({
                        message: e,
                        type: "error",
                    });
                }
                );

            }
        }
    }
</script>

<style lang="scss">
.DrillPrint {
    padding: 5px 10px 0px 10px;
    background: #fff;
    // height: calc(100vh - 175px);
    .vxe-table--body-wrapper {
        height: calc(100vh - 285px);
    }
}
</style>