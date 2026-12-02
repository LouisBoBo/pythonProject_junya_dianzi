<template>
    <div class="CorrectivePreventiveActionAdd1">
        <div class="page-header">
            <div class="title">停产通知单</div>
            <div class="sub-header">
                <span class="ml-20">日期：{{ formData.CAPPLICANT_TIME }}</span>
            </div>
        </div>

        <div class="page-content">
            <el-form :model="formData" label-width="120px" size="mini" class="form-container">
                <!-- 第一行 -->
                <el-row :gutter="20">
                    <el-col :span="6">
                        <el-form-item label="发生部门：">
                            <el-select v-model="formData.CRESP_PROCESS_NAME" filterable placeholder="请选择发生部门"
                                style="width: 100%" @change="onProcessChange">
                                <el-option v-for="item in options.processes" :key="item.CID" :label="item.CPROCESS_NAME"
                                    :value="item.CPROCESS_NAME">
                                </el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                    <!-- <el-col :span="6">
            <el-form-item label="发生部门：">
              <el-select 
                v-model="formData.CSEND_DEPT" 
                placeholder="请选择发生部门" 
                style="width: 100%" 
                filterable
                :filter-method="filterDept">
                <el-option
                  v-for="item in filteredDeptList"
                  :key="item.CID"
                  :label="item.CORG_NAME"
                  :value="item.CORG_NAME">
                </el-option>
              </el-select>
            </el-form-item>
          </el-col> -->
                    <el-col :span="6">
                        <el-form-item label="暂停种类：">
                            <el-select v-model="formData.CTIME_LEVEL" placeholder="请选择暂停种类" style="width: 100%"
                                filterable>
                                <el-option label="参数异常" value="01"></el-option>
                                <el-option label="品质异常" value="02"></el-option>
                                <el-option label="设备异常" value="03"></el-option>
                                <el-option label="客户原因" value="04"></el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                    <el-col :span="6">
                        <el-form-item label="受影响生产料号：">
                            <el-select v-model="formData.CITEM_NO" filterable placeholder="请选择生产料号" style="width: 100%">
                                <el-option v-for="item in options.models" :key="item.CITEM_ID + '_' + item.CITEM_NO"
                                    :label="item.CITEM_NO" :value="item.CITEM_NO">
                                </el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>

                </el-row>

                <!-- 第二行 -->
                <el-row :gutter="20">
                    <el-col :span="6">
                        <el-form-item label="批量数：">
                            <el-input v-model="formData.NRISK_QTY" type="number" placeholder="请输入批量数"></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="6">
                        <el-form-item label="不良数量：">
                            <el-input v-model="formData.NDEFECT_QTY" type="number" placeholder="请输入不良数量">
                                <template #append>
                                    <el-select v-model="formData.CUNIT" size="mini" style="width: 100px">
                                        <el-option label="PNL" value="PNL"></el-option>
                                        <el-option label="PCS" value="PCS"></el-option>
                                        <el-option label="SET" value="SET"></el-option>
                                    </el-select>
                                </template>
                            </el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="6">
                        <el-form-item label="不良率：">
                            <el-input v-model="formData.NDEFECT_RATE" type="number" placeholder="请输入不良率">
                                <template #append>%</template>
                            </el-input>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 第三行 -->
                <el-row :gutter="20">
                    <el-col :span="18">
                        <el-form-item label="不合格描述及原因分析：" label-width="120px">
                            <el-input type="textarea" v-model="formData.CDEFECT_DESC" :rows="6"
                                placeholder="请输入不合格描述及原因分析" class="custom-textarea">
                            </el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="6">
                        <el-form-item label="备注：" label-width="120px">
                            <div class="remarks-box">
                                此单一式三份，分发生产、品质。
                            </div>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 图片上传 -->
                <el-row :gutter="20">
                    <el-col :span="24">
                        <el-form-item label="图片上传：">
                            <div class="upload-container">
                                <div class="attach-list" v-if="AttachList.length">
                                    <el-tag v-for="item in AttachList" @close="close1(item)" :key="item.name" closable
                                        effect="plain" class="attach-tag">
                                        <span @click="edit(item)">{{ item.name }}</span>
                                    </el-tag>
                                </div>
                                <el-upload action="#" list-type="picture-card" :auto-upload="false"
                                    :file-list="fileList" :on-change="handleFileChange"
                                    :before-remove="handleFileRemove">
                                    <i class="el-icon-plus"></i>
                                </el-upload>
                            </div>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 申请人信息 -->
                <el-row :gutter="20">
                    <el-col :span="24">
                        <el-form-item label="申请人：">
                            <div class="applicant-info">
                                <span>{{ userInfo.CDISPLAY_NAME }}</span>&nbsp;&nbsp;&nbsp;&nbsp;
                                <span class="ml-20">{{ formData.CAPPLICANT_TIME }}</span>
                            </div>
                        </el-form-item>
                    </el-col>
                </el-row>
            </el-form>
        </div>
    </div>
