<template lang="">
  <div class="MaintenanceAssign">
    <!-- 表头 -->
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <div style="display: flex;flex-wrap: wrap;">
          <div style="margin:5px 0;margin-right: 10px; ">
              </span>设备类型：</span>
              <el-select v-model="repairType" clearable placeholder="请选择设备类型" size="mini" style="width:120px">
              <el-option  label="设备设施"
                value="设备设施">
              </el-option>
              <el-option label="厂房设施"
                value="厂房设施">
              </el-option>
            </el-select>
          </div>
          <div style="margin:5px 0; margin-right: 10px;">
              </span>指派状态：</span>
              <el-select v-model="assignStatus"  placeholder="请选择设备类型" size="mini" style="width:120px">
              <el-option  label="待派工"
                value="EAM_REPAIR_STATUS_NEW">
              </el-option>
              <el-option label="已派工"
                value="EAM_REPAIR_STATUS_ASSIGNMENT">
              </el-option>
            </el-select>
          </div>
          <div style="margin:5px 0; margin-right: 10px;">
            <span>关键字：</span>
            <el-input
              v-model="condition"
              clearable
              size="mini"
              style="width:120px"
              placeholder="请输入设备名称搜索"
            ></el-input>
          </div>
          <div style="margin:5px 0; margin-right: 10px;">
            <span>时间：</span>
            <el-date-picker
            style="width: 220px"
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
          <div style="margin:5px 0; display: flex">
            <vxe-button
              size="mini"
              status="primary"
              content="查询"
              icon="el-icon-search"
              @click="queryButton"
            ></vxe-button>
            <vxe-button
              status="info"
              content="重置"
              icon="el-icon-refresh-right"
              @click="reset"
              size="mini"
            ></vxe-button>

          </div>
        </div>
      </template>
</vxe-toolbar>

<vxe-table :loading="loading" border ref="xTable" show-overflow :data="tableData" :export-config="{}" resizable
  :row-config="{ isHover: true, isCurrent: true }">
  <vxe-column sortable type="seq" width="55" title="序号"></vxe-column>
  <vxe-column sortable field="CAPPLY_DATE" min-width="160" title="报修时间"></vxe-column>
  <vxe-column sortable field="CWC_NAME" min-width="160" title="设备名称"></vxe-column>
  <vxe-column sortable field="REPAIR_TYPE" width="100" title="设备类型">
    
  </vxe-column>
  <vxe-column sortable field="CREPAIR_CODE_JOIN" min-width="150" title="维修单号">
  </vxe-column>
  <vxe-column sortable field="CAPPLY_MAN_NAME" width="100" title="报修人"></vxe-column>

 
  <vxe-column sortable field="CIS_URGENT_ZH" width="100" title="是否紧急">
  </vxe-column>
  <vxe-column sortable field="CIS_PRODUCT_ZH" width="140" title="是否影响生产">
 
  </vxe-column>
  <vxe-column sortable field="CSTATUS_NAME" width="100" title="状态">
    <template #default="{row}">
      <span >{{row.CSTATUS_NAME}}</span>
    </template>
  </vxe-column>
  <vxe-column sortable width="120" title="操作" fixed="right">
    <template #default="{row}">
          <el-button type="text" @click="viewAssign(row)">指派</el-button>
    </template>
  </vxe-column>
</vxe-table>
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

