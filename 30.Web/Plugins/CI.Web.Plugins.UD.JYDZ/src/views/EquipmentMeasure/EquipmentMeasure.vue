<template>
  <vxe-modal v-model="visible" width="800" title="设备编辑" @close="close">
    <template #default>
      <div class="equipment-measure" v-loading="loading">
        <!-- 基本信息 -->
        <div class="section-title">基本信息</div>
        <el-form :model="Equipment" label-width="110px" size="small" style="margin: 10px 20px">
          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="设备编号">
                <el-input v-model="Equipment.ENo" placeholder="请输入设备编号" :disabled="cid > 0" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="设备名称">
                <el-input v-model="Equipment.EName" placeholder="请输入设备名称" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="规格">
                <el-input v-model="Equipment.Standards" placeholder="请输入规格" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="部门">
                <el-select
                  style="width: 100%"
                  v-model="Equipment.DeptNo"
                  placeholder="请选择部门"
                  clearable
                  filterable
                  @change="handleDeptChange"
                >
                  <el-option
                    v-for="item in deptList"
                    :key="item.DeptNo"
                    :label="item.DeptName"
                    :value="item.DeptNo"
                  />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="购买日期">
                <el-date-picker
                  style="width: 100%"
                  v-model="Equipment.PurchaseDate"
                  type="date"
                  placeholder="请选择购买日期"
                  value-format="yyyy/MM/dd HH:mm:ss"
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="大类">
                <el-select
                  style="width: 100%"
                  v-model="Equipment.D001"
                  placeholder="请选择大类"
                  clearable
                  :disabled="cid > 0"
                  @change="handleD001Change"
                >
                  <el-option
                    v-for="item in d001List"
                    :key="item.CDIC_CODE"
                    :label="item.CDIC_NAME"
                    :value="item.CDIC_CODE"
                  />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="小类">
                <el-select
                  style="width: 100%"
                  v-model="Equipment.D002"
                  placeholder="请选择小类"
                  clearable
                  @change="handleD002Change"
                >
                  <el-option
                    v-for="item in d002Options"
                    :key="item.CDIC_CODE"
                    :label="item.CDIC_NAME"
                    :value="item.CDIC_CODE"
                  />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>

        <!-- 其它信息 -->
        <div class="section-title">其它信息</div>
        <el-form :model="EquipmentMeasure" label-width="110px" size="small" style="margin: 10px 20px">
          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="仪器里程">
                <el-input v-model="EquipmentMeasure.YQLC" placeholder="请输入仪器里程" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="被测物体">
                <el-input v-model="EquipmentMeasure.BCWT" placeholder="请输入被测物体" />
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="被测物体里程">
                <el-input v-model="EquipmentMeasure.BCWTLC" placeholder="请输入被测物体里程" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="分度值">
                <el-input v-model="EquipmentMeasure.FDZ" placeholder="请输入分度值" />
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="允差">
                <el-input v-model="EquipmentMeasure.YC" placeholder="请输入允差" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="校准类型">
                <el-input v-model="EquipmentMeasure.XZLX" placeholder="请输入校准类型" />
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="校准日期">
                <el-date-picker
                  style="width: 100%"
                  v-model="EquipmentMeasure.XZRQ"
                  type="date"
                  placeholder="请选择校准日期"
                  value-format="yyyy/MM/dd HH:mm:ss"
                  :disabled="true"
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="下次校准日期">
                <el-date-picker
                  style="width: 100%"
                  v-model="EquipmentMeasure.XCXZRQ"
                  type="date"
                  placeholder="请选择下次校准日期"
                  value-format="yyyy/MM/dd HH:mm:ss"
                />
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="校准频率(天)">
                <el-input v-model="EquipmentMeasure.XZPL" placeholder="请输入校准频率" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="提前预警天数">
                <el-input v-model="EquipmentMeasure.AlarmDays" placeholder="请输入提前预警天数" />
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="使用状态">
                <el-input v-model="EquipmentMeasure.Status" placeholder="请输入使用状态" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="校正参考规范">
                <el-input v-model="EquipmentMeasure.XZCKGF" placeholder="请输入校正参考规范" />
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="接受准则">
                <el-input v-model="EquipmentMeasure.JSZZ" placeholder="请输入接受准则" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="被测物体规范">
                <el-input v-model="EquipmentMeasure.BCWTGF" placeholder="请输入被测物体规范" />
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="符合规范声明">
                <el-input v-model="EquipmentMeasure.FHGFSM" placeholder="请输入符合规范声明" />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="报告编号">
                <el-input v-model="EquipmentMeasure.BGBH" placeholder="请输入报告编号" />
              </el-form-item>
            </el-col>
          </el-row>
          

          <el-row :gutter="20">
            <el-col :span="12">
              <el-form-item label="校准结果">
                <el-input v-model="EquipmentMeasure.Result" placeholder="请输入校准结果" />
              </el-form-item>
            </el-col>
          </el-row>

        </el-form>
        <div style="text-align: right; margin: 10px 20px">
          <el-button size="small" @click="close">取消</el-button>
          <el-button size="small" type="primary" :loading="saving" @click="save">保存</el-button>
        </div>
      </div>
    </template>
  </vxe-modal>
