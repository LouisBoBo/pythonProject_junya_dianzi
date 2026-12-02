<template>
  <div class="NCAOIInspectionDoardProduction">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="line-height: 28px">检板日期: {{ formData.date }}</div>
      </template>
      <template #tools>
        <div style="display: flex; flex-wrap: wrap">
          <div>
            <span style="color: #333; font-size: 14px">设备: &nbsp;</span>
            <el-select
              size="mini"
              v-model="formData.device"
              value-key="CWC_ID"
              clearable
              filterable
              placeholder="请选择设备"
            >
              <el-option
                v-for="item in deviceData"
                :key="item.CWC_ID"
                :label="item.CWC_NAME"
                :value="item"
              >
              </el-option>
            </el-select>
            &nbsp;&nbsp;&nbsp;
          </div>
          <div>
            <span style="color: #333; font-size: 14px">编号: &nbsp;</span>
            <el-select
              size="mini"
              v-model="formData.CUSER_NO"
              filterable
              placeholder="请选择编号"
            >
              <el-option label="1" value="1"> </el-option>
              <el-option label="2" value="2"> </el-option>
              <el-option label="3" value="3"> </el-option>
            </el-select>
            &nbsp;&nbsp;&nbsp;
          </div>
          <div>
            <span style="color: #333; font-size: 14px">日期: &nbsp;</span>
            <el-date-picker
              size="mini"
              v-model="formData.date"
              format="yyyy-MM-dd"
              value-format="yyyy-MM-dd"
              type="date"
              placeholder="选择日期时间"
            >
            </el-date-picker>
            &nbsp;&nbsp;&nbsp;
          </div>
          <div>
            <span style="color: #333; font-size: 14px">班次: &nbsp;</span>
            <el-select
              size="mini"
              style="width: 120px"
              v-model="formData.working"
              filterable
              placeholder="请选择班次"
            >
              <el-option
                v-for="item in workingShift"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
            &nbsp;&nbsp;&nbsp;
          </div>
          <div style="display: flex">
            <el-upload
              style="margin-right: 10px"
              ref="upload"
              action="#"
              :on-change="handleChange_upload"
              :limit="1"
              :file-list="fileList_XLSX"
              :accept="'.xlsx,.xls'"
              :show-file-list="false"
              :auto-upload="false"
            >
              <el-button slot="trigger" size="mini" type="primary"
                >导入</el-button
              >
            </el-upload>
            <el-button type="primary" size="mini" @click="onSubmit"
              >提交</el-button
            >
          </div>
        </div>
        <!-- <span class="demonstration">日期: &nbsp;</span>
                <el-date-picker size="mini" v-model="dataValue" type="daterange" style="width: 280px;"
                    date-format="MMM DD, YYYY" value-format="yyyy-MM-dd" range-separator="至" start-placeholder="开始日期"
                    end-placeholder="结束日期">
                </el-date-picker>
                &nbsp;&nbsp;&nbsp; -->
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
      :edit-config="{ trigger: 'click', mode: 'row' }"
      show-footer
    >
      <vxe-column type="seq" title="序号" width="80"></vxe-column>
      <vxe-column field="CPRODUCT_MODEL" title="产品型号" min-width="120">
      </vxe-column>
      <vxe-column field="CMO_LOT" title="Lot卡号" min-width="120"> </vxe-column>
      <vxe-column
        field="CCPANEL_QUANTITY"
        title="拼板数量(set)"
        min-width="120"
      >
      </vxe-column>
      <vxe-column field="CREPAIR_QTY" title="检修数(pnl)" min-width="120">
      </vxe-column>
      <vxe-column field="CQUALIFIED_QTY" title="合格数量(set)" min-width="120">
      </vxe-column>
      <vxe-colgroup title="不良缺陷描述   单位:set">
        <vxe-column field="COPEN_CIRCUIT_QTY" title="开路" min-width="120">
        </vxe-column>
        <vxe-column field="CSHORT_CIRCUIT_QTY" title="短路" min-width="120">
        </vxe-column>
        <vxe-column field="CNOTCH_QTY" title="缺口" min-width="120">
        </vxe-column>
        <vxe-column field="CBUMP_QTY" title="凸起" min-width="120">
        </vxe-column>
        <vxe-column field="CRESIDUAL_COPPER_QTY" title="残铜" min-width="120">
        </vxe-column>
        <vxe-column
          field="CEXPOSURE_DEFECT_QTY"
          title="曝光不良"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="CLINE_MISSING_QTY" title="线路缺失" min-width="120">
        </vxe-column>
        <vxe-column field="CBAORD_DAMAGE_QTY" title="板折损" min-width="120">
        </vxe-column>
        <vxe-column
          field="CETCH_INCOMPLETE_QTY"
          title="蚀刻不净"
          min-width="120"
        >
        </vxe-column>
        <vxe-column
          field="CSTRIP_INCOMPLETE_QTY"
          title="退膜不净"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="COVER_ETCH_QTY" title="过蚀" min-width="120">
        </vxe-column>
        <vxe-column
          field="CTOTAL_DEFECT_QTY"
          title="累计不良总数"
          min-width="120"
        >
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="问题板修理(set)">
        <vxe-column
          field="CREPAIR_QUALIFIED_QTY"
          title="修理合格数量"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="CPATCH_QTY" title="补线数量" min-width="120">
        </vxe-column>
        <vxe-column field="CREMARK" title="备注" min-width="120"> </vxe-column>
      </vxe-colgroup>
    </vxe-table>
  </div>
