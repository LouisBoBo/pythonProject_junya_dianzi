<template>
  <div class="FQCInspectionDoardProduction">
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
              v-model="formData.USER_NO"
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
      :footer-span-method="footerRowspanMethod"
      :edit-config="{ trigger: 'click', mode: 'row' }"
      :footer-method="footerMethod"
      show-footer
    >
      <vxe-column type="seq" title="序号" width="80"></vxe-column>
      <vxe-column field="CMO_LOT" title="lot卡号" min-width="120"> </vxe-column>
      <vxe-column
        field="CEQUIPMENT_MODEL_NAME"
        title="生产型号"
        min-width="120"
      >
      </vxe-column>
      <vxe-column field="CTEMP_SUM" title="检板总数" min-width="120">
      </vxe-column>
      <vxe-column field="CKANBAN_OK" title="OK板数" min-width="120">
      </vxe-column>
      <vxe-column field="CNG_QTY" title="不良数" min-width="120"> </vxe-column>
      <vxe-colgroup title="板材">
        <vxe-column field="CPANELA_CLAYER" title="板材分层" min-width="120">
        </vxe-column>
        <vxe-column field="CPANELA_WHITE" title="板材白点" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="孔">
        <vxe-column
          field="DRILL_NOCOPPERHOLE_HAVECOPPER"
          title="无铜孔有铜"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="DRILL_COPPERSLAG" title="铜渣/塞孔" min-width="120">
        </vxe-column>
        <vxe-column field="DRILL_LEAK" title="漏钻孔" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="线路">
        <vxe-column field="LINE_GAP" title="线路缺口" min-width="120">
        </vxe-column>
        <vxe-column field="LINE_CCOPPER_SQ" title="残铜" min-width="120">
        </vxe-column>
        <vxe-column field="LINE_YOUNG" title="线幼" min-width="120">
        </vxe-column>
        <vxe-column field="LINE_DRILL_DEV" title="偏孔" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="金面">
        <vxe-column field="GOLD_SHOWCOPPER" title="金面露铜" min-width="120">
        </vxe-column>
        <vxe-column field="GOLD_OXIDIZE" title="金面氧化" min-width="120">
        </vxe-column>
        <vxe-column field="GOLD_BLANCH" title="金面发白" min-width="120">
        </vxe-column>
        <vxe-column field="GOLD_ROUGH" title="金面粗糙" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="阻焊">
        <vxe-column field="PI_BUBBLE" title="油墨起泡" min-width="120">
        </vxe-column>
        <vxe-column field="PI_BOTTOMOXIDIZE" title="油墨底氧化" min-width="120">
        </vxe-column>
        <vxe-column field="PI_FALLINGBRIDGE" title="油墨掉桥" min-width="120">
        </vxe-column>
        <vxe-column
          field="PI_PB_EXPOSEDCOPPER"
          title="印板擦花露铜"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="PI_DEV" title="油墨偏位" min-width="120">
        </vxe-column>
        <vxe-column field="PI_DRILL_BLEEDING" title="过孔冒油" min-width="120">
        </vxe-column>
        <vxe-column field="PI_ENTERDRILL" title="油墨入孔" min-width="120">
        </vxe-column>
        <vxe-column field="PI_FL_WIPEFLOWER" title="菲林擦花" min-width="120">
        </vxe-column>
        <vxe-column field="PI_SUNDRIES" title="油墨杂物" min-width="120">
        </vxe-column>
        <vxe-column field="PI_QTY" title="下油不良" min-width="120">
        </vxe-column>
        <vxe-column
          field="PI_DEVELOP_NOTCLEAN"
          title="显影不净"
          min-width="120"
        >
        </vxe-column>
        <vxe-column field="PI_BGA_QTY" title="BGA不良" min-width="120">
        </vxe-column>
        <vxe-column field="PI_EXPOSURE_QTY" title="爆光不良" min-width="120">
        </vxe-column
        ><vxe-column field="ROLL_COPPER" title="卷铜" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="字符">
        <vxe-column field="CHAR_WIPEFLOWER" title="字符擦花" min-width="120">
        </vxe-column>
        <vxe-column field="CHAR_DEV" title="字符偏位" min-width="120">
        </vxe-column>
        <vxe-column field="CHAR_BLURRING" title="字符不清" min-width="120">
        </vxe-column>
        <vxe-column field="CHAR_OVERPRINT" title="漏印字符" min-width="120">
        </vxe-column>
        <vxe-column field="CHAR_PI_QTY" title="下油不良" min-width="120">
        </vxe-column>
        <vxe-column field="CHAR_OIL_UP_PAD" title="漏油上焊盘" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="锡面">
        <vxe-column field="CSOLDER_WIPEFLOWER" title="擦花上锡" min-width="120">
        </vxe-column>
        <vxe-column field="CSOLDER_UP_QTY" title="上锡不良" min-width="120">
        </vxe-column>
        <vxe-column field="CSOLDER_BLANCH" title="锡面发白" min-width="120">
        </vxe-column>
        <vxe-column field="CSOLDER_CONSENT" title="锡塞孔" min-width="120">
        </vxe-column>
        <vxe-column field="CSOLDER_HIGH" title="锡高" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="成型">
        <vxe-column field="CNC_FACE_CRUCH" title="板面压伤" min-width="120">
        </vxe-column>
        <vxe-column field="CNC_LEAK_V_CUT" title="漏V刻" min-width="120">
        </vxe-column>
        <vxe-column field="CNC_LEAK_BEER" title="漏啤漏锣" min-width="120">
        </vxe-column>
        <vxe-column field="CNC_V_DEV" title="V偏/露铜" min-width="120">
        </vxe-column>
        <vxe-column field="CNC_BEER_BURR" title="啤板毛刺" min-width="120">
        </vxe-column>
        <vxe-column field="CNC_BEERDRILL_DEV" title="啤孔偏差" min-width="120">
        </vxe-column>
        <vxe-column field="CNC_VCUT_NOTSWORD" title="V刻不过刀" min-width="120">
        </vxe-column>
        <vxe-column field="CNC_POPPING" title="爆孔" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-colgroup title="其它">
        <vxe-column field="OTHER_WIPEFLOWER" title="擦花油墨" min-width="120">
        </vxe-column>
      </vxe-colgroup>
      <vxe-column field="PCS_EXTENT_ONE" title="单PCS面积" min-width="120">
      </vxe-column>
      <vxe-column field="OTHER_CAREA" title="面积" min-width="120">
      </vxe-column>
      <!-- <vxe-column field="CSAMPLE" title="样品" min-width="120">
                </vxe-column> -->
      <!-- <template v-for="imte in columnData"  >
                <vxe-column v-if="!imte.children.length" :key="imte.field" :field="imte.field" :title="imte.title"  :min-width="imte.width"   >
                 </vxe-column>
                <vxe-colgroup v-else :key="imte.field" :field="imte.field" :title="imte.title"  :min-width="imte.width"  >
                    <template v-for="imte in  imte.children " >
                        <vxe-column  :key="imte.field" :field="imte.field" :title="imte.title"  :min-width="imte.width"   >
                            
                        </vxe-column>
                    </template>
                </vxe-colgroup>
            </template> -->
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
import { ParseFileFn, getAll, GetWcInfo, AddFQCReportItem } from "./Api";
import * as XLSX from "xlsx";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "FQCInspectionDoardProduction",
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
        USER_NO: "1",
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
            PCS_EXTENT_ONE: null,
            OTHER_CAREA: null,
            FQC_TIME: null,
            CREVIEW_DATETIME: null,
            CREVIEW_NAME: null,
            CSHIFT_NO: null,
            CCHEK_STATUS: null,
            CDEVICE_NO: null,
            CDEVICE_NAME: null,
            CSAMPLE: null,
            TOTAL_NAME: null,
            FQC_NAME: null,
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
        item.FQC_TIME = this.formData.date;
        item.FQC_NAME = this.formData.name;
        item.CREVIEW_DATETIME = moment().format("YYYY-MM-DD");
        item.CREVIEW_NAME = getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
        item.CSHIFT_NO = this.formData.working;
        item.CCHEK_STATUS = "待审核";
        item.TOTAL_NAME = this.formData.TOTAL_NAME;
        item.CDEVICE_NO = this.formData.device.CWC_NAME;
        item.CDEVICE_NAME = this.formData.device.CWC_NO;
        item.CSAMPLE = this.formData.CSAMPLE;
        item.USER_NO = this.formData.USER_NO;
      });
      AddFQCReportItem(this.tableData).then((res) => {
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
.FQCInspectionDoardProduction {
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
