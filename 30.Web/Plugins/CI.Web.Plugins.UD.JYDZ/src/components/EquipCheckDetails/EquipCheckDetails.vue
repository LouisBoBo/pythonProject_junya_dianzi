<template>
    <div class="EquipCheckDetails">
        <div class="modal-container">
            <!-- 头部信息区域 -->
            <div class="modal-header">
                <!-- 查询表单 -->
                <div class="search-form" v-if="this.currentEqmInfo.type">
                    <el-form :inline="true" size="small">
                        <el-form-item label="时间范围">
                            <el-date-picker style="width: 220px" size="mini" v-model="dataValue"
                                value-format="yyyy-MM-dd" type="daterange" range-separator="至" start-placeholder="开始时间"
                                end-placeholder="结束时间" :picker-options="pickerOptions"></el-date-picker>
                        </el-form-item>
                        <el-form-item>
                            <el-button type="primary" @click="handleDialogSearch">查询</el-button>
                        </el-form-item>
                    </el-form>
                </div>
                <!-- 设备和模板信息卡片 -->
                <div class="info-card">
                    <div class="info-row">
                        <div class="info-item">
                            <span class="label">设备编号</span>
                            <span class="value">{{ currentEqmInfo.EqmNo }}</span>
                        </div>
                        <div class="info-item">
                            <span class="label">设备名称</span>
                            <span class="value">{{ currentEqmInfo.EqmName }}</span>
                        </div>
                        <div class="info-item">
                            <span class="label">模板名称</span>
                            <span class="value">{{ currentEqmInfo.TemName }}</span>
                        </div>
                        <div class="info-item" v-if="!this.currentEqmInfo.type">
                            <span class="label">班次</span>
                            <span class="value" v-if="currentEqmInfo.CSHIFT_NO == '白'">白班</span>
                            <span class="value" v-else-if="currentEqmInfo.CSHIFT_NO == '晚'">晚班</span>
                        </div>
                    </div>
                </div>
            </div>

            <!-- 表格区域 -->
            <div class="modal-body">
                <vxe-table ref="dialogTable" border resizable stripe show-overflow :loading="dialogLoading"
                    :data="dialogTableData" :cell-class-name="rowClassName">
                    <vxe-column type="seq" title="序号" width="60" resizable></vxe-column>
                    <vxe-column sortable field="CwcName" title="车间" width="100"></vxe-column>
                    <vxe-column sortable field="TaskType" title="任务类型" width="100"></vxe-column>
                    <vxe-column sortable field="TaskTag" title="任务" width="150"></vxe-column>
                    <vxe-column sortable field="TaskState" title="执行状态" width="110">
                        <template #default="{ row }">
                            <span :style="{
                                color: row.TaskState == '已执行' ? 'green' :
                                    row.TaskState == '未执行' ? 'red' : ''
                            }">{{ row.TaskState }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CreatedTime" title="任务生成时间" width="180"></vxe-column>
                    <vxe-column sortable field="dateTime" title="任务有效时间" width="180"></vxe-column>
                    <vxe-column sortable field="Inspection" title="点检信息" width="200">
                        <template #default="{ row }">
                            <span v-if="row.Inspection === null">-</span>
                            <span v-else>{{ row.Inspection }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="Production" title="生产确认信息" show-overflow width="200">
                        <template #default="{ row }">
                            <span v-if="row.Production === null" :style="{ color: 'red' }">待确认</span>
                            <span v-else :style="{ color: 'green' }">{{ row.Production }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="ConfirmQuality" title="品质确认信息" show-overflow width="200">
                        <template #default="{ row }">
                            <span>{{ row.ConfirmQuality || '-' }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="操作" show-overflow fixed="right" width="80">
                        <template #default="{ row }">
                            <el-button type="text" @click="details(row)">详情</el-button>
                        </template>
                    </vxe-column>
                </vxe-table>
            </div>

            <!-- 分页区域 -->
            <!-- <div class="modal-footer">
          <vxe-pager
            :current-page="pageInfo.PageIndex"
            :page-size="pageInfo.pageSize"
            :total="total"
            :layouts="['PrevPage', 'JumpNumber', 'NextPage', 'FullJump', 'Total']"
            @page-change="handlePageChange">
          </vxe-pager>
        </div> -->
        </div>
        <!-- 点检详情弹窗 -->
        <vxe-modal v-model="detailsDialogVisible" title="点检详情" width="90%" height="600px">
            <div class="details-modal-container">
                <vxe-table border show-overflow auto-resize height="450" :column-config="{ resizable: true }"
                    :data="modalTable">
                    <vxe-column sortable type="seq" title="序号" width="60"></vxe-column>
                    <vxe-column sortable title="项目名称">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{ row.CITEM_NAME }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="录入值">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{ row.CINPUT_VALUE }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="单位">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{ row.CUNIT }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="标准值">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{ row.CSTANDARD_VALUE }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="标准值下限">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                                row.CALARM_MIN == -9999 ? '' : row.CALARM_MIN }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="标准值上限">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{ row.CALARM_MAX == 9999 ? '' :
                                row.CALARM_MAX }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="预警值下限">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                                row.CWARM_MIN == -9999 ? '' : row.CWARM_MIN }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="预警值上限">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT === 'NG' ? 'red' : '' }">{{
                                row.CWARM_MAX == 9999 ? '' : row.CWARM_MAX }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="结果">
                        <template #default="{ row }">
                            <span v-if="row.CRESULT == 'OK'">合格</span>
                            <span v-else-if="row.CRESULT == 'NG'" style="color:red;">不合格</span>
                            <span v-else>不校验</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="录入图片">
                        <template #default="{ row }">
                            <el-button type="text" @click="getImage(row)">
                                {{ row.FileLists.length == 0 ? 0 : row.FileLists.length }}张图片
                            </el-button>
                        </template>
                    </vxe-column>
                </vxe-table>
            </div>
        </vxe-modal>
        <!-- 可修改点检详情弹窗 -->
        <vxe-modal title="设备点检项目详情" v-model="showModal1" width="1200">
            <vxe-table border show-overflow auto-resize height="450" :column-config="{ resizable: true }"
                :edit-config="{ trigger: 'dblclick', mode: 'cell' }" :data="modalTable">
                <vxe-column sortable type="seq" title="序号" width="60"></vxe-column>
                <vxe-column sortable title="项目名称">
                    <template #default="{ row }">
                        <span :style="{
                            color: row.CRESULT === 'NG' ? 'red' : ''
                        }">{{ row.CITEM_NAME }}</span>
                    </template>
                </vxe-column>
                <vxe-column field="CINPUT_VALUE" title="录入值" :edit-render="{ autofocus: '.vxe-input--inner' }">
                    <template #edit="{ row }">
                        <vxe-input v-model="row.CINPUT_VALUE" type="text"></vxe-input>
                    </template>
                </vxe-column>
                <vxe-column sortable title="单位">
                    <template #default="{ row }">
                        <span :style="{
                            color: row.CRESULT === 'NG' ? 'red' : ''
                        }">{{ row.CUNIT }}</span>
                    </template>
                </vxe-column>
                <vxe-column sortable title="标准值">
                    <template #default="{ row }">
                        <span :style="{
                            color: row.CRESULT === 'NG' ? 'red' : ''
                        }">{{ row.CSTANDARD_VALUE }}</span>
                    </template>
                </vxe-column>
                <vxe-column sortable title="标准值下限">
                    <template #default="{ row }">
                        <span :style="{
                            color: row.CRESULT === 'NG' ? 'red' : ''
                        }">{{
                            row.CALARM_MIN == -9999 ? '' : row.CALARM_MIN
                        }}</span>
                    </template>
                </vxe-column>
                <vxe-column sortable title="标准值上限">
                    <template #default="{ row }">
                        <span :style="{
                            color: row.CRESULT === 'NG' ? 'red' : ''
                        }">{{
                            row.CALARM_MAX == 9999 ? '' : row.CALARM_MAX
                        }}</span>
                    </template>
                </vxe-column>
                <vxe-column sortable title="预警值下限">
                    <template #default="{ row }">
                        <span :style="{
                            color: row.CRESULT === 'NG' ? 'red' : ''
                        }">{{
                            row.CWARM_MIN == -9999 ? '' : row.CWARM_MIN
                        }}</span>
                    </template>
                </vxe-column>
                <vxe-column sortable title="预警值上限">
                    <template #default="{ row }">
                        <span :style="{
                            color: row.CRESULT === 'NG' ? 'red' : ''
                        }">{{
                            row.CWARM_MAX == 9999 ? '' : row.CWARM_MAX
                        }}</span>
                    </template>
                </vxe-column>

                <vxe-column sortable title="结果">
                    <template #default="{ row }">
                        <span v-if="row.CRESULT == 'OK'">合格</span>
                        <span v-else-if="row.CRESULT == 'NG'" style="color: red">不合格</span>
                        <span v-else>不校验</span>
                    </template>
                </vxe-column>
                <vxe-column sortable title="录入图片">
                    <template #default="{ row }">
                        <el-button type="text" @click="getImage(row)">
                            {{
                                row.FileLists.length == 0
                                    ? 0
                                    : row.FileLists.length
                            }}张图片</el-button>
                    </template>
                </vxe-column>
            </vxe-table>
            <div style="margin-top:20px; display: flex; justify-content: flex-end; align-items: center;">
                <span>点检人：</span>
                <el-input v-model="Inspection" style="width:250px;margin-right: 10px;"></el-input>
                <span>生产确认人：</span>
                <el-input v-model="Production" style="width:250px;margin-right: 10px;"></el-input>
                <span>品质确认人：</span>
                <el-input v-model="ConfirmQuality" style="width:250px;margin-right: 10px;"></el-input>
                <el-button type="primary" @click="Updata">
                    确定
                </el-button>
            </div>

        </vxe-modal>

        <!-- 图片预览弹窗 -->
        <vxe-modal title="查看图片详情" v-model="showImgeModal" width="600" height="350">
            <template #default>
                <div style="display:flex;">
                    <el-image v-for="(url, index) in imageValue" :key="index" :src="url"
                        style="width: 250px; margin-right:10px; height:200px;" :preview-src-list="imageValue">
                    </el-image>
                </div>
            </template>
        </vxe-modal>
    </div>