</template>
<script>
import { ParseFileFn, getAll, GetWcInfo, AddAOIReportItem } from "./Api";
import * as XLSX from "xlsx";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "NCAOIInspectionDoardProduction",
  components: {},
  data() {
    return {
      moment,
      loading: false, //表格加载中
      tableData: [], //表格数据
      ProductNo: "", //搜索框
      showEdit: false, //新增或编辑弹窗
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      fileList_XLSX: [],
      fileList1: [],
      columnData: [],
      date: moment().subtract(1, "months"),
      ExeclTag: 1,

      formData: {
        date: moment().format("YYYY-MM-DD"),
        TOTAL_NAME: "",
        working: "白班",
        device: "",
        name: "",
        CSAMPLE: "",
        CUSER_NO: "1",
      },
      dataValue: [],
      deviceData: [],
      workingShift: [
        { value: "白班", label: "白班" },
        { value: "晚班", label: "晚班" },
      ],
    };
  },
  computed: {},
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.xToolbar);
    });
    this.dataValue = [
      moment().subtract(1, "days").format("YYYY-MM-DD HH:mm:ss"),
      this.getTime(new Date()),
    ];
    this.GetWcInfo();
  },
  mounted() {
    // this.formData.date = [this.getTime(moment().subtract(1, 'month')), this.getTime(moment())];
    // this.getAll()
  },
  methods: {
    // TP导入
    async handleChange_upload(file, fileList) {
      // 读取文件内容
      this.readerExcel(file.raw);
      return;
    },
    // 获取设备
    GetWcInfo() {
      GetWcInfo().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.deviceData = res.data.Datas;
        } else {
          this.$message.error(res.data.msg || res.data.Content);
        }
      });
    },
    //读取本地上传的execl
    readerExcel(file) {
      const fileReader = new FileReader();

      // 以二进制的方式读取表格内容
      fileReader.readAsBinaryString(file);

      // 表格内容读取完成
      fileReader.onload = (event) => {
        try {
          const fileData = event.target.result;
          const workbook = XLSX.read(fileData, {
            type: "binary",
          });

          // 表格是有序列表，因此可以取多个 Sheet，这里取第一个 Sheet
          const wsname = workbook.SheetNames[0];

          // 将表格内容生成 json 数据
          /**** 
                        header：1  表示生成二维数组（即一行一行的数据，与在execl中的行列对应）; 
                        defval:null 表格空白格给默认值为null（值可任意给）
                    ****/
          const sheetJson = XLSX.utils.sheet_to_json(workbook.Sheets[wsname], {
            header: 1,
            defval: null,
          });

          // 标准化 JSON 数据
          console.log("sheetJson", sheetJson);
          this.excelDataToJson(sheetJson);
        } catch (e) {
          console.log("sheetJson", e);
          return false;
        }
      };
    },

    // 标准化 导入execl JSON 数据
    excelDataToJson(sheetJson) {
      if (!sheetJson.length) return;
      console.log(sheetJson);
      // 将表格对应的文字转换为 key
      this.columnData = [];
      sheetJson.forEach((item, index) => {
        if (index > 4 && index < sheetJson.length - 3) {
          let obj = {
            CPRODUCT_MODEL: null,
            CMO_LOT: null,
            CCPANEL_QUANTITY: null,
            CREPAIR_QTY: null,
            CQUALIFIED_QTY: null,
            COPEN_CIRCUIT_QTY: null,
            CSHORT_CIRCUIT_QTY: null,
            CNOTCH_QTY: null,
            CBUMP_QTY: null,
            CRESIDUAL_COPPER_QTY: null,
            CEXPOSURE_DEFECT_QTY: null,
            CLINE_MISSING_QTY: null,
            CBAORD_DAMAGE_QTY: null,
            CETCH_INCOMPLETE_QTY: null,
            CSTRIP_INCOMPLETE_QTY: null,
            COVER_ETCH_QTY: null,
            CTOTAL_DEFECT_QTY: null,
            CREPAIR_QUALIFIED_QTY: null,
            CPATCH_QTY: null,
            CREMARK: null,
          };
          let _index = 0;
          item.forEach((item1, index1) => {
            if (sheetJson[4][index1] != null || sheetJson[3][index1] != null) {
              obj[Object.keys(obj)[_index]] = item1;
              if (item1 == 0.38) {
              }
              console.log(_index, index1, Object.keys(obj)[_index]);
              _index++;
            }
          });
          this.tableData.push(obj);
        }
      });
      if (this.tableData.length) {
        // this.formData.date = sheetJson[2][0].split(':')[sheetJson[2][0].split(':').length - 1];
        this.formData.name = sheetJson[sheetJson.length - 2][47];
        this.formData.TOTAL_NAME = sheetJson[sheetJson.length - 2][2];
        this.formData.CSAMPLE = sheetJson[sheetJson.length - 3][8];
      }
    },

    getBase64(file) {
      return new Promise(function (resolve, reject) {
        let reader = new FileReader();
        let _result = "";
        reader.readAsDataURL(file);
        reader.onload = function () {
          _result = reader.result;
        };
        reader.onerror = function (error) {
          reject(error);
        };
        reader.onloadend = function () {
          resolve(_result);
        };
      });
    },

    // 列表数据

    exportAllDataEvent() {
      let params = {
        // ItemNo:this.ProductNo,
        ExeclTag: this.ExeclTag,
        Year: moment(this.date).format("YYYY"),
        Month: moment(this.date).format("MM"),
        PageIndex: 1,
        PageSize: this.pageParams.totalResult,
      };

      getAll(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$refs.xTable.exportData({
            filename: this.ExeclTag == 1 ? "AP报表" : "TP报表",
            type: "xlsx",
            isHeader: true,
            isFooter: true,
            data: res.data.Datas,
          });
        }
      });
    },

    //查询
    onSubmit() {
      if (this.tableData.length == 0) {
        return;
      }
      if (!this.formData.device) {
        this.$message.error("请选择设备");
        return;
      }
      this.tableData.forEach((item) => {
        item.AOI_TIME = this.formData.date;
        item.AOI_NAME = this.formData.name;
        item.CREVIEW_DATETIME = moment().format("YYYY-MM-DD");
        item.CREVIEW_NAME = getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
        item.CCLASS = this.formData.working;
        item.CCHEK_STATUS = "待审核";
        item.CPROCESS = "AOI";
        item.CDEVICE_NAME = this.formData.device.CWC_NAME;
        item.CDEVICE_NO = this.formData.device.CWC_NO;
        item.CUSER_NO = this.formData.CUSER_NO;
      });
      //   console.log("this.tableData", this.tableData);
      //   return;
      AddAOIReportItem(this.tableData).then((res) => {
        if (res.code == 200 && res.data.Success) {
          //提交成功
          this.tableData = [];
          (this.formData = {
            date: moment().format("YYYY-MM-DD"),
            TOTAL_NAME: "",
            working: "白班",
            device: "",
            name: "",
          }),
            this.$message.success("提交成功");
        } else {
          this.$message.error(res.data.msg || res.data.Content);
        }
      });
    },
    //重置
    reset() {
      this.ExeclTag = 1;
      this.loading = true;
      this.pageParams.currentPage = 1;
      this.pageParams.pageSize = 10;
      this.getAll();
    },

    pageChange(val) {
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.getAll();
    },

    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      // 注意js里面的getMonth是从0开始的
      let Y = dateString.getFullYear();
      let M =
        dateString.getMonth() + 1 < 10
          ? "0" + (dateString.getMonth() + 1)
          : dateString.getMonth() + 1;
      let D =
        dateString.getDate() < 10
          ? "0" + dateString.getDate()
          : dateString.getDate();
      let H =
        dateString.getHours() < 10
          ? "0" + dateString.getHours()
          : dateString.getHours();
      let Min =
        dateString.getMinutes() < 10
          ? "0" + dateString.getMinutes()
          : dateString.getMinutes();
      let S =
        dateString.getSeconds() < 10
          ? "0" + dateString.getSeconds()
          : dateString.getSeconds();
      let FormattedDateTime = Y + "-" + M + "-" + D + " ";
      return FormattedDateTime;
    },
    footerMethod({ columns, data }) {
      let sum = 0;
      let sum1 = 0;
      let sum2 = 0;
      let sum3 = 0;
      data.forEach((item) => {
        sum += +item.CTEMP_SUM;
        sum1 += +item.CKANBAN_OK;
        sum2 += +item.CNG_QTY;
        sum3 += +item.OTHER_CAREA;
      });
      let means = [];
      let sums;

      if (this.formData.CSAMPLE) {
        means = [
          "",
          "",
          "合计:",
          sum,
          sum1,
          sum2,
          "样品:",
          this.formData.CSAMPLE,
          "款",
        ];
      } else {
        means = ["", "", "合计:", sum, sum1, sum2];
      }
      means[52] = "合计:";
      means[53] = sum3;
      sums = ["", "", "统计:", this.formData.TOTAL_NAME];
      return [means, sums];
    },
    footerRowspanMethod({ _rowIndex, _columnIndex }) {
      if (_rowIndex === 1) {
        if (_columnIndex === 3) {
          return { rowspan: 1, colspan: 3 };
        }
      }
    },
  },
};
</script>
<style lang="scss">
.NCAOIInspectionDoardProduction {
  padding: 5px 10px 0px 10px;
  background: #fff;
  height: calc(100vh - 130px);

  .vxe-table--body-wrapper {
    height: calc(100vh - 345px);
  }

  .el-form-item__error {
    color: #f56c6c;
    font-size: 12px;
    line-height: 1;
    padding-top: 4px;
    position: absolute;
    top: 70%;
    left: 0;
  }

  ._span {
    display: block;
    width: 8px;
    height: 8px;
    border-radius: 50%;
    margin: auto;
    background-color: #000;
    box-shadow: 2px 2px 4px rgba(0, 0, 0, 0.25);
    /* 这里是添加的阴影效果 */
  }

  .colgroup {
    font-size: 18px;
    font-weight: bold;
    color: #000;
    background-color: #e6f7ff;
  }
}
</style>
