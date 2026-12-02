<template>
  <div class="EquipmentMeasure">
    <vxe-toolbar class="toolbarCla" ref="xToolbar">
      <template #tools>
        <vxe-form :data="formData" title-align="right" title-colon>
          <vxe-form-item title="部门" field="deptNo">
            <template #default>
              <el-select
                style="width: 120px"
                size="mini"
                v-model="formData.deptNo"
                placeholder="全部"
                clearable
                filterable
              >
                <el-option label="全部" value=""></el-option>
                <el-option
                  v-for="item in deptList"
                  :key="item.DeptNo"
                  :label="item.DeptName"
                  :value="item.DeptNo"
                />
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="大类" field="d001">
            <template #default>
              <el-select
                style="width: 120px"
                size="mini"
                v-model="formData.d001"
                placeholder="全部"
                clearable
                @change="handleD001Change"
              >
                <el-option label="全部" value=""></el-option>
                <el-option
                  v-for="item in d001List"
                  :key="item.CDIC_CODE"
                  :label="item.CDIC_NAME"
                  :value="item.CDIC_CODE"
                />
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="小类" field="d002">
            <template #default>
              <el-select
                style="width: 120px"
                size="mini"
                v-model="formData.d002"
                placeholder="全部"
                clearable
              >
                <el-option label="全部" value=""></el-option>
                <el-option
                  v-for="item in d002Options"
                  :key="item.CDIC_CODE"
                  :label="item.CDIC_NAME"
                  :value="item.CDIC_CODE"
                />
              </el-select>
            </template>
          </vxe-form-item>
          <vxe-form-item title="设备名称" field="eName">
            <template #default>
              <el-input
                style="width: 120px"
                size="mini"
                v-model="formData.eName"
                placeholder="输入设备名称"
                clearable
              />
            </template>
          </vxe-form-item>
          <vxe-form-item>
            <template #default>
              <vxe-button status="primary" size="mini" icon="el-icon-search" @click="onSubmit">查询</vxe-button>
              <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="add">新增</vxe-button>
            </template>
          </vxe-form-item>
        </vxe-form>
      </template>
    </vxe-toolbar>

    <vxe-table
      ref="xTable"
      border
      show-overflow
      keep-source
      :loading="loading"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
    >
      <vxe-column type="seq" title="序号" width="50" align="center"></vxe-column>
      <vxe-column field="ENo" width="150" title="设备编号"></vxe-column>
      <vxe-column field="EName" width="120" title="设备名称"></vxe-column>
      <vxe-column field="Standards" min-width="120" title="规格"></vxe-column>
      <vxe-column field="DeptName" width="120" title="部门"></vxe-column>
      <vxe-column field="D001Name" width="100" title="设备大类"></vxe-column>
      <vxe-column field="D002Name" width="100" title="设备小类"></vxe-column>
      <vxe-column field="XZRQ" width="100" title="校准日期" align="center" :formatter="formatDate"></vxe-column>
      <vxe-column field="XZPL" width="80" title="校准频率" align="center"></vxe-column>
      <vxe-column field="XCXZRQ" width="110" title="下次校准日期" align="center">
        <template #default="{ row }">
          <span :style="{ color: String(row.AlarmFlag) === '1' ? '#f56c6c' : '' }">{{ formatDate({ cellValue: row.XCXZRQ }) }}</span>
        </template>
      </vxe-column>
      <vxe-column field="CNAME_MODIFIED" width="80" title="修改人"></vxe-column>
      <vxe-column field="CDATETIME_MODIFIED" width="150" title="修改时间"></vxe-column>
      <vxe-column width="160" title="操作">
        <template #default="{ row }">
          <vxe-button status="primary" type="text" size="mini" @click="edit(row)">编辑</vxe-button>
          <vxe-button status="primary" type="text" size="mini" @click="check(row)">校验记录</vxe-button>
        </template>
      </vxe-column>
    </vxe-table>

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
        'Total'
      ]"
    ></vxe-pager>

   <EquipmentMeasureEdit :visible.sync="showEdit" :cid="currentCid" @refresh="onSubmit" />
   <EquipmentCheckList :visible.sync="showCheck" :cid="currentCheckCid" />
  </div>
