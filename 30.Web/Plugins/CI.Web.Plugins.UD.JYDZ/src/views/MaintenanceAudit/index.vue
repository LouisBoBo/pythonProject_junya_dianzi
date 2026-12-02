<template lang="">
  <div class="MaintenanceAudit">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex;flex-wrap: wrap;">
          <div style="margin:5px 0; ">
              </span>车间：</span>
              <el-select 
              v-model="workShop" 
              clearable 
              placeholder="请选择车间"
              size="mini"
              style="width: 70%"
              >
              <el-option
                v-for="item in workShops"
                :key="item.Name"
                :label="item.Name"
                :value="item.Name">
              </el-option>
            </el-select>
          
          </div>
<!-- 
          <div style="margin:5px 0; ">
              </span>维修状态：</span>
              <el-select 
              v-model="serviceStatus" 
              clearable 
              placeholder="请选择维修状态"
              size="mini"
              style="width: 70%"
              >
              <el-option
                v-for="item in options"
                :key="item.CDIC_CODE"
                :label="item.CDIC_NAME"
                :value="item.CDIC_CODE">
              </el-option>
            </el-select>
          
          </div> -->

          
          <div style="margin:5px 0; ">
              </span>设备类型：</span>
              <el-select v-model="faultType" clearable placeholder="请选择设备类型" size="mini" style="width:120px">
              <el-option  label="设备设施"
                value="设备设施">
              </el-option>
              <el-option label="厂房设施"
                value="厂房设施">
              </el-option>
            </el-select>
          
          </div>


          <div style="margin:5px 0; ">
            <span>关键字：</span>
            <el-input
              v-model="condition"
              clearable
              size="mini"
              style="width: 70%"
              placeholder="请输入设备名称搜索"
            ></el-input>
          </div>

          <div style="margin:5px 0; ">
            <span>时间：</span>
            <el-date-picker
            style="width: 85%"
            size="mini"
            v-model="dataValue"
            value-format="yyyy-MM-dd"
            type="daterange"
            range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
            align="right"
           
          ></el-date-picker>
           
          </div>
          <div style="margin:5px 0;margin-right: 20px; display: flex">
            <vxe-button
              size="mini"
              status="primary"
              content="查询"
              icon="el-icon-search"
              @click="queryButton"
            ></vxe-button>
            <vxe-button
              status="primary"
              content="审批"
              @click="deletes1(true)"
              size="mini"
            ></vxe-button>
            <vxe-button
              size="mini"
              status="danger"
              content="驳回"
              @click="deletes1(false)"
            ></vxe-button>
            <vxe-button
              status="info"
              content="重置"
              icon="el-icon-refresh-right"
              @click="reset"
              size="mini"
            ></vxe-button>

            <vxe-button     
              size="mini"
              icon="el-icon-upload"
            @click="exportAllDataEvent"
            >导出</vxe-button>
          </div>
        </div>
      </template>
</vxe-toolbar>

