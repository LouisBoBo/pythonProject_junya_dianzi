<template>
  <div :class="isCilent ? 'manualMarking manualMarking1' : 'manualMarking'">
    <vxe-toolbar>
      <template #buttons>
        <span style="color: #333; font-size: 16px">条码扫描:&nbsp;</span>
        <el-input
          @keyup.enter.native="onSubmit"
          size="small"
          style="width: 200px; margin-top: 4px"
          v-model="formData.name"
          placeholder="请输入条码"
        ></el-input
        >&nbsp;

        <span style="color: #333; font-size: 16px">类型:&nbsp;</span>

        <el-select
          size="small"
          clearable
          v-model="formData.type"
          placeholder="请选择"
        >
          <el-option
            v-for="item in options"
            :key="item.value"
            :label="item.name"
            :value="item.value"
          >
          </el-option>
        </el-select>
        &nbsp;

        <span style="color: #333; font-size: 16px">行:&nbsp;</span>
        <el-input
          size="small"
          style="width: 200px; margin-top: 4px"
          v-model.number="formData.col"
          placeholder="请输入几行"
        ></el-input
        >&nbsp;
        <span style="color: #333; font-size: 16px">列:&nbsp;</span>
        <el-input
          size="small"
          style="width: 200px; margin-top: 4px"
          v-model="formData.row"
          placeholder="请输入几列"
        ></el-input>
      </template>
      <template #tools>
        <el-button type="primary" title="生成" size="small" @click="init_start"
          >生成</el-button
        >
        <el-button
          type="primary"
          title="保存"
          size="small"
          id="baocun"
          @click="save"
          >保存</el-button
        >
      </template>
    </vxe-toolbar>
    <el-tabs type="border-card">
      <el-tab-pane label="缺陷示意图">
        <vxe-table
          ref="xTable"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading"
          :column-config="{ resizable: true }"
          :row-config="{ isHover: true }"
          :data="tableData"
        >
          <vxe-column
            type="seq"
            width="55"
            fixed="left"
            title="坐标"
          ></vxe-column>
          <vxe-column
            :key="index"
            v-for="(item, index) in columnList"
            field=""
            :title="item"
          >
            <template #default="{ row, rowIndex }">
              <el-tooltip
                v-if="getChild(index + 1, rowIndex + 1) !== ''"
                class="item"
                effect="dark"
                :content="getChild(index + 1, rowIndex + 1)"
                placement="top-start"
              >
                <div
                  @click="changeStatus(index + 1, rowIndex + 1, row)"
                  :id="
                    dataList.filter(
                      (ele) => ele.Y == index + 1 && ele.X == rowIndex + 1
                    ).length > 0
                      ? 'remarks1'
                      : 'full'
                  "
                >
                  {{ getChild(index + 1, rowIndex + 1) }}
                </div>
              </el-tooltip>
              <div
                v-else
                :id="
                  dataList.filter(
                    (ele) => ele.Y == index + 1 && ele.X == rowIndex + 1
                  ).length > 0
                    ? 'remarks1'
                    : 'full'
                "
                @click="changeStatus(index + 1, rowIndex + 1, row)"
              >
                {{ getChild(index + 1, rowIndex + 1) }}
              </div>
            </template>

            <!-- <vxe-column
      :key="item.name"
       v-for="item in columnList"
        field=""
        :title="String(item)"
      >
      <template #default="{row}">
      <span title="合格" v-if="row[item.key]==1" style="color:green">{{ row[item.key] }}</span>
      <span title="不合格" v-if="row[item.key]==0" style="color:red">{{ row[item.key] }}</span>
    </template> -->
          </vxe-column>
        </vxe-table>
      </el-tab-pane>
      <el-tab-pane label="缺陷明细">
        <vxe-table
          ref="xTable"
          border
          align="center"
          show-overflow
          keep-source
          :loading="loading"
          :column-config="{ resizable: true }"
          :row-config="{ isHover: true }"
          :data="dataList"
        >
          <vxe-column type="seq" width="55" title="序号"></vxe-column>

          <vxe-column field="X" title="X坐标">
            <template #default="{ row }">
              <span>{{ row.X }}</span>
            </template>
          </vxe-column>
          <vxe-column field="Y" title="Y坐标">
            <template #default="{ row }">
              <span>{{ row.Y }}</span>
            </template>
          </vxe-column>
          <vxe-column field="NGType" title="不良类型">
            <template #default="{ row }">
              <span>{{ row.NGType }}</span>
            </template>
          </vxe-column>
        </vxe-table>
      </el-tab-pane>
    </el-tabs>
  </div>
