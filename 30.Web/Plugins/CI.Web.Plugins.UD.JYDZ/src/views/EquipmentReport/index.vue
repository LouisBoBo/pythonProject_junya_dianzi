<template>
    <div class="EquipmentReport">
        <!-- 表头 -->
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #tools>
                <div style="display: flex">
                    <div>
                        <span>车间：</span>
                        <el-select clearable filterable style="width: 70%" size="mini" v-model="farm">
                            <el-option v-for="(item, index) in farmCode" :key="item.Code" :label="item.Name"
                                :value="item.Code">
                            </el-option>
                        </el-select>
                    </div>
                    <div>
                        <span>设备：</span>
                        <el-input v-model="equipment" size="mini" style="width: 70%" placeholder="请输入设备名称搜索"></el-input>
                    </div>
                    <div>
                        <span>模板：</span>
                        <el-input v-model="formWork" size="mini" style="width: 70%" placeholder="请输入模板名称搜索"></el-input>
                    </div>
                    <div>
                        <span>班次：</span>
                        <el-select filterable style="width: 70%" size="mini" v-model="classes">
                            <el-option v-for="item in product" :key="item.CID" :value="item.CITEM_NO == '全部'
                                ? ''
                                : item.CITEM_NO == '白班'
                                    ? 'A'
                                    : 'B'
                                " :label="item.CITEM_NO">
                            </el-option>
                        </el-select>
                    </div>

                    <!-- <span>月份：</span> -->
                    <el-button type="primary" icon="el-icon-caret-left" size="mini" @click="LastTime"></el-button>
                    <div>
                        <el-date-picker v-model="monthValue" type="month" value-format="yyyy-MM" placeholder="选择月"
                            style="width: 70%" size="mini">
                        </el-date-picker>
                        <el-button type="primary" icon="el-icon-caret-right" size="mini" @click="nextTime"></el-button>
                    </div>

                    <div style="margin-right: 20px; display: flex">
                        <el-button size="mini" type="primary" content="查询" icon="el-icon-search"
                            @click="queryButton"></el-button>

                        <el-button type="info" content="重置" icon="el-icon-refresh-right" @click="reset"
                            size="mini"></el-button>
                        <el-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</el-button>
                    </div>
                </div>
            </template>
        </vxe-toolbar>

        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="
                        display: flex;
                        justify-content: space-between;
                        width: 500px;
                        height: 40px;
                    ">
                    <el-tooltip class="item" effect="dark" content="点检结果全部OK" placement="top-start">
                        <div style="background-color: green" @click="changeColor(3)" class="container">
                            合格
                        </div>
                    </el-tooltip>

                    <el-tooltip class="item" effect="dark" content="点检结果全部NG" placement="top-start">
                        <div style="background-color: red" @click="changeColor(4)" class="container">
                            不合格
                        </div>
                    </el-tooltip>

                    <el-tooltip class="item" effect="dark" content="1.点检任务全部执行完但结果有OK与NG同时存在 2.点检任务只执行或维护了部分"
                        placement="top-start">
                        <div style="background-color: #ffd662" @click="changeColor(2)" class="container">
                            部分
                        </div>
                    </el-tooltip>

                    <el-tooltip class="item" effect="dark" content="点检任务全部未执行且未维护" placement="top-start">
                        <div style="background-color: grey" @click="changeColor(1)" class="container">
                            未检
                        </div>
                    </el-tooltip>

                    <el-tooltip class="item" effect="dark" content="点检任务全部已维护且原因一致" placement="top-start">
                        <div style="background-color: PaleGreen" @click="changeColor(5)" class="container">
                            已维护
                        </div>
                    </el-tooltip>

                    <el-tooltip class="item" effect="dark" content="频率不是一班一次的任务有效期内未执行维护" placement="top-start">
                        <div style="background-color: #00c957" @click="changeColor(0)" class="container">
                            空窗期
                        </div>
                    </el-tooltip>
                </div>
            </template>

            <template #tools>
                <div style="display: flex; width: 350px; height: 40px">
                    <div style="background-color: green; margin: 0 10px" class="container">
                        点检率：{{ rateObj.SpotCheck.toFixed(2) }}%
                    </div>
                    <div style="background-color: green" class="container">
                        合格率：{{ rateObj.qualified.toFixed(2) }}%
                    </div>
                </div>
            </template>
        </vxe-toolbar>
        <!-- @cell-click="handleClick" -->
        <!-- :span-method="mergeRowMethod" -->
        <vxe-table :loading="loading" border ref="xTable1" show-overflow :data="tableData" :export-config="{}" resizable
            class="mytable-style" @cell-click="handleMouseEnter" :cell-class-name="cellClassName"
            :scroll-x="{ enabled: true, gt: 10 }" :scroll-y="{ enabled: true, gt: 200 }" :footer-method="footerMethod"
            show-footer :span-method="mergeRowMethod" :row-config="{ isHover: true, isCurrent: true }">
            <vxe-column type="seq" title="序号" width="60" fixed="left"></vxe-column>
            <vxe-column field="WORK_SHOP" title="车间" width="110" fixed="left"></vxe-column>
            <vxe-column field="CWC_NO" title="设备编码" width="110" fixed="left"></vxe-column>
            <vxe-column field="CWC_NAME" title="设备名称" width="110" fixed="left"></vxe-column>
            <vxe-column field="CTEMP_NAME" title="点检模板" width="130" fixed="left"></vxe-column>
            <vxe-column field="CTEMP_NAME1" title="导出" width="130" fixed="left">
                <template #default="{ row }">
                    <el-button type="text" size="mini" @click="export_part(row, 'Excel')">导出Excel</el-button>
                    <el-button type="text" size="mini" @click="export_part(row, 'Pdf')">导出pdf</el-button>
                </template>
            </vxe-column>
            <vxe-column field="CSHIFT_NO" title="班次" width="70" fixed="left"></vxe-column>
            <vxe-column v-for="(config, index) in tableColumn" :key="index" :field="config.field" :title="config.title"
                :width="config.width">
                <!-- @mouseenter="handleMouseEnter(row, column,$event)" 
                    @mouseleave="handleMouseLeave"  -->
                <template #default="{ row, column }">
                    <div style="
                            opacity: 0;
                            width: 100%;
                            height: 100%;
                            background-color: pink;
                        ">
                        <el-button style="opacity: 0"></el-button>
                    </div>
                </template>
            </vxe-column>
        </vxe-table>

        <vxe-modal v-model="showModal1" maskClosable title="详情" width="90%" height="90%">
            <EquipCheckDetails :dialogTableData="tableData2" :currentEqmInfo="currentEqmInfo" :update="update">
            </EquipCheckDetails>
        </vxe-modal>

    </div>
