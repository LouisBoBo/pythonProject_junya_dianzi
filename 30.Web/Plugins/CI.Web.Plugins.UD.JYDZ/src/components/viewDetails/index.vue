<template>
    <div class="viewDetails">
        <div style="height: 100%;width: 100%;display: flex;">
            <div style="flex: 1;width:30% ;height: 100%;overflow: auto; padding: 0 20px; border: 1px solid #ebeef5;">
              <vxe-form title-align="right" class-name="formItem" :span="24" title-colon>
                <vxe-form-item title="Pnl码" :item-render="{}">
                  <span>{{ particularsData.PnlCode }}</span>
                </vxe-form-item>
                <vxe-form-item title="打码时间" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.PrintTime }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="类型" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.PnlCodeType }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="打码机" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ machineOptions.find(item => item.CDEVICE_NO == particularsData.PrinterNo)?.CDEVICE_NAME ||
            particularsData.PrinterNo }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="转码方式" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.TransferMode }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="尺寸" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.Size }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="位置" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.Posiziton }}</span>
                  </template>
                </vxe-form-item>
              </vxe-form>
              <div
                style="padding: 10px;text-align: center;font-size: 24px;font-weight: bold;color: #000;background-color: #D7D7D7;">
                工单信息</div>
              <vxe-form title-align="right" class-name="formItem" :span="24" title-colon>
                <vxe-form-item title="工单号" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.OrderNo }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="产品型号" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.ItemNo }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="板长" :span="12" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.Len }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="板宽" :span="12" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.Width }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="板厚" :span="12" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.PanelThick }}</span>
                  </template>
                </vxe-form-item>
                <vxe-form-item title="铜厚" :span="12" :item-render="{}">
                  <template #default="{ data }">
                    <span>{{ particularsData.CopperThickStr }}</span>
                  </template>
                </vxe-form-item>
              </vxe-form>
            </div>
            <div style="width:70%">
              <vxe-table ref="xTable" border align="center" show-overflow keep-source resizable
                :row-config="{ isHover: true, isCurrent: true }" :data="tableData1" height="auto">
                <vxe-column type="seq" title="序号" width="80"></vxe-column>
                <vxe-column field="CDATETIME_CREATED" min-width="150" title="读码时间">
                  <template #default="{ row }">
                    {{ row.CDATETIME_CREATED }}
                  </template>
                </vxe-column>
                <vxe-column field="CMACHINE_NAME" min-width="100" title="读码器"></vxe-column>
                <!-- <vxe-column field="CINSPECT_DATE" width='120' title="日期">
  
                      <template #default="{ row }">
                      {{ getTime(row.CINSPECT_DATE) }}
                      </template>
  
                  </vxe-column> -->
                <vxe-column field="CORDER_NO" min-width="100" title="工单">
                </vxe-column>
                <vxe-column field="CITEM_NO" min-width="130" title="产品型号">
                  <template #default="{ row }">
                    {{ row.CITEM_NO + '' + row.CITEM_VERSION }}
                  </template>
                </vxe-column>
              </vxe-table>
            </div>
          </div>
    </div>
  </template>
  <script>
  export default {
    name: "viewDetails",
    props: {
        particularsData: {
            type: Object,
            default: () => ({}) // 注意这里需要使用箭头函数返回一个新的空对象
        },
        tableData1: {
            type: Array,
            default: () => ([]) // 注意这里需要使用箭头函数返回一个新的空对象
        },
        machineOptions: {
            type: Array,
            default: () => ([]) // 注意这里需要使用箭头函数返回一个新的空对象
        },
    },
    data() {
      return {
      };
    },
  
    created() {

    },
    mounted() {
      
    },
    methods: {
     
  
    },
  };
  </script>
  <style lang="scss" scoped>
  .viewDetails {
    .el-form-item__error {
      top: 55%;
    }
  
    .formItem {
      font-size: 16px;
      font-weight: bold;
      color: #000;
    }
  
    .tree_left {
      height: 300px;
      width: 400px;
      overflow-y: auto;
    }
  
    .tree_right {
      height: 400px;
      width: 300px;
      overflow-y: auto;
    }
  
    background: #fff;
    height: 100%;
    box-sizing: border-box;
  
    //用表格高度去撑起
    :deep(.vxe-table--body-wrapper) {
      height: calc(100vh - 275px);
  
    }
    //用表格高度去撑起
    :deep(.vxe-form .vxe-form--item) {
      padding: 0;
  
    }
    //用表格高度去撑起
    :deep(.vxe-form--item .vxe-form--item-inner) {
      min-height: 32px;
  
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
  }
  </style>
  