</template>
<script>
import { flatMapDeep, update } from "lodash-es";
import { GetLogDINFO, PostInspectionDatas, EditInfo } from "./Api";
import moment from "moment";
export default {
    name: "EquipCheckDetails",
    props: {
        currentEqmInfo: {
            type: Object,
            default: () => {
                return {};
            },
        },
        pageInfo: {
            type: Object,
            default: () => {
                return {};
            },
        },
        dialogTableData: {
            type: Array,
            default: () => {
                return [];
            },
        },
        update: {
            type: Boolean,
            default: () => {
                return {};
            },
        },
    },
    data() {
        return {

            dialogLoading: false,
            CHID: null, //点检任务CID
            Inspection: null, //点检人
            Production: null, //生产确认人
            ConfirmQuality: null, //品质确认人
            condition: "",
            loading: true, //表格加载中
            loading1: false, //表格加载中
            showEdit: false,
            show: false,
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
            showEdit1: false, //产品弹窗
            keyword: "", //关键字
            // 添加日期选择器配置
            pickerOptions: {
                shortcuts: [{
                    text: '最近一周',
                    onClick(picker) {
                        const end = new Date();
                        const start = new Date();
                        start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
                        picker.$emit('pick', [start, end]);
                    }
                }, {
                    text: '最近一个月',
                    onClick(picker) {
                        const end = new Date();
                        const start = new Date();
                        start.setMonth(start.getMonth() - 1);
                        picker.$emit('pick', [start, end]);
                    }
                }]
            },
            detailsDialogVisible: false,
            showModal1: false,
            showImgeModal: false,
            modalTable: [],
            // 添加弹窗查询表单数据
            dialogSearchForm: {
                dateRange: null
            },
            dataValue: [moment().subtract(7, "days").format("YYYY-MM-DD"), moment().format('YYYY-MM-DD')],
        };
    },
    created() {
        this.init();
    },
    mounted() {
    },
    computed: {
    },
    methods: {
        Updata() {
            let data = []
            this.modalTable.forEach((item) => {
                data.push({
                    CID: item.CID,
                    CINPUT_VALUE: item.CINPUT_VALUE,
                    CHID: this.CHID,
                    Inspection: this.Inspection,
                    Production: this.Production,
                    ConfirmQuality: this.ConfirmQuality,
                })
            })
            // console.log('data1111', data)
            // return
            EditInfo(data).then((res) => {
                if (res.code === 200) {
                    this.modalTable = res.data.Datas || []
                    // this.detailsDialogVisible = true;
                    this.showModal1 = false
                    this.$message.success(res.msg || '修改成功')
                    // this.showEdit=true
                } else {
                    this.$message.error(res.msg || '修改失败')
                }
            })
            this.isEditable = true

        },
        getImage(row) {

            this.showImgeModal = true
            this.imageValue = row.FileLists.map(item => {
                return item.CFILE_BASE64
            })

        },

        // 处理查看详情
        async details(row) {
            try {
                this.CHID = row.InspectionId
                this.Inspection = row.Inspection ? row.Inspection.split("-")[0].trim() : "";
                this.Production = row.Production ? row.Production.split("-")[0].trim() : "";
                this.ConfirmQuality = row.ConfirmQuality ? row.ConfirmQuality.split("-")[0].trim() : "";
                const res = await GetLogDINFO({ HID: row.InspectionId });
                if (res.code === 200) {
                    this.modalTable = res.data.Datas || [];

                    if (this.update == true) {
                        this.showModal1 = true
                    } else { this.detailsDialogVisible = true; }
                } else {
                    this.$message.error(res.msg || '获取详情失败');
                }
            } catch (error) {
                console.error('获取详情失败:', error);
                this.$message.error('获取详情失败');
            }
        },

        // 行样式判断
        rowClassName(row, index) {
            if (row.row.Minute == '1' && (row.row.CTASK_STATUS_ZH == '待执行' || row.row.CTASK_STATUS_ZH == '未执行')) {
                console.log('red-row', row, index)
                return 'red-row'
            }
        },

        // 处理弹窗查询
        async handleDialogSearch() {
            if (!this.dialogSearchForm.dateRange || this.dialogSearchForm.dateRange.length !== 2) {
                this.$message.warning('请选择时间范围');
                return;
            }

            const [start, end] = this.dialogSearchForm.dateRange;
            this.pageInfo.StartTime = start;
            this.pageInfo.EndTime = end;
            this.pageInfo.PageIndex = 1;
            await this.loadDialogData();
        },
        // 加载弹窗数据
        async loadDialogData() {
            try {
                const params = {
                    EqmNo: this.currentEqmInfo.EqmNo,// 设备编码(工作中心编码)
                    TemNo: this.currentEqmInfo.TemNo,// 点检模板编码
                    startTime: this.dataValue[0] || '',//查询开始时间
                    EndTime: this.dataValue[1] || '',//查询结束时间
                };
                const res = await PostInspectionDatas(params);
                if (res.code === 200) {
                    this.dialogTableData = res.data.Datas || [];
                    this.total = res.data.Total || 0;
                }
            } catch (error) {
                console.error('获取日志数据失败:', error);
                this.$message.error('获取数据失败');
            } finally {
                this.dialogLoading = false;
            }
        },
        init() {
            // 设置默认时间范围为最近一周
            const end = new Date();
            const start = new Date();
            start.setDate(start.getDate() - 7);
            this.dialogSearchForm.dateRange = [start, end];
        }
    },
};
</script>

