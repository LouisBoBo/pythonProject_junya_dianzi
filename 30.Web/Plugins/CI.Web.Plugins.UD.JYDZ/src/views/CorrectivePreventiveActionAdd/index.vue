<template>
    <!-- 不合格品申请 -->
    <div class="CorrectivePreventiveActionAdd">
        <div class="toolbarCla">
            <vxe-form :data="formData" title-align="right" title-colon>
                <vxe-form-item title="日期" field="date">
                    <template #default>
                        <el-date-picker style="width:240px" size="mini" v-model="dataValue" :clearable="false"
                            type="daterange" start-placeholder="开始日期" range-separator="至" end-placeholder="结束日期"
                            value-format="yyyy-MM-dd">
                        </el-date-picker>
                    </template>
                </vxe-form-item>
                <vxe-form-item title="接受部门" field="receDeptNo">
                    <template #default>
                        <el-select style="width:120px" size="mini" v-model="formData.receDeptNo" placeholder="全部"
                            clearable filterable :filter-method="filterDept">
                            <el-option label="全部" value=""></el-option>
                            <el-option v-for="item in filteredDeptList" :key="item.corg_id" :label="item.corg_name"
                                :value="item.corg_no">
                            </el-option>
                        </el-select>
                    </template>
                </vxe-form-item>
                <vxe-form-item title="生产料号" field="occurredPlace">
                    <template #default>
                        <el-input style="width:120px" size="mini" v-model="formData.occurredPlace"
                            placeholder="请输入料号/批次" clearable>
                        </el-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item title="完成情况" field="finishStatus">
                    <template #default>
                        <el-select style="width:120px" size="mini" v-model="formData.finishStatus" placeholder="全部"
                            clearable filterable :filter-method="filterFinishStatus">
                            <el-option v-for="item in filteredFinishStatusList" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                    </template>
                </vxe-form-item>
                <vxe-form-item title="暂停种类" field="defectiveClass">
                    <template #default>
                        <el-select style="width:120px" size="mini" v-model="formData.defectiveClass" placeholder="全部"
                            clearable filterable :filter-method="filterDefectiveClass">
                            <el-option label="全部" value=""></el-option>
                            <el-option v-for="item in filteredDefectiveClassList" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                    </template>
                </vxe-form-item>
                <vxe-form-item title="发出原因" field="billNo">
                    <template #default>
                        <el-input style="width:120px" size="mini" v-model="formData.billNo" placeholder="请输入发出原因"
                            clearable>
                        </el-input>
                    </template>
                </vxe-form-item>
                <vxe-form-item>
                    <template #default>
                        <div class="btn-group">
                            <vxe-button status="primary" size="mini" icon="el-icon-search"
                                @click="onSubmit">查询</vxe-button>
                            <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="Add">新增</vxe-button>
                        </div>
                    </template>
                </vxe-form-item>
            </vxe-form>
        </div>
        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
            :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
            <vxe-column type="seq" title="序号" width="60"></vxe-column>
            <vxe-column field="CNO" title="表单编号" width="160"></vxe-column>
            <vxe-column field="CAPPLY_NAME" title="申请人" width="100"></vxe-column>
            <vxe-column field="CAPPLY_DATE" title="日期" width="160">
                <template #default="{ row }">
                    {{ row.CAPPLY_DATE ? row.CAPPLY_DATE.split(' ')[0] : '' }}
                </template>
            </vxe-column>
            <vxe-column field="CRECE_DEPT" title="接受部门" width="120"></vxe-column>
            <vxe-column field="COCCURRED_PLACE" title="发生地点" width="120"></vxe-column>
            <vxe-column field="CDEFECT_CLASS" title="缺陷级别" width="120"></vxe-column>
            <vxe-column field="CRISK_QTY" title="风险数量" width="80"></vxe-column>
            <vxe-column field="CDEFECT_QTY" title="不良数量" width="80"></vxe-column>
            <vxe-column field="CDEFECT_RATE" title="不良率" width="80">
                <template #default="{ row }">
                    {{ row.CDEFECT_RATE }}%
                </template>
            </vxe-column>
            <vxe-column field="CCURR_STATUS" title="当前状态" width="100">
                <template #default="{ row }">
                    {{ row.CCURR_STATUS === 0 ? '未提交' : row.CCURR_STATUS === 1 ? '审批中' : '审批完成' }}
                </template>
            </vxe-column>
            <vxe-column field="CCURR_NODE" title="当前环节" width="160"></vxe-column>
            <vxe-column field="CREASON" title="发出原因" min-width="160"></vxe-column>
            <vxe-column title="详情" width="120" fixed="right">
                <template #default="{ row }">
                    <el-button type="text" @click="edit(row)">查看</el-button>
                    <el-button type="text" v-if="row.CCURR_STATUS === 0" @click="edit1(row)">提交</el-button>
                    <el-button type="text" v-if="row.CCURR_NODE === '审批退回'" @click="edit1(row)">重新提交</el-button>
                </template>
            </vxe-column>
        </vxe-table>
        <vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
            :page-size.sync="pageParams.pageSize" :total="pageParams.totalResult" :layouts="[
                'PrevJump',
                'PrevPage',
                'JumpNumber',
                'NextPage',
                'NextJump',
                'Sizes',
                'FullJump',
                'Total',
            ]">
        </vxe-pager>

        <vxe-modal v-model="showEdit" v-if="showEdit" width="90%" height="90%" @close="cancel('form')" showFooter
            show-zoom>
            <template #title>
                <span>{{ title }}</span>
            </template>
            <template #default>
                <div style="padding: 20px 0;" class="boxCard" v-if="show == '2'">
                    <el-tabs type="border-card" v-model="activeName">
                        <el-tab-pane label="基本信息" name="基本信息">
                            <detailPage :formData="{
                                basicInfo: data,
                                detailInfo: data1,
                                attachments: data1?.AttachList || [],
                                flowInfo: {
                                    NodeList: data1?.NodeList || []
                                }
                            }" :permissionsList="permissionsList" @cancel="cancel">
                            </detailPage>
                        </el-tab-pane>
                        <el-tab-pane label="流转信息" name="流转信息">
                            <flow-info :bill-id="data.CID"></flow-info>
                        </el-tab-pane>
                    </el-tabs>
                </div>
                <CorrectivePreventiveActionAdd1 v-if="show == '1'" :data="data" :data1="data1"
                    ref="CorrectivePreventiveActionAdd1" :permissionsList="permissionsList" @cancel="cancel">
                </CorrectivePreventiveActionAdd1>
            </template>
            <template #footer>
                <div style="text-align: right">
                    <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
                    <vxe-button v-if="show == '1'" status="primary" @click="onSubmit1('1')">保存</vxe-button>
                    <vxe-button v-if="show == '1'" status="primary" @click="onSubmit1('2')">提交</vxe-button>
                </div>
            </template>
        </vxe-modal>
    </div>
