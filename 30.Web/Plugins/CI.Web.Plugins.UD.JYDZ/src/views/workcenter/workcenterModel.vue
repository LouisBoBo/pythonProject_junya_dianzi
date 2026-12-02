<template>
  <div class="workcenterModel">
    <vxe-modal v-model="showEdit" width="600" @close="close('form')">
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <el-form
          style="margin: 10px 20px 10px 20px; flex: 1"
          size="small"
          class="el_form"
          :rules="rules"
          ref="form"
          :model="form"
          label-width="100px"
        >
          <el-form-item label="父级" prop="CPARENT">
            <el-select
              class="main-select-tree"
              filterable
              :filter-method="filtermethod"
              ref="selectTree1"
              v-model="form.CPARENT"
              style="width: 100%"
            >
              <el-option
                style="display: none"
                key="0"
                label="全部"
                :value="0"
              />
              <el-option
                style="display: none"
                v-for="item in formOptions"
                :key="item.CID"
                :label="item.CWC_NAME"
                :value="item.CID"
              />
              <el-tree
                class="main-select-el-tree"
                ref="selecteltree1"
                :data="dataTable"
                node-key="CID"
                highlight-current
                :props="defaultProps"

                @node-click="handleNodeClick"
                :expand-on-click-node="false"
                default-expand-all
              >
                <span class="custom-tree-node" slot-scope="{ node, data }">
                  <i class=""></i> {{ data.CWC_NAME }}</span
                >
              </el-tree>
            </el-select>
          </el-form-item>
          <el-form-item label="编号" prop="CWC_NO">
            <el-input v-model="form.CWC_NO" placeholder="请输入编号"></el-input>
          </el-form-item>
          <el-form-item label="名称" prop="CWC_NAME">
            <el-input
              v-model="form.CWC_NAME"
              placeholder="请输入名称"
            ></el-input>
          </el-form-item>

          <el-form-item label="类型" prop="CWC_TYPE">
            <el-select
              filterable
              placeholder="请选择类型"
              v-model="form.CWC_TYPE"
              style="width: 100%"
            >
              <el-option
                v-for="item in optionModule"
                :key="item.CID"
                :label="item.CDIC_NAME"
                :value="item.CID"
                @click.native="click_CWC_TYPE(item)"
            /></el-select>
          </el-form-item>
          <el-form-item label="描述">
            <el-input
              v-model="form.CWC_DESC"
              placeholder="请输入描述"
            ></el-input>
          </el-form-item>
          <el-form-item label="状态" style="display: inline-block">
            <el-switch
              v-model="form.CSTATE"
              active-value="A"
              inactive-value="D"
            ></el-switch>
          </el-form-item>
          <el-form-item label="排产中心" style="display: inline-block">
            <el-switch
              v-model="form.CIS_SCHEDULE"
              active-value="Y"
              inactive-value="N"
            ></el-switch>
          </el-form-item>
          <el-form-item label="是否叶子节点" >
            <el-switch
              v-model="form.CIS_LEAF"
              active-value="Y"
              inactive-value="N"
            ></el-switch>
          </el-form-item>
          <el-form-item>
            <div style="text-align: right">
              <el-button @click="cancel('form')">取消</el-button>
              <el-button type="primary" @click="submitForm('form')"
                >确定</el-button
              >
            </div>
          </el-form-item>
        </el-form>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import { UpdateWc, WorkGetTree, GetDictionaryByParentCode, AddWC } from "./Api";
