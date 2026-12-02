<template >
    <div class="ClockAttendance">
        <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <!-- <template #buttons>
                <el-upload 
                    ref="upload" 
                    action="#" 
                    :on-change="handleChange_upload" 
                    :limit="1"
                    :file-list="fileList_XLSX" 
                    :accept="'.xlsx,.xls'" 
                    :show-file-list="false"
                    :auto-upload="false">
                    <el-button slot="trigger" size="small" type="primary">AP导入</el-button>
                </el-upload>

                <el-upload 
                    ref="upload" 
                    action="#" 
                    :on-change="handleChange_upload1" 
                    :limit="1"
                    style="margin:0 10px"
                    :file-list="fileList1" 
                    :accept="'.xlsx,.xls'" 
                    :show-file-list="false"
                    :auto-upload="false">
                    <el-button slot="trigger" size="small" type="primary">TP导入</el-button>
                </el-upload>
            </template> -->
            <template #tools>
                    <span class="demonstration">日期: &nbsp;</span>
                    <el-date-picker
                        size="mini"
                        :clearable="false"
                        v-model="formData.date"
                        type="daterange"
                        style="width: 280px;"
                        date-format="MMM DD, YYYY"
                        value-format="yyyy-MM-dd"
                        range-separator="至"
                        start-placeholder="开始日期"
                        end-placeholder="结束日期"
                        >
                        </el-date-picker>
                    &nbsp;&nbsp;&nbsp;
                <span style="color: #333; font-size: 14px">关键字: &nbsp;</span>
                <el-input size="mini" v-model="formData.condition" style="width: 180px;"> </el-input>
                &nbsp;&nbsp;&nbsp;
                <el-button 
                    type="primary" 
                    size="small" 
                    icon="el-icon-search" 
                    @click="onSubmit"
                >查询</el-button>

                <!-- <el-button     
                        size="small"
                        icon="el-icon-upload"
                        @click="exportAllDataEvent"
                >导出</el-button> -->
            </template>
        </vxe-toolbar>
        <vxe-table
            ref="xTable"
            border align="center"
            show-overflow
            keep-source
            :loading="loading"
            resizable
           :row-config="{isHover: true, isCurrent:true}"
            :data="tableData"
            >
            <vxe-colgroup header-class-name="colgroup" title="资格从业证报表">
                <vxe-column type="seq" title="序号" width="80"></vxe-column> 
                
                <vxe-column field="CWC_NAME" title="部门" min-width="130"></vxe-column> 
                <vxe-column field="CDISPLAY_NAME" title="姓名" width="130"></vxe-column> 
                <vxe-column field="CUSER_NAME" title="工号" width="130">
                    <!-- <template #default="{ row }">
                        <span v-if="row.Absenteeism=='1'" class="_span"></span>
                    </template> -->
                </vxe-column> 
                <vxe-column field="SHIFT_NO" title="日期" min-width="130">
                    <template #default="{ row }">
                       {{ getTime(row.CDATE) }}
                    </template>
                </vxe-column> 
                <vxe-column field="CSHIFT" title="班次" width="130">
                    <!-- <template #default="{ row }">
                        <span v-if="row.Absenteeism!='1'" class="_span"></span>
                    </template> -->
                </vxe-column> 
                <vxe-column field="CWORK_TIME" title="上班时间" min-width="150"></vxe-column> 
                <vxe-column field="COFF_TIME" title="下班时间" min-width="150">
                    <!-- <template #default="{ row }">
                       {{ getTime(row.StartTime) }}
                    </template> -->
                </vxe-column> 
               

                <vxe-colgroup title="资格证">
                    <vxe-column field=" CKEY_POSITIONS" title="关键岗位" width="130">
                        <template #default="{ row }">
                            <span v-if="row.CKEY_POSITIONS=='1'" class="_span"></span>
                        </template>
                    </vxe-column> 
                    <vxe-column field="CRECRUIT" title="招聘专业化" width="130">
                        <template #default="{ row }">
                            <span v-if="row.CRECRUIT=='1'" class="_span"></span>
                        </template>
                    </vxe-column>
                    <vxe-column field="CTRAIN" title="培训专业化" width="130">
                        <template #default="{ row }">
                            <span v-if="row.CTRAIN=='1'" class="_span"></span>
                        </template>
                    </vxe-column>
                    <vxe-column field="CAPPOINTMENT" title="任职专业化" width="130">
                        <template #default="{ row }">
                            <span v-if="row.CAPPOINTMENT=='1'" class="_span"></span>
                        </template>
                    </vxe-column>
                </vxe-colgroup>
            </vxe-colgroup>
             
        </vxe-table>
           <!-- 分页 -->
           <vxe-pager
              align="right"
              size="small"
              @page-change="pageChange"
              :current-page.sync="pageParams.currentPage"
              :page-size.sync="pageParams.pageSize"
              :total="pageParams.totalResult"
              :layouts="[
                'PrevJump',
                'PrevPage',
                'JumpNumber',
                'NextPage',
                'NextJump',
                'Sizes',
                'FullJump',
                'Total',
              ]"
            >
            </vxe-pager>


    </div>