</template>

<script>
import { getCookie } from "@/util/setStore";
import {
  AppGetAll,
  addApp,
  UpdateApp,
  GetDefectByScanBarcode,
  UploadDefct,
} from "./Api";
import BMF from "browser-md5-file";
import { mapGetters } from "vuex";
export default {
  name: "manualMarking",

  data() {
    return {
      options: [
        {
          value: "ATG",
          name: "ATG",
        },
        {
          value: "AOI",
          name: "AOI",
        },
      ],
      loading: false,
      tableData: [],
      formData: {
        name: "",
        row: "",
        col: "",
      },
      columnList: [],
      dataList: [],
    };
  },

  computed: {
    ...mapGetters(["userInfo"]),

    isCilent() {
      return getCookie("client") ? true : false;
    },
  },
  methods: {
    save() {
      const params = {
        Type: this.formData.type,
        ScanBarcode: this.formData.name,
        X_QTY: this.formData.col,
        Y_QTY: this.formData.row,
        NGList: this.dataList,
      };

      UploadDefct(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.$message.success(res.data.Content);
        }
      });
    },
    changeStatus(x, y, row) {
      row.flag = !row.flag;
      var index = this.dataList.findIndex((item) => item.X == y && item.Y == x);
      if (index > -1) {
        this.dataList.splice(index, 1);
      } else {
        this.dataList.push({
          Y: x,
          X: y,
          NGType: "",
        });
      }
    },
    init_start() {
      this.columnList = [];
      this.tableData = [];
      this.dataList = [];
      var row = this.formData.row;
      var col = this.formData.col;
      for (let index = 0; index < row; index++) {
        this.columnList.push(index + 1);
      }
      for (let index = 0; index < col; index++) {
        this.tableData.push({
          X: "",
          Y: "",
        });
      }
    },
    getChild(x, y) {
      let text = "";
      var arr = this.dataList.filter(
        (element) => element.Col == x && element.Row == y
      );

      if (arr && arr.length > 0) {
        text = arr[0].NG || null;
      }
      return text;
    },
    getList() {
      this.dataList = [];
      this.columnList = [];
      this.tableData = [];
      const params = {
        ScanBarcode: this.formData.name,
      };
      GetDefectByScanBarcode(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          // this.dataList = res.data.Datas.Units;

          for (let index = 0; index < res.data.Datas.Units.length; index++) {
            const element = res.data.Datas.Units[index];

            this.dataList.push({
              Y: element.Col,
              X: element.Row,
              NGType: element.NG,
            });
          }

          this.formData.col = res.data.Datas.X;
          this.formData.row = res.data.Datas.Y;
          for (let index = 0; index < res.data.Datas.Y; index++) {
            this.columnList.push(index + 1);
          }

          for (let index = 0; index < res.data.Datas.X; index++) {
            this.tableData.push({});
          }
        } else {
          this.$message.error(res.data?.Content || "服务器出错");
        }
      });
    },
    onSubmit() {
      this.getList();
    },
  },
  mounted() {
    // this.getList();
  },
};
</script>
<style lang="scss">
.manualMarking {
  .el-form-item__error {
    line-height: 5px;
  }
  padding: 5px 10px 10px 10px;
  background: #fff;
  .vxe-table--body-wrapper {
    height: calc(100vh - 310px);
  }
  .vxe-table--render-default .vxe-body--column > .vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }
  .full {
    position: absolute;
    width: 98%;
    left: 0px;
    height: 47px;
    top: 0px;
    color: #fff;
    line-height: 47px;
    background: green;
  }
  .remarks1 {
    position: absolute;
    width: 98%;
    left: 0px;
    height: 47px;
    top: 0px;
    color: #fff;
    line-height: 47px;
    background: red;
  }
  #full {
    position: absolute;
    width: 98%;
    left: 0px;
    height: 47px;
    top: 0px;
    color: #fff;
    line-height: 47px;
    background: green;
  }
  #remarks1 {
    position: absolute;
    width: 98%;
    left: 0px;
    height: 47px;
    top: 0px;
    color: #fff;
    line-height: 47px;
    background: red;
  }
  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }
}
.manualMarking1 {
  .vxe-table--body-wrapper {
    height: calc(100vh - 165px);
  }
}
</style>
