<template>
  <div class="IQCInspectAdd1">
    <div
      style="
        text-align: center;
        font-size: 18px;
        font-weight: bold;
        color: #000;
      "
    >
      {{ this.IQCTypeName }}
    </div>
    <div>
      <el-row style="margin-bottom: 10px">
        <!-- <el-col :span="8">
            <div>编号：{{ formData.CFORM_NO || 'FG-20250101-0002' }}</div>
          </el-col> -->
        <el-col :span="8">
          <div>日期：{{ formData.CAPPLICANT_TIME }}</div>
        </el-col>
      </el-row>
    </div>
    <el-row style="width: 100%; height: calc(100% - 60px); overflow: hidden">
      <div style="display: flex; height: 100%; overflow-y: auto">
        <el-col :span="24" style="height: 100%">
          <el-descriptions
            v-if="IQCType != 5"
            title=""
            direction="vertical"
            :column="4"
            border
          >
            <el-descriptions-item label="物料">
              <div
                v-if="
                  IQCType == 0 ||
                  IQCType == 1 ||
                  IQCType == 2 ||
                  IQCType == 5 ||
                  IQCType == 6 ||
                  IQCType == 7
                "
              >
                <el-input
                  v-model="InspectInfo.CMATERIAL"
                  size="mini"
                  placeholder="请输入物料"
                ></el-input>
              </div>
              <div v-else>
                <el-select
                  v-model="InspectInfo.CMATERIAL"
                  filterable
                  placeholder="请选择物料"
                  size="mini"
                  style="width: 100%"
                  @change="onChange2"
                >
                  <el-option
                    v-for="item in options[IQCType]"
                    :key="item"
                    :label="item"
                    :value="item"
                  >
                  </el-option>
                </el-select>
              </div>
            </el-descriptions-item>

            <el-descriptions-item label="规格">
              <el-input
                v-model="InspectInfo.CSPEC"
                size="mini"
                placeholder="请输入规格"
              ></el-input>
            </el-descriptions-item>

            <el-descriptions-item label="来料日期">
              <el-date-picker
                v-model="InspectInfo.CINCOMING_DATE"
                type="date"
                size="mini"
                style="width: 100%"
                placeholder="      请选择来料日期"
              ></el-date-picker>
            </el-descriptions-item>

            <el-descriptions-item label="供应商">
              <el-input
                v-model="InspectInfo.CSUPPLIER"
                size="mini"
                placeholder="请输入供应商"
              ></el-input>
            </el-descriptions-item>

            <el-descriptions-item label="数量">
              <el-input
                v-model="InspectInfo.CQUANTITY"
                size="mini"
                placeholder="请输入数量"
              ></el-input>
            </el-descriptions-item>

            <el-descriptions-item label="批次号">
              <el-input
                v-model="InspectInfo.CBATCH_NO"
                size="mini"
                placeholder="请输入批次号"
              ></el-input>
            </el-descriptions-item>

            <el-descriptions-item label="检测环境-温度">
              <el-input
                v-model="InspectInfo.CTEMPERATURE"
                size="mini"
                placeholder="请输入温度"
              ></el-input>
            </el-descriptions-item>

            <el-descriptions-item label="检测环境-湿度">
              <el-input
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
                      <el-button type="primary" size="mini" @click="add"
                        >新增</el-button
                      >
                    </div>
                  </template>
                  <div>
                    <vxe-table
                      border
                      align="center"
                      :data="inspectList[IQCType]"
                      height="400px"
                      ref="xTable"
                      width="100%"
                      :mouse-config="{ selected: true }"
                      :merge-cells="IQCType == 2 ? mergeCells : null"
                      :checkbox-config="{ range: true }"
                      :keyboard-config="{
                        isArrow: true,
                        isDel: true,
                        isEnter: true,
                        isTab: true,
                        isEdit: true,
                        isChecked: true,
                      }"
                      :edit-config="{ trigger: 'dblclick', mode: 'cell' }"
                    >
                      <vxe-column
                        title="序号"
                        type="seq"
                        width="5%"
                      ></vxe-column>
                      <vxe-column
                        field="CINSPECTION_ITEM"
                        :title="IQCType == 5 ? '尺寸' : '检查项目'"
                        width="14.5%"
                        :edit-render="
                          isEditable ? { autofocus: '.myinput' } : null
                        "
                        ><template #edit="{ row }">
                          <input
                            v-model="row.CINSPECTION_ITEM"
                            type="text"
                            class="myinput"
                          /> </template
                      ></vxe-column>
                      <vxe-column
                        field="CSPECIFICATION"
                        :title="IQCType == 5 ? '翻磨次数' : '检验规格'"
                        width="14.5%"
                        :edit-render="
                          isEditable ? { autofocus: '.myinput' } : null
                        "
                        ><template #edit="{ row }">
                          <input
                            v-model="row.CSPECIFICATION"
                            type="text"
                            class="myinput"
                          /> </template
                      ></vxe-column>
                      <vxe-column
                        field="CSAMPLE_SIZE"
                        :title="IQCType == 5 ? '检验数量' : '抽样数量'"
                        width="8%"
                        :edit-render="
                          isEditable ? { autofocus: '.myinput' } : null
                        "
                        ><template #edit="{ row }">
                          <input
                            v-model="row.CSAMPLE_SIZE"
                            type="text"
                            class="myinput"
                          /> </template
                      ></vxe-column>
                      <vxe-column
                        field="CRESULT"
                        :title="IQCType == 5 ? '抽检数量' : '检验结果'"
                        width="16%"
                        :edit-render="
                          isEditable ? { autofocus: '.myinput' } : null
                        "
                        ><template #edit="{ row }">
                          <input
                            v-model="row.CRESULT"
                            type="text"
                            class="myinput"
                          /> </template
                      ></vxe-column>
                      <vxe-column
                        field="CQUALIFIED"
                        :title="IQCType == 5 ? '刀面缺陷' : '合格数量'"
                        width="6.5%"
                        :edit-render="
                          isEditable ? { autofocus: '.myinput' } : null
                        "
                        ><template #edit="{ row }">
                          <input
                            v-model="row.CQUALIFIED"
                            type="text"
                            class="myinput"
                          /> </template
                      ></vxe-column>
                      <vxe-column
                        field="UNCQUALIFIED"
                        :title="IQCType === 5 ? '直径' : '不合格数量'"
                        width="8%"
                        :edit-render="
                          isEditable ? { autofocus: '.myinput' } : null
                        "
                        ><template #edit="{ row }">
                          <input
                            v-model="row.UNCQUALIFIED"
                            type="text"
                            class="myinput"
                          /> </template
                      ></vxe-column>

                      <vxe-column
                        field="CUCONFORMITY_RATE"
                        :title="IQCType === 5 ? '判定结果' : '不合格率'"
                        width="8%"
                        :edit-render="
                          isEditable ? { autofocus: '.myinput' } : null
                        "
                        ><template #edit="{ row }">
                          <input
                            v-model="row.CUCONFORMITY_RATE"
                            type="text"
                            class="myinput"
                          /> </template
                      ></vxe-column>
                      <vxe-column
                        field="CTEST_EQUIPMENT"
                        :title="IQCType == 5 ? '备注' : '检测仪器设备名称'"
                        width="14.5%"
                        :edit-render="
                          isEditable ? { autofocus: '.myinput' } : null
                        "
                        ><template #edit="{ row }">
                          <input
                            v-model="row.CTEST_EQUIPMENT"
                            type="text"
                            class="myinput"
                          /> </template
                      ></vxe-column>
                      <vxe-column v-if="isEditable" title="操作" width="6%">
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
                      <div v-if="IQCType != 5">
                        <span> 处理Dis： </span>
                        <el-radio-group v-model="InspectInfo.CRESULT">
                          <el-radio label="ACC">接受ACC</el-radio>
                          <el-radio label="REJ">不接受REJ</el-radio>
                        </el-radio-group>
                      </div>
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
                    <div style="margin-top: 10px">
                      附件上传：
                      <el-tag
                        v-for="item in AttachList"
                        @close="close1(item)"
                        :hit="false"
                        closable
                        :key="item.name"
                        effect="plain"
                        style="cursor: pointer; color: #409eff"
                      >
                        <span @click="edit(item)">
                          {{ item.name }}&nbsp;&nbsp;
                        </span>
                      </el-tag>
                    </div>
                    <el-upload
                      action="#"
                      style="margin-top: 10px"
                      list-type="picture-card"
                      :on-change="onChange"
                      :before-remove="handleRemove"
                      :file-list="fileList"
                      :auto-upload="false"
                    >
                      <i slot="default" class="el-icon-plus"></i>
                    </el-upload>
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
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";

