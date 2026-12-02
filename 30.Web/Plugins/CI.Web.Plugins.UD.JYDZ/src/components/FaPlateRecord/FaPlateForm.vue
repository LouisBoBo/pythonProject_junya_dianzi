<template>
  <div class="fa-page">
    <div id="printArea" class="fa-sheet">
      <aside class="fa-side"></aside>
      <div class="fa-main">
        <div class="fa-head">
          <div class="fa-brand">
            <img :src="imgSrc('logo.png')" alt="" />
            <img :src="imgSrc('company.png')" alt="" />
          </div>
          <div class="form-title">电镀<span style="margin: 0 4px;">FA</span>记录表</div>
        </div>

        <table class="fa-table">
          <tr>
            <td class="line-row" colspan="24">
              <div class="line-date">
                <span>
                  线别：
                  <label><input type="checkbox" :checked="form.line === 'A'" :disabled="!canEdit('launch')" @change="pick('line', 'A')" />A线</label>
                  <label><input type="checkbox" :checked="form.line === 'B'" :disabled="!canEdit('launch')" @change="pick('line', 'B')" />B线</label>
                  <label><input type="checkbox" :checked="form.line === 'C'" :disabled="!canEdit('launch')" @change="pick('line', 'C')" />C线</label>
                </span>
                <span>
                  日期：
                  <input class="date year" v-model="form.year" :disabled="!canEdit('launch')" />年
                  <input class="date" v-model="form.month" :disabled="!canEdit('launch')" />月
                  <input class="date" v-model="form.day" :disabled="!canEdit('launch')" />日
                </span>
              </div>
            </td>
          </tr>
          <tr>
            <td class="sec" colspan="24">一、基本资料</td>
          </tr>
          <tr>
            <td class="nest" colspan="24">
              <table class="info-table">
                <tr>
                  <td class="mix model">
                    <div class="pair-fill">
                      <span>生产型号：</span>
                      <el-select v-if="canEdit('launch')" ref="itemNoRef" v-model="itemKey" size="mini" filterable remote :remote-method="searchItem" placeholder="请选择" @change="selectItem" @visible-change="onItemVisible">
                        <el-option v-for="item in items" :key="itemValue(item)" :label="itemLabel(item)" :value="itemValue(item)"></el-option>
                      </el-select>
                      <input v-else :value="itemLabel(form)" disabled />
                    </div>
                  </td>
                  <td class="mix">
                    <div class="pair-fill">
                      <span>客户名称：</span>
                      <input v-model="form.customer" :disabled="!canEdit('launch')" />
                    </div>
                  </td>
                  <td class="mix">
                    <div class="pair-fill">
                      <span>表面处理：</span>
                      <input v-model="form.surface" :disabled="!canEdit('launch')" />
                    </div>
                  </td>
                  <td class="mix">
                    <div class="pair-fit">
                      <span>A/B料：</span>
                      <label><input type="checkbox" :checked="form.abType === 'A'" :disabled="!canEdit('launch')" @change="pick('abType', 'A')" />A料</label>
                      <label><input type="checkbox" :checked="form.abType === 'B'" :disabled="!canEdit('launch')" @change="pick('abType', 'B')" />B料</label>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td class="mix" colspan="2">
                    <div class="pair-fit">
                      <span>生产板尺寸：</span>
                      <input v-model="form.boardLen" :disabled="!canEdit('launch')" />
                      <span>mm</span>
                      <span style="margin: 0 2px; font-size: 14px;">×</span>
                      <input v-model="form.boardWid" :disabled="!canEdit('launch')" />
                      <span>mm</span>
                    </div>
                  </td>
                  <td class="mix" colspan="2">
                    <div class="pair-fit">
                      <span>最小菲林线宽/线距：</span>
                      <input v-model="form.minLineW" :disabled="!canEdit('launch')" />
                      <span>/</span>
                      <input v-model="form.minLineS" :disabled="!canEdit('launch')" />
                      <span>mm</span>
                    </div>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td class="mix" colspan="16">
              <div class="pair-fit">
                <span>板厚：</span>
                <input v-model="form.boardThick" :disabled="!canEdit('launch')" />
                <span>mm；</span>
                <span>最小钻孔孔径：</span>
                <input v-model="form.minHole" :disabled="!canEdit('launch')" />
                <span>mm；</span>
                <span>厚径比：</span>
                <input class="short" v-model="form.aspectL" :disabled="!canEdit('launch')" />
                <span style="margin: 0 2px;">:</span>
                <input class="short" v-model="form.aspectR" :disabled="!canEdit('launch')" />
              </div>
            </td>
            <td class="mix" colspan="8">
              <div class="pair-fit">
                <span>底铜厚度</span>
                <input class="short" v-model="form.baseCu1" :disabled="!canEdit('launch')" />
                <span>/</span>
                <input class="short" v-model="form.baseCu2" :disabled="!canEdit('launch')" />
                <span>OZ</span>
              </div>
            </td>
          </tr>

          <tr>
            <td class="sec" colspan="24">二、电镀面积</td>
          </tr>
          <tr>
            <td class="nest" colspan="24">
              <table class="area-table">
                <tr>
                  <td class="ctr item">项目</td>
                  <td class="ctr">TL面</td>
                  <td class="ctr">BL面</td>
                </tr>
                <tr>
                  <td class="ctr">电镀面积百分比（%）</td>
                  <td>
                    <input v-model="form.tlPct" :disabled="!canEdit('launch')" />
                  </td>
                  <td>
                    <input v-model="form.blPct" :disabled="!canEdit('launch')" />
                  </td>
                </tr>
                <tr>
                  <td class="ctr">电镀面积（ft²）</td>
                  <td>
                    <input v-model="form.tlFt" :disabled="!canEdit('launch')" />
                  </td>
                  <td>
                    <input v-model="form.blFt" :disabled="!canEdit('launch')" />
                  </td>
                </tr>
              </table>
            </td>
          </tr>

          <tr>
            <td class="sec" colspan="24">三、电镀要求与电流指示</td>
          </tr>
          <tr>
            <td class="nest" colspan="24">
              <table class="sub-table">
                <tr>
                  <td class="ctr item">项目</td>
                  <td class="ctr" colspan="2">板电</td>
                  <td class="ctr" colspan="2">图形镀铜</td>
                  <td class="ctr" colspan="2">图形镀锡</td>
                </tr>
                <tr>
                  <td class="lab" rowspan="2">要求厚度（um）</td>
                  <td class="ctr">孔铜</td>
                  <td class="ctr">表铜</td>
                  <td class="ctr" v-for="lab in thickLabs" :key="lab">{{ lab }}</td>
                </tr>
                <tr>
                  <td v-for="i in 6" :key="'thick' + i">
                    <input v-model="form.thick[i - 1]" :disabled="!canEdit('launch')" />
                  </td>
                </tr>
                <tr v-for="row in currentRows" :key="row.key">
                  <td class="lab">{{ row.label }}</td>
                  <td v-if="row.mergeBoard" colspan="2">
                    <input v-model="form[row.key][0]" :disabled="!canEdit('launch')" />
                  </td>
                  <template v-else>
                    <td>
                      <input v-model="form[row.key][0]" :disabled="!canEdit('launch')" />
                    </td>
                    <td>
                      <input v-model="form[row.key][1]" :disabled="!canEdit('launch')" />
                    </td>
                  </template>
                  <td v-for="i in 4" :key="row.key + i">
                    <input v-model="form[row.key][i + 1]" :disabled="!canEdit('launch')" />
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td class="mix" colspan="24">
              <div class="pair-fit">
                <span>夹板方式：</span>
                <label><input type="checkbox" :checked="form.clamp === 'H'" :disabled="!canEdit('launch')" @change="pick('clamp', 'H')" />横夹</label>
                <label><input type="checkbox" :checked="form.clamp === 'V'" :disabled="!canEdit('launch')" @change="pick('clamp', 'V')" />竖夹</label>
                <span class="gap">数量：</span>
                <input class="short" v-model="form.qty" :disabled="!canEdit('launch')" />
                <span>块/飞靶</span>
                <span class="edge-pick">
                  <label><input type="checkbox" :checked="form.edgeBar === 'Y'" :disabled="!canEdit('launch')" @change="pick('edgeBar', 'Y')" />是</label>
                  <label><input type="checkbox" :checked="form.edgeBar === 'N'" :disabled="!canEdit('launch')" @change="pick('edgeBar', 'N')" />否</label>夹边条
                </span>
                <span class="gap">FA板生产缸号：</span>
                <input class="short" v-model="form.tankNo" :disabled="!canEdit('launch')" />
                <span>#铜缸</span>
              </div>
            </td>
          </tr>

          <tr>
            <td class="sec" colspan="24">四、铜厚检测</td>
          </tr>
          <tr>
            <td class="nest" colspan="24">
              <table class="cu-table">
                <tr>
                  <td class="ctr seq" rowspan="2">序号</td>
                  <td class="ctr" rowspan="2" :colspan="pointCount">孔铜测厚仪检测数据(um)</td>
                  <td class="ctr" colspan="4">切片数据(um)</td>
                  <td class="ctr judge" rowspan="2">判定</td>
                  <td class="ctr checker" rowspan="2">检测人</td>
                </tr>
                <tr>
                  <td class="ctr slice">孔壁铜厚</td>
                  <td class="ctr slice">表面铜厚</td>
                  <td class="ctr slice">孔壁锡厚</td>
                  <td class="ctr slice">表面锡厚</td>
                </tr>
                <tr v-for="(pos, ri) in positions" :key="pos">
                  <td class="ctr">{{ pos }}</td>
                  <td v-for="ci in pointCount" :key="pos + ci">
                    <input class="cu-point" v-model="form.cuPoints[ri][ci - 1]" :disabled="!canEdit('meter')" />
                  </td>
                  <td>
                    <input v-model="form.slice[ri].wallCu" :disabled="!canEdit('lab')" />
                  </td>
                  <td v-if="ri === positions.length - 1" class="slash">
                    <svg viewBox="0 0 1 1" preserveAspectRatio="none"><line x1="0" y1="0" x2="1" y2="1" stroke="#333" stroke-width="0.8" vector-effect="non-scaling-stroke" /></svg>
                  </td>
                  <td v-else>
                    <input v-model="form.slice[ri].surfCu" :disabled="!canEdit('lab')" />
                  </td>
                  <td>
                    <input v-model="form.slice[ri].wallSn" :disabled="!canEdit('lab')" />
                  </td>
                  <td v-if="ri === positions.length - 1" class="slash">
                    <svg viewBox="0 0 1 1" preserveAspectRatio="none"><line x1="0" y1="0" x2="1" y2="1" stroke="#333" stroke-width="0.8" vector-effect="non-scaling-stroke" /></svg>
                  </td>
                  <td v-else>
                    <input v-model="form.slice[ri].surfSn" :disabled="!canEdit('lab')" />
                  </td>
                  <td v-if="ri === 0" rowspan="3">
                    <el-select v-if="canEdit('lab')" popper-class="my-custom-arrow" v-model="form.cuJudge" size="mini" placeholder="">
                      <el-option :key="1" label="ACC" value="ACC"></el-option>
                      <el-option :key="2" label="REJ" value="REJ"></el-option>
                    </el-select>
                    <textarea v-else :value="form.cuJudge" disabled></textarea>
                  </td>
                  <td v-else-if="ri === positions.length - 1">
                    <input v-model="form.cuJudgeLast" :disabled="!canEdit('lab')" />
                  </td>
                  <td v-if="ri === 0" rowspan="3">
                    <textarea v-model="form.cuUser" :disabled="!canEdit('lab')"></textarea>
                  </td>
                  <td v-else-if="ri === positions.length - 1">
                    <input v-model="form.cuUserLast" :disabled="!canEdit('lab')" />
                  </td>
                </tr>
              </table>
            </td>
          </tr>

          <tr>
            <td class="sec" colspan="24">五、蚀刻后检查</td>
          </tr>
          <tr>
            <td class="nest" colspan="24">
              <table class="etch-table">
                <tr>
                  <td class="ctr hole">孔径测量(mm)</td>
                  <td class="ctr">外观品质状况及线宽/线距检测</td>
                </tr>
                <tr>
                  <td>
                    <table class="hole-table">
                      <tr>
                        <td class="ctr">孔径要求值</td>
                        <td class="ctr">实际孔径</td>
                        <td class="ctr">结果判定</td>
                      </tr>
                      <tr v-for="(hole, hi) in form.holes" :key="'hole' + hi">
                        <td>
                          <input v-model="hole.require" :disabled="!canEdit('etch')" />
                        </td>
                        <td>
                          <input v-model="hole.actual" :disabled="!canEdit('etch')" />
                        </td>
                        <td>
                          <input v-model="hole.result" :disabled="!canEdit('etch')" />
                        </td>
                      </tr>
                    </table>
                  </td>
                  <td>
                    <div class="appear-box">
                      <div class="appear-line">外观基本要求：无夹膜、镀层不良、锡薄、渗镀、针孔等</div>
                      <div class="appear-line">
                        <span class="appear-lab">实际外观状况：</span>
                        <input v-model="form.appearActual" :disabled="!canEdit('etch')" />
                      </div>
                      <div class="appear-line">
                        <span class="appear-lab">要求线宽/线距：</span>
                        <input v-model="form.reqLine" :disabled="!canEdit('etch')" />
                      </div>
                      <div class="appear-line">
                        <span class="appear-lab">实际线宽/线距：</span>
                        <input v-model="form.actLine" :disabled="!canEdit('etch')" />
                      </div>
                      <div class="appear-line appear-result-line">
                        <span class="appear-lab">检测结果判定：</span>
                        <textarea class="appear-result" v-model="form.etchResult" :disabled="!canEdit('etch')"></textarea>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td class="mix">
                    <div class="pair-fill">
                      <span>检测人：</span>
                      <input v-model="form.etchUserLeft" :disabled="!canEdit('etch')" />
                    </div>
                  </td>
                  <td class="mix">
                    <div class="pair-fill">
                      <span>检测人：</span>
                      <input v-model="form.etchUserRight" :disabled="!canEdit('etch')" />
                    </div>
                  </td>
                </tr>
              </table>
            </td>
          </tr>

          <tr>
            <td class="sec" colspan="24">
              <div class="pair-fill">
                <span style="padding-right: 12px;">六、备注</span>
                <input v-model="form.remark" :disabled="!canEdit('aoi')" />
              </div>
            </td>
          </tr>
          <tr>
            <td class="ctr" colspan="8">制作</td>
            <td class="ctr" colspan="8">审核</td>
            <td class="ctr" colspan="8">品质部确认</td>
          </tr>
          <tr>
            <td colspan="8">
              <input v-model="form.maker" :disabled="!canEdit('launch')" />
            </td>
            <td colspan="8">
              <input v-model="form.auditor" disabled />
            </td>
            <td colspan="8">
              <input v-model="form.qa" disabled />
            </td>
          </tr>
        </table>
        <div class="doc-no">CA-FW-ME014-01A4</div>
      </div>

      <aside class="fa-copy">
        <div class="copy-block">第一联 工艺部（白色）</div>
        <div class="copy-block">第二联 品质部（红色）</div>
      </aside>
    </div>
  </div>
