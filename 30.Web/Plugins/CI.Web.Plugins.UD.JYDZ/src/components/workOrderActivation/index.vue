<template>
    <div class="flex h-full w-full overflow-hidden">
        <vxe-grid  :sync-resize="tableData.length"  ref="xTable" border resizable height="auto" style="width: 100%;" :loading="loading"
            :seq-config="{ startIndex: (tablePage.currentPage - 1) * tablePage.pageSize }" 
            showOverflow
            :export-config="{}"
            headerAlign="center"
            align="left"
            @radio-change="radioChangeEvent"
            :columns="tableColumn"
            :data="tableData">
            <template #CORDER_DATETIME_default="{ row }">
                <span>{{ formatDate(row.CORDER_DATETIME) }}</span>
            </template>
            <template #top>
                <div class="flex w-full justify-between items-center overflow-hidden" style="height: 30px;padding: 10px;">
                    <div style="min-width: 100px;">
                        <vxe-button status="primary" @click="activeEvent()">激活</vxe-button>
                    </div>
                    <div style="margin-right: 20px;" class="flex-1 flex justify-end">
                        <div class="flex" style="gap: 10px;margin-right: 10px;">
                            <vxe-input style="width: 180px;" transfer v-model="searchConfig.startTime" placeholder="开始日期" type="date"></vxe-input>
                            <vxe-input style="width: 180px;" transfer v-model="searchConfig.endTime" placeholder="结束日期" type="date"></vxe-input>
                            <vxe-select style="width: 180px;" transfer v-model="searchConfig.status" placeholder="选择工单状态">
                              
                                <vxe-option v-for="(item,index) in SFC_MO_STATUS" :key="item.CDIC_CODE" :value="item.CDIC_CODE" :label="`${item.CDIC_NAME}`"></vxe-option>
                            </vxe-select>
                            <vxe-input clearable style="width: 180px;" v-model="searchConfig.condition" placeholder="关键字" type="text"></vxe-input>
                        </div>
                        <vxe-button status="primary" icon="vxe-icon-search" @click="searchEvent(true)">筛选</vxe-button>
                        <vxe-button status="success" icon="el-icon-upload2" @click="exportEvent()">导出</vxe-button>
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
        <vxe-modal transfer class="overflow-hidden" v-model="showActiveBox" :title="`工单激活 ${CORDER_NOText}`"width="500" height="400" >
      
        <template #default>
            <div class="flex flex-col items-center justify-between  h-full w-full overflow-hidden">
                   <div class="flex-1  flex items-center">
                        <div style="margin-bottom: 20px;" class="flex ">
                            <div style="margin-right: 10px;" class="flex justify-center items-center">生产线</div>
                            <div>
                                <vxe-select clearable filterable style="width: 180px;" transfer v-model="currentWc" placeholder="选择生产线">
                                   
                                  <vxe-option v-for="(item,index) in WcDatas" :key="item.CWC_ID" :value="item.CWC_ID" :label="`${item.CWC_NAME}`"></vxe-option>
                                 </vxe-select>
                            </div>
                        </div>
                      
                   </div>
                   <div style="height: 40px;" class="flex items-end w-full justify-end ">
                             <vxe-button class-name="customBtnSize"  status="primary" @click="submitEvent(true)">确定</vxe-button>
                             <vxe-button class-name="customBtnSize"  status="info"  @click="closeActiveBox()">取消</vxe-button>
                    </div>
            </div>
        </template>
      </vxe-modal>
    </div>