</template>

<script>
import {
    AddDefectiveData,
    UpdateDefectiveData,
    UploadAttaches,
    GetAllOrganization,
    GetCitemIdItems,
    GetProcessList
} from "./Api";
import moment from 'moment';

export default {
    name: "StoppageOrderAdd1",
    props: {
        data: {
            type: Object,
            default: () => ({})
        },
        data1: {
            type: Object,
            default: () => ({})
        },
        show: {
            type: String,
            default: ""
        },
        permissionsList: {
            type: Array,
            default: () => []
        }
    },
    data() {
        return {
            loading: false,
            fileList: [],
            AttachList: [],
            deptList: [],
            options: {
                models: [],
                processes: []
            },
            userInfo: JSON.parse(localStorage.getItem('userInfo') || '{}'),
            filteredDeptList: [],
            formData: {
                CFORM_NO: '',
                CSEND_DEPT: '',
                CTIME_LEVEL: '',
                CITEM_NO: '',
                NRISK_QTY: '',
                NDEFECT_QTY: '',
                NDEFECT_RATE: '',
                CDEFECT_DESC: '',
                CUNIT: 'PNL',
                CRESP_PROCESS_NAME: '',
                CRESP_PROCESS_ID: 0,
                CAPPLICANT_TIME: moment().format('YYYY-MM-DD HH:mm:ss')
            }
        };
    },
    created() {
        this.init();
        this.getModelList();
        this.getProcessList();
    },
    methods: {
        async init() {
            await this.getDeptList();

            if (this.data && Object.keys(this.data).length > 0) {
                this.formData = { ...this.formData, ...this.data };
            }

            if (this.data1?.AttachList?.length) {
                this.AttachList = this.data1.AttachList.map(item => ({
                    ...item,
                    name: item.CPATH.split('/').pop()
                }));
            }
        },

        async getDeptList() {
            try {
                const res = await GetAllOrganization({ condition: '' });
                if (res.code === 200) {
                    this.deptList = res.data.Datas || [];
                    this.filteredDeptList = this.deptList;
                }
            } catch (error) {
                console.error('获取部门列表失败:', error);
            }
        },

        filterDept(query) {
            if (query !== '') {
                this.filteredDeptList = this.deptList.filter(item => {
                    return item.CORG_NAME.toLowerCase().includes(query.toLowerCase());
                });
            } else {
                this.filteredDeptList = this.deptList;
            }
        },

        handleFileChange(file) {
            this.fileList.push(file);
        },

        handleFileRemove(file) {
            const index = this.fileList.findIndex(item => item.uid === file.uid);
            if (index !== -1) {
                this.fileList.splice(index, 1);
            }
            return true;
        },

        edit(file) {
            window.open(window.location.origin + "/" + file.CPATH);
        },

        close1(row) {
            this.AttachList = this.AttachList.filter(item => item.name !== row.name);
        },

        async handleUploadFiles() {
            const uploadPromises = this.fileList.map(async (item) => {
                if (!item.CID) {
                    const param = new FormData();
                    param.append('formFile', item.raw);
                    const res = await UploadAttaches(param);
                    if (res.code === 200 && res.data.Success) {
                        this.AttachList.push({
                            CPATH: res.data.Datas.CFILE_PATH,
                            CKIND: "01",
                            name: item.name
                        });
                    } else {
                        throw new Error(res.data.Content || '上传失败');
                    }
                }
            }).filter(Boolean);

            if (uploadPromises.length) {
                await Promise.all(uploadPromises);
            }
        },

        async onSubmit(Mode) {
            if (this.loading) return;

            try {
                // 数据验证
                if (!this.formData.CTIME_LEVEL) {
                    throw new Error('请选择暂停种类');
                }
                if (!this.formData.CITEM_NO) {
                    throw new Error('请选择受影响生产料号');
                }
                if (!this.formData.CRESP_PROCESS_NAME) {
                    throw new Error('请选择发生部门');
                }
                if (!this.formData.NRISK_QTY) {
                    throw new Error('请输入批量数');
                }
                if (!this.formData.NDEFECT_QTY) {
                    throw new Error('请输入不良数量');
                }
                if (!this.formData.NDEFECT_RATE) {
                    throw new Error('请输入不良率');
                }
                if (!this.formData.CDEFECT_DESC) {
                    throw new Error('请输入不合格描述及原因分析');
                }

                // 数据格式验证
                if (isNaN(Number(this.formData.NRISK_QTY)) || Number(this.formData.NRISK_QTY) < 0) {
                    throw new Error('批量数必须是大于等于0的数字');
                }
                if (isNaN(Number(this.formData.NDEFECT_QTY)) || Number(this.formData.NDEFECT_QTY) < 0) {
                    throw new Error('不良数量必须是大于等于0的数字');
                }
                if (isNaN(Number(this.formData.NDEFECT_RATE)) || Number(this.formData.NDEFECT_RATE) < 0 || Number(this.formData.NDEFECT_RATE) > 100) {
                    throw new Error('不良率必须是0-100之间的数字');
                }

                this.loading = true;
                await this.handleUploadFiles();

                const userInfo = localStorage.getItem('userInfo') ? JSON.parse(localStorage.getItem('userInfo')) : {};
                const selectedDept = this.deptList.find(item => item.CORG_NAME === this.formData.CSEND_DEPT);

                const submitData = {
                    CID: this.formData.CID || 0,
                    CRESP_PROCESS_ID: this.formData.CRESP_PROCESS_ID || 0,
                    CAPPLY_NAME: userInfo.CDISPLAY_NAME || '',
                    CAPPLY_DATE: this.formData.CAPPLICANT_TIME,
                    CNO: this.formData.CFORM_NO || '',
                    CRESP_PROCESS_NAME: this.formData.CRESP_PROCESS_NAME || '',
                    COCCUR_PROCESS_NO: selectedDept?.CORG_NO || '',
                    COCCUR_PROCESS_NAME: this.formData.CRESP_PROCESS_NAME || '',
                    CCATEGORY: this.formData.CTIME_LEVEL || '',
                    CCATEGORY_NAME: this.getCategoryName(this.formData.CTIME_LEVEL),
                    CQTY: Number(this.formData.NRISK_QTY) || 0,
                    CNG_QTY: Number(this.formData.NDEFECT_QTY) || 0,
                    CNG_RATE: Number(this.formData.NDEFECT_RATE) || 0,
                    CSTOP_DESC: this.formData.CDEFECT_DESC || '',
                    CGN_DESC: this.formData.CDEFECT_DESC || '',
                    CITEM_NOS: this.formData.CITEM_NO || '',
                    SignNodeList: null,
                    Mode: Mode,
                    RealName: userInfo.CDISPLAY_NAME || '',
                    AttachList: this.AttachList || null,
                    CUSER_CREATED: userInfo.CUSER_NAME || 'SYS',
                    ExamineNode: null,
                    // 以下为默认值
                    CSC_CONFIRM_MAN: '',
                    CSC_CONFIRM_USER_NAME: '',
                    CSC_CONFIRM_DATE: null,
                    CGY_CONFIRM_MAN: '',
                    CGY_CONFIRM_USER_NAME: '',
                    CGY_CONFIRM_DATE: null,
                    CPZ_EXAMINE_MAN: '',
                    CPZ_EXAMINE_USER_NAME: '',
                    CPZ_EXAMINE_DATE: null,
                    CPZ_APPROVE_MAN: '',
                    CPZ_APPROVE_USER_NAME: '',
                    CPZ_APPROVE_DATE: null,
                    CTEMP_SCHEME: '',
                    CPRE_FINISH_DATE: null,
                    CSCHEME_IN_MAN: '',
                    CSCHEME_IN_USER_NAME: '',
                    CSCHEME_IN_DATE: null,
                    CSCHEME_EXAMINE_MAN: '',
                    CSCHEME_EXAMINE_USER_NAME: '',
                    CSCHEME_EXAMINE_DATE: null,
                    CCORRECT_SCHEME: '',
                    CGY_IN_MAN: '',
                    CGY_IN_USER_NAME: '',
                    CGY_IN_DATE: null,
                    CGY_EXAMINE_MAN: '',
                    CGY_EXAMINE_USER_NAME: '',
                    CGY_EXAMINE_DATE: null,
                    CIPQA_CONFIRM: '',
                    CIPQA_IN_MAN: '',
                    CIPQA_IN_USER_NAME: '',
                    CIPQA_IN_DATE: null,
                    CIPQA_EXAMINE_MAN: '',
                    CIPQA_EXAMINE_USER_NAME: '',
                    CIPQA_EXAMINE_DATE: null,
                    CQA_PROD_STATUS: '',
                    CQA_IN_MAN: '',
                    CQA_IN_USER_NAME: '',
                    CQA_IN_DATE: null,
                    CQA_EXAMINE_MAN: '',
                    CQA_EXAMINE_USER_NAME: '',
                    CQA_EXAMINE_DATE: null,
                    CRESTORE_NOTICE: '',
                    CRESTORE_IN_MAN: '',
                    CRESTORE_IN_USER_NAME: '',
                    CRESTORE_IN_DATE: null,
                    CRESTORE_EXAMINE_MAN: '',
                    CRESTORE_EXAMINE_USER_NAME: '',
                    CRESTORE_EXAMINE_DATE: null,
                    CRESULT: '',
                    CRESULT_DESC: ''
                };

                const res = await AddDefectiveData(submitData);
                if (res.code === 200 && res.data.Success) {
                    this.$message.success(Mode === 1 ? '保存成功' : '提交成功');
                    this.$emit('cancel');
                } else {
                    throw new Error(res.data.Content || res.msg);
                }
            } catch (error) {
                console.error('提交失败:', error);
                this.$message.error(error.message || '提交失败');
            } finally {
                this.loading = false;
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

        // 获取生产型号列表
        getModelList(condition = "") {
            GetCitemIdItems({
                condition: condition,
                number: 100
            }).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.options.models = res.data.Datas.map(item => ({
                        ...item,
                        CITEM_ID: item.CITEM_ID || Date.now()
                    }));
                } else {
                    this.$message.error(res.data.Content || res.msg);
                }
            });
        },

        // 获取工序列表
        getProcessList() {
            GetProcessList("").then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.options.processes = res.data.Datas.map(item => ({
                        ...item,
                        CPROCESS_ID: item.CID || item.CPROCESS_NO
                    }));
                } else {
                    this.$message.error(res.data.Content || res.msg);
                }
            });
        },

        // 责任工序选择变更
        onProcessChange(value) {
            const selectedProcess = this.options.processes.find(item => item.CPROCESS_NAME === value);
            if (selectedProcess) {
                this.formData.CRESP_PROCESS_ID = selectedProcess.CID;
            }
        }
    }
};
</script>

