<template>
  <div :class="isCilent ? 'productAttributes productAttributes1' : 'productAttributes'">
    <vxe-toolbar>
      <template #buttons> </template>
      <template #tools>
        <span style="color: #333; font-size: 12px">关键词</span>
        <el-input class="searchInput" size="mini" style="width: 180px; margin-top: 4px" v-model="formData.name"
          @keyup.enter.native="onSubmit" placeholder="请输入简称或全称"></el-input>

        <el-button title="查询" size="mini" type="primary" icon="el-icon-search" @click="onSubmit">{{
          }}</el-button>
        <el-button type="primary" title="重置" size="mini" icon="el-icon-refresh-right" @click="reset"></el-button>
      </template>
    </vxe-toolbar>

    <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading"
      :column-config="{ resizable: true }" :row-config="{ isHover: true }" :data="tableData">
      <vxe-column type="seq" width="55" title="序号"></vxe-column>
      <vxe-column field="CITEM_NO" width="150" title="产品编码"></vxe-column>
      <vxe-column field="CITEM_VERSION" width="70" title="版本"></vxe-column>
      <vxe-column field="CITEM_SPEC" min-width="150" title="产品规格"></vxe-column>
      <vxe-column field="CITEM_WEIGHT" width="70" title="物料重量"></vxe-column>
      <vxe-column field="CPLATE_WEIGHT" width="85" title="隔板重量"></vxe-column>
      <vxe-column field="CPACKAGE_QTY" width="85" title="单包数量"></vxe-column>
      
      
      <vxe-column field="CBOX_QTY" width="100" title="每箱标准数"></vxe-column>
      <vxe-column field="CLEN" width="70" title="长"></vxe-column>
      <vxe-column field="CWIDTH" width="70" title="宽"></vxe-column>
      <vxe-column field="CHEIGHT" width="70" title="高"></vxe-column>
      <vxe-column field="CRESPONSE_DURATION" width="100" fixed="right" title="操作">
        <template #default="{ row }">
          <el-button @click="edit(row)" type="text">编辑</el-button>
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
    <vxe-modal v-model="showEdit" width="600" @close="close('form')">
      <template #title>
        <span>{{ '编辑产品属性' }}</span>
      </template>
      <template #default>
        <el-form size="small"   :inline="true" class="el_form" :rules="rules" ref="form" :model="form" label-width="100px">
          <!-- 产品编码：CITEM_NO
版本：CITEM_VERSION
产品规格：CITEM_SPEC
单重：CITEM_WEIGHT
单包数量：CPACKAGE_QTY
每箱标准数：CBOX_QTY
长：CLEN
宽：CWIDTH
高：CHEIGHT -->
          <el-form-item label="产品编码" prop="CITEM_NO">
            <div style="width: 160px;">{{ form.CITEM_NO }}</div>
         
          </el-form-item>

          <el-form-item label="版本" prop="CITEM_VERSION">
           
            <div style="width: 160px;">{{ form.CITEM_VERSION }}</div>
          </el-form-item>
          <el-form-item label="物料重量" prop="CITEM_VERSION">
            <el-input-number style="width: 160px;" v-model="form.CITEM_WEIGHT" ></el-input-number>
          </el-form-item>
          <el-form-item label="隔板重量" prop="CITEM_VERSION">
            <el-input-number style="width: 160px;" v-model="form.CPLATE_WEIGHT" ></el-input-number>
          </el-form-item>
          <el-form-item label="单包数量" prop="CITEM_VERSION">
            <el-input-number style="width: 160px;" v-model="form.CPACKAGE_QTY" ></el-input-number>
          </el-form-item>
          <el-form-item label="每箱标准数" prop="CITEM_VERSION">
            <el-input-number style="width: 160px;" v-model="form.CBOX_QTY" ></el-input-number>
          </el-form-item>
          <el-form-item label="长" prop="CLEN">
            <el-input-number style="width: 160px;" v-model="form.CLEN" ></el-input-number>
          </el-form-item>
          <el-form-item label="宽" prop="CWIDTH">
            <el-input-number style="width: 160px;" v-model="form.CWIDTH" ></el-input-number>
          </el-form-item>
          <el-form-item label="高" prop="CITEM_VERSION">
            <el-input-number style="width: 160px;" v-model="form.CHEIGHT" ></el-input-number>
          </el-form-item>
          <br/>
          <div style="text-align: right;margin-right: 38px;margin-bottom: 10px">
            <el-button @click="cancel('form')"> 取消 </el-button>
            <el-button type="primary" @click="submitForm('form')">确定</el-button>
          </div>
        </el-form>
      </template>
    </vxe-modal>
  </div>
</template>

<script>


import { GetAllData,  DeleteEnterprise, UpdateData } from "./Api";
import { getCookie } from '@/util/setStore'
export default {
  name: "productAttributes",

  data() {
    return {
      logList: [],
      showEdit: false,
      loading: true,
      formData: {
        name: "",
      },
      title: "",
      rules: {
        // CID: [
        //   { required: true, message: '请输入Id', trigger: 'blur' },
        //   // { min: 3, max:3, message: '长度在3个字符', trigger: 'blur' }
        // ],
      },
      form:{
      CITEM_NO:'',
CITEM_VERSION:'',

CITEM_WEIGHT:'',
CPACKAGE_QTY:'',
CBOX_QTY:'',
CLEN:'',
CWIDTH:'',
CHEIGHT: '',
      },
      showEdit: false,
      tableData: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      objRow: {},
    };
  },
  computed: {
    isCilent() {
      return getCookie('client') ? true : false
    }
  },
  methods: {
    cancel(){
      this.showEdit = false;
    },


    //分页
    pageChange() {

      this.loading = true;
      this.getBusinessList();
    },

    getBusinessList() {
      const params = {
        condition: this.formData.name,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      }


      GetAllData(params)
        .then((res) => {

          if (res.code == 200 && res.data.Success) {

            this.tableData = res.data.Datas;
            this.pageParams.totalResult = res.data.TotalRows;

          } else {
            this.$message({
              message: res.message.msg,
              type: "error",
            });
          }
          this.loading = false;
        })
        .catch((err) => {
          this.loading = false;
        });
    },

    //编辑项目
    edit(row) {
      this.showEdit = true
      this.form=JSON.parse(JSON.stringify(row)) 
    },

    onok() {
      DeleteEnterprise(this.objRow).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message({
            message: "删除成功",
            type: "success",
          });
          this.loading = true;
          this.getBusinessList();
          this.showEdit = false;
        } else {
          this.$message({
            message: res.message.msg,
            type: "error",
          });
          this.dialogVisible = false;
        }
      });
    },
    submitForm(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          UpdateData(this.form).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message({
                message: "保存成功",
                type: "success",
              });
              this.getBusinessList()
              this.showEdit = false;

            } else {
              this.$message({
                message: res.message.msg,
                type: "error",
              });
            }
          });

        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    onSubmit() {

      this.loading = true;
      this.getBusinessList();
    },
    //重置
    reset() {
      this.loading = true;
      this.formData.name = "";

      this.pageParams.currentPage = 1,

        this.getBusinessList();
    },
  },
  mounted() {



    this.getBusinessList();
  },
};
</script>
<style lang="scss">
.productAttributes {
  padding: 5px 10px 0px 10px;
  background: #fff;

  .vxe-table--body-wrapper {
    height: calc(100vh - 268px);
  }

  .vxe-table--render-default .vxe-body--column>.vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }
}

.productAttributes1 {
  .vxe-table--body-wrapper {
    height: calc(100vh - 165px);
  }
}
</style>
