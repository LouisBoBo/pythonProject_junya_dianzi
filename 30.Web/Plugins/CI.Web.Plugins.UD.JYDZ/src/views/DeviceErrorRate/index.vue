<template>
    <div class="DeviceErrorRate">
        <vxe-form :data="formData" title-align="right" title-colon style="display: flex; flex-direction: row-reverse;">
            <!-- 日期 -->
            <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
                <template #default>
                    <el-date-picker style="width: 220px" size="mini" v-model="dataValue" value-format="yyyy-MM-dd"
                        type="daterange" start-placeholder="开始日期" end-placeholder="结束日期" :clearable="false"
                        align="right">
                    </el-date-picker>
                </template>
            </vxe-form-item>
            <!-- 类型 -->
            <vxe-form-item title="类型" field="CustCode" :item-render="{}">
                <template #default>
                    <el-radio-group v-model="type" @change="GetListByDataSetId">
                        <el-radio label="day">日故障率</el-radio>
                        <el-radio label="device">设备故障率</el-radio>
                        <el-radio label="workshop">车间故障率</el-radio>
                        <el-radio label="people">人员维修时间</el-radio>
                    </el-radio-group>
                </template>
            </vxe-form-item>
            <!-- 模版 -->
            <vxe-form-item title="关键字" field="CTYPE_NO" :item-render="{}">
                <template #default>
                    <el-input v-model="condition" size="mini"></el-input>
                </template>
            </vxe-form-item>


            <!-- 查询按钮 -->
            <vxe-form-item :item-render="{}">
                <template #default>
                    <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
                </template>
            </vxe-form-item>
        </vxe-form>

        <div style="display: flex; flex-direction: column; height: 100vh;">
            <div style="height: 50%; border: 1px solid #e8eaec;">
                <div id="main" style="width: 100%; height: 100%;"></div>
            </div>
            <div style="height: 50%; flex: 1; border: 1px solid #e8eaec;">
                <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
                    :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
                    <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
                    <vxe-column v-if="type === 'people'" field="RepairManAccount" title="维修人账号" fixed="left"
                        min-width="150"></vxe-column>
                    <vxe-column v-if="type === 'people'" field="EmployeeName" title="维修人" fixed="left"
                        min-width="150"></vxe-column>
                    <vxe-column v-if="type === 'people'" field="TotalRepairMinutes" title="维修总时长(min)" fixed="right"
                        min-width="150"></vxe-column>
                    <vxe-column v-if="type === 'people'" field="RepairDuration" title="维修总时长" fixed="right"
                        min-width="150"></vxe-column>
                    <vxe-column v-if="type != 'people'" field="CWC_NAME" fixed="left" min-width="150"
                        title="设备/车间/日期"></vxe-column>
                    <vxe-column v-if="type != 'people'" field="TimeRatioPercentage" fixed="right" min-width="150"
                        title="设备故障率(%)"></vxe-column>
                    <vxe-column v-if="type != 'people'" field="FormattedTimeDiff" fixed="right" min-width="150"
                        title="故障时长"></vxe-column>
                    <vxe-column fixed="right" min-width="150" title="操作">
                        <template #default="{ row }">
                            <el-button type="text" size="mini" @click="Details(row)">详情</el-button>
                        </template>
                    </vxe-column>
                </vxe-table>
            </div>

        </div>

        <!-- 详情弹窗 -->
        <vxe-modal v-model="showEdit" v-if="showEdit" width="1250" @close="cancel('form')" :title="templateName">
            <template #title>
                <span>维修详情</span>
            </template>
            <template #default>
                <vxe-table border ref="xTable1" show-overflow :data="details" resizable>
                    <vxe-column sortable type="seq" width="55" title="序号"></vxe-column>
                    <vxe-column sortable field="CREPAIR_CODE_JOIN" width="180" title="维修单号">
                        <template #default="{ row }">
                            <span style="color: red;" v-if="row.CIS_OVERTIME_ACCP == 1">
                                {{ row.CREPAIR_CODE_JOIN }}
                            </span>
                            <span v-else>
                                {{ row.CREPAIR_CODE_JOIN }}
                            </span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="REPAIR_TYPE" width="100" title="维修类型"></vxe-column>
                    <vxe-column sortable field="CSTATION_NAME" width="80" title="车间"></vxe-column>
                    <vxe-column sortable field="CWC_NAME" width="160" title="设备名称"></vxe-column>
                    <vxe-column sortable field="CWC_NO" width="160" title="设备编号"></vxe-column>
                    <vxe-column sortable field="CCLOSE_ISCLOSE" width="100" title="设备状态">
                        <template #default="{ row }">
                            <span v-if="row.CCLOSE_ISCLOSE === 'N'">
                                {{ "未停机" }}
                            </span>
                            <span style="color: red;" v-else-if="row.CCLOSE_ISCLOSE === 'Y'">
                                {{ `停机[${row.CSTOP_REASON == 1 ? '设备故障' : row.CSTOP_REASON == 2 ? '影响品质' : ""}]` }}
                            </span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CSTATUS_NAME" width="100" title="维修状态"></vxe-column>
                    <vxe-column sortable field="CCONFIRM_RESULT" width="100" title="维修确认">
                        <template #default="{ row }">
                            <span v-if="row.CCONFIRM_RESULT === 0">
                                {{ "未确认" }}
                            </span>
                            <span v-else-if="row.CCONFIRM_RESULT === 1">
                                {{ "已解决" }}
                            </span>
                            <span v-else-if="row.CCONFIRM_RESULT === 2">
                                {{ "未解决" }}
                            </span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CAPPLY_MAN_NAME" width="100" title="报修人"></vxe-column>
                    <vxe-column sortable field="CAPPLY_DATE" width="160" title="报修时间"></vxe-column>
                    <vxe-column sortable field="CIS_URGENT_ZH" width="70" title="紧急"></vxe-column>
                    <vxe-column sortable field="CIS_PRODUCT_ZH" width="100" title="影响生产"></vxe-column>
                    <vxe-column sortable field="CIS_OVERTIME_ACCP" width="100" title="接单超时">
                        <template #default="{ row }">
                            <span style="color:red" v-if="row.CIS_OVERTIME_ACCP == 1">
                                {{ "是" }}
                            </span>
                            <span v-else>
                                {{ "否" }}
                            </span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CTIMING_START" width="160" title="计时开始时间">
                    </vxe-column>
                    <vxe-column sortable field="CERROR_DESC" width="200" title="故障描述">
                    </vxe-column>
                    <vxe-column sortable field="CSTART_REPAIR_DATE" width="160" title="维修开始时间"></vxe-column>
                    <vxe-column sortable field="CEND_REPAIR_DATE" width="160" title="维修完成时间"></vxe-column>
                    <vxe-column sortable field="CIS_WAIT_MATERIAL" width="80" title="备料">
                        <template #default="{ row }">
                            <span v-if="row.CIS_WAIT_MATERIAL == 0">
                                {{ "不需要" }}
                            </span>
                            <span v-else-if="row.CIS_WAIT_MATERIAL == 1">
                                {{ "需要" }}
                            </span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CWAIT_MATERIAL_DATE" width="140" title="备料开始时间"></vxe-column>
                    <vxe-column sortable field="CMATERIAL_PREP_FINI_TIME" width="140" title="备料结束时间"></vxe-column>
                    <vxe-column sortable field="CACCEPT_MODE" width="100" title="派工方式">
                        <template #default="{ row }">
                            {{ row.CACCEPT_MODE == "1" ? "接单" : "指派" }}
                        </template>
                    </vxe-column>
                    <vxe-column sortable field="CASSIGNMENT_DATE" width="160" title="指派时间"></vxe-column>
                    <vxe-column sortable field="CASSIGNMENT_MAN_NAME" width="89" title="派工人"></vxe-column>
                    <!-- <vxe-column sortable field="CDEMAND_DATE" width="160" title="需求时间"></vxe-column> -->
                    <vxe-column sortable field="CREPAIR_MAN_PRE_NAME" width="120" title="指派维修人"></vxe-column>
                    <vxe-column sortable field="CREPAIR_MAN_NAME" width="89" title="维修人"></vxe-column>
                    <vxe-column sortable field="CTIMING_START1" width="200" title="维修总时长"> <template #default="{ row }">

                            <span v-if="row.CSTATUS_NAME == '驳回'">
                                {{ "已驳回" }}
                            </span>
                            <span v-else-if="row.CAPPLY_DATE === null">
                                {{ "未开始" }}
                            </span>
                            <span v-else>
                                {{
                                    row.CCONFIRM_RESULT != 1
                                        ? calculateDuration(
                                            row.CAPPLY_DATE,
                                            moment()
                                        )
                                        : calculateDuration(
                                            row.CAPPLY_DATE,
                                            row.CEND_REPAIR_DATE,
                                        )
                                }}
                            </span>
                        </template></vxe-column>

                    <vxe-column sortable field="CREPAIR_DESC" width="160" title="维修说明"></vxe-column>
                    <vxe-column sortable field="CREPAIR_MATERIAL" width="160" title="物料消耗"></vxe-column>
                    <vxe-column sortable field="CCLOSE_MAN_NAME" width="100" title="确认人"></vxe-column>
                    <vxe-column sortable field="CCLOSE_DATE" width="160" title="确认时间"></vxe-column>

                    <vxe-column sortable field="CSCORE" width="100" title="维修评分"></vxe-column>
                    <vxe-column sortable field="CREMARK" width="200" title="备注"></vxe-column>
                    <vxe-column sortable field="CEND_REPAIR_DATE1" width="120" title="维修时长">
                        <template #default="{ row }">
                            <span v-if="row.CSTATUS_NAME == '驳回'">
                                {{ "已驳回" }}
                            </span>
                            <span v-else>
                                {{
                                    row.CEND_REPAIR_DATE
                                        ? calculateDuration(
                                            row.CTIMING_START,
                                            row.CEND_REPAIR_DATE
                                        )
                                        : "维修中"
                                }}
                            </span>
                        </template>
                    </vxe-column>
                </vxe-table>
                <!-- 分页 -->
                <vxe-pager align="right" size="small" :total="Number(pageParams.totalResult)" :layouts="[
                    'Total',
                ]">
                </vxe-pager>
            </template>
        </vxe-modal>
    </div>

