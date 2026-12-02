<template>
    <div class="ThreeDimensionalStatistics">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
            </template>
            <template #tools>
                <div style="display: flex;flex-wrap: wrap">

                    <!-- <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">LOT卡号: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入LOT号" clearable style="width: 120px;" v-model="formData.cprocess_name"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div> -->
                    <!-- <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">设备: &nbsp;</span>
                        <el-select size="mini" style="width: 120px;" v-model="formData.cdevice_no" value-key="CWC_NAME"
                            clearable filterable placeholder="请选择设备">
                            <el-option v-for="item in deviceData" :key="item.CWC_ID" :label="item.CWC_NAME"
                                :value="item.CWC_NAME">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div> -->
                    <!-- <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">产品型号: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入产品型号" clearable style="width: 120px;"
                            v-model="formData.LAYER_TYPE"></el-input>
                        &nbsp;&nbsp;&nbsp; :clearable="false"
                    </div> -->
                    <div style="margin-bottom: 10px;">
                        <span class="demonstration">日期: &nbsp;</span>
                        <el-date-picker style="width:280px" size="mini" v-model="dataValue" :clearable="false"
                            type="daterange" start-placeholder="开始日期" range-separator="至" end-placeholder="结束日期"
                            value-format="yyyy-MM-dd">
                        </el-date-picker>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <!-- <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">班次: &nbsp;</span>
                        <el-select size="mini" clearable style="width: 120px" v-model="formData.cprocess_name" filterable
                            placeholder="请选择班次">
                            <el-option v-for="item in workingShift" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div> -->
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">工序: &nbsp;</span>
                        <el-input size="mini" placeholder="输入工序" clearable style="width: 120px;"
                            v-model="formData.cprocess_name"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">关键字: &nbsp;</span>
                        <el-input size="mini" placeholder="输入关键字查询" clearable style="width: 120px;"
                            v-model="formData.condition"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>

                    <div style="display: flex;margin-bottom: 10px;">
                        <el-button type="primary" size="mini" @click="onSubmit">查询</el-button>
                        <el-button type="primary" size="mini" @click="showEdit = true">导入</el-button>
                    </div>
                </div>
            </template>
        </vxe-toolbar>

        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
            :row-config="{ isHover: true, isCurrent: true }" :data="tableData"
            :edit-config="{ trigger: 'click', mode: 'row' }">
            <!-- <vxe-column type="checkbox" border fixed="left" width="80"></vxe-column> -->
            <vxe-column type="seq" border fixed="left" title="序号" width="80"></vxe-column>
            <vxe-column field="THREED_DATETIME" title="日期" min-width="120">
                <template #default="{ row }">{{ moment(row.THREED_DATETIME).format('YYYY-MM-DD') }}</template>
            </vxe-column>
            <vxe-column field="CPROCESS_NAME" title="工序/项目" min-width="120">
            </vxe-column>
            <vxe-column field="CSHIFT_WHITE_COUNT" title="白班总次数" min-width="120">
            </vxe-column>
            <vxe-column field="CSHIFT_WHITE_NG" title="白班不合次数" min-width="120">
            </vxe-column>
            <vxe-column field="COUNT_NG_RATE" title="总数不合格率" min-width="120">
            </vxe-column>
            <vxe-column field="CSHIFT_WHITE_REMARK" title="备注" min-width="120">
            </vxe-column>
            <vxe-column field="CSHIFT_NIGHT_COUNT" title="晚班总次数" min-width="120">
            </vxe-column>
            <vxe-column field="CSHIFT_NIGHT_NG" title="晚班不合格次数" min-width="120">
            </vxe-column>
            <vxe-column field="COUNT_NIGHT_NG_RATE" title="总数不合格率" min-width="120">
            </vxe-column>
            <vxe-column field="COUNT_NIGHT_REMARK" title="备注" min-width="120">
            </vxe-column>
            <!-- <vxe-column fixed="right" title="操作" width="120">
                <template #default="{ row }">
                    <el-button size="mini" type="text" @click="GetAllCountDatas_Dtl(row)">详情</el-button>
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
        <!-- <vxe-modal v-model="showEdit" v-if="showEdit" width="90%" height="90%" @close="close('form')">
            <template #title>
                <span>详情</span>
            </template>
            <template #default>
                <ThreeDimensional :tableData="tableData1" :LAYER_TYPE="LAYER_TYPE"></ThreeDimensional>
            </template>
        </vxe-modal> -->
        <!-- 分页 -->
        <vxe-modal v-model="showEdit" v-if="showEdit" width="600" height="400" @close="close('form')" showFooter>
            <template #title>
                <span>导入execl</span>
            </template>
            <template #default>
                <el-form size="small" class="el_form" :rules="rules" ref="form" :model="form" label-width="120px">
                    <el-form-item label="月份" prop="date">
                        <el-date-picker v-model="form.date" value-format="yyyy-MM" type="month" placeholder="选择月">
                        </el-date-picker>
                    </el-form-item>
                    <el-form-item label="选择文件" prop="CFILE_BASE64">
                        <el-upload ref="upload" action="#" style="margin-left: 10px;" :on-change="handleChange_upload"
                             :file-list="fileList_XLSX" :accept="'.xlsx,.xls'" :show-file-list="true"
                            :auto-upload="false">
                            <el-button slot="trigger" size="mini" type="primary">导入</el-button>
                        </el-upload>
                    </el-form-item>
                </el-form>
            </template>
            <template #footer>
                <div style="text-align: right;">
                    <el-button size="mini" @click="cancel('form')">取消</el-button>
                    <el-button size="mini" type="primary" @click="submitForm('form')">确定</el-button>
                </div>
            </template>
        </vxe-modal>
    </div>