<style lang="scss" scoped>
:deep(.el-date-editor.el-input) {
    width: 360px;

    .el-range__icon {
        color: #909399;
    }

    .el-range-separator {
        padding: 0 8px;
        color: #909399;
    }

    .el-range-input {
        color: #606266;

        &::placeholder {
            color: #c0c4cc;
        }
    }
}

:deep(.vxe-modal--wrapper) {
    .vxe-modal--box {
        border-radius: 6px;
        box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);

        .vxe-modal--header {
            background-color: #fff;
            padding: 16px 20px;
            border-bottom: 1px solid #ebeef5;

            .vxe-modal--title {
                font-size: 16px;
                font-weight: 500;
                color: #303133;
            }
        }

        .vxe-modal--body {
            padding: 0;
            background-color: #f5f7fa;
        }
    }
}

.modal-container {
    height: 100%;
    display: flex;
    flex-direction: column;
    background-color: #f6f8fa;

    .modal-header {
        padding: 16px 20px;
        background: #fff;
        border-radius: 8px;
        box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
        margin-bottom: 16px;

        .search-form {
            margin-bottom: 16px;
            display: flex;
            justify-content: flex-end;

            .el-form-item {
                margin-bottom: 0;
                margin-right: 16px;

                &:last-child {
                    margin-right: 0;
                }
            }

            :deep(.el-form-item__label) {
                color: #606266;
                font-weight: normal;
            }
        }

        .info-card {
            width: 100%;

            .info-row {
                display: flex;
                justify-content: space-between;
                background: #f8fafc;
                padding: 16px 24px;
                border-radius: 6px;
                border: 1px solid #e5e7eb;

                .info-item {
                    flex: 1;
                    display: flex;
                    align-items: center;
                    padding: 0 16px;

                    &:not(:last-child) {
                        border-right: 1px solid #e5e7eb;
                    }

                    .label {
                        color: #4b5563;
                        font-size: 14px;
                        font-weight: 500;
                        margin-right: 12px;
                        white-space: nowrap;
                    }

                    .value {
                        color: #111827;
                        font-size: 14px;
                        font-weight: 600;
                        flex: 1;
                        overflow: hidden;
                        text-overflow: ellipsis;
                        white-space: nowrap;
                    }
                }
            }
        }
    }

    .modal-body {
        flex: 1;
        background: #fff;
        border-radius: 8px;
        padding: 16px;
        box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
        margin-bottom: 16px;
        min-height: 0;
        display: flex;
        flex-direction: column;

        :deep(.vxe-table) {
            flex: 1;

            .el-tag {
                border-radius: 4px;
            }
        }
    }

    .modal-footer {
        padding: 12px 16px;
        background: #fff;
        border-radius: 8px;
        box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
        display: flex;
        justify-content: flex-end;
    }
}

// 日期选择器样式
:deep(.el-date-editor) {
    width: 360px;
}

:deep(.red-row) {
    color: red !important;
    background-color: #ffebeb !important;
}

.details-modal-container {
    padding: 16px;

    :deep(.vxe-table) {
        .vxe-body--row {
            .vxe-cell {
                display: flex;
                align-items: center;
                justify-content: center;
            }
        }
    }
}

.image-container {
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 16px;
    padding: 16px;

    .el-image {
        border-radius: 4px;
        box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
    }
}
</style>
