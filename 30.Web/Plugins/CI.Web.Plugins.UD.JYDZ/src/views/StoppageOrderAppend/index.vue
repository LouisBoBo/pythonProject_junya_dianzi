<template>
    <!-- 不合格品申请 -->
    <div class="StoppageOrderAppend">
        <div class="toolbarCla">
            <vxe-toolbar ref="xToolbar">
                <template #buttons>
                    <vxe-form :data="formData" title-align="right" title-colon>
                        <vxe-form-item title="日期" field="date">
                            <template #default>
                                <el-date-picker style="width:240px" size="mini" v-model="dataValue" :clearable="false"
                                    type="daterange" start-placeholder="开始日期" range-separator="至" end-placeholder="结束日期"
                                    value-format="yyyy-MM-dd">
                                </el-date-picker>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item title="发生部门" field="occurProcessName">
                            <template #default>
                                <el-select style="width:120px" size="mini" v-model="formData.occurProcessName"
                                    placeholder="全部" clearable>
                                    <el-option label="全部" value=""></el-option>
                                    <el-option v-for="item in deptList" :key="item.CID" :label="item.CORG_NAME"
                                        :value="item.CORG_NAME">
                                    </el-option>
                                </el-select>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item title="生产料号" field="itemNo">
                            <template #default>
                                <el-input style="width:120px" size="mini" v-model="formData.itemNo" placeholder="请输入料号"
                                    clearable>
                                </el-input>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item title="暂停种类" field="category">
                            <template #default>
                                <el-select style="width:120px" size="mini" v-model="formData.category" placeholder="全部"
                                    clearable>
                                    <el-option label="全部" value=""></el-option>
                                    <el-option v-for="item in defectiveClassList" :key="item.value" :label="item.label"
                                        :value="item.value">
                                    </el-option>
                                </el-select>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item title="暂停描述" field="stopDesc">
                            <template #default>
                                <el-input style="width:120px" size="mini" v-model="formData.stopDesc"
                                    placeholder="请输入暂停描述" clearable>
                                </el-input>
                            </template>
                        </vxe-form-item>
                        <vxe-form-item>
                            <template #default>
                                <div class="btn-group">
                                    <vxe-button status="primary" size="mini" icon="el-icon-search"
                                        @click="onSubmit">查询</vxe-button>
                                </div>
                            </template>
                        </vxe-form-item>
                    </vxe-form>
                </template>
            </vxe-toolbar>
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
            <vxe-column field="CCURR_NODE" title="当前环节" width="120"></vxe-column>
            <vxe-column field="CCATEGORY_NAME" title="暂停种类" width="100"></vxe-column>
            <vxe-column field="COCCUR_PROCESS_NAME" title="发生部门" width="120"></vxe-column>
            <vxe-column field="CITEM_NOS" title="受影响生产产品" width="200"></vxe-column>
            <vxe-column field="CQTY" title="批量数" width="80"></vxe-column>
            <vxe-column field="CNG_QTY" title="不良数" width="80"></vxe-column>
            <vxe-column field="CNG_RATE" title="不良率" width="80">
                <template #default="{ row }">
                    {{ row.CNG_RATE }}%
                </template>
            </vxe-column>
            <vxe-column field="CCURR_STATUS" title="当前状态" width="100">
                <template #default="{ row }">
                    {{ row.CCURR_STATUS === 0 ? '未提交' : row.CCURR_STATUS === 1 ? '审批中' : '审批完成' }}
                </template>
            </vxe-column>
            <vxe-column title="详情" width="120" fixed="right">
                <template #default="{ row }">
                    <el-button type="text" @click="edit(row)">处理</el-button>
                    <el-button type="text" v-if="row.CCURR_STATUS === 0" @click="edit1(row)">提交</el-button>
                    <el-button type="text" v-if="row.CCURR_NODE === '审批退回'" @click="edit1(row)">重新提交</el-button>
                </template>
            </vxe-column>
        </vxe-table>
        <vxe-modal v-model="showEdit" v-if="showEdit" width="90%" height="90%" @close="cancel('form')" showFooter
            show-zoom>
            <template #title>
                <span>{{ title }}</span>
            </template>
            <template #default>
                <div style="padding: 20px 0;" class="boxCard" v-if="show == '2'">
                    <el-tabs type="border-card" v-model="activeName">
                        <el-tab-pane label="基本信息" name="基本信息">
                            <div style="height: 100%;overflow: auto;width: 100%;display: flex">
                                <div style="width: 70%;flex: 1;">
                                    <detailPage ref="detailPage" @close="cancel('form')" :formData="{
                                        basicInfo: data,
                                        detailInfo: data1,
                                        attachments: data1?.AttachList || [],
                                        flowInfo: {
                                            NodeList: data1?.NodeList || []
                                        }
                                    }" :permissionsList="permissionsList" @cancel="cancel">
                                    </detailPage>
                                </div>
                                <div v-if="data.ExamineNode?.CKIND == 2" style="width: 30%;margin-left: 20px">
                                    <div style="text-align: center;color: #000;font-weight: bold;font-size: 18px;">审批意见
                                    </div>
                                    <div style="margin: 10px 0">当前节点：{{ data.CCURR_NODE }}</div>
                                    <vxe-form :data="formData1" title-align="right" title-colon :span="24">
                                        <vxe-form-item title="原因" field="DealContent" :item-render="{}">
                                            <template #default="{ data }">
                                                <vxe-textarea style="width: 100%;"
                                                    :autosize="{ minRows: 3, maxRows: 5 }" placeholder="请输入原因"
                                                    v-model="data.DealContent">
                                                </vxe-textarea>
                                            </template>
                                        </vxe-form-item>
                                        <vxe-form-item v-if="data.CCURR_NODE === '计划经理会签'" title="计划完成时间"
                                            field="dateTime" :item-render="{}">
                                            <template #default>
                                                <el-date-picker v-model="formData1.dateTime" type="datetime" size="mini"
                                                    style="width: 100%" value-format="yyyy-MM-dd HH:mm:ss"
                                                    placeholder="请选择计划完成时间">
                                                </el-date-picker>
                                            </template>
                                        </vxe-form-item>
                                        <vxe-form-item title="意见" field="DealResult" :item-render="{}">
                                            <template #default>
                                                <el-radio label="1" v-model="formData1.DealResult">同意</el-radio>
                                                <el-radio label="2" v-model="formData1.DealResult">退回</el-radio>
                                                <el-radio label="3" v-model="formData1.DealResult">不同意</el-radio>
                                            </template>
                                        </vxe-form-item>
                                        <vxe-form-item title="退回节点" v-if="formData1.DealResult === '2'"
                                            field="ToNodeName" :item-render="{}">
                                            <template #default>
                                                <el-select style="width:100%" size="mini" v-model="formData1.ToNodeName"
                                                    placeholder="请选择退回节点" clearable>
                                                    <el-option v-for="item in NodeList" :key="item.CNAME"
                                                        :label="item.CNAME" :value="item.CNAME"></el-option>
                                                </el-select>
                                            </template>
                                        </vxe-form-item>
                                        <!-- 申请审批指派 -->
                                        <vxe-form-item title="指派"
                                            v-if="formData1.DealResult != '2' && (data.CCURR_NODE == '申请审批' || data.CCURR_NODE == '工艺经理指派' || data.CCURR_NODE == '责任部经理指派')"
                                            field="DealResult" :item-render="{}">
                                            <template #default>
                                                <div>
                                                    <el-select style="width:120px" size="mini" value-key="cid"
                                                        v-model="formData1.NextDealEmp" placeholder="指派处理人" clearable>
                                                        <el-option v-for="imte in NextDealEmpList" :key="imte.corg_id"
                                                            :label="imte.cdisplay_name" :value="imte">
                                                        </el-option>
                                                    </el-select>
                                                </div>
                                            </template>
                                        </vxe-form-item>
                                    </vxe-form>
                                </div>
                            </div>
                        </el-tab-pane>
                        <el-tab-pane label="流转信息" name="流转信息">
                            <flow-info :bill-id="data.CID"></flow-info>
                        </el-tab-pane>
                    </el-tabs>
                </div>
            </template>
            <template #footer>
                <div style="text-align: right">
                    <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
                    <vxe-button status="primary" :loading="submitLoading" :disabled="submitLoading"
                        @click="onSubmit1()">
                        {{ submitLoading ? '提交中...' : '提交' }}
                    </vxe-button>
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
    GetProcessList,
    GetEgineerListForIPQA,
    GetEgineerListForGY,
    GetRespEngineerList,
    GetReturnNodeList,
    ExamineBill,
    Examine
} from "./Api";
import { GetAllOrganization } from "../StoppageOrderAdd/Api";
import moment from 'moment'
import detailPage from "../StoppageOrderAdd/detailPage.vue";
import FlowInfo from "../components/flowInfo.vue";
import { getLocalStorageStore } from '@/util/setStore'