</template>
<script>
import { ParseFileFn,getAll} from "./Api";
import moment from 'moment'
export default {
    name: 'ClockAttendance',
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
            fileList1:[],
            date:moment().subtract(1,'months'),
            ExeclTag:1,
              
            formData: {
                "date":"",
                "condition":"",//处理方式 00：未处理 01：退货 02：让步接受 03：供应商选别 04：返工处理 05：威廉臣选别
                "startDt":"",//检验日期
                "endDt":"",//检验日期(默认当月)
            },
         

        }
    },
    computed: {
             
    },
    created() {
        this.$nextTick(() => {
            // 手动将表格和工具栏进行关联
            this.$refs.xTable.connect(this.$refs.xToolbar);
        });
    },
    mounted() {
        this.formData.date =[this.getTime(moment().subtract(1, 'month')),this.getTime(moment())];
        this.getAll()

    },
    methods: {
       
        // TP导入
        async handleChange_upload(file, fileList) {
            var str = file.name;
            var target = "AP";
            var containsTP = str.toLowerCase().includes(target.toLowerCase());
            if(!containsTP) {
                this.$message.error('导入文件类型不是AP文件')
                return
            } 
            this.ExeclTag = 1
            this.loading = true
            this.date = moment().format('YYYY-MM')
            if (file.raw) {
                let _base64Data = await this.getBase64(file.raw)

                let params = {
                    ExeclTag:1,
                    FileContent:_base64Data
                }
             ParseFileFn(params).then(res=>{
                if (res.code == 200 && res.data.Success) {
                    this.$message.success(res.data.Content)
                    this.getAll()
                 
                }else {
                        this.$message.error(res.data.Content)
                    }
             }).finally(()=>{
                this.loading = false
             })
                this.fileList_XLSX = []
            }

        },

        // AP导入
        async handleChange_upload1(file, fileList) {
            var str = file.name;
            var target = "TP";
            var containsTP = str.toLowerCase().includes(target.toLowerCase());
            if(!containsTP) {
                this.$message.error('导入文件类型不是TP文件')
                return
            } 
            this.ExeclTag = 2
            this.loading = true
            this.date = moment().format('YYYY-MM')
            if (file.raw) {
                let _base64Data = await this.getBase64(file.raw)

                let params = {
                    ExeclTag:2,
                    FileContent:_base64Data
                }
             ParseFileFn(params).then(res=>{
                if (res.code == 200 && res.data.Success) {
                    if (res.code == 200 && res.data.Success) {
                        this.$message.success(res.data.Content)
                        this.getAll()
                    }else {
                        this.$message.error(res.data.Content)
                    }
                }
             }).finally(()=>{
                this.loading = false
             })
                this.fileList1 = []
            }

        },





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
       
        exportAllDataEvent(){
            let params = {
                // ItemNo:this.ProductNo,
                ExeclTag:this.ExeclTag,
                Year: moment(this.date).format('YYYY'),
                Month:moment(this.date).format('MM'),
                PageIndex:1,
                PageSize:this.pageParams.totalResult
            }

            getAll(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.$refs.xTable.exportData({
                        filename: this.ExeclTag==1?'AP报表':'TP报表',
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
            this.loading = true;
            this.pageParams.currentPage = 1
            this.pageParams.pageSize = 10 
            this.getAll()
        },
        //重置
        reset() {
            this.ExeclTag = 1;
            this.loading = true;
            this.pageParams.currentPage = 1
            this.pageParams.pageSize = 10 
            this.getAll()
        },

        // 获取数据
        getAll(){
            if(!this.formData.date){
                this.$message.error('请选择日期');
                return
            }
            this.loading = true
            let params = {
                "condition":this.formData.condition,//处理方式 00：未处理 01：退货 02：让步接受 03：供应商选别 04：返工处理 05：威廉臣选别
                "startTime": this.formData.date?.length > 0 ? this.getTime(this.formData.date[0]) : "", // 开始时间
                "endTime": this.formData.date?.length > 0 ? this.getTime(this.formData.date[1]) : "", // 结束时间
                "PageSize": this.pageParams.pageSize, // 每页记录数
                "PageIndex": this.pageParams.currentPage,// 当前页
            };
            getAll(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData = res.data.Datas
                    this.pageParams.totalResult = res.data.TotalRows
                }
            }).finally(()=>{
                this.loading = false
            })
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
                let M = (dateString.getMonth() + 1) < 10 ? '0'+(dateString.getMonth() + 1) : (dateString.getMonth() + 1)
                let D = dateString.getDate() < 10 ? '0' + dateString.getDate() : dateString.getDate()
                let H =  dateString.getHours() < 10 ? '0' +  dateString.getHours() :  dateString.getHours()
                let Min =  dateString.getMinutes() < 10 ? '0'+  dateString.getMinutes() :  dateString.getMinutes()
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
<style lang="scss">
.ClockAttendance {
    padding: 5px 10px 0px 10px;
    background: #fff;
    height: calc(100vh - 130px);
    .vxe-table--body-wrapper {
        height: calc(100vh - 265px);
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
    ._span{
        display: block;
        width: 8px;
        height: 8px;
        border-radius: 50%;
        margin: auto;
        background-color: #000;
        box-shadow: 2px 2px 4px rgba(0, 0, 0, 0.25); /* 这里是添加的阴影效果 */
    }
    .colgroup{
        font-size: 18px;
        font-weight: bold;
        color: #000;
        background-color: #e6f7ff;

    }
}

</style>