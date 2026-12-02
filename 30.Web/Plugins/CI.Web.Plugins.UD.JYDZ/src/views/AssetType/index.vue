<template>
  <!-- WIP查询 -->
  <div class="AssetType">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <vxe-form :data="formData" title-align="right" title-colon>
          <vxe-form-item title="关键字" field="condition" :item-render="{}">
            <template #default="{ data }">
              <vxe-input v-model="data.condition" size='mini' placeholder="请输入工单/型号/pnl码" clearable></vxe-input>
            </template>
          </vxe-form-item>
          <vxe-form-item :item-render="{}" style="padding-right: 0;">
            <template #default="{ data }">
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
              <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="addProject">新增</vxe-button>
              <vxe-button size="small" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
              <!-- <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">手工同步</vxe-button> -->
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>
    <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
      :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
      <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
      <vxe-column field="CEQUIPMENT_MODEL_CODE" min-width="120" title="编码">
      </vxe-column>
      <vxe-column field="CEQUIPMENT_MODEL_NAME" min-width="120" title="名称"></vxe-column>
      <vxe-column field="CEQUIPMENT_MODEL_DESC" min-width="120" title="描述">
      </vxe-column>
      <vxe-column field="CEQUIPMENT_TYPE_NAME" width="120" title="设备类型">
      </vxe-column>
      <vxe-column field="CBRAND_NAME" min-width="100" title="品牌"></vxe-column>
      <vxe-column field="CSTATUS" min-width="100" title="状态">
        <template #default="{ row }">
          <el-switch v-model="row.CSTATUS" @change="change(row)" :active-value="1" :inactive-value="0" >
          </el-switch>
        </template>
      </vxe-column>
      <vxe-column  min-width="100" title="操作">
        <template #default="{ row }">
          <vxe-button status="primary" type="text" size="mini" icon="el-icon-edit" @click="edit(row)">编辑</vxe-button>
          <vxe-button status="primary" type="text" size="mini" @click="viewImage(row)">查看图片</vxe-button>
        </template>
      </vxe-column>

    </vxe-table>
    <vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="[
          'PrevJump',
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'NextJump',
          'Sizes',
          'FullJump',
          'Total',
        ]">
    </vxe-pager>

    <vxe-modal v-model="showEdit" width="600" @close="cancel('form')">
      <template #title>
        <span>{{ title1 }}</span>
      </template>
      <template #default>
        <el-form style="margin: 10px 20px 10px 20px; flex: 1" size="small" class="el_form" :rules="rules" ref="form"
          :model="form" label-width="100px">
          <el-form-item label="编码" prop="CEQUIPMENT_MODEL_CODE">
            <el-input v-model="form.CEQUIPMENT_MODEL_CODE" placeholder="请输入编码"></el-input>
          </el-form-item>
          <el-form-item label="名称" prop="CEQUIPMENT_MODEL_NAME">
            <el-input v-model="form.CEQUIPMENT_MODEL_NAME" placeholder="请输入名称"></el-input>
          </el-form-item>
          <el-form-item label="描述" prop="CEQUIPMENT_MODEL_DESC">
            <el-input type="textarea"  :rows="3" v-model="form.CEQUIPMENT_MODEL_DESC" placeholder="请输入描述"></el-input>
          </el-form-item>

          <el-form-item label="类型" prop="CEQUIPMENT_TYPE_NAME">
            <el-input suffix-icon="el-icon-search" @focus="focus('选择类型')" size="mini" v-model="form.CEQUIPMENT_TYPE_NAME"
              placeholder="请选择类型">
            </el-input>
          </el-form-item>
          <el-form-item label="品牌" prop="CEQUIPMENT_BRAND_NAME">
            <el-input suffix-icon="el-icon-search" @focus="focus1('选择品牌')" size="mini" v-model="form.CEQUIPMENT_BRAND_NAME"
              placeholder="请选择品牌">
            </el-input>
          </el-form-item>
          <el-form-item label="状态" prop="CSTATUS">
            <el-switch v-model="form.CSTATUS" :active-value="1" :inactive-value="0" >
            </el-switch>
          </el-form-item>
          <el-form-item label="照片" prop="CSTATUS">
            <el-upload
                     action="#"
                      list-type="picture-card"
                      accept="image/*"
                      :show-file-list="true"
                      :file-list="fileList"
                      :on-change="handleChange"
                      :httpRequest="(e) => httpRequest4(e)"
                      :on-preview="handlePictureCardPreview"
                      :on-remove="handleRemove">
                      <i class="el-icon-plus"></i>
                  </el-upload>
                  <el-dialog :visible.sync="dialogVisible">
                    <img width="100%" :src="dialogImageUrl" alt="">
                  </el-dialog>
          </el-form-item>
          <el-form-item>
            <div style="text-align: right">
              <el-button @click="cancel('form')">取消</el-button>
              <el-button type="primary" @click="submitForm('form')">确定</el-button>
            </div>
          </el-form-item>
        </el-form>
      </template>
    </vxe-modal>
    <vxe-modal v-model="showEdit1" width="800" @close="close1('form')">
      <template #1>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <span>关键字：</span>
        <el-input style="width: 180px; margin: 0 10px" size="mini" v-model="keyword" placeholder="请输入关键字查询"
          @keyup.enter.native="onSubmit1" />
        <el-button size="mini" type="primary" content="查询" icon="el-icon-search" @click="onSubmit1">查询</el-button>
        <vxe-table style='margin-top:10px' border ref="xTable3" :loading='loading1' :data="tableData1" height='400'
          keep-source :column-config="{ resizable: true }" show-overflow
          :row-config="{ isCurrent: true, isHover: true }">
          <vxe-column sortable type="radio" width="60"></vxe-column>
          <vxe-column sortable title="编号" v-if="title == '选择类型'" field="CEQUIPMENT_TYPE_CODE"></vxe-column>
          <vxe-column sortable title="名称" v-if="title == '选择类型'" field="CEQUIPMENT_TYPE_NAME"></vxe-column>
          <vxe-column sortable title="编号" v-if="title == '选择品牌'" field="CBRAND_CODE"></vxe-column>
          <vxe-column sortable title="名称" v-if="title == '选择品牌'" field="CBRAND_DESC"></vxe-column>
        </vxe-table>
        <!-- 分页 -->
        <br />
        <vxe-pager align="right" size="small" @page-change="pageChange1" :current-page.sync="pageParams1.currentPage"
          :page-size.sync="pageParams1.pageSize" :total="pageParams1.totalResult" :layouts="[
          'PrevJump',
          'PrevPage',
          'JumpNumber',
          'NextPage',
          'NextJump',
          'Sizes',
          'FullJump',
          'Total',
        ]">
        </vxe-pager>
        <div style='text-align:right;margin-top:10px'>
          <el-button size='small' @click='showEdit1 = false'>取消</el-button>
          <el-button size='small' type='primary' @click='onok'>确定</el-button>
        </div>
      </template>
    </vxe-modal>
    <!-- 图片弹窗 -->
    <vxe-modal
                title="查看图片详情"
                v-model="showImgeModal"
                width="800" 
                height="550">
                <template #default>
                  <div style="display:flex;">
                    <el-image
                      style="width: calc(100% - 1.1em);margin-left: 1.1em;"
                      :src="imageValue"
                      :preview-src-list="[imageValue]"
                      >
                    </el-image>
                  </div>   
                </template>
          </vxe-modal>
  </div>
