<template>
    <div class="main-container">
        <vxe-form title-align="right" title-colon>
            <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
                <template #default>
                    <el-date-picker
                        style="width: 220px" 
                        size="mini"
                        v-model="dataValue"
                        value-format="yyyy-MM-dd"
                        type="daterange"
                        start-placeholder="开始日期"
                        end-placeholder="结束日期"
                        :clearable="false"
                        align="right"
                    >
                    </el-date-picker>
                </template>
            </vxe-form-item>

            <vxe-form-item :item-render="{}">
                <template #default>
                    <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
                    <!--<vxe-button status="primary" type="text" @click="dayBefore">上一天</vxe-button>
                    <vxe-button status="primary" type="text" @click="dayAfter">下一天</vxe-button>-->
                </template>
            </vxe-form-item>
        </vxe-form>
        <div class="table-area">
            <vxe-table
                ref="xTable"
                border
                align="center"
                show-overflow
                keep-source
                :loading="loading"
                resizable
                height="100%"
                :row-config="{ isHover: true, isCurrent: true }"
                :data="tableData"
                :footer-method="footerMethod"
                show-footer
            >
                <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
                <vxe-column field="CWC_NAME" title="车间" width="120" fixed="left"></vxe-column>
                <vxe-column field="CDEVICE_QTY" title="设备数" width="100" fixed="left"></vxe-column>
                <vxe-colgroup title="白班">
                    <vxe-column field="CQTY" title="点检任务" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 0, 'all', [5])">{{ row.CQTY }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CINSPECT_QTY" title="已点检" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 0, 'state', [1, 3, 4])">{{ row.CINSPECT_QTY }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CNOT_INSPECT_QTY" title="未点检" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 0, 'state', [0, 2])">{{ row.CNOT_INSPECT_QTY }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CINSPECT_RATE" title="点检率" width="100">
                        <template #default="{ row }">
                            {{ row.CINSPECT_RATE ? `${row.CINSPECT_RATE}%` : '0%' }}
                        </template>
                    </vxe-column>
                    <vxe-column field="CSZ_CONFIRM_QTY" title="生产确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 0, 'produce', 1, [1, 3, 4])">{{
                                row.CSZ_CONFIRM_QTY
                            }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CNOT_SZ_CONFIRM_QTY" title="未确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 0, 'produce', 0, [1, 3, 4])">{{ row.CNOT_SZ_CONFIRM_QTY }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CSZ_CONFIRM_RATE" title="确认率" width="100">
                        <template #default="{ row }">
                            {{
                                row.CSZ_CONFIRM_RATE
                                    ? `${row.CSZ_CONFIRM_RATE}%`
                                    : '0%'
                            }}
                        </template>
                    </vxe-column>
                    <vxe-column field="CCNEED_PZ_CONFIRM_QTY" title="品质需确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 0, 'quality', 0, [1, 3, 4])">{{ row.CCNEED_PZ_CONFIRM_QTY }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CPZ_CONFIRM_QTY" title="品质已确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 0, 'quality', 1, [1, 3, 4])">{{
                                row.CPZ_CONFIRM_QTY
                            }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CNOT_PZ_CONFIRM_QTY" title="品质待确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 0, 'quality', 2, [1, 3, 4])">{{ row.CNOT_PZ_CONFIRM_QTY }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CPZ_CONFIRM_RATE" title="确认率" width="100">
                        <template #default="{ row }">
                            {{
                                row.CPZ_CONFIRM_RATE
                                    ? `${row.CPZ_CONFIRM_RATE}%`
                                    : '0%'
                            }}
                        </template>
                    </vxe-column>
                </vxe-colgroup>
                <vxe-colgroup title="晚班">
                    <vxe-column field="CQTY1" title="点检任务" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 1, 'all', [5])">{{ row.CQTY1 }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CINSPECT_QTY1" title="已点检" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 1, 'state', [1, 3, 4])">{{ row.CINSPECT_QTY1 }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CNOT_INSPECT_QTY1" title="未点检" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 1, 'state', [0, 2])">{{ row.CNOT_INSPECT_QTY1 }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CINSPECT_RATE1" title="点检率" width="100">
                        <template #default="{ row }">
                            {{
                                row.CINSPECT_RATE1 ? `${row.CINSPECT_RATE1}%` : '0%'
                            }}
                        </template>
                    </vxe-column>
                    <vxe-column field="CSZ_CONFIRM_QTY1" title="生产确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 1, 'produce', 1, [1, 3, 4])">{{
                                row.CSZ_CONFIRM_QTY1
                            }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CNOT_SZ_CONFIRM_QTY1" title="未确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 1, 'produce', 0, [1, 3, 4])">{{ row.CNOT_SZ_CONFIRM_QTY1 }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CSZ_CONFIRM_RATE1" title="确认率" width="100">
                        <template #default="{ row }">
                            {{
                                row.CSZ_CONFIRM_RATE1
                                    ? `${row.CSZ_CONFIRM_RATE1}%`
                                    : '0%'
                            }}
                        </template>
                    </vxe-column>
                    <vxe-column field="CCNEED_PZ_CONFIRM_QTY1" title="品质需确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 1, 'quality', 0, [1, 3, 4])">{{ row.CCNEED_PZ_CONFIRM_QTY1 }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CPZ_CONFIRM_QTY1" title="品质已确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 1, 'quality', 1, [1, 3, 4])">{{
                                row.CPZ_CONFIRM_QTY1
                            }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CNOT_PZ_CONFIRM_QTY1" title="品质待确认" width="100">
                        <template #default="{ row }">
                            <el-button type="text" @click="showDetail(row, 1, 'quality', 2, [1, 3, 4])">{{ row.CNOT_PZ_CONFIRM_QTY1 }}</el-button>
                        </template>
                    </vxe-column>
                    <vxe-column field="CPZ_CONFIRM_RATE1" title="确认率" width="100">
                        <template #default="{ row }">
                            {{
                                row.CPZ_CONFIRM_RATE1
                                    ? `${row.CPZ_CONFIRM_RATE1}%`
                                    : '0%'
                            }}
                        </template>
                    </vxe-column>
                </vxe-colgroup>
            </vxe-table>
        </div>

        <!-- 详情弹窗 -->
        <vxe-modal v-model="detailDialogVisible" width="90%" height="80%" :title="detailForm.workshop +
            ' ' +
            (detailForm.shift === 0 ? '白班' : '晚班') +
            detailForm.detailTitle
            " :mask-closable="false" :show-zoom="true" :show-footer="false" @close="handleDetailDialogClose">
            <div class="detail-container">
                <el-form :inline="true" class="detail-form">
                    <el-form-item label="日期">
                        <el-date-picker
                            v-model="detailForm.date"
                            size="mini"
                            style="width: 220px"
                            value-format="yyyy-MM-dd"
                            type="daterange"
                            :clearable="false"
                            start-placeholder="开始日期"
                            end-placeholder="结束日期"
                            @change="handleDetailSearch">
                        </el-date-picker>
                    </el-form-item>
                    <el-form-item label="班次">
                        <el-select v-model="detailForm.shift" placeholder="请选择班次" @change="handleDetailSearch"
                            size="mini" style="width: 120px">
                            <el-option label="白班" :value="0"></el-option>
                            <el-option label="晚班" :value="1"></el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item label="生产确认">
                        <el-select v-model="detailForm.isProduceconfirm" placeholder="请选择生产确认"
                            @change="handleDetailSearch" size="mini" style="width: 120px">
                            <el-option label="全部" :value="2"></el-option>
                            <el-option label="未确认" :value="0"></el-option>
                            <el-option label="已确认" :value="1"></el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item label="品质确认">
                        <el-select v-model="detailForm.isQualityconfirm" placeholder="请选择品质确认"
                            @change="handleDetailSearch" size="mini" style="width: 120px">
                            <el-option label="全部" :value="3"></el-option>
                            <el-option label="需确认" :value="0"></el-option>
                            <el-option label="已确认" :value="1"></el-option>
                            <el-option label="未确认" :value="2"></el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item>
                        <el-button type="primary" size="mini" @click="handleDetailSearch">查询</el-button>
                    </el-form-item>
                </el-form>
                <div class="table-container">
                    <vxe-table
                        border
                        show-overflow
                        keep-source
                        resizable
                        :loading="detailLoading"
                        height="100%"
                        :data="detailData"
                        :scroll-y="{ enabled: true, gt: 100 }"
                    >
                        <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
                        <vxe-column sortable field="EqmNo" title="设备编号" width="120"></vxe-column>
                        <vxe-column sortable field="EqmName" title="设备名称" width="150"></vxe-column>
                        <vxe-column sortable field="TemName" title="点检模板" width="200"></vxe-column>
                        <vxe-column sortable field="TaskType" title="任务类型" width="100"></vxe-column>
                        <vxe-column sortable field="TaskTag" title="任务" width="120"></vxe-column>
                        <vxe-column sortable field="CreatedTime" title="任务生成时间" width="150">
                            <template #default="{ row }">
                                <span>{{ getTime(row.CreatedTime) }}</span>
                            </template>
                        </vxe-column>
                        <vxe-column sortable field="dateTime" title="有效时间" width="200"></vxe-column>
                        <vxe-column sortable field="TaskState" title="状态" width="70">
                            <template #default="{ row }">
                                <span :style="{
                                    color:
                                        row.TaskState == '已执行'
                                            ? 'green'
                                            : row.TaskState == '超时'
                                                ? 'red'
                                                : row.TaskState == '待执行'
                                                    ? 'orange'
                                                    : ''
                                }">{{ row.TaskState }}</span>
                            </template>
                        </vxe-column>
                        <vxe-column sortable field="Inspection" title="点检信息" width="150">
                            <template #default="{ row }">
                                <span>{{ row.Inspection || '-' }}</span>
                            </template>
                        </vxe-column>
                        <vxe-column sortable field="Production" title="生产确认" width="150">
                            <template #default="{ row }">
                                <span>{{ row.Production || '-' }}</span>
                            </template>
                        </vxe-column>
                        <vxe-column sortable field="ConfirmQuality" title="品质确认" width="150">
                            <template #default="{ row }">
                                <span>{{ row.ConfirmQuality || '-' }}</span>
                            </template>
                        </vxe-column>
                        <vxe-column title="操作" width="60" fixed="right">
                            <template #default="{ row }">
                                <el-button type="text" @click="details(row)">详情</el-button>
                            </template>
                        </vxe-column>
                    </vxe-table>
                </div>
            </div>
        </vxe-modal>

        <!-- 设备点检项目详情弹窗 -->
        <vxe-modal title="设备点检项目详情" v-model="showModal2" width="1200">
            <vxe-table border show-overflow auto-resize height="450" :column-config="{ resizable: true }"
                :edit-config="{ trigger: 'dblclick', mode: 'cell' }" :data="modalTable">
                <vxe-column sortable type="seq" title="序号" width="60" fixed="left"></vxe-column>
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
import {
    ExecCountInspTaskPro,
    PostinspectionDetailDatas,
    GetLogDINFO,
    EditInfo,
} from './Api'
import moment from 'moment'
import EquipCheckDetails from '../../components/EquipCheckDetails/EquipCheckDetails.vue'
export default {
    name: 'PointCheckTaskStatistics',
    components: {
        EquipCheckDetails
    },
    data() {
        return {
            showModal2: false, //点检详情弹窗
            showImgeModal: false, //点检详情弹窗
            loading: true, //表格加载中
            tableData: [], //表格数据
            dataValue: [],
            detailDialogVisible: false,
            detailLoading: true,
            detailForm: {
                workshop: '',
                shift: null,
                date: [],
                detailTitle: '',
                state: [],
                isProduceconfirm: null,
                isQualityconfirm: null,
                wcNO: ''
            },
            detailData: [],
            modalTable: [], //点检详情
            showEdit: false,
            CHID: null,//点检任务id
            Inspection: null,//点检人
            Production: null,//生产确认人
            ConfirmQuality: null,//品质确认人

        }
    },

    created() {
        this.setTimeValue()
        this.StatPrintCodeByPrinter()
    },

    methods: {
        setTimeValue() {
            // 获取当前时间
            const H = moment().hour()

            // 判断时间点
            if (H >= 8 && H < 20) {
                this.dataValue = [moment().subtract(1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')]
            }
            else {
                this.dataValue = [moment().format('YYYY-MM-DD'), moment().subtract(-1, 'days').format('YYYY-MM-DD')]
            }
        },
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
                    this.showModal2 = false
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
        cancel() {
            this.modalTable = []
            //this.onSubmit()
            this.showEdit = false
        },

        // 处理查看详情
        details(row) {
            this.CHID = row.InspectionId
            this.Inspection = row.Inspection ? row.Inspection.split("--")[0].trim() : "";
            this.Production = row.Production ? row.Production.split("--")[0].trim() : "";
            this.ConfirmQuality = row.ConfirmQuality ? row.ConfirmQuality.split("-")[0].trim() : "";
            GetLogDINFO({ HID: row.InspectionId }).then((res) => {
                if (res.code === 200) {
                    this.modalTable = res.data.Datas || []
                    // this.detailsDialogVisible = true;
                    this.showModal2 = true
                    // this.showEdit=true
                } else {
                    this.$message.error(res.msg || '获取详情失败')
                }
            })
        },

        dayBefore() {
            this.dataValue = this.getPreviousDay(this.dataValue)
            this.StatPrintCodeByPrinter()
        },
        dayAfter() {
            this.dataValue = this.getNextDay(this.dataValue)
            this.StatPrintCodeByPrinter()
        },
        getPreviousDay(dateString) {
            const date = moment(dateString)
            const previousDay = date.subtract(1, 'days')
            return previousDay.format('YYYY-MM-DD')
        },
        getNextDay(dateString) {
            const date = moment(dateString)
            const nextDay = date.add(1, 'days')
            return nextDay.format('YYYY-MM-DD')
        },
        getTime(date) {
            if (date == null) {
                return
            }
            var dateString = new Date(date)
            let Y = dateString.getFullYear()
            let M =
                dateString.getMonth() + 1 < 10
                    ? '0' + (dateString.getMonth() + 1)
                    : dateString.getMonth() + 1
            let D =
                dateString.getDate() < 10
                    ? '0' + dateString.getDate()
                    : dateString.getDate()
            let FormattedDateTime = Y + '-' + M + '-' + D
            return FormattedDateTime
        },
        StatPrintCodeByPrinter() {
            if (moment(this.dataValue).isAfter(moment())) {
                this.dataValue = moment().format('YYYY-MM-DD')
                this.$message.error('日期不能大于今天')
                this.loading = false
                return
            }
            this.loading = true
            const params = {
                //dateTime: moment(this.dataValue).format('YYYY-MM-DD HH:mm:ss')
                startTime: this.dataValue[0],
                endTime: this.dataValue[1]
            }
            ExecCountInspTaskPro(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas
                } else {
                    this.$message.error(res.data.Content)
                }
                this.loading = false
            })
        },

        onSubmit() {
            this.loading = true
            this.StatPrintCodeByPrinter()
        },

        showDetail(row, workshopIndex, clickType, value, value2) {
            // 根据点击的数据设置查询条件
            this.detailForm = {
                workshop: row.CWC_NAME,
                shift: workshopIndex,
                date: this.dataValue,
                detailTitle: '',
                state: [1], // 默认全部
                isProduceconfirm: 2, // 默认全部
                isQualityconfirm: 3, // 默认全部
                wcNO: row.CWC_NO
            }

            // 根据点击类型设置对应参数
            switch (clickType) {
                case 'state':
                    this.detailForm.state = value
                    this.detailForm.detailTitle =
                        value[0] === 1 ? '已点检情况' : '未点检情况'
                    break
                case 'produce':
                    this.detailForm.state = value2
                    this.detailForm.isProduceconfirm = value
                    this.detailForm.detailTitle =
                        value[0] === 1 ? '生产已确认情况' : '生产未确认情况'
                    break
                case 'quality':
                    this.detailForm.isQualityconfirm = value
                    switch (value) {
                        case 0:
                            this.detailForm.state = value2
                            this.detailForm.detailTitle = '待品质确认情况'
                            break
                        case 1:
                            this.detailForm.state = value2
                            this.detailForm.detailTitle = '品质已确认情况'
                            break
                        case 2:
                            this.detailForm.state = value2
                            this.detailForm.detailTitle = '品质未确认情况'
                            break
                    }
                    break
                default:
                    this.detailForm.detailTitle = '点检任务情况'
                    this.detailForm.state = value
                    break
            }

            this.loadDetailData()
            this.detailDialogVisible = true
        },

        // 加载详情数据
        loadDetailData() {
            const params = {
                //time: this.detailForm.date,
                startDate: this.detailForm.date[0],
                endDate: this.detailForm.date[1],
                classes: this.detailForm.shift,
                state: this.detailForm.state,
                isProduceconfirm: this.detailForm.isProduceconfirm,
                isQualityconfirm: this.detailForm.isQualityconfirm,
                wcNO: this.detailForm.wcNO
            }

            this.detailLoading = true
            PostinspectionDetailDatas(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.detailData = res.data.Datas
                } else {
                    this.$message.error(res.data.Content)
                }
                this.detailLoading = false
            })
        },

        // 处理详情查询
        handleDetailSearch() {
            this.loadDetailData()
        },

        handleDetailDialogClose() {
            this.detailDialogVisible = false
            this.detailData = []
            // 重置表单
            this.detailForm = {
                workshop: '',
                shift: null,
                date: '',
                detailTitle: '',
                state: null,
                isProduceconfirm: null,
                isQualityconfirm: null,
                wcNO: ''
            }
        },
        footerMethod({ columns, data }) {
            const sums = {
                CWC_NAME: '合计',
                CDEVICE_QTY: 0,
                CQTY: 0,
                CINSPECT_QTY: 0,
                CNOT_INSPECT_QTY: 0,
                CSZ_CONFIRM_QTY: 0,
                CNOT_SZ_CONFIRM_QTY: 0,
                CCNEED_PZ_CONFIRM_QTY: 0,
                CPZ_CONFIRM_QTY: 0,
                CNOT_PZ_CONFIRM_QTY: 0,
                CQTY1: 0,
                CINSPECT_QTY1: 0,
                CNOT_INSPECT_QTY1: 0,
                CSZ_CONFIRM_QTY1: 0,
                CNOT_SZ_CONFIRM_QTY1: 0,
                CCNEED_PZ_CONFIRM_QTY1: 0,
                CPZ_CONFIRM_QTY1: 0,
                CNOT_PZ_CONFIRM_QTY1: 0
            }

            data.forEach((item) => {
                Object.keys(sums).forEach((key) => {
                    if (key !== 'CWC_NAME' && item[key] !== undefined) {
                        sums[key] += Number(item[key])
                    }
                })
            })

            // 计算合计行的确认率
            if (sums.CINSPECT_QTY > 0) {
                sums.CINSPECT_RATE =
                    ((sums.CINSPECT_QTY / sums.CQTY) * 100).toFixed(2) + '%'
            } else {
                sums.CINSPECT_RATE = '0%'
            }
            if (sums.CSZ_CONFIRM_QTY > 0) {
                sums.CSZ_CONFIRM_RATE =
                    ((sums.CSZ_CONFIRM_QTY / sums.CINSPECT_QTY) * 100).toFixed(
                        2
                    ) + '%'
            } else {
                sums.CSZ_CONFIRM_RATE = '0%'
            }
            if (sums.CPZ_CONFIRM_QTY > 0) {
                sums.CPZ_CONFIRM_RATE =
                    (
                        (sums.CPZ_CONFIRM_QTY / sums.CCNEED_PZ_CONFIRM_QTY) *
                        100
                    ).toFixed(2) + '%'
            } else {
                sums.CPZ_CONFIRM_RATE = '0%'
            }

            // 晚班确认率
            if (sums.CINSPECT_QTY1 > 0) {
                sums.CINSPECT_RATE1 =
                    ((sums.CINSPECT_QTY1 / sums.CQTY1) * 100).toFixed(2) + '%'
            } else {
                sums.CINSPECT_RATE1 = '0%'
            }
            if (sums.CSZ_CONFIRM_QTY1 > 0) {
                sums.CSZ_CONFIRM_RATE1 =
                    (
                        (sums.CSZ_CONFIRM_QTY1 / sums.CINSPECT_QTY1) *
                        100
                    ).toFixed(2) + '%'
            } else {
                sums.CSZ_CONFIRM_RATE1 = '0%'
            }
            if (sums.CPZ_CONFIRM_QTY1 > 0) {
                sums.CPZ_CONFIRM_RATE1 =
                    (
                        (sums.CPZ_CONFIRM_QTY1 / sums.CCNEED_PZ_CONFIRM_QTY1) *
                        100
                    ).toFixed(2) + '%'
            } else {
                sums.CPZ_CONFIRM_RATE1 = '0%'
            }

            return [
                [
                    '', // 序号列
                    sums.CWC_NAME, // 车间
                    sums.CDEVICE_QTY, // 设备数
                    sums.CQTY, // 白班-点检任务
                    sums.CINSPECT_QTY, // 白班-已点检
                    sums.CNOT_INSPECT_QTY, // 白班-未点检
                    sums.CINSPECT_RATE, // 白班-点检率
                    sums.CSZ_CONFIRM_QTY, // 白班-生产确认
                    sums.CNOT_SZ_CONFIRM_QTY, // 白班-未确认
                    sums.CSZ_CONFIRM_RATE, // 白班-确认率
                    sums.CCNEED_PZ_CONFIRM_QTY, // 白班-待品质确认
                    sums.CPZ_CONFIRM_QTY, // 白班-品质确认
                    sums.CNOT_PZ_CONFIRM_QTY, // 白班-品质未确认
                    sums.CPZ_CONFIRM_RATE, // 白班-品质确认率
                    sums.CQTY1, // 晚班-点检任务
                    sums.CINSPECT_QTY1, // 晚班-已点检
                    sums.CNOT_INSPECT_QTY1, // 晚班-未点检
                    sums.CINSPECT_RATE1, // 晚班-点检率
                    sums.CSZ_CONFIRM_QTY1, // 晚班-生产确认
                    sums.CNOT_SZ_CONFIRM_QTY1, // 晚班-未确认
                    sums.CSZ_CONFIRM_RATE1, // 晚班-确认率
                    sums.CCNEED_PZ_CONFIRM_QTY1, // 晚班-待品质确认
                    sums.CPZ_CONFIRM_QTY1, // 晚班-品质确认
                    sums.CNOT_PZ_CONFIRM_QTY1, // 晚班-品质未确认
                    sums.CPZ_CONFIRM_RATE1 // 晚班-品质确认率
                ]
            ]
        }
    }
}
</script>
<style lang="scss" scoped>
.main-container {
    display: flex;
    flex-direction: column;
    height: calc(100vh - 122px);
    padding: 0 10px;
    background: #fff;
    overflow: hidden;

    .table-area {
      flex: 1;
      min-height: 0;
      padding: 0 0 10px 0;
    }

    .dialog-title {
        font-size: 16px;
        font-weight: bold;
        color: #000;
    }

    // 弹窗内容样式
    .detail-container {
        height: 100%;
        display: flex;
        flex-direction: column;

        // .detail-form {
        //   flex: none;
        //   display: flex;
        //   justify-content: flex-end;
        //   margin-bottom: 10px;

        //   .el-form-item {
        //     margin-right: 10px;
        //     margin-bottom: 0;

        //     &:last-child {
        //       margin-right: 0;
        //     }
        //   }
        // }

        // // 弹窗表格样式
        // :deep(.vxe-table) {
        //   flex: 1;

        //   .vxe-table--main-wrapper {
        //     height: calc(100vh - 280px);
        //   }
        // }
    }

    .detail-form {
        flex-shrink: 0;
        /* 表单部分不收缩 */
    }

    .table-container {
        flex: 1;
        /* 表格容器自动填充剩余空间 */
        overflow: hidden;
        /* 防止内容溢出 */
    }

    :deep(.vxe-modal--header) {
        font-size: 16px;
        font-weight: bold;
        color: #000;
    }

    :deep(.vxe-modal--body) {
        padding: 10px 20px;
    }
}
</style>
