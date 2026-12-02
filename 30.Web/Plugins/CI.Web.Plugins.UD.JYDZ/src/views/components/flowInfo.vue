<template>
  <div class="flow-info">
    <vxe-table
      ref="xTable"
      border
      align="center"
      show-overflow
      keep-source
      :loading="loading"
      resizable
      :row-config="{ isHover: true, isCurrent: true }"
      :data="tableData"
    >
      <vxe-column type="seq" title="序号" width="80"></vxe-column>
      <vxe-column field="CNAME" width="160" title="节点名称"></vxe-column>
      <vxe-column field="CDEAL_TIME" width="180" title="处理时间"></vxe-column>
      <vxe-column field="CDEAL_MAN" width="100" title="处理人"></vxe-column>
      <vxe-column field="CDEAL_RESULT" width="100" title="处理结果">
        <template #default="{ row }">
          {{ CDEAL_RESULT(row.CDEAL_RESULT) }}
        </template>
      </vxe-column>
      <vxe-column field="CDEAL_CONTETNT" min-width="120" title="处理意见">
      </vxe-column>
      <vxe-column field="CRETURN_TO_NODE_NAME" width="160" title="退回节点">
        <template #default="{ row }">
          <span v-if="row.CDEAL_RESULT == '2' && !row.CRETURN_TO_NODE_NAME">
            退回上一环节
          </span>
          <span v-else>
            {{ row.CRETURN_TO_NODE_NAME }}
          </span>
        </template>
      </vxe-column>
    </vxe-table>
  </div>
</template>

<script>
import { GetHasFinishedNodeList } from "@/views/backflowCardAdd/Api";

export default {
  name: "FlowInfo",
  props: {
    billId: {
      type: [String, Number],
      default: "",
    },
  },
  data() {
    return {
      loading: false,
      tableData: [],
    };
  },
  watch: {
    billId: {
      handler(newVal) {
        if (newVal) {
          this.getFlowInfo();
        }
      },
      immediate: true,
    },
  },
  methods: {
    CDEAL_RESULT(result) {
      switch (result) {
        case "1":
          return "同意";
        case "2":
          return "退回";
        case 1:
          return "同意";
        case 2:
          return "退回";
        default:
          return "";
      }
    },
    async getFlowInfo() {
      if (!this.billId) return;

      this.loading = true;
      try {
        const res = await GetHasFinishedNodeList({ billId: this.billId });
        if (res.code == 200 && res.data.Success) {
          this.tableData = res.data.Datas;
        } else {
          this.$message.error(res.data.Content || res.msg);
        }
      } catch (error) {
        console.error("获取流转信息失败:", error);
        this.$message.error("获取流转信息失败");
      } finally {
        this.loading = false;
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.flow-info {
  width: 100%;
  height: 100%;
}
</style>
