<template>
    <div class="ThreeDimensional">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
            </template>
            <template #tools>
            </template>
        </vxe-toolbar>

        <vxe-table ref="xTable" border align="center" show-overflow keep-source resizable
            :row-config="{ isHover: true, isCurrent: true }" :data="tableData" 
            :edit-config="{ trigger: 'click', mode: 'row' }" height="520">
            <vxe-column type="seq" title="序号" width="80"></vxe-column>
            <template>
                <vxe-column field="THREED_DATETIME" title="日期" width="100"></vxe-column>
                <vxe-column field="CJOB_NAME" title="料号" width="100"></vxe-column>
                <vxe-column field="CLAYER" title="层次" width="100"></vxe-column>
                <vxe-colgroup title="要求靶距">
                    <vxe-column field="RTD_SIDE" title="长边（MM）" width="80"></vxe-column>
                    <vxe-column field="RTD_DISTANCE" title="短边（MM）" width="80"></vxe-column>
                </vxe-colgroup>
                <vxe-colgroup title="实测靶距">
                    <vxe-column field="ATD_LONG" title="长边（MM）" width="80"></vxe-column>
                    <vxe-column field="ATD_SHORT" title="短边（MM）" width="80"></vxe-column>
                </vxe-colgroup>
                <vxe-colgroup title="偏差">
                    <vxe-column field="CDEVIATION_LONG" title="长边（MM）" width="80"></vxe-column>
                    <vxe-column field="CDEVIATION_SHORT" title="短边（MM）" width="80"></vxe-column>
                </vxe-colgroup>
                <vxe-column field="CTOLERANCE" title="公差标准（±0.05MM）" width="150"></vxe-column>
                <vxe-colgroup title="层间极差">
                    <vxe-column field="LAYER_LONG" title="长边（MM）" width="80"></vxe-column>
                    <vxe-column field="LAYER_SHORT" title="短边（MM）" width="80"></vxe-column>
                </vxe-colgroup>
                <vxe-colgroup v-if="LAYER_TYPE!='四层板'" title="Core与Core之间极差">
                    <vxe-column field="CORE_LONG" title="长边（MM）" width="80"></vxe-column>
                    <vxe-column field="CORE_SHORT" title="短边（MM）" width="80"></vxe-column>
                </vxe-colgroup>
                <vxe-colgroup title="对角线">
                    <vxe-column field="DIAGONAL_MAX" title="最大值" width="80"></vxe-column>
                    <vxe-column field="DIAGONAL_MIN" title="最小值" width="80"></vxe-column>
                </vxe-colgroup>
                <vxe-column  field="CDEVIATION_VALUE" title="偏差值（≤0.050mm）" width="80"></vxe-column>
                <vxe-colgroup v-if="LAYER_TYPE!='四层板'" title="层间涨缩（≤050mm）">
                    <vxe-column field="LAYER_LEFT" title="左斜线" width="80"></vxe-column>
                    <vxe-column field="LAYER_RIGHT" title="右斜线" width="80"></vxe-column>
                </vxe-colgroup>
                <vxe-colgroup v-if="LAYER_TYPE!='四层板'" title="对角线Core与Core之间的偏差（≤075mm）">
                    <vxe-column field="CORE_LEFT" title="左斜线" width="80"></vxe-column>
                    <vxe-column field="CORE_RIGHT" title="右斜线" width="80"></vxe-column>
                </vxe-colgroup>
                <vxe-column field="CINITIAL_NG" title="判定" width="80"></vxe-column>
            </template>
        </vxe-table>
    </div>
</template>
<script>
import { ParseFileFn, getAll, AddFQCReportItem } from "./Api";
import * as XLSX from 'xlsx'
import { getLocalStorageStore } from '@/util/setStore'
import moment from 'moment'
export default {
    name: 'ThreeDimensional',
    components: {
    },
    props: {
        tableData: {
            type: Array,
            default: () => {
                return []
            }
        },
        LAYER_TYPE: {
            type: String,
            default: () => {
                return ''
            }
        },
    },
    data() {
        return {
            moment,
            loading: false,//表格加载中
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
                "date": "",
                "TOTAL_NAME": "",
                "working": "白班",
                "device": "",
                "CSAMPLE": "",
            },
            dataValue: [],
            deviceData: [],
        }
    },
    computed: {

    },
    created() {
    },
    mounted() {
        console.log(this.LAYER_TYPE);
    },
    methods: {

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
                " "
            return FormattedDateTime;
        },
      
    }
}
</script>
<style lang="scss" scoped>
.ThreeDimensional {
    background: #fff;

    .vxe-table--body-wrapper {
        height: calc(100vh - 445px);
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