</template>
<script>
import {
    GetAllDefectiveData,
    GetBillDetail,
    GetHasFinishedNodeList,
    GetDeptList,
    GetReceiveDeptList,
} from "./Api";
import FlowInfo from "../components/flowInfo.vue";
import moment from 'moment'
import detailPage from "./detailPage.vue";
import CorrectivePreventiveActionAdd1 from "./CorrectivePreventiveActionAdd1.vue";

export default {
    name: "CorrectivePreventiveActionAdd",
    components: {
        detailPage,
        CorrectivePreventiveActionAdd1,
        FlowInfo
    },
    data() {
        return {
            loading: false,
            tableData: [],
            activeName: "基本信息",
            dataValue: [moment().subtract(1, 'months').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
            data: {},
            data1: {},
            show: "",
            title: "",
            showEdit: false,
            deptList: [],
            defectiveClassList: [
                { value: '1', label: '工艺暂停' },
                { value: '2', label: '设备暂停' },
                { value: '3', label: '品质暂停' },
                { value: '4', label: '其他暂停' }
            ],
            formData: {
                receDeptNo: "",
                occurredPlace: "",
                finishStatus: "2",
                defectiveClass: "",
                billNo: ""
            },
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0
            },
            permissionsList: [],
            filteredDeptList: [],
            filteredDefectiveClassList: [],
            finishStatusList: [
                { value: '2', label: '全部' },
                { value: '0', label: '未完成' },
                { value: '1', label: '已完成' }
            ],
            filteredFinishStatusList: [],
            searchDeptQuery: '',
            searchDefectiveClassQuery: '',
            searchFinishStatusQuery: ''
        };
    },
    created() {
        this.getDeptList();
        this.initFilteredLists();
    },
    mounted() {
        this.onSubmit();
    },
    methods: {
        initFilteredLists() {
            this.filteredDeptList = this.deptList;
            this.filteredDefectiveClassList = this.defectiveClassList;
            this.filteredFinishStatusList = this.finishStatusList;
        },

        filterDept(query) {
            if (query !== '') {
                this.filteredDeptList = this.deptList.filter(item => {
                    return item.CDEPT_NAME.toLowerCase().includes(query.toLowerCase());
                });
            } else {
                this.filteredDeptList = this.deptList;
            }
        },

        filterDefectiveClass(query) {
            if (query !== '') {
                this.filteredDefectiveClassList = this.defectiveClassList.filter(item => {
                    return item.label.toLowerCase().includes(query.toLowerCase());
                });
            } else {
                this.filteredDefectiveClassList = this.defectiveClassList;
            }
        },

        filterFinishStatus(query) {
            if (query !== '') {
                this.filteredFinishStatusList = this.finishStatusList.filter(item => {
                    return item.label.toLowerCase().includes(query.toLowerCase());
                });
            } else {
                this.filteredFinishStatusList = this.finishStatusList;
            }
        },

        getDeptList() {
            GetReceiveDeptList().then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.deptList = res.data.Datas;
                    this.filteredDeptList = this.deptList;
                } else {
                    this.$message.error(res.data.Content || res.msg);
                }
            });
        },
        async handleDetail(row, isSubmit = false) {
            try {
                const [detailRes, nodeRes] = await Promise.all([
                    GetBillDetail(row.CID),
                    GetHasFinishedNodeList({ billId: row.CID })
                ]);

                if (detailRes.code === 200 && detailRes.data.Success) {
                    const detailData = detailRes.data.Datas;

                    // 构建回显数据
                    const formattedData = {
                        CID: detailData.CID,
                        CSEND_DEPT: detailData.CINIT_DEPT,
                        CRECEIVE_DEPT: detailData.CRECE_DEPT,
                        CRECEIVE_PERSON: detailData.CRECE_MAN,
                        CSEND_REASON: detailData.CREASON,
                        NRISK_QTY: detailData.CRISK_QTY,
                        CUNIT: 'PNL',
                        NCHECK_QTY: detailData.CSAMPLE_QTY,
                        NDEFECT_QTY: detailData.CDEFECT_QTY,
                        CDEFECT_UNIT: 'PNL',
                        NDEFECT_RATE: detailData.CDEFECT_RATE,
                        CDC: detailData.CDC,
                        CTIME_LEVEL: detailData.CDEFECT_CLASS,
                        COCCUR_DATE: detailData.COCCURRED_DATE,
                        COCCUR_TIMES: detailData.COCCURRED_CLASS,
                        NRESPONSE_TIME: detailData.CREPLY_TIME,
                        CRESP_DEPT: detailData.CRESP_PROCESS,
                        CLEAD: detailData.CLEADERS,
                        CMEMBERS: detailData.CMEMBERS,
                        COCCUR_PLACE: detailData.COCCURRED_PLACE,
                        CDEFECT_DESC: detailData.CDEFECT_DESC,
                        CTEMP_ACTION: detailData.CCONTAINMENTS,
                        CFORM_NO: detailData.CNO,
                        CAPPLICANT_TIME: detailData.CAPPLY_DATE
                    };

                    this.data = formattedData;
                    this.data1 = detailRes.data.Datas;
                    this.title = '纠正及预防措施报告';
                    this.show = isSubmit ? '1' : '2';
                    this.showEdit = true;
                } else {
                    this.$message.error(detailRes.data.Content || detailRes.msg);
                }
            } catch (error) {
                console.error('获取详情失败:', error);
                this.$message.error('获取详情失败');
            }
        },
        edit(row) {
            this.resetFormData();
            this.handleDetail(row, false);
        },
        edit1(row) {
            this.resetFormData();
            this.data = row;
            this.activeName = "基本信息";
            this.handleDetail(row, true);
        },
        Add() {
            this.resetFormData();
            this.title = '纠正及预防措施报告';
            this.show = '1';
            this.showEdit = true;
        },
        resetFormData() {
            this.formData = {
                receDeptNo: "",
                occurredPlace: "",
                finishStatus: "2",
                defectiveClass: "",
                billNo: ""
            };
            this.data = {};
            this.data1 = {};
            this.activeName = "基本信息";
        },
        cancel() {
            this.resetFormData();
            this.onSubmit();
            this.showEdit = false;
        },
        pageChange() {
            this.GetAllDefectiveData();
        },
        GetAllDefectiveData() {
            const params = {
                SDate: this.dataValue[0],
                EDate: this.dataValue[1],
                PageSize: this.pageParams.pageSize,
                PageIndex: this.pageParams.currentPage,
                FinishStatus: this.formData.finishStatus,
                LoginUserName: localStorage.getItem('userInfo') ? JSON.parse(localStorage.getItem('userInfo')).CUSER_NAME : '',
                ReceDeptNo: this.formData.receDeptNo,
                OccurredPlace: this.formData.occurredPlace,
                DefectiveClass: this.formData.defectiveClass,
                BillNo: this.formData.billNo
            };

            GetAllDefectiveData(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas;
                    this.pageParams.totalResult = res.data.TotalRows;
                } else {
                    this.$message.error(res.data.Content || res.msg);
                }
                this.loading = false;
            });
        },
        onSubmit() {
            this.loading = true;
            this.GetAllDefectiveData();
        },
        onSubmit1(Mode) {
            this.$refs.CorrectivePreventiveActionAdd1.onSubmit(Mode);
        }
    }
};
</script>
<style lang="scss" scoped>
.CorrectivePreventiveActionAdd {
    padding: 5px 10px 10px 10px;
    background: #fff;

    .toolbarCla {
        padding: 4px;
        background: #fff;
        margin-bottom: 8px;

        :deep(.vxe-form) {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 4px;

            .vxe-form--item {
                margin: 0;
                padding: 0 4px;

                .vxe-form--item-title {
                    padding-right: 4px;
                    color: #606266;
                }
            }

            .btn-group {
                display: flex;
                gap: 8px;
                margin-left: 8px;
            }
        }

        :deep(.el-input__inner) {
            height: 28px;
            line-height: 28px;
        }

        :deep(.el-range-editor--mini) {
            .el-range-input {
                height: 26px;
                line-height: 26px;
            }
        }
    }

    :deep(.vxe-table--body-wrapper) {
        height: calc(100vh - 350px);
    }

    .boxCard {
        :deep(.vxe-table--body-wrapper) {
            height: calc(100vh - 325px);
        }
    }

    :deep(.vxe-modal--wrapper .vxe-modal--content) {
        padding: 0 1em;
    }

    .vxe-table--render-default .vxe-body--column>.vxe-cell {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        line-height: 3;
    }

    .vxe-body--column {
        cursor: move;
        font-size: 12px;
    }

    .dialogContent {
        display: flex;
        height: 28px;
        justify-content: flex-start;
        align-items: center;
    }

    :deep(.el-calendar) {
        background-color: #fff;

        .el-calendar__header {
            padding: 12px 20px;
        }

        .el-calendar__body {
            padding: 12px 20px;
        }

        .el-calendar-table {
            table-layout: fixed;
            width: 100%;

            th {
                padding: 12px 0;
                text-align: center;
                border: 1px solid #EBEEF5;
            }

            td {
                border: 1px solid #EBEEF5;
                vertical-align: top;
                position: relative;

                &.is-selected {
                    background-color: #F2F8FE;
                }
            }

            .el-calendar-day {
                min-height: 120px;
                padding: 8px;
                box-sizing: border-box;
                height: 100%;
            }
        }
    }

    :deep(.el-calendar-table) {
        display: table;
        border-collapse: collapse;
        width: 100%;
    }
}
</style>