<style lang="scss" scoped>
.CorrectivePreventiveActionAdd1 {
    height: 100%;
    padding: 8px;
    background-color: #fff;
    display: flex;
    flex-direction: column;
    font-size: 14px;

    .mt-10 {
        margin-top: 10px;
    }

    .page-header {
        margin-bottom: 8px;

        .title {
            text-align: center;
            font-size: 18px;
            font-weight: 600;
            color: #000000;
            margin-bottom: 4px;
        }

        .sub-header {
            display: flex;
            gap: 12px;
            padding: 0 8px;
            font-size: 16px;

            span {
                color: #303133;
                font-weight: 500;
            }
        }
    }

    .page-content {
        flex: 1;
        overflow-y: auto;

        .form-container {
            padding: 0 8px;

            .el-row {
                margin-bottom: 4px !important;

                &:last-child {
                    margin-bottom: 0;
                }

                .el-col {
                    padding-left: 2px !important;
                    padding-right: 2px !important;
                }
            }

            .full-width-label {
                .el-form-item__label {
                    padding: 0 4px 8px 0 !important;
                }

                .el-form-item__content {
                    padding-left: 120px;
                    margin-top: -30px !important;
                }
            }
        }
    }

    .desc-section {
        padding-right: 0;
        margin-bottom: 4px;

        .desc-label {
            font-size: 14px;
            font-weight: 500;
            color: #303133;
            margin-bottom: 8px;
            line-height: 32px;
            padding-right: 12px;
        }

        .desc-content {
            padding-right: 12px;

            .custom-textarea {
                width: 100%;

                ::v-deep .el-textarea__inner {
                    min-height: 120px !important;
                    resize: none;
                    width: 100%;
                }
            }

            .remarks-box {
                width: 100%;
                min-height: 120px;
                padding: 8px;
                border: 1px solid #DCDFE6;
                border-radius: 4px;
                background-color: #FFFFFF;
                font-size: 14px;
                color: #606266;
                line-height: 1.5;
            }
        }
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
        .el-form {
            .el-form-item {
                margin-bottom: 4px !important;
            }

            .el-form-item__label {
                padding: 0 4px 0 0 !important;
                line-height: 32px !important;
                font-size: 14px;
                color: #303133;
                font-weight: 500;
            }

            .el-input__inner {
                height: 32px !important;
                line-height: 32px !important;
                padding: 0 8px !important;
                font-size: 14px;
            }

            .el-form-item__content {
                line-height: 32px !important;
            }

            .el-input,
            .el-select,
            .el-date-editor,
            .el-input-number,
            .el-textarea {
                font-size: 14px;
            }



            .el-input-group__append {
                .el-select {
                    .el-input {

                        .el-input__inner {
                            border: none;
                            border-radius: 0;
                            padding: 0 8px !important;
                        }
                    }
                }
            }

            .el-textarea {
                .el-textarea__inner {
                    padding: 8px !important;
                    font-size: 14px;
                    min-height: 120px !important;
                    line-height: 1.5;
                }
            }

            .remarks-box {
                min-height: 120px;
                padding: 8px;
                border: 1px solid #DCDFE6;
                border-radius: 4px;
                background-color: #FFFFFF;
                font-size: 14px;
                color: #606266;
                line-height: 1.5;
            }
        }
    }
}
</style>
