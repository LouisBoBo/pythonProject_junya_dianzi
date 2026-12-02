<template>
    <div class="flex maxContent-box " style="background-color: #fff">
        <div style="width: 10px;"></div>
        <div class="flex-1 w-full  overflow-hidden">
            <vxe-grid ref="xTable" v-bind="gridOptions" style="width: 100%;">

                <template #CORDER_DATETIME_default="{ row }">
                    <div v-if="!!row.CORDER_DATETIME">
                        {{ dayjs(row.CORDER_DATETIME).format("YYYY-MM-DD") }}
                    </div>
                </template>
                <template #opertion_default="{ row }">
                    <vxe-button @click="showDetailBoxFn(row)" mode="text" status="primary" :content="$t('ProcessFlow')"></vxe-button>
                </template>
                <template #top>
                    <div style="height: 50px;" class="flex w-full justify-between items-center">
                        <div></div>
                        <div>
                            <vxe-input @keyup="keyup_enter" clearable @clear="searchEvent()" v-model="searchKey"
                                :placeholder="$t('KeywordSearch')"></vxe-input>
                            <vxe-button @click="searchEvent()" size="small" icon="vxe-icon-search" status="primary"
                                :content="$t('Filter')"></vxe-button>
                            <vxe-button @click="exportData()" size="small" icon="el-icon-upload2" status="success"
                                :content="$t('Export')"></vxe-button>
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
        <div style="width: 10px;"></div>
        <vxe-modal v-model="showDetailBox" :title="`${$t('ProcessFlow')} ${detailOrderNo}`" width="80%" height="600" show-zoom esc-closable resize>
            <template #default>
                <div class="flex w-full h-full">
                    <div class="flex " style="width: 38%;">
                        <vxe-grid @current-change="currentChange_xTable2" ref="xTable2" v-bind="gridOptions2" style="width: 100%;"> 
                            <template #top>
                            <div style="height: 30px;background-color: #e8eaec;" class="flex w-full justify-between items-center">
                                <div  style="margin-left: 10px;">{{$t('ProcessFlow')}}</div>
                                <div>
                                
                                </div>
                            </div>
                          </template>
                        </vxe-grid>
                    </div>
                    <div style="width: 10px;"></div>
                    <div  class="flex flex-1 overflow-hidden" >
                        <vxe-grid ref="xTable3" v-bind="gridOptions3" style="width: 100%;">  
                            <template #top>
                            <div style="height: 30px;background-color: #e8eaec;" class="flex w-full justify-between items-center">
                                <div style="margin-left: 10px;">{{$t('ProcessParameters')}}</div>
                                <div>
                                
                                </div>
                            </div>
                          </template>
                        </vxe-grid>
                    </div>
                </div>
            </template>
        </vxe-modal>
    </div>

