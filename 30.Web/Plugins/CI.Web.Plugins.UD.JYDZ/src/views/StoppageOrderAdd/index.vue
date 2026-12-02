<template>
  <!-- 不合格品申请 -->
  <div class="StoppageOrderAdd">
    <div class="toolbarCla">
        <vxe-form :data="formData" title-align="right" title-colon>
        <vxe-form-item title="日期" field="date">
          <template #default>
            <el-date-picker style="width:240px" size="mini" v-model="dataValue" :clearable="false" type="daterange"
                start-placeholder="开始日期" range-separator="至" end-placeholder="结束日期" value-format="yyyy-MM-dd">
              </el-date-picker>
            </template>
          </vxe-form-item>
        <vxe-form-item title="发生部门" field="occurProcessName">
          <template #default>
            <el-select 
              style="width:120px" 
              size="mini" 
              v-model="formData.occurProcessName" 
              placeholder="全部" 
              clearable
              filterable
              :filter-method="filterDept">
              <el-option label="全部" value=""></el-option>
              <el-option 
                v-for="item in filteredDeptList" 
                :key="item.CID" 
                :label="item.CDEPT_NAME" 
                :value="item.CDEPT_NO">
              </el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="生产料号" field="itemNo">
          <template #default>
            <el-input style="width:120px" size="mini" v-model="formData.itemNo" placeholder="请输入料号" clearable>
            </el-input>
          </template>
        </vxe-form-item>
        <vxe-form-item title="暂停种类" field="category">
          <template #default>
            <el-select 
              style="width:120px" 
              size="mini" 
              v-model="formData.category" 
              placeholder="全部" 
              clearable
              filterable
              :filter-method="filterCategory">
              <el-option label="全部" value=""></el-option>
              <el-option 
                v-for="item in filteredCategoryList" 
                :key="item.value" 
                :label="item.label" 
                :value="item.value">
              </el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="完成情况" field="finishStatus">
          <template #default>
            <el-select 
              style="width:120px" 
              size="mini" 
              v-model="formData.finishStatus" 
              placeholder="全部" 
              clearable
              filterable
              :filter-method="filterFinishStatus">
              <el-option 
                v-for="item in filteredFinishStatusList" 
                :key="item.value" 
                :label="item.label" 
                :value="item.value">
              </el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <vxe-form-item title="发出原因" field="billNo">
          <template #default>
            <el-input style="width:120px" size="mini" v-model="formData.billNo" placeholder="请输入发出原因" clearable>
            </el-input>
          </template>
        </vxe-form-item>
        <vxe-form-item>
          <template #default>
            <div class="btn-group">
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
              <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="Add">新增</vxe-button>
            </div>
          </template>
        </vxe-form-item>
        </vxe-form>
    </div>
    <vxe-table
      border
      show-overflow
      highlight-hover-row
      :loading="loading"
      :data="tableData"
      :sort-config="{ trigger: 'cell' }"
      @cell-click="cellClickEvent">
      <vxe-column type="seq" width="60" title="序号" align="center"></vxe-column>
      <vxe-column field="CNO" width="160" title="表单编号" align="center" sortable></vxe-column>
      <vxe-column field="CAPPLY_NAME" title="申请人" align="center" sortable></vxe-column>
      <vxe-column field="CAPPLY_DATE" title="日期" align="center" sortable></vxe-column>
      <vxe-column field="CCURR_NODE" title="当前环节" align="center" sortable></vxe-column>
      <vxe-column field="CCATEGORY_NAME" title="暂停种类" align="center" sortable></vxe-column>
      <vxe-column field="COCCUR_PROCESS_NAME" title="发生部门" align="center" sortable></vxe-column>
      <vxe-column field="CITEM_NOS" title="受影响生产料号" align="center" sortable></vxe-column>
      <vxe-column field="CQTY" title="批量数" align="center" sortable></vxe-column>
      <vxe-column field="CNG_QTY" title="不良数" align="center" sortable></vxe-column>
      <vxe-column field="CNG_RATE" title="不良率" align="center" sortable>
        <template #default="{ row }">
          {{ row.CNG_RATE }}%
        </template>
      </vxe-column>
      <vxe-column title="详情" width="60" align="center">
        <template #default="{ row }">
          <el-button type="text" @click="handleDetail(row)">详情</el-button>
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

    <vxe-modal v-model="showEdit" v-if="showEdit" width="90%" height="90%" @close="cancel('form')" showFooter show-zoom>
      <template #title>
        <span>{{ title }}</span>
      </template>
      <template #default>
        <div style="padding: 20px 0;" class="boxCard" v-if="show=='2'">
          <el-tabs type="border-card" v-model="activeName">
            <el-tab-pane label="基本信息" name="基本信息">
              <detailPage 
                :formData="{
                  basicInfo: data,
                  detailInfo: data1,
                  attachments: data1?.AttachList || [],
                  flowInfo: {
                    NodeList: data1?.NodeList || []
                  }
                }" 
                :permissionsList="permissionsList"
                @cancel="cancel">
              </detailPage>
            </el-tab-pane>
            <el-tab-pane label="流转信息" name="流转信息">
              <flow-info :bill-id="data.CID"></flow-info>
            </el-tab-pane>
          </el-tabs>
        </div>
        <StoppageOrderAdd1 v-if="show=='1'" :data="data" :data1="data1" ref="StoppageOrderAdd1" :permissionsList="permissionsList"
          @cancel="cancel">
        </StoppageOrderAdd1>
      </template>
      <template #footer>
        <div style="text-align: right">
          <vxe-button type="primary" @click="cancel('form')">关闭</vxe-button>
          <vxe-button v-if="show=='1'" status="primary" @click="onSubmit1('1')">保存</vxe-button>
          <vxe-button v-if="show=='1'" status="primary" @click="onSubmit1('2')">提交</vxe-button>
        </div>
        </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  GetAllDefectiveData,
  GetBillDetail,
  GetHasFinishedNodeList,
  GetDeptList,
} from "./Api";
import FlowInfo from "../components/flowInfo.vue";
import moment from 'moment'
import detailPage from "./detailPage.vue";
import StoppageOrderAdd1 from "./StoppageOrderAdd1.vue";

