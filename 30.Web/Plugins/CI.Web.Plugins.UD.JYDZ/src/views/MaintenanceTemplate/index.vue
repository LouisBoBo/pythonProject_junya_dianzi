<template lang="">
  <div class="MaintenanceTemplate">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #buttons>
        <el-button
          type="primary"
          size="small"
          icon="el-icon-plus"
          @click="addExcel"
          >新增</el-button
        >
      </template>
      <template #tools>
        <span>车间&nbsp;</span>
        <el-select
          clearable
          filterable
          size="mini"
          v-model="workShop"
          placeholder="请选择车间"
        >
          <el-option
            v-for="item in workShopLIst"
            :key="item.Code"
            :label="item.Name"
            :value="item.Code"
          >
          </el-option>
        </el-select>

        <span>&nbsp;&nbsp;状态&nbsp;</span>
        <el-select
          collapse-tags
          multiple
          size="mini"
          v-model="Status"
          placeholder="请选择"
        >
          <el-option
            v-for="item in statusLIst"
            :key="item.Key"
            :label="item.Value"
            :value="item.Key"
          >
          </el-option>
        </el-select>

        <span>&nbsp;&nbsp;关键词</span>
        <el-input
          style="width: 180px; margin: 0 10px"
          size="mini"
          v-model="name"
          @keyup.enter.native="onSubmit"
          placeholder="请输入关键词搜索"
        />
        <el-button
          type="primary"
          size="mini"
          icon="el-icon-search"
          @click="onSubmit"
          >搜索</el-button
        >

        <el-button
          type="info"
          content="重置"
          @click="reset"
          size="mini"
          icon="el-icon-refresh-right"
          >重置</el-button
        >
      </template>
    </vxe-toolbar>
    <div class="pmTemplate_main">
      <div class="pmTemplate_main_left">
        <vxe-table
          ref="xTable4"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading"
          :column-config="{ resizable: true }"
          :row-config="{ isCurrent: true, isHover: true }"
          @current-change="currentChangeEvent"
          :data="tableData"
        >
          <vxe-column type="seq" title="序号" width="80" />
          <vxe-column
            sortable
            field="CTEMP_NAME"
            title="模板名称"
            align="left"
          ></vxe-column>
          <vxe-column
            sortable
            width="150"
            field="CTEMP_VERSION"
            title="文件管控编号"
            align="left"
          ></vxe-column>
          <vxe-column
            sortable
            field="CTEMP_DESC"
            title="模板描述"
            align="left"
          ></vxe-column>
          <vxe-column
            sortable
            field="CNEED_PZ_CONFIRM"
            title="品质审核"
            width="100"
          >
            <template #default="{ row }">
              <span v-if="row.CNEED_PZ_CONFIRM == 1">需要</span>
              <span v-else>不需要</span>
            </template>
          </vxe-column>
          <vxe-column sortable field="CWC_NUMBER" title="数量" width="80">
          </vxe-column>

          <vxe-column sortable field="CTEMP_STATE" title="模板状态" width="120">
            <template #default="{ row }">
              <span>{{ row.CTEMP_STATE }}</span>
            </template>
          </vxe-column>

          <vxe-column
            sortable
            field="CPLAN_QTY"
            title="操作"
            width="120"
            fixed="right"
          >
            <template #default="{ row }">
              <!-- <vxe-button type="text" status="primary" content="设备配置" @click="changeDeviceModal(row)"></vxe-button> -->
              <div @click.stop>
                <vxe-button
                  type="text"
                  status="primary"
                  content="变更"
                  @click="chengeModal(row)"
                ></vxe-button>

                <vxe-button
                  type="text"
                  status="danger"
                  content="删除"
                  @click="delBtn(row)"
                ></vxe-button>
              </div>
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
      </div>
      <div class="pmTemplate_main_right">
        <el-tabs
          type="border-card"
          v-model="activeName"
          @tab-click="handleClick"
        >
          <el-tab-pane label="设备配置" name="first" class="first">
            <vxe-button
              style="margin-bottom: 5px"
              size="mini"
              status="primary"
              content="新增"
              @click="addTemplate()"
            ></vxe-button>
            <vxe-button
              style="margin-bottom: 5px"
              size="mini"
              status="danger"
              content="删除选中"
              @click="deletechange()"
            ></vxe-button>
            <vxe-table
              ref="xTable2"
              border
              align="center"
              show-overflow
              keep-source
              :loading="loading"
              :column-config="{ resizable: true }"
              :row-config="{ isHover: true }"
              :data="selectedData"
              @checkbox-change="selectChangeEvent"
            >
              <vxe-column sortable type="checkbox" width="60" />
              <vxe-column sortable field="CWC_NO" title="设备编号"></vxe-column>
              <vxe-column
                sortable
                field="CWC_NAME"
                title="设备名称"
                align="left"
              ></vxe-column>
            </vxe-table>
          </el-tab-pane>
          <el-tab-pane label="变更记录" name="second">
            <vxe-table
              ref="xTable"
              border
              align="center"
              show-overflow
              keep-source
              :loading="loading"
              :column-config="{ resizable: true }"
              :row-config="{ isHover: true }"
              :data="tableData3"
            >
              <vxe-column
                sortable
                field="CCHANGE_USER_NAME"
                title="变更人"
                width="80"
              />
              <vxe-column
                sortable
                field="CDATETIME_MODIFIED"
                title="变更时间"
                width="90"
              >
                <template #default="{ row }">
                  <span>{{ row.CDATETIME_MODIFIED?.slice(0, 10) || "" }}</span>
                </template>
              </vxe-column>
              <vxe-column
                sortable
                field="CCHANGE_REMARK"
                title="变更说明"
                align="left"
              ></vxe-column>

              <vxe-column sortable title="操作" width="80">
                <template #default="{ row }">
                  <!-- <vxe-button type="text" status="primary" content="设备配置" @click="changeDeviceModal(row)"></vxe-button> -->

                  <vxe-button
                    type="text"
                    status="primary"
                    content="详情"
                    @click="detailsModal(row)"
                  ></vxe-button>
                </template>
              </vxe-column>
            </vxe-table>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>

    <excelModal
      v-if="showExcelModal"
      :showExcelModal="showExcelModal"
      @showExcelModal="showExcelModal = false"
    >
    </excelModal>
    <!-- 设备配置弹窗 -->
    <vxe-modal
      v-model="showDeviceModal"
      v-if="showDeviceModal"
      width="1100"
      height="600"
      title="设备配置"
      @close="close3"
    >
      <template #default>
        <div class="tempName">
          <span>{{
            `模板编码 : ${deviceFrom.CTEMP_NO} 模板名称 : ${deviceFrom.CTEMP_NAME}`
          }}</span>
        </div>

        <div style="display: flex; margin-bottom: 5px; width: 1050px">
          <div style="width: 450px">
            <vxe-toolbar class="toolbarCla" ref="xToolbar">
              <template #buttons>
                <span>待选</span>
              </template>
              <template #tools>
                <el-input
                  class="changeBackgroundColor"
                  style="width: 180px; margin: 0 10px"
                  size="mini"
                  clearable
                  v-model="willSelect"
                  @keyup.enter.native="waitBtn"
                  placeholder="请输入关键词搜索"
                />
                <el-button
                  type="primary"
                  size="small"
                  icon="el-icon-search"
                  @click="waitBtn"
                  >搜索</el-button
                >
              </template>
            </vxe-toolbar>
            <vxe-table
              ref="table4"
              show-overflow
              row-id="CWC_ID"
              auto-resize
              height="400"
              border
              :row-config="{ isHover: true, isCurrent: true }"
              :checkbox-config="{ showHeader: false }"
              :tree-config="{
                transform: true,
                rowField: 'CWC_ID',
                parentField: 'CPARENT_WC_ID',
              }"
              :radio-config="{ labelField: 'CWC_NO', highlight: true }"
              :data="selectData"
            >
              <vxe-column sortable type="checkbox" title="选择" tree-node>
              </vxe-column>
              <vxe-column sortable field="CWC_NO" title="设备编码"></vxe-column>
              <vxe-column
                sortable
                field="CWC_NAME"
                title="设备名称"
              ></vxe-column>
            </vxe-table>
          </div>
          <div class="midBtn">
            <el-button
              type="primary"
              icon="el-icon-arrow-right"
              class="btn_right"
              @click="select_right"
            ></el-button>
            <el-button
              type="primary"
              icon="el-icon-arrow-left"
              @click="select_left"
            ></el-button>
          </div>
          <div style="width: 450px">
            <vxe-toolbar class="toolbarCla" ref="xToolbar">
              <template #buttons>
                <span>已选</span>
              </template>
              <template #tools>
                <el-input
                  class="changeBackgroundColor"
                  style="width: 180px; margin: 0 10px"
                  size="mini"
                  clearable
                  @keyup.enter.native="selectedBtn"
                  v-model="seleted"
                  placeholder="请输入关键词搜索"
                />
                <el-button
                  type="primary"
                  size="small"
                  icon="el-icon-search"
                  @click="selectedBtn"
                  >搜索</el-button
                >
              </template>
            </vxe-toolbar>
            <vxe-table
              border
              ref="table5"
              show-overflow
              row-id="CWC_ID"
              auto-resize
              width="500"
              height="400"
              :row-config="{ isHover: true, isCurrent: true }"
              :checkbox-config="{ showHeader: false }"
              :tree-config="{
                transform: true,
                rowField: 'CWC_ID',
                parentField: 'CPARENT_WC_ID',
              }"
              :radio-config="{ labelField: 'CWC_NO', highlight: true }"
              :data="selectedData"
            >
              <vxe-column sortable type="checkbox" title="选择" tree-node>
              </vxe-column>
              <vxe-column sortable field="CWC_NO" title="设备编码"></vxe-column>
              <vxe-column
                sortable
                field="CWC_NAME"
                title="设备名称"
              ></vxe-column>
            </vxe-table>
            <div style="text-align: right; margin-top: 10px">
              <vxe-button
                type="reset"
                @click="cancel3"
                style="text-align: right"
                >取消</vxe-button
              >
              <vxe-button
                type="submit"
                status="primary"
                @click="selSubmit"
                text-align="right"
                :disabled="isDisable"
                >提交</vxe-button
              >
            </div>
          </div>
        </div>
      </template>
    </vxe-modal>

    <!-- 变更弹窗 -->
    <vxe-modal
      v-model="getChangeModal"
      v-if="getChangeModal"
      width="1200"
      @close="close1('form')"
      fullscreen
    >
      <template #title>
        <span>变更</span>
      </template>
      <template #default>
        <div
          style="
            display: flex;
            flex-wrap: wrap; /* 关键换行属性 */
            justify-content: space-around;
          "
        >
          <div>
            <el-button
              style="margin-top: 4px"
              icon="el-icon-plus"
              type="primary"
              size="small"
              @click="insertEvent"
              >新增</el-button
            >
          </div>
          <div>
            <span style="color: #333">模板名称</span>
            <el-input
              style="width: 220px; margin-left: 5px"
              v-model="form.CTEMP_NAME"
              placeholder=""
            />
            <span style="color: red">*</span>
          </div>
          <div>
            <span style="color: #333">文件管控编号</span>
            <el-input
              style="width: 220px; margin-left: 5px"
              v-model="form.CTEMP_VERSION"
              placeholder=""
            />
            <span style="color: red">*</span>
          </div>
          <div>
            <span style="color: #333">变更原因</span>
            <el-input
              style="width: 220px; margin-left: 5px"
              v-model="form.CCHANGE_REMARK"
              placeholder=""
            />
            <span style="color: red">*</span>
          </div>

          <div>
            <span style="color: #333">模板描述</span>
            <el-input
              style="width: 220px; margin-left: 5px"
              v-model="form.CTEMP_DESC"
              placeholder=""
            />
          </div>
          <div style="padding-top: 10px; margin-right: 5px">
            <el-checkbox v-model="flag" @change="PZSH">品质确认</el-checkbox>
          </div>
          <div style="padding-top: 10px">
            <el-checkbox v-model="flag2" @change="PZSH">工艺确认</el-checkbox>
          </div>
          <!-- <div style="padding-top: 10px">
            <el-checkbox v-model="flag1" @change="PZSH">点检保养表</el-checkbox>
          </div> -->
        </div>
        <div style="padding-top: 20px; height: 400px">
          <vxe-table
            ref="xTable1"
            border
            align="center"
            show-overflow
            resizable
            keep-source
            :loading="loading"
            :column-config="{ resizable: true }"
            :row-config="{ isHover: true }"
            :edit-config="{ trigger: 'click', mode: 'cell', icon: '' }"
            :data="tableData1"
          >
            <vxe-column
              sortable
              width="90"
              field="CSEQ_EDIT"
              title="排序"
              :edit-render="{}"
              fixed="left"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CSEQ_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CSEQ_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CITEM_NAME_EDIT"
              title="项目名称"
              :edit-render="{}"
              fixed="left"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CITEM_NAME_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CITEM_NAME_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="120"
              field="CITEM_DESC_EDIT"
              title="项目描述"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CITEM_DESC_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CITEM_DESC_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CITEM_FREQ_EDIT"
              title="项目频次"
              width="160"
              :edit-render="{}"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="text"
                  transfer
                  v-model="row.CITEM_FREQ_EDIT"
                  @blur="onChange(row)"
                >
                  <i
                    slot="suffix"
                    class="el-input__icon el-icon-edit-outline"
                    @click="editFrequency(row)"
                  ></i
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CITEM_FREQ_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="120"
              field="CITEM_TAG_EDIT"
              title="分组标签"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CITEM_TAG_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CITEM_TAG_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="100"
              field="CUNIT_EDIT"
              title="单位"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CUNIT_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CUNIT_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="110"
              field="CDEFAULT_VALUE_EDIT"
              title="默认值"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CDEFAULT_VALUE_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                >
                  <i
                    slot="suffix"
                    class="el-input__icon el-icon-edit-outline"
                    @click="editDefault(row, 1)"
                  ></i
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CDEFAULT_VALUE_EDIT }}</span
                >
              </template>

              <!-- <template #edit="{ row }">
                <vxe-input
                  v-model="row.CDEFAULT_VALUE_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CDEFAULT_VALUE_EDIT }}</span
                >
              </template> -->
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="110"
              field="CSTANDARD_VALUE_EDIT"
              title="标准值"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CSTANDARD_VALUE_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CSTANDARD_VALUE_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="140"
              field="CWARM_MIN_EDIT"
              title="标准值下限"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CWARM_MIN_EDIT"
                  type="number"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{
                    row.CWARM_MIN_EDIT == -9999 ? "" : row.CWARM_MIN_EDIT
                  }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="140"
              field="CWARM_MAX_EDIT"
              title="标准值上限"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CWARM_MAX_EDIT"
                  type="number"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{
                    row.CWARM_MAX_EDIT == 9999 ? "" : row.CWARM_MAX_EDIT
                  }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="140"
              field="CALARM_MIN_EDIT"
              title="预警值下限"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CALARM_MIN_EDIT"
                  type="number"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{
                    row.CALARM_MIN_EDIT == -9999 ? "" : row.CALARM_MIN_EDIT
                  }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="140"
              field="CALARM_MAX_EDIT"
              title="预警值上限"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CALARM_MAX_EDIT"
                  type="number"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{
                    row.CALARM_MAX_EDIT == 9999 ? "" : row.CALARM_MAX_EDIT
                  }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="140"
              field="CINPUT_TYPE_EDIT"
              title="录入框类型"
            >
              <template slot-scope="scope">
                <el-select
                  @change="onChange(row)"
                  clearable
                  v-model="scope.row.CINPUT_TYPE_EDIT"
                >
                  <el-option
                    v-for="item in inputtypelist"
                    :key="item.key"
                    :label="item.name"
                    :value="item.key"
                  />
                </el-select>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="210"
              field="CLIST_SOURCE_EDIT"
              title="下拉数据源"
            >
              <template slot-scope="scope">
                <el-select
                  style="width: 70%"
                  default-first-option
                  size="small"
                  allow-create
                  filterable
                  clearable
                  v-model="scope.row.CLIST_SOURCE_EDIT"
                >
                  <el-option
                    v-for="(item, i) in dropdownData"
                    :key="i"
                    :label="item.value"
                    :value="item.value"
                  />
                </el-select>
                <el-button
                  icon="el-icon-edit"
                  @click="editSorce(scope.row)"
                  size="small"
                ></el-button>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="150"
              field="CIS_SHOW_STANDARD_EDIT"
              title="是否显示标准值"
            >
              <template slot-scope="scope">
                <vxe-checkbox
                  @change="onChange(row)"
                  v-model="scope.row.CIS_SHOW_STANDARD_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CIS_KEY_ITEM_EDIT"
              title="是否关键项目"
              width="160"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  @change="onChange(row)"
                  v-model="row.CIS_KEY_ITEM_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CIS_MUST_EDIT"
              title="是否必填"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  @change="onChange(row)"
                  v-model="row.CIS_MUST_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="150"
              field="CIS_CHECK_RESULT_EDIT"
              title="是否校验结果"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  @change="onChange(row)"
                  v-model="row.CIS_CHECK_RESULT_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CIS_REGULAR_EDIT"
              title="是否正则校验"
              width="160"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  @change="onChange(row)"
                  v-model="row.CIS_REGULAR_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              :edit-render="{}"
              width="160"
              field="CREGULAR_EDIT"
              title="正则校验表达式"
            >
              <!-- <template slot-scope="scope"> -->
              <!-- <span>{{scope.row.CREGULAR_EDIT}}</span> -->
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CREGULAR_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CREGULAR_EDIT }}</span
                >
              </template>

              <!-- </template> -->
            </vxe-column>
            <vxe-column
              sortable
              field="CREGULAR_TIPS_EDIT"
              :edit-render="{}"
              title="正则校验失败提示"
              width="170"
            >
              <!-- <template slot-scope="scope">
                          <span>{{scope.row.CREGULAR_TIPS_EDIT}}</span>
                      </template> -->
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CREGULAR_TIPS_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CREGULAR_TIPS_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CIS_SERVICE_CHECK_EDIT"
              title="是否服务校验"
              width="160"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  @change="onChange(row)"
                  v-model="row.CIS_SERVICE_CHECK_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>

            <vxe-column
              sortable
              width="150"
              field="CIS_INTERVAL_EDIT"
              title="是否间隔"
            >
              <template #default="{ row }">
                <el-checkbox
                  @change="onChange(row)"
                  v-model="row.CIS_INTERVAL_EDIT"
                ></el-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CIS_MUST_UPLOAD_IMG_EDIT"
              title="是否上传图片"
              width="150"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  @change="onChange(row)"
                  v-model="row.CIS_MUST_UPLOAD_IMG_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>

            <vxe-column
              sortable
              field="CIS_SHOW_UPLOAD_IMG_EDIT"
              title="是否显示上传图片"
              width="160"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  @change="onChange(row)"
                  v-model="row.CIS_SHOW_UPLOAD_IMG_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CSERVICE_EDIT"
              title="校验服务"
              :edit-render="{}"
              width="160"
            >
              <template #edit="{ row }">
                <vxe-input
                  v-model="row.CSERVICE_EDIT"
                  type="text"
                  transfer
                  @blur="onChange(row)"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CSERVICE_EDIT }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              sortable
              fixed="right"
              field="address"
              width="80"
              title="操作"
            >
              <template #default="{ row }">
                <el-button type="text" @click="Del(row)"> 删除 </el-button>
              </template>
            </vxe-column>
          </vxe-table>
          <div style="text-align: right; padding-top: 20px">
            <el-button @click="cancel1('form')">取消</el-button>
            <el-button
              type="primary"
              @click="submitForm1('form')"
              :disabled="isDisable"
              >提交</el-button
            >
          </div>
        </div>
      </template>
    </vxe-modal>
    <!--变更详情弹框-->

    <vxe-modal
      v-model="detailsModel"
      v-if="detailsModel"
      width="1200"
      height="540"
    >
      <template #title>
        <span>变更详情</span>
      </template>
      <template #default>
        <div style="height: 420px">
          <vxe-table
            ref="xTable1"
            border
            height="400"
            align="center"
            show-overflow
            resizable
            keep-source
            :loading="loading"
            :column-config="{ resizable: true }"
            :row-config="{ isHover: true }"
            :data="tableData5"
          >
            <vxe-column sortable width="80" field="CSEQ_EDIT" title="排序">
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CSEQ_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CITEM_NAME_EDIT"
              title="项目名称"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CITEM_NAME_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="100"
              field="CITEM_DESC_EDIT"
              title="项目描述"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CITEM_DESC_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CITEM_FREQ_EDIT"
              title="项目频次"
              width="160"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CITEM_FREQ_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="100"
              field="CITEM_TAG_EDIT"
              title="分组标签"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CITEM_TAG_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column sortable width="80" field="CUNIT_EDIT" title="单位">
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CUNIT_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="100"
              field="CDEFAULT_VALUE_EDIT"
              title="默认值"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CDEFAULT_VALUE_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="100"
              field="CSTANDARD_VALUE_EDIT"
              title="标准值"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CSTANDARD_VALUE_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CWARM_MIN_EDIT"
              title="标准值下限"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CWARM_MIN_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CWARM_MAX_EDIT"
              title="标准值上限"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CWARM_MAX_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CALARM_MIN_EDIT"
              title="预警值下限"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CALARM_MIN_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CALARM_MAX_EDIT"
              title="预警值上限"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CALARM_MAX_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CINPUT_TYPE_EDIT"
              title="录入框类型"
            >
              <template slot-scope="scope">
                <el-select
                  :disabled="true"
                  @change="onChange(row)"
                  clearable
                  v-model="scope.row.CINPUT_TYPE_EDIT"
                >
                  <el-option
                    v-for="item in inputtypelist"
                    :key="item.key"
                    :label="item.name"
                    :value="item.key"
                  />
                </el-select>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="210"
              field="CLIST_SOURCE_EDIT"
              title="下拉数据源"
            >
              <template #default="{ row }">
                <span>{{ row.CLIST_SOURCE_EDIT }}</span>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="150"
              field="CIS_SHOW_STANDARD_EDIT"
              title="是否显示标准值"
            >
              <template slot-scope="scope">
                <vxe-checkbox
                  :disabled="true"
                  @change="onChange(row)"
                  v-model="scope.row.CIS_SHOW_STANDARD_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CIS_KEY_ITEM_EDIT"
              title="是否关键项目"
              width="160"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  :disabled="true"
                  @change="onChange(row)"
                  v-model="row.CIS_KEY_ITEM_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="120"
              field="CIS_MUST_EDIT"
              title="是否必填"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  :disabled="true"
                  @change="onChange(row)"
                  v-model="row.CIS_MUST_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="150"
              field="CIS_CHECK_RESULT_EDIT"
              title="是否校验结果"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  :disabled="true"
                  @change="onChange(row)"
                  v-model="row.CIS_CHECK_RESULT_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CIS_REGULAR_EDIT"
              title="是否正则校验"
              width="160"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  :disabled="true"
                  @change="onChange(row)"
                  v-model="row.CIS_REGULAR_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              width="150"
              field="CREGULAR_EDIT"
              title="正则校验表达式"
            >
              <!-- <template slot-scope="scope"> -->
              <!-- <span>{{scope.row.CREGULAR_EDIT}}</span> -->

              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CREGULAR_EDIT }}</span
                >
              </template>

              <!-- </template> -->
            </vxe-column>
            <vxe-column
              sortable
              field="CREGULAR_TIPS_EDIT"
              title="正则校验失败提示"
              width="160"
            >
              <!-- <template slot-scope="scope">
                          <span>{{scope.row.CREGULAR_TIPS_EDIT}}</span>
                      </template> -->

              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CREGULAR_TIPS_EDIT }}</span
                >
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CIS_SERVICE_CHECK_EDIT"
              title="是否服务校验"
              width="160"
            >
              <template #default="{ row }">
                <vxe-checkbox
                  :disabled="true"
                  @change="onChange(row)"
                  v-model="row.CIS_SERVICE_CHECK_EDIT"
                ></vxe-checkbox>
              </template>
            </vxe-column>
            <vxe-column
              sortable
              field="CSERVICE_EDIT"
              title="校验服务"
              width="160"
            >
              <template #default="{ row }">
                <span
                  :style="{ color: changeRow.includes(row.CID) ? 'red' : '' }"
                  >{{ row.CSERVICE_EDIT }}</span
                >
              </template>
            </vxe-column>
          </vxe-table>
        </div>
        <div style="text-align: right; padding-top: 20px">
          <el-button size="small" @click="detailsModel = false">关闭</el-button>
        </div>
      </template>
    </vxe-modal>
    <!-- 编辑项目频次弹窗 -->
    <vxe-modal
      v-model="showValue"
      v-if="showValue"
      width="800"
      height="600"
      class="showValue"
      @close="close4('form')"
    >
      <template #title>
        <span>频次选择</span>
      </template>
      <!-- 表头 -->
      <vxe-toolbar class="toolbarCla" ref="xToolbar">
        <template #tools>
          <el-input
            style="width: 180px; margin: 0 10px"
            size="mini"
            v-model="inputValue"
            @keyup.enter.native="screenBtn"
            placeholder="请输入关键字搜索"
          />
          <el-button
            type="primary"
            size="small"
            icon="el-icon-search"
            @click="screenBtn"
            >查询</el-button
          >
        </template>
      </vxe-toolbar>
      <vxe-table
        max-height="400"
        ref="tableData"
        :data="tableValue"
        align="center"
        show-overflow
        :loading="editLoading"
        :row-config="{ isHover: true, isCurrent: true }"
      >
        <vxe-column sortable title="值">
          <template #default="{ row }">
            {{ row.CCOUNT }}{{ row.CCOUNT_UNIT }}{{ row.CFREQ_UNIT }}</template
          >
        </vxe-column>
        <vxe-column sortable field="CFREQ_DESC" title="名称"></vxe-column>
        <vxe-column sortable field="CROWREMARK" title="描述"></vxe-column>
      </vxe-table>
      <vxe-pager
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
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button type="primary" @click="submit">确定</el-button>
        <el-button @click="close4">取消</el-button>
      </div>
    </vxe-modal>

    <!--新增设备tankuang -->

    <vxe-modal v-model="addTemplatevalue" width="800" height="600">
      <template #title>
        <span>设备配置</span>
      </template>
      <!-- 表头 -->
      <vxe-toolbar class="toolbarCla" ref="xToolbar">
        <template #tools>
          <el-input
            class="changeBackgroundColor"
            style="width: 180px; margin: 0 10px"
            size="mini"
            clearable
            v-model="willSelect"
            @keyup.enter.native="waitBtn"
            placeholder="请输入关键词搜索"
          />
          <el-button
            type="primary"
            size="mini"
            icon="el-icon-search"
            @click="waitBtn"
            >搜索</el-button
          >
        </template>
      </vxe-toolbar>
      <vxe-table
        ref="table4"
        border
        show-overflow
        row-id="CWC_ID"
        auto-resize
        max-height="440"
        :row-config="{ isHover: true, isCurrent: true }"
        :checkbox-config="{ highlight: true, showHeader: true }"
        :tree-config="{
          transform: true,
          rowField: 'CWC_ID',
          parentField: 'CPARENT_WC_ID',
        }"
        @checkbox-change="selectChangeEvent"
        :data="selectData"
      >
        <vxe-column sortable width="100" type="checkbox" tree-node>
        </vxe-column>
        <vxe-column sortable field="CWC_NO" title="设备编码"></vxe-column>
        <vxe-column sortable field="CWC_NAME" title="设备名称"></vxe-column>
      </vxe-table>
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button size="small" @click="close4">取消</el-button>
        <el-button size="small" type="primary" @click="submitPM"
          >确定</el-button
        >
      </div>
    </vxe-modal>
    <!-- 版本升级默认值弹窗 -->
    <vxe-modal
      v-model="showValue1"
      v-if="showValue1"
      width="800"
      max-height="750"
      class="showValue1"
      @close="close2('form')"
    >
      <template #title>
        <span>{{ title }}</span>
      </template>
      <vxe-toolbar class="toolbarCla" ref="xToolbar">
        <template #tools>
          <el-input
            style="width: 180px; margin: 0 10px"
            size="mini"
            v-model="inputValue1"
            @keyup.enter.native="screenBtn1"
            placeholder="请输入关键字搜索"
          />
          <el-button
            type="primary"
            size="small"
            icon="el-icon-search"
            @click="screenBtn1"
            >查询</el-button
          >
        </template>
      </vxe-toolbar>
      <vxe-table
        :loading="editLoading1"
        ref="tableData1"
        :data="tableValue1"
        align="center"
        show-overflow
        resizable
        :row-config="{ isHover: true, isCurrent: true }"
      >
        <vxe-column sortable field="CPARAM_CODE" title="参数编码"></vxe-column>
        <vxe-column sortable field="CPARAM_NAME" title="参数名称"></vxe-column>
        <vxe-column sortable field="CPARAM_DESC" title="参数描述"></vxe-column>
      </vxe-table>
      <vxe-pager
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
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button type="primary" @click="submit1">确定</el-button>
        <el-button @click="close3">取消</el-button>
      </div>
    </vxe-modal>

    <el-dialog
      title="修改下拉框数据源"
      :visible.sync="dialogVisible"
      width="30%"
    >
      <el-input placeholder="请输入内容" v-model="dataSource" clearable>
      </el-input>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="submitSorce">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import {
  GetWsLogAll,
  GetTempChangeList,
  GetTempChangeDetailsList,
  GetAllTemp,
  BeginTempVersionChange,
  CommitAuditTempVersionChange,
  GetNotSelectedWc,
  DeleteTempWc,
  GetSelectedWc,
  SaveTempWc,
  GetFreq1,
  DeleteTemp,
  GetWcData,
} from "./Api";
import Sortable from "sortablejs";
import excelModal from "./excelModal.vue";
import { reactive } from "vue";

