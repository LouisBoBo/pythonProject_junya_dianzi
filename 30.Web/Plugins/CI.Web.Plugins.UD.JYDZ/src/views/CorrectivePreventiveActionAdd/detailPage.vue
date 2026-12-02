<template>
    <div class="detailPage">
        <div style="text-align: center;font-size: 18px;font-weight: bold;color: #000;margin-bottom: 10px;">
            基本信息
        </div>
        <div>
            <el-row style="margin-bottom: 8px;">
                <el-col :span="12">
                    <div style="line-height: 24px;">表单编号：{{ localFormData.CNO }}</div>
                </el-col>
                <el-col :span="12">
                    <div style="line-height: 24px;">日期：{{ localFormData.CAPPLY_DATE }}</div>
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
                            <el-row :gutter="5">
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">发出部门：</div>
                                        <div class="content">{{ localFormData.CINIT_DEPT }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">接受部门：</div>
                                        <div class="content">{{ localFormData.CRECE_DEPT }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">接受人：</div>
                                        <div class="content">{{ localFormData.CRECE_MAN }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">发出原因：</div>
                                        <div class="content">{{ localFormData.CREASON }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">风险数量：</div>
                                        <div class="content">{{ localFormData.CRISK_QTY }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">检查数：</div>
                                        <div class="content">{{ localFormData.CSAMPLE_QTY }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">不良数：</div>
                                        <div class="content">{{ localFormData.CDEFECT_QTY }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">不良率：</div>
                                        <div class="content">{{ localFormData.CDEFECT_RATE }}%</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">D/C：</div>
                                        <div class="content">{{ localFormData.CDC }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">缺陷级别：</div>
                                        <div class="content">{{ localFormData.CDEFECT_CLASS }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">发生日期：</div>
                                        <div class="content">{{
                                            moment(localFormData.COCCURRED_DATE).format('YYYY-MM-DD') }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">发生次数：</div>
                                        <div class="content">{{ localFormData.COCCURRED_CLASS }}</div>
                                    </div>
                                </el-col>
                                <el-col :span="6">
                                    <div class="form-item">
                                        <div class="label">回复时效：</div>
                                        <div class="content">{{ localFormData.CREPLY_TIME }}小时</div>
                                    </div>
                                </el-col>
                            </el-row>

                            <el-row :gutter="20">
                                <el-col :span="24">
                                    <div class="form-item">
                                        <div class="label">发生地点：</div>
                                        <div class="content">{{ localFormData.COCCURRED_PLACE }}</div>
                                    </div>
                                </el-col>
                            </el-row>

                            <el-row :gutter="20">
                                <el-col :span="24">
                                    <div class="form-item">
                                        <div class="label">不良现象描述：</div>
                                        <div class="content">{{ localFormData.CDEFECT_DESC }}</div>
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
                                                @close="handleAttachRemove(defectDescAttachList, item)"
                                                :closable="isEditable" effect="plain" class="attach-tag">
                                                <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                            </el-tag>
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>

                            <!-- 申请及审核人 -->
                            <el-row :gutter="20">
                                <el-col :span="8">
                                    <div class="form-item">
                                        <div class="content">
                                            申请人：{{ localFormData.CAPPLY_NAME }} {{ localFormData.CAPPLY_DATE }}
                                        </div>
                                    </div>
                                </el-col>
                                <el-col :span="8">
                                    <div class="form-item">
                                        <div class="label">主管审核：</div>
                                        <div class="content">
                                            {{ getNodeInfo('部门主管确认') }}
                                        </div>
                                    </div>
                                </el-col>
                                <el-col :span="8">
                                    <div class="form-item">
                                        <div class="label">经理审核：</div>
                                        <div class="content">
                                            {{ getNodeInfo('部门经理审批') }}
                                        </div>
                                    </div>
                                </el-col>
                            </el-row>
                        </el-descriptions-item>

                        <!-- 负责部门 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    负责部门</div>
                            </template>
                            <el-row :gutter="20">
                                <el-col :span="12" style="display: flex; align-items: center;">
                                    <span style="margin-right: 10px;">主导：</span>
                                    <el-input v-if="isEditable" v-model="submitForm.CLEADERS" placeholder="请输入负责部门主导"
                                        style="flex: 1;">
                                    </el-input>
                                    <span v-else>{{ localFormData.CLEADERS }}</span>
                                </el-col>
                                <el-col :span="12" style="display: flex; align-items: center;">
                                    <span style="margin-right: 10px;">成员：</span>
                                    <el-input v-if="isEditable" v-model="submitForm.CMEMBERS" placeholder="请输入负责部门成员"
                                        style="flex: 1;">
                                    </el-input>
                                    <span v-else>{{ localFormData.CMEMBERS }}</span>
                                </el-col>
                            </el-row>
                        </el-descriptions-item>

                        <!-- 即时对策 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    即时对策</div>
                            </template>
                            <el-input v-if="isEditable" v-model="submitForm.CCONTAINMENTS" type="textarea" :rows="3"
                                placeholder="请输入即时对策" />
                            <span v-else>{{ localFormData.CCONTAINMENTS }}</span>
                            <div class="upload-container">
                                <div class="attach-list" v-if="tempActionAttachList.length">
                                    <el-tag v-for="item in tempActionAttachList" :key="item.name"
                                        @close="handleAttachRemove(tempActionAttachList, item)" :closable="isEditable"
                                        effect="plain" class="attach-tag">
                                        <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload v-if="isEditable" action="#" list-type="picture-card" :auto-upload="false"
                                    :file-list="tempActionFileList" :on-change="handleFileChange(tempActionFileList)"
                                    :before-remove="handleFileRemove(tempActionFileList)">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                            <div class="sign-info" style="margin-top: 5px;">
                                责任人：{{ localFormData.CLONG_COUNTERMEASURE_MAN }} {{
                                    localFormData.CLONG_COUNTERMEASURE_DATE }}
                            </div>
                        </el-descriptions-item>

                        <!-- 不良发生的原因 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    不良发生的原因</div>
                            </template>
                            <el-input v-if="isEditable" v-model="submitForm.CROOT_REASON" type="textarea" :rows="3"
                                placeholder="请输入不良发生的原因" />
                            <span v-else>{{ localFormData.CROOT_REASON }}</span>
                            <div class="upload-container">
                                <div class="attach-list" v-if="reasonAttachList.length">
                                    <el-tag v-for="item in reasonAttachList" :key="item.name"
                                        @close="handleAttachRemove(reasonAttachList, item)" :closable="isEditable"
                                        effect="plain" class="attach-tag">
                                        <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload v-if="isEditable" action="#" list-type="picture-card" :auto-upload="false"
                                    :file-list="reasonFileList" :on-change="handleFileChange(reasonFileList)"
                                    :before-remove="handleFileRemove(reasonFileList)">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                            <div class="sign-info" style="margin-top: 5px;">
                                责任人：{{ localFormData.CROOT_REASON_MAN }} {{ localFormData.CROOT_REASAON_DATE }}
                            </div>
                        </el-descriptions-item>

                        <!-- 不良品流出原因 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    不良品流出原因(针对产品类不良)</div>
                            </template>
                            <el-input v-if="isEditable" v-model="submitForm.CCAUSE_FOR_ESCAPE" type="textarea" :rows="3"
                                placeholder="请输入不良品流出原因" />
                            <span v-else>{{ localFormData.CCAUSE_FOR_ESCAPE }}</span>
                            <div class="upload-container">
                                <div class="attach-list" v-if="flowAttachList.length">
                                    <el-tag v-for="item in flowAttachList" :key="item.name"
                                        @close="handleAttachRemove(flowAttachList, item)" :closable="isEditable"
                                        effect="plain" class="attach-tag">
                                        <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload v-if="isEditable" action="#" list-type="picture-card" :auto-upload="false"
                                    :file-list="flowFileList" :on-change="handleFileChange(flowFileList)"
                                    :before-remove="handleFileRemove(flowFileList)">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                            <div class="sign-info" style="margin-top: 5px;">
                                责任人：{{ localFormData.CCAUSE_FOR_ESCAPE_MAN }} {{ localFormData.CCAUSE_FOR_ESCAPE_DATE }}
                            </div>
                        </el-descriptions-item>

                        <!-- 长期对策 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">长期对策
                                </div>
                            </template>
                            <el-input v-if="isEditable" v-model="submitForm.CLONG_COUNTERMEASURE" type="textarea"
                                :rows="3" placeholder="请输入长期对策" />
                            <span v-else>{{ localFormData.CLONG_COUNTERMEASURE }}</span>
                            <div class="upload-container">
                                <div class="attach-list" v-if="longTermAttachList.length">
                                    <el-tag v-for="item in longTermAttachList" :key="item.name"
                                        @close="handleAttachRemove(longTermAttachList, item)" :closable="isEditable"
                                        effect="plain" class="attach-tag">
                                        <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload v-if="isEditable" action="#" list-type="picture-card" :auto-upload="false"
                                    :file-list="longTermFileList" :on-change="handleFileChange(longTermFileList)"
                                    :before-remove="handleFileRemove(longTermFileList)">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                            <div class="sign-info" style="margin-top: 5px;">
                                责任人：{{ localFormData.CLONG_COUNTERMEASURE_MAN }} {{
                                    localFormData.CLONG_COUNTERMEASURE_DATE }}
                            </div>
                        </el-descriptions-item>

                        <!-- 纠正/预防措施及所需修改之相关文件 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    纠正/预防措施及所需修改之相关文件(简述修订内容，如太多请另附页)</div>
                            </template>
                            <el-input v-if="isEditable" v-model="submitForm.CPREVENTIVE_ACTION" type="textarea"
                                :rows="3" placeholder="请输入纠正/预防措施及所需修改之相关文件" />
                            <span v-else>{{ localFormData.CPREVENTIVE_ACTION }}</span>
                            <div class="upload-container">
                                <div class="attach-list" v-if="correctiveAttachList.length">
                                    <el-tag v-for="item in correctiveAttachList" :key="item.name"
                                        @close="handleAttachRemove(correctiveAttachList, item)" :closable="isEditable"
                                        effect="plain" class="attach-tag">
                                        <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload v-if="isEditable" action="#" list-type="picture-card" :auto-upload="false"
                                    :file-list="correctiveFileList" :on-change="handleFileChange(correctiveFileList)"
                                    :before-remove="handleFileRemove(correctiveFileList)">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                            <div class="sign-info" style="margin-top: 5px;">
                                <el-row>
                                    <el-col :span="12">责任人：{{ localFormData.CPREVENTIVE_ACTION_MAN }} {{
                                        localFormData.CPREVENTIVE_ACTION_DATE
                                        }}</el-col>
                                    <el-col :span="12">部门经理审核：{{ getNodeInfo('接受部门经理审批') }}</el-col>
                                </el-row>
                            </div>
                        </el-descriptions-item>

                        <!-- 纠正/预防措施效果确认 -->
                        <el-descriptions-item>
                            <template slot="label">
                                <div style="font-weight: bold; text-align: center; width: 100%; font-size: 16px;">
                                    纠正/预防措施效果确认</div>
                            </template>
                            <el-input v-if="isEffectConfirmEditable" v-model="submitForm.CEFFECT_CONFIRM"
                                type="textarea" :rows="3" placeholder="请输入效果确认内容" />
                            <span v-else>{{ localFormData.CEFFECT_CONFIRM }}</span>

                            <div class="fmea-control-section" style="margin-top: 10px;">
                                <el-row :gutter="20">
                                    <el-col :span="12">
                                        <div class="form-item">
                                            <span>是否需要更新FMEA：</span>
                                            <el-radio-group v-model="submitForm.CIS_UPDATE_FMEA"
                                                :disabled="!isEffectConfirmEditable">
                                                <el-radio label="Y">是</el-radio>
                                                <el-radio label="N">否</el-radio>
                                            </el-radio-group>
                                        </div>
                                    </el-col>
                                    <el-col :span="12">
                                        <div class="form-item">
                                            <span>是否需要变更控制计划：</span>
                                            <el-radio-group v-model="submitForm.CIS_UPDATE_CONTROL"
                                                :disabled="!isEffectConfirmEditable">
                                                <el-radio label="Y">是</el-radio>
                                                <el-radio label="N">否</el-radio>
                                            </el-radio-group>
                                        </div>
                                    </el-col>
                                </el-row>
                            </div>

                            <div class="upload-container">
                                <div class="attach-list" v-if="effectConfirmAttachList.length">
                                    <el-tag v-for="item in effectConfirmAttachList" :key="item.name"
                                        @close="handleAttachRemove(effectConfirmAttachList, item)"
                                        :closable="isEffectConfirmEditable" effect="plain" class="attach-tag">
                                        <span @click="handleAttachClick(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload v-if="isEffectConfirmEditable" action="#" list-type="picture-card"
                                    :auto-upload="false" :file-list="effectConfirmFileList"
                                    :on-change="handleFileChange(effectConfirmFileList)"
                                    :before-remove="handleFileRemove(effectConfirmFileList)">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>

                            <div class="sign-info" style="margin-top: 5px;">
                                责任人：{{ localFormData.CCONFIRM_MAN }} {{ localFormData.CCONFIRM_DATE }}
                            </div>

                            <!-- 审核列表 -->
                            <div class="approval-list" style="margin-top: 15px;">
                                <el-row :gutter="20">
                                    <el-col :span="12">
                                        <div class="form-item">
                                            <div class="label">主管审核：</div>
                                            <div class="content">{{ getNodeInfo('主管确认效果') }}</div>
                                            <!-- {{ localFormData.CDIRECTOR_MAN }} {{ localFormData.CDIRECTOR_DATE }} -->
                                        </div>
                                    </el-col>
                                    <el-col :span="12">
                                        <div class="form-item">
                                            <div class="label">经理审核：</div>
                                            <div class="content">{{ getNodeInfo('经理确认效果') }}</div>
                                            <!-- {{ localFormData.CMANAGR_MAN }} {{ localFormData.CMANAGER_DATE }} -->
                                        </div>
                                    </el-col>
                                </el-row>
                            </div>
                        </el-descriptions-item>

                        <!-- 审批意见表单 -->
                        <div v-if="showApprovalForm" style="margin-top: 20px;">
                            <div style="text-align: center;color: #000;font-weight: bold;font-size: 18px;">审批意见</div>
                            <div style="margin: 10px 0">当前节点：{{ localFormData.CCURR_NODE }}</div>
                            <vxe-form :data="formData1" title-align="right" title-colon :span="24">
                                <vxe-form-item title="原因" field="DealContent" :item-render="{}">
                                    <template #default="{ data }">
                                        <vxe-textarea style="width: 100%;" :autosize="{ minRows: 3, maxRows: 5 }"
                                            placeholder="请输入原因" v-model="data.DealContent">
                                        </vxe-textarea>
                                    </template>
                                </vxe-form-item>
                                <vxe-form-item v-if="localFormData.CCURR_NODE === '计划经理会签'" title="计划完成时间"
                                    field="dateTime" :item-render="{}">
                                    <template #default>
                                        <el-date-picker v-model="formData1.dateTime" type="datetime" size="mini"
                                            style="width: 100%" value-format="yyyy-MM-dd HH:mm:ss"
                                            placeholder="请选择计划完成时间">
                                        </el-date-picker>
                                    </template>
                                </vxe-form-item>
                                <vxe-form-item title="意见" field="DealResult" :item-render="{}">
                                    <template #default="{ data }">
                                        <el-radio label="1" v-model="data.DealResult">同意</el-radio>
                                        <el-radio label="2" v-model="data.DealResult">退回</el-radio>
                                        <el-select style="width:120px" size="mini" v-if="data.DealResult === '2'"
                                            v-model="data.ToNodeName" placeholder="退回节点" filterable
                                            :filter-method="filterNode">
                                            <el-option v-for="item in filteredNodeList" :key="item.CNAME"
                                                :label="item.CNAME" :value="item.CNAME">
                                            </el-option>
                                        </el-select>
                                    </template>
                                </vxe-form-item>
                            </vxe-form>
                        </div>
                    </el-descriptions>
                </el-col>
            </div>
        </el-row>
        <div style="text-align: right;margin-top: 10px;">
            <vxe-button type="primary" @click="$emit('cancel')">关闭</vxe-button>
            <vxe-button v-if="isEditable" status="primary" :loading="submitLoading" :disabled="submitLoading"
                @click="onSubmit">
                {{ submitLoading ? '提交中...' : '提交' }}
            </vxe-button>
        </div>
    </div>
</template>

<script>
import { SaveEffectConfirm, UploadAttaches, SaveRecemanDeal } from './Api';
import moment from 'moment';
import { getLocalStorageStore } from '@/util/setStore';

export default {
    name: "detailPage",
    props: {
        // 统一传入的数据结构
        formData: {
            type: Object,
            default: () => ({
                basicInfo: {}, // 基本信息
                detailInfo: {}, // 详细信息
                attachments: [], // 附件列表
                flowInfo: {}, // 流转信息
            })
        },
        // 权限列表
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
                CCAUSE_FOR_ESCAPE: '',
                CLONG_COUNTERMEASURE: '',
                CPREVENTIVE_ACTION: '',
                CIS_UPDATE_FMEA: 'N',
                CIS_UPDATE_CONTROL: 'N',
                CEFFECT_CONFIRM: ''
            },
            attachmentList: this.formData.attachments || [],
            flowData: this.formData.basicInfo || {},
            // 附件列表
            defectDescAttachList: [], // 不良现象描述附件 - 01
            tempActionAttachList: [], // 临时对策附件 - 02
            tempActionFileList: [], // 临时对策文件 
            reasonAttachList: [], // 不良原因附件 - 03
            reasonFileList: [], // 不良原因文件
            flowAttachList: [], // 不良品流出原因附件 - 04
            flowFileList: [], // 不良品流出原因文件
            longTermAttachList: [], // 长期对策附件 - 05
            longTermFileList: [], // 长期对策文件
            correctiveAttachList: [], // 纠正/预防措施附件 - 06
            correctiveFileList: [], // 纠正/预防措施文件
            effectConfirmAttachList: [], // 效果确认附件 - 07
            effectConfirmFileList: [], // 效果确认文件
            // 审批表单数据
            formData1: {
                DealContent: '',
                DealResult: '1',
                ToNodeName: '',
                NextDealEmp: ''
            },
            NodeList: [],
            filteredNodeList: [],
        };
    },
    computed: {
        isEditable() {
            return this.$route.name === 'CorrectivePreventiveActionAppend' && this.formData.basicInfo.CCURR_NODE === '接受部门处理';
        },
        isEffectConfirmEditable() {
            return this.$route.name === 'CorrectivePreventiveActionAppend' && this.formData.basicInfo.CCURR_NODE === '效果确认';
        },
        showApprovalForm() {
            return this.formData?.ExamineNode?.CKIND === 2;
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
                CCAUSE_FOR_ESCAPE_MAN: this.flowData.CCAUSE_FOR_ESCAPE_MAN || '',
                CCAUSE_FOR_ESCAPE_DATE: this.flowData.CCAUSE_FOR_ESCAPE_DATE || '',
                CLONG_COUNTERMEASURE_MAN: this.flowData.CLONG_COUNTERMEASURE_MAN || '',
                CLONG_COUNTERMEASURE_DATE: this.flowData.CLONG_COUNTERMEASURE_DATE || '',
                CPREVENTIVE_ACTION_MAN: this.flowData.CPREVENTIVE_ACTION_MAN || '',
                CPREVENTIVE_ACTION_DATE: this.flowData.CPREVENTIVE_ACTION_DATE || ''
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
        }
    },
    created() {
        this.init();
    },
    methods: {
        init() {
            if (this.formData) {
                this.initFormData();
                this.NodeList = this.formData.flowInfo?.NodeList || [];
                this.filteredNodeList = this.NodeList;
            }
        },
        // 初始化附件列表
        initAttachList(attachList) {
            if (!attachList) return;

            const processedAttachList = attachList.map(item => ({
                ...item,
                name: item.CPATH.split('/').pop()
            }));

            this.defectDescAttachList = processedAttachList.filter(item => item.CKIND === "01");
            this.tempActionAttachList = processedAttachList.filter(item => item.CKIND === "02");
            this.reasonAttachList = processedAttachList.filter(item => item.CKIND === "03");
            this.flowAttachList = processedAttachList.filter(item => item.CKIND === "04");
            this.longTermAttachList = processedAttachList.filter(item => item.CKIND === "05");
            this.correctiveAttachList = processedAttachList.filter(item => item.CKIND === "06");
            this.effectConfirmAttachList = processedAttachList.filter(item => item.CKIND === "07");
        },
        // 初始化表单数据
        initFormData() {
            const userInfo = JSON.parse(localStorage.getItem('userInfo') || '{}');
            const currentTime = moment().format('YYYY-MM-DD HH:mm:ss');

            // 如果是接受部门处理环节，使用当前登录人和时间
            if (this.formData.basicInfo.CCURR_NODE === '接受部门处理') {
                this.flowData = {
                    ...this.flowData,
                    CROOT_REASON_MAN: userInfo.CDISPLAY_NAME,
                    CROOT_REASON_USER_NAME: userInfo.CUSER_NAME,
                    CROOT_REASAON_DATE: currentTime,
                    CCAUSE_FOR_ESCAPE_MAN: userInfo.CDISPLAY_NAME,
                    CCAUSE_FOR_ESCAPE_USER_NAME: userInfo.CUSER_NAME,
                    CCAUSE_FOR_ESCAPE_DATE: currentTime,
                    CLONG_COUNTERMEASURE_MAN: userInfo.CDISPLAY_NAME,
                    CLONG_COUNTERMEASURE_USER_NAME: userInfo.CUSER_NAME,
                    CLONG_COUNTERMEASURE_DATE: currentTime,
                    CPREVENTIVE_ACTION_MAN: userInfo.CDISPLAY_NAME,
                    CPREVENTIVE_ACTION_USER_NAME: userInfo.CUSER_NAME,
                    CPREVENTIVE_ACTION_DATE: currentTime
                };
            }

            // 初始化表单数据，优先使用 basicInfo 中的数据
            this.submitForm = {
                ...this.submitForm,
                CROOT_REASON: this.formData.basicInfo?.CROOT_REASON || '',
                CCAUSE_FOR_ESCAPE: this.formData.basicInfo?.CCAUSE_FOR_ESCAPE || '',
                CLONG_COUNTERMEASURE: this.formData.basicInfo?.CLONG_COUNTERMEASURE || '',
                CPREVENTIVE_ACTION: this.formData.basicInfo?.CPREVENTIVE_ACTION || '',
                CIS_UPDATE_FMEA: this.formData.basicInfo?.CIS_UPDATE_FMEA || 'N',
                CIS_UPDATE_CONTROL: this.formData.basicInfo?.CIS_UPDATE_CONTROL || 'N',
                CEFFECT_CONFIRM: this.formData.basicInfo?.CEFFECT_CONFIRM || ''
            };

            // 如果是效果确认环节，初始化效果确认相关数据
            if (this.formData.basicInfo.CCURR_NODE === '效果确认') {
                // 保持原有数据
                this.submitForm = {
                    ...this.submitForm,
                    CROOT_REASON: this.formData.basicInfo?.CROOT_REASON || '',
                    CCAUSE_FOR_ESCAPE: this.formData.basicInfo?.CCAUSE_FOR_ESCAPE || '',
                    CLONG_COUNTERMEASURE: this.formData.basicInfo?.CLONG_COUNTERMEASURE || '',
                    CPREVENTIVE_ACTION: this.formData.basicInfo?.CPREVENTIVE_ACTION || '',
                    CEFFECT_CONFIRM: this.formData.basicInfo?.CEFFECT_CONFIRM || ''
                };

                // 设置效果确认相关信息
                this.formData = {
                    ...this.formData,
                    CEFFECT_CONFIRM: this.formData.basicInfo?.CEFFECT_CONFIRM || '',
                    CCONFIRM_MAN: userInfo.CDISPLAY_NAME,
                    CCONFIRM_USER_NAME: userInfo.CUSER_NAME,
                    CCONFIRM_DATE: currentTime,
                    // 设置审核相关信息
                    CDIRECTOR_MAN: this.formData.basicInfo?.CDIRECTOR_MAN || '',
                    CDIRECTOR_USER_NAME: this.formData.basicInfo?.CDIRECTOR_USER_NAME || '',
                    CDIRECTOR_DATE: this.formData.basicInfo?.CDIRECTOR_DATE || null,
                    CMANAGR_MAN: this.formData.basicInfo?.CMANAGR_MAN || '',
                    CMANGER_USER_NAME: this.formData.basicInfo?.CMANGER_USER_NAME || '',
                    CMANAGER_DATE: this.formData.basicInfo?.CMANAGER_DATE || null,
                    CCTO_MAN: this.formData.basicInfo?.CCTO_MAN || '',
                    CTO_USER_NAME: this.formData.basicInfo?.CTO_USER_NAME || '',
                    CTO_DATE: this.formData.basicInfo?.CTO_DATE || null
                };

                // 设置签名信息
                this.flowData = {
                    ...this.flowData,
                    CROOT_REASON_MAN: this.formData.basicInfo?.CROOT_REASON_MAN || '',
                    CROOT_REASAON_DATE: this.formData.basicInfo?.CROOT_REASAON_DATE || '',
                    CCAUSE_FOR_ESCAPE_MAN: this.formData.basicInfo?.CCAUSE_FOR_ESCAPE_MAN || '',
                    CCAUSE_FOR_ESCAPE_DATE: this.formData.basicInfo?.CCAUSE_FOR_ESCAPE_DATE || '',
                    CLONG_COUNTERMEASURE_MAN: this.formData.basicInfo?.CLONG_COUNTERMEASURE_MAN || '',
                    CLONG_COUNTERMEASURE_DATE: this.formData.basicInfo?.CLONG_COUNTERMEASURE_DATE || '',
                    CPREVENTIVE_ACTION_MAN: this.formData.basicInfo?.CPREVENTIVE_ACTION_MAN || '',
                    CPREVENTIVE_ACTION_DATE: this.formData.basicInfo?.CPREVENTIVE_ACTION_DATE || ''
                };
            }
        },
        // 通用的附件处理方法
        handleAttachClick(file) {
            if (file.CPATH) {
                window.open(window.location.origin + "/" + file.CPATH);
            }
        },
        handleFileChange(fileList) {
            return (file) => {
                fileList.push(file);
            };
        },
        handleFileRemove(fileList) {
            return (file) => {
                const index = fileList.findIndex(item => item.uid === file.uid);
                if (index !== -1) {
                    fileList.splice(index, 1);
                }
                return true;
            };
        },
        handleAttachRemove(attachList, row) {
            const index = attachList.findIndex(item => item.name === row.name);
            if (index !== -1) {
                attachList.splice(index, 1);
            }
        },
        // 处理文件上传
        async handleUploadFiles() {
            try {
                const uploadPromises = [
                    // 处理即时对策附件 - 02
                    ...this.tempActionFileList.filter(file => !file.CPATH).map(async (file) => {
                        const formData = new FormData();
                        formData.append('formFile', file.raw);
                        const res = await UploadAttaches(formData);
                        if (res.code === 200 && res.data.Success) {
                            this.tempActionAttachList.push({
                                CPATH: res.data.Datas.CFILE_PATH,
                                CKIND: "02",
                                name: file.name
                            });
                        } else {
                            throw new Error(`文件 ${file.name} 上传失败: ${res.data.Content || '未知错误'}`);
                        }
                    }),
                    // 处理不良原因附件 - 03
                    ...this.reasonFileList.filter(file => !file.CPATH).map(async (file) => {
                        const formData = new FormData();
                        formData.append('formFile', file.raw);
                        const res = await UploadAttaches(formData);
                        if (res.code === 200 && res.data.Success) {
                            this.reasonAttachList.push({
                                CPATH: res.data.Datas.CFILE_PATH,
                                CKIND: "03",
                                name: file.name
                            });
                        } else {
                            throw new Error(`文件 ${file.name} 上传失败: ${res.data.Content || '未知错误'}`);
                        }
                    }),

                    // 处理不良品流出原因附件 - 04
                    ...this.flowFileList.filter(file => !file.CPATH).map(async (file) => {
                        const formData = new FormData();
                        formData.append('formFile', file.raw);
                        const res = await UploadAttaches(formData);
                        if (res.code === 200 && res.data.Success) {
                            this.flowAttachList.push({
                                CPATH: res.data.Datas.CFILE_PATH,
                                CKIND: "04",
                                name: file.name
                            });
                        } else {
                            throw new Error(`文件 ${file.name} 上传失败: ${res.data.Content || '未知错误'}`);
                        }
                    }),

                    // 处理长期对策附件 - 05
                    ...this.longTermFileList.filter(file => !file.CPATH).map(async (file) => {
                        const formData = new FormData();
                        formData.append('formFile', file.raw);
                        const res = await UploadAttaches(formData);
                        if (res.code === 200 && res.data.Success) {
                            this.longTermAttachList.push({
                                CPATH: res.data.Datas.CFILE_PATH,
                                CKIND: "05",
                                name: file.name
                            });
                        } else {
                            throw new Error(`文件 ${file.name} 上传失败: ${res.data.Content || '未知错误'}`);
                        }
                    }),

                    // 处理纠正/预防措施附件 - 06
                    ...this.correctiveFileList.filter(file => !file.CPATH).map(async (file) => {
                        const formData = new FormData();
                        formData.append('formFile', file.raw);
                        const res = await UploadAttaches(formData);
                        if (res.code === 200 && res.data.Success) {
                            this.correctiveAttachList.push({
                                CPATH: res.data.Datas.CFILE_PATH,
                                CKIND: "06",
                                name: file.name
                            });
                        } else {
                            throw new Error(`文件 ${file.name} 上传失败: ${res.data.Content || '未知错误'}`);
                        }
                    }),

                    // 处理效果确认附件 - 07
                    ...this.effectConfirmFileList.filter(file => !file.CPATH).map(async (file) => {
                        const formData = new FormData();
                        formData.append('formFile', file.raw);
                        const res = await UploadAttaches(formData);
                        if (res.code === 200 && res.data.Success) {
                            this.effectConfirmAttachList.push({
                                CPATH: res.data.Datas.CFILE_PATH,
                                CKIND: "07",
                                name: file.name
                            });
                        } else {
                            throw new Error(`文件 ${file.name} 上传失败: ${res.data.Content || '未知错误'}`);
                        }
                    })
                ].filter(Boolean);

                if (uploadPromises.length) {
                    await Promise.all(uploadPromises);
                }
            } catch (error) {
                // 如果文件上传失败，清空所有文件列表
                this.tempActionFileList = []
                this.reasonFileList = [];
                this.flowFileList = [];
                this.longTermFileList = [];
                this.correctiveFileList = [];
                this.effectConfirmFileList = [];
                throw new Error(`文件上传失败: ${error.message}`);
            }
        },
        // 提交方法
        async onSubmit() {
            if (this.submitLoading) return;
            this.submitLoading = true;

            try {
                // 先处理文件上传
                await this.handleUploadFiles();

                // 效果确认环节
                if (this.formData.basicInfo.CCURR_NODE === '效果确认') {
                    if (!this.submitForm.CEFFECT_CONFIRM) {
                        throw new Error('请输入效果确认内容');
                    }

                    // 提交效果确认
                    const submitData = {
                        // 基本数据从详情接口获取
                        ...this.formData.basicInfo,
                        // 效果确认相关字段
                        CEFFECT_CONFIRM: this.submitForm.CEFFECT_CONFIRM,
                        CIS_UPDATE_FMEA: this.submitForm.CIS_UPDATE_FMEA,
                        CIS_UPDATE_CONTROL: this.submitForm.CIS_UPDATE_CONTROL,
                        CCONFIRM_MAN: this.currentUser?.CDISPLAY_NAME || '',
                        CCONFIRM_USER_NAME: this.currentUser?.CUSER_NAME || '',
                        CCONFIRM_DATE: moment().format('YYYY-MM-DD HH:mm:ss'),
                        // 附件列表
                        AttachList: this.effectConfirmAttachList
                            .filter(item => !item.CID)
                            .map(item => ({
                                ...item,
                                CKIND: "07"
                            })),
                        // 固定参数
                        Mode: 2,
                        RealName: this.currentUser?.CDISPLAY_NAME || ''
                    };

                    const res = await SaveEffectConfirm(submitData);
                    if (res.code === 200 && res.data.Success) {
                        this.$message.success('提交成功');
                        this.$emit('refresh');
                        this.$emit('close');
                    } else {
                        throw new Error(res.data.Content || '提交失败');
                    }
                    return;
                }

                // 接受部门处理环节
                if (this.formData.basicInfo.CCURR_NODE === '接受部门处理') {
                    // 验证必填字段
                    if (!this.localFormData.CROOT_REASON) {
                        throw new Error('请输入不良发生的原因');
                    }
                    if (!this.localFormData.CCAUSE_FOR_ESCAPE) {
                        throw new Error('请输入不良品流出原因');
                    }
                    if (!this.localFormData.CLONG_COUNTERMEASURE) {
                        throw new Error('请输入长期对策');
                    }
                    if (!this.localFormData.CPREVENTIVE_ACTION) {
                        throw new Error('请输入纠正/预防措施');
                    }

                    // 构建提交数据
                    const submitData = {
                        ...this.localFormData,
                        Mode: '2',
                        CROOT_REASON_MAN: this.currentUser?.CDISPLAY_NAME,
                        CROOT_REASON_USER_NAME: this.currentUser?.CUSER_NAME,
                        CROOT_REASAON_DATE: moment().format('YYYY-MM-DD HH:mm:ss'),
                        CCAUSE_FOR_ESCAPE_MAN: this.currentUser?.CDISPLAY_NAME,
                        CCAUSE_FOR_ESCAPE_USER_NAME: this.currentUser?.CUSER_NAME,
                        CCAUSE_FOR_ESCAPE_DATE: moment().format('YYYY-MM-DD HH:mm:ss'),
                        CLONG_COUNTERMEASURE_MAN: this.currentUser?.CDISPLAY_NAME,
                        CLONG_COUNTERMEASURE_USER_NAME: this.currentUser?.CUSER_NAME,
                        CLONG_COUNTERMEASURE_DATE: moment().format('YYYY-MM-DD HH:mm:ss'),
                        CPREVENTIVE_ACTION_MAN: this.currentUser?.CDISPLAY_NAME,
                        CPREVENTIVE_ACTION_USER_NAME: this.currentUser?.CUSER_NAME,
                        CPREVENTIVE_ACTION_DATE: moment().format('YYYY-MM-DD HH:mm:ss'),
                        AttachList: [
                            ...this.tempActionAttachList
                                .filter(item => !item.CID)
                                .map(item => ({
                                    ...item,
                                    CKIND: "02"
                                })),
                            ...this.reasonAttachList
                                .filter(item => !item.CID)
                                .map(item => ({
                                    ...item,
                                    CKIND: "03"
                                })),
                            ...this.flowAttachList
                                .filter(item => !item.CID)
                                .map(item => ({
                                    ...item,
                                    CKIND: "04"
                                })),
                            ...this.longTermAttachList
                                .filter(item => !item.CID)
                                .map(item => ({
                                    ...item,
                                    CKIND: "05"
                                })),
                            ...this.correctiveAttachList
                                .filter(item => !item.CID)
                                .map(item => ({
                                    ...item,
                                    CKIND: "06"
                                }))
                        ]
                    };

                    // 提交表单
                    const res = await SaveRecemanDeal(submitData);
                    if (res.code === 200 && res.data.Success) {
                        this.$message.success('提交成功');
                        this.$emit('refresh');
                        this.$emit('close');
                    } else {
                        throw new Error(res.data.Content || '提交失败');
                    }
                }
            } catch (error) {
                console.error('提交失败:', error);
                this.$message.error(error.message || '提交失败');
                // 如果提交失败，清空已上传的文件列表
                this.tempActionFileList = [];
                this.reasonFileList = [];
                this.flowFileList = [];
                this.longTermFileList = [];
                this.correctiveFileList = [];
                this.effectConfirmFileList = [];
            } finally {
                this.submitLoading = false;
            }
        },
        getResultText(result) {
            const resultMap = {
                '1': '同意',
                '2': '退回',
                '3': '不同意'
            };
            return resultMap[result] || '';
        },
        getNodeInfo(nodeName) {
            if (!this.flowData?.NodeList) return '';

            const node = this.flowData.NodeList
                .filter(item => item.CNAME === nodeName && item.CIS_DEAL === 1)
                .sort((a, b) => new Date(b.CDEAL_TIME) - new Date(a.CDEAL_TIME))[0];

            if (!node) return '';

            return `${node.CDEAL_MAN} ${node.CDEAL_TIME} ${this.getResultText(node.CDEAL_RESULT)} ${node.CDEAL_CONTETNT}`;
        },
        filterNode(query) {
            if (query !== '') {
                this.filteredNodeList = this.NodeList.filter(item => {
                    return item.CNAME.toLowerCase().includes(query.toLowerCase());
                });
            } else {
                this.filteredNodeList = this.NodeList;
            }
        },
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
        display: flex;
        align-items: center;

        .label {
            width: 110px;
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
        background-color: hsla(225, 4%, 58%, .3);
    }

    ::-webkit-scrollbar,
    ::-webkit-scrollbar-track-piece {
        background-color: transparent;
    }

    // .vxe-modal--wrapper .vxe-modal--content{
    //   padding: 0 .8em;
    // }

    .editable {
        color: #409EFF;
        cursor: pointer;
    }

    .upload-container {
        .attach-list {
            margin-bottom: 4px;
            display: flex;
            flex-wrap: wrap;
            gap: 4px;

            .attach-tag {
                cursor: pointer;
                margin: 1px;

                &:hover {
                    color: #409EFF;
                }
            }
        }
    }

    ::v-deep {
        .el-upload--picture-card {
            width: 80px;
            height: 80px;
            line-height: 80px;
        }

        .el-upload-list--picture-card .el-upload-list__item {
            width: 80px;
            height: 80px;
        }

        .el-textarea__inner {
            padding: 8px;
            font-size: 14px;
            min-height: 80px;
            line-height: 1.5;
        }
    }

    :deep(.el-descriptions-item__label) {
        font-weight: bold !important;
        font-size: 16px !important;
        text-align: center !important;
    }

    .fmea-control-section {
        border-top: 1px solid #EBEEF5;
        padding-top: 10px;

        .form-item {
            display: flex;
            align-items: center;
            margin: 5px 0;

            span {
                margin-right: 10px;
                color: #606266;
            }
        }
    }

    .approval-list {
        border-top: 1px solid #EBEEF5;
        padding-top: 10px;

        .form-item {
            padding: 8px;
            border: 1px solid #EBEEF5;
            border-radius: 4px;

            .label {
                font-weight: bold;
                color: #303133;
                margin-bottom: 5px;
            }

            .content {
                font-size: 14px;
                color: #606266;
                word-break: break-all;
                line-height: 2;
            }
        }
    }
}

.form-section {
    margin-bottom: 20px;

    .section-title {
        font-size: 14px;
        font-weight: bold;
        margin-bottom: 10px;
        color: #303133;
    }

    .upload-info {
        margin-bottom: 5px;
        color: #606266;
        font-size: 14px;
    }

    .sign-info {
        text-align: right;
        color: #606266;
        font-size: 14px;
    }
}

.audit-info {
    padding: 10px;

    .audit-row {
        display: flex;
        margin-bottom: 10px;

        &:last-child {
            margin-bottom: 0;
        }
    }

    .audit-item {
        flex: 1;
        display: flex;
        align-items: center;

        .label {
            width: 110px;
            text-align: right;
            margin-right: 8px;
            color: #606266;
            font-size: 14px;
        }

        .content {
            flex: 1;
            font-size: 14px;
        }
    }
}

.similar-process-row {
    display: flex;
    align-items: center;

    .label {
        width: 140px;
        margin-right: 8px;
    }

    .input {
        flex: 1;
    }
}
</style>