</template>
<script>
import {
  GetAllPrinters,
  GetAll_EAM_EquipMentData,
  GetPnlCodeDetail,
  Page,
  UploadImages,
  AddEAM_EquipMentData,
  UpdateEAM_EquipMentData,
} from "./Api";
import viewDetails from "@/components/viewDetails/index.vue";
export default {
  name: "AssetType",
  components: {
    viewDetails,
  },
  data() {
    return {
      condition: "",
      keyword: "",
      loading: true, //表格加载中
      loading1: true, //表格加载中

      imageList:{},
      fileList:[],
      dialogImageUrl: '',
      dialogVisible: false,
      showImgeModal:false,


      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
      columnList: [], //搜索框
      title: "",
      title1: "",
      showEdit: false,
      showEdit1: false,
      imageValue: "",
      formData: {
        "condition": ""//查询关键字
      },
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      rules: {
        CEQUIPMENT_MODEL_CODE: [{ required: true, message: "请输入", trigger: "change" }],
        CEQUIPMENT_MODEL_NAME: [{ required: true, message: "请输入", trigger: "change" }],
        CEQUIPMENT_BRAND_NAME: [{ required: true, message: "请输入", trigger: "change" }],
        CEQUIPMENT_TYPE_NAME: [{ required: true, message: "请输入", trigger: "change" }],
      },
      form: {
        // 资产编号
        CEQUIPMENT_MODEL_CODE: '',
        // 资产名称
        CEQUIPMENT_MODEL_NAME: '',
        // 资产描述
        CEQUIPMENT_MODEL_DESC: '',
        // 设备品牌ID
        CEQUIPMENT_BRAND_ID: "",
        CEQUIPMENT_BRAND_NAME: "",
        // 是否适用所有产品
        CIS_ALL: '',
        // 关联方式
        CLNK_WAY: 1,
        // 资产图片地址
        CIMAGE_PATH: '',
        // 资产类型ID
        CEQUIPMENT_TYPE: "",
        CEQUIPMENT_TYPE_NAME: "",
        // 状态 0 启用  1 禁用
        CSTATUS: 0
      },
    };
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.GetAll_EAM_EquipMentData()
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
   
   
    edit(row) {
      this.title1 = '编辑'
      this.form ={...row}
      this.form.CEQUIPMENT_BRAND_NAME=row.CBRAND_NAME
      this.form.CEQUIPMENT_TYPE=row.CEQUIPMENT_TYPE_ID
      if(this.form.CIMAGE_PATH){
        this.imageList={
          ImagePath:row.CIMAGE_PATH
        }
        this.fileList=[{url:row.CIMAGE_PATH}]
      }
      this.showEdit = true
      // this.form = JSON.parse(JSON.stringify(row))
      // this.showEdit = true;
    },
    exportAllDataEvent() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        ...this.formData,
        PageIndex: 1,
        PageSize: this.pageParams.totalResult
      };
      GetAll_EAM_EquipMentData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.length) {
            res.data.Datas.forEach(element => {
              element.CWORK_DAY = this.getTime(element.CWORK_DAY)
            });
            this.$refs.xTable.exportData({
              filename: '资产类型',
              type: 'xlsx',
              isHeader: true,
              isFooter: true,
              data: res.data.Datas.map((item) => {
                item.CSTATUS?item.CSTATUS='启用' : item.CSTATUS='禁用'
                return item
              }),
              columnFilterMethod: (row,) => {
                if (row.$columnIndex == 0 || row.$columnIndex == 7) {
                  return false
                }
                return true
              }
            })
          } else {
            this.$message.error('暂无数据导出')
          }

        } else {
          this.$message.error(res.data.Content);
        }
        this.loading = false;
      });
    },
    cancel() {
      this.form= {
        // 资产编号
        CEQUIPMENT_MODEL_CODE: '',
        // 资产名称
        CEQUIPMENT_MODEL_NAME: '',
        // 资产描述
        CEQUIPMENT_MODEL_DESC: '',
        // 设备品牌ID
        CEQUIPMENT_BRAND_ID: "",
        CEQUIPMENT_BRAND_NAME: "",
        // 是否适用所有产品
        CIS_ALL: '',
        // 关联方式
        CLNK_WAY: 1,
        // 资产图片地址
        CIMAGE_PATH: '',
        // 资产类型ID
        CEQUIPMENT_TYPE: "",
        CEQUIPMENT_TYPE_NAME: "",
        // 状态 0 启用  1 禁用
        CSTATUS: 0
      };
      this.tableData1 = []
      this.fileList=[]
      this.particularsData = {}
      this.showEdit = false;
    },
   
    pageChange() {
      this.GetAll_EAM_EquipMentData();
    },
    pageChange1() {
      this.selectproduce()
    },
    focus(e) {
      this.title = e
      this.tableData1 = []
      this.keyword = ""
      this.selectproduce()
    },
    focus1(e) {
      this.title = e
      this.tableData1 = []
      this.keyword = ""
      this.selectproduce()
    },
    submitForm(formName){
      this.$refs[formName].validate((valid) => {
          if (valid) {
            if(this.fileList.length){
              this.form.CIMAGE_PATH=this.imageList?.ImagePath||""
            }else{
              this.form.CIMAGE_PATH=""
            }
            if(this.title1=='新增'){
              AddEAM_EquipMentData(this.form).then(res => {
                  if (res.code == 200 && res.data.Success) {
                    this.$message.success('添加成功')
                    this.showEdit = false
                    this.fileList=[]
                    this.GetAll_EAM_EquipMentData()
                  } else {
                    this.fileList=[]
                    this.$message.error(res.msg)
                  }
              })
            }else{
              UpdateEAM_EquipMentData(this.form).then(res => {
                  if (res.code == 200 && res.data.Success) {
                    this.$message.success('修改成功')
                    this.showEdit = false
                    this.GetAll_EAM_EquipMentData()
                  } else {
                    this.$message.error(res.msg)
                  }
              })
            }
          } else {
            return false;
          }
        });
      
      
    },
    onok() {
      let obj = this.$refs.xTable3.getRadioRecord()
      if (this.title == '选择类型') {
        if (!obj) {
          this.$message.error('请选择类型')
        }
        this.$set(this.form,'CEQUIPMENT_TYPE_NAME', obj.CEQUIPMENT_TYPE_NAME)
        this.$set(this.form,'CEQUIPMENT_TYPE', obj.CID)
      }else{
        if (!obj) {
          this.$message.error('请选择品牌')
        }
        this.$set(this.form,'CEQUIPMENT_BRAND_NAME', obj.CBRAND_DESC)
        this.$set(this.form,'CEQUIPMENT_BRAND_ID', obj.CID)
      }
      this.showEdit1 = false;
    },
    handleChange(file,fileList){
      console.log(file);
      this.fileList = [file]
    },
    httpRequest4(file, row) {
      const formData = new FormData();

      // 将文件对象添加到 FormData 中
      formData.append("formFile", file.file);
      let path = window.location.origin
      UploadImages(formData).then((res) => {
        if (res.code === 200 && res.data.Success) {
        
            this.imageList={
              ImageName:res.data.Datas.CFILE_NAME,
              ImagePath: path +
                            "/" +
                            res.data.Datas.CFILE_PATH,
            }
        
       
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    handleRemove(file, fileList) {
      this.fileList=[]
      console.log(file, fileList);
    },
    handlePictureCardPreview(file) {
      this.dialogImageUrl = file.url;
      this.dialogVisible = true;
    },

    onSubmit1() {
      this.tableData1 = []
      this.selectproduce()
    },
    selectproduce() {
      this.showEdit1 = true;
      this.loading1 = true;
      let params = {}
      if (this.title == '选择类型') {
        params = {
          "search": {
            "groupSearch": this.keyword,
            "fields": [
              "CEQUIPMENT_TYPE_CODE",
              "CEQUIPMENT_TYPE_NAME",
              "CEQUIPMENT_TYPE_DESC"
            ]
          },
          "PageIndex": this.pageParams1.currentPage,
          "PageSize": this.pageParams1.pageSize,
          "Pid": 208529873399878,
          "EnumColumns": [
            {
              "field": "CEQUIPMENT_TYPE_GROUP",
              "sourceKey": "EquipmentCode",
              "matchField": "",
              "controlType": "select",
              "searchParams": ""
            }
          ]
        }
      } else {
        params = {
          "search": {
            "groupSearch": this.keyword,
            "fields": [
              "CBRAND_CODE",
              "CBRAND_NAME",
              "CBRAND_DESC"
            ]
          },
          "PageIndex": this.pageParams1.currentPage,
          "PageSize": this.pageParams1.pageSize,
          "Pid": 208527257956422,
          "EnumColumns": [
            {
              "field": "CBRAND_TYPE",
              "sourceKey": "ASSETBRAND",
              "matchField": "",
              "controlType": "select",
              "searchParams": ""
            }
          ]
        }

      }

      Page(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas
          this.pageParams1.totalResult = res.data.TotalRows;

        } else {
          this.tableData1 = []
          this.$message.error(res.data.Content || res.msg)
        }
        this.loading1 = false
      })
    },
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      // 注意js里面的getMonth是从0开始的
      let Y = dateString.getFullYear()
      let M = (dateString.getMonth() + 1) < 10 ? '0' + (dateString.getMonth() + 1) : (dateString.getMonth() + 1)
      let D = dateString.getDate() < 10 ? '0' + dateString.getDate() : dateString.getDate()
      let FormattedDateTime =
        Y +
        "-" +
        M +
        "-" +
        D
      return FormattedDateTime;
    },
    //  查看图片
    viewImage(row){
      this.showImgeModal = true
      console.log(row.CIMAGE_PATH);
      this.imageValue = row.CIMAGE_PATH     

    },
    GetAll_EAM_EquipMentData() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        ...this.formData,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAll_EAM_EquipMentData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if (res.data.Datas.length) {
            Object.keys(res.data.Datas[0]).forEach((item) => {
              let obj = {
                field: item,
                title: item,
                width: 120,
                align: "center",
              };
              this.columnList.push(obj);
            });
          }
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },
    getCUstomer() {
      GetCustomerAlDatas().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }

        this.loading = false;
      });
    },

    onSubmit() {
      this.loading = true;
      this.GetAll_EAM_EquipMentData();
    },
    addProject() {
      this.title1='新增'
      this.fileList=[]
      this.showEdit = true;
    },
    change(row){
      console.log(row);
      UpdateEAM_EquipMentData(row).then(res => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success('修改成功')
            this.showEdit = false
            this.GetAll_EAM_EquipMentData()
          } else {
            this.$message.error(res.msg)
          }
      })

    },
    //重置
    reset() {
      this.loading = true;
      this.GetAll_EAM_EquipMentData();
    },

  },
};
</script>
<style lang="scss" scoped>
.AssetType {
  :deep(.el-form-item__error ){
    line-height: 6px;
  }

  .formItem {
    font-size: 16px;
    font-weight: bold;
    color: #000;
  }

  .tree_left {
    height: 300px;
    width: 400px;
    overflow-y: auto;
  }

  .tree_right {
    height: 400px;
    width: 300px;
    overflow-y: auto;
  }

  padding: 5px 10px 10px 10px;
  background: #fff;

  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 350px);

  }

  .vxe-table--render-default .vxe-body--column>.vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .vxe-body--column {
    cursor: move;
    font-size: 12px;
  }

  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }
}
</style>
