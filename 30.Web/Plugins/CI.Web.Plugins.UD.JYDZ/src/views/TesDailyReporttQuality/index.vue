<template>
  <!-- 品质日查询 -->
  <div class="TesDailyReporttQuality">
    <vxe-toolbar>
      <template #tools>
        <div style="text-align: right">
          <vxe-form
            :data="formData"
            title-align="right"
            title-colon
            custom-layout
          >
            <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
              <template #default="{ data }">
                <el-date-picker
                  style="width: 300px"
                  size="mini"
                  v-model="dataValue"
                  :clearable="false"
                  type="datetimerange"
                  start-placeholder="开始日期"
                  range-separator="至"
                  end-placeholder="结束日期"
                  value-format="yyyy-MM-dd HH:mm:ss"
                >
                </el-date-picker>
              </template>
            </vxe-form-item>
            <vxe-form-item title="关键字" :item-render="{}">
              <template #default="{ data }">
                <vxe-input
                  v-model="condition"
                  size="mini"
                  placeholder="请输入关键字"
                  clearable
                ></vxe-input>
              </template>
            </vxe-form-item>
            <vxe-form-item :item-render="{}" style="padding-right: 0">
              <template #default="{ data }">
                <vxe-button status="primary" size="mini" @click="onSubmit"
                  >查询</vxe-button
                >
                <vxe-button size="mini" @click="exportToExcel"
                  >导出到 Excel</vxe-button
                >
              </template>
            </vxe-form-item>
          </vxe-form>
        </div>
      </template>
    </vxe-toolbar>
    <el-tabs @tab-click="tabClick" v-model="tabsName" type="border-card">
      <el-tab-pane label="成品板合格率明细" name="成品板合格率明细">
        <!-- <div style="text-align: right;margin-bottom: 10px">
          <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="Add">新增</vxe-button>
          <vxe-button status="danger" icon="el-icon-delete" size="mini" @click="deletes">删除</vxe-button>
        </div> -->
        <vxe-table
          ref="xTable"
          border
          align="center"
          :export-config="exportConfig"
          show-overflow
          keep-source
          :loading="loading"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          height="550"
          :footer-span-method="footerRowspanMethod"
          :footer-method="footerMethod"
          show-footer
          :data="tableData"
        >
          <vxe-colgroup title="成品板合格率明细">
            <!-- <vxe-column type="checkbox" width="80"></vxe-column> -->
            <vxe-column type="seq" title="序号" width="80"></vxe-column>
            <vxe-column
              field="CDATETIME_CREATED"
              title="日期"
              width="150"
            ></vxe-column>

            <vxe-column
              field="ProductionBoardType"
              title="成品板类型"
              width="120"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.ProductionBoardType }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-select v-model="row.ProductionBoardType" transfer>
                  <vxe-option
                    v-for="item in typeList"
                    :key="item.value"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-column>
            <vxe-column
              field="Product"
              min-width="160"
              title="产品型号"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span :class="getProductClass(row)">{{ row.Product }}</span>
              </template>
              <template #edit="{ row }">
                <el-select
                  :popper-append-to-body="false"
                  v-model="row.Product"
                  filterable
                  remote
                  :filter-method="getProductData"
                >
                  <el-option
                    v-for="item in classOptions"
                    :key="item.CITEM_NO"
                    :value="item.CITEM_NO"
                    :label="item.CITEM_NO"
                  ></el-option>
                </el-select>
              </template>
            </vxe-column>
            <vxe-column
              field="TestCount"
              min-width="150"
              title="测试总数"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.TestCount }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.TestCount"
                  type="number"
                  min="0"
                  clearable
                  transfer
                ></vxe-input>
              </template>
            </vxe-column>
            <vxe-column
              field="PassCount"
              width="120"
              title="PASS"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.PassCount }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.PassCount"
                  type="number"
                  min="0"
                  clearable
                  transfer
                ></vxe-input>
              </template>
            </vxe-column>
            <vxe-column
              field="CutCount"
              min-width="150"
              title="开路"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.CutCount }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CutCount"
                  type="number"
                  min="0"
                  clearable
                  transfer
                ></vxe-input>
              </template>
            </vxe-column>
            <vxe-column
              field="ShortCount"
              min-width="120"
              title="短路"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.ShortCount }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.ShortCount"
                  type="number"
                  min="0"
                  clearable
                  transfer
                ></vxe-input>
              </template>
            </vxe-column>
            <vxe-column
              field="CutShortCount"
              min-width="120"
              min="0"
              clearable
              title="开短路"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.CutShortCount }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CutShortCount"
                  type="number"
                  transfer
                ></vxe-input>
              </template>
            </vxe-column>
          </vxe-colgroup>
          <vxe-colgroup title="合格率目标">
            <vxe-column
              field="CID7"
              min-width="150"
              title="一次合格率（%）"
            ></vxe-column>
            <vxe-column field="CID8" min-width="150" title="目标"></vxe-column>
          </vxe-colgroup>
          <vxe-column field="BOARD_TYPE" title="板类型" width="100"></vxe-column
          ><vxe-column
            field="CUST_CODE"
            title="客户代码"
            width="90"
          ></vxe-column>
        </vxe-table>
        <vxe-pager
          style="margin-top: 20px"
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
      </el-tab-pane>
      <el-tab-pane label="修理合格率" name="修理合格率">
        <!-- <div style="text-align: right;margin-bottom: 10px">
          <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="Add">新增</vxe-button>
          <vxe-button status="danger" size="mini" icon="el-icon-plus" @click="deletes">删除</vxe-button>
        </div> -->
        <vxe-table
          :export-config="exportConfig"
          ref="xTable1"
          border
          align="center"
          height="550"
          show-overflow
          keep-source
          :loading="loading1"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          :data="tableData1"
        >
          <vxe-colgroup title="修理合格率">
            <!-- <vxe-column type="checkbox" width="80"></vxe-column> -->
            <vxe-column type="seq" title="序号" width="80"></vxe-column>
            <vxe-column
              field="CDATETIME_CREATED"
              title="日期"
              width="150"
            ></vxe-column>
            <vxe-column
              field="ProductionBoardType"
              title="成品板类型"
              width="120"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.ProductionBoardType }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-select v-model="row.ProductionBoardType" transfer>
                  <vxe-option
                    v-for="item in typeList"
                    :key="item.value"
                    :value="item.value"
                    :label="item.label"
                  ></vxe-option>
                </vxe-select>
              </template>
            </vxe-column>
            <vxe-column
              field="REPAIRNO"
              min-width="100"
              title="修理型号"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span :class="getProductClass(row)">{{ row.REPAIRNO }}</span>
              </template>
              <template #edit="{ row }">
                <el-select
                  v-model="row.REPAIRNO"
                  filterable
                  remote
                  :popper-append-to-body="false"
                  :remote-method="getProductData"
                >
                  <el-option
                    v-for="item in classOptions"
                    :key="item.CITEM_NO"
                    :value="item.CITEM_NO"
                    :label="item.CITEM_NO"
                  ></el-option>
                </el-select>
              </template>
            </vxe-column>
            <vxe-colgroup title="可修理">
              <vxe-column
                field="WAIKAI"
                min-width="100"
                title="外开"
                :edit-render="{}"
              >
                <template #default="{ row }">
                  <span>{{ row.WAIKAI }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.WAIKAI"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="WAIDUAN"
                min-width="100"
                title="外短"
                :edit-render="{}"
              >
                <template #default="{ row }">
                  <span>{{ row.WAIDUAN }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.WAIDUAN"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="JIAKAI"
                min-width="100"
                title="假开"
                :edit-render="{}"
              >
                <template #default="{ row }">
                  <span>{{ row.JIAKAI }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.JIAKAI"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="WEIDUAN"
                min-width="100"
                title="微短"
                :edit-render="{}"
              >
                <template #default="{ row }">
                  <span>{{ row.WEIDUAN }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.WEIDUAN"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="LYPAD"
                min-width="120"
                :edit-render="{}"
                title="绿油上PAD"
              >
                <template #default="{ row }">
                  <span>{{ row.LYPAD }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.LYPAD"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="ZFSPAD"
                min-width="120"
                :edit-render="{}"
                title="字符上PAD"
              >
                <template #default="{ row }">
                  <span>{{ row.ZFSPAD }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.ZFSPAD"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="CAHUA"
                min-width="100"
                :edit-render="{}"
                title="擦花"
              >
                <template #default="{ row }">
                  <span>{{ row.CAHUA }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.CAHUA"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
            </vxe-colgroup>
            <vxe-colgroup title="不可修理">
              <vxe-column
                field="JIAMO"
                min-width="100"
                :edit-render="{}"
                title="夹膜"
              >
                <template #default="{ row }">
                  <span>{{ row.JIAMO }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.JIAMO"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="PIANKONG"
                min-width="100"
                :edit-render="{}"
                title="偏孔"
              >
                <template #default="{ row }">
                  <span>{{ row.PIANKONG }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.PIANKONG"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="SHENDU"
                min-width="100"
                :edit-render="{}"
                title="渗镀"
              >
                <template #default="{ row }">
                  <span>{{ row.SHENDU }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.SHENDU"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="NEIKAI"
                min-width="100"
                :edit-render="{}"
                title="内开"
              >
                <template #default="{ row }">
                  <span>{{ row.NEIKAI }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.NEIKAI"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="NEIDUAN"
                min-width="100"
                :edit-render="{}"
                title="内短"
              >
                <template #default="{ row }">
                  <span>{{ row.NEIDUAN }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.NEIDUAN"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="H01"
                min-width="100"
                :edit-render="{}"
                title="H01"
              >
                <template #default="{ row }">
                  <span>{{ row.H01 }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.H01"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="SHIKBUJIN"
                min-width="100"
                :edit-render="{}"
                title="蚀刻不净"
              >
                <template #default="{ row }">
                  <span>{{ row.SHIKBUJIN }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.SHIKBUJIN"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
              <vxe-column
                field="OTHER"
                min-width="100"
                :edit-render="{}"
                title="其它"
              >
                <template #default="{ row }">
                  <span>{{ row.OTHER }}</span>
                </template>
                <template #edit="{ row }">
                  <vxe-input
                    v-model="row.OTHER"
                    type="number"
                    min="0"
                    clearable
                    transfer
                  ></vxe-input>
                </template>
              </vxe-column>
            </vxe-colgroup>
            <vxe-column field="REPAIECOUNT" min-width="100" title="送修总数">
              <template #default="{ row }">
                <span>{{ row.REPAIECOUNT }}</span>
              </template>
            </vxe-column>
            <vxe-column field="SCRAPCOUNT" min-width="100" title="报废数">
              <template #default="{ row }">
                <span>{{ row.SCRAPCOUNT }}</span>
              </template>
            </vxe-column>
            <vxe-column field="RTESTCOUNT" min-width="120" title="送返测试数">
              <template #default="{ row }">
                <span>{{ row.RTESTCOUNT }}</span>
              </template>
            </vxe-column>
            <vxe-column
              field="CID20"
              min-width="150"
              title="修理一次合格率"
            ></vxe-column>
          </vxe-colgroup>
        </vxe-table>
        <vxe-pager
          style="margin-top: 20px"
          align="right"
          size="small"
          @page-change="pageChange1"
          :current-page.sync="pageParams1.currentPage"
          :page-size.sync="pageParams1.pageSize"
          :total="Number(pageParams1.totalResult)"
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
      </el-tab-pane>
      <el-tab-pane label="异常统计" name="异常统计">
        <vxe-table
          :export-config="exportConfig"
          ref="xTable2"
          border
          align="center"
          show-overflow
          keep-source
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          height="550"
          :data="tableData2"
          :loading="loading2"
        >
          <vxe-colgroup title="异常统计">
            <!-- <vxe-column type="checkbox" width="80"></vxe-column> -->
            <vxe-column type="seq" title="序号" width="80"></vxe-column>
            <vxe-column field="CDATETIME_CREATED" title="日期" width="150">
            </vxe-column>
            <vxe-column
              field="REPAIRTYPE"
              width="150"
              title="修理型号"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.REPAIRTYPE }}</span>
              </template>
              <template #edit="{ row }">
                <el-select
                  v-model="row.REPAIRTYPE"
                  filterable
                  remote
                  :popper-append-to-body="false"
                  :remote-method="getProductData"
                >
                  <el-option
                    v-for="item in classOptions"
                    :key="item.CITEM_NO"
                    :value="item.CITEM_NO"
                    :label="item.CITEM_NO"
                  ></el-option>
                </el-select>
              </template>
            </vxe-column>
            <vxe-column field="QTY" width="120" title="数量" :edit-render="{}">
              <template #default="{ row }">
                <span>{{ row.QTY }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.QTY"
                  type="number"
                  min="0"
                  clearable
                  transfer
                ></vxe-input>
              </template>
            </vxe-column>
            <vxe-column
              field="ERROR_MSG"
              min-width="150"
              title="异常情况（每日重大品质异常统计）"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.ERROR_MSG }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.ERROR_MSG"
                  type="textarea"
                  clearable
                  transfer
                ></vxe-input>
              </template>
            </vxe-column>
            <vxe-column
              field="REMARK"
              width="180"
              title="备注"
              :edit-render="{}"
            >
              <template #default="{ row }">
                <span>{{ row.REMARK }}</span>
              </template>
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.REMARK"
                  type="textarea"
                  clearable
                  transfer
                ></vxe-input>
              </template>
            </vxe-column>
          </vxe-colgroup>
        </vxe-table>
        <vxe-pager
          style="margin-top: 20px"
          align="right"
          size="small"
          @page-change="pageChange2"
          :current-page.sync="pageParams2.currentPage"
          :page-size.sync="pageParams2.pageSize"
          :total="Number(pageParams2.totalResult)"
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
      </el-tab-pane>
    </el-tabs>
  </div>
</template>
<script>
import { GetAllPROData, GetAll_REPData, GetAll_ErrorData } from "./Api";
import moment from "moment";
import * as XLSX from "xlsx";
export default {
  name: "TesDailyReporttQuality",
  components: {},
  data() {
    return {
      condition: "",
      loading: false, //表格加载中
      loading1: false, //表格加载中
      loading2: false, //表格加载中
      typeList: [
        { label: "成品双层板", value: "成品双层板" },
        { label: "成品多层板", value: "成品多层板" },
      ],
      tableData: [], //表格数据
      tableData1: [], //表格数据
      tableData2: [], //表格数据
      dataValue: moment().format("YYYY-MM-DD"),
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      show: false,
      formData: {
        pnlCodeOrLotNo: "", //查询关键字
      },

      classOptions: [],
      machineOptions: [],

      total: [],
      rowObj: {},
      tabsName: "成品板合格率明细", //成品板合格率明细
      exportConfig: {
        filename: "filename",
        type: "xlsx ",
        isMerge: true,
        data: this.tableData1,
      },
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      pageParams2: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
    };
  },

  created() {
    this.$nextTick(() => {});
    this.dataValue = [
      moment().subtract(1, "days").format("YYYY-MM-DD HH:mm:ss"),
      moment().format("YYYY-MM-DD HH:mm:ss"),
    ];
    this.onSubmit();
  },
  mounted() {},
  computed: {},
  watch: {
    tableData: {
      handler(newVal, oldVal) {
        newVal.forEach((item) => {
          if (item.ProductionBoardType == "成品双层板") {
            item.CID8 = "96%";
          } else {
            item.CID8 = "96%";
          }
          if (!item.PassCount) {
            item.PassCount = 0;
          }
          if (!item.TestCount) {
            item.TestCount = 0;
          }
          if (item.TestCount != 0) {
            item.CID7 = parseFloat(
              ((item.PassCount / item.TestCount) * 100).toFixed(2)
            );
          } else {
            item.CID7 = 100;
          }
        });
        // 当a的值改变时，计算b的值
        // newVal.TestCount = newVal.CID1 * newVal.CID2;
      },
      deep: true,
    },
    tableData1: {
      handler(newVal, oldVal) {
        newVal.forEach((item) => {
          const scrapKeys = [
            "JIAMO",
            "PIANKONG",
            "SHENDU",
            "NEIKAI",
            "NEIDUAN",
            "H01",
            "SHIKBUJIN",
            "OTHER",
          ];
          const rtestKeys = [
            "WAIKAI",
            "WAIDUAN",
            "JIAKAI",
            "WEIDUAN",
            "LYPAD",
            "ZFSPAD",
            "CAHUA",
          ];

          item.SCRAPCOUNT = scrapKeys.reduce(
            (total, key) => total + (+item[key] || 0),
            0
          );
          item.RTESTCOUNT = rtestKeys.reduce(
            (total, key) => total + (+item[key] || 0),
            0
          );
          item.REPAIECOUNT = item.SCRAPCOUNT + item.RTESTCOUNT;
          if (item.REPAIECOUNT != 0) {
            item.CID20 = parseFloat(
              ((item.RTESTCOUNT / item.REPAIECOUNT) * 100).toFixed(2)
            );
          } else {
            item.CID20 = 100;
          }
        });
        // 当a的值改变时，计算b的值
        // newVal.CID7 = newVal.CID1 * newVal.CID2;
      },
      deep: true,
    },
  },
  methods: {
    getProductClass(row) {
      // 根据条件返回不同的样式类
      if (row.CUST_CODE === "394") {
        return "purple-product";
      } else if (row.CUST_CODE === "396") {
        return "green-product";
      } else if (row.BOARD_TYPE === "汽车板") {
        return "yellow-product";
      } else if (row.BOARD_TYPE === "军工板") {
        return "red-product";
      } else {
        return "default-product";
      }
    },
    getProductData(val) {
      GetAllPROData({
        condition: val,
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.classOptions = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    // ...其他方法
    exportToExcel() {
      const workbook = XLSX.utils.book_new(); // 创建一个新的工作簿
      this.exportTable(
        workbook,
        "成品板合格率明细",
        this.tableData,
        "成品板合格率明细"
      );
      this.exportTable(workbook, "修理合格率", this.tableData1, "修理合格率");
      this.exportTable(workbook, "异常统计", this.tableData2, "异常统计");

      // 下载Excel文件
      XLSX.writeFile(workbook, "测试品质日报表.xlsx", { bookType: "xlsx" });
    },

    exportTable(workbook, sheetName, tableData, title) {
      // 获取格式化后的数据和表头
      const headers = this.getTableHeaders(title);
      // 设置列宽
      const ws = XLSX.utils.json_to_sheet(
        this.formatDataForExcel(tableData, title),
        { header: headers }
      );
      // ws['!cols'] = headers.map(() => ({ wch: 15 }));
      // 合并单元格
      this.addMergedCells(ws, title);

      // 添加到工作簿
      XLSX.utils.book_append_sheet(workbook, ws, sheetName);
    },
    formatDataForExcel(data, title) {
      // 根据标题选择合适的格式化规则
      if (title === "成品板合格率明细") {
        let _data = data.map((row) => ({
          // '序号': row.CID,
          成品板类型: row.ProductionBoardType,
          产品: row.Product,
          测试数量: row.TestCount,
          通过数量: row.PassCount,
          开路数量: row.CutCount,
          短路数量: row.ShortCount,
          开短路数量: row.CutShortCount,
          一次合格率: row.CID7,
          目标合格率: row.CID8,
          板类型: row.BOARD_TYPE,
          客户代码: row.CUST_CODE,
          测试日期: row.CDATETIME_CREATED,
        }));
        console.log("_data", _data);
        _data = [..._data, {}, {}];
        this.total.forEach((item) => {
          _data.push({
            成品板类型: item[0],
            产品: item[1],
            测试数量: item[2],
            通过数量: item[3],
            开路数量: item[4],
            短路数量: item[5],
            开短路数量: item[6],
            一次合格率: item[7],
            目标合格率: item[8],
            板类型: item[9],
            客户代码: item[10],
            测试日期: item[10],
          });
        });
        return _data;
      } else if (title === "修理合格率") {
        // 假设这是修复率的表格
        return data.map((row) => ({
          // '序号': row.CID,
          成品板类型: row.ProductionBoardType,
          修复编号: row.REPAIRNO,
          开路: row.WAIKAI,
          短路: row.WAIDUAN,
          假开: row.JIAKAI,
          假断: row.WEIDUAN,
          露垫: row.LYPAD,
          阻塞: row.ZFSPAD,
          划花: row.CAHUA,
          夹模: row.JIAMO,
          偏空: row.PIANKONG,
          深度: row.SHENDU,
          内开: row.NEIKAI,
          内断: row.NEIDUAN,
          H01: row.H01,
          丝印不均: row.SHIKBUJIN,
          其他: row.OTHER,
          修复总量: row.REPAIECOUNT,
          报废数量: row.SCRAPCOUNT,
          返修数量: row.RTESTCOUNT,
          一次合格率: row.CID20,
        }));
      } else if (title === "异常统计") {
        // 假设这是错误消息的表格
        return data.map((row) => ({
          // '序号': row.CID,
          修理类型: row.REPAIRTYPE,
          数量: row.QTY,
          "异常情况（每日重大品质异常统计）": row.ERROR_MSG,
          备注: row.REMARK,
        }));
      } else {
        return [];
      }
    },
    getTableHeaders(title) {
      // 返回对应标题的表头
      switch (title) {
        case "成品板合格率明细":
          return [
            // '序号',
            "成品板类型",
            "产品",
            "测试数量",
            "通过数量",
            "开路数量",
            "短路数量",
            "开短路数量",
            "一次合格率",
            "目标合格率",
          ];
        case "修理合格率":
          return [
            // '序号',
            "成品板类型",
            "修复编号",
            "开路",
            "短路",
            "假开",
            "假断",
            "露垫",
            "阻塞",
            "划花",
            "夹模",
            "偏空",
            "深度",
            "内开",
            "内断",
            "H01",
            "丝印不均",
            "其他",
            "修复总量",
            "报废数量",
            "返修数量",
            "一次合格率",
          ];
        case "异常统计":
          return [
            // '序号',
            "修理类型",
            "数量",
            "异常情况（每日重大品质异常统计）",
            "备注",
          ];
        default:
          return [];
      }
    },

    addMergedCells(ws, title) {
      if (title === "成品板合格率明细") {
        ws["!merges"] = [
          {
            s: { r: this.tableData.length + 3, c: 0 },
            e: { r: this.tableData.length + 7, c: 0 },
          },
          {
            s: { r: this.tableData.length + 3, c: 4 },
            e: { r: this.tableData.length + 4, c: 4 },
          },
          {
            s: { r: this.tableData.length + 3, c: 6 },
            e: { r: this.tableData.length + 4, c: 6 },
          },
          {
            s: { r: this.tableData.length + 3, c: 7 },
            e: { r: this.tableData.length + 4, c: 7 },
          },
          {
            s: { r: this.tableData.length + 3, c: 8 },
            e: { r: this.tableData.length + 4, c: 8 },
          },
        ];
      }
      // 合并单元格
      // ws['!merges'] = [
      //   // 定义需要合并的单元格范围
      //   // 示例：{ s: { r: 0, c: 0 }, e: { r: 0, c: 4 } } // 合并第一行的所有列
      // ];
    },

    footerMethod({ columns, data }) {
      let TestCount = 0;
      let PassCount = 0;
      let ShortCount = 0;
      let CutCount = 0;
      let CutShortCount = 0;
      let CID7 = 0;
      let CID8 = 0;
      let CID9 = 0;
      let sum = 0;
      let sum1 = 0;
      data.forEach((item) => {
        if (!item.TestCount) {
          item.TestCount = 0;
        }
        if (!item.PassCount) {
          item.PassCount = 0;
        }
        if (!item.ShortCount) {
          item.ShortCount = 0;
        }
        if (!item.CutCount) {
          item.CutCount = 0;
        }
        if (!item.CutShortCount) {
          item.CutShortCount = 0;
        }
        TestCount += +item.TestCount;
        PassCount += +item.PassCount;
        ShortCount += +item.ShortCount;
        CutCount += +item.CutCount;
        CutShortCount += +item.CutShortCount;
        if (!item.CID7) {
          item.CID7 = 0;
        }
        console.log(item.CID7);
        CID9 += item.CID7;
        if (item.ProductionBoardType == "成品双层板") {
          CID7 += item.CID7;
          sum++;
        } else {
          CID8 += item.CID7;
          sum1++;
        }
        console.log(CID9, CID7, CID9);
      });
      if (data.length) {
        CID9 = parseFloat((CID9 / data.length).toFixed(4));
      }
      if (sum) {
        CID7 = parseFloat((CID7 / sum).toFixed(4));
      }
      if (sum1) {
        CID8 = parseFloat((CID8 / sum1).toFixed(4));
      }
      let KLQX = 0;
      let DLQX = 0;
      let KDLQX = 0;
      if (TestCount != 0) {
        KLQX = parseFloat(((ShortCount / TestCount) * 100).toFixed(2));
        DLQX = parseFloat(((CutCount / TestCount) * 100).toFixed(2));
        KDLQX = parseFloat(((CutShortCount / TestCount) * 100).toFixed(2));
      }
      let means = [
        "合计",
        "测试数量(set)：",
        "",
        TestCount,
        "缺陷率(%)",
        "",
        "层数：",
        "一次合格率目标",
        "一次合格率实际",
      ];
      let sums = ["合计", "合格数量(set)：", "", PassCount, "缺陷率(%)", ""];
      let others = [
        "合计",
        "开路数量：",
        "",
        ShortCount,
        KLQX,
        "",
        "成品双层板：",
        "96%",
        CID7,
      ];
      let others1 = [
        "合计",
        "短路数量：",
        "",
        CutCount,
        DLQX,
        "",
        "成品多层板",
        "96%",
        CID8,
      ];
      let others2 = [
        "合计",
        "开短路数量：",
        "",
        CutShortCount,
        KDLQX,
        "",
        "整体合格率(总)：",
        "96%",
        CID9,
      ];
      this.total = [means, sums, others, others1, others2];
      return [means, sums, others, others1, others2];
    },
    footerMethod1({ columns, data }) {
      let TestCount = 0;
      let PassCount = 0;
      let ShortCount = 0;
      let CutCount = 0;
      let CutShortCount = 0;
      data.forEach((item) => {
        TestCount += +item.TestCount;
        PassCount += +item.PassCount;
        ShortCount += +item.ShortCount;
        CutCount += +item.CutCount;
        CutShortCount += +item.CutShortCount;
      });
      let KLQX = 0;
      let DLQX = 0;
      let KDLQX = 0;
      if (TestCount != 0) {
        KLQX = parseFloat((ShortCount / TestCount).toFixed(4) * 100);
        DLQX = parseFloat((CutCount / TestCount).toFixed(4) * 100);
        KDLQX = parseFloat((CutShortCount / TestCount).toFixed(4) * 100);
      }

      const means = ["合计"];
      const sums = ["合计"];
      const others = ["合计"];
      const others1 = ["合计"];
      return [means, sums, others, others1];
    },
    footerRowspanMethod({ _rowIndex, _columnIndex }) {
      if (_rowIndex === 0) {
        if (_columnIndex === 0) {
          return { rowspan: 5, colspan: 1 };
        }
      } else if (_rowIndex != 0) {
        if (_columnIndex === 0) {
          return { rowspan: 0, colspan: 0 };
        }
      }
      if (
        _columnIndex == 4 ||
        _columnIndex == 6 ||
        _columnIndex == 7 ||
        _columnIndex == 8
      ) {
        if (_rowIndex == 0) {
          return { rowspan: 2, colspan: 1 };
        } else if (_rowIndex == 1) {
          return { rowspan: 0, colspan: 0 };
        }
      }
      if (_columnIndex == 1) {
        return { rowspan: 1, colspan: 2 };
      } else if (_columnIndex == 2) {
        return { rowspan: 0, colspan: 0 };
      }

      // if (_columnIndex == 5 || _columnIndex == 7 || _columnIndex == 9) {
      //   return { rowspan: 1, colspan: 2 }
      // } else if (_columnIndex == 8 || _columnIndex == 8 || _columnIndex == 10) {
      //   return { rowspan: 0, colspan: 0 }
      // }

      if (_columnIndex > 8) {
        return { rowspan: 0, colspan: 0 };
      }
    },
    footerRowspanMethod1({ _rowIndex, _columnIndex }) {
      if (_rowIndex === 0) {
        if (_columnIndex === 0) {
          return { rowspan: 4, colspan: 1 };
        }
      } else if (_rowIndex != 0) {
        if (_columnIndex === 0) {
          return { rowspan: 0, colspan: 0 };
        }
      }
    },
    tabClick() {},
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
      let FormattedDateTime = Y + "-" + M + "-" + D;
      return FormattedDateTime;
    },

    pageChange() {
      this.onSubmit();
    },
    pageChange1() {
      this.onSubmit();
    },
    pageChange2() {
      this.onSubmit();
    },
    onSubmit() {
      this.loading = true; //表格加载中
      this.loading1 = true; //表格加载中
      this.loading2 = true; //表格加载中
      let params = {
        condition: this.condition,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetAllPROData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.message.msg);
        }
        this.loading = false; //表格加载中
      });
      let params1 = {
        condition: this.condition,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams1.currentPage,
        pageSize: this.pageParams1.pageSize,
      };
      GetAll_REPData(params1).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
          this.pageParams1.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.message.msg);
        }
        this.loading1 = false; //表格加载中
      });
      let params2 = {
        condition: this.condition,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams2.currentPage,
        pageSize: this.pageParams2.pageSize,
      };
      GetAll_ErrorData(params2).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData2 = res.data.Datas;
          this.pageParams2.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.message.msg);
        }
        this.loading2 = false; //表格加载中
      });
    },
    deletes() {
      if (this.tabsName == "成品板合格率明细") {
        this.$confirm("是否删除该条数据, 是否继续?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        })
          .then(() => {
            const data = new Map();
            this.$refs.xTable.getCheckboxRecords(true).forEach((cidObj) => {
              data.set(cidObj.CID, true);
            });
            let i = this.tableData.length;
            while (i--) {
              if (data.has(this.tableData[i].CID)) {
                this.tableData.splice(i, 1);
              }
            }
          })
          .catch(() => {
            this.$message({
              type: "info",
              message: "已取消删除",
            });
          });
      } else {
        this.$confirm("是否删除该条数据, 是否继续?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        })
          .then(() => {
            const data = new Map();
            this.$refs.xTable1.getCheckboxRecords(true).forEach((cidObj) => {
              data.set(cidObj.CID, true);
            });
            let i = this.tableData1.length;
            while (i--) {
              if (data.has(this.tableData1[i].CID)) {
                this.tableData1.splice(i, 1);
              }
            }
          })
          .catch(() => {
            this.$message({
              type: "info",
              message: "已取消删除",
            });
          });
      }
    },
    deletes1() {
      this.$confirm("是否删除该条数据, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          const data = new Map();
          this.$refs.xTable2.getCheckboxRecords(true).forEach((cidObj) => {
            data.set(cidObj.CID, true);
          });
          let i = this.tableData2.length;
          while (i--) {
            if (data.has(this.tableData2[i].CID)) {
              this.tableData2.splice(i, 1);
            }
          }
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
    Add() {
      GetAllPROData({
        condition: "",
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.classOptions = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
      if (this.tabsName == "成品板合格率明细") {
        this.$set(this.tableData, this.tableData.length, {
          CID: this.tableData.length,
          ProductionBoardType: "成品双层板",
          Product: "",
          TestCount: "",
          PassCount: "",
          CutCount: "",
          ShortCount: "",
          CutShortCount: "",
          CID7: "",
          CID8: "90",
        });
      } else {
        this.$set(this.tableData1, this.tableData1.length, {
          CID: this.tableData.length,
          ProductionBoardType: "成品双层板",
          REPAIRNO: "",
          WAIKAI: "",
          WAIDUAN: "",
          JIAKAI: "",
          WEIDUAN: "",
          LYPAD: "",
          ZFSPAD: "",
          CAHUA: "",
          JIAMO: "",
          PIANKONG: "",
          SHENDU: "",
          NEIKAI: "",
          NEIDUAN: "",
          H01: "",
          SHIKBUJIN: "",
          OTHER: "",
          REPAIECOUNT: "",
          SCRAPCOUNT: "",
          RTESTCOUNT: "",
          CID20: "0",
        });
      }
    },
    Add1() {
      GetAllPROData({
        condition: "",
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.classOptions = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
      this.$set(this.tableData2, this.tableData2.length, {
        CID: this.tableData2.length,
        REPAIRTYPE: "",
        QTY: "",
        ERROR_MSG: "",
        REMARK: "",
      });
    },
    onChange(e) {
      console.log(e);
    },
  },
};
</script>
<style lang="scss" scoped>
.TesDailyReporttQuality {
  .el-form-item__error {
    top: 55%;
  }

  .formItem {
    font-size: 16px;
    font-weight: bold;
    color: #000;
  }

  .tree_left {
    height: 300px;
    width: 400px;
    overflow-y: auto;
  }

  .tree_right {
    height: 400px;
    width: 300px;
    overflow-y: auto;
  }

  padding: 5px 10px 10px 10px;
  background: #fff;

  //用表格高度去撑起
  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 330px);
  }

  //用表格高度去撑起
  :deep(
      .vxe-table--render-default
        .vxe-body--column.col--ellipsis:not(.col--actived)
        > .vxe-cell,

    ) {
    overflow: visible;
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
/* 紫色样式 - 客户394 */
.purple-product {
  color: #9c27b0;
  font-weight: 500;
  background-color: #f3e5f5;
  padding: 2px 6px;
  border-radius: 4px;
  display: inline-block;
}

/* 绿色样式 - 客户396 */
.green-product {
  color: #4caf50;
  font-weight: 500;
  background-color: #e8f5e9;
  padding: 2px 6px;
  border-radius: 4px;
  display: inline-block;
}

/* 黄色样式 - 汽车板 */
.yellow-product {
  color: #bdbd1b;
  font-weight: 500;
  background-color: #f4f5e3;
  padding: 2px 6px;
  border-radius: 4px;
  display: inline-block;
}

/* 红色样式 - 军工板 */
.red-product {
  color: #f44336;
  font-weight: 500;
  background-color: #ffebee;
  padding: 2px 6px;
  border-radius: 4px;
  display: inline-block;
}

/* 默认样式 */
.default-product {
  color: #333;
}
</style>
