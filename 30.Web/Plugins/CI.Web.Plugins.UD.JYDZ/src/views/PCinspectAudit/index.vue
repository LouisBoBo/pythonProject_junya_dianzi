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
          <!-- 检验工序 -->
          <div style="display: flex; align-items: center; width: 25%">
            <span>模板：</span>
            <el-select
              filterable
              style="width: 200px; margin: 0 5px"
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
          <div style="display: flex; align-items: center; width: 18%">
            <span>工单：</span>
            <el-input
              clearable
              style="width: 65%; margin: 0 5px"
              size="mini"
              v-model="orderValue"
              @keyup.enter.native="screenBtn"
              placeholder="工单号"
            />
          </div>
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
      align="center"
    >
      <vxe-column sortable type="checkbox" width="60" align="center">
      </vxe-column>
      <vxe-column type="seq" title="序号" width="50"></vxe-column>
      <vxe-column sortable field="CTEMPLATE_NAME" title="模板名称"></vxe-column>
      <vxe-column
        sortable
        field="CSCAN_BARCODE"
        title="工单编号"
        show-overflow
      ></vxe-column>
      <vxe-column
        sortable
        field="CITEM_NO"
        title="产品型号"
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
      width="100%"
      height="100%"
      @close="close('form')"
    >
      <template #title>
        <span>{{ title1 }}</span>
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
            <el-input v-model="rowObj.CSCAN_BARCODE" disabled />
          </div>
          <div style="display: flex; width: 300px; align-items: center">
            <span style="width: 35%">产品型号：</span>
            <el-input v-model="rowObj.CITEM_NO" disabled />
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
                  <el-input
                    readonly
                    @click.native.stop="inputclick(row)"
                    v-model="row.CINPUT_VALUE"
                    disabled
                  />
                </div>
                <el-input v-else type="Number" v-model="row.CINPUT_VALUE" />
              </div>
              <div v-if="row.CINPUT_TYPE == 0 || !row.CINPUT_TYPE">
                <div v-if="row.CINPUT_COUNT > 1">
                  <div v-if="row.CTEMPLATE_ITEM_NAME == '板序'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items1[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '面别'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items2[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '元素'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items3[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '规格'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items4[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point1'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items5[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point2'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items6[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point3'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items7[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point4'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items8[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point5'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items9[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point6'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items10[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point7'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items11[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point8'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items12[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point9'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items13[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '实测值-Point10'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items14[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '编号'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items15[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '303049503834182'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items16[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '303049503842374'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items17[index]"
                      :key="index"
                    />
                  </div>
                  <!-- 层别 -->
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '303049503825990'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items18[index]"
                      :key="index"
                    />
                  </div>
                  <!-- 实测值-Max(最大值) -->
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '300498713170002'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items19[index]"
                      :key="index"
                    />
                  </div>
                  <!-- 实测值-Mean(平均值) -->
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '300498713170004'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items20[index]"
                      :key="index"
                    />
                  </div>
                  <!-- 实测值-Min(最小值) -->
                  <div v-else-if="row.CTEMPLATE_ITEM_CODE == '300498713170006'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items21[index]"
                      :key="index"
                    />
                  </div>
                  <div v-else-if="row.CTEMPLATE_ITEM_NAME == '判定'">
                    <el-input
                      disabled
                      style="width: 80px"
                      v-for="(item, index) in row.CINPUT_COUNT"
                      v-model="items22[index]"
                      :key="index"
                    />
                  </div>
                </div>
                <div v-else>
                  <el-input disabled v-model="row.CINPUT_VALUE" />
                </div>
              </div>
              <el-select
                v-model="row.CINPUT_VALUE"
                placeholder="请选择"
                v-if="row.CINPUT_TYPE == 4"
                disabled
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
                disabled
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
                  disabled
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
                disabled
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
                disabled
              >
              </el-date-picker>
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
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "PCinspectAudit",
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
        pageSize: 100,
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
        condition: "",
        pageIndex: 1,
        pageSize: 100,
        TempType: "PC",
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
      this.title1 = row.CTEMPLATE_NAME;
      this.rowObj = Object.assign({}, row);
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
              this.items16 = item.CINPUT_VALUE.split(";");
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
        } else {
          this.$message.error(res.data.Content);
        }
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
        typeId: 0,
        orderNo: this.orderValue,
        itemNo: this.typeValue,
        CRESULT: 0,
        templateId: this.formwork == "" ? 0 : this.formwork,
        processid: 0,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        examinStatus: 0,
      };
      GetAuditData(params)
        .then(async (res) => {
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
            CDISPLAY_NAME: getLocalStorageStore("userInfo")?.CDISPLAY_NAME,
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
