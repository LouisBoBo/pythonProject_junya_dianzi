<!-- 包装规则 -->
<template>
  <div class="PackingRules">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>

      </template>
      <template #tools>
        <span style="color: #333; font-size: 14px">关键词</span>
        <el-input style="width: 180px; margin: 0 10px" size="mini" v-model="name" placeholder="请输入"
          @keyup.enter.native="onSubmit" />
        <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
        <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="addProject">新增</vxe-button>
        <vxe-button status="info" content="重置" @click="reset" size="mini" icon="el-icon-refresh-right"></vxe-button>
      </template>
    </vxe-toolbar>

    <vxe-table border ref="xTable1" show-overflow resizable :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData">
      <vxe-column sortable type="seq" title="序号" width="80"></vxe-column>
      <!-- <vxe-column sortable field="CITEM_NO" title="编码" width="150"></vxe-column> -->
      <vxe-column sortable field="CRULE_NAME" title="名称" min-width="120"></vxe-column>
      <vxe-column sortable field="CIS_MULTI_ITEM" title="是否混产品" width="80">
        <template #default="{ row }">
          {{ row.CIS_MULTI_ITEM === "Y" ? "是" : "否" }}
        </template>
      </vxe-column>
      <vxe-column sortable field="CIS_MULTI_ORDER" title="是否混工单" width="80">
        <template #default="{ row }">
          {{ row.CIS_MULTI_ORDER === "Y" ? "是" : "否" }}
        </template>
      </vxe-column>
      <vxe-column sortable field="CIS_MULTI_LOT" title="是否混批次" show-overflow width="80">
        <template #default="{ row }">
          {{ row.CIS_MULTI_LOT === "Y" ? "是" : "否" }}
        </template>
      </vxe-column>
      <vxe-column sortable field="CIS_MULTI_CYCLE" title="是否混周期" show-overflow width="80">
        <template #default="{ row }">
          {{ row.CIS_MULTI_CYCLE === "Y" ? "是" : "否" }}
        </template>
      </vxe-column>
      <vxe-column sortable field="CIS_MULTI_X" title="是否混叉位" show-overflow width="80">
        <template #default="{ row }">
          {{ row.CIS_MULTI_X === "Y" ? "是" : "否" }}
        </template>
      </vxe-column>
      <vxe-column sortable field="CFAIL_RULE" title="叉位运算规则" show-overflow width="100">
        <template #default="{ row }">
          {{ row.CFAIL_RULE === 0 ? "四省五略" :row.CFAIL_RULE == "1" ? "向下取整":row.CFAIL_RULE == "2"?"向上取整":""  }}
        </template>
      </vxe-column>
      <vxe-column sortable field="CMIN_QTY_IN" title="内箱最小数量" show-overflow width="80"></vxe-column>
      <vxe-column sortable field="CMAX_QTY_IN" title="内箱最大数量" show-overflow width="80"></vxe-column>
      <vxe-column sortable field="CQTY_IN" title="内箱默认数量" show-overflow width="80"></vxe-column>
      <vxe-column sortable field="CMIN_QTY_OUT" title="外箱最小数量" show-overflow width="80"></vxe-column>
      <vxe-column sortable field="CMAX_QTY_OUT" title="外箱最大数量" show-overflow width="80"></vxe-column>
      <vxe-column sortable field="CQTY_OUT" title="外箱默认数量" show-overflow width="80"></vxe-column>
      <vxe-column sortable field="CREMARK" title="备注" show-overflow  min-width="100"></vxe-column>
      <vxe-column sortable field="CDATETIME_CREATED" title="创建时间" show-overflow  min-width="150"></vxe-column>
      <vxe-column sortable align="center" title="操作" fixed="right" show-overflow width="150">
        <template #default="{ row }">
          <el-button type="text" @click="peizhi(row)">配置</el-button>
          <el-button type="text" @click="edit(row)">编辑</el-button>
          <el-button type="text" style="color: red" @click="delets(row)">删除</el-button>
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
    <!-- 弹窗 -->
    <vxe-modal v-model="showModal" v-if="showModal" size="mini" width="800" height="620" :title="title">
      <template #default>
        <div >
          <vxe-form :data="ruleForm" ref="ruleForm" :rules="rules" :span="12" title-width="100">
            <vxe-form-item title="名称:" :span="24" field="CRULE_NAME" :item-render="{}">
              <template #default="{ data }">
                <vxe-input v-model="data.CRULE_NAME" size="mini" placeholder="请输入名称" clearable></vxe-input>
              </template>
            </vxe-form-item>

            <vxe-form-item title="" :span="24" title-width="0" :item-render="{}">
              <template #default="{ data }">
                <div
                  style="width: 100%;background-color: #DCDFE6;text-align: center;font-size: 16px;font-weight: bold;padding: 5PX 0;">
                  内包规则
                </div>
              </template>
            </vxe-form-item>
            <vxe-form-item title="最小数量:" field="CMIN_QTY_IN" :span="8" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CMIN_QTY_IN"></el-input-number>
              </template>
            </vxe-form-item>
            <vxe-form-item title="最大数量:" field="CMAX_QTY_IN" :span="8" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CMAX_QTY_IN"></el-input-number>
              </template>
            </vxe-form-item>
            <vxe-form-item title="默认:" field="CQTY_IN" :span="8" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CQTY_IN"></el-input-number>
              </template>
            </vxe-form-item>

            <vxe-form-item title="" :span="24" title-width="0" :item-render="{}">
              <template #default="{ data }">
                <div
                  style="width: 100%;background-color: #DCDFE6;text-align: center;font-size: 16px;font-weight: bold;padding: 5PX 0;">
                  外箱规则
                </div>
              </template>
            </vxe-form-item>
            <vxe-form-item title="最小数量:" field="CMIN_QTY_OUT" :span="8" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CMIN_QTY_OUT"></el-input-number>
              </template>
            </vxe-form-item>
            <vxe-form-item title="最大数量:" field="CMAX_QTY_OUT" :span="8" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CMAX_QTY_OUT"></el-input-number>
              </template>
            </vxe-form-item>
            <vxe-form-item title="默认:" field="CQTY_OUT" :span="8" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CQTY_OUT"></el-input-number>
              </template>
            </vxe-form-item>

            <vxe-form-item title="" :span="24" title-width="0" :item-render="{}">
              <template #default="{ data }">
                <div
                  style="width: 100%;background-color: #DCDFE6;text-align: center;font-size: 16px;font-weight: bold;padding: 5PX 0;">
                  其它
                </div>
              </template>
            </vxe-form-item>
            <vxe-form-item title="单Set重量:" field="CWEIGHT_PER_SET" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CWEIGHT_PER_SET"></el-input-number>
              </template>
            </vxe-form-item>
            <vxe-form-item title="Pcs/Set:" field="CPCS_PER_SET" :item-render="{}">
              <template #default="{ data }">
                <vxe-input v-model="data.CPCS_PER_SET" size="mini" placeholder="请输入Pcs/Set" clearable></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item title="是否混产品:" field="CIS_MULTI_ITEM" :item-render="{}">
              <template #default="{ data }">
                <vxe-checkbox v-model="data.CIS_MULTI_ITEM" size="mini" checked-value="Y" unchecked-value="N"></vxe-checkbox>
              </template>
            </vxe-form-item>
            <vxe-form-item title="是否混工单:" field="CIS_MULTI_ORDER" :item-render="{}">
              <template #default="{ data }">
                <vxe-checkbox v-model="data.CIS_MULTI_ORDER" size="mini" checked-value="Y" unchecked-value="N"></vxe-checkbox>
              </template>
            </vxe-form-item>
            <vxe-form-item title="是否混批次:" field="CIS_MULTI_LOT" :item-render="{}">
              <template #default="{ data }">
                <vxe-checkbox v-model="data.CIS_MULTI_LOT" size="mini" checked-value="Y" unchecked-value="N"></vxe-checkbox>
              </template>
            </vxe-form-item>
            <vxe-form-item title="是否混周期:" field="CIS_MULTI_CYCLE" :item-render="{}">
              <template #default="{ data }">
                <vxe-checkbox v-model="data.CIS_MULTI_CYCLE" size="mini" checked-value="Y" unchecked-value="N"></vxe-checkbox>
              </template>
            </vxe-form-item>
            <vxe-form-item title="是否混叉位:" field="CIS_MULTI_X" :item-render="{}">
              <template #default="{ data }">
                <vxe-checkbox v-model="data.CIS_MULTI_X" size="mini" checked-value="Y" unchecked-value="N"></vxe-checkbox>
              </template>
            </vxe-form-item>
            <vxe-form-item title="叉位运算规则:" field="CFAIL_RULE" :item-render="{}">
              <template #default="{ data }">
                <el-select style="width: 180px; margin: 0 10px" size="mini" filterable clearable v-model="data.CFAIL_RULE"
                  placeholder="请选择">
                  <el-option label="四省五略" :value="0">
                  </el-option>
                  <el-option label="向下取整" :value="1">
                  </el-option>
                  <el-option label="向上取整" :value="2">
                  </el-option>
                </el-select>
              </template>
            </vxe-form-item>
            <vxe-form-item title="重量g:" field="CPKG_WEIGHT" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CPKG_WEIGHT"></el-input-number>
              </template>
            </vxe-form-item>
            <vxe-form-item title="重量误差g:" field="CDEVIATION" :span="8" :item-render="{}">
              <template #default="{ data }">
                <el-input-number style="width: 100%" size="mini" :min="0" v-model="data.CDEVIATION"></el-input-number>
              </template>
            </vxe-form-item>
            <vxe-form-item title="" title-width="0" :span="4" field="CISVERIFY_WEIGHT" :item-render="{}">
              <template #default="{ data }">
                <vxe-checkbox v-model="data.CISVERIFY_WEIGHT" size="mini" checked-value="1" unchecked-value="0">验证重量</vxe-checkbox>
              </template>
            </vxe-form-item>
            <vxe-form-item title="备注" :span="24" field="CREMARK" :item-render="{}">
              <template #default="{ data }">
                <vxe-input v-model="data.CREMARK" size="mini" placeholder="请输入备注" clearable></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item title="" title-width="100" :span="24" field="CSTATE" :item-render="{}">
              <template #default="{ data }">
                <vxe-checkbox v-model="data.CSTATE" size="mini" checked-value="A" unchecked-value="D" style="margin-left: 100px;">启用</vxe-checkbox>
              </template>
            </vxe-form-item>
          </vxe-form>
        </div>
        <div style="text-align: right; margin-top: 10px; margin-right: 20px">
          <vxe-button type="submit" v-if="flag" status="primary" @click="submitForm('ruleForm',true)" text-align="right">连续新增</vxe-button>
          <vxe-button type="reset" @click="cancel" style="text-align: right">取消</vxe-button>
          <vxe-button type="submit" status="primary" @click="submitForm('ruleForm',false)" text-align="right">确定</vxe-button>
        </div>
      </template>
    </vxe-modal>
    <LabelConfiguration ref="childent"></LabelConfiguration>

  </div>
