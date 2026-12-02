<template lang="">
  <div class="excelModal">
    <!-- v-if="showExcelModal" -->
    <vxe-modal
      v-if="showExcelModal"
      show-zoom
      resize
      fullscreen
      v-model="showExcelModal"
      @close="close('form')"
    >
      <template #title>
        <span>导入模板</span>
      </template>
      <template #default>
        <Input
          type="file"
          ref="excelRef"
          accept="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
          @change="onChange"
          class="excel"
          size="small"
          style="display: none"
        />

        <el-input
          size="small"
          style="width: 200px"
          v-model="filename"
          placeholder="请选择文件"
        />
        &nbsp; &nbsp; &nbsp;
        <el-button
          size="small"
          style="background: #409eff; color: #fff"
          slot="append"
          type="primary"
          @click="handleUpload"
        >
          选择并解析execl
        </el-button>

        <!-- <span style="color:red">*</span> -->
        <el-button
          size="small"
          style="margin-right: 50px"
          type="primary"
          @click="DownloadFile"
          >下载模板</el-button
        >

        <span style="color: #333">模板名称</span>
        <el-input
          size="small"
          placeholder="请输入模板名称"
          style="width: 200px; margin-left: 10px"
          v-model="CTEMPLATE_NAME"
        />&nbsp;&nbsp;&nbsp;
        <span style="color: red">*</span>

        <span style="color: #333">文件管控编号</span>
        <el-input
          size="small"
          placeholder="请输入文件管控编号"
          style="width: 200px; margin-left: 10px"
          v-model="CTEMP_VERSION"
        />&nbsp;&nbsp;&nbsp;
        <span style="color: red">*</span>

        <span style="color: #333">模板描述</span>
        <el-input
          size="small"
          placeholder="请输入模板描述"
          style="width: 200px; margin-left: 10px"
          v-model="CTEMPLATE_DESC"
        />&nbsp;&nbsp;&nbsp;
        <el-checkbox v-model="CNEED_PZCONFIRM">品质确认</el-checkbox>
        &nbsp;&nbsp;&nbsp;
        <el-checkbox v-model="CNEED_GY_CONFIRM">工艺确认</el-checkbox>
        <el-checkbox v-model="CTYPE">点检保养表</el-checkbox>

        <div style="padding-top: 10px">
          <vxe-table
            border
            resizable
            show-overflow
            ref="xTable"
            align="center"
            :data="excelData"
            :column-config="{ resizable: true }"
            :row-config="{ isHover: true }"
            :edit-config="{
              trigger: 'click',
              mode: 'cell',
              autoClear: 'onedit',
            }"
          >
            <vxe-column width="80" field="CSEQ" title="排序" :edit-render="{}">
              <template #edit="{ row }">
                <vxe-input type="text" transfer v-model="row.CSEQ"></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CSEQ }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              width="120"
              field="CITEM_NAME"
              title="项目名称"
              :edit-render="{}"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="text"
                  transfer
                  v-model="row.CITEM_NAME"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CITEM_NAME }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="100"
              field="CITEM_DESC"
              title="项目描述"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="text"
                  transfer
                  v-model="row.CITEM_DESC"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CITEM_DESC }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="100"
              field="CITEM_FREQ"
              title="项目频次"
            >
              <template #edit="{ row }">
                <vxe-input type="text" transfer v-model="row.CITEM_FREQ">
                  <i
                    slot="suffix"
                    class="el-input__icon el-icon-edit-outline"
                    @click="editFrequency(row)"
                  ></i
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CITEM_FREQ }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="100"
              field="CITEM_TAG"
              title="分组标签"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="text"
                  transfer
                  v-model="row.CITEM_TAG"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CITEM_TAG }}</span
                >
              </template>
            </vxe-column>

            <vxe-column :edit-render="{}" width="80" field="CUNIT" title="单位">
              <template #edit="{ row }">
                <vxe-input type="text" transfer v-model="row.CUNIT"></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CUNIT }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="100"
              field="CDEFAULT_VALUE"
              title="默认值"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="number"
                  transfer
                  v-model="row.CDEFAULT_VALUE"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CDEFAULT_VALUE }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="100"
              field="CSTANDARD_VALUE"
              title="标准值"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="text"
                  transfer
                  v-model="row.CSTANDARD_VALUE"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CSTANDARD_VALUE }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="120"
              field="CWARM_MIN"
              title="标准值下限"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="number"
                  transfer
                  v-model="row.CWARM_MIN"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CWARM_MIN }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="120"
              field="CWARM_MAX"
              title="标准值上限"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="number"
                  transfer
                  v-model="row.CWARM_MAX"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CWARM_MAX }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="120"
              field="CALARM_MIN"
              title="预警值下限"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="number"
                  transfer
                  v-model="row.CALARM_MIN"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CALARM_MIN }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="120"
              field="CALARM_MAX"
              title="预警值上限"
            >
              <template #edit="{ row }">
                <vxe-input
                  type="number"
                  transfer
                  v-model="row.CALARM_MAX"
                ></vxe-input>
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CALARM_MAX }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="120"
              field="CINPUT_TYPE"
              title="录入框类型"
            >
              <template slot-scope="scope">
                <el-select clearable v-model="scope.row.CINPUT_TYPE">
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
              :edit-render="{}"
              width="150"
              field="CLIST_SOURCE"
              title="下拉数据源"
            >
              <template slot-scope="scope">
                <el-select
                  allow-create
                  filterable
                  clearable
                  v-model="scope.row.CLIST_SOURCE"
                >
                  <el-option
                    v-for="(item, i) in dropdownData"
                    :key="i"
                    :label="item.value"
                    :value="item.value"
                  />
                </el-select>
              </template>
              <!-- <template #edit="{ row }"> 
                                    <vxe-input  type="text" transfer v-model='row.CLIST_SOURCE'></vxe-input>
                                </template>
                                <template #default="{ row }"> 
                                  <span :style="{color: emptyValueRows.includes(row.CSEQ) ? 'red' : ''}">{{row.CLIST_SOURCE}}</span>
                                </template> -->
            </vxe-column>

            <vxe-column
              :edit-render="{ enabled: false }"
              width="150"
              field="CIS_SHOW_STANDARD"
              title="是否显示标准值"
            >
              <template #default="{ row }" clearable>
                <el-checkbox v-model="row.CIS_SHOW_STANDARD"></el-checkbox>
                <!-- <el-select  clearable  v-model="scope.row.CIS_SHOW_STANDARD">  
                                        <el-option
                                            v-for="item in TrueFalse"
                                            :key="item.value"
                                            :label="item.name"
                                            :value="item.value"
                                        />
                                    </el-select> -->
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{ enabled: false }"
              width="150"
              field="CIS_KEY_ITEM"
              title="是否关键项目"
            >
              <template #default="{ row }">
                <el-checkbox v-model="row.CIS_KEY_ITEM"></el-checkbox>
                <!-- <el-select  clearable v-model="scope.row.CIS_KEY_ITEM" >  
                                        <el-option
                                            v-for="item in TrueFalse"
                                            :key="item.value"
                                            :label="item.name"
                                            :value="item.value"
                                        />
                                    </el-select> -->
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{ enabled: false }"
              width="120"
              field="CIS_MUST"
              title="是否必填"
            >
              <template #default="{ row }">
                <el-checkbox
                  v-model="row.CIS_MUST"
                  checkeded-value="是"
                  uncheck-value="否"
                ></el-checkbox>
                <!-- <el-select  clearable v-model="scope.row.CIS_MUST">  
                                        <el-option
                                            v-for="item in TrueFalse"
                                            :key="item.value"
                                            :label="item.name"
                                            :value="item.value"
                                        />
                                    </el-select> -->
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{ enabled: false }"
              width="150"
              field="CIS_CHECK_RESULT"
              title="是否校验结果"
            >
              <template #default="{ row }">
                <el-checkbox v-model="row.CIS_CHECK_RESULT"></el-checkbox>
                <!-- <el-select  clearable  v-model='scope.row.CIS_CHECK_RESULT'>  
                                        <el-option
                                            v-for="item in TrueFalse"
                                            :key="item.value"
                                            :label="item.name"
                                            :value="item.value"
                                        />
                                    </el-select>                       -->
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{ enabled: false }"
              width="150"
              field="CIS_REGULAR"
              title="是否正则校验"
            >
              <template #default="{ row }">
                <el-checkbox v-model="row.CIS_REGULAR"></el-checkbox>
                <!-- <el-select  clearable v-model="scope.row.CIS_REGULAR">  
                                        <el-option
                                            v-for="item in TrueFalse"
                                            :key="item.value"
                                            :label="item.name"
                                            :value="item.value"
                                        />
                                    </el-select> -->
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="150"
              field="CREGULAR"
              title="正则校验表达式"
            >
              <template #edit="{ row }">
                <vxe-input
                  transfer
                  v-model="row.CREGULAR"
                  placeholder="请输入正则校验表达式"
                ></vxe-input>
                <!-- <el-select  clearable v-model="row.CREGULAR">  
                                        <el-option
                                            v-for="(item,index) in TrueFalse"
                                            :key="index"
                                            :label="item.name"
                                            :value="item.name"
                                        />
                                    </el-select>       -->
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CREGULAR }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="150"
              field="CREGULAR_TIPS"
              title="正则校验失败提示"
            >
              <template #edit="{ row }">
                <vxe-input transfer v-model="row.CREGULAR_TIPS"></vxe-input>
                <!-- <el-select  clearable v-model="row.CREGULAR_TIPS">  
                                        <el-option
                                            v-for="(item,index) in TrueFalse"
                                            :key="index"
                                            :label="item.name"
                                            :value="item.name"
                                        />
                                    </el-select>                               -->
              </template>
              <template #default="{ row }">
                <span
                  :style="{
                    color: emptyValueRows.includes(row.CSEQ) ? 'red' : '',
                  }"
                  >{{ row.CREGULAR_TIPS }}</span
                >
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{ enabled: false }"
              width="150"
              field="CIS_SERVICE_CHECK"
              title="是否服务校验"
            >
              <template #default="{ row }">
                <el-checkbox v-model="row.CIS_SERVICE_CHECK"></el-checkbox>
                <!-- <el-select  clearable v-model="scope.row.CIS_SERVICE_CHECK">  
                                        <el-option
                                            v-for="item in gegexlist"
                                            :key="item.CID"
                                            :label="item.CREGEX_NAME"
                                            :value="item.CID"
                                        />
                                    </el-select>                               -->
              </template>
            </vxe-column>

            <vxe-column
              :edit-render="{}"
              width="150"
              field="CSERVICE"
              title="校验服务"
            >
              <template #default="{ row }">
                <!-- <vxe-input  transfer v-model="row.CSERVICE" ></vxe-input> -->
                <el-select clearable v-model="row.CSERVICE">
                  <el-option
                    v-for="(item, index) in TrueFalse"
                    :key="index"
                    :label="item.name"
                    :value="item.value"
                  />
                </el-select>
              </template>
            </vxe-column>

            <vxe-column
              fixed="right"
              :edit-render="{ enabled: false }"
              width="150"
              title="操作"
            >
              <template #default="{ row }">
                <el-button
                  type="text"
                  style="color: rgba(245, 108, 108)"
                  @click="delRow(row)"
                  >删除</el-button
                >
              </template>
            </vxe-column>

            <!-- <vxe-column  :edit-render="{}" width="150" field="CRST_ZH" title="导入返回" >
                                <template slot-scope="scope">
                                    <el-select  clearable v-model="scope.row.CRST_ZH">  
                                        <el-option
                                            v-for="item in gegexlist"
                                            :key="item.CID"
                                            :label="item.CREGEX_NAME"
                                            :value="item.CID"
                                        />
                                    </el-select>                              
                                </template>
                            </vxe-column> -->
          </vxe-table>
        </div>
        <div style="text-align: right; padding-top: 20px">
          <el-button @click="cancel('form')">取消</el-button>

          <el-button type="primary" @click="submitForm('form')">提交</el-button>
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
      @close="close2('form')"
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
        <vxe-column title="值">
          <template #default="{ row }">
            {{ row.CCOUNT }}{{ row.CCOUNT_UNIT }}{{ row.CFREQ_UNIT }}</template
          >
        </vxe-column>
        <vxe-column field="CFREQ_DESC" title="名称"></vxe-column>
        <vxe-column field="CROWREMARK" title="描述"></vxe-column>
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
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button type="primary" @click="submit">确定</el-button>
        <el-button @click="close3">取消</el-button>
      </div>
    </vxe-modal>
  </div>
