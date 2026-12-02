<template>
  <div class="SubStandardDisposal3">
    <div
      style="
        text-align: center;
        font-size: 18px;
        font-weight: bold;
        color: #000;
      "
    >
      不合格品处理单
    </div>
    <div>
      <el-row style="margin-bottom: 10px">
        <!-- <el-col :span="8">
          <span>
            申请单位：
          </span>
          <el-select filterable remote style="width:180px" size="mini" :disabled=disabled.未提交
            v-model="data.CAPPLICANT_DEPARTMENT" placeholder="请选择申请单位">
              <el-option v-for="item in options2" :key="item.CPROCESS_NO" :label="item.CPROCESS_NAME"
              :value="item.CPROCESS_NO"></el-option>
          </el-select>
        </el-col> -->
        <el-col :span="9">
          <div style="line-height: 28px">
            申请单位：{{ data.CAPPLICANT_DEPARTMENT }}
          </div>
        </el-col>
        <el-col :span="9">
          <div style="line-height: 28px">
            申请时间：{{ data.CAPPLICANT_TIME }}
          </div>
        </el-col>
        <el-col :span="6">
          <div style="line-height: 28px">不合格品单号：{{ data.CNG_NO }}</div>
        </el-col>
        <!-- <el-col :span="8">
          <span>编号：</span>
          <vxe-input size="mini" style="width:130px" v-model="data.CNG_NO" placeholder="编号"
            :disabled=disabled.未提交></vxe-input>
        </el-col> -->
      </el-row>
    </div>
    <el-row style="width: 100%; height: calc(100% - 60px); overflow: hidden">
      <div
        style="display: flex; height: 96%; overflow-y: auto; flex-wrap: wrap"
      >
        <el-col :span="24">
          <el-descriptions title="" direction="vertical" :column="7" border>
            <el-descriptions-item label="" :span="7">
              <div style="margin-bottom: 2px; padding: 4px">
                异常类型:
                <el-radio
                  label="0"
                  :value="0"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >来料</el-radio
                >
                <el-radio
                  label="1"
                  :value="1"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >制程</el-radio
                >
                <el-radio
                  label="2"
                  :value="2"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >FQA</el-radio
                >
                <el-radio
                  label="3"
                  :value="3"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >客诉</el-radio
                >
                <el-radio
                  label="4"
                  :value="4"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >退货</el-radio
                >
                <el-radio
                  label="5"
                  :value="5"
                  :disabled="disabled.未提交"
                  v-model="data.CABNORMAL_TYPE"
                  >其它：</el-radio
                >
                <vxe-input
                  size="mini"
                  style="width: 150px"
                  v-model="data.CABNORMAL_OHTER"
                  placeholder=""
                  :disabled="!(data.CABNORMAL_TYPE == '5') || disabled.未提交"
                ></vxe-input>
              </div>
            </el-descriptions-item>
            <el-descriptions-item label="不良类型" style="margin-bottom: 10px">
              <vxe-input
                size="mini"
                style="width: 120px"
                v-model="data.CNG_TYPE"
                placeholder=""
                :disabled="disabled.未提交"
              ></vxe-input>
              <!-- <el-select style="width:100%" size="mini" v-model="data.CNG_TYPE" placeholder="请选择不良类型"
                :disabled=disabled.未提交>
                <el-option v-for="item in CNG_TYPEList" :key="item.CID" :label="item.CDIC_NAME"
                  :value="item.CDIC_NAME"></el-option>
              </el-select> -->
            </el-descriptions-item>
            <!-- <el-descriptions-item label="产品型号">
              <el-input suffix-icon="el-icon-search" @focus="focus" style="width:150px" size="mini"
                v-model="data.CITEM_NO" placeholder="请选择产品型号" :disabled=disabled.未提交>
              </el-input>
            </el-descriptions-item> -->
            <el-descriptions-item label="料号/批号">
              <!-- <vxe-input size="mini" style="width:100%" v-model="data.CLOT" placeholder="料号/批号"
                :disabled=disabled.未提交></vxe-input> -->
              <el-select
                clearable
                filterable
                :filter-method="GetCitemIdItems"
                style="width: 180px"
                size="mini"
                :disabled="disabled.未提交"
                v-model="data.CLOT"
              >
                <el-option
                  v-for="item in CLOT_List"
                  :key="item.CITEM_ID"
                  :label="item.CITEM_NO"
                  :value="item.CITEM_NO"
                >
                </el-option>
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="Lot卡号">
              <!-- <vxe-input size="mini" style="width:100%" v-model="data.CLOT_NO" placeholder="Lot卡号"
                :disabled=disabled.未提交></vxe-input> -->
              <el-select
                clearable
                filterable
                :filter-method="getWorkOrder"
                style="width: 180px"
                size="mini"
                :disabled="disabled.未提交"
                v-model="data.CLOT_NO"
              >
                <el-option
                  v-for="item in workOrder"
                  :key="item.CSCAN_BARCODE"
                  :label="item.CSCAN_BARCODE"
                  :value="item.CSCAN_BARCODE"
                >
                </el-option>
              </el-select>
            </el-descriptions-item>
            <!-- <el-descriptions-item label="客户代码">
              <vxe-input size="mini" style="width:100px" v-model="data.CAPPLICANT_DEPARTMENT" placeholder="客户代码"
                :disabled=disabled.未提交></vxe-input>
            </el-descriptions-item> -->
            <el-descriptions-item label="发生工序">
              <el-select
                filterable
                remote
                style="width: 120px"
                size="mini"
                :disabled="disabled.未提交"
                v-model="data.CPROCESS_NAME"
                value-key="CPROCESS_NO"
                placeholder="请选择工序"
              >
                <el-option
                  v-for="item in options2"
                  :key="item.CPROCESS_NO"
                  :label="item.CPROCESS_NAME"
                  :value="item"
                ></el-option>
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="抽查数量">
              <el-input
                v-model="data.CHECK_NUMBER"
                style="width: 180px"
                placeholder="抽查数量"
                size="mini"
                :disabled="disabled.未提交"
                type="number"
                min="0"
              >
                <el-select
                  v-model="data.CUNIT"
                  slot="append"
                  style="width: 80px"
                >
                  <el-option label="PNL" value="PNL"></el-option>
                  <el-option label="PCS" value="PCS"></el-option>
                  <el-option label="SET" value="SET"></el-option>
                </el-select>
              </el-input>
            </el-descriptions-item>
            <el-descriptions-item label="不良数量">
              <vxe-input
                size="mini"
                style="width: 120px"
                v-model="data.CNG_NUMBER"
                type="number"
                min="0"
                placeholder="不良数量"
                :disabled="disabled.未提交"
              ></vxe-input>
            </el-descriptions-item>
            <el-descriptions-item label="不良率">
              <vxe-input
                size="mini"
                style="width: 120px"
                v-model="data.CNG_RATE"
                placeholder="不良率"
                :disabled="disabled.未提交"
              ></vxe-input
              >%
            </el-descriptions-item>
            <el-descriptions-item
              :span="6"
              :labelStyle="{ padding: '0' }"
              :contentStyle="{ padding: '0' }"
            >
              <el-descriptions title="" direction="vertical" :column="6" border>
                <el-descriptions-item
                  :span="6"
                  labelStyle="{ 'fontSize': '16p',fontWeight: 'bold',color: '#000', }"
                >
                  <template slot="label">
                    <span> 问题点描述： </span>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <vxe-textarea
                      placeholder=""
                      :autosize="{ minRows: 2, maxRows: 5 }"
                      v-model="data.ERROR_MSG"
                      :disabled="disabled.未提交"
                    ></vxe-textarea>

                    <div v-if="AttachList.length > 0" style="margin-top: 10px">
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
                    <!-- <el-upload action="#" list-type="picture-card" :on-change="onChange" :file-list="fileList"
                      :disabled=disabled.未提交 :auto-upload="false">
                      <i slot="default" class="el-icon-plus"></i>
                    </el-upload> -->
                    <!-- <div>
                      <vxe-table ref="xTable" border align="center" height="auto" show-overflow keep-source 
                        resizable :row-config="{ isHover: true, isCurrent: true }" :data="AttachList">
                        <vxe-column type="seq" title="序号" width="80"></vxe-column>
                        <vxe-column field="name" min-width="100" title="文件名称"></vxe-column>
                        <vxe-column field="" min-width="130" title="详情" fixed="right">
                          <template #default="{ row }">
                            <el-button type="text" @click='edit(row)'>查看</el-button>
                          </template>
                        </vxe-column>
                      </vxe-table>
                    </div> -->
                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 25%; line-height: 30px">
                        <span>
                          申请人： {{ data.CAPPLICANT_MAN }}&nbsp;&nbsp;{{
                            data.CAPPLICANT_TIME
                          }}
                        </span>
                      </div>
                      <div
                        style="width: 75%; line-height: 30px"
                        v-if="data.CSUPERVISE_MAN"
                      >
                        <span>
                          &nbsp;&nbsp;审批：
                          {{ data.CSUPERVISE_MAN }}&nbsp;&nbsp;{{
                            data.CSUPERVISE_TIME
                          }}&nbsp;&nbsp;&nbsp;意见：{{ data.CCONFIG_RESULT }}
                        </span>
                      </div>
                      <!-- <div style="width: 50%;">
                        <span>
                          单位主管：
                          <el-select filterable remote style="width:120px" size="mini" :disabled=disabled.未提交
                            v-model="data.CSUPERVISE_MAN" placeholder="请选择单位主管">
                            <el-option v-for="item in headUnitList" :key="item.CID" :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"></el-option>
                          </el-select>
                        </span>
                      </div> -->
                    </div>
                  </template>
                </el-descriptions-item>
                <el-descriptions-item :span="6">
                  <template slot="label">
                    <div
                      style="
                        font-size: 16px;
                        font-weight: bold;
                        color: #000;
                        text-align: center;
                      "
                    >
                      品质确认
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        品质部判定:
                        <el-radio
                          label="特采"
                          :value="0"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.品质确认"
                          >特采</el-radio
                        >
                        <el-radio
                          label="返工"
                          :value="1"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.品质确认"
                          >返工</el-radio
                        >
                        <el-radio
                          label="报废"
                          :value="2"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.品质确认"
                          >报废</el-radio
                        >
                        <el-radio
                          label="返修"
                          :value="3"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.品质确认"
                          >返修</el-radio
                        >
                        <el-radio
                          label="挑选"
                          :value="4"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.品质确认"
                          >挑选</el-radio
                        >
                      </div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        严重程度：
                        <el-radio
                          label="重大"
                          :value="0"
                          v-model="data.CQC_LEVEL"
                          :disabled="disabled.品质确认"
                          >重大</el-radio
                        >
                        <el-radio
                          label="中度"
                          :value="1"
                          v-model="data.CQC_LEVEL"
                          :disabled="disabled.品质确认"
                          >中度</el-radio
                        >
                        <el-radio
                          label="轻微"
                          :value="2"
                          v-model="data.CQC_LEVEL"
                          :disabled="disabled.品质确认"
                          >轻微</el-radio
                        >
                      </div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        责任归属
                        <el-radio
                          label="生产"
                          :value="0"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.品质确认"
                          >生产</el-radio
                        >
                        <el-radio
                          label="工艺"
                          :value="1"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.品质确认"
                          >工艺</el-radio
                        >
                        <el-radio
                          label="设备"
                          :value="2"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.品质确认"
                          >设备</el-radio
                        >
                        <el-radio
                          label="供应商"
                          :value="3"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.品质确认"
                          >供应商</el-radio
                        >
                        <el-radio
                          label="工程"
                          :value="4"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.品质确认"
                          >工程</el-radio
                        >
                        <el-radio
                          label="其它"
                          :value="5"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.品质确认"
                          >其它</el-radio
                        >
                        <vxe-input
                          size="mini"
                          style="width: 150px"
                          v-model="data.COTHER"
                          placeholder=""
                          :disabled="
                            !(data.CQC_CRES_BELONG == '其它') ||
                            disabled.品质确认
                          "
                        ></vxe-input>
                      </div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        责任工序：
                        <el-select
                          filterable
                          remote
                          style="width: 180px"
                          clearable
                          size="mini"
                          :disabled="
                            disabled.品质确认 ||
                            (data.CQC_CRES_BELONG != '生产' &&
                              data.CQC_CRES_BELONG != '工艺')
                          "
                          v-model="data.CPROC_NAME"
                          @change="
                            (e) => {
                              this.options4.forEach((item) => {
                                if (item.CPROCESS_NAME == e) {
                                  data.CPROC_ID = item.CID;
                                }
                              });
                            }
                          "
                          placeholder="请选择责任工序"
                        >
                          <!-- <el-option v-for="item in options3" :key="item.CDIC_CODE" :label="item.CDIC_NAME"
                            :value="item.CDIC_CODE"></el-option> -->
                          <el-option
                            v-for="item in options4"
                            :key="item.CID"
                            :label="item.CPROCESS_NAME"
                            :value="item.CPROCESS_NAME"
                          ></el-option>
                        </el-select>
                      </div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        处理意见:
                        <el-radio
                          label="暂停生产"
                          :disabled="disabled.品质确认"
                          v-model="data.CHAND_SUGGEST_ITEM"
                          >暂停生产</el-radio
                        >
                        <el-radio
                          label="评审在线产品"
                          :disabled="disabled.品质确认"
                          v-model="data.CHAND_SUGGEST_ITEM"
                          >评审在线产品</el-radio
                        >
                        <el-radio
                          label="评审库存品"
                          :disabled="disabled.品质确认"
                          v-model="data.CHAND_SUGGEST_ITEM"
                          >评审库存品</el-radio
                        >
                        <el-radio
                          label="评审已出货品"
                          :disabled="disabled.品质确认"
                          v-model="data.CHAND_SUGGEST_ITEM"
                          >评审已出货品</el-radio
                        >
                      </div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        <vxe-textarea
                          placeholder=""
                          :autosize="{ minRows: 2, maxRows: 3 }"
                          v-model="data.CHAND_SUGGEST"
                          :disabled="disabled.品质确认"
                        >
                        </vxe-textarea>
                      </div>
                      <div style="margin-top: 10px; display: flex; width: 100%">
                        <div style="width: 25%; line-height: 30px">
                          <span>
                            确认人: {{ data.CIS_CONFIG_MAN_PZ }}&nbsp;&nbsp;{{
                              data.CIS_CONFIG_TIME_PZ
                            }}
                          </span>
                        </div>
                        <div
                          style="width: 75%; line-height: 30px"
                          v-if="data1.CSUPERVISE_MAN_PZ"
                        >
                          <span>
                            &nbsp;&nbsp;审批:
                            {{ data1.CSUPERVISE_MAN_PZ }}&nbsp;&nbsp;{{
                              data1.CSUPERVISE_TIME_PZ
                            }}&nbsp;&nbsp;&nbsp;意见：{{
                              data1.CCONFIG_RESULT_PZ
                            }}
                          </span>
                        </div>
                        <!-- <div style="width: 50%;">
                          <span>
                            单位主管:
                            <el-select filterable remote style="width:120px" size="mini" :disabled=disabled.品质确认
                              v-model="data.CQC_CSUPERVISE_MAN" placeholder="请选择单位主管">
                              <el-option v-for="item in headUnitList" :key="item.CDISPLAY_NAME"
                                :label="item.CDISPLAY_NAME" :value="item.CDISPLAY_NAME"></el-option>
                            </el-select>
                          </span>
                        </div> -->
                      </div>
                    </div>
                  </template>
                </el-descriptions-item>
                <!-- <el-descriptions-item :span="6">
                  <template slot="label">
                    <div style="font-size: 16px;font-weight: bold;color: #000;text-align: center;">
                      责任归属确认
                    </div>
                  </template>
                  <template>
                    <div>
                      <div style="margin-top: 10px; display: flex;width: 100%">
                        <div style="width: 50%;line-height:30px;">
                          <span>
                            责任归属人: {{ data.CRES_HAVE_MAN }}&nbsp;&nbsp;{{ data.CRES_HAVE_MAN_TIME }}
                          </span>
                        </div>
                      </div>
                    </div>

                  </template>
                </el-descriptions-item> -->

                <el-descriptions-item :span="6">
                  <template slot="label">
                    <div
                      style="
                        font-size: 16px;
                        font-weight: bold;
                        color: #000;
                        text-align: center;
                      "
                    >
                      工艺部跟进（含返修方法）
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <vxe-textarea
                      placeholder=""
                      :autosize="{ minRows: 2, maxRows: 5 }"
                      v-model="data.GY_REMARK"
                      :disabled="disabled.工艺部跟进"
                    >
                    </vxe-textarea>
                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 25%; line-height: 30px">
                        <span>
                          工艺工程师： {{ data.GY_CONFIRM_MAN }}&nbsp;&nbsp;{{
                            data.GY_CONFIRM_TIME
                          }}
                        </span>
                      </div>
                      <div style="width: 75%; line-height: 30px">
                        <span v-if="data.GY_CSUPERVISE_MAN">
                          &nbsp;&nbsp;审批：
                          {{ data.GY_CSUPERVISE_MAN }}&nbsp;&nbsp;{{
                            data.GY_CSUPERVISE_TIME
                          }}&nbsp;&nbsp;&nbsp;意见：{{
                            data.CCRES_SUPERVISE_RESULT
                          }}
                        </span>
                      </div>
                      <!-- <div style="width: 50%;">
                        <span>
                          单位主管:
                          <el-select filterable remote style="width:120px" size="mini" :disabled=disabled.工艺部跟进
                            v-model="data.GY_CSUPERVISE_MAN" placeholder="请选择单位主管">
                            <el-option v-for="item in headUnitList" :key="item.CID" :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"></el-option>
                          </el-select>
                        </span>
                      </div> -->
                    </div>
                  </template>
                </el-descriptions-item>

                <el-descriptions-item :span="6">
                  <template slot="label">
                    <div
                      style="
                        font-size: 16px;
                        font-weight: bold;
                        color: #000;
                        text-align: center;
                      "
                    >
                      原因分析（责任部门）
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <vxe-textarea
                      :autosize="{ minRows: 5, maxRows: 5 }"
                      placeholder=""
                      v-model="data.CCAUSE_ANALYSIS"
                      :disabled="disabled.责任部门原因分析"
                    >
                    </vxe-textarea>
                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 50%; line-height: 30px">
                        <span>
                          分析人：{{ data.CRES_CONFIRM_MAN }}&nbsp;&nbsp;{{
                            data.CRES_CONFIRM_TIME
                          }}
                        </span>
                      </div>
                      <div style="width: 75%; line-height: 30px">
                        <span v-if="data.CRES_SUPERVISE">
                          &nbsp;&nbsp;审批：
                          {{ data.CRES_SUPERVISE }}&nbsp;&nbsp;{{
                            data.CRES_SUPERVISE_TIME
                          }}&nbsp;&nbsp;&nbsp;意见：{{
                            data.CRES_SUPERVISE_RESULT1
                          }}
                        </span>
                      </div>
                      <!-- <div style="width: 50%;">
                        <span>
                          单位主管:
                          <el-select filterable remote style="width:120px" size="mini" :disabled=disabled.原因分析
                            v-model="data.CRES_SUPERVISE" placeholder="请选择单位主管">
                            <el-option v-for="item in headUnitList" :key="item.CID" :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"></el-option>
                          </el-select>
                        </span>
                      </div> -->
                    </div>
                  </template>
                </el-descriptions-item>

                <el-descriptions-item :span="6">
                  <template slot="label">
                    <div
                      style="
                        font-size: 16px;
                        font-weight: bold;
                        color: #000;
                        text-align: center;
                      "
                    >
                      <span>纠正和预防措施（责任部门和工艺部）</span>
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <div style="margin-bottom: 2px; padding: 4px">
                      <el-radio
                        label="修订SOP"
                        value="修订SOP"
                        :disabled="
                          disabled.纠正和预防措施 &&
                          disabled.纠正和预防措施工艺确认
                        "
                        v-model="data.CACTION_RULE"
                        >修订SOP</el-radio
                      >
                      <el-radio
                        label="修订SIP"
                        value="修订SIP"
                        :disabled="
                          disabled.纠正和预防措施 &&
                          disabled.纠正和预防措施工艺确认
                        "
                        v-model="data.CACTION_RULE"
                        >修订SIP</el-radio
                      >
                      <el-radio
                        label="修订FMEA"
                        value="修订FMEA"
                        :disabled="
                          disabled.纠正和预防措施 &&
                          disabled.纠正和预防措施工艺确认
                        "
                        v-model="data.CACTION_RULE"
                        >修订FMEA</el-radio
                      >
                      <el-radio
                        label="修订CP"
                        value="修订CP"
                        :disabled="
                          disabled.纠正和预防措施 &&
                          disabled.纠正和预防措施工艺确认
                        "
                        v-model="data.CACTION_RULE"
                        >修订CP</el-radio
                      >
                      <el-radio
                        label="其它"
                        value="其它"
                        :disabled="
                          disabled.纠正和预防措施 &&
                          disabled.纠正和预防措施工艺确认
                        "
                        v-model="data.CACTION_RULE"
                        >其它</el-radio
                      >
                      <vxe-input
                        size="mini"
                        style="width: 150px"
                        :disabled="
                          !(data.CACTION_RULE == '其它') ||
                          (disabled.纠正和预防措施 &&
                            disabled.纠正和预防措施工艺确认)
                        "
                        v-model="data.CACTION_RULE_OTHER"
                        placeholder=""
                      ></vxe-input>
                    </div>
                    <vxe-textarea
                      :autosize="{ minRows: 5, maxRows: 5 }"
                      placeholder=""
                      v-model="data.CDISPOSAL_OPINION"
                      :disabled="
                        disabled.纠正和预防措施 &&
                        disabled.纠正和预防措施工艺确认
                      "
                    >
                    </vxe-textarea>
                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 50%; line-height: 30px">
                        <span>
                          责任单位工程师：{{ data.CACTION_CRES_SUPERVISE }}
                          &nbsp;&nbsp;工艺部：
                          <el-select
                            filterable
                            remote
                            style="width: 120px"
                            size="mini"
                            v-if="data.CCURR_NODE == '纠正和预防措施'"
                            :disabled="disabled.纠正和预防措施"
                            v-model="data.NextDealEmp"
                            value-key="cid"
                            placeholder="选择工艺工程师"
                          >
                            <!-- <el-option v-for="item in options3" :key="item.CDIC_CODE" :label="item.CDIC_NAME"
                              :value="item.CDIC_CODE"></el-option> -->
                            <!-- <el-option v-for="item in options3" :key="item.CPROCESS_NO" :label="item.CPROCESS_NAME"
                              :value="item.CPROCESS_NO"></el-option> -->
                            <el-option
                              v-for="imte in options3"
                              :key="imte.corg_id"
                              :label="imte.cdisplay_name"
                              :value="imte"
                            >
                            </el-option>
                          </el-select>

                          <span v-else>{{ data.CACTION_GY_SUPERVISE }}</span>
                          &nbsp;&nbsp;完成日期：{{ data.CACTION_TIME }}
                        </span>
                      </div>

                      <!-- <div style="width: 25%;line-height:30px;">
                       
                      </div>
                      <div style="width: 25%;line-height:30px;">
                        <span>
                         
                        </span>
                      </div> -->

                      <div
                        style="width: 50%; line-height: 30px"
                        v-if="data.CACTION_CRES_MANAGE"
                      >
                        <span>
                          &nbsp;&nbsp;责任单位经理：{{
                            data.CACTION_CRES_MANAGE
                          }}
                          &nbsp;&nbsp;{{
                            data.CACTION_CRES_MANAGE_TIME
                          }}
                          &nbsp;&nbsp;&nbsp;意见：{{
                            data.CCRES_SUPERVISE_RESULT2
                          }}
                          <!-- <el-select filterable remote style="width:120px" size="mini" :disabled=disabled.纠正和预防措施
                            v-model="data.CACTION_CRES_MANAGE" placeholder="请选择单位主管">
                            <el-option v-for="item in headUnitList" :key="item.CID" :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"></el-option>
                          </el-select> -->
                        </span>
                      </div>
                    </div>
                  </template>
                </el-descriptions-item>

                <el-descriptions-item :span="6">
                  <template slot="label">
                    <div
                      style="
                        font-size: 16px;
                        font-weight: bold;
                        color: #000;
                        text-align: center;
                      "
                    >
                      跟进验证（品质部）
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <div style="margin-bottom: 2px; padding: 4px">
                      <el-radio
                        label="结案"
                        :disabled="disabled.品质部跟进验证"
                        v-model="data.CQC_FOLLOW_UP"
                        >结案</el-radio
                      >
                      <el-radio
                        label="继续跟进"
                        :disabled="disabled.品质部跟进验证"
                        v-model="data.CQC_FOLLOW_UP"
                        >继续跟进</el-radio
                      >
                      <el-radio
                        label="重新发出CAR"
                        :disabled="disabled.品质部跟进验证"
                        v-model="data.CQC_FOLLOW_UP"
                        >重新发出CAR</el-radio
                      >
                      &ensp;&ensp; 编号:<vxe-input
                        size="mini"
                        style="width: 150px"
                        v-model="data.CQC_FOLLOW_UP_NO"
                        placeholder=""
                        :disabled="
                          !(data.CQC_FOLLOW_UP == '重新发出CAR') ||
                          disabled.品质部跟进验证
                        "
                      ></vxe-input>
                    </div>
                    <vxe-textarea
                      :autosize="{ minRows: 5, maxRows: 5 }"
                      placeholder=""
                      v-model="data.CQC_FOLLOW_UP_REMARK"
                      :disabled="disabled.品质部跟进验证"
                    >
                    </vxe-textarea>
                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 50%; line-height: 30px">
                        <span>
                          跟进人：{{
                            data.CQC_FOLLOW_UP_MAN
                          }}
                          &nbsp;&nbsp;跟进日期：{{ data.CQC_FOLLOW_UP_TIME }}
                        </span>
                      </div>
                      <div
                        style="width: 50%; line-height: 30px"
                        v-if="data.CQC_FOLLOW_UP_SUPERVISE"
                      >
                        <span>
                          &nbsp;&nbsp;主管审批:{{
                            data.CQC_FOLLOW_UP_SUPERVISE
                          }}
                          &nbsp;&nbsp;{{
                            data.CQC_FOLLOW_UP_SUPERVISE_TIME
                          }}
                          &nbsp;&nbsp;&nbsp;意见：{{
                            data.CCRES_SUPERVISE_RESULT3
                          }}
                          <!-- <el-select filterable remote style="width:120px" size="mini" :disabled=disabled.纠正和预防措施
                            v-model="data.CACTION_CRES_MANAGE" placeholder="请选择单位主管">
                            <el-option v-for="item in headUnitList" :key="item.CID" :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"></el-option>
                          </el-select> -->
                        </span>
                      </div>
                      <!-- <div style="width: 33%;">
                        <span>
                          单位主管:
                          <el-select filterable remote style="width:120px" size="mini" :disabled=disabled.品质部跟进验证
                            v-model="data.CQC_FOLLOW_UP_SUPERVISE" placeholder="请选择单位主管">
                            <el-option v-for="item in headUnitList" :key="item.CID" :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"></el-option>
                          </el-select>
                        </span>
                      </div> -->
                      <div style="width: 33%; line-height: 30px">
                        <span> </span>
                      </div>
                    </div>
                  </template>
                </el-descriptions-item>

                <el-descriptions-item :span="6">
                  <template slot="label">
                    <div
                      style="
                        text-align: center;
                        font-size: 16px;
                        font-weight: bold;
                        color: #000;
                      "
                    >
                      部门经理审批
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <el-descriptions title="" :column="2" border>
                      <el-descriptions-item label="生产">
                        <span>
                          {{ formData1.CDEAL_MAN }}&emsp;<span
                            v-if="formData1.CDATETIME_MODIFIED"
                            >【{{ formData1.CDATETIME_MODIFIED }}】</span
                          >&emsp;{{ formData1.CCONTENT }}
                        </span>
                        <br />
                        <span
                          style="color: red"
                          v-if="formData1.CDEAL_RESULT == '2'"
                          >退回节点：{{ formData1.CRETURN_TO_NODE_NAME }}</span
                        >
                      </el-descriptions-item>
                      <el-descriptions-item label="计划">
                        <span>
                          {{ formData4.CDEAL_MAN }}&emsp;<span
                            v-if="formData4.CDATETIME_MODIFIED"
                            >【{{ formData4.CDATETIME_MODIFIED }}】</span
                          >
                          &emsp;{{ formData4.CCONTENT }}
                        </span>
                        <br />
                        <span
                          style="color: red"
                          v-if="formData4.CDEAL_RESULT == '2'"
                          >退回节点：{{ formData4.CRETURN_TO_NODE_NAME }}</span
                        >
                      </el-descriptions-item>
                      <el-descriptions-item label="工艺">
                        <span>
                          {{ formData2.CDEAL_MAN }}&emsp;<span
                            v-if="formData2.CDATETIME_MODIFIED"
                            >【{{ formData2.CDATETIME_MODIFIED }}】</span
                          >&emsp;{{ formData2.CCONTENT }}
                        </span>
                        <br />
                        <span
                          style="color: red"
                          v-if="formData2.CDEAL_RESULT == '2'"
                          >退回节点：{{ formData2.CRETURN_TO_NODE_NAME }}</span
                        >
                      </el-descriptions-item>
                      <el-descriptions-item label="采购">
                        <span>
                          {{ formData5.CDEAL_MAN }}&emsp;
                          <span v-if="formData5.CDATETIME_MODIFIED"
                            >【{{ formData5.CDATETIME_MODIFIED }}】</span
                          >&emsp;{{ formData5.CCONTENT }}
                        </span>
                        <br />
                        <span
                          style="color: red"
                          v-if="formData5.CDEAL_RESULT == '2'"
                          >退回节点：{{ formData5.CRETURN_TO_NODE_NAME }}</span
                        >
                      </el-descriptions-item>
                      <el-descriptions-item label="品质">
                        <span v-if="formData3.CDATETIME_MODIFIED">
                          {{ formData3.CDEAL_MAN }}&emsp;【{{
                            formData3.CDATETIME_MODIFIED
                          }}】&emsp;{{ formData3.CCONTENT }}
                        </span>
                        <br />
                        <span
                          style="color: red"
                          v-if="formData3.CDEAL_RESULT == '2'"
                          >退回节点：{{ formData3.CRETURN_TO_NODE_NAME }}</span
                        >
                      </el-descriptions-item>
                      <el-descriptions-item label="总经理/其它">
                        <span v-if="formData6.CDATETIME_MODIFIED">
                          {{ formData6.CDEAL_MAN }}&emsp;【{{
                            formData6.CDATETIME_MODIFIED
                          }}】&emsp;{{ formData6.CCONTENT }}
                        </span>
                        <br />
                        <span
                          style="color: red"
                          v-if="formData6.CDEAL_RESULT == '2'"
                          >退回节点：{{ formData6.CRETURN_TO_NODE_NAME }}</span
                        >
                      </el-descriptions-item>
                    </el-descriptions>
                  </template>
                </el-descriptions-item>
              </el-descriptions>
            </el-descriptions-item>
            <el-descriptions-item
              label="备注说明"
              :span="1"
              :contentStyle="{ padding: '1em', display: 'block' }"
              :labelStyle="{
                width: '200px',
                fontSize: '16p',
                fontWeight: 'bold',
                color: '#000',
              }"
            >
              1、由发现异常工序开出不合格品处理单给品质部初步判定；<br />
              2、品质部进行判定确认，确认不良板的可重工性、严重度和责任归属并给出处理意见；<br />
              3、工艺部对品质部做出的判断做进一步的纠正及改进提出，有效控制问题的再发生；<br />
              4、责任部门分析发生的原因；供应商来料问题由IQC要求供应商分析。<br />
              5.责任部门提供纠正预防措施后，工艺部再次确认。<br />
              6、品质部跟进纠正预防措施的有效性直至问题关闭。<br />
              7、工序在未接到核准单之前，不良板一律不允许私自处理，重工板须做好重工记录。<br />
              8、中度以上问题点必须由品质经理或其授权人审批；如问题较大必须由总经理审批。<br />
              9、轻微和特采问题点视情况可不用原因分析和改善对策详细定义和流程参照《不合格品处理程序》<br />
            </el-descriptions-item>
          </el-descriptions>
        </el-col>
      </div>
    </el-row>
    <vxe-modal v-model="showEdit1" width="600" @close="close('form')">
      <template #title>
        <span>{{ "选择产品" }}</span>
      </template>
      <template #default>
        <span>关键字：</span>
        <el-input
          style="width: 180px; margin: 0 10px"
          size="mini"
          v-model="keyword"
          placeholder="请输入关键字查询"
          @keyup.enter.native="onSubmit1"
        />
        <el-button
          size="mini"
          type="primary"
          content="查询"
          icon="el-icon-search"
          @click="onSubmit1"
          >查询</el-button
        >
        <el-button
          type="info"
          content="重置"
          @click="reset1"
          size="mini"
          icon="el-icon-refresh-right"
          >重置</el-button
        >
        <vxe-table
          style="margin-top: 10px"
          border
          ref="xTable3"
          :loading="loading1"
          :data="options1"
          height="400"
          keep-source
          :column-config="{ resizable: true }"
          show-overflow
          :row-config="{ isCurrent: true, isHover: true }"
        >
          <vxe-column sortable type="radio" width="60"></vxe-column>
          <vxe-column sortable title="工单号" field="CORDER_NO"></vxe-column>
          <vxe-column sortable title="产品型号" field="CITEM_NO"></vxe-column>
          <vxe-column sortable title="客户编码" field="CUST_CODE"></vxe-column>
        </vxe-table>
        <!-- 分页 -->
        <br />
        <vxe-pager
          align="right"
          size="small"
          @page-change="pageChange1"
          :current-page.sync="pageParams1.currentPage"
          :page-size.sync="pageParams1.pageSize"
          :total="pageParams1.totalResult"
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
        <div style="text-align: right; margin-top: 10px">
          <el-button size="small" @click="showEdit1 = false">取消</el-button>
          <el-button size="small" type="primary" @click="onok">确定</el-button>
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetByParentCode,
  GetAll,
  GetItemInfo,
  AddDefectiveData,
  Examine,
  GetRoleAllUser,
  workOrder,
  GetCitemIdItems,
  UploadAttaches,
} from "../../views/DispositionNonconformity/Api";
import {
  SaveQualityConfirm,
  ExamineBill,
  SaveFollowUp,
  SaveReasonAnaly,
  SavePrecaution,
  SaveVerify,
  GetEgineerListForGY,
  GetProcessList,
} from "../../views/NonconformingProductApproved/Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "SubStandardDisposal3",
  props: {
    Rowdata: {
      type: Object,
      default: () => {
        return {};
      },
    },
    data1: {
      type: Object,
      default: () => {
        return {};
      },
    },
    permissionsList: {
      type: Array,
      default: () => {
        return [];
      },
    },
  },
  data() {
    return {
      condition: "",
      loading: true, //表格加载中
      loading1: false, //表格加载中
      tableData: [], //表格数据
      tableData1: [], //表格数据
      dataValue: [],
      particularsData: {},
      name: "", //搜索框
      title: "",
      showEdit: false,
      show: false,
      unit: "PNL",
      machineOptions: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      rowObj: {},
      checkList: "",
      headUnitList: [],
      headUnitList1: [],
      data: {
        // 工序名称
        CUNIT: "PNL",
        CPROC_NAME: null,
        CPROC_ID: null,
        CPROCESS_NAME: null,
        // 申请单位
        CAPPLICANT_DEPARTMENT: null,
        // 问题描述
        ERROR_MSG: null,

        // 申请人
        CAPPLICANT_MAN: null,

        // 申请时间
        CAPPLICANT_TIME: null,

        // 主管确认
        CSUPERVISE_MAN: null,

        // 主管确认时间
        CSUPERVISE_TIME: null,
        CCONFIG_RESULT: null,

        // 责任工序
        CDISPOSAL_OPINION: null,

        // 品质确认人
        CIS_CONFIG_MAN_PZ: null,

        // 品质确认时间
        CIS_CONFIG_TIME_PZ: null,

        // 原因分析
        CCAUSE_ANALYSIS: null,

        // 改善措施
        CACTION: null,

        // 品质审核人
        CQC_AUDIT_MAN: null,

        // 品质审核时间
        CQC_AUDIT_TIME: null,

        // 生产部部门经理审批
        CAUDITMSG_SC: null,

        // 工艺部部门经理审批
        CAUDITMSG_GY: null,

        // 品质部部门经理审批
        CAUDITMSG_PZ: null,

        // 总经办部门经理审批
        CAUDITMSG_ZJB: null,

        // 不良类型描述(不良类型其他)
        CABNORMAL_OHTER: null,

        // 不良类型
        CABNORMAL_TYPE: null,

        // 料号/批号
        CLOT: null,

        // Lot卡号
        CLOT_NO: null,

        // 抽查数量
        CHECK_NUMBER: null,

        // 不良数量
        CNG_NUMBER: null,

        // 不良率
        CNG_RATE: null,

        // 品质部判定
        CQC_RULE: null,

        // 严重程度(品质部认为的严重程度)
        CQC_LEVEL: null,

        // 责任归属
        CQC_CRES_BELONG: null,

        // 责任归属其他描述
        COTHER: null,

        // 处理意见
        CHAND_SUGGEST_ITEM: null,
        CHAND_SUGGEST: null,

        // 品质审核人意见
        CQC_CONFIRM_REMARK: null,

        // 品质主管确认
        CQC_CSUPERVISE_MAN: null,

        // 品质主管确认时间
        CQC_CSUPERVISE_TIME: null,

        // 工艺部跟进：(含返修方法)
        GY_REMARK: null,

        // 工艺部确认人(工艺工程师)
        GY_CONFIRM_MAN: null,

        // 工艺部确认时间
        GY_CONFIRM_TIME: null,

        // 工艺部主管确认
        GY_CSUPERVISE_MAN: null,

        // 工艺部主管确认时间
        GY_CSUPERVISE_TIME: null,

        // 分析人(责任部门(原因分析))
        CRES_CONFIRM_MAN: null,

        // 分析人确认时间(责任部门(原因分析))
        CRES_CONFIRM_TIME: null,

        // 改善措施确定(纠正和预防措施)
        CACTION_RULE: null,

        // 改善措施确定(纠正和预防措施)其它
        CACTION_RULE_OTHER: null,

        // 责任工序主管(改善措施确定)
        CACTION_CRES_SUPERVISE: null,

        // 责任工序主管确认时间(改善措施确定)
        CACTION_CRES_SUPERVISE_TIME: null,

        // 工艺部(改善措施确定)
        CACTION_GY_SUPERVISE: null,
        NextDealEmp: null,

        // 工艺部确认时间(改善措施确定)
        CACTION_GY_SUPERVISE_TIME: null,

        // 时间(改善措施确定)
        CACTION_TIME: null,

        // 责任工序经理(改善措施确定)
        CACTION_CRES_MANAGE: null,

        // 责任工序经理确认时间(改善措施确定)
        CACTION_CRES_MANAGE_TIME: null,
        CACTION_CRES_MANAGE_TIME: null,

        // 跟进验证（品质部）
        CQC_FOLLOW_UP: null,

        // 编号(跟进验证（品质部）)
        CQC_FOLLOW_UP_NO: null,

        // 描述(跟进验证（品质部）)
        CQC_FOLLOW_UP_REMARK: null,

        // 跟进人（品质部）
        CQC_FOLLOW_UP_MAN: null,

        // 跟进人确认（品质部）
        CQC_FOLLOW_UP_MAN_TIME: null,

        // 单位主管（跟进验证，品质部）
        CQC_FOLLOW_UP_SUPERVISE: null,

        // 单位主管确认时间（跟进验证，品质部）
        CQC_FOLLOW_UP_SUPERVISE_TIME: null,

        // 跟进验证日期
        CQC_FOLLOW_UP_TIME: null,

        // 计划部部门经理审批
        CAUDITMSG_JH: null,

        // 采购部部门经理审批
        CAUDITMSG_CG: null,

        // 记录保存年数
        SAVE_TIME: null,

        // 不合格品表单编号
        CNG_NO: null,
        // 当前流程
        CCURR_NODE: null,
        // 不良类型
        CNG_TYPE: null,
        // 责任主管(原因分析）
        CRES_SUPERVISE: null,
        // 责任归属人
        CRES_HAVE_MAN: null,
        // 责任归属人确认时间
        CRES_HAVE_MAN_TIME: null,
        // 责任归属人主管
        CRES_HAVE_SUPERVISE: null,
      },
      CNG_TYPEList: [], //不良类型
      options2: [], //工序
      options3: [], //工序
      options4: [], //工序
      workOrder: [], //工单
      AttachList: [], //工单
      fileList: [], //工单
      CLOT_List: [], //LOT
      options1: [], //产品
      GetRoleAll: [205359627268166, 212468888121414], //权限主管列表
      CCURR_NODE: [
        "未提交",
        "品质确认",
        "责任归属确认",
        "工艺部跟进",
        "责任部门原因分析",
        "纠正和预防措施",
        "纠正和预防措施工艺确认",
        "品质部跟进验证",
        "部门经理审批",
        "完成",
      ],
      permissions: [
        "UN-01", //不合格品申请人
        "UN-02", //不合格品 品质部主管确认
        // "UN-03",//不合格品品质确认
        // 'UN-04', //不合格品责任工序确认
        // 'UN-06',//不合格品责任工序QE
        // 'UN-07',//不合格品品质审核
        // 'UN-08', //品质部
        // 'UN-09',//生产部
        // 'UN-10',//IQC-供应商
        // 'UN-11',//其他角色
        // 'UN-12',//其他角色
        // 'UN-13',//其他角色
        // 'UN-14',//其他角色
      ],
      disabled: {
        未提交: true,
        品质确认: true,
        责任归属确认: true,
        工艺部跟进: true,
        责任部门原因分析: true,
        纠正和预防措施: true,
        纠正和预防措施工艺确认: true,
        品质部跟进验证: true,
        部门经理审批: true,
      },
      displayPage: [],
      formData1: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
        RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData2: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
        RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData3: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
        RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData4: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
        RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData5: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
        RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      formData6: {
        Id: 0, // 业务表单ID
        NodeId: 0, //节点ID
        NodeName: "", //节点名称(申请审批/品质确认审批/工艺部跟进审批/责任部门原因分析审批/纠正和预防措施工艺确认审批/品质部品质部跟进验证审批)
        DealResult: "1", //1:同意 2：退回
        DealContent: "", //处理意见
        UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
        RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
        ToNodeName: "", // 退回的节点
        Kind: "", //01:生产 02：工艺 03：品质 04：计划 05：采购 06:总经理
      },
      showEdit1: false, //产品弹窗
      keyword: "", //关键字
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
    };
  },
  created() {
    this.init();
  },
  mounted() {},
  computed: {},
  watch: {
    "data.CABNORMAL_TYPE": function (val) {
      if (val != "5") {
        this.data.CABNORMAL_OHTER = "";
      }
    },
    "data.CQC_CRES_BELONG": function (val) {
      if (val != "5") {
        this.data.COTHER = "";
      }
    },
    "data.CHECK_NUMBER": function (val) {
      if (val && this.data.CNG_NUMBER) {
        //计算不良率、保留两位小数
        this.data.CNG_RATE = (
          (this.data.CNG_NUMBER / this.data.CHECK_NUMBER) *
          100
        ).toFixed(2);
      } else {
        this.data.CNG_RATE = "";
      }
    },
    "data.CNG_NUMBER": function (val) {
      if (val && this.data.CNG_NUMBER) {
        //计算不良率、保留两位小数
        this.data.CNG_RATE = (
          (this.data.CNG_NUMBER / this.data.CHECK_NUMBER) *
          100
        ).toFixed(2);
      } else {
        this.data.CNG_RATE = "";
      }
    },
  },
  methods: {
    init() {
      // GetByParentCode().then(res => {
      //   if (res.code == 200 && res.data.Success) {
      //     this.CNG_TYPEList = res.data.Datas
      //   } else {
      //     this.CNG_TYPEList = []
      //     this.$message.error(res.data.Content || res.msg)
      //   }
      // })
      this.dataValue = [];
      if (this.Rowdata) {
        this.data = {
          ...this.data,
          ...this.Rowdata,
        };
      }
      if (this.data1?.AttachList?.length) {
        this.AttachList = [...this.data1?.AttachList];
        this.AttachList.forEach((item) => {
          item.name = item.CPATH.split("/")[item.CPATH.split("/").length - 1];
        });
      }
      if (this.data?.CPROCESS_NO) {
        this.data.CPROCESS_NAME = {
          CPROCESS_NO: this.data.CPROCESS_NO,
          CPROCESS_NAME: this.data.CPROCESS_NAME,
        };
      }
      if (this.data1.GyFollowUpList?.length) {
        this.data.GY_CONFIRM_MAN = this.data1.GyFollowUpList[0].CGY_CONFIRM_MAN;
        this.data.GY_CONFIRM_TIME =
          this.data1.GyFollowUpList[0].CGY_CONFIRM_TIME;
        this.data.GY_CSUPERVISE_MAN =
          this.data1.GyFollowUpList[0].CGY_CSUPERVISE_MAN;
        this.data.GY_CSUPERVISE_TIME =
          this.data1.GyFollowUpList[0].CGY_CSUPERVISE_TIME;
        this.data.CCRES_SUPERVISE_RESULT =
          this.data1.GyFollowUpList[0].CCRES_SUPERVISE_RESULT;
        this.data.GY_REMARK = this.data1.GyFollowUpList[0].CGY_REMARK;
      }
      if (this.data1.PzFollowUpList?.length) {
        this.data.CQC_FOLLOW_UP = this.data1.PzFollowUpList[0].CQC_FOLLOW_UP;
        this.data.CQC_FOLLOW_UP_NO =
          this.data1.PzFollowUpList[0].CQC_FOLLOW_UP_NO;
        this.data.CQC_FOLLOW_UP_REMARK =
          this.data1.PzFollowUpList[0].CQC_FOLLOW_UP_REMARK;
        this.data.CQC_FOLLOW_UP_MAN =
          this.data1.PzFollowUpList[0].CQC_FOLLOW_UP_MAN;
        this.data.CQC_FOLLOW_UP_TIME =
          this.data1.PzFollowUpList[0].CQC_FOLLOW_UP_TIME;
        this.data.CQC_FOLLOW_UP_SUPERVISE =
          this.data1.PzFollowUpList[0].CQC_FOLLOW_UP_SUPERVISE;
        this.data.CQC_FOLLOW_UP_SUPERVISE_TIME =
          this.data1.PzFollowUpList[0].CQC_FOLLOW_UP_SUPERVISE_TIME;
        this.data.CCRES_SUPERVISE_RESULT3 =
          this.data1.PzFollowUpList[0].CCRES_SUPERVISE_RESULT;
      }
      if (this.data1.ExamineList?.length) {
        this.data1.ExamineList.forEach((item) => {
          if (item.CKIND == "01" && !this.formData1.CID) {
            this.formData1 = item;
          } else if (item.CKIND == "02" && !this.formData2.CID) {
            this.formData2 = item;
          } else if (item.CKIND == "03" && !this.formData3.CID) {
            this.formData3 = item;
          } else if (item.CKIND == "04" && !this.formData4.CID) {
            this.formData4 = item;
          } else if (item.CKIND == "05" && !this.formData5.CID) {
            this.formData5 = item;
          } else if (item.CKIND == "06" && !this.formData6.CID) {
            this.formData6 = item;
          }
        });
        // this.data.GY_CONFIRM_MAN = this.data1.GyFollowUpList[0].CGY_CONFIRM_MAN
        // this.data.GY_CONFIRM_TIME = this.data1.GyFollowUpList[0].CGY_CONFIRM_TIME
        // this.data.GY_REMARK = this.data1.GyFollowUpList[0].CGY_REMARK
      }

      if (this.data1.ReasonAnalyList?.length) {
        this.data.CRES_CONFIRM_MAN =
          this.data1.ReasonAnalyList[0].CRES_CONFIRM_MAN;
        this.data.CRES_SUPERVISE =
          this.data1.ReasonAnalyList[0].CCRES_SUPERVISE;
        this.data.CRES_SUPERVISE_TIME =
          this.data1.ReasonAnalyList[0].CCRES_SUPERVISE_TIME;
        this.data.CRES_SUPERVISE_RESULT1 =
          this.data1.ReasonAnalyList[0].CCRES_SUPERVISE_RESULT;
        this.data.CRES_CONFIRM_TIME =
          this.data1.ReasonAnalyList[0].CRES_CONFIRM_TIME;
        this.data.CCAUSE_ANALYSIS = this.data1.ReasonAnalyList[0].CCONTENT;
      }
      if (this.data1.PrecautionList?.length) {
        this.data.CACTION_RULE = this.data1.PrecautionList[0].CACTION_RULE;
        this.data.CACTION_RULE_OTHER =
          this.data1.PrecautionList[0].CACTION_RULE_OTHER;
        this.data.CACTION_CRES_SUPERVISE_TIME =
          this.data1.PrecautionList[0].CACTION_CRES_SUPERVISE_TIME;
        this.data.CACTION_CRES_SUPERVISE =
          this.data1.PrecautionList[0].CACTION_CRES_SUPERVISE;
        this.data.CACTION_GY_SUPERVISE =
          this.data1.PrecautionList[0].CACTION_GY_SUPERVISE;
        this.data.CACTION_GY_SUPERVISE_TIME =
          this.data1.PrecautionList[0].CACTION_GY_SUPERVISE_TIME;
        this.data.CACTION_TIME = this.data1.PrecautionList[0].CACTION_TIME;
        this.data.CDISPOSAL_OPINION = this.data1.PrecautionList[0].CCONTENT;
        this.data.CACTION_CRES_MANAGE =
          this.data1.PrecautionList[0].CACTION_CRES_MANAGE;
        this.data.CACTION_CRES_MANAGE_TIME =
          this.data1.PrecautionList[0].CACTION_CRES_MANAGE_TIME;
        this.data.CCRES_SUPERVISE_RESULT2 =
          this.data1.PrecautionList[0].CCRES_SUPERVISE_RESULT;
      }

      this.permissions = [...this.permissions, ...this.permissionsList];
      this.GetAll();

      if (!this.data.CCURR_NODE) {
        this.data.CCURR_NODE = this.CCURR_NODE[0];
        this.displayPage.push(this.CCURR_NODE[0]);
        this.orderQuery();
        this.GetCitemIdItems();
      }
      if (this.data.CCURR_NODE == "纠正和预防措施") {
        this.GetEgineerListForGY();
      }
      if (this.data.CCURR_NODE == "品质确认") {
        this.GetProcessList();
      }

      this.isInputDisabled(this.data.CCURR_NODE);
      this.SupervisorJudgment();
      //'未提交', '品质确认', '工艺部跟进', '原因分析', '纠正和预防措施', '品质部跟进验证', '部门经理审批'
      switch (this.data.CCURR_NODE) {
        case "未提交":
          // 处理 '未提交' 的逻辑
          console.log("当前流程：未提交");
          this.data.CAPPLICANT_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CAPPLICANT_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "品质确认":
          // 处理 '品质确认' 的逻辑
          console.log("品质确认");
          this.data.CIS_CONFIG_MAN_PZ =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CIS_CONFIG_TIME_PZ = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "责任归属确认":
          // 处理 '品质确认' 的逻辑
          console.log("当前流程：责任归属确认");
          this.data.CRES_HAVE_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CRES_HAVE_MAN_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "工艺部跟进":
          // 处理 '工艺部跟进' 的逻辑
          console.log("当前流程：工艺部跟进");
          this.data.GY_CONFIRM_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.GY_CONFIRM_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        // case '最终确认':
        //   // 处理 '最终确认' 的逻辑
        //   console.log('当前流程：最终确认');
        //   this.data.CFINAL_CONFIRM_MAN = getLocalStorageStore('userInfo')?.CDISPLAY_NAME || "张思豪"
        //   this.data.CFINAL_CONFIRM_TIME = moment().format('YYYY-MM-DD HH:mm:ss')
        //   break;
        case "责任部门原因分析":
          // 处理 '原因分析' 的逻辑
          console.log("当前流程：责任部门原因分析");
          this.data.CRES_CONFIRM_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CRES_CONFIRM_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "纠正和预防措施":
          // 处理 '纠正和预防措施' 的逻辑
          console.log("当前流程：纠正和预防措施");
          this.data.CACTION_CRES_SUPERVISE =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CACTION_CRES_SUPERVISE_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          break;
        case "纠正和预防措施工艺确认":
          // 处理 '纠正和预防措施' 的逻辑
          console.log("当前流程：纠正和预防措施工艺确认");
          this.data.CACTION_GY_SUPERVISE =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CACTION_GY_SUPERVISE_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          this.data.CACTION_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "品质部跟进验证":
          // 处理 '品质部跟进验证' 的逻辑
          console.log("当前流程：品质部跟进验证");
          this.data.CQC_FOLLOW_UP_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CQC_FOLLOW_UP_MAN_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          this.data.CQC_FOLLOW_UP_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "部门经理审批":
          // 处理 '部门经理审批' 的逻辑
          // this.data.CRES_SUPERVISE = getLocalStorageStore('userInfo')?.CDISPLAY_NAME || "张思豪"
          // this.data.CRES_SUPERVISE_TIME = moment().format('YYYY-MM-DD HH:mm:ss')
          break;
        default:
          // 处理未知状态的逻辑
          console.log("未知流程状态");
      }
      if (this.data.ExamineNode?.CKIND == 2) {
        this.disabled = {
          未提交: true,
          品质确认: true,
          责任归属确认: true,
          工艺部跟进: true,
          责任部门原因分析: true,
          纠正和预防措施: true,
          纠正和预防措施工艺确认: true,
          品质部跟进验证: true,
          部门经理审批: true,
        };
      }
    },
    // 禁用权限判断
    isInputDisabled(flowNo) {
      // 判断是否禁
      this.CCURR_NODE.forEach((item, idx) => {
        if (item == flowNo) {
          this.disabled[item] = false;
        }
      });
    },
    GetEgineerListForGY() {
      GetEgineerListForGY({ parentCode: "DeptForDefectiveBillI" }).then(
        (res) => {
          if (res.code == 200 && res.data.Success) {
            this.options3 = res.data.Datas;
          } else {
            this.options3 = [];
            this.$message.error(res.data.Content || res.msg);
          }
        }
      );
    },
    GetProcessList(e) {
      GetProcessList(e || "").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options4 = res.data.Datas;
        } else {
          this.options4 = [];
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },

    //主管下拉
    SupervisorJudgment() {
      if (
        this.data.CCURR_NODE == "未提交" ||
        this.data.CCURR_NODE == "品质确认" ||
        this.data.CCURR_NODE == "品质部跟进验证"
      ) {
        this.GetRoleAllUser(this.GetRoleAll[0]);
      } else if (
        this.data.CCURR_NODE == "纠正和预防措施工艺确认" ||
        this.data.CCURR_NODE == "工艺部跟进"
      ) {
        this.GetRoleAllUser(this.GetRoleAll[1]);
      } else {
        let obj = {
          "UN-09": 212445923799110, //不合格品-生产部
          "UN-14": 212468888121414, //不合格品 工艺
          "UN-13": 212717359603782, //不合格品-设备部
          "UN-11": 212446014799942, //不合格品-IQC
          "UN-08": 212379418681414, //不合格品-工程部
          "UN-12": 212445983514694, //不合格品-其他角色
        };
        let CQC_CRES_BELONG = {
          0: "UN-09", //不合格品-生产部
          1: "UN-14", //不合格品 工艺
          2: "UN-13", //不合格品-设备部
          3: "UN-11", //不合格品--IQC
          4: "UN-08", //不合格品-工程部
          5: "UN-12", //不合格品-其他角色
        };
        if (
          this.data.CQC_CRES_BELONG !== "" &&
          this.data.CQC_CRES_BELONG !== null
        ) {
          this.GetRoleAllUser(obj[CQC_CRES_BELONG[this.data.CQC_CRES_BELONG]]);
        }
      }
    },
    GetRoleAllUser(CID) {
      GetRoleAllUser({ CID: CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.headUnitList = res.data.Datas;
        } else {
          this.$message.error(res.msg);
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

    remoteMethod(condition) {
      this.GetAll(condition);
    },
    onChange(file) {
      this.fileList.push(file);
      console.log(this.fileList, "0000");
    },
    handleRemove(file) {
      this.fileList.forEach((item, index) => {
        if (item.uid == file.uid) {
          this.fileList.splice(index, 1);
          index--;
        }
      });
      console.log(file);
    },
    onSubmit() {
      if (!this.data.CPROCESS_NAME?.CPROCESS_NO) {
        this.$message.error("请选择工序");
        return;
      }
      if (this.data.CCURR_NODE == "未提交") {
        let _data = {
          CID: 0, // 新增时，必须填0，修改不要赋值
          // "CAPPLICANT_DEPARTMENT": this.data.CAPPLICANT_DEPARTMENT, // 申请单位
          CAPPLICANT_TIME: this.data.CAPPLICANT_TIME,
          CAPPLICANT_MAN: this.data.CAPPLICANT_MAN, //申请人
          CABNORMAL_TYPE: this.data.CABNORMAL_TYPE, //异常类型
          CNG_TYPE: this.data.CNG_TYPE, //不良类型
          CLOT: this.data.CLOT, //料号
          CLOT_NO: this.data.CLOT_NO, //Lot卡号
          // 工序名称
          CPROCESS_NAME: this.data.CPROCESS_NAME?.CPROCESS_NAME,
          CPROCESS_NO: this.data.CPROCESS_NAME?.CPROCESS_NO,
          CHECK_NUMBER: this.data.CHECK_NUMBER, //抽检数量
          CNG_NUMBER: this.data.CNG_NUMBER, //不良数量
          CNG_RATE: this.data.CNG_RATE, //不良率
          ERROR_MSG: this.data.ERROR_MSG, //问题描述
          CUNIT: this.data.CUNIT, // 单位
          CSUPERVISE_MAN: "", // 单位
          CNG_NO: this.data.CNG_NO, //处理单编号
          CABNORMAL_OHTER: this.data.CABNORMAL_OHTER, //异常类型（其他
          AttachList: [],
        };
        const uploadPromises = this.fileList.map((item) => {
          // 将文件对象添加到 FormData 中
          let param = new FormData();
          console.log(item);
          param.append("formFile", item.raw);
          return UploadAttaches(param)
            .then((res) => {
              if (res.code === 200 && res.data.Success) {
                _data.AttachList.push({
                  CTAB_NAME: "", // 保存关联的表
                  CKIND: "01", //表单的某个部分
                  CPATH: res.data.Datas.CFILE_PATH, // 附件路径（前端只有赋值这个字段，其他字段后端赋值）
                  CBID: 0, // 业务表id
                  CMAIN_ID: 0, // 处理单表ID
                });
              } else {
                this.$message.error(res.data.Content);
              }
            })
            .catch((error) => {
              // 处理上传失败的情况
              return Promise.reject(error);
              // this.$message.error('上传失败: ' + error.message);
            });
        });

        // 等待所有上传请求完成
        Promise.all(uploadPromises)
          .then(() => {
            // 所有文件上传完成后执行的操作
            console.log("所有文件上传完成", _data);
            return;
            AddDefectiveData(_data).then((res) => {
              if (res.code == 200 && res.data.Success) {
                this.$message.success("保存成功");
                this.$emit("cancel");
              } else {
                this.$message.error(res.data.Content);
              }
            });
          })
          .catch((error) => {
            // 如果有任何一个请求失败，则会在这里捕获错误
            this.$message.error("上传过程中出现错误: " + error);
          });
      } else if (this.data.CCURR_NODE == "品质确认") {
        let params = {
          ...this.data,
          // "CAPPLICANT_DEPARTMENT": this.data.CAPPLICANT_DEPARTMENT,// 申请单位
          CAPPLICANT_TIME: this.data.CAPPLICANT_TIME,
          CAPPLICANT_MAN: this.data.CAPPLICANT_MAN, //申请人
          CABNORMAL_TYPE: this.data.CABNORMAL_TYPE, //异常类型
          CNG_TYPE: this.data.CNG_TYPE, //不良类型
          CLOT: this.data.CLOT, //料号
          CLOT_NO: this.data.CLOT_NO, //Lot卡号
          CHECK_NUMBER: this.data.CHECK_NUMBER, //抽检数量
          CNG_NUMBER: this.data.CNG_NUMBER, //不良数量
          CNG_RATE: this.data.CNG_RATE, //不良率
          ERROR_MSG: this.data.ERROR_MSG, //问题描述
          CUNIT: this.data.CUNIT, // 单位
          CNG_NO: this.data.CNG_NO, //处理单编号
          CABNORMAL_OHTER: this.data.CABNORMAL_OHTER, //异常类型（其他）
          // ----------以上是申请信息 以下是品质判定信息------------
          CQC_RULE: this.data.CQC_RULE, // 品质部判断
          CQC_LEVEL: this.data.CQC_LEVEL, // 品质部判断
          CQC_CRES_BELONG: this.data.CQC_CRES_BELONG, // 品质部判断
          COTHER: this.data.COTHER, // 责任归属其他
          CHAND_SUGGEST_ITEM: this.data.CHAND_SUGGEST_ITEM, // 处理意见(选项)
          CHAND_SUGGEST: this.data.CHAND_SUGGEST, // 处理意见(描述)
          Mode: "2", // 处理意见(描述)
          CIS_CONFIG_MAN_PZ: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, // 品质确认人
          CIS_CONFIG_TIME_PZ: this.data.CIS_CONFIG_TIME_PZ, //品只确认时间
          CID: this.data.CID,
          CPROCESS_NAME: this.data.CPROCESS_NAME?.CPROCESS_NAME, //发送工序名称
          CPROCESS_NO: this.data.CPROCESS_NAME?.CPROCESS_NO, //发生工序编号（必填）
          AttachList: [],
        };
        if (!params.CQC_RULE) {
          this.$message.error("请选择判定");
          this.$emit("cancel1");
          return;
        }
        if (!params.CQC_LEVEL) {
          this.$message.error("请选择严重程度");
          this.$emit("cancel1");
          return;
        }
        if (!params.CQC_CRES_BELONG) {
          this.$message.error("请选择责任归属");
          this.$emit("cancel1");
          return;
        }
        if (!params.CPROC_NAME) {
          this.$message.error("请选择责任工序");
          this.$emit("cancel1");
          return;
        }
        SaveQualityConfirm(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else if (this.data.CCURR_NODE == "部门经理审批") {
        let _data = {};
        if (this.data.ExamineNode?.CEXAMINE_KIND == "01") {
          _data = { ...this.formData1 };
        } else if (this.data.ExamineNode?.CEXAMINE_KIND == "02") {
          _data = { ...this.formData2 };
        } else if (this.data.ExamineNode?.CEXAMINE_KIND == "03") {
          _data = { ...this.formData3 };
        } else if (this.data.ExamineNode?.CEXAMINE_KIND == "04") {
          _data = { ...this.formData4 };
        }
        let params = {
          ..._data,
          Id: this.data.CID,
          NodeId: this.data.ExamineNode?.CID,
          NodeName: this.data.CCURR_NODE,
          Kind: this.data.ExamineNode?.CEXAMINE_KIND,
          UserName: getLocalStorageStore("userInfo")?.CUSER_NAME, //申请人, //处理人账号
          RealName: getLocalStorageStore("userInfo")?.CDISPLAY_NAME, //申请人 //处理人姓名
        };
        ExamineBill(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else if (this.data.CCURR_NODE == "工艺部跟进") {
        if (!this.data.GY_REMARK) {
          this.$message.error("请输入跟进内容");
          return;
        }
        let params = {
          ...this.data,
          CPROCESS_NAME: this.data.CPROCESS_NAME?.CPROCESS_NAME, //发送工序名称
          CPROCESS_NO: this.data.CPROCESS_NAME?.CPROCESS_NO, //发生工序编号（必填）
          Mode: "2", // 处理意见(描述)
          AttachList: [],
          GyFollowUpList: this.data.GyFollowUpList || [],
          // "UserName": getLocalStorageStore('userInfo')?.CUSER_NAME, //申请人, //处理人账号
          // "RealName": getLocalStorageStore('userInfo')?.CDISPLAY_NAME, //申请人 //处理人姓名
        };
        params.GyFollowUpList.unshift({
          CID: 0,
          CMAIN_ID: this.data.CID,
          CGY_CONFIRM_MAN: this.data.GY_CONFIRM_MAN,
          CGY_CONFIRM_TIME: this.data.GY_CONFIRM_TIME,
          CGY_REMARK: this.data.GY_REMARK,
          AttachList: [],
        });
        SaveFollowUp(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else if (this.data.CCURR_NODE == "责任部门原因分析") {
        if (!this.data.CCAUSE_ANALYSIS) {
          this.$message.error("请输入原因分析");
          return;
        }
        let params = {
          ...this.data,
          CPROCESS_NAME: this.data.CPROCESS_NAME?.CPROCESS_NAME, //发送工序名称
          CPROCESS_NO: this.data.CPROCESS_NAME?.CPROCESS_NO, //发生工序编号（必填）
          Mode: "2", // 处理意见(描述)
          AttachList: [],
          ReasonAnalyList: this.data1.ReasonAnalyList || [],
          // "UserName": getLocalStorageStore('userInfo')?.CUSER_NAME, //申请人, //处理人账号
          // "RealName": getLocalStorageStore('userInfo')?.CDISPLAY_NAME, //申请人 //处理人姓名
        };
        params.ReasonAnalyList.unshift({
          CID: 0,
          CMAIN_ID: this.data.CID,
          CRES_CONFIRM_MAN: this.data.CRES_CONFIRM_MAN,
          CRES_CONFIRM_TIME: this.data.CRES_CONFIRM_TIME,
          CCONTENT: this.data.CCAUSE_ANALYSIS,
          AttachList: [],
        });
        SaveReasonAnaly(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else if (
        this.data.CCURR_NODE == "纠正和预防措施" ||
        this.data.CCURR_NODE == "纠正和预防措施工艺确认"
      ) {
        let params = {
          ...this.data,
          CPROCESS_NAME: this.data.CPROCESS_NAME?.CPROCESS_NAME, //发送工序名称
          CPROCESS_NO: this.data.CPROCESS_NAME?.CPROCESS_NO, //发生工序编号（必填）
          Mode: "2", //

          PrecautionList: this.data1.PrecautionList || [],
          // "UserName": getLocalStorageStore('userInfo')?.CUSER_NAME, //申请人, //处理人账号
          // "RealName": getLocalStorageStore('userInfo')?.CDISPLAY_NAME, //申请人 //处理人姓名
        };
        if (this.data.CCURR_NODE == "纠正和预防措施") {
          params.PrecautionList.unshift({
            CID: 0,
            CMAIN_ID: this.data.CID,
            CACTION_RULE: this.data.CACTION_RULE,
            CACTION_RULE_OTHER: this.data.CACTION_RULE_OTHER,
            CACTION_CRES_SUPERVISE: this.data.CACTION_CRES_SUPERVISE,
            CACTION_CRES_SUPERVISE_TIME: this.data.CACTION_CRES_SUPERVISE_TIME,
            CACTION_GY_SUPERVISE: "",
            CACTION_GY_SUPERVISE_TIME: "",
            CACTION_TIME: "",
            CCONTENT: this.data.CDISPOSAL_OPINION,
            CACTION_CRES_MANAGE: "",
            CACTION_CRES_MANAGE_TIME: "",
            AttachList: [],
          });
        } else {
          if (!this.data.CDISPOSAL_OPINION || !this.data.CACTION_RULE) {
            this.$message.error("请输入(选择)纠正和预防措施");
            return;
          }
          params.PrecautionList = [
            {
              ...this.data1.PrecautionList[0],
              CACTION_RULE: this.data.CACTION_RULE,
              CACTION_RULE_OTHER: this.data.CACTION_RULE_OTHER,
              CACTION_CRES_SUPERVISE: this.data.CACTION_CRES_SUPERVISE,
              CACTION_CRES_SUPERVISE_TIME:
                this.data.CACTION_CRES_SUPERVISE_TIME,
              CACTION_GY_SUPERVISE: this.data.CACTION_GY_SUPERVISE,
              CACTION_GY_SUPERVISE_TIME: this.data.CACTION_GY_SUPERVISE_TIME,
              CACTION_TIME: this.data.CACTION_TIME,
              CCONTENT: this.data.CDISPOSAL_OPINION,
              CACTION_CRES_MANAGE: this.data.CACTION_CRES_MANAGE,
              CACTION_CRES_MANAGE_TIME: this.data.CACTION_CRES_MANAGE_TIME,
              AttachList: [],
            },
          ];
        }
        SavePrecaution(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else if (this.data.CCURR_NODE == "品质部跟进验证") {
        if (!this.data.CQC_FOLLOW_UP) {
          this.$message.error("请选择措施");
          return;
        }
        if (
          this.data.CQC_FOLLOW_UP == "重新发出CAR" &&
          !this.data.CQC_FOLLOW_UP_NO
        ) {
          this.$message.error("请输入编号");
          return;
        }
        let params = {
          ...this.data,
          CPROCESS_NAME: this.data.CPROCESS_NAME?.CPROCESS_NAME, //发送工序名称
          CPROCESS_NO: this.data.CPROCESS_NAME?.CPROCESS_NO, //发生工序编号（必填）
          Mode: "2", //

          PzFollowUpList: this.data1.PzFollowUpList || [],
          // "UserName": getLocalStorageStore('userInfo')?.CUSER_NAME, //申请人, //处理人账号
          // "RealName": getLocalStorageStore('userInfo')?.CDISPLAY_NAME, //申请人 //处理人姓名
        };
        params.PzFollowUpList.unshift({
          CID: 0,
          CMAIN_ID: this.data.CID,
          CQC_FOLLOW_UP: this.data.CQC_FOLLOW_UP,
          CQC_FOLLOW_UP_NO: this.data.CQC_FOLLOW_UP_NO,
          CQC_FOLLOW_UP_REMARK: this.data.CQC_FOLLOW_UP_REMARK,
          CQC_FOLLOW_UP_MAN: this.data.CQC_FOLLOW_UP_MAN,
          CQC_FOLLOW_UP_TIME: this.data.CQC_FOLLOW_UP_TIME,
          AttachList: [],
        });
        SaveVerify(params).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }
    },
    onok() {
      let obj = this.$refs.xTable3.getRadioRecord();
      if (!obj) {
        this.$message.error("请选择产品");
      }
      this.data.CITEM_NO = obj.CITEM_NO;
      // this.data.CAPPLICANT_DEPARTMENT = obj.CUST_CODE
      this.showEdit1 = false;
    },
    edit(row) {
      //创建a标签新窗口打开row的文件路径
      window.open(window.location.origin + "/" + row.CPATH);
    },
    pageChange1() {
      this.loading1 = true;
      this.selectproduce();
    },
    // remoteMethod(condition) {
    //   this.GetAll(condition)
    // },
    focus() {
      this.options1 = [];
      this.selectproduce();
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
    onSubmit1() {
      this.loading1 = true;
      this.pageParams1.currentPage = 1;
      this.selectproduce();
    },
    reset1() {
      this.loading1 = true;
      this.keyword = "";
      this.pageParams1.currentPage = 1;
      this.selectproduce();
    },
    selectproduce() {
      this.showEdit1 = true;
      const params = {
        condition: this.keyword,
        pageIndex: this.pageParams1.currentPage,
        pageSize: this.pageParams1.pageSize,
      };
      GetItemInfo(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.options1 = res.data.Datas;
          this.pageParams1.totalResult = res.data.TotalRows;
        } else {
          this.options1 = [];
          this.$message.error(res.data.Content || res.msg);
        }
        this.loading1 = false;
      });
    },
  },
};
</script>
<style lang="scss" scoped>
.SubStandardDisposal3 {
  height: calc(100vh - 275px);
  overflow: hidden;

  /* 全局滚动条样式 */
  ::v-deep {
    .el-upload--picture-card {
      width: 100px;
      height: 100px;
      line-height: 100px;
    }
    .vxe-table--body-wrapper {
      height: auto !important;
    }

    .el-upload-list--picture-card .el-upload-list__item {
      width: 100px;
      height: 100px;
    }
  }

  ::-webkit-scrollbar {
    height: 15px !important;
  }

  ::-webkit-scrollbar {
    height: 10px !important;
  }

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

  ::-webkit-scrollbar,
  ::-webkit-scrollbar-track-piece {
    background-color: transparent;
  }

  // .vxe-modal--wrapper .vxe-modal--content{
  //   padding: 0 .8em;
  // }
}
</style>