export default {
  name: "StoppageOrderAdd",
  components: {
    detailPage,
    StoppageOrderAdd1,
    FlowInfo
  },
  data() {
    return {
      loading: false,
      tableData: [],
      activeName: "基本信息",
      dataValue: [moment().subtract(1, 'months').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
      data: {},
      data1: {},
      show: "",
      title: "",
      showEdit: false,
      deptList: [],
      defectiveClassList: [
        { value: '01', label: '参数异常' },
        { value: '02', label: '品质异常' },
        { value: '03', label: '设备异常' },
        { value: '04', label: '客户原因' }
      ],
      formData: {
        occurProcessName: "",
        itemNo: "",
        category: "",
        finishStatus: "2",
        billNo: ""
      },
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0
      },
      permissionsList: [],
      filteredDeptList: [],
      filteredDefectiveClassList: [],
      finishStatusList: [
        { value: '2', label: '全部' },
        { value: '0', label: '未完成' },
        { value: '1', label: '已完成' }
      ],
      filteredFinishStatusList: [],
      searchDeptQuery: '',
      searchDefectiveClassQuery: '',
      searchFinishStatusQuery: '',
      filteredCategoryList: [],
      detailData: {},
      detailVisible: false
    };
  },
  created() {
    this.getDeptList();
    this.initFilteredLists();
  },
  mounted() {
    this.onSubmit();
  },
  methods: {
    initFilteredLists() {
      this.filteredDeptList = this.deptList;
      this.filteredDefectiveClassList = this.defectiveClassList;
      this.filteredFinishStatusList = this.finishStatusList;
      this.filteredCategoryList = this.defectiveClassList;
    },

    filterDept(query) {
      if (query !== '') {
        this.filteredDeptList = this.deptList.filter(item => {
          return item.CDEPT_NAME.toLowerCase().includes(query.toLowerCase());
        });
      } else {
        this.filteredDeptList = this.deptList;
      }
    },

    filterCategory(query) {
      if (query !== '') {
        this.filteredCategoryList = this.defectiveClassList.filter(item => {
          return item.label.toLowerCase().includes(query.toLowerCase());
        });
      } else {
        this.filteredCategoryList = this.defectiveClassList;
      }
    },

    filterFinishStatus(query) {
      if (query !== '') {
        this.filteredFinishStatusList = this.finishStatusList.filter(item => {
          return item.label.toLowerCase().includes(query.toLowerCase());
        });
      } else {
        this.filteredFinishStatusList = this.finishStatusList;
      }
    },

    getDeptList() {
      GetDeptList().then(res => {
        if (res.code == 200 && res.data.Success) {
          this.deptList = res.data.Datas;
          this.filteredDeptList = this.deptList;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
    async handleDetail(row) {
      try {
        const res = await GetBillDetail(row.CID);
        if (res.code === 200 && res.data.Success) {
          this.detailData = res.data.Datas;
          this.data = row;
          this.data1 = res.data.Datas;
          this.title = '停产通知单';
          this.show = '2';
          this.showEdit = true;
        } else {
          this.$message.error(res.data.Content || '获取详情失败');
        }
      } catch (error) {
        console.error('获取详情失败:', error);
        this.$message.error('获取详情失败');
      }
    },
    edit(row) {
      this.resetFormData();
      this.handleDetail(row, false);
    },
    edit1(row) {
      this.resetFormData();
      this.data = row;
      this.activeName = "基本信息";
      this.handleDetail(row, true);
    },
    Add() {
      this.resetFormData();
      this.title = '停产通知单';
      this.show = '1';
      this.showEdit = true;
    },
    resetFormData() {
      this.formData = {
        occurProcessName: "",
        itemNo: "",
        category: "",
        finishStatus: "2",
        billNo: ""
      };
      this.data = {};
      this.data1 = {};
      this.activeName = "基本信息";
    },
    cancel() {
      this.resetFormData();
      this.onSubmit();
      this.showEdit = false;
    },
    pageChange() {
      this.GetAllDefectiveData();
    },
    GetAllDefectiveData() {
      const params = {
        SDate: this.dataValue[0],
        EDate: this.dataValue[1],
        PageSize: this.pageParams.pageSize,
        PageIndex: this.pageParams.currentPage,
        FinishStatus: this.formData.finishStatus,
        LoginUserName: localStorage.getItem('userInfo') ? JSON.parse(localStorage.getItem('userInfo')).CUSER_NAME : '',
        ReceDeptNo: this.formData.occurProcessName,
        OccurredPlace: this.formData.itemNo,
        DefectiveClass: this.formData.category,
        BillNo: this.formData.billNo
      };
      
      GetAllDefectiveData(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
        this.loading = false;
      });
    },
    onSubmit() {
      this.loading = true;
      this.GetAllDefectiveData();
    },
    onSubmit1(Mode) {
      this.$refs.StoppageOrderAdd1.onSubmit(Mode);
    },
    cellClickEvent(event) {
      // Implement the logic for cell click event
    }
  }
};
</script>
<style lang="scss" scoped>
.StoppageOrderAdd {
  padding: 5px 10px 10px 10px;
  background: #fff;
  .toolbarCla {
    padding: 4px;
    background: #fff;
    margin-bottom: 8px;

    :deep(.vxe-form) {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 4px;

      .vxe-form--item {
        margin: 0;
        padding: 0 4px;
        
        .vxe-form--item-title {
          padding-right: 4px;
          color: #606266;
        }
      }

      .btn-group {
        display: flex;
        gap: 8px;
        margin-left: 8px;
      }
    }

    :deep(.el-input__inner) {
      height: 28px;
      line-height: 28px;
    }

    :deep(.el-range-editor--mini) {
      .el-range-input {
        height: 26px;
        line-height: 26px;
      }
    }
  }

  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 350px);
  }

  .boxCard {
    :deep(.vxe-table--body-wrapper) {
      height: calc(100vh - 325px);
    }
  }

  :deep(.vxe-modal--wrapper .vxe-modal--content) {
    padding: 0 1em;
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

  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }

  :deep(.el-calendar) {
    background-color: #fff;
    
    .el-calendar__header {
      padding: 12px 20px;
    }
    
    .el-calendar__body {
      padding: 12px 20px;
    }

    .el-calendar-table {
      table-layout: fixed;
      width: 100%;
      
      th {
        padding: 12px 0;
        text-align: center;
        border: 1px solid #EBEEF5;
      }
      
      td {
        border: 1px solid #EBEEF5;
        vertical-align: top;
        position: relative;
        
        &.is-selected {
          background-color: #F2F8FE;
        }
      }

      .el-calendar-day {
        min-height: 120px;
        padding: 8px;
        box-sizing: border-box;
        height: 100%;
      }
    }
  }

  :deep(.el-calendar-table) {
    display: table;
    border-collapse: collapse;
    width: 100%;
  }
}
</style>