</template>
<script>
import dayjs from 'dayjs'
import {
    GetMoDatas, GetMoRoute, GetMoRouteParam
} from "./Api";
export default {
    name: 'orderSearch',
    data() {
        return {
            dayjs: dayjs,
            currentRow: null,
            currentDetailRow: null,
            showDetailBox: false,
            searchKey: "",
            tablePage: {
                total: 0,
                currentPage: 1,
                pageSize: 10
            },
            gridOptionsBase: {
                border: true,
                resizable: true,
                showOverflow: true,
                height: 'auto',
                align: 'left',
                loading: false,
                headerAlign: 'center',
                exportConfig :{},
                rowConfig: { isCurrent: true, isHover: true },
                data: []
            },
            gridOptions2Base: {
                border: true,
                resizable: true,
                showOverflow: true,
                height: "auto",
                align: 'left',
                loading: false,
                headerAlign: 'center',
                rowConfig: { isCurrent: true, isHover: true },
                data: []
            },
            gridOptions3Base: {
                border: true,
                resizable: true,
                showOverflow: true,
                height: "auto",
                align: 'left',
                loading: false,
                headerAlign: 'center',
                //rowConfig: { isCurrent: true, isHover: true },
                data: []
            }
        }
    },
    computed:{
        detailOrderNo(){
           let _orderNo =""
           try {
             _orderNo =this.currentRow.CORDER_NO
           } catch (error) {
            _orderNo =""
           }
           return _orderNo
        },
        gridOptions(){
            return {
                ...this.gridOptionsBase,
                columns: [
                    { type: 'seq', width: 50 },
                    { field: 'CORDER_NO', title: this.$t('OrderNumber'), minWidth: 180 },
                    { field: 'CMO_LOT', title: this.$t('ProcessCardNumber'), minWidth: 220 },
                    { field: 'CITEM_NO', title: this.$t('ProductCode'), minWidth: 160 },
                    { field: 'CITEM_VERSION', align: 'center', title: this.$t('Version'), minWidth: 80 },
                    { field: 'CORDER_DATETIME', align: 'center', slots: { default: "CORDER_DATETIME_default" }, title: this.$t('Date'), minWidth: 100 },
                    {
                        field: 'CPLAN_QTY', align: 'right',
                        headerAlign: 'center', title: this.$t('OrderQuantity'), minWidth: 120
                    },
                    { field: 'CSTATUS_NAME', title: this.$t('OrderStatus'), minWidth: 100 },
                    { title: this.$t('Operation'), align: 'center', minWidth: 100, slots: { default: "opertion_default" } },
                ]
            }
        },
        gridOptions2(){
            return {
                ...this.gridOptions2Base,
                columns: [
                    { field: 'CSEQ',align: 'center', title: this.$t('SerialNumber'), width: 80 },
                    { field: 'CPROCESS_NAME',align: 'left', title: this.$t('ProcessName'), minWidth: 140 },
                    { field: 'CPROCESS_NO', align: 'left', title: this.$t('ProcessCode'), minWidth: 120 },
                ]
            }
        },
        gridOptions3(){
            return {
                ...this.gridOptions3Base,
                columns: [
                    { field: 'CSEQ',align: 'center', title: this.$t('SerialNumber'), width: 80 },
                    { field: 'CPARAM_NO', title: this.$t('ParameterCode'), minWidth: 120 },
                    { field: 'CPARAM_NAME', title: this.$t('ParameterName'), minWidth: 140 },
                    { field: 'CPARAM_VALUE', title: this.$t('ParameterValue'), minWidth: 120 },
                ]
            }
        }
    },
    watch:{
        currentDetailRow:{
            handler(newVal){
                if(newVal){
                    this.GetMoRouteParamFn()
                }
            },
            deep:true
        },
        showDetailBox(n){
            if(n){
                this.currentDetailRow =null
                this.gridOptions2Base.data =[]
                this.gridOptions3Base.data =[]
            }
        }
    },
    mounted() {
        setTimeout(() => {
            this.findList()
        }, 1000)
    },
    methods: {
        currentChange_xTable2(tableInfo){
            this.currentDetailRow = tableInfo.row
        },
        keyup_enter(event){
            if(event.$event.code=='Enter'){
                this.searchEvent()
            }
        },
        showDetailBoxFn(row) {
            this.currentRow = row
            this.showDetailBox = true
            setTimeout(()=>{
                this.GetMoRouteFn()
            },300)
        },
        searchEvent() {
            this.tablePage.currentPage = 1
            this.findList()
        },
        handlePageChange({ currentPage, pageSize }) {
            this.tablePage.currentPage = currentPage
            this.tablePage.pageSize = pageSize
            this.findList()
        },
        exportData() {
            const $xTable = this.$refs["xTable"]
            if($xTable){
                $xTable.openExport({
                    filename: this.$t('OrderSearch'),
                    // isHeader: true,
                    // isFooter: true,
                    // data: this.gridOptions.data
                })
            }
        },
        findList() {
            setTimeout(() => {
                this.gridOptionsBase.loading = false
            }, 10000)
            let params = {
                condition: this.searchKey,
                pageIndex: this.tablePage.currentPage,
                pageSize: this.tablePage.pageSize
            }
            this.gridOptionsBase.loading = true
            this.gridOptionsBase.data = []
            GetMoDatas(params).then(res => {
                if (res.code === 200 && res.data.Success) {
                    this.gridOptionsBase.data = res.data.Datas
                    this.gridOptionsBase.loading = false
                    this.tablePage.total = res.data.TotalRows
                }
            })
        },
        GetMoRouteFn(){
            setTimeout(() => {
                this.gridOptions2Base.loading = false
            }, 10000)
            let params = {
                orderNo:this.currentRow.CORDER_NO
            }
            this.currentDetailRow = null
            this.gridOptions2Base.loading = true
            this.gridOptions2Base.data = []
           // this.gridOptions3Base.data = []
            GetMoRoute(params).then(res => {
                if (res.code === 200 && res.data.Success) {
                    this.gridOptions2Base.data = res.data.Datas
                    this.gridOptions2Base.loading = false
                    if(this.gridOptions2Base.data.length>0){
                        this.currentDetailRow = this.gridOptions2Base.data[0]
                        const $table2 = this.$refs["xTable2"]
                        if($table2){
                            $table2.setCurrentRow(this.currentDetailRow)

                        }

                    }
                }
            })
        },
        GetMoRouteParamFn(){
            setTimeout(() => {
                this.gridOptions3Base.loading = false
            }, 10000)
            let params = {
                orderNo:this.currentRow.CORDER_NO,
                processNo:this.currentDetailRow.CPROCESS_NO
            }

            this.gridOptions3Base.loading = true
            this.gridOptions3Base.data = []
            GetMoRouteParam(params).then(res => {
                if (res.code === 200 && res.data.Success) {
                    this.gridOptions3Base.data = res.data.Datas
                    this.gridOptions3Base.loading = false


                }
            })
        }
    },

}
</script>
<style>
.maxContent-box {
    height: calc(100vh - 122px);
}
</style>