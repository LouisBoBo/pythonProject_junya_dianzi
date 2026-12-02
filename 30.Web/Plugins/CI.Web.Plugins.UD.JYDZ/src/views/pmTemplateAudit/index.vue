<!-- 点检模板审核 -->
<template lang="">
  <div class="pmTemplateAudit">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <div>
          <el-button type="success" size="mini" @click="adopt">通过</el-button>
          <el-button type="danger" size="mini" @click="refuse">驳回</el-button>
        </div>
      </template>
      <template #tools>
        <!-- <span style="color: #333; font-size: 14px">关键词</span> -->
        <el-input
          style="width: 180px; margin: 0 10px"
          size="mini"
          v-model="name"
          placeholder="请输入模板名称"
          @keyup.enter.native="onSubmit"
        />
        <el-button
          type="primary"
          size="mini"
          icon="el-icon-search"
          @click="onSubmit"
          >查询</el-button
        >

        <el-button
          type="info"
          content="重置"
          @click="reset"
          size="mini"
          icon="el-icon-refresh-right"
        ></el-button>
      </template>
    </vxe-toolbar>

    <vxe-table
      border
      ref="xTable1"
      show-overflow
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
    >
      <vxe-column
        sortable
        type="checkbox"
        width="60"
        align="center"
      ></vxe-column>
      <vxe-column sortable field="CTEMP_NO" title="模板编号"></vxe-column>
      <vxe-column
        sortable
        field="CTEMP_NAME"
        title="模板名称"
        width="160"
      ></vxe-column>
      <vxe-column
        sortable
        field="CTEMP_DESC"
        title="模板描述"
        show-overflow
        width="160"
      ></vxe-column>

      <vxe-column
        sortable
        field="CCHANGE_USER_NAME"
        title="申请人"
        show-overflow
        width="100"
      ></vxe-column>

      <vxe-column sortable field="CCHANGE_TIME" title="申请时间" show-overflow>
        <template #default="{ row }">
          <span>{{ getTime(row.CCHANGE_TIME) }}</span>
        </template>
      </vxe-column>

      <vxe-column
        sortable
        field="CCHANGE_REMARK"
        title="申请原因"
        show-overflow
        show-overflow
        width="250"
      ></vxe-column>

      <vxe-column
        sortable
        field="CAUDIT_STATUS_ZH"
        title="当前状态"
        show-overflow
        width="100"
      ></vxe-column>

      <vxe-column
        sortable
        field="CAUDIT_REMARK"
        title="审核备注"
        show-overflow
      ></vxe-column>

      <vxe-column sortable title="详情" show-overflow width="100">
        <template #default="{ row }">
          <el-button type="text" @click="edit(row)">详情</el-button>
        </template>
      </vxe-column>
    </vxe-table>
    <!-- 分页
      <vxe-pager
        align="right"
        size="small"
        @page-change="pageChange"
        :current-page.sync="pageParams.currentPage"
        :page-size.sync="pageParams.pageSize"
        :total="pageParams.totalResult"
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
      </vxe-pager> -->
    <!-- 弹窗 -->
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
      width="1200"
      @close="close('form')"
    >
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <vxe-table
          ref="xTable2"
          border
          align="center"
          height="600"
          show-overflow
          keep-source
          :loading="loading1"
          :column-config="{ resizable: true }"
          :row-config="{ isHover: true, height: 80 }"
          :data="tableData1"
        >
          <vxe-column
            sortable
            align="left"
            width="80"
            field="CSEQ_EDIT"
            title="排序"
            fixed="left"
          >
            <template #default="{ row }">
              <div :style="{ color: row.CSEQ == row.CSEQ_EDIT ? '' : 'red' }">
                <div>
                  {{ row.CSEQ == row.CSEQ_EDIT ? "" : `变更前：${row.CSEQ}` }}
                </div>
                <div>
                  <span>{{ row.CSEQ == row.CSEQ_EDIT ? "" : "变更后：" }}</span
                  >{{ row.CSEQ_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CITEM_NAME_EDIT"
            title="项目名称"
            fixed="left"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CITEM_NAME == row.CITEM_NAME_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CITEM_NAME == row.CITEM_NAME_EDIT
                      ? ""
                      : `变更前：${
                          row.CITEM_NAME == null ? "" : row.CITEM_NAME
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CITEM_NAME == row.CITEM_NAME_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CITEM_NAME_EDIT == null ? "" : row.CITEM_NAME_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="100"
            field="CITEM_DESC_EDIT"
            title="项目描述"
            fixed="left"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CITEM_DESC == row.CITEM_DESC_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CITEM_DESC == row.CITEM_DESC_EDIT
                      ? ""
                      : `变更前：${
                          row.CITEM_DESC == null ? "" : row.CITEM_DESC
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CITEM_DESC == row.CITEM_DESC_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CITEM_DESC_EDIT == null ? "" : row.CITEM_DESC_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="100"
            field="CITEM_FREQ_EDIT"
            title="项目频次"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CITEM_FREQ == row.CITEM_FREQ_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CITEM_FREQ == row.CITEM_FREQ_EDIT
                      ? ""
                      : `变更前：${
                          row.CITEM_FREQ == null ? "" : row.CITEM_FREQ
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CITEM_FREQ == row.CITEM_FREQ_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CITEM_FREQ_EDIT == null ? "" : row.CITEM_FREQ_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="100"
            field="CITEM_TAG_EDIT"
            title="分组标签"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CITEM_TAG == row.CITEM_TAG_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CITEM_TAG == row.CITEM_TAG_EDIT
                      ? ""
                      : `变更前：${row.CITEM_TAG == null ? "" : row.CITEM_TAG}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CITEM_TAG == row.CITEM_TAG_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CITEM_TAG_EDIT == null ? "" : row.CITEM_TAG_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="80"
            field="CUNIT_EDIT"
            title="单位"
          >
            <template #default="{ row }">
              <div :style="{ color: row.CUNIT == row.CUNIT_EDIT ? '' : 'red' }">
                <div>
                  {{
                    row.CUNIT == row.CUNIT_EDIT
                      ? ""
                      : `变更前：${row.CUNIT == null ? "" : row.CUNIT}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CUNIT == row.CUNIT_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CUNIT_EDIT == null ? "" : row.CUNIT_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="100"
            field="CDEFAULT_VALUE_EDIT"
            title="默认值"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color:
                    row.CDEFAULT_VALUE == row.CDEFAULT_VALUE_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CDEFAULT_VALUE == row.CDEFAULT_VALUE_EDIT
                      ? ""
                      : `变更前：${
                          row.CDEFAULT_VALUE == null ? "" : row.CDEFAULT_VALUE
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CDEFAULT_VALUE == row.CDEFAULT_VALUE_EDIT
                      ? ""
                      : "变更后："
                  }}</span
                  >{{
                    row.CDEFAULT_VALUE_EDIT == null
                      ? ""
                      : row.CDEFAULT_VALUE_EDIT
                  }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="100"
            field="CSTANDARD_VALUE_EDIT"
            title="标准值"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color:
                    row.CSTANDARD_VALUE == row.CSTANDARD_VALUE_EDIT
                      ? ''
                      : 'red',
                }"
              >
                <div>
                  {{
                    row.CSTANDARD_VALUE == row.CSTANDARD_VALUE_EDIT
                      ? ""
                      : `变更前：${
                          row.CSTANDARD_VALUE == null ? "" : row.CSTANDARD_VALUE
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CSTANDARD_VALUE == row.CSTANDARD_VALUE_EDIT
                      ? ""
                      : "变更后："
                  }}</span
                  >{{
                    row.CSTANDARD_VALUE_EDIT == null
                      ? ""
                      : row.CSTANDARD_VALUE_EDIT
                  }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CWARM_MIN_EDIT"
            title="标准值下限"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CWARM_MIN == row.CWARM_MIN_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CWARM_MIN == row.CWARM_MIN_EDIT
                      ? ""
                      : `变更前：${row.CWARM_MIN == null ? "" : row.CWARM_MIN}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CWARM_MIN == row.CWARM_MIN_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CWARM_MIN_EDIT == null ? "" : row.CWARM_MIN_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CWARM_MAX_EDIT"
            title="标准值上限"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CWARM_MAX == row.CWARM_MAX_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CWARM_MAX == row.CWARM_MAX_EDIT
                      ? ""
                      : `变更前：${row.CWARM_MAX == null ? "" : row.CWARM_MAX}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CWARM_MAX == row.CWARM_MAX_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CWARM_MAX_EDIT == null ? "" : row.CWARM_MAX_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CALARM_MIN_EDIT"
            title="预警值下限"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CALARM_MIN == row.CALARM_MIN_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CALARM_MIN == row.CALARM_MIN_EDIT
                      ? ""
                      : `变更前：${
                          row.CALARM_MIN == null ? "" : row.CALARM_MIN
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CALARM_MIN == row.CALARM_MIN_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CALARM_MIN_EDIT == null ? "" : row.CALARM_MIN_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CALARM_MAX_EDIT"
            title="预警值上限"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CALARM_MAX == row.CALARM_MAX_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CALARM_MAX == row.CALARM_MAX_EDIT
                      ? ""
                      : `变更前：${
                          row.CALARM_MAX == null ? "" : row.CALARM_MAX
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CALARM_MAX == row.CALARM_MAX_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CALARM_MAX_EDIT == null ? "" : row.CALARM_MAX_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="120"
            field="CINPUT_TYPE_EDIT"
            title="录入框类型"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CINPUT_TYPE == row.CINPUT_TYPE_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CINPUT_TYPE == row.CINPUT_TYPE_EDIT
                      ? ""
                      : `变更前：${
                          row.CINPUT_TYPE_ZH == null ? "" : row.CINPUT_TYPE_ZH
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CINPUT_TYPE == row.CINPUT_TYPE_EDIT ? "" : "变更后："
                  }}</span
                  >{{
                    row.CINPUT_TYPE_EDIT_ZH == null
                      ? ""
                      : row.CINPUT_TYPE_EDIT_ZH
                  }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CLIST_SOURCE_EDIT"
            title="下拉数据源"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CLIST_SOURCE == row.CLIST_SOURCE_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CLIST_SOURCE == row.CLIST_SOURCE_EDIT
                      ? ""
                      : `变更前：${
                          row.CLIST_SOURCE == null ? "" : row.CLIST_SOURCE
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CLIST_SOURCE == row.CLIST_SOURCE_EDIT ? "" : "变更后："
                  }}</span
                  >{{
                    row.CLIST_SOURCE_EDIT == null ? "" : row.CLIST_SOURCE_EDIT
                  }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CIS_SHOW_STANDARD_EDIT"
            title="是否显示标准值"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color:
                    row.CIS_SHOW_STANDARD == row.CIS_SHOW_STANDARD_EDIT
                      ? ''
                      : 'red',
                }"
              >
                <div>
                  {{
                    row.CIS_SHOW_STANDARD == row.CIS_SHOW_STANDARD_EDIT
                      ? ""
                      : `变更前：${row.CIS_SHOW_STANDARD == "Y" ? "是" : "否"}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CIS_SHOW_STANDARD == row.CIS_SHOW_STANDARD_EDIT
                      ? ""
                      : "变更后："
                  }}</span
                  >{{ row.CIS_SHOW_STANDARD_EDIT == "Y" ? "是" : "否" }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CIS_KEY_ITEM_EDIT"
            title="是否关键项目"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CIS_KEY_ITEM == row.CIS_KEY_ITEM_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CIS_KEY_ITEM == row.CIS_KEY_ITEM_EDIT
                      ? ""
                      : `变更前：${row.CIS_KEY_ITEM == "Y" ? "是" : "否"}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CIS_KEY_ITEM == row.CIS_KEY_ITEM_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CIS_KEY_ITEM_EDIT == "Y" ? "是" : "否" }}
                </div>
              </div>
            </template>
          </vxe-column>
          <vxe-column
            sortable
            align="left"
            width="120"
            field="CIS_MUST_EDIT"
            title="是否必填"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CIS_MUST == row.CIS_MUST_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CIS_MUST == row.CIS_MUST_EDIT
                      ? ""
                      : `变更前：${row.CIS_MUST == "Y" ? "是" : "否"}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CIS_MUST == row.CIS_MUST_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CIS_MUST_EDIT == "Y" ? "是" : "否" }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CIS_CHECK_RESULT_EDIT"
            title="是否校验结果"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color:
                    row.CIS_CHECK_RESULT == row.CIS_CHECK_RESULT_EDIT
                      ? ''
                      : 'red',
                }"
              >
                <div>
                  {{
                    row.CIS_CHECK_RESULT == row.CIS_CHECK_RESULT_EDIT
                      ? ""
                      : `变更前：${row.CIS_CHECK_RESULT == "Y" ? "是" : "否"}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CIS_CHECK_RESULT == row.CIS_CHECK_RESULT_EDIT
                      ? ""
                      : "变更后："
                  }}</span
                  >{{ row.CIS_CHECK_RESULT_EDIT == "Y" ? "是" : "否" }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CIS_REGULAR_EDIT"
            title="是否正则校验"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CIS_REGULAR == row.CIS_REGULAR_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CIS_REGULAR == row.CIS_REGULAR_EDIT
                      ? ""
                      : `变更前：${row.CIS_REGULAR == "Y" ? "是" : "否"}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CIS_REGULAR == row.CIS_REGULAR_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CIS_REGULAR_EDIT == "Y" ? "是" : "否" }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CREGULAR_EDIT"
            title="正则校验表达式"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CREGULAR == row.CREGULAR_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CREGULAR == row.CREGULAR_EDIT
                      ? ""
                      : `变更前：${row.CREGULAR == null ? "" : row.CREGULAR}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CREGULAR == row.CREGULAR_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CREGULAR_EDIT == null ? "" : row.CREGULAR_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CREGULAR_TIPS_EDIT"
            title="正则校验失败提示"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color:
                    row.CREGULAR_TIPS == row.CREGULAR_TIPS_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CREGULAR_TIPS == row.CREGULAR_TIPS_EDIT
                      ? ""
                      : `变更前：${
                          row.CREGULAR_TIPS == null ? "" : row.CREGULAR_TIPS
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CREGULAR_TIPS == row.CREGULAR_TIPS_EDIT
                      ? ""
                      : "变更后："
                  }}</span
                  >{{
                    row.CREGULAR_TIPS_EDIT == null ? "" : row.CREGULAR_TIPS_EDIT
                  }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CIS_SERVICE_CHECK_EDIT"
            title="是否服务校验"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color:
                    row.CIS_SERVICE_CHECK == row.CIS_SERVICE_CHECK_EDIT
                      ? ''
                      : 'red',
                }"
              >
                <div>
                  {{
                    row.CIS_SERVICE_CHECK == row.CIS_SERVICE_CHECK_EDIT
                      ? ""
                      : `变更前：${
                          row.CIS_SERVICE_CHECK == null
                            ? ""
                            : row.CIS_SERVICE_CHECK
                        }`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CIS_SERVICE_CHECK == row.CIS_SERVICE_CHECK_EDIT
                      ? ""
                      : "变更后："
                  }}</span
                  >{{
                    row.CIS_SERVICE_CHECK_EDIT == null
                      ? ""
                      : row.CIS_SERVICE_CHECK_EDIT
                  }}
                </div>
              </div>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            align="left"
            width="150"
            field="CSERVICE_EDIT"
            title="校验服务"
          >
            <template #default="{ row }">
              <div
                :style="{
                  color: row.CSERVICE == row.CSERVICE_EDIT ? '' : 'red',
                }"
              >
                <div>
                  {{
                    row.CSERVICE == row.CSERVICE_EDIT
                      ? ""
                      : `变更前：${row.CSERVICE == null ? "" : row.CSERVICE}`
                  }}
                </div>
                <div>
                  <span>{{
                    row.CSERVICE == row.CSERVICE_EDIT ? "" : "变更后："
                  }}</span
                  >{{ row.CSERVICE_EDIT == null ? "" : row.CSERVICE_EDIT }}
                </div>
              </div>
            </template>
          </vxe-column>
        </vxe-table>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetWaitAuditTemp,
  GetAuditTempDtl,
  TempVersionChangeAuditOK,
  TempVersionChangeAuditNG,
  SearchWaitAuditTemp,
} from "./Api";
export default {
  name: "pmTemplateAudit",
  components: {},
  data() {
    return {
      name: "", //搜索框
      showModal: false, //弹窗
      valueMI: "", //下拉框
      //  templateType: [], //下拉框值
      tableData: [], //表单数据
      showEdit: false, //弹窗
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      }, //分页
      typeId: [], //模板id
      id: 0, //post提交
      title: "",
      explain: "", //文本域
      loading1: false,
      tableData1: [],
      Records: [], //复选框
    };
  },

  created() {
    // this.$nextTick(() => {
    //     // 手动将表格和工具栏进行关联
    //     });
  },
  mounted() {
    this.GetWaitAuditTemp();
  },
  methods: {
    getTime(date) {
      if (date == null) {
        return;
      }
      var dateString = new Date(date);
      // 注意js里面的getMonth是从0开始的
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

    // 点击详情
    edit(row) {
      console.log(row);
      this.showEdit = true;
      this.loading1 = true;
      this.title = "模板项目信息";
      GetAuditTempDtl({ HID: row.CID })
        .then((res) => {
          console.log(res);
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content || res.message.msg);
            this.tableData1 = res.data.Datas;
          } else {
            this.tableData1 = res.data.Datas;
            this.$message.info(res.data.Content || res.message.msg);
          }
        })
        .catch((err) => {
          console.log(err);
        });
      this.loading1 = false;
    },

    // 获取点检模板审核列表数据
    GetWaitAuditTemp() {
      let params = {
        // typeId: this.valueMI == '' ? 0 : this.valueMI,
        condition: this.name,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetWaitAuditTemp(params)
        .then((res) => {
          console.log(res);
          if (res.code === 200 && res.data.Success) {
            this.tableData = res.data.Datas;
            // console.log(this.tableData);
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

    //搜索点检模板
    SearchWaitAuditTemp() {
      let data = {
        condition: this.name,
        pageIndex: 1,
        pageSize: 100,
      };
      SearchWaitAuditTemp(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
        } else {
          this.$message.error(res.message.msg);
        }
        this.loading = false;
      });
    },

    //新增或编辑弹窗关闭
    close() {
      this.showEdit = false;
    },
    // 通过
    adopt() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      console.log(records);
      if (records.length == 0) {
        return this.$message.error("请选择模板类型");
      } else {
        this.showModal = true;
        this.title = "通过";
      }
    },
    // 驳回
    refuse() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      if (records.length == 0) {
        return this.$message.error("请选择模板类型");
      } else {
        this.showModal = true;
        this.title = "驳回";
      }
    },
    // 提交
    submitForm() {
      const records = this.$refs.xTable1.getCheckboxRecords();
      console.log(records);
      if (this.title == "通过") {
        TempVersionChangeAuditOK(
          records.map((item) => ({
            CID: item.CID,
            CAUDIT_STATUS: "2",
            CAUDIT_REMARK: this.explain,
          }))
        ).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content);
            this.GetWaitAuditTemp();
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else {
        TempVersionChangeAuditNG(
          records.map((item) => ({
            CID: item.CID,
            CAUDIT_STATUS: "3",
            CAUDIT_REMARK: this.explain,
          }))
        ).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success(res.data.Content);
            this.GetWaitAuditTemp();
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }
      this.showModal = false;
      console.log("文本框清空内容");
      this.explain = "";
    },

    // 关闭
    cancel() {
      this.showModal = false;
    },

    //查询
    onSubmit() {
      this.loading = true;
      //如果搜索框为空，调用GetWaitAuditTemp
      if (this.name == "") {
        this.GetWaitAuditTemp();
      } else {
        //搜索有内容，则返回SearchWaitAuditTemp
        this.SearchWaitAuditTemp();
      }
    },
    //重置
    reset() {
      this.name = "";
      this.loading = true;
      this.GetWaitAuditTemp();
    },
    //分页
    pageChange(val) {
      console.log(val);
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetWaitAuditTemp();
    },
  },
};
</script>
<style lang="scss">
.pmTemplateAudit {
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

  //用表格高度去撑起
  .vxe-table--body-wrapper {
    height: calc(100vh - 230px);
  }

  .clearfix:after {
    clear: both;
  }

  .box-card {
    width: 100%;
  }

  .tree_left {
    height: 300px;
    width: 400px;
    overflow-y: auto;
    margin-bottom: 10px;
  }

  .tree_right {
    height: 400px;
    width: 300px;
    overflow-y: auto;
  }

  padding: 5px 10px 10px 10px;
  background: #fff;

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
