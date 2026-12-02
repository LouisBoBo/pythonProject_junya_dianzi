<template>
  <div class="WCAOIParticulars">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div style="line-height: 28px">
          检板日期:
          {{
            tableData[0]?.AOI_TIME
              ? moment(tableData[0]?.FQC_TIME).format("YYYY-MM-DD")
              : ""
          }}
        </div>
      </template>
      <template #tools> </template>
    </vxe-toolbar>

    <vxe-table
      ref="xTable"
      border
      align="center"
      show-overflow
      keep-source
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
      :edit-config="{ trigger: 'click', mode: 'row' }"
      show-footer
      height="520"
    >
      <!-- :footer-span-method="footerRowspanMethod"
      :footer-method="footerMethod" -->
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
      <vxe-column field="CREPAIR_QTY" title="AOI扫描总数(PNL)" min-width="140">
      </vxe-column>
      <vxe-column field="CQUALIFIED_QTY" title="合格数量(set)" min-width="120">
      </vxe-column>
      <vxe-column field="CQUALIFIED_QTY" title="SET不良率" min-width="120">
      </vxe-column>
      <vxe-colgroup title="不良缺陷描述   单位:set">
        <vxe-column field="COPEN_CIRCUIT_QTY" title="开路" min-width="120">
        </vxe-column>
        <vxe-column field="CSHORT_CIRCUIT_QTY" title="短路" min-width="120">
        </vxe-column>
        <vxe-column field="CAOI_SHORT_QTY" title="定位短路" min-width="120">
        </vxe-column>
        <vxe-column field="CAOI_OPEN_QTY" title="定位开路" min-width="120">
        </vxe-column>
        <vxe-column field="CLINE_NOTCH_QTY" title="线路缺口" min-width="120">
        </vxe-column>
        <vxe-column field="CDMF_SCRATCH_QTY" title="擦花干膜" min-width="120">
        </vxe-column>
        <vxe-column field="CDF_TRAPPING_QTY" title="夹膜" min-width="120">
        </vxe-column>
        <vxe-column field="CTRI_SCRATCH_QTY" title="三角擦花" min-width="120">
        </vxe-column>
        <vxe-column field="CSOLDER_SEEP_QTY" title="渗锡" min-width="120">
        </vxe-column>
        <vxe-column field="CETCH_UNDER_QTY" title="蚀刻不净" min-width="120">
        </vxe-column>
        <vxe-column field="CSTRIP_TIN_QTY" title="退锡不净" min-width="120">
        </vxe-column>
        <vxe-column field="CCU_SLAG_QTY" title="铜渣铜丝" min-width="120">
        </vxe-column>
        <vxe-column field="CNPTH_CU_QTY" title="NPTH孔有铜" min-width="120">
        </vxe-column>
        <vxe-column
          field="CLAMINATE_SHORT_QTY"
          title="夹板短路"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="CEXPOSURE_NG_QTY" title="曝光不良" min-width="120">
        </vxe-column>
        <vxe-column field="CPEEL_RESIDUE_QTY" title="撕膜不净" min-width="120">
        </vxe-column>
        <vxe-column field="CSTRIP_RESIDUE_QTY" title="退膜不净" min-width="120">
        </vxe-column>
        <vxe-column
          field="CSCRATCH_BROKEN_QTY"
          title="擦花撞断线"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="CDRILL_MISALIGN_QTY" title="钻偏孔" min-width="120">
        </vxe-column>
        <vxe-column field="CPLATING_SEEP_QTY" title="渗镀" min-width="120">
        </vxe-column>
        <vxe-column field="CSURFACE_CU_QTY" title="板面残铜" min-width="120">
        </vxe-column>
        <vxe-column field="CCU_BLOCK_HOLE_QTY" title="铜渣堵孔" min-width="120">
        </vxe-column>
        <vxe-column field="CDF_DRIFT_QTY" title="干膜漂移" min-width="120">
        </vxe-column>
        <vxe-column
          field="CDEVELOP_RESIDUE_QTY"
          title="显影不净"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="CSTACKED_QTY" title="叠板" min-width="120">
        </vxe-column>
        <vxe-column field="CBOARD_DAMAGE_QTY" title="板损" min-width="120">
        </vxe-column>
        <vxe-column field="CTHIN_LINE_QTY" title="线幼" min-width="120">
        </vxe-column>
        <vxe-column field="CCOPPER_SLAG_QTY" title="铜渣" min-width="120">
        </vxe-column>
        <vxe-column field="CTOTAL_NG_QTY" title="累计不良总数" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="问题板修理(set)">
        <vxe-column field="CREPAIR_OK_QTY" title="修理合格数量" min-width="120">
        </vxe-column>
        <vxe-column field="CSCARP_QTY" title="报废数量" min-width="120">
        </vxe-column>
        <vxe-column field="CREMARK" title="备注" min-width="120"> </vxe-column>
      </vxe-colgroup>
    </vxe-table>
    <!-- 分页 -->
    <!-- <vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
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
        </vxe-pager> -->
  </div>