</template>

<script>
import { GetItems, GetMi } from "./Api";

function blankPoints() {
  return Array.from({ length: 4 }, function () {
    return Array.from({ length: 9 }, function () {
      return "";
    });
  });
}
function blankSlice() {
  return Array.from({ length: 4 }, function () {
    return { wallCu: "", surfCu: "", wallSn: "", surfSn: "" };
  });
}
function blankHoles() {
  return Array.from({ length: 6 }, function () {
    return { require: "", actual: "", result: "" };
  });
}
function blankSix() {
  return ["", "", "", "", "", ""];
}
function text(value) {
  return value == null ? "" : String(value);
}
function padText(list, length) {
  const source = Array.isArray(list) ? list : [];
  const result = [];
  for (let i = 0; i < length; i++) result.push(text(source[i]));
  return result;
}
function createEmpty() {
  const today = new Date();
  return {
    cid: 0,
    currNode: "",
    line: "",
    year: String(today.getFullYear()),
    month: String(today.getMonth() + 1),
    day: String(today.getDate()),
    itemNo: "",
    itemVersion: "",
    customer: "",
    surface: "",
    abType: "",
    boardLen: "",
    boardWid: "",
    minLineW: "",
    minLineS: "",
    boardThick: "",
    minHole: "",
    aspectL: "",
    aspectR: "",
    baseCu1: "",
    baseCu2: "",
    tlPct: "",
    blPct: "",
    tlFt: "",
    blFt: "",
    thick: blankSix(),
    asf: blankSix(),
    minutes: blankSix(),
    clamp: "",
    qty: "",
    edgeBar: "",
    tankNo: "",
    cuPoints: blankPoints(),
    slice: blankSlice(),
    cuJudge: "",
    cuUser: "",
    cuJudgeLast: "",
    cuUserLast: "",
    holes: blankHoles(),
    appearActual: "",
    reqLine: "",
    actLine: "",
    etchResult: "",
    etchUserLeft: "",
    etchUserRight: "",
    remark: "",
    maker: "",
    auditor: "",
    qa: "",
  };
}