<!-- 弹窗 -->
<vxe-modal
      v-model="showImgeModal"
      v-if="showImgeModal"
      show-zoom
      size="mini"
      showFooter
      width="800"
      height="600"
      :title="title"
    >
      <template #default>
        <div>
          <vxe-form
            :data="record"
            ref="record"
            :span="12"
            title-width="100"
          >
          <vxe-form-item
              title="指派人员:"
              :span="24"
              :item-render="{}"
            >
              <template #default="{ data }">
                <el-select v-model="AssignShop" value-key="value" clearable placeholder="请选择指派人员" size="mini" style="width:120px">
                  <el-option v-for="(item, index) in AssignShops"  :key="item.value + index"  :label="item.text" :value="item">
                  </el-option>
                </el-select>                
              </template>
            </vxe-form-item>
            <vxe-form-item
              title=""
              :span="24"
              title-width="0"
              :item-render="{}"
            >
              <template #default="{ data }">
                <div
                  style="
                    width: 100%;
                    background-color: #dcdfe6;
                    text-align: center;
                    font-size: 16px;
                    font-weight: bold;
                    padding: 5px 0;
                  "
                >
                  维修详情
                </div>
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="类型:"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.REPAIR_TYPE }}&ensp;&ensp;{{ record.CREPAIR_CODE_JOIN }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="当前状态:"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.CSTATUS_NAME  }}
                <!-- {{ CSTATUS(record.CSTATUS)  }} -->
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="申请时间:"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.CAPPLY_DATE }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="申请人:"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.CAPPLY_MAN_NAME }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="设备编号:"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.CWC_NO }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="车间设备:"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.CSTATION_NAME }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="是否紧急:"
              field="CQTY_IN"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.CIS_URGENT_ZH }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="是否影响生产:"
              field="CQTY_IN"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.CIS_PRODUCT_ZH }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="故障描述:"
              field="CQTY_IN"
              :span="12"
              :item-render="{}"
            >
              <template #default="{ data }">
                {{ record.CERROR_DESC }}
              </template>
            </vxe-form-item>
            <vxe-form-item
              title="图片:"
              :span="24"
              :item-render="{}"
              v-if="imageValue"
            >
              <template #default="{ data }">
                <div style="display: flex; flex: 0 0 auto; flex-wrap: wrap">
                  <el-image
                    style="width: 50px; height: 50px; margin-right: 10px"
                    v-for="item in imageValue"
                    :key="item.CIMAGE_PATH"
                    :src="item.CIMAGE_PATH"
                    :preview-src-list="
                      imageValue.map((item) => {
                        if(item.CTYPE==1){
                          return item.CIMAGE_PATH
                        }
                      })
                    "
                  >
                  </el-image>
                </div>
              </template>
            </vxe-form-item>
          </vxe-form>
        </div>
      </template>
      <template #footer>
        <div style="text-align: right; margin-top: 10px; ">
          <vxe-button type="reset" @click="cancel" 
            >关闭</vxe-button
          >
          <vxe-button  status="primary" @click="submitForm" 
            >提交</vxe-button
          >
        </div>
      </template>
    </vxe-modal>

</div>
</template>
<script>
import { getAssignList, UpdateAssignment,GetNewRepairDatas } from "./Api";
import moment from "moment"; 
import { getLocalStorageStore } from '@/util/setStore'
export default {
  name: "MaintenanceAssign",
  components: {},
  data() {
    return {
      loading: true,
      condition: "",
      title: "维修指派",
      dataValue: [moment().format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
      tableData: [],
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      serviceStatus: '', //维修状态
      options: [], //维修下拉框
      repairType: '', //设备类型
      assignStatus: 'EAM_REPAIR_STATUS_NEW', //设备类型
      faultDatas: [],
      AssignShops: [], //
      AssignShop: '', //
      showImgeModal: false,
      imageValue: [],
      record:{},
    };
  },

  created() { },
  mounted() {
    this.getAssignList()
    this.getTime()
    this.getList()
  },
  methods: {
    viewAssign(row) {
      this.record = row
      this.showImgeModal = true
    },
    cancel() {
      this.record = {};
      this.showImgeModal = false;
    },
    submitForm() {
      if (!this.AssignShop) {
          this.$message.error("请选择指派人员")
        return;
      }
      let data =[{
        CODE:this.AssignShop.value,
        NAME:this.AssignShop.text
      } ]
      let formdata = {
        CID: this.record.CID,
        CSTATUS: "EAM_REPAIR_STATUS_ASSIGNMENT",
        CASSIGNMENT_MAN:getLocalStorageStore('userInfo')?.CUSER_NAME,
        CREPAIR_TYPE: "",
        CREPAIR_MAN_PRE_LIST:data
      };
      UpdateAssignment(formdata).then(res => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success("指派成功")
          this.getList()
          this.showImgeModal = false;
        }
        else{
          this.$message.error(res.data.Content)
        }
      })
    },

    // 获取指派人
    getAssignList() {
      getAssignList().then(res => {
        if (res.code == 200 && res.data.Success) {
          let datas =res.data.Datas || [];
          this.AssignShops =datas.map(item => {
            return {
              text: item.CDISPLAY_NAME,
              value: item.CUSER_NAME
            }
          })
        }
      })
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
        repairType: this.repairType,
        assignStatus: this.assignStatus,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize,
        startTime: this.dataValue[0] || '',
        endTime: this.dataValue[1] || '',
        
      };
      GetNewRepairDatas(params).then((res) => {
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
<style lang="scss" scoped>
.MaintenanceAssign {
  margin-top: 10px;
  height: calc(100vh - 140px);
  padding: 5px 10px 10px 10px;
  background: #fff;

  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 320px);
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
