<template>
  <div class="backflowCardAdd1">
    <div
      style="
        text-align: center;
        font-size: 18px;
        font-weight: bold;
        color: #000;
      "
    >
      返工流程卡申请单
    </div>
    <div>
      <el-row style="margin-bottom: 10px">
        <!-- <el-col :span="8">
          <div>编号：{{ formData.CFORM_NO || 'FG-20250101-0002' }}</div>
        </el-col> -->
        <el-col :span="8">
          <div>日期：{{ formData.CAPPLICANT_TIME }}</div>
        </el-col>
      </el-row>
    </div>
    <el-row style="width: 100%; height: calc(100% - 60px); overflow: hidden">
      <div style="display: flex; height: 100%; overflow-y: auto">
        <el-col :span="24" style="height: 100%">
          <el-descriptions title="" direction="vertical" :column="6" border>
            <el-descriptions-item label="客户名称">
              <el-input
                v-model="formData.CCUSTOMER_NAME"
                size="mini"
                placeholder="请输入客户名称"
              ></el-input>
            </el-descriptions-item>

            <el-descriptions-item label="生产型号">
              <el-select
                v-model="formData.CPRODUCT_MODEL"
                :filter-method="getModelList"
                filterable
                placeholder="请选择生产型号"
                size="mini"
                style="width: 100%"
                @change="onChange2"
              >
                <el-option
                  v-for="item in options.models"
                  :key="item.CITEM_ID + '_' + item.CITEM_NO"
                  :label="item.CITEM_NO"
                  :value="item.CITEM_NO"
                >
                </el-option>
              </el-select>
            </el-descriptions-item>

            <el-descriptions-item label="Lot卡号">
              <el-select
                v-model="formData.CLOT_NO"
                filterable
                placeholder="请选择Lot卡号"
                size="mini"
                style="width: 100%"
              >
                <el-option
                  v-for="item in options.workOrders"
                  :key="item.CORDER_NO + '_' + item.CID"
                  :label="item.CORDER_NO"
                  :value="item.CORDER_NO"
                >
                </el-option>
              </el-select>
            </el-descriptions-item>

            <el-descriptions-item label="责任工序">
              <el-select
                v-model="formData.CPROCESS_NAME"
                filterable
                placeholder="请选择责任工序"
                size="mini"
                style="width: 100%"
                @change="onChange2"
              >
                <el-option
                  v-for="item in options.processes"
                  :key="item.CID"
                  :label="item.CPROCESS_NAME"
                  :value="item.CPROCESS_NAME"
                >
                </el-option>
              </el-select>
            </el-descriptions-item>

            <el-descriptions-item label="数量">
              <el-input
                v-model="formData.NQTY"
                type="number"
                min="0"
                size="mini"
                placeholder="请输入数量"
              >
                <template #append>
                  <el-select
                    v-model="formData.CUNIT"
                    size="mini"
                    style="width: 80px"
                  >
                    <el-option label="PNL" value="PNL"></el-option>
                    <el-option label="PCS" value="PCS"></el-option>
                    <el-option label="SET" value="SET"></el-option>
                  </el-select>
                </template>
              </el-input>
            </el-descriptions-item>

            <el-descriptions-item label="面积">
              <el-input
                v-model="formData.NAREA"
                type="number"
                min="0"
                size="mini"
                placeholder="请输入面积"
              >
                <template #append>FT²</template>
              </el-input>
            </el-descriptions-item>
          </el-descriptions>

          <div class="content-row">
            <div class="content-col">
              <el-descriptions title="" direction="vertical" :column="1" border>
                <el-descriptions-item label="返工原因">
                  <el-input
                    type="textarea"
                    v-model="formData.CRETURN_REASON"
                    :rows="4"
                    size="mini"
                    placeholder="请输入返工原因"
                  ></el-input>
                </el-descriptions-item>

                <el-descriptions-item label="图片上传">
                  <div style="margin-top: 10px; margin-bottom: 10px">
                    附件：
                    <el-tag
                      v-for="item in AttachList"
                      @close="close1(item)"
                      :hit="false"
                      closable
                      :key="item.name"
                      effect="plain"
                      style="cursor: pointer; color: #409eff"
                    >
                      <span @click="edit(item)">
                        {{ item.name }}&nbsp;&nbsp;
                      </span>
                    </el-tag>
                  </div>
                  <el-upload
                    action="#"
                    list-type="picture-card"
                    :auto-upload="false"
                    :file-list="fileList"
                    :on-change="handleFileChange"
                    :before-remove="handleFileRemove"
                  >
                    <i class="el-icon-plus"></i>
                  </el-upload>
                </el-descriptions-item>

                <el-descriptions-item>
                  <div style="line-height: 30px">
                    <span
                      >申请人：{{ formData.CAPPLICANT_MAN_NAME }}
                      {{ formData.CAPPLICANT_TIME }}</span
                    >
                  </div>
                </el-descriptions-item>
              </el-descriptions>
            </div>

            <div class="content-col">
              <el-descriptions title="" direction="vertical" :column="1" border>
                <el-descriptions-item
                  label="备注"
                  :contentStyle="{ padding: '1em' }"
                  :labelStyle="{ fontWeight: 'bold', color: '#000' }"
                >
                  <div class="remarks-box">
                    <p>
                      1.返工由工艺部确认后返工流程，生产按工艺部返工流程执行，品质部确认返工品质状况。
                    </p>
                    <p>2.返工板与正常生产按不同工序走板。</p>
                    <p>
                      3.生产完成OK后需经过QA签全确认后可转移，否则按报废处理。
                    </p>
                    <p>4.返工数量≥70FT时，需要生产总监、技术总监核准。</p>
                  </div>
                </el-descriptions-item>
              </el-descriptions>
            </div>
          </div>
        </el-col>
      </div>
    </el-row>
  </div>
