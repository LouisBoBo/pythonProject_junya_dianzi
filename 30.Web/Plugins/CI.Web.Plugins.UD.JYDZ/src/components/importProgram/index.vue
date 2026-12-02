<template>
    <div class="flex flex-col h-full w-full overflow-hidden">
        <div style="height: 68%;" class="flex  overflow-hidden">
            <vxe-grid :row-config="{ isCurrent: true, isHover: true }" @current-change="currentChangeEvent"
                :sync-resize="tableData.length" ref="xTable" border resizable height="auto" style="width: 100%;"
                :loading="loading" :seq-config="{ startIndex: (tablePage.currentPage - 1) * tablePage.pageSize }"
                showOverflow headerAlign="center" align="left" :columns="tableColumn" :data="tableData">

                <template #top>
                    <div style="height: 30px; padding: 10px;" class="overflow-hidden flex justify-between items-center">
                        <div> <vxe-button status="success" icon="el-icon-upload2"
                                @click="openImportBox()">导入</vxe-button></div>
                        <div class="flex items-center">
                            <vxe-input @clear="GetProgramDatasFn()" v-model="searchConfig.condition" placeholder="请输入关键字" clearable></vxe-input>
                            <vxe-button status="primary" icon="vxe-icon-search"
                                @click="GetProgramDatasFn(true)">筛选</vxe-button>
                        </div>

                    </div>
                </template>
                <template #pager>
                    <vxe-pager
                        :layouts="['Sizes', 'PrevJump', 'PrevPage', 'Number', 'NextPage', 'NextJump', 'FullJump', 'Total']"
                        :current-page.sync="tablePage.currentPage" :page-size.sync="tablePage.pageSize"
                        :total="tablePage.total" @page-change="handlePageChange">
                    </vxe-pager>
                </template>
            </vxe-grid>
        </div>
        <div style="height: 2%;"></div>
        <div style="height: 30%;" class="flex  overflow-hidden">
            <vxe-grid :sync-resize="table2Data.length" ref="x2Table" border resizable height="auto" style="width: 100%;"
                :loading="loading_sub" showOverflow headerAlign="center" align="left" :columns="table2Column"
                :data="table2Data">
            </vxe-grid>
        </div>
        <vxe-modal transfer class="overflow-hidden" v-model="showImportBox" title="导入程式" width="88%" minHeight="400">

            <template #default>
                <div class="flex flex-col items-center justify-between  h-full w-full overflow-hidden">
                    <div class="flex-1  w-full  flex flex-col items-center">
                        <div class="flex w-full mb-2">
                            <el-upload ref="upload" action="#" :on-change="handleChange_upload" :limit="1"
                                :file-list="fileList_XLSX" :accept="'.xlsx,.xls'" :show-file-list="false"
                                :auto-upload="false">
                                <el-button slot="trigger" size="small" type="primary">选取文件</el-button>
                                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，且不超过500kb</div> -->
                            </el-upload>
                        </div>
                        <vxe-grid ref="xGrid" style="width: 100%;" v-bind="gridOptions">

                            <template #CPROGRAM_NAME_edit="{ row }">
                                <vxe-input v-model="row.CPROGRAM_NAME"></vxe-input>
                            </template>
                            <template #CVERSION_edit="{ row }">
                                <vxe-input v-model="row.CVERSION"></vxe-input>
                            </template>
                            <template #CPRODUCT_NO_edit="{ row }">
                                <vxe-input v-model="row.CPRODUCT_NO"></vxe-input>
                            </template>
                            <template #CPRODUCT_VERSION_edit="{ row }">
                                <vxe-input v-model="row.CPRODUCT_VERSION"></vxe-input>
                            </template>
                            <template #CLAYER_edit="{ row }">
                                <vxe-input v-model="row.CLAYER"></vxe-input>
                            </template>
                            <template #CLINE_NO_edit="{ row }">
                                <vxe-input v-model="row.CLINE_NO"></vxe-input>
                            </template>
                            <template #CORIGINAL_STATION_NO_edit="{ row }">
                                <vxe-input v-model="row.CORIGINAL_STATION_NO"></vxe-input>
                            </template>
                            <template #CITEM_NO_edit="{ row }">
                                <vxe-input v-model="row.CITEM_NO"></vxe-input>
                            </template>
                            <template #CQTY_edit="{ row }">
                                <vxe-input type="number" v-model="row.CQTY"></vxe-input>
                            </template>
                            <template #CPOSITION_edit="{ row }">
                                <vxe-input v-model="row.CPOSITION"></vxe-input>
                            </template>
                            <template #CMETHOD_edit="{ row }">
                                <vxe-input v-model="row.CMETHOD"></vxe-input>
                            </template>
                            <template #CFEEDER_TYPE_NO_edit="{ row }">
                                <vxe-input v-model="row.CFEEDER_TYPE_NO"></vxe-input>
                            </template>
                            <template #CREMARK_edit="{ row }">
                                <vxe-input v-model="row.CREMARK"></vxe-input>
                            </template>
                        </vxe-grid>
                    </div>
                    <div style="height: 40px;" class="flex mt-2 items-end w-full justify-end ">
                        <vxe-button :loading="submit_loading" class-name="customBtnSize" status="primary"
                            @click="submitImportEvent(true)">确定</vxe-button>
                        <vxe-button class-name="customBtnSize" status="info" @click="closeImportBox()">取消</vxe-button>
                    </div>
                </div>
            </template>
        </vxe-modal>
    </div>
