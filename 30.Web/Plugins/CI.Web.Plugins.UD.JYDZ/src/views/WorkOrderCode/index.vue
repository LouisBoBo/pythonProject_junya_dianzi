<template>
    <div class="WorkOrderCode">
        <vxe-form :data="formData" title-align="right" title-colon>
            <vxe-form-item title="日期" field="CTYPE_NO" :item-render="{}">
                <template #default="{ data }">
                    <el-date-picker style="width:220px" size="mini" v-model="dataValue" value-format="yyyy-MM-dd"
                        type="daterange" start-placeholder="开始日期" end-placeholder="结束日期" :clearable="true"
                        align="right">
                    </el-date-picker>
                </template>
            </vxe-form-item>
            <vxe-form-item title="类型" field="CodeType" :item-render="{}">
                <template #default="{ data }">
                    <el-select v-model="data.CodeType" size='mini' clearable filterable placeholder="请选择类型">
                        <el-option v-for="item in typeOptions" :key="item.value" :label="item.label"
                            :value="item.value">
                        </el-option>
                    </el-select>
                </template>
            </vxe-form-item>
            <vxe-form-item title="客户编号" field="CustCode" :item-render="{}">
                <template #default="{ data }">
                    <vxe-input v-model="data.CustCode" size='mini' placeholder="请输入客户编号" clearable></vxe-input>
                </template>
            </vxe-form-item>
            <vxe-form-item title="工单或产品型号" field="SearchKey" :item-render="{}">
                <template #default="{ data }">
                    <vxe-input v-model="data.SearchKey" size='mini' placeholder="请输入工单/型号" clearable></vxe-input>
                </template>
            </vxe-form-item>
            <vxe-form-item :item-render="{}">
                <template #default="{ data }">
                    <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
                </template>
            </vxe-form-item>
            <vxe-form-item :item-render="{}">
                <template #default="{ data }">
                    <vxe-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
                </template>
            </vxe-form-item>
            <!-- <vxe-form-item :item-render="{}" >
            <template #default="{ data }">
              <vxe-button status="primary" size="mini" @click="onShow">显示/隐藏图表</vxe-button>
            </template>
          </vxe-form-item> -->
        </vxe-form>
        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
            :row-config="{ isHover: true, isCurrent: true }" :data="tableData">
            <vxe-column type="seq" title="序号" width="80"></vxe-column>
            <vxe-column field="CUST_CODE" min-width="100" title="客户编号"></vxe-column>
            <vxe-column field="CORDER_NO" min-width="150" title="工单">
                <template #default="{ row }">
                    <!-- <el-button type="text" @click='edit(row)'>{{ row.CORDER_NO }}</el-button> -->
                    <span style="color: #409EFF;cursor: pointer;" @click="edit(row)">{{ row.CORDER_NO }}</span>
                </template>
            </vxe-column>
            <vxe-column field="CITEM_NO" min-width="140" title="产品型号"></vxe-column>
            <!-- <vxe-column field="CINSPECT_DATE" width='120' title="日期">

            <template #default="{ row }">
            {{ getTime(row.CINSPECT_DATE) }}
            </template>

        </vxe-column> -->

            <vxe-column field="CTYPE" width="100" title="类型">
                <template #default="{ row }">
                    {{typeOptions.find(item => item.value == row.CTYPE)?.label || row.CTYPE}}
                </template>
            </vxe-column>
            <vxe-column field="CQTY" min-width="100" title="pnl数">
            </vxe-column>
            <vxe-column field="CPRINT_QTY" min-width="100" title="打码数"></vxe-column>
            <vxe-column field="CVERIFY_QTY" min-width="100" title="验码数"> </vxe-column>
            <vxe-column field="CPRINT_RATE" min-width="100" title="打码率%">
            </vxe-column>
            <vxe-column field="CVERIFY_RATE" min-width="100" title="验码率%">
            </vxe-column>
            <vxe-column field="CSTATUS" min-width="100" title="状态">
                <template #default="{ row }">
                    <span :style="{ color: row.CSTATUS == '未完成' ? 'red' : '' }">
                        {{ row.CSTATUS }}
                    </span>
                </template>
            </vxe-column>
            <vxe-column field="CSTART_TIME" min-width="150" title="打码开始时间"></vxe-column>
            <vxe-column field="CEND_TIME" min-width="150" title="打码结束时间"></vxe-column>

            <vxe-column field="CUSE_TIMES" min-width="100" title="耗时m"></vxe-column>
            <vxe-column field="CAVG_TIMES" min-width="100" title="平均用时s"></vxe-column>
            <vxe-column field="" min-width="100" title="操作" fixed="right">
                <template #default="{ row }">
                    <el-button type="text" @click='edit1(row)'>读码追溯</el-button>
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

        <vxe-modal v-model="showEdit" width="90%" height="90%" @close="cancel('form')" showFooter show-zoom>
            <template #title>
                <span>{{ title }}</span>
            </template>

            <template #default>
                <vxe-table ref="xTable" border align="center" show-overflow keep-source resizable
                    :row-config="{ isHover: true, isCurrent: true }" :data="tableData1">
                    <vxe-column type="seq" title="序号" width="80"></vxe-column>
                    <vxe-column field="CDATETIME_CREATED" min-width="150" title="打码时间">
                        <!-- <template #default="{ row }">
          {{ getTime(row.CWORK_DAY) }}
        </template> -->
                    </vxe-column>
                    <vxe-column field="CSCAN_BARCODE" min-width="140" title="pnl码"></vxe-column>
                    <!-- <vxe-column field="CINSPECT_DATE" width='120' title="日期">

            <template #default="{ row }">
            {{ getTime(row.CINSPECT_DATE) }}
            </template>

        </vxe-column> -->

                    <vxe-column field="CVERIFY_TIME" min-width="150" title="验码时间">

                    </vxe-column>
                    <vxe-column field="CTYPE" min-width="100" title="类型">
                        <template #default="{ row }">
                            {{typeOptions.find(item => item.value == row.CTYPE)?.label || row.CTYPE}}
                        </template>
                    </vxe-column>
                    <vxe-column field="CMACHINE_NAME" min-width="100" title="打码机"></vxe-column>
                    <vxe-column field="CORDER_NO" min-width="150" title="工单"> </vxe-column>
                    <vxe-column field="CITEM_NO" min-width="120" title="产品型号">
                    </vxe-column>
                    <vxe-column v-if="particularsData.CTYPE == '03'" field="CTRANSFER_MODE" min-width="100"
                        title="转码方式">
                    </vxe-column>
                    <vxe-column v-if="particularsData.CTYPE == '03'" field="CFROM_ORDER_NO" min-width="150"
                        title="转自工单">
                    </vxe-column>
                    <vxe-column v-if="particularsData.CTYPE == '03'" field="CFROM_ITEM_NO" min-width="120" title="转自型号">
                    </vxe-column>

                </vxe-table>
            </template>
            <template #footer>
                <div style="text-align: right">
                    <el-button type="primary" @click="cancel('form')">关闭</el-button>
                    <!-- <el-button type="primary" v-if="title == '查看' ? false : true" @click="submitForm('form')">确定</el-button> -->
                </div>
            </template>
        </vxe-modal>
        <vxe-modal v-model="showEdit1" width="90%" height="90%" @close="cancel1('form')" showFooter show-zoom
            destroy-on-close>
            <template #title>
                <span>读码追溯</span>
            </template>

            <template #default>
                <ReadTrace :CORDER_NO="rowObj1.CORDER_NO"></ReadTrace>
            </template>
            <template #footer>
                <div style="text-align: right">
                    <el-button type="primary" @click="cancel1('form')">关闭</el-button>
                </div>
            </template>
        </vxe-modal>
    </div>
