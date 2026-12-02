<template>
  <div class="fa-press-form">
    <div class="fa-title">内层与层压FA制作记录表</div>
    <div class="fa-sub">
      单号：{{ form.CBILL_NO || "保存后生成" }}　当前环节：{{ form.CCURR_NODE || "IPQC" }}　发起人：{{ form.CAPPLICANT_NAME || "-" }}
    </div>
    <div class="fa-scroll">
      <table class="fa-sheet">
        <tr>
          <td class="label" colspan="2">FA型号(FA No.)</td>
          <td colspan="4"><el-input v-model="form.CFA_NO" size="mini" :disabled="!canEdit('launch')"></el-input></td>
          <td class="label" colspan="2">日期(Date)</td>
          <td colspan="3">
            <el-date-picker v-model="form.CFA_DATE" size="mini" type="date" value-format="yyyy-MM-dd" :disabled="!canEdit('launch')" style="width: 100%"></el-date-picker>
          </td>
          <td class="label">料号</td>
          <td colspan="4">
            <el-select v-model="itemKey" size="mini" filterable remote :remote-method="searchItem" :disabled="!canEdit('launch')" style="width: 100%" @change="selectItem">
              <el-option v-for="item in items" :key="itemValue(item)" :label="itemLabel(item)" :value="itemValue(item)"></el-option>
            </el-select>
          </td>
        </tr>
        <tr>
          <td class="label" colspan="2">排版块数</td>
          <td colspan="2"><el-input v-model="form.CPNL_QTY" size="mini" :disabled="!canEdit('launch')"></el-input></td>
          <td class="label">层数</td>
          <td colspan="2"><el-input v-model="form.CSTACK_QTY" size="mini" :disabled="!canEdit('launch')"></el-input></td>
          <td class="label" colspan="2">牛皮纸张数</td>
          <td colspan="2"><el-input v-model="form.CKRAFT_QTY" size="mini" :disabled="!canEdit('launch')"></el-input></td>
          <td class="label" colspan="2">排版方式</td>
          <td colspan="3"><el-input v-model="form.CLAYERUP_TYPE" size="mini" :disabled="!canEdit('launch')"></el-input></td>
        </tr>
        <tr>
          <td class="label" colspan="2">板料供货商及规格</td>
          <td colspan="14"><el-input v-model="form.CBOARD_VENDOR_SPEC" size="mini" :disabled="!canEdit('launch')"></el-input></td>
        </tr>
        <tr>
          <td class="section" colspan="4">压板结构(Layer-up structure)</td>
          <td class="section" colspan="6">介质厚度抽测(medium THK)</td>
          <td class="section" colspan="6">压板厚度测量(Pressing THK)</td>
        </tr>
        <tr>
          <td colspan="4" rowspan="8" class="image-cell">
            <el-upload v-if="canEdit('launch')" action="" :auto-upload="false" :show-file-list="false" accept="image/*" :on-change="uploadImage">
              <el-button size="mini" type="primary">上传图片</el-button>
            </el-upload>
            <img v-if="structureSrc" :src="structureSrc" class="structure-img" />
            <div v-if="structureLines.length" class="structure-text">
              <div v-for="(line, index) in structureLines" :key="'stack' + index">{{ line }}</div>
            </div>
            <div v-else-if="!form.CSTRUCTURE_URL" class="image-empty">选择料号后带出叠层，再上传压板结构图片</div>
          </td>
          <td class="label" colspan="2">MI要求厚度</td>
          <td colspan="4"><el-input v-model="form.CMEDIUM_REQUIRE" size="mini" :disabled="!canEdit('launch')"></el-input></td>
          <td class="label" colspan="2">MI要求THK</td>
          <td colspan="4"><el-input v-model="form.CPRESS_REQUIRE" size="mini" :disabled="!canEdit('launch')"></el-input></td>
        </tr>
        <tr>
          <td class="label">序号</td>
          <td class="label" colspan="2">左</td>
          <td class="label" colspan="3">右</td>
          <td class="label">序号</td>
          <td class="label" colspan="2">左</td>
          <td class="label" colspan="3">右</td>
        </tr>
        <tr v-for="index in 6" :key="'measure' + index">
          <td>{{ index }}</td>
          <td colspan="2"><el-input v-model="form['CMEDIUM_A' + index]" size="mini" :disabled="!canEdit('lab')"></el-input></td>
          <td colspan="3"><el-input v-model="form['CMEDIUM_B' + index]" size="mini" :disabled="!canEdit('lab')"></el-input></td>
          <td>{{ index }}</td>
          <td colspan="2"><el-input v-model="form['CPRESS_A' + index]" size="mini" :disabled="!canEdit('launch')"></el-input></td>
          <td colspan="3"><el-input v-model="form['CPRESS_B' + index]" size="mini" :disabled="!canEdit('launch')"></el-input></td>
        </tr>
        <tr>
          <td class="label" colspan="16">
            备注：阻抗板要求测量板内介质厚度。签名：IPQC {{ form.CPRESS_SIGN || "" }}　化验室 {{ form.CMEDIUM_SIGN || "" }}　品质确认 {{ form.CMEDIUM_CONFIRM_SIGN || "" }}
          </td>
        </tr>
        <tr>
          <td class="label" colspan="2">压板程序</td>
          <td colspan="6">
            <el-select v-model="programId" size="mini" clearable filterable :disabled="!canEdit('process')" placeholder="选择程序号后自动带出参数" style="width: 100%" @change="loadProgram">
              <el-option v-for="item in programs" :key="item.CID" :label="item.CPROGRAM_NO" :value="item.CID"></el-option>
            </el-select>
          </td>
          <td class="label" colspan="2">程序号</td>
          <td colspan="6"><el-input v-model="form.CPROGRAM_NO" size="mini" :disabled="!canEdit('process')"></el-input></td>
        </tr>
        <tr>
          <td class="label" colspan="2">压板参数</td>
          <td v-for="step in 15" :key="'step' + step" class="label">{{ step }}</td>
          <td class="label">冷压</td>
        </tr>
        <tr>
          <td class="label" colspan="2">温度(℃)</td>
          <td v-for="step in pressSteps" :key="'temp' + step.CSTEP_NO"><el-input v-model="step.CTEMP" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td><el-input v-model="coolStep.CTEMP" size="mini" :disabled="!canEdit('process')"></el-input></td>
        </tr>
        <tr>
          <td class="label" colspan="2">压力(psi)</td>
          <td v-for="step in pressSteps" :key="'pressure' + step.CSTEP_NO"><el-input v-model="step.CPRESSURE" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td><el-input v-model="coolStep.CPRESSURE" size="mini" :disabled="!canEdit('process')"></el-input></td>
        </tr>
        <tr>
          <td class="label" colspan="2">时间(min)</td>
          <td v-for="step in pressSteps" :key="'time' + step.CSTEP_NO"><el-input v-model="step.CTIME" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td><el-input v-model="coolStep.CTIME" size="mini" :disabled="!canEdit('process')"></el-input></td>
        </tr>
        <tr>
          <td class="label" colspan="18">签名（signing）：{{ form.CPROCESS_SIGN || "" }}</td>
        </tr>
        <tr>
          <td class="section" colspan="18">半固化片供应商及规格(Vendor and spec. of PP)</td>
        </tr>
        <tr>
          <td class="label" colspan="2">型号(Type)</td>
          <td class="label" colspan="4">供应商(Vendor)</td>
          <td class="label" colspan="4">R/C</td>
          <td class="label" colspan="4">R/F</td>
          <td class="label" colspan="4">G/T</td>
        </tr>
        <tr v-for="row in form.PpList" :key="'pp' + row.CSEQ">
          <td colspan="2"><el-input v-model="row.CTYPE" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td colspan="4"><el-input v-model="row.CVENDOR" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td colspan="4"><el-input v-model="row.CRC" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td colspan="4"><el-input v-model="row.CRF" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td colspan="4"><el-input v-model="row.CGT" size="mini" :disabled="!canEdit('process')"></el-input></td>
        </tr>
        <tr>
          <td class="section" colspan="18">靶位距检测(Target distance Inspecting)</td>
        </tr>
        <tr v-for="target in form.Targets" :key="target.CITEM_NAME">
          <td class="label">{{ target.CITEM_NAME }}</td>
          <td class="label">理论值</td>
          <td colspan="2"><el-input v-model="target.CTHEORY" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td class="label">公差</td>
          <td><el-input v-model="target.CTOLERANCE" size="mini" :disabled="!canEdit('process')"></el-input></td>
          <td v-for="cell in targetCells(target, 1)" :key="target.CITEM_NAME + 'a' + cell.CCOL" colspan="1">
            <el-input v-model="cell.CVALUE" size="mini" :disabled="!canEdit('process')" @input="calcAverage(target)"></el-input>
          </td>
          <td class="label">平均</td>
          <td colspan="2">{{ target.CAVERAGE }}</td>
        </tr>
        <tr v-for="target in form.Targets" :key="target.CITEM_NAME + 'row2'">
          <td class="label" colspan="6">{{ target.CITEM_NAME }}第二行</td>
          <td v-for="cell in targetCells(target, 2)" :key="target.CITEM_NAME + 'b' + cell.CCOL">
            <el-input v-model="cell.CVALUE" size="mini" :disabled="!canEdit('process')" @input="calcAverage(target)"></el-input>
          </td>
          <td colspan="3"></td>
        </tr>
        <tr>
          <td class="section" colspan="18">可靠性及外观检查（dependability and surface Inspecting）</td>
        </tr>
        <tr>
          <td class="label" colspan="6">白点织纹、气泡折痕等</td>
          <td colspan="4">
            <el-radio-group v-model="form.CRELIABILITY" :disabled="!canEdit('reliability')">
              <el-radio label="无">无(No)</el-radio>
              <el-radio label="有">有(Yes)</el-radio>
            </el-radio-group>
          </td>
          <td class="label" colspan="2">结论</td>
          <td colspan="6">
            <el-radio-group v-model="form.CRESULT" :disabled="!canEdit('reliability')">
              <el-radio label="ACC">合格(ACC)</el-radio>
              <el-radio label="REJ">不合格(REJ)</el-radio>
            </el-radio-group>
          </td>
        </tr>
        <tr>
          <td class="label" colspan="18">签名（signing）：{{ form.CRELIABILITY_SIGN || "" }}</td>
        </tr>
        <tr>
          <td class="section" colspan="18">审核(Reviewed)</td>
        </tr>
        <tr>
          <td class="label" colspan="2">生产部（PD）</td>
          <td colspan="4">{{ reviewText(form.CPD_MAN, form.CPD_TIME, form.CPD_RESULT, form.CPD_REMARK) }}</td>
          <td class="label" colspan="2">工艺部（TD）</td>
          <td colspan="4">{{ reviewText(form.CTD_MAN, form.CTD_TIME, form.CTD_RESULT, form.CTD_REMARK) }}</td>
          <td class="label" colspan="2">品质部（QD）</td>
          <td colspan="4">{{ reviewText(form.CQD_MAN, form.CQD_TIME, form.CQD_RESULT, form.CQD_REMARK) }}</td>
        </tr>
        <tr>
          <td class="label" colspan="18">CA-FW-ME070-01A0</td>
        </tr>
      </table>
    </div>
    <vxe-table v-if="form.Logs && form.Logs.length" style="margin-top: 10px" border size="mini" align="center" :data="form.Logs">
      <vxe-column field="CNODE_NAME" title="环节" min-width="120"></vxe-column>
      <vxe-column field="CACTION_TYPE" title="动作" width="80"></vxe-column>
      <vxe-column field="CTO_NODE" title="流向" min-width="120"></vxe-column>
      <vxe-column field="CACTOR_NAME" title="操作人" min-width="100"></vxe-column>
      <vxe-column field="CACTION_TIME" title="时间" min-width="160">
        <template #default="{ row }">{{ formatTime(row.CACTION_TIME) }}</template>
      </vxe-column>
      <vxe-column field="CREMARK" title="意见" min-width="160"></vxe-column>
    </vxe-table>
  </div>
