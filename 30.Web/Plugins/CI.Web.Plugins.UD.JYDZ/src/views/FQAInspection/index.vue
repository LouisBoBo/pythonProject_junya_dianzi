<template>
  <div class="FQAInspection">
    <div style="display: flex">
      <div class="firstInspection_left">
        <el-form :rules="rules" ref="form" :model="form" label-width="80px">
          <el-form-item label="员工账号" prop="code">
            <el-input
              :disabled="disabeld"
              style="width: 97%"
              @change="screenBtn"
              @keyup.enter.native="screenBtn"
              v-model="form.code"
              size="small"
            ></el-input>
          </el-form-item>
          <el-form-item label="员工名称" prop="name">
            <el-input
              :disabled="disabeld"
              style="width: 97%"
              v-model="form.name"
              size="small"
            ></el-input>
          </el-form-item>
          <el-form-item label="选择模板" prop="model">
            <el-select
              :disabled="disabeld"
              filterable
              style="width: 97%"
              size="small"
              v-model="form.model"
              placeholder="请选择模板"
            >
              <el-option
                v-for="item in options"
                :label="item.CTEMPLATE_NAME"
                :value="item.CTEMPLATE_ID"
              ></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="板类型" prop="process">
            <el-select
              :disabled="disabeld"
              filterable
              style="width: 97%"
              size="small"
              @change="changeProcess"
              v-model="form.process"
              placeholder="请选板类型"
            >
              <el-option label="批量板" value="批量板"></el-option>
              <el-option label="返工板" value="返工板"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item
            v-if="this.form.process == '批量板' && modelNo"
            label="工单编号"
            prop="number"
          >
            <el-input
              :disabled="disabeld"
              @keyup.enter.native="GetInfoByNo"
              placeholder="请输入工单号"
              v-model="form.number"
              style="width: 97%"
              size="small"
            >
              <!-- <el-button slot="append" icon="el-icon-search" @click="codeBtn"></el-button> -->
            </el-input>
          </el-form-item>
          <el-form-item
            v-if="this.form.process == '返工板'"
            label="产品型号"
            prop="CITEM_NO"
          >
            <el-input
              :disabled="disabeld"
              placeholder="请输入产品型号"
              v-model="form.CITEM_NO"
              style="width: 97%"
              size="small"
            >
              <!-- <el-button slot="append" icon="el-icon-search" @click="codeBtn"></el-button> -->
            </el-input>
          </el-form-item>
        </el-form>
        <div class="DESC_TITLE">
          <div
            style="position: relative; width: 98%; display: inline-block"
            v-for="(item, index) in dataTable"
          >
            <el-button
              :disabled="disabeld"
              style="position: absolute; right: 4%"
              size="mini"
              type="danger"
              @click="deletecodeBtn(index)"
              >删除</el-button
            >
            <el-descriptions :title="item.CMO_LOT" :column="1">
              <el-descriptions-item label="产品型号">{{
                item.CITEM_NO
              }}</el-descriptions-item>
              <el-descriptions-item label="流程卡号">{{
                item.CLOT
              }}</el-descriptions-item>
              <el-descriptions-item label="工单数量">
                <el-tag size="small">{{ item.CPLAN_QTY }}</el-tag>
                &nbsp;&nbsp;
                <el-select
                  size="mini"
                  style="width: 26%; margin-left: 8px"
                  v-model="item.CUNIT"
                  placeholder="请选择"
                >
                  <el-option label="PCS" value="PCS"> </el-option>
                  <el-option label="PNL" value="PNL"> </el-option>
                </el-select>
              </el-descriptions-item>

              <el-descriptions-item label="检验数量">
                <el-input
                  :disabled="disabeld"
                  style="width: 97%"
                  v-model="item.CINSPECT_QTY"
                  size="mini"
                ></el-input>
              </el-descriptions-item>
            </el-descriptions>
          </div>
        </div>
        <div style="text-align: right">
          <el-button size="small" type="primary" @click="onSubmit('form')"
            >检验</el-button
          >
          <el-button size="small" @click="editSubmit">修改</el-button>
        </div>
      </div>

      <div class="firstInspection_right">
        <el-input
          v-if="tableData.length > 0"
          type="textarea"
          :rows="2"
          placeholder="备注"
          v-model="textarea"
        ></el-input>
        <div class="firstInspection_main" v-if="tableData.length > 0">
          <div
            class="firstInspection_item"
            v-for="item in tableData"
            v-if="item.CIS_PHYSICS_LAB != 'Y'"
          >
            <div class="firstInspection_item_name">
              <span v-if="item.CIS_MUST == 'Y'" style="color: red"
                >*&nbsp;</span
              >
              <span v-else>&nbsp;&nbsp;</span>
              {{ item.CTEMPLATE_ITEM_NAME }}
            </div>
            <div style="width: 60%">
              <div v-if="item.CINPUT_TYPE == 0">
                <div
                  v-if="item.CINPUT_COUNT > 1"
                  style="display: flex; flex-wrap: wrap"
                >
                  <el-input
                    style="width: 30%"
                    v-for="(ele, index) in item.CINPUT_VALUE"
                    :key="index"
                    type="text"
                    size="mini"
                    placeholder="请输入"
                    @change="inputchange1(item.CINPUT_VALUE, item)"
                    v-model="item.CINPUT_VALUE[index]"
                  ></el-input>
                </div>
                <div v-if="item.CIS_COMPUTE_ITEM == 'Y'">自动计算不用填写</div>
                <el-input
                  v-show="item.CIS_COMPUTE_ITEM != 'Y'"
                  v-if="!(item.CINPUT_COUNT > 1)"
                  type="text"
                  size="mini"
                  style="width: 80%"
                  placeholder="请输入"
                  @change="inputchange1(item.CINPUT_VALUE, item)"
                  v-model="item.CINPUT_VALUE"
                ></el-input>
                <span slot="append">{{ item.CUNIT }}</span>
              </div>

              <div
                v-if="item.CINPUT_TYPE == 1"
                style="display: flex; flex-wrap: wrap"
              >
                <div
                  style="width: 30%"
                  v-if="item.CINPUT_COUNT > 1"
                  v-for="(ele, index) in item.CINPUT_VALUE"
                >
                  <el-input
                    :key="index"
                    size="mini"
                    placeholder="请输入数值"
                    @change="inputchange1(item.CINPUT_VALUE, item)"
                    v-model="item.CINPUT_VALUE[index]"
                  ></el-input>
                  <div
                    v-if="resultChange(item.CINPUT_VALUE[index], item)"
                    style="color: red; font-size: 12px"
                  >
                    {{
                      item.CTYPE == 2
                        ? "值必须" +
                          item.CCOMPUTE_SYMBOL1 +
                          item.CSTANDARD_VALUE
                        : "范围值：" + item.CIS_SHOW_TOLERANCE == "Y"
                        ? item.CSTANDARD_MIN_VALUE -
                          item.LOWER_TOLERANCE +
                          "-" +
                          (item.CSTANDARD_MAX_VALUE + item.UPPER_TOLERANCE)
                        : item.CSTANDARD_MIN_VALUE -
                          item.LOWER_TOLERANCE +
                          "-" +
                          (item.CSTANDARD_MAX_VALUE + item.UPPER_TOLERANCE)
                    }}

                    [录入值不在范围内]
                  </div>
                </div>

                <div v-if="!(item.CINPUT_COUNT > 1)">
                  <vxe-input
                    v-model="item.CINPUT_VALUE"
                    size="mini"
                    @change="inputchange1(item.CINPUT_VALUE, item)"
                    placeholder="请输入数值"
                    type="number"
                  ></vxe-input>
                  <span>{{ item.CUNIT }}</span>
                  <div
                    v-if="resultChange(item.CINPUT_VALUE, item)"
                    style="color: red; font-size: 12px"
                  >
                    {{
                      item.CTYPE == 2
                        ? "值必须" +
                          item.CCOMPUTE_SYMBOL1 +
                          item.CSTANDARD_VALUE
                        : "范围值：" + item.CIS_SHOW_TOLERANCE == "Y"
                        ? item.CSTANDARD_MIN_VALUE -
                          item.LOWER_TOLERANCE +
                          "-" +
                          (item.CSTANDARD_MAX_VALUE + item.UPPER_TOLERANCE)
                        : item.CSTANDARD_MIN_VALUE +
                          "-" +
                          item.CSTANDARD_MAX_VALUE
                    }}

                    [录入值不在范围内]
                  </div>
                </div>

                <el-input
                  v-if="item.CIS_SHOW_STANDARD == 'Y'"
                  size="mini"
                  style="width: 50%"
                  v-model="item.CSTANDARD_MAX_VALUE"
                  placeholder="上限值"
                ></el-input>

                <el-input
                  v-if="item.CIS_SHOW_STANDARD == 'Y'"
                  size="mini"
                  style="width: 50%"
                  v-model="item.CSTANDARD_MIN_VALUE"
                  placeholder="下限值"
                ></el-input>
              </div>

              <div v-if="item.CINPUT_TYPE == 4">
                <el-select
                  v-model="item.CINPUT_VALUE"
                  placeholder="请选择"
                  size="mini"
                  @change="inputchange1(item.CINPUT_VALUE, item)"
                >
                  <el-option
                    v-for="item in getOptions(item.CLIST_SOURCE)"
                    :key="item"
                    :label="item"
                    :value="item"
                  >
                  </el-option>
                </el-select>
              </div>

              <div v-if="item.CINPUT_TYPE == 5">
                <el-select
                  v-model="item.CINPUT_VALUE"
                  filterable
                  size="mini"
                  allow-create
                  default-first-option
                  placeholder="请选择"
                  @change="inputchange1(item.CINPUT_VALUE, item)"
                >
                  <el-option
                    v-for="item in getOptions(item.CLIST_SOURCE)"
                    :key="item"
                    :label="item"
                    :value="item"
                  >
                  </el-option>
                </el-select>
              </div>

              <div v-if="item.CINPUT_TYPE == 6">
                <el-select
                  @change="inputchange1(item.CINPUT_VALUE, item)"
                  size="mini"
                  v-model="item.CINPUT_VALUE"
                  multiple
                  filterable
                  placeholder="请选择"
                >
                  <el-option
                    v-for="item in getOptions(item.CLIST_SOURCE)"
                    :key="item"
                    :label="item"
                    :value="item"
                  >
                  </el-option>
                </el-select>
              </div>

              <div v-if="item.CINPUT_TYPE == 8">
                <el-radio-group
                  size="mini"
                  v-model="item.CINPUT_VALUE"
                  @change="inputchange(item.CINPUT_VALUE, item)"
                >
                  <el-radio-button
                    v-for="ele in getOption(item.CLIST_SOURCE)"
                    :label="ele"
                  ></el-radio-button>
                </el-radio-group>
              </div>

              <div v-if="item.CINPUT_TYPE == 2">
                <el-date-picker
                  @change="inputchange1(item.CINPUT_VALUE, item)"
                  size="mini"
                  v-model="item.CINPUT_VALUE"
                  type="datetime"
                  placeholder="选择日期时间"
                >
                </el-date-picker>
              </div>

              <div v-if="item.CIS_SHOW_STANDARD == 'Y'">
                标准值：{{ item.CSTANDARD_VALUE }}
              </div>

              <div style="display: flex">
                <div
                  v-if="
                    item.CIS_SHOW_STANDARD == 'Y' && item.CINPUT_TYPE != '1'
                  "
                  style="display: flex"
                >
                  <div>上限值：{{ item.CSTANDARD_MAX_VALUE }}</div>
                  <div>下限值：{{ item.CSTANDARD_MIN_VALUE }}</div>
                </div>
                <div
                  v-if="item.CIS_SHOW_TOLERANCE == 'Y'"
                  style="display: flex"
                >
                  <div>上公差：{{ item.UPPER_TOLERANCE }}</div>
                  <div>下公差：{{ item.LOWER_TOLERANCE }}</div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div
          style="margin-top: 10px; text-align: center"
          v-show="tableData.length > 0"
        >
          <el-button
            v-if="empyData1.length === 1"
            style="width: 100px"
            size="small"
            type="primary"
            @click="duplicatedRecord()"
            >复制上次记录</el-button
          >

          <el-button
            v-if="empyData.length === 1"
            :disabled="!disabeld"
            style="width: 200px"
            size="small"
            type="primary"
            @click="SaveTest()"
            >保存产品检验标准</el-button
          >

          <!-- <el-button :disabled="!disabeld" style="width: 200px" size="small" type="primary"
                        @click="addSave()">新增项目</el-button> -->

          <el-button
            :disabled="!disabeld"
            style="width: 200px"
            size="small"
            type="primary"
            @click="onSave('form')"
            >提交</el-button
          >
        </div>
      </div>
    </div>
    <vxe-modal
      v-model="showModal"
      v-if="showModal"
      width="700"
      title="选择工单"
    >
      <template #default>
        <div>
          <el-input
            style="width: 65%; margin-bottom: 10px"
            size="mini"
            v-model="condition"
            @keyup.enter.native="screenBtn1"
            placeholder="关键字"
          />&nbsp;&nbsp;
          <vxe-button
            type="submit"
            status="primary"
            size="small"
            @click="screenBtn1"
            text-align="right"
            >查询</vxe-button
          >
        </div>
        <div class="modelList">
          <el-checkbox-group v-model="checked">
            <el-checkbox
              :label="item.CMO_LOT"
              :key="item.CID"
              v-for="item in checkedList"
              style="width: 45%; display: inline-block"
            >
              <el-descriptions
                title="工单-产品"
                :column="1"
                style="width: 43%; display: inline-block"
              >
                <el-descriptions-item label="工单">
                  <el-tag size="small">{{
                    item.CMO_LOT
                  }}</el-tag></el-descriptions-item
                >
                <el-descriptions-item label="产品">
                  {{ item.CITEM_NO }}</el-descriptions-item
                >
                <el-descriptions-item label="流程卡">
                  {{ item.CLOT }}</el-descriptions-item
                >
              </el-descriptions>
            </el-checkbox>
          </el-checkbox-group>
        </div>

        <div style="text-align: right; margin-top: 10px; margin-right: 20px">
          <vxe-button
            type="submit"
            status="primary"
            @click="submitForm"
            text-align="right"
            >保存</vxe-button
          >
          <vxe-button type="reset" @click="cancel" style="text-align: right"
            >取消</vxe-button
          >
        </div>
      </template>
    </vxe-modal>

    <el-dialog
      width="30%"
      top="16%"
      title="结果判定"
      :visible.sync="dialogTableVisible"
    >
      <div>
        <div>{{ title }}</div>
        <br />
        <!-- <el-radio-group v-model="dispose">
          <el-radio label="MRB">MRB</el-radio>
          <el-radio label="UAI">UAI</el-radio>
          <el-radio label="返工">返工</el-radio>
        </el-radio-group> -->
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogTableVisible = false">取 消</el-button>
        <el-button type="primary" @click="isok">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="结果判定"
      width="30%"
      top="16%"
      :visible.sync="dialogTableVisible1"
    >
      <div>
        <div>请手动判定检验结果：</div>

        <el-radio-group v-model="rowResult">
          <el-radio label="Acc">Acc</el-radio>
          <el-radio label="Rej">Rej</el-radio>
        </el-radio-group>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="cancelTable">取 消</el-button>
        <el-button type="primary" @click="delok">确 定</el-button>
      </div>
    </el-dialog>

    <el-dialog title="新增" width="30%" top="16%" :visible.sync="addshowModal">
      <div>
        <div>
          <div style="margin-bottom: 10px">
            <span style="color: red">*</span> 项目名：
          </div>
          <el-input
            style="width: 97%; margin-bottom: 10px"
            v-model="formLine.name"
            size="small"
          ></el-input>
        </div>
        <div>
          <div style="margin-bottom: 10px">标准值：</div>
          <div style="display: flex; width: 77%; margin-bottom: 10px">
            <div style="width: 120px">下限</div>
            <el-input
              placeholder="请输入下限"
              v-model="formLine.NumLow"
              size="small"
            ></el-input
            >&nbsp;&nbsp;&nbsp;
            <div style="width: 120px">上限</div>
            <el-input
              placeholder="请输入上限"
              v-model="formLine.NumUp"
              size="small"
            ></el-input>
          </div>
          <div style="display: flex; width: 77%; margin-bottom: 10px">
            <div style="width: 120px">下公差</div>
            <el-input
              placeholder="请输入下公差"
              v-model="formLine.ErrandLow"
              size="small"
            ></el-input
            >&nbsp;&nbsp;&nbsp;
            <div style="width: 120px">上公差</div>
            <el-input
              placeholder="请输入上公差"
              v-model="formLine.ErrandUp"
              size="small"
            ></el-input>
          </div>
        </div>
        <div>
          <div style="margin-bottom: 10px">
            <span style="color: red">*</span>结果值：
          </div>
          <el-input
            style="width: 97%; margin-bottom: 10px"
            v-model="formLine.Result"
            size="small"
          ></el-input>
        </div>
        <div>
          <div style="margin-bottom: 10px">单位：</div>
          <el-input
            style="width: 97%"
            v-model="formLine.unit"
            size="small"
          ></el-input>
        </div>
        <div style="display: flex; margin: 10px 0">
          <div style="margin-bottom: 10px">检验结果：</div>
          <el-radio-group v-model="formLine.result1">
            <el-radio :label="1">Acc</el-radio>
            <el-radio :label="2">Rej</el-radio>
          </el-radio-group>
        </div>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button
          @click="
            () => {
              size = 'small';
              addshowModal = false;
            }
          "
          >取 消</el-button
        >
        <el-button size="small" type="primary" @click="addsaveOk"
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>
<script>
import {
  GetEmpolyInfo,
  GetInfoByNo,
  GetItemById,
  GetMoByProcess,
  GetTemplateItemById,
  Save,
  UpdateInspection,
  GetDetailsByTypeNo,
  GetPreviousInspectRecord,
  SaveNoOrder,
} from "./Api";
import { getLocalStorageStore } from "@/util/setStore";
export default {
  name: "FQAInspection",
  components: {},
  data() {
    return {
      fileList: [],
      radio1: "",
      value1: "",
      textarea: "",
      active: 1,
      showModal: false,
      options: [],
      options1: [],
      form: {
        code: getLocalStorageStore("userInfo")?.CUSER_NAME || "lh",
        name: getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "刘浩",
        model: "278256105275462",
        process: "批量板",
        number: "",
        CITEM_NO: "",
      },
      rules: {
        code: [
          { required: true, message: "员工账号不能为空", trigger: "blur" },
        ],
        name: [
          { required: true, message: "员工名称不能为空", trigger: "blur" },
        ],
        model: [{ required: true, message: "模板不能为空", trigger: "change" }],
        process: [
          { required: true, message: "工序不能为空", trigger: "change" },
        ],
        number: [
          { required: true, message: "工单编号不能为空", trigger: "blur" },
        ],
        CITEM_NO: [
          { required: true, message: "产品型号不能为空", trigger: "blur" },
        ],
      },

      checked: [],
      checkedList: [],
      condition: "",
      dataTable: [],
      dataTable1: [],
      tableData: [],
      dispose: "",
      rowResult: "",
      dialogTableVisible: false,
      dialogTableVisible1: false,
      title: "",
      paramsList: [],
      disabeld: false,
      addshowModal: false,
      formLine: {
        name: "",
        NumLow: "",
        NumUp: "",
        ErrandLow: "",
        ErrandUp: "",
        Result: "",
        unit: "",
        result1: 1,
      },
      flag: false,
      fln: false,
      empyData: [],
      empyData1: [],
    };
  },

  created() {
    // this.$nextTick(() => {
    //     // 手动将表格和工具栏进行关联
    //     });
  },
  mounted() {
    this.getAll();
  },
  computed: {
    modelNo() {
      return ![
        "281524974280774",
        "278256105144390",
        "289137648590918",
      ].includes(this.form.model);
    },
  },
  methods: {
    // 数组去重
    uniqueByItenId(array) {
      const seen = new Set();
      return array.filter((item) => {
        if (!seen.has(item.CITEM_ID)) {
          seen.add(item.CITEM_ID);
          return true;
        }
        return false;
      });
    },

    GetDetailsByTypeNo() {
      GetDetailsByTypeNo({ code: "QM_IPQC" }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.empyData = res.data.Data.filter(
            (item) =>
              item.CPARAM_CODE === "QM_IPQC_HIDE_STANDARD" &&
              item.CPARAM_VALUE === "1"
          );
          this.empyData1 = res.data.Data.filter(
            (item) =>
              item.CPARAM_CODE === "QM_IPQC_HIDE_COPY" &&
              item.CPARAM_VALUE === "1"
          );
        }
      });
    },

    // 保存产品检验标准
    SaveTest() {
      let arr = this.uniqueByItenId(this.dataTable);
      let data = [];
      arr.forEach((item) => {
        this.tableData.forEach((item1) => {
          if (item1.CINPUT_TYPE == 1) {
            data.push({
              CITEM_ID: item.CITEM_ID,
              CPROCESS_ID: this.form.process,
              CTEMP_ID: this.form.model,
              CTEMP_ITEM_ID: item1.CID,
              CSTANDARD_VALUE: item1.CSTANDARD_VALUE
                ? item1.CSTANDARD_VALUE
                : null,
              CMAX_STANDARD: item1.CSTANDARD_MAX_VALUE,
              CMIN_STANDARD: item1.CSTANDARD_MIN_VALUE,
            });
          }
        });
      });
      UpdateInspection(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          // this.tableData = [];
          // this.dataTable = [];
          // this.disabeld = false;
          // this.form= {
          //   code: "",
          //   name: "",
          //   model: "",
          //   process: "",
          //   number: "",
          // }
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 复制记录
    duplicatedRecord() {
      let params = {
        templateId: this.form.model,
        processId: this.form.process,
        orderNo: this.form.number,
      };
      GetPreviousInspectRecord(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas?.length > 0) {
            res.data.Datas.forEach((imte) => {
              this.tableData.forEach((item1) => {
                if (item1.CTEMPLATE_ITEM_CODE == imte.CTEMPLATE_ITEM_CODE) {
                  if (imte.CINPUT_TYPE == 6) {
                    item1.CINPUT_VALUE = imte.CINPUT_VALUE.split(";");
                  } else {
                    item1.CINPUT_VALUE = imte.CINPUT_VALUE;
                  }
                }
              });
            });
          } else {
            this.$message.error("没有可复制的数据");
          }
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    addsaveOk() {
      if (this.formLine.name == "") {
        this.$message.error("项目名不能为空");
        return;
      }
      if (this.formLine.Result == "") {
        this.$message.error("结果值不能为空");
        return;
      }
      let object = {
        CTEMPLATE_ITEM_ID: 0,
        CTEMPLATE_ITEM_NAME: this.formLine.name,
        CTEMPLATE_ITEM_DESC: "",
        CSEQ: 1,
        CTEMPLATE_ITEM_TAG: "",
        CSTANDARD_VALUE: "",
        CUNIT: this.formLine.unit ? this.formLine.unit : "",
        CSTANDARD_MAX_VALUE: this.formLine.NumUp ? this.formLine.NumUp : "",
        CSTANDARD_MIN_VALUE: this.formLine.NumLow ? this.formLine.NumLow : "",
        CALARM_MAX_VALUE: this.formLine.NumUp ? this.formLine.NumUp : "",
        CALARM_MIN_VALUE: this.formLine.NumLow ? this.formLine.NumLow : "",
        CINPUT_VALUE: this.formLine.Result,
        CRESULT: "OK",
        CCHECK_CONTENT: 0,
        CCHECK_CONTENT_NAME: "",
        CCHECK_WAY: 0,
        CDEFAULT_VALUE: "",
        CDEFAULT_VALUE_TYPE: "",
        CDEVIATION_TYPE: 0,
        CENTERPRISE_CODE: 0,
        CINPUT_TYPE: 0,
        CIS_CHECK_RESULT: "N",
        CINSTANCE_ID: "",
        CIS_CHEMISTAY_LAB: "",
        CIS_KEY_ITEM: "",
        CIS_MUST: "N",
        CIS_PHYSICS_LAB: "",
        CIS_SHOW_STANDARD: "N",
        CITEM_FREQ_PERIOD_ID: 0,
        CLIST_SOURCE: null,
        CLIST_SOURCE_TYPE: 0,
        CORG_CODE: 0,
        // CRESULT:this.formLine.result,
        CREGEX_NAME: null,
        CROWREMARK: "",
        CSTANDARD_MAX_ALLOW: "Y",
        CSTANDARD_MIN_ALLOW: "Y",
        CSTANDARD_VALUE_TYPE: "",
        CTEMPLATE_ITEM_CODE: "",
        CTOOL_ID: 0,
      };
      if (this.formLine.NumUp && this.formLine.NumLow) {
        if (
          Number(this.formLine.Result) >=
            Number(this.formLine.NumLow - this.formLine.ErrandLow) &&
          Number(this.formLine.Result) <=
            Number(this.formLine.NumUp + this.formLine.ErrandUp)
        ) {
          this.formLine.result1 = 1;
          object.CRESULT = "OK";
        } else {
          this.formLine.result1 = 2;
          object.CRESULT = "NG";
        }
      } else if (this.formLine.NumUp) {
        if (
          Number(this.formLine.Result) <=
          Number(this.formLine.NumUp + this.formLine.ErrandUp)
        ) {
          this.formLine.result1 = 1;
          object.CRESULT = "OK";
        } else {
          this.formLine.result1 = 2;
          object.CRESULT = "NG";
        }
      } else if (this.formLine.NumLow) {
        if (
          Number(this.formLine.Result) >=
          Number(this.formLine.NumLow - this.formLine.ErrandLow)
        ) {
          this.formLine.result1 = 1;
          object.CRESULT = "OK";
        } else {
          this.formLine.result1 = 2;
          object.CRESULT = "NG";
        }
      }

      if (this.formLine.result1 === 1) {
        object.CRESULT = "OK";
      } else {
        object.CRESULT = "NG";
      }

      this.tableData.push(object);

      this.addshowModal = false;
    },
    //新增项目
    addSave() {
      this.formLine = {
        name: "",
        NumLow: "",
        NumUp: "",
        ErrandLow: "",
        ErrandUp: "",
        Result: "",
        unit: "",
        result: 1,
      };
      this.addshowModal = true;
    },
    handlePreview() {},
    handleRemove() {},
    // CLIST_SOURCE
    inputchange(value, item) {
      if (item.CIS_CHECK_RESULT == "Y") {
        if (
          "√" == value ||
          value == "OK" ||
          value == "是" ||
          value == "已做" ||
          value == "ACC"
        ) {
          item.CRESULT = "OK";
        } else {
          item.CRESULT = "NG";
        }
      } else {
        item.CRESULT = 1;
      }
    },
    inputchange1(value, item) {
      if (item.CIS_CHECK_RESULT == "Y") {
        item.CRESULT = "OK";
      } else {
        item.CRESULT = 1;
      }
    },
    //下拉选择
    getOptions(value) {
      return value.split(";").filter((item) => item !== "") || [];
    },
    //校验
    resultChange(value, item) {
      var flag = false;
      var fln = false;
      if (item.CIS_CHECK_RESULT == "Y") {
        if (item.CTYPE == 2) {
          if (item.CCOMPUTE_SYMBOL1 == "≥") {
            if (value >= Number(item.CSTANDARD_VALUE)) {
              fln = false;
            } else {
              fln = true;
            }
          }
          if (item.CCOMPUTE_SYMBOL1 == "≤") {
            if (value <= Number(item.CSTANDARD_VALUE)) {
              fln = false;
            } else {
              fln = true;
            }
          }
          if (item.CCOMPUTE_SYMBOL1 == "＞") {
            if (value > Number(item.CSTANDARD_VALUE)) {
              fln = false;
            } else {
              fln = true;
            }
          }
          if (item.CCOMPUTE_SYMBOL1 == "＜") {
            if (value < Number(item.CSTANDARD_VALUE)) {
              fln = false;
            } else {
              fln = true;
            }
          }
          if (item.CCOMPUTE_SYMBOL1 == "=") {
            if (value == Number(item.CSTANDARD_VALUE)) {
              fln = false;
            } else {
              fln = true;
            }
          }
        } else {
          if (!!value) {
            if (
              item.UPPER_TOLERANCE + item.CSTANDARD_MAX_VALUE >= value &&
              item.CSTANDARD_MIN_VALUE - item.LOWER_TOLERANCE <= value
            ) {
              flag = false;
            } else {
              flag = true;
            }
          }

          if (item.CIS_CHECK_RESULT == "Y") {
            if (flag == true) {
              item.CRESULT = "NG";
            } else {
              item.CRESULT = "OK";
            }
          } else {
            item.CRESULT = "OK";
          }
        }
      }
      this.flag = flag;
      this.fln = fln;
      return flag || fln;
      // return true
    },
    deletecodeBtn(index) {
      this.dataTable.splice(index, 1);
      this.$message.success("操作成功");
    },
    GetInfoByNo() {
      if (this.form.code == "") {
        this.$message.error("请输入员工账号");
        return;
      }
      var arr = this.dataTable.filter(
        (item) => item.CMO_LOT == this.form.number
      );
      if (arr && arr.length > 0) {
        this.$message.error("工单已存在，请不要重复添加");
        return;
      } else {
        GetInfoByNo({ orderNo: this.form.number }).then((res) => {
          if (res.code === 200 && res.data.Success) {
            this.dataTable1 = res.data.Datas[0];
            var text = {
              CID: res.data.Datas[0].CID,
              CITEM_NO: res.data.Datas[0].CITEM_NO,
              CITEM_VERSION: res.data.Datas[0].CITEM_VERSION,
              CLOT: res.data.Datas[0].CMO_LOT,
              CMO_LOT: res.data.Datas[0].CORDER_NO,
              CPLAN_QTY: res.data.Datas[0].CPLAN_QTY,
              CITEM_ID: res.data.Datas[0].CITEM_ID,
              CUNIT: "PNL",
            };
            this.dataTable = [...this.dataTable, text];
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }
    },
    getAll() {
      if (this.form.code == "") {
        return;
      }
      const params = {
        condition: "",
        user: this.form.code,
      };
      GetItemById(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.options = res.data.Datas;
        }
      });
    },
    changeProcess() {
      this.form.number = "";
    },
    screenBtn() {
      GetEmpolyInfo({ Code: this.form.code }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.form.name = res.data.Datas[0].Name;
          this.getAll();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    codeBtn() {
      if (this.form.code == "") {
        this.$message.error("请输入员工账号");
        return;
      }
      if (this.form.process == "") {
        this.$message.error("请选择工序");
      } else {
        this.GetMoByProcess();
        this.showModal = true;
      }
    },
    getOption(value) {
      return value.split(";").filter((item) => item !== "") || [];
    },
    screenBtn1() {
      this.checked = [];
      this.GetMoByProcess();
    },
    submitForm() {
      if (this.checked.length == 0) {
        return;
      } else {
        var brr = [];
        this.checked.forEach((element) => {
          var arr = this.dataTable.filter((item) => item.CMO_LOT == element);
          if (arr && arr.length == 1) {
            brr.push(arr[0]?.CMO_LOT);
          }
        });
        if (brr.length > 0) {
          var crr = brr.join(",");
          this.$alert(
            <div style="color:red; overflow-wrap: break-word; ">
              所选工单{crr}已存在，请不要重复选择
            </div>,
            "提示",
            {
              confirmButtonText: "确定",
              callback: (action) => {
                return;
              },
            }
          );
        } else {
          this.form.number = JSON.parse(
            JSON.stringify(this.checked[this.checked.length - 1])
          );
          this.checked.forEach((element) => {
            var arr = this.checkedList.filter(
              (item) => item.CMO_LOT == element
            );
            if (arr && arr.length == 1) {
              this.dataTable.push(arr[0]);
            }
          });
          this.checked = [];
          this.showModal = false;
        }
      }
    },
    cancel() {
      this.checked = [];
      this.showModal = false;
    },
    GetMoByProcess() {
      const params = {
        procesdId: this.form.process,
        condition: this.condition,
      };
      GetMoByProcess(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.checkedList = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },

    cancelTable() {
      this.rowResult = "";
      this.dispose = "";
      this.dialogTableVisible1 = false;
    },
    onSubmit(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          if (
            this.form.process == "批量板" &&
            !["281524974280774", "278256105144390", "289137648590918"].includes(
              this.form.model
            )
          ) {
            if (this.dataTable.length > 0) {
              var dist = "false";
              this.dataTable.forEach((element) => {
                if (element.CINSPECT_QTY && element.CINSPECT_QTY !== "") {
                  dist = "true";
                }
              });
              if (dist == "false") {
                this.$message.error("检验数量不能为空");
                return;
              }
              GetTemplateItemById({
                templateId: this.form.model,
                ItemNo: this.dataTable[0].CITEM_NO,
                processId: "4445209556600157",
                CITEM_VERSION: this.dataTable[0].CITEM_VERSION,
              }).then((res) => {
                if (res.code === 200 && res.data.Success) {
                  res.data.Datas.forEach((element) => {
                    if (
                      element.CINPUT_COUNT != null &&
                      element.CINPUT_COUNT > 1 &&
                      (element.CINPUT_TYPE == 0 || element.CINPUT_TYPE == 1)
                    ) {
                      element.CINPUT_VALUE = [];
                      for (
                        let index = 0;
                        index < element.CINPUT_COUNT;
                        index++
                      ) {
                        element.CINPUT_VALUE.push(element.CDEFAULT_VALUE);
                      }
                    } else {
                      element.CINPUT_VALUE = element.CDEFAULT_VALUE;
                    }
                  });

                  this.tableData = JSON.parse(JSON.stringify(res.data.Datas));
                  this.GetDetailsByTypeNo();
                  this.disabeld = true;
                } else {
                  this.$message.error(res.data.Content);
                }
              });
            } else {
              this.$message.error("必须选择工单");
            }
          } else {
            GetTemplateItemById({
              templateId: this.form.model,
              ItemNo: "/",
              processId: "4445209556600157",
              CITEM_VERSION: this.dataTable[0].CITEM_VERSION,
            }).then((res) => {
              if (res.code === 200 && res.data.Success) {
                res.data.Datas.forEach((element) => {
                  if (
                    element.CINPUT_COUNT != null &&
                    element.CINPUT_COUNT > 1 &&
                    (element.CINPUT_TYPE == 0 || element.CINPUT_TYPE == 1)
                  ) {
                    element.CINPUT_VALUE = [];
                    for (let index = 0; index < element.CINPUT_COUNT; index++) {
                      element.CINPUT_VALUE.push(element.CDEFAULT_VALUE);
                    }
                  } else {
                    element.CINPUT_VALUE = element.CDEFAULT_VALUE;
                  }
                });

                this.tableData = JSON.parse(JSON.stringify(res.data.Datas));
                this.GetDetailsByTypeNo();
                this.disabeld = true;
              } else {
                this.$message.error(res.data.Content);
              }
            });
          }
        } else {
          return false;
        }
      });
    },
    delok() {
      if (this.rowResult == "") {
        this.$message.error("请选择判定结果");
        return;
      }
      if (this.rowResult == "Rej") {
        this.title = "不合格";
        this.dialogTableVisible = true;
      } else {
        this.Postdata();
      }
    },
    isok() {
      if ((this.title = "不合格")) {
        // if (this.dispose == "") {
        //   message.error("请选择不合格");
        //   return;
        // }
        this.dialogTableVisible = false;
        this.Postdata();
      } else {
        this.rowResult = "Rej";

        this.Postdata();
      }
    },
    onSave() {
      //提交前校验
      debugger;
      let namelist = [];
      let num = 0;
      this.paramsList = [];
      let arr = [];
      let array = JSON.parse(JSON.stringify(this.tableData));
      array.forEach((ele) => {
        console.log(ele, "ele");

        if (Array.isArray(ele.CINPUT_VALUE) && ele.CINPUT_VALUE?.length > 0) {
          // var brr=[]
          // ele.CINPUT_VALUE.forEach(element => {
          //   brr.push(element?.value||element)
          //  });
          if (ele.CIS_CHECK_RESULT == "Y") {
            ele.CINPUT_VALUE.forEach((element) => {
              if (
                ele.UPPER_TOLERANCE + ele.CSTANDARD_MAX_VALUE < element ||
                ele.CSTANDARD_MIN_VALUE - ele.LOWER_TOLERANCE > element
              ) {
                ele.CRESULT = "NG";
              }
            });
          }
          ele.CINPUT_VALUE = ele.CINPUT_VALUE.join(";");
        } else if (
          Array.isArray(ele.CINPUT_VALUE) &&
          ele.CINPUT_VALUE?.length == 0
        ) {
          ele.CINPUT_VALUE = "";
        }

        if (ele.CIS_MUST == "Y" && ele.CIS_PHYSICS_LAB != "Y") {
          if (ele.CINPUT_VALUE == null || ele.CINPUT_VALUE == "") {
            namelist.push(ele.CTEMPLATE_ITEM_NAME);
          }
        }

        if (ele.CIS_CHECK_RESULT == "Y") {
          num++;
        }

        if (ele.CRESULT == "NG") {
          arr.push(ele.CTEMPLATE_ITEM_NAME);
          ele.CRESULT = 0;
        } else if (ele.CRESULT == "OK") {
          ele.CRESULT = 1;
        } else {
          ele.CRESULT = 1;
        }

        this.paramsList.push(ele);
      });

      if (namelist.length > 0) {
        //存在必填未填项

        this.$alert(
          <div style="color:red; overflow-wrap: break-word; ">
            存在必填项未填,名称如下{namelist.toString()}
          </div>,
          "提示",
          {
            confirmButtonText: "确定",
            callback: (action) => {
              return;
            },
          }
        );
        return;
      }

      if (num > 0) {
        if (arr.length > 0) {
          //存在结果为NG
          this.dialogTableVisible = true;
          this.title = "检验结果为Rej";
        } else {
          this.rowResult = "Acc";
          this.Postdata();
        }
      } else {
        this.rowResult = "Acc";
        this.Postdata();
        // this.dialogTableVisible1 = true;
      }
    },

    Postdata() {
      var list = [];
      console.log("this.dataTable", this.dataTable);

      list.push({
        CSCAN_BARCODE: this.dataTable1.CORDER_NO,
        CINSPECT_QTY: this.dataTable1.CINSPECT_QTY,
        CITEM_NO: this.dataTable1.CITEM_NO,
        CITEM_VERSION: this.dataTable1.CITEM_VERSION,
        CITEM_ID: this.dataTable1.CITEM_ID,
        CUSTOMER_CODE: this.dataTable1.CUSTOMER_CODE,
        CCUSTOMER_MODEL: this.dataTable1.CCUSTOMER_MODEL,
        CurrentProcessName: this.dataTable1.CurrentProcessName,
        CurrentProcessID: this.dataTable1.CurrentProcessId || 0,
      });
      var json = {
        InspectInfo: {
          CINSPECT_TYPE: 1,
          CNG_DISPOSAL: this.dispose,
          CPROCESS_ID: "4445209556600157", //工序
          CREMARK: this.textarea,
          CRESULT: this.rowResult == "Acc" ? 1 : 2,
          CTEMPLATE_ID: this.form.model, //模板ID
          CUSER_CREATED: this.form.code, //员工账号
        },
        InspectOrder: list,
        InspectItems: this.paramsList,
        IsYesterday: false,
      };
      //模版绑定工序
      if (
        [
          "278256104788038",
          "281524974280774",
          "280759216148550",
          "278256104943686",
          "278256104554566",
          "289137648590918",
        ].includes(json.InspectInfo.CTEMPLATE_ID)
      ) {
        json.InspectInfo.CPROCESS_ID = "4445209556300046"; //包装/出货
      } else if (
        ["278256105459782", "278256105144390", "281050171867206"].includes(
          json.InspectInfo.CTEMPLATE_ID
        )
      ) {
        json.InspectInfo.CPROCESS_ID = "4445209556600212"; //FQA
      }
      if ("289137648590918" == json.InspectInfo.CTEMPLATE_ID) {
        //无卤素报表归属工序处理
        if (this.paramsList[0].CINPUT_VALUE == "FQC") {
          json.InspectInfo.CPROCESS_ID = "4445209556600157"; //FQC
        }
      }

      if (
        this.form.process == "批量板" &&
        !["281524974280774", "278256105144390", "289137648590918"].includes(
          this.form.model
        )
      ) {
        Save(json).then((res) => {
          if ((res.code = 200 && res.data.Success)) {
            this.$message.success(res.data.Content);
            this.tableData = [];
            this.dataTable = [];
            this.disabeld = false;
            this.dialogTableVisible1 = false;
            this.form.number = "";
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else {
        json.InspectOrder = { CITEM_NO: this.form.CITEM_NO };
        SaveNoOrder(json).then((res) => {
          if ((res.code = 200 && res.data.Success)) {
            this.$message.success(res.data.Content);
            this.tableData = [];
            this.dataTable = [];
            this.disabeld = false;
            this.dialogTableVisible1 = false;
            this.form.number = "";
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }
    },
    editSubmit() {
      this.disabeld = false;
      this.tableData = [];
    },
  },
};
</script>
<style lang="scss">
.FQAInspection {
  padding: 5px 10px 10px 10px;

  height: calc(100vh - 140px);

  .firstInspection_left {
    width: 25%;
    padding: 10px;
    background: #fff;
    margin-right: 10px;

    .DESC_TITLE {
      height: calc(100vh - 510px);
      overflow-y: auto;

      margin-bottom: 10px;
    }
  }

  .firstInspection_right {
    flex: 1;
    background: #fff;
    padding: 10px;
  }

  .modelList {
    height: calc(100vh - 410px);
    overflow-y: auto;
  }

  .firstInspection_main {
    height: calc(100vh - 248px);
    border-bottom: 1px solid #eee;
    overflow-y: auto;
    display: flex;
    justify-content: space-between;
    flex-wrap: wrap;

    .firstInspection_item {
      display: flex;
      // flex-wrap: wrap;
      width: 48%;
      padding: 10px;
    }

    .firstInspection_item_name {
      background: rgba(245, 245, 245);
      width: 40%;
      // height: 34px;
      // line-height: 34px;
      color: #333;
    }
  }

  .el-upload--picture-card {
    width: 50px;
    height: 50px;
    text-align: center;
    line-height: 50px;
  }

  .el-upload-list__item {
    width: 50px !important;
    height: 50px !important;
  }
}
</style>