</template>

<script>
import {
  GetEquipmentMeasure,
  SaveEquipmentMeasure,
  GetDeptList,
  GetDictionaryList
} from './Api'

export default {
  name: 'EquipmentMeasure',
  props: {
    visible: {
      type: Boolean,
      default: false
    },
    cid: {
      type: [String, Number],
      default: null
    }
  },
  data() {
    return {
      loading: false,
      saving: false,
      deptList: [],
      d001List: [],
      d002List: [],
      Equipment: {
        ENo: '',
        EName: '',
        Standards: '',
        DeptNo: '',
        DeptName: '',
        PurchaseDate: null,
        D001: '',
        D001Name: '',
        D002: '',
        D002Name: '',
        CID: 0
      },
      EquipmentMeasure: {
        YQLC: '',
        BCWT: '',
        BCWTLC: '',
        FDZ: '',
        YC: '',
        XZLX: '',
        XZRQ: null,
        XCXZRQ: null,
        Result: '',
        Status: '',
        XZCKGF: '',
        JSZZ: '',
        BCWTGF: '',
        FHGFSM: '',
        BGBH: '',
        CID: 0
      }
    }
  },
  watch: {
    visible(val) {
      if (!val) return
      if (this.cid > 0) {
        this.loadDetail()
      } else {
        this.resetForm()
      }
    }
  },
  computed: {
    // 小类选项：CDIC_CODE 以所选大类 CDIC_CODE 为前缀；大类未选时为空
    d002Options() {
      const prefix = this.Equipment.D001
      if (!prefix) return []
      return this.d002List.filter(item => item.CDIC_CODE && item.CDIC_CODE.indexOf(prefix) === 0)
    }
  },
  created() {
    this.loadOptions()
  },
  methods: {
    loadOptions() {
      GetDeptList().then(res => {
        if (res.code === 200 && res.data.Success) {
          this.deptList = res.data.Datas || []
        }
      })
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
    handleDeptChange(code) {
      const item = this.deptList.find(d => d.DeptNo === code)
      this.Equipment.DeptName = item ? item.DeptName : ''
    },
    handleD001Change(code) {
      const item = this.d001List.find(d => d.CDIC_CODE === code)
      this.Equipment.D001Name = item ? item.CDIC_NAME : ''
      // 大类切换后，若已选小类不属于新大类前缀则清空小类
      if (this.Equipment.D002 && this.d002Options.every(d => d.CDIC_CODE !== this.Equipment.D002)) {
        this.Equipment.D002 = ''
        this.Equipment.D002Name = ''
      }
    },
    handleD002Change(code) {
      const item = this.d002Options.find(d => d.CDIC_CODE === code)
      this.Equipment.D002Name = item ? item.CDIC_NAME : ''
    },
    resetForm() {
      this.Equipment = {
        ENo: '',
        EName: '',
        Standards: '',
        DeptNo: '',
        DeptName: '',
        PurchaseDate: null,
        D001: '',
        D001Name: '',
        D002: '',
        D002Name: '',
        CID: 0
      }
      this.EquipmentMeasure = {
        YQLC: '',
        BCWT: '',
        BCWTLC: '',
        FDZ: '',
        YC: '',
        XZLX: '',
        XZRQ: null,
        XCXZRQ: null,
        Result: '',
        Status: '',
        XZCKGF: '',
        JSZZ: '',
        BCWTGF: '',
        FHGFSM: '',
        BGBH: '',
        CID: 0
      }
    },
    loadDetail() {
      this.loading = true
      GetEquipmentMeasure({ Id: this.cid })
        .then(res => {
          if (res.code === 200 && res.data.Success) {
            const data = res.data.Datas || {}
            if (data.Equipment) {
              this.Equipment = { ...this.Equipment, ...data.Equipment }
            }
            if (data.EquipmentMeasure) {
              this.EquipmentMeasure = { ...this.EquipmentMeasure, ...data.EquipmentMeasure }
            }
          } else {
            this.$message.error(res.msg || res.data?.Content || '获取设备数据失败')
          }
        })
        .finally(() => {
          this.loading = false
        })
    },
    save() {
      this.saving = true
      const data = {
        Equipment: this.Equipment,
        EquipmentMeasure: this.EquipmentMeasure
      }
      SaveEquipmentMeasure(data)
        .then(res => {
          if (res.code === 200 && res.data.Success) {
            this.$message.success('保存成功')
            this.$emit('refresh')
            this.close()
          } else {
            this.$message.error(res.msg || res.data?.Content || '保存失败')
          }
        })
        .catch(err => {
          console.error('SaveEquipmentMeasure error:', err)
          this.$message.error(err?.message || '保存失败')
        })
        .finally(() => {
          this.saving = false
        })
    },
    close() {
      this.$emit('update:visible', false)
    }
  }
}
</script>

<style lang="scss" scoped>
.equipment-measure {
  min-height: 200px;

  .section-title {
    font-size: 14px;
    font-weight: bold;
    color: #000;
    padding: 5px 20px;
    border-bottom: 1px solid #eee;
  }
}
</style>
