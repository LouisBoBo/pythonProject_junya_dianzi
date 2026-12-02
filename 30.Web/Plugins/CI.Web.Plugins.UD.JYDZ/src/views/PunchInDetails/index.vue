<template lang="">
  <div class="PunchInDetails">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
      </template>
      <template #tools>
        
        <span style="color: #333; font-size: 14px;margin-left: 15px;">员工账号：</span>
        <el-select style="width:120px" clearable  size="mini" v-model="formData.userName" filterable placeholder="请选择员工">
          <el-option
          
            v-for="item in userOptions"
            :key="item.CID"
            :label="item.CDISPLAY_NAME"
            :value="item.CUSER_NAME">
          </el-option>
        </el-select>
        <span style="color: #333; font-size: 14px;margin-left: 15px;">部门：</span>
        <el-select style="width:120px" clearable size="mini" v-model="formData.wcName" filterable placeholder="请选择部门">
          <el-option
            v-for="item in wcOptions"
            :key="item.CID"
            :label="item.CWC_NAME"
            :value="item.CWC_NAME">
          </el-option>
        </el-select>
        <span style="color: #333; font-size: 14px;margin-left: 15px;">上班时间：</span>
        <el-date-picker
          v-model="formData.startTime"
          size="mini"
          type="datetime"
          value-format="yyyy-MM-dd HH:mm:ss"
        
        >
        </el-date-picker>
        <span style="color: #333; font-size: 14px;margin-left: 15px;">下班时间：</span>
        <el-date-picker
          v-model="formData.endTime"
          size="mini"
          type="datetime"
          value-format="yyyy-MM-dd HH:mm:ss"
        
        >
        </el-date-picker>
        
        <vxe-button
          style="margin-left:15px ;"
          status="primary"
          size="mini"
          icon="el-icon-search"
          @click="onSubmit"
          >筛选</vxe-button
        >
      </template>
    </vxe-toolbar>
    <vxe-table
      ref="xTable"
      border
      align="center"
      show-overflow
      keep-source
      :loading="loading"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
    >
      <vxe-column field="CUSER_NAME" min-width="80" title="员工账号"></vxe-column>
      <vxe-column
        field="CDISPLAY_NAME"
        min-width="80"
        title="员工姓名"
      ></vxe-column>
      <vxe-column
        field="CWC_NAME"
        min-width="80"
        title="部门名称"
      >
    </vxe-column>
      <vxe-column field="CQUALIFICATION" min-width="150" title="资格证">
      </vxe-column>
      <vxe-column field="CWORK_TIME" min-width="120" title="上班时间">
      </vxe-column>
      <vxe-column field="COFF_TIME" min-width="120" title="下班时间">
      </vxe-column>
    </vxe-table>
    <vxe-pager
      align="right"
      size="small"
      @page-change="pageChange"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :total="pageParams.totalResult"
      :layouts="[
        'PrevJump',
        'PrevPage',
        'JumpNumber',
        'NextPage',
        'NextJump',
        'Sizes',
        'FullJump',
        'Total',
      ]"
    >
    </vxe-pager>
  </div>
