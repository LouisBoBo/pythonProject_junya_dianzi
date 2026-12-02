<template>
  <!-- 外发保养计划 -->
  <div class="AreaOutgoingMaintenance">
    <div
      style="
        margin-top: 20px;
        display: flex;
        justify-content: flex-end;
        align-items: center;
      "
    >
      <vxe-form title-align="right" title-colon align="right">
        <!-- 关键字输入框 -->
        <vxe-form-item title="使用部门" field="lotNo">
          <template #default>
            <el-input
              style="width: 180px"
              size="mini"
              v-model="Department"
              placeholder="请输入使用部门"
              clearable
            ></el-input>
          </template>
        </vxe-form-item>
        <!-- 关键字输入框 -->
        <vxe-form-item title="车间" field="lotNo">
          <template #default>
            <el-select
              v-model="workShop"
              clearable
              filterable
              placeholder="请选择车间"
              size="mini"
            >
              <el-option
                v-for="item in workShops"
                :key="item.CID"
                :label="item.Name"
                :value="item.CID"
              >
              </el-option>
            </el-select>
          </template>
        </vxe-form-item>
        <!-- 关键字输入框 -->
        <vxe-form-item title="设备" field="lotNo">
          <template #default>
            <el-input
              style="width: 180px"
              size="mini"
              v-model="condition"
              placeholder="请输入查询设备"
              clearable
            ></el-input>
          </template>
        </vxe-form-item>

        <!-- 日期选择器 -->
        <vxe-form-item title="时间" field="date">
          <template #default>
            <el-date-picker
              style="width: 100px"
              size="mini"
              v-model="dataValue"
              :clearable="false"
              type="year"
              value-format="yyyy"
              format="yyyy年"
            ></el-date-picker>
          </template>
        </vxe-form-item>

        <!-- 按钮组 -->
        <vxe-form-item>
          <template #default>
            <div
              class="btn-group"
              style="display: flex; justify-content: flex-end"
            >
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-search"
                @click="Search"
              >
                查询
              </vxe-button>
              <vxe-button
                status="primary"
                size="mini"
                icon="el-icon-plus"
                @click="Add('add')"
              >
                新增
              </vxe-button>
              <vxe-button
                status="danger"
                size="mini"
                icon="vxe-icon-delete"
                @click="Delete('1')"
                >删除</vxe-button
              >
            </div>
          </template>
        </vxe-form-item>
      </vxe-form>
    </div>
    <vxe-table
      ref="xTable1"
      border
      align="center"
      show-overflow
      keep-source
      :loading="loading"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
    >
      <vxe-column
        type="checkbox"
        width="60"
        align="center"
        fixed="left"
      ></vxe-column>
      <vxe-column type="seq" title="序号" width="60"></vxe-column>
      <vxe-column
        field="CDEVICE_NAME"
        title="设备名称"
        min-width="160"
      ></vxe-column>
      <vxe-column
        field="CDEPT_NAME"
        title="使用部门"
        min-width="100"
      ></vxe-column>
      <vxe-column field="CTYPE_NAME_MONTH_1" title="1月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_1"
            @click="viewImage(row.CTYPE_NAME_MONTH_1)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_1.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_2" title="2月" min-width="100">
        <template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_2"
            @click="viewImage(row.CTYPE_NAME_MONTH_2)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_2.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_3" title="3月" min-width="100">
        <template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_3"
            @click="viewImage(row.CTYPE_NAME_MONTH_3)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_3.CTYPE_NAME }}</el-button
          >
        </template>
      </vxe-column>
      <vxe-column field="CTYPE_NAME_MONTH_4" title="4月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_4"
            @click="viewImage(row.CTYPE_NAME_MONTH_4)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_4.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_5" title="5月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_5"
            @click="viewImage(row.CTYPE_NAME_MONTH_5)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_5.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_6" title="6月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_6"
            @click="viewImage(row.CTYPE_NAME_MONTH_6)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_6.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_7" title="7月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_7"
            @click="viewImage(row.CTYPE_NAME_MONTH_7)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_7.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_8" title="8月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_8"
            @click="viewImage(row.CTYPE_NAME_MONTH_8)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_8.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_9" title="9月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_9"
            @click="viewImage(row.CTYPE_NAME_MONTH_9)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_9.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_10" title="10月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_10"
            @click="viewImage(row.CTYPE_NAME_MONTH_10)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_10.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_11" title="11月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_11"
            @click="viewImage(row.CTYPE_NAME_MONTH_11)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_11.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CTYPE_NAME_MONTH_12" title="12月" min-width="100"
        ><template #default="{ row }">
          <el-button
            v-if="row.CTYPE_NAME_MONTH_12"
            @click="viewImage(row.CTYPE_NAME_MONTH_12)"
            type="text"
            >{{ row.CTYPE_NAME_MONTH_12.CTYPE_NAME }}</el-button
          >
        </template></vxe-column
      >
      <vxe-column field="CREMARKS" title="备注" min-width="120"></vxe-column>
      <vxe-column field="CMANUFACTURER_NAME" title="设备厂商" min-width="100">
      </vxe-column>
      <vxe-column title="操作" width="150" fixed="right">
        <template #default="{ row }">
          <el-button type="text" @click="plan(row)">保养计划</el-button>
          <el-button type="text" @click="detail(row, 'detail')">详情</el-button>
        </template>
      </vxe-column>
    </vxe-table>
    <vxe-pager
      align="right"
      size="small"
      @page-change="pageChange(0)"
      :current-page.sync="pageParams.currentPage"
      :page-size.sync="pageParams.pageSize"
      :total="Number(pageParams.totalResult)"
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
    <!--设备保养计划弹窗 -->
    <vxe-modal v-model="showEdit" width="1165">
      <template #title>
        <span>保养计划</span>
      </template>
      <div
        style="
          margin-top: 10px;
          margin-bottom: 10px;
          display: flex;
          justify-content: flex-end;
        "
      >
        <el-button size="small" type="primary" @click="AddPlans('add')"
          >新增计划</el-button
        ><el-button size="small" type="danger" @click="Delete('2')"
          >删除</el-button
        >
      </div>
      <div display="flex">
        <vxe-table
          ref="xTable2"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading"
          resizable
          :row-config="{ isHover: true, isCurrent: true }"
          :data="PlansDetails"
          ><vxe-column type="checkbox" width="60" align="center"></vxe-column>
          <vxe-column title="序号" type="seq" width="50"></vxe-column>
          <vxe-column field="CDEVICE_NAME" title="保养时间" width="120">
            <template #default="{ row }">
              {{ row.CYEAR + "年-" + row.CMONTH + "月" }}
            </template>
          </vxe-column>
          <vxe-column field="CTYPE_NAME" title="保养类型" width="100">
          </vxe-column>
          <vxe-column field="IS_UPLOAD_FILE" title="保养文件" width="100">
            <template #default="{ row }">
              <el-button
                v-if="row.IS_UPLOAD_FILE"
                @click="viewImage(row)"
                type="text"
                >已上传</el-button
              >
              <span v-else>未上传</span>
            </template>
          </vxe-column>
          <vxe-column field="CDISPLAY_NAME" title="添加人" width="100">
          </vxe-column>
          <vxe-column field="CAPPROVE_STATUS_NAME" title="审核状态" width="100">
          </vxe-column>
          <vxe-column
            field="CAPPROVE_USER_DISPLAY_NAME"
            title="审核人"
            width="100"
          >
          </vxe-column>
          <vxe-column field="CAPPROVE_REMARK" title="审核说明" width="100">
          </vxe-column>
          <vxe-column field="CDATETIME_CREATED" title="添加时间" width="150">
          </vxe-column>
          <vxe-column fixed="right" title="操作" width="150">
            <template #default="{ row }">
              <el-button type="text" @click="upload(row)">上传</el-button>
              <el-button type="text" @click="AddPlans('update', row)"
                >修改</el-button
              >
              <el-button type="text" @click="Audit(row)">审批</el-button>
            </template>
          </vxe-column>
        </vxe-table>
        <vxe-pager
          align="right"
          size="small"
          @page-change="pageChange(1)"
          :current-page.sync="pageParams1.currentPage"
          :page-size.sync="pageParams1.pageSize"
          :total="Number(pageParams1.totalResult)"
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
    </vxe-modal>
    <!-- 新增外发保养设备弹窗 -->
    <vxe-modal v-model="showEdit1" width="650" height="200">
      <template #title>
        <span>新增保养设备</span>
      </template>
      <div class="flex">
        <div>
          <span> 设备：</span>
          <el-select
            style="width: 200px"
            filterable
            @change="DeviceSelect"
            clearable
            v-model="CDEVICE_CODE"
            placeholder="请选择设备"
          >
            <el-option
              v-for="item in selectData"
              :key="item.CWC_NO"
              :label="item.CWC_NAME"
              :value="item.CWC_NO"
            >
            </el-option>
          </el-select>
        </div>
        <div>
          <span> 使用部门：</span>
          <el-input style="width: 200px" v-model="CDEPT_NAME"></el-input>
        </div>
        <div>
          <span>设备厂商：</span>
          <el-input style="width: 200px" v-model="CMANUFACTURER_NAME">
          </el-input>
        </div>
        <div>
          <span>备注：</span>
          <el-input style="width: 200px" v-model="CREMARKS"> </el-input>
        </div>
      </div>
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button
          v-if="flag == 'add'"
          size="small"
          type="primary"
          @click="CSave()"
          >确定</el-button
        >
        <el-button
          v-if="flag == 'detail'"
          size="small"
          type="primary"
          @click="CUpdate(row)"
          >修改</el-button
        >
      </div>
    </vxe-modal>
    <!-- 文件/图片上传弹窗 -->
    <vxe-modal v-model="showEdit2" width="700" height="450">
      <template #title>
        <span>外发设备服务报告上传</span>
      </template>
      <div style="margin-top: 10px">
        附件上传：
        <el-tag
          v-for="item in AttachList"
          @close="close1(item)"
          :hit="false"
          closable
          :key="item.name"
          effect="plain"
          style="cursor: pointer; color: #409eff"
        >
          <span @click="edit(item)"> {{ item.name }}&nbsp;&nbsp; </span>
        </el-tag>
      </div>
      <el-upload
        action="#"
        style="margin-top: 10px"
        list-type="picture-card"
        :on-change="onChange"
        :before-remove="handleRemove"
        :file-list="fileList"
        :auto-upload="false"
      >
        <i slot="default" class="el-icon-plus"></i>
      </el-upload>
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button size="small" type="primary" @click="UploadImages()"
          >确定</el-button
        >
      </div>
    </vxe-modal>
    <!-- 保养计划制作弹窗 -->
    <vxe-modal v-model="showEdit3" width="400" height="200">
      <template #title>
        <span>{{ title }}保养计划</span>
      </template>
      <div class="flex">
        <div>
          <span> 保养时间：</span>
          <el-date-picker
            v-model="plansTime"
            value-format="yyyy-MM"
            format="yyyy年MM月"
            style="width: 200px"
            type="month"
            placeholder="选择月"
          >
          </el-date-picker>
        </div>
        <div>
          <span> 保养类型：</span>
          <el-input style="width: 200px" v-model="MaintenanceType"></el-input>
        </div>
      </div>
      <div style="margin-top: 10px; display: flex; justify-content: flex-end">
        <el-button size="small" type="primary" @click="Save(title)"
          >确定</el-button
        >
      </div>
    </vxe-modal>
    <!-- 图片弹窗 -->
    <vxe-modal
      title="查看图片详情"
      v-model="showImgeModal"
      width="800"
      height="600"
    >
      <template #default>
        <div style="display: flex; flex: 1 1 auto; flex-wrap: wrap">
          <el-image
            style="width: 100%; min-width: 50%; margin-right: 10px"
            v-for="item in imageValue"
            :src="item.CIMAGE_PATH"
            :preview-src-list="imageValue.map((item) => item.CIMAGE_PATH)"
          >
          </el-image>
        </div>
      </template>
    </vxe-modal>
    <!-- 审核弹窗 -->
    <vxe-modal v-model="showAudit" width="700">
      <template #default>
        <div>
          <h3 style="color: #4d7a05">审核说明</h3>
        </div>
        <vxe-textarea
          v-model="explain"
          placeholder="请输入审核说明"
          size="medium"
          maxlength="600"
          showWordCount
          resize="none"
          rows="10"
          cols="90"
        ></vxe-textarea>
        <div style="text-align: right; margin-top: 10px; margin-right: 20px">
          <el-button
            type="success"
            status="primary"
            @click="CApprove('通过')"
            text-align="right"
            >通过</el-button
          >
          <el-button
            type="danger"
            @click="CApprove('驳回')"
            style="text-align: right"
            >驳回</el-button
          >
        </div>
      </template>
    </vxe-modal>
  </div>
