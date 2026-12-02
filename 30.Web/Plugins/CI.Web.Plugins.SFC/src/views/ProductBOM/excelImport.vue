<template lang="">   
    <div class="excelImport">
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

                          <vxe-column field="CITEM_NO" title="产品编码" width="180"> </vxe-column>
                          <vxe-column field="CPORCESS_NO" title="工序编码" width="180"> </vxe-column>
                          <vxe-column field="CCHILD_NO" title="物料编码" width="150"></vxe-column>
                          <vxe-column field="CPOSITION" title="位置" width="130"></vxe-column>
                          <vxe-column field="CREPLACE_ITEM_1" title="替代料1" width="120"></vxe-column>
                          <vxe-column field="CREPLACE_ITEM_2" title="替代料2" width="120"></vxe-column>
                          <vxe-column field="CREPLACE_ITEM_3" title="替代料3" width="120"> </vxe-column>
                          <vxe-column field="CREPLACE_ITEM_4" title="替代料4" width="120"></vxe-column>
                          <vxe-column field="CREPLACE_ITEM_5" title="替代料5" width="120"></vxe-column>
                         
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
import XEUtils from "xe-utils";
import * as XLSX from "xlsx";
import { ImportItemBom,DownloadFile } from './Api'
export default {
  name: "excelImport",
  data() {
    return {
      editLoading:false,
      isDisabled:false,
      pageParams: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 10,
        },
      excelData: [], //导入弹窗的表格数据
      rules: {},
      filename: "", //选择的文件名
      showEdit1: false, //版本升级弹窗
      tableData1: [], //版本升级弹窗的表格数据
   
    };
  },
  props:{
    showExcelModal:{
        type:Boolean,
        default:false
    }
  },

 

  mounted() {
   
  },

  methods: {
      // 下载模板
      DownloadFile(){  
               DownloadFile({fileName:'产品BOM导入模板.xlsx'}).then(res=>{
                if(res.code == 200 && res.data.Success){                                
                        const fileName = '产品BOM导入模板.xlsx'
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
  
        
            //将读取的execl数据用字段存储
            this.excelData.push({
                    
              "CITEM_NO": item[0], /*产品编码*/
              "CPORCESS_NO": item[1], /*工序编码*/
              "CCHILD_NO":item[2], /*物料编码*/
              "CPOSITION":item[3], /*非必填*/
              "CREPLACE_ITEM_1": item[4], /*替代料1*/
              "CREPLACE_ITEM_2": item[5], /*替代料2*/
              "CREPLACE_ITEM_3":item[6], /*替代料3*/
              "CREPLACE_ITEM_4": item[7], /*替代料4*/
              "CREPLACE_ITEM_5": item[8], /*替代料5*/
                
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

            ImportItemBom(this.excelData).then(res => {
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
                    this.$parent.GetItemDatas()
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
