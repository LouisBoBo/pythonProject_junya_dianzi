<template lang="">   
    <div class="excelImport">
        <!-- v-if="showExcelModal" -->
      <vxe-modal v-if="showExcelModal" v-model="showExcelModal" width="1200"  @close="close('form')" >
            <template #title>
                <span>导入模板</span>
            </template>
            <template #default>
                    <Input
                        type="file"
                        ref="excelRef"
                        accept="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                        @change="onChange"
                        class="excel"
                        style="display:none"
                    />
                    <div style="display:flex;justify-content: space-between">
                        <div style="display:flex">
                            <el-input v-model="filename" placeholder="请选择文件" />
                            <el-button 
                                style="background: #409EFF;color:#fff" slot="append" size="small" type="primary" 
                                @click="handleUpload"
                            >
                                选择并解析execl
                            </el-button> 

                            <span style="color:red">*</span>
                            <el-button size="small" type="primary" @click="DownloadFile">下载模板</el-button>
                        </div>
                        
                     
                    </div>
                    <div style="padding-top: 20px;height: 400px">
                        <vxe-table
                            border
                            resizable
                            show-overflow
                            ref="xTable"
                            align="center"
                            height="400"
                            :data="excelData"
                            :column-config="{ resizable: true }"
                            :row-config="{ isHover: true }"
                          >      
                            <vxe-column width="120" field="CINSPECTION_TIME" title="修改时间" ></vxe-column>
                            <vxe-column width="120" field="CCUSTOMER_NO" title="修改人员" ></vxe-column>
                            <vxe-column width="120" field="CITEM_NO" title="编码" ></vxe-column>
                            <vxe-column width="200" field="CIS_2MIL" title="名称" ></vxe-column>
                            <vxe-column width="120" field="CMIN_LINE_WIDTH" title="描述" ></vxe-column>
                        </vxe-table>

                    </div>

                    <div style="text-align:right;padding-top: 20px" >

                        <el-button @click="cancel('form')">取消</el-button>

                        <el-button type="primary" @click="submitForm('form')" :disabled="isDisabled">提交</el-button>

                    </div>

            </template>
     </vxe-modal>
    
    </div>