export default {
  name: "IQCInspectAdd1",
  props: {
    IQCType: {
      type: Number,
      default: "",
    },
    IQCTypeName: {
      type: String,
      default: () => [],
    },
  },
  computed: {
    currentInspectGroup() {
      return this.inspectList[this.IQCType] || [];
    },
  },
  watch: {
    currentInspectGroup: {
      deep: true,
      handler(newGroup) {
        this.watchedRows = this.watchedRows || [];
        newGroup.forEach((item) => {
          if (this.watchedRows.indexOf(item) > -1) return;
          this.watchedRows.push(item);
          this.$watch(
            () => [item.CQUALIFIED, item.CSAMPLE_SIZE],
            () => this.calcConformity(item),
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
        { row: 4, col: 1, rowspan: 2 },
        { row: 4, col: 2, rowspan: 2 },
        { row: 4, col: 3, rowspan: 2 },
        // { row: 4, col: 5, rowspan: 2 },
        // { row: 4, col: 6, rowspan: 2 },
        // { row: 4, col: 7, rowspan: 2 },
        { row: 4, col: 8, rowspan: 2 },
      ],
      inspectList: [
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "依作业指导书",
            CSAMPLE_SIZE: "",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "生产日期",
            CSPECIFICATION:
              "生产日期到本厂收货的日期间隔不能超过此物料保存日期的1/3",
            CSAMPLE_SIZE: "整批全检",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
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
            CSAMPLE_SIZE: "1卷",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "PP尺寸",
            CSPECIFICATION: " 1260±2mm",
            CSAMPLE_SIZE: "1卷",
            CRESULT: "mm",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "卷尺CA-IQC-N08",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "挥发物",
            CSPECIFICATION: "＜0.1%",
            CSAMPLE_SIZE: "1卷",
            CRESULT: "%",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "烤箱CA-LAB-W18",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "树脂流动度",
            CSPECIFICATION: "±7%",
            CSAMPLE_SIZE: "1卷",
            CRESULT: "%",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "流动性实验压机CA-LAB-W03",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "树脂含量",
            CSPECIFICATION: "1.5%",
            CSAMPLE_SIZE: "1卷",
            CRESULT: "%",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "电子天平秤CA-LAB-N07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "凝胶化时间",
            CSPECIFICATION: "±20S",
            CSAMPLE_SIZE: "1卷",
            CRESULT: "S",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "凝胶测试仪CA-LAB-W16",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "ROHS测试",
            CSPECIFICATION: "符合客户ROHS要求",
            CSAMPLE_SIZE: "每批1次",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LAB-W07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "生产日期",
            CSPECIFICATION:
              "生产日期到本厂收货的日期间隔不能超过此物料保存日期的1/3",
            CSAMPLE_SIZE: "整批全检",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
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
            CSPECIFICATION: "  2mm/-0mm",
            CSAMPLE_SIZE: "1SH",
            CRESULT: "  mm",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "卷尺CA-IQC-NO8",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "对角线",
            CSPECIFICATION: " + mm/-0mm",
            CSAMPLE_SIZE: "1SH",
            CRESULT: "①  mm   ②  mm",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "卷尺CA-IQC-NO8",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "整体厚度",
            CSPECIFICATION: "± mm",
            CSAMPLE_SIZE: "1SH",
            CRESULT: "① ② ③ ④",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "千分尺CA-IQC-N06",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "铜箔厚度",
            CSPECIFICATION: " OZ± um",
            CSAMPLE_SIZE: "1SH",
            CRESULT: "① ② ③ ④ ⑤",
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
            CRESULT: "① ② ③ ④ ⑤",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "尺寸稳定性",
            CSPECIFICATION: "依(IPC-TM-650-2.4.39)",
            CSAMPLE_SIZE: "每批核对供应商COC报告",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "三次元",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "翘曲",
            CSPECIFICATION: "(IPC-TM-650-2.4.22)",
            CSAMPLE_SIZE: "每批核对供应商COC报告",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "大理石台面+塞规",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "△TG&CTE",
            CSPECIFICATION: "(IPC-TM-650-2.4.25)",
            CSAMPLE_SIZE: "每批核对供应商COC报告",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "TG测试仪",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "热应力",
            CSPECIFICATION: "288±5℃ 10s 3次 无气泡、裂纹、分层现象",
            CSAMPLE_SIZE: "每月每供应商每型号",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "锡炉CA-LABW01",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "剥离强度",
            CSPECIFICATION: "N/mm",
            CSAMPLE_SIZE: "每月每供应商每型号",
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
            CSAMPLE_SIZE:
              "每月每供应商每型号一个样品/无卤素板材每批测试一个样品",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LABW07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "生产日期",
            CSPECIFICATION:
              "生产日期到本厂收货的日期间隔不能超过此物料保存日期的1/3",
            CSAMPLE_SIZE: "整批全检",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
        ],
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "按SOP符合要求",
            CSAMPLE_SIZE: "桶",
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
              "核对采购订单、以及每桶标签上显示的颜色检测,不允许有色差现象.",
            CSAMPLE_SIZE: "1桶",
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
            CSAMPLE_SIZE: "桶",
            CRESULT: "① ② ③ ④ ⑤ ⑥ ⑦ ⑧ ⑨ ⑩ KG/桶",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "电子秤CA-IQC-N14",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "油墨粘度",
            CSPECIFICATION: "Pa.S",
            CSAMPLE_SIZE: "1桶",
            CRESULT: "Pa.S",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "粘度测试仪CA-WF-W01",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "HSF",
            CSPECIFICATION: "第三方检测报告和内部检测结果",
            CSAMPLE_SIZE: "1桶",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LABW07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "生产日期",
            CSPECIFICATION:
              "生产日期到本厂收货的日期间隔不能超过此物料保存日期的1/3",
            CSAMPLE_SIZE: "整批全检",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
        ],
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "按SOP符合要求",
            CSAMPLE_SIZE: "支",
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
            CSAMPLE_SIZE: "支",
            CRESULT: "mm",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "游标卡尺CA-IQC-N04",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "直径",
            CSPECIFICATION: "mm",
            CSAMPLE_SIZE: "支",
            CRESULT: "mm",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "千分尺CA-IQC-N06",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "刃长",
            CSPECIFICATION: "mm",
            CSAMPLE_SIZE: "支",
            CRESULT: "mm",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "游标卡尺CA-IQC-N04",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "HSF",
            CSPECIFICATION: "第三方检测报告和内部检测结果",
            CSAMPLE_SIZE: "1支",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LABW07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "生产日期",
            CSPECIFICATION:
              "生产日期到本厂收货的日期间隔不能超过此物料保存日期的1/3",
            CSAMPLE_SIZE: "整批全检",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
        ],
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
        // IQC 铜箔检验报告
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "依作业指导书",
            CSAMPLE_SIZE: "1",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "生产日期",
            CSPECIFICATION:
              "生产日期到本厂收货的日期间隔不能超过此物料保存日期的1/3",
            CSAMPLE_SIZE: "整批全检",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "HSF",
            CSPECIFICATION: "第三方检测报告及内部检测报告",
            CSAMPLE_SIZE: "每月每供应商每型号一个样品/无卤素每批测试一个样品",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LABW07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "尺寸",
            CSPECIFICATION: "1295±1mm",
            CSAMPLE_SIZE: "1",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "卷尺CA-IQC-NO8",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "铜厚",
            CSPECIFICATION: "15±1.5um",
            CSAMPLE_SIZE: "1",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "铜箔测量仪CA-IQC-N02",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "针孔测试",
            CSPECIFICATION:
              "取样6cm*6cm，如果有针孔,稀硫酸即渗到毛面, 而出现色斑,即为不合格",
            CSAMPLE_SIZE: "1",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "铜箔粗糙度",
            CSPECIFICATION: "依(IPC-TM-650 2.2.17）",
            CSAMPLE_SIZE: "每批核对供应商COC报告",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "粗糙度测试仪",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "高温（180℃）抗拉强度",
            CSPECIFICATION: "依(IPC-TM-650 2.4.8）",
            CSAMPLE_SIZE: "每批核对供应商COC报告",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "拉力测试仪",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "常温抗拉强度",
            CSPECIFICATION:
              "(IPC-4552/1）H/HOZ＞207MPa 1/1OZ＞276Mpa  2/2OZ＞276MPa",
            CSAMPLE_SIZE: "按(IPC-TM-650 2.2.18）每批核对供应商COC报告",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "拉力测试仪",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "高温（180℃）延伸率",
            CSPECIFICATION: "依(IPC-TM-650 2.4.8）",
            CSAMPLE_SIZE: "每批核对供应商COC报告",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "拉力测试仪",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "常温延伸率",
            CSPECIFICATION: "(IPC-4562/1）H/HOZ＞3(%) 1/1OZ＞3(%)  2/2OZ＞3(%)",
            CSAMPLE_SIZE: "按(IPC-TM-650 2.2.18）每批核对供应商COC报告",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "拉力测试仪",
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
        // IQC 垫板检验报告
        [
          {
            CINSPECTION_ITEM: "外观检查",
            CSPECIFICATION: "不允许有凹坑、划痕、污垢、色差、杂质、破损现象",
            CSAMPLE_SIZE: "5",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "生产日期",
            CSPECIFICATION:
              "生产日期到本厂收货的日期间隔不能超过此物料保存日期的1/3",
            CSAMPLE_SIZE: "整批全检",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "目视",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "ROHS测试",
            CSPECIFICATION: "第三方检测报告及内部检测报告结果",
            CSAMPLE_SIZE: "每月/每供应商/每型号取一个样品",
            CRESULT: "",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "RoHs测试仪CA-LABW07",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "尺寸",
            CSPECIFICATION: "±3mm",
            CSAMPLE_SIZE: "5",
            CRESULT: "mm",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "卷尺CA-IQC-NO8",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "厚度",
            CSPECIFICATION: "±0.1mm",
            CSAMPLE_SIZE: "1",
            CRESULT: "mm",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "千分尺CA-IQC-N06",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "密度",
            CSPECIFICATION: "0.85g/cm3",
            CSAMPLE_SIZE: "5",
            CRESULT: "g/cm3",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "重量/体积",
            CINSPECT_DATE: moment().format("YYYY-MM-DD HH:mm:ss"),
          },
          {
            CINSPECTION_ITEM: "硬度",
            CSPECIFICATION: "≥70HD",
            CSAMPLE_SIZE: "1",
            CRESULT: "HD",
            CQUALIFIED: "",
            UNCQUALIFIED: "",
            CUCONFORMITY_RATE: "",
            CTEST_EQUIPMENT: "邵氏硬度计",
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
        ],
      ], //检验列表
      currentCell: null, // 用于存储当前激活的单元格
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
        6: "铜箔",
        7: "垫板",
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
      Dis: null,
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
    };
  },
  created() {
    this.init();
  },
  mounted() {
    this.init();
    this.$nextTick(() => {
      this.isTableReady = true;
    });
  },

  methods: {
    //删除行
    removeReworkFlow(row) {
      const index = this.inspectList[this.IQCType].indexOf(row);
      if (index > -1) {
        this.inspectList[this.IQCType].splice(index, 1);
      }
    },
    // 根据抽样数量和合格数量推算不合格数量、不合格率
    calcConformity(item) {
      if (this.IQCType === 5) return;
      // 抽样数量有时是说明文字（如“按(IPC-TM-650 2.2.18）每批核对供应商COC报告”），
      // 只有整段文字中仅出现一个数字时才按数量计算，否则会把 650 误当成抽样数量
      const matched = String(item.CSAMPLE_SIZE ?? "")
        .trim()
        .match(/^\D*(\d+(?:\.\d+)?)\D*$/);
      const sampleSize = matched ? Number(matched[1]) : NaN;
      const qualified = item.CQUALIFIED;
      const qualifiedNum =
        qualified === "" || qualified === null || qualified === undefined
          ? NaN
          : Number(qualified);
      if (!isNaN(sampleSize) && sampleSize > 0 && !isNaN(qualifiedNum)) {
        const rate = (((sampleSize - qualifiedNum) / sampleSize) * 100).toFixed(
          2
        );
        item.UNCQUALIFIED = sampleSize - qualifiedNum;
        item.CUCONFORMITY_RATE = `${rate}%`;
      } else {
        item.CUCONFORMITY_RATE = "";
      }
    },
    add() {
      if (this.IQCType != 5) {
        this.inspectList[this.IQCType].push({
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
      } else {
        this.inspectList[this.IQCType].push({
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
      }
    },
    // 组件初始化数据
    init() {
      //初始化IQC物料
      // 铜箔、垫板与前三类一样，物料为固定默认值，直接带出
      if (this.IQCType < 3 || this.IQCType == 6 || this.IQCType == 7) {
        this.InspectInfo.CMATERIAL = this.options[this.IQCType];
      }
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

      // // 如果有附件列表，则初始化附件列表
      // if (this.data1?.AttachList?.length) {
      //     this.AttachList = [...this.data1.AttachList];
      //     this.AttachList.forEach(item => {
      //         item.name = item.CPATH.split('/')[item.CPATH.split('/').length - 1];
      //     });
      // }
    },

    // 文件改变时的处理方法
    handleFileChange(file) {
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

    // 获取Lot卡号列表
    getLotList(itemId = 0) {
      GetWorkOrderList({
        condition: "",
        itemId: itemId,
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // 确保每个选项都有唯一的CID
          this.options.workOrders = res.data.Datas.map((item) => ({
            ...item,
            CID: item.CID || Date.now(),
          }));
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },

    // 生产型号改变时更新Lot卡号列表
    onChange2(value) {
      // 更新责任工序ID
      const selectedProcess = this.options.processes.find(
        (item) => item.CPROCESS_NAME === value
      );
      if (selectedProcess) {
        this.formData.CRESP_PROCESS_ID = selectedProcess.CID;
      }

      const selectedModel = this.options.models.find(
        (item) => item.CITEM_NO === value
      );
      if (selectedModel) {
        this.getLotList(selectedModel.CITEM_ID || 0);
      }
    },
    onChange(file) {
      console.log("fileList", this.fileList);
      this.fileList.push(file);
    },

    // 修改后：返回 Promise 确保可等待
    async onSubmit(Mode) {
      try {
        if (!this.fileList.length) return true;

        const uploadPromises = this.fileList.map((item) => {
          if (!item.CPATH) {
            const param = new FormData();
            param.append("formFile", item.raw);
            return UploadAttaches(param).then((res) => {
              if (res.code === 200 && res.data.Success) {
                this.AttachList.push({
                  CPATH: res.data.Datas.CFILE_PATH,
                  CBID: 666, // 确保字段名正确
                });
              } else {
                throw new Error(res.data.Content || "文件上传失败");
              }
            });
          }
          return Promise.resolve();
        });

        await Promise.all(uploadPromises);
        this.fileList = []; // 清空临时文件列表
        return true;
      } catch (error) {
        this.$message.error("上传失败: " + error.message);
        return false;
      }
    },

    // 提交数据到服务器
    async submitData(data) {
      try {
        // 1. 触发文件上传并等待完成
        const uploadSuccess = await this.onSubmit();
        if (!uploadSuccess) return;

        // 2. 数据校验
        if (!this.InspectInfo.CRESULT && this.IQCType !== 5) {
          this.$message.error("请选择处理Dis");
          return;
        }
        // console.log('提交前 AttachList:', JSON.stringify(this.AttachList));
        // 3. 深拷贝参数
        const params = {
          InspectInfo: {
            ...this.InspectInfo,
            AttachList: JSON.parse(JSON.stringify(this.AttachList)), // 深拷贝 [!code focus]
            CINCOMING_DATE: this.InspectInfo.CINCOMING_DATE
              ? moment(this.InspectInfo.CINCOMING_DATE).format("YYYY-MM-DD")
              : null,
          },
          InspectItems: this.inspectList[this.IQCType],
        };

        // 4. 提交数据
        const res = await SaveData(params);
        console.log("实际提交参数:", JSON.stringify(params));
        if (res.code === 200 && res.data.Success) {
          this.$message.success(data.Mode === 1 ? "保存成功" : "提交成功");
          this.$emit("cancel");
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      } catch (err) {
        this.$message.error("提交失败: " + err.message);
        console.error("提交错误详情:", err);
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.IQCInspectAdd1 {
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
/* 强制显示输入框 */
.vxe-cell--edit .vxe-input--inner {
  display: inline-block !important;
  width: 100% !important;
}

/* 激活状态高亮 */
.vxe-table .vxe-body--column.col--current {
  background-color: #f3f9ff !important;
}
/* 添加调试样式 */
td[data-colid] {
  box-shadow: inset 0 0 2px rgba(255, 0, 0, 0.3);
}
td[data-colid].col--current {
  box-shadow: inset 0 0 0 2px #409eff;
}
</style>
