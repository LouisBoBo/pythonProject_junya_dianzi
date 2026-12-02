<template>
    <!-- 生产记录统计 -->
    <div class="ProductionRecordStatistics">
        <div style="display: flex; height: calc(100vh - 138px  );">
            <div style="width: 38%;flex: 1;">
                <vxe-toolbar>
                    <template #tools>
                        <div style="display: flex; margin-bottom: 10px">
                            <div style="margin-top: 10px;text-align: right;">
                                <span>日期:</span>
                                <el-date-picker style="width:200px;margin-right: 10px;" size="mini" v-model="dataValue"
                                    :clearable="false" type="daterange" date-format="MMM DD, YYYY"
                                    value-format="yyyy-MM-dd" range-separator="至" start-placeholder="开始日期"
                                    end-placeholder="结束日期">
                                </el-date-picker>
                                <span>班次:</span>
                                <vxe-select size="mini" style="width: 55px;" transfer v-model="formData.CSHIFT"
                                    placeholder="班次">
                                    <vxe-option value="白班" label="白班"></vxe-option>
                                    <vxe-option value="晚班" label="晚班"></vxe-option>
                                </vxe-select>
                            </div>
                            <div style="margin-top: 10px;text-align: right;">
                                <span>关键字:</span>
                                <vxe-input clearable size="mini" style="width:100px; margin: 0 10px"
                                    v-model="formData.condition" @keyup.enter.native="onSubmit"
                                    placeholder="请输入关键字搜索"></vxe-input>
                                <vxe-button status="primary" size="mini" icon="el-icon-search"
                                    @click="onSubmit">查询</vxe-button>
                            </div>
                        </div>
                    </template>
                </vxe-toolbar>
                <vxe-table ref="xTable" border align="center" @current-change="currentChange" show-overflow keep-source
                    :loading="loading" resizable :row-config="{ isHover: true, isCurrent: true }" :data="tableData"
                    height="90%">
                    <vxe-column type="seq" title="序号" width="50"></vxe-column>
                    <vxe-column field="CWC_NAME" min-width="70" title="车间">
                    </vxe-column>
                    <vxe-column field="CPROCESS_NAME" min-width="100" title="工艺名称">
                    </vxe-column>
                    <vxe-column field="SumCount" min-width="70" title="检验次数">
                    </vxe-column>
                    <vxe-column field="CSHIFT" width="70" title="班次">
                    </vxe-column>
                </vxe-table>
                <!-- <vxe-pager style="margin-top: 20px;" align="right" size="small" @page-change="pageChange"
          :current-page.sync="pageParams.currentPage" :page-size.sync="pageParams.pageSize"
          :total="pageParams.totalResult" :layouts="[
                'PrevJump',
                'PrevPage',
                'JumpNumber',
                'NextPage',
                'NextJump',
                'Sizes',
                'FullJump',
                'Total',
              ]">
        </vxe-pager> -->
            </div>
            <div style="width:calc(62% - 15px) ;margin-left:15px; ">
                <vxe-toolbar>
                    <template #tools>
                        <div style="margin-bottom: 10px">
                            <span>关键字:</span>
                            <vxe-input clearable size="mini" style="width:150px; margin: 0 10px;margin-top: 10px"
                                v-model="condition" @keyup.enter.native="onSubmit" placeholder="请输入关键字搜索"></vxe-input>
                            <vxe-button status="primary" size="mini" icon="el-icon-search"
                                @click="onSubmit1">查询</vxe-button>
                        </div>
                    </template>
                </vxe-toolbar>
                <vxe-table ref="xTable1" border align="center" show-overflow keep-source :loading="loading1" resizable
                    :row-config="{ isHover: true, isCurrent: true }" :data="tableData1" height="90%">
                    <vxe-column type="seq" title="序号" fixed="left" width="50"></vxe-column>
                    <!-- <vxe-column sortable field="CTEMPLATE_NAME" title="模板名称" width="120">
            <template #default="{ row }">
              <el-button type="text" @click="details(row)">{{row.CTEMPLATE_NAME}}</el-button>
            </template>
          </vxe-column> -->
                    <vxe-column sortable field="CWC_NO" title="设备编码" width="120"></vxe-column>
                    <vxe-column sortable field="CWC_NAME" title="设备名称" width="120"></vxe-column>
                    <vxe-column sortable field="CustCode" title="客户代码" width="100"></vxe-column>
                    <vxe-column sortable field="CITEM_NO" title="产品型号" width="120"></vxe-column>
                    <!-- <vxe-column sortable field="CSCAN_BARCODE" title="工单" width="120"></vxe-column> -->
                    <vxe-column sortable field="CMO_LOT" title="流程卡号" width="120"></vxe-column>
                    <vxe-column sortable field="CWORK_NUMBER" width="100" title="报工数量" show-overflow
                        :edit-render="{ autofocus: '.vxe-input--inner' }">
                        <template #edit="{ row }">
                            <vxe-input v-model="row.CWORK_NUMBER" type="text" disabled
                                @input="updateFooterEvent"></vxe-input>
                        </template>
                    </vxe-column>

                    <vxe-column sortable field="CUNIT" title="单位" width="70"></vxe-column>

                    <vxe-column sortable field="CSTART_DISPLAY_NAME" width="120" title="开工作业员"
                        show-overflow></vxe-column>
                    <vxe-column sortable field="CSTART_TIME" title="开工时间" show-overflow width="180">
                        <!-- <template #default="{ row }">
              <span>{{ getTime(row.CSTART_TIME) }}</span>
            </template> -->
                    </vxe-column>

                    <vxe-column sortable="CEND_TIME" title="完工时间" show-overflow width="180">
                        <!-- <template #default="{ row }">
              <span>{{ getTime(row.CEND_TIME) }}</span>
            </template> -->
                    </vxe-column>
                </vxe-table>
                <!-- 分页 -->
                <vxe-pager align="right" size="small" @page-change="pageChange1"
                    :current-page.sync="pageParams1.currentPage" :page-size.sync="pageParams1.pageSize"
                    :total="pageParams1.totalResult" :layouts="[
                        'PrevJump',
                        'PrevPage',
                        'JumpNumber',
                        'NextPage',
                        'NextJump',
                        'Sizes',
                        'FullJump',
                        'Total',
                    ]"></vxe-pager>
            </div>
        </div>
        <vxe-modal
            :title="`${rowObj1.CITEM_NO ? rowObj1.CITEM_NO : ''} --- ${rowObj1.CMO_LOT ? rowObj1.CMO_LOT : ''}--- ${rowObj1.CPROCESS_NAME}--- ${rowObj1.CWC_NAME}--- ${rowObj1.CTEMPLATE_NAME}`"
            v-model="showModal" width="900">
            <template #default>
                <vxe-table show-overflow resizable border :row-config="{ isHover: true, isCurrent: true }" height="400"
                    :data="modalTable">
                    <vxe-column sortable field="CSEQ" width="80" title="排序">
                    </vxe-column>
                    <vxe-column sortable title="项目名称" field="CTEMPLATE_ITEM_NAME">
                    </vxe-column>
                    <vxe-column sortable title="录入值" field="CINPUT_VALUE">
                    </vxe-column>

                    <vxe-column sortable title="单位">
                        <template #default="{ row }">
                            <span>{{ row.CUNIT }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="标准值">
                        <template #default="{ row }">
                            <span>{{ row.CSTANDARD_VALUE }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="标准值范围">
                        <template #default="{ row }">
                            <span>{{ row.CSTANDARD_MAX_VALUE }}-{{ row.CSTANDARD_MIN_VALUE }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="预警值范围">
                        <template #default="{ row }">
                            <span>{{ row.CALARM_MAX_VALUE }}-{{ row.CALARM_MIN_VALUE }}</span>
                        </template>
                    </vxe-column>
                </vxe-table>
            </template>
        </vxe-modal>
    </div>
</template>
<script>
import {
    GetListById,
    GetWSLogMain,
    GetWSLogDtl,
    GetWsLogItem,
} from "./Api";
import moment from 'moment'
export default {
    name: "ProductionRecordStatistics",
    components: {
    },
    data() {
        return {
            condition: "",
            group: "报警",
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
            formData: {
                "condition": "", //打码机编号
                "CSHIFT": "", //打码机编号
            },

            machineOptions: [],
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
            pageParams1: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
            rowObj: {},
            rowObj1: {},
            showModal: false, //弹窗
            modalTable: [], //弹窗表格

        };
    },

    created() {
        this.$nextTick(() => {
            // 手动将表格和工具栏进行关联
            // this.$refs.xTable.connect(this.$refs.xToolbar);
        });
        this.dataValue = [moment().subtract(1, 'days').format('YYYY-MM-DD HH:mm:ss'), this.getTime(new Date())]
        this.GetListById()
        this.GetWSLogMain()
    },
    mounted() {
        // this.getCUstomer();
        // this.GetAll();
    },
    methods: {
        GetWSLogDtl(row) {
            const params = {
                "CSHIFT": row.CSHIFT,
                "CWC_ID": row.CID,
                'CPROCESS_ID': row.CPROCESSID,
                'condition': this.condition,
                "startTime": this.dataValue[0],
                "endTime": this.dataValue[1],
                pageIndex: this.pageParams1.currentPage,
                pageSize: this.pageParams1.pageSize,
            };
            this.loading1 = true;
            GetWSLogDtl(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.pageParams1.totalResult = res.data.TotalRows;
                    console.log('记录数：', res.data.TotalRows)
                    this.tableData1 = res.data.Datas //表格数据
                } else {
                    this.$message.error(res.msg || res.data.Content)
                }
                this.loading1 = false;
            })

        },
        // 项目详情 
        details(row) {
            this.rowObj1 = Object.assign({}, row)
            this.showModal = true
            GetWsLogItem({ wsId: row.CID }).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.modalTable = res.data.Datas
                    const red = this.modalTable.map(item => {
                        return item.CRESULT
                    })
                    console.log(red);
                } else {
                    this.$message.error(res.data.Content)
                }
            })

        },
        exportAllDataEvent() {
            const params = {
                'deviceid': this.formData.PrinterNo || 0,
                "startTime": this.dataValue[0],
                "endTime": this.dataValue[1],
                pageIndex: 1,
                pageSize: this.pageParams.totalResult
            };
            GetWSLogMain(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    if (res.data.Datas.CodeList.length) {
                        this.$refs.xTable.exportData({
                            filename: '读码报表',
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
        GetListById() {
            GetListById().then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.machineOptions = res.data.Datas
                } else {
                    this.$message.error(res.msg || res.data.Content)
                }
            })
        },

        pageChange() {
            this.GetWSLogMain();
        },
        pageChange1() {
            this.GetWSLogDtl(this.rowObj);
        },
        getTime(date) {
            if (date == null) {
                return;
            }
            var dateString = date
            // 注意js里面的getMonth是从0开始的
            let Y = dateString.getFullYear()
            let M = (dateString.getMonth() + 1) < 10 ? '0' + (dateString.getMonth() + 1) : (dateString.getMonth() + 1)
            let D = dateString.getDate() < 10 ? '0' + dateString.getDate() : dateString.getDate()
            let H = dateString.getHours() < 10 ? '0' + dateString.getHours() : dateString.getHours()
            let Min = dateString.getMinutes() < 10 ? '0' + dateString.getMinutes() : dateString.getMinutes()
            let S = dateString.getSeconds() < 10 ? '0' + dateString.getSeconds() : dateString.getSeconds()
            let FormattedDateTime =
                Y +
                "-" +
                M +
                "-" +
                D +
                " " +
                H +
                ":" +
                Min +
                ":" +
                S
            return FormattedDateTime;
        },
        tabClick() {

            this.GetWSLogMain();
        },
        GetWSLogMain() {
            const params = {
                'CSHIFT': this.formData.CSHIFT,
                'condition': this.formData.condition,
                "startTime": this.dataValue[0],
                "endTime": this.dataValue[1],
                // pageIndex: this.pageParams.currentPage,
                // pageSize: this.pageParams.pageSize,
            };
            this.pageParams1 = {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
                this.tableData1 = []
            this.tableData = []
            GetWSLogMain(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas;
                    if (res.data.Datas.length) {
                        this.rowObj = res.data.Datas[0]
                        this.GetWSLogDtl(res.data.Datas[0])
                    }
                    this.pageParams.totalResult = res.data.TotalRows;
                } else {
                    this.$message.error(res.data.Content);
                }
                this.loading = false;
            });
        },
        currentChange(row) {
            this.rowObj = row.row
            this.pageParams1 = {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
                this.GetWSLogDtl(row.row)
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
            this.GetWSLogMain();
        },
        onSubmit1() {
            this.pageParams1.currentPage = 1
            this.GetWSLogDtl(this.rowObj);
        },
        //重置
        reset() {
            this.loading = true;
            this.GetWSLogMain();
        },

    },
};
</script>
<style lang="scss" scoped>
.ProductionRecordStatistics {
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

    .vxe-toolbar {
        padding: 0;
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