<vxe-table :loading="loading" border ref="xTable" show-overflow :data="tableData" :export-config="{}" resizable
  :row-config="{ isHover: true, isCurrent: true }">
  <vxe-column sortable type="seq" width="55" title="序号"></vxe-column>
  <vxe-column sortable type="checkbox" width="55"></vxe-column>
  <!-- <vxe-column sortable field="CREPAIR_CODE" width="100" title="报修单据"></vxe-column> -->
  <vxe-column sortable field="CWC_NO" width="160" title="设备编码"></vxe-column>
  <vxe-column sortable field="CWC_NAME" width="160" title="设备名称"></vxe-column>
  <vxe-column sortable field="REPAIR_TYPE" width="100" title="设备类型">
    <!-- <template #default="{row}">
      {{ row.CWC_NO ?  '设备设施' : '厂房设施' }}
    </template> -->
  </vxe-column>
  <vxe-column sortable field="CWC_CHILDREN.CWC_NAME" width="120" title="设备子节点">
  </vxe-column>
  <vxe-column sortable field="CREPAIR_TYPE" width="100" title="设备状态"></vxe-column>
  <vxe-column sortable field="CSTATUS_NAME" width="100" title="状态"></vxe-column>
  <vxe-column sortable field="CAPPLY_DATE" width="160" title="报修时间"></vxe-column>
  <vxe-column sortable field="CAPPLY_MAN_NAME" width="100" title="报修人"></vxe-column>
  <vxe-column sortable field="CIS_URGENT_ZH" width="100" title="是否紧急"></vxe-column>
  <vxe-column sortable field="CIS_PRODUCT_ZH" width="140" title="是否影响生产"></vxe-column>
  <!-- <vxe-column sortable field="CCLOSE_ISCLOSE" width="140" title="是否停机">
      <template v-slot="{ row }">
        {{ row.CIS_PRODUCT_ZH=='Y' ? '是':'否'}}
      </template>
     </vxe-column> -->
  
  <vxe-column sortable field="CERROR_DESC" width="100" title="故障描述"></vxe-column>
  <vxe-column sortable field="CASSIGNMENT_DATE" width="160" title="指派时间"></vxe-column>
  <vxe-column sortable field="CASSIGNMENT_MAN_NAME" width="100" title="派工人"></vxe-column>
  <!-- <vxe-column sortable field="CDEMAND_DATE" width="160" title="需求时间"></vxe-column> -->
  <vxe-column sortable field="CREPAIR_MAN_PRE_NAME" width="160" title="指派维修人"></vxe-column>
  <vxe-column sortable field="CREPAIR_MAN_NAME" width="100" title="维修人"></vxe-column>
  <vxe-column sortable field="CSTART_REPAIR_DATE" width="160" title="维修开始时间"></vxe-column>
  <vxe-column sortable field="CEND_REPAIR_DATE" width="160" title="维修结束时间"></vxe-column>
  <vxe-column sortable field="CEND_REPAIR_DATE1"  width="160" title="维修总时长">
    <template #default="{row}">
      {{ row.CEND_REPAIR_DATE ?calculateDuration(row.CSTART_REPAIR_DATE,row.CEND_REPAIR_DATE)  : '维修中' }}
    </template>
  </vxe-column>
  <vxe-column sortable field="CREPAIR_DESC" width="160" title="维修说明"></vxe-column>
  <vxe-column sortable field="CREPAIR_MATERIAL" width="160" title="物料消耗"></vxe-column>
  <vxe-column sortable field="CCLOSE_MAN_NAME" width="100" title="关闭人"></vxe-column>
  <vxe-column sortable field="CCLOSE_DATE" width="160" title="关闭时间"></vxe-column>

  <vxe-column sortable field="CSCORE" width="100" title="维修评分"></vxe-column>
  <vxe-column sortable field="CREMARK" width="200" title="备注"></vxe-column>
  <vxe-column sortable width="120" title="操作" fixed="right">
    <template #default="{row}">
          <el-button type="text" @click="viewImage(row)">{{row.ImageList? '查看图片' : ''}}</el-button>
        </template>
  </vxe-column>


</vxe-table>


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



<!-- 图片弹窗 -->
<vxe-modal title="查看图片详情" v-model="showImgeModal" width="600" height="350">
  <template #default>
                  <div style="display:flex;">
                    <el-image
                      style="width: 250px;margin-right:10px;height:200px;"
                      v-for="item in imageValue" 
                      :src="item.CIMAGE_PATH"
                      :preview-src-list="imageValue.map(item => item.CIMAGE_PATH)"
                      >
                    </el-image>
                  </div>   
                </template>
</vxe-modal>

