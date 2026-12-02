<template lang="">
  <div class="TorqueTest">
      <vxe-toolbar class="toolbarCla" ref="xToolbar">
          <template #buttons>
              <div style="display:flex">
              
                  <el-button 
                    class="pinBtnAddCla" 
                    icon="el-icon-plus" 
                    type="primary" 
                    size="small" 
                    @click="addBtn"
                  >
                  新增
                  </el-button>
          </div>
        </template>
        <template #tools>
             <div style="display:flex;align-items:center">
                 <div style="display:flex;align-items:center">
                      <span>关键词：</span>
                      <el-input
                          style="width: 180px; margin: 0 10px"
                          size="small"
                          v-model="keywords"
                          @keyup.enter.native="queryButton"
                          placeholder="请输入关键词搜索"
                      />
                  </div>
                 <div style="display:flex;align-items:center">
                  <span>时间：</span>
                  <el-date-picker
                      size="small"
                      v-model="dataValue"
                      format="yyyy-MM-dd HH:mm:ss"
                      type="datetimerange"
                      range-separator="至"
                      start-placeholder="开始日期"
                      end-placeholder="结束日期">
                  </el-date-picker>
                 </div>

              </div>
            <div style="display:flex;margin:0 15px">
                <el-button 
                    type="primary" 
                    size="small" 
                    icon="el-icon-search" 
                    @click="queryButton"
                >查询</el-button>
                <el-button 
                    type="info" 
                    @click="reset" 
                    size="small" 
                    icon="el-icon-refresh-right"
                >重置</el-button>
                <el-button 
                    type="info" 
                    @click="exportAllDataEvent" 
                    size="small" 
                    icon="el-icon-upload"
                >导出</el-button>


            </div>
      </template>
      </vxe-toolbar>
        <vxe-table 
          border 
          ref="xTable1" 
          :data="tableData"
          :loading="loading"
          :export-config="{}"
          resizable
          :row-config="{isHover: true, isCurrent:true}"
          show-overflow
          align="center"
            >
            <vxe-column field="CWC_NO"  title="设备编号" width="180"> </vxe-column>
            <vxe-column field="CWC_NAME"  title="设备名称" width="140"> </vxe-column>
            <vxe-column field="CSTANDARD_VALUE" title="标准值" width="130"></vxe-column>
            <vxe-column field="CSP1" title="SP1" width="120"></vxe-column>
            <vxe-column field="CSP2" title="SP2" width="120"></vxe-column>
            <vxe-column 
              v-for="n in 10" 
              :key="n+2"
              :field="`CSP${n+2}`" 
              :title="`SP${n+2}`" 
              width="120"
            >
              <template #default="{row}">
                <span>
                  {{ showSPColumn(n+2, row.CNumberofaxes) ? (row[`CSP${n+2}`] || 0) : '/' }}
                </span>
              </template>
            </vxe-column>
            <vxe-column field="CDISPLAY_NAME" title="记录人" width="120"></vxe-column>
           
            <vxe-column field="CDATETIME_CREATED" title="记录时间" width="160">
              <template #default="{row}">
                <span>{{getTime(row.CDATETIME_CREATED)}}</span>
              </template>
            </vxe-column>
            <vxe-column field="CRESULT" title="判定结果"width="150"></vxe-column>
            <vxe-column field="CREMARK" title="备注"width="150"></vxe-column>
        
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

        <!-- 新增或编辑弹窗关闭 -->
        <vxe-modal v-model="showModal" height="700" width="90%" @close="close('modalForm')" v-if="showModal">
            <template #title>
              <span>{{title}}</span>
            </template>

            <template #default>
              <div style="display:flex;align-items:center;justify-content:space-between;margin:15px 0">
                  <div style="display:flex;align-items:center;">
                      <span style="width:100px">设备编号：</span>
                      <el-input 
                        v-model="deviceCode"
                        size="small"
                        @focus="getItem"
                        placeholder="请选择设备编号"
                      ></el-input>
                  </div>
                  <div style="display:flex;align-items:center;">
                    <span style="width:80px">标准值：</span>
                    <el-input 
                       v-model="standard"
                       size="small" 
                       placeholder="请输入标准值"
                    ></el-input>
                  </div>
              </div>
              <div style="display:flex;align-items:center;justify-content:flex-start;">
                  <el-button 
                    icon="el-icon-plus" 
                    type="primary" 
                    size="small"
                    @click="addAxle"
                  >新增</el-button>

                  <el-radio-group v-model="axle" style="margin:20px;">
                      <el-radio :label="2">2轴</el-radio>
                      <el-radio :label="4">4轴</el-radio>
                      <el-radio :label="6">6轴</el-radio>
                      <el-radio :label="12">12轴</el-radio>
                  </el-radio-group>
              </div>
            

              <vxe-table
                  border
                  resizable
                  show-overflow
                  :data="tableData1"
                  height="350"
                  :edit-config="{trigger: 'click', mode: 'cell'}">
                  <vxe-column field="CSP1" title="SP1">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP1" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP2" title="SP2" >
                    <template #default="{ row }">
                      <el-input v-model="row.CSP2" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP3" title="SP3" v-if="axle >= 4">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP3" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP4" title="SP4" v-if="axle >= 4">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP4" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP5" title="SP5" v-if="axle >= 6">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP5" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP6" title="SP6" v-if="axle >= 6">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP6" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP7" title="SP7" v-if="axle === 12">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP7" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP8" title="SP8" v-if="axle === 12">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP8" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP9" title="SP9" v-if="axle === 12">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP9" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP10" title="SP10" v-if="axle === 12">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP10" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP11" title="SP11" v-if="axle === 12">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP11" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CSP12" title="SP12" v-if="axle === 12">
                    <template #default="{ row }">
                      <el-input v-model="row.CSP12" type="number"></el-input>
                    </template>
                  </vxe-column>
                  <vxe-column field="CRESULT" title="判定结果" :edit-render="{}">
                   
                    <template #edit="{ row }">
                      <el-select v-model="row.CRESULT">
                        <el-option key="1" value="ACC" label="ACC"></el-option>
                        <el-option key="2" value="NG" label="NG"></el-option>
                      </el-select>
                    </template>
                  </vxe-column>
                  <vxe-column title="操作" >
                    <template #default="{ row }">
                      <el-link type="danger" :underline="false" @click="delRow(row)">删除</el-link>
                    </template>
                  </vxe-column>
                 
                </vxe-table>

                <el-input
                    type="textarea"
                    :rows="3"
                    placeholder="请输入备注"
                    v-model="remark">
              </el-input>

              <div style="display:flex;justify-content:flex-end;margin-top:20px">
                  <el-button type="primary" @click="submitForm">确认</el-button>
                  <el-button @click="resetForm">取消</el-button>
              </div>
         
            </template>
         

           
       </vxe-modal>

       <!-- 设备弹窗 -->
      <itemModal
          :showItemModal="showItemModal"
          @showItemModal="showItemModal = false"
          @postItemData="getItemData"
          ref="itemData"
      ></itemModal>
   
  </div>