</template>
<script>
import {
  GetAllDatas,
  UpdateData,
  DeleteData,
  AddData,
} from "./Api";
import * as XLSX from "xlsx";
import  LabelConfiguration from "../labelConfiguration/index.vue";
export default {
  name: "PackingRules",
  components: {
    LabelConfiguration
  },
  data() {
    return {
      name: "", //搜索框
      showModal: false, //弹窗
      tableData: [], //表单数据
      showEdit: false, //弹窗
      rowObj: {},
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      }, //分页
      ruleForm: {
        // 规则名称
        CRULE_NAME: "",
        // Pcs/Set
        CPCS_PER_SET: "",
        //单Set重量
        CWEIGHT_PER_SET: "",
        // 是否混产品
        CIS_MULTI_ITEM: "N",
        // 是否混工单
        CIS_MULTI_ORDER: "N",
        // 是否混周期
        CIS_MULTI_CYCLE: "N",
        // 是否混批次
        CIS_MULTI_LOT: "N",
        // 是否混叉位
        CIS_MULTI_X: "N",
        // 净重
        CPKG_WEIGHT: "",
        // 误差
        CDEVIATION: "",
        // 叉位运算规则
        CFAIL_RULE: null,
        // 备注
        CREMARK: "",
        // 内包最大数
        CMAX_QTY_IN: "",
        // 默认
        CQTY_IN: "",
        // 内包最小数
        CMIN_QTY_IN: "",
        // 外包最大数
        CMAX_QTY_OUT: "",
        // 外包最小数
        CMIN_QTY_OUT: "",
         // 默认
        CQTY_OUT: "",
        // 是否验证重量
        CISVERIFY_WEIGHT: "0",
        //启用
        CSTATE: 'D',

        CRULE_TYPE: '',
        CRULE_TYPE_NAME: '',
        CLEN: '',
        CWIDTH: '',
        CHEIGHT: '',
        CTOTAL_WEIGHT: '',
        CBOX_TYPE: '',
        CFAIL_RULE_NAME: '',
      },
      rules: {
        CRULE_NAME: [{ required: true, message: "请输入", trigger: "change" }],
        CMAX_QTY_IN: [{ required: true, message: "请输入", trigger: "change" }],
        CQTY_IN: [{ required: true, message: "请输入", trigger: "change" }],
        CMIN_QTY_IN: [{ required: true, message: "请输入", trigger: "change" }],
        CMAX_QTY_OUT: [{ required: true, message: "请输入", trigger: "change" }],
        CMIN_QTY_OUT: [{ required: true, message: "请输入", trigger: "change" }],
        CQTY_OUT: [{ required: true, message: "请输入", trigger: "change" }],
        CPCS_PER_SET: [
          { required: true, message: "请输入", trigger: "change" },
        ],
      },
      loading: false,
      title: "",
    };
  },

  created() {
    // this.$nextTick(() => {
    //     // 手动将表格和工具栏进行关联
    //     });
  },
  mounted() {
    this.onSubmit()
  },
  methods: {
    getValue() {
      this.ruleForm.CREAL_MAX_STANDARD =
        Number(this.ruleForm.CMAX_STANDARD) +
        Number(this.ruleForm.CMAX_TOLERANCE);
      this.ruleForm.CREAL_MIN_STANDARD =
        Number(this.ruleForm.CMIN_STANDARD) -
        Number(this.ruleForm.CMIN_TOLERANCE);
    },
    peizhi(row){
      this.$refs.childent.open(row)
    },
    //新增
    addProject() {
      this.flag = true;
      this.title = "新增";
      this.ruleForm = {
        // 规则名称
        CRULE_NAME: "",
        // 是否混产品
        CIS_MULTI_ITEM: "N",
        // Pcs/Set
        CPCS_PER_SET: "",
        //单Set重量
        CWEIGHT_PER_SET: "",
        // 是否混产品
        CIS_MULTI_ITEM: "N",
        // 是否混工单
        CIS_MULTI_ORDER: "N",
        // 是否混周期
        CIS_MULTI_CYCLE: "N",
        // 是否混批次
        CIS_MULTI_LOT: "N",
        // 是否混叉位
        CIS_MULTI_X: "N",
        // 净重
        CPKG_WEIGHT: "",
        // 误差
        CDEVIATION: "",
        // 叉位运算规则
        CFAIL_RULE: null,
        // 备注
        CREMARK: "",
        // 内包最大数
        CMAX_QTY_IN: "",
        // 内包最小数
        CMIN_QTY_IN: "",
        // 默认
        CQTY_IN: "",
        // 外包最大数
        CMAX_QTY_OUT: "",
        // 外包最小数
        CMIN_QTY_OUT: "",
        // 默认
        CQTY_OUT: "",
        // 是否验证重量
        CISVERIFY_WEIGHT: '0',
        //启用
        CSTATE: 'D',

        CRULE_TYPE: 0,
        CRULE_TYPE_NAME: '',
        CLEN: 0,
        CWIDTH: 0,
        CHEIGHT: 0,
        CTOTAL_WEIGHT: 0,
        CBOX_TYPE: "",
        CFAIL_RULE_NAME: '',
      }
      this.showModal = true;
    },

    // 获取点检模板审核列表数据
    GetAllDatas() {
      let params = {
        condition: this.name,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAllDatas(params)
        .then((res) => {
          console.log(res);
          if (res.code === 200 && res.data.Success) {
            this.tableData = res.data.Datas;
            this.pageParams.totalResult = res.data.TotalRows;
            this.loading = false;
          } else {
            this.loading = false;
            this.$message(res.data.Content || res.message.msg);
          }
        })
        .catch((err) => {
          console.log(err);
        });
    },

    delets(row) {
      this.$confirm("此操作将删除该数据, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          DeleteData({cid:row.CID}).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message({
                type: "success",
                message: "删除成功!",
              });
              this.GetAllDatas();
            } else {
              this.$message.error("删除数据失败");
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

    // 提交
    submitForm(formName,show) {
      this.$refs[formName].validate((valid) => {
        if (!valid) {
          console.log(valid);
          if (this.flag) {
            AddData(this.ruleForm).then((res) => {
              if (res.code === 200 && res.data.Success) {
                this.showModal = show||false;
                this.$message.success(res.data.Content);
                this.GetAllDatas();
              } else {
                this.$message.error(res.data.Content);
              }
            });
          } else {
            UpdateData(this.ruleForm).then((res) => {
              if (res.code === 200 && res.data.Success) {
                this.showModal = false;
                this.$message.success(res.data.Content);
                this.GetAllDatas();
              } else {
                this.$message.error(res.data.Content);
              }
            });
          }
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    edit(row) {
      this.title = "编辑";
      this.ruleForm = JSON.parse(JSON.stringify(row));
      this.flag = false;
      this.showModal = true;
      //this.rowObj=row
    },
    // 关闭
    cancel() {
      this.showModal = false;
    },

    //查询
    onSubmit() {
      this.loading = true;
      this.GetAllDatas();
    },
    //重置
    reset() {
      this.name = "";
      this.loading = true;
      this.GetAllDatas();
    },
    //分页
    pageChange() {
      this.loading = true;

      this.GetAllDatas();
    },
  },
};
</script>
<style lang="scss" scoped>
.PackingRules {
  padding: 5px 10px 10px 10px;
  background: #fff;
  height: calc(100vh - 140px);

  :deep(.vxe-form .vxe-form--item) {
    padding: 5px .5em;
  }

  //用表格高度去撑起
  .vxe-table--body-wrapper {
    height: calc(100vh - 270px);
  }

  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 295px);
  }

  // .vxe-table--render-default .vxe-body--column>.vxe-cell {
  //   overflow: hidden;
  //   text-overflow: ellipsis;
  //   white-space: nowrap;
  //   line-height: 3;
  // }

  .vxe-body--column {
    font-size: 12px;
  }

  .el-form-item__error {
    line-height: 5px;
  }
}
</style>
