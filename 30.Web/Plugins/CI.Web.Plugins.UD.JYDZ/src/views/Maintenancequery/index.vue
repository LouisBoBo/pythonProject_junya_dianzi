<template>
  <div class="Maintenancequery">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex; flex-wrap: wrap">
          <div style="margin-bottom: 10px; width: 32%">
            <span>报修日期：</span>
            <el-date-picker
              style="width: calc(100% - 5em)"
              size="mini"
              v-model="dataValue"
              value-format="yyyy-MM-dd"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              align="right"
            ></el-date-picker>
          </div>
          <div
            style="
              margin-bottom: 10px;
              padding-left: 1em;
              box-sizing: border-box;
              width: 16%;
            "
          >
            <span>所属车间：</span>
            <el-select
              v-model="workShop"
              clearable
              placeholder="请选择车间"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option
                v-for="item in workShops"
                :key="item.Name"
                :label="item.Name"
                :value="item.Name"
              >
              </el-option>
            </el-select>
          </div>
          <div
            style="
              margin-bottom: 10px;
              width: 16%;
              padding-left: 1em;
              box-sizing: border-box;
            "
          >
            <span>维修类型：</span>
            <el-select
              v-model="faultType"
              clearable
              placeholder="请选择维修类型"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option label="设备设施" value="设备设施"> </el-option>
              <el-option label="厂房设施" value="厂房设施"> </el-option>
            </el-select>
          </div>
          <div
            style="
              margin-bottom: 10px;
              width: 16%;
              padding-left: 1em;
              box-sizing: border-box;
            "
          >
            <span>维修状态：</span>
            <el-select
              v-model="serviceStatus"
              clearable
              placeholder="请选择维修状态"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option
                v-for="item in options"
                :key="item.CDIC_CODE"
                :label="item.CDIC_NAME"
                :value="item.CDIC_CODE"
              >
              </el-option>
            </el-select>
          </div>
          <div
            style="
              margin-bottom: 10px;
              width: 16%;
              padding-left: 1em;
              box-sizing: border-box;
            "
          >
            <span>派工方式：</span>
            <el-select
              v-model="orderType"
              placeholder="请选择派工方式"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option label="全部" value="0"> </el-option>
              <el-option label="接单" value="1"> </el-option>
              <el-option label="指派" value="2"> </el-option>
            </el-select>
          </div>
          <div style="margin-bottom: 10px; width: 16%">
            <span>设备状态：</span>
            <el-select
              v-model="DeviceStatus"
              @change="
                (e) => {
                  StopReason = '0';
                }
              "
              clearable
              placeholder="请选择"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option label="全部" value=""> </el-option>
              <el-option label="停机" value="Y"> </el-option>
              <el-option label="未停机" value="N"> </el-option>
            </el-select>
          </div>
          <div
            style="
              margin-bottom: 10px;
              width: 16%;
              padding-left: 1em;
              box-sizing: border-box;
            "
          >
            <span>停机原因：</span>
            <el-select
              v-model="StopReason"
              clearable
              :disabled="DeviceStatus != 'Y'"
              placeholder="请选择"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option label="全部" value="0"> </el-option>
              <el-option label="设备故障" value="1"> </el-option>
              <el-option label="影响品质" value="2"> </el-option>
            </el-select>
          </div>

          <div
            style="
              margin-bottom: 10px;
              width: 16%;
              padding-left: 1em;
              box-sizing: border-box;
            "
          >
            <span>维修确认：</span>
            <el-select
              v-model="departmnt"
              clearable
              placeholder="请选择"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option label="全部" value="11"> </el-option>
              <el-option label="未确认" value="0"> </el-option>
              <el-option label="已解决" value="1"> </el-option>
              <el-option label="未解决" value="2"> </el-option>
            </el-select>
          </div>

          <div
            style="
              margin-bottom: 10px;
              width: 16%;
              padding-left: 1em;
              box-sizing: border-box;
            "
          >
            <span>接单超时：</span>
            <el-select
              v-model="AccpOverTimeStatus"
              placeholder="是否接单超时"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option label="全部" value="2"> </el-option>
              <el-option label="未超时" value="0"> </el-option>
              <el-option label="超时" value="1"> </el-option>
            </el-select>
          </div>
          <div
            style="
              margin-bottom: 10px;
              width: 16%;
              padding-left: 1em;
              box-sizing: border-box;
            "
          >
            <span>确认超时：</span>
            <el-select
              v-model="ConfOverTimeStatus"
              placeholder="是否确认超时"
              size="mini"
              style="width: calc(100% - 5em)"
            >
              <el-option label="全部" value="2"> </el-option>
              <el-option label="未超时" value="0"> </el-option>
              <el-option label="超时" value="1"> </el-option>
            </el-select>
          </div>

          <div style="margin-bottom: 10px; width: 16%; padding-left: 1em">
            <span>关键字：</span>
            <el-input
              v-model="condition"
              clearable
              size="mini"
              style="width: calc(100% - 6em)"
              placeholder="请输入关键字"
            ></el-input>
          </div>

          <div style="display: flex; margin-bottom: 10px">
            <vxe-button
              size="mini"
              status="primary"
              content="查询"
              icon="el-icon-search"
              @click="queryButton"
            ></vxe-button>

            <vxe-button
              status="info"
              content="重置"
              icon="el-icon-refresh-right"
              @click="reset"
              size="mini"
            ></vxe-button>

            <vxe-button
              size="mini"
              icon="el-icon-upload"
              @click="exportAllDataEvent"
              >导出</vxe-button
            >
          </div>
        </div>
      </template>
    </vxe-toolbar>
    <!-- :row-class-name="rowClassName" -->
    <vxe-table
      :loading="loading"
      border
      align="center"
      ref="xTable"
      show-overflow
      :data="tableData"
      :export-config="{}"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
    >
      <vxe-column sortable type="seq" width="55" title="序号"></vxe-column>
      <vxe-column
        sortable
        field="CREPAIR_CODE_JOIN"
        width="180"
        title="维修单号"
      >
        <template #default="{ row }">
          <span style="color: red" v-if="row.CIS_OVERTIME_ACCP == 1">
            {{ row.CREPAIR_CODE_JOIN }}
          </span>
          <span v-else>
            {{ row.CREPAIR_CODE_JOIN }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="REPAIR_TYPE"
        width="100"
        title="维修类型"
      ></vxe-column>
      <vxe-column
        sortable
        field="CSTATION_NAME"
        width="80"
        title="车间"
      ></vxe-column>
      <vxe-column
        sortable
        field="CWC_NAME"
        width="160"
        title="设备名称"
      ></vxe-column>
      <vxe-column
        sortable
        field="CWC_NO"
        width="160"
        title="设备编号"
      ></vxe-column>
      <vxe-column sortable field="CCLOSE_ISCLOSE" width="100" title="设备状态">
        <template #default="{ row }">
          <span v-if="row.CCLOSE_ISCLOSE === 'N'">
            {{ "未停机" }}
          </span>
          <span style="color: red" v-else-if="row.CCLOSE_ISCLOSE === 'Y'">
            {{
              `停机[${
                row.CSTOP_REASON == 1
                  ? "设备故障"
                  : row.CSTOP_REASON == 2
                  ? "影响品质"
                  : ""
              }]`
            }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CSTATUS_NAME"
        width="100"
        title="维修状态"
      ></vxe-column>
      <vxe-column sortable field="CCONFIRM_RESULT" width="100" title="维修确认">
        <template #default="{ row }">
          <span v-if="row.CCONFIRM_RESULT === 0">
            {{ "未确认" }}
          </span>
          <span v-else-if="row.CCONFIRM_RESULT === 1">
            {{ "已解决" }}
          </span>
          <span v-else-if="row.CCONFIRM_RESULT === 2">
            {{ "未解决" }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CAPPLY_MAN_NAME"
        width="100"
        title="报修人"
      ></vxe-column>
      <vxe-column
        sortable
        field="CAPPLY_DATE"
        width="160"
        title="报修时间"
      ></vxe-column>
      <vxe-column
        sortable
        field="CIS_URGENT_ZH"
        width="70"
        title="紧急"
      ></vxe-column>
      <vxe-column
        sortable
        field="CIS_PRODUCT_ZH"
        width="100"
        title="影响生产"
      ></vxe-column>
      <vxe-column
        sortable
        field="CIS_OVERTIME_ACCP"
        width="100"
        title="接单超时"
      >
        <template #default="{ row }">
          <span style="color: red" v-if="row.CIS_OVERTIME_ACCP == 1">
            {{ "是" }}
          </span>
          <span v-else>
            {{ "否" }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CTIMING_START"
        width="160"
        title="计时开始时间"
      >
      </vxe-column>
      <vxe-column sortable field="CERROR_DESC" width="200" title="故障描述">
      </vxe-column>
      <vxe-column
        sortable
        field="CSTART_REPAIR_DATE"
        width="160"
        title="维修开始时间"
      ></vxe-column>
      <vxe-column
        sortable
        field="CEND_REPAIR_DATE"
        width="160"
        title="维修完成时间"
      ></vxe-column>
      <vxe-column
        sortable
        field="CIS_WAIT_MATERIAL"
        width="120"
        title="备料/外发"
      >
        <template #default="{ row }">
          <span v-if="row.CIS_WAIT_MATERIAL == 0">
            {{ "不需要" }}
          </span>
          <span v-else-if="row.CIS_WAIT_MATERIAL == 1">
            {{ "需要" }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CWAIT_MATERIAL_DATE"
        width="160"
        title="备料/外发开始时间"
      ></vxe-column>
      <vxe-column
        sortable
        field="CMATERIAL_PREP_FINI_TIME"
        width="160"
        title="备料/外发结束时间"
      ></vxe-column>
      <vxe-column sortable field="CACCEPT_MODE" width="100" title="派工方式">
        <template #default="{ row }">
          {{ row.CACCEPT_MODE == "1" ? "接单" : "指派" }}
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CASSIGNMENT_DATE"
        width="160"
        title="指派时间"
      ></vxe-column>
      <vxe-column
        sortable
        field="CASSIGNMENT_MAN_NAME"
        width="89"
        title="派工人"
      ></vxe-column>
      <vxe-column
        sortable
        field="CREPAIR_MAN_PRE_NAME"
        width="120"
        title="指派维修人"
      ></vxe-column>
      <vxe-column
        sortable
        field="CREPAIR_MAN_NAME"
        width="89"
        title="维修人"
      ></vxe-column>
      <vxe-column
        sortable
        field="CREPAIR_DESC"
        width="160"
        title="维修说明"
      ></vxe-column>
      <vxe-column
        sortable
        field="CREPAIR_MATERIAL"
        width="160"
        title="物料消耗"
      ></vxe-column>
      <vxe-column
        sortable
        field="CCLOSE_MAN_NAME"
        width="100"
        title="确认人"
      ></vxe-column>
      <vxe-column
        sortable
        field="CCLOSE_DATE"
        width="160"
        title="确认时间"
      ></vxe-column>

      <vxe-column
        sortable
        field="CSCORE"
        width="100"
        title="维修评分"
      ></vxe-column>
      <vxe-column
        sortable
        field="CREMARK"
        width="200"
        title="备注"
      ></vxe-column>
      <vxe-column
        sortable
        field="CEND_REPAIR_DATE1"
        width="160"
        title="维修总时长"
      >
        <template #default="{ row }">
          <span>
            {{
              row.CEND_REPAIR_DATE
                ? calculateDuration(row.CTIMING_START, row.CEND_REPAIR_DATE)
                : "维修中"
            }}
          </span>
        </template>
      </vxe-column>
      <vxe-column sortable field="REPAIR_TIME1" width="160" title="维修时长">
        <template #default="{ row }">
          <span>
            {{
              row.CEND_REPAIR_DATE
                ? row.CIS_WAIT_MATERIAL == 1
                  ? calculateMaintenanceDuration(
                      row.CTIMING_START,
                      row.CWAIT_MATERIAL_DATE,
                      row.CMATERIAL_PREP_FINI_TIME,
                      row.CEND_REPAIR_DATE
                    )
                  : calculateDuration(row.CTIMING_START, row.CEND_REPAIR_DATE)
                : "维修中"
            }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="WAIT_OUT_TIME"
        width="160"
        title="待料/外发时长"
      >
        <template #default="{ row }">
          <span>
            {{
              row.CIS_WAIT_MATERIAL == 1
                ? row.CMATERIAL_PREP_FINI_TIME
                  ? calculateDuration(
                      row.CWAIT_MATERIAL_DATE,
                      row.CMATERIAL_PREP_FINI_TIME
                    )
                  : "待料/外发中"
                : "无"
            }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="CEND_REPAIR_DATE1_MIN"
        width="150"
        title="维修总时长(分钟)"
      >
        <template #default="{ row }">
          <span>
            {{
              row.CEND_REPAIR_DATE
                ? calculateMaintenanceMinutes1(
                    row.CTIMING_START,
                    row.CEND_REPAIR_DATE
                  )
                : "维修中"
            }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="REPAIR_TIME1_MIN"
        width="140"
        title="维修时长(分钟)"
      >
        <template #default="{ row }">
          <span>
            {{
              row.CEND_REPAIR_DATE
                ? row.CIS_WAIT_MATERIAL == 1
                  ? calculateMaintenanceMinutes(
                      row.CTIMING_START,
                      row.CWAIT_MATERIAL_DATE,
                      row.CMATERIAL_PREP_FINI_TIME,
                      row.CEND_REPAIR_DATE
                    )
                  : calculateMaintenanceMinutes1(
                      row.CTIMING_START,
                      row.CEND_REPAIR_DATE
                    )
                : "维修中"
            }}
          </span>
        </template>
      </vxe-column>
      <vxe-column
        sortable
        field="WAIT_OUT_TIME_MIN"
        width="170"
        title="待料/外发时长(分钟)"
      >
        <template #default="{ row }">
          <span>
            {{
              row.CIS_WAIT_MATERIAL == 1
                ? row.CMATERIAL_PREP_FINI_TIME
                  ? calculateMaintenanceMinutes1(
                      row.CWAIT_MATERIAL_DATE,
                      row.CMATERIAL_PREP_FINI_TIME
                    )
                  : "待料/外发中"
                : "无"
            }}
          </span>
        </template>
      </vxe-column>
      <vxe-column sortable width="120" title="操作" fixed="right">
        <template #default="{ row }">
          <!-- <el-button type="text" @click="viewImage(row)">{{
            row.ImageList ? "查看图片" : ""
          }}</el-button> -->
          <el-button type="text" @click="viewDetails(row)">查看详情</el-button>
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

    <!-- 图片弹窗 -->
    <vxe-modal
      title="查看图片详情"
      v-model="showImgeModal"
      width="800"
      height="600"
    >
      <template #default>
        <div style="display: flex; flex: 1 1 auto; flex-wrap: wrap">
          <el-image
            style="width: 100%; min-width: 50%; margin-right: 10px"
            v-for="item in imageValue"
            :src="item.CIMAGE_PATH"
            :preview-src-list="imageValue.map((item) => item.CIMAGE_PATH)"
          >
          </el-image>
        </div>
      </template>
    </vxe-modal>
    <!-- 弹窗 -->
    <vxe-modal
      v-model="showModal"
      v-if="showModal"
      show-zoom
      size="mini"
      showFooter
      width="920"
      height="90%"
      :title="title"
    >
      <template #default>
        <div>
          <vxe-form
            :data="ruleForm"
            ref="ruleForm"
            :span="12"
            title-width="100"
          >
            <vxe-form-item
              title=""
              :span="24"
              title-width="0"
              :item-render="{}"
            >
              <template #default="{ data }">
                <div
                  style="
                    width: 100%;
                    background-color: #dcdfe6;
                    text-align: center;
                    font-size: 16px;
                    font-weight: bold;
                    padding: 5px 0;
                  "
                >
                  维修申请单
                </div>
              </template>
            </vxe-form-item>
            <vxe-form-item title="类型:" :span="12" :item-render="{}">
              <template #default="{ data }">
                <span style="color: #409eff">{{ ruleForm.REPAIR_TYPE }}</span
                >&ensp;&ensp;{{ ruleForm.CREPAIR_CODE_JOIN }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="设备状态:" :span="12" :item-render="{}">
              <template #default="{ data }">
                <span v-if="record.CCLOSE_ISCLOSE == 'N'">
                  {{ "未停机" }}
                </span>
                <span
                  style="color: red"
                  v-else-if="record.CCLOSE_ISCLOSE == 'Y'"
                >
                  {{
                    `停机[${
                      record.CSTOP_REASON == 1
                        ? "设备故障"
                        : record.CSTOP_REASON == 2
                        ? "影响品质"
                        : ""
                    }]`
                  }}
                </span>
              </template>
            </vxe-form-item>
            <vxe-form-item title="申请时间:" :span="12" :item-render="{}">
              <template #default="{ data }">
                {{ ruleForm.CAPPLY_DATE }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="申请人:" :span="12" :item-render="{}">
              <template #default="{ data }">
                {{ record.CAPPLY_MAN_NAME }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="设备编号:" :span="12" :item-render="{}">
              <template #default="{ data }">
                {{ record.CWC_NO }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="车间设备:" :span="12" :item-render="{}">
              <template #default="{ data }">
                {{ ruleForm.CSTATION_NAME }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="是否紧急:"
              field="CQTY_IN"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ ruleForm.CIS_URGENT_ZH }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="是否影响生产:"
              field="CQTY_IN"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ ruleForm.CIS_PRODUCT_ZH }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="故障描述:"
              field="CQTY_IN"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ ruleForm.CERROR_DESC }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="图片:"
              :span="24"
              :item-render="{}"
              v-if="imageValue"
            >
              <template #default="{ data }">
                <div style="display: flex; flex: 0 0 auto; flex-wrap: wrap">
                  <template v-for="item in imageValue">
                    <el-image
                      style="width: 50px; height: 50px; margin-right: 10px"
                      :src="item.CIMAGE_PATH"
                      :key="item.CIMAGE_PATH"
                      v-if="item.CTYPE == 1"
                      :preview-src-list="
                        imageValue.map((item) => item.CIMAGE_PATH)
                      "
                    >
                    </el-image>
                  </template>
                </div>
              </template>
            </vxe-form-item>

            <vxe-form-item
              title=""
              :span="24"
              title-width="0"
              :item-render="{}"
            >
              <template #default="{ data }">
                <div
                  style="
                    width: 100%;
                    background-color: #dcdfe6;
                    text-align: center;
                    font-size: 16px;
                    font-weight: bold;
                    padding: 5px 0;
                  "
                >
                  维修信息
                </div>
              </template>
            </vxe-form-item>
            <vxe-form-item title="派工时间:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{ ruleForm.CASSIGNMENT_DATE }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="派工人:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{ record.CASSIGNMENT_MAN_NAME }}&nbsp;&nbsp;<span
                  style="color: red"
                  v-if="ruleForm.CASSIGNMENT_DATE"
                  >{{ record.CACCEPT_MODE == "1" ? "接单" : "指派" }}</span
                >
              </template>
            </vxe-form-item>
            <vxe-form-item title="时长:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{
                  ruleForm.CASSIGNMENT_DATE
                    ? calculateDuration(
                        ruleForm.CAPPLY_DATE,
                        ruleForm.CASSIGNMENT_DATE
                      )
                    : "申请中"
                }}
                <!-- {{ ruleForm.CASSIGNMENT_MAN_NAME }} -->
              </template>
            </vxe-form-item>
            <vxe-form-item title="接单时间:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{ record.CACCEPT_MODE == "1" ? record.CASSIGNMENT_DATE : "" }}
                <!-- {{ ruleForm.CASSIGNMENT_MAN_NAME }} -->
              </template>
            </vxe-form-item>
            <vxe-form-item title="接单人:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{
                  record.CACCEPT_MODE == "1" ? record.CASSIGNMENT_MAN_NAME : ""
                }}
                <!-- {{ ruleForm.CASSIGNMENT_MAN_NAME }} -->
              </template>
            </vxe-form-item>
            <vxe-form-item title="时长:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{
                  record.CACCEPT_MODE == "1"
                    ? ruleForm.CASSIGNMENT_DATE
                      ? calculateDuration(
                          ruleForm.CAPPLY_DATE,
                          ruleForm.CSTART_REPAIR_DATE
                        )
                      : "申请中"
                    : ""
                }}

                <!-- {{ ruleForm.CASSIGNMENT_MAN_NAME }} -->
              </template>
            </vxe-form-item>

            <vxe-form-item title="接单超时:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{ record.CIS_OVERTIME_ACCP == "1" ? "是" : "否" }}
                <!-- {{ ruleForm.CASSIGNMENT_MAN_NAME }} -->
              </template>
            </vxe-form-item>

            <vxe-form-item title="计时开始时间:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{ record.CTIMING_START }}
                <!-- {{ ruleForm.CASSIGNMENT_MAN_NAME }} -->
              </template>
            </vxe-form-item>

            <vxe-form-item title="超时时长:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{
                  record.CIS_OVERTIME_ACCP == "1"
                    ? calculateDuration(
                        ruleForm.CAPPLY_DATE,
                        moment(
                          record.CASSIGNMENT_DATE,
                          "YYYY-MM-DD HH:mm:ss"
                        ).subtract(15, "minutes")
                      )
                    : ""
                }}
                <!-- {{ ruleForm.CASSIGNMENT_MAN_NAME }} -->
              </template>
            </vxe-form-item>

            <vxe-form-item title="维修时间:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{ record.CSTART_REPAIR_DATE }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="维修人:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{ record.CREPAIR_MAN_NAME }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="时长:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{
                  ruleForm.CEND_REPAIR_DATE
                    ? calculateDuration(
                        ruleForm.CSTART_REPAIR_DATE,
                        ruleForm.CEND_REPAIR_DATE
                      )
                    : ""
                }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="维修状态:" :span="8" :item-render="{}">
              <template #default="{ data }">
                <span style="font-weight: bold; color: red">
                  {{ ruleForm.CSTATUS_NAME }}
                </span>
              </template>
            </vxe-form-item>
            <vxe-form-item title="完成时间:" :span="8" :item-render="{}">
              <template #default="{ data }">
                <span style="color: red">{{ ruleForm.CEND_REPAIR_DATE }}</span>
              </template>
            </vxe-form-item>
            <vxe-form-item title="维修时长:" :span="6" :item-render="{}">
              <template #default="{ data }">
                {{
                  ruleForm.CCONFIRM_RESULT == 1
                    ? calculateDuration(
                        ruleForm.CTIMING_START,
                        ruleForm.CEND_REPAIR_DATE
                      )
                    : calculateDuration(ruleForm.CTIMING_START, moment())
                }}
                <!-- <span style="color: red;" >{{ ruleForm.CCLOSE_MAN_NAME }}</span> -->
              </template>
            </vxe-form-item>
            <vxe-form-item title="是否确认:" :span="6" :item-render="{}">
              <template #default="{ data }">
                <span style="color: red"
                  >{{
                    ruleForm.CCONFIRM_RESULT == 0
                      ? "未确认"
                      : ruleForm.CCONFIRM_RESULT == 1
                      ? "已解决"
                      : ruleForm.CCONFIRM_RESULT == 2
                      ? "未解决"
                      : ""
                  }}
                </span>
                <span style="font-weight: bold; color: #000">
                  &nbsp;&nbsp;{{ ruleForm.CCLOSE_MAN_NAME }}
                </span>
              </template>
            </vxe-form-item>
            <vxe-form-item title="确认时间:" :span="6" :item-render="{}">
              <template #default="{ data }">
                <span style="color: red">{{ ruleForm.CCLOSE_DATE }}</span>
              </template>
            </vxe-form-item>
            <vxe-form-item title="总时长:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{
                  record.CSTATUS_NAME == "驳回"
                    ? "已驳回"
                    : ruleForm.CEND_REPAIR_DATE
                    ? calculateDuration(
                        ruleForm.CAPPLY_DATE,
                        ruleForm.CEND_REPAIR_DATE
                      )
                    : ""
                }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="评分:" :span="6" :item-render="{}">
              <template #default="{ data }">
                <span style="color: red">{{ ruleForm.CSCORE }}</span>
              </template>
            </vxe-form-item>

            <vxe-form-item title="确认说明:" :span="24" :item-render="{}">
              <template #default="{ data }">
                <span style="color: red">{{ ruleForm.CREMARK_CLOSE }}</span>
              </template>
            </vxe-form-item>

            <vxe-form-item title="故障原因:" :span="24" :item-render="{}">
              <template #default="{ data }">
                {{ ruleForm.CCAUSE }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="解决办法:"
              field="CQTY_OUT"
              :span="24"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ ruleForm.CREPAIR_DESC }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="维修备注:"
              field="CQTY_OUT"
              :span="24"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ ruleForm.CREMARK }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="更换配件:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{
                  ruleForm.MaterialList?.length > 0 ||
                  ruleForm.CWAIT_MATERIAL_DATE?.length > 0
                    ? "需要"
                    : "不需要"
                }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="备料/外发开始时间:"
              :span="8"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ ruleForm.CWAIT_MATERIAL_DATE }}
              </template>
            </vxe-form-item>
            <vxe-form-item title="时长:" :span="8" :item-render="{}">
              <template #default="{ data }">
                {{
                  ruleForm.CWAIT_MATERIAL_DATE
                    ? ruleForm.CSTART_REPAIR_DATE
                      ? calculateDuration(
                          ruleForm.CWAIT_MATERIAL_DATE,
                          ruleForm.CSTART_REPAIR_DATE
                        )
                      : "备料/外发中"
                    : ""
                }}
              </template>
            </vxe-form-item>

            <vxe-form-item
              title=""
              v-if="ruleForm.MaterialList?.length > 0"
              :span="24"
              :item-render="{}"
              style="width: 100%"
            >
              <template #default="{ data }">
                <div style="width: 100%" class="vxetable">
                  <vxe-table
                    border
                    show-overflow
                    :data="ruleForm.MaterialList"
                    :export-config="{}"
                    resizable
                    :row-config="{ isHover: true, isCurrent: true }"
                  >
                    <vxe-column
                      sortable
                      type="seq"
                      width="55"
                      title="序号"
                    ></vxe-column>
                    <vxe-column
                      sortable
                      field="CMATERIAL_NAME"
                      min-width="160"
                      title="名称"
                    ></vxe-column>
                    <vxe-column
                      sortable
                      field="CMATERIAL_SPEC"
                      min-width="160"
                      title="规格"
                    ></vxe-column>
                    <vxe-column
                      sortable
                      field="CQTY"
                      width="80"
                      title="数量"
                    ></vxe-column>
                  </vxe-table>
                </div>
              </template>
            </vxe-form-item>

            <vxe-form-item
              title=""
              :span="24"
              v-if="ruleForm.RepairManList?.length > 1"
              title-width="0"
              :item-render="{}"
            >
              <template #default="{ data }">
                <div
                  style="
                    width: 100%;
                    background-color: #dcdfe6;
                    text-align: center;
                    font-size: 16px;
                    font-weight: bold;
                    padding: 5px 0;
                  "
                >
                  维修人员
                </div>
              </template>
            </vxe-form-item>
            <vxe-form-item
              title=""
              v-if="ruleForm.RepairManList?.length > 1"
              :span="24"
              :item-render="{}"
            >
              <template #default="{ data }">
                <div style="width: 100%">
                  <vxe-table
                    border
                    show-overflow
                    class="vxetable"
                    :data="ruleForm.RepairManList"
                    :export-config="{}"
                    resizable
                    :row-config="{ isHover: true, isCurrent: true }"
                  >
                    <vxe-column
                      sortable
                      type="seq"
                      width="55"
                      title="序号"
                    ></vxe-column>
                    <vxe-column
                      sortable
                      field="CREPAIR_MAN_NAME_PRE"
                      min-width="160"
                      title="维修人"
                    ></vxe-column>
                    <vxe-column
                      sortable
                      field="CSTART_TIME"
                      min-width="160"
                      title="开始时间"
                    ></vxe-column>
                    <vxe-column
                      sortable
                      field="CEND_TIME"
                      min-width="160"
                      title="结束时间"
                    ></vxe-column>
                    <vxe-column sortable field="" width="120" title="时长">
                      <template #default="{ row }">
                        {{
                          row.CEND_TIME
                            ? calculateDuration(row.CSTART_TIME, row.CEND_TIME)
                            : "维修中"
                        }}
                      </template>
                    </vxe-column>
                  </vxe-table>
                </div>
              </template>
            </vxe-form-item>

            <vxe-form-item
              title="图片:"
              field="CQTY_OUT"
              :span="24"
              :item-render="{}"
            >
              <template #default="{ data }">
                <div style="display: flex; flex: 0 0 auto; flex-wrap: wrap">
                  <template v-for="item in imageValue">
                    <el-image
                      style="width: 50px; height: 50px; margin-right: 10px"
                      :src="item.CIMAGE_PATH"
                      :key="item.CIMAGE_PATH"
                      v-if="item.CTYPE == 2"
                      :preview-src-list="
                        imageValue.map((item) => item.CIMAGE_PATH)
                      "
                    >
                    </el-image>
                  </template>
                </div>
              </template>
            </vxe-form-item>
          </vxe-form>
        </div>
      </template>
      <template #footer>
        <div style="text-align: right; margin-top: 10px; margin-right: 20px">
          <vxe-button type="reset" @click="cancel" style="text-align: right"
            >关闭</vxe-button
          >
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetWorkShop,
  GetRepairDatas,
  GetErrorCode,
  GetRepairStatus,
  GetRepairDetail,
} from "./Api";