</template>
<script>
import Sortable from "sortablejs";
import XEUtils from "xe-utils";
import * as XLSX from "xlsx";
import { Import, GetFreq1, DownloadFile } from "./Api";
export default {
  name: "excelModal",
  data() {
    return {
      CNEED_GY_CONFIRM: 0,
      CNEED_PZCONFIRM: 0,
      CTYPE: 0,
      editLoading: false,
      emptyValueRows: [],
      tableValue: [],
      frequency: {},
      showValue: false, //项目频次弹窗
      inputValue: "",
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 10,
      },
      excelData: [], //导入弹窗的表格数据
      rules: {},
      filename: "", //选择的文件名
      CTEMPLATE_TYPE_ID: "", //导入弹窗中选择的模板类型
      CTEMPLATE_NAME: "", //导入弹窗中的模板名称
      CTEMP_VERSION: "", //导入弹窗中的模板名称
      CTEMPLATE_DESC: "", //导入弹窗中的模板描述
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
      ],
      inputtypelist: [
        //录入框类型的选项
        { key: "TEXT", name: "文本框" },
        { key: "NUMB", name: "数字框" },
        { key: "COMBOX", name: "下拉框" },
        { key: "COMBOX_ADD", name: "可新增下拉框框" },
        { key: "MULTYCOMBOX", name: "多选下拉框" },
        { key: "MULTYCOMBOX_ADD", name: "可新增多选下拉框" },
        { key: "CHECKBOX", name: "复选框" },
      ],
      TrueFalse: [
        //是/否的选项
        { value: "Y", name: "是" },
        { value: "N", name: "否" },
      ],
      showEdit1: false, //版本升级弹窗
      tableData1: [], //版本升级弹窗的表格数据
      form: {
        //版本升级弹窗中模板cid、模板名称、描述,变更说明
        CID: 0,
        CCHANGE_REMARK: "",
        CTEMPLATE_NAME: "",
        CTEMP_VERSION: "",
        CTEMPLATE_DESC: "",
      },
      gegexlist: [], //正则表达式选项
    };
  },
  props: {
    showExcelModal: {
      type: Boolean,
      default: false,
    },
  },
  // 当导入必填为空
  watch: {
    excelData: {
      deep: true,
      handler(newValue) {
        let emptyArr = newValue.filter(
          (item) =>
            item.CITEM_NAME === "" ||
            item.CITEM_FREQ === "" ||
            item.CINPUT_TYPE === ""
        );
        this.emptyValueRows = emptyArr.map((item) => item.CSEQ);
      },
    },
  },
  mounted() {
    this.rowDrop();
    // console.log(this.showExcelModal, 'mounted')
  },
  beforeDestroy() {
    if (this.sortable) {
      this.sortable.destroy();
    }
  },
  methods: {
    submit() {
      let valueId = this.$refs.tableData.getCurrentRecord();
      if (valueId == null) {
        this.$message.error("请先选择频次！");
        return;
      }
      this.frequency.CITEM_FREQ = `${valueId.CCOUNT}${valueId.CCOUNT_UNIT}${valueId.CFREQ_UNIT}`;
      this.inputValue = "";
      this.editLoading = false;
      this.showValue = false;
    },
    close3() {
      this.showValue = false;
    },
    // 下载模板
    DownloadFile() {
      DownloadFile({ fileName: "设备点检模板.xlsx" }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          const fileName = "设备点检模板.xlsx";
          const sampleArr = this.base64ToArrayBuffer(res.data.Datas); // 这里先调用base64ToArrayBuffer将base64转为二进制流
          this.saveByteArray(fileName, sampleArr); // 然后将文件名称和数据流直接给到saveByteArray方法进行下载
        } else {
          console.log("DownloadFile", res);
          this.$message.error(res.data.Content);
        }
      });
    },
    // base64转换
    base64ToArrayBuffer(base64) {
      var binaryString = window.atob(base64);
      var binaryLen = binaryString.length;
      var bytes = new Uint8Array(binaryLen);
      for (var i = 0; i < binaryLen; i++) {
        var ascii = binaryString.charCodeAt(i);
        bytes[i] = ascii;
      }
      return bytes;
    },
    saveByteArray(reportName, byte) {
      const link = document.createElement("a"); // 创建a标签
      const blob = new Blob([byte], {
        type: "application/vnd.ms-excel;charset=utf-8",
      }); // response就是接口返回的文件流
      const objectUrl = URL.createObjectURL(blob);
      link.href = objectUrl;
      link.download = reportName;
      link.click(); // 下载文件
      URL.revokeObjectURL(objectUrl);
    },
    screenBtn() {
      this.editLoading = true;
      let params = {
        PageIndex: this.pageParams.currentPage,
        PageSize: this.pageParams.pageSize,
        Condition: this.inputValue,
      };
      GetFreq1(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          console.log("GetFreq1", res);
          this.tableValue = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
          this.editLoading = false;
        } else {
          this.$message.error(res.data.Content);
        }
        this.editLoading = false;
      });
    },
    // 行拖动
    rowDrop() {
      this.$nextTick(() => {
        let xTable = this.$refs.xTable;
        this.sortable = Sortable.create(
          xTable.$el.querySelector(".body--wrapper>.vxe-table--body tbody"),
          {
            handle: ".vxe-body--row",
            animation: 150,
            onEnd: ({ newIndex, oldIndex }) => {
              this.excelData.splice(
                newIndex,
                0,
                this.excelData.splice(oldIndex, 1)[0]
              );
              var newArray = this.excelData.slice(0);
              this.excelData = [];
              this.$nextTick(function () {
                this.excelData = newArray;
                this.excelData.forEach(
                  (item, index) => (item.CSEQ = index + 1)
                );
              });
            },
          }
        );
      });
    },
    // 关闭项目频次
    close2() {
      this.showValue = false;
      this.loading = false;
    },
    // 点击项目频次
    editFrequency(row) {
      this.showValue = true;
      this.frequency = row;
      this.screenBtn();
    },
    //分页
    pageChange(val) {
      console.log(val);
      this.loading = true;
      this.pageParams.currentPage = val.currentPage;
      this.pageParams.pageSize = val.pageSize;
      // this.GetAllTemp();
    },
    // 关闭弹窗
    close() {
      this.$emit("showExcelModal", false);
    },
    //点击解析按钮可以转移到点击上传文件输入框
    handleUpload() {
      this.$refs["excelRef"].click();
    },
    //新增或编辑弹窗关闭
    cancel() {
      this.$emit("showExcelModal", false);
    },
    //上传文件被触发
    onChange(event) {
      this.excelData = [];
      // 获取文件对象
      const file = event.target.files[0];
      this.filename = file.name;
      // 读取文件内容
      this.readerExcel(file);
    },
    //读取本地上传的execl
    readerExcel(file) {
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
          return false;
        }
      };
    },

    // 标准化 导入execl JSON 数据
    excelDataToJson(sheetJson) {
      console.log("sheetJson1", sheetJson);
      if (!sheetJson.length) return;
      // 将表格对应的文字转换为 key
      sheetJson.forEach((item, index) => {
        // item[index] = item[index].trim()

        //导入的execl是前两行是模板名称和模板描述
        if (index > 2) {
          if (item[8] == "" || item[8] == null) {
            item[8] = 0;
          }
          if (item[9] == "" || item[9] == null) {
            item[9] = 0;
          }
          if (item[10] == "" || item[10] == null) {
            item[10] = 0;
          }
          if (item[11] == "" || item[11] == null) {
            item[11] = 0;
          }
          if (item[12].trim().includes("数字框")) {
            item[12] = "NUMB";
          } else if (item[12].trim().includes("文本框")) {
            item[12] = "TEXT";
          } else if (item[12].trim().includes("下拉框")) {
            item[12] = "COMBOX";
          } else if (item[12].trim().includes("可新增下拉框")) {
            item[12] = "COMBOX_ADD";
          } else if (item[12].trim().includes("多选下拉框")) {
            item[12] = "MULTYCOMBOX";
          } else if (item[12].trim().includes("可新增多选下拉框")) {
            item[12] = "MULTYCOMBOX_ADD";
          } else if (item[12].trim().includes("复选框")) {
            item[12] = "CHECKBOX";
          }

          if (item[14].trim().includes("是")) {
            item[14] = true;
          } else {
            item[14] = false;
          }

          if (item[15].trim().includes("是")) {
            item[15] = true;
          } else {
            item[15] = false;
          }

          if (item[16].trim().includes("是")) {
            item[16] = true;
          } else {
            item[16] = false;
          }

          if (item[17].trim().includes("是")) {
            item[17] = true;
          } else {
            item[17] = false;
          }
          if (item[18].trim().includes("是")) {
            item[18] = true;
          } else {
            item[18] = false;
          }

          if (item[21].trim().includes("是")) {
            item[21] = true;
          } else {
            item[21] = false;
          }

          //将读取的execl数据用字段存储
          this.excelData.push({
            CSEQ: item[0],
            CITEM_NAME: item[1],
            CITEM_DESC: item[2],
            CITEM_FREQ: item[3],
            CITEM_TAG: item[4],
            CUNIT: item[5],
            CDEFAULT_VALUE: item[6],
            CSTANDARD_VALUE: item[7],
            CWARM_MIN: item[8],
            CWARM_MAX: item[9],
            CALARM_MIN: item[10],
            CALARM_MAX: item[11],
            CINPUT_TYPE: item[12],
            CLIST_SOURCE: item[13],
            CIS_SHOW_STANDARD: item[14],
            CIS_KEY_ITEM: item[15],
            CIS_MUST: item[16],
            CIS_CHECK_RESULT: item[17],
            CIS_REGULAR: item[18],
            CREGULAR: item[19],
            CREGULAR_TIPS: item[20],
            CIS_SERVICE_CHECK: item[21],
            CSERVICE: item[22],
            // CRST_ZH: item[23],
          });
          console.log("excelData1", this.excelData);
        }
      });
    },
    //转换日期格式
    formatDate({ cellValue }) {
      return XEUtils.toDateString(cellValue, "yyyy-MM-dd HH:mm:ss");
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
        console.log("excelData", this.excelData);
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
              console.log(item.CINPUT_TYPE);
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
          CTYPE: this.CTYPE ? 1 : 0, //类型：0：普通模板，1：生产月保养表
        },
        TempItems: arr,
      };
      console.log("postdata", postdata);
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
    },
  },
};
</script>
<style lang="scss">
.excelModal {
  .vxe-table--body-wrapper {
    height: calc(100vh - 130px);
  }

  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .el-input-group__append {
    background-color: #409eff;
  }
}
</style>