</template>
<script>
import {
    GetAll,
    GetWcData,
    GetDetails,
    GetReportCount,
    GetReportResult,
    ExportExcel,
    ExportPdf,
    ExportPdf1,
    PostInspectionDatas
} from './Api.js'
import { ElMapExportTable } from 'table-excel'
import moment from 'moment'
import EquipCheckDetails from '../../components/EquipCheckDetails/EquipCheckDetails.vue'
export default {
    name: 'EquipmentReport',
    components: { EquipCheckDetails },
    data() {
        return {
            update: true,
            moment,
            loading: false,
            farm: 'BZ', //车间
            farmCode: [],
            tableColumn: [],
            tableData1: [],
            tableColumn1: [],
            timer: '', //计时器
            formWork: '', // 模板
            monthValue: '', // 月份
            classes: '', //班次
            showModal: false,
            loading1: false,
            loading2: false,
            tableData: [], // 中间表单
            equipment: '', //设备
            popupTimeout: null,
            product: [
                {
                    CID: 3,
                    CITEM_NO: '全部'
                },
                {
                    CID: 1,
                    CITEM_NO: '白班'
                },
                {
                    CID: 2,
                    CITEM_NO: '晚班'
                }
            ], //班次
            rateObj: {
                SpotCheck: 0, //点检
                qualified: 0 //合格
            },
            footerData2: [],
            hoverTimer: null,
            popoverPosition: { top: 0, left: 0 },
            showModal1: false,
            tableData2: [],
            selectedCell: null,
            selectedColor: null,
            colorStatus: {
                greyBool: false,
                greenBool: false,
                redBool: false,
                yellowBool: false,
                PaleGreenBool: false,
                MintGreenBool: false
            },
            cellData: {},
            // 添加当前设备信息
            currentEqmInfo: {
                EqmName: '',
                EqmNo: '',
                TemName: '',
                CSHIFT_NO: '',
                type: false //表示设备点检一览表页面
            }
        }
    },
    computed: {
        filteredTableData() {
            return this.tableData.filter((row) => !this.isAllHighlighted(row))
        }
    },

    created() {
        let getMouth = new Date()
        let Y = getMouth.getFullYear()
        let M = getMouth.getMonth() + 1
        M = M < 10 ? '0' + M : M
        this.monthValue = `${Y}-${M}`
        this.GetAll(), this.GetReportCount()
        this.productCode()
    },
    mounted() { },
    methods: {
        // 处理弹窗查询
        async handleDialogSearch() {
            if (
                !this.dialogSearchForm.dateRange ||
                this.dialogSearchForm.dateRange.length !== 2
            ) {
                this.$message.warning('请选择时间范围')
                return
            }
            const [start, end] = this.dialogSearchForm.dateRange
            this.pageInfo.StartTime = start
            this.pageInfo.EndTime = end
            this.pageInfo.PageIndex = 1
            await this.loadDialogData()
        },

        // 获取点检合格率
        GetReportCount() {
            let params = {
                StartDate: `${this.monthValue + '-01'}`
            }
            GetReportCount(params).then((res) => {
                let { Datas } = res.data

                let total = Datas[0]['NG'] + Datas[0]['OK'] + Datas[0]['待检']
                let str = ((Datas[0]['NG'] + Datas[0]['OK']) / total) * 100
                let str1 =
                    (Datas[0]['OK'] / (Datas[0]['OK'] + Datas[0]['NG'])) * 100

                this.rateObj.SpotCheck = str ? str : 0
                this.rateObj.qualified = str1 ? str1 : 0
            })
        },

        compare(attr, rev) {
            rev = rev || typeof rev === 'undefined' ? 1 : -1
            return (a, b) => {
                a = a[attr]
                b = b[attr]
                if (a < b) {
                    return rev * -1
                }
                if (a > b) {
                    return rev * 1
                }
                return 0
            }
        },
        export_part(row, type) {
            const params = {
                Parameter: {
                    templateNo: row.CTEMP_NO,
                    yyyymm: this.monthValue,
                    deviceId: row.CWC_ID,
                },
                templateNo: row.CTEMP_NAME
            }
            let params1 = {
                templateNo: row.CTEMP_NO,
                yyyymm: `${this.monthValue}`,
                deviceId: row.CWC_ID,
                shiftNo: row.CSHIFT_NO == '白' ? 'A' : 'B',
            }
            if (row.CREPORT_SHOW_KIND == 1) {
                if (type == 'Pdf') {
                    ExportPdf(params1)
                        .then((res) => {
                            let result = res
                            let blob = new Blob([result], {
                                type: 'application/pdf'
                            })
                            let url = window.URL.createObjectURL(blob)
                            let link = document.createElement('a')
                            link.download =
                                row.CTEMP_NAME +
                                '-' +
                                row.CWC_NAME +
                                '-' +
                                moment().format('YYYY-MM-DD') +
                                '.pdf'
                            link.href = url
                            link.click()
                            this.$message.success('成功')
                        })
                        .catch((error) => {
                            this.$message.error(error)
                        })
                } else if (type == 'Excel') {
                    ExportExcel(params1)
                        .then((res) => {
                            let result = res
                            let blob = new Blob([result], {
                                type: "application/vnd.ms-excel"
                            })
                            let url = window.URL.createObjectURL(blob)
                            let link = document.createElement('a');
                            link.download =
                                row.CTEMP_NAME +
                                '-' +
                                row.CWC_NAME +
                                '-' +
                                moment().format('YYYY-MM-DD') +
                                ".xls";
                            link.href = url;
                            link.click();
                            this.$message.success('成功')
                        }).catch(error => {
                            this.$message.error(error)
                        })
                }
            } else if (row.CREPORT_SHOW_KIND == 2) {
                ExportPdf1(params)
                    .then((res) => {
                        let result = res
                        let blob = new Blob([result], {
                            type: 'application/pdf'
                        })
                        let url = window.URL.createObjectURL(blob)
                        let link = document.createElement('a')
                        link.download =
                            row.CTEMP_NAME +
                            '-' +
                            row.CWC_NAME +
                            '-' +
                            moment().format('YYYY-MM-DD') +
                            '.pdf'
                        link.href = url
                        link.click()
                        this.$message.success('成功')
                    })
                    .catch((error) => {
                        this.$message.error(error)
                    })
            }
        },
        exportAllDataEvent() {
            this.loading = true
            let arr = JSON.parse(JSON.stringify(this.tableData))
            arr = arr.map((item, index) => {
                Object.keys(item).forEach((key) => {
                    if (this.isDateString(key)) {
                        if (item[key] === 1) {
                            item[key] = '未检'
                        } else if (item[key] === 3) {
                            item[key] = '合格'
                        } else if (item[key] === 4) {
                            item[key] = '不合格'
                        } else if (item[key] === 5) {
                            item[key] = '已维护'
                        } else if (item[key] === 0) {
                            item[key] = '空窗期'
                        } else {
                            item[key] = '未检'
                        }
                    }
                })
                return item
            })

            this.tableColumn.sort(this.compare('title', true)) // 降序
            const column = [
                { title: '设备编码', dataIndex: 'CWC_NO' },
                { title: '设备名称', dataIndex: 'CWC_NAME' },
                { title: '点检模板', dataIndex: 'CTEMP_NAME' },
                { title: '班次', dataIndex: 'CSHIFT_NO' },
                ...this.tableColumn.map((item) => {
                    return { title: item.title, dataIndex: item.field }
                })
            ]
            const data = [...arr, ...this.tableColumn]
            this.loading = true
            setTimeout(() => {
                const instance = new ElMapExportTable({
                    column,
                    data
                })
                instance.download('月度报表')
                this.loading = false
            }, 100)
        },

        LastTime() {
            this.monthValue = moment(this.monthValue)
                .subtract(1, 'months')
                .format('YYYY-MM')
            this.queryButton()
        },

        nextTime() {
            this.monthValue = moment(this.monthValue)
                .add(1, 'months')
                .format('YYYY-MM')
            this.queryButton()
        },

        reset() {
            this.farm = ''
            this.equipment = '' //设备
            this.formWork = '' //模板
            this.classes = '' //班次
            this.month = '' //工单
            this.GetAll()
            this.GetReportCount()
        },

        // 模糊搜索车间编码获取数据
        productCode() {
            GetWcData().then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.farmCode = res.data.Datas
                } else {
                    this.$message.error(res.message.msg || res.data.Content)
                }
            })
        },

        // 车间模糊查询
        workShop(val) {
            GetWcData(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.farmCode = res.data.Datas
                } else {
                    this.$message.error(res.message.msg)
                }
            })
        },

        // 查询按钮
        queryButton() {
            this.tableColumn = []
            this.colorStatus = {
                greyBool: false,
                greenBool: false,
                redBool: false,
                yellowBool: false,
                PaleGreenBool: false,
                MintGreenBool: false
            }
            this.GetAll()
            this.GetReportCount()
        },

        isDateString(str) {
            return !isNaN(Date.parse(str))
        },
        // 获取点检月度详情
        GetAll() {
            let params = {
                ProcessName: this.farm,
                WcName: this.equipment,
                Condition: this.formWork,
                DateType: this.classes,
                StartDate: `${this.monthValue + '-01'}`
            }
            this.loading = true
            GetAll(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.tableColumn = []
                    for (const key in res.data.Datas[0]) {
                        if (this.isDateString(key)) {
                            this.tableColumn.push({
                                field: key,
                                title: moment(key).format('DD'),
                                width: '60'
                            })
                        }
                    }

                    this.footerData2 = res.data.Datas
                    // const worker = new Worker(new URL('./../../util/worker.js', import.meta.url));
                    this.tableData = res.data.Datas.filter(
                        (item) =>
                            item.CSHIFT_NO != 'OK' &&
                            item.CSHIFT_NO != 'NG' &&
                            item.CSHIFT_NO != '待检'
                    )
                    // worker.postMessage(arr);
                    // worker.onmessage = (e) => {
                    //   this.tableData = e.data;
                    //   this.loading = false; // 停止加载指示器
                    // };
                    this.loading = false
                } else {
                    this.$message.error(res.message.msg || res.data.Content)
                    this.loading = false
                }
            })
        },

        handleMouseEnter({ row, column, event }) {
            if (
                column.title == '设备名称' ||
                column.title == '设备编码' ||
                column.title == '班次' ||
                column.title == '导出' ||
                column.title == '点检模板'
            ) {
                return
            }
            this.cellData = {
                row,
                column,
                event
            }

            this.currentEqmInfo.EqmName = row.CWC_NAME
            this.currentEqmInfo.TemName = row.CTEMP_NAME
            this.currentEqmInfo.EqmNo = row.CWC_NO
            this.currentEqmInfo.CSHIFT_NO = row.CSHIFT_NO
            //  console.log("currentEqmInfo：",this.currentEqmInfo);
            // let cell = this.$refs.xTable1.getCell(row, column)
            // const { top, left, height, width } = cell.getBoundingClientRect();
            // this.popoverPosition = { top: top + height, left };
            // const viewportWidth = window.innerWidth;
            // const viewportHeight = window.innerHeight;
            // const popoverWidth = 200;
            let params = {
                EqmNo: row.CWC_NO,
                startTime: column.field,
                EndTime: column.field,
                CSHIFT_NO:
                    row.CSHIFT_NO === '白'
                        ? 'A'
                        : row.CSHIFT_NO === '晚'
                            ? 'B'
                            : 'C',
                TemNo: row.CTEMP_NO
                // DateTime_S:`${column.field} 08:00:00`,
                // DateTime_E:moment(column.field).add(1,'days').format('YYYY-MM-DD 08:00:00'),
            }
            // GetReportResult
            PostInspectionDatas(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData2 = res.data.Datas
                    if (this.tableData2.length) {
                        this.handleClick()
                    }
                    if (res.data.Datas.length === 0) {
                        this.$message.error('暂无点检数据')
                        return
                    }
                    this.showModal1 = true
                }
            })
        },
        handleMouseLeave() {
            this.clearHoverTimer()
        },
        clearHoverTimer() {
            if (this.hoverTimer) {
                clearTimeout(this.hoverTimer)
                this.hoverTimer = null
                // this.showModal1 = false
            }
        },

        footerMethod({ columns, data }) {
            let footerData = Array(columns.length).fill('')
            let footerData1 = Array(columns.length).fill('')
            let emptyObj = Object.assign({}, this.footerData2[0])
            for (const key in emptyObj) {
                if (emptyObj.hasOwnProperty(key)) {
                    emptyObj[key] = 0
                }
            }
            if (this.footerData2.length > 2) {
                const lastThreeRows = this.footerData2.slice(-3)
                const stayRow =
                    lastThreeRows[2].CSHIFT_NO == '待检'
                        ? lastThreeRows[2]
                        : emptyObj //待检
                const successRow =
                    lastThreeRows[1].CSHIFT_NO == 'OK'
                        ? lastThreeRows[1]
                        : emptyObj //ok
                const failRow =
                    lastThreeRows[0].CSHIFT_NO == 'NG'
                        ? lastThreeRows[0]
                        : emptyObj //ng
                columns.forEach((column, index) => {
                    if (index > 2) {
                        const field = column.property
                        const stayValue = stayRow[field] || 0 //点检数
                        const successValue = successRow[field] || 0 //OK数
                        const failValue = failRow[field] || 0 //NG数
                        // if (stayValue && successValue && failValue) {
                        const totalNumber = successValue + failValue + stayValue
                        const rate =
                            ((successValue + failValue) / totalNumber) * 100
                                ? ((successValue + failValue) / totalNumber) *
                                100
                                : 0
                        const rate1 =
                            (successValue / (successValue + failValue)) * 100
                                ? (successValue / (successValue + failValue)) *
                                100
                                : 0

                        footerData[index] = Number(rate.toFixed(2))
                        footerData1[index] = Number(rate1.toFixed(2))
                        // }
                    }
                })
                footerData = footerData.map((item, index) => {
                    if (index <= 2) {
                        return item
                    } else {
                        return item === '' ? 0 : item
                    }
                })

                footerData1 = footerData1.map((item, index) => {
                    if (index <= 2) {
                        return item
                    } else {
                        return item === '' ? 0 : item
                    }
                })
            }
            return [
                ['点检率(%)', ...footerData].filter((_, i) => i !== 1),
                ['合格率(%)', ...footerData1].filter((_, i) => i !== 1)
            ]
        },

        getColorClass(color) {
            switch (color) {
                case 1:
                    return 'col-grey'
                case 3:
                    return 'col-green'
                case 4:
                    return 'col-red'
                case 2:
                    return 'col-yellow'
                case 5:
                    return 'col-PaleGreen'
                case 0:
                    return 'col-MintGreen'
                default:
                    return ''
            }
        },
        changeColor(color) {
            const colorKey = this.getColorKey(color)
            this.$set(this.colorStatus, colorKey, !this.colorStatus[colorKey])
            this.$refs.xTable1.updateFooter()
        },

        getColorKey(color) {
            switch (color) {
                case 1:
                    return 'greyBool'
                case 3:
                    return 'greenBool'
                case 4:
                    return 'redBool'
                case 2:
                    return 'yellowBool'
                case 5:
                    return 'PaleGreenBool'
                case 0:
                    return 'MintGreenBool'
                default:
                    return ''
            }
        },

        isAllHighlighted(row) {
            return this.tableColumn.every((column) => {
                const cellColor = row[column.field]
                const colorKey = this.getColorKey(cellColor)
                return this.colorStatus[colorKey]
            })
        },

        cellClassName({ row, column }) {
            const cellColor = row[column.field]
            const colorKey = this.getColorKey(cellColor)
            return this.colorStatus[colorKey]
                ? 'highlighted'
                : this.getColorClass(cellColor)
        },

        // cellClassName ({ row, column }) {
        //     if (this.isDateString(column.field)) {
        //         const color = row[column.field]; //
        //         if (color === 1) {
        //             return 'col-grey'; //
        //         }else if (color === 3) {
        //             return 'col-green'
        //         }else if(color === 4){
        //              return 'col-red'
        //         }else if(color === 2){
        //              return 'col-yellow'
        //         } else if(color === 5){
        //              return 'col-PaleGreen'
        //         }else if (color === 0) {
        //            return 'col-MintGreen'
        //         }
        //     }
        // },

        handleClick() {
            let { row, column, event } = this.cellData
            this.tableColumn1 = []
            if (this.isDateString(column.field)) {
                let params = {
                    deviceid: row.CWC_ID,
                    month: column.field,
                    CSHIFT_NO:
                        row.CSHIFT_NO === '白'
                            ? 'A'
                            : row.CSHIFT_NO === '晚'
                                ? 'B'
                                : 'C'
                }
                this.loading2 = true
                GetDetails(params)
                    .then((res) => {
                        if (res.code && res.data.Success) {
                            this.tableColumn1 = []
                            let obj = Object.assign({}, res.data.Datas[0])
                            delete obj.CITEM_NAME
                            delete obj.CSTANDARD_VALUE
                            delete obj.CTEMP_NAME
                            for (const key in obj) {
                                this.tableColumn1.push({
                                    field: key,
                                    title: moment(key).format(
                                        'YYYY-MM-DD HH:mm:ss'
                                    ),
                                    width: '100'
                                })
                            }

                            this.tableData1 = res.data.Datas
                            if (res.data.Datas.length > 0) {
                                this.showModal = true
                            } else {
                                this.$message.error('暂无点检数据')
                            }
                        }
                        this.loading2 = false
                    })
                    .finally(() => {
                        this.loading2 = false
                    })
            }
        },

        colspanMethod({ row, column, rowIndex, columnIndex }) {
            if (columnIndex === 0 || columnIndex === 1) {
                if (
                    row.CITEM_NAME === '点检人' &&
                    row.CSTANDARD_VALUE === '点检人'
                ) {
                    if (columnIndex === 0) {
                        return {
                            rowspan: 1,
                            colspan: 2
                        }
                    }
                    if (columnIndex === 1) {
                        return {
                            rowspan: 0,
                            colspan: 0
                        }
                    }
                } else if (
                    row.CITEM_NAME === '说明' &&
                    row.CSTANDARD_VALUE === '说明'
                ) {
                    if (columnIndex === 0) {
                        return {
                            rowspan: 1,
                            colspan: 2
                        }
                    }
                    if (columnIndex === 1) {
                        return {
                            rowspan: 0,
                            colspan: 0
                        }
                    }
                }
            }
            return {
                rowspan: 1,
                colspan: 1
            }
        },

        // 通用行合并函数（将相同多列数据合并为一行）
        mergeRowMethod({ row, _rowIndex, column, visibleData }) {
            const fields = ['CWC_NO', 'CWC_NAME']
            // const fields = ['WORK_SHOP','CWC_NO','CWC_NAME',]
            const cellValue = row[column.field]
            if (cellValue && fields.includes(column.field)) {
                const prevRow = visibleData[_rowIndex - 1]
                let nextRow = visibleData[_rowIndex + 1]
                if (
                    prevRow &&
                    prevRow[column.field] === cellValue &&
                    row.CSHIFT_NO !== '其他' &&
                    prevRow.CSHIFT_NO !== '其他' &&
                    prevRow.WORK_SHOP == row.WORK_SHOP
                ) {
                    return { rowspan: 0, colspan: 0 }
                } else {
                    let countRowspan = 1
                    while (
                        nextRow &&
                        nextRow[column.field] === cellValue &&
                        row.CSHIFT_NO !== '其他' &&
                        nextRow.CSHIFT_NO !== '其他' &&
                        nextRow.WORK_SHOP == row.WORK_SHOP
                    ) {
                        nextRow = visibleData[++countRowspan + _rowIndex]
                    }
                    if (countRowspan > 1) {
                        return { rowspan: countRowspan, colspan: 1 }
                    }
                }
            }
            if (cellValue && column.field == 'CTEMP_NAME') {
                const prevRow = visibleData[_rowIndex - 1]
                let nextRow = visibleData[_rowIndex + 1]
                if (
                    prevRow &&
                    prevRow[column.field] === cellValue &&
                    row.CSHIFT_NO !== '其他' &&
                    prevRow.CSHIFT_NO !== '其他' &&
                    prevRow.WORK_SHOP == row.WORK_SHOP &&
                    prevRow.CWC_NAME == row.CWC_NAME
                ) {
                    return { rowspan: 0, colspan: 0 }
                } else {
                    let countRowspan = 1
                    while (
                        nextRow &&
                        nextRow[column.field] === cellValue &&
                        row.CSHIFT_NO !== '其他' &&
                        nextRow.CSHIFT_NO !== '其他' &&
                        nextRow.WORK_SHOP == row.WORK_SHOP &&
                        nextRow.CWC_NAME == row.CWC_NAME
                    ) {
                        nextRow = visibleData[++countRowspan + _rowIndex]
                    }
                    if (countRowspan > 1) {
                        return { rowspan: countRowspan, colspan: 1 }
                    }
                }
            }
        }
    }
}
</script>
<style lang="scss">
.EquipmentReport {
    margin-top: 10px;
    height: calc(100vh - 140px);
    padding: 5px 10px 10px 10px;
    background: #fff;

    .vxe-table--body-wrapper {
        height: calc(100vh - 402px);
    }

    .container {
        text-align: center;
        /* 水平居中 */
        line-height: 40px;
        /* 垂直居中 */
        width: 32%;
        color: #fff;
        height: 40px;
        /* 设置 div 的高度 */
        display: flex;
        /* 使用 flex 布局 */
        justify-content: center;
        /* 水平居中 */
        align-items: center;
        /* 垂直居中 */
    }

    .mytable-style.vxe-table .vxe-body--column.col-grey {
        background-color: grey !important;
        color: #fff;
    }

    .mytable-style.vxe-table .vxe-body--column.col-green {
        background-color: green !important;
        color: #fff;
    }

    .mytable-style.vxe-table .vxe-body--column.col-red {
        background-color: red !important;
        color: #fff;
    }

    .mytable-style.vxe-table .vxe-body--column.col-yellow {
        background-color: #ffd662 !important;
        color: #fff;
    }

    .mytable-style.vxe-table .vxe-body--column.col-PaleGreen {
        background-color: #98fb98 !important;
        color: #fff;
    }

    .mytable-style.vxe-table .vxe-body--column.highlighted {
        background-color: #fff !important;
    }

    .mytable-style.vxe-table .vxe-body--column.col-MintGreen {
        background-color: #00c957 !important;
        color: #fff;
    }

    .vxe-body--column {
        // cursor: move;
        font-size: 12px;
    }
}
</style>