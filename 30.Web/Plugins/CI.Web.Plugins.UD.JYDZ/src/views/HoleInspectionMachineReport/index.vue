<template>
    <div class="HoleInspectionMachineReport">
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
                        <span style="color: #333; font-size: 14px">LOT卡号: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入LOT号" clearable style="width: 140px;" v-model="formData.cmo_lot"></el-input>
                        &nbsp;&nbsp;&nbsp;
                    </div>
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">班次: &nbsp;</span>
                        <el-select size="mini" style="width: 120px;" v-model="formData.cshift_no" value-key="CWC_NAME"
                            clearable filterable placeholder="请选择班次">
                            <el-option v-for="item in deviceData" :key="item.value" :label="item.label"
                                :value="item.value">
                            </el-option>
                        </el-select>
                        &nbsp;&nbsp;&nbsp;
                    </div> 
                    <div style="margin-bottom: 10px;">
                        <span style="color: #333; font-size: 14px">型号: &nbsp;</span>
                        <el-input size="mini" placeholder="请输入型号" clearable style="width: 120px;"
                            v-model="formData.cequipment_model_name"></el-input>
                        &nbsp;&nbsp;&nbsp; 
                    </div>
                    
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
                        <!-- <el-button type="primary" size="mini" @click="showEdit = true">导入</el-button> -->
                        <el-upload ref="upload" action="#" style="margin-left: 10px;" :on-change="handleChange_upload"
                            :limit="1" :file-list="fileList_XLSX" :accept="'.xlsx,.xls'" :show-file-list="false"
                            :auto-upload="false">
                            <el-button slot="trigger" size="mini" type="primary">导入</el-button>
                        </el-upload>
                    </div>
                </div>
            </template>
        </vxe-toolbar>

        <vxe-table ref="xTable" border align="center" show-overflow keep-source :loading="loading" resizable
            :row-config="{ isHover: true, isCurrent: true }" :data="tableData"
            :edit-config="{ trigger: 'click', mode: 'row' }">
            <!-- <vxe-column type="checkbox" border fixed="left" width="80"></vxe-column> -->
            <vxe-column type="seq" border fixed="left" title="序号" width="80"></vxe-column>
            <vxe-column field="THM_DATETIME" title="日期" min-width="120">
                <template #default="{ row }">{{ moment(row.THM_DATETIME).format('YYYY-MM-DD') }}</template>
            </vxe-column>
            <vxe-column field="CSHIFT_NO" title="班次" min-width="100">
            </vxe-column>
            <vxe-column field="CEQUIPMENT_MODEL_NAME" title="型号" min-width="120">
            </vxe-column>
            <vxe-column field="CMO_LOT" title="LOT卡号" min-width="120">
            </vxe-column>
            <vxe-column field="HOLE_PATH_MIN" title="最小孔径" min-width="80">
            </vxe-column>
            <vxe-column field="TRA_SPEED" title="传输速度" min-width="80">
            </vxe-column>
            <vxe-column field="CHECK_NUM" title="检查数量" min-width="80">
            </vxe-column>
            <vxe-column field="QTY_NUM" title="不良数量" min-width="80">
            </vxe-column>
            <vxe-column field="QTY_RATE" title="不良率" min-width="80">
            </vxe-column>
            <vxe-colgroup title="不良点">
                <vxe-column field="QTY_HOLE_MANY" title="多孔" min-width="80"></vxe-column>
                <vxe-column field="QTY_HOLE_FEW" title="少孔" min-width="80"></vxe-column>
                <vxe-column field="QTY_HOLE_BIG" title="孔大" min-width="80"></vxe-column>
                <vxe-column field="QTY_HOLE_SMALL" title="孔小" min-width="80"></vxe-column>
                <vxe-column field="QTY_HOLE_PNO" title="孔未透" min-width="80"></vxe-column>
                <vxe-column field="QTY_BURR" title="披锋" min-width="80"></vxe-column>
                <vxe-column field="QTY_HOLE_PLUG" title="孔塞" min-width="80"></vxe-column>
                <vxe-column field="QTY_BREAK" title="断刀" min-width="80"></vxe-column>
                <vxe-column field="QTY_HOLE_LOSE" title="孔损" min-width="80">
                </vxe-column>
            </vxe-colgroup>
            <vxe-column field="CINITIAL_NG" title="结果判定" min-width="120">
                </vxe-column>
                <vxe-column field="QTY_HANDLE" title="不合格品处理" min-width="150">
                </vxe-column>
            <!-- <vxe-column fixed="right" title="操作" width="120">
                <template #default="{ row }">
                    <el-button size="mini" type="text" @click="GetAllTHMDatas_Dtl(row)">详情</el-button>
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
                            :limit="1" :file-list="fileList_XLSX" :accept="'.xlsx,.xls'" :show-file-list="true"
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
import { getAll, GetWcInfo, GetAllTHMDatas, SaveTHMData } from "./Api";
import * as XLSX from 'xlsx'
import { getLocalStorageStore } from '@/util/setStore'
import moment from 'moment'
export default {
    name: 'HoleInspectionMachineReport',
    components: {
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
                "cequipment_model_name": "",
                "cmo_lot": "",
                "cshift_no": "",
                "condition": "",
            },
            form: {
                "date": "",
                "CSHIFT_NO": "",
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
            deviceData: [{ value: '白班', label: '白班' },
                { value: '晚班', label: '晚班' },],
            workingShift: [
                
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
        // GetWcInfo() {
        //     GetWcInfo().then(res => {
        //         if (res.code == 200 && res.data.Success) {
        //             this.deviceData = res.data.Datas
        //         } else {
        //             this.$message.error(res.data.msg || res.data.Content)
        //         }
        //     })
        // },

        close() {
            this.showEdit = false
        },
        submitForm() {

        },
        async handleChange_upload(file, fileList) {
            this.tableData3 = []
            this.readExcelFile(file.raw).then(res => {
                res.forEach((item, idx) => {
                    this.form = {
                        "date": item[1][1],
                        "CSHIFT_NO": item[1][17],
                    },
                        item.splice(0, 4)//删除表头
                    this.excelDataToJson(item, idx + 1);
                    SaveTHMData(this.tableData3).then(res => {
                        if (res.code == 200 && res.data.Success) {
                            this.$message.success('导入成功')
                            this.getAll()
                        } else {
                            this.$message.error(res.data.msg || res.data.Content)
                        }
                    })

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
                        // const fileData = event.target.result;
                        // const workbook = XLSX.read(fileData, { type: "binary" });
                        // this.nameData = []
                        // const allSheets = workbook.SheetNames.map((wsname) => {
                        //     if (wsname == '月度总计') {
                        //         return
                        //     }
                        //     const worksheet = workbook.Sheets[wsname];
                        //     this.nameData.push(wsname)
                        //     const sheetJson = XLSX.utils.sheet_to_json(worksheet, { header: 1, defval: null });
                        //     return sheetJson;
                        // });
                        const fileData = event.target.result;
                        const workbook = XLSX.read(fileData, {
                            type: "binary",
                        });
                        //表格是有序列表，因此可以取多个 Sheet，这里取第一个 Sheet
                        const wsname = workbook.SheetNames[0];
                        //将表格内容生成 json 数据
                        /**** 
                            header：1  表示生成二维数组（即一行一行的数据，与在execl中的行列对应）; 
                            defval:null 表格空白格给默认值为null（值可任意给）
                        ****/
                        const sheetJson = XLSX.utils.sheet_to_json(workbook.Sheets[wsname], { header: 1, defval: null });
                        // 标准化 JSON 数据
                        console.log('sheetJson', sheetJson);
                        resolve([sheetJson]);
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
                'CEQUIPMENT_MODEL_NAME',
                'CMO_LOT',
                'HOLE_PATH_MIN',
                'TRA_SPEED',
                'CHECK_NUM',
                'QTY_NUM',
                "QTY_RATE",
                'QTY_HOLE_MANY',
                'QTY_HOLE_FEW',
                'QTY_HOLE_BIG',
                'QTY_HOLE_SMALL',
                'QTY_HOLE_PNO',
                'QTY_BURR',
                'QTY_HOLE_PLUG',
                'QTY_BREAK',
                'QTY_HOLE_LOSE',
                'CINITIAL_NG',
                'QTY_HANDLE',
            ];
            sheetJson.forEach((item, index) => {
                if (item[0]) {
                    item[6]= (item[5]/item[4]).toFixed(2)*100
                    let obj = {
                        // 型号
                        CEQUIPMENT_MODEL_NAME: null,
                        // LOT卡号
                        CMO_LOT: null,
                        // 最小孔径
                        HOLE_PATH_MIN: null,
                        // 传输速度
                        TRA_SPEED: null,
                        // 检查数量
                        CHECK_NUM: null,
                        // 不良数量
                        QTY_NUM: null,
                        // 不良率
                        QTY_RATE: null,
                        // 不良点：多孔
                        QTY_HOLE_MANY: null,
                        // 不良点：少孔
                        QTY_HOLE_FEW: null,
                        QTY_HOLE_FEW: null,
                        // 不良点：孔大
                        QTY_HOLE_BIG: null,
                        QTY_HOLE_BIG: null,
                        // 不良点：孔小
                        QTY_HOLE_SMALL: null,
                        QTY_HOLE_SMALL: null,
                        // 不良点：孔未透
                        QTY_HOLE_PNO: null,
                        QTY_HOLE_PNO: null,
                        // 不良点：披锋
                        QTY_BURR: null,
                        QTY_BURR: null,
                        // 不良点：孔塞
                        QTY_HOLE_PLUG: null,
                        QTY_HOLE_PLUG: null,
                        // 不良点：断刀
                        QTY_BREAK: null,
                        QTY_BREAK: null,
                        // 不良点：孔损
                        QTY_HOLE_LOSE: null,
                        QTY_HOLE_LOSE: null,
                        // 结果判定
                        CINITIAL_NG: null,
                        CINITIAL_NG: null,
                        // 不合格品处理
                        QTY_HANDLE: null,
                        // 日期
                        THM_DATETIME: null,
                        // 班次
                        CSHIFT_NO: null,
                    };
                    item.forEach((item1, index1) => {
                        obj[keyArr[index1]] = item1
                    })
                    obj.THM_DATETIME = this.form.date
                    obj.CSHIFT_NO = this.form.CSHIFT_NO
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
            GetAllTHMDatas(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.tableData = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                } else {
                    this.$message.error(res.data.msg || res.data.Content)
                }
                this.loading = false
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
.HoleInspectionMachineReport {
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