</template>
<script>
import {
  GetAttendanceDatas,
  InsertStenciCtensionDatas,
  GetCustomerAlDatas,
  UpdateStenciCtensionDatas,
  DelectStenciCtensionDatas,

  GetUserWc,
  GetUserData
} from "./Api";
export default {
  name: "PunchInDetails",
  data() {
    return {
      formData:{
        wcName:"",
        userName:"",
        startTime:"",
        endTime:"",
      },
      wcOptions:[],
      userOptions:[],
      condition: "",
      loading: true, //表格加载中
      tableData: [], //表格数据
      name: "", //搜索框
      title: "",
      showEdit: false,
      form: {
        CTENSION_A_MIN: "",
        CTENSION_A_MAX: "",
        CTENSION_B_MIN: "",
        CTENSION_B_MAX: "",
        CTENSION_C_MIN: "",
        CTENSION_C_MAX: "",
        CTENSION_D_MIN: "",
        CTENSION_D_MAX: "",
        CCENTER_TENSION_MIN: "",
        CCENTER_TENSION_MAX: "",
        CUNIT: "",
        CUSTOMER_ID: "",
        CREMARK: "",
      },
      rules: {
        CUSTOMER_ID: [
          {
            required: true,
            message: "必填项",
            trigger: "change",
          },
        ],

        CTENSION_A_MIN: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],
        CTENSION_A_MAX: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],
        CTENSION_B_MIN: [
          {
            required: true,
            message: "必填项",
            trigger: "v",
          },
        ],
        CTENSION_B_MAX: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],
        CTENSION_C_MIN: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],

        CTENSION_C_MAX: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],

        CTENSION_D_MIN: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],
        CTENSION_D_MAX: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],
        CCENTER_TENSION_MIN: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],
        CCENTER_TENSION_MAX: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],
        CUNIT: [
          {
            required: true,
            message: "必填项",
            trigger: "blur",
          },
        ],
      },
      options: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
    };
  },

  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
  },
  mounted() {
    this.GetUserWc()
    this.GetUserData()
    this.GetAll()
  },
  methods: {
    GetUserWc(){
      GetUserWc({}).then(res=>{
        if(res.code==200&& res.data.Success){
          this.wcOptions=res.data.Datas
        }else{
          this.$message.error(res.data.Content);
        }
      })

    },
    GetUserData(){
      GetUserData({}).then(res=>{
        if(res.code==200&& res.data.Success){
          this.userOptions=res.data.Datas
        }else{
          this.$message.error(res.data.Content);
        }
      })

    },
    edit(row){
        this.title='编辑'
    
        this.form=JSON.parse(JSON.stringify(row))
        this.showEdit = true;
    },
    cancel() {
      this.showEdit = false;
    },
    pageChange() {
      this.GetAll();
    },
    GetAll() {
      const params = {
        ...this.formData,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAttendanceDatas(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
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
      this.GetAll();
    },
    //重置
    reset() {
      this.condition = "";

      this.loading = true;
      this.GetAll();
    },
    deletes(row) {
      this.$confirm("是否删除该条数据, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
            DelectStenciCtensionDatas(row).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success(res.data.Content || "删除成功");
              this.GetAll();
            } else {
              this.$message.error(res.data.Content);
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
    //新增
    addProject() {
        this.form= {
        CTENSION_A_MIN: "",
        CTENSION_A_MAX: "",
        CTENSION_B_MIN: "",
        CTENSION_B_MAX: "",
        CTENSION_C_MIN: "",
        CTENSION_C_MAX: "",
        CTENSION_D_MIN: "",
        CTENSION_D_MAX: "",
        CCENTER_TENSION_MIN: "",
        CCENTER_TENSION_MAX: "",
        CUNIT: "",
        CUSTOMER_ID: "",
        CREMARK: "",
      }
      this.title = "新增";
      this.showEdit = true;
    },
    //新增或编辑弹窗确定
    submitForm(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          if (
            this.form.CTENSION_A_MAX == "" ||
            this.form.CTENSION_B_MAX == "" ||
            this.form.CTENSION_C_MAX == "" ||
            this.form.CTENSION_D_MAX == "" ||
            this.form.CCENTER_TENSION_MAX == ""
          ) {
            this.$message.error("有必填项目未填");
            return;
          }
if(this.title=='新增'){
    InsertStenciCtensionDatas([this.form]).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message({
                message: "保存成功",
                type: "success",
              });
              this.showEdit = false;
              this.GetAll();
            } else {
              this.$message({
                message: res.data.Content,
                type: "error",
              });
            }
          });
}else{
    UpdateStenciCtensionDatas(this.form).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message({
                message: "保存成功",
                type: "success",
              });
              this.showEdit = false;
              this.GetAll();
            } else {
              this.$message({
                message: res.data.Content,
                type: "error",
              });
            }
          });
}
         
        }
      });
    },
  },
};
</script>
<style lang="scss">
.PunchInDetails {
  .el-form-item__error {
    top: 55%;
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
  .vxe-table--body-wrapper {
    height: calc(100vh - 275px);
  }
  .vxe-table--render-default .vxe-body--column > .vxe-cell {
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
