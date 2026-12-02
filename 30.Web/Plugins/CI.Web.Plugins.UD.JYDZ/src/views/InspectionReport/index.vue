<template>
    <div :class="isCilent ? 'InspectionReport InspectionReport1' : 'InspectionReport'
        ">
        <!-- 表头 -->
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display: flex; align-items: center">
                    <div style="display: flex; align-items: center">
                        <span>班次：</span>
                        <el-select filterable style="width: 70%" size="mini" v-model="classes">
                            <el-option v-for="item in product" :key="item.CID" :label="item.CSHIFT"
                                :value="item.CSHIFT">
                            </el-option>
                        </el-select>
                    </div>
                    <!-- 流程卡号 -->
                    <div style="display: flex; align-items: center">
                        <span>流程卡号：</span>
                        <el-input v-model="listP" style="width: 70%" placeholder="请输入流程卡号" size="mini"></el-input>
                    </div>
                    <!-- 产品型号 -->
                    <div style="display: flex; align-items: center;margin-left:20px">
                        <span>型号：</span>
                        <el-input style="width: 65%;" size="mini" v-model="typeValue" @keyup.enter.native="screenBtn"
                            placeholder="产品编码/型号" />
                    </div>
                    <!-- 时间 -->
                    <div style="display: flex; align-items: center;">
                        <span>时间：</span>
                        <el-date-picker style="width: 80%" size="mini" v-model="dataValue"
                            value-format="yyyy-MM-dd HH:mm:ss" type="datetimerange" align="right" :default-time="[
                                timeDate,
                                timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
                            ]">
                        </el-date-picker>
                    </div>
                </div>
            </template>
            <template #tools>
                <div style="display: flex; align-items: center">
                    <vxe-button size="mini" status="primary" content="查询" icon="el-icon-search"
                        @click="screenBtn"></vxe-button>
                    <vxe-button status="info" content="重置" @click="reset" size="mini"
                        icon="el-icon-refresh-right"></vxe-button>
                    <vxe-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</vxe-button>
                </div>
            </template>
        </vxe-toolbar>
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display: flex; align-items: center">
                    <div style="display: flex; align-items: center">
                        <span>模板：</span>
                        <el-select filterable clearable style="width: 70%" value-key="CTEMPLATE_ID" v-model="formwork"
                            @focus="formworkValue('')" size="mini" :filter-method="formworkValue">
                            <el-option v-for="(item, i) in formworkOption" :key="item.CTEMPLATE_ID"
                                :label="item.CTEMPLATE_NAME" :value="item">
                            </el-option>
                        </el-select>
                    </div>
                    <!-- 检验类型 -->
                    <div style="display: flex; align-items: center">
                        <span>检验结果：</span>
                        <el-select v-model="valueJG" style="width: 66%" filterable clearable placeholder="检验结果"
                            size="mini">
                            <el-option label="合格" value="1"> </el-option>
                            <el-option label="不合格" value="2"> </el-option>
                        </el-select>
                    </div>
                    <!-- 产品型号 -->
                    <div style="display: flex; align-items: center;margin-left:5px">
                        <span>备注：</span>
                        <el-input style="width: 65%;" size="mini" v-model="remark" @keyup.enter.native="screenBtn"
                            placeholder="备注" />
                    </div>
                    <!-- 工单号 -->
                    <!-- <div style="display:flex;align-items:center;">
                    <span>工单：</span>
                    <el-input
                        style="width:65%; margin: 0 5px"
                        size="mini"
                        v-model="orderValue"
                        @keyup.enter.native="screenBtn"
                        placeholder="工单号"
                    />
                </div> -->
                </div>
            </template>
        </vxe-toolbar>

        <vxe-table border ref="xTable1" :data="tableData" keep-source :export-config="{}" show-overflow
            class="mytable-scrollbar" max-height="75%" resizable :row-config="{ isHover: true, isCurrent: true }"
            show-footer :footer-method="footerMethod" :loading="loading">
            <vxe-column v-for="(config, index) in tableColumn" :key="index" :field="config.field" :title="config.title"
                :width="config.width" :fixed="config.fixed">
                <template #default="{ row }">
                    <el-button v-if="config.title == '复检次数'" type="text" size="mini"
                        @click="handleClick(row, row[config.field])">{{ row[config.field] || 0 }}</el-button>
                    <span v-else :style="{
                        color:
                            row[config.field] == '不合格' || row[config.field] == 'Rej'
                                ? 'red'
                                : '',
                    }">{{ row[config.field] }}</span>
                </template>
            </vxe-column>
            <vxe-column title="操作" width="140" fixed="right" v-if="tableData.length">
                <template #default="{ row }">
                    <el-button type="text" size="mini" @click="export_part(row, 'Excel')">导出Excel</el-button>
                    <el-button type="text" size="mini" @click="export_part(row, 'Pdf')">导出pdf</el-button>
                    <!-- <el-button type="text" size="mini" @click="handleClick(row)">详情</el-button> -->
                </template>
            </vxe-column>
        </vxe-table>
        <!-- 分页 -->
        <vxe-pager align="right" size="small" @page-change="pageChange" :current-page.sync="pageParams.currentPage"
            :page-size.sync="pageParams.pageSize" :total="Number(pageParams.totalResult)" :layouts="[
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
        <!-- <iframe id="iframe" sandbox="allow-scripts allow-top-navigation allow-same-origin allow-popups" 
            frameborder="0"
            style=" z-index: 1000;height:560px;width:100%">
        </iframe> -->
        <vxe-modal v-model="showEdit" width="90%" height="90%" @close="cancel1('form')" showFooter show-zoom
            destroy-on-close>
            <template #title>
                <span>复检情况</span>
            </template>
            <template #default>
                <vxe-table border ref="xTable1" :data="tableData1" keep-source :export-config="{}" show-overflow
                    class="mytable-scrollbar" max-height="75%" resizable
                    :row-config="{ isHover: true, isCurrent: true }">
                    <vxe-column v-for="(config, index) in tableColumn" :key="index" :field="config.field"
                        :title="config.title" :width="config.width" :fixed="config.fixed">
                        <template #default="{ row }">
                            <el-button v-if="config.title == '复检次数'" type="text" size="mini">{{ row[config.field] || 0
                                }}</el-button>
                            <span v-else :style="{
                                color:
                                    row[config.field] == '不合格' || row[config.field] == 'Rej'
                                        ? 'red'
                                        : '',
                            }">{{ row[config.field] }}</span>
                        </template>
                    </vxe-column>
                </vxe-table>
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
    GetReport,
    GetIpqcTemp,
    GetReportInfo,
    ExportExcel,
    ExportPdf,
} from "./Api";
import { ElMapExportTable } from "table-excel";
import moment from "moment";
import { getCookie } from "@/util/setStore";
export default {
    name: "InspectionReport",
    components: {},
    data() {
        return {
            remark: '',//备注
            moment,
            dataValue: [],
            formworkOption: [],
            showModal: false, //弹窗
            valueMI: "", //检验类型
            formwork: "", //工序
            valueJG: "", //工序
            orderValue: "", //工单号
            typeValue: "", //产品型号
            //  templateType: [], //下拉框值
            keyword: "", //关键词搜索
            tableData: [], //表单数据
            tableData1: [], //表单数据
            tableColumn: [],
            showEdit: false, //弹窗
            statusValue: "",
            listP: "", //流程卡号
            product: [
                {
                    CID: "",
                    CSHIFT: "全部",
                },
                {
                    CID: 1,
                    CSHIFT: "白班",
                },
                {
                    CID: 2,
                    CSHIFT: "晚班",
                },
            ], //班次
            result: "",
            resultOptions: [
                { label: "全部", value: 0 },
                { label: "合格", value: 1 },
                { label: "不合格", value: 2 },
            ],
            classes: "", //班次

            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 10,
            }, //分页
            typeId: [
                {
                    lable: 1,
                    value: "首件",
                },
                {
                    lable: 2,
                    value: "巡检",
                },
            ], //检验类型
            id: 0, //post提交
            title: "",
            explain: "", //文本域
            loading: false,
            loading1: false,
            Records: [], //复选框
        };
    },

    computed: {
        isCilent() {
            return getCookie("client") ? true : false;
        },
        timeDate() {
            let timeDate = new Date();
            let Y = timeDate.getFullYear();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate();
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;
            if (H >= 8 && H < 20) {
                return "08:00:00";
            } else {
                return "20:00:00";
            }
        },
    },

    created() {
        this.GetIpqcTemp1(); //ipqc模板
        this.setTimeValue();
        this.result = this.resultOptions[0].value;
        this.classes = this.product[0].CSHIFT;
    },
    mounted() {
        // this.GetReport()
    },
    methods: {
        cancel1() {
            this.tableData1 = [];
            this.showEdit = false;
        },
        handleClick(row, sum) {
            // if(!sun){
            //   return
            // }
            let params = {
                cid: row.CID,
                pageIndex: 1,
                pageSize: 10000,
            };
            GetReportInfo(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    res.data.Datas.forEach((item) => {
                        if (item.检验时间 == null) {
                            item.检验时间 = "";
                        }

                        if (item.检验结果 == "1") {
                            item.检验结果 = "合格";
                        } else if (item.检验结果 == "2") {
                            item.检验结果 = "不合格";
                        } else {
                            item.检验结果 = "";
                        }
                    });
                    this.tableData1 = res.data.Datas;
                } else {
                    this.$message.error(res.data.Content);
                }
            });
            this.showEdit = true;
        },
        export_part(row, type) {
            // var obj = {}
            // this.filterData.forEach(element => {
            //   obj[element.desc == '' ? element.key : element.desc] = element.value
            // });
            const params = {
                Parameter: {
                    id: row.CID,
                },
                TemplateNo: this.formwork.CTEMPLATE_NAME,
            };
            if (type == "Excel") {
                ExportExcel(params)
                    .then((res) => {
                        let result = res;
                        let blob = new Blob([result], { type: "application/vnd.ms-excel" });
                        let url = window.URL.createObjectURL(blob);
                        let link = document.createElement("a");
                        link.download = this.formwork.CTEMPLATE_NAME + ".xls";
                        link.href = url;
                        link.click();
                    })
                    .catch((error) => {
                        this.$message.error(error);
                    });
            } else {
                ExportPdf(params)
                    .then((res) => {
                        let result = res;
                        let blob = new Blob([result], { type: "application/pdf" });
                        let url = window.URL.createObjectURL(blob);
                        let link = document.createElement("a");
                        link.download = this.formwork.CTEMPLATE_NAME + ".pdf";
                        link.href = url;
                        link.click();
                    })
            }
        },
        sumNum(list, field) {
            let count = 0;
            list.forEach((item) => {
                count += Number(item[field]);
            });
            return count;
        },

        footerMethod({ columns, data }) {
            const sums = [];
            columns.forEach((column, columnIndex) => {
                if (columnIndex === 0) {
                    sums.push("和值");
                } else {
                    let sumCell = null;
                    switch (column.property) {
                        case "检查数量":
                            sumCell = this.sumNum(data, column.property);
                            break;
                    }
                    sums.push(sumCell);
                }
            });
            // 返回一个二维数组的表尾合计
            return [sums];
        },

        exportAllDataEvent() {
            if (this.formwork == "" || this.formwork == "0") {
                this.$message.error("请先选择模板");
                return;
            }
            this.loading = true;
            let params = {
                templateId: this.formwork == "" ? "0" : this.formwork.CTEMPLATE_ID,
                cmoLot: this.listP,
                orderNo: this.orderValue,
                itemNo: this.typeValue,
                CRESULT: this.valueJG || 0,
                cshift: this.classes == "全部" ? "" : this.classes,
                startDt: this.dataValue[0],
                endDt: this.dataValue[1],
                pageIndex: 1,
                pageSize: this.pageParams.totalResult,
                remark: this.remark,
            };
            console.log(params);
            GetReport(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    res.data.Datas.forEach((item) => {
                        if (item.检验时间 == null) {
                            item.检验时间 = "";
                        }
                        if (item.检验结果 == "1") {
                            item.检验结果 = "合格";
                        } else if (item.检验结果 == "2") {
                            item.检验结果 = "不合格";
                        } else {
                            item.检验结果 = "";
                        }
                        Object.defineProperty(item, "CID", {
                            enumerable: false, // 设置为不可枚举
                            configurable: true, // 可以重新配置这个属性
                            writable: true, // 可以修改这个属性的值
                            value: item.CID, // 保持原来的值不变
                        });
                    });
                    const column = [
                        ...this.tableColumn.map((item) => {
                            return { title: item.title, dataIndex: item.field };
                        }),
                    ];
                    const data = res.data.Datas;
                    const instance = new ElMapExportTable({
                        column,
                        data,
                        setColumnStyle({ columnIndex }) {
                            return { width: 10 };
                        },
                    });

                    instance.download(res.data.Datas[0].CTEMPLATE_NAME);
                    this.loading = false;
                } else {
                    this.$message.error(res.data.Content);
                }
            });
            this.loading = false;
        },

        getTime(date) {
            if (date == null) {
                return;
            }
            var dateString = new Date(date); // 注意js里面的getMonth是从0开始的
            let mouth =
                dateString.getMonth() + 1 < 10
                    ? "0" + (dateString.getMonth() + 1)
                    : dateString.getMonth() + 1;
            let D =
                dateString.getDate() < 10
                    ? "0" + dateString.getDate()
                    : dateString.getDate();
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
                mouth +
                "-" +
                D +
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
            if (this.timeDate === "08:00:00") {
                this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
                this.dataValue[1] = `${Y}-${M}-${D} 20:00:00`;
            } else {
                // 使用 moment.js 来计算下一天的日期
                let nextDay = currentDate.clone().add(1, "days");
                let nextDayMonth = nextDay.month() + 1;
                let nextDayDate = nextDay.date();

                // 格式化下一天的月份和日期
                nextDayMonth =
                    nextDayMonth < 10 ? `0${nextDayMonth}` : nextDayMonth.toString();
                nextDayDate =
                    nextDayDate < 10 ? `0${nextDayDate}` : nextDayDate.toString();

                this.dataValue[0] = `${Y}-${M}-${D} ${this.timeDate}`;
                this.dataValue[1] = `${Y}-${nextDayMonth}-${nextDayDate} 08:00:00`;
            }
        },

        //ipqc模板
        GetIpqcTemp1() {
            let params = {
                condition: this.formwork,
                number: 100,
            };
            GetIpqcTemp(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    console.log(res);
                    this.formworkOption = res.data.Datas;
                } else {
                    this.$message.error("获取数据失败");
                }
            });
        },

        // 模糊搜索
        formworkValue(val) {
            let params = {
                condition: val,
                number: 20,
            };
            GetIpqcTemp(params).then((res) => {
                if (res.code == 200 && res.data.Success) {
                    this.formworkOption = res.data.Datas;
                    console.log(this.formworkOption);
                } else {
                    this.$message.error("获取数据失败");
                }
            });
        },

        GetReport() {
            let params = {
                templateId: this.formwork == "" ? "0" : this.formwork.CTEMPLATE_ID,
                cmoLot: this.listP,
                orderNo: this.orderValue,
                itemNo: this.typeValue,
                CRESULT: this.valueJG || 0,
                cshift: this.classes == "全部" ? "" : this.classes,
                startDt: this.dataValue[0],
                endDt: this.dataValue[1],
                pageIndex: this.pageParams.currentPage,
                pageSize: this.pageParams.pageSize,
                remark: this.remark,
            };
            GetReport(params).then((res) => {
                if (res.code === 200 && res.data.Success) {
                    if (res.data.Datas == null || res.data.Datas.length == 0) {
                        this.tableData = [];
                        this.loading = false;
                    }
                    if (res.data.Datas.length === 0) {
                        return;
                    }
                    res.data.Datas.forEach((item) => {
                        if (item.检验时间 == null) {
                            item.检验时间 = "";
                        }

                        if (item.检验结果 == "1") {
                            item.检验结果 = "合格";
                        } else if (item.检验结果 == "2") {
                            item.检验结果 = "不合格";
                        } else {
                            item.检验结果 = "";
                        }
                        Object.defineProperty(item, "CID", {
                            enumerable: false, // 设置为不可枚举
                            configurable: true, // 可以重新配置这个属性
                            writable: true, // 可以修改这个属性的值
                            value: item.CID, // 保持原来的值不变
                        });
                        delete item.CSEQ;
                    });
                    this.tableData = res.data.Datas;
                    delete res.data.Datas[0].CTEMPLATE_NAME;
                    for (const key in res.data.Datas[0]) {
                        this.tableColumn.push({
                            field: key,
                            title: key,
                            width: "120",
                        });
                    }
                    this.pageParams.totalResult = res.data.TotalRows;
                    this.loading = false;
                } else {
                    this.$message(res.data.Content);
                }
                this.loading = false;
            });
        },

        // 重置
        reset() {
            this.loading = true;
            (this.valueMI = ""), (this.formwork = ""), (this.classes = ""); //班次
            (this.orderValue = ""), (this.tableColumn = []);
            (this.typeValue = ""),
                (this.listP = ""), //流程卡号
                this.setTimeValue();
            this.$set(this.dataValue);
            this.GetReport();
        },

        // 筛选
        screenBtn() {
            if (this.formwork == "" || this.formwork == "0") {
                this.$message.error("请先选择模板");
                return;
            }
            this.loading = true;
            this.tableColumn = [];
            this.pageParams.currentPage = 1;
            this.GetReport();
        },
        //分页
        pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize;
            this.tableColumn = [];
            this.GetReport();
        },
    },
};
</script>
<style lang="scss">
.InspectionReport {
    padding: 5px 10px 0px 10px;
    background: #fff;
    height: calc(100vh - 115px);

    .vxe-table--body-wrapper {
        height: calc(100vh - 369px);
    }

    .vxe-table--render-default .vxe-body--column>.vxe-cell {
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        line-height: 3;
    }
}

.InspectionReport1 {
    height: calc(100vh - 29px);

    //用表格高度去撑起
    .vxe-table--body-wrapper {
        height: calc(100vh - 245px);
    }
}
</style>