export default {
  name: "workcenterModel",
  props: ["childEvent", "childEvent1", "TreeCode", "title", "formOptions"],
  data() {
    return {
      showEdit: false,
      value: "",
      isEdit: null,
      expandOnClickNode: true,
      form: {
        CWC_NO: "",
        CWC_DESC: "",
        CWC_NAME: "",
        CPARENT: "",
        CWC_TYPE: "",
        CWC_TYPE_NAME:"",//类型名称
        CSTATE: "A",
        CIS_SCHEDULE: "N",
        CIS_LEAF:'N'
      },
      filterText: "",
      changvalue: false,

      code: "",
      rules: {
        CPARENT: [{ required: true, message: "请选择", trigger: "change" }],
        CWC_NO: [{ required: true, message: "请输入", trigger: "blur" }],
        CWC_NAME: [{ required: true, message: "请输入", trigger: "blur" }],
        CWC_TYPE: [{ required: true, message: "请选择", trigger: "change" }],
      },

      defaultProps: {
        children: "children",
        label: "CWC_NAME",
      },

      optionModule: [],
      dataTable: [],
      Index: "",
    };
  },
  mounted() {
    this.getType();
  },
  methods: {
    // 类型 改变获取对应的名称
    click_CWC_TYPE(item){
      this.form.CWC_TYPE_NAME = item.CDIC_NAME
    },
    filtermethod(value){
      if (value == "") {
        this.dataTable = this.delDepartTree(this.formOptions);
      } else {
        var arr = this.formOptions.filter(
          (item) => item.CWC_NAME.indexOf(value) > -1
        );

        this.dataTable = this.delDepartTree(arr);
      }
    },
    changetree() {
      if (this.filterText == "") {
        this.dataTable = this.delDepartTree(this.formOptions);
      } else {
        var arr = this.formOptions.filter(
          (item) => item.CWC_NAME.indexOf(this.filterText) > -1
        );

        this.dataTable = this.delDepartTree(arr);
      }
    },

    //类型
    getType() {
      GetDictionaryByParentCode({ parentCode: "BD_WC_TYPE" }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.optionModule = res.data.Datas;
        }
      });
    },

    editEvent(value, row, data) {
      this.dataTable = this.delDepartTree(this.formOptions);
      this.isEdit = value;
      if (value) {
        this.form = JSON.parse(JSON.stringify(row));
      } else {
        this.form = {
          CWC_NO: "",
          CWC_DESC: "",
          CWC_NAME: "",
          CPARENT: "",
          CWC_TYPE: "",
          CWC_TYPE_NAME:"",//类型名称
          CSTATE: "A",
          CIS_SCHEDULE: "N",
          CIS_LEAF:'N'
        };
        this.form.CWC_DESC = "";
        this.form.CPARENT = this.TreeCode;
      }
      this.showEdit = true;
    },
    handleNodeClick(node) {
      this.form.CPARENT = node.CID;
      this.$refs.selectTree1.blur();
    },
    // 取消
    cancel(formName) {
      this.filterText = "";
      this.$refs[formName].resetFields();
      this.showEdit = false;
      //  this.dataTable=[]
    },
    close(formName) {
      this.filterText = "";
      this.$refs[formName].resetFields();
      this.showEdit = false;
      //this.dataTable=[]
    },

    delDepartTree(list) {
      const treeList = [
          {
            CID: 0,
            CWC_NAME: "全部",
            CPARENT: null,
            children: [],
          },
        ], // 最终要产出的树状数据的数组
        map = {}; // 存储映射关系

      list.forEach((item) => {
        item.children = [];
        map[item.CID] = item;
      });

      // 3. 循环
      list.forEach((item) => {
        // 对于每一个元素来说，先找它的上级
        //    如果能找到，说明它有上级，则要把它添加到上级的children中去
        //    如果找不到，说明它没有上级，直接添加到 treeList
        const parent = map[item.CPARENT];
        if (parent) {
          parent.children.push(item);
        } else {
          treeList[0].children.push(item);
        }
      });
      // 4. 返回出去
      return treeList;
    },
    submitForm(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          if (this.isEdit) {
            UpdateWc(this.form).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                });
                this.$emit("updateSuccess",this.form)
                //this.childEvent();

                this.cancel("form");
              } else {
                this.$message({
                  message: res.data.Content || res.message.msg,
                  type: "error",
                });
              }
            });
          } else {
            AddWC(this.form).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message({
                  message: "新增成功",
                  type: "success",
                });

               // this.childEvent();
                this.$emit("addSuccess",res.data.Datas)
                this.cancel("form");
              } else {
                this.$message({
                  message: res.data.Content || res.message.msg,
                  type: "error",
                });
              }
            });
          }
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
  },
};
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style lang="scss">
.workcenterModel {
  .el_form {
    // padding: 0 40px;
    .el-form-item__error {
      top: 67%;
    }
    .el-input-group__append {
      padding: 0;
      span {
        padding: 0 15px;
        display: inline-block;
      }
    }
  }

  .main-select-el-tree {
    .custom-tree-node {
      font-size: 14px;
    }
  }
  .main-select-tree .el-select-dropdown__item {
    display: none;
  }
}
</style>
