<template>
  <div class="IQCInspectDetail">
    <div
      style="
        text-align: center;
        font-size: 18px;
        font-weight: bold;
        color: #000;
      "
    >
      {{ this.InspectInfo.TEMPLATE_NAME }}
    </div>
    <el-row style="width: 100%; height: calc(100% - 60px); overflow: hidden">
      <div style="display: flex; height: 100%; overflow-y: auto">
        <el-col :span="24" style="height: 100%">
          <el-descriptions
            v-if="InspectInfo.TEMPLATE_NAME != '翻磨钻咀/锣刀检查报告'"
            title=""
            direction="vertical"
            :column="4"
            border
          >
            <el-descriptions-item label="物料">
              <div>
                <el-input
                  :disabled="editFlag"
                  v-model="InspectInfo.CMATERIAL"
                  size="mini"
                  placeholder="请输入物料"
                ></el-input>
              </div>
            </el-descriptions-item>
            <el-descriptions-item label="规格">
              <el-input
                :disabled="editFlag"
                v-model="InspectInfo.CSPEC"
                size="mini"
                placeholder="请输入规格"
              ></el-input>
            </el-descriptions-item>
            <el-descriptions-item label="来料日期">
              <el-date-picker
                :disabled="editFlag"
                v-model="InspectInfo.CINCOMING_DATE"
                type="date"
                size="mini"
                style="width: 100%"
                placeholder="      请选择来料日期"
              ></el-date-picker>
            </el-descriptions-item>
            <el-descriptions-item label="供应商">
              <el-input
                :disabled="editFlag"
                v-model="InspectInfo.CSUPPLIER"
                size="mini"
                placeholder="请输入供应商"
              ></el-input>
            </el-descriptions-item>
            <el-descriptions-item label="数量">
              <el-input
                :disabled="editFlag"
                v-model="InspectInfo.CQUANTITY"
                size="mini"
                placeholder="请输入数量"
              ></el-input>
            </el-descriptions-item>
            <el-descriptions-item label="批次号">
              <el-input
                :disabled="editFlag"
                v-model="InspectInfo.CBATCH_NO"
                size="mini"
                placeholder="请输入批次号"
              ></el-input>
            </el-descriptions-item>
            <el-descriptions-item label="检测环境-温度">
              <el-input
                :disabled="editFlag"
                v-model="InspectInfo.CTEMPERATURE"
                size="mini"
                placeholder="请输入温度"
              ></el-input>
            </el-descriptions-item>
            <el-descriptions-item label="检测环境-湿度">
              <el-input
                :disabled="editFlag"
                v-model="InspectInfo.CHUMIDITY"
                size="mini"
                placeholder="请输入湿度"
              ></el-input>
            </el-descriptions-item>
          </el-descriptions>
          <div>
            <div>
              <el-descriptions title="" direction="vertical" border>
                <el-descriptions-item>
                  <template slot="label">
                    <div
                      style="
                        font-size: 16px;
                        font-weight: bold;
                        color: #000;
                        text-align: center;
                        display: flex;
                        justify-content: flex-end;
                        align-items: center;
                      "
                    >
                      <el-button
                        v-if="!editFlag"
                        type="primary"
                        size="mini"
                        @click="add"
                        >新增</el-button
                      >
                    </div>
                  </template>
                  <div>
                    <vxe-table
                      border
                      align="center"
                      :data="InspectItems"
                      height="400px"
                      width="100%"
                      :merge-cells="
                        InspectInfo.TEMPLATE_NAME == 'IQC板材检验报告'
                          ? mergeCells
                          : null
                      "
                      :edit-config="{
                        trigger: 'click',
                        mode: 'cell',
                        showStatus: true,
                      }"
                    >
                      <vxe-column
                        title="序号"
                        type="seq"
                        width="5%"
                      ></vxe-column>
                      <vxe-column
                        field="CINSPECTION_ITEM"
                        :title="
                          InspectInfo.TEMPLATE_NAME == '翻磨钻咀/锣刀检查报告'
                            ? '尺寸'
                            : '检查项目'
                        "
                        width="14.5%"
                        :edit-render="
                          !editFlag
                            ? {
                                name: 'input',
                                attrs: {
                                  placeholder: '请输入检查项目',
                                },
                              }
                            : null
                        "
                      ></vxe-column>
                      <vxe-column
                        field="CSPECIFICATION"
                        :title="
                          InspectInfo.TEMPLATE_NAME == '翻磨钻咀/锣刀检查报告'
                            ? '翻磨次数'
                            : '检验规格'
                        "
                        width="14.5%"
                        :edit-render="
                          !editFlag
                            ? {
                                name: 'input',
                                attrs: {
                                  placeholder: '请输入检验规格',
                                },
                              }
                            : null
                        "
                      ></vxe-column>
                      <vxe-column
                        field="CSAMPLE_SIZE"
                        :title="
                          InspectInfo.TEMPLATE_NAME == '翻磨钻咀/锣刀检查报告'
                            ? '检验数量'
                            : '抽样数量'
                        "
                        width="8%"
                        :edit-render="
                          !editFlag
                            ? {
                                name: 'input',
                                attrs: {
                                  placeholder: '请输入抽样数量',
                                },
                              }
                            : null
                        "
                      ></vxe-column>
                      <vxe-column
                        field="CRESULT"
                        :title="
                          InspectInfo.TEMPLATE_NAME == '翻磨钻咀/锣刀检查报告'
                            ? '抽检数量'
                            : '检验结果'
                        "
                        width="16%"
                        :edit-render="
                          !editFlag
                            ? {
                                name: 'input',
                                attrs: {
                                  placeholder: '请输入检验结果',
                                },
                              }
                            : null
                        "
                      ></vxe-column>
                      <vxe-column
                        field="CQUALIFIED"
                        :title="
                          InspectInfo.TEMPLATE_NAME == '翻磨钻咀/锣刀检查报告'
                            ? '刀面缺陷'
                            : '合格数量'
                        "
                        width="6.5%"
                        :edit-render="
                          !editFlag
                            ? {
                                name: 'input',
                                attrs: {
                                  type:
                                    InspectInfo.TEMPLATE_NAME ==
                                    '翻磨钻咀/锣刀检查报告'
                                      ? 'text'
                                      : 'number',
                                  placeholder: '请输入合格数量',
                                },
                              }
                            : null
                        "
                      ></vxe-column>
                      <vxe-column
                        field="UNCQUALIFIED"
                        :title="
                          InspectInfo.TEMPLATE_NAME == '翻磨钻咀/锣刀检查报告'
                            ? '直径'
                            : '不合格数量'
                        "
                        width="8%"
                        :edit-render="
                          isEditable
                            ? {
                                name: 'input',
                                attrs: {
                                  type:
                                    InspectInfo.TEMPLATE_NAME ==
                                    '翻磨钻咀/锣刀检查报告'
                                      ? 'text'
                                      : 'number',
                                  placeholder:
                                    InspectInfo.TEMPLATE_NAME ==
                                    '翻磨钻咀/锣刀检查报告'
                                      ? '请输入直径'
                                      : '请输入不合格数量',
                                },
                              }
                            : null
                        "
                      ></vxe-column>

                      <vxe-column
                        field="CUCONFORMITY_RATE"
                        :title="
                          InspectInfo.TEMPLATE_NAME == '翻磨钻咀/锣刀检查报告'
                            ? '判定结果'
                            : '不合格率'
                        "
                        width="8%"
                        :edit-render="
                          isEditable
                            ? {
                                name: 'input',
                                attrs: {
                                  type:
                                    InspectInfo.TEMPLATE_NAME ==
                                    '翻磨钻咀/锣刀检查报告'
                                      ? 'text'
                                      : 'number',
                                  placeholder:
                                    InspectInfo.TEMPLATE_NAME ==
                                    '翻磨钻咀/锣刀检查报告'
                                      ? '请输入判定结果'
                                      : '自动计算',
                                },
                                props: {
                                  disabled: this.IQCType !== 5, // 非类型5时禁止编辑
                                },
                              }
                            : null
                        "
                      ></vxe-column>
                      <vxe-column v-if="!editFlag" title="操作" width="6%">
                        <template #default="{ row }">
                          <el-button
                            type="text"
                            style="color: #f56c6c"
                            @click="removeReworkFlow(row)"
                            >删除</el-button
                          >
                        </template>
                      </vxe-column>
                    </vxe-table>
                    <div
                      style="
                        display: flex;
                        justify-content: space-between;
                        margin-top: 10px;
                        color: #606266;
                        font-size: 14px;
                      "
                    >
                      <div
                        v-if="
                          InspectInfo.TEMPLATE_NAME != '翻磨钻咀/锣刀检查报告'
                        "
                      >
                        <span> 处理Dis： </span>
                        <el-radio-group
                          :disabled="editFlag"
                          v-model="InspectInfo.CRESULT"
                        >
                          <el-radio label="ACC">接受ACC</el-radio>
                          <el-radio label="REJ">不接受REJ</el-radio>
                        </el-radio-group>
                      </div>
                    </div>
                    <!-- <div v-if="AttachList.length > 0 && !editFlag" style="margin-top:10px">
                                            <div style="margin-top:10px">
                                                附件上传：
                                                <el-tag v-for="item in AttachList" @close="close1(item)" :hit="false"
                                                    closable :key="item.name" effect="plain"
                                                    style="cursor:pointer;color:#409EFF">
                                                    <span @click='edit(item)'>
                                                        {{ item.name }}&nbsp;&nbsp;
                                                    </span>
                                                </el-tag>
                                            </div>
                                            <el-upload v-if="!editFlag" action="#" style="margin-top: 10px"
                                                list-type="picture-card" :on-change="onChange"
                                                :before-remove="handleRemove" :file-list="fileList"
                                                :auto-upload="false">
                                                <i slot="default" class="el-icon-plus"></i>
                                            </el-upload>
                                        </div> -->
                    <div style="margin-top: 10px">
                      附件：
                      <span
                        v-for="item in AttachList"
                        :key="item.name"
                        @click="edit(item)"
                        style="cursor: pointer; color: #409eff"
                      >
                        {{ item.name }}&nbsp;&nbsp;
                      </span>
                    </div>
                    <div
                      style="
                        display: flex;
                        justify-content: space-between;
                        margin-top: 10px;
                        color: #606266;
                        font-size: 14px;
                      "
                    >
                      <div>
                        <span style="margin-right: 30px">
                          IQC检验员：{{ InspectInfo.CINSPECT_USER_NAME }}
                        </span>
                        <span style="margin-left: 30px">
                          日期：{{ InspectInfo.CINSPECT_TIME }}
                        </span>
                        <span style="margin-left: 30px">
                          审核：{{ InspectInfo.CAPPROVED_USER_NAME }}
                        </span>
                        <span style="margin-left: 30px">
                          日期：{{ InspectInfo.CAPPROVED_TIME }}
                        </span>
                      </div>
                    </div>
                  </div>
                </el-descriptions-item>
              </el-descriptions>
            </div>
          </div>
        </el-col>
      </div>
    </el-row>
  </div>