export default {
  name: "MaintenanceTemplate",
  components: {
    excelModal,
  },
  data() {
    return {
      workShop: "",
      workShopLIst: [],
      Status: [],
      tableData5: [],
      detailsModel: false,
      tableData3: [],
      TemplateTable: [],
      addTemplatevalue: false, //新增设别点检
      activeName: "first",

      isDisable: false, //表单重复提交
      tableSelectedData5: [],
      tableData4: [],
      selectData: [], //待选
      selectedData: [], //已选
      names: "",
      checkedValue: [],
      deviceFrom: {},
      showDeviceModal: false,
      changeRow: [],
      checkboxValue: [],
      tableData1: [], //变更
      getChangeModal: false, //变更弹窗
      showExcelModal: false, //execl弹窗
      Index: 0,
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      },
      statusLIst: [
        { Key: -1, Value: "已发布" },
        { Key: 0, Value: "待提交" },
        { Key: 1, Value: "待审核" },
        { Key: 2, Value: "已通过" },
        { Key: 3, Value: "已驳回" },
      ],

      dropdownData: [
        {
          value: "√;x",
        },
        {
          value: "OK;NG",
        },
        {
          value: "是;否",
        },
        {
          value: "已做;未做",
        },
        {
          value: "ACC;REJ",
        },
      ],
      timesNo: [], //项目频次下拉框
      flag: false,
      flag1: false,
      flag2: false,
      form: {
        //版本升级弹窗中模板cid、模板名称、描述,变更说明
        CTEMP_ID: 0,
        CTEMP_NO: "",
        CCHANGE_REMARK: "",
        CTEMP_NAME: "",
        CTEMPLATE_TYPE: "",
        CTEMP_VERSION: "",
        CTEMP_DESC: "",
        CRST: false,
        CRST_ZH: "",
        CID: 0,
        CNEED_PZ_CONFIRM: 1, //品质确认
        CNEED_GY_CONFIRM: 1, //品质确认
        CTYPE: 0,
      },
      tableData2: [],
      valueIndex: null,
      inputtypelist: [
        //录入框类型的选项
        //录入框类型的选项
        { key: "TEXT", name: "文本框" },
        { key: "NUMB", name: "数字框" },
        { key: "COMBOX", name: "下拉框" },
        { key: '"COMBOX_ADD', name: "可新增下拉框框" },
        { key: "MULTYCOMBOX", name: "多选下拉框" },
        { key: "MULTYCOMBOX_ADD", name: "可新增多选下拉框" },
        { key: "CHECKBOX", name: "复选框" },
      ],
      TrueFalse: [
        //是/否的选项
        { value: "Y", name: "是" },
        { value: "N", name: "否" },
      ],
      title: "",
      gegexlist: [], //正则表达式选项
      loading: false, //表格加载中
      tableData: [], //表格数据
      name: "", //搜索框
      showEdit: false, //新增或编辑弹窗
      rules: {},
      willSelect: "", // 待选
      seleted: "", //已选
      frequency: {},
      showValue: false,
      editLoading1: true,
      inputValue: "",
      tableValue: [],
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      },
      pageParams2: {
        //分页
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      },
      rowObj: {},
      dialogVisible: false,
      dataSource: "",
      emptyObj: {},
      showValue1: false,
      obj3: {},
      inputValue1: "",
      tableValue1: [],
    };
  },

  created() {
    this.productCode();
    this.GetAllTemp();
  },
  mounted() {},
  beforeDestroy() {
    if (this.sortable) {
      this.sortable.destroy();
    }
  },
  methods: {
    PZSH() {
      if (this.flag) {
        this.form.CNEED_PZ_CONFIRM = 1;
      } else {
        this.form.CNEED_PZ_CONFIRM = 0;
      }
      if (this.flag1) {
        this.form.CTYPE = 1;
      } else {
        this.form.CTYPE = 0;
      }
      if (this.flag2) {
        this.form.CNEED_GY_CONFIRM = 1;
      } else {
        this.form.CNEED_GY_CONFIRM = 0;
      }
      //   console.log("flag2:", this.flag2, "CTYPE", this.form.CNEED_GY_CONFIRM);
    },
    // 确定
    submit1() {
      let valueId = this.$refs.tableData1.getCurrentRecord();
      if (valueId == null) {
        this.$message.error("请先选择默认值！");
        return;
      }
      this.obj3.CDEFAULT_VALUE_EDIT = `${"$" + valueId.CPARAM_CODE}`;
      this.inputValue1 = "";

      this.editLoading1 = false;
      this.showValue1 = false;
    },
    pageChange2() {
      this.screenBtn1();
    },
    // 默认值弹窗按钮
    screenBtn1() {
      this.editLoading = true;
      let params = {
        type: 2,
        condition: this.inputValue1,
        pageIndex: this.pageParams2.currentPage,
        pageSize: this.pageParams2.pageSize,
      };
      GetWsLogAll(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log(res);
          this.tableValue1 = res.data.Datas;
          this.pageParams2.totalResult = res.data.TotalRows;
          this.editLoading1 = false;
        } else {
          this.$message.error(res.data.Content);
        }
        this.editLoading1 = false;
      });
    },
    editDefault(row, index) {
      this.title = "选择MI";
      this.valueIndex = index;
      this.showValue1 = true;
      this.obj3 = row;
      this.screenBtn1();
    },
    // 修改下拉框数据源按钮
    editSorce(row) {
      this.emptyObj = Object.assign({}, row);
      this.dialogVisible = true;
      this.dataSource = row.CLIST_SOURCE_EDIT;
    },

    submitSorce() {
      this.tableData1.forEach((item) => {
        if (item.CID === this.emptyObj.CID) {
          item.CLIST_SOURCE_EDIT = this.dataSource;
        }
      });
      this.dialogVisible = false;
    },

    selectChangeEvent() {},
    detailsModal(row) {
      let params = {
        CTEMP_ID: row.CTEMP_ID,
      };
      GetTempChangeDetailsList(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData5 = res.data.Datas;
          this.detailsModel = true;
        } else {
          this.$message.error(res.data.Content || res.message.msg);
        }
      });
    },
    deletechange() {
      const records = this.$refs.xTable2.getCheckboxRecords();
      var arr = [];
      if (records && records.length > 0) {
        records.forEach((element) => {
          // if(element.children.length==0){
          arr.push(element.CWC_ID);
          //   }
        });

        let data = {
          TEMP_ID: this.rowObj.CTEMP_ID,
          WC_ID: arr,
        };
        this.$confirm("是否永久删除该数据, 是否继续?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        })
          .then(() => {
            DeleteTempWc(data).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success("保存成功");
                this.GetAllTemp();
                this.GetSelectedWc();
              } else {
                this.$message.error(res.data.Content || res.message.msg);
              }
            });
          })
          .catch(() => {
            this.$message({
              type: "info",
              message: "已取消删除",
            });
          });
      } else {
        this.$message.error("请先勾选设备");
      }
    },
    //提交选中
    submitPM() {
      const records = this.$refs.table4.getCheckboxRecords();
      var arr = [];
      if (records && records.length > 0) {
        records.forEach((element) => {
          if (element.children.length == 0) {
            arr.push(element.CWC_ID);
          }
        });

        let data = {
          TEMP_ID: this.rowObj.CTEMP_ID,
          WC_ID: arr,
        };
        SaveTempWc(data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.addTemplatevalue = false;
            this.GetAllTemp();
            this.GetSelectedWc();
          } else {
            this.$message.error(res.data.Content || res.message.msg);
          }
        });
      } else {
        this.$message.error("请先勾选设备");
      }
    },
    selectChangeEvent() {},
    handleClick() {
      console.log(11);
    },
    //变更记录
    updaterecords() {
      let params = {
        TempNo: this.rowObj.CTEMP_NO,
      };
      GetTempChangeList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData3 = res.data.Datas;
        } else {
          this.tableData3 = [];
          this.$message.error("获取数据失败");
        }
      });
    },
    //新增模板
    addTemplate(row = this.rowObj) {
      if (row.CTEMP_STATE !== "已发布") {
        this.$message.error("模板审核未通过，不允许绑定工作中心");
      } else {
        this.addTemplatevalue = true;
        this.GetNotSelectedWc(); //待选
        //this.GetSelectedWc() //已选
      }
    },
    currentChangeEvent({ row, rowIndex }) {
      this.rowObj = row;
      this.Index = rowIndex;
      this.GetSelectedWc(); //已选
      this.updaterecords();
    },
    delBtn(row) {
      if (row.CTEMP_STATE == "已发布") {
        this.$message.error("模板已发布，不能删除");
        return;
      }
      this.$confirm("是否永久删除该数据, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          let params = {
            tempId: row.CTEMP_ID,
          };
          DeleteTemp(params).then((res) => {
            if (res.code == 200 && res.data.Success) {
              this.$message.success("删除成功");
              this.GetAllTemp();
            } else {
              this.$message.error("删除失败");
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
    close4() {
      this.showValue = false;
      this.addTemplatevalue = false;
      this.selectData = [];
      this.tableData4 = [];
    },
    pageChange1(val) {
      // this.loading = true;

      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.screenBtn();
    },
    // 点击项目频次
    editFrequency(row) {
      this.showValue = true;
      this.frequency = row;
      this.screenBtn();
    },
    submit() {
      let valueId = this.$refs.tableData.getCurrentRecord();
      if (valueId == null) {
        this.$message.error("请先选择频次！");
        return;
      }
      this.frequency.CITEM_FREQ_EDIT = `${valueId.CCOUNT}${valueId.CCOUNT_UNIT}${valueId.CFREQ_UNIT}`;
      this.inputValue = "";
      this.editLoading = false;
      this.showValue = false;
    },
    screenBtn() {
      this.editLoading = true;
      let params = {
        PageIndex: this.pageParams1.currentPage,
        PageSize: this.pageParams1.pageSize,
        Condition: this.inputValue,
      };
      GetFreq1(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log(res);
          this.tableValue = res.data.Datas;
          this.pageParams1.totalResult = res.data.TotalRows;
          this.editLoading = false;
        } else {
          this.$message.error(res.data.Content);
        }
        this.editLoading = false;
      });
    },
    // 待选搜索
    waitBtn() {
      this.GetNotSelectedWc();
    },
    // 已选搜索
    selectedBtn() {
      this.selectedData = this.tableSelectedData5.filter(
        (item) =>
          item.CWC_NO.includes(this.seleted) ||
          item.CWC_NAME.includes(this.seleted)
      );
    },
    //
    filterData(data) {
      let find = [];
      data.forEach((el) => {
        if (!!el.CWC_ID) {
          if (!find.find((e) => e.CWC_ID == el.CWC_ID)) {
            find.push(el);
          }
        } else {
          find.push(el);
        }
      });
      return find;
    },
    //  右
    select_right() {
      const records = this.$refs.table4.getCheckboxRecords(); //获取已选
      records.forEach((item) => {
        let index = this.selectData.findIndex((i) => i.CWC_ID === item.CWC_ID);
        let index2 = this.tableData4.findIndex((i) => i.CWC_ID === item.CWC_ID);
        this.selectData.splice(index, 1);
        this.tableData4.splice(index2, 1);
      });
      this.selectedData = this.filterData([...records, ...this.selectedData]);
      this.tableSelectedData5 = this.filterData([
        ...records,
        ...this.selectedData,
      ]);
      console.log(this.selectData, this.tableData4);
    },
    // 左
    select_left() {
      // console.log(this.selectedData);
      const records = this.$refs.table5.getCheckboxRecords();
      records.forEach((item) => {
        let index = this.selectedData.findIndex(
          (i) => i.CWC_NO === item.CWC_NO
        );
        let index2 = this.tableSelectedData5.findIndex(
          (i) => i.CWC_NO === item.CWC_NO
        );

        this.selectedData.splice(index, 1);
        //  this.tableSelectedData5.splice(index2, 1)
      });
      console.log(this.selectedData, this.tableSelectedData5);
      this.selectData.unshift(...records);
      this.tableData4.unshift(...records);
      this.selectData = this.filterData([...records, ...this.selectData]);
      this.tableData4 = this.filterData([...records, ...this.tableData4]);
      // console.log(this.selectedData);
    },
    close3() {
      this.showDeviceModal = false;
      this.showValue1 = false;
    },
    close2() {
      this.showValue1 = false;
    },
    // 取消
    cancel3() {
      this.showDeviceModal = false;
    },

    // 提交
    selSubmit() {
      this.seleted = "";
      this.selectedBtn();
      this.isDisable = true;
      const selArr = this.selectedData.map((item) => {
        return item.CWC_ID;
      });
      let data = {
        TEMP_ID: this.rowObj.CTEMP_ID,
        WC_ID: selArr,
      };
      SaveTempWc(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.showDeviceModal = false;
          this.isDisable = false;
          this.GetAllTemp();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 设备配置按钮
    changeDeviceModal(row) {
      if (row.CTEMP_STATE !== "已发布") {
        this.$message.error("模板审核未通过，不允许绑定工作中心");
      } else {
        this.willSelect = "";
        this.seleted = "";
        this.deviceFrom = row;
        this.showDeviceModal = true;
        this.GetNotSelectedWc(), //待选
          this.GetSelectedWc(); //已选
      }
    },
    // 获取待选设备
    GetNotSelectedWc() {
      let params = {
        tempId: this.rowObj.CTEMP_ID,
        condition: this.willSelect,
      };
      GetNotSelectedWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.selectData = res.data.Datas;
          this.tableData4 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 获取已选设备
    GetSelectedWc() {
      let params = {
        tempId: this.rowObj.CTEMP_ID,
        condition: "",
      };
      GetSelectedWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.selectedData = res.data.Datas;
        } else {
          this.$message.error("获取已选数据失败");
        }
      });
    },
    onChange(row) {
      const $table = this.$refs.xTable1;
      const updateRecords = $table.getUpdateRecords();
      if (row.CIS_MUST_UPLOAD_IMG_EDIT) {
        row.CIS_SHOW_UPLOAD_IMG_EDIT = true;
      }
      this.changeRow = updateRecords.map((item) => item.CID);
    },
    close1() {
      this.getChangeModal = false;
    },
    cancel1() {
      this.getChangeModal = false;
    },
    addExcel() {
      this.showExcelModal = true;
    },
    // 变更弹窗删除按钮
    // Del(row){
    Del(row) {
      console.log(row);
      this.tableData1.forEach((item, index) => (item.SCEQ_EDIT = index + 1));
      // this.tableData1.forEach((item, index) => item.CID = index + 1)
      let index = this.tableData1.findIndex(
        (item) => item.CSEQ_EDIT === row.CSEQ_EDIT
      );
      if (index !== -1) {
        this.tableData1.splice(index, 1);
        this.tableData1.forEach((item, index) => (item.CSEQ_EDIT = index + 1));
      }
    },
    // 变更新增
    insertEvent() {
      let newRow = {
        // CID:moment(new Date()).format('YYYYMMDDHHmmss'),
        CHID: this.form.CID,
        CSEQ_EDIT: 1,
        CITEM_NAME_EDIT: "", //项目名称
        CTEMP_DESC_EDIT: "", //项目描述
        CITEM_FREQ_EDIT: "1次/班", //频次
        CITEM_TAG_EDIT: "", //标签
        CUNIT_EDIT: "", //单位
        CDEFAULT_VALUE_EDIT: "", //默认值
        CSTANDARD_VALUE_EDIT: "", //标准值
        CWARM_MIN_EDIT: "0", //标准值下限
        CWARM_MAX_EDIT: "999", //标准值上
        CALARM_MIN_EDIT: "0", //预警值xia
        CALARM_MAX_EDIT: "999", //预警值上
        CINPUT_TYPE_EDIT: "CHECKBOX",
        CLIST_SOURCE_EDIT: "√;×", //下拉源数据
        CIS_SHOW_STANDARD_EDIT: false, //显示标准值
        CIS_KEY_ITEM_EDIT: false, //关键项目
        CIS_MUST_EDIT: true, //必填
        CIS_CHECK_RESULT_EDIT: false, //校验结果
        CIS_REGULAR_EDIT: false, //正则校验
        CREGULAR_EDIT: "否", // 正则表达
        CREGULAR_TIPS_EDIT: "否", //失败提示
        CIS_SERVICE_CHECK_EDIT: false, //服务校验
        CSERVICE_EDIT: "否", //服务校验
      };
      this.tableData1.push(newRow);
      this.tableData1.forEach((item, index) => (item.CSEQ_EDIT = index + 1));
      //  console.log(this.tableData1);
    },
    rowDrop() {
      this.$nextTick(() => {
        let xTable1 = this.$refs.xTable1;
        this.sortable = Sortable.create(
          xTable1.$el.querySelector(".body--wrapper>.vxe-table--body tbody"),
          {
            handle: ".vxe-body--row",
            animation: 150,
            onEnd: ({ newIndex, oldIndex }) => {
              this.tableData1.splice(
                newIndex,
                0,
                this.tableData1.splice(oldIndex, 1)[0]
              );
              var newArray = this.tableData1.slice(0);
              this.tableData1 = [];
              this.$nextTick(function () {
                this.tableData1 = newArray;
                this.tableData1.forEach(
                  (item, index) => (item.CSEQ_EDIT = index + 1)
                );
              });
            },
          }
        );
      });
    },
    reset() {
      this.Status = [];
      this.name = "";
      this.onSubmit();
    },
    close() {
      this.showExcelModal = false;
    },
    // 变更
    chengeModal(row) {
      if (!row.CTEMP_STATE.includes("已发布")) {
        // if (row.CTEMP_STATE !== "已发布") {
        this.$message.error("不允许变更");
        return;
      }
      (this.form.CTEMP_ID = row.CTEMP_ID),
        (this.form.CTEMP_NO = row.CTEMP_NO),
        (this.form.CTEMP_NAME = row.CTEMP_NAME), // 模板名称
        (this.form.CTEMP_VERSION = row.CTEMP_VERSION), // 模板名称
        (this.form.CTEMP_DESC = row.CTEMP_DESC);
      (this.form.CCHANGE_REMARK = row.CCHANGE_REMARK), //模板描述
        (this.getChangeModal = true);
      let params = {
        TempID: row.CTEMP_ID,
      };
      BeginTempVersionChange(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          res.data.Datas.TempItems.forEach((item) => {
            if (item.CIS_SHOW_UPLOAD_IMG_EDIT === null) {
              item.CIS_SHOW_UPLOAD_IMG_EDIT = true;
            }
          });
          this.tableData1 = res.data.Datas.TempItems;
          this.form.CID = res.data.Datas.TempInfo.CID;
          this.flag = res.data.Datas.TempInfo.CNEED_PZ_CONFIRM ? true : false;
          this.flag1 = res.data.Datas.TempInfo.CTYPE ? true : false;
          this.flag2 = res.data.Datas.TempInfo.CNEED_GY_CONFIRM ? true : false;
          this.rowDrop();
        } else {
          this.$message.error("获取数据失败");
        }
      });
    },
    // 模糊搜索车间编码获取数据
    productCode() {
      GetWcData().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workShopLIst = res.data.Datas;
        } else {
          this.$message.error(res.message.msg || res.data.Content);
        }
      });
    },
    submitForm1() {
      if (!this.form.CTEMP_NAME) {
        this.$message({
          message: "模板名称不能为空，请输入模板名称",
          type: "error",
        });
        return;
      }
      if (!this.form.CTEMP_VERSION) {
        this.$message({
          message: "文件管控编号不能为空，请输入文件管控编号",
          type: "error",
        });
        return;
      }
      if (!this.form.CCHANGE_REMARK) {
        this.$message({
          message: "变更说明不能为空，请输入变更说明",
          type: "error",
        });
        return;
      }
      if (this.tableData1.length > 0) {
        let bool = 0;
        let obj = {};
        try {
          this.tableData1.forEach((item, index) => {
            if (item.CITEM_NAME_EDIT == null || item.CITEM_NAME_EDIT == "") {
              bool = 1;
              obj = { message: `第${index + 1}行项目名称不能为空`, value: 0 };
              throw new Error();
            }
            if (item.CINPUT_TYPE_EDIT == null) {
              bool = 1;
              obj = { message: `第${index + 1}行录入框类型不能为空`, value: 3 };
              throw new Error();
            }
            if (item.CINPUT_TYPE_EDIT == "NUMB" && item.CWARM_MIN_EDIT === "") {
              bool = 1;
              obj = { message: `第${index + 1}行标准值下限不能为空`, value: 1 };
              throw new Error();
            }
            if (item.CINPUT_TYPE_EDIT == "NUMB" && item.CWARM_MAX_EDIT == "") {
              bool = 1;
              obj = { message: `第${index + 1}行标准值上限不能为空`, value: 2 };
              throw new Error();
            }
            if (
              (item.CINPUT_TYPE_EDIT == "COMBOX" ||
                item.CINPUT_TYPE_EDIT == "MULTYCOMBOX" ||
                item.CINPUT_TYPE_EDIT == "CHECKBOX") &&
              (item.CLIST_SOURCE_EDIT == null || item.CLIST_SOURCE_EDIT == "")
            ) {
              bool = 1;
              obj = { message: `第${index + 1}行下拉数据源不能为空`, value: 3 };
              throw new Error();
            }
            if (
              item.CINPUT_TYPE_EDIT == "NUMB" &&
              item.CDEFAULT_VALUE_EDIT &&
              item.CDEFAULT_VALUE_EDIT.indexOf("$") == -1 &&
              isNaN(Number(item.CDEFAULT_VALUE_EDIT))
            ) {
              bool = 1;
              obj = { message: `第${index + 1}行默认值只能是数字`, value: 3 };
              throw new Error();
            }
          });
        } catch (error) {
          console.log(error);
        }
        if (bool == 1) {
          this.$message({
            message: obj.message,
            type: "error",
          });
          return;
        } else {
        }
      } else {
        this.$message({
          message: "模板中不存在项目",
          type: "error",
        });
        return;
      }
      this.isDisable = true;
      setTimeout(() => {
        this.isDisable = false;
      }, 2000);
      const arr = [];
      this.tableData1.forEach((item) => {
        if (!Object.keys(item).includes("CINPUT_TYPE")) {
          item.CINPUT_TYPE = item.CINPUT_TYPE_EDIT;
        }
        arr.push(item);
      });
      // console.log(arr);

      let data = {
        TempInfo: this.form,
        TempItems: arr,
      };
      CommitAuditTempVersionChange(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.loading = false;
          this.isDisable = false;
          this.GetAllTemp();
        } else {
          this.$message.error(res.data.Content);
        }
        this.getChangeModal = false;
        this.isDisable = false;
      });
    },
    // 模板管理列表接口
    GetAllTemp() {
      this.tableData = [];
      let data = {
        Workshop: this.workShop,
        Status: this.Status,
        Condition: this.name,
        PageIndex: this.pageParams.currentPage,
        PageSize: this.pageParams.pageSize,
      };
      GetAllTemp(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          //默认选中第一行
          this.tableData = res.data.Datas;
          //   console.log("tableData:", this.tableData);
          if (this.tableData.length > 0) {
            if (JSON.stringify(this.rowObj) == "{}") {
              this.$refs.xTable4.setCurrentRow(this.tableData[this.Index]);
              this.rowObj = this.tableData[0];
              this.updaterecords();
              this.GetSelectedWc(); //已选
            } else {
              this.$refs.xTable4.setCurrentRow(this.tableData[this.Index]);
              this.GetSelectedWc();
              this.updaterecords();
            }
          }

          this.pageParams.totalResult = res.data.TotalRows;
          this.loading = false;
        } else {
          this.$message.error(res.data.msg);
        }
        this.loading = false;
      });
    },

    //分页
    pageChange(val) {
      this.Index = 0;
      this.rowObj = {};
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.GetAllTemp();
    },

    //查询
    onSubmit() {
      this.loading = true;
      this.rowObj = {};
      this.GetAllTemp();
    },
  },
};
</script>
<style lang="scss">
// .vxe-body--row:hover{
//   cursor: pointer
// }
.MaintenanceTemplate {
  .midBtn {
    display: flex;
    justify-content: center;
    align-items: center;
    flex-direction: column;
    margin: 0 10px;
    width: 100px;

    .btn_right {
      margin-bottom: 13px;
      margin-left: 9px;
    }
  }

  .tempName {
    width: 100%;
    height: 30px;
    border-radius: 5px;
    line-height: 30px;
    background-color: #f4f4f5;
    padding-left: 5px;
    display: flex;
    align-items: center;
    padding-left: 10px;
  }

  padding: 5px 10px 0px 10px;
  background: #fff;

  //用表格高度去撑起
  .vxe-table--body-wrapper {
    height: calc(100vh - 265px);
  }

  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .vxe-body--column {
    // cursor: move;
    font-size: 12px;
  }

  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }

  .pmTemplate_main {
    display: flex;

    .pmTemplate_main_left {
      flex: 1;
    }

    .pmTemplate_main_right {
      margin-left: 5px;
      width: 450px;

      .vxe-table--body-wrapper {
        height: calc(100vh - 337px);
      }
      .first {
        .vxe-table--body-wrapper {
          height: calc(100vh - 370px);
        }
      }
    }
  }
}
</style>
