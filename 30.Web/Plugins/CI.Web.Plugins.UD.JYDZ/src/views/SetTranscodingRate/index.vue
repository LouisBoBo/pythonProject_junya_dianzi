<template>
    <div class="SetTranscodingRate">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
            </template>
            <template #tools>
                <div style="display: flex;flex-wrap: wrap">
                    <div style="margin-bottom: 10px;">
                        <span class="demonstration">日期: &nbsp;</span>
                        <el-date-picker style="width:280px" size="mini" v-model="dataValue" :clearable="false"
                            type="daterange" start-placeholder="开始日期" range-separator="至" end-placeholder="结束日期"
                            value-format="yyyy-MM-dd">
                        </el-date-picker>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">班次: &nbsp;</span>
                        <el-select size="mini" style="width: 120px" v-model="formData.ShiftNo" filterable
                            placeholder="请选择班次">
                            <el-option v-for="item in workingShift" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">转码机: &nbsp;</span>
                        <el-select size="mini" style="width: 120px;" v-model="formData.MachineNo" clearable filterable
                            placeholder="请选择转码机">
                            <el-option v-for="item in MachineNo" :key="item.CWC_NO" :label="item.CWC_NAME"
                                :value="item.CWC_NO">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">转码方式: &nbsp;</span>
                        <el-select size="mini" style="width: 120px;" v-model="formData.TransferMode" clearable filterable
                            placeholder="请选择转码方式">
                            <el-option v-for="item in TransferMode" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">客户代码: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入客户代码" clearable style="width: 120px;"
                            v-model="formData.CustCode"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">产品编号: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入产品编号" clearable style="width: 120px;"
                            v-model="formData.ItemNo"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">工单: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入工单" clearable style="width: 120px;"
                            v-model="formData.LotNo"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">pnl码: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入pnl码" clearable style="width: 120px;"
                            v-model="formData.PnlCode"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">周期: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入周期" clearable style="width: 120px;"
                            v-model="formData.CycleCode"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">条码: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入条码" clearable style="width: 120px;"
                            v-model="formData.Barcode"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">明码: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入明码" clearable style="width: 120px;"
                            v-model="formData.ClearCode"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">双面打印: &nbsp;</span>
                        <el-select size="mini" style="width: 120px;" v-model="formData.IsBoth" clearable filterable
                            placeholder="双面打印">
                            <el-option v-for="item in IsBoth" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">明码打印: &nbsp;</span>
                        <el-select size="mini" style="width: 120px;" v-model="formData.NeedClearNode" clearable filterable
                            placeholder="明码打印">
                            <el-option v-for="item in NeedClearNode" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">打印方式: &nbsp;</span>
                        <el-select size="mini" style="width: 120px;" v-model="formData.IsMakeUp" clearable filterable
                            placeholder="打印方式">
                            <el-option  label="正常打"
                                value="0">
                            </el-option>
                            <el-option  label="补打"
                                value="1">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">打印结果: &nbsp;</span>
                        <el-select size="mini" style="width: 120px;" v-model="formData.PrintResult" clearable filterable
                            placeholder="请选择设备">
                            <el-option v-for="item in PrintResult" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="display: flex;margin-bottom: 10px;">
                        <el-button type="primary" size="mini" @click="onSubmit">查询</el-button>
                    </div>
                </div>
            </template>
        </vxe-toolbar>

        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
            :row-config="{ isHover: true, isCurrent: true }" :data="tableData"
            :edit-config="{ trigger: 'click', mode: 'row' }">
            <vxe-column type="seq" title="序号" width="80"></vxe-column>
            <vxe-column field="CDATETIME_CREATED" title="转码时间" min-width="150">
                <!-- <template #default="{ row }">{{ moment(row.CDATETIME_CRE).format('YYYY-MM-DD') }}</template> -->
            </vxe-column>
            <vxe-column field="CSHIFT_NO" title="班次" min-width="80">
            </vxe-column>
            <vxe-column field="CBARCODE" title="条码" min-width="150">
            </vxe-column>
            <vxe-column field="CCLEAR_CODE" title="明码" min-width="150">
            </vxe-column>
            <vxe-column field="CCYCLE_CODE" title="周期" min-width="80">
            </vxe-column>
            <vxe-column field="CTYPE" title="类型" min-width="80">
            </vxe-column>
            <vxe-column field="CTRANSFER_MODE" title="转码方式" min-width="80">
            </vxe-column>
            <vxe-column field="CCUST_CODE" title="客户代码" min-width="80">
            </vxe-column>
            <vxe-column field="CLOT_ID" title="工单" min-width="140">
          
            </vxe-column>
            <vxe-column field="CPNL_CODE" title="pnl码" min-width="120">
            </vxe-column>
            <vxe-column field="CITEM_NO" title="产品型号" min-width="120">
            </vxe-column>
            <vxe-column field="CFACE_TYPE" title="打印面" min-width="80">
                <!-- <template #default="{ row }">{{ row.CFACE_TYPE == '1' ? '双面打' : '单面打' }}</template> -->
            </vxe-column>
            <vxe-column field="CIS_PRINT_BOTH" title="双面打印" min-width="80">
                <template #default="{ row }">{{ row.CIS_PRINT_BOTH == '1' ? '双面打' : '单面打' }}</template>
            </vxe-column>
            <vxe-column field="CNEED_CLEAR_CODE" title="明码打印" min-width="80">
                <template #default="{ row }">{{ row.CNEED_CLEAR_CODE == '1' ? '是' : '否' }}</template>
            </vxe-column>
            <vxe-column field="CIS_PRINT" title="打印结果" min-width="80">
                <template #default="{ row }">{{ row.CIS_PRINT == 'Y' ? '已打印' : '未打印' }}</template>
            </vxe-column>
            <vxe-column field="CMACHINE_NO" title="转码机" min-width="120">
            </vxe-column>
            <vxe-column field="CIS_MAKE_UP" title="打印方式" min-width="80">
                <template #default="{ row }">{{ row.CIS_MAKE_UP == '0' ? '正常打' : '补打' }}</template>
            </vxe-column>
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

    </div>