import moment from "moment";
export default {
  name: "Maintenancequery",
  components: {},
  data() {
    return {
      loading: true,
      moment: moment,
      showModal: false,
      condition: "",
      title: "",
      dataValue: [new Date(), new Date()],
      dataValue1: null,
      tableData: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      record: {},
      ruleForm: {},
      departmnt: "11",
      serviceStatus: "", //维修状态
      DeviceStatus: "", // 设备状态 Y：停机 N：未停机
      AccpOverTimeStatus: "", // 接单超时状态 2：所有 1：超时 0：未超时
      ConfOverTimeStatus: "", // 确认超时状态 2：所有 1：超时 0：未超时
      StopReason: "0", //停机原因:1:设备故障 2:影响品质
      options: [], //维修下拉框
      faultType: "", //维修类型
      CCLOSE_ISCLOSE: "", //
      orderType: "0", //接单类型
      faultDatas: [],
      workShops: [], //下拉车间
      workShop: "", //选择车间
      showImgeModal: false,
      imageValue: [],
    };
  },

  created() {},
  mounted() {
    this.GetWorkShop();
    this.getTime();
    this.getList();
    this.GetRepairStatus();
    this.GetErrorCode();
  },
  methods: {
    viewImage(row) {
      this.imageValue = row.ImageList.map((item) => ({
        CIMAGE_PATH: location.origin + "/" + item.CIMAGE_PATH,
        CID: item.CID,
      }));
      this.showImgeModal = true;
    },
    viewDetails(row) {
      this.title = "查看详情";
      let ImageList = row.ImageList || [];
      this.imageValue = ImageList.map((item) => ({
        CIMAGE_PATH: location.origin + "/" + item.CIMAGE_PATH,
        CID: item.CID,
        CTYPE: item.CTYPE,
      }));
      this.record = JSON.parse(JSON.stringify(row));
      this.showModal = true;
      GetRepairDetail({ id: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.ruleForm = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    cancel() {
      this.ruleForm = {};
      this.showModal = false;
    },

    // 获取车间信息下拉
    GetWorkShop() {
      GetWorkShop("").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workShops = res.data.Datas;
        }
      });
    },
    // 获取维修类型下拉
    GetErrorCode() {
      GetErrorCode().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.faultDatas = res.data.Datas;
        }
      });
    },

    // 获取维修状态下拉框
    GetRepairStatus() {
      GetRepairStatus().then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas;
        }
      });
    },

    setTime(value) {
      // 将日期字符串转换为日期对象
      var date = new Date(value);
      // 获取年、月、日、小时、分钟、秒
      var year = date.getFullYear();
      var month = ("0" + (date.getMonth() + 1)).slice(-2);
      var day = ("0" + date.getDate()).slice(-2);
      var hours = ("0" + date.getHours()).slice(-2);
      var minutes = ("0" + date.getMinutes()).slice(-2);
      var seconds = ("0" + date.getSeconds()).slice(-2);
      // 拼接成想要的格式
      var formattedDate = year + "-" + month + "-" + day;
      return formattedDate;
    },
    setTime1(value) {
      // 将日期字符串转换为日期对象
      var date = new Date(value);
      // 获取年、月、日、小时、分钟、秒
      var year = date.getFullYear();
      var month = ("0" + (date.getMonth() + 1)).slice(-2);
      var day = ("0" + date.getDate()).slice(-2);
      var hours = ("0" + date.getHours()).slice(-2);
      var minutes = ("0" + date.getMinutes()).slice(-2);
      var seconds = ("0" + date.getSeconds()).slice(-2);
      // 拼接成想要的格式
      var formattedDate =
        year +
        "-" +
        month +
        "-" +
        day +
        " " +
        hours +
        ":" +
        minutes +
        ":" +
        seconds;
      return formattedDate;
    },
    getTime() {
      // 获取当前日期和时间
      var currentDate = new Date();

      // 获取当前日期的时间戳（以毫秒为单位）
      var currentTimestamp = currentDate.getTime();

      // 计算一周前的时间戳（7天前）
      var oneWeekAgoTimestamp = currentTimestamp - 7 * 24 * 60 * 60 * 1000;

      // 使用计算出的时间戳创建开始日期和结束日期的 Date 对象
      var startDate = new Date(oneWeekAgoTimestamp);
      var endDate = currentDate;

      // 设置开始日期的时分秒为当前时间的时分秒
      startDate.setHours(currentDate.getHours());
      startDate.setMinutes(currentDate.getMinutes());
      startDate.setSeconds(currentDate.getSeconds());

      // 设置结束日期的时分秒为当前时间的时分秒
      endDate.setHours(currentDate.getHours());
      endDate.setMinutes(currentDate.getMinutes());
      endDate.setSeconds(currentDate.getSeconds());

      this.dataValue = [this.setTime(startDate), this.setTime(endDate)];
      this.dataValue1 = this.setTime1(endDate);
      console.log("dataValue1:", this.dataValue1);
    },
    getList() {
      const params = {
        SDate: this.dataValue[0] || "",
        EDate: this.dataValue[1] || "",
        PageSize: this.pageParams.pageSize,
        PageIndex: this.pageParams.currentPage,
        SearchKey: this.condition, //查询关键字
        RepairType: this.faultType, // 维修类型（厂房设施/设备设施）
        DeviceStatus: this.DeviceStatus, // 设备状态 Y：停机 N：未停机
        AssignMode: this.orderType, // 派工方式 1：接单 2：派工 0:所有
        AccpOverTimeStatus: this.AccpOverTimeStatus || 2, // 接单超时状态 2：所有 1：超时 0：未超时
        ConfOverTimeStatus: this.ConfOverTimeStatus || 2, // 确认超时状态 2：所有 1：超时 0：未超时
        StopReason: this.StopReason || 0, //停机原因:1:设备故障 2:影响品质
        ConfirmResult: this.departmnt || "11", //维修确认
        Workshop: this.workShop, //车间
        RepairStatus: this.serviceStatus, //维修状态
      };
      GetRepairDatas(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;

          this.loading = false;
        } else {
          this.loading = false;
          this.$message.error(res.data.Content);
        }
      });
    },
    calculateDuration(date1, date2) {
      const startDate = moment(date1, "YYYY-MM-DD HH:mm:ss");
      const endDate = moment(date2, "YYYY-MM-DD HH:mm:ss");

      const diffYears = endDate.diff(startDate, "years");
      const diffMonths = endDate.diff(startDate, "months");
      const diffDays = endDate.diff(startDate, "days");
      const diffHours = endDate.diff(startDate, "hours");
      const diffMinutes = endDate.diff(startDate, "minutes");
      const diffSeconds = endDate.diff(startDate, "seconds");

      let years = 0;
      let months = 0;
      let days = 0;
      let hours = 0;
      let minutes = 0;
      let seconds = 0;

      // 调整月份和天数，因为moment.js的diff方法可能会返回负数
      if (diffYears > 0) {
        years = diffYears;
        months = diffMonths % 12;
        days = diffDays % 30; // 简化处理，实际月份天数可能不同
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffMonths > 0) {
        months = diffMonths;
        days = diffDays % 30; // 简化处理
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffDays > 0) {
        days = diffDays;
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffHours > 0) {
        hours = diffHours;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffMinutes > 0) {
        minutes = diffMinutes;
        seconds = diffSeconds % 60;
      } else {
        seconds = diffSeconds;
      }

      // 构建输出字符串
      let output = "";
      if (years > 0) {
        output += `${years}年`;
      }
      if (months > 0) {
        output += `${months}月`;
      }
      if (days > 0) {
        output += `${days}天`;
      }
      if (hours > 0) {
        output += `${hours}小时`;
      }
      if (minutes > 0) {
        output += `${minutes}分钟`;
      }
      if (seconds > 0) {
        output += `${seconds}秒`;
      }
      return output || "0秒";
    },
    calculateMaintenanceMinutes(
      timingStart,
      preparationStart,
      preparationEnd,
      maintenanceEnd
    ) {
      // 转换为moment对象
      const formatDate = (dateStr) => moment(dateStr, "YYYY-M-D HH:mm:ss");

      const ts = formatDate(timingStart);
      const ps = formatDate(preparationStart);
      const pe = formatDate(preparationEnd);
      const me = formatDate(maintenanceEnd);

      // 验证时间有效性
      if (!ts.isValid() || !ps.isValid() || !pe.isValid() || !me.isValid()) {
        return "无效时间格式";
      }

      // 计算各部分时间差（毫秒）
      const totalMaintenance = me.diff(ts); // 维修完成时间 - 计时开始时间
      const preparationTime = pe.diff(ps); // 备料完成时间 - 备料开始时间

      // 计算实际维修时长（毫秒）
      let actualMaintenance = totalMaintenance - preparationTime;

      // 处理负值情况
      if (actualMaintenance < 0) {
        return "0.00分钟 (备料时间超过总维修时间)";
      }

      // 将毫秒转换为分钟（不四舍五入，保留两位小数）
      const minutes = Math.floor(actualMaintenance / 60000);
      const seconds = Math.floor((actualMaintenance % 60000) / 1000);

      // 计算小数部分：秒数/60 -> 保留两位小数（不四舍五入）
      const decimalPart = seconds / 60;
      const decimalMinutes = parseFloat(
        `${minutes}.${Math.floor(decimalPart * 100)}`
      );

      // 使用固定小数位显示（保留两位小数）
      return decimalMinutes.toFixed(2);
    },
    calculateMaintenanceMinutes1(timingStart, maintenanceEnd) {
      // 转换为moment对象
      const formatDate = (dateStr) => moment(dateStr, "YYYY-M-D HH:mm:ss");

      const ts = formatDate(timingStart);
      const me = formatDate(maintenanceEnd);

      // 验证时间有效性
      if (!ts.isValid() || !me.isValid()) {
        return "无效时间格式";
      }

      // 计算各部分时间差（毫秒）
      const totalMaintenance = me.diff(ts); // 维修完成时间 - 计时开始时间

      // 计算实际维修时长（毫秒）
      let actualMaintenance = totalMaintenance;

      // 处理负值情况
      if (actualMaintenance < 0) {
        return "0.00分钟 (备料时间超过总维修时间)";
      }

      // 将毫秒转换为分钟（不四舍五入，保留两位小数）
      const minutes = Math.floor(actualMaintenance / 60000);
      const seconds = Math.floor((actualMaintenance % 60000) / 1000);

      // 计算小数部分：秒数/60 -> 保留两位小数（不四舍五入）
      const decimalPart = seconds / 60;
      const decimalMinutes = parseFloat(
        `${minutes}.${Math.floor(decimalPart * 100)}`
      );

      // 使用固定小数位显示（保留两位小数）
      return decimalMinutes.toFixed(2);
    },
    calculateMaintenanceDuration(
      timingStart,
      preparationStart,
      preparationEnd,
      maintenanceEnd
    ) {
      // 转换为moment对象
      const timingStartM = moment(timingStart, "YYYY-MM-DD HH:mm:ss");
      const preparationStartM = moment(preparationStart, "YYYY-MM-DD HH:mm:ss");
      const preparationEndM = moment(preparationEnd, "YYYY-MM-DD HH:mm:ss");
      const maintenanceEndM = moment(maintenanceEnd, "YYYY-MM-DD HH:mm:ss");

      // 计算各部分时长（毫秒）
      const maintenancePart = maintenanceEndM.diff(timingStartM);
      const preparationPart = preparationEndM.diff(preparationStartM);

      // 计算实际维修时长（毫秒）
      const actualMaintenanceDurationMs = maintenancePart - preparationPart;

      // 创建持续时间对象
      const duration = moment.duration(actualMaintenanceDurationMs);

      // 分解各个时间单位
      const years = Math.floor(duration.asYears());
      const months = Math.floor(duration.asMonths()) % 12;
      const days = Math.floor(duration.asDays()) % 30; // 简化处理，月份按30天计算
      const hours = duration.hours();
      const minutes = duration.minutes();
      const seconds = duration.seconds();

      // 构建输出字符串
      const parts = [];
      if (years > 0) parts.push(`${years}年`);
      if (months > 0) parts.push(`${months}月`);
      if (days > 0) parts.push(`${days}天`);
      if (hours > 0) parts.push(`${hours}小时`);
      if (minutes > 0) parts.push(`${minutes}分钟`);
      if (seconds > 0) parts.push(`${seconds}秒`);

      return parts.join("") || "0秒";
    },
    CSTATUS(value) {
      if (!value) {
        return "";
      }
      let object = {
        EAM_REPAIR_STATUS_CLOSE: "关闭",
        EAM_REPAIR_STATUS_COMPLETE: "完成",
        EAM_REPAIR_STATUS_ASSIGNMENT: "指派",
        EAM_REPAIR_STATUS_REJECT: "驳回",
        EAM_REPAIR_STATUS_REPAIR: "待派工",
        EAM_REPAIR_STATUS_WAITING: "待料中",
      };
      return object[value];
    },
    // 导出
    exportAllDataEvent() {
      const params = {
        SDate: this.dataValue[0] || "",
        EDate: this.dataValue[1] || "",
        PageIndex: this.pageParams.currentPage,
        SearchKey: this.condition, //查询关键字
        RepairType: this.faultType, // 维修类型（厂房设施/设备设施）
        DeviceStatus: this.DeviceStatus, // 设备状态 Y：停机 N：未停机
        AssignMode: this.orderType, // 派工方式 1：接单 2：派工 0:所有
        AccpOverTimeStatus: this.AccpOverTimeStatus || 2, // 接单超时状态 2：所有 1：超时 0：未超时
        ConfOverTimeStatus: this.ConfOverTimeStatus || 2, // 确认超时状态 2：所有 1：超时 0：未超时
        StopReason: this.StopReason || 0, //停机原因:1:设备故障 2:影响品质
        Workshop: this.workShop, //车间
        RepairStatus: this.serviceStatus, //维修状态
        ConfirmResult: this.departmnt || "11", //维修确认
        pageSize: this.pageParams.totalResult,
      };
      GetRepairDatas(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          setTimeout(() => {
            this.$refs.xTable.exportData({
              filename: "维修",
              type: "xlsx",
              isHeader: true,
              isFooter: true,
              data: res.data.Datas.map((item) => {
                if (item.CCLOSE_ISCLOSE === "N") {
                  item.CCLOSE_ISCLOSE = "未停机";
                } else {
                  item.CCLOSE_ISCLOSE =
                    "停机" +
                    `[${
                      item.CSTOP_REASON == 1
                        ? "设备故障"
                        : item.CSTOP_REASON == 2
                        ? "影响品质"
                        : ""
                    }]`;
                }
                if (item.CCONFIRM_RESULT == 0) {
                  item.CCONFIRM_RESULT = "未确认";
                }
                if (item.CCONFIRM_RESULT == 1) {
                  item.CCONFIRM_RESULT = "已解决";
                }
                if (item.CCONFIRM_RESULT == 2) {
                  item.CCONFIRM_RESULT = "未解决";
                }
                if (item.CIS_OVERTIME_ACCP == 1) {
                  item.CIS_OVERTIME_ACCP = "是";
                } else {
                  item.CIS_OVERTIME_ACCP = "否";
                }
                if (item.CIS_WAIT_MATERIAL == 1) {
                  item.CIS_WAIT_MATERIAL = "需要";
                } else {
                  item.CIS_WAIT_MATERIAL = "不需要";
                }
                if (item.CACCEPT_MODE == 1) {
                  item.CACCEPT_MODE = "接单";
                } else {
                  item.CACCEPT_MODE = "指派";
                }
                if (item.CSTATUS_NAME == "驳回") {
                  item.CEND_REPAIR_DATE = "已驳回";
                } else {
                  if (item.CEND_REPAIR_DATE) {
                    item.CEND_REPAIR_DATE1 = this.calculateDuration(
                      item.CTIMING_START,
                      item.CEND_REPAIR_DATE
                    );
                    item.CEND_REPAIR_DATE1_MIN =
                      this.calculateMaintenanceMinutes1(
                        item.CTIMING_START,
                        item.CEND_REPAIR_DATE
                      );
                  } else {
                    item.CEND_REPAIR_DATE1 = "维修中";
                    item.CEND_REPAIR_DATE1_MIN = "维修中";
                  }
                }
                if (item.CAPPLY_DATE == null) {
                  item.CTIMING_START1 = "未开始";
                } else {
                  if (item.CCONFIRM_RESULT == "已解决") {
                    item.CTIMING_START1 = this.calculateDuration(
                      item.CAPPLY_DATE,
                      item.CEND_REPAIR_DATE
                    );
                  } else {
                    item.CTIMING_START1 = this.calculateDuration(
                      item.CAPPLY_DATE,
                      moment()
                    );
                  }
                }
                if (item.CIS_WAIT_MATERIAL == "需要") {
                  //   console.log("12", item.CIS_WAIT_MATERIAL);
                  if (item.CMATERIAL_PREP_FINI_TIME) {
                    item.WAIT_OUT_TIME = this.calculateDuration(
                      item.CWAIT_MATERIAL_DATE,
                      item.CMATERIAL_PREP_FINI_TIME
                    );
                    item.WAIT_OUT_TIME_MIN = this.calculateMaintenanceMinutes1(
                      item.CWAIT_MATERIAL_DATE,
                      item.CMATERIAL_PREP_FINI_TIME
                    );
                  } else {
                    item.WAIT_OUT_TIME = "待料/外发中";
                    item.WAIT_OUT_TIME_MIN = "待料/外发中";
                  }
                } else {
                  item.WAIT_OUT_TIME = "无";
                  item.WAIT_OUT_TIME_MIN = "无";
                }
                if (item.CEND_REPAIR_DATE) {
                  //   console.log("11", item.CIS_WAIT_MATERIAL);
                  if (item.CIS_WAIT_MATERIAL == "需要") {
                    item.REPAIR_TIME1 = this.calculateMaintenanceDuration(
                      item.CTIMING_START,
                      item.CWAIT_MATERIAL_DATE,
                      item.CMATERIAL_PREP_FINI_TIME,
                      item.CEND_REPAIR_DATE
                    );
                    item.REPAIR_TIME1_MIN = this.calculateMaintenanceMinutes(
                      item.CTIMING_START,
                      item.CWAIT_MATERIAL_DATE,
                      item.CMATERIAL_PREP_FINI_TIME,
                      item.CEND_REPAIR_DATE
                    );
                    // console.log("22", item.REPAIR_TIME);
                  } else {
                    item.REPAIR_TIME1 = this.calculateDuration(
                      item.CTIMING_START,
                      item.CEND_REPAIR_DATE
                    );
                    item.REPAIR_TIME1_MIN = this.calculateMaintenanceMinutes1(
                      item.CTIMING_START,
                      item.CEND_REPAIR_DATE
                    );
                    // console.log("2", item.REPAIR_TIME);
                  }
                } else {
                  //   console.log("1", item.CEND_REPAIR_DATE);
                  item.REPAIR_TIME1 = "维修中";
                  item.REPAIR_TIME1_MIN = "维修中";
                }
                return item;
              }),
              columnFilterMethod: (row) => {
                if (row.$columnIndex == 0 || row.column.title == "操作") {
                  return false;
                }
                return true;
              },
            });
            this.loading = false;
          }, 100);
        } else {
          this.loading = false;
          this.$message.error(res.data.Content);
        }
      });
    },
    queryButton() {
      this.pageParams.currentPage = 1;
      this.getList();
    },
    reset() {
      this.condition = "";
      this.getTime();
      this.pageParams.currentPage = 1;
      this.getList();
    },
    pageChange(val) {
      console.log(val);
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      this.getList();
    },
    rowClassName({ row }) {
      console.log(row.CIS_OVERTIME_ACCP);
      if (row.CIS_OVERTIME_ACCP == 0) {
        console.log(row.CIS_OVERTIME_ACCP);
        return "row-green";
      }
      return null;
    },
  },
};
</script>
<style lang="scss" scoped>
.Maintenancequery {
  margin-top: 10px;
  height: calc(100vh - 140px);
  padding: 5px 10px 10px 10px;
  background: #fff;

  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 335px);
  }

  .vxetable {
    :deep(.vxe-table--body-wrapper) {
      height: auto !important;
    }
  }

  :deep(.vxe-form .vxe-form--item) {
    padding: 0 !important;
  }

  //用表格高度去撑起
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

  .red-row {
    color: red; // 设置红色背景
  }

  ::v-deep(.row-green) {
    // background-color: #187;
    color: red;
  }
}
</style>