</div>
</template>
<script>
import { GetWorkShop, GetRepairDatas_Web, GetErrorCode, GetRepairStatus,UpdateRepairClose_Web,UpdateRepairReject_Web } from "./Api";
import moment from "moment"; 
export default {
  name: "MaintenanceAudit",
  components: {},
  data() {
    return {
      loading: true,
      condition: "",
      dataValue: [moment().format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
      tableData: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      serviceStatus: '', //维修状态
      options: [], //维修下拉框
      faultType: '', //设备类型
      faultDatas: [],
      workShops: [], //下拉车间
      workShop: '', //选择车间
      showImgeModal: false,
      imageValue: [],
    };
  },

  created() { },
  mounted() {
    this.GetWorkShop()
    this.getTime()
    this.getList()
    this.GetRepairStatus()
    this.GetErrorCode()
  },
  methods: {
    viewImage(row) {
      this.imageValue = row.ImageList.map(item => ({
        CIMAGE_PATH: location.origin + '/' + item.CIMAGE_PATH,
        CID: item.CID
      }))
      this.showImgeModal = true
    },

    // 获取车间信息下拉
    GetWorkShop() {
      GetWorkShop('').then(res => {
        if (res.code == 200 && res.data.Success) {
          this.workShops = res.data.Datas
        }
      })
    },
    // 获取设备类型下拉
    GetErrorCode() {
      GetErrorCode().then(res => {
        if (res.code == 200 && res.data.Success) {
          this.faultDatas = res.data.Datas
        }
      })
    },

    // 获取维修状态下拉框
    GetRepairStatus() {
      GetRepairStatus().then(res => {
        if (res.code == 200 && res.data.Success) {
          this.options = res.data.Datas
        }
      })
    },
    deletes1(show) {
      let data = this.$refs.xTable.getCheckboxRecords(true).map(item => {
        let {CSCORE,CREMARK,CREPAIR_DESC,CCAUSE,CAUDIT_USERNAME,CID} = item
        let obj = {
          CSCORE,
          CREMARK,
          CREPAIR_DESC,
          CCAUSE,
          CAUDIT_USERNAME,
          CID
        }
        return obj
      })
      if(show){
        UpdateRepairClose_Web(data).then(res=>{
          if(res.code == 200 && res.data.Success){
            this.$message.success('审核成功')
            this.getList()
          }else{
            this.$message.error(res.data.Content)
          }
        })
      }
      else{
        this.$confirm("驳回选中的数据, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          UpdateRepairReject_Web(data).then(res=>{
          if(res.code == 200 && res.data.Success){
            this.$message.success('驳回成功')
            this.getList()
          }else{
            this.$message.error(res.data.Content)
          }
        })
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消驳回",
          });
        });
      }

      
    },
    calculateDuration(date1, date2) {
      const startDate = moment(date1, 'YYYY-MM-DD HH:mm:ss');
      const endDate = moment(date2, 'YYYY-MM-DD HH:mm:ss');

      const diffYears = endDate.diff(startDate, 'years');
      const diffMonths = endDate.diff(startDate, 'months');
      const diffDays = endDate.diff(startDate, 'days');
      const diffHours = endDate.diff(startDate, 'hours');
      const diffMinutes = endDate.diff(startDate, 'minutes');
      const diffSeconds = endDate.diff(startDate, 'seconds');

      let years = 0;
      let months = 0;
      let days = 0;
      let hours = 0;
      let minutes = 0;
      let seconds = 0;

      // 调整月份和天数，因为moment.js的diff方法可能会返回负数
      if (diffYears > 0) {
        years = diffYears;
        months = diffMonths % 12;
        days = diffDays % 30; // 简化处理，实际月份天数可能不同
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffMonths > 0) {
        months = diffMonths;
        days = diffDays % 30; // 简化处理
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffDays > 0) {
        days = diffDays;
        hours = diffHours % 24;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffHours > 0) {
        hours = diffHours;
        minutes = diffMinutes % 60;
        seconds = diffSeconds % 60;
      } else if (diffMinutes > 0) {
        minutes = diffMinutes;
        seconds = diffSeconds % 60;
      } else {
        seconds = diffSeconds;
      }

      // 构建输出字符串
      let output = '';
      if (years > 0) {
        output += `${years}年`;
      }
      if (months > 0) {
        output += `${months}月`;
      }
      if (days > 0) {
        output += `${days}天`;
      }
      if (hours > 0) {
        output += `${hours}小时`;
      }
      if (minutes > 0) {
        output += `${minutes}分钟`;
      }
      if (seconds > 0) {
        output += `${seconds}秒`;
      }
      return output || '0秒';
    },

    setTime(value) {
      // 将日期字符串转换为日期对象
      var date = new Date(value);
      // 获取年、月、日、小时、分钟、秒
      var year = date.getFullYear();
      var month = ("0" + (date.getMonth() + 1)).slice(-2);
      var day = ("0" + date.getDate()).slice(-2);
      var hours = ("0" + date.getHours()).slice(-2);
      var minutes = ("0" + date.getMinutes()).slice(-2);
      var seconds = ("0" + date.getSeconds()).slice(-2);
      // 拼接成想要的格式
      var formattedDate = year + "-" + month + "-" + day;
      return formattedDate
    },
    getTime() {
      // 获取当前日期和时间
      var currentDate = new Date();

      // 获取当前日期的时间戳（以毫秒为单位）
      var currentTimestamp = currentDate.getTime();

      // 计算一周前的时间戳（7天前）
      var oneWeekAgoTimestamp = currentTimestamp - (7 * 24 * 60 * 60 * 1000);

      // 使用计算出的时间戳创建开始日期和结束日期的 Date 对象
      var startDate = new Date(oneWeekAgoTimestamp);
      var endDate = currentDate;

      // 设置开始日期的时分秒为当前时间的时分秒
      startDate.setHours(currentDate.getHours());
      startDate.setMinutes(currentDate.getMinutes());
      startDate.setSeconds(currentDate.getSeconds());

      // 设置结束日期的时分秒为当前时间的时分秒
      endDate.setHours(currentDate.getHours());
      endDate.setMinutes(currentDate.getMinutes());
      endDate.setSeconds(currentDate.getSeconds());


      this.dataValue = [this.setTime(startDate), this.setTime(endDate)]

    },
    getList() {
      const params = {
        condition: this.condition,
        startTime: this.dataValue[0] || '',
        endTime: this.dataValue[1] || '',
        REPAIR_TYPE: this.faultType,
        workshop: this.workShop,
        Status: this.serviceStatus,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
      };
      GetRepairDatas_Web(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;

          this.loading = false
        } else {
          this.loading = false
          this.$message.error(res.data.Content)
        }
      });
    },

    // 导出
    exportAllDataEvent() {

      const params = {
        condition: this.condition,
        startTime: this.dataValue[0] || '',
        endTime: this.dataValue[1] || '',
        REPAIR_TYPE: this.faultType,
        workshop: this.workShop,
        Status: this.serviceStatus,
        pageIndex: 1,
        pageSize: this.pageParams.totalResult,
      };
      GetRepairDatas_Web(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          setTimeout(() => {
            this.$refs.xTable.exportData({
              filename: '维修',
              type: 'xlsx',
              isHeader: true,
              isFooter: true,
              data: res.data.Datas
            })
            this.loading = false
          }, 100)
        } else {
          this.loading = false
          this.$message.error(res.data.Content)
        }
      });

    },
    queryButton() {
      this.pageParams.currentPage = 1;
      this.getList()
    },
    reset() {
      this.condition = '';
      this.getTime();
      this.pageParams.currentPage = 1;
      this.getList()
    },
    pageChange(val) {
      console.log(val);
      this.pageParams.currentPage = val.currentPage
      this.pageParams.pageSize = val.pageSize
      this.getList()
    },
  },
};
</script>
<style lang="scss">
.MaintenanceAudit {
  margin-top: 10px;
  height: calc(100vh - 140px);
  padding: 5px 10px 10px 10px;
  background: #fff;

  .vxe-table--body-wrapper {
    height: calc(100vh - 335px);
  }

  .vxe-table--render-default .vxe-body--column>.vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .vxe-body--column {
    // cursor: move;
    font-size: 12px;
  }
}
</style>