</template>
<script>
import { ParseFileFn, getAll, AddFQCReportItem } from "./Api";
import * as XLSX from "xlsx";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "WCAOIParticulars",
  components: {},
  props: {
    tableData: {
      type: Array,
      default: () => {
        return [];
      },
    },
  },
  data() {
    return {
      moment,
      loading: false, //表格加载中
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
        date: "",
        TOTAL_NAME: "",
        working: "白班",
        device: "",
        CSAMPLE: "",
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
  created() {},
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
      // sheetJson[3].forEach((item, index) => {
      //     if (item && index) {
      //         let obj = {
      //             field: sheetJson[3][_index],
      //             title: sheetJson[3][_index],
      //             width: 100,
      //             type: "input",
      //             children: [],
      //         }
      //         if (_index + 1 != index) {
      //             for (let i = _index; i < index; i++) {
      //                 obj.children.push({
      //                     field: sheetJson[4][i],
      //                     title: sheetJson[4][i],
      //                     width: 100,
      //                     type: "input",
      //                 })
      //             }
      //         }

      //         this.columnData.push(obj)
      //         _index = index
      //     }
      //     if (index == sheetJson[3].length - 1) {
      //         console.log(_index);
      //         if (!item) {
      //             let obj = {
      //                 field: sheetJson[3][_index],
      //                 title: sheetJson[3][_index],
      //                 width: 100,
      //                 type: "input",
      //                 children: [],
      //             }
      //             for (let i = _index; i <= index; i++) {
      //                 obj.children.push({
      //                     field: sheetJson[4][i],
      //                     title: sheetJson[4][i],
      //                     width: 100,
      //                     type: "input",
      //                 })
      //             }
      //             this.columnData.push(obj)
      //         } else {
      //             let obj = {
      //                 field: item,
      //                 title: item,
      //                 width: 100,
      //                 type: "input",
      //                 children: [],
      //             }
      //             this.columnData.push(obj)
      //         }

      //     }
      // });

      sheetJson.forEach((item, index) => {
        if (index > 4 && index < sheetJson.length - 3) {
          let obj = {
            CMO_LOT: null,
            CEQUIPMENT_MODEL_NAME: null,
            CTEMP_SUM: null,
            CKANBAN_OK: null,
            CNG_QTY: null,
            CPANELA_CLAYER: null,
            CPANELA_WHITE: null,
            DRILL_NOCOPPERHOLE_HAVECOPPER: null,
            DRILL_COPPERSLAG: null,
            DRILL_LEAK: null,
            LINE_GAP: null,
            LINE_CCOPPER_SQ: null,
            LINE_YOUNG: null,
            LINE_DRILL_DEV: null,
            GOLD_SHOWCOPPER: null,
            GOLD_OXIDIZE: null,
            GOLD_BLANCH: null,
            GOLD_ROUGH: null,
            PI_BUBBLE: null,
            PI_BOTTOMOXIDIZE: null,
            PI_FALLINGBRIDGE: null,
            PI_PB_EXPOSEDCOPPER: null,
            PI_DEV: null,
            PI_DRILL_BLEEDING: null,
            PI_ENTERDRILL: null,
            PI_FL_WIPEFLOWER: null,
            PI_SUNDRIES: null,
            PI_QTY: null,
            PI_DEVELOP_NOTCLEAN: null,
            PI_BGA_QTY: null,
            PI_EXPOSURE_QTY: null,
            ROLL_COPPER: null,
            CHAR_WIPEFLOWER: null,
            CHAR_DEV: null,
            CHAR_BLURRING: null,
            CHAR_OVERPRINT: null,
            CHAR_PI_QTY: null,
            CHAR_OIL_UP_PAD: null,
            CSOLDER_WIPEFLOWER: null,
            CSOLDER_UP_QTY: null,
            CSOLDER_BLANCH: null,
            CSOLDER_CONSENT: null,
            CSOLDER_HIGH: null,
            CNC_FACE_CRUCH: null,
            CNC_LEAK_V_CUT: null,
            CNC_LEAK_BEER: null,
            CNC_V_DEV: null,
            CNC_BEER_BURR: null,
            CNC_BEERDRILL_DEV: null,
            CNC_VCUT_NOTSWORD: null,
            CNC_POPPING: null,
            OTHER_WIPEFLOWER: null,
            OTHER_CAREA: null,
            PCS_EXTENT_ONE: null,
            FQC_TIME: null,
            FQC_NAME: null,
            CREVIEW_DATETIME: null,
            CREVIEW_NAME: null,
            CSHIFT_NO: null,
            CCHEK_STATUS: null,
            TOTAL_NAME: null,
            CDEVICE_NO: null,
            CDEVICE_NAME: null,
          };
          let _index = 0;
          item.forEach((item1, index1) => {
            if (
              !(sheetJson[4][index1] === null) ||
              obj[sheetJson[3][index1]] !== null
            ) {
              obj[Object.keys(obj)[_index]] = item1;
              _index++;
            }
          });
          this.tableData.push(obj);
        }
      });
      console.log(sheetJson[sheetJson.length - 2][1]);
      if (this.tableData.length) {
        this.formData.date =
          sheetJson[2][0].split(":")[sheetJson[2][0].split(":").length - 1];
        this.formData.TOTAL_NAME =
          sheetJson[sheetJson.length - 2][0].split(":")[1];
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
      }
      this.tableData.forEach((item) => {
        item.FQC_TIME = this.formData.date;
        // item.FQC_NAME = this.formData.name
        item.CREVIEW_DATETIME = moment().format("YYYY-MM-DD HH:mm:ss");
        item.CREVIEW_NAME = getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
        item.CSHIFT_NO = this.formData.working;
        item.CCHEK_STATUS = "已审核";
        item.TOTAL_NAME = this.formData.TOTAL_NAME;
        item.CDEVICE_NO = this.formData.device.CWC_NAME;
        item.CDEVICE_NAME = this.formData.device.CWC_NO;
      });
      AddFQCReportItem(this.tableData).then((res) => {
        if (res.code == 200 && res.data.Success) {
          //提交成功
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

      if (data[0]?.CSAMPLE) {
        means = [
          "",
          "",
          "合计:",
          sum,
          sum1,
          sum2,
          "样品:",
          data[0].CSAMPLE,
          "款",
        ];
      } else {
        means = ["", "", "合计:", sum, sum1, sum2];
      }
      means[52] = "合计:";
      means[53] = sum3;
      sums = ["", "", "统计", data[0]?.TOTAL_NAME];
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
<style lang="scss" scoped>
.WCAOIParticulars {
  background: #fff;
  .vxe-table--body-wrapper {
    height: calc(100vh - 445px);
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
