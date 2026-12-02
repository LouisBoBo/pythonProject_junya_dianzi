<template lang="">
  <div class="steelMeshTension">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <vxe-button
          status="primary"
          size="mini"
          icon="el-icon-plus"
          @click="addProject"
          >新增</vxe-button
        >
      </template>
      <template #tools>
        <span style="color: #333; font-size: 14px">关键字:</span>
        <el-input
          style="width: 180px; margin: 0 10px"
          size="mini"
          v-model="condition"
          placeholder="请输入关键词"
          @keyup.enter.native="onSubmit"
        />
        <vxe-button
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
      <vxe-column field="CUSTOMER_NO" min-width="100" title="客户"></vxe-column>
      <vxe-column
        field="CUSTOMER_NAME"
        min-width="100"
        title="客户名称"
      ></vxe-column>
      <!-- <vxe-column field="CINSPECT_DATE" width='120' title="日期">

            <template #default="{ row }">
            {{ getTime(row.CINSPECT_DATE) }}
            </template>

        </vxe-column> -->
      <vxe-column
        field="CTENSION_A"
        min-width="100"
        title="张力A"
      >
      <template #default="{ row }">
    {{row.CTENSION_A_MIN+'-'+row.CTENSION_A_MAX}}
    </template>
    
    
    
    
    </vxe-column>
      <vxe-column field="CTENSION_B" width="100" title="张力B">
        <template #default="{ row }">
    {{row.CTENSION_B_MIN+'-'+row.CTENSION_B_MAX}}
    </template>



      </vxe-column>

      <vxe-column
        field="CTENSION_C"
        min-width="100"
        title="张力C"
      >  <template #default="{ row }">
    {{row.CTENSION_C_MIN+'-'+row.CTENSION_C_MAX}}
    </template></vxe-column>
      <vxe-column
        field="CTENSION_D"
        min-width="100"
        title="张力D"
      >  <template #default="{ row }">
    {{row.CTENSION_D_MIN+'-'+row.CTENSION_D_MAX}}
    </template></vxe-column>
      <vxe-column field="CCENTER_TENSION" min-width="100" title="中心张力">
        <template #default="{ row }">
    {{row.CCENTER_TENSION_MIN+'-'+row.CCENTER_TENSION_MAX}}
    </template>
      </vxe-column>
      <vxe-column field="CUNIT" min-width="100" title="张力单位"></vxe-column>
      <vxe-column field="CREMARK" min-width="100" title="备注"></vxe-column>
      <vxe-column field="" min-width="100" title="操作" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click='edit(row)'>编辑</el-button>
          <el-button type="text" style="color: red" @click='deletes(row)'>删除</el-button>
        </template>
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

    <vxe-modal v-model="showEdit" width="640" @close="close('form')">
      <template #title>
        <span>{{ title }}</span>
      </template>

      <template #default>
        <el-form
          size="small"
          class="el_form"
          :rules="rules"
          ref="form"
          :inline="true"
          :model="form"
          label-width="110px"
        >
          <el-form-item label="客户名称" prop="CUSTOMER_ID">
            <el-select
              filterable
              style="width: 400px"
              v-model="form.CUSTOMER_ID"
              placeholder="请选择"
            >
              <el-option
                v-for="item in options"
                :key="item.CID"
                :label="item.CUSTOMER_NAME"
                :value="item.CID"
              >
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="张力A区间值" prop="CTENSION_A_MIN">
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CTENSION_A_MIN"
              placeholder="请输入"
            ></el-input
            >-
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CTENSION_A_MAX"
              placeholder="请输入"
            ></el-input>
          </el-form-item>
          <el-form-item label="张力B区间值" prop="CTENSION_B_MIN">
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CTENSION_B_MIN"
              placeholder="请输入"
            ></el-input
            >-
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CTENSION_B_MAX"
              placeholder="请输入"
            ></el-input>
          </el-form-item>
          <el-form-item label="张力C区间值" prop="CTENSION_C_MIN">
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CTENSION_C_MIN"
              placeholder="请输入"
            ></el-input
            >-
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CTENSION_C_MAX"
              placeholder="请输入"
            ></el-input>
          </el-form-item>
          <el-form-item label="张力D区间值" prop="CTENSION_D_MIN">
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CTENSION_D_MIN"
              placeholder="请输入"
            ></el-input
            >-
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CTENSION_D_MAX"
              placeholder="请输入"
            ></el-input>
          </el-form-item>
          <el-form-item label="中心张力" prop="CCENTER_TENSION_MIN">
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CCENTER_TENSION_MIN"
              placeholder="请输入"
            ></el-input
            >-
            <el-input
              type="number"
              style="width: 200px"
              v-model="form.CCENTER_TENSION_MAX"
              placeholder="请输入"
            ></el-input>
          </el-form-item>
          <el-form-item label="张力单位" prop="CUNIT">
            <el-input
              style="width: 400px"
              v-model="form.CUNIT"
              placeholder="请输入"
            ></el-input>
          </el-form-item>
          <el-form-item label="备注">
            <el-input
              style="width: 400px"
              v-model="form.CREMARK"
              placeholder="请输入"
            ></el-input>
          </el-form-item>
        </el-form>
        <div style="text-align: right">
          <el-button @click="cancel('form')">取消</el-button>
          <el-button
            type="primary"
            v-if="title == '查看' ? false : true"
            @click="submitForm('form')"
            >确定</el-button
          >
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetStenciCtensionDatas,
  InsertStenciCtensionDatas,
  GetCustomerAlDatas,
  UpdateStenciCtensionDatas,
  DelectStenciCtensionDatas
} from "./Api";
export default {
  name: "steelMeshTension",
  data() {
    return {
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
    this.getCUstomer();
    this.GetAll();
  },
  methods: {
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
        condition: this.condition,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetStenciCtensionDatas(params).then((res) => {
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
.steelMeshTension {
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
