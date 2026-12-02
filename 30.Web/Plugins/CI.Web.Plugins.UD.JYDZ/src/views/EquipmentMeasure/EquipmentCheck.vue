<template>
  <vxe-modal v-model="visible" width="500" title="校准记录新增" @close="close">
    <template #default>
      <div class="equipment-check">
        <el-form :model="form" label-width="100px" size="small" style="margin: 10px 20px">
          <el-form-item label="校准日期">
            <el-date-picker
              style="width: 100%"
              v-model="form.XYSJ"
              type="date"
              placeholder="请选择校准日期"
              value-format="yyyy-MM-dd"
            />
          </el-form-item>
          <el-form-item label="校准文件">
            <el-input
              style="width: 100%"
              v-model="form.FileName"
              placeholder="请选择文件"
              readonly
            >
              <el-button slot="append" icon="el-icon-folder" @click="pickFile">选择</el-button>
            </el-input>
            <input
              ref="fileInput"
              type="file"
              style="display: none"
              @change="onFileChange"
            />
          </el-form-item>
        </el-form>
        <div style="text-align: right; padding: 0 20px 10px 0;">
          <el-button size="small" @click="close">取消</el-button>
          <el-button size="small" type="primary" :loading="saving" @click="save">保存</el-button>
        </div>
      </div>
    </template>
  </vxe-modal>
</template>

<script>
import { SaveCheck, UploadFiles } from './Api'

export default {
  name: 'EquipmentCheck',
  props: {
    visible: {
      type: Boolean,
      default: false
    },
    pid: {
      type: [String, Number],
      default: null
    }
  },
  data() {
    return {
      form: {
        XYSJ: '',
        FileName: ''
      },
      file: null,
      saving: false
    }
  },
  methods: {
    pickFile() {
      this.$refs.fileInput.value = ''
      this.$refs.fileInput.click()
    },
    onFileChange(e) {
      const file = e.target.files && e.target.files[0]
      if (!file) return
      this.file = file
      this.form.FileName = file.name
    },
    async save() {
      if (!this.form.XYSJ) {
        this.$message.warning('请选择校准日期')
        return
      }
      if (!this.file) {
        this.$message.warning('请选择校准文件')
        return
      }

      this.saving = true
      try {
        // 1. 上传文件获取路径
        const uploadFormData = new FormData()
        uploadFormData.append('formFile', this.file)
        const uploadRes = await UploadFiles(uploadFormData)
        
        if (!(uploadRes.code === 200 && uploadRes.data.Success)) {
          this.$message.error(uploadRes.data?.Content || '文件上传失败')
          this.saving = false
          return
        }
        const fileId = uploadRes.data.Datas;

        // 2. 提交 JSON 数据
        const data = {
          CID:fileId,
          PID: this.pid,
          XYSJ: this.form.XYSJ,
          FileName: this.form.FileName,
          FilePath: uploadRes.data.Content
        }

        const res = await SaveCheck(data)
        if (res.code === 200 && res.data.Success) {
          this.$message.success('保存成功')
          this.$emit('refresh')
          this.close()
        } else {
          this.$message.error(res.data?.Content || '保存失败')
        }
      } catch (err) {
        console.error('SaveCheck error:', err)
        this.$message.error(err?.message || '保存失败')
      } finally {
        this.saving = false
      }
    },
    close() {
      this.form = { XYSJ: '', FileName: '' }
      this.file = null
      this.$emit('update:visible', false)
    }
  }
}
</script>

<style lang="scss" scoped>
.equipment-check {
  min-height: 120px;
}
</style>