</template>

<script>
import {
  SaveData,
  UpdateDefectiveData,
  UploadAttaches,
  GetWorkOrderList,
  UpdateIQCData,
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";

export default {
  name: "IQCInspectDetail",
  props: {
    detailData: {
      type: Object,
      default: "",
    },
    editFlag: {
      type: Boolean,
      default: () => [],
    },
    IQCType: {
      type: Number,
      default: "",
    },
  },
  computed: {
    currentInspectGroup() {
      return this.InspectItems || [];
    },
  },
  watch: {
    currentInspectGroup: {
      deep: true,
      handler(newGroup) {
        newGroup.forEach((item) => {
          this.$watch(
            () => item.CQUALIFIED,
            (newVal) => {
              if (this.IQCType === 5) return;
              const total = Number(newVal) - Number(item.CQUALIFIED); // 总数量可配置化
              const num = item.CSAMPLE_SIZE.match(/\d+/)?.[0]; // 使用可选链防止 null
              if (newVal !== "" && !isNaN(newVal)) {
                const rate = (((num - newVal) / num) * 100).toFixed(2);
                item.UNCQUALIFIED = num - newVal;
                item.CUCONFORMITY_RATE = `${rate}%`;
              } else {
                item.CUCONFORMITY_RATE = "";
              }
            },
            { immediate: true }
          );
        });
      },
      immediate: true,
    },
  },
  data() {
    return {
      mergeCells: [
        { row: 1, col: 1, rowspan: 5 },
        { row: 1, col: 2, rowspan: 5 },
        { row: 1, col: 3, rowspan: 5 },
        { row: 1, col: 5, rowspan: 5 },
        { row: 1, col: 6, rowspan: 5 },
        { row: 1, col: 7, rowspan: 5 },
        { row: 6, col: 1, rowspan: 5 },
        { row: 6, col: 2, rowspan: 5 },
        { row: 6, col: 3, rowspan: 5 },
        { row: 6, col: 5, rowspan: 5 },
        { row: 6, col: 6, rowspan: 5 },
        { row: 6, col: 7, rowspan: 5 },
        { row: 11, col: 1, rowspan: 5 },
        { row: 11, col: 2, rowspan: 5 },
        { row: 11, col: 3, rowspan: 5 },
        { row: 11, col: 5, rowspan: 5 },
        { row: 11, col: 6, rowspan: 5 },
        { row: 11, col: 7, rowspan: 5 },
        { row: 16, col: 1, rowspan: 5 },
        { row: 16, col: 2, rowspan: 5 },
        { row: 16, col: 3, rowspan: 5 },
        { row: 16, col: 5, rowspan: 5 },
        { row: 16, col: 6, rowspan: 5 },
        { row: 16, col: 7, rowspan: 5 },
      ],
      inspectList: [
        [
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
        ],
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "按SOP符合要求",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "PP尺寸",
            CSPECIFICATION: "≥1260mm",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "卷尺CA-IQC-N08",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "挥发物",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "烤箱CA-LAB-W18",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "树脂流动度",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "流动性实验压机CA-LAB-W03",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "树脂含量",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "电子天平秤CA-LAB-N07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "凝胶化时间",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "凝胶测试仪CA-LAB-W16",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "HSF",
            CSPECIFICATION: "第三方检测报告和内部检测结果",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LAB-W07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
        ],
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "按SOP符合要求",
            CSAMPLE_SIZE: "5SH",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "外形尺寸",
            CSPECIFICATION: "     +2mm/-0mm",
            CSAMPLE_SIZE: "5SH",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "卷尺CA-IQC-NO8",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "对角线",
            CSPECIFICATION: "  +   mm/-0mm",
            CSAMPLE_SIZE: "5SH",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "卷尺CA-IQC-NO8",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "整体厚度",
            CSPECIFICATION: "       ±       mm",
            CSAMPLE_SIZE: "5SH",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "千分尺CA-IQC-N06",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "铜箔厚度",
            CSPECIFICATION: "     OZ±      um",
            CSAMPLE_SIZE: "5SH",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "铜箔测量仪CA-IQC-N02",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "热应力",
            CSPECIFICATION: "288±5℃ 10s 3次 无气泡、裂纹、分层现象",
            CSAMPLE_SIZE: "1块",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "锡炉CA-LABW01",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "剥离强度",
            CSPECIFICATION: "        N/mm",
            CSAMPLE_SIZE: "1块",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "剥离强度测试仪CA-LAB-WO1",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "HSF",
            CSPECIFICATION: "第三方检测报告和内部检测结果",
            CSAMPLE_SIZE: "1块",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LABW07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
        ],
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "按SOP符合要求",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "颜色检查",
            CSPECIFICATION:
              " 核对采购订单、以及每桶标签上显示的颜色检测,不允许有色差现象.",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "油墨重量",
            CSPECIFICATION:
              "依每桶标签上显示的重量称重对比检测,不允许有少量现象",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "电子秤CA-IQC-N14",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "油墨粘度",
            CSPECIFICATION: "     ±       Pa.S",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "粘度测试仪CA-WF-W01",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "HSF",
            CSPECIFICATION: "第三方检测报告和内部检测结果",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LABW07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "油墨有效期",
            CSPECIFICATION: "剩余有效期≥有效期2/3",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
        ],
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "按SOP符合要求",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "全长",
            CSPECIFICATION: "         ±0.1mm",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "游标卡尺CA-IQC-N04",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "直径",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "千分尺CA-IQC-N06",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "刃长",
            CSPECIFICATION: "",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "游标卡尺CA-IQC-N04",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "HSF",
            CSPECIFICATION: "第三方检测报告和内部检测结果",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LABW07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
        ],
      ], //检验列表
      isEditable: true,
      loading: false,
      fileList: [],
      AttachList: [],
      option: [0, 1, 2],
      options: {
        0: "",
        1: "PP",
        2: "覆铜板",
        3: ["阻焊", "字符", "塞孔"],
        4: ["钻咀", "槽刀", "锣刀"],
      },
      formData: {
        CFORM_NO: "",
        CCUSTOMER_NAME: "",
        CLOT_NO: "",
        CPRODUCT_MODEL: "",
        CPROCESS_NAME: "",
        CRESP_PROCESS_ID: "",
        NQTY: "",
        CUNIT: "PNL",
        NAREA: "",
        CRETURN_REASON: "",
        CAPPLICANT_MAN_NAME: "",
        CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
      },
      InspectInfo: {
        CMATERIAL: "",
        CSPEC: "",
        CINCOMING_DATE: "",
        CSUPPLIER: "",
        CQUANTITY: "",
        CBATCH_NO: "",
        CINSPECT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
        CINSPECT_USER_NAME:
          getLocalStorageStore("userInfo")?.CDISPLAY_NAME || "张三", //申请人, //处理人账号,
        CSTATUS: 1,
        CAPPROVED_USER_NAME: null,
        CAPPROVED_TIME: null,
        CRESULT: "",
        CTEMPLATE_TYPE: this.IQCType,
        CTEMPERATURE: "",
        CHUMIDITY: "",
        AttachList: [],
      },
      InspectItems: null,
    };
  },
  created() {
    this.init();
  },
  mounted() {
    this.init();
  },
  methods: {
    //删除行
    removeReworkFlow(row) {
      const index = this.InspectItems.indexOf(row);
      if (index > -1) {
        this.InspectItems.splice(index, 1);
      }
    },
    add() {
      this.InspectItems.push({
        CINSPECTION_ITEM: "",
        CSPECIFICATION: "",
        CSAMPLE_SIZE: "",
        CRESULT: "",
        CQUALIFIED: "",
        UNCQUALIFIED: "",
        CUCONFORMITY_RATE: "",
        CTEST_EQUIPMENT: "",
        CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
      });
    },
    // 组件初始化数据
    init() {
      this.InspectInfo = this.detailData.InspectInfo;
      this.InspectItems = this.detailData.InspectItems;

      // console.log('this.detailDatas', this.InspectInfo)
      // 初始化申请人信息
      this.formData.CAPPLICANT_MAN_NAME = localStorage.getItem("userInfo")
        ? JSON.parse(localStorage.getItem("userInfo")).CDISPLAY_NAME
        : "";
      this.formData.CAPPLICANT_TIME = moment().format("YYYY-MM-DD HH:mm:ss");

      // 如果有传入的数据，则合并数据
      if (this.data) {
        this.formData = {
          ...this.formData,
          ...this.data,
        };
      }

      // 如果有附件列表，则初始化附件列表
      if (this.detailData.InspectInfo?.AttachList?.length) {
        this.AttachList = [...this.detailData.InspectInfo.AttachList];
        this.AttachList.forEach((item) => {
          item.name = item.CPATH.split("/")[item.CPATH.split("/").length - 1];
        });
      }
    },

    // 文件改变时的处理方法
    handleFileChange(file) {
      this.fileList.push(file);
    },

    // 移除文件前的处理方法
    handleFileRemove(file) {
      const index = this.fileList.findIndex((item) => item.uid === file.uid);
      if (index !== -1) {
        this.fileList.splice(index, 1);
      }
      return true;
    },

    // 处理附件点击事件
    edit(file) {
      window.open(window.location.origin + "/" + file.CPATH);
    },

    // 删除已上传的附件
    close1(row) {
      this.AttachList.forEach((item, index) => {
        if (item.name == row.name) {
          this.AttachList.splice(index, 1);
          index--;
        }
      });
    },
    onChange(file) {
      console.log("fileList", this.fileList);
      this.fileList.push(file);
    },
    //删除附件
    handleRemove(file) {
      this.fileList.forEach((item, index) => {
        if (item.uid == file.uid) {
          this.fileList.splice(index, 1);
          index--;
        }
      });
    },
    // 提交表单
    onSubmit(Mode) {
      if (!this.formData.CPROCESS_NAME) {
        this.$message.error("请选择责任工序");
        return;
      }
      if (!this.formData.CLOT_NO) {
        this.$message.error("请选择Lot卡号");
        return;
      }
      if (!this.formData.CPRODUCT_MODEL) {
        this.$message.error("请选择生产型号");
        return;
      }

      // 获取选中的工序对象
      const selectedProcess = this.options.processes.find(
        (item) => item.CPROCESS_NAME === this.formData.CPROCESS_NAME
      );

      // 获取当前登录用户信息
      const userInfo = localStorage.getItem("userInfo")
        ? JSON.parse(localStorage.getItem("userInfo"))
        : {};

      let _data = {
        CID: this.formData.CID || 0,
        CCUSTOMER: this.formData.CCUSTOMER_NAME, // 客户
        CLOT_NO: this.formData.CLOT_NO, // 工单
        CITEM_NO: this.formData.CPRODUCT_MODEL, // 型号
        CRESP_PROCESS_ID: selectedProcess?.CPROCESS_ID || 0, // 工序ID
        CQTY: Number(this.formData.NQTY) || 0, // 数量
        CUNIT: this.formData.CUNIT?.toLowerCase() || "pnl", // 单位
        CAREA: Number(this.formData.NAREA) || 0, // 面积
        CAPPLY_NAME: userInfo.CDISPLAY_NAME || "", // 申请人
        CAPPLY_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), // 申请时间
        CNO: this.formData.CFORM_NO, // 编号
        CRESP_PROCESS_NAME: this.formData.CPROCESS_NAME, // 责任工序
        CREASON: this.formData.CRETURN_REASON, // 返工原因
        Mode: Mode, // 1:保存 2：提交
        RealName: userInfo.CDISPLAY_NAME || "", // 登录人姓名
        CUSER_CREATED: userInfo.CUSER_NAME || "00007747", // 登录人用户名
        AttachList: [],
        RecordList: [],
      };

      // 处理附件列表
      const uploadPromises = this.fileList?.map((item) => {
        if (!item.CPATH) {
          let param = new FormData();
          param.append("formFile", item.raw);
          return UploadAttaches(param).then((res) => {
            if (res.code === 200 && res.data.Success) {
              _data.AttachList.push({
                CPATH: res.data.Datas.CFILE_PATH,
              });
            } else {
              this.$message.error(res.data.Content);
            }
          });
        }
      });

      // 如果有已有的附件，添加到AttachList中
      if (this.AttachList?.length) {
        this.AttachList.forEach((item) => {
          _data.AttachList.push({
            CPATH: item.CPATH,
          });
        });
      }

      if (uploadPromises?.length) {
        Promise.all(uploadPromises)
          .then(() => {
            this.submitData(_data);
          })
          .catch((error) => {
            this.$message.error("上传过程中出现错误: " + error);
          });
      } else {
        this.submitData(_data);
      }
    },

    // 提交数据到服务器
    submitData(data) {
      if (this.InspectInfo.TEMPLATE_NAME != "翻磨钻咀/锣刀检查报告") {
        if (!this.InspectInfo.CRESULT) {
          this.$message.error("请选择处理Dis");
          return;
        }
      } else {
        this.InspectInfo.CTEMPLATE_TYPE = "5";
      }
      let params = {
        InspectInfo: this.InspectInfo,
        InspectItems: this.InspectItems,
      };
      params.InspectInfo.CINCOMING_DATE = params.InspectInfo.CINCOMING_DATE
        ? moment(params.InspectInfo.CINCOMING_DATE).format("YYYY-MM-DD")
        : null;
      // console.log('params', params)
      // return
      UpdateIQCData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(data.Mode === 1 ? "保存成功" : "提交成功");
          this.$emit("cancel");
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.IQCInspectDetail {
  height: calc(100vh - 180px);
  overflow: hidden;
  padding: 10px;
  background-color: #fff;
  display: flex;
  flex-direction: column;

  .content-row {
    display: flex;
    height: calc(100% - 140px);

    .content-col {
      min-width: 0;
      display: flex;
      flex-direction: column;

      &:first-child {
        flex: 0 0 calc(100% * 5 / 6);
      }

      &:last-child {
        flex: 0 0 calc(100% / 6);
      }

      .el-descriptions {
        height: 100%;
        display: flex;
        flex-direction: column;

        ::v-deep .el-descriptions__body {
          flex: 1;
          display: flex;
          flex-direction: column;

          .el-descriptions-item__content {
            height: 100%;
          }
        }
      }

      .remarks-box {
        height: 100%;
        margin: 0;
        background: #fafafa;
        padding: 15px;
        border-radius: 4px;
        overflow-y: auto;
      }
    }
  }

  ::v-deep {
    .el-upload--picture-card {
      width: 100px;
      height: 100px;
      line-height: 100px;
    }

    .vxe-modal--content {
      padding: 0;
    }

    .el-upload-list--picture-card .el-upload-list__item {
      width: 100px;
      height: 100px;
    }

    .el-descriptions-item__label {
      width: 120px;
      text-align: right;
      padding-right: 12px;
      font-weight: normal;
      color: #606266;
    }

    .el-descriptions-item__content {
      padding: 8px 12px;
    }

    .el-descriptions {
      margin-bottom: 0;
    }
  }

  .flex-row {
    display: flex;
    align-items: center;
  }

  .remarks-box {
    background: #fafafa;
    padding: 15px;
    border-radius: 4px;
    min-height: 300px;

    p {
      margin: 0;
      padding: 4px 0 4px 12px;
      line-height: 1.6;
      position: relative;
      color: #606266;
      font-size: 13px;

      &::before {
        content: "";
        position: absolute;
        left: 2px;
        top: 12px;
        width: 3px;
        height: 3px;
        background: #909399;
        border-radius: 50%;
      }
    }
  }

  /* 滚动条样式 */
  ::-webkit-scrollbar {
    width: 7px;
    height: 7px;
  }

  ::-webkit-scrollbar,
  ::-webkit-scrollbar-track-piece {
    background-color: transparent;
  }

  ::-webkit-scrollbar-thumb {
    border-radius: 5px;
    background-color: hsla(225, 4%, 58%, 0.3);
  }
}
</style>