</template>

<script>
import { GetList, GetDeptList, GetDictionaryList } from './Api'
import EquipmentMeasureEdit from './EquipmentMeasure.vue'
import EquipmentCheckList from './EquipmentCheckList.vue'

export default {
  name: 'EquipmentMeasure',
  components: { EquipmentMeasureEdit, EquipmentCheckList },
  data() {
    return {
      loading: false,
      tableData: [],
      formData: {
        eName: '',
        deptNo: '',
        d001: '',
        d002: ''
      },
      deptList: [],
      d001List: [],
      d002List: [],
      pageParams: {
        currentPage: 1,
        pageSize: 100,
        totalResult: 0
      },
      showEdit: false,
      currentCid: null,
      showCheck: false,
      currentCheckCid: null
    }
  },
  computed: {
    // 小类选项：CDIC_CODE 以所选大类 CDIC_CODE 为前缀；大类未选时为空
    d002Options() {
      const prefix = this.formData.d001
      if (!prefix) return []
      return this.d002List.filter(item => item.CDIC_CODE && item.CDIC_CODE.indexOf(prefix) === 0)
    }
  },
  created() {
    this.$nextTick(() => {
      this.$refs.xTable.connect(this.$refs.xToolbar)
    })
    this.getDeptList()
    this.getDictionary()
  },
  mounted() {
    this.onSubmit()
  },
  methods: {
    getDeptList() {
      GetDeptList().then(res => {
        if (res.code === 200 && res.data.Success) {
          this.deptList = res.data.Datas || []
        } else {
          this.$message.error(res.msg || res.data?.Content || '获取部门数据失败')
        }
      })
    },
    getDictionary() {
      GetDictionaryList({ parent: 'D001' }).then(res => {
        if (res.code === 200 && res.data.Success) {
          this.d001List = res.data.Datas || []
        }
      })
      GetDictionaryList({ parent: 'D002' }).then(res => {
        if (res.code === 200 && res.data.Success) {
          this.d002List = res.data.Datas || []
        }
      })
    },
    handleD001Change() {
      // 大类切换后清空小类
      this.formData.d002 = ''
    },
    pageChange() {
      this.getList()
    },
    getList() {
      this.loading = true
      const params = {
        eName: this.formData.eName,
        deptNo: this.formData.deptNo,
        d001: this.formData.d001,
        d002: this.formData.d002,
        pageIndex: this.pageParams.currentPage,
        pageSize: this.pageParams.pageSize
      }
      GetList(params)
        .then(res => {
          if (res.code === 200 && res.data.Success) {
            this.tableData = res.data.Datas || []
            this.pageParams.totalResult = res.data.TotalRows || 0
          } else {
            this.$message.error(res.data?.Content || '查询失败')
            this.tableData = []
            this.pageParams.totalResult = 0
          }
        })
        .finally(() => {
          this.loading = false
        })
    },
    onSubmit() {
      this.pageParams.currentPage = 1
      this.getList()
    },
    add() {
      this.currentCid = 0
      this.showEdit = true
    },
    edit(row) {
      this.currentCid = row.CID
      this.showEdit = true
    },
    check(row) {
      this.currentCheckCid = row.CID
      this.showCheck = true
    },
    formatDate({ cellValue }) {
      if (!cellValue) return ''
      const d = new Date(cellValue)
      if (isNaN(d.getTime())) return cellValue
      const yyyy = d.getFullYear()
      const MM = String(d.getMonth() + 1).padStart(2, '0')
      const dd = String(d.getDate()).padStart(2, '0')
      return `${yyyy}-${MM}-${dd}`
    }
  }
}
</script>

<style lang="scss" scoped>
.EquipmentMeasure {
  padding: 5px 10px 10px 10px;
  background: #fff;

  :deep(.vxe-table--body-wrapper) {
    height: calc(100vh - 350px);
  }
}
</style>