</template>
<script>
import {
    GetAllPrinters,
    StatPrintCodeByLot,
    GetPrintCodeListByLot,
} from "./Api";
import viewDetails from "@/components/viewDetails/index.vue";
import ReadTrace from "../ReadTrace/index.vue";
export default {
    name: "WorkOrderCode",
    components: {
        viewDetails,
        ReadTrace,
    },
    data() {
        return {
            condition: "",
            loading: true, //表格加载中
            tableData: [], //表格数据
            tableData1: [], //表格数据
            dataValue: [],
            particularsData: {},
            name: "", //搜索框
            title: "",
            showEdit: false,
            showEdit1: false,
            show: false,
            formData: {
                "CodeType": "", //pnl码类型：01：内层 02：开料 03：内转外
                "CustCode": "",//客户编号
                "SearchKey": "" //查询关键字
            },

            classOptions: [
                { value: "A", label: "A" },
                { value: "B", label: "B" },
            ],
            machineOptions: [],
            typeOptions: [
                { value: "01", label: "内层" },
                { value: "02", label: "开料" },
                { value: "03", label: "内转外" },
            ],
            transcodingOptions: [
                { value: 0, label: "全部" },
                { value: 1, label: "补码" },
                { value: 4, label: "转码" },
            ],
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
            rowObj: {},
            rowObj1: {},
        };
    },

    created() {
        this.$nextTick(() => {
            // 手动将表格和工具栏进行关联
            // this.$refs.xTable.connect(this.$refs.xToolbar);
        });
        this.dataValue = [this.getTime(new Date()), this.getTime(new Date())]
        // this.GetAllPrinters()
        this.StatPrintCodeByLot()
    },
    mounted() {
        // this.getCUstomer();
        // this.GetAll();
    },
    methods: {
        edit(row) {
            this.title = '查看详情'
            let params = {
                "orderNo": row.CORDER_NO,
                "codeType": row.CTYPE,
            }
            this.particularsData = row
            GetPrintCodeListByLot(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData1 = res.data.Datas //表格数据
                    this.showEdit = true
                } else {
                    this.$message.error(res.msg)
                }
            })
            // this.form = JSON.parse(JSON.stringify(row))
            // this.showEdit = true;
        },
        edit1(row) {
            this.rowObj1 = row
            this.showEdit1 = true
            // this.$router.push({ name: 'ReadTrace',query: { CORDER_NO: row.CORDER_NO}});
            // this.form = JSON.parse(JSON.stringify(row))
            // this.showEdit = true;
        },
        exportAllDataEvent() {
            if (this.formData.SearchKey == '' && !this.dataValue?.length) {
                //提示
                this.$message.error('请输入日期或工单')
            }
            if (!this.dataValue?.length) {
                this.dataValue = ['', '']
            }
            const params = {
                ...this.formData,
                "SDate": this.dataValue[0],
                "EDate": this.dataValue[1],
                PageIndex: 1,
                PageSize: this.pageParams.totalResult
            };
            StatPrintCodeByLot(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    if (res.data.Datas.CodeList.length) {
                        res.data.Datas.CodeList.forEach(element => {
                            element.CWORK_DAY = this.getTime(element.CWORK_DAY)
                        });
                        this.$refs.xTable.exportData({
                            filename: '工单打码报表',
                            type: 'xlsx',
                            isHeader: true,
                            isFooter: true,
                            data: res.data.Datas.CodeList,
                            columnFilterMethod: (row,) => {
                                if (row.$columnIndex == 0) {
                                    return false
                                }
                                return true
                            }
                        })
                    } else {
                        this.$message.error('暂无数据导出')
                    }

                } else {
                    this.$message.error(res.data.Content);
                }
                this.loading = false;
            });
        },
        cancel() {
            this.tableData1 = []
            this.particularsData = {}
            this.showEdit = false;
        },
        cancel1() {
            this.showEdit1 = false;
        },
        GetAllPrinters() {
            GetAllPrinters().then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.machineOptions = res.data.Datas
                } else {
                    this.$message.error(res.msg)
                }
            })
        },
        pageChange() {
            this.StatPrintCodeByLot();
        },
        getTime(date) {
            if (date == null) {
                return;
            }
            var dateString = new Date(date);
            // 注意js里面的getMonth是从0开始的
            let Y = dateString.getFullYear()
            let M = (dateString.getMonth() + 1) < 10 ? '0' + (dateString.getMonth() + 1) : (dateString.getMonth() + 1)
            let D = dateString.getDate() < 10 ? '0' + dateString.getDate() : dateString.getDate()
            let FormattedDateTime =
                Y +
                "-" +
                M +
                "-" +
                D
            return FormattedDateTime;
        },
        StatPrintCodeByLot() {
            if (this.formData.SearchKey == '' && !this.dataValue?.length) {
                //提示
                this.loading = false;
                this.$message.error('请输入日期或工单')
            }
            if (!this.dataValue?.length) {
                this.dataValue = ['', '']
            }
            const params = {
                ...this.formData,
                "SDate": this.dataValue[0],
                "EDate": this.dataValue[1],
                pageIndex: this.pageParams.currentPage,
                pageSize: this.pageParams.pageSize,
            };
            StatPrintCodeByLot(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas;
                    this.rowObj = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows;
                } else {
                    this.$message.error(res.data.Content);
                }

                this.loading = false;
            });
        },
        initChart(AddupQty, TransferQty) {
            let chartDom = document.getElementById('main');
            console.log(chartDom)
            let myChart = this.$echarts.init(chartDom);
            console.log(echarts)
            let option;
            option = {
                title: {
                    text: '打码数量',
                    left: 'center'
                },
                tooltip: {
                    trigger: 'item'
                },
                legend: {
                    // orient: 'vertical',
                    left: 'center',
                    top: '6%'
                    // data: ['转码', '补码']
                },
                series: [
                    {
                        name: '打码数量',
                        type: 'pie',
                        radius: '50%',
                        data: [
                            { value: AddupQty, name: '补码' },
                            { value: TransferQty, name: '转码' },

                        ],
                        label: {
                            show: true,
                            formatter: '{b}:{c}' // b表示name, c表示value
                        },
                        emphasis: {
                            itemStyle: {
                                shadowBlur: 10,
                                shadowOffsetX: 0,
                                shadowColor: 'rgba(0, 0, 0, 0.5)'
                            }
                        }
                    }
                ]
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
            this.StatPrintCodeByLot();
        },
        onShow() {
            this.show = !this.show;
            if (this.show) {
                this.$nextTick(() => {
                    this.initChart(this.rowObj.AddupQty, this.rowObj.TransferQty)
                })
            }
        },
        //重置
        reset() {

            this.loading = true;
            this.StatPrintCodeByLot();
        },

    },
};
</script>
<style lang="scss" scoped>
.WorkOrderCode {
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
        height: calc(100vh - 330px);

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
