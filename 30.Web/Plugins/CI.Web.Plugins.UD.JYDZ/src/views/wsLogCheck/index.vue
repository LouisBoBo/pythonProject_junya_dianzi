<template>
    <div class="wsLogCheck">
        <!-- 表头 -->
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="width:90%;display:flex">
                    <div style="display:flex;margin-right:20px; opacity:0">
                        <el-button type="success" size="mini" @click="adopt">通过</el-button>
                        <el-button type="danger" size="mini" @click="refuse">驳回</el-button>
                    </div>

                    <div style="display:flex;align-items:center;">
                        <span>车间：</span>
                        <el-select clearable filterable style="width: 70%" v-model="working" size="mini"
                            :filter-method="prodCode" @change="prodCode('')">
                            <el-option v-for="item in procedure" :key="item.CPARENT_WC_ID" :label="item.Name"
                                :value="item.CPARENT_WC_ID">
                            </el-option>
                        </el-select>
                    </div>
                    <!-- 模板下拉 -->
                    <div>
                        <span>模板：</span>
                        <el-select :filter-method="filterTemplate" filterable style="width: 70%" v-model="workingTemp"
                            size="mini" clearable placeholder="请选择模板">
                            <el-option v-for="item in templateValue" :key="item.CTEMPLATE_ID"
                                :label="item.CTEMPLATE_NAME" :value="item.CTEMPLATE_ID">
                            </el-option>
                        </el-select>
                    </div>
                    <div style="display:flex;align-items:center">
                        <span>设备：</span>
                        <el-select :filter-method="getDeviceDataByValue" filterable clearable style="width: 70%"
                            size="mini" @focus="GetDataByWc" v-model="device">
                            <el-option v-for="item in equipment" :key="item.CWC_ID" :label="item.CWC_NAME"
                                :value="item.CWC_ID">
                            </el-option>
                        </el-select>
                    </div>

                </div>
            </template>
            <template #tools>
                <div style="display:flex;">
                    <div style="margin-right: 20px;display:flex;align-items:center">
                        <span>时间：</span>
                        <el-date-picker style="width:85%;" size="mini" v-model="dataValue"
                            value-format="yyyy-MM-dd HH:mm:ss" type="datetimerange" align="right" :default-time="[
                                timeDate,
                                timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
                            ]">
                        </el-date-picker>
                    </div>
                    <div style="margin-right: 20px;display:flex;">
                        <el-button size="mini" type="primary" content="查询" icon="el-icon-search"
                            @click="queryButton"></el-button>
                        <el-button type="info" content="重置" @click="reset" size="mini"
                            icon="el-icon-refresh-right"></el-button>
                        <el-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</el-button>
                    </div>
                </div>
            </template>
        </vxe-toolbar>
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex;width:90%">
                    <div style="display:flex;margin-right:20px;">
                        <el-button type="success" size="mini" @click="adopt">通过</el-button>
                        <el-button type="danger" size="mini" @click="refuse">驳回</el-button>
                    </div>
                    <div style="display:flex;align-items:center;">
                        <span>产品：</span>
                        <el-select clearable :filter-method="getProductData" filterable style="width: 70%" size="mini"
                            v-model="produce">
                            <el-option v-for="item in product" :key="item.CITEM_NO" :label="item.CITEM_NO"
                                :value="item.CITEM_NO">
                            </el-option>
                        </el-select>
                    </div>
                    <div style="display:flex;align-items:center">
                        <span>工单：</span>
                        <el-select clearable :filter-method="getWorkOrder" filterable style="width: 70%" size="mini"
                            v-model="list">
                            <el-option v-for="item in workOrder" :key="item.CSCAN_BARCODE" :label="item.CSCAN_BARCODE"
                                :value="item.CSCAN_BARCODE">
                            </el-option>
                        </el-select>
                    </div>
                    <div style="display:flex;align-items:center;margin-right:20px">
                        <span>流程卡号：</span>
                        <el-select clearable :filter-method="getWorkCmo" filterable style="width:70%" size="mini"
                            v-model="listP">
                            <el-option v-for="item in workCmo" :key="item.CID" :label="item.CMO_LOT"
                                :value="item.CMO_LOT">
                            </el-option>
                        </el-select>
                    </div>
                </div>
            </template>
        </vxe-toolbar>
        <!-- 表单 -->
        <vxe-table border ref="xTable1" :export-config="{}" :data="tableData" :loading="loading" show-footer
            :footer-method="footerMethod" :edit-config="{ trigger: 'click', mode: 'row' }" resizable
            :row-config="{ isHover: true, isCurrent: true }" show-overflow>
            <vxe-column type="checkbox" width="60" align="center"></vxe-column>
            <vxe-column field="CPROCESS_NO" title="工序编码" width="120">
            </vxe-column>
            <vxe-column field="CPROCESS_NAME" title="工序" width="120">
            </vxe-column>
            <vxe-column field="CPARENT_WC_NAME" title="车间" width="120">
            </vxe-column>
            <!-- <vxe-column field="CTEMPLATE_NAME" title="模板名称" width="120"></vxe-column> -->
            <vxe-column field="CWC_NO" title="设备编码" width="120"></vxe-column>
            <vxe-column field="CWC_NAME" title="设备" width="120"></vxe-column>
            <vxe-column field="CITEM_NO" title="产品型号" width="120"></vxe-column>
            <vxe-column field="CSCAN_BARCODE" title="工单" width="120"></vxe-column>
            <vxe-column field="CMO_LOT" title="流程卡号" width="120"></vxe-column>
            <vxe-column field="CWORK_NUMBER" width="120" title="报工数量" show-overflow
                :edit-render="{ autofocus: '.vxe-input--inner' }">
                <template #edit="{ row }">
                    <vxe-input v-model="row.CWORK_NUMBER" type="text" disabled @input="updateFooterEvent"></vxe-input>
                </template>
            </vxe-column>
            <vxe-column field="CSTART_DISPLAY_NAME" width="120" title="开工作业员" show-overflow></vxe-column>
            <vxe-column field="CSTART_TIME" title="开工时间" show-overflow width="180">
                <template #default="{ row }">
                    <span>{{ getTime(row.CSTART_TIME) }}</span>
                </template>
            </vxe-column>
            <vxe-column field="CEND_DISPLAY_NAME" width="120" title="完工作业人" show-overflow></vxe-column>
            <vxe-column field="CEND_TIME" title="完工时间" show-overflow width="180">
                <template #default="{ row }">
                    <span>{{ getTime(row.CEND_TIME) }}</span>
                </template>
            </vxe-column>

            <!-- <vxe-column title="操作" show-overflow width="100" fixed="right">
                <template #default="{ row }">
                    <el-button type="text" @click="details(row)">项目详情</el-button>
                </template>
            </vxe-column> -->
        </vxe-table>
        <!-- 分页 -->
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
        <!-- 弹窗 -->
        <vxe-modal
            :title="`${rowObj.CITEM_NO ? rowObj.CITEM_NO : ''} --- ${rowObj.CMO_LOT ? rowObj.CMO_LOT : ''}--- ${rowObj.CPROCESS_NAME}--- ${rowObj.CWC_NAME}--- ${rowObj.CTEMPLATE_NAME}`"
            v-model="showModal" width="800">
            <template #default>
                <vxe-table show-overflow auto-resize height="400" :data="modalTable">
                    <vxe-column field="CSEQ" width="60" title="排序">
                    </vxe-column>
                    <vxe-column title="项目名称" field="CTEMPLATE_ITEM_NAME">
                    </vxe-column>
                    <vxe-column title="录入值" field="CINPUT_VALUE">
                    </vxe-column>
                    <vxe-column sortable title="标准值">
                        <template #default="{ row }">
                            <span>{{ row.CSTANDARD_VALUE }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="标准值范围">
                        <template #default="{ row }">
                            <span>{{ row.CSTANDARD_MIN_VALUE }}-{{ row.CSTANDARD_MAX_VALUE }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable title="预警值范围">
                        <template #default="{ row }">
                            <span>{{ row.CALARM_MIN_VALUE }}-{{ row.CALARM_MAX_VALUE }}</span>
                        </template>
                    </vxe-column>
                </vxe-table>
            </template>
        </vxe-modal>
        <!-- 审核弹窗 -->
        <vxe-modal v-model="editModal" v-if="editModal" width="700" :title="title">
            <template #default>
                <div>
                    <h3 style="color:#4d7a05;" v-if="title == '通过'"> 审核通过</h3>
                    <h3 style="color:#d9001b;" v-else> 审核驳回</h3>
                </div>
                <vxe-textarea v-model="explain" placeholder="请输入审核说明" size="medium" maxlength="600" showWordCount
                    resize="none" rows="10" cols="90"></vxe-textarea>
                <div style="text-align:right;margin-top:10px; margin-right:20px">
                    <vxe-button type="submit" status="primary" @click="submitForm" text-align="right"
                        :disabled="isDisabled">提交</vxe-button>
                    <vxe-button type="reset" @click="cancel" style="text-align:right">取消</vxe-button>
                </div>
            </template>
        </vxe-modal>

    </div>
</template>
<script>
import {
    GetWsLog,
    GetWsWc,
    GetDataByWc,
    GetWcTemplate,
    productCode,
    workOrder,
    GetWsLogItem,
    GetWcData,
    WsLogCheck,
    workCmo,
} from "./Api";
import moment from 'moment'
import debounce from 'lodash/debounce';

export default {
    name: "wsLogCheck",
    components: {},
    data() {
        return {
            isDisabled: false,
            explain: '',
            loading: false,
            listP: '',
            timer: "", //计时器
            working: '', // 工序
            device: '', //设备
            produce: '', //产品
            workCmo: [], //流程卡号
            linkageWord: '',
            list: "", //工单
            dataValue: [],
            tableData: [], // 中间表单
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            }, //分页
            procedure: [],
            templateValue: [],
            workingTemp: '', //模板下拉 
            equipment: [], //设备
            product: [], //产品
            workOrder: [], //工单
            showModal: false, //弹窗
            modalTable: [], //弹窗表格
            editModal: false,
            rowObj: {},
        };
    },
    computed: {
        timeDate() {
            let timeDate = new Date();
            let Y = timeDate.getFullYear();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate();
            console.log(H, M, D);
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;
            if (H >= 8 && H < 20) {
                return '08:00:00';
            } else {
                return '20:00:00';
            }
        },
    },
    created() {
        this.$nextTick(() => {
            // 手动将表格和工具栏进行关联
            this.$refs.xTable1.connect(this.$refs.xToolbar)
        })
        this.setTimeValue()
        this.GetLikeData()
        // this.GetWcTemplate(); //设备
        this.productCode(); //产品
        this.orderQuery();  //工单
        this.GetWsLog()
        this.cmoQuery()
    },
    mounted() { },
    methods: {

        // 流程卡号
        cmoQuery() {
            let params = {
                condition: "",
                number: 20,
            };
            workCmo(params).then((res) => {
                console.log(res)
                if (res.code == 200 && res.data.Success) {
                    this.workCmo = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        },

        getWorkCmo: debounce(function (val) {
            workCmo({
                condition: val,
                number: 20,
            }).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.workCmo = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            })
        }, 300),
        // 提交
        submitForm() {
            this.isDisabled = true
            const records = this.$refs.xTable1.getCheckboxRecords()
            if (this.title == '通过') {
                const selected = records.map(item => ({
                    CID: item.CID
                }))
                // console.log(selected);
                WsLogCheck({
                    CheckStatus: '1',
                    CheckRemark: this.explain, HidArr: selected
                }).then(res => {
                    if (res.code == 200 && res.data.Success) {
                        this.$message.success(res.data.Content)
                        this.queryButton()
                    } else {
                        this.$message.error(res.data.Content)
                    }
                    this.isDisabled = false
                    this.editModal = false
                    this.explain = ''
                })
            } else {
                if (this.explain == '') {
                    this.$message.info('请输入驳回理由')
                    this.isDisabled = false
                    return
                }
                const selected = records.map(item => ({
                    CID: item.CID
                }))
                WsLogCheck({
                    CheckStatus: '2',
                    CheckRemark: this.explain,
                    HidArr: selected
                }).then(res => {
                    if (res.code == 200 && res.data.Success) {
                        this.$message.success(res.data.Content)
                        this.queryButton()
                    } else {
                        this.$message.error(res.data.Content)
                    }
                    this.isDisabled = false
                    this.explain = ''
                    this.editModal = false
                })
            }
        },
        cancel() {
            this.editModal = false
        },
        // 通过
        adopt() {
            const records = this.$refs.xTable1.getCheckboxRecords()
            if (records.length == 0) {
                return this.$message.error('请选择模板类型')
            } else {
                this.editModal = true
                this.title = '通过'
            }
        },
        refuse() {
            const records = this.$refs.xTable1.getCheckboxRecords()
            if (records.length == 0) {
                return this.$message.error('请选择模板类型')
            } else {
                this.editModal = true
                this.title = '驳回'
            }
        },

        // 在值发生改变时更新表尾合计
        updateFooterEvent() {
            const $table = this.$refs.xTable1
            $table.updateFooter()
        },
        meanNum(list, field) {
            let count = 0
            list.forEach(item => {
                count += Number(item[field])
            })
            return count / list.length
        },
        sumNum(list, field) {
            console.log(list, field);
            let count = 0
            list.forEach(item => {
                count += Number(item[field])
            })
            return count
        },
        footerMethod({ columns, data }) {
            return [
                columns.map((column, columnIndex) => {
                    if (columnIndex === 1) {
                        return '和值'
                    }
                    if (['CWORK_NUMBER'].includes(column.property)) {
                        return this.sumNum(data, column.property)
                    }
                    return null
                })
            ]
        },

        exportAllDataEvent() {
            this.loading = true
            let params = {
                parentWcNo: this.working === '' ? '0' : this.working,  //工序
                wcId: this.device == '' ? 0 : this.device,  //
                itemNo: this.produce,
                templateId: this.workingTemp == '' ? '0' : this.workingTemp,
                cmoLot: this.listP,
                moNo: this.list,
                startDt: this.dataValue[0],
                endDt: this.dataValue[1],
                pageIndex: 1,
                pageSize: this.pageParams.totalResult
            }
            GetWsLog(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    res.data.Datas.forEach(item => {
                        if (item.CSTART_TIME === null) {
                            item.CSTART_TIME = ''
                        } else {
                            item.CSTART_TIME = moment(item.CSTART_TIME).format('YYYY-MM-DD HH:mm:ss')
                        }
                        if (item.CEND_TIME === null) {
                            item.CEND_TIME = ''
                        } else {
                            item.CEND_TIME = moment(item.CEND_TIME).format('YYYY-MM-DD HH:mm:ss')
                        }
                    }
                    )
                    this.$refs.xTable1.exportData({
                        columnFilterMethod: function (column, $columnIndex) {
                            return !(column.$columnIndex === 0)
                            // 0是复选框 不导出
                        },
                        filename: '生产记录确认',
                        type: 'xlsx',
                        isHeader: true,
                        isFooter: true,
                        data: res.data.Datas
                    })
                    this.loading = false
                } else {
                    this.$message.error(res.data.Content)
                }
                this.loading = false
            })

        },
        getTime(date) {
            if (date == null) {
                return;
            }
            var dateString = new Date(date); // 注意js里面的getMonth是从0开始的
            let H =
                dateString.getHours() < 10
                    ? "0" + dateString.getHours()
                    : dateString.getHours();
            let M =
                dateString.getMinutes() < 10
                    ? "0" + dateString.getMinutes()
                    : dateString.getMinutes();
            let S =
                dateString.getSeconds() < 10
                    ? "0" + dateString.getSeconds()
                    : dateString.getSeconds();
            let FormattedDateTime =
                dateString.getFullYear() +
                "-" +
                (dateString.getMonth() + 1) +
                "-" +
                dateString.getDate() +
                " " +
                H +
                ":" +
                M +
                ":" +
                S;
            return FormattedDateTime;
        },
        setTimeValue() {
            // 获取当前日期和时间
            let currentDate = moment();

            // 获取年、月、日、小时
            let Y = currentDate.year();
            let M = currentDate.month() + 1; // month() 返回的是从 0 开始的月份
            let D = currentDate.date();
            let H = currentDate.hour();

            // 格式化月份和日期
            M = M < 10 ? `0${M}` : M.toString();
            D = D < 10 ? `0${D}` : D.toString();

            // 判断时间点
            if (this.timeDate === '08:00:00') {
                this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
                this.dataValue[1] = `${Y}-${M}-${D} 20:00:00`;
            } else {
                // 使用 moment.js 来计算下一天的日期
                let nextDay = currentDate.clone().add(1, 'days');
                let nextDayMonth = nextDay.month() + 1;
                let nextDayDate = nextDay.date();

                // 格式化下一天的月份和日期
                nextDayMonth = nextDayMonth < 10 ? `0${nextDayMonth}` : nextDayMonth.toString();
                nextDayDate = nextDayDate < 10 ? `0${nextDayDate}` : nextDayDate.toString();

                this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
                this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 08:00:00`;
            }
        },

        prodCode: debounce(function (val) {
            let params = {
                condition: val,
                number: 50,
            }
            GetWsWc(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.procedure = res.data.Datas;
                    GetWcTemplate({
                        parentWcId: this.working,
                        contition: this.workingTemp
                    }).then(res => {
                        if (res.code == 200 && res.data.Success) {
                            this.templateValue = res.data.Datas
                        } else {
                            this.$message.error(res.data.Content)
                        }
                    })
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        }, 300),

        // 车间数据获取               
        GetLikeData() {
            let params = {
                condition: this.working,
                number: 50,
            };
            GetWsWc(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.procedure = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        },
        // 模板下拉  
        GetWcTemplate() {
            let params = {
                parentWcId: this.working,
                contition: this.workingTemp
            }
            GetWcTemplate(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.templateValue = res.data.Datas
                } else {
                    this.$message.error(res.data.Content)
                }
            })
        },

        filterTemplate: debounce(function (val) {
            let params = {
                parentWcId: this.working,
                contition: val
            }
            GetWcTemplate(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.templateValue = res.data.Datas
                } else {
                    this.$message.error(res.data.Content)
                }
            })
        }, 300),

        reset() {
            this.working = ''
            this.workingTemp = '' // 模板
            this.device = '' //设备
            this.templateValue = []
            this.equipment = []
            this.produce = '' //产品
            this.list = '' //工单
            this.setTimeValue()
            this.$set(this.dataValue)
            this.GetWsLog()

        },
        // 模糊搜索产品编码获取数据  itemNo=1093&number=20
        productCode() {
            let params = {
                condition: "",
                number: 20,
            };
            productCode(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.product = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        },
        // 模糊搜索获取工单数据  condition=000&number=20
        orderQuery() {
            let params = {
                condition: "",
                number: 20,
            };
            workOrder(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.workOrder = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        },
        // 查询按钮 
        queryButton() {
            this.loading = true
            this.pageParams.currentPage = 1
            this.GetWsLog()
        },
        GetWsLog() {
            let params = {
                parentWcNo: this.working === '' ? '0' : this.working,
                wcId: this.device === '' ? 0 : this.device,  //
                itemNo: this.produce,
                templateId: this.workingTemp == '' ? '0' : this.workingTemp,
                cmoLot: this.listP,
                moNo: this.list,
                startDt: this.dataValue[0],
                endDt: this.dataValue[1],
                pageIndex: this.pageParams.currentPage,
                pageSize: this.pageParams.pageSize
            }
            GetWsLog(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                    this.loading = false
                } else {
                    this.$message.error(res.data.Content)
                }
                this.loading = false
            })

        },
        // 设备下拉框
        GetDataByWc() {
            if (this.working.length === 0) return
            let params = {
                parentWcId: this.working,
                contition: this.device
            };
            GetDataByWc(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.equipment = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        },
        // 设备下拉框
        getDeviceDataByValue: debounce(function (val) {
            GetDataByWc({
                parentWcId: this.working,
                contition: val
            }).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.equipment = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        }, 300),

        getProductData: debounce(function (val) {
            productCode({
                condition: val,
                number: 20,
            }).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.product = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            });
        }, 300),


        getWorkOrder: debounce(function (val) {
            workOrder({
                condition: val,
                number: 20,
            }).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.workOrder = res.data.Datas;
                } else {
                    this.$message.error(res.message.msg);
                }
            })
        }, 300),
        //  分页
        pageChange(val) {
            console.log(val);
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize;
            this.GetWsLog();
        },
        // 项目详情 
        details(row) {
            this.rowObj = Object.assign({}, row)
            this.showModal = true
            GetWsLogItem({ wsId: row.CID }).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.modalTable = res.data.Datas
                    const red = this.modalTable.map(item => {
                        return item.CRESULT
                    })
                    console.log(red);
                } else {
                    this.$message.error('获取数据失败')
                }
            })

        },
    },
};
</script>
<style lang="scss">
.wsLogCheck {

    padding: 5px 10px 0px 10px;
    background: #fff;

    //  height: calc(100vh - 119px);
    .vxe-table--body-wrapper {
        height: calc(100vh - 355px);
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