export default {
    name: "StoppageOrderAppend",
    components: {
        detailPage,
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
                { value: '01', label: '参数异常' },
                { value: '02', label: '品质异常' },
                { value: '03', label: '设备异常' },
                { value: '04', label: '客户原因' }
            ],
            formData: {
                occurProcessName: "",
                itemNo: "",
                category: "",
                stopDesc: ""
            },
            formData1: {
                DealContent: "",
                DealResult: "1",
                ToNodeName: "",
                NextDealEmp: "",
                dateTime: moment().format('YYYY-MM-DD HH:mm:ss')
            },
            NodeList: [],
            NextDealEmpList: [],
            permissionsList: [],
            submitLoading: false
        };
    },
    created() {
        this.getDeptList();
    },
    mounted() {
        this.onSubmit();
    },
    methods: {
        async getDeptList() {
            try {
                const res = await GetAllOrganization({ condition: '' });
                if (res.code === 200) {
                    this.deptList = res.data.Datas || [];
                }
            } catch (error) {
                console.error('获取部门列表失败:', error);
            }
        },
        async handleDetail(row) {
            try {
                const [detailRes, nodeRes] = await Promise.all([
                    GetBillDetail(row.CID),
                    GetHasFinishedNodeList({ billId: row.CID })
                ]);

                if (detailRes.code === 200 && detailRes.data.Success) {
                    this.data1 = detailRes.data.Datas;
                    this.data = row;
                    this.title = '停产通知单';
                    this.show = '2';
                    this.showEdit = true;
                } else {
                    this.$message.error(detailRes.data.Content || detailRes.msg);
                }
            } catch (error) {
                console.error('获取详情失败:', error);
                this.$message.error('获取详情失败');
            }
        },
        resetFormData() {
            this.formData1 = {
                DealContent: "",
                DealResult: "1",
                ToNodeName: "",
                NextDealEmp: "",
                dateTime: moment().format('YYYY-MM-DD HH:mm:ss')
            };
            this.NodeList = [];
            this.NextDealEmpList = [];
            this.data = {};
            this.data1 = {};
        },
        edit(row) {
            this.resetFormData();
            this.data = { ...row };
            this.activeName = "基本信息";

            // 获取退回节点列表
            this.GetReturnNodeList(row);

            if (row.CCURR_NODE == '申请审批') {
                this.GetEgineerListForIPQA();
            }
            if (row.CCURR_NODE == '工艺经理指派') {
                this.GetEgineerListForGY();
            }
            if (row.CCURR_NODE == '责任部经理指派') {
                this.GetRespEngineerList(row);
            }

            this.handleDetail(row);
        },
        edit1(row) {
            this.resetFormData();
            this.data = { ...row };
            this.activeName = "基本信息";
            this.handleDetail(row);
        },
        cancel() {
            this.resetFormData();
            this.onSubmit();
            this.showEdit = false;
        },
        GetAllDefectiveData() {
            const params = {
                LoginUserName: localStorage.getItem('userInfo') ? JSON.parse(localStorage.getItem('userInfo')).CUSER_NAME : '00007808',
                SDate: this.dataValue[0],
                EDate: this.dataValue[1],
                OccurProcessName: this.formData.occurProcessName,
                ItemNo: this.formData.itemNo,
                StopDesc: this.formData.stopDesc,
                Category: this.formData.category
            };

            GetAllDefectiveData(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas;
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
        async onSubmit1() {
            if (this.submitLoading) return;
            this.submitLoading = true;

            try {
                if (this.data.ExamineNode?.CKIND != 2) {
                    if (!this.$refs.detailPage) {
                        throw new Error('detailPage 组件未找到');
                    }
                    if (typeof this.$refs.detailPage.onSubmit !== 'function') {
                        throw new Error('onSubmit 方法未定义');
                    }
                    this.$refs.detailPage.onSubmit();
                } else {
                    if (this.formData1.DealResult != '1' && !this.formData1.DealContent) {
                        this.$message.error('请输入处理意见');
                        return;
                    }
                    if (this.formData1.DealResult == '1' && !this.formData1.NextDealEmp &&
                        (this.data.CCURR_NODE == '申请审批' || this.data.CCURR_NODE == '工艺经理指派')) {
                        this.$message.error('请选择下一节点处理人');
                        return;
                    }
                    if (this.data.CCURR_NODE === '计划经理会签' && !this.formData1.dateTime) {
                        this.$message.error('请选择计划完成时间');
                        return;
                    }

                    const params = {
                        DealContent: this.formData1.DealContent,
                        DealResult: this.formData1.DealResult,
                        ToNodeName: this.formData1.DealResult == '2' ? this.formData1.ToNodeName : '',
                        Id: this.data.CID,
                        NodeId: this.data.ExamineNode?.CID,
                        NodeName: this.data.CCURR_NODE,
                        UserName: getLocalStorageStore('userInfo')?.CUSER_NAME,
                        RealName: getLocalStorageStore('userInfo')?.CDISPLAY_NAME,
                        Kind: this.data.ExamineNode?.CEXAMINE_KIND || ''
                    };

                    const res = await Examine(params);
                    if (res.code == 200 && res.data.Success) {
                        this.$message.success('审批成功');
                        this.showEdit = false;
                        this.GetAllDefectiveData();
                    } else {
                        this.$message.error(res.data.Content);
                    }
                }
            } catch (error) {
                console.error('提交失败:', error);
                this.$message.error(error.message || '提交失败');
            } finally {
                this.submitLoading = false;
            }
        },
        GetEgineerListForIPQA() {
            GetEgineerListForIPQA().then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.NextDealEmpList = res.data.Datas;
                } else {
                    this.$message.error(res.data.Content);
                    this.NextDealEmpList = [];
                }
            });
        },
        GetEgineerListForGY() {
            GetEgineerListForGY().then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.NextDealEmpList = res.data.Datas;
                } else {
                    this.$message.error(res.data.Content);
                    this.NextDealEmpList = [];
                }
            });
        },
        GetRespEngineerList(row) {
            GetRespEngineerList({ id: row.CID }).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.NextDealEmpList = res.data.Datas;
                } else {
                    this.$message.error(res.data.Content);
                    this.NextDealEmpList = [];
                }
            });
        },
        GetReturnNodeList(row) {
            GetReturnNodeList({ billId: row.CID }).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.NodeList = res.data.Datas;
                } else {
                    this.$message.error(res?.msg || res.data.Content || '回退节点获取数据失败');
                }
            });
        }
    }
};
</script>
<style lang="scss" scoped>
.StoppageOrderAppend {
    padding: 5px 10px 10px 10px;
    background: #fff;

    .toolbarCla {
        background: #fff;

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
}
</style>