</template>
<script>
import Sortable from "sortablejs"
import XEUtils from "xe-utils";
import * as XLSX from "xlsx";
import {  } from '@/api/equipmentBrand'
export default {
  name: "excelImport",
  data() {
    return {
      editLoading:false,
      isDisabled:false,
      tableValue:[],
      frequency:{},

      inputValue:'',
      pageParams: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 10,
        },
      excelData: [], //导入弹窗的表格数据
      rules: {},
      filename: "", //选择的文件名
      CTEMPLATE_TYPE_ID: "", //导入弹窗中选择的模板类型
      CTEMPLATE_DESC: "", //导入弹窗中的模板描述
    
      freqOption:[], //项目频次
      showEdit1: false, //版本升级弹窗
      tableData1: [], //版本升级弹窗的表格数据
      form: {
        //版本升级弹窗中模板cid、模板名称、描述,变更说明
        CID: 0,
        CCHANGE_REMARK: "",
        CTEMPLATE_NAME: "",
        CTEMPLATE_DESC: "",
      },
      gegexlist: [], //正则表达式选项
    };
  },
  props:{
    showExcelModal:{
        type:Boolean,
        default:false
    }
  },

  // 当导入必填为空
  watch: {
    excelData: {
      deep: true,
      handler(newValue) {
        let emptyArr =  newValue.filter(item => (item.CTEMPLATE_ITEM_NAME==='' || item.CITEM_FREQ_PERIOD === '' || item.CINPUT_TYPE === ''))
        this.emptyValueRows = emptyArr.map(item => item.CSEQ)
      }
    }
  },

  mounted() {
    this.rowDrop();

    console.log(this.showExcelModal, 'mounted')
  },
  beforeDestroy() {
    if (this.sortable) {
      this.sortable.destroy();
    }
  },
  methods: {
      // 下载模板
      DownloadFile(){  
               DownloadFile({fileName:'AOI导入模板.xlsx'}).then(res=>{
                if(res.code == 200 && res.data.Success){                                
                        const fileName = 'AOI导入模板.xlsx'
                        const sampleArr = this.base64ToArrayBuffer(res.data.Datas); // 这里先调用base64ToArrayBuffer将base64转为二进制流                 
                       this.saveByteArray(fileName, sampleArr) // 然后将文件名称和数据流直接给到saveByteArray方法进行下载
                }else {
                   console.log(res);
                    this.$message.error(res.data.Content)
                }
              })
             
        },  
      // base64转换
      base64ToArrayBuffer(base64){
            var binaryString = window.atob(base64)
            var binaryLen = binaryString.length
            var bytes = new Uint8Array(binaryLen)
            for (var i = 0; i < binaryLen; i++) {
                var ascii = binaryString.charCodeAt(i)
                bytes[i] = ascii
            }
            return bytes
        },
        saveByteArray(reportName, byte){
            const link = document.createElement('a') // 创建a标签
                const blob = new Blob([byte], {
                type: 'application/vnd.ms-excel;charset=utf-8',
                }) // response就是接口返回的文件流
                const objectUrl = URL.createObjectURL(blob)
                link.href = objectUrl
                link.download = reportName
                link.click() // 下载文件
                URL.revokeObjectURL(objectUrl)
            },



    screenBtn(){
       this.editLoading = true
        let params = {
           Condition: this.inputValue
         }
         GetAllDataOptin(params).then(res=>{
           if(res.code == 200 && res.data.Success){
            console.log(res);
            this.tableValue = res.data.Datas
            // this.pageParams.totalResult = res.data.TotalRows
            this.editLoading = false      
           } else {
            this.$message.error(res.data.Content)
           }
           this.editLoading = false
         })
    },
   // 行拖动
   rowDrop() {
      this.$nextTick(() => {
        let xTable = this.$refs.xTable;
        this.sortable = Sortable.create(
          xTable.$el.querySelector(".body--wrapper>.vxe-table--body tbody"),
          {
            handle: ".vxe-body--row",
            animation: 150,
            onEnd: ({ newIndex, oldIndex }) => {
              this.excelData.splice(newIndex, 0, this.excelData.splice(oldIndex, 1)[0]);
              var newArray = this.excelData.slice(0);
              this.excelData = [];
              this.$nextTick(function () {
                this.excelData = newArray;
                this.excelData.forEach((item, index) => item.CSEQ = index + 1)
              }); 
            },
          }
        );
      });
    },
 

    // 关闭项目频次
    close2(){
      this.showValue = false
      this.loading = false
    },
    // 点击项目频次
    editFrequency(row){
     this.showValue = true
     this.frequency = row
     this.screenBtn()
    },

    // 关闭弹窗
    close(){
      this.$emit('showExcelModal',false)
    },
    //点击解析按钮可以转移到点击上传文件输入框
    handleUpload() {
      this.$refs["excelRef"].click();
    },
   //新增或编辑弹窗关闭
   cancel(){
     this.$emit('showExcelModal',false)
   },
    //上传文件被触发
    onChange(event) {
      this.excelData = [];
      // 获取文件对象
      const file = event.target.files[0];
      this.filename = file.name;
      // 读取文件内容
      this.readerExcel(file);
    },
    //读取本地上传的execl
    readerExcel(file) {
      const fileReader = new FileReader();

      // 以二进制的方式读取表格内容
      fileReader.readAsBinaryString(file);

      // 表格内容读取完成
      fileReader.onload = (event) => {
        try {
          const fileData = event.target.result;
          const workbook = XLSX.read(fileData, {
            type: "binary",
          });

          // 表格是有序列表，因此可以取多个 Sheet，这里取第一个 Sheet
          const wsname = workbook.SheetNames[0];
                // 将表格内容生成 json 数据
                /**** 
                header：1  表示生成二维数组（即一行一行的数据，与在execl中的行列对应）; 
                defval:null 表格空白格给默认值为null（值可任意给）
                ****/
          const sheetJson = XLSX.utils.sheet_to_json(workbook.Sheets[wsname], {
            header: 1,
            defval: null,
          });

      
          // 标准化 JSON 数据
          this.excelDataToJson(sheetJson);
        } catch (e) {
          return false;
        }
      };
    },

    // 标准化 导入execl JSON 数据
    excelDataToJson(sheetJson) {
      if (!sheetJson.length) return;
      // 将表格对应的文字转换为 key
      sheetJson.forEach((item, index) => {
        //导入的execl是前两行是模板名称和模板描述
        if (index > 0) {
        //   if (item[12].trim().includes("数字框")) {
        //     item[12] = 1;
        //   } else if (item[12].trim().includes("文本框")) {
        //     item[12] = 0;
        //   } else if (item[12].trim().includes("下拉框")) {
        //     item[12] = 4 ;
        //   } else if (item[12].trim().includes("可新增下拉框")) {
        //     item[12] = 5;
        //   } else if (item[12].trim().includes("多选下拉框")) {
        //     item[12] = 6;
        //   } else if (item[12].trim().includes("可新增多选下拉框")) {
        //     item[12] = 7;
        //   } else if (item[12].trim().includes("单选框")) {
        //     item[12] = 8;
        //   }

          //将读取的execl数据用字段存储
          this.excelData.push({
            CINSPECTION_TIME: item[0],  
            CCUSTOMER_NO: item[1], 
            CITEM_NO: item[2],
            CIS_2MIL: item[3], 
            CMIN_LINE_WIDTH: item[4],
            CINSPECTION_QTY: item[5],  
            CPASS_QTY: item[6], 
            CPASS_RATE: item[7], 
            CBLL2: item[8],  
            CCOPPER_RESIDUE: item[9], 
            COPEN_CIRCUIT: item[10], 
            CSHORT_CIRCUIT: item[11], 
            CNOTCH: item[12],
            CPOOR_ETCHING: item[13], 
            CEXPOSED_SUBSTR: item[14],  
            CPOORLY_COATED: item[15], 
            CPAD_BAD: item[16],  
            CEXPOSURE_BAD:item[17], 
            CPINHOLE:item[18], 
            CCONVEX_COPPER:item[19], 
            CSCRUB:item[20], 
            CFOLDING_PLATE:item[21], 
            CLINEAGE:item[22], 
            CRESIDUAL_GLUE:item[23], 
            CPOOR_EXPOSURE:item[24], 
            CDEFILM:item[25], 
            CUNDERPITCH:item[26], 
            CETCH_SCRUB:item[27], 
            CBURR:item[28], 
            COTHER:item[29], 
            CINSPECTION_USER:item[30], 
            CMO_LOT:item[31], 
            CPROCESS_NAME:item[32], 
            CLINE:item[33], 
            CIS_CAR:item[34],          
          });

        }
      });
    },
    //转换日期格式
    formatDate({ cellValue }) {
      return XEUtils.toDateString(cellValue, "yyyy-MM-dd HH:mm:ss");
    },
    //导入模板
    submitForm(formName) {
      if (!this.filename) {
        this.$message({
          message: "execl文件不能为空，请选择execl文件",
          type: "error",
        });
        return;
      }

      if (this.excelData.length > 0) {
        let bool = 0;
        let obj = {};
        try {
          this.excelData.forEach((item, index) => {
          
          });
        } catch (error) {}

        if (bool == 1) {
          this.$message({
            message: obj.message,
            type: "error",
          });
          return;
        } else {
        
          this.Import();
        }
      } else {
        this.$message({
          message: "模板中不存在项目",
          type: "error",
        });

        return;
      }
    },
    delRow(row){
      this.excelData = this.excelData.filter((item) => {
         return item.CSEQ != row.CSEQ
      });
    },
      //上传导入的模板信息
      Import(){
        this.isDisabled = true
            Import(this.excelData).then(res => {
                if (res.code == 200 && res.data.Success) {                
                    this.$message({
                        message: res.data.Content,
                        type: "success",
                    });
                    this.CTEMPLATE_NAME = ''
                 
                    this.$refs['excelRef'].value=''
                    this.excelData = []
                    this.filename = ''
                    this.$emit('showExcelModal',false)
                    this.$parent.GetPageData()
                } else {
                  this.$message.error(res.data.Content)
                }
               this.isDisabled = false
            })

        },
  },
};
</script>
<style lang="scss">
.excelImport {
  .vxe-table--render-default .vxe-body--column>.vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }
  .el-input-group__append{
    background-color:#409EFF
  }
}
</style>
