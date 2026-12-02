<template>
  <!-- WIP查询 -->
  <div class="AssetDefinition">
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
              <!-- <vxe-button size="small" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button> -->
              <!-- <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">手工同步</vxe-button> -->
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>
    <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
      :row-config="{ isHover: true, isCurrent: true }" :data="tableData" height="350" @current-change="currentChange">
      <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
      <vxe-column field="CASSET_NO" min-width="120" title="资产编号">
      </vxe-column>
      <vxe-column field="CASSET_NAME" min-width="120" title="资产名称"></vxe-column>
      <vxe-column field="CMANUFACTURER" min-width="120" title="制造商">
      </vxe-column>
      <vxe-column field="CSUPPLIER_NAME" width="120" title="供应商">
      </vxe-column>
      <vxe-column field="CREMARK" min-width="100" title="备注"></vxe-column>
      <vxe-column field="CSTATUS" min-width="100" title="状态">
        <template #default="{ row }">
          <el-switch v-model="row.CSTATUS" @change="change(row)" :active-value="1" :inactive-value="0">
          </el-switch>
        </template>
      </vxe-column>
      <vxe-column min-width="100" title="操作">
        <template #default="{ row }">
          <vxe-button status="primary" type="text" size="mini" icon="el-icon-edit" @click="edit(row)">编辑</vxe-button>
          <vxe-button status="primary" type="text" @click="relevance(row)">关联</vxe-button>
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
    <!-- <vxe-toolbar class="toolbarCla" ref="xToolbar">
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
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar> -->
    <vxe-table style="margin-top: 10px;" ref="xTable" border align="center" show-overflow keep-source :loading="loading3"
      resizable :row-config="{ isHover: true, isCurrent: true }" :data="tableData3" height="350">
      <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
      <vxe-column field="CASSET_TYPE_NO" min-width="120" title="分类编号">
      </vxe-column>
      <vxe-column field="CASSET_TYPE_NAME" min-width="120" title="分类名称"></vxe-column>
      <vxe-column field="CASSET_TYPE_DESC" min-width="120" title="备注">
      </vxe-column>
      <!-- <vxe-column field="CSTATUS" min-width="100" title="状态">
        <template #default="{ row }">
          <el-switch v-model="row.CSTATUS" @change="change(row)" :active-value="1" :inactive-value="0">
          </el-switch>
        </template>
      </vxe-column> -->
      <vxe-column min-width="100" title="操作">
        <template #default="{ row }">
          <vxe-button status="primary" type="text" size="mini" icon="el-icon-edit" @click="Disassociation(row)">取消关联</vxe-button>
        </template>
      </vxe-column>
    </vxe-table>
    <vxe-modal v-model="showEdit" v-if="showEdit" width="800" height="500" @close="cancel('form')" showFooter>
      <template #title>
        <span>{{ title1 }}</span>
      </template>
      <template #default>
        <el-form style="margin: 10px 20px 10px 20px; flex: 1" size="mini" class="el_form" :rules="rules" ref="form"
          :model="form" label-width="100px" :inline="true">
          <el-form-item label="资产编号" prop="CASSET_NO">
            <el-input v-model="form.CASSET_NO" style="width: 200px;" placeholder="请输入资产编号"></el-input>
          </el-form-item>
          <el-form-item label="资产名称" prop="CASSET_NAME">
            <el-input v-model="form.CASSET_NAME" style="width: 200px;" placeholder="请输入资产名称"></el-input>
          </el-form-item>
          <el-form-item label="制造商" prop="CMANUFACTURER">
            <el-select v-model="form.CMANUFACTURER" size='mini' style="width: 200px;" clearable filterable
              placeholder="请选择制造商">
              <el-option v-for="item in machineOptions" :key="item.CDIC_NAME" :label="item.CDIC_NAME"
                :value="item.CDIC_NAME">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="供应商" prop="CSUPPLIER_NAME">
            <el-input suffix-icon="el-icon-search" style="width: 200px;" @focus="focus('选择供应商')" size="mini"
              v-model="form.CSUPPLIER_NAME" placeholder="请选择供应商">
            </el-input>
          </el-form-item>
          <el-form-item label="供应商条码" prop="CSUPPLIER_BARCODE">
            <el-input size="mini" style="width: 200px;" v-model="form.CSUPPLIER_BARCODE" placeholder="请输入供应商条码">
            </el-input>
          </el-form-item>
          <el-form-item label="入厂日期" prop="CENTER_DATE">
            <el-date-picker style="width: 200px;" v-model="form.CENTER_DATE" size="mini" type="date" placeholder="选择日期">
            </el-date-picker>
          </el-form-item>
          <el-form-item label="备注" prop="CREMARK">
            <el-input size="mini" style="width: 200px;" v-model="form.CREMARK" placeholder="请输入备注">
            </el-input>
          </el-form-item>
          <el-form-item label="启用" prop="CSTATUS">
            <el-switch v-model="form.CSTATUS" :active-value="1" :inactive-value="0">
            </el-switch>
          </el-form-item>
        </el-form>
      </template>
      <template #footer>
        <div style="text-align: right">
          <el-button @click="cancel('form')">取消</el-button>
          <el-button type="primary" @click="submitForm('form')">确定</el-button>
        </div>
      </template>
    </vxe-modal>
    <vxe-modal v-model="showEdit1" v-if="showEdit1" width="600" @close="close1('form')">
      <template #title>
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
          <vxe-column sortable title="编号" field="CSUPPLIER_NO"></vxe-column>
          <vxe-column sortable title="名称" field="CSUPPLIER_NAME"></vxe-column>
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
    <vxe-modal v-model="showEdit2" v-if="showEdit2" width="600">
      <template #1>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <span>关键字：</span>
        <el-input style="width: 180px; margin: 0 10px" size="mini" v-model="keyword1" placeholder="请输入关键字查询"
          @keyup.enter.native="onSubmit2" />
        <el-button size="mini" type="primary" content="查询" icon="el-icon-search" @click="onSubmit2">查询</el-button>
        <vxe-table style='margin-top:10px' border ref="xTable4" :loading='loading2' :data="tableData2" height='400'
          keep-source :column-config="{ resizable: true }" show-overflow
          :row-config="{ isCurrent: true, isHover: true }">
          <vxe-column sortable type="checkbox" width="60"></vxe-column>
          <vxe-column sortable title="分类编号" field="CASSET_TYPE_NO"></vxe-column>
          <vxe-column sortable title="分类名称" field="CASSET_TYPE_NAME"></vxe-column>
        </vxe-table>
        <!-- 分页 -->
        <br />
        <vxe-pager align="right" size="small" @page-change="pageChange2" :current-page.sync="pageParams2.currentPage"
          :page-size.sync="pageParams2.pageSize" :total="pageParams2.totalResult" :layouts="[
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
          <el-button size='small' @click='showEdit2 = false'>取消</el-button>
          <el-button size='small' type='primary' @click='onok1'>确定</el-button>
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetByParentCode,
  GetAllAssetData,
  Page,
  AddEAM_ASSETData,
  UpdateEAM_ASSETData,
  GetAll,
  GetAllAssetTypeData,
  AddEAM_SETTypeTData,
  DeleteEAM_SETTypeTData,
} from "./Api";
import viewDetails from "@/components/viewDetails/index.vue";
export default {
  name: "AssetDefinition",
  components: {
    viewDetails,
  },
  data() {
    return {
      condition: "",
      keyword: "",
      keyword1: "",
      loading: true, //表格加载中
      loading1: true, //表格加载中
      loading2: true, //表格加载中
      loading3: true, //表格加载中


      tableData: [], //表格数据
      tableData1: [], //表格数据
      tableData2: [], //表格数据
      tableData3: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
      columnList: [], //搜索框
      title: "",
      title1: "",
      showEdit: false,
      showEdit1: false,
      showEdit2: false,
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
      pageParams2: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      rules: {
        CASSET_NO: [{ required: true, message: "请输入", trigger: "change" }],
        CASSET_NAME: [{ required: true, message: "请输入", trigger: "change" }],
        CMANUFACTURER: [{ required: true, message: "请输入", trigger: "change" }],
        CSUPPLIER_NAME: [{ required: true, message: "请输入", trigger: "change" }],
        CENTER_DATE: [{ required: true, message: "请输入", trigger: "change" }],
        CSUPPLIER_BARCODE: [{ required: true, message: "请输入", trigger: "change" }],
      },
      form: {
        CASSET_NO: null,        // 资产编号
        CASSET_NAME: null,      // 资产名称
        CPARENT_ID: null,       // 上级资产编号ID
        CPATH: null,            // 类别路径
        CMANUFACTURER: null,    // 制造商
        CSUPPLIER_ID: null,     // 供应商ID
        CSUPPLIER_NAME: null,     // 供应商INAME
        CSUPPLIER_BARCODE: null,// 供应商条码
        CENTER_DATE: null,      // 进厂日期
        CREMARK: null,          // 备注
        CSTATUS: 0              // 状态 0 启用 1 禁用
      },
      machineOptions: [],
      rowObj: {},
    };
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [this.getTime(new Date()), this.getTime(new Date())]
    this.GetByParentCode()
    this.GetAllAssetData()
  },
  mounted() {
    // this.getCUstomer();
    // this.GetAll();
  },
  methods: {
    currentChange(row) {
      this.rowObj = row.row
      this.GetAllAssetTypeData()
    },
    GetAllAssetTypeData() {
      const params = {
        "CID": this.rowObj.CID,
      };
      this.loading3 = true;
      GetAllAssetTypeData(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData3 = res.data.Datas
        } else {
          this.$message.error(res.data.Content);
        }
        this.loading3 = false;
      })
    },
    edit(row) {
      this.title1 = '编辑'
      this.form = { ...row }
      this.form.CEQUIPMENT_BRAND_NAME = row.CBRAND_NAME
      this.form.CSUPPLIER_ID = row.CSUPPLIER_ID
      if (this.form.CIMAGE_PATH) {
        this.imageList = {
          ImagePath: row.CIMAGE_PATH
        }
        this.fileList = [{ url: row.CIMAGE_PATH }]
      }
      this.showEdit = true
      // this.form = JSON.parse(JSON.stringify(row))
      // this.showEdit = true;
    },
    Disassociation(row) {
      this.$confirm("是否取消关联?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          DeleteEAM_SETTypeTData({CID:this.rowObj.CID,CASSET_TYPE_ID:row.CID}).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success(res.data.Content || "否取消关联");
              this.GetAllAssetTypeData()
            } else {
              this.$message.error(res.data.Content);
            }
          });
        })
        .catch(() => {
          // this.$message({
          //   type: "info",
          //   message: "已取消删除",
          // });
        });
    },
    exportAllDataEvent() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        ...this.formData,
        PageIndex: 1,
        PageSize: this.pageParams.totalResult
      };
      GetAllAssetData(params).then((res) => {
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
                item.CSTATUS ? item.CSTATUS = '启用' : item.CSTATUS = '禁用'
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
      this.form = {
        CASSET_NO: null,        // 资产编号
        CASSET_NAME: null,      // 资产名称
        CPARENT_ID: null,       // 上级资产编号ID
        CPATH: null,            // 类别路径
        CMANUFACTURER: null,    // 制造商
        CSUPPLIER_ID: null,     // 供应商ID
        CSUPPLIER_NAME: null,     // 供应商INAME
        CSUPPLIER_BARCODE: null,// 供应商条码
        CENTER_DATE: null,      // 进厂日期
        CREMARK: null,          // 备注
        CSTATUS: 0              // 状态 0 启用 1 禁用
      };
      this.showEdit = false;
    },
    cancel1() {
      this.form = {
        CASSET_NO: null,        // 资产编号
        CASSET_NAME: null,      // 资产名称
        CPARENT_ID: null,       // 上级资产编号ID
        CPATH: null,            // 类别路径
        CMANUFACTURER: null,    // 制造商
        CSUPPLIER_ID: null,     // 供应商ID
        CSUPPLIER_NAME: null,     // 供应商INAME
        CSUPPLIER_BARCODE: null,// 供应商条码
        CENTER_DATE: null,      // 进厂日期
        CREMARK: null,          // 备注
        CSTATUS: 0              // 状态 0 启用 1 禁用
      };
      this.showEdit1 = false
    },

    GetByParentCode() {
      GetByParentCode().then(res => {
        if (res.code == 200 && res.data.Success) {
          this.machineOptions = res.data.Datas
        } else {
          this.$message.error(res.msg)
        }
      })
    },
    pageChange() {
      this.GetAllAssetData();
    },
    pageChange1() {
      this.selectproduce()
    },
    pageChange2() {
      this.onSubmit2()
    },
    focus(e) {
      this.title = e
      this.tableData1 = []
      this.keyword = ""
      this.selectproduce()
    },
    relevance(e) {
      this.showEdit2 = true;
      this.loading2 = true;
      this.tableData2 = []
      this.keyword1 = ""
      let params = {
        "search": {
          "groupSearch": this.keyword1,
          "fields": [
            "CASSET_TYPE_NO",
            "CASSET_TYPE_NAME",
            "CASSET_TYPE_DESC"
          ]
        },
        "PageIndex": this.pageParams2.currentPage,
        "PageSize": this.pageParams2.pageSize,
        "Pid": 208531600945222
      }

      Page(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData2 = res.data.Datas
          this.pageParams2.totalResult = res.data.TotalRows;

        } else {
          this.tableData2 = []
          this.$message.error(res.data.Content || res.msg)
        }
        this.loading2 = false
      })
    },
    onSubmit2() {
      this.tableData2 = []
      this.pageParams2.currentPage = 1
      this.loading2 = true;
      let params = {
        "search": {
          "groupSearch": this.keyword1,
          "fields": [
            "CASSET_TYPE_NO",
            "CASSET_TYPE_NAME",
            "CASSET_TYPE_DESC"
          ]
        },
        "PageIndex": this.pageParams2.currentPage,
        "PageSize": this.pageParams2.pageSize,
        "Pid": 208531600945222
      }

      Page(params).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData2 = res.data.Datas
          this.pageParams2.totalResult = res.data.TotalRows;

        } else {
          this.tableData2 = []
          this.$message.error(res.data.Content || res.msg)
        }
        this.loading2 = false
      })
    },
    submitForm(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          if (this.title1 == '新增') {
            AddEAM_ASSETData(this.form).then(res => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success('添加成功')
                this.showEdit = false
                this.GetAllAssetData()
              } else {
                this.$message.error(res.msg)
              }
            })
          } else {
            UpdateEAM_ASSETData(this.form).then(res => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success('添加成功')
                this.showEdit = false
                this.GetAllAssetData()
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
      if (this.title == '选择供应商') {
        if (!obj) {
          this.$message.error('请选择供应商')
        }
        this.$set(this.form, 'CSUPPLIER_NAME', obj.CSUPPLIER_NAME)
        this.$set(this.form, 'CSUPPLIER_ID', obj.CID)
      }
      this.showEdit1 = false;
    },
    onok1() {
      let arr = this.$refs.xTable4.getCheckboxRecords().map(item => {
        return{
          CASSET_ID:this.rowObj.CID,
          CASSET_TYPE_ID:item.CID
        }
      })
      if (!arr.length) {
        this.$message.error('暂无数据')
        return
      }
      AddEAM_SETTypeTData(arr).then(res=>{
        if (res.code == 200 && res.data.Success) {
          this.$message.success('添加成功')
          this.showEdit2 = false
          this.GetAllAssetTypeData()
        } else {
          this.$message.error(res.msg)
        }
      })
      // this.showEdit1 = false;
    },
    handlePictureCardPreview(file) {
      this.dialogImageUrl = file.url;
      this.dialogVisible = true;
    },

    onSubmit1() {
      this.pageParams1.currentPage = 1
      this.tableData1 = []
      this.selectproduce()
    },
    selectproduce() {
      this.showEdit1 = true;
      this.loading1 = true;
      if (this.title == '选择供应商') {
        let params = {
          condition: this.keyword,
          "PageIndex": this.pageParams1.currentPage,
          "PageSize": this.pageParams1.pageSize,
        }
        GetAll(params).then(res => {
          if (res.code == 200 && res.data.Success) {
            this.tableData1 = res.data.Datas
            this.pageParams1.totalResult = res.data.TotalRows;

          } else {
            this.tableData1 = []
            this.$message.error(res.data.Content || res.msg)
          }
          this.loading1 = false
        })
      }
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
    GetAllAssetData() {
      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        ...this.formData,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAllAssetData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          if (this.tableData.length) {
            this.rowObj = this.tableData[0]
            this.GetAllAssetTypeData()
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
      this.GetAllAssetData();
    },
    addProject() {
      this.title1 = '新增'
      this.fileList = []
      this.showEdit = true;
    },
    change(row) {
      console.log(row);
      UpdateEAM_ASSETData(row).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success('修改成功')
          this.showEdit = false
          this.GetAllAssetData()
        } else {
          this.$message.error(res.msg)
        }
      })

    },
    //重置
    reset() {
      this.loading = true;
      this.GetAllAssetData();
    },

  },
};
</script>
<style lang="scss" scoped>
.AssetDefinition {
  :deep(.el-form-item__error) {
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