</template>
<script>
import { getAll, GetWcInfo, GetAllCountDatas, GetAllCountDatas_Dtl, SaveCountData } from "./Api";
import * as XLSX from 'xlsx'
import { getLocalStorageStore } from '@/util/setStore'
import ThreeDimensional from './ThreeDimensional.vue'
import moment from 'moment'
export default {
    name: 'ThreeDimensionalStatistics',
    components: {
        ThreeDimensional
    },
    data() {
        return {
            moment,
            loading: false,//表格加载中
            tableData: [],//表格数据
            tableData1: [],//表格数据
            tableData2: [],//表格数据
            tableData3: [],//表格数据
            ProductNo: '',//搜索框
            showEdit: false,//新增或编辑弹窗
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 0,
            },
            fileList_XLSX: [],
            nameData: [],
            date: "",
            LAYER_TYPE: "",
            formData: {
                "cprocess_name": "",
                "condition": "",
            },
            form: {
                "date": "",
            },
            rules: {
                date: [
                    {
                        required: true,
                        message: "必填项",
                        trigger: "change",
                    },
                ],
            },
            dataValue: [],
            deviceData: [],
            workingShift: [
                { value: '白班', label: '白班' },
                { value: '晚班', label: '晚班' },
            ],
            LAYER_TYPEData: [
                { value: '四层板', label: '四层板' },
                { value: '六层板', label: '六层板' },
                { value: '八层板', label: '八层板' },
                { value: '十层板', label: '十层板' },
                { value: '十二层板', label: '十二层板' },
            ],
        }
    },
    computed: {

    },
    created() {
        this.$nextTick(() => {
            // 手动将表格和工具栏进行关联
            // this.$refs.xTable.connect(this.$refs.xToolbar);
        });
        this.dataValue = [moment().subtract(1, 'days').format('YYYY-MM-DD'), this.getTime(new Date())]
        // this.formData.THREED_DATETIME = moment().format('YYYY-MM-DD')
        // console.log(this.dataValue);
        this.form.date = moment().format('YYYY-MM')
        // this.GetWcInfo()
    },
    mounted() {
        // this.formData.date = [this.getTime(moment().subtract(1, 'month')), this.getTime(moment())];
        this.getAll()

    },
    methods: {
        // 获取设备
        GetWcInfo() {
            GetWcInfo().then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.deviceData = res.data.Datas
                } else {
                    this.$message.error(res.data.msg || res.data.Content)
                }
            })
        },

        close() {
            this.showEdit = false
        },
        submitForm() {
            SaveCountData(this.tableData3).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.$message.success('导入成功')
                    this.showEdit = false
                    this.getAll()
                } else {
                    this.$message.error(res.data.msg || res.data.Content)
                }
            })
        },
        async handleChange_upload(file, fileList) {
            this.tableData3 = []
            this.readExcelFile(file.raw).then(res => {
                res.forEach((item, idx) => {
                    item.splice(0, 2)//删除表头
                    this.excelDataToJson(item, idx+1);
                })
                return
            }).catch((error) => {
                this.$message.error('导入错误')
                return
            });
        },
        readExcelFile(file) {
            return new Promise((resolve, reject) => {
                const fileReader = new FileReader();
                fileReader.onload = (event) => {
                    try {
                        const fileData = event.target.result;
                        const workbook = XLSX.read(fileData, { type: "binary" });
                        this.nameData = []
                        const allSheets = workbook.SheetNames.map((wsname) => {
                            if (wsname == '月度总计') {
                                return
                            }
                            const worksheet = workbook.Sheets[wsname];
                            this.nameData.push(wsname)
                            const sheetJson = XLSX.utils.sheet_to_json(worksheet, { header: 1, defval: null });
                            return sheetJson;
                        });
                        // const fileData = event.target.result;
                        // const workbook = XLSX.read(fileData, {
                        //     type: "binary",
                        // });

                        // 表格是有序列表，因此可以取多个 Sheet，这里取第一个 Sheet
                        // const wsname = workbook.SheetNames[0];

                        // 将表格内容生成 json 数据
                        /**** 
                            header：1  表示生成二维数组（即一行一行的数据，与在execl中的行列对应）; 
                            defval:null 表格空白格给默认值为null（值可任意给）
                        ****/
                        // const sheetJson = XLSX.utils.sheet_to_json(workbook.Sheets[wsname], { header: 1, defval: null });

                        // 标准化 JSON 数据
                        console.log('sheetJson', allSheets);
                        resolve(allSheets);
                    } catch (error) {
                        reject(error);
                    }
                };
                fileReader.onerror = (error) => {
                    reject(error);
                };
                fileReader.readAsBinaryString(file);
            });
        },
        // 标准化 导入execl JSON 数据
        excelDataToJson(sheetJson, idx) {
            if (!sheetJson.length) return;
            let keyArr = [
                'CPROCESS_NAME',
                'CSHIFT_WHITE_COUNT',
                'CSHIFT_WHITE_NG',
                'COUNT_NG_RATE',
                'CSHIFT_WHITE_REMARK',
                'CSHIFT_NIGHT_COUNT',
                "CSHIFT_NIGHT_NG",
                'COUNT_NIGHT_NG_RATE',
                'COUNT_NIGHT_REMARK',
            ];
            // if (!idx) {
            //     keyArr = [
            //         "cprocess_name",     // 班次
            //         "THREED_DATETIME", // 日期(三次元表单日期，单据第一列日期=日期+班次)
            //         "CJOB_NAME",    // 料号
            //         "CLAYER",      // 层次
            //         "RTD_SIDE",    // 要求靶距：长边
            //         "RTD_DISTANCE", // 要求靶距：短边
            //         "ATD_LONG",    // 实测靶距：长边
            //         "ATD_SHORT",   // 实测靶距：短边
            //         "CDEVIATION_LONG", // 偏差：长边
            //         "CDEVIATION_SHORT", // 偏差：短边
            //         "CTOLERANCE",   // 公差标准
            //         "LAYER_LONG",  // 层间极差：长边
            //         "LAYER_SHORT", // 层间极差：短边
            //         // "CORE_LONG",   // Core与Core之间极差：长边
            //         // "CORE_SHORT",  // Core与Core之间极差：短边
            //         "DIAGONAL_MAX", // 对角线：最大值
            //         "DIAGONAL_MIN", // 对角线：最小值
            //         "CDEVIATION_VALUE", // 偏差值
            //         // "LAYER_LEFT",  // 层间涨缩：左斜线
            //         // "LAYER_RIGHT", // 层间涨缩：右斜线
            //         // "CORE_LEFT",   // 对角线Core与Core：左斜线
            //         // "CORE_RIGHT",  // 对角线Core与Core：右斜线
            //         "CINITIAL_NG", // 判定
            //     ];
            // }
            
            sheetJson.forEach((item, index) => {
                if (item[0]) {
                    let obj = {
                    // 工序名称
                    CPROCESS_NAME: null,
                    // 白班总次数
                    CSHIFT_WHITE_COUNT: null,
                    // 白班不合次数
                    CSHIFT_WHITE_NG: null,
                    // 总数不合格率(白班)
                    COUNT_NG_RATE: null,
                    // 备注(白班)
                    CSHIFT_WHITE_REMARK: null,
                    // 晚班总次数
                    CSHIFT_NIGHT_COUNT: null,
                    // 晚班不合格次数
                    CSHIFT_NIGHT_NG: null,
                    // 总数不合格率(晚班)
                    COUNT_NIGHT_NG_RATE: null,
                    // 备注(晚班)
                    COUNT_NIGHT_REMARK: null,
                    // 添加数据的日期
                    THREED_DATETIME: null,
                    // 项目
                    ITEM: null,
                };
                item[3]=(item[3]*100).toFixed(0)+'%';
                item[7]=(item[7]*100).toFixed(0)+'%';
                item.forEach((item1, index1) => {
                    obj[keyArr[index1]] = item1
                })
                obj.THREED_DATETIME = this.form.date+'-'+idx
                this.tableData3.push(obj)
                }
                
            });
            // this.tableData2.push(this.tableData3)
        },
        parseShiftAndDate(input) {
            if (!input) {
                return
            }
            let shift = input.slice(-2);
            let trimmed = input.slice(0, -2);
            return {
                date: moment(trimmed).format('YYYY-MM-DD'),
                shift: shift
            };
        },
        // 列表数据
        exportAllDataEvent() {
            let params = {
                // ItemNo:this.ProductNo,
                Year: moment(this.date).format('YYYY'),
                Month: moment(this.date).format('MM'),
                PageIndex: 1,
                PageSize: this.pageParams.totalResult
            }

            getAll(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.$refs.xTable.exportData({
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
                "startTime": this.dataValue[0],
                "endTime": this.dataValue[1],
                PageIndex: this.pageParams.currentPage,
                PageSize: this.pageParams.pageSize
            }
            this.loading = true
            GetAllCountDatas(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                } else {
                    this.$message.error(res.data.msg || res.data.Content)
                }
                this.loading = false
            })

        },
        GetAllCountDatas_Dtl(row) {
            let params = {
                "cprocess_name": row.cprocess_name,
                "LAYER_TYPE": row.LAYER_TYPE,
                "THREED_DATETIME": row.THREED_DATETIME,
            }
            this.LAYER_TYPE = row.LAYER_TYPE
            this.tableData1 = []
            this.showEdit = true
            GetAllCountDatas_Dtl(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData1 = res.data.Datas
                } else {
                    this.$message.error(res.data.msg || res.data.Content)
                }
            })
        },
        //重置
        reset() {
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


    }
}
</script>
<style lang="scss">
.ThreeDimensionalStatistics {
    padding: 5px 10px 0px 10px;
    background: #fff;
    height: calc(100vh - 130px);

    .vxe-table--body-wrapper {
        height: calc(100vh - 255px);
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