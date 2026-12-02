<template>
    <div class="inspectQuery1">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex;align-items:center;">
                    <!-- 工序 -->
                    <div style="display:flex;align-items:center; ">
                        <span>工序：</span>
                        <el-select v-model="processes" style="width:150px" filterable clearable placeholder="请选择工序"
                            size="mini" :filter-method="GetQMLinkProcessList" @focus="GetQMLinkProcessList('')">
                            <el-option v-for="item in processesData" :key="item.CPROCESS_ID" :label="item.CPROCESS_NAME"
                                :value="item.CPROCESS_ID">
                            </el-option>
                        </el-select>
                    </div>

                    <!-- 产品型号 -->
                    <div style="display:flex;align-items:center;">
                        <span>型号：</span>
                        <el-input style="width: 150px; margin: 0 5px" size="mini" clearable v-model="typeValue"
                            @keyup.enter.native="screenBtn" placeholder="产品编码/型号" />
                    </div>
                    <!-- 流程卡号 -->
                    <div style="display:flex;align-items:center;">
                        <span>流程卡号：</span>
                        <!-- <el-select clearable :filter-method="getWorkCmo" filterable style="width: 50%" size="mini" v-model="listP">
              <el-option v-for="item in workCmo" :key="item.CID" :label="item.CMO_LOT" :value="item.CMO_LOT">
              </el-option>
            </el-select> -->
                        <el-input style="width:150px;" size="mini" clearable v-model="listP" placeholder="流程卡号" />
                    </div>
                    <!-- 时间 -->
                    <div style="display:flex;align-items:center;">
                        <span>时间：</span>
                        <el-date-picker style="width: 310px" size="mini" v-model="dataValue"
                            value-format="yyyy-MM-dd HH:mm:ss" type="datetimerange" align="right" :default-time="[
                                timeDate,
                                timeDate === '20:00:00' ? '08:00:00' : '20:00:00',
                            ]">
                        </el-date-picker>
                    </div>
                </div>
            </template>
            <template #tools>
                <div style="display:flex;align-items:center;">
                    <el-button size="mini" type="primary" content="查询" icon="el-icon-search"
                        @click="screenBtn">查询</el-button>
                    <el-button type="info" content="重置" @click="reset" size="mini"
                        icon="el-icon-refresh-right">重置</el-button>
                    <el-button size="mini" icon="el-icon-upload" @click="exportAllDataEvent">导出</el-button>
                </div>
            </template>
        </vxe-toolbar>
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="display:flex;align-items:center;">
                    <div style="display:flex;align-items:center;">
                        <span>模板：</span>
                        <el-select filterable style="width: 150px" clearable v-model="formwork" size="mini"
                            :filter-method="formworkValue" @focus="formworkValue('')">
                            <el-option v-for="item in formworkOption" :key="item.CTEMPLATE_ID"
                                :label="item.CTEMPLATE_NAME" :value="item.CTEMPLATE_ID">
                            </el-option>
                        </el-select>
                    </div>
                    <!-- 工单号 -->
                    <div style="display:flex;align-items:center;">
                        <span>工单：</span>
                        <el-input style="width:150px; margin: 0 5px" size="mini" clearable v-model="orderValue"
                            @keyup.enter.native="screenBtn" placeholder="工单号" />
                    </div>
                    <!-- 检验类型 -->
                    <div style="display:flex;align-items:center;">
                        <span>检验类型：</span>
                        <el-select v-model="valueMI" style="width:150px" filterable clearable placeholder="请选择检验类型"
                            size="mini">
                            <el-option v-for="item in typeId" :key="item.Code" :label="item.Name" :value="item.Code">
                            </el-option>
                        </el-select>
                    </div>
                    <!-- 检验结果 -->
                    <div style="display:flex;align-items:center; ">
                        <span>检验状态：</span>
                        <el-select v-model="valueJG" style="width:120px" filterable clearable placeholder="检验状态"
                            size="mini">
                            <el-option label="已检验" value="1">
                            </el-option>
                            <el-option label="待检验" value="2">
                            </el-option>
                        </el-select>
                    </div>

                    <div style="display:flex;align-items:center; ">
                        <span>班次：</span>
                        <el-select clearable filterable style="width: 120px" size="mini" v-model="classes">
                            <el-option v-for="item in product" :key="item.CID" :label="item.CSHIFT"
                                :value="item.CSHIFT == '' ? '' : (item.CSHIFT == '白班' ? '白班' : '晚班')">
                            </el-option>
                        </el-select>
                    </div>

                    <!-- 审核结果 -->
                    <div style="display:flex;align-items:center;">
                        <span>审核结果：</span>
                        <el-select v-model="cstatus" style="width:120px" clearable placeholder="全部" size="mini">
                            <el-option label="全部" value="0"></el-option>
                            <el-option label="待审核" value="1"></el-option>
                            <el-option label="已审核" value="2"></el-option>
                        </el-select>
                    </div>
                </div>

            </template>
        </vxe-toolbar>

        <vxe-table border ref="xTable1" show-overflow :data="tableData" resizable
            :row-config="{ isHover: true, isCurrent: true }" :export-config="{}" class="mytable-scrollbar"
            :footer-method="footerMethod" :loading="loading" show-footer>
            <vxe-column align="center" type="seq" title="序号" width="50" fixed="left"></vxe-column>
            <vxe-column align="center" sortable field="CINSPECT_TYPE" title="检验类型" width="100"
                fixed="left"></vxe-column>
            <vxe-column align="center" sortable field="CINSPECT_TIME" title="检验时间" show-overflow width="150">
                <template #default="{ row }">
                    <span>{{ getTime(row.CINSPECT_TIME) }}</span>
                </template>
            </vxe-column>

            <vxe-column align="center" sortable field="CPROCESS_NAME" title="工序" width="70" fixed="left"></vxe-column>
            <vxe-column align="center" sortable field="CITEM_NO" title="产品型号" width="100" show-overflow></vxe-column>

            <vxe-column align="center" sortable field="CTEMPLATE_NAME" title="模板名称" width="180"
                show-overflow></vxe-column>

            <vxe-column align="center" sortable field="CMO_LOT" title="流程卡号" width="150" show-overflow></vxe-column>

            <vxe-column align="center" sortable field="CUSTOMER_CODE" title="客户代码" width="100"
                show-overflow></vxe-column>

            <vxe-column align="center" sortable field="CSHIFT" title="班次" width="70" show-overflow></vxe-column>
            <vxe-column align="center" sortable field="CINSPECT_QTY" title="检查数量" width="100"
                show-overflow></vxe-column>

            <vxe-column align="center" sortable field="CRESULT_COUNT" title="不良数量" width="100" show-overflow>
                <!-- <template #default="{ row }">
          <el-button type="text" size="mini" @click="handleClick(row,row.CRESULT_COUNT)">{{
    row.CRESULT_COUNT || 0 }}</el-button>
          
        </template> -->
            </vxe-column>
            <vxe-column align="center" sortable field="CDISPLAY_NAME" title="检验人" width="90" show-overflow></vxe-column>

            <vxe-column align="center" sortable field="CRESULT" title="检验结果" show-overflow width="100">
                <template #default="{ row }">
                    <span v-if="row.CRESULT == 1">合格</span>
                    <span v-else style="color:red;">不合格</span>
                </template>
            </vxe-column>

            <vxe-column align="center" sortable field="CCHECK_TIME" title="审核时间" width="150" show-overflow>
                <template #default="{ row }">
                    <span>{{ getTime(row.CCHECK_TIME) }}</span>
                </template>
            </vxe-column>

            <vxe-column align="center" sortable field="CCHECK_DISPLAY_NAME" title="审核人" width="90"
                show-overflow></vxe-column>

            <vxe-column align="center" sortable field="CCHECK_REMARK" title="审核说明" width="100"
                show-overflow></vxe-column>
            <vxe-column align="center" sortable field="CSTATUS" title="审核结果" show-overflow width="100">
                <template #default="{ row }">
                    <span v-if="row.CSTATUS == 0">待检验</span>
                    <span v-else-if="row.CSTATUS == 1">待审核</span>
                    <span v-else-if="row.CSTATUS == 2">审核通过</span>
                    <span v-else-if="row.CSTATUS == 3" style="color:red">审核不通过</span>
                    <span v-else-if="row.CSTATUS == 4">物理实验室待审核</span>
                </template>
            </vxe-column>
            <vxe-column align="center" sortable field="CREMARK" title="备注" width="120" show-overflow></vxe-column>

            <vxe-column align="center" sortable title="操作" show-overflow width="250" fixed="right">
                <template #default="{ row }">
                    <el-button type="text" @click="edit(row)">项目详情</el-button>
                    <el-button type="text" size="mini" @click="export_part(row, 'Excel')">导出Excel</el-button>
                    <el-button type="text" size="mini" @click="export_part(row, 'Pdf')">导出pdf</el-button>
                    <el-button type="text" style="color: red;" @click="delBtn(row)">删除</el-button>
                </template>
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
        <!-- 审核弹窗 -->
        <vxe-modal v-model="showModal" v-if="showModal" width="700" :title="title">
            <template #default>
                <div>
                    <h3 style="color: #4d7a05" v-if="title == '通过'">审核通过</h3>
                    <h3 style="color: #d9001b" v-else>审核驳回</h3>
                </div>
                <vxe-textarea v-model="explain" placeholder="请输入审核说明" size="medium" maxlength="600" showWordCount
                    resize="none" rows="10" cols="90"></vxe-textarea>
                <div style="text-align: right; margin-top: 10px; margin-right: 20px">
                    <vxe-button type="submit" status="primary" @click="submitForm" text-align="right">提交</vxe-button>
                    <vxe-button type="reset" @click="cancel" style="text-align: right">取消</vxe-button>
                </div>
            </template>
        </vxe-modal>

        <!-- 详情弹窗 -->
        <vxe-modal v-model="showEdit" v-if="showEdit" width="1100" @close="close('form')" :title="row.CTEMPLATE_NAME">

            <template #default>
                <vxe-toolbar custom>
                    <template #tools>
                        <el-button size="small" style="background: #409EFF;color:#fff" slot="append" type="primary"
                            @click="handleUpload">
                            导出
                        </el-button>
                    </template>
                </vxe-toolbar>
                <vxe-table ref="xTable2" border align="center" height="600" show-overflow keep-source
                    :loading="loading1" :column-config="{ resizable: true }" :row-config="{ isHover: true }"
                    :data="tableData1">
                    <vxe-column sortable align="left" width="80" field="CSEQ" title="排序" fixed="left">
                        <template #default="{ row }">
                            <span :style="{ color: row.CCOLOR }">{{ row.CSEQ }}</span>
                        </template>
                    </vxe-column>

                    <vxe-column sortable align="left" width="150" field="CTEMPLATE_ITEM_NAME" title="项目名称" fixed="left">
                        <template #default="{ row }">
                            <span :style="{ color: row.CCOLOR }">{{ row.CTEMPLATE_ITEM_NAME }}</span>
                        </template>
                    </vxe-column>

                    <vxe-column sortable align="left" width="250" field="CINPUT_VALUE" title="录入值">
                        <template #default="{ row }">

                            <div v-if="Array.isArray(row.CINPUT_VALUE)"
                                :style="{ display: 'flex', flexWrap: 'wrap', color: row.CCOLOR }">

                                <el-input :disabled="true" style="width: 30%" v-for="(item, index) in row.CINPUT_VALUE"
                                    :value="item" :key="index" />

                            </div>
                            <span v-else :style="{ color: row.CCOLOR }">{{ row.CINPUT_VALUE }}</span>
                        </template>
                    </vxe-column>

                    <vxe-column sortable align="left" field="CRESULT" width="120" title="结果">
                        <template #default="{ row }">
                            <span v-if="row.CRESULT == 1">合格</span>
                            <span v-if="row.CRESULT == 0" style="color:red;">不合格</span>
                        </template>
                    </vxe-column>

                    <vxe-column sortable align="left" width="80" field="CUNIT" title="单位">
                        <template #default="{ row }">
                            <span :style="{ color: row.CCOLOR }">{{ row.CUNIT }}</span>
                        </template>
                    </vxe-column>

                    <vxe-column sortable align="left" field="CSTANDARD_VALUE" title="标准值" width="80">
                        <template #default="{ row }">
                            <span :style="{ color: row.CCOLOR }">{{ row.CSTANDARD_VALUE }}</span>
                        </template>
                    </vxe-column>


                    <vxe-column sortable align="left" width="120" field="CSTANDARD_MIN_VALUE_NAME" title="标准值下限">
                        <template #default="{ row }">
                            <span :style="{ color: row.CCOLOR }">{{ row.CSTANDARD_MIN_VALUE_NAME }}</span>
                        </template>
                    </vxe-column>

                    <vxe-column sortable align="left" width="120" field="CSTANDARD_MAX_VALUE_NAME" title="标准值上限">
                        <template #default="{ row }">
                            <span :style="{ color: row.CCOLOR }">{{ row.CSTANDARD_MAX_VALUE_NAME }}</span>
                        </template>
                    </vxe-column>

                    <vxe-column sortable align="left" width="120" field="CALARM_MIN_VALUE" title="预警值下限">
                        <template #default="{ row }">
                            <span :style="{ color: row.CCOLOR }">{{ row.CALARM_MIN_VALUE }}</span>
                        </template>
                    </vxe-column>
                    <vxe-column sortable align="left" width="120" field="CALARM_MAX_VALUE" title="预警值上限">
                        <template #default="{ row }">
                            <span :style="{ color: row.CRESULT == 1 ? '' : 'red' }">{{ row.CALARM_MAX_VALUE }}</span>
                        </template>
                    </vxe-column>


                </vxe-table>
            </template>
        </vxe-modal>
        <vxe-modal v-model="showEdit1" width="90%" height="90%" @close="cancel1('form')" showFooter show-zoom
            destroy-on-close>
            <template #title>
                <span>复检情况</span>
            </template>
            <template #default>
                <vxe-table border ref="xTable1" :data="tableData2" keep-source :export-config="{}" show-overflow
                    class="mytable-scrollbar" max-height="75%" resizable
                    :row-config="{ isHover: true, isCurrent: true }">
                    <vxe-column v-for="(config, index) in tableColumn" :key="index" :field="config.field"
                        :title="config.title" :width="config.width" :fixed="config.fixed">
                        <template #default="{ row }">
                            <el-button v-if="config.title == '复检次数'" type="text" size="mini">{{
                                row[config.field] || 0 }}</el-button>
                            <span v-else
                                :style="{ color: row[config.field] == '不合格' || row[config.field] == 'Rej' ? 'red' : '' }">{{
                                    row[config.field] }}</span>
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
    GetInspectTypes,
    GetPageData,
    GetInspectItem,
    workCmo,
    DelInspectRecordById,
    GetIpqcTemp,
    GetQMLinkProcessList,
    ExportExcel,
    GetReportInfo,
    ExportPdf,
} from "./Api";
import * as XLSX from 'xlsx';
import moment from 'moment'
import debounce from 'lodash/debounce';

