<template>
  <!-- 不合格品查询 -->
  <div class="QueryNonconformingProducts">
    <!-- <TabDataSource></TabDataSource> -->

    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <!-- <template #buttons>
        <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="addProject">新增</vxe-button>
      </template> -->
      <template #tools>
        <vxe-form :data="formData" title-align="right" title-colon>
          <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
            <template #default="{ data }">
              <el-date-picker
                style="width: 280px"
                size="mini"
                v-model="dataValue"
                :clearable="false"
                type="daterange"
                start-placeholder="开始日期"
                range-separator="至"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd"
              >
              </el-date-picker>
            </template>
          </vxe-form-item>
          <vxe-form-item
            title="完成情况"
            field="FinishStatus"
            :item-render="{}"
          >
            <template #default="{ data }">
              <el-select
                clearable
                filterable
                style="width: 90px"
                size="mini"
                v-model="data.FinishStatus"
                placeholder="请选择完成情况"
              >
                <el-option label="全部" value="2"></el-option>
                <el-option label="未完成" value="0"></el-option>
                <el-option label="已完成" value="1"></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="发起工序" field="ProcessName" :item-render="{}">
            <template #default="{ data }">
              <el-select
                clearable
                filterable
                style="width: 120px"
                size="mini"
                v-model="data.ProcessName"
                placeholder="请选择工序"
              >
                <el-option
                  v-for="item in options2"
                  :key="item.CPROCESS_NO"
                  :label="item.CPROCESS_NAME"
                  :value="item.CPROCESS_NAME"
                ></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="料号/批号" field="ItemNo" :item-render="{}">
            <template #default="{ data }">
              <!-- <el-select clearable filterable :filter-method="GetCitemIdItems" style="width: 140px" size="mini"
                 v-model="data.ItemNo">
                <el-option v-for="item in CLOT_List" :key="item.CITEM_ID" :label="item.CITEM_NO" :value="item.CITEM_NO">
                </el-option>
              </el-select> -->
              <el-input
                v-model="data.ItemNo"
                size="mini"
                style="width: 140px"
                placeholder="请输入料号/批号"
                @keyup.enter.native="Search"
              ></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="Lot卡号" field="LotNo" :item-render="{}">
            <template #default="{ data }">
              <!-- <el-select filterable  style="width:140px" size="mini" v-model="data.LotNo"
                placeholder="请选择Lot卡号">
                <el-option label="全部" value="2"></el-option>
                <el-option label="未完成" value="0"></el-option>
                <el-option label="已完成" value="1"></el-option>
              </el-select> -->
              <!-- <el-select clearable filterable :filter-method="getWorkOrder" style="width: 180px" size="mini"
                 v-model="data.LotNo">
                <el-option v-for="item in workOrder" :key="item.CSCAN_BARCODE" :label="item.CSCAN_BARCODE"
                  :value="item.CSCAN_BARCODE">
                </el-option>
              </el-select> -->
              <el-input
                v-model="data.LotNo"
                size="mini"
                style="width: 140px"
                placeholder="请输入Lot卡号"
                @keyup.enter.native="Search"
              ></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            title="异常类型"
            field="AbnormalType"
            :item-render="{}"
          >
            <template #default="{ data }">
              <el-select
                clearable
                style="width: 100px"
                size="mini"
                v-model="data.AbnormalType"
                placeholder="请选择"
              >
                <el-option label="来料" value="0"></el-option>
                <el-option label="制程" value="1"></el-option>
                <el-option label="FQA" value="2"></el-option>
                <el-option label="客诉" value="3"></el-option>
                <el-option label="退货" value="4"></el-option>
                <el-option label="其它" value="5"></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="不良类型" field="DefectType" :item-render="{}">
            <template #default="{ data }">
              <!-- <el-select clearable filterable  style="width:140px" size="mini" v-model="data.DefectType"
                placeholder="请选择DefectType">
                <el-option label="全部" value="2"></el-option>
                <el-option label="未完成" value="0"></el-option>
                <el-option label="已完成" value="1"></el-option>
              </el-select> -->
              <el-input
                v-model="data.DefectType"
                size="mini"
                style="width: 140px"
                placeholder="请输入不良类型"
                @keyup.enter.native="Search"
              ></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="申请人" field="ApplyName" :item-render="{}">
            <template #default="{ data }">
              <el-input
                v-model="data.ApplyName"
                size="mini"
                style="width: 140px"
                placeholder="请输入申请人"
                @keyup.enter.native="Search"
              ></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            title="品质判断"
            field="QaulityJudge"
            :item-render="{}"
          >
            <template #default="{ data }">
              <el-select
                clearable
                filterable
                style="width: 100px"
                size="mini"
                v-model="data.QaulityJudge"
                placeholder="请选择"
              >
                <el-option label="特采" value="特采"></el-option>
                <el-option label="返工" value="返工"></el-option>
                <el-option label="报废" value="报废"></el-option>
                <el-option label="返修" value="返修"></el-option>
                <el-option label="挑选" value="挑选"></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item
            title="严重程度"
            field="SeverityLevel"
            :item-render="{}"
          >
            <template #default="{ data }">
              <!-- <el-select clearable filterable  style="width:140px" size="mini" v-model="data.SeverityLevel"
                placeholder="请选择验证程度">
                <el-option label="全部" value="2"></el-option>
                <el-option label="未完成" value="0"></el-option>
                <el-option label="已完成" value="1"></el-option>
              </el-select> -->
              <el-input
                v-model="data.SeverityLevel"
                size="mini"
                style="width: 120px"
                placeholder="请输入严重程度"
                @keyup.enter.native="Search"
              ></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="责任归属" field="ResBelong" :item-render="{}">
            <template #default="{ data }">
              <el-select
                clearable
                filterable
                style="width: 100px"
                size="mini"
                v-model="data.ResBelong"
                placeholder="请选择"
              >
                <el-option label="生产" value="生产"></el-option>
                <el-option label="工艺" value="工艺"></el-option>
                <el-option label="设备" value="设备"></el-option>
                <el-option label="供应商" value="供应商"></el-option>
                <el-option label="工程" value="工程"></el-option>
                <el-option label="其它" value="其它"></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="处理意见" field="HandSuggest" :item-render="{}">
            <template #default="{ data }">
              <!-- <el-select clearable filterable  style="width:140px" size="mini" v-model="data.HandSuggest"
                placeholder="请选择处理意见">
                <el-option label="全部" value="2"></el-option>
                <el-option label="同意" value="0"></el-option>
                <el-option label="驳回" value="1"></el-option>
              </el-select> -->
              <el-input
                v-model="data.HandSuggest"
                size="mini"
                style="width: 140px"
                placeholder="请输入处理意见"
                @keyup.enter.native="Search"
              ></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item
            title="当前环节"
            field="CurrNodeName"
            :item-render="{}"
          >
            <template #default="{ data }">
              <!-- <el-select clearable filterable  style="width:140px" size="mini" v-model="data.CurrNodeName"
                placeholder="请选择当前环节">
                <el-option label="全部" value="2"></el-option>
                <el-option label="申请审批" value="申请审批"></el-option>
                <el-option label="已完成" value="1"></el-option>
              </el-select> -->
              <el-input
                v-model="data.CurrNodeName"
                clearable
                size="mini"
                style="width: 140px"
                placeholder="请输入当前环节"
                @keyup.enter.native="Search"
              ></el-input>
            </template>
          </vxe-form-item>
          <vxe-form-item title="状态" field="CurrStatus" :item-render="{}">
            <template #default="{ data }">
              <el-select
                clearable
                filterable
                style="width: 100px"
                size="mini"
                v-model="data.CurrStatus"
                placeholder="请选择"
              >
                <el-option label="全部" value="0"></el-option>
                <el-option label="处理中" value="1"></el-option>
                <el-option label="审批中" value="2"></el-option>
                <el-option label="审批完成" value="3"></el-option>
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item :item-render="{}">
            <template #default="{ data }">
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-search"
                @click="onSubmit"
                >查询</vxe-button
              >
              <vxe-button status="primary" size="mini" @click="viewImage"
                >流程图</vxe-button
              >
              <vxe-button
                v-if="data.CurrNodeName == '删除按钮'"
                status="danger"
                size="mini"
                @click="Delete"
                >删除</vxe-button
              >
              <!-- <vxe-button icon="el-icon-upload" size="mini" @click="exportAllDataEvent">导出</vxe-button> -->
              <!-- <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="Add">新增</vxe-button> -->
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>
    <vxe-table
      ref="xTable1"
      border
      align="center"
      show-overflow
      keep-source
      :loading="loading"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
    >
      <vxe-column
        v-if="showCheckboxColumn"
        type="checkbox"
        width="60"
        align="center"
        fixed="left"
      ></vxe-column>
      <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
      <vxe-column
        field="CNG_NO"
        min-width="145"
        title="不合格品单号"
      ></vxe-column>
      <vxe-column
        field="CCURR_NODE"
        min-width="100"
        title="当前环节"
      ></vxe-column>
      <vxe-column
        field="CAPPLICANT_MAN"
        min-width="100"
        title="申请人"
      ></vxe-column>
      <vxe-column
        field="CAPPLICANT_DEPARTMENT"
        min-width="100"
        title="申请单位"
      ></vxe-column>
      <vxe-column
        field="CAPPLICANT_TIME"
        min-width="160"
        title="申请时间"
      ></vxe-column>
      <vxe-column field="CCURR_STATUS" min-width="100" title="状态">
        <template #default="{ row }">
          {{ CCURR_STATUS(row.CCURR_STATUS) }}
        </template>
      </vxe-column>
      <vxe-column field="CLOT" min-width="130" title="料号/批号"></vxe-column>
      <vxe-column field="CLOT_NO" min-width="130" title="Lot卡号"></vxe-column>
      <vxe-column field="CABNORMAL_TYPE" min-width="90" title="异常类型">
        <template #default="{ row }">
          {{ CNG_TYPE(row.CABNORMAL_TYPE) }}
        </template>
      </vxe-column>
      <vxe-column field="CNG_TYPE" width="100" title="不良类型"></vxe-column>
      <vxe-column
        field="CPROCESS_NAME"
        min-width="100"
        title="申请工序"
      ></vxe-column>
      <vxe-column
        field="CHECK_NUMBER"
        min-width="100"
        title="抽检数量"
      ></vxe-column>
      <vxe-column
        field="CNG_NUMBER"
        min-width="100"
        title="不良数量"
      ></vxe-column>
      <vxe-column field="CNG_RATE" min-width="100" title="不良率">
        <template #default="{ row }">
          <span> {{ row.CNG_RATE }}% </span>
        </template>
      </vxe-column>
      <vxe-column v-if="showShowcaseColumn" field="CSHOWCASE" width="90" title="客户展示" fixed="right">
        <template #default="{ row }">
          <el-switch
            v-model="row.CSHOWCASE"
            :active-value="true"
            :inactive-value="false"
            @change="onShowcaseChange(row)"
          ></el-switch>
        </template>
      </vxe-column>
      <vxe-column field="" min-width="220" title="详情" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">查看</el-button>
          <!-- <el-button type="text" size="mini" @click="export_part(row, 'Excel')"
            >导出Excel</el-button
          > -->
          <el-button
            type="text"
            v-if="row.CQC_RULE == '返工' && row.CREWORK_ID == '0'"
            size="mini"
            @click="Backflow(row)"
            >返工</el-button
          >
          <el-button
            type="text"
            v-if="row.CQC_RULE == '特采' && row.CREWORK_ID == '0'"
            size="mini"
            @click="specialAcceptance(row)"
            >特采</el-button
          >
          <el-button
            type="text"
            v-if="(row.CQC_LEVEL == '中度' || row.CQC_LEVEL == '重大') && row.CREWORK_ID == '0'"
            size="mini"
            @click="carAdd(row)"
            >CAR流程</el-button
          >
          <el-button
            type="text"
            v-if="row.CQC_RULE == '返工' && row.CREWORK_ID != '0'"
            size="mini"
            @click="BackflowQuery(row)"
            >关联</el-button
          >
          <el-button type="text" size="mini" @click="export_part(row, 'Pdf')"
            >导出Pdf</el-button
          >
        </template>
      </vxe-column>
    </vxe-table>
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
    <!-- 不合格品单弹窗 -->
    <vxe-modal
      v-model="showEdit"
      v-if="showEdit"
      width="90%"
      height="90%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <div style="padding: 20px 0" class="boxCard">
          <el-tabs type="border-card" v-model="activeName">
            <el-tab-pane label="基本信息" name="基本信息">
              <SubStandardDisposal
                :Rowdata="data"
                :data1="data1"
                ref="SubStandardDisposal"
                :permissionsList="permissionsList"
                @cancel="cancel"
              >
              </SubStandardDisposal>
            </el-tab-pane>
            <el-tab-pane label="流转信息" name="流转信息">
              <vxe-table
                ref="xTable"
                border
                align="center"
                show-overflow
                keep-source
                :loading="loading"
                resizable
                :row-config="{ isHover: true, isCurrent: true }"
                :data="tableData1"
              >
                <vxe-column type="seq" title="序号" width="80"></vxe-column>
                <vxe-column
                  field="CNAME"
                  width="160"
                  title="节点名称"
                ></vxe-column>
                <vxe-column
                  field="CDEAL_TIME"
                  width="180"
                  title="处理时间"
                ></vxe-column>
                <vxe-column
                  field="CDEAL_MAN"
                  width="100"
                  title="处理人"
                ></vxe-column>
                <vxe-column field="CDEAL_RESULT" width="100" title="处理结果">
                  <template #default="{ row }">
                    <span
                      v-if="CDEAL_RESULT(row.CDEAL_RESULT) == '未处理'"
                      style="color: red"
                      >{{ CDEAL_RESULT(row.CDEAL_RESULT) }}</span
                    >
                    <span v-else>{{ CDEAL_RESULT(row.CDEAL_RESULT) }}</span>
                    <!-- {{ CDEAL_RESULT(row.CDEAL_RESULT) }} -->
                  </template>
                </vxe-column>
                <vxe-column
                  field="CDEAL_CONTETNT"
                  min-width="120"
                  title="处理意见"
                >
                </vxe-column>
                <vxe-column
                  field="CRETURN_TO_NODE_NAME"
                  width="160"
                  title="退回节点"
                >
                  <template #default="{ row }">
                    <span
                      v-if="
                        row.CDEAL_RESULT == '2' && !row.CRETURN_TO_NODE_NAME
                      "
                    >
                      退回上一环节
                    </span>
                    <span v-else>
                      {{ row.CRETURN_TO_NODE_NAME }}
                    </span>
                  </template>
                </vxe-column>
              </vxe-table>
            </el-tab-pane>
          </el-tabs>
        </div>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <!-- <vxe-button status="primary" @click="onSubmit1('form')">提交</vxe-button> -->
        </div>
      </template>
    </vxe-modal>
    <!-- 图片弹窗 -->
    <vxe-modal
      title="查看流程图"
      v-model="showImgeModal"
      width="800"
      height="650"
    >
      <template #default>
        <el-image
          style="max-height: 100%; margin-right: 10px"
          :src="Imgesrc"
          :preview-src-list="[Imgesrc]"
        >
        </el-image>
      </template>
    </vxe-modal>
    <!-- 返工流程卡申请弹窗 -->
    <vxe-modal
      v-model="showBackflow"
      v-if="showBackflow"
      width="90%"
      height="90%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <backflowCardAdd1
          v-if="show == '1'"
          :data="data"
          :data1="data1"
          ref="backflowCardAdd1"
          :permissionsList="permissionsList"
          @cancel="cancel"
        >
        </backflowCardAdd1>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit2('1')"
            >保存</vxe-button
          >
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit2('2')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
    <!-- 返工流程卡查询弹窗 -->
    <vxe-modal
      v-model="showBackflow1"
      v-if="showBackflow1"
      width="90%"
      height="90%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <div style="padding: 20px 0" class="boxCard" v-if="show == '2'">
          <el-tabs type="border-card" v-model="activeName">
            <el-tab-pane label="基本信息" name="基本信息">
              <backflowCarddetailPage
                :data="data"
                :data1="data1"
                ref="detailPage"
                :permissionsList="permissionsList"
                @cancel="cancel"
              >
              </backflowCarddetailPage>
            </el-tab-pane>
            <el-tab-pane label="流转信息" name="流转信息">
              <flow-info :bill-id="data.CID" ref="FlowInfo"></flow-info>
            </el-tab-pane>
          </el-tabs>
        </div>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit1('1')"
            >保存</vxe-button
          >
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit1('2')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
    <!-- 特采申请单弹窗 -->
    <vxe-modal
      v-model="showSpecialAcceptance"
      v-if="showSpecialAcceptance"
      width="90%"
      height="90%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <SubStandardDisposal1
          :Rowdata="data"
          :data1="data1"
          ref="SubStandardDisposal1"
          :permissionsList="permissionsList"
          @cancel="cancel"
        >
        </SubStandardDisposal1>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit3('1')"
            >保存</vxe-button
          >
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit3('2')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>

    <!-- CAR纠正及预防措施弹窗 -->
    <vxe-modal
      v-model="showCorrectivePreventive"
      v-if="showCorrectivePreventive"
      width="90%"
      height="90%"
      @close="cancel('form')"
      showFooter
      show-zoom
    >
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <CorrectivePreventiveActionAdd1
          :data="data"
          :data1="data1"
          ref="CorrectivePreventiveActionAdd1"
          :permissionsList="permissionsList"
          @cancel="cancel"
        >
        </CorrectivePreventiveActionAdd1>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit4('1')"
            >保存</vxe-button
          >
          <vxe-button
            v-if="show == '1'"
            status="primary"
            @click="onSubmit4('2')"
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetAllPrinters,
  Search,
  UpdateDefectiveData,
  GetPnlCodeDetail,
  GetUserRole,
  GetBillDetail,
  GetRoleAllUser,
  workOrder,
  GetCitemIdItems,
  GetAll,
  GetHasFinishedNodeList,
  ExportExcel,
  ExportPdf,
  DeleteBill,
  GetReworkBill,
  UpdateShowcase,
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";
import SubStandardDisposal from "../../components/SubStandardDisposal/SubStandardDisposal.vue";
import backflowCardAdd1 from "../backflowCardAdd/backflowCardAdd1.vue";
import SubStandardDisposal1 from "../SpecialPurchaseOrder/SubStandardDisposal1.vue";
import CorrectivePreventiveActionAdd1 from "../CorrectivePreventiveActionAdd/CorrectivePreventiveActionAdd1.vue";
import backflowCarddetailPage from "../backflowCardAdd/detailPage.vue";
import FlowInfo from "../components/flowInfo.vue";
import { SearchPrintCodeList } from "../CodingRecord/Api";
export default {
  name: "QueryNonconformingProducts",
  components: {
    SubStandardDisposal,
    backflowCardAdd1,
    SubStandardDisposal1,
    CorrectivePreventiveActionAdd1,
    backflowCarddetailPage,
    FlowInfo
  },
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      data1: [],
      activeName: "基本信息",
      particularsData: {},
      name: "", //搜索框
      title: "",
      showImgeModal: false,
      Imgesrc: `${process.env.BASE_URL}Images/bhgplct.png`, //
      showEdit: false,
      showBackflow: false, //返工申请弹窗
      showBackflow1: false, //返工查询弹窗
      showSpecialAcceptance: false, //特采单申请弹窗
      showCorrectivePreventive: false, //CAR纠正及预防措施弹窗
      show: null,
      formData: {
        FinishStatus: "2", // 1:已完成 0：未完成 2：全部
        LoginUserName: "", //登录名
        ProcessName: "", //发起工序
        ItemNo: "", //产品/批次
        LotNo: "", //Lot卡号
        AbnormalType: "", //异常类型
        DefectType: "", //DefectType
        ApplyName: "", //申请人
        QaulityJudge: "", //品质判断
        SeverityLevel: "", //严重程度
        ResBelong: "", //责任归属
        HandSuggest: "", //处理意见
        CurrNodeName: "", //当前环节
        CurrStatus: "0", //1:处理中 2：已结案 3：审批中 4：审批完成
      },
      classOptions: [
        { value: "A", label: "A" },
        { value: "B", label: "B" },
      ],
      machineOptions: [],
      workOrder: [],
      CLOT_List: [],
      options2: [],
      typeOptions: [
        { value: "01", label: "内层" },
        { value: "02", label: "开料" },
        { value: "03", label: "内转外" },
      ],
      transcodingOptions: [
        { value: 0, label: "全部" },
        { value: 1, label: "补码" },
        { value: 4, label: "转码" },
      ],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      data: {},
      permissionsList: [],
    };
  },
  computed: {
    // 计算属性控制复选框列显示
    showCheckboxColumn() {
      return this.formData.CurrNodeName === "删除按钮";
    },
    // 计算属性控制客户展示列显示
    showShowcaseColumn() {
      return this.formData.CurrNodeName === "客户展示";
    }
  },
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable1.connect(this.$refs.xToolbar);
    });
    this.orderQuery();
    this.GetCitemIdItems();
    this.GetAll();
    this.dataValue = [
      moment().subtract(1, "months").format("YYYY-MM-DD"),
      moment().format("YYYY-MM-DD"),
    ];
  },
  mounted() {
    // this.getCUstomer();
    this.onSubmit();
  },
  methods: {
    onShowcaseChange(row) {
      const oldValue = !row.CSHOWCASE;
      UpdateShowcase({
        CID: row.CID,
        CSHOWCASE: row.CSHOWCASE
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(row.CSHOWCASE ? "已开启客户展示" : "已关闭客户展示");
        } else {
          row.CSHOWCASE = oldValue;
          this.$message.error(res.data.Content || "保存失败");
        }
      })
      .catch(() => {
        row.CSHOWCASE = oldValue;
        this.$message.error("保存失败");
      });
    },
    Backflow(row) {
      this.data = {
        ...row,
        CRETURN_REASON: row.ERROR_MSG,
        CPRODUCT_MODEL: row.CLOT,
        CPROCESS_NAME: row.CPROC_NAME,
        // NQTY: row.CHECK_NUMBER,//不良数量
        CID: 0
      };
      this.tableData1 = [];
      this.activeName = "基本信息";
      GetBillDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // this.permissionsList = res.data.Datas.map(imte => imte.CROLE_CODE)
          this.data1 = res.data.Datas;
          this.title = "返工流程卡";
          this.data.CCURR_NODE = 1;
          this.show = "1";
          this.showBackflow = true;
        } else {
          this.$message.error(res.msg);
        }
      });
      GetHasFinishedNodeList({ billId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    specialAcceptance(row) {
      this.data = {
        ...row,
        CNG_DESC: row.ERROR_MSG,
        CITEM_NO: row.CLOT,
        CAPPLY_PROCESS_NO: row.CPROCESS_NO,
        CAPPLY_PROCESS_NAME: row.CPROCESS_NAME,
        CRESP_PROCESS_NAME: row.CPROC_NAME,
        // NQTY: row.CHECK_NUMBER,//不良数量
        CID: 0
      };
      this.tableData1 = [];
      this.activeName = "基本信息";
      GetBillDetail(row.CID).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.data1 = res.data.Datas;
          this.title = "特采申请单";
          this.data.CCURR_NODE = 1;
          this.show = "1";
          this.showSpecialAcceptance = true;
        } else {
          this.$message.error(res.msg);
        }
      });
      GetHasFinishedNodeList({ billId: row.CID }).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    carAdd(row) {
      this.data = {
        ...row,
        CNG_DESC: row.ERROR_MSG,
        CITEM_NO: row.CLOT,
        CAPPLY_PROCESS_NAME: row.CPROCESS_NAME,
        CRESP_PROCESS_NAME: row.CPROC_NAME,
        // NQTY: row.CHECK_NUMBER,//不良数量
        CID: 0
      };
      this.tableData1 = [];
      this.activeName = "基本信息";
      GetBillDetail(row.CID).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.data1 = res.data.Datas;
          this.title = "纠正及预防措施报告";
          this.data.CCURR_NODE = 1;
          this.show = "1";
          this.showCorrectivePreventive = true;
        } else {
          this.$message.error(res.msg);
        }
      });
      GetHasFinishedNodeList({ billId: row.CID }).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    Delete() {
      // 确保表格引用存在
      if (!this.$refs.xTable1) {
        this.$message.error("表格未初始化，请稍后重试");
        return;
      }

      // 获取选中记录
      const records = this.$refs.xTable1.getCheckboxRecords();

      if (records.length === 0) {
        this.$message.error("请勾选要删除的数据");
        return;
      }

      // 显示二次确认弹窗
      this.$confirm(this.getDeleteConfirmMessage(records), "删除确认", {
        confirmButtonText: "确定删除",
        cancelButtonText: "取消",
        type: "warning",
        dangerouslyUseHTMLString: true,
        customClass: "delete-confirm-dialog",
        beforeClose: (action, instance, done) => {
          if (action === "confirm") {
            // instance.confirmButtonLoading = true;
            instance.confirmButtonText = "删除中...";
            // 执行删除操作
            this.executeDelete(records);
            done();
          } else {
            done();
          }
        },
      }).catch(() => {
        this.$message.info("已取消删除操作");
      });
    },
    // 生成确认消息
    getDeleteConfirmMessage(records) {
      return `确定要删除选中的 <strong style="color: red;">${records.length}</strong> 条记录吗？<br>此操作不可撤销！`;
    },
    // 执行删除操作
    async executeDelete(records) {
      this.loading = true;

      try {
        // 准备参数
        const params = {
          CID: records
            .map((item) => {
              const cid = Number(item.CID);
              return isNaN(cid) ? null : cid;
            })
            .filter((id) => id !== null),
        };

        // 检查有效CID
        if (params.CID.length === 0) {
          throw new Error("选中的记录没有有效CID");
        }

        // 调用API
        const res = await DeleteBill(params.CID);

        if (res.code == 200 && res.data.Success) {
          this.$message.success({
            message: `成功删除 ${params.CID.length} 条记录`,
            duration: 3000,
            showClose: true,
          });
          this.Search(); // 刷新数据
        } else {
          throw new Error(res.msg || "删除失败");
        }
      } catch (error) {
        console.error("删除操作失败:", error);

        // 更友好的错误提示
        let errorMessage = "删除请求失败";
        if (error.message.includes("没有有效CID")) {
          errorMessage = "选中的记录包含无效ID，无法删除";
        }

        this.$message.error({
          message: errorMessage,
          duration: 5000,
        });
      } finally {
        this.loading = false;
      }
    },
    export_part(row, type) {
      const params = {
        Parameter: {
          id: row.CID,
        },
        TemplateNo: "不合格品处理单",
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
            link.download = "不合格品处理单" + ".xls";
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
            link.download = "不合格品处理单" + ".pdf";
            link.href = url;
            link.click();
            this.$message.success("成功");
          })
          .catch((error) => {
            this.$message.error(error);
          });
      }
    },
    viewImage() {
      // this.Imgesrc=window.location.origin + "/" + 'common/images/bhgplct.png'
      // this.Imgesrc='http://192.168.64.84:6682' + "/" + 'common/images/bhgplct.png'
      console.log(this.Imgesrc);
      this.showImgeModal = true;
    },
    edit(row) {
      this.data = { ...row };
      this.tableData1 = [];
      this.activeName = "基本信息";
      GetBillDetail(row.CID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // this.permissionsList = res.data.Datas.map(imte => imte.CROLE_CODE)
          this.data1 = res.data.Datas;
          this.title = "不合格品处理";
          this.data.CCURR_NODE = 1;
          this.showEdit = true;
        } else {
          this.$message.error(res.msg);
        }
      });
      GetHasFinishedNodeList({ billId: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    edit1(row) {
      GetUserRole(getLocalStorageStore("userInfo")?.CUSER_NAME).then((res) => {
        if (res.code == 200 && res.data.Success) {
          let arr = res.data.Datas.map((imte) => imte.CROLE_CODE);
          if (arr.includes("UN-02")) {
            //提示是否关闭
            this.$confirm("是否关闭该条数据?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning",
            })
              .then(() => {
                let obj = { ...row };
                obj.Flow_NO = "关闭";
                UpdateDefectiveData(obj).then((res) => {
                  if (res.code == 200 && res.data.Success) {
                    this.$message.success("关闭成功");
                    this.onSubmit();
                  } else {
                    this.$message.error(res.data.Content);
                  }
                });
              })
              .catch(() => {});
          } else {
            this.$message.error("没有权限");
          }
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    BackflowQuery(row) {
      // 重置弹窗数据
      this.formData = {
        processId: "",
        itemId: "",
        lotNo: "",
      };
      this.data = {};
      this.data1 = {};
      this.NodeList = [];
      this.activeName = "基本信息";

      GetReworkBill(row.CREWORK_ID).then((res) => {
        if (res.code == 200 && res.data.Success) {
          const detailData = res.data.Datas;

          // 设置基础数据
          this.data = {
            CAPPLICANT_MAN_NAME: detailData.CAPPLY_NAME, // 申请人
            CAPPLICANT_TIME: detailData.CAPPLY_DATE, // 申请时间
            CFORM_NO: detailData.CNO, // 表单编号
            CCUSTOMER: detailData.CCUSTOMER, // 客户名称
            CITEM_NO: detailData.CITEM_NO, // 生产型号
            CLOT_NO: detailData.CLOT_NO, // Lot卡号
            CRESP_PROCESS_NAME: detailData.CRESP_PROCESS_NAME, // 责任工序
            CQTY: detailData.CQTY, // 数量
            CUNIT: detailData.CUNIT?.toUpperCase() || "PNL", // 单位
            CAREA: detailData.CAREA, // 面积
            CREASON: detailData.CREASON, // 返工原因
            CCURR_NODE: detailData.CCURR_NODE, // 当前节点
            CCURR_STATUS: detailData.CCURR_STATUS, // 当前状态
            CID: detailData.CID, // ID
            ExamineNode: detailData.ExamineNode, // 审核节点信息
          };

          // 设置完整数据
          this.data1 = {
            ...detailData,
            AttachList: detailData.AttachList || [], // 附件列表
            RecordList: detailData.RecordList || [], // 流转记录
            ReworkNodeList: detailData.ReworkNodeList || [], // 返工节点列表
          };

          // 处理附件列表
          if (this.data1.AttachList.length > 0) {
            this.data1.AttachList.forEach((item) => {
              item.name =
                item.CPATH.split("/")[item.CPATH.split("/").length - 1];
            });
          }

          // 设置流转记录
          this.tableData1 = this.data1.RecordList;

          // 设置返工流程列表
          this.reworkProcessList = this.data1.ReworkNodeList;

          this.title = "返工流程卡申请单";
          this.show = "2";
          this.showBackflow1 = true;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
      GetHasFinishedNodeList({ billId: row.CREWORK_ID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData1 = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    GetAll(condition) {
      GetAll(condition || "").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options2 = res.data.Datas;
        } else {
          this.options2 = [];
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    orderQuery() {
      let params = {
        condition: "",
        number: 100,
      };
      workOrder(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workOrder = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    getWorkOrder(val) {
      workOrder({
        condition: val,
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workOrder = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    GetCitemIdItems(val) {
      let params = {
        condition: val,
        number: 100,
      };
      GetCitemIdItems(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.CLOT_List = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
      });
    },
    CCURR_STATUS(val) {
      let obj = {
        0: "未提交",
        1: "处理中",
        2: "审批中",
        3: "审批完成",
      };
      return obj[val];
    },
    CDEAL_RESULT(val) {
      let obj = {
        0: "未处理",
        1: "同意",
        2: "退回",
        3: "驳回",
      };
      return obj[val];
    },
    CNG_TYPE(val) {
      let obj = {
        0: "来料",
        1: "制程",
        2: "FQA",
        3: "客诉",
        4: "退货",
        5: "其他",
      };
      return obj[val];
    },
    exportAllDataEvent() {
      this.loading = true;

      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        ...this.formData,
        condition: this.formData.TransferMode,
        startTime: this.dataValue[0],
        endTime: this.dataValue[1],
        PageIndex: 1,
        PageSize: this.pageParams.totalResult,
      };
      Search(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          if (res.data.Datas.length) {
            res.data.Datas.forEach((element) => {
              element.CSTATUS == "1"
                ? (element.CSTATUS = "锁定")
                : (element.CSTATUS = "未锁");
            });
            this.$refs.xTable1.exportData({
              filename: "不合格品报表",
              type: "xlsx",
              isHeader: true,
              isFooter: true,
              data: res.data.Datas,
              columnFilterMethod: (row) => {
                if (row.$columnIndex == 0 || row.$columnIndex == 11) {
                  return false;
                }
                return true;
              },
            });
          } else {
            this.$message.error("暂无数据导出");
          }
        } else {
          this.$message.error(res.data.Content);
        }
      }).finally(() => {
        this.loading = false;
      });
    },
    Add() {
      GetUserRole(getLocalStorageStore("userInfo")?.CUSER_NAME).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.permissionsList = res.data.Datas.map((imte) => imte.CROLE_CODE);
          this.title = "不合格品处理";
          this.showEdit = true;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    cancel() {
      this.data = {};
      //this.onSubmit();
      this.showEdit = false;
      this.showBackflow = false;
      this.showSpecialAcceptance = false;
      this.showCorrectivePreventive = false;
    },
    GetAllPrinters() {
      GetAllPrinters().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.machineOptions = res.data.Datas;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    pageChange() {
      this.Search();
    },
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      let Y = dateString.getFullYear();
      let M =
        dateString.getMonth() + 1 < 10
          ? "0" + (dateString.getMonth() + 1)
          : dateString.getMonth() + 1;
      let D =
        dateString.getDate() < 10
          ? "0" + dateString.getDate()
          : dateString.getDate();
      let h =
        dateString.getHours() < 10
          ? "0" + dateString.getHours()
          : dateString.getHours();
      let m =
        dateString.getMinutes() < 10
          ? "0" + dateString.getMinutes()
          : dateString.getMinutes();
      let s =
        dateString.getSeconds() < 10
          ? "0" + dateString.getSeconds()
          : dateString.getSeconds();

      let FormattedDateTime =
        Y + "-" + M + "-" + D + " " + h + ":" + m + ":" + s;

      return FormattedDateTime;
    },
    Search() {
      this.loading = true;

      // this.formData.TransferMode=this.formData.TransferMode||0
      const params = {
        SDate: this.dataValue[0], // 默认选最近一个月
        EDate: this.dataValue[1],
        PageSize: this.pageParams.pageSize,
        PageIndex: this.pageParams.currentPage,
        LoginUserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //登录名
        FinishStatus: this.formData.FinishStatus || "2", // 1:已完成 0：未完成 2：全部
        ProcessName: this.formData.ProcessName, //发起工序
        ItemNo: this.formData.ItemNo, //产品/批次
        LotNo: this.formData.LotNo, //Lot卡号
        AbnormalType: this.formData.AbnormalType, //异常类型
        DefectType: this.formData.DefectType, //DefectType
        ApplyName: this.formData.ApplyName, //申请人
        QaulityJudge: this.formData.QaulityJudge, //品质判断
        SeverityLevel: this.formData.SeverityLevel, //验证程度
        ResBelong: this.formData.ResBelong, //责任归属
        HandSuggest: this.formData.HandSuggest, //处理意见
        CurrNodeName:
          (this.formData.CurrNodeName === "删除按钮" || this.formData.CurrNodeName === "客户展示")
            ? ""
            : this.formData.CurrNodeName, //当前环节
        CurrStatus: this.formData.CurrStatus, //1:处理中 2：已结案 3：审批中 4：审批完成
      };
      Search(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content);
        }
      }).finally(() => {
        this.loading = false;
      });
    },
    getCUstomer() {
      GetCustomerAlDatas().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    onSubmit() {
      this.pageParams.currentPage = 1;
      this.Search();
    },
    onSubmit1() {
      this.$refs.SubStandardDisposal.onSubmit();
    },
    onSubmit2(Mode) {
      this.$refs.backflowCardAdd1.onSubmit(Mode);
    },
    onSubmit3(Mode) {
      this.$refs.SubStandardDisposal1.onSubmit(Mode);
    },
    onSubmit4(Mode) {
      this.$refs.CorrectivePreventiveActionAdd1.onSubmit(Mode);
    },
    //重置
    reset() {
      this.Search();
    },
  },
};
</script>
<style lang="scss" scoped>
.QueryNonconformingProducts {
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
    height: calc(100vh - 350px);
  }

  .boxCard {
    :deep(.vxe-table--body-wrapper) {
      height: calc(100vh - 325px);
    }
  }

  //用表格高度去撑起
  :deep(.vxe-modal--wrapper .vxe-modal--content) {
    padding: 0 1em;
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
