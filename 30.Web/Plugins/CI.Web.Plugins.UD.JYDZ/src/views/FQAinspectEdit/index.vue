<template>
  <div class="FQAinspectEdit">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex">
          <!-- 检验类型 -->
          <!-- 工单号 -->
          <div style="display: flex; align-items: center; width: 28%">
            <span>工单：</span>
            <el-input
              style="width: 65%; margin: 0 5px"
              size="mini"
              v-model="orderValue"
              @keyup.enter.native="screenBtn"
              placeholder="工单号"
            />
          </div>
          <!-- 产品型号 -->
          <div style="display: flex; align-items: center; width: 28%">
            <span>型号：</span>
            <el-input
              style="width: 65%; margin: 0 5px"
              size="mini"
              v-model="typeValue"
              @keyup.enter.native="screenBtn"
              placeholder="产品编码/型号"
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
              title="查询"
              icon="el-icon-search"
              @click="screenBtn"
            ></el-button>
            <el-button
              @click="reset"
              size="mini"
              title="重置"
              icon="el-icon-refresh-right"
            ></el-button>
            <el-button
              title="导出"
              size="mini"
              icon="el-icon-upload"
              @click="exportAllDataEvent"
            ></el-button>
          </div>
        </div>
      </template>
    </vxe-toolbar>

    <vxe-table
      border
      ref="xTable1"
      :data="tableData"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :export-config="{}"
      :loading="loading"
      align="center"
    >
      <vxe-column sortable type="seq" title="序号" width="60"></vxe-column>
      <vxe-column
        sortable
        field="CINSPECT_TIME"
        title="检验时间"
        show-overflow
        width="160"
      >
        <template #default="{ row }">
          <span>{{ getTime(row.CINSPECT_TIME) }}</span>
        </template>
      </vxe-column>
      <vxe-column sortable field="CSCAN_BARCODE" title="工单"></vxe-column>
      <vxe-column
        sortable
        field="CITEM_NO"
        title="产品型号"
        show-overflow
        width="140"
      >
        <template #default="{ row }">
          {{ row.CITEM_NO + row.CITEM_VERSION }}
        </template>
      </vxe-column>
      <vxe-column
        width="90"
        field="CUSTOMER_CODE"
        title="客户代码"
        show-overflow
      ></vxe-column>
      <vxe-column
        sortable
        field="CTEMPLATE_NAME"
        title="模板名称"
        show-overflow
      ></vxe-column>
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
        field="CAPPLICATION_STATUS"
        title="测试状态"
        show-overflow
      >
        <template #default="{ row }">
          <span v-if="row.CAPPLICATION_STATUS == 1" style="color: green"
            >已测试</span
          >
          <span v-else style="color: red">未测试</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CSTATUS"
        title="审核状态"
        show-overflow
        width="100"
      >
        <template #default="{ row }">
          <span v-if="row.CSTATUS == 0">待检验</span>
          <span v-else-if="row.CSTATUS == 1">待审核</span>
          <span v-else-if="row.CSTATUS == 2">审核通过</span>
          <span v-else-if="row.CSTATUS == 3" style="color: red"
            >审核不通过</span
          >
          <span v-else-if="row.CSTATUS == 4">物理实验室待审核</span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CREMARK"
        title="备注"
        show-overflow
      ></vxe-column>
      <vxe-column sortable title="操作" show-overflow width="100">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">测试</el-button>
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

    <!-- 详情弹窗 -->
    <vxe-modal
      v-model="showEdit"
      v-if="showEdit"
      width="100%"
      height="100%"
      @close="close('form')"
    >
      <template #title>
        <span>编辑检验记录</span>
      </template>
      <template #default>
        <div
          style="
            display: flex;
            margin-bottom: 20px;
            justify-content: space-around;
          "
        >
          <div style="display: flex; width: 300px; align-items: center">
            <span style="width: 35%">工单编号：</span>
            <el-input v-model="eidtForm.CSCAN_BARCODE" disabled />
          </div>
          <div style="display: flex; width: 300px; align-items: center">
            <span style="width: 35%">产品型号：</span>
            <el-input v-model="eidtForm.CITEM_NO" disabled />
          </div>
        </div>

        <vxe-table
          ref="xTable2"
          border
          align="center"
          height="80%"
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
            width="70"
            field="CSEQ"
            title="排序"
            fixed="left"
          >
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="300"
            field="CTEMPLATE_ITEM_NAME"
            title="项目名称"
            fixed="left"
          >
          </vxe-column>

          <vxe-column sortable align="left" field="CINPUT_TYPE" title="录入值">
            <template #default="{ row }">
              <div v-if="row.CINPUT_TYPE == 1">
                <div v-if="row.CINPUT_VALUE?.includes(';')">
                  <!-- :disabled="row.CIS_PHYSICS_LAB=='Y'" -->
                  <el-input
                    readonly
                    @click.native.stop="inputclick(row)"
                    v-model="row.CINPUT_VALUE"
                    :disabled="row.CIS_PHYSICS_LAB == 'N'"
                  />
                </div>
                <el-input v-else type="Number" v-model="row.CINPUT_VALUE" />
              </div>
              <div v-if="row.CINPUT_TYPE == 0 || !row.CINPUT_TYPE">
                <div v-if="row.CINPUT_COUNT > 1">
                  <div v-if="row.CTEMPLATE_ITEM_NAME == '面铜-实测厚度'">
                    <el-input
                      style="width: 16%"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items1[index]"
                      :key="index"
                    />
                  </div>
                  <div
                    v-else-if="row.CTEMPLATE_ITEM_NAME == '孔内铜厚-实测厚度'"
                  >
                    <el-input
                      style="width: 16%"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items2[index]"
                      :key="index"
                    />
                  </div>
                  <div
                    v-else-if="
                      row.CTEMPLATE_ITEM_NAME == '检查项目-绿油厚度-实测厚度'
                    "
                  >
                    <el-input
                      style="width: 16%"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items3[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '介质层厚度-实测'">
                    <el-input
                      style="width: 100px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items4[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '介质层厚度-要求'">
                    <el-input
                      style="width: 100px"
                      :disabled="row.CIS_PHYSICS_LAB == 'N'"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items5[index]"
                      :key="index"
                    />
                  </div>
                </div>

                <div v-else>
                  <el-input
                    :disabled="row.CIS_PHYSICS_LAB == 'N'"
                    v-model="row.CINPUT_VALUE"
                  />
                </div>
              </div>
              <el-select
                v-model="row.CINPUT_VALUE"
                placeholder="请选择"
                v-if="row.CINPUT_TYPE == 4"
                :disabled="row.CIS_PHYSICS_LAB == 'N'"
              >
                <el-option
                  v-for="(item, index) in row.CLIST_SOURCE.split(';')"
                  :key="index"
                  :label="item"
                  :value="item"
                >
                </el-option>
              </el-select>
              <el-select
                v-model="row.CINPUT_VALUE"
                placeholder="请选择"
                v-if="row.CINPUT_TYPE == 5"
                :disabled="row.CIS_PHYSICS_LAB == 'N'"
              >
                <el-option
                  v-for="item in inputtypelist"
                  :key="item.key"
                  :label="item.name"
                  :value="item.key"
                >
                </el-option>
              </el-select>
              <div v-if="row.CINPUT_TYPE == 6">
                <el-select
                  v-model="row.CINPUT_VALUE"
                  multiple
                  filterable
                  placeholder="请选择"
                  :disabled="row.CIS_PHYSICS_LAB == 'N'"
                >
                  <el-option
                    v-for="item in row.CLIST_SOURCE.split(';')"
                    :key="item"
                    :label="item"
                    :value="item"
                  >
                  </el-option>
                </el-select>
              </div>
              <el-radio-group
                v-if="row.CINPUT_TYPE == 8"
                v-model="row.CINPUT_VALUE"
                :disabled="row.CIS_PHYSICS_LAB == 'N'"
              >
                <el-radio
                  v-for="(item, index) in row.CLIST_SOURCE.split(';')"
                  :label="item"
                  :id="index"
                ></el-radio>
              </el-radio-group>
              <el-date-picker
                style="width: 100%"
                v-if="row.CINPUT_TYPE == 2"
                v-model="row.CINPUT_VALUE"
                type="date"
                placeholder="选择日期"
                :disabled="row.CIS_PHYSICS_LAB == 'N'"
              >
              </el-date-picker>
            </template>
          </vxe-column>

          <!-- <vxe-column
            sortable
            align="left"
            width="200"
            field="CRESULT"
            title="判定结果"
          >
            <template #default="{ row }">
              <el-radio-group v-model="row.CRESULT">
                <el-radio :label="1">合格</el-radio>
                <el-radio :label="0">不合格</el-radio>
              </el-radio-group>
            </template>
          </vxe-column> -->
        </vxe-table>
        <div
          style="
            display: flex;
            margin-top: 20px;
            align-items: right;
            justify-content: flex-end;
          "
        >
          <el-button type="primary" @click="UpdateFQAData" :disabled="isDisable"
            >提交</el-button
          >
          <el-button @click="close4">取消</el-button>
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetEditData,
  GetInspectItem,
  UpdateFQAData,
  GetIpqcTemp,
  GetInspectTypes,
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";
import debounce from "lodash/debounce";
export default {
  name: "FQAinspectEdit",
  components: {},
  data() {
    return {
      isDisable: false,
      dataValue: [],
      valueMI: "", //检验类型
      working: "", //工序
      formworkOption: [], //模板
      formwork: "", //工序
      orderValue: "", //工单号
      typeValue: "", //产品型号
      tableData: [], //表单数据
      showEdit: false, //弹窗
      inputtypelist: [
        //录入框类型的选项
        { key: 0, name: "文本框" },
        { key: 1, name: "数字框" },
        // {key:3,name:'时间控件'},
        { key: 4, name: "下拉框" },
        { key: 5, name: "可新增下拉框框" },
        { key: 6, name: "多选下拉框" },
        // {key:7,name:'可新增多选下拉框'},
        { key: 8, name: "单选框" },
        // {key:9,name:'复选框'},
        // {key:10,name:'图片框'},
        // {key:11,name:'文件框'},
        { key: 2, name: "日期框" },
      ],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      }, //分页
      typeId: [], //检验类型
      id: 0, //post提交
      title: "",
      loading: false,
      loading1: false,
      tableData1: [],
      radio: "0",
      value: "",
      eidtForm: {},
      showInputEdit: false,
      inputvalue: [],
      inputrow: null,
      CINPUT_VALUE: [],
      items1: [],
      items2: [],
      items3: [],
      items4: [],
      items5: [],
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
    // this.GetLikeData()  // 工序
    this.GetIpqcTemp();
    this.setTimeValue();
    this.GetInspectTypes();
  },
  mounted() {
    this.GetEditData();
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

    close4() {
      this.showEdit = false;
    },
    //   提交
    UpdateFQAData() {
      let filterIsMust = this.tableData1.filter((item) => {
        return item.CIS_MUST === "Y" && item.CINPUT_VALUE === "";
      });

      if (filterIsMust.length > 0) {
        this.$message.error("请输入录入值");
        return;
      }
      this.tableData1.forEach((ele) => {
        if (Array.isArray(ele.CINPUT_VALUE) && ele.CINPUT_VALUE?.length > 0) {
          ele.CINPUT_VALUE = ele.CINPUT_VALUE.join(";");
        } else if (
          Array.isArray(ele.CINPUT_VALUE) &&
          ele.CINPUT_VALUE?.length == 0
        ) {
          ele.CINPUT_VALUE = "";
        }
      });

      this.isDisable = true;
      this.tableData1.forEach((item) => {
        if (item.CSTANDARD_VALUE && item.CIS_CHECK_RESULT == "Y") {
          item.CRESULT = item.CINPUT_VALUE == item.CSTANDARD_VALUE ? 1 : 0;
        } else {
          item.CRESULT = 1;
        }
        if (item.CTEMPLATE_ITEM_NAME == "面铜-实测厚度") {
          item.CINPUT_VALUE = this.items1.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "孔内铜厚-实测厚度") {
          item.CINPUT_VALUE = this.items2.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "检查项目-绿油厚度-实测厚度") {
          item.CINPUT_VALUE = this.items3.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "介质层厚度-实测") {
          item.CINPUT_VALUE = this.items4.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "介质层厚度-要求") {
          item.CINPUT_VALUE = this.items5.join(";");
        }
        if (item.CINPUT_TYPE == 6) {
          item.CINPUT_VALUE = item.CINPUT_VALUE.split(";");
        } else {
          item.CINPUT_VALUE = item.CINPUT_VALUE;
        }
      });
      let data = {
        InspectInfo: {
          CID: this.eidtForm.CID,
          CRESULT: this.radio,
          CNG_DISPOSAL: this.eidtForm.CNG_DISPOSAL,
          CREMARK: this.eidtForm.CREMARK,
          CUSER_CREATED:
            getLocalStorageStore("userInfo")?.CUSER_NAME || "00009069",
        },
        InspectItems: this.tableData1,
      };
      //   console.log("data", data);
      //   return;
      UpdateFQAData(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.showEdit = false;
          this.isDisable = false;
          this.GetEditData();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    exportAllDataEvent() {
      this.loading = true;
      let params = {
        typeId: this.valueMI == "" ? 0 : this.valueMI,
        processId: this.working == "" ? 0 : this.working,
        orderNo: this.orderValue,
        itemNo: this.typeValue,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: 1,
        pageSize: this.pageParams.totalResult,
      };
      GetEditData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          res.data.Datas.forEach((item) => {
            item.CINSPECT_TYPE = this.typeId.filter(
              (obj) => obj.Code == item.CINSPECT_TYPE
            )[0]?.Name;
            if (item.CRESULT == 1) {
              item.CRESULT = "合格";
            } else {
              item.CRESULT = "不合格";
            }
            if (item.CSTATUS == 0) {
              item.CSTATUS = "待检验";
            } else if (item.CSTATUS == 1) {
              item.CSTATUS = "待审核";
            } else if (item.CSTATUS == 2) {
              item.CSTATUS = "审核通过";
            } else {
              item.CSTATUS = "审核不通过";
            }
            if (item.CINSPECT_TIME == null) {
              item.CINSPECT_TIME = "";
            } else {
              item.CINSPECT_TIME = moment(item.CSTART_TIME).format(
                "YYYY-MM-DD HH:mm:ss"
              );
            }
            if (item.CCHECK_TIME == null) {
              item.CCHECK_TIME = "";
            } else {
              item.CEND_TIME = moment(item.CEND_TIME).format(
                "YYYY-MM-DD HH:mm:ss"
              );
            }
          });
          this.$refs.xTable1.exportData({
            filename: "检验记录查询",
            type: "xlsx",
            isHeader: true,
            isFooter: true,
            data: res.data.Datas,
          });
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
        }
      });
      this.loading = false;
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
      // 获取当前日期和时间
      let currentDate = moment();

      // 获取年、月、日、小时
      let Y = currentDate.year();
      let M = currentDate.month() + 1; // month() 返回的是从 0 开始的月份
      let D = currentDate.date();
      let H = currentDate.hour();

      // 格式化月份和日期
      M = M < 10 ? `0${M}` : M.toString();
      D = D < 10 ? `0${D}` : D.toString();

      // 判断时间点
      if (this.timeDate === "08:00:00") {
        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${M}-${D} 20:00:00`;
      } else {
        // 使用 moment.js 来计算下一天的日期
        let nextDay = currentDate.clone().add(1, "days");
        let nextDayMonth = nextDay.month() + 1;
        let nextDayDate = nextDay.date();

        // 格式化下一天的月份和日期
        nextDayMonth =
          nextDayMonth < 10 ? `0${nextDayMonth}` : nextDayMonth.toString();
        nextDayDate =
          nextDayDate < 10 ? `0${nextDayDate}` : nextDayDate.toString();

        this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
        this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 08:00:00`;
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

    prodCode: debounce(function (val) {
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
    }, 300),
    getChange(val) {
      this.radio = val;
    },
    // 点击详情
    edit(row) {
      this.eidtForm = Object.assign({}, row);
      this.loading = true;
      this.showEdit = true;
      GetInspectItem({ inspectId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          res.data.Datas.forEach((item) => {
            if (item.CTEMPLATE_ITEM_NAME == "面铜-实测厚度") {
              this.items1 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "孔内铜厚-实测厚度") {
              this.items2 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "检查项目-绿油厚度-实测厚度") {
              this.items3 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "介质层厚度-实测") {
              this.items4 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "介质层厚度-要求") {
              this.items5 = item.CINPUT_VALUE.split(";");
            }
            if (item.CINPUT_TYPE == 6) {
              item.CINPUT_VALUE = item.CINPUT_VALUE.split(";");
            } else {
              item.CINPUT_VALUE = item.CINPUT_VALUE;
            }
          });
          this.tableData1 = res.data.Datas;
          console.log("this.items5", this.items5);
          this.loading = false;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 获取审核列表数据
    GetEditData() {
      let params = {
        typeId: this.valueMI == "" ? 0 : this.valueMI,
        // processId:this.working == '' ? 0 :this.working,
        templateId: "281050171867206",

        orderNo: this.orderValue,
        itemNo: this.typeValue,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        examinStatus: 1,
      };
      GetEditData(params)
        .then(async (res) => {
          if (res.code === 200 && res.data.Success) {
            await this.GetInspectTypes();
            res.data.Datas.forEach((obj) => {
              obj.CINSPECT_TYPE = this.typeId.filter(
                (item) => item.Code == obj.CINSPECT_TYPE
              )[0]?.Name;
            });
            this.tableData = res.data.Datas;
            this.pageParams.totalResult = res.data.TotalRows;
            this.loading = false;
          } else {
            this.$message(res.message.msg);
          }
          this.loading = false;
        })
        .catch((err) => {
          console.log(err);
        });
    },
    //新增或编辑弹窗关闭
    close() {
      this.showEdit = false;
    },
    // 重置
    reset() {
      this.loading = true;
      (this.valueMI = ""),
        //  this.working = '',
        (this.formwork = ""),
        (this.orderValue = ""),
        (this.typeValue = ""),
        this.setTimeValue();
      this.$set(this.dataValue);
      this.GetEditData();
    },

    // 筛选
    screenBtn() {
      this.loading = true;
      this.GetEditData();
    },
    //分页
    pageChange(val) {
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetEditData();
    },
    inputclick(row) {
      this.inputrow = row;
      this.showInputEdit = true;
      this.inputvalue = row.CINPUT_VALUE.split(";").map((item) => {
        return { value: item };
      });
    },
    inputsubmit() {
      this.showInputEdit = false;
      console.log(this.inputvalue);
      let value = "";
      this.inputvalue.forEach((item) => {
        if (value) {
          value += ";" + item.value;
        } else {
          value = item.value;
        }
      });
      this.tableData1.map((item) => {
        if (item.CID == this.inputrow.CID) {
          item.CINPUT_VALUE = value;
        }
        return item;
      });
    },
  },
};
</script>
<style lang="scss">
.FQAinspectEdit {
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

  .input-container {
    display: flex;
    flex-wrap: wrap;
    /* 允许换行 */
    gap: 8px;
    /* 设置输入框之间的间距 */
  }
}
</style>
