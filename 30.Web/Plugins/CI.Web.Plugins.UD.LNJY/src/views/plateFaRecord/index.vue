<template>
  <div class="fa-page">
    <div class="fa-sheet">
      <aside class="fa-side"></aside>
      <div class="fa-main">
        <div class="fa-head">
          <div class="fa-brand">
            <img src="./logo.png" alt="" />
            <img src="./图片.png" alt="" />
          </div>
          <div class="form-title">电镀<span style="margin: 0 4px;">FA</span>记录表</div>
        </div>

        <table class="fa-table">
          <tr>
            <td class="line-row" colspan="24">
              <div class="line-date">
                <span>
                  线别：
                  <label><input type="checkbox" :checked="form.line === 'A'" @change="pick('line', 'A')" />A线</label>
                  <label><input type="checkbox" :checked="form.line === 'B'" @change="pick('line', 'B')" />B线</label>
                  <label><input type="checkbox" :checked="form.line === 'C'" @change="pick('line', 'C')" />C线</label>
                </span>
                <span class="date-box">
                  日期：
                  <input class="date year" v-model="form.year" />年
                  <input class="date" v-model="form.month" />月
                  <input class="date" v-model="form.day" />日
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
                      <input v-model="form.itemNo" />
                    </div>
                  </td>
                  <td class="mix">
                    <div class="pair-fill">
                      <span>客户名称：</span>
                      <input v-model="form.customer" />
                    </div>
                  </td>
                  <td class="mix">
                    <div class="pair-fill">
                      <span>表面处理：</span>
                      <input v-model="form.surface" />
                    </div>
                  </td>
                  <td class="mix">
                    <div class="pair-fit">
                      <span>A/B料：</span>
                      <label><input type="checkbox" :checked="form.abType === 'A'" @change="pick('abType', 'A')" />A料</label>
                      <label><input type="checkbox" :checked="form.abType === 'B'" @change="pick('abType', 'B')" />B料</label>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td class="mix" colspan="2">
                    <div class="pair-fit">
                      <span>生产板尺寸：</span>
                      <input v-model="form.boardLen" />
                      <span>mm</span>
                      <span style="margin: 0 2px; font-size: 14px;">×</span>
                      <input v-model="form.boardWid" />
                      <span>mm</span>
                    </div>
                  </td>
                  <td class="mix" colspan="2">
                    <div class="pair-fit">
                      <span>最小菲林线宽/线距：</span>
                      <input v-model="form.minLineW" />
                      <span>/</span>
                      <input v-model="form.minLineS" />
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
                <input v-model="form.boardThick" />
                <span>mm；</span>
                <span>最小钻孔孔径：</span>
                <input v-model="form.minHole" />
                <span>mm；</span>
                <span>厚径比：</span>
                <input class="short" v-model="form.aspectL" />
                <span style="margin: 0 2px;">:</span>
                <input class="short" v-model="form.aspectR" />
              </div>
            </td>
            <td class="mix" colspan="8">
              <div class="pair-fit">
                <span>底铜厚度</span>
                <input class="short" v-model="form.baseCu1" />
                <span>/</span>
                <input class="short" v-model="form.baseCu2" />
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
                    <input v-model="form.tlPct" />
                  </td>
                  <td>
                    <input v-model="form.blPct" />
                  </td>
                </tr>
                <tr>
                  <td class="ctr">电镀面积（ft²）</td>
                  <td>
                    <input v-model="form.tlFt" />
                  </td>
                  <td>
                    <input v-model="form.blFt" />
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
                    <input v-model="form.thick[i - 1]" />
                  </td>
                </tr>
                <tr v-for="row in currentRows" :key="row.key">
                  <td class="lab">{{ row.label }}</td>
                  <td v-if="row.mergeBoard" colspan="2">
                    <input v-model="form[row.key][0]" />
                  </td>
                  <template v-else>
                    <td>
                      <input v-model="form[row.key][0]" />
                    </td>
                    <td>
                      <input v-model="form[row.key][1]" />
                    </td>
                  </template>
                  <td v-for="i in 4" :key="row.key + i">
                    <input v-model="form[row.key][i + 1]" />
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td class="mix" colspan="24">
              <div class="pair-fit">
                <span>夹板方式：</span>
                <label>
                  <div style="border: 4px solid red;">
                    <input type="checkbox" :checked="form.clamp === 'H'" @change="pick('clamp', 'H')" />
                  </div>
                  横夹
                </label>
                <label><input type="checkbox" :checked="form.clamp === 'V'" @change="pick('clamp', 'V')" />竖夹</label>
                <span class="gap">数量：</span>
                <input class="short" v-model="form.qty" />
                <span>块/飞靶</span>
                <span class="edge-pick">
                  <label><input type="checkbox" :checked="form.edgeBar === 'Y'" @change="pick('edgeBar', 'Y')" />是</label>
                  <label><input type="checkbox" :checked="form.edgeBar === 'N'" @change="pick('edgeBar', 'N')" />否</label>夹边条
                </span>
                <span class="gap">FA板生产缸号：</span>
                <input class="short" v-model="form.tankNo" />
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
                    <input class="cu-point" v-model="form.cuPoints[ri][ci - 1]" />
                  </td>
                  <td>
                    <input v-model="form.slice[ri].wallCu" />
                  </td>
                  <td v-if="ri === positions.length - 1" class="slash">
                    <svg viewBox="0 0 1 1" preserveAspectRatio="none"><line x1="0" y1="0" x2="1" y2="1" stroke="#333" stroke-width="0.8" vector-effect="non-scaling-stroke" /></svg>
                  </td>
                  <td v-else>
                    <input v-model="form.slice[ri].surfCu" />
                  </td>
                  <td>
                    <input v-model="form.slice[ri].wallSn" />
                  </td>
                  <td v-if="ri === positions.length - 1" class="slash">
                    <svg viewBox="0 0 1 1" preserveAspectRatio="none"><line x1="0" y1="0" x2="1" y2="1" stroke="#333" stroke-width="0.8" vector-effect="non-scaling-stroke" /></svg>
                  </td>
                  <td v-else>
                    <input v-model="form.slice[ri].surfSn" />
                  </td>
                  <td v-if="ri === 0" rowspan="3">
                    <textarea v-model="form.cuJudge"></textarea>
                  </td>
                  <td v-else-if="ri === positions.length - 1">
                    <input v-model="form.cuJudgeLast" />
                  </td>
                  <td v-if="ri === 0" rowspan="3">
                    <textarea v-model="form.cuUser"></textarea>
                  </td>
                  <td v-else-if="ri === positions.length - 1">
                    <input v-model="form.cuUserLast" />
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
                          <input v-model="hole.require" />
                        </td>
                        <td>
                          <input v-model="hole.actual" />
                        </td>
                        <td>
                          <input v-model="hole.result" />
                        </td>
                      </tr>
                    </table>
                  </td>
                  <td>
                    <div class="appear-box">
                      <div class="appear-line">外观基本要求：无夹膜、镀层不良、锡薄、渗镀、针孔等</div>
                      <div class="appear-line">
                        <span class="appear-lab">实际外观状况：</span>
                        <input v-model="form.appearActual" />
                      </div>
                      <div class="appear-line">
                        <span class="appear-lab">要求线宽/线距：</span>
                        <input v-model="form.reqLine" />
                      </div>
                      <div class="appear-line">
                        <span class="appear-lab">实际线宽/线距：</span>
                        <input v-model="form.actLine" />
                      </div>
                      <div class="appear-line appear-result-line">
                        <span class="appear-lab">检测结果判定：</span>
                        <textarea class="appear-result" v-model="form.etchResult"></textarea>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr>
                  <td class="mix">
                    <div class="pair-fill">
                      <span>检测人：</span>
                      <input v-model="form.etchUserLeft" />
                    </div>
                  </td>
                  <td class="mix">
                    <div class="pair-fill">
                      <span>检测人：</span>
                      <input v-model="form.etchUserRight" />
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
                <input v-model="form.remark" />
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
              <input v-model="form.maker" />
            </td>
            <td colspan="8">
              <input v-model="form.auditor" />
            </td>
            <td colspan="8">
              <input v-model="form.qa" />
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
    <button @click="print">打印</button>
  </div>