export default {
    name: "inspectQuery1",
    components: {},
    data() {
        return {
            dataValue: [],
            formworkOption: [],
            cstatus: "0",//审核结果
            showModal: false, //弹窗
            valueMI: "", //检验类型
            valueJG: "1", //检验结果
            formwork: "", //工序
            orderValue: "", //工单号
            typeValue: "", //产品型号
            keyword: "", //关键词搜索
            tableData: [], //表单数据
            row: null,//主表行数据
            showEdit: false, //弹窗
            statusValue: '',
            listP: "",//流程卡号
            workCmo: [],//流程卡号
            classes: '', //班次
            status: [{
                lable: 0,
                value: '检验中'
            }, {
                lable: 1,
                value: '已检验'
            }, {
                lable: 2,
                value: '审核通过'
            }, {
                lable: 3,
                value: '审核驳回'
            }],
            product: [
                {
                    CID: 1,
                    CSHIFT: "白班"
                }, {
                    CID: 2,
                    CSHIFT: "晚班"
                },], //班次
            pageParams: {
                currentPage: 1,
                pageSize: 10,
                totalResult: 10,
            }, //分页
            typeId: [], //检验类型
            id: 0, //post提交
            title: "",
            explain: "", //文本域
            loading: false,
            showEdit1: false,
            loading1: false,
            tableData1: [],
            Records: [], //复选框
            tableColumn: [], //复选框
            processes: '',
            processesData: [],
        };
    },
    computed: {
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
        this.GetInspectTypes()
        this.GetIpqcTemp() //ipqc模板
        this.setTimeValue()
        this.cmoQuery()  //流程卡号

    },
    mounted() {
        this.GetPageData()
    },
    methods: {

        GetQMLinkProcessList: debounce(function (val) {
            GetQMLinkProcessList({ condition: val }).then(res => {
                if (res.code === 200 && res.data.Success) {
                    this.processesData = res.data.Datas
                }
            })
        }, 300),

        // 获取检验类型
        GetInspectTypes() {
            GetInspectTypes().then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.typeId = res.data.Datas
                }
            })
        },
        handleClick(row, sum) {
            if (!sun) {
                return
            }
            let params = {
                "cid": row.CID,
                "pageIndex": 1,
                "pageSize": 10000,

            }
            this.tableData2 = []
            GetReportInfo(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    res.data.Datas.forEach(item => {
                        if (item.检验时间 == null) {
                            item.检验时间 = ''
                        }

                        if (item.检验结果 == '1') {
                            item.检验结果 = '合格'
                        } else if (item.检验结果 == '2') {
                            item.检验结果 = '不合格'
                        } else {
                            item.检验结果 = ''
                        }
                    })
                    this.tableData2 = res.data.Datas
                    if (res.data.Datas.length === 0) {
                        return
                    }
                    res.data.Datas.forEach(item => {
                        if (item.检验时间 == null) {
                            item.检验时间 = ''
                        }

                        if (item.检验结果 == '1') {
                            item.检验结果 = '合格'
                        } else if (item.检验结果 == '2') {
                            item.检验结果 = '不合格'
                        } else {
                            item.检验结果 = ''
                        }
                        Object.defineProperty(item, 'CID', {
                            enumerable: false, // 设置为不可枚举
                            configurable: true, // 可以重新配置这个属性
                            writable: true, // 可以修改这个属性的值
                            value: item.CID // 保持原来的值不变
                        });
                        delete item.CSEQ
                    })
                    this.tableData2 = res.data.Datas;
                    delete res.data.Datas[0].CTEMPLATE_NAME
                    for (const key in res.data.Datas[0]) {
                        this.tableColumn.push({
                            field: key,
                            title: key,
                            width: '120',
                        })
                    }
                } else {
                    this.$message.error(res.data.Content)
                }
            })
            this.showEdit1 = true
        },
        sumNum(list, field) {
            let count = 0
            list.forEach(item => {
                count += Number(item[field])
            })
            return count
        },
        footerMethod({ columns, data }) {
            const sums = []
            columns.forEach((column, columnIndex) => {
                if (columnIndex === 0) {
                    sums.push('和值')
                } else {
                    let sumCell = null
                    switch (column.property) {
                        case 'CINSPECT_QTY':
                            sumCell = this.sumNum(data, column.property)
                            break
                    }
                    sums.push(sumCell)
                }
            })
            // 返回一个二维数组的表尾合计
            return [sums]
        },
        export_part(row, type) {
            // var obj = {}
            // this.filterData.forEach(element => {
            //   obj[element.desc == '' ? element.key : element.desc] = element.value
            // });
            const params = {
                "Parameter": {
                    "id": row.CID
                },
                "TemplateNo": row.CTEMPLATE_NAME
            }
            if (row.CSTATUS === 1) {
                this.$message.error('检验结果待审核,请审核后再导出该检验记录')
            } else if (type == "Excel") {
                ExportExcel(params).then(res => {
                    let result = res;
                    let blob = new Blob([result], { type: "application/vnd.ms-excel" });
                    let url = window.URL.createObjectURL(blob);
                    let link = document.createElement('a');
                    link.download = row.CTEMPLATE_NAME + ".xls";
                    link.href = url;
                    link.click();
                    this.$message.success('成功')
                }).catch(error => {
                    this.$message.error(error)
                })
            } else {
                ExportPdf(params).then(res => {
                    let result = res;
                    let blob = new Blob([result], { type: "application/pdf" });
                    let url = window.URL.createObjectURL(blob);
                    let link = document.createElement('a');
                    link.download = row.CTEMPLATE_NAME + ".pdf";
                    link.href = url;
                    link.click();
                    this.$message.success('成功')
                }).catch(error => {
                    this.$message.error(error)
                })
            }

        },
        delBtn(row) {
            console.log(row);
            if (row.CSTATUS !== 1) {
                this.$message.info('检验记录已经审核，不能删除')
                return
            } else {
                this.$confirm('是否删除该条数据, 是否继续?', '提示', {
                    confirmButtonText: '确定',
                    cancelButtonText: '取消',
                    type: 'warning'
                }).then(() => {
                    DelInspectRecordById({ cid: row.CID }).then(res => {
                        if (res.code == 200 && res.data.Success) {
                            this.$message.success(res.data.Content)
                            this.GetPageData()
                        } else {
                            this.$message.error(res.data.Content)
                        }
                    })
                }).catch(() => {
                    this.$message({
                        type: 'info',
                        message: '已取消删除'
                    });
                });
            }
        },
        exportAllDataEvent() {
            this.loading = true
            let params = {
                typeId: this.valueMI == "" ? 0 : this.valueMI,
                CRESULT: this.valueJG || 0,
                orderNo: this.orderValue,
                itemNo: this.typeValue,
                templateId: this.formwork == '' ? '0' : this.formwork,
                cshift: this.classes,
                processid: this.processes ? this.processes : 0,
                cmoLot: this.listP,
                startTime: this.dataValue[0],
                endTime: this.dataValue[1],
                pageIndex: 1,
                pageSize: this.pageParams.totalResult,
            };
            GetPageData(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    res.data.Datas.forEach(item => {
                        item.CINSPECT_TYPE = this.typeId.filter(obj => obj.Code == item.CINSPECT_TYPE)[0]?.Name
                        if (item.CRESULT == 1) {
                            item.CRESULT = '合格'
                        } else {
                            item.CRESULT = '不合格'
                        }
                        if (item.CSTATUS == 0) {
                            item.CSTATUS = '待检验'
                        } else if (item.CSTATUS == 1) {
                            item.CSTATUS = '待审核'
                        } else if (item.CSTATUS == 2) {
                            item.CSTATUS = '审核通过'
                        } else {
                            item.CSTATUS = "审核不通过"
                        }
                        if (item.CINSPECT_TIME == null) {
                            item.CINSPECT_TIME = ''
                        } else {
                            item.CINSPECT_TIME = this.getTime(item.CINSPECT_TIME)
                        }
                        if (item.CCHECK_TIME == null) {
                            item.CCHECK_TIME = ''
                        } else {
                            item.CCHECK_TIME = this.getTime(item.CCHECK_TIME)
                        }
                    }
                    )
                    this.$refs.xTable1.exportData({
                        filename: '检验记录查询',
                        type: 'xlsx',
                        isHeader: true,
                        isFooter: true,
                        data: res.data.Datas
                    })
                    this.loading = false
                } else {
                    this.$message.error(res.data.Content)
                }
            })
            this.loading = false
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
        //工序
        // GetWsTemplate(){
        //     let params = {
        //         condition:this.formwork,
        //         number:20
        //     }
        //     GetWsTemplate(params).then(res=>{
        //         if(res.code == 200 && res.data.Success){
        //             // console.log(res);
        //             this.formworkOption = res.data.Datas
        //         } else {
        //             this.$message.error('获取数据失败')
        //         }
        //     })
        // },

        //ipqc模板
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
        // 模糊搜索
        formworkValue: debounce(function (val) {
            let params = {
                condition: val,
                number: 100
            }
            GetIpqcTemp(params).then(res => {
                if (res.code == 200 && res.data.Success) {
                    this.formworkOption = res.data.Datas
                } else {
                    this.$message.error('获取数据失败')
                }
            })
        }, 300),

        // 点击详情
        edit(row) {
            this.row = row
            this.loading = true
            this.showEdit = true;
            GetInspectItem({ inspectId: row.CID }).then(res => {
                if (res.code == 200 && res.data.Success) {
                    console.log(res);
                    if (res.data.Datas?.length > 0) {
                        res.data.Datas.map(item => {
                            if (item.CINPUT_VALUE?.includes(';')) {
                                item.CINPUT_VALUE = item.CINPUT_VALUE.split(';')
                            }
                            return item
                        })
                    }
                    this.tableData1 = res.data.Datas
                    this.loading = false
                } else {
                    this.$message.error(res.data.Content)
                    this.tableData1 = []
                    this.loading = false
                }
            })
        },

        // 获取审核列表数据 
        GetPageData() {
            let params = {
                typeId: this.valueMI == "" ? 0 : this.valueMI,
                orderNo: this.orderValue,
                itemNo: this.typeValue,
                CRESULT: this.valueJG || 0,
                templateId: this.formwork == '' ? '0' : this.formwork,
                cshift: this.classes,
                processid: this.processes ? this.processes : 0,
                cmoLot: this.listP,
                startTime: this.dataValue[0],
                endTime: this.dataValue[1],
                pageIndex: this.pageParams.currentPage,
                pageSize: this.pageParams.pageSize,
                examinStatus: this.cstatus ? this.cstatus : '0'
            };
            GetPageData(params).then(async res => {
                if (res.code === 200 && res.data.Success) {
                    await this.GetInspectTypes()
                    res.data.Datas.forEach(obj => {
                        obj.CINSPECT_TYPE = this.typeId.filter(item => item.Code == obj.CINSPECT_TYPE)[0]?.Name
                    })
                    this.tableData = res.data.Datas;
                    this.pageParams.totalResult = res.data.TotalRows;
                    this.loading = false
                } else {
                    this.$message(res.message.msg);
                }
                this.loading = false
            })
                .catch((err) => {
                    console.log(err);
                });
        },

        //获取流程卡号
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

        // 模糊搜索获取流程卡号数据  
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
        //新增或编辑弹窗关闭
        close() {
            this.showEdit = false;
        },
        // 重置
        reset() {
            this.loading = true
            this.valueMI = '',
                this.valueJG = '',
                this.formwork = '',
                this.classes = '' //班次
            this.orderValue = '',
                this.typeValue = '',
                this.listP = '', //流程卡号
                this.setTimeValue()
            this.$set(this.dataValue)
            this.GetPageData()
        },


        // 关闭
        cancel() {
            this.showModal = false;
        },
        // 筛选
        screenBtn() {
            this.loading = true
            this.GetPageData()
        },
        //分页
        pageChange(val) {
            this.loading = true;
            this.pageParams.currentPage = val.currentPage;
            this.pageParams.pageSize = val.pageSize;
            this.GetPageData()


        },

        handleUpload() {
            const data = this.tableData1
            let rowdata = this.row
            let datas = []
            if (this.tableData1.length > 0) {
                data.forEach(item => {

                    rowdata.CINSPECT_TYPE = this.typeId.filter(item => item.Code == rowdata.CINSPECT_TYPE)[0]?.Name

                    if (rowdata.CRESULT == 1) {
                        rowdata.CRESULTS = '合格'
                    } else {
                        rowdata.CRESULTS = '不合格'
                    }
                    if (rowdata.CSTATUS == 0) {
                        rowdata.CSTATUS = '待检验'
                    } else if (rowdata.CSTATUS == 1) {
                        rowdata.CSTATUS = '待审核'
                    } else if (rowdata.CSTATUS == 2) {
                        rowdata.CSTATUS = '审核通过'
                    } else {
                        rowdata.CSTATUS = "审核不通过"
                    }
                    if (rowdata.CINSPECT_TIME == null) {
                        rowdata.CINSPECT_TIME = ''
                    } else {
                        rowdata.CINSPECT_TIME = this.getTime(rowdata.CINSPECT_TIME)
                    }
                    if (rowdata.CCHECK_TIME == null) {
                        rowdata.CCHECK_TIME = ''
                    } else {
                        rowdata.CCHECK_TIME = this.getTime(rowdata.CCHECK_TIME)
                    }
                    item.CRESULT_COPE = item.CRESULT
                    if (item.CRESULT_COPE == 1) {
                        item.CRESULT_COPE = '合格'
                    } else {
                        item.CRESULT_COPE = '不合格'
                    }
                    // datas.push({...rowdata,...item})
                    datas.push({
                        CINSPECT_TYPE: rowdata.CINSPECT_TYPE,
                        CPROCESS_NAME: rowdata.CPROCESS_NAME,
                        CITEM_NO: rowdata.CITEM_NO,
                        CSCAN_BARCODE: rowdata.CSCAN_BARCODE,
                        CMO_LOT: rowdata.CMO_LOT,
                        CTEMPLATE_NAME: rowdata.CTEMPLATE_NAME,
                        CUSTOMER_CODE: rowdata.CUSTOMER_CODE,
                        CSHIFT: rowdata.CSHIFT,
                        CRESULTS: rowdata.CRESULTS,
                        CINSPECT_QTY: rowdata.CINSPECT_QTY,
                        CINSPECT_TIME: rowdata.CINSPECT_TIME,
                        CDISPLAY_NAME: rowdata.CDISPLAY_NAME,
                        CTEMPLATE_ITEM_NAME: item.CTEMPLATE_ITEM_NAME,
                        CINPUT_VALUE:
                            Array.isArray(item.CINPUT_VALUE) ? item.CINPUT_VALUE.join(';') : item.CINPUT_VALUE
                        ,
                        CRESULT_COPE: item.CRESULT_COPE,
                        CUNIT: item.CUNIT,
                        CSTANDARD_VALUE: item.CSTANDARD_VALUE,
                        CSTANDARD_MIN_VALUE_NAME: item.CSTANDARD_MIN_VALUE_NAME,
                        CSTANDARD_MAX_VALUE_NAME: item.CSTANDARD_MAX_VALUE_NAME,
                    })
                })
            }

            const columns = [
                { field: 'CINSPECT_TYPE', title: '检验类型' },
                { field: 'CPROCESS_NAME', title: '工序' },
                { field: 'CITEM_NO', title: '产品型号' },
                { field: 'CSCAN_BARCODE', title: '工单' },
                { field: 'CMO_LOT', title: '流程卡号' },
                { field: 'CTEMPLATE_NAME', title: '模板名称' },
                { field: 'CUSTOMER_CODE', title: '客户代码' },
                { field: 'CSHIFT', title: '班次' },
                { field: 'CRESULTS', title: '记录检验结果' },
                { field: 'CINSPECT_QTY', title: '检查数量' },
                { field: 'CINSPECT_TIME', title: '检验时间' },
                { field: 'CDISPLAY_NAME', title: '检验人' },
                { field: 'CTEMPLATE_ITEM_NAME', title: '项目名称' },
                { field: 'CINPUT_VALUE', title: '录入值' },
                { field: 'CRESULT_COPE', title: '结果' },
                { field: 'CUNIT', title: '单位' },
                { field: 'CSTANDARD_VALUE', title: '标准值' },
                { field: 'CSTANDARD_MIN_VALUE_NAME', title: '标准下限' },
                { field: 'CSTANDARD_MAX_VALUE_NAME', title: '标准上限' },
            ];

            const excelData = datas.map(item => {
                const row = {};
                columns.forEach(column => {
                    row[column.title] = item[column.field];
                });
                return row;
            });

            const worksheet = XLSX.utils.json_to_sheet(excelData);
            const workbook = XLSX.utils.book_new();
            XLSX.utils.book_append_sheet(workbook, worksheet, '');
            const excelBuffer = XLSX.write(workbook, { bookType: 'xlsx', type: 'array' });
            // 将 Excel 数据导出为文件
            const excelDataBlob = new Blob([excelBuffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
            const link = document.createElement('a');
            link.href = URL.createObjectURL(excelDataBlob);
            link.download = `${rowdata.CTEMPLATE_NAME}.xlsx`;
            link.style.display = 'none';
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        },
    },
};
</script>
<style lang="scss">
.inspectQuery1 {
    padding: 5px 10px 0px 10px;
    background: #fff;
    height: calc(100vh - 128px);

    .vxe-table--body-wrapper {
        height: calc(100vh - 359px);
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

}
</style>