</template>
<script>
import {
    GetIpqcTemp,
    GetRecordDetails,
    GetListByDataSetId,
    GetRepairDetailsByIds,
} from "./Api";
import moment from "moment";
export default {
    name: "DeviceErrorRate",
    components: {},
    data() {
        return {
            moment: moment,
            condition: "",
            type: "day",
            loading: true, //表格加载中
            tableData: [], //表格数据
            details: [], //故障率详情
            columnData: [], //表格数据
            dataValue: [],
            dataValue1: [],
            particularsData: {},
            name: "", //搜索框
            title: "",
            showEdit: false,
            show: true,
            formData: {
                CTEMPLATE_NAME: "", // 
            },
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
            rowObj: {},
            CSHIFT: '',
            templateId: '',
            formworkOption: [],
            model: '',
            modelOption: ['汽车板', '非汽车板', '样板', '修理板', '叉板', '394', '396'],
            checkType: '',
            checkTypeOption: ['机检', '人工检', '首板', '批量板'],
            surfaceTreatment: '',
            surfaceTreatmentOption: ['沉金板', 'OSP板', '沉锡板', '喷锡板', '样板', '返工板'],
            datas1: null,
            templateName: '',
        };
    },

    created() {
        this.$nextTick(() => {
            // 手动将表格和工具栏进行关联
            // this.$refs.xTable.connect(this.$refs.xToolbar);
        });
        this.dataValue = [moment().subtract(7, 'days').format("YYYY-MM-DD"), moment().format("YYYY-MM-DD")];
        //获取当前年月
        this.dataValue1 = [moment().subtract(6, 'months').format("YYYY-MM"), moment().format("YYYY-MM")]
        // this.GetAllCodeReaders()
        this.GetListByDataSetId();
    },
    mounted() {
    },
    methods: {
        calculateDuration(date1, date2) {
            const startDate = moment(date1, "YYYY-MM-DD HH:mm:ss");
            const endDate = moment(date2, "YYYY-MM-DD HH:mm:ss");
            const diffYears = endDate.diff(startDate, "years");
            const diffMonths = endDate.diff(startDate, "months");
            const diffDays = endDate.diff(startDate, "days");
            const diffHours = endDate.diff(startDate, "hours");
            const diffMinutes = endDate.diff(startDate, "minutes");
            const diffSeconds = endDate.diff(startDate, "seconds");

            let years = 0;
            let months = 0;
            let days = 0;
            let hours = 0;
            let minutes = 0;
            let seconds = 0;

            // 调整月份和天数，因为moment.js的diff方法可能会返回负数
            if (diffYears > 0) {
                years = diffYears;
                months = diffMonths % 12;
                days = diffDays % 30; // 简化处理，实际月份天数可能不同
                hours = diffHours % 24;
                minutes = diffMinutes % 60;
                seconds = diffSeconds % 60;
            } else if (diffMonths > 0) {
                months = diffMonths;
                days = diffDays % 30; // 简化处理
                hours = diffHours % 24;
                minutes = diffMinutes % 60;
                seconds = diffSeconds % 60;
            } else if (diffDays > 0) {
                days = diffDays;
                hours = diffHours % 24;
                minutes = diffMinutes % 60;
                seconds = diffSeconds % 60;
            } else if (diffHours > 0) {
                hours = diffHours;
                minutes = diffMinutes % 60;
                seconds = diffSeconds % 60;
            } else if (diffMinutes > 0) {
                minutes = diffMinutes;
                seconds = diffSeconds % 60;
            } else {
                seconds = diffSeconds;
            }

            // 构建输出字符串
            let output = "";
            if (years > 0) {
                output += `${years}年`;
            }
            if (months > 0) {
                output += `${months}月`;
            }
            if (days > 0) {
                output += `${days}天`;
            }
            if (hours > 0) {
                output += `${hours}小时`;
            }
            if (minutes > 0) {
                output += `${minutes}分钟`;
            }
            if (seconds > 0) {
                output += `${seconds}秒`;
            }
            return output || "0秒";
        },
        //根据CID获取故障率详情
        Details(row) {
            const data = row.RepairIDs ? row.RepairIDs.split(',') : [];
            GetRepairDetailsByIds(data).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.details = res.data.Datas;
                    this.loading = false
                    if (this.details != null) {
                        this.showEdit = true
                    }
                    this.pageParams.totalResult = res.data.TotalRows;
                    console.log('this.showEdit', this.details);
                } else {
                    this.loading = false
                    this.$message.error('获取数据失败')
                }
            })

        },
        //获取设备故障率
        GetListByDataSetId() {
            let params = {
                Parameter: {
                    PageIndex: 1,
                    PageSize: 10,
                    startDt: this.dataValue[0],
                    endDt: this.dataValue[1],
                    type: this.type,
                    FilterValue: this.condition,
                },
                Id: "286076429418566"
            }
            if (this.type == 'people') {
                params.Id = '286760444616774'
            }
            GetListByDataSetId(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas;
                    this.loading = false
                    if (this.tableData != null) {
                        this.rowClick()
                    }
                    this.pageParams.totalResult = res.data.TotalRows;
                    // console.log('this.showEdit', this.showEdit);
                } else {
                    this.loading = false
                    this.$message.error('获取数据失败')
                }
            })
        },
        handleClick(row, columnItem) {
            this.templateName = row.CTEMPLATE_NAME
            let params = {
                classes: this.type,
                time: columnItem.title,
                templateName: this.templateName,
                CSHIFT: this.CSHIFT,
                startTime: this.dataValue[0],
                endTime: this.dataValue[1],
                model: this.model,
                checkType: this.checkType,
                surfaceTreatment: this.surfaceTreatment,
            }
            GetRecordDetails(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    // console.log(res);
                    this.datas1 = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows;
                    if (this.datas1 != null) {
                        this.showEdit = true
                    }
                    console.log('this.showEdit', this.showEdit);
                    // console.log('this.datas1', this.datas1);
                } else {
                    this.$message.error('获取数据失败')
                }
            })
        },
        //FQA模板
        GetIpqcTemp() {
            let params = {
                condition: this.formwork,
                number: 100
            }
            GetIpqcTemp(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    console.log(res);
                    this.formworkOption = res.data.Datas
                } else {
                    this.$message.error('获取数据失败')
                }
            })
        },
        edit(row) {
            this.title = "查看详情";
            let params = {
                id: row.CID,
                printType: row.CPRINT_TYPE,
            };
            GetPnlCodeDetail(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.particularsData = res.data.Datas;
                    this.tableData1 = res.data.Datas.CodeReadList; //表格数据
                    this.showEdit = true;
                } else {
                    this.$message.error(res.msg);
                }
            });
        },
        cancel() {
            this.tableData1 = [];
            this.particularsData = {};
            this.showEdit = false;
        },
        getTime(date) {
            if (date == null) {
                return;
            }
            var dateString = new Date(date);
            // 注意js里面的getMonth是从0开始的
            let Y = dateString.getFullYear();
            let M =
                dateString.getMonth() + 1 < 10
                    ? "0" + (dateString.getMonth() + 1)
                    : dateString.getMonth() + 1;
            let D =
                dateString.getDate() < 10
                    ? "0" + dateString.getDate()
                    : dateString.getDate();
            let FormattedDateTime = Y + "-" + M + "-" + D;
            return FormattedDateTime;
        },
        rowClick(row) {
            console.log(row);
            let xData = [];
            let Ydata = [];
            let legData = '';
            if (this.type == 'people') {
                this.tableData.forEach(item => {
                    xData.push(item.EmployeeName)
                    Ydata.push(item.TotalRepairMinutes)
                    legData = '人员维修时间(min)统计'
                })
            } else {
                this.tableData.forEach(item => {
                    xData.push(item.CWC_NAME)
                    Ydata.push(item.TimeRatioPercentage)
                    if (this.type == 'device') {
                        legData = '设备故障率'
                    } else if (this.type == 'workshop') {
                        legData = '车间故障率'
                    } else if (this.type == 'day') {
                        legData = '日故障率'
                    }
                })
            }
            console.log('666666', xData, Ydata, legData);
            this.initChart(xData, Ydata, legData, this.type);
        },
        initChart(xdata, Ydata, legData, type) {
            let chartDom = document.getElementById("main");
            let myChart = this.$echarts.init(chartDom);//打包
            // let myChart = echarts.init(chartDom);//调试
            let option;
            option = {
                title: {
                    text: legData + "图表",
                    left: "center",
                    top: "6%",
                },
                grid: {
                    left: "3%",
                    right: "4%",
                    bottom: "3%",
                    top: "20%",
                    containLabel: true,
                },
                tooltip: {
                    trigger: "item",
                },
                xAxis: {
                    type: "category",
                    data: xdata,
                    axisLabel: {
                        rotate: 45, // 标签倾斜45度
                        // 通过interval设置为0来强制显示所有标签
                        interval: 0,
                        // 使用回调函数来逐字符分割标签
                        // formatter: function (value) {
                        //     return value.split("").join("\n");
                        // },
                        textStyle: {
                            fontSize: 16, // 设置字体大小
                        },
                    },
                },
                yAxis: {
                    type: "value",
                },
                series: [
                    {
                        name: legData,
                        type: "bar",
                        data: Ydata,
                        label: {
                            show: true, // 显示标签
                            position: "top", // 标签位置设置在柱子上方
                            formatter: function (params) {
                                if (type == 'people') {
                                    return params.value + 'min'; // 返回数值
                                }
                                else {
                                    return params.value + '%'; // 返回数值
                                }
                            },
                        },
                        emphasis: {
                            itemStyle: {
                                shadowBlur: 10,
                                shadowOffsetX: 0,
                                shadowColor: "rgba(0, 0, 0, 0.5)",
                            },
                        },
                    },
                ],
            };
            option && myChart.setOption(option);
        },
        getCUstomer() {
            GetCustomerAlDatas().then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.options = res.data.Datas;
                } else {
                    this.$message.error(res.data.Content);
                }

                this.loading = false;
            });
        },

        onSubmit() {
            this.loading = true;
            this.GetListByDataSetId();
        },
        //重置
        reset() {
            this.loading = true;
            this.GetRepairDetails_Day();
        },
        sumNum(list, field) {
            let count = 0
            list.forEach(item => {
                count += Number(item[field])
            })
            return count
        },
    },
};
</script>
<style lang="scss" scoped>
.DeviceErrorRate {
    .el-form-item__error {
        top: 55%;
    }

    .formItem {
        font-size: 16px;
        font-weight: bold;
        color: #000;
    }

    .tree_left {
        height: 300px;
        width: 400px;
        overflow-y: auto;
    }

    .tree_right {
        height: 400px;
        width: 300px;
        overflow-y: auto;
    }

    padding: 5px 10px 10px 10px;
    background: #fff;

    //用表格高度去撑起
    :deep(.vxe-table--body-wrapper) {
        height: calc(100vh - 290px);
    }

    .vxe-table--render-default .vxe-body--column>.vxe-cell {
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

/* 自定义底部单元格样式 */
.custom-footer-cell {
    font-weight: bold;
    background-color: #f5f7fa;
    color: #606266;
}
</style>
