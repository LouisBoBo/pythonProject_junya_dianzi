<template>
  <div class="PCAnalysis">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex">
          <!-- 检验类型 -->
          <div style="display: flex; align-items: center; width: 25%">
            <span>模板：</span>
            <el-select
              filterable
              style="width: 150px"
              clearable
              v-model="formwork"
              size="mini"
              placeholder="请选择模板"
              @change="GetEditData"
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
          <div style="display: flex; align-items: center; width: 20%">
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
          <div style="display: flex; align-items: center; width: 20%">
            <span>型号：</span>
            <el-input
              style="width: 65%; margin: 0 5px"
              size="mini"
              v-model="typeValue"
              @keyup.enter.native="screenBtn"
              placeholder="产品编码/型号"
            />
          </div>
          <!-- 工单号 -->
          <div style="display: flex; align-items: center; width: 20%">
            <span>部门：</span>
            <el-input
              style="width: 65%; margin: 0 5px"
              size="mini"
              v-model="org"
              @keyup.enter.native="screenBtn"
              placeholder="申请部门"
            />
          </div>
          <!-- 审核结果 -->
          <div style="display: flex; align-items: center; width: 20%">
            <span>审核状态：</span>
            <el-select
              v-model="cstatus"
              style="width: 90px"
              clearable
              placeholder="全部"
              size="mini"
            >
              <el-option label="全部" value="0"></el-option>
              <el-option label="待审核" value="1"></el-option>
              <el-option label="已审核" value="2"></el-option>
            </el-select>
          </div>
          <!-- 时间 -->
          <div style="display: flex; align-items: center; width: 38%">
            <span>时间：</span>
            <el-date-picker
              style="width: 320px"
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
      <vxe-column
        align="center"
        sortable
        type="seq"
        title="序号"
        width="50"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CINSPECT_TIME"
        title="检验时间"
        show-overflow
        width="130"
      >
        <template #default="{ row }">
          <span>{{ getTime(row.CINSPECT_TIME) }}</span>
        </template>
      </vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CSCAN_BARCODE"
        title="工单"
        width="120"
      ></vxe-column>
      <vxe-column
        sortable
        field="CITEM_NO"
        title="产品型号"
        show-overflow
        width="120"
      >
        <template #default="{ row }">
          {{ row.CITEM_NO + row.CITEM_VERSION }}
        </template>
      </vxe-column>
      <vxe-column
        width="80"
        field="CUSTOMER_CODE"
        title="客户代码"
        show-overflow
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CTEMPLATE_NAME"
        title="模板名称"
        show-overflow
        width="140"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="Proposer"
        title="申请人"
        show-overflow
        width="90"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="ProposerORG"
        title="申请部门"
        show-overflow
        width="100"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CDISPLAY_NAME"
        title="检验人"
        show-overflow
        width="90"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CRESULT"
        title="检验结果"
        show-overflow
        width="100"
      >
        <template #default="{ row }">
          <span v-if="row.CRESULT == 1 && row.CAPPLICATION_STATUS == 1"
            >合格</span
          >
          <span
            v-else-if="row.CRESULT == 0 && row.CAPPLICATION_STATUS == 1"
            style="color: red"
            >不合格</span
          ><span v-else-if="row.CAPPLICATION_STATUS != 1">未测试</span>
        </template>
      </vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CAPPLICATION_STATUS"
        title="测试状态"
        show-overflow
        width="100"
      >
        <template #default="{ row }">
          <span v-if="row.CAPPLICATION_STATUS == 1" style="color: green"
            >已测试</span
          >
          <span v-else style="color: red">未测试</span>
        </template>
      </vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CSTATUS"
        title="审核状态"
        show-overflow
        width="100"
      >
        <template #default="{ row }">
          <span v-if="row.CSTATUS == 0">待检验</span>
          <span v-else-if="row.CSTATUS == 1">待审核</span>
          <span v-else-if="row.CSTATUS == 2" style="color: green">已审核</span>
          <span v-else-if="row.CSTATUS == 3" style="color: green">已审核</span>
          <span v-else-if="row.CSTATUS == 4">物理实验室待审核</span>
        </template>
      </vxe-column>
      <vxe-column
        align="center"
        sortable
        field="CREMARK"
        title="备注"
        show-overflow
        width="100"
      ></vxe-column>
      <vxe-column
        align="center"
        sortable
        title="操作"
        show-overflow
        width="210"
        fixed="right"
      >
        <template #default="{ row }">
          <el-button type="text" size="mini" @click="edit(row)">测试</el-button>
          <el-button type="text" size="mini" @click="export_part(row, 'Excel')"
            >导出Excel</el-button
          >
          <el-button type="text" size="mini" @click="export_part(row, 'Pdf')"
            >导出pdf</el-button
          >
          <el-button
            type="text"
            size="mini"
            style="color: red"
            @click="delBtn(row)"
            >删除</el-button
          >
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
        <span>{{ title1 }}测试</span>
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
                  <div v-if="row.CTEMPLATE_ITEM_NAME == '板序'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items1[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '面别'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items2[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '元素'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items3[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '规格'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items4[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point1'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items5[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point2'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items6[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point3'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items7[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point4'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items8[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point5'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items9[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point6'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items10[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point7'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items11[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point8'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items12[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point9'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items13[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point10'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items14[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '编号'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items15[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '303049503834182'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items16[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '303049503842374'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items17[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '369510495322182'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items23[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '369510495330374'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items24[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '369510495334470'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items25[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '369510495338566'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items26[index]"
                      :key="index"
                    />
                  </div>
                  <!-- 层别 -->
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '303049503825990'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items18[index]"
                      :key="index"
                    />
                  </div>
                  <!-- 实测值-Max(最大值) -->
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '300498713170002'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items19[index]"
                      :key="index"
                    />
                  </div>
                  <!-- 实测值-Mean(平均值) -->
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '300498713170004'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items20[index]"
                      :key="index"
                    />
                  </div>
                  <!-- 实测值-Min(最小值) -->
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '300498713170006'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items21[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '判定'">
                    <el-input
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items22[index]"
                      :key="index"
                    />
                  </div>
                </div>
                <div v-else>
                  <el-input
                    :disabled="row.CIS_PHYSICS_LAB == 'N'"
                    @blur="handleInputBlur(row)"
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
        </vxe-table>
        <div
          style="
            display: flex;
            margin-top: 20px;
            align-items: right;
            justify-content: flex-end;
          "
        >
          <Input
            type="file"
            ref="excelRef"
            accept="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            @change="onChange"
            class="excel"
            size="small"
            style="display: none"
            v-if="eidtForm.CTEMPLATE_NAME == '阻抗测试记录'"
          />

          <el-input
            style="width: 200px"
            v-model="filename"
            placeholder="请选择文件"
            v-if="eidtForm.CTEMPLATE_NAME == '阻抗测试记录'"
          />
          &nbsp; &nbsp; &nbsp;
          <el-button
            v-if="eidtForm.CTEMPLATE_NAME == '阻抗测试记录'"
            style="background: #409eff; color: #fff"
            slot="append"
            type="primary"
            @click="handleUpload"
            >导入</el-button
          >
          <el-button type="primary" @click="selectAll">全选</el-button>
          <el-button
            type="primary"
            @click="UpdateFQAData('1')"
            :disabled="isDisable"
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
  ExportExcel,
  ExportPdf,
  DelInspectRecordById,
  GetBarcodeSpecificationRequire,
} from "./Api";
import Sortable from "sortablejs";
import XEUtils from "xe-utils";
import * as XLSX from "xlsx";
import moment from "moment";
import debounce from "lodash/debounce";
import { getLocalStorageStore } from "@/util/setStore";
export default {
  name: "PCAnalysis1",
  components: {},
  data() {
    return {
      cstatus: "0", //审核结果
      filename: "", //文件名
      title1: "",
      isDisable: false,
      dataValue: [],
      procedure: [],
      valueMI: "", //检验类型
      working: "", //工序
      formworkOption: [], //模板
      formwork: "", //工序
      orderValue: "", //工单号
      typeValue: "", //产品型号
      org: "", //申请部门
      //  templateType: [], //下拉框值
      keyword: "", //关键词搜索
      tableData: [], //表单数据
      showEdit: false, //弹窗
      statusValue: "",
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
      status: [
        {
          lable: 0,
          value: "检验中",
        },
        {
          lable: 1,
          value: "已检验",
        },
        {
          lable: 2,
          value: "审核通过",
        },
        {
          lable: 3,
          value: "审核驳回",
        },
      ],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      }, //分页
      typeId: [], //检验类型
      id: 0, //post提交
      title: "",
      explain: "", //文本域
      loading: false,
      loading1: false,
      tableData1: [],
      Records: [], //复选框
      radio: "0",
      options: [
        {
          value: "选项1",
          label: "黄金糕",
        },
      ],
      value: "",
      value1: "",
      eidtForm: {},
      results: "",
      resultsData: [
        {
          value: "MRB",
        },
        {
          value: "UAI",
        },
        {
          value: "返工",
        },
      ],
      showInputEdit: false,
      inputvalue: [],
      inputrow: null,
      CINPUT_VALUE: [],
      items1: [], //板序
      items2: [], //面别
      items3: [], //元素
      items4: [], //规格
      items5: [], //实测值-Point1
      items6: [], //实测值-Point2
      items7: [], //实测值-Point3
      items8: [], //实测值-Point4
      items9: [], //实测值-Point5
      items10: [], //实测值-Point6
      items11: [], //实测值-Point7
      items12: [], //实测值-Point8
      items13: [], //实测值-Point9
      items14: [], //实测值-Point10
      items15: [], //编号
      items16: [], //层别
      items17: [], //规格中值
      items18: [], //公差范围
      items19: [], //实测值-Max(最大值)
      items20: [], //实测值-Mean(平均值)
      items21: [], //实测值-Min(最小值)
      items22: [], //判定
      items23: [], //压合介质层检查报表-实测2
      items24: [], //压合介质层检查报表-实测3
      items25: [], //压合介质层检查报表-实测4
      items26: [], //压合介质层检查报表-实测5
      formdata: {
        W01: null,
        WD: null,
        W02: null,
        W1: null,
        VC_W1: null,
        VC_W2: null,
      },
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
  },
  mounted() {
    this.GetEditData();
  },
  methods: {
    // 半固化片测试报告自动计算公式
    handleInputBlur(row) {
      if (row.CTEMPLATE_ITEM_CODE === "297720393826386") {
        this.formdata.W01 = row.CINPUT_VALUE;
      }
      if (row.CTEMPLATE_ITEM_CODE === "297720393826388") {
        this.formdata.WD = row.CINPUT_VALUE;
        this.tableData1.forEach((item) => {
          if (item.CTEMPLATE_ITEM_CODE == "297720393826390") {
            item.CINPUT_VALUE =
              (
                ((this.formdata.W01 - 2 * this.formdata.WD) /
                  this.formdata.W01) *
                100
              ).toFixed(2) + "%";
          }
        });
      }
      if (row.CTEMPLATE_ITEM_CODE === "297720393826396") {
        this.formdata.W02 = row.CINPUT_VALUE;
      }
      if (row.CTEMPLATE_ITEM_CODE === "297720393826398") {
        this.formdata.W1 = row.CINPUT_VALUE;
        this.tableData1.forEach((item) => {
          if (item.CTEMPLATE_ITEM_CODE == "297720393826400") {
            item.CINPUT_VALUE =
              (
                ((this.formdata.W02 - this.formdata.W1) / this.formdata.W02) *
                100
              ).toFixed(2) + "%";
          }
        });
      }
      if (row.CTEMPLATE_ITEM_CODE === "297720393830474") {
        this.formdata.VC_W1 = row.CINPUT_VALUE;
      }
      if (row.CTEMPLATE_ITEM_CODE === "297720393830476") {
        this.formdata.VC_W2 = row.CINPUT_VALUE;
        this.tableData1.forEach((item) => {
          if (item.CTEMPLATE_ITEM_CODE == "297720393830478") {
            item.CINPUT_VALUE =
              (
                ((this.formdata.VC_W1 - this.formdata.VC_W2) /
                  this.formdata.VC_W1) *
                100
              ).toFixed(2) + "%";
          }
        });
      }
    },
    selectAll() {
      this.tableData1.forEach((item) => {
        if (
          item.CLIST_SOURCE != null &&
          item.CLIST_SOURCE.includes("ACC;REJ")
        ) {
          item.CINPUT_VALUE = "ACC";
        }
      });
    },
    //点击解析按钮可以转移到点击上传文件输入框
    handleUpload() {
      //   console.log("handleUpload");
      this.$refs["excelRef"].click();
    },
    //上传文件被触发
    onChange(event) {
      //   console.log("onChange");
      this.excelData = [];
      // 获取文件对象
      const file = event.target.files[0];
      this.filename = file.name;
      // 读取文件内容
      this.readerExcel(file);
    },
    //读取本地上传的execl
    readerExcel(file) {
      //   console.log("readerExcel");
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
          console.log("sheetJson", sheetJson);
          this.CTEMPLATE_NAME = sheetJson[0][0]; //从execl读取到的模板名称
          this.CTEMPLATE_DESC = sheetJson[1][0]; //从execl读取到的模板描述
          // 标准化 JSON 数据
          this.excelDataToJson(sheetJson);
        } catch (e) {
          console.error("Excel 解析失败:", e); // 输出具体错误
          this.$message.error("文件解析失败，请检查格式是否正确");
          return false;
        }
      };

      // 添加文件读取错误监听
      fileReader.onerror = (error) => {
        console.error("文件读取失败:", error);
        this.$message.error("文件读取失败，请重试");
      };
    },
    // 标准化 导入execl JSON 数据
    excelDataToJson(sheetJson) {
      console.log("excelDataToJson");
      console.log("sheetJson1", sheetJson);
      if (!sheetJson.length) return;
      // 将表格对应的文字转换为 key
      this.items16 = [];
      this.items17 = [];
      this.items18 = [];
      this.items19 = [];
      this.items20 = [];
      this.items21 = [];
      this.items22 = [];
      this.items23 = [];
      this.items24 = [];
      this.items25 = [];
      this.items26 = [];
      sheetJson.forEach((item, index) => {
        // item[index] = item[index].trim()

        //导入的execl是前两行是模板名称和模板描述
        if (index > 0) {
          //将读取的execl数据用字段存储
          this.items16.push(item[1]);
          this.items17.push(item[2]);
          this.items18.push("+" + item[3] + "%" + "/" + "-" + item[4] + "%");
          this.items19.push(item[6]);
          this.items20.push(item[5]);
          this.items21.push(item[7]);
          this.items22.push(item[8]);
          this.items23.push(item[9]);
          this.items24.push(item[10]);
          this.items25.push(item[11]);
          this.items26.push(item[12]);

          //   console.log("items16", this.items16);
        }
      });
    },
    //导入模板
    submitForm(formName) {
      if (!this.filename) {
        this.$message({
          message: "execl文件不能为空，请选择execl文件",
          type: "error",
        });

        return;
      }

      if (!this.CTEMPLATE_NAME) {
        this.$message({
          message: "模板名称不能为空，请输入模板名称",
          type: "error",
        });
        return;
      }
      if (!this.CTEMP_VERSION) {
        this.$message({
          message: "文件管控编号不能为空，请输入文件管控编号",
          type: "error",
        });
        return;
      }

      if (this.excelData.length > 0) {
        let bool = 0;
        let obj = {};
        // console.log("excelData", this.excelData);
        try {
          this.excelData.forEach((item, index) => {
            if (!item.CCHECK_CONTENT) {
              item.CCHECK_CONTENT = 0;
            }

            if (item.CITEM_NAME === null || item.CITEM_NAME === "") {
              bool = 1;
              obj = {
                message: `第${index + 1}行项目名称不能为空`,
                value: 0,
              };
              throw new Error();
            }

            if (item.CINPUT_TYPE === null || item.CINPUT_TYPE === "") {
              //   console.log(item.CINPUT_TYPE);
              bool = 1;
              obj = {
                message: `第${index + 1}行录入框类型不能为空`,
                value: 3,
              };
              throw new Error();
            }

            if (item.CITEM_FREQ === null || item.CITEM_FREQ === "") {
              console.log(item.CITEM_FREQ);
              bool = 1;
              obj = {
                message: `第${index + 1}行项目频次不能为空`,
                value: 3,
              };
              throw new Error();
            }

            if (item.CINPUT_TYPE == 1 && item.CALARM_MIN === "") {
              bool = 1;
              obj = {
                message: `第${index + 1}行标准值下限不能为空`,
                value: 1,
              };
              throw new Error();
            }

            if (item.CINPUT_TYPE == 1 && item.CWARM_MAX == "") {
              bool = 1;
              obj = {
                message: `第${index + 1}行标准值上限不能为空`,
                value: 2,
              };
              throw new Error();
            }

            if (
              (item.CINPUT_TYPE == 4 ||
                item.CINPUT_TYPE == 6 ||
                item.CINPUT_TYPE == 8 ||
                item.CINPUT_TYPE == 9) &&
              (item.CLIST_SOURCE == null || item.CLIST_SOURCE == "")
            ) {
              console.log(item);
              bool = 1;
              obj = {
                message: `第${index + 1}行下拉数据源不能为空`,
                value: 3,
              };
              throw new Error();
            }
          });
        } catch (error) {}

        if (bool == 1) {
          this.$message({
            message: obj.message,
            type: "error",
          });

          return;
        } else {
          console.log("22222");
          this.Import();
        }
      } else {
        this.$message({
          message: "模板中不存在项目",
          type: "error",
        });

        return;
      }
    },
    delRow(row) {
      console.log(row, 111111);
      let index = this.excelData.findIndex(
        (item) => item.CITEM_NAME === row.CITEM_NAME
      );
      console.log(index);
      if (index !== -1) {
        this.excelData.splice(index, 1);
        this.excelData.forEach((item, index) => (item.CSEQ = index + 1));
      }
    },
    //上传导入的模板信息
    Import() {
      console.log("Import");
      // 去除空格
      let arr = this.excelData.map((item) => {
        for (let key in item) {
          if (typeof item[key] === "string") {
            item[key] = item[key].trim();
          }
        }
        return item;
      });

      const postdata = {
        TempInfo: {
          CTEMP_NAME: this.CTEMPLATE_NAME,
          CTEMP_VERSION: this.CTEMP_VERSION,
          CTEMP_DESC: this.CTEMPLATE_DESC,
          CRST: true,
          CRST_ZH: "",
          CNEED_PZCONFIRM: this.CNEED_PZCONFIRM ? 1 : 0,
          CNEED_GY_CONFIRM: this.CNEED_GY_CONFIRM ? 1 : 0,
          CTYPE: this.CTYPE ? 1 : 0,
        },
        TempItems: arr,
      };
      //   console.log("postdata", postdata);
      Import(postdata).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message({
            message: res.data.Content,
            type: "success",
          });
          this.CTEMPLATE_NAME = "";
          this.CTEMP_VERSION = "";
          this.CTEMPLATE_DESC = "";
          this.$refs["excelRef"].value = "";
          this.excelData = [];
          this.filename = "";
          this.$emit("showExcelModal", false);
          this.$parent.GetAllTemp();
          // this.GetAllData();
        } else {
          let itemErr = res.data.Datas.TempItems.find(
            (item) => item.CRST_ZH.length !== 0
          );
          let messageData =
            res.data.Datas.TempInfo.CRST_ZH.length !== 0
              ? res.data.Datas.TempInfo.CRST_ZH
              : itemErr
              ? itemErr.CRST_ZH
              : res.data.Content;
          this.$message({
            message: messageData,
            type: "error",
          });
        }
      });
    }, //转换日期格式
    formatDate({ cellValue }) {
      return XEUtils.toDateString(cellValue, "yyyy-MM-dd HH:mm:ss");
    },
    export_part(row, type) {
      const params = {
        Parameter: {
          id: row.CID,
        },
        TemplateNo: row.CTEMPLATE_NAME,
      };
      // if (row.CSTATUS === 1) {
      //     this.$message.error('检验结果待审核,请审核后再导出该检验记录')
      // } else
      if (type == "Excel") {
        ExportExcel(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/vnd.ms-excel" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = row.CTEMPLATE_NAME + ".xls";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      } else {
        ExportPdf(params)
          .then((res) => {
            let result = res;
            let blob = new Blob([result], { type: "application/pdf" });
            let url = window.URL.createObjectURL(blob);
            let link = document.createElement("a");
            link.download = row.CTEMPLATE_NAME + ".pdf";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      }
    },
    close4() {
      this.showEdit = false;
    },
    //删除
    delBtn(row) {
      // console.log(row);
      if (row.CSTATUS !== 1) {
        this.$message.info("检验记录已经审核，不能删除");
        return;
      } else {
        this.$confirm("是否删除该条数据, 是否继续?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        })
          .then(() => {
            DelInspectRecordById({ cid: row.CID }).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success(res.data.Content);
                this.GetEditData();
              } else {
                this.$message.error(res.data.Content);
              }
            });
          })
          .catch(() => {
            this.$message({
              type: "info",
              message: "已取消删除",
            });
          });
      }
    },
    //   提交
    UpdateFQAData(type) {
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
      //   console.log("tableData1", this.tableData1);
      this.isDisable = true;
      this.tableData1.forEach((item) => {
        if (item.CSTANDARD_VALUE) {
          // 分割时去除空格
          const rawValue = JSON.parse(JSON.stringify(item.CINPUT_VALUE));
          //   console.log("深拷贝后的原始值:", rawValue);
          // 分割逻辑
          let arr1 = rawValue.split(";");
          //   console.log("基于深拷贝的 arr:", arr1);
          item.CRESULT = 1;
          arr1.forEach((ele) => {
            if (ele !== item.CSTANDARD_VALUE) {
              item.CRESULT = 0;
              return; // 仅退出当前 forEach，不影响外层逻辑
            }
          });
        }
        if (item.CTEMPLATE_ITEM_NAME == "板序") {
          item.CINPUT_VALUE = this.items1.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "面别") {
          item.CINPUT_VALUE = this.items2.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "元素") {
          item.CINPUT_VALUE = this.items3.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "规格") {
          item.CINPUT_VALUE = this.items4.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point1") {
          item.CINPUT_VALUE = this.items5.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point2") {
          item.CINPUT_VALUE = this.items6.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point3") {
          item.CINPUT_VALUE = this.items7.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point4") {
          item.CINPUT_VALUE = this.items8.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point5") {
          item.CINPUT_VALUE = this.items9.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point6") {
          item.CINPUT_VALUE = this.items10.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point7") {
          item.CINPUT_VALUE = this.items11.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point8") {
          item.CINPUT_VALUE = this.items12.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point9") {
          item.CINPUT_VALUE = this.items13.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "实测值-Point10") {
          item.CINPUT_VALUE = this.items14.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "编号") {
          item.CINPUT_VALUE = this.items15.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "303049503834182") {
          item.CINPUT_VALUE = this.items16.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "303049503842374") {
          item.CINPUT_VALUE = this.items17.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "303049503825990") {
          item.CINPUT_VALUE = this.items18.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "300498713170002") {
          item.CINPUT_VALUE = this.items19.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "300498713170004") {
          item.CINPUT_VALUE = this.items20.join(";");
        }
        if (item.CTEMPLATE_ITEM_NAME == "判定" && item.CINPUT_TYPE == 0) {
          item.CINPUT_VALUE = this.items22.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "369510495322182") {
          item.CINPUT_VALUE = this.items23.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "369510495330374") {
          item.CINPUT_VALUE = this.items24.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "369510495334470") {
          item.CINPUT_VALUE = this.items25.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "369510495338566") {
          item.CINPUT_VALUE = this.items26.join(";");
        }
        if (item.CTEMPLATE_ITEM_CODE == "300498713170006") {
          item.CINPUT_VALUE = this.items21.join(";");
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
          CUSER_CREATED: getLocalStorageStore("userInfo")?.CUSER_NAME || "JGL",
        },
        InspectItems: this.tableData1,
      };
      if (type == "1") {
        this.UpdateFQAData("2"); //重复调用提交方法以确保arr1的正确
        return;
      }

      UpdateFQAData(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.showEdit = false;
          this.isDisable = false;
          this.filename = "";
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
        org: this.org,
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
      this.title1 = row.CTEMPLATE_NAME;
      this.eidtForm = Object.assign({}, row);
      this.loading = true;
      this.showEdit = true;
      let three = 0;
      let RoSH = 0; //0:模版无有无卤素选项,1:无卤(HF),2:有卤(RoSH)
      let itemType = 0; //物料类型：1:成品,2:非成品
      if (row.CTEMPLATE_NAME === "压合介质层检查报表") {
        three = this.getThirdValue(row.CITEM_NO);
        // console.log("three", three);
      }
      GetInspectItem({ inspectId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          res.data.Datas.forEach((item) => {
            if (item.CTEMPLATE_ITEM_NAME == "有无卤素") {
              if (item.CINPUT_VALUE == "HF(无卤)") {
                RoSH = 1;
              } else if (item.CINPUT_VALUE == "RoSH(有卤)") {
                RoSH = 2;
              }
            }
            if (item.CTEMPLATE_ITEM_NAME == "物料类型") {
              if (item.CINPUT_VALUE == "成品") {
                itemType = 1;
              } else if (item.CINPUT_VALUE == "半成品") {
                itemType = 2;
              } else if (item.CINPUT_VALUE == "原材料") {
                itemType = 2;
              }
            }
            //无卤(HF)
            if (RoSH == 1) {
              if (item.CTEMPLATE_ITEM_NAME.includes("RoHS")) {
                item.CIS_PHYSICS_LAB = "N";
              }
              if (itemType == 1) {
                console.log("itemType == 1)");
                //成品
                if (
                  item.CTEMPLATE_ITEM_NAME.includes("HF管控要求(原材料&半成品)")
                ) {
                  item.CIS_PHYSICS_LAB = "N";
                }
              } else if (itemType == 2) {
                console.log("itemType == 2)");
                //非成品
                if (item.CTEMPLATE_ITEM_NAME.includes("HF管控要求(成品)")) {
                  item.CIS_PHYSICS_LAB = "N";
                }
              }
            }
            //有卤(RoSH)
            if (RoSH == 2) {
              if (item.CTEMPLATE_ITEM_NAME.includes("HF")) {
                item.CIS_PHYSICS_LAB = "N";
              }
            }

            if (item.CTEMPLATE_ITEM_NAME == "板序") {
              this.items1 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "面别") {
              this.items2 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "元素") {
              this.items3 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "规格") {
              this.items4 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point1") {
              this.items5 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point2") {
              this.items6 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point3") {
              this.items7 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point4") {
              this.items8 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point5") {
              this.items9 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point6") {
              this.items10 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point7") {
              this.items11 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point8") {
              this.items12 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point9") {
              this.items13 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "实测值-Point10") {
              this.items14 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "编号") {
              this.items15 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "303049503834182") {
              if (item.CINPUT_VALUE == "/") {
                GetBarcodeSpecificationRequire({
                  Barcode: row.CITEM_NO,
                  version: row.CITEM_VERSION,
                }).then((res) => {
                  this.items16 = [];
                  res.data.Datas.forEach((item) => {
                    this.items16.push(item + "mm");
                  });
                });
              } else {
                this.items16 = item.CINPUT_VALUE.split(";");
              }
            }
            if (item.CTEMPLATE_ITEM_CODE == "303049503842374") {
              this.items17 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "303049503825990") {
              this.items18 = this.generateItems(three);
              //   this.items18 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "300498713170002") {
              this.items19 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "300498713170004") {
              this.items20 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "300498713170006") {
              this.items21 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_NAME == "判定" && item.CINPUT_TYPE == 0) {
              this.items22 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "369510495322182") {
              this.items23 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "369510495330374") {
              this.items24 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "369510495334470") {
              this.items25 = item.CINPUT_VALUE.split(";");
            }
            if (item.CTEMPLATE_ITEM_CODE == "369510495338566") {
              this.items26 = item.CINPUT_VALUE.split(";");
            }
            if (item.CINPUT_TYPE == 6) {
              item.CINPUT_VALUE = item.CINPUT_VALUE.split(";");
            } else {
              item.CINPUT_VALUE = item.CINPUT_VALUE;
            }
            if (item.CTEMPLATE_ITEM_NAME == "有无卤素") {
              this.items1 = item.CINPUT_VALUE.split(";");
            }
          });
          this.tableData1 = res.data.Datas;
          //   console.log("this.items1", this.items1);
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
        orderNo: this.orderValue,
        itemNo: this.typeValue,
        CRESULT: this.valueJG || 1,
        templateId: this.formwork == "" ? "0" : this.formwork,
        cshift: this.classes,
        processid: this.processes ? this.processes : 0,
        cmoLot: this.listP,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        examinStatus: this.cstatus ? this.cstatus : "0",
        model: this.model,
        checkType: this.checkType,
        surfaceTreatment: this.surfaceTreatment,
        org: this.org,
      };
      GetEditData(params)
        .then(async (res) => {
          if (res.code === 200 && res.data.Success) {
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
      this.filename = "";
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
    //获取第三个字符的值
    getThirdValue(str) {
      const thirdChar = str.charAt(2).toUpperCase(); // 统一转为大写
      if (/[A-Z]/.test(thirdChar)) {
        return thirdChar.charCodeAt(0) - 55; // A=10, B=11,..., Z=35
      } else if (/\d/.test(thirdChar)) {
        return parseInt(thirdChar); // 数字直接转换
      }
      throw new Error("第三位字符非字母或数字");
    },
    //根据第三个字符的值确定层别值
    generateItems(three) {
      const items = [];
      for (let i = 1; i <= three; i++) {
        items.push(`L${i}`); // 添加 L 层
        if (i < three) {
          items.push(`介质层`); // 添加介质层（最后一层不添加）
        }
      }
      return items;
    },
  },
};
</script>
<style lang="scss">
.PCAnalysis {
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