</template>
<script>
import {
  CGetList,
  GetNotSelectedWc,
  CSave,
  CUpdate,
  CDelete,
  GetWorkShop,
  CPlanSave,
  CPlanDelete,
  CPlanUpdate,
  CPlanGetList,
  UploadImages,
  CUpdateImage,
  CApprove,
} from "./Api";
import moment from "moment";
import { getLocalStorageStore } from "@/util/setStore";
export default {
  name: "AreaOutgoingMaintenance",
  components: {},
  data() {
    return {
      flag: "", //判断是否是新增
      editFlag: false, //判断是否是编辑
      detailData: {}, //详情数据
      CDEVICE_CODE: "", //设备编号
      CDEPT_NAME: "", //使用部门
      CMANUFACTURER_NAME: "", //设备厂商
      CREMARKS: "", //备注
      planInfo: {}, //保养计划信息
      areaData: [], //区域列表
      PlansTypeName: "", //计划名称
      CDEVICE_NAME: "", //设备名称
      selectData: [], //待选
      illSelect: "", // 待选
      seleted: "", //已选
      Department: "", //使用部门
      PlansDetails: [], //保养计划详情
      workShops: [], //车间列表
      workShop: "", //车间
      condition: "", //设备
      loading: false,
      tableData: [], //保养设备表格
      rowObj: {}, //保养设备表格行数据
      rowObj1: {}, //保养计划表格行数据
      plansTime: moment().subtract(0, "month").format("YYYY-MM"), //保养时间
      MaintenanceType: "", //保养类型
      dataValue: moment().subtract(0, "year").format("YYYY"),
      title: "",
      AttachList: [], //上传图片列表
      fileList: [], //上传图片列表
      showEdit: false, //保养计划制作弹窗
      showEdit1: false, //新增外发保养设备弹窗
      showEdit2: false, //图片上传弹窗
      showEdit3: false, //保养计划制作弹窗
      pageParams: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      pageParams1: {
        currentPage: 1,
        pageSize: 10,
        totalResult: 0,
      },
      deleteType: "", //删除类型 1:删除保养计划
      type: "", //删除类型 1:删除保养计划
      imgDas: [], //图片路径数组
      imageValue: [],
      showImgeModal: false, //图片预览弹窗
      showAudit: false, //审核弹窗
      explain: "", //审核说明
    };
  },
  created() {
    this.GetNotSelectedWc();
    this.GetWorkShop();
    this.$nextTick(() => {
      this.$refs.xTable1.connect(this.$refs.xToolbar);
    });
  },
  mounted() {
    this.Search();
  },
  methods: {
    Audit(row) {
      if (row.IS_UPLOAD_FILE) {
        this.showAudit = true;
        this.rowObj1 = row;
      } else {
        this.$message.error("请先上传保养文件");
      }
      //console.log("row1111");
    },
    CApprove(type) {
      let status = null;
      if (type == "通过") {
        status = 1;
      } else {
        status = -1;
      }
      let _data = {
        CID: this.rowObj1.CID,
        CAPPROVE_STATUS: status, //0：未审批，1：审批通过，-1审批不通过
        CAPPROVE_REMARK: this.explain,
        CAPPROVE_USER_NAME:
          getLocalStorageStore("userInfo")?.CUSER_NAME || "lh", //申请人账号,
      };
      let data = [];
      data.push(_data);
      CApprove(data).then((res) => {
        if (res.data.Success) {
          this.plan(this.rowObj);
          this.$message.success("审批完成");
          this.showAudit = false;
        } else {
          this.$message.error(res.msg);
          this.showAudit = false;
        }
        this.explain = "";
      });
    },
    viewImage(row) {
      //   console.log("row", row);
      this.imageValue = row.CPATH_LIST.map((item) => ({
        CIMAGE_PATH: location.origin + "/" + item,
        CID: row.CID,
      }));
      //   console.log("this.imageValue", this.imageValue);
      this.showImgeModal = true;
    },
    //新增或修改保养计划
    Save(type) {
      if (type == "修改") {
        // console.log("修改:", type);
        this.CPlanUpdate();
      } else {
        // console.log("新增:", type);
        this.CPlanSave();
      }
    },
    //上传图片
    UploadImages(row) {
      const uploadPromises = this.fileList?.map((item) => {
        if (!item.CPATH) {
          // 将文件对象添加到 FormData 中
          let param = new FormData();
          param.append("formFile", item.raw);
          return UploadImages(param)
            .then((res) => {
              if (res.code === 200 && res.data.Success) {
                if (res.data.Success) {
                  this.imgDas.push(res.data.Datas.CFILE_PATH);
                }
                // this.$message.success("上传成功");
              } else {
                this.$message.error(res.data.Content);
              }
            })
            .catch((error) => {
              // 处理上传失败的情况
              return Promise.reject(error);
              // this.$message.error('上传失败: ' + error.message);
            });
        }
      });
      let _data = {
        CID: this.rowObj1.CID,
        CUSER_MODIFIED: getLocalStorageStore("userInfo")?.CUSER_NAME || "lh", //申请人账号
        CPATH_LIST: this.imgDas,
      };
      //   console.log("上传图片", _data);
      //   return;
      if (uploadPromises?.length) {
        // 等待所有上传请求完成
        Promise.all(uploadPromises)
          .then(() => {
            // 所有文件上传完成后执行的操作
            CUpdateImage(_data).then((res) => {
              //   console.log("res", res);
              if (res.data.Success) {
                this.$message.success("提交成功");
                this.CGetList();
                this.plan(this.rowObj);
                this.AttachList = [];
                this.fileList = [];
                this.imgDas = [];
                this.showEdit2 = false;
              } else {
                this.$message.error(res.msg);
              }
            });
          })
          .catch((error) => {
            // 如果有任何一个请求失败，则会在这里捕获错误
            message.error("上传过程中出现错误: " + error);
            this.setState({ display: "none" });
          });
      }
    },
    handleRemove(file) {
      this.fileList.forEach((item, index) => {
        if (item.uid == file.uid) {
          this.fileList.splice(index, 1);
          index--;
        }
      });
    },
    onChange(file) {
      //   console.log("fileList", this.fileList);
      this.fileList.push(file);
    },
    edit(row) {
      //创建a标签新窗口打开row的文件路径
      window.open(window.location.origin + "/" + row.CPATH);
    },
    //删除要上传的图片
    close1(row) {
      this.AttachList.forEach((item, index) => {
        if (item.name == row.name) {
          //删除该行
          this.AttachList.splice(index, 1);
          index--;
        }
      });
    },
    //删除记录
    Delete(type) {
      this.deleteType = type;
      let records = null;
      if (type == "1") {
        if (!this.$refs.xTable1) {
          // 确保表格引用存在
          this.$message.error("表格未初始化，请稍后重试");
          return;
        }
        // 获取选中记录
        records = this.$refs.xTable1.getCheckboxRecords();
      } else if (type == "2") {
        if (!this.$refs.xTable2) {
          // 确保表格引用存在
          this.$message.error("表格未初始化，请稍后重试");
          return;
        }
        // 获取选中记录
        records = this.$refs.xTable2.getCheckboxRecords();
      }
      if (records.length === 0) {
        this.$message.error("请勾选要删除的数据");
        return;
      }

      // 显示二次确认弹窗
      this.$confirm(this.getDeleteConfirmMessage(records), "删除确认", {
        confirmButtonText: "确定删除",
        cancelButtonText: "取消",
        type: "warning",
        dangerouslyUseHTMLString: true,
        customClass: "delete-confirm-dialog",
        beforeClose: (action, instance, done) => {
          if (action === "confirm") {
            // instance.confirmButtonLoading = true;
            instance.confirmButtonText = "删除中...";
            // 执行删除操作
            this.executeDelete(records);
            done();
          } else {
            done();
          }
        },
      }).catch(() => {
        this.$message.info("已取消删除操作");
      });
    },
    // 生成确认消息
    getDeleteConfirmMessage(records) {
      return `确定要删除选中的 <strong style="color: red;">${records.length}</strong> 条记录吗？<br>此操作不可撤销！`;
    },
    // 执行删除操作
    async executeDelete(records) {
      this.loading = true;

      try {
        // 准备参数
        const params = {
          CID: records
            .map((item) => {
              const cid = Number(item.CID);
              return isNaN(cid) ? null : cid;
            })
            .filter((id) => id !== null),
        };

        // 检查有效CID
        if (params.CID.length === 0) {
          throw new Error("选中的记录没有有效CID");
        }
        let res = null;
        if (this.deleteType == "1") {
          // 调用API
          res = await CDelete(params.CID);
          this.Search(); // 刷新数据
        } else if (this.deleteType == "2") {
          res = await CPlanDelete(params.CID);
          this.Search(); // 刷新数据
          this.plan(this.rowObj); // 刷新数据
        }

        if (res.code == 200 && res.data.Success) {
          this.$message.success({
            message: `成功删除 ${params.CID.length} 条记录`,
            duration: 3000,
            showClose: true,
          });
        } else {
          throw new Error(res.msg || "删除失败");
        }
      } catch (error) {
        console.error("删除操作失败:", error);

        // 更友好的错误提示
        let errorMessage = "删除请求失败";
        if (error.message.includes("没有有效CID")) {
          errorMessage = "选中的记录包含无效ID，无法删除";
        }

        this.$message.error({
          message: errorMessage,
          duration: 5000,
        });
      } finally {
        this.loading = false;
      }
    },
    // 修改外发保养设备
    CUpdate() {
      let params = {
        ...this.rowObj,
        CDEVICE_CODE: this.CDEVICE_CODE,
        CDEPT_NAME: this.CDEPT_NAME,
        CMANUFACTURER_NAME: this.CMANUFACTURER_NAME,
        CREMARKS: this.CREMARKS,
        CUSER_CREATED: getLocalStorageStore("userInfo")?.CUSER_NAME || "lh", //申请人账号
      };
      CUpdate(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.showEdit1 = false;
          this.Search();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 修改外发保养计划
    CPlanUpdate() {
      // 拆分保养时间字符串
      const parts = this.plansTime.split("-");
      // 转换为数字
      const year = parseInt(parts[0], 10);
      const month = parseInt(parts[1], 10);
      let params = {
        ...this.rowObj1,
        CYEAR: year,
        CMONTH: month,
        CTYPE_NAME: this.MaintenanceType,
        CUSER_CREATED: getLocalStorageStore("userInfo")?.CUSER_NAME || "lh", //申请人账号
      };
      //   console.log("params", params, this.plansTime);
      //   return;
      CPlanUpdate(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.showEdit3 = false;
          this.plan(this.rowObj); // 刷新数据
          this.Search();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 新增外发保养设备
    CSave() {
      let params = {
        CDEVICE_CODE: this.CDEVICE_CODE,
        CDEPT_NAME: this.CDEPT_NAME,
        CMANUFACTURER_NAME: this.CMANUFACTURER_NAME,
        CREMARKS: this.CREMARKS,
        CUSER_CREATED: getLocalStorageStore("userInfo")?.CUSER_NAME || "lh", //申请人账号
      };
      CSave(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.CGetList();
          this.showEdit1 = false;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 新增外发保养计划
    CPlanSave() {
      // 拆分保养时间字符串
      const parts = this.plansTime.split("-");
      // 转换为数字
      const year = parseInt(parts[0], 10);
      const month = parseInt(parts[1], 10);
      let params = {
        CMAIN_ID: this.rowObj.CID,
        CTYPE_NAME: this.MaintenanceType,
        CYEAR: year,
        CMONTH: month,
        IS_UPLOAD_FILE: false,
        CUSER_CREATED: getLocalStorageStore("userInfo")?.CUSER_NAME || "lh", //申请人账号
      };
      //   console.log("params", params, this.plansTime);
      //   return;
      CPlanSave(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message.success(res.data.Content);
          this.showEdit3 = false;
          this.plan(this.rowObj);
          this.CGetList();
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    // 获取待选设备
    GetNotSelectedWc() {
      let params = {
        tempId: this.rowObj.CTEMP_ID,
        condition: this.willSelect,
      };
      GetNotSelectedWc(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.selectData = res.data.Datas;
          this.tableData4 = res.data.Datas;
        } else {
          this.$message.error(res.data.Content);
        }
      });
    },
    //选择设备后处理
    DeviceSelect(selectedValue) {
      // 当使用clearable清空时，selectedValue为null
      if (!selectedValue) {
        this.CDEVICE_CODE = "";
        this.CDEVICE_NAME = "";
        return;
      }

      // 根据选中的值查找完整设备信息
      const selectedDevice = this.selectData.find(
        (item) => item.CWC_NO === selectedValue
      );

      if (selectedDevice) {
        // v-model已自动更新CDEVICE_CODE，此处只需更新名称
        this.CDEVICE_NAME = selectedDevice.CWC_NAME;
      } else {
        console.warn("未找到对应的设备信息");
        this.CDEVICE_CODE = ""; // 清空非法值
        this.CDEVICE_NAME = "";
      }
      // console.log(this.CDEVICE_CODE, '--', this.CDEVICE_NAME)
    },
    detail(row, type) {
      this.flag = type;
      this.rowObj = row;
      this.showEdit1 = true;
      this.CDEVICE_CODE = row.CDEVICE_CODE;
      this.CDEPT_NAME = row.CDEPT_NAME;
      this.CMANUFACTURER_NAME = row.CMANUFACTURER_NAME;
      this.CREMARKS = row.CREMARKS;
    },
    //上传弹窗
    upload(row, type) {
      this.flag = type;
      this.rowObj1 = row;
      this.showEdit2 = true;
    },
    plan(row) {
      if (row) {
        this.rowObj = row;
      }
      this.showEdit = true;
      let params = {
        pageSize: this.pageParams.pageSize,
        pageIndex: this.pageParams.currentPage,
        mainId: row.CID,
      };
      CPlanGetList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.PlansDetails = res.data.Datas;
          this.pageParams1.totalResult = res.data.TotalRows;
          if (this.PlansDetails != null) {
            // this.showEdit2 = true;
          } else {
          }
        } else {
          this.$message.error(res.data.Content || res.msg);
        }

        this.loading = false;
      });
    },
    CGetList() {
      const params = {
        pageSize: this.pageParams.pageSize,
        pageIndex: this.pageParams.currentPage,
        deptName: this.Department,
        wcId: this.workShop,
        deviceName: this.condition,
        year: this.dataValue,
      };
      CGetList(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
          this.pageParams.totalResult = res.data.TotalRows;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
        this.loading = false;
      });
    },
    AddPlans(type, row) {
      if (row) {
        this.rowObj1 = row;
        // console.log("row1", row);
      }
      if (type == "update") {
        this.plansTime = row.CYEAR + "-" + row.CMONTH;
        this.MaintenanceType = row.CTYPE_NAME;
        this.title = "修改";
      } else {
        this.title = "新增";
        this.MaintenanceType = "";
      }
      this.flag = type;
      this.data = {};
      this.showEdit3 = true;
    },
    Add(type) {
      this.flag = type;
      this.CDEVICE_CODE = ""; //设备编号
      this.CDEPT_NAME = ""; //使用部门
      this.CMANUFACTURER_NAME = ""; //设备厂商
      this.CREMARKS = ""; //备注
      this.data = {};
      this.title = "新增保养设备";
      this.showEdit1 = true;
    },
    cancel() {
      this.data = {};
      this.Search();
      this.showEdit = false;
      this.showEdit1 = false;
      this.showEdit2 = false;
      this.showEdit3 = false;
    },
    pageChange(type) {
      if (type == 0) {
        this.CGetList();
      } else if (type == 1) {
        this.plan(this.rowObj);
      }
    },
    Search() {
      this.loading = true;
      this.CGetList();
    },
    onSubmit1(Mode) {
      this.showEdit1 = true;
      this.showEdit = true;
      if (Mode == "1") {
      } else if (Mode == "2") {
        this.$refs.MaintenancePlansDetail.submitData(Mode);
      }
    },
    // 获取车间信息下拉
    GetWorkShop() {
      GetWorkShop("").then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.workShops = res.data.Datas;
        }
      });
    },
  },
};
</script>
<style lang="scss" scoped>
.modal-footer {
  display: flex;
  justify-content: flex-end;
  padding: 15px 20px;
}
.AreaOutgoingMaintenance {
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

      /* 让按钮组靠右对齐 */
      .btn-group {
        display: flex;
        justify-content: flex-end;
        /* 右对齐 */
        gap: 8px;
        /* 按钮间距（可选） */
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

  .vxe-table--render-default .vxe-body--column > .vxe-cell {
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
}
</style>