</template>

<script>
import moment from "moment";
import { GetItems, GetMi, GetProgram, UploadStructure } from "./FaPressApi";

/**
 * 内层与层压FA表单。发起、审批、查询三个页面共用，按当前环节控制可编辑区域。
 */
export default {
  name: "FaPressForm",
  props: {
    /** launch 发起，approve 审批，view 只读查询 */
    mode: { type: String, default: "view" },
  },
  data() {
    return {
      form: this.createEmpty(),
      items: [],
      itemKey: null,
      programs: [],
      programId: null,
      structureLines: [],
    };
  },
  computed: {
    /** 15 段压板参数，按步骤号排序 */
    pressSteps() {
      return this.form.Params.filter((item) => item.CPARAM_TYPE === "压板").sort((a, b) => a.CSTEP_NO - b.CSTEP_NO);
    },
    /** 冷压参数 */
    coolStep() {
      return this.form.Params.find((item) => item.CPARAM_TYPE === "冷压") || { CTEMP: "", CPRESSURE: "", CTIME: "" };
    },
    /**
     * 压板结构图走当前站点的 attaches 目录。直连 MinIO 端口时浏览器会显示裂图。
     * @returns {String} 图片地址
     */
    structureSrc() {
      const path = (this.form.CSTRUCTURE_PATH || "").replace(/\\/g, "/");
      if (path && !/^https?:/i.test(path)) return `/${path.replace(/^\/+/, "")}`;
      const url = this.form.CSTRUCTURE_URL || "";
      const index = url.indexOf("/attaches/");
      return index >= 0 ? url.substring(index) : url;
    },
  },
  methods: {
    /**
     * 生成空白表单，保证 6 个实测、15 段参数、3 行半固化片和两个边的格子都存在。
     * @returns {Object} 空白明细
     */
    createEmpty() {
      const params = [];
      for (let step = 1; step <= 15; step++) {
        params.push({ CPARAM_TYPE: "压板", CSTEP_NO: step, CTEMP: "", CPRESSURE: "", CTIME: "" });
      }
      params.push({ CPARAM_TYPE: "冷压", CSTEP_NO: 0, CTEMP: "", CPRESSURE: "", CTIME: "" });
      return {
        CID: 0,
        CBILL_NO: "",
        CITEM_NO: "",
        CITEM_VERSION: "",
        CFA_NO: "",
        CFA_DATE: moment().format("YYYY-MM-DD"),
        CPNL_QTY: "",
        CSTACK_QTY: "",
        CBOARD_VENDOR_SPEC: "",
        CKRAFT_QTY: "",
        CLAYERUP_TYPE: "",
        CSTRUCTURE_PATH: "",
        CSTRUCTURE_URL: "",
        CMEDIUM_REQUIRE: "",
        CMEDIUM_A1: "", CMEDIUM_B1: "", CMEDIUM_A2: "", CMEDIUM_B2: "", CMEDIUM_A3: "", CMEDIUM_B3: "",
        CMEDIUM_A4: "", CMEDIUM_B4: "", CMEDIUM_A5: "", CMEDIUM_B5: "", CMEDIUM_A6: "", CMEDIUM_B6: "",
        CPRESS_REQUIRE: "",
        CPRESS_A1: "", CPRESS_B1: "", CPRESS_A2: "", CPRESS_B2: "", CPRESS_A3: "", CPRESS_B3: "",
        CPRESS_A4: "", CPRESS_B4: "", CPRESS_A5: "", CPRESS_B5: "", CPRESS_A6: "", CPRESS_B6: "",
        CPROGRAM_NO: "",
        CRELIABILITY: "",
        CRESULT: "",
        CCURR_NODE: "IPQC",
        Params: params,
        PpList: [1, 2, 3].map((seq) => ({ CSEQ: seq, CTYPE: "", CVENDOR: "", CRC: "", CRF: "", CGT: "" })),
        Targets: ["长边", "短边"].map((name) => ({
          CITEM_NAME: name,
          CTHEORY: "",
          CTOLERANCE: "",
          CAVERAGE: "",
          Values: this.createTargetValues(),
        })),
        Logs: [],
      };
    },
    /**
     * 一个边的两行六列实测格。
     * @returns {Array} 实测格
     */
    createTargetValues() {
      const values = [];
      for (let row = 1; row <= 2; row++) {
        for (let col = 1; col <= 6; col++) values.push({ CROW: row, CCOL: col, CVALUE: "" });
      }
      return values;
    },
    /**
     * 用接口明细覆盖空白表单，缺的格子补空，避免输入框消失。
     * @param {Object} detail 明细
     * @param {Array} programs 程序号列表
     */
    setData(detail, programs) {
      const empty = this.createEmpty();
      const data = Object.assign(empty, detail || {});
      data.Params = this.mergeParams(empty.Params, detail && detail.Params);
      data.PpList = this.mergePp(empty.PpList, detail && detail.PpList);
      data.Targets = this.mergeTargets(empty.Targets, detail && detail.Targets);
      data.Logs = (detail && detail.Logs) || [];
      if (data.CFA_DATE) data.CFA_DATE = moment(data.CFA_DATE).format("YYYY-MM-DD");
      this.form = data;
      this.programs = programs || [];
      this.programId = null;
      this.structureLines = [];
      if (data.CITEM_NO) {
        const current = { CITEM_NO: data.CITEM_NO, CITEM_VERSION: data.CITEM_VERSION };
        this.items = [current];
        this.itemKey = this.itemValue(current);
      } else {
        this.itemKey = null;
      }
    },
    /**
     * 取出当前表单，提交前由父页面调用。
     * @returns {Object} 明细
     */
    getData() {
      return JSON.parse(JSON.stringify(this.form));
    },
    /**
     * 判断某个区域当前能不能改。
     * @param {String} section launch、lab、confirm、process、reliability
     * @returns {Boolean} 是否可编辑
     */
    canEdit(section) {
      if (this.mode === "view") return false;
      const node = this.form.CCURR_NODE || "IPQC";
      if (this.mode === "launch") return (node === "IPQC" || node === "未提交") && section === "launch";
      const map = {
        化验室填写: "lab",
        介质厚度确认: "confirm",
        工艺填写: "process",
        可靠性外观检查: "reliability",
      };
      return map[node] === section;
    },
    /**
     * 远程搜索料号。
     * @param {String} query 关键字
     */
    searchItem(query) {
      GetItems({ condition: query || "", pageIndex: 1, pageSize: 20 }).then((res) => {
        if (res.code == 200 && res.data.Success) this.items = res.data.Datas || [];
      });
    },
    /**
     * 料号下拉显示编号和版本。同一料号有多个版本。
     * @param {Object} item 料号
     * @returns {String} 显示文字
     */
    itemLabel(item) {
      return item.CITEM_VERSION ? `${item.CITEM_NO} / ${item.CITEM_VERSION}` : item.CITEM_NO;
    },
    /**
     * 料号和版本组成下拉值，避免同一料号多个版本分不清。
     * @param {Object} item 料号
     * @returns {String} 下拉值
     */
    itemValue(item) {
      return `${item.CITEM_NO}@@${item.CITEM_VERSION || ""}`;
    },
    /**
     * 选中料号后按版本向 ERP 取 MI，能对上的字段写入表单。
     * @param {String} key 料号和版本
     */
    selectItem(key) {
      const item = this.items.find((row) => this.itemValue(row) === key);
      if (!item) return;
      this.form.CITEM_NO = item.CITEM_NO;
      this.form.CITEM_VERSION = item.CITEM_VERSION;
      this.form.CFA_NO = item.CITEM_NO;
      this.form.CPNL_QTY = "";
      this.form.CSTACK_QTY = "";
      this.form.CBOARD_VENDOR_SPEC = "";
      this.form.CMEDIUM_REQUIRE = "";
      this.form.CPRESS_REQUIRE = "";
      this.form.CPROGRAM_NO = "";
      this.programId = null;
      this.form.Params = this.createEmpty().Params;
      this.form.PpList = this.createEmpty().PpList;
      this.form.Targets.forEach((target) => {
        target.CTHEORY = "";
        target.CTOLERANCE = "";
      });
      this.structureLines = [];
      GetMi({ itemNo: item.CITEM_NO, version: item.CITEM_VERSION || "" }).then((res) => {
        if (res.code == 200 && res.data.Success && res.data.Datas) {
          this.applyMi(res.data.Datas);
          this.$message.success("已从MI带出资料");
        } else {
          this.$message.warning((res.data && res.data.Content) || "ERP中未找到该料号版本的MI");
        }
      });
    },
    /**
     * 把 MI 里有值的字段写入表单。程序号能对上本系统程序时，再带出温度、压力和时间。
     * @param {Object} data MI 资料
     */
    applyMi(data) {
      ["CFA_NO", "CITEM_VERSION", "CPNL_QTY", "CSTACK_QTY", "CBOARD_VENDOR_SPEC", "CMEDIUM_REQUIRE", "CPRESS_REQUIRE", "CPROGRAM_NO"].forEach((key) => {
        if (data[key]) this.form[key] = data[key];
      });
      if (data.PpList && data.PpList.length) this.form.PpList = this.mergePp(this.createEmpty().PpList, data.PpList);
      (data.Targets || []).forEach((item) => {
        const found = this.form.Targets.find((row) => row.CITEM_NAME === item.CITEM_NAME);
        if (!found) return;
        if (item.CTHEORY) found.CTHEORY = item.CTHEORY;
        if (item.CTOLERANCE) found.CTOLERANCE = item.CTOLERANCE;
      });
      this.structureLines = data.StructureLines || [];
      const program = (this.programs || []).find((item) => item.CPROGRAM_NO === this.form.CPROGRAM_NO);
      if (program) {
        this.programId = program.CID;
        this.loadProgram(program.CID);
      }
    },
    /**
     * 上传压板结构图片到 MinIO。
     * @param {Object} file 选择的文件
     */
    uploadImage(file) {
      const param = new FormData();
      param.append("formFile", file.raw);
      UploadStructure(param).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.form.CSTRUCTURE_PATH = res.data.Datas.CFILE_PATH;
          this.form.CSTRUCTURE_URL = res.data.Datas.CURL;
          this.$message.success("图片已上传");
        } else {
          this.$message.error(res.data.Content || res.msg || "上传失败");
        }
      });
    },
    /**
     * 选择程序号后加载温度、压力和时间。工艺工程师仍可修改。
     * @param {Number} id 程序主键
     */
    loadProgram(id) {
      if (!id) return;
      GetProgram(id).then((res) => {
        if (res.code == 200 && res.data.Success) {
          const program = res.data.Datas || {};
          this.form.CPROGRAM_NO = program.CPROGRAM_NO;
          this.form.Params = this.mergeParams(this.createEmpty().Params, program.Params);
        } else {
          this.$message.error(res.data.Content || "程序参数获取失败");
        }
      });
    },
    /**
     * 取出某一行的 6 个实测格。
     * @param {Object} target 长边或短边
     * @param {Number} row 行号
     * @returns {Array} 实测格
     */
    targetCells(target, row) {
      return (target.Values || []).filter((item) => item.CROW === row).sort((a, b) => a.CCOL - b.CCOL);
    },
    /**
     * 用已填写的数字计算平均值。不能转成数字的格子不参与。
     * @param {Object} target 长边或短边
     */
    calcAverage(target) {
      const values = (target.Values || [])
        .map((item) => item.CVALUE)
        .filter((item) => item !== "" && item != null && !Number.isNaN(Number(item)));
      if (!values.length) {
        target.CAVERAGE = "";
        return;
      }
      const sum = values.reduce((total, item) => total + Number(item), 0);
      target.CAVERAGE = String(Math.round((sum / values.length) * 10000) / 10000);
    },
    /**
     * 拼接审核栏显示文字。
     * @param {String} name 审核人
     * @param {String} time 审核时间
     * @param {String} result 结果
     * @param {String} remark 意见
     * @returns {String} 显示文字
     */
    reviewText(name, time, result, remark) {
      if (!name) return "";
      return `${name} ${this.formatTime(time)} ${result || ""} ${remark || ""}`;
    },
    /**
     * 格式化时间。
     * @param {String} value 时间
     * @returns {String} yyyy-MM-dd HH:mm:ss
     */
    formatTime(value) {
      return value ? moment(value).format("YYYY-MM-DD HH:mm:ss") : "";
    },
    /**
     * 用返回值覆盖空白参数，保留 15 段和冷压的格子。
     * @param {Array} empty 空白参数
     * @param {Array} source 接口参数
     * @returns {Array} 合并后的参数
     */
    mergeParams(empty, source) {
      const rows = JSON.parse(JSON.stringify(empty));
      (source || []).forEach((item) => {
        const found = rows.find((row) => row.CPARAM_TYPE === item.CPARAM_TYPE && row.CSTEP_NO === item.CSTEP_NO);
        if (found) {
          found.CTEMP = item.CTEMP;
          found.CPRESSURE = item.CPRESSURE;
          found.CTIME = item.CTIME;
        }
      });
      return rows;
    },
    /**
     * 半固化片固定三行。
     * @param {Array} empty 空白行
     * @param {Array} source 接口行
     * @returns {Array} 三行半固化片
     */
    mergePp(empty, source) {
      const rows = JSON.parse(JSON.stringify(empty));
      (source || []).forEach((item) => {
        const found = rows.find((row) => row.CSEQ === item.CSEQ);
        if (found) Object.assign(found, item);
      });
      return rows;
    },
    /**
     * 长边和短边补齐两行六列。
     * @param {Array} empty 空白边
     * @param {Array} source 接口边
     * @returns {Array} 两个边
     */
    mergeTargets(empty, source) {
      const rows = JSON.parse(JSON.stringify(empty));
      (source || []).forEach((item) => {
        const found = rows.find((row) => row.CITEM_NAME === item.CITEM_NAME);
        if (!found) return;
        found.CTHEORY = item.CTHEORY;
        found.CTOLERANCE = item.CTOLERANCE;
        found.CAVERAGE = item.CAVERAGE;
        (item.Values || []).forEach((cell) => {
          const targetCell = found.Values.find((value) => value.CROW === cell.CROW && value.CCOL === cell.CCOL);
          if (targetCell) targetCell.CVALUE = cell.CVALUE;
        });
      });
      return rows;
    },
  },
};
</script>

<style scoped>
.fa-press-form {
  height: calc(100vh - 220px);
  overflow: auto;
}
.fa-title {
  text-align: center;
  font-size: 18px;
  font-weight: bold;
  margin-bottom: 6px;
}
.fa-sub {
  margin-bottom: 8px;
  color: #606266;
}
.fa-scroll {
  overflow: auto;
}
.fa-sheet {
  width: 1500px;
  border-collapse: collapse;
  table-layout: fixed;
}
.fa-sheet td {
  border: 1px solid #dcdfe6;
  padding: 4px;
  text-align: center;
  font-size: 12px;
}
.fa-sheet .label {
  background: #f5f7fa;
  width: 90px;
}
.fa-sheet .section {
  background: #eef5ff;
  font-weight: bold;
}
.image-cell {
  vertical-align: top;
}
.structure-img {
  max-width: 280px;
  max-height: 220px;
  margin-top: 8px;
}
.image-empty {
  color: #909399;
  margin-top: 12px;
}
.structure-text {
  margin-top: 8px;
  text-align: left;
  color: #606266;
  line-height: 1.5;
  max-height: 180px;
  overflow: auto;
}
</style>