</template>
<script>
import { GetDictionaryAllDatas_SFC_MO_STATUS, GetMoPageDatas, GetWcDatas, SaveScheduling } from './Api'
import dayjs from 'dayjs'
export default {
    data() {
        return {
            currentWc:"",// 选中生产线
            showActiveBox:false,
            currentRow: null, //当前选中行
            WcDatas:[],//生产线列表
            SFC_MO_STATUS:[],// 状态列表
            searchConfig:{
                status:"",
                condition:"",
                startTime:dayjs().subtract(1, 'month').format("YYYY-MM-DD") ,
                endTime:dayjs().format("YYYY-MM-DD") ,
                pageIndex:1,
                pageSize:10
            },
            loading: false,
            tablePage: {
                total: 0,
                currentPage: 1,
                pageSize: 10
            },
           
            tableColumn: [
                { type: 'seq', width: 60,headerAlign:"center",align:"center" },
                { type: 'radio', width: 50,headerAlign:"center",align:"center" },
                { field: 'CORDER_NO', title: '工单编号',minWidth:140 },
                { field: 'CORDER_DATETIME', title: '工单日期',minWidth:100,slots: { default: 'CORDER_DATETIME_default'} },
                { field: 'CITEM_NO', title: '产品型号',minWidth:100 },
                { field: 'CITEM_VERSION', title: '版本',width:100 },
                { field: 'CPLAN_QTY', title: '数量',minWidth:100 ,headerAlign:"center",align:"right"},
                { field: 'CSTATUS_NAME', title: '状态',width:100 },
                { field: 'CIS_ACTIVITY', title: '是否激活',width:100,headerAlign:"center",align:"center" },
                { field: 'CWC_NAME', title: '生产线',minWidth:100 },

            ],
            tableData: []
        }
    },
    watch:{
        showActiveBox(n,o){
            if(n==false){
                this.currentWc =""
            }
        }
    },
    computed:{
        CORDER_NOText(){
            return this.currentRow?this.currentRow.CORDER_NO:""
        }
    },
    created() {
        //this.findList()
        this.GetDictionaryAllDatas_SFC_MO_STATUSFn()
        this.GetWcDatasFn()
     
    },
    mounted(){
        setTimeout(()=>{
            this.searchEvent()
        },1000)
    },
    methods: {
        GetWcDatasFn(){
            let params ={
                condition:""
            }
            this.WcDatas=[]
            GetWcDatas(params).then(res=>{
                if (res.Success) {
                    this.WcDatas = res.Datas
                }else{
                    this.WcDatas=[]
                }
            })
        },
        submitEvent(){
            if(!this.currentWc){
                this.$message.error("请选择生产线！")
                return
            }
            let params =[
                {
                    "CID": this.currentRow.CID,
                    "CWC_ID": this.currentWc
                }
            ]
            SaveScheduling(params).then(res=>{
                if (res.Success) {
                    this.$message.success(res.Content)
                    this.showActiveBox =false
                    this.searchEvent()
                }else{
                    this.$message.error(res.Content)
                }
            })
        },
      
        closeActiveBox(){
            this.currentWc =""
            this.showActiveBox =false
        },
        radioChangeEvent(tableInfo){
           // debugger
            this.currentRow =tableInfo.row
        },
        GetDictionaryAllDatas_SFC_MO_STATUSFn(){
            // 固定参数：parent=SFC_MO_STATUS
            // 下拉框key：CDIC_CODE
            // 下拉框value：CDIC_NAME
            this.SFC_MO_STATUS=[]
            GetDictionaryAllDatas_SFC_MO_STATUS().then(res=>{
                if (res.Success) {
                    this.SFC_MO_STATUS = res.Datas
                }else{
                    this.SFC_MO_STATUS=[]
                }
            })
        },

        formatDate (value) {
           if(value){
            return dayjs(value).format("YYYY-MM-DD")
           }
         },
        exportEvent(){
            if(this.tableData.length>0){
                this.$refs.xTable.openExport({types: ['csv'] })
            }else{
                this.$message.error("没有数据可以导出!")
            }
            
        },
        activeEvent(){
            if(this.currentRow){
                this.showActiveBox =true
            }else{
                this.$message.error("请选择一条数据！")
            }
            
        },
        findList() {
            setTimeout(()=>{
                this.loading = false
            },10000)
            this.loading = true
            setTimeout(() => {
                this.tablePage.total =0
                this.tableData = []
                this.searchConfig.pageIndex = this.tablePage.currentPage
                this.searchConfig.pageSize = this.tablePage.pageSize
                GetMoPageDatas(this.searchConfig).then(res=>{
                    this.loading = false
                    if (res.Success) {
                        this.tableData = res.Datas
                        if(this.tableData.length>0){
                            if(!this.currentRow){
                                this.currentRow = this.tableData[0]
                            }else{
                                let _newRow = this.tableData.find(item=>item.CID==this.currentRow.CID)
                                if(this.currentRow && _newRow){
                                    this.currentRow = _newRow
                                }else{
                                    this.currentRow = this.tableData[0]
                                }
                            }
                            this.$refs.xTable.setRadioRow(this.currentRow)
                        }
                        this.tablePage.total = res.TotalRows
                    }  
                })
            }, 0)
        },
        searchEvent(resetPage=false) {
            if(resetPage){
                this.tablePage.currentPage = 1
                this.currentRow = null
            }
            this.findList()
        },
        handlePageChange({ currentPage, pageSize }) {
            this.currentRow = null
            this.tablePage.currentPage = currentPage
            this.tablePage.pageSize = pageSize
            this.findList()
        }
    }

}
</script>
<style>
.customBtnSize{
    width: 70px !important;
    height: 40px !important;
}
</style>