/**
 * 电镀FA纸质表单。页面用 setData / getData 读写，字段与保存接口对应。
 */
export default {
  name: "FaPlateForm",
  props: {
    /** launch 发起，approve 办理，view 只读 */
    mode: { type: String, default: "view" },
  },
  data() {
    return {
      pointCount: 9,
      positions: ["①左", "②中", "③右", "DIMM"],
      thickLabs: ["孔壁铜厚", "表面铜厚", "孔壁锡厚", "表面锡厚"],
      currentRows: [
        { key: "asf", label: "电流密度（ASF）", mergeBoard: true },
        { key: "minutes", label: "电镀时间（min）", mergeBoard: true },
      ],
      form: createEmpty(),
      items: [],
      itemKey: null,
    };
  },
  methods: {
    //加载静态资源图片
    imgSrc(name) {
      const base = (process.env.BASE_URL || "/").replace(/\/?$/, "/");
      return `${base}Images/${name}`;
    },
    /**
     * 当前环节能不能改这一段。禁用后仍用原来的输入框。
     * @param {String} section launch、meter、lab、etch、aoi
     * @returns {Boolean} 是否可编辑
     */
    canEdit(section) {
      if (this.mode === "view") return false;
      const node = this.form.currNode || (this.mode === "launch" ? "工艺部申请" : "");
      if (this.mode === "launch") return section === "launch" && node === "工艺部申请";
      const map = { 电镀IPQC: "meter", 化验室: "lab", 蚀刻IPQC: "etch", 中测AOI: "aoi" };
      return map[node] === section;
    },
    /**
     * 复选保持单选，再点一次取消。
     * @param {String} field 字段
     * @param {String} value 选项
     */
    pick(field, value) {
      if (!this.canEdit("launch")) return;
      this.form[field] = this.form[field] === value ? "" : value;
    },
    /**
     * 用明细回填。空对象表示新申请。
     * @param {Object} detail 明细
     */
    setData(detail) {
      const data = detail || {};
      const form = createEmpty();
      form.cid = data.CID || 0;
      form.currNode = data.CCURR_NODE || (this.mode === "launch" ? "工艺部申请" : "");
      form.line = text(data.CLINE);
      if (data.CFA_DATE) {
        const date = this.splitDate(data.CFA_DATE);
        form.year = date.year;
        form.month = date.month;
        form.day = date.day;
      } else if (data.CID) {
        form.year = "";
        form.month = "";
        form.day = "";
      }
      form.itemNo = text(data.CITEM_NO);
      form.itemVersion = text(data.CITEM_VERSION);
      form.customer = text(data.CCUSTOMER_NAME);
      form.surface = text(data.CSURFACE);
      form.abType = text(data.CAB_TYPE);
      form.boardLen = text(data.CBOARD_LEN);
      form.boardWid = text(data.CBOARD_WID);
      form.minLineW = text(data.CMIN_LINE_W);
      form.minLineS = text(data.CMIN_LINE_S);
      form.boardThick = text(data.CBOARD_THICK);
      form.minHole = text(data.CMIN_HOLE);
      form.aspectL = text(data.CASPECT_L);
      form.aspectR = text(data.CASPECT_R);
      form.baseCu1 = text(data.CBASE_CU1);
      form.baseCu2 = text(data.CBASE_CU2);
      form.tlPct = text(data.CTL_PCT);
      form.blPct = text(data.CBL_PCT);
      form.tlFt = text(data.CTL_FT);
      form.blFt = text(data.CBL_FT);
      form.thick = padText(data.Thick, 6);
      form.asf = padText(data.Asf, 6);
      form.minutes = padText(data.Minutes, 6);
      form.clamp = text(data.CCLAMP);
      form.qty = text(data.CQTY);
      form.edgeBar = text(data.CEDGE_BAR);
      form.tankNo = text(data.CTANK_NO);
      form.cuPoints = this.readPoints(data.CuPoints);
      form.slice = this.readSlice(data.Slice);
      form.cuJudge = text(data.CCU_JUDGE);
      form.cuUser = text(data.CCU_USER);
      form.cuJudgeLast = text(data.CCU_JUDGE_DIMM);
      form.cuUserLast = text(data.CCU_USER_DIMM);
      form.holes = this.readHoles(data.Holes);
      form.appearActual = text(data.CAPPEAR_ACTUAL);
      form.reqLine = text(data.CREQ_LINE);
      form.actLine = text(data.CACT_LINE);
      form.etchResult = text(data.CETCH_RESULT);
      form.etchUserLeft = text(data.CETCH_USER_LEFT);
      form.etchUserRight = text(data.CETCH_USER_RIGHT);
      form.remark = text(data.CREMARK);
      form.maker = text(data.CMAKER);
      form.auditor = text(data.CAUDITOR);
      form.qa = text(data.CQA);
      this.form = form;
      if (form.itemNo) {
        const current = { CITEM_NO: form.itemNo, CITEM_VERSION: form.itemVersion };
        this.items = [current];
        this.itemKey = this.itemValue(current);
      } else {
        this.items = [];
        this.itemKey = null;
      }
    },
    /**
     * 交给保存、办理接口的表单。
     * @returns {Object} 保存内容
     */
    getData() {
      const form = this.form;
      return {
        CID: form.cid || 0,
        CLINE: form.line,
        CFA_DATE: this.composeDate(),
        CITEM_NO: form.itemNo,
        CITEM_VERSION: form.itemVersion,
        CCUSTOMER_NAME: form.customer,
        CSURFACE: form.surface,
        CAB_TYPE: form.abType,
        CBOARD_LEN: form.boardLen,
        CBOARD_WID: form.boardWid,
        CMIN_LINE_W: form.minLineW,
        CMIN_LINE_S: form.minLineS,
        CBOARD_THICK: form.boardThick,
        CMIN_HOLE: form.minHole,
        CASPECT_L: form.aspectL,
        CASPECT_R: form.aspectR,
        CBASE_CU1: form.baseCu1,
        CBASE_CU2: form.baseCu2,
        CTL_PCT: form.tlPct,
        CBL_PCT: form.blPct,
        CTL_FT: form.tlFt,
        CBL_FT: form.blFt,
        Thick: form.thick.slice(),
        Asf: form.asf.slice(),
        Minutes: form.minutes.slice(),
        CCLAMP: form.clamp,
        CQTY: form.qty,
        CEDGE_BAR: form.edgeBar,
        CTANK_NO: form.tankNo,
        CMAKER: form.maker,
        CuPoints: form.cuPoints.map((row) => row.slice()),
        Slice: form.slice.map((row) => ({
          WallCu: row.wallCu,
          SurfCu: row.surfCu,
          WallSn: row.wallSn,
          SurfSn: row.surfSn,
        })),
        CCU_JUDGE: form.cuJudge,
        CCU_USER: form.cuUser,
        CCU_JUDGE_DIMM: form.cuJudgeLast,
        CCU_USER_DIMM: form.cuUserLast,
        Holes: form.holes.map((row) => ({
          Require: row.require,
          Actual: row.actual,
          Result: row.result,
        })),
        CAPPEAR_ACTUAL: form.appearActual,
        CREQ_LINE: form.reqLine,
        CACT_LINE: form.actLine,
        CETCH_RESULT: form.etchResult,
        CETCH_USER_LEFT: form.etchUserLeft,
        CETCH_USER_RIGHT: form.etchUserRight,
        CREMARK: form.remark,
      };
    },
    /**
     * 展开下拉时先拉一页料号。
     * @param {Boolean} open 是否打开
     */
    onItemVisible(open) {
      if (open) {
        this.searchItem("");
      }
      else {
        this.$nextTick(() => {
          this.$refs.itemNoRef.blur();
        });
      }
    },
    /**
     * 按产品型号搜索料号和版本。
     * @param {String} query 关键字
     */
    searchItem(query) {
      GetItems({ condition: query || "", pageIndex: 1, pageSize: 20 }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          const rows = res.data.Datas || [];
          const current = this.items.find((row) => this.itemValue(row) === this.itemKey);
          if (current && !rows.some((row) => this.itemValue(row) === this.itemKey)) rows.unshift(current);
          this.items = rows;
        }
      });
    },
    /**
     * 下拉显示料号/版本。没有版本时只显示料号。
     * @param {Object} item 料号
     * @returns {String} 显示文字
     */
    itemLabel(item) {
      const no = item.CITEM_NO || item.itemNo || "";
      const version = item.CITEM_VERSION || item.itemVersion || "";
      return version ? `${no}/${version}` : no;
    },
    /**
     * 型号和版本组成下拉值，避免同名不同版本串到一起。
     * @param {Object} item 料号
     * @returns {String} 下拉值
     */
    itemValue(item) {
      return `${item.CITEM_NO}@@${item.CITEM_VERSION || ""}`;
    },
    /**
     * 选中型号后按版本取 MI，写回基本资料。
     * @param {String} key 型号和版本
     */
    selectItem(key) {
      const item = this.items.find((row) => this.itemValue(row) === key);
      if (!item) return;
      this.form.itemNo = item.CITEM_NO;
      this.form.itemVersion = item.CITEM_VERSION || "";
      this.clearMi();
      GetMi({ itemNo: item.CITEM_NO, version: item.CITEM_VERSION || "" }).then((res) => {
        if (res.code == 200 && res.data.Success && res.data.Datas) {
          this.applyMi(res.data.Datas, item);
          this.$message.success("已从MI带出资料");
        } else {
          this.applyCustomer(null, item);
          this.$message.warning((res.data && res.data.Content) || "ERP中未找到该料号版本的MI");
        }
      });
    },
    /**
     * 换型号时清掉上一次 MI 带出的基本资料。
     */
    clearMi() {
      ["surface", "boardLen", "boardWid", "minLineW", "minLineS", "boardThick", "minHole", "aspectL", "aspectR", "baseCu1", "baseCu2", "tlPct", "blPct", "tlFt", "blFt", "customer"].forEach((key) => {
        this.form[key] = "";
      });
      this.form.thick = blankSix();
      this.customers = [];
    },
    /**
     * 把 MI 里有值的基本资料写入表单。客户名称先带出，输入框仍可改。
     * @param {Object} data MI 资料
     * @param {Object} item 选中的料号
     */
    applyMi(data, item) {
      const map = {
        CSURFACE: "surface",
        CBOARD_LEN: "boardLen",
        CBOARD_WID: "boardWid",
        CMIN_LINE_W: "minLineW",
        CMIN_LINE_S: "minLineS",
        CBOARD_THICK: "boardThick",
        CMIN_HOLE: "minHole",
        CBASE_CU1: "baseCu1",
        CBASE_CU2: "baseCu2",
        CTL_PCT: "tlPct",
        CBL_PCT: "blPct",
        CTL_FT: "tlFt",
        CBL_FT: "blFt",
      };
      Object.keys(map).forEach((key) => {
        if (data[key]) this.form[map[key]] = data[key];
      });
      (data.Thick || []).forEach((value, index) => {
        if (value && index < this.form.thick.length) this.$set(this.form.thick, index, value);
      });
      this.fillAspect();
      if (data.Customers && data.Customers.length) this.applyCustomer(data.Customers);
      else this.applyCustomer(null, item);
    },
    /**
     * 客户名称默认取 MI 的第一个客户名称。MI 没有时用料号上的客户名称。
     * @param {Array} list MI 客户
     * @param {Object} item 料号
     */
    applyCustomer(list, item) {
      const customers = (list || []).filter((row) => row && row.CCUSTOMER_NAME);
      if (customers.length) {
        this.form.customer = customers[0].CCUSTOMER_NAME;
        return;
      }
      if (item && item.CUSTOMER_NAME) this.form.customer = item.CUSTOMER_NAME;
    },
    /**
     * 板厚和孔径都是数字、厚径比还空着时，按四舍五入写成 n:1。
     */
    fillAspect() {
      if (this.form.aspectL || this.form.aspectR) return;
      const thick = parseFloat(this.form.boardThick);
      const hole = parseFloat(this.form.minHole);
      if (!thick || !hole) return;
      this.form.aspectL = String(Math.round(thick * 100 / hole) / 100);
      this.form.aspectR = "1";
    },
    /**
     * 年月日合成日期。不完整时不提交。
     * @returns {String|null} yyyy-MM-dd
     */
    composeDate() {
      const year = (this.form.year || "").trim();
      const month = (this.form.month || "").trim();
      const day = (this.form.day || "").trim();
      if (!year || !month || !day) return null;
      const mm = month.padStart(2, "0");
      const dd = day.padStart(2, "0");
      return `${year}-${mm}-${dd}`;
    },
    /**
     * 拆开接口日期。
     * @param {String} value 日期
     * @returns {Object} 年月日
     */
    splitDate(value) {
      const textValue = text(value).substring(0, 10);
      const parts = textValue.split("-");
      if (parts.length < 3) return { year: "", month: "", day: "" };
      return {
        year: parts[0],
        month: String(parseInt(parts[1], 10) || ""),
        day: String(parseInt(parts[2], 10) || ""),
      };
    },
    /**
     * 孔铜测厚补齐 4×9。
     * @param {Array} points 测点
     * @returns {Array} 测点
     */
    readPoints(points) {
      const rows = blankPoints();
      (points || []).forEach((line, row) => {
        if (row >= rows.length || !Array.isArray(line)) return;
        line.forEach((value, col) => {
          if (col < rows[row].length) rows[row][col] = text(value);
        });
      });
      return rows;
    },
    /**
     * 切片数据补齐 4 行。
     * @param {Array} slice 切片
     * @returns {Array} 切片
     */
    readSlice(slice) {
      const rows = blankSlice();
      (slice || []).forEach((item, index) => {
        if (index >= rows.length || !item) return;
        rows[index] = {
          wallCu: text(item.WallCu),
          surfCu: text(item.SurfCu),
          wallSn: text(item.WallSn),
          surfSn: text(item.SurfSn),
        };
      });
      return rows;
    },
    /**
     * 孔径补齐 6 行。
     * @param {Array} holes 孔径
     * @returns {Array} 孔径
     */
    readHoles(holes) {
      const rows = blankHoles();
      (holes || []).forEach((item, index) => {
        if (index >= rows.length || !item) return;
        rows[index] = {
          require: text(item.Require),
          actual: text(item.Actual),
          result: text(item.Result),
        };
      });
      return rows;
    }
  }
};
</script>

