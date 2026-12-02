<template>
  <div class="SubStandardDisposal">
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
        <!-- <el-col :span="6">
          <div>申请工序
            <el-select filterable remote style="width:150px" size="mini" :remote-method="remoteMethod"
              :disabled=disabled.申请中 v-model="data.CPROCESS_NAME" placeholder="请选择工序">
              <el-option v-for="item in options2" :key="item.CID" :label="item.CPROCESS_NAME"
                :value="item.CPROCESS_NAME"></el-option>
            </el-select>
          </div>
        </el-col> -->
        <!-- <el-col :span="6">
          <div>班别：
            <el-select style="width:150px" size="mini" v-model="data.CSHIFT_NO" placeholder="请选择班别"
              :disabled=disabled.申请中>
              <el-option label="白班" value="白班"></el-option>
              <el-option label="晚班" value="晚班"></el-option>
            </el-select>
          </div>
        </el-col> -->
        <el-col :span="12">
          <span> 申请单位： </span>
          <!-- <vxe-input size="mini" style="width:180px" v-model="data.CAPPLICANT_DEPARTMENT" placeholder="申请单位"
            :disabled=disabled.申请中></vxe-input> -->
          <el-select
            filterable
            remote
            style="width: 180px"
            size="mini"
            :disabled="disabled.申请中"
            v-model="data.CAPPLICANT_DEPARTMENT"
            placeholder="请选择申请单位"
          >
            <el-option
              v-for="item in options2"
              :key="item.CPROCESS_NO"
              :label="item.CPROCESS_NAME"
              :value="item.CPROCESS_NAME"
            ></el-option>
          </el-select>
        </el-col>
        <el-col :span="12">
          <div>日期：{{ data.CAPPLICANT_TIME }}</div>
        </el-col>
        <!-- <el-col :span="6">
          <div>编号：{{ data.UN_NO }}</div>
        </el-col> -->
      </el-row>
    </div>
    <el-row style="width: 100%; height: calc(100% - 40px); overflow: hidden">
      <div
        style="display: flex; height: 100%; overflow-y: auto; flex-wrap: wrap"
      >
        <el-col :span="24">
          <el-descriptions title="" direction="vertical" :column="7" border>
            <el-descriptions-item label="" :span="7">
              <div style="margin-bottom: 2px; padding: 4px">
                异常类型:
                <el-radio
                  label="0"
                  :value="0"
                  :disabled="disabled.申请中"
                  v-model="data.CNG_TYPE"
                  >来料</el-radio
                >
                <el-radio
                  label="1"
                  :value="1"
                  :disabled="disabled.申请中"
                  v-model="data.CNG_TYPE"
                  >制程</el-radio
                >
                <el-radio
                  label="2"
                  :value="2"
                  :disabled="disabled.申请中"
                  v-model="data.CNG_TYPE"
                  >FQA</el-radio
                >
                <el-radio
                  label="3"
                  :value="3"
                  :disabled="disabled.申请中"
                  v-model="data.CNG_TYPE"
                  >客诉</el-radio
                >
                <el-radio
                  label="4"
                  :value="4"
                  :disabled="disabled.申请中"
                  v-model="data.CNG_TYPE"
                  >退货</el-radio
                >
                <el-radio
                  label="5"
                  :value="5"
                  :disabled="disabled.申请中"
                  v-model="data.CNG_TYPE"
                  >其它：</el-radio
                >
                <vxe-input
                  size="mini"
                  style="width: 150px"
                  v-model="data.CDEFAULT_ORDER"
                  placeholder="其它"
                  :disabled="!(data.CNG_TYPE == '5') || disabled.申请中"
                ></vxe-input>
              </div>
            </el-descriptions-item>
            <el-descriptions-item label="缺陷类型" style="margin-bottom: 10px">
              <vxe-input
                size="mini"
                style="width: 100%"
                v-model="data.CDEFAULT_TYPE"
                placeholder=""
                :disabled="disabled.申请中"
              ></vxe-input>
              <!-- <el-select style="width:100%" size="mini" v-model="data.CDEFAULT_TYPE" placeholder="请选择缺陷类型"
                :disabled=disabled.申请中>
                <el-option v-for="item in CDEFAULT_TYPEList" :key="item.CID" :label="item.CDIC_NAME"
                  :value="item.CDIC_NAME"></el-option>
              </el-select> -->
            </el-descriptions-item>
            <!-- <el-descriptions-item label="产品型号">
              <el-input suffix-icon="el-icon-search" @focus="focus" style="width:150px" size="mini"
                v-model="data.CITEM_NO" placeholder="请选择产品型号" :disabled=disabled.申请中>
              </el-input>
            </el-descriptions-item> -->
            <el-descriptions-item label="料号/批号">
              <!-- <vxe-input size="mini" style="width:100%" v-model="data.CLOT" placeholder="料号/批号"
                :disabled=disabled.申请中></vxe-input> -->
              <el-select
                clearable
                filterable
                :filter-method="GetCitemIdItems"
                style="width: 180px"
                size="mini"
                :disabled="disabled.申请中"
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
                :disabled=disabled.申请中></vxe-input> -->
              <el-select
                clearable
                filterable
                :filter-method="getWorkOrder"
                style="width: 180px"
                size="mini"
                :disabled="disabled.申请中"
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
                :disabled=disabled.申请中></vxe-input>
            </el-descriptions-item> -->
            <el-descriptions-item label="发生工序">
              <el-select
                filterable
                remote
                style="width: 100%"
                size="mini"
                :disabled="disabled.申请中"
                v-model="data.CPROCESS_NAME"
                placeholder="请选择工序"
              >
                <el-option
                  v-for="item in options2"
                  :key="item.CPROCESS_NO"
                  :label="item.CPROCESS_NAME"
                  :value="item.CPROCESS_NAME"
                ></el-option>
              </el-select>
            </el-descriptions-item>
            <el-descriptions-item label="抽查数量">
              <el-input
                v-model="data.CHECK_NUMBER"
                style="width: 180px"
                placeholder="抽查数量"
                size="mini"
                :disabled="disabled.申请中"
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
                style="width: 100%"
                v-model="data.CNG_NUMBER"
                type="number"
                min="0"
                placeholder="不良数量"
                :disabled="disabled.申请中"
              ></vxe-input>
            </el-descriptions-item>
            <el-descriptions-item label="不良率">
              <vxe-input
                size="mini"
                style="width: 120px"
                v-model="data.CNG_RATE"
                placeholder="不良率"
                :disabled="disabled.申请中"
              ></vxe-input>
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
                      placeholder="请输入问题点描述"
                      :autosize="{ minRows: 2, maxRows: 5 }"
                      v-model="data.ERROR_MSG"
                      :disabled="disabled.申请中"
                    ></vxe-textarea>

                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 50%; line-height: 30px">
                        <span>
                          申请人： {{ data.CAPPLICANT_MAN }}&nbsp;&nbsp;{{
                            data.CAPPLICANT_TIME
                          }}
                        </span>
                      </div>
                      <div style="width: 50%">
                        <span>
                          单位主管：
                          <el-select
                            filterable
                            remote
                            style="width: 120px"
                            size="mini"
                            :disabled="disabled.申请中"
                            v-model="data.CSUPERVISE_MAN"
                            placeholder="请选择单位主管"
                          >
                            <el-option
                              v-for="item in headUnitList"
                              :key="item.CID"
                              :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"
                            ></el-option>
                          </el-select>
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
                      品质确认
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        品质部判定:
                        <el-radio
                          label="0"
                          :value="0"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.初步确认"
                          >特采</el-radio
                        >
                        <el-radio
                          label="1"
                          :value="1"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.初步确认"
                          >返工</el-radio
                        >
                        <el-radio
                          label="2"
                          :value="2"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.初步确认"
                          >报废</el-radio
                        >
                        <el-radio
                          label="2"
                          :value="3"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.初步确认"
                          >返修</el-radio
                        >
                        <el-radio
                          label="2"
                          :value="4"
                          v-model="data.CQC_RULE"
                          :disabled="disabled.初步确认"
                          >挑选</el-radio
                        >
                      </div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        严重程度：
                        <el-radio
                          label="0"
                          :value="0"
                          v-model="data.CQC_LEVEL"
                          :disabled="disabled.初步确认"
                          >重大</el-radio
                        >
                        <el-radio
                          label="1"
                          :value="1"
                          v-model="data.CQC_LEVEL"
                          :disabled="disabled.初步确认"
                          >中度</el-radio
                        >
                        <el-radio
                          label="2"
                          :value="2"
                          v-model="data.CQC_LEVEL"
                          :disabled="disabled.初步确认"
                          >轻微</el-radio
                        >
                      </div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        责任归属
                        <el-radio
                          label="0"
                          :value="0"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.初步确认"
                          >生产</el-radio
                        >
                        <el-radio
                          label="1"
                          :value="1"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.初步确认"
                          >工艺</el-radio
                        >
                        <el-radio
                          label="2"
                          :value="2"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.初步确认"
                          >设备</el-radio
                        >
                        <el-radio
                          label="3"
                          :value="3"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.初步确认"
                          >供应商</el-radio
                        >
                        <el-radio
                          label="4"
                          :value="4"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.初步确认"
                          >工程</el-radio
                        >
                        <el-radio
                          label="5"
                          :value="5"
                          v-model="data.CQC_CRES_BELONG"
                          :disabled="disabled.初步确认"
                          >其它</el-radio
                        >
                        <vxe-input
                          size="mini"
                          style="width: 150px"
                          v-model="data.CQC_CRES_BELONG_OTHER"
                          placeholder="其它"
                          :disabled="
                            !(data.CQC_CRES_BELONG == '5') || disabled.初步确认
                          "
                        ></vxe-input>
                      </div>
                      <div style="margin-bottom: 2px; padding: 4px">
                        处理意见:
                        <el-radio
                          label="0"
                          :disabled="disabled.初步确认"
                          v-model="data.CQC_VIEW"
                          >暂停生产</el-radio
                        >
                        <el-radio
                          label="1"
                          :disabled="disabled.初步确认"
                          v-model="data.CQC_VIEW"
                          >评审在线产品</el-radio
                        >
                        <el-radio
                          label="2"
                          :disabled="disabled.初步确认"
                          v-model="data.CQC_VIEW"
                          >评审库存品</el-radio
                        >
                        <el-radio
                          label="3"
                          :disabled="disabled.初步确认"
                          v-model="data.CQC_VIEW"
                          >评审已出货品</el-radio
                        >
                      </div>
                      <div style="margin-top: 10px; display: flex; width: 100%">
                        <div style="width: 50%; line-height: 30px">
                          <span>
                            确认人: {{ data.CQC_Confirm_MAN }}&nbsp;&nbsp;{{
                              data.CQC_Confirm_TIME
                            }}
                          </span>
                        </div>
                        <div style="width: 50%">
                          <span>
                            单位主管:
                            <el-select
                              filterable
                              remote
                              style="width: 120px"
                              size="mini"
                              :disabled="disabled.初步确认"
                              v-model="data.CQC_CSUPERVISE_MAN"
                              placeholder="请选择单位主管"
                            >
                              <el-option
                                v-for="item in headUnitList"
                                :key="item.CDISPLAY_NAME"
                                :label="item.CDISPLAY_NAME"
                                :value="item.CDISPLAY_NAME"
                              ></el-option>
                            </el-select>
                          </span>
                        </div>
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
                      责任归属确认
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <div>
                      <div style="margin-top: 10px; display: flex; width: 100%">
                        <div style="width: 50%; line-height: 30px">
                          <span>
                            责任归属人: {{ data.CRES_HAVE_MAN }}&nbsp;&nbsp;{{
                              data.CRES_HAVE_MAN_TIME
                            }}
                          </span>
                        </div>
                        <div style="width: 50%">
                          <span>
                            单位主管:
                            <el-select
                              filterable
                              remote
                              style="width: 120px"
                              size="mini"
                              :disabled="disabled.责任归属确认"
                              v-model="data.CRES_HAVE_SUPERVISE"
                              placeholder="请选择单位主管"
                            >
                              <el-option
                                v-for="item in headUnitList"
                                :key="item.CDISPLAY_NAME"
                                :label="item.CDISPLAY_NAME"
                                :value="item.CDISPLAY_NAME"
                              ></el-option>
                            </el-select>
                          </span>
                        </div>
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
                      工艺部跟进（含返修方法）
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <vxe-textarea
                      placeholder="请输入不良品处置意见："
                      :autosize="{ minRows: 2, maxRows: 5 }"
                      v-model="data.GY_REMARK"
                      :disabled="disabled.工艺部跟进"
                    >
                    </vxe-textarea>
                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 50%; line-height: 30px">
                        <span>
                          工艺工程师： {{ data.GY_CONFIRM_MAN }}&nbsp;&nbsp;{{
                            data.GY_CONFIRM_TIME
                          }}
                        </span>
                      </div>
                      <div style="width: 50%">
                        <span>
                          单位主管:
                          <el-select
                            filterable
                            remote
                            style="width: 120px"
                            size="mini"
                            :disabled="disabled.工艺部跟进"
                            v-model="data.GY_CSUPERVISE_MAN"
                            placeholder="请选择单位主管"
                          >
                            <el-option
                              v-for="item in headUnitList"
                              :key="item.CID"
                              :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"
                            ></el-option>
                          </el-select>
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
                      原因分析（责任部门）
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <vxe-textarea
                      :autosize="{ minRows: 5, maxRows: 5 }"
                      placeholder="请输入原因分析"
                      v-model="data.CCAUSE_ANALYSIS"
                      :disabled="disabled.原因分析"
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
                      <div style="width: 50%">
                        <span>
                          单位主管:
                          <el-select
                            filterable
                            remote
                            style="width: 120px"
                            size="mini"
                            :disabled="disabled.原因分析"
                            v-model="data.CRES_SUPERVISE"
                            placeholder="请选择单位主管"
                          >
                            <el-option
                              v-for="item in headUnitList"
                              :key="item.CID"
                              :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"
                            ></el-option>
                          </el-select>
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
                      <span>纠正和预防措施（责任部门和工艺部）</span>
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <div style="margin-bottom: 2px; padding: 4px">
                      <el-radio
                        label="0"
                        value="0"
                        :disabled="
                          disabled.纠正和预防措施责任 &&
                          disabled.纠正和预防措施工艺
                        "
                        v-model="data.CACTION_RULE"
                        >修订SOP</el-radio
                      >
                      <el-radio
                        label="1"
                        value="1"
                        :disabled="
                          disabled.纠正和预防措施责任 &&
                          disabled.纠正和预防措施工艺
                        "
                        v-model="data.CACTION_RULE"
                        >修订SIP</el-radio
                      >
                      <el-radio
                        label="2"
                        value="2"
                        :disabled="
                          disabled.纠正和预防措施责任 &&
                          disabled.纠正和预防措施工艺
                        "
                        v-model="data.CACTION_RULE"
                        >修订FMEA</el-radio
                      >
                      <el-radio
                        label="3"
                        value="3"
                        :disabled="
                          disabled.纠正和预防措施责任 &&
                          disabled.纠正和预防措施工艺
                        "
                        v-model="data.CACTION_RULE"
                        >修订CP</el-radio
                      >
                    </div>
                    <vxe-textarea
                      :autosize="{ minRows: 5, maxRows: 5 }"
                      placeholder="请输入纠正和预防措施"
                      v-model="data.CDISPOSAL_OPINION"
                      :disabled="
                        disabled.纠正和预防措施责任 &&
                        disabled.纠正和预防措施工艺
                      "
                    >
                    </vxe-textarea>
                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 25%; line-height: 30px">
                        <span>
                          责任单位工程师：{{ data.CACTION_CRES_SUPERVISE }}
                        </span>
                      </div>
                      <div style="width: 25%">
                        <span>
                          责任单位经理：
                          <el-select
                            filterable
                            remote
                            style="width: 120px"
                            size="mini"
                            :disabled="disabled.纠正和预防措施责任"
                            v-model="data.CACTION_CRES_MANAGE"
                            placeholder="请选择单位主管"
                          >
                            <el-option
                              v-for="item in headUnitList"
                              :key="item.CID"
                              :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"
                            ></el-option>
                          </el-select>
                        </span>
                      </div>
                      <div style="width: 25%; line-height: 30px">
                        <span> 工艺部：{{ data.CACTION_GY_SUPERVISE }} </span>
                      </div>
                      <div style="width: 25%; line-height: 30px">
                        <span> 完成日期：{{ data.CACTION_TIME }} </span>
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
                        label="0"
                        :true-label="0"
                        :false-label="-1"
                        :disabled="disabled.跟进验证"
                        v-model="data.CQC_FOLLOW_UP"
                        >结案</el-radio
                      >
                      <el-radio
                        label="1"
                        :true-label="1"
                        :false-label="-1"
                        :disabled="disabled.跟进验证"
                        v-model="data.CQC_FOLLOW_UP"
                        >继续跟进</el-radio
                      >
                      <!-- <el-radio label="重新发出CAR" :true-label="2" :false-label="-1" :disabled=disabled.跟进验证
                        v-model="data.CQC_FOLLOW_UP"></el-radio>
                      &ensp;&ensp; 编号:<vxe-input size="mini" style="width:150px" v-model="data.CQC_FOLLOW_UP_NO" placeholder="其它"
                        :disabled="(!(data.CQC_FOLLOW_UP == '2') && disabled.跟进验证)"></vxe-input> -->
                    </div>

                    <div style="margin-top: 10px; display: flex; width: 100%">
                      <div style="width: 33%; line-height: 30px">
                        <span> 跟进人：{{ data.CQC_FOLLOW_UP_MAN }} </span>
                      </div>
                      <div style="width: 33%">
                        <span>
                          单位主管:
                          <el-select
                            filterable
                            remote
                            style="width: 120px"
                            size="mini"
                            :disabled="disabled.跟进验证"
                            v-model="data.CQC_FOLLOW_UP_SUPERVISE"
                            placeholder="请选择单位主管"
                          >
                            <el-option
                              v-for="item in headUnitList"
                              :key="item.CID"
                              :label="item.CDISPLAY_NAME"
                              :value="item.CDISPLAY_NAME"
                            ></el-option>
                          </el-select>
                        </span>
                      </div>
                      <div style="width: 33%">
                        <span>
                          验证日期：{{ data.CQC_FOLLOW_UP_TIME }}
                          <!-- <el-select filterable remote style="width:120px" size="mini" :remote-method="remoteMethod"
                            :disabled=disabled.跟进验证 v-model="data.CQC_FOLLOW_UP_TIME" placeholder="请选择单位主管">
                            <el-option v-for="item in options2" :key="item.CID" :label="item.CPROCESS_NAME"
                              :value="item.CPROCESS_NAME"></el-option>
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
                        text-align: center;
                        font-size: 16px;
                        font-weight: bold;
                        color: #000;
                      "
                    >
                      审批意见
                    </div>
                  </template>
                  <!-- 使用默认插槽来自定义内容 -->
                  <template>
                    <el-descriptions title="" :column="2" border>
                      <el-descriptions-item label="生产">
                        <vxe-input
                          size="mini"
                          style="width: 150px"
                          v-model="data.CAUDITMSG_SC"
                          placeholder="审批意见"
                          :disabled="
                            !permissions.includes('UN-09') || disabled.审批意见
                          "
                        ></vxe-input>
                      </el-descriptions-item>
                      <el-descriptions-item label="计划">
                        <vxe-input
                          size="mini"
                          style="width: 150px"
                          v-model="data.CAUDITMSG_JH"
                          placeholder="审批意见"
                          :disabled="
                            !permissions.includes('UN-15') || disabled.审批意见
                          "
                        ></vxe-input>
                      </el-descriptions-item>
                      <el-descriptions-item label="工艺">
                        <vxe-input
                          size="mini"
                          style="width: 150px"
                          v-model="data.CAUDITMSG_GY"
                          placeholder="审批意见"
                          :disabled="
                            !permissions.includes('UN-14') || disabled.审批意见
                          "
                        ></vxe-input>
                      </el-descriptions-item>
                      <el-descriptions-item label="采购">
                        <vxe-input
                          size="mini"
                          style="width: 150px"
                          v-model="data.CAUDITMSG_CG"
                          placeholder="审批意见"
                          :disabled="
                            !permissions.includes('UN-19') || disabled.审批意见
                          "
                        ></vxe-input>
                      </el-descriptions-item>
                      <el-descriptions-item label="品质">
                        <vxe-input
                          size="mini"
                          style="width: 150px"
                          v-model="data.CAUDITMSG_PZ"
                          placeholder="审批意见"
                          :disabled="
                            !permissions.includes('UN-02') || disabled.审批意见
                          "
                        ></vxe-input>
                      </el-descriptions-item>
                      <el-descriptions-item label="总经理/其它">
                        <el-select
                          filterable
                          remote
                          style="width: 120px"
                          size="mini"
                          :disabled="
                            !permissions.includes('UN-02') || disabled.审批意见
                          "
                          v-model="data.CAUDITMSG_ZJB"
                          placeholder="总经理"
                        >
                          <el-option
                            v-for="item in headUnitList1"
                            :key="item.CID"
                            :label="item.CDISPLAY_NAME"
                            :value="item.CDISPLAY_NAME"
                          ></el-option>
                        </el-select>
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
  UpdateDefectiveData,
  GetRoleAllUser,
  workOrder,
  GetCitemIdItems,
} from "./Api";
import { getLocalStorageStore } from "@/util/setStore";
import moment from "moment";
export default {
  name: "SubStandardDisposal",
  props: {
    Rowdata: {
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

        // 责任工序
        CDISPOSAL_OPINION: null,

        // 品质确认人
        CQC_Confirm_MAN: null,

        // 品质确认时间
        CQC_Confirm_TIME: null,

        // 原因分析
        CCAUSE_ANALYSIS: null,

        // 改善措施
        CACTION: null,

        // 品质审核人
        CQC_AUDIT_MAN: null,

        // 品质审核时间
        CQC_AUDIT_TIME: null,

        // 生产部审批意见
        CAUDITMSG_SC: null,

        // 工艺部审批意见
        CAUDITMSG_GY: null,

        // 品质部审批意见
        CAUDITMSG_PZ: null,

        // 总经办审批意见
        CAUDITMSG_ZJB: null,

        // 缺陷类型描述(缺陷类型其他)
        CDEFAULT_ORDER: null,

        // 不良类型
        CNG_TYPE: null,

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
        CQC_CRES_BELONG_OTHER: null,

        // 处理意见
        CQC_VIEW: null,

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

        // 责任工序主管(改善措施确定)
        CACTION_CRES_SUPERVISE: null,

        // 责任工序主管确认时间(改善措施确定)
        CACTION_CRES_SUPERVISE_TIME: null,

        // 工艺部(改善措施确定)
        CACTION_GY_SUPERVISE: null,

        // 工艺部确认时间(改善措施确定)
        CACTION_GY_SUPERVISE_TIME: null,

        // 时间(改善措施确定)
        CACTION_TIME: null,

        // 责任工序经理(改善措施确定)
        CACTION_CRES_MANAGE: null,

        // 责任工序经理确认时间(改善措施确定)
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

        // 计划部审批意见
        CAUDITMSG_JH: null,

        // 采购部审批意见
        CAUDITMSG_CG: null,

        // 记录保存年数
        SAVE_TIME: null,

        // 不合格品表单编号
        CNG_NO: null,
        // 当前流程
        Flow_NO: null,
        // 缺陷类型
        CDEFAULT_TYPE: null,
        // 责任主管(原因分析）
        CRES_SUPERVISE: null,
        // 责任归属人
        CRES_HAVE_MAN: null,
        // 责任归属人确认时间
        CRES_HAVE_MAN_TIME: null,
        // 责任归属人主管
        CRES_HAVE_SUPERVISE: null,
      },

      CDEFAULT_TYPEList: [], //缺陷类型
      options2: [], //工序
      workOrder: [], //工单
      CLOT_List: [], //LOT
      options1: [], //产品
      GetRoleAll: [205359627268166, 212468888121414], //权限主管列表
      Flow_NO: [
        "申请中",
        "初步确认",
        "责任归属确认",
        "工艺部跟进",
        "原因分析",
        "纠正和预防措施责任",
        "纠正和预防措施工艺",
        "跟进验证",
        "审批意见",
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
        申请中: true,
        初步确认: true,
        责任归属确认: true,
        工艺部跟进: true,
        原因分析: true,
        纠正和预防措施责任: true,
        纠正和预防措施工艺: true,
        跟进验证: true,
        审批意见: true,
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
    "data.CNG_TYPE": function (val) {
      if (val != "5") {
        this.data.CDEFAULT_ORDER = "";
      }
    },
    "data.CQC_CRES_BELONG": function (val) {
      if (val != "5") {
        this.data.CQC_CRES_BELONG_OTHER = "";
      }
    },
    "data.CHECK_NUMBER": function (val) {
      if (this.data.Flow_NO == "申请中") {
        if (val && this.data.CNG_NUMBER) {
          //计算不良率、保留两位小数
          this.data.CNG_RATE = (
            (this.data.CNG_NUMBER / this.data.CHECK_NUMBER) *
            100
          ).toFixed(2);
        } else {
          this.data.CNG_RATE = "";
        }
      }
    },
    "data.CNG_NUMBER": function (val) {
      if (this.data.Flow_NO == "申请中") {
        if (val && this.data.CNG_NUMBER) {
          //计算不良率、保留两位小数
          this.data.CNG_RATE = (
            (this.data.CNG_NUMBER / this.data.CHECK_NUMBER) *
            100
          ).toFixed(2);
        } else {
          this.data.CNG_RATE = "";
        }
      }
    },
  },
  methods: {
    init() {
      // GetByParentCode().then(res => {
      //   if (res.code == 200 && res.data.Success) {
      //     this.CDEFAULT_TYPEList = res.data.Datas
      //   } else {
      //     this.CDEFAULT_TYPEList = []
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
      this.permissions = [...this.permissions, ...this.permissionsList];
      if (this.data.Flow_NO == "工艺部跟进" && this.data.CQC_LEVEL == 2) {
        this.data.Flow_NO = "跟进验证";
      } else {
        for (let item = 0; item < this.Flow_NO.length; item++) {
          if (
            this.data.Flow_NO == this.Flow_NO[item] &&
            this.data.Flow_NO != "审批意见"
          ) {
            this.data.Flow_NO = this.Flow_NO[item + 1];
            item++;
          }
        }
      }

      if (!this.data.Flow_NO) {
        this.data.Flow_NO = this.Flow_NO[0];
        this.orderQuery();
        this.GetAll();
        this.GetCitemIdItems();
      }
      if (this.data.Flow_NO == "审批意见") {
        GetRoleAllUser({ CID: 214466632929350 }).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.headUnitList1 = res.data.Datas;
          } else {
            this.$message.error(res.data.Content || res.msg);
          }
        });
      }
      this.isInputDisabled(this.data.Flow_NO);
      this.SupervisorJudgment();
      //'申请中', '初步确认', '工艺部跟进', '原因分析', '纠正和预防措施', '跟进验证', '审批意见'
      switch (this.data.Flow_NO) {
        case "申请中":
          // 处理 '申请中' 的逻辑
          console.log("当前流程：申请中");
          this.data.CAPPLICANT_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CAPPLICANT_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "初步确认":
          // 处理 '初步确认' 的逻辑
          console.log("初步确认");
          this.data.CQC_Confirm_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CQC_Confirm_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "责任归属确认":
          // 处理 '初步确认' 的逻辑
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
        case "原因分析":
          // 处理 '原因分析' 的逻辑
          console.log("当前流程：原因分析");
          this.data.CRES_CONFIRM_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CRES_CONFIRM_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "纠正和预防措施责任":
          // 处理 '纠正和预防措施' 的逻辑
          console.log("当前流程：纠正和预防措施责任");
          this.data.CACTION_CRES_SUPERVISE =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CACTION_CRES_SUPERVISE_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          break;
        case "纠正和预防措施工艺":
          // 处理 '纠正和预防措施' 的逻辑
          console.log("当前流程：纠正和预防措施工艺");
          this.data.CACTION_GY_SUPERVISE =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CACTION_GY_SUPERVISE_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          this.data.CACTION_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "跟进验证":
          // 处理 '跟进验证' 的逻辑
          console.log("当前流程：跟进验证");
          this.data.CQC_FOLLOW_UP_MAN =
            getLocalStorageStore("userInfo")?.CDISPLAY_NAME;
          this.data.CQC_FOLLOW_UP_MAN_TIME = moment().format(
            "YYYY-MM-DD HH:mm:ss"
          );
          this.data.CQC_FOLLOW_UP_TIME = moment().format("YYYY-MM-DD HH:mm:ss");
          break;
        case "审批意见":
          // 处理 '审批意见' 的逻辑
          // this.data.CRES_SUPERVISE = getLocalStorageStore('userInfo')?.CDISPLAY_NAME || "张思豪"
          // this.data.CRES_SUPERVISE_TIME = moment().format('YYYY-MM-DD HH:mm:ss')
          break;
        default:
          // 处理未知状态的逻辑
          console.log("未知流程状态");
      }
    },
    // 禁用权限判断
    isInputDisabled(flowNo) {
      // 判断是否禁
      const hasPermission = this.JudgmentAuthority(this.data.Flow_NO);
      this.Flow_NO.forEach((item, idx) => {
        if (item == flowNo && hasPermission) {
          this.disabled[item] = false;
        }
      });
    },
    // 提交权限判断
    isInputDisabled1(flowNo) {
      // 判断是否禁
      let _show = false;
      const hasPermission = this.JudgmentAuthority(this.data.Flow_NO);
      this.Flow_NO.forEach((item, idx) => {
        if (item == flowNo && hasPermission) {
          _show = true;
        }
      });
      return _show;
    },
    // 拥有权限
    JudgmentAuthority(Flow_NO) {
      //'申请中', '初步确认', '工艺部跟进', '原因分析', '纠正和预防措施', '跟进验证', '审批意见'
      let obj = {
        "UN-01": ["申请中"], //不合格品申请人
        "UN-02": ["跟进验证", "初步确认", "审批意见"], //不合格品 品质部主管确认
        "UN-08": [], //不合格品-工程部
        "UN-09": ["审批意见"], //不合格品-生产部
        "UN-11": [], //不合格品-IQC
        "UN-12": [], //不合格品-其他角色
        "UN-13": [], //不合格品-设备部
        "UN-14": ["工艺部跟进", "纠正和预防措施工艺", "审批意见"], //不合格品-工艺
      };
      //责任归属权限判断
      let CQC_CRES_BELONG = {
        0: "UN-09", //不合格品-生产部
        1: "UN-14", //不合格品 工艺
        2: "UN-13", //不合格品-设备部
        3: "UN-11", //不合格品-生产部
        4: "UN-08", //不合格品-工程部
        5: "UN-12", //不合格品-其他角色
      };
      if (
        this.data.CQC_CRES_BELONG !== "" &&
        this.data.CQC_CRES_BELONG !== null
      ) {
        obj[CQC_CRES_BELONG[this.data.CQC_CRES_BELONG]]?.push("责任归属确认");
        obj[CQC_CRES_BELONG[this.data.CQC_CRES_BELONG]]?.push("原因分析");
        obj[CQC_CRES_BELONG[this.data.CQC_CRES_BELONG]]?.push(
          "纠正和预防措施责任"
        );
      }
      let show = false;
      this.permissions.forEach((item) => {
        if (obj[item]?.includes(Flow_NO)) {
          show = true;
        }
      });
      return show;
    },
    //主管下拉
    SupervisorJudgment() {
      if (
        this.data.Flow_NO == "申请中" ||
        this.data.Flow_NO == "初步确认" ||
        this.data.Flow_NO == "跟进验证"
      ) {
        this.GetRoleAllUser(this.GetRoleAll[0]);
      } else if (
        this.data.Flow_NO == "纠正和预防措施工艺" ||
        this.data.Flow_NO == "工艺部跟进"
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
    onSubmit() {
      console.log(this.JudgmentAuthority(this.data.Flow_NO));
      if (!this.isInputDisabled1(this.data.Flow_NO)) {
        this.$message.error("没有权限");
        return;
      }
      if (this.data.Flow_NO == "申请中") {
        AddDefectiveData(this.data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      } else {
        let _data = { ...this.data };
        if (this.data.Flow_NO == "跟进验证" && this.data.CQC_FOLLOW_UP == "1") {
          _data = {
            // 工序名称
            CPROCESS_NAME: this.data.CPROCESS_NAME,
            CID: this.data.CID,

            // 申请单位
            CAPPLICANT_DEPARTMENT: this.data.CAPPLICANT_DEPARTMENT,

            // 问题描述
            ERROR_MSG: this.data.ERROR_MSG,

            // 申请人
            CAPPLICANT_MAN: this.data.CAPPLICANT_MAN,

            // 申请时间
            CAPPLICANT_TIME: this.data.CAPPLICANT_TIME,

            // 主管确认
            CSUPERVISE_MAN: this.data.CSUPERVISE_MAN,

            // 主管确认时间
            CSUPERVISE_TIME: this.data.CSUPERVISE_TIME,

            // 纠正和预防措施
            CDISPOSAL_OPINION: null,

            // 品质确认人
            CQC_Confirm_MAN: this.data.CQC_Confirm_MAN,

            // 品质确认时间
            CQC_Confirm_TIME: this.data.CQC_Confirm_TIME,

            // 原因分析
            CCAUSE_ANALYSIS: null,

            // 改善措施
            CACTION: null,

            // 品质审核人
            CQC_AUDIT_MAN: null,

            // 品质审核时间
            CQC_AUDIT_TIME: null,

            // 生产部审批意见
            CAUDITMSG_SC: null,

            // 工艺部审批意见
            CAUDITMSG_GY: null,

            // 品质部审批意见
            CAUDITMSG_PZ: null,

            // 总经办审批意见
            CAUDITMSG_ZJB: null,

            // 缺陷类型描述(缺陷类型其他)
            CDEFAULT_ORDER: this.data.CDEFAULT_ORDER,

            // 不良类型
            CNG_TYPE: this.data.CNG_TYPE,

            // 料号/批号
            CLOT: this.data.CLOT,

            // Lot卡号
            CLOT_NO: this.data.CLOT_NO,

            // 抽查数量
            CHECK_NUMBER: this.data.CHECK_NUMBER,

            // 不良数量
            CNG_NUMBER: this.data.CNG_NUMBER,
            CUNIT: this.data.CUNIT,

            // 不良率
            CNG_RATE: this.data.CNG_RATE,

            // 品质部判定
            CQC_RULE: this.data.CQC_RULE,

            // 严重程度(品质部认为的严重程度)
            CQC_LEVEL: this.data.CQC_LEVEL,

            // 责任归属
            CQC_CRES_BELONG: this.data.CQC_CRES_BELONG,

            // 责任归属其他描述
            CQC_CRES_BELONG_OTHER: this.data.CQC_CRES_BELONG_OTHER,

            // 处理意见
            CQC_VIEW: this.data.CQC_VIEW,

            // 品质审核人意见
            CQC_CONFIRM_REMARK: null,

            // 品质主管确认
            CQC_CSUPERVISE_MAN: this.data.CQC_CSUPERVISE_MAN,

            // 品质主管确认时间
            CQC_CSUPERVISE_TIME: this.data.CQC_CSUPERVISE_TIME,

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

            // 责任工序主管(改善措施确定)
            CACTION_CRES_SUPERVISE: null,

            // 责任工序主管确认时间(改善措施确定)
            CACTION_CRES_SUPERVISE_TIME: null,

            // 工艺部(改善措施确定)
            CACTION_GY_SUPERVISE: null,

            // 工艺部确认时间(改善措施确定)
            CACTION_GY_SUPERVISE_TIME: null,

            // 时间(改善措施确定)
            CACTION_TIME: null,

            // 责任工序经理(改善措施确定)
            CACTION_CRES_MANAGE: null,

            // 责任工序经理确认时间(改善措施确定)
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

            // 计划部审批意见
            CAUDITMSG_JH: null,

            // 采购部审批意见
            CAUDITMSG_CG: null,

            // 记录保存年数
            SAVE_TIME: null,

            // 不合格品表单编号
            CNG_NO: null,
            // 当前流程
            Flow_NO: "责任归属确认",
            // 缺陷类型
            CDEFAULT_TYPE: this.data.CDEFAULT_TYPE,
            // 责任主管(原因分析）
            CRES_SUPERVISE: null,
            // 责任归属人
            CRES_HAVE_MAN: this.data.CRES_HAVE_MAN,
            // 责任归属人确认时间
            CRES_HAVE_MAN_TIME: this.data.CRES_HAVE_MAN_TIME,
            // 责任归属人主管
            CRES_HAVE_SUPERVISE: this.data.CRES_HAVE_SUPERVISE,
          };
        }
        UpdateDefectiveData(_data).then((res) => {
          if (res.code == 200 && res.data.Success) {
            this.$message.success("保存成功");
            this.$emit("cancel");
          } else {
            this.$message.error(res.data.Content);
          }
        });
      }

      console.log(this.data);
    },
    onok() {
      let obj = this.$refs.xTable3.getRadioRecord();
      if (!obj) {
        this.$message.error("请选择产品");
      }
      this.data.CITEM_NO = obj.CITEM_NO;
      this.data.CAPPLICANT_DEPARTMENT = obj.CUST_CODE;
      this.showEdit1 = false;
    },
    GetDictionaryByParentCode() {
      GetDictionaryByParentCode({ parentCode: "DeptForDefectiveBillI" }).then(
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
.SubStandardDisposal {
  height: calc(100vh - 180px);
  overflow: hidden;
  /* 全局滚动条样式 */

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