</template>

<script>
function blankPoints() {
  return Array.from({ length: 4 }, function () {
    return Array.from({ length: 9 }, function () {
      return ''
    })
  })
}
function blankSlice() {
  return Array.from({ length: 4 }, function () {
    return { wallCu: '', surfCu: '', wallSn: '', surfSn: '' }
  })
}
function blankHoles() {
  return Array.from({ length: 6 }, function () {
    return { require: '', actual: '', result: '' }
  })
}
function blankSix() {
  return ['', '', '', '', '', '']
}

export default {
  name: 'plateFaRecord',
  data() {
    return {
      showEdit: true,
      pointCount: 9,
      positions: ['①左', '②中', '③右', 'DIMM'],
      thickLabs: ['孔壁铜厚', '表面铜厚', '孔壁锡厚', '表面锡厚'],
      currentRows: [
        { key: 'asf', label: '电流密度（ASF）', mergeBoard: true },
        { key: 'minutes', label: '电镀时间（min）', mergeBoard: true },
      ],
      form: {
        line: '',
        year: '',
        month: '',
        day: '',
        itemNo: '',
        customer: '',
        surface: '',
        abType: '',
        boardLen: '',
        boardWid: '',
        minLineW: '',
        minLineS: '',
        boardThick: '',
        minHole: '',
        aspectL: '',
        aspectR: '',
        baseCu1: '',
        baseCu2: '',
        tlPct: '',
        blPct: '',
        tlFt: '',
        blFt: '',
        thick: blankSix(),
        asf: blankSix(),
        minutes: blankSix(),
        clamp: '',
        qty: '',
        edgeBar: '',
        tankNo: '',
        cuPoints: blankPoints(),
        slice: blankSlice(),
        cuJudge: '',
        cuUser: '',
        cuJudgeLast: '',
        cuUserLast: '',
        holes: blankHoles(),
        appearActual: '',
        reqLine: '',
        actLine: '',
        etchResult: '',
        etchUserLeft: '',
        etchUserRight: '',
        remark: '',
        maker: '',
        auditor: '',
        qa: ''
      },
    }
  },
  methods: {
    pick(field, value) {
      this.form[field] = this.form[field] === value ? '' : value
    },
    print() {
      window.print()
    }
  }
}
</script>

