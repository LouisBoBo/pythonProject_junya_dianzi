<template>
  <div>
    <vxe-modal v-model="visible" width="950" title="校验记录" @close="close">
      <template #default>
        <div class="equipment-check-list">
          <div class="toolbar">
            <vxe-button status="primary" size="mini" icon="el-icon-refresh" @click="getList">刷新</vxe-button>
            <vxe-button status="primary" size="mini" icon="el-icon-plus" @click="add">新增</vxe-button>
          </div>
          <vxe-table
            border
            show-overflow
            :loading="loading"
            resizable
            :row-config="{ isHover: true }"
            :data="tableData"
            max-height="480"
          >
            <vxe-column type="seq" title="序号" width="50"></vxe-column>
            <vxe-column field="FileName" width="160" title="文件名"></vxe-column>
            <vxe-column field="FilePath" width="220" title="文件路径"></vxe-column>
            <vxe-column field="XYSJ" width="100" title="校验日期" :formatter="formatDate"></vxe-column>
            <vxe-column field="CNAME_MODIFIED" width="80" title="操作人"></vxe-column>
            <vxe-column field="CDATETIME_MODIFIED" width="150" title="操作时间"></vxe-column>
            <vxe-column width="120" title="操作">
              <template #default="{ row }">
                <vxe-button status="primary" type="text" size="mini" @click="DownloadFiles(row)">下载</vxe-button>
                <vxe-button status="danger" type="text" size="mini" @click="del(row)">删除</vxe-button>
              </template>
            </vxe-column>
          </vxe-table>
        </div>
      </template>
    </vxe-modal>
    <EquipmentCheck :visible.sync="showAdd" :pid="cid" @refresh="getList" />
  </div>
</template>

<script>
import { GetCheckList, DeleteCheck, DownloadFiles } from './Api'
import EquipmentCheck from './EquipmentCheck.vue'

export default {
  name: 'EquipmentCheckList',
  components: { EquipmentCheck },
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
      tableData: [],
      showAdd: false
    }
  },
  watch: {
    visible(val) {
      if (val) {
        this.getList()
      }
    }
  },
  methods: {
    formatDate({ cellValue }) {
      if (!cellValue) return ''
      const d = new Date(cellValue)
      if (isNaN(d.getTime())) return cellValue
      const yyyy = d.getFullYear()
      const MM = String(d.getMonth() + 1).padStart(2, '0')
      const dd = String(d.getDate()).padStart(2, '0')
      return `${yyyy}-${MM}-${dd}`
    },
    getList() {
      this.loading = true
      GetCheckList({ pid: this.cid })
        .then(res => {
          if (res.code === 200 && res.data.Success) {
            this.tableData = res.data.Datas || []
          } else {
            this.$message.error(res.data?.Content || '查询校验记录失败')
            this.tableData = []
          }
        })
        .finally(() => {
          this.loading = false
        })
    },
    // 下载文件
    DownloadFiles(row) {
      DownloadFiles({ id: row.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          const fileName = row.FileName;
          const sampleArr = this.base64ToArrayBuffer(res.data.Datas);
          this.saveByteArray(fileName, sampleArr);
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // base64 转 ArrayBuffer
    base64ToArrayBuffer(base64) {
      const binaryString = window.atob(base64)
      const len = binaryString.length
      const bytes = new Uint8Array(len)
      for (let i = 0; i < len; i++) {
        bytes[i] = binaryString.charCodeAt(i)
      }
      return bytes.buffer
    },
    // 触发文件下载
    saveByteArray(fileName, byteData) {
      const blob = new Blob([byteData])
      const link = document.createElement('a')
      const url = URL.createObjectURL(blob)
      link.href = url
      link.download = fileName || 'download'
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
      setTimeout(() => URL.revokeObjectURL(url), 0)
    },
    del(row) {
      this.$confirm('确定删除该条校验记录吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      })
        .then(() => {
          DeleteCheck({ pId: row.CID })
            .then(res => {
              if (res.code === 200 && res.data.Success) {
                this.$message.success('删除成功')
                this.getList()
              } else {
                this.$message.error(res.data?.Content || '删除失败')
              }
            })
        })
        .catch(() => {})
    },
    add() {
      this.showAdd = true
    },
    close() {
      this.$emit('update:visible', false)
    }
  }
}
</script>

<style lang="scss" scoped>
.equipment-check-list {
  padding: 5px 10px 10px 10px;

  .toolbar {
    margin-bottom: 8px;
  }
}
</style>