<style scoped>
.fa-page {
  height: 100%;
  margin: 0;
  padding: 12px;
  /*background: #ececec;*/
  box-sizing: border-box;
  overflow: auto;
}
.fa-page::-webkit-scrollbar {
  width: 8px !important;
  height: 8px !important;
}
.fa-page::-webkit-scrollbar-thumb {
  border-radius: 4px;
  background-color: rgba(144, 147, 153, .6);
}
.fa-page::-webkit-scrollbar-thumb:hover {
  background-color: rgba(144, 147, 153, .9);
}
.fa-sheet {
  display: flex;
  width: 210mm;
  line-height: initial;
  margin: 0 auto;
  padding: 15px 8px;
  background: #fff;
  border: 1px solid #bbb;
  color: #333;
  font-family: "Microsoft YaHei";
  font-size: 12px;
  box-sizing: border-box;
}
.fa-sheet * {
  margin: 0;
  padding: 0;
  outline: none;
  box-sizing: border-box;
}
.fa-main {
  flex: 1;
}
.fa-side, .fa-copy {
  width: 22px;
}
.fa-copy {
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  gap: 24px;
}
.copy-block {
  writing-mode: vertical-rl;
  letter-spacing: 2px;
}
.fa-head {
  height: auto;
  margin: 2px 0;
}
.fa-brand {
  display: flex;
  height: 28px;
}
.fa-brand img {
  display: block;
  width: auto;
}
.fa-brand img + img {
  width: 200px;
  margin-left: 2px;
}
.form-title {
  height: auto;
  text-align: center;
  font-size: 20px;
  letter-spacing: 2px;
}
.fa-table {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
}
.fa-table td {
  height: 27px;
  border: 1px solid #333;
  white-space: nowrap;
}
.fa-table td.line-row {
  height: auto;
  border-width: 0;
}
.fa-table td.nest {
  height: auto;
}
.info-table {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
  border-style: hidden;
}
.info-table td.model {
  width: calc(100% * 1.075 / 4.075);
}
.area-table {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
  border-style: hidden;
}
.area-table td.item {
  width: 150px;
}
.sub-table {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
  border-style: hidden;
}
.sub-table td.item {
  width: 98px;
}
.cu-table {
  width: 100%;
  border-collapse: collapse;
  table-layout: auto;
  border-style: hidden;
}
.cu-table td.seq {
  width: 44px;
}
.cu-table td.slice {
  width: 56px;
}
.cu-table td.judge {
  width: 44px;
}
.cu-table td.checker {
  width: 56px;
}
.cu-table td.slash {
  position: relative;
  pointer-events: none;
}
.cu-table td.slash svg {
  position: absolute;
  left: 0;
  top: 0;
  width: 100%;
  height: 100%;
}
.cu-table td textarea {
  display: block;
  width: 100%;
  height: 100%;
  line-height: 16px;
  padding: 0 2px;
  border: none;
  resize: none;
  background: transparent;
  text-align: center;
  align-content: center;
  font-family: inherit;
  font-size: 12px;
  color: #000;
  overflow: hidden;
}
.fa-table input {
  width: 100%;
  height: 100%;
  padding: 0 2px;
  border: none;
  background: transparent;
  text-align: center;
  font-family: inherit;
  font-size: 12px;
  color: #000;
}
.fa-table input.cu-point {
  color: #0000ff;
}
.fa-table input:not(:disabled):hover,
.fa-table textarea:not(:disabled):hover {
  background: rgba(180, 216, 228, .5);
}
.fa-table input:not(:disabled):focus,
.fa-table textarea:not(:disabled):focus {
  background: rgba(248, 242, 220, .5);
}
.fa-table input[type="checkbox"] {
  appearance: none;
  position: relative;
  width: 12px;
  height: 12px;
  margin: 0 2px 0 0;
  background: #fff;
  border: 1px solid #424754;
  border-radius: 2px;
}
.fa-table input[type="checkbox"]:focus {
  background: #fff;
}
.fa-table input[type="checkbox"]:hover {
  background: rgba(180, 216, 228, .5);
}
.fa-table input[type="checkbox"]:checked {
  background: #fff;
}
.fa-table input[type="checkbox"]:checked::after {
  content: "";
  position: absolute;
  left: 4px;
  top: -5px;
  width: 6px;
  height: 14px;
  border: 2px solid #424754;
  border-left: 0;
  border-top: 0;
  transform: rotate(45deg);
  box-sizing: border-box;
}
.fa-table input[type="checkbox"]:disabled {
  background: #fff;
}
.sec {
  font-size: 14px;
  font-weight: 500;
  text-align: left;
}
.ctr {
  text-align: center;
}
.mix {
  text-align: left;
}
.fa-table td.sec,
.fa-table td.mix,
.fa-table td.lab {
  padding-left: 2px;
}
.fa-table td.sec {
  color: #222;
}
.pair-fit {
  display: flex;
  align-items: center;
  height: 100%;
  border-width: 3.5px 0;
  border-style: solid;
  border-color: transparent;
}
.pair-fit input {
  width: 56px;
  border-bottom: 1px solid #333;
}
.pair-fit input.short {
  width: 42px;
}
.pair-fill {
  display: flex;
  align-items: center;
  height: 100%;
}
.pair-fill input {
  flex: 1;
  text-align: left;
}
.fa-table .el-select {
  flex: 1;
  min-width: 0;
  height: 100%;
}
.fa-table ::v-deep .el-input {
  height: 100%;
}
.fa-table ::v-deep .el-input__inner {
  height: 100%;
  padding: 0 2px;
  background: transparent;
  border: none;
  font-size: 12px;
  font-family: inherit;
  color: #000;
}
.cu-table ::v-deep .el-input__inner {
  text-align: center;
}
.fa-table ::v-deep .el-input__inner::placeholder {
  color: #999;
}
.fa-table ::v-deep .el-input.is-disabled .el-input__inner {
  background: transparent;
  color: #000;
  -webkit-text-fill-color: #000;
}
.fa-table ::v-deep .el-input__suffix {
  display: none;
}
.mix label {
  display: flex;
  align-items: center;
  margin-right: 12px;
}
.line-date {
  display: flex;
  justify-content: space-between;
  align-items: center;
  height: 20px;
}
.line-date > span {
  display: flex;
  align-items: center;
  height: 100%;
  margin-right: 12px;
}
.line-date label {
  display: flex;
  align-items: center;
  margin-right: 20px;
}
.line-date input.date {
  width: 30px;
}
.fa-table input.date.year {
  width: 40px;
}
.gap {
  margin-left: 8px;
}
.edge-pick {
  display: flex;
  align-items: center;
  margin-left: 20px;
  margin-right: 12px;
}
.edge-pick label {
  margin-right: 0;
}
.edge-pick input[type="checkbox"] {
  margin: 0;
}
.etch-table {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
  border-style: hidden;
}
.etch-table td.hole {
  width: calc(100% * 9 / 19);
}
.hole-table {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
  border-style: hidden;
}
.appear-box {
  display: flex;
  flex-direction: column;
  height: 100%;
}
.appear-line {
  display: flex;
  align-items: center;
  height: 26px;
  padding-left: 2px;
}
.appear-line input {
  flex: 1;
  text-align: left;
}
.appear-result-line {
  flex: 1;
  align-items: flex-start;
  height: auto;
}
.appear-result-line .appear-lab {
  display: flex;
  align-items: center;
  height: 26px;
}
.appear-result {
  flex: 1;
  align-self: stretch;
  border: none;
  resize: none;
  background: transparent;
  color: #000;
  font-family: inherit;
  font-size: 12px;
  line-height: 16px;
  padding: 5px 2px;
}
.doc-no {
  padding-right: 12px;
  padding-top: 4px;
  font-family: Arial;
  font-size: 10px;
  text-align: right;
}
</style>