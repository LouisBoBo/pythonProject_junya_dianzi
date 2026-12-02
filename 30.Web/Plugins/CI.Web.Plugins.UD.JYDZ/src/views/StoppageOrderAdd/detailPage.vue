<template>
    <div class="detailPage">
        <div style="text-align: center;font-size: 18px;font-weight: bold;color: #000;margin-bottom: 10px;">
            基本信息
        </div>
        <div>
            <el-row style="margin-bottom: 8px;">
                <el-col :span="8">
                    <div style="line-height: 24px;">表单编号：{{ localFormData.CNO }}</div>
                </el-col>
                <el-col :span="8">
                    <div style="line-height: 24px;">日期：{{ localFormData.CAPPLY_DATE }}</div>
                </el-col>
                <el-col :span="8">
                    <div style="line-height: 24px;">申请人：{{ localFormData.CAPPLY_NAME }}</div>
                </el-col>
            </el-row>
        </div>
        <el-row style="width: 100%;height: calc(100% - 60px);overflow: hidden;">
            <div style="display: flex; height: 96%;overflow-y: auto; flex-wrap: wrap;">
                <el-col :span="24">
                    <el-descriptions title="" direction="vertical" :column="1" border>
                        <!-- 基本信息 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-size: 16px;font-weight: bold;color: #000;text-align: center;">
                                    详细信息
                                </div>
                            </template>
                            <el-row :gutter="20">
                                <el-col :span="6">
                                    <div class="form-item" style="margin-top: 10px;">
                                        <div class="label">发生部门：</div>
                                        <div class="content">{{ localFormData.COCCUR_PROCESS_NAME }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">暂停种类：</div>
                                        <div class="content">{{ getCategoryName(localFormData.CCATEGORY) }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">受影响生产料号：</div>
                                        <div class="content">{{ localFormData.CITEM_NOS }}</div>
                                    </div>
                                </el-col>
                                <!-- <el-col :span="6">
                  <div class="form-item">
                    <div class="label">责任工序：</div>
                    <div class="content">{{ localFormData.CRESP_PROCESS_NAME }}</div>
                  </div>
                </el-col> -->
                            </el-row>

                            <el-row :gutter="20">
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">批量数：</div>
                                        <div class="content">{{ localFormData.CQTY }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">不良数量：</div>
                                        <div class="content">{{ localFormData.CNG_QTY }} {{ localFormData.CUNIT }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">不良率：</div>
                                        <div class="content">{{ localFormData.CNG_RATE }}%</div>
                                    </div>
                                </el-col>
                            </el-row>

                            <el-row :gutter="20">
                                <el-col :span="24">
                                    <div class="form-item">
                                        <div class="label">不合格描述及原因分析：</div>
                                        <div class="content">{{ localFormData.CSTOP_DESC }}</div>
                                    </div>
                                </el-col>
                            </el-row>

                            <!-- 不良现象描述附件 -->
                            <el-row :gutter="20" v-if="defectDescAttachList.length > 0">
                                <el-col :span="24">
                                    <div class="form-item">
                                        <div class="label">附件：</div>
                                        <div class="content">
                                            <el-tag v-for="item in defectDescAttachList" :key="item.name"
                                                @click="handleAttachClick(item)" effect="plain" class="attach-tag">
                                                {{ item.name }}
                                            </el-tag>
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>

                            <!-- <el-row :gutter="20">
                <el-col :span="24">
                  <div class="form-item">
                    <div class="label">备注：</div>
                    <div class="content">此单一式三份，分发生产、品质。</div>
                  </div>
                </el-col>
              </el-row> -->

                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="content">
                                            申请人：{{ localFormData.CAPPLY_NAME }} {{ localFormData.CAPPLY_DATE }}
                                        </div>
                                    </div>
                                </el-col>
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="content">
                                            审核：{{ localFormData.CPZ_EXAMINE_MAN }} {{ localFormData.CPZ_EXAMINE_DATE }}
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>
                        </el-descriptions-item>


                        <!-- 改善方案或临时对策 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    改善方案或临时对策</div>
                            </template>
                            <el-input v-if="isImprovementEditable" v-model="submitForm.CROOT_REASON" type="textarea"
                                :rows="3" placeholder="请输入改善方案或临时对策" />
                            <span v-else>{{ localFormData.CTEMP_SCHEME }}</span>
                            <el-row :gutter="20" style="margin-top: 10px;">
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="label">责任人：</div>
                                        <div class="content">
                                            <template
                                                v-if="isImprovementEditable && $route.name === 'StoppageOrderAppend'">
                                                {{ currentUser.CDISPLAY_NAME }} {{ currentTime }}
                                            </template>
                                            <template v-else>
                                                {{ localFormData.CSCHEME_IN_MAN }} {{ localFormData.CSCHEME_IN_DATE }}
                                            </template>
                                        </div>
                                    </div>
                                </el-col>
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="label">计划完成时间：</div>
                                        <div class="content">
                                            <el-date-picker v-if="isImprovementEditable" v-model="submitForm.CPLAN_DATE"
                                                type="datetime" size="small" style="width: 200px"
                                                value-format="yyyy-MM-dd HH:mm:ss" placeholder="请选择计划完成时间">
                                            </el-date-picker>
                                            <span v-else>{{ localFormData.CPRE_FINISH_DATE }}</span>
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>


                        </el-descriptions-item>
                        <el-descriptions-item v-if="localFormData.CCURR_NODE !== '未提交'">
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    各部门经理会签</div>
                            </template>
                            <el-row>
                                <el-col :span="24">
                                    <div style="width: 100%; border: 1px solid #EBEEF5;">
                                        <el-row style="border-bottom: 1px solid #EBEEF5;">
                                            <el-col :span="6"
                                                style="border-right: 1px solid #EBEEF5; padding: 8px; display: flex; align-items: center;">
                                                生产部
                                            </el-col>
                                            <el-col :span="6" style="padding: 8px; display: flex; align-items: center;">
                                                {{ getSignNodeInfo('02')?.CREAL_NAME }}
                                                <template v-if="getSignNodeInfo('02')?.CREAL_NAME">
                                                    {{ getSignNodeInfo('02')?.CDATETIME_MODIFIED }}
                                                </template>
                                                <template v-if="getSignNodeInfo('02')?.CDEAL_CONTENT">
                                                    <br>处理意见：{{ getSignNodeInfo('02')?.CDEAL_CONTENT }}
                                                </template>
                                            </el-col>
                                            <el-col :span="6"
                                                style="border-right: 1px solid #EBEEF5; padding: 8px; display: flex; align-items: center;">
                                                工艺部
                                            </el-col>
                                            <el-col :span="6" style="padding: 8px; display: flex; align-items: center;">
                                                {{ getSignNodeInfo('11')?.CREAL_NAME }}
                                                <template v-if="getSignNodeInfo('11')?.CREAL_NAME">
                                                    {{ getSignNodeInfo('11')?.CDATETIME_MODIFIED }}
                                                </template>
                                                <template v-if="getSignNodeInfo('11')?.CDEAL_CONTENT">
                                                    <br>处理意见：{{ getSignNodeInfo('11')?.CDEAL_CONTENT }}
                                                </template>
                                            </el-col>
                                        </el-row>
                                        <el-row style="border-bottom: 1px solid #EBEEF5;">
                                            <el-col :span="6"
                                                style="border-right: 1px solid #EBEEF5; padding: 8px; display: flex; align-items: center;">
                                                计划部
                                            </el-col>
                                            <el-col :span="6" style="padding: 8px; display: flex; align-items: center;">
                                                {{ getSignNodeInfo('1401')?.CREAL_NAME }}
                                                <template v-if="getSignNodeInfo('1401')?.CREAL_NAME">
                                                    {{ getSignNodeInfo('1401')?.CDATETIME_MODIFIED }}
                                                </template>
                                                <template v-if="getSignNodeInfo('1401')?.CDEAL_CONTENT">
                                                    <br>处理意见：{{ getSignNodeInfo('1401')?.CDEAL_CONTENT }}
                                                </template>
                                            </el-col>
                                            <el-col :span="6"
                                                style="border-right: 1px solid #EBEEF5; padding: 8px; display: flex; align-items: center;">
                                                维修（机器故障时）
                                            </el-col>
                                            <el-col :span="6" style="padding: 8px; display: flex; align-items: center;">
                                                {{ getSignNodeInfo('06')?.CREAL_NAME }}
                                                <template v-if="getSignNodeInfo('06')?.CREAL_NAME">
                                                    {{ getSignNodeInfo('06')?.CDATETIME_MODIFIED }}
                                                </template>
                                                <template v-if="getSignNodeInfo('06')?.CDEAL_CONTENT">
                                                    <br>处理意见：{{ getSignNodeInfo('06')?.CDEAL_CONTENT }}
                                                </template>
                                            </el-col>
                                        </el-row>
                                        <el-row
                                            style="border-bottom: 1px solid #EBEEF5; display: flex; align-items: stretch;">
                                            <!-- 分管领导 -->
                                            <el-col :span="6"
                                                style="border-right: 1px solid #EBEEF5; padding: 8px; display: flex; align-items: center;">
                                                分管领导
                                            </el-col>
                                            <el-col :span="6" style="padding: 8px; display: flex; align-items: center;">
                                                <div>
                                                    {{ getSignNodeInfo('FGLD')?.CREAL_NAME }}
                                                    <template v-if="getSignNodeInfo('FGLD')?.CREAL_NAME">
                                                        {{ getSignNodeInfo('FGLD')?.CDATETIME_MODIFIED }}
                                                    </template>
                                                    <template v-if="getSignNodeInfo('FGLD')?.CDEAL_CONTENT">
                                                        <br>处理意见：{{ getSignNodeInfo('FGLD')?.CDEAL_CONTENT }}
                                                    </template>
                                                </div>
                                            </el-col>
                                            <!-- 总经理批准 -->
                                            <el-col :span="6"
                                                style="border: 1px solid #EBEEF5; padding: 8px; display: flex; align-items: center;">
                                                总经理批准
                                            </el-col>
                                            <el-col :span="6" style="padding: 8px; display: flex; align-items: center;">
                                                <div>
                                                    {{ getSignNodeInfo('01')?.CREAL_NAME }}
                                                    <template v-if="getSignNodeInfo('01')?.CREAL_NAME">
                                                        {{ getSignNodeInfo('01')?.CDATETIME_MODIFIED }}
                                                    </template>
                                                    <template v-if="getSignNodeInfo('01')?.CDEAL_CONTENT">
                                                        <br>处理意见：{{ getSignNodeInfo('01')?.CDEAL_CONTENT }}
                                                    </template>
                                                </div>
                                            </el-col>
                                        </el-row>
                                    </div>
                                </el-col>
                            </el-row>
                        </el-descriptions-item>
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    制定长期有效的纠正措施</div>
                            </template>
                            <el-input
                                v-if="formData.basicInfo.CCURR_NODE === '制定长期有效纠正措施' && $route.name === 'StoppageOrderAppend'"
                                v-model="submitForm.CCORRECT_SCHEME" type="textarea" :rows="3"
                                placeholder="请输入长期有效的纠正措施" />
                            <span v-else>{{ localFormData.CCORRECT_SCHEME }}</span>
                            <el-row :gutter="20" style="margin-top: 10px;">
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="label">填写：</div>
                                        <div class="content">
                                            <template
                                                v-if="formData.basicInfo.CCURR_NODE === '制定长期有效纠正措施' && $route.name === 'StoppageOrderAppend'">
                                                {{ currentUser.CDISPLAY_NAME }} {{ currentTime }}
                                            </template>
                                            <template v-else>
                                                {{ localFormData.CGY_IN_MAN }} {{ localFormData.CGY_IN_DATE }}
                                            </template>
                                        </div>
                                    </div>
                                </el-col>
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="label">审核：</div>
                                        <div class="content">
                                            {{ localFormData.CGY_EXAMINE_MAN }} {{ localFormData.CGY_EXAMINE_DATE }}
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>
                        </el-descriptions-item>

                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">效果确认
                                </div>
                            </template>
                            <el-input
                                v-if="formData.basicInfo.CCURR_NODE === '效果确认' && $route.name === 'StoppageOrderAppend'"
                                v-model="submitForm.CIPQA_CONFIRM" type="textarea" :rows="3" placeholder="请输入改善效果确认" />
                            <span v-else>{{ localFormData.CIPQA_CONFIRM }}</span>
                            <div class="upload-container">
                                <div class="attach-list" v-if="effectConfirmAttachList.length">
                                    <el-tag v-for="item in effectConfirmAttachList"
                                        @close="handleEffectAttachRemove(item)" :key="item.name" closable effect="plain"
                                        class="attach-tag">
                                        <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload
                                    v-if="formData.basicInfo.CCURR_NODE === '效果确认' && $route.name === 'StoppageOrderAppend'"
                                    action="#" list-type="picture-card" :auto-upload="false" :file-list="effectFileList"
                                    :on-change="handleEffectFileChange" :before-remove="handleEffectFileRemove">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                            <el-row :gutter="20" style="margin-top: 10px;">
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="label">QA确认人：</div>
                                        <div class="content">
                                            <template
                                                v-if="formData.basicInfo.CCURR_NODE === '效果确认' && $route.name === 'StoppageOrderAppend'">
                                                {{ currentUser.CDISPLAY_NAME }} {{ currentTime }}
                                            </template>
                                            <template v-else>
                                                {{ localFormData.CIPQA_IN_MAN }} {{ localFormData.CIPQA_IN_DATE }}
                                            </template>
                                        </div>
                                    </div>
                                </el-col>
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="label">审核：</div>
                                        <div class="content">
                                            {{ localFormData.CIPQA_EXAMINE_MAN }} {{ localFormData.CIPQA_EXAMINE_DATE }}
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>
                        </el-descriptions-item>


                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    改善后生产状况</div>
                            </template>
                            <el-input
                                v-if="formData.basicInfo.CCURR_NODE === '效果确认' && $route.name === 'StoppageOrderAppend'"
                                v-model="submitForm.CQA_PROD_STATUS" type="textarea" :rows="3"
                                placeholder="请输入改善后生产状况" />
                            <span v-else>{{ localFormData.CQA_PROD_STATUS }}</span>
                            <div class="upload-container">
                                <div class="attach-list" v-if="prodStatusAttachList.length">
                                    <el-tag v-for="item in prodStatusAttachList"
                                        @close="handleProdStatusAttachRemove(item)" :key="item.name" closable
                                        effect="plain" class="attach-tag">
                                        <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload
                                    v-if="formData.basicInfo.CCURR_NODE === '效果确认' && $route.name === 'StoppageOrderAppend'"
                                    action="#" list-type="picture-card" :auto-upload="false"
                                    :file-list="prodStatusFileList" :on-change="handleProdStatusFileChange"
                                    :before-remove="handleProdStatusFileRemove">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                            <el-row :gutter="20" style="margin-top: 10px;">
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="label">QA记录：</div>
                                        <div class="content">
                                            <template
                                                v-if="formData.basicInfo.CCURR_NODE === '效果确认' && $route.name === 'StoppageOrderAppend'">
                                                {{ currentUser.CDISPLAY_NAME }} {{ currentTime }}
                                            </template>
                                            <template v-else>
                                                {{ localFormData.CQA_IN_MAN }} {{ localFormData.CQA_IN_DATE }}
                                            </template>
                                        </div>
                                    </div>
                                </el-col>
                                <el-col :span="12">
                                    <div class="form-item">
                                        <div class="label">审核：</div>
                                        <div class="content">
                                            {{ localFormData.CQA_EXAMINE_MAN }} {{ localFormData.CQA_EXAMINE_DATE }}
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>
                        </el-descriptions-item>

                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    恢复正常生产通知</div>
                            </template>
                            <el-input
                                v-if="formData.basicInfo.CCURR_NODE === '效果确认' && $route.name === 'StoppageOrderAppend'"
                                v-model="submitForm.CRESTORE_NOTICE" type="textarea" :rows="3"
                                placeholder="请输入恢复正常生产通知" />
                            <span v-else>{{ localFormData.CRESTORE_NOTICE }}</span>
                            <el-row :gutter="20" style="margin-top: 10px;">
                                <el-col :span="8">
                                    <div class="form-item">
                                        <div class="label">QA工程师：</div>
                                        <div class="content">
                                            <template
                                                v-if="formData.basicInfo.CCURR_NODE === '效果确认' && $route.name === 'StoppageOrderAppend'">
                                                {{ currentUser.CDISPLAY_NAME }} {{ currentTime }}
                                            </template>
                                            <template v-else>
                                                {{ localFormData.CRESTORE_IN_MAN }} {{ localFormData.CRESTORE_IN_DATE }}
                                            </template>
                                        </div>
                                    </div>
                                </el-col>
                                <el-col :span="8">
                                    <div class="form-item">
                                        <div class="label">审核：</div>
                                        <div class="content">
                                            {{ localFormData.CRESTORE_EXAMINE_MAN }} {{
                                                localFormData.CRESTORE_EXAMINE_DATE }}
                                            <!-- {{localFormData.CRESULT_DESC }} -->
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>
                        </el-descriptions-item>
                    </el-descriptions>
                    <div style="text-align: left;margin-top: 10px;font-size: 16px;color: #999;font-weight: bold;">
                        备注：此单一式二份，分发生产、品质。
                    </div>
                </el-col>
            </div>
        </el-row>
        <div style="text-align: right;margin-top: 10px;">
            <vxe-button type="primary" @click="$emit('cancel')">关闭</vxe-button>
            <vxe-button v-if="isImprovementEditable" status="primary" :loading="submitLoading" :disabled="submitLoading"
                @click="onSubmit">
                {{ submitLoading ? '提交中...' : '提交' }}
            </vxe-button>
        </div>
    </div>
</template>

<script>
import { SaveImproveScheme, SaveCorrectScheme, SaveEffectConfirm, UploadAttaches, RecoverProduceNotice } from './Api';
import moment from 'moment';
import { getLocalStorageStore } from '@/util/setStore';

export default {
    name: "detailPage",
    props: {
        formData: {
            type: Object,
            default: () => ({
                basicInfo: {},
                detailInfo: {},
                attachments: [],
                flowInfo: {},
            })
        },
        permissionsList: {
            type: Array,
            default: () => []
        }
    },
    data() {
        return {
            moment,
            userInfo: getLocalStorageStore('userInfo'),
            currentTime: moment().format('YYYY-MM-DD HH:mm:ss'),
            submitLoading: false,
            submitForm: {
                CROOT_REASON: '',
                CPLAN_DATE: '',
                CCORRECT_SCHEME: '',
                CIPQA_CONFIRM: '',
                CQA_PROD_STATUS: '',
                CRESTORE_NOTICE: ''
            },
            attachmentList: this.formData.attachments || [],
            flowData: this.formData.flowInfo || {},
            defectDescAttachList: [],
            effectConfirmAttachList: [],
            effectFileList: [],
            prodStatusAttachList: [],
            prodStatusFileList: []
        };
    },
    computed: {
        isImprovementEditable() {
            return this.$route.name === 'StoppageOrderAppend' && this.formData.basicInfo.CCURR_NODE === '改善方案或临时对策';
        },
        isCorrectiveEditable() {
            return this.$route.name === 'StoppageOrderAppend' && this.formData.basicInfo.CCURR_NODE === '制定长期有效纠正措施';
        },
        isEffectConfirmEditable() {
            return this.$route.name === 'StoppageOrderAppend' && this.formData.basicInfo.CCURR_NODE === '效果确认';
        },
        isProductionStatusEditable() {
            return this.$route.name === 'StoppageOrderAppend' && this.formData.basicInfo.CCURR_NODE === '效果确认';
        },
        isRestoreEditable() {
            return this.$route.name === 'StoppageOrderAppend' && this.formData.basicInfo.CCURR_NODE === '恢复正常生产通知';
        },
        localFormData() {
            return {
                ...this.formData.basicInfo,
                ...this.formData.detailInfo,
                ...this.formData.flowInfo,
                ...this.flowData,
                ...this.submitForm,
                CROOT_REASON_MAN: this.flowData.CROOT_REASON_MAN || '',
                CROOT_REASAON_DATE: this.flowData.CROOT_REASAON_DATE || '',
                CQA_PROD_STATUS: this.submitForm.CQA_PROD_STATUS || this.formData.detailInfo.CQA_PROD_STATUS || ''
            };
        },
        currentUser() {
            return JSON.parse(localStorage.getItem('userInfo') || '{}');
        }
    },
    watch: {
        'formData.attachments': {
            handler(newVal) {
                if (newVal?.length) {
                    this.initAttachList(newVal);
                }
            },
            immediate: true,
            deep: true
        },
        'formData.detailInfo': {
            handler(newVal) {
                if (newVal) {
                    // this.initFormData();
                }
            },
            immediate: true,
            deep: true
        }
    },
    created() {
        this.init();
    },
    methods: {
        init() {
            if (this.formData) {
                this.initFormData();
            }
        },
        initAttachList(attachList) {
            if (!attachList) return;

            const processedAttachList = attachList.map(item => ({
                ...item,
                name: item.CPATH.split('/').pop()
            }));

            this.defectDescAttachList = processedAttachList.filter(item => item.CKIND === "01");
            this.effectConfirmAttachList = processedAttachList.filter(item => item.CKIND === "02");
            this.prodStatusAttachList = processedAttachList.filter(item => item.CKIND === "03");
        },
        initFormData() {
            if (this.formData.basicInfo.CCURR_NODE === '改善方案' && this.$route.name === 'StoppageOrderAppend') {
                this.flowData = {
                    ...this.flowData,
                    CROOT_REASON_MAN: this.currentUser.CDISPLAY_NAME,
                    CROOT_REASON_USER_NAME: this.currentUser.CUSER_NAME,
                    CROOT_REASAON_DATE: this.currentTime
                };
            }

            this.submitForm = {
                ...this.submitForm,
                CROOT_REASON: this.formData.detailInfo.CTEMP_SCHEME || '',
                CPLAN_DATE: this.formData.detailInfo.CPRE_FINISH_DATE || '',
                CCORRECT_SCHEME: this.formData.detailInfo.CCORRECT_SCHEME || '',
                CIPQA_CONFIRM: this.formData.detailInfo.CIPQA_CONFIRM || '',
                CQA_PROD_STATUS: this.formData.detailInfo.CQA_PROD_STATUS || '',
                CRESTORE_NOTICE: this.formData.detailInfo.CRESTORE_NOTICE || ''
            };

            // 初始化附件列表
            if (this.formData.detailInfo.AttachList?.length) {
                this.initAttachList(this.formData.detailInfo.AttachList);
            }
        },
        handleAttachClick(file) {
            if (file.CPATH) {
                window.open(window.location.origin + "/" + file.CPATH);
            }
        },
        async onSubmit() {
            if (this.submitLoading) return;
            this.submitLoading = true;

            try {
                // 改善方案环节
                if (this.isImprovementEditable) {
                    // 校验必填参数
                    if (!this.submitForm.CROOT_REASON) {
                        this.$message.error('请输入改善方案或临时对策');
                        this.submitLoading = false;
                        return;
                    }
                    if (!this.submitForm.CPLAN_DATE) {
                        this.$message.error('请选择计划完成时间');
                        this.submitLoading = false;
                        return;
                    }

                    // 调用改善方案保存接口
                    const res = await SaveImproveScheme({
                        CID: this.formData.detailInfo.CID || 0,
                        CRESP_PROCESS_ID: this.formData.detailInfo.CRESP_PROCESS_ID || 0,
                        CAPPLY_NAME: this.formData.detailInfo.CAPPLY_NAME || '',
                        CAPPLY_DATE: this.formData.detailInfo.CAPPLY_DATE || '',
                        CNO: this.formData.detailInfo.CNO || '',
                        CRESP_PROCESS_NAME: this.formData.detailInfo.CRESP_PROCESS_NAME || '',
                        COCCUR_PROCESS_NO: this.formData.detailInfo.COCCUR_PROCESS_NO || '',
                        COCCUR_PROCESS_NAME: this.formData.detailInfo.COCCUR_PROCESS_NAME || '',
                        CCATEGORY: this.formData.detailInfo.CCATEGORY || '',
                        CCATEGORY_NAME: this.formData.detailInfo.CCATEGORY_NAME || '',
                        CQTY: this.formData.detailInfo.CQTY || 0,
                        CNG_QTY: this.formData.detailInfo.CNG_QTY || 0,
                        CNG_RATE: this.formData.detailInfo.CNG_RATE || 0,
                        CSTOP_DESC: this.formData.detailInfo.CSTOP_DESC || '',
                        CGN_DESC: this.formData.detailInfo.CGN_DESC || '',
                        CITEM_NOS: this.formData.detailInfo.CITEM_NOS || '',
                        SignNodeList: this.formData.detailInfo.SignNodeList || [],
                        Mode: 2, // 提交模式
                        RealName: this.currentUser.CDISPLAY_NAME,
                        AttachList: [],
                        CUSER_CREATED: this.currentUser.CUSER_NAME,
                        ExamineNode: this.formData.basicInfo.ExamineNode || null,
                        // 改善方案相关字段
                        CTEMP_SCHEME: this.submitForm.CROOT_REASON,
                        CPRE_FINISH_DATE: this.submitForm.CPLAN_DATE,
                        CSCHEME_IN_MAN: this.currentUser.CDISPLAY_NAME,
                        CSCHEME_IN_USER_NAME: this.currentUser.CUSER_NAME,
                        CSCHEME_IN_DATE: this.currentTime,
                        // 其他字段从详情数据获取
                        CSC_CONFIRM_MAN: this.formData.detailInfo.CSC_CONFIRM_MAN || '',
                        CSC_CONFIRM_USER_NAME: this.formData.detailInfo.CSC_CONFIRM_USER_NAME || '',
                        CSC_CONFIRM_DATE: this.formData.detailInfo.CSC_CONFIRM_DATE || null,
                        CGY_CONFIRM_MAN: this.formData.detailInfo.CGY_CONFIRM_MAN || '',
                        CGY_CONFIRM_USER_NAME: this.formData.detailInfo.CGY_CONFIRM_USER_NAME || '',
                        CGY_CONFIRM_DATE: this.formData.detailInfo.CGY_CONFIRM_DATE || null,
                        CPZ_EXAMINE_MAN: this.formData.detailInfo.CPZ_EXAMINE_MAN || '',
                        CPZ_EXAMINE_USER_NAME: this.formData.detailInfo.CPZ_EXAMINE_USER_NAME || '',
                        CPZ_EXAMINE_DATE: this.formData.detailInfo.CPZ_EXAMINE_DATE || null,
                        CPZ_APPROVE_MAN: this.formData.detailInfo.CPZ_APPROVE_MAN || '',
                        CPZ_APPROVE_USER_NAME: this.formData.detailInfo.CPZ_APPROVE_USER_NAME || '',
                        CPZ_APPROVE_DATE: this.formData.detailInfo.CPZ_APPROVE_DATE || null,
                        CCORRECT_SCHEME: this.formData.detailInfo.CCORRECT_SCHEME || '',
                        CGY_IN_MAN: this.formData.detailInfo.CGY_IN_MAN || '',
                        CGY_IN_USER_NAME: this.formData.detailInfo.CGY_IN_USER_NAME || '',
                        CGY_IN_DATE: this.formData.detailInfo.CGY_IN_DATE || null,
                        CGY_EXAMINE_MAN: this.formData.detailInfo.CGY_EXAMINE_MAN || '',
                        CGY_EXAMINE_USER_NAME: this.formData.detailInfo.CGY_EXAMINE_USER_NAME || '',
                        CGY_EXAMINE_DATE: this.formData.detailInfo.CGY_EXAMINE_DATE || null,
                        CIPQA_CONFIRM: this.formData.detailInfo.CIPQA_CONFIRM || '',
                        CIPQA_IN_MAN: this.formData.detailInfo.CIPQA_IN_MAN || '',
                        CIPQA_IN_USER_NAME: this.formData.detailInfo.CIPQA_IN_USER_NAME || '',
                        CIPQA_IN_DATE: this.formData.detailInfo.CIPQA_IN_DATE || null,
                        CIPQA_EXAMINE_MAN: this.formData.detailInfo.CIPQA_EXAMINE_MAN || '',
                        CIPQA_EXAMINE_USER_NAME: this.formData.detailInfo.CIPQA_EXAMINE_USER_NAME || '',
                        CIPQA_EXAMINE_DATE: this.formData.detailInfo.CIPQA_EXAMINE_DATE || null,
                        CQA_PROD_STATUS: this.formData.detailInfo.CQA_PROD_STATUS || '',
                        CQA_IN_MAN: this.formData.detailInfo.CQA_IN_MAN || '',
                        CQA_IN_USER_NAME: this.formData.detailInfo.CQA_IN_USER_NAME || '',
                        CQA_IN_DATE: this.formData.detailInfo.CQA_IN_DATE || null,
                        CQA_EXAMINE_MAN: this.formData.detailInfo.CQA_EXAMINE_MAN || '',
                        CQA_EXAMINE_USER_NAME: this.formData.detailInfo.CQA_EXAMINE_USER_NAME || '',
                        CQA_EXAMINE_DATE: this.formData.detailInfo.CQA_EXAMINE_DATE || null,
                        CRESTORE_NOTICE: this.formData.detailInfo.CRESTORE_NOTICE || '',
                        CRESTORE_IN_MAN: this.formData.detailInfo.CRESTORE_IN_MAN || '',
                        CRESTORE_IN_USER_NAME: this.formData.detailInfo.CRESTORE_IN_USER_NAME || '',
                        CRESTORE_IN_DATE: this.formData.detailInfo.CRESTORE_IN_DATE || null,
                        CRESTORE_EXAMINE_MAN: this.formData.detailInfo.CRESTORE_EXAMINE_MAN || '',
                        CRESTORE_EXAMINE_USER_NAME: this.formData.detailInfo.CRESTORE_EXAMINE_USER_NAME || '',
                        CRESTORE_EXAMINE_DATE: this.formData.detailInfo.CRESTORE_EXAMINE_DATE || null,
                        CRESULT: this.formData.detailInfo.CRESULT || '',
                        CRESULT_DESC: this.formData.detailInfo.CRESULT_DESC || ''
                    });

                    if (res.code === 200 && res.data.Success) {
                        this.$message.success('提交成功');
                        this.$emit('refresh');
                        this.$emit('close');
                    } else {
                        this.$message.error(res.data.Content || res.msg || '操作失败');
                        this.submitLoading = false;
                        return;
                    }
                }
                // 制定长期有效纠正措施环节
                else if (this.isCorrectiveEditable) {
                    // 校验必填参数
                    if (!this.submitForm.CCORRECT_SCHEME) {
                        this.$message.error('请输入长期有效的纠正措施');
                        this.submitLoading = false;
                        return;
                    }

                    // 调用长期有效纠正措施保存接口
                    const res = await SaveCorrectScheme({
                        CID: this.formData.detailInfo.CID || 0,
                        CRESP_PROCESS_ID: this.formData.detailInfo.CRESP_PROCESS_ID || 0,
                        CAPPLY_NAME: this.formData.detailInfo.CAPPLY_NAME || '',
                        CAPPLY_DATE: this.formData.detailInfo.CAPPLY_DATE || '',
                        CNO: this.formData.detailInfo.CNO || '',
                        CRESP_PROCESS_NAME: this.formData.detailInfo.CRESP_PROCESS_NAME || '',
                        COCCUR_PROCESS_NO: this.formData.detailInfo.COCCUR_PROCESS_NO || '',
                        COCCUR_PROCESS_NAME: this.formData.detailInfo.COCCUR_PROCESS_NAME || '',
                        CCATEGORY: this.formData.detailInfo.CCATEGORY || '',
                        CCATEGORY_NAME: this.formData.detailInfo.CCATEGORY_NAME || '',
                        CQTY: this.formData.detailInfo.CQTY || 0,
                        CNG_QTY: this.formData.detailInfo.CNG_QTY || 0,
                        CNG_RATE: this.formData.detailInfo.CNG_RATE || 0,
                        CSTOP_DESC: this.formData.detailInfo.CSTOP_DESC || '',
                        CGN_DESC: this.formData.detailInfo.CGN_DESC || '',
                        CITEM_NOS: this.formData.detailInfo.CITEM_NOS || '',
                        SignNodeList: this.formData.detailInfo.SignNodeList || [],
                        Mode: 2, // 提交模式
                        RealName: this.currentUser.CDISPLAY_NAME,
                        AttachList: [],
                        CUSER_CREATED: this.currentUser.CUSER_NAME,
                        ExamineNode: this.formData.basicInfo.ExamineNode || null,
                        // 从详情数据获取
                        CSC_CONFIRM_MAN: this.formData.detailInfo.CSC_CONFIRM_MAN || '',
                        CSC_CONFIRM_USER_NAME: this.formData.detailInfo.CSC_CONFIRM_USER_NAME || '',
                        CSC_CONFIRM_DATE: this.formData.detailInfo.CSC_CONFIRM_DATE || null,
                        CGY_CONFIRM_MAN: this.formData.detailInfo.CGY_CONFIRM_MAN || '',
                        CGY_CONFIRM_USER_NAME: this.formData.detailInfo.CGY_CONFIRM_USER_NAME || '',
                        CGY_CONFIRM_DATE: this.formData.detailInfo.CGY_CONFIRM_DATE || null,
                        CPZ_EXAMINE_MAN: this.formData.detailInfo.CPZ_EXAMINE_MAN || '',
                        CPZ_EXAMINE_USER_NAME: this.formData.detailInfo.CPZ_EXAMINE_USER_NAME || '',
                        CPZ_EXAMINE_DATE: this.formData.detailInfo.CPZ_EXAMINE_DATE || null,
                        CPZ_APPROVE_MAN: this.formData.detailInfo.CPZ_APPROVE_MAN || '',
                        CPZ_APPROVE_USER_NAME: this.formData.detailInfo.CPZ_APPROVE_USER_NAME || '',
                        CPZ_APPROVE_DATE: this.formData.detailInfo.CPZ_APPROVE_DATE || null,
                        CTEMP_SCHEME: this.formData.detailInfo.CTEMP_SCHEME || '',
                        CPRE_FINISH_DATE: this.formData.detailInfo.CPRE_FINISH_DATE || null,
                        CSCHEME_IN_MAN: this.formData.detailInfo.CSCHEME_IN_MAN || '',
                        CSCHEME_IN_USER_NAME: this.formData.detailInfo.CSCHEME_IN_USER_NAME || '',
                        CSCHEME_IN_DATE: this.formData.detailInfo.CSCHEME_IN_DATE || null,
                        CSCHEME_EXAMINE_MAN: this.formData.detailInfo.CSCHEME_EXAMINE_MAN || '',
                        CSCHEME_EXAMINE_USER_NAME: this.formData.detailInfo.CSCHEME_EXAMINE_USER_NAME || '',
                        CSCHEME_EXAMINE_DATE: this.formData.detailInfo.CSCHEME_EXAMINE_DATE || null,
                        // 长期有效纠正措施相关字段
                        CCORRECT_SCHEME: this.submitForm.CCORRECT_SCHEME,
                        CGY_IN_MAN: this.currentUser.CDISPLAY_NAME,
                        CGY_IN_USER_NAME: this.currentUser.CUSER_NAME,
                        CGY_IN_DATE: this.currentTime,
                        CGY_EXAMINE_MAN: this.formData.detailInfo.CGY_EXAMINE_MAN || '',
                        CGY_EXAMINE_USER_NAME: this.formData.detailInfo.CGY_EXAMINE_USER_NAME || '',
                        CGY_EXAMINE_DATE: this.formData.detailInfo.CGY_EXAMINE_DATE || null,
                        // 其他字段从详情数据获取
                        CIPQA_CONFIRM: this.formData.detailInfo.CIPQA_CONFIRM || '',
                        CIPQA_IN_MAN: this.formData.detailInfo.CIPQA_IN_MAN || '',
                        CIPQA_IN_USER_NAME: this.formData.detailInfo.CIPQA_IN_USER_NAME || '',
                        CIPQA_IN_DATE: this.formData.detailInfo.CIPQA_IN_DATE || null,
                        CIPQA_EXAMINE_MAN: this.formData.detailInfo.CIPQA_EXAMINE_MAN || '',
                        CIPQA_EXAMINE_USER_NAME: this.formData.detailInfo.CIPQA_EXAMINE_USER_NAME || '',
                        CIPQA_EXAMINE_DATE: this.formData.detailInfo.CIPQA_EXAMINE_DATE || null,
                        CQA_PROD_STATUS: this.formData.detailInfo.CQA_PROD_STATUS || '',
                        CQA_IN_MAN: this.formData.detailInfo.CQA_IN_MAN || '',
                        CQA_IN_USER_NAME: this.formData.detailInfo.CQA_IN_USER_NAME || '',
                        CQA_IN_DATE: this.formData.detailInfo.CQA_IN_DATE || null,
                        CQA_EXAMINE_MAN: this.formData.detailInfo.CQA_EXAMINE_MAN || '',
                        CQA_EXAMINE_USER_NAME: this.formData.detailInfo.CQA_EXAMINE_USER_NAME || '',
                        CQA_EXAMINE_DATE: this.formData.detailInfo.CQA_EXAMINE_DATE || null,
                        CRESTORE_NOTICE: this.formData.detailInfo.CRESTORE_NOTICE || '',
                        CRESTORE_IN_MAN: this.formData.detailInfo.CRESTORE_IN_MAN || '',
                        CRESTORE_IN_USER_NAME: this.formData.detailInfo.CRESTORE_IN_USER_NAME || '',
                        CRESTORE_IN_DATE: this.formData.detailInfo.CRESTORE_IN_DATE || null,
                        CRESTORE_EXAMINE_MAN: this.formData.detailInfo.CRESTORE_EXAMINE_MAN || '',
                        CRESTORE_EXAMINE_USER_NAME: this.formData.detailInfo.CRESTORE_EXAMINE_USER_NAME || '',
                        CRESTORE_EXAMINE_DATE: this.formData.detailInfo.CRESTORE_EXAMINE_DATE || null,
                        CRESULT: this.formData.detailInfo.CRESULT || '',
                        CRESULT_DESC: this.formData.detailInfo.CRESULT_DESC || ''
                    });

                    if (res.code === 200 && res.data.Success) {
                        this.$message.success('提交成功');
                        this.$emit('refresh');
                        this.$emit('close');
                    } else {
                        this.$message.error(res.data.Content || res.msg || '操作失败');
                        this.submitLoading = false;
                        return;
                    }
                }
                // 效果确认环节
                else if (this.isEffectConfirmEditable) {
                    // 校验必填参数
                    if (!this.submitForm.CIPQA_CONFIRM) {
                        this.$message.error('请输入改善效果确认');
                        this.submitLoading = false;
                        return;
                    }

                    // 上传效果确认和改善后生产状况的文件
                    try {
                        const effectUploadPromises = this.effectFileList.map(async (item) => {
                            if (!item.CID) {
                                const param = new FormData();
                                param.append('formFile', item.raw);
                                const res = await UploadAttaches(param);
                                if (res.code === 200 && res.data.Success) {
                                    return {
                                        CPATH: res.data.Datas.CFILE_PATH,
                                        CKIND: "02",
                                        name: item.name
                                    };
                                } else {
                                    throw new Error(res.data.Content || '上传失败');
                                }
                            }
                            return null;
                        });

                        const prodStatusUploadPromises = this.prodStatusFileList.map(async (item) => {
                            if (!item.CID) {
                                const param = new FormData();
                                param.append('formFile', item.raw);
                                const res = await UploadAttaches(param);
                                if (res.code === 200 && res.data.Success) {
                                    return {
                                        CPATH: res.data.Datas.CFILE_PATH,
                                        CKIND: "03",
                                        name: item.name
                                    };
                                } else {
                                    throw new Error(res.data.Content || '上传失败');
                                }
                            }
                            return null;
                        });

                        const [effectUploadResults, prodStatusUploadResults] = await Promise.all([
                            Promise.all(effectUploadPromises),
                            Promise.all(prodStatusUploadPromises)
                        ]);

                        const attachList = [
                            ...this.effectConfirmAttachList.map(item => ({
                                ...item,
                                CKIND: "02"
                            })),
                            ...this.prodStatusAttachList.map(item => ({
                                ...item,
                                CKIND: "03"
                            })),
                            ...effectUploadResults.filter(item => item !== null),
                            ...prodStatusUploadResults.filter(item => item !== null)
                        ];
                        // 调用效果确认保存接口
                        const res = await SaveEffectConfirm({
                            ...this.formData.detailInfo,
                            CAPPLY_DATE: '0001-01-01 00:00:00',
                            // 效果确认相关字段
                            CIPQA_CONFIRM: this.submitForm.CIPQA_CONFIRM,
                            CIPQA_IN_MAN: this.currentUser.CDISPLAY_NAME,
                            CIPQA_IN_USER_NAME: this.currentUser.CUSER_NAME,
                            CIPQA_IN_DATE: this.currentTime,
                            // 改善后生产状况相关字段
                            CQA_PROD_STATUS: this.submitForm.CQA_PROD_STATUS,
                            CQA_IN_MAN: this.currentUser.CDISPLAY_NAME,
                            CQA_IN_USER_NAME: this.currentUser.CUSER_NAME,
                            CQA_IN_DATE: this.currentTime,
                            //恢复正常生产调整相关字段
                            CRESTORE_NOTICE: this.submitForm.CRESTORE_NOTICE,
                            CRESTORE_IN_MAN: this.currentUser.CDISPLAY_NAME,
                            CRESTORE_IN_USER_NAME: this.currentUser.CUSER_NAME,
                            CRESTORE_IN_DATE: this.currentTime,
                            // 其他必要参数
                            Mode: 2,
                            RealName: this.currentUser.CDISPLAY_NAME,
                            CUSER_CREATED: this.currentUser.CUSER_NAME,
                            AttachList: attachList,
                            ExamineNode: this.formData.basicInfo.ExamineNode || null
                        });

                        if (res.code === 200 && res.data.Success) {
                            this.$message.success('提交成功');
                            this.$emit('refresh');
                            this.$emit('close');
                        } else {
                            this.$message.error(res.data.Content || res.msg || '操作失败');
                            this.submitLoading = false;
                            return;
                        }
                    } catch (error) {
                        console.error('文件上传失败:', error);
                        this.$message.error(error.message || '文件上传失败');
                        this.submitLoading = false;
                        return;
                    }
                }
                // 恢复正常生产通知环节
                else if (this.isRestoreEditable) {
                    // 校验必填参数
                    if (!this.submitForm.CRESTORE_NOTICE) {
                        this.$message.error('请输入恢复正常生产通知');
                        this.submitLoading = false;
                        return;
                    }

                    // 调用保存接口
                    const res = await RecoverProduceNotice({
                        ...this.formData.detailInfo,
                        AttachList: [],
                        // 恢复正常生产通知相关字段
                        CRESTORE_NOTICE: this.submitForm.CRESTORE_NOTICE,
                        CRESTORE_IN_MAN: this.currentUser.CDISPLAY_NAME,
                        CRESTORE_IN_USER_NAME: this.currentUser.CUSER_NAME,
                        CRESTORE_IN_DATE: this.currentTime,
                        // 其他必要参数
                        Mode: 2,
                        RealName: this.currentUser.CDISPLAY_NAME,
                        CUSER_CREATED: this.currentUser.CUSER_NAME,
                        ExamineNode: this.formData.basicInfo.ExamineNode || null
                    });

                    if (res.code === 200 && res.data.Success) {
                        this.$message.success('提交成功');
                        this.$emit('refresh');
                        this.$emit('close');
                    } else {
                        this.$message.error(res.data.Content || res.msg || '操作失败');
                        this.submitLoading = false;
                        return;
                    }
                }

            } catch (error) {
                console.error('提交失败:', error);
                this.$message.error(error.message || '提交失败');
                this.submitLoading = false;
            }
        },
        getCategoryName(category) {
            const categoryMap = {
                '01': '参数异常',
                '02': '品质异常',
                '03': '设备异常',
                '04': '客户原因'
            };
            return categoryMap[category] || '';
        },
        getSignNodeInfo(kind) {
            if (!this.localFormData.SignNodeList) return null;
            return this.localFormData.SignNodeList.find(item => item.CKIND === kind);
        },
        handleEffectFileChange(file, fileList) {
            this.effectFileList = fileList;
        },
        handleEffectFileRemove(file) {
            const index = this.effectFileList.indexOf(file);
            if (index !== -1) {
                this.effectFileList.splice(index, 1);
            }
            return true;
        },
        handleEffectAttachRemove(file) {
            const index = this.effectConfirmAttachList.findIndex(item => item.name === file.name);
            if (index !== -1) {
                this.effectConfirmAttachList.splice(index, 1);
            }
        },
        handleProdStatusFileChange(file, fileList) {
            this.prodStatusFileList = fileList;
        },
        handleProdStatusFileRemove(file) {
            const index = this.prodStatusFileList.indexOf(file);
            if (index !== -1) {
                this.prodStatusFileList.splice(index, 1);
            }
            return true;
        },
        handleProdStatusAttachRemove(file) {
            const index = this.prodStatusAttachList.findIndex(item => item.name === file.name);
            if (index !== -1) {
                this.prodStatusAttachList.splice(index, 1);
            }
        }
    }
};
</script>

<style lang="scss" scoped>
.detailPage {
    height: calc(100vh - 275px);
    overflow: hidden;

    :deep(.el-descriptions) {
        .el-descriptions__body {
            .el-descriptions__table {
                .el-descriptions-item__cell {
                    padding: 4px 8px;
                }
            }
        }
    }

    :deep(.el-form-item) {
        margin-bottom: 5px;
    }

    .form-item {
        margin: 2px 0;
        text-align: left;
        display: flex;
        align-items: center;

        .label {
            text-align: right;
            margin-right: 8px;
            color: #606266;
            font-size: 14px;
        }

        .content {
            flex: 1;
            min-height: 20px;
            line-height: 20px;
            font-size: 14px;
        }
    }

    .el-row {
        margin: 0 !important;

        .el-col {
            padding: 1px 8px;
        }
    }

    .attach-item {
        cursor: pointer;
        color: #409EFF;
        margin-right: 8px;

        &:hover {
            text-decoration: underline;
        }
    }

    :deep(.el-descriptions-item__label) {
        font-weight: bold !important;
        font-size: 16px !important;
        text-align: center !important;
    }

    .upload-container {
        margin-top: 10px;

        .attach-list {
            margin-bottom: 10px;

            .attach-tag {
                margin-right: 8px;
                margin-bottom: 8px;

                span {
                    cursor: pointer;

                    &:hover {
                        color: #409EFF;
                    }
                }
            }
        }
    }
}
</style>