</template>
<script>
import { GetProgramDatas, GetMaterialDatas, ParseFile, SaveDatas } from './Api'

export default {
    data() {
        return {
            submit_loading: false,
            fileList_XLSX: [],
            showImportBox: false,
            currentRow: null,
            loading: false,
            loading_sub: false,
            tablePage: {
                total: 0,
                currentPage: 1,
                pageSize: 10
            },

            searchConfig: {
                condition: "",
                pageIndex: 1,
                pageSize: 10
            },
            tableColumn: [
                { type: 'seq', width: 60, headerAlign: "center", align: "center" },
                { field: 'CPROGRAM_NAME', title: '程式名称', minWidth: 140 },
                { field: 'CVERSION', title: '程式版本', width: 100 },
                { field: 'CITEM_NO', title: '产品编码', minWidth: 100 },
                { field: 'CITEM_NAME', title: '产品名称', minWidth: 100 },
                { field: 'CITEM_VERSION', title: '版本', width: 100, headerAlign: "center", align: "left" },
                { field: 'CLAYER', title: '版面', width: 100 },
                { field: 'CWC_NAME', title: '工作中心', minWidth: 100 },
                { field: 'CIS_DEFAULT', title: '是否激活', width: 100, headerAlign: "center", align: "center" },

            ],

            table2Column: [
                { type: 'seq', width: 60, headerAlign: "center", align: "center" },
                { field: 'CORIGINAL_STATION_NO', title: '站别', width: 100 },
                { field: 'CITEM_NO', title: '物料编码', minWidth: 120 },
                { field: 'CITEM_NAME', title: '物料名称', minWidth: 120 },
                { field: 'CITEM_SPEC', title: '物料规格', minWidth: 120 },
                { field: 'CQTY', title: '数量', width: 80, headerAlign: "center", align: "right" },
                { field: 'CPOSITION', title: '位置', width: 100 },
                { field: 'CMETHOD', title: '上料方式', width: 100, headerAlign: "center", align: "center" },
                { field: 'CTYPE_NAME', title: '飞达类型', width: 100 },
                { field: 'CREMARK', title: '备注', minWidth: 120 },

            ],
            tableData: [],
            table2Data: [],
            gridOptions: {
                border: true,
                resizable: true,
                keepSource: true,
                showOverflow: true,
                height: 430,
                loading: false,
                editConfig: {
                    // 设置触发编辑为手动模式
                    trigger: 'click',
                    // 设置为整行编辑模式
                    mode: 'cell',
                    // 显示修改状态和新增状态
                    showStatus: true,
                    // 自定义可编辑列头的图标,设置编辑图表为空
                    icon: 'none'
                },
                columns: [
                    { type: 'seq', width: 60 },
                    { field: 'CPROGRAM_NAME', headerAlign: "center", align: "left", title: '程式名称', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CPROGRAM_NAME_edit' } },
                    { field: 'CVERSION', headerAlign: "center", align: "left", title: '程式版本', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CVERSION_edit' } },
                    { field: 'CPRODUCT_NO', minWidth: 100, headerAlign: "center", align: "left", title: '产品编码', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CPRODUCT_NO_edit' } },
                    { field: 'CPRODUCT_VERSION', headerAlign: "center", align: "left", title: '产品版本', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CPRODUCT_VERSION_edit' } },
                    { field: 'CLAYER', headerAlign: "center", align: "left", title: '版面', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CLAYER_edit' } },
                    { field: 'CLINE_NO', headerAlign: "center", align: "left", title: '生产线', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CLINE_NO_edit' } },
                    { field: 'CORIGINAL_STATION_NO', headerAlign: "center", align: "left", title: '站位', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CORIGINAL_STATION_NO_edit' } },
                    { field: 'CITEM_NO', minWidth: 100, headerAlign: "center", align: "left", title: '物料编码', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CITEM_NO_edit' } },
                    { field: 'CQTY', headerAlign: "center", align: "right", title: '数量', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CQTY_edit' } },
                    { field: 'CPOSITION', headerAlign: "center", align: "left", title: '位置', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CPOSITION_edit' } },
                    { field: 'CMETHOD', headerAlign: "center", align: "left", title: '上料方式', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CMETHOD_edit' } },
                    { field: 'CFEEDER_TYPE_NO', headerAlign: "center", align: "left", title: '飞达类型', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CFEEDER_TYPE_NO_edit' } },
                    { field: 'CREMARK', headerAlign: "center", align: "left", title: '备注', editRender: { autofocus: '.vxe-input--inner', autoselect: true }, slots: { edit: 'CREMARK_edit' } },

                ],
                data: []
            },

        }
    },
    watch: {
        showImportBox(n, o) {
            if (!n) {
                this.gridOptions.data = []
            }
        },
        currentRow: {
            handler(newVal, oldVal) {
                if (newVal) {
                    this.GetMaterialDatasFn()
                }
            },
            deep: true
        }
    },
    mounted() {
        setTimeout(() => {
            this.GetProgramDatasFn()
        }, 1000)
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
        async handleChange_upload(file, fileList) {
            // debugger
            if (file.raw) {
                let _base64Data = await this.getBase64(file.raw)
                let _searchConfig = {
                    CFILE_NAME: file.name,
                    CFILE_BASE64: _base64Data
                }
                await this.ParseFileFn(_searchConfig)
                this.fileList_XLSX = []
            }

        },
        async submitImportEvent() {
            setTimeout(() => {
                this.submit_loading = false
            }, 1000)
            this.submit_loading = true
            await this.SaveDatasFn()
            this.submit_loading = false
        },
        openImportBox() {
            this.showImportBox = true
        },
        closeImportBox() {
            this.showImportBox = false
        },
        async SaveDatasFn() {
            let _self = this
            let _data = []
            let _fullData = this.$refs.xGrid.getTableData().fullData
            if (_fullData) {
                _data = _fullData
            }
            if (_data && _data.length > 0) {
                await SaveDatas(_data).then(res => {
                    if (res.Success) {
                        _self.showImportBox = false
                        _self.$message.success("保存成功")
                        setTimeout(() => {
                            _self.GetProgramDatasFn()
                        }, 1000)
                    }
                })
            }

        },
        async ParseFileFn(_searchConfig) {
            setTimeout(() => {
                this.gridOptions.loading = false
            }, 10000)
            this.gridOptions.loading = true
            let params = {
                CFILE_NAME: _searchConfig.CFILE_NAME,
                CFILE_BASE64: _searchConfig.CFILE_BASE64
            }
            this.gridOptions.data = []
            await ParseFile(params).then(res => {
                this.gridOptions.loading = false
                if (res.Success) {
                    // debugger
                    this.gridOptions.data = res.Datas
                }
            })
        },
        GetProgramDatasFn(resetPage = false) {
            setTimeout(() => {
                this.loading = false
            }, 10000)
            this.loading = true
            this.tablePage.total = 0
            this.tableData = []
            if (resetPage) {
                this.tablePage.currentPage = 1
            }
            this.searchConfig.pageIndex = this.tablePage.currentPage
            this.searchConfig.pageSize = this.tablePage.pageSize

            GetProgramDatas(this.searchConfig).then(res => {
                this.loading = false
                if (res.Success) {
                    this.tableData = res.Datas
                    if (this.tableData.length > 0) {
                        if (!this.currentRow) {
                            this.currentRow = this.tableData[0]
                        } else {
                            let _newRow = this.tableData.find(item => item.CID == this.currentRow.CID)
                            if (this.currentRow && _newRow) {
                                this.currentRow = _newRow
                            } else {
                                this.currentRow = this.tableData[0]
                            }
                        }
                        this.$refs.xTable.setCurrentRow(this.currentRow)
                    }
                    this.tablePage.total = res.TotalRows
                }
            })
        },
        GetMaterialDatasFn() {
            setTimeout(() => {
                this.loading_sub = false
            }, 10000)
            this.loading_sub = true
            this.table2Data = []
            let params = {
                id: this.currentRow.CID
            }
            GetMaterialDatas(params).then(res => {
                this.loading_sub = false
                if (res.Success) {
                    this.table2Data = res.Datas
                }
            })
        },
        handlePageChange({ currentPage, pageSize }) {
            this.currentRow = null
            this.tablePage.currentPage = currentPage
            this.tablePage.pageSize = pageSize
            this.GetProgramDatasFn()
        },
        currentChangeEvent(tableInfo) {
            this.currentRow = tableInfo.row
        }
    }


}
</script>
<style>
.customBtnSize {
    width: 70px !important;
    height: 40px !important;
}
</style>