</template> 
<script>
import {
GetAllData,
BatchAdd
} from "./Api";
import itemModal from './itemModal.vue'
import moment from "moment";
import {nanoid} from 'nanoid'
export default {
  name: "TorqueTest",
  components: {
    itemModal
  },
  data() {
    return {
      moment,
      keywords:'',  //关键字
      dataValue:[],
      title:'新增夹头扭力测试',
      showModal: false, //弹框显示与隐藏
      loading: false, //表格加载中
      loading: false, //加载状态
      tableData: [], //模板列表
      showItemModal:false,
      pageParams: {
          currentPage: 1,
          pageSize: 10,
          totalResult: 10,
      }, 
      axle: 12,
      remark:'', //备注
      deviceCode:'', //设备编码
      deviceCID:null,
      standard:'', //标准值
      tableData1:[
          {
            CSP1: 0,
            CSP2:0,
            CSP3: 0,
            CSP4: 0,
            CSP5: 0,
            CSP6: 0,
            CSP7: 0,
            CSP8: 0,
            CSP9: 0,
            CSP10: 0,
            CSP11: 0,
            CSP12: 0,
            CRESULT: "ACC", /*判断结果*/
            id:0,
          },
      ]
    };
  },
  computed:{
      timeDate() {
          let timeDate = new Date();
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
      this.setTimeValue()
      this.GetAllData()
  },
  mounted() {
  },
  methods: {
      //  新增按钮
      addBtn(){
        this.showModal = true
      },

      // 选择设备
      getItem(){
        this.showItemModal = true
        this.$refs.itemData.GetDeviceDatas()
      },

      getItemData(data){
        console.log(data);
        this.deviceCode = data.CWC_NO
        this.deviceCID = data.CWC_ID
        this.showItemModal = false
      },

      // 删除一行
      delRow(row){
          this.tableData1 = this.tableData1.filter(item=>{
            return  item.id !== row.id
          })
      },
      // 新增一行
      addAxle(){
        const newRow = {
          CSP1: 0,
          CSP2: 0,
          CSP3: 0,
          CSP4: 0,
          CSP5: 0,
          CSP6: 0,
          CSP7: 0,
          CSP8: 0,
          CSP9: 0,
          CSP10: 0,
          CSP11: 0,
          CSP12: 0,
          CRESULT: "ACC",
          id: nanoid()
        }
        
        // 根据选择的轴数清除不需要的字段
        if (this.axle < 12) {
          for (let i = this.axle + 1; i <= 12; i++) {
            delete newRow[`CSP${i}`]
          }
        }
        
        this.tableData1.push(newRow)
      },


      // 新增弹窗提交按钮
      submitForm(formName){
          let data =  this.tableData1.map(item=>{
                item.CWC_ID = this.deviceCID
                item.CSTANDARD_VALUE = this.standard
                item.CNumberofaxes = `${this.axle}轴`
                item.CREMARK = this.remark,
                item.CSAVE_NUMBER = '1'
                return item
          })
          BatchAdd(data).then(res=>{
            if(res.code == 200){
              if(res.data.Content == '存在NG数据，是否继续提交'){
                this.$confirm('存在NG数据，是否继续提交?', '提示', {
                    confirmButtonText: '确定',
                    cancelButtonText: '取消',
                    type: 'warning'
                }).then(() => {
                  let arr = data.map(item=>{
                    item.CSAVE_NUMBER = '2'
                    return item
                  })
                  BatchAdd(arr).then(res=>{
                    if(res.code == 200 ){
                      this.$message.success(res.data.Content)
                      this.showModal = false
                      this.GetAllData()
                    }else {
                      this.$message.error(res.data.Content)
                    }
                  })
                }).catch(() => {
                    this.$message({
                      type: 'info',
                      message: '已取消删除'
                    });          
                });
              }else {
                this.$message.error(res.data.Content)
              }
            }
          })

      },

   
      // 取消弹窗
      resetForm(){
        this.showModal = false
      },

      // 关闭弹窗
      close(formName){
        this.showModal = false
      },
      // 查询按钮
      queryButton(){
          this.pageParams.currentPage = 1
          this.GetAllData() 
      },

      // 获取列表数据
      GetAllData(){  
          this.loading = true 
          let params = {
              condition:this.keywords,
              startTime:this.dataValue[0],
              endTime:this.dataValue[1],
              pageIndex:this.pageParams.currentPage,
              pageSize:this.pageParams.pageSize
          }
          GetAllData(params).then(res=>{
              if(res.code == 200 && res.data.Success){
                  this.tableData = res.data.Datas
                  this.pageParams.totalResult = res.data.TotalRows
                  this.loading = false
              }
          })
      },

      // 导出
      exportAllDataEvent(){
        if (this.tableData.length === 0) {
          this.$message.info('没有可以导出的数据')
          return
        }
        let params = {
          condition: this.keywords,
          startTime: this.dataValue[0],
          endTime: this.dataValue[1],
          pageIndex: 1,
          pageSize: this.pageParams.totalResult
        }
        GetAllData(params).then(res=>{
          if(res.code == 200 && res.data.Success){
            let arr = res.data.Datas.map(item => {
              // 处理时间格式
              item.CDATETIME_CREATED = this.getTime(item.CDATETIME_CREATED)
              
              // 处理SP值，大于轴数的显示为"/"
              const axleNumber = parseInt(item.CNumberofaxes?.replace('轴', '')) || 0
              for(let i = 1; i <= 12; i++) {
                if (i > axleNumber) {
                  item[`CSP${i}`] = '/'
                } else {
                  item[`CSP${i}`] = item[`CSP${i}`] || 0
                }
              }
              
              return item
            })
            
            this.$refs.xTable1.exportData({
              filename: '夹头扭力测试',
              type: 'xlsx',
              isHeader: true,
              isFooter: true,
              data: arr
            })
          } else {
            this.$message.error(res.data.Content || res.msg)
          }
        })
      },

      // 默认时间设置
      setTimeValue() {
          let timeDate = new Date();
          let Y = timeDate.getFullYear();
          let H = timeDate.getHours();
          let M = timeDate.getMonth() + 1;
          let D = timeDate.getDate(); 
          M = M < 10 ? "0" + M : M;
          D = D < 10 ? "0" + D : D;
          if(this.timeDate === '08:00:00'){
            this.dataValue[0] = moment().subtract(30,'days').format(`YYYY-MM-DD ${this.timeDate}`)
            this.dataValue[1] = `${Y}-${M }-${D} ${this.timeDate === '20:00:00' ? '08:00:00' : '20:00:00'}`
          } else {
            this.dataValue[0] = moment().subtract(30,'days').format(`YYYY-MM-DD ${this.timeDate}`)
            this.dataValue[1] = moment().format(`YYYY-MM-DD ${this.timeDate === "20:00:00" ? "08:00:00" : "20:00:00"}`)
          }
    },

    // 时间格式化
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


    
       //分页
       pageChange(val) {
          this.loading = true;
          this.pageParams.currentPage = val.currentPage;
          this.pageParams.pageSize = val.pageSize; 
          this.GetAllData()    
       },
    
      reset(){
          this.keywords = ''
          this.GetAllData()
      },

      showSPColumn(spNumber, axleStr) {
        if (!axleStr || axleStr === '') return false;
        
        const axleNumber = parseInt(axleStr.replace('轴', ''));
        
        if (isNaN(axleNumber)) return false;
        
        return spNumber <= axleNumber;
      },

  },
};
</script>
<style lang="scss">
.TorqueTest {
    padding: 5px 10px 0px 10px;
    background: #fff;
    margin: 10px;
    height: calc(100vh - 133px);
    .vxe-table--body-wrapper {
      height: calc(100vh - 335px);
    }

}

</style>