</template>
<script>
import { GetAllTransferCodePrinter,Search } from "./Api";
import * as XLSX from 'xlsx'
import { getLocalStorageStore } from '@/util/setStore'
import moment from 'moment'
import { t } from 'vxe-table';
export default {
    name: 'SetTranscodingRate',
    components: {
    },
    data() {
        return {
            moment,
            loading: false,//表格加载中
            tableData: [],//表格数据
            ProductNo: '',//搜索框
            showEdit: false,//新增或编辑弹窗
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
            fileList_XLSX: [],
            fileList1: [],
            columnData: [],
            date: moment().subtract(1, 'months'),
            ExeclTag: 1,

            formData: {
                "SDate": "",
                "EDate": "",
                "PageSize": 10,
                "PageIndex": 1,
                "ShiftNo": "",// 班别：A、B
                "MachineNo": "",//转码机
                "TransferMode": "",//转码方式 ByLot:工单转 ByPnl:pnl转
                "CustCode": "",//客户编号
                "ItemNo": "",//产品编号
                "LotNo": "",//工单号
                "PnlCode": "",//pnl码
                "CycleCode": "",//周期
                "Barcode": "",//条码
                "ClearCode": "",//明码
                "IsBoth": "",//1：双面打 0：单面打
                "NeedClearNode":"",//产品编号
                "IsMakeUp":"",//打印方式
                "PrintResult": ""//打印状态 Y:已打印 N：未打印
            },
            dataValue: [],
            deviceData: [],
            workingShift: [
                { value: 'A', label: 'A班' },
                { value: 'B', label: 'B班' },
            ],
            IsBoth: [
                { value: 1, label: '双面打' },
                { value: 0, label: '单面打' },
            ],
            PrintResult: [
                { value: 'Y', label: '已打印' },
                { value: 'N', label: '未打印' },
            ],
            
            NeedClearNode: [
                { value: 1, label: '需要' },
                { value: 0, label: '不需要' },
            ],
            TransferMode: [
                { value: 'ByLot', label: '工单转' },
                { value: 'ByPnl', label: 'pnl转' },
            ],
            MachineNo:[],
        }
    },
    computed: {

    },
    created() {
        this.$nextTick(() => {
            // 手动将表格和工具栏进行关联
            // this.$refs.xTable.connect(this.$refs.xToolbar);
        });
        this.GetAllTransferCodePrinter()
        this.dataValue = [moment().subtract(1,'days').format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')]
    },
    mounted() {
        // this.formData.date = [this.getTime(moment().subtract(1, 'month')), this.getTime(moment())];
        this.getAll()

    },
    methods: {
        getBase64(file) {
            return new Promise(function (resolve, reject) {
                let reader = new FileReader();
                let _result = "";
                reader.readAsDataURL(file);
                reader.onload = function () {
                    _result = reader.result;
                };
                reader.onerror = function (error) {
                    reject(error);
                };
                reader.onloadend = function () {
                    resolve(_result);
                };
            });
        },

        // 列表数据

        exportAllDataEvent() {
            let params = {
                // ItemNo:this.ProductNo,
                ExeclTag: this.ExeclTag,
                Year: moment(this.date).format('YYYY'),
                Month: moment(this.date).format('MM'),
                PageIndex: 1,
                PageSize: this.pageParams.totalResult
            }

            getAll(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.$refs.xTable.exportData({
                        filename: this.ExeclTag == 1 ? 'AP报表' : 'TP报表',
                        type: 'xlsx',
                        isHeader: true,
                        isFooter: true,
                        data: res.data.Datas
                    })
                }
            })

        },

        //查询
        onSubmit() {
            this.getAll()
        },
        getAll() {
            let params = {
                ...this.formData,
                "SDate": this.dataValue[0],
                "EDate": this.dataValue[1],
                PageIndex: this.pageParams.currentPage,
                PageSize: this.pageParams.pageSize
            }
            this.loading = true
            Search(params).then(res=>{
                if(res.code==200 && res.data.Success){
                    console.log('res',res);
                    this.tableData = res.data.Datas?.ResultList
                    this.pageParams.totalResult=res.data.TotalRows
                }else{
                    this.$message.error(res.data.msg || res.data.Content)
                }
                this.loading = false
            })
        },
        GetAllTransferCodePrinter(){
            GetAllTransferCodePrinter().then(res=>{
                console.log('res',res);
                if(res.code==200 && res.data.Success){
                    this.MachineNo = res.data.Datas
                }else{
                    this.$message.error(res.data.msg || res.data.Content)
                }
            })
        },
        //重置
        reset() {
            this.ExeclTag = 1;
            this.loading = true;
            this.pageParams.currentPage = 1
            this.pageParams.pageSize = 10
            this.getAll()
        },

        pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage
            this.pageParams.pageSize = val.pageSize
            this.getAll();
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
        footerMethod({ columns, data }) {
            let sum = 0;
            let sum1 = 0;
            let sum2 = 0;
            let sum3 = 0;
            data.forEach(item => {
                sum += +item.CTEMP_SUM;
                sum1 += +item.CKANBAN_OK;
                sum2 += +item.CNG_QTY;
                if (item.CEQUIPMENT_MODEL_NAME == '样品') {
                    sum3++
                }
            });
            let means = []
            let sums
            if (sum3) {
                means = ['', '', '合计', sum, sum1, sum2, '', '', '', '', '样品', sum3, '款']
            } else {
                means = ['', '', '合计', sum, sum1, sum2,]
            }
            sums = ['', '', '统计', this.formData.TOTAL_NAME,]
            return [means, sums,]
        },
        footerRowspanMethod({ _rowIndex, _columnIndex }) {
            if (_rowIndex === 1) {
                if (_columnIndex === 3) {
                    return { rowspan: 1, colspan: 3 }
                }
            }
        },
    }
}
</script>
<style lang="scss">
.SetTranscodingRate {
    padding: 5px 10px 0px 10px;
    background: #fff;
    height: calc(100vh - 130px);

    .vxe-table--body-wrapper {
        height: calc(100vh - 295px);
    }

    .el-form-item__error {
        color: #F56C6C;
        font-size: 12px;
        line-height: 1;
        padding-top: 4px;
        position: absolute;
        top: 70%;
        left: 0;
    }

    ._span {
        display: block;
        width: 8px;
        height: 8px;
        border-radius: 50%;
        margin: auto;
        background-color: #000;
        box-shadow: 2px 2px 4px rgba(0, 0, 0, 0.25);
        /* 这里是添加的阴影效果 */
    }

    .colgroup {
        font-size: 18px;
        font-weight: bold;
        color: #000;
        background-color: #e6f7ff;

    }
}
</style>