</template>

<script>
import {
  AddDefectiveData,
  UpdateDefectiveData,
  UploadAttaches,
  GetCitemIdItems,
  GetWorkOrderList,
  GetProcessList,
} from "./Api";
import moment from "moment";

export default {
  name: "backflowCardAdd1",
  props: {
    data: {
      type: Object,
      default: () => ({}),
    },
    data1: {
      type: Object,
      default: () => ({}),
    },
    show: {
      type: String,
      default: "",
    },
    permissionsList: {
      type: Array,
      default: () => [],
    },
  },
  data() {
    return {
      loading: false,
      fileList: [],
      AttachList: [],
      options: {
        workOrders: [],
        processes: [],
        models: [],
      },
      formData: {
        CFORM_NO: "",
        CCUSTOMER_NAME: "",
        CLOT_NO: "",
        CPRODUCT_MODEL: "",
        CPROCESS_NAME: "",
        CRESP_PROCESS_ID: "",
        NQTY: "",
        CUNIT: "PNL",
        NAREA: "",
        CRETURN_REASON: "",
        CAPPLICANT_MAN_NAME: "",
        CAPPLICANT_TIME: moment().format("YYYY-MM-DD HH:mm:ss"),
      },
    };
  },
  created() {
    this.init();
  },
  mounted() {},
  methods: {
    // 组件初始化数据
    init() {
      // 获取工序列表
      this.getProcessList();
      //获取产品列表
      this.getModelList();
      // 初始化申请人信息
      this.formData.CAPPLICANT_MAN_NAME = localStorage.getItem("userInfo")
        ? JSON.parse(localStorage.getItem("userInfo")).CDISPLAY_NAME
        : "";
      this.formData.CAPPLICANT_TIME = moment().format("YYYY-MM-DD HH:mm:ss");

      // 如果有传入的数据，则合并数据
      if (this.data) {
        this.formData = {
          ...this.formData,
          ...this.data,
        };
      }

      // 如果有附件列表，则初始化附件列表
      if (this.data1?.AttachList?.length) {
        this.AttachList = [...this.data1.AttachList];
        this.AttachList.forEach((item) => {
          item.name = item.CPATH.split("/")[item.CPATH.split("/").length - 1];
        });
      }
    },

    // 获取工序列表
    getProcessList() {
      GetProcessList("").then((res) => {
        if (res.code == 200 && res.data.Success) {
          // 确保每个选项都有唯一的CPROCESS_ID
          this.options.processes = res.data.Datas.map((item) => ({
            ...item,
            CPROCESS_ID: item.CPROCESS_ID || item.CPROCESS_NO,
          }));
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },

    // 文件改变时的处理方法
    handleFileChange(file) {
      this.fileList.push(file);
    },

    // 移除文件前的处理方法
    handleFileRemove(file) {
      const index = this.fileList.findIndex((item) => item.uid === file.uid);
      if (index !== -1) {
        this.fileList.splice(index, 1);
      }
      return true;
    },

    // 处理附件点击事件
    edit(file) {
      window.open(window.location.origin + "/" + file.CPATH);
    },

    // 删除已上传的附件
    close1(row) {
      this.AttachList.forEach((item, index) => {
        if (item.name == row.name) {
          this.AttachList.splice(index, 1);
          index--;
        }
      });
    },

    // 获取生产型号列表
    getModelList(val) {
      GetCitemIdItems({
        condition: val || "",
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // 确保每个选项都有唯一的CITEM_ID
          this.options.models = res.data.Datas.map((item) => ({
            ...item,
            CITEM_ID: item.CITEM_ID || Date.now(),
          }));
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },

    // 获取Lot卡号列表
    getLotList(itemId = 0) {
      GetWorkOrderList({
        condition: "",
        itemId: itemId,
        number: 100,
      }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          // 确保每个选项都有唯一的CID
          this.options.workOrders = res.data.Datas.map((item) => ({
            ...item,
            CID: item.CID || Date.now(),
          }));
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },

    // 生产型号改变时更新Lot卡号列表
    onChange2(value) {
      // 更新责任工序ID
      const selectedProcess = this.options.processes.find(
        (item) => item.CPROCESS_NAME === value
      );
      if (selectedProcess) {
        this.formData.CRESP_PROCESS_ID = selectedProcess.CID;
      }

      const selectedModel = this.options.models.find(
        (item) => item.CITEM_NO === value
      );
      if (selectedModel) {
        this.getLotList(selectedModel.CITEM_ID || 0);
      }
    },

    // 提交表单
    onSubmit(Mode) {
      if (!this.formData.CPROCESS_NAME) {
        this.$message.error("请选择责任工序");
        return;
      }
      if (!this.formData.CLOT_NO) {
        this.$message.error("请选择Lot卡号");
        return;
      }
      if (!this.formData.CPRODUCT_MODEL) {
        this.$message.error("请选择生产型号");
        return;
      }

      // 获取选中的工序对象
      const selectedProcess = this.options.processes.find(
        (item) => item.CPROCESS_NAME === this.formData.CPROCESS_NAME
      );

      // 获取当前登录用户信息
      const userInfo = localStorage.getItem("userInfo")
        ? JSON.parse(localStorage.getItem("userInfo"))
        : {};
      let _data = {
        CID: this.formData.CID || 0,
        CCUSTOMER: this.formData.CCUSTOMER_NAME, // 客户
        CLOT_NO: this.formData.CLOT_NO, // 工单
        CITEM_NO: this.formData.CPRODUCT_MODEL, // 型号
        CRESP_PROCESS_ID: selectedProcess?.CPROCESS_ID || 0, // 工序ID
        CQTY: Number(this.formData.NQTY) || 0, // 数量
        CUNIT: this.formData.CUNIT?.toLowerCase() || "pnl", // 单位
        CAREA: Number(this.formData.NAREA) || 0, // 面积
        CAPPLY_DATE: moment().format("YYYY-MM-DD HH:mm:ss"), // 申请时间
        CNO: this.formData.CFORM_NO, // 编号
        CRESP_PROCESS_NAME: this.formData.CPROCESS_NAME, // 责任工序
        CREASON: this.formData.CRETURN_REASON, // 返工原因
        Mode: Mode, // 1:保存 2：提交
        CAPPLY_NAME: userInfo.CDISPLAY_NAME || "肖勤", // 申请人
        RealName: userInfo.CDISPLAY_NAME || "肖勤", // 登录人姓名
        CUSER_CREATED: userInfo.CUSER_NAME || "xiaoqin", // 登录人用户名
        CDEFECTIVE_ID: this.data1.CID, //不合格单CID
        AttachList: [],
        RecordList: [],
      };
      // 处理附件列表
      const uploadPromises = this.fileList?.map((item) => {
        if (!item.CPATH) {
          let param = new FormData();
          param.append("formFile", item.raw);
          return UploadAttaches(param).then((res) => {
            if (res.code === 200 && res.data.Success) {
              _data.AttachList.push({
                CPATH: res.data.Datas.CFILE_PATH,
              });
            } else {
              this.$message.error(res.data.Content);
            }
          });
        }
      });

      // 如果有已有的附件，添加到AttachList中
      if (this.AttachList?.length) {
        this.AttachList.forEach((item) => {
          _data.AttachList.push({
            CPATH: item.CPATH,
          });
        });
      }

      if (uploadPromises?.length) {
        Promise.all(uploadPromises)
          .then(() => {
            this.submitData(_data);
          })
          .catch((error) => {
            this.$message.error("上传过程中出现错误: " + error);
          });
      } else {
        this.submitData(_data);
      }
    },

    // 提交数据到服务器
    submitData(data) {
      // 确保 CRESP_PROCESS_ID 存在
      if (!data.CRESP_PROCESS_ID) {
        const selectedProcess = this.options.processes.find(
          (item) => item.CPROCESS_NAME === data.CRESP_PROCESS_NAME
        );
        if (selectedProcess) {
          data.CRESP_PROCESS_ID = selectedProcess.CID;
        }
      }
      //   console.log("data", data);
      //   return;
      AddDefectiveData(data).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(data.Mode === 1 ? "保存成功" : "提交成功");
          this.$emit("cancel");
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.backflowCardAdd1 {
  height: calc(100vh - 180px);
  overflow: hidden;
  padding: 10px;
  background-color: #fff;
  display: flex;
  flex-direction: column;

  .content-row {
    display: flex;
    height: calc(100% - 140px);

    .content-col {
      min-width: 0;
      display: flex;
      flex-direction: column;

      &:first-child {
        flex: 0 0 calc(100% * 5 / 6);
      }

      &:last-child {
        flex: 0 0 calc(100% / 6);
      }

      .el-descriptions {
        height: 100%;
        display: flex;
        flex-direction: column;

        ::v-deep .el-descriptions__body {
          flex: 1;
          display: flex;
          flex-direction: column;

          .el-descriptions-item__content {
            height: 100%;
          }
        }
      }

      .remarks-box {
        height: 100%;
        margin: 0;
        background: #fafafa;
        padding: 15px;
        border-radius: 4px;
        overflow-y: auto;
      }
    }
  }

  ::v-deep {
    .el-upload--picture-card {
      width: 100px;
      height: 100px;
      line-height: 100px;
    }
    .vxe-modal--content {
      padding: 0;
    }

    .el-upload-list--picture-card .el-upload-list__item {
      width: 100px;
      height: 100px;
    }

    .el-descriptions-item__label {
      width: 120px;
      text-align: right;
      padding-right: 12px;
      font-weight: normal;
      color: #606266;
    }

    .el-descriptions-item__content {
      padding: 8px 12px;
    }

    .el-descriptions {
      margin-bottom: 0;
    }
  }

  .flex-row {
    display: flex;
    align-items: center;
  }

  .remarks-box {
    background: #fafafa;
    padding: 15px;
    border-radius: 4px;
    min-height: 300px;

    p {
      margin: 0;
      padding: 4px 0 4px 12px;
      line-height: 1.6;
      position: relative;
      color: #606266;
      font-size: 13px;

      &::before {
        content: "";
        position: absolute;
        left: 2px;
        top: 12px;
        width: 3px;
        height: 3px;
        background: #909399;
        border-radius: 50%;
      }
    }
  }

  /* 滚动条样式 */
  ::-webkit-scrollbar {
    width: 7px;
    height: 7px;
  }

  ::-webkit-scrollbar,
  ::-webkit-scrollbar-track-piece {
    background-color: transparent;
  }

  ::-webkit-scrollbar-thumb {
    border-radius: 5px;
    background-color: hsla(225, 4%, 58%, 0.3);
  }
}
</style>
