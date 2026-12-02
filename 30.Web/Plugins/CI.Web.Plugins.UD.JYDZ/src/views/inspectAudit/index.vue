<template lang="">
  <div class="inspectAudit">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="display: flex; margin-right: 10px">
          <el-button type="success" size="mini" @click="adopt">通过</el-button>
          <el-button type="danger" size="mini" @click="refuse">驳回</el-button>
        </div>
      </template>
      <template #tools>
        <div style="display: flex">
          <!-- 检验类型 -->
          <div
            style="
              display: flex;
              align-items: center;
              width: 18%;
              margin-right: 5px;
            "
          >
            <span>检验类型：</span>
            <el-select
              clearable
              v-model="valueMI"
              style="width: 60%"
              placeholder="请选择检验类型"
              size="mini"
            >
              <el-option
                v-for="item in typeId"
                :key="item.Code"
                :label="item.Name"
                :value="item.Code"
              >
              </el-option>
            </el-select>
          </div>
          <!-- 检验工序 -->
          <div style="display: flex; align-items: center; width: 20%">
            <span>模板：</span>
            <el-select
              filterable
              style="width: 200px"
              clearable
              v-model="formwork"
              size="mini"
            >
              <el-option
                v-for="item in formworkOption"
                :key="item.CTEMPLATE_ID"
                :label="item.CTEMPLATE_NAME"
                :value="item.CTEMPLATE_ID"
              >
              </el-option>
            </el-select>
          </div>
          <!-- 工单号 -->
          <!-- <div style="display:flex;align-items:center;width:18%">
            <span>工单：</span>
            <el-input
            clearable
              style="width:65%; margin: 0 5px"
              size="mini"
              v-model="orderValue"
              @keyup.enter.native="screenBtn"
              placeholder="工单号"
            />
          </div> -->
          <!-- 产品型号 -->
          <div style="display: flex; align-items: center; width: 18%">
            <span>型号：</span>
            <el-input
              clearable
              style="width: 65%; margin: 0 5px"
              size="mini"
              v-model="typeValue"
              placeholder="产品型号"
              @keyup.enter.native="screenBtn"
            />
          </div>
          <!-- 时间 -->
          <div style="display: flex; align-items: center; width: 33%">
            <span>时间：</span>
            <el-date-picker
              style="width: 85%"
              size="mini"
              v-model="dataValue"
              value-format="yyyy-MM-dd HH:mm:ss"
              type="datetimerange"
              align="right"
              :default-time="[
                timeDate,
                timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
              ]"
            >
            </el-date-picker>
          </div>
          <div style="display: flex; align-items: center">
            <el-button
              size="mini"
              type="primary"
              content="查询"
              icon="el-icon-search"
              @click="screenBtn"
              >查询</el-button
            >
            <el-button
              type="info"
              content="重置"
              @click="reset"
              size="mini"
              icon="el-icon-refresh-right"
              >重置</el-button
            >
          </div>
        </div>
      </template>
    </vxe-toolbar>

    <vxe-table
      border
      ref="xTable1"
      :loading="loading"
      :data="tableData"
      :row-config="{ isHover: true, isCurrent: true }"
    >
      <vxe-column sortable type="checkbox" width="60" align="center">
      </vxe-column>
      <vxe-column sortable field="CINSPECT_TYPE" title="检验类型"> </vxe-column>
      <vxe-column sortable field="CPROCESS_NAME" title="工序"></vxe-column>
      <vxe-column sortable field="CTEMPLATE_NAME" title="模板名称"></vxe-column>
      <!-- 
      <vxe-column sortable
        field="CSCAN_BARCODE"
        title="工单编号"
        show-overflow
      ></vxe-column> -->
      <vxe-column
        sortable
        field="CITEM_NO"
        title="产品型号"
        show-overflow
      ></vxe-column>
      <vxe-column
        sortable
        field="CMO_LOT"
        title="流程卡号"
        show-overflow
      ></vxe-column>

      <vxe-column sortable field="CINSPECT_TIME" title="检验时间" show-overflow>
        <template #default="{ row }">
          <span>{{ getTime(row.CINSPECT_TIME) }}</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CDISPLAY_NAME"
        title="检验人"
        show-overflow
      ></vxe-column>

      <vxe-column sortable field="CRESULT" title="检验结果" show-overflow>
        <template #default="{ row }">
          <span v-if="row.CRESULT == 1">合格</span>
          <span v-else style="color: red">不合格</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CREMARK"
        title="备注"
        show-overflow
      ></vxe-column>
      <vxe-column sortable title="操作" show-overflow width="150">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">项目详情</el-button>
          <!-- <el-button type="text" @click="others(row)">其他</el-button> -->
        </template>
      </vxe-column>
    </vxe-table>
    <!-- 分页 -->
    <vxe-pager
      align="right"
      size="small"
      @page-change="pageChange"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :total="Number(pageParams.totalResult)"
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
    <!-- 审核弹窗 -->
    <vxe-modal v-model="showModal" v-if="showModal" width="700" :title="title">
      <template #default>
        <div>
          <h3 style="color: #4d7a05" v-if="title == '通过'">审核通过</h3>
          <h3 style="color: #d9001b" v-else>审核驳回</h3>
        </div>
        <vxe-textarea
          v-model="explain"
          placeholder="请输入审核说明"
          size="medium"
          maxlength="600"
          showWordCount
          resize="none"
          rows="10"
          cols="90"
        ></vxe-textarea>
        <div style="text-align: right; margin-top: 10px; margin-right: 20px">
          <vxe-button
            type="submit"
            status="primary"
            @click="submitForm"
            text-align="right"
            >提交</vxe-button
          >
          <vxe-button type="reset" @click="cancel" style="text-align: right"
            >取消</vxe-button
          >
        </div>
      </template>
    </vxe-modal>

    <!-- 详情弹窗 -->
    <vxe-modal
      v-model="showEdit"
      v-if="showEdit"
      width="1100"
      @close="close('form')"
    >
      <template #title>
        <span
          >{{ rowObj.CPROCESS_NAME }}---{{ rowObj.CMO_LOT }}---{{
            rowObj.CINSPECT_TYPE
          }}</span
        >
      </template>
      <template #default>
        <vxe-toolbar custom></vxe-toolbar>
        <vxe-table
          ref="xTable2"
          border
          align="center"
          height="600"
          show-overflow
          keep-source
          :loading="loading1"
          :column-config="{ resizable: true }"
          :row-config="{ isHover: true }"
          :data="tableData1"
        >
          <vxe-column
            sortable
            align="left"
            width="80"
            field="CSEQ"
            title="排序"
            fixed="left"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CSEQ
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="120"
            field="CTEMPLATE_ITEM_NAME"
            title="项目名称"
            fixed="left"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CTEMPLATE_ITEM_NAME
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            fixed="left"
            width="120"
            field="CINPUT_VALUE"
            title="录入值"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CINPUT_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            fixed="left"
            align="left"
            width="120"
            field="CSTANDARD_MAX_EDIT"
            title="结果"
          >
            <template #default="{ row }">
              <span v-if="row.CRESULT == 1">合格</span>
              <span v-else-if="row.CRESULT == 0" style="color: red"
                >不合格</span
              >
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="100"
            field="CTEMPLATE_ITEM_DESC"
            title="项目描述"
            fixed="left"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CTEMPLATE_ITEM_DESC
              }}</span>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="100"
            field="CTEMPLATE_ITEM_TAG"
            title="项目分组"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CTEMPLATE_ITEM_TAG
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="100"
            field="CSTANDARD_VALUE"
            title="标准值"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CSTANDARD_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="80"
            field="CUNIT"
            title="单位"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CUNIT
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="120"
            field="CSTANDARD_MIN_VALUE"
            title="标准值下限"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CSTANDARD_MIN_VALUE
              }}</span>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CSTANDARD_MAX_VALUE"
            title="标准值上限"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CSTANDARD_MAX_VALUE
              }}</span>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CALARM_MIN_VALUE"
            title="预警值下限"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CALARM_MIN_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="120"
            field="CALARM_MAX_VALUE"
            title="预警值上限"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CALARM_MAX_VALUE
              }}</span>
            </template>
          </vxe-column>
        </vxe-table>
      </template>
    </vxe-modal>

    <!-- 其他弹窗 -->

    <vxe-modal
      v-model="showEdit1"
      v-if="showEdit1"
      width="1200"
      @close="close1('form')"
    >
      <template #title>
        <span>检验记录项目修改</span>
      </template>
      <template #default>
        <vxe-toolbar custom>
          <template #buttons>
            <div style="display: flex; margin-right: 10px">
              <el-button type="primary" size="mini" @click="save"
                >保存</el-button
              >
            </div>
          </template>
        </vxe-toolbar>
        <vxe-table
          ref="xTable3"
          border
          align="center"
          height="600"
          show-overflow
          keep-source
          :loading="loading1"
          :column-config="{ resizable: true }"
          :row-config="{ isHover: true }"
          :data="tableData2"
          :edit-config="{ trigger: 'click', mode: 'cell' }"
        >
          <vxe-column
            sortable
            align="left"
            width="80"
            field="CSEQ"
            title="排序"
            fixed="left"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CSEQ
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="120"
            field="CTEMPLATE_ITEM_NAME"
            title="项目名称"
            fixed="left"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CTEMPLATE_ITEM_NAME
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            fixed="left"
            width="120"
            field="CINPUT_VALUE"
            title="录入值"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CINPUT_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            fixed="left"
            align="left"
            width="120"
            field="CSTANDARD_MAX_EDIT"
            title="结果"
          >
            <template #default="{ row }">
              <span v-if="row.CRESULT == 1">合格</span>
              <span v-else-if="row.CRESULT == 0" style="color: red"
                >不合格</span
              >
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="100"
            field="CTEMPLATE_ITEM_DESC"
            title="项目描述"
            fixed="left"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CTEMPLATE_ITEM_DESC
              }}</span>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="100"
            field="CTEMPLATE_ITEM_TAG"
            title="项目分组"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CTEMPLATE_ITEM_TAG
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="100"
            field="CSTANDARD_VALUE"
            title="标准值"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CSTANDARD_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="80"
            field="CUNIT"
            title="单位"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CUNIT
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="120"
            field="CSTANDARD_MIN_VALUE"
            title="标准值下限"
            :edit-render="{}"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CSTANDARD_MIN_VALUE
              }}</span>
            </template>
            <template #edit="{ row, $rowIndex }">
              <el-input
                @change="changes1(row, $rowIndex)"
                :disabled="row.CINPUT_TYPE == 1 ? false : true"
                v-model="row.CSTANDARD_MIN_VALUE"
              />
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CSTANDARD_MAX_VALUE"
            title="标准值上限"
            :edit-render="{}"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CSTANDARD_MAX_VALUE
              }}</span>
            </template>
            <template #edit="{ row, $rowIndex }">
              <el-input
                @change="changes1(row, $rowIndex)"
                :disabled="row.CINPUT_TYPE == 1 ? false : true"
                v-model="row.CSTANDARD_MAX_VALUE"
              />
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CALARM_MIN_VALUE"
            title="预警值下限"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CALARM_MIN_VALUE
              }}</span>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="120"
            field="CALARM_MAX_VALUE"
            title="预警值上限"
          >
            <template #default="{ row }">
              <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{
                row.CALARM_MAX_VALUE
              }}</span>
            </template>
          </vxe-column>
        </vxe-table>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetInspectTypes,
  GetAuditData,
  GetInspectItem,
  SaveAudit,
  GetIpqcTemp,
  EditItems,
} from "./Api";
import moment from "moment";
export default {
  name: "inspectAudit",
  components: {},
  data() {
    return {
      tableData2: [],
      showEdit1: false,
      dataValue: [],
      formworkOption: [],
      showModal: false, //弹窗
      valueMI: "", //检验类型
      formwork: "", //工序
      orderValue: "", //工单号
      typeValue: "", //产品型号
      //  templateType: [], //下拉框值
      keyword: "", //关键词搜索
      tableData: [], //表单数据
      showEdit: false, //弹窗
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      }, //分页
      typeId: [], //检验类型
      id: 0, //post提交
      title: "",
      explain: "", //文本域
      loading1: false,
      loading: false,
      tableData1: [],
      Records: [], //复选框
      rowObj: {},
    };
  },
  computed: {
    timeDate() {
      let timeDate = new Date();
      let Y = timeDate.getFullYear();
      let H = timeDate.getHours();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();
      //   console.log(H, M, D);
      M = M < 10 ? "0" + M : M;
      D = D < 10 ? "0" + D : D;
      if (H >= 8 && H < 20) {
        return "08:00:00";
      } else {
        return "20:00:00";
      }
    },
  },
  created() {
    // this.GetWsTemplate()  // 工序
    this.GetIpqcTemp(); //IPQC模板
    this.setTimeValue();
    this.GetInspectTypes();
  },
  mounted() {
    this.GetAuditData();
  },
  methods: {
    // 获取检验类型
    GetInspectTypes() {
      GetInspectTypes().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.typeId = res.data.Datas;
        }
      });
    },
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date); // 注意js里面的getMonth是从0开始的
      let H =
        dateString.getHours() < 10
          ? "0" + dateString.getHours()
          : dateString.getHours();
      let M =
        dateString.getMinutes() < 10
          ? "0" + dateString.getMinutes()
          : dateString.getMinutes();
      let S =
        dateString.getSeconds() < 10
          ? "0" + dateString.getSeconds()
          : dateString.getSeconds();
      let FormattedDateTime =
        dateString.getFullYear() +
        "-" +
        (dateString.getMonth() + 1) +
        "-" +
        dateString.getDate() +
        " " +
        H +
        ":" +
        M +
        ":" +
        S;
      return FormattedDateTime;
    },
    setTimeValue() {
      let timeDate = new Date();
      let Y = timeDate.getFullYear();
      let H = timeDate.getHours();
      let M = timeDate.getMonth() + 1;
      let D = timeDate.getDate();
      M = M < 10 ? "0" + M : M;
      D = D < 10 ? "0" + D : D;
      if (this.timeDate === "08:00:00") {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${M}-${D} ${
          this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"
        }`;
      } else {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = moment(`${Y}-${M}-${D}`)
          .add(+1, "day")
          .format(
            `YYYY-MM-DD ${
              this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"
            }`
          );
      }
    },

    GetIpqcTemp() {
      let params = {
        condition: this.formwork,
        number: 100,
      };
      GetIpqcTemp(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // console.log(res);
          this.formworkOption = res.data.Datas;
        } else {
          this.$message.error("获取数据失败");
        }
      });
    },
    // 模糊搜索
    prodCode(val) {
      console.log(val);
      let params = {
        condition: val,
        number: 20,
      };

      GetIpqcTemp(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // console.log(res);
          this.formworkOption = res.data.Datas;
        } else {
          this.$message.error("获取数据失败");
        }
      });
    },

    // 点击详情
    edit(row) {
      this.rowObj = Object.assign({}, row);
      this.showEdit = true;
      GetInspectItem({ inspectId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    others(row) {
      this.showEdit1 = true;
      GetInspectItem({ inspectId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData2 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },

    // 获取审核列表数据
    GetAuditData() {
      let params = {
        typeId: this.valueMI == "" ? 0 : this.valueMI,
        templateId: this.formwork == "" ? 0 : this.formwork,
        orderNo: this.orderValue,
        itemNo: this.typeValue,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAuditData(params)
        .then(async (res) => {
          await this.GetInspectTypes();
          res.data.Datas.forEach((item) => {
            item.CINSPECT_TYPE = this.typeId.filter(
              (obj) => obj.Code == item.CINSPECT_TYPE
            )[0]?.Name;
          });
          if (res.code === 200 && res.data.Success) {
            this.tableData = res.data.Datas;
            this.pageParams.totalResult = res.data.TotalRows;
            this.loading = false;
          } else {
            this.$message(res.message.msg);
          }
        })
        .catch((err) => {
          console.log(err);
        });
    },
    //新增或编辑弹窗关闭
    close() {
      this.showEdit = false;
    },
    close1() {
      this.showEdit1 = false;
    },
    // 通过
    adopt() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      if (records.length == 0) {
        return this.$message.error("请选择模板类型");
      } else {
        this.showModal = true;
        this.title = "通过";
      }
    },
    // 重置
    reset() {
      (this.valueMI = ""),
        (this.formwork = ""),
        (this.orderValue = ""),
        (this.typeValue = ""),
        this.setTimeValue();
      this.$set(this.dataValue);
      this.GetAuditData();
    },
    // 提交
    submitForm() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      console.log(records);
      if (this.title == "通过") {
        SaveAudit(
          records.map((item) => ({
            CID: item.CID,
            CSTATUS: "2",
            CCHECK_REMARK: this.explain,
          }))
        ).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content);
            this.GetAuditData();
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else {
        if (this.explain == "") {
          this.$message.info("请填写驳回原因");
          return;
        }
        SaveAudit(
          records.map((item) => ({
            CID: item.CID,
            CSTATUS: "3",
            CCHECK_REMARK: this.explain,
          }))
        ).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content);
            this.GetAuditData();
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }
      this.showModal = false;
    },
    //保存
    changes1(row, index) {
      var arr = row.CINPUT_VALUE.split(";");
      arr.forEach((element) => {
        if (element !== "") {
          if (
            element <= row.CSTANDARD_MAX_VALUE &&
            element >= row.CSTANDARD_MIN_VALUE
          ) {
            this.tableData2[index].CRESULT = 1;
          } else {
            this.tableData2[index].CRESULT = 0;
          }
        }
      });
    },
    save() {
      EditItems(this.tableData2).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.showEdit1 = false;
          this.reset();
          this.$message.success(res.data.Content);
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 驳回
    refuse() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      if (records.length == 0) {
        return this.$message.info("请选择检验记录");
      } else {
        this.showModal = true;
        this.title = "驳回";
      }
    },
    // 关闭
    cancel() {
      this.showModal = false;
    },
    // 筛选
    screenBtn() {
      this.loading = true;
      this.GetAuditData();
    },
    //分页
    pageChange(val) {
      // console.log(val);
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetAuditData();
    },
  },
};
</script>
<style lang="scss">
.inspectAudit {
  .text {
    font-size: 14px;
  }

  .item {
    margin-bottom: 18px;
  }

  .clearfix:before,
  .clearfix:after {
    display: table;
    content: "";
  }
  .clearfix:after {
    clear: both;
  }

  .box-card {
    width: 100%;
  }
  padding: 5px 10px 0px 10px;
  background: #fff;
  height: calc(100vh - 128px);
  .vxe-table--body-wrapper {
    height: calc(100vh - 260px);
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