<style scoped>
* {
  margin: 0;
  padding: 0;
  outline: none;
  box-sizing: border-box;
}
.fa-page {
  height: 100%;
  line-height: 1;
  padding: 12px;
  background: #ececec;
  overflow: auto;
}
.fa-sheet {
  display: flex;
  width: 210mm;
  margin: 0 auto;
  padding: 15px 8px;
  background: #fff;
  border: 1px solid #bbb;
  color: #333;
  font-family: "Microsoft YaHei";
  font-size: 12px;
}
.fa-main {
  flex: 1;
}
.fa-side,
.fa-copy {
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
  border: 0.5px solid #333;
  white-space: nowrap;
}
.fa-table td.line-row {
  height: 20px;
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
  padding: 0 2px;
  border: none;
  resize: none;
  background: transparent;
  text-align: center;
  align-content: center;
  font-family: inherit;
  font-size: 12px;
  line-height: 16px;
  color: #000;
  overflow: hidden;
}
.fa-table input {
  width: 100%;
  height: 100%;
  border: none;
  background: transparent;
  text-align: center;
  font-family: inherit;
  font-size: 12px;
  color: #000;
  padding: 0 2px;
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
  position: relative;
  width: 12px;
  height: 12px;
  margin: 0 2px 0 0;
  appearance: none;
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
  margin-right: 12px;
  margin-top: 5px;
  font-family: Arial;
  font-size: 10px;
  text-align: right;
}


::v-deep .vxe-modal--wrapper .vxe-modal--content {
  padding: 0;
}

@media print {
  .fa-page {
    visibility: hidden;
  }
  .fa-sheet {
    position: absolute;
    left: 0;
    top: 0;
    width: 210mm;
    border: none;
    visibility: visible;
  }
  .fa-table td {
    border: .5pt solid red;
  }
}
</style>