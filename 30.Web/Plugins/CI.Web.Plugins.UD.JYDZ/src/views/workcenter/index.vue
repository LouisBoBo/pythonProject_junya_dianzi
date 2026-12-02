<template>
  <div :class="isCilent ? 'workcenter workcenter1' : 'workcenter'">
    <div class="containerCla">
      <div class="tree_left">
        <div class="departmentCla">
          <el-input clearable @clear="refresh" style="width: 180px; margin-top: -5px" size="mini" v-model="formData.name" @input="changetree"
            placeholder="请输入关键词" />
          &nbsp;
          <el-button title="查询" style="height: 28px; margin-top: -5px" size="mini" icon="el-icon-search"
            @click="refresh"></el-button>
          <el-button title="收起" style="height: 28px; margin-top: -5px" size="mini" type="primary" @click="open">{{
    btnTitle }}</el-button>
        </div>
        <el-tree class="main-select-el-tree" ref="selectTree" :data="datas" node-key="CID"
          :default-expanded-keys="expandedKeys" :highlight-current="true" :current-node-key="currentkey"
          :props="defaultProps" :expand-on-click-node="expandOnClickNode" :default-expand-all="false"
          @node-click="nodeClick">
          <!-- @check-change="handleNodeClick"
            show-checkbox -->
          <span class="custom-tree-node" slot-scope="{ node, data }">
            <i class=""></i> {{ data.CWC_NAME }}</span>
        </el-tree>
      </div>
      <div class="flex-1 overflow-hidden tree_right">
        <vxe-toolbar class="toolbarCla" ref="xToolbar1">
          <template #buttons>
            <el-button class="pinBtnAddCla" icon="el-icon-plus" type="primary" size="small" @click="addProject">
              新增
            </el-button>
            <Input type="file" ref="excelRef" accept="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
              @change="onChange" class="excel" style="display: none" />&nbsp;&nbsp;
            <el-button style="background: #409eff; color: #fff" slot="append" size="mini" type="primary"
              @click="handleUpload">
              导入
            </el-button>
            <!-- <el-button
              class="pinBtnOnCla"
              icon="el-icon-unlock"
              type="success"
              size="small"
              @click="EnableDisable(true)"
            >
              启用
            </el-button>
            <el-button
              class="pinBtnOffCla"
              icon="el-icon-lock"
              type="danger"
              size="small"
              @click="EnableDisable(false)"
            >
              禁用
            </el-button> -->
          </template>
          <!-- <template #tools>
            <span style="color: #333; font-size: 12px">关键词</span>
            <el-input
              style="width: 180px; margin: 0 10px"
              size="mini"
              v-model="formData.name"
              placeholder="请输入关键词"
            />
            <el-button
              title="查询"
              size="small"
              icon="el-icon-search"
              @click="onSubmit"
            ></el-button>
            <el-button
              title="重置"
              size="small"
              icon="el-icon-refresh-right"
              @click="reset"
            ></el-button>
              </template> -->
        </vxe-toolbar>
        <vxe-table ref="xTable" border style="width: 100%;" align="center" show-overflow keep-source :loading="loading"
          :column-config="{ resizable: true }" :row-config="{ isHover: true }" :tree-config="{
            transform: true,
            rowField: 'CID',
            parentField: 'Parent',
          }" :data="tableData">
          <vxe-column width="50" type="seq" title="序号"></vxe-column>
          <vxe-column width="50" title="拖拽">
            <template #default>
              <span class="drag-btn">
                <i class="el-icon-sort"></i>
              </span>
            </template>
          </vxe-column>
          <vxe-column width="140" field="CWC_NO" title="编号" align="left" tree-node></vxe-column>

          <vxe-column width="140" field="CWC_NAME" title="名称"></vxe-column>
          <vxe-column field="CWC_DESC" min-width="80" title="描述" align="left"></vxe-column>
          <vxe-column width="100" title="类别" field="CWC_TYPE_NAME">
          </vxe-column>
          <vxe-column title="排产中心" width="80">
            <template #default="{ row }">
              {{ row.CIS_SCHEDULE == "Y" ? "是" : "否" }}
            </template>
          </vxe-column>
          <vxe-column field="CSTATE" width="80" title="状态">
            <template #default="{ row, rowIndex }">
              <el-switch v-model="row.CSTATE" active-value="A" inactive-value="D" @change="changestatus(row)" />
            </template>
          </vxe-column>
          <vxe-column field="CIS_LEAF" width="120" title="是否叶子节点">
            <template #default="{ row, rowIndex }">
              <el-switch v-model="row.CIS_LEAF" active-value="Y" inactive-value="N" @change="changestatus(row)" />
            </template>
          </vxe-column>
          <vxe-column field="address"  width="100" title="操作">
            <template #default="{ row }">
              <el-button type="text" @click="edit(row)"> 编辑 </el-button>
              <el-button style="color: #f56c6c" type="text" @click="deletes(row)">删除</el-button>
            </template>
          </vxe-column>
        </vxe-table>
        <el-dialog title="提示" :visible.sync="dialogVisible" width="30%">
          <span class="dialogContent">
            <i class="el-icon-error" style="color: #f56c6c; width: 28px; height: 28px; font-size: 28px"></i>&nbsp;
            <span>你确定删除当前数据？</span>
          </span>
          <span slot="footer" class="dialog-footer">
            <el-button size="small" @click="dialogVisible = false">取 消</el-button>
            <el-button size="small" type="primary" @click="delOk">确 定</el-button>
          </span>
        </el-dialog>
      </div>
    </div>
    <!-- 弹框 -->
    <workcenterModel ref="child" :TreeCode="TreeCode" :title="title" :formOptions="formOptions" @updateSuccess="updateSuccess" @addSuccess="addSuccess" :childEvent="reset" />
  </div>
</template>

<script>
const XEUtils = require('xe-utils')
import workcenterModel from "./workcenterModel.vue";
import * as XLSX from 'xlsx'
import Sortable from "sortablejs";
import { WorkGetTree, DeleteWc, UpdateWc, Change, Search, Import,ChangeSeq} from "./Api";
import { getCookie } from "@/util/setStore";
export default {
  name: "workcenter",
  components: {
    workcenterModel,
  },
  data() {
    return {
      expandedKeys: [],
      btnTitle: "展开",
      option1: [],
      xTables: this.$refs.xTable,
      dialogVisible: false,
      selectRow: null,
      formOptions: [],
      //  TreeCode: "ROOT",
      TreeCode: "",
      title: "",
      activeRow: "",
      loading: true,
      formData: {
        name: "",
      },
      currentkey: "",
      showEdit: false,
      datas: [], // 树形
      defaultProps: {
        children: "children",
        label: "CWC_NAME",
      },
      expandOnClickNode: false,
      tableData: [],
      value: "",
      datas1: [],
      pagObj: {
        currentPage: 1,
        pageSize: 100000,
        totalResult: 0,
      },
      excelData: []
    };
  },
  computed: {
    isCilent() {
      return getCookie("client") ? true : false;
    },
  },
  filters: {},
  created() {
    this.$nextTick(() => {
      // 手动将表格和工具栏进行关联
      this.$refs.xTable.connect(this.$refs.xToolbar1);
      this.rowDrop();
    });
  },
  mounted() {
    this.getTreeList();
  },
  methods: {
    ///DataStruct 0:常规结构
    ///DataStruct 1:树形结构
    saveDragRowData(CurrentId, TargetId, moveType = 'down',DataStruct=0) {
      let moveTypeValue = 10
      if (moveType == 'center') {
        moveTypeValue = 20
      } else {
        moveTypeValue = (moveType == 'down' ? 10 : 0)
      }
    
      let params = {
        CurrentId,
        TargetId,
        Type: moveTypeValue,
        DataStruct,
      }
      ChangeSeq(params).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message({
            message: "拖拽保存成功",
            type: "success",
          });

        } else {
          this.$message({
            message: '拖拽保存失败',
            type: "error",
          });
        }
      });
  
    },
    addSuccess(newRow){
      this.refresh()
      this.tableData.push(newRow)
    },
    updateSuccess(updteRow){
      this.tableData = this.tableData.map(item=>{
            if(item.CID == updteRow.CID){
              item = Object.assign({},item,updteRow)
            }
            return item
        })
    },
    handleUpload() {
      this.$refs["excelRef"].click();
    },
    //上传文件被触发
    onChange(event) {
      this.excelData = []
      // 获取文件对象
      const file = event.target.files[0]
      //   this.filename = file.name
      // 读取文件内容
      this.readerExcel(file);

    },

    //读取本地上传的execl
    readerExcel(file) {
      const fileReader = new FileReader();


      // 以二进制的方式读取表格内容
      fileReader.readAsBinaryString(file);

      // 表格内容读取完成
      fileReader.onload = (event) => {
        try {
          const fileData = event.target.result;
          const workbook = XLSX.read(fileData, {
            type: "binary",
          });

          // 表格是有序列表，因此可以取多个 Sheet，这里取第一个 Sheet
          const wsname = workbook.SheetNames[0];

          // 将表格内容生成 json 数据
          /**** 
              header：1  表示生成二维数组（即一行一行的数据，与在execl中的行列对应）; 
              defval:null 表格空白格给默认值为null（值可任意给）
          ****/
          const sheetJson = XLSX.utils.sheet_to_json(workbook.Sheets[wsname], { header: 1, defval: null });

          // 标准化 JSON 数据
          this.excelDataToJson(sheetJson);
        } catch (e) {
          this.$message.error("导入失败");
          return false;
        }
      };
    },

    // 标准化 导入execl JSON 数据
    excelDataToJson(sheetJson) {

      if (!sheetJson.length) return;
      // console.log(sheetJson);
      // 将表格对应的文字转换为 key
      sheetJson.forEach((item, index) => {
        //导入的execl是前两行是模板名称和模板描述
        if (index > 0 &&item[0]) {
          //将读取的execl数据用字段存储
          this.excelData.push({
            'CWC_NO': item[0],
            'CWC_NAME': item[1],
            'CWC_DESC': item[2],
            'CPARENT_WC_NO': item[3],
            'CIS_LEAF': item[4]||'N',
            'CWC_TYPE_NAME': item[5],
          });

        }

      });
      Import(this.excelData).then(res => {
        if (res.code === 200 && res.data.Success) {
          this.$message.success(res.data.Content)
          this.getTreeList();
        } else {
          this.$message.error(res.data.Content)
        }
      })
      this.$refs["excelRef"].value = ''
    },

    open() {
      var arr = [];

      if (this.btnTitle == "展开") {
        this.btnTitle = "收起";
        this.formOptions.forEach((element) => {
          arr.push(element.CID);
        });
        this.expandedKeys = arr;
        this.datas = this.delDepartTree(this.formOptions);
      } else {
        this.btnTitle = "展开";

        this.expandedKeys = arr;
        this.datas = this.delDepartTree(this.formOptions);
      }
    },
    //请求树形
    getTreeList() {
      var params = {
        condition: this.formData.name,
      };
      WorkGetTree(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          var dd = JSON.parse(JSON.stringify(res.data.Datas));
          this.datas = this.delDepartTree(dd);
          this.datas1 = this.delDepartTree(dd);
          this.formOptions = res.data.Datas;

          var arr = res.data.Datas.filter((item) => item.CPARENT == 0);
          if (arr?.length > 0) {
            this.TreeCode = arr[0].CID;
          }
          // var arr = [];
          // this.formOptions.forEach((element) => {
          //   arr.push(element.CID);
          // });
          // this.expandedKeys = arr;
          this.$nextTick(() => {
            this.$refs.selectTree.setCurrentKey(this.TreeCode);
            this.getChildMenuList(this.TreeCode);
          });
        } else {
          this.$message({
            message: res.message.msg || res.data.Content,
            type: "error",
          });
        }
      });
    },
    //表格
    getChildMenuList() {
      //debugger
      var params = {
        condition: this.formData.name,
        parentid: this.TreeCode,
      };
      WorkGetTree(params).then((res) => {
        if (res.code === 200) {
          this.tableData = res.data.Datas;
          this.loading = false;
        } else {
          this.$message({
            message: res.message.msg || res.data.Content,
            type: "error",
          });
          this.loading = false;
        }
      });
    },

    refresh() {
      const params = {
        condition: this.formData.name,
      };
      Search(params).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.datas = this.delDepartTree(res.data.Datas);
          if(this.formData.name){
            var arr = [];
            res.data.Datas.forEach((element) => {
              arr.push(element.CID);
            });
            this.expandedKeys = arr;
          }
        } else {
          this.$message.error(res.data.Content);
        }
      });
      // this.getChildMenuList();
    },

    //改变状态
    changestatus(row) {
      UpdateWc(row).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message({
            message: "操作成功",
            type: "success",
          });
        } else {
          this.$message({
            message: res.message.msg || res.data.Content,
            type: "error",
          });
        }
      });
    },

    changetree() {
      if (this.formData.name == "") {
        // this.expandedKeys = [];
        this.datas = this.delDepartTree(this.formOptions);
      } else {
        // var arr = this.formOptions.filter(
        //   (item) => item.CWC_NAME.indexOf(this.formData.name) > -1
        // );
        // this.datas = this.delDepartTree(arr);
      }
    },

    // 行拖拽保存
    rowChangeSeven(newRowId, odlRowId, length) {
      Change({
        rid: odlRowId ? odlRowId : 0,
        cid: newRowId ? newRowId : 0,
        type: length,
      }).then((res) => {
        if (res.code === 200 && res.data.Success) {
          this.$message({
            message: "操作成功",
            type: "success",
          });
        } else {
          this.$message({
            message: res.data.Content,
            type: "error",
          });
        }
      });
    },
    // add by andy
    rowDrop() {
      this.$nextTick(() => {
        const xTable = this.$refs.xTable
        this.sortable1 = Sortable.create(xTable.$el.querySelector('.body--wrapper>.vxe-table--body tbody'), {
          handle: '.drag-btn',
          onEnd: (evt) => {

            let { item, newIndex, oldIndex } = evt
            let offsetX = evt.originalEvent.offsetX
            console.log("======= offsetX=====" + evt.originalEvent.offsetX)
            let moveType = ((offsetX > 100) ? 'center' : (newIndex - oldIndex) > 0 ? 'down' : 'up')
            const options = { children: 'children' }
             //debugger
            const targetTrElem = item
            const wrapperElem = targetTrElem.parentNode
            const prevTrElem = targetTrElem.previousElementSibling
            const nextTrElem = targetTrElem.nextElementSibling
            const tableTreeData = xTable.getTableData().fullData
            console.warn("==tree==moveType=====" + moveType, "   offsetX:" + offsetX)
            const selfRow = xTable.getRowNode(targetTrElem).item
            const selfNode = XEUtils.findTree(tableTreeData, row => row === selfRow, options)
            if (moveType == 'up') {
              //debugger
              if (nextTrElem) {
                // 移动到节点
                const nextRow = xTable.getRowNode(nextTrElem).item
                const nextNode = XEUtils.findTree(tableTreeData, row => row === nextRow, options)
                if (XEUtils.findTree(selfRow[options.children], row => nextRow === row, options)) {
                  // 错误的移动
                  const oldTrElem = wrapperElem.children[oldIndex]
                  wrapperElem.insertBefore(targetTrElem, oldTrElem)
                  this.$message({
                    type: 'warning',
                    message: '不允许自己给自己拖动！'
                  });
                  return
                }
                const currRow = selfNode.items.splice(selfNode.index, 1)[0]

                if (xTable.isTreeExpandByRow(nextRow)) {
                  try {
                    // 移动到当前的子节点
                    console.log("TargetId====nextRow.index===CID:" + nextRow.CID)
                    console.log("CurrentId====currRow.index===CID:" + currRow.CID)
                    let CurrentId = currRow.CID
                    let TargetId = nextRow.CID

                   
                    this.saveDragRowData(CurrentId, TargetId, moveType)
                  } catch (error) {

                  }
                  nextRow[options.children].splice(0, 0, currRow)
                } else {
                  try {
                    // // 移动到相邻节点
                    console.log("TargetId====prevNode.index===CID:" + nextNode.item.CID)
                    console.log("CurrentId====selfNode.index===CID:" + selfNode.item.CID)
                    let CurrentId = selfNode.item.CID
                    let TargetId = nextNode.item.CID
                    // 意为拖到最后一行
                    // if(!!!targetTrElem.nextElementSibling){
                    //      TargetId =0
                    // }
                    
                    this.saveDragRowData(CurrentId, TargetId, moveType)
                  } catch (error) {

                  }

                  nextNode.items.splice(nextNode.index + (selfNode.index < nextNode.index ? 0 : 1), 0, currRow)
                  //debugger

                }
              } else {
                try {
                  // 移动到第一行
                  console.log("TargetId====移动到第一行===CID:" + tableTreeData[0].CID)
                  console.log("CurrentId====移动到第一行===CID:" + selfNode.item.CID)
                  let CurrentId = selfNode.item.CID
                  let TargetId = tableTreeData[0].CID
                  // let TargetId =0 // 直接设置为0 
                   this.saveDragRowData(CurrentId, TargetId, moveType)
                } catch (error) {

                }
                const currRow = selfNode.items.splice(selfNode.index, 1)[0]
                //debugger
                tableTreeData.unshift(currRow)
              }
            } else {
              if (prevTrElem) {
                // 移动到节点
                const prevRow = xTable.getRowNode(prevTrElem).item
                const prevNode = XEUtils.findTree(tableTreeData, row => row === prevRow, options)
                if (XEUtils.findTree(selfRow[options.children], row => prevRow === row, options)) {
                  // 错误的移动
                  const oldTrElem = wrapperElem.children[oldIndex]
                  wrapperElem.insertBefore(targetTrElem, oldTrElem)
                  this.$message({
                    type: 'warning',
                    message: '不允许自己给自己拖动！'
                  });
                  return
                }
                const currRow = selfNode.items.splice(selfNode.index, 1)[0]
                if (xTable.isTreeExpandByRow(prevRow)) {
                  try {
                    // 移动到当前的子节点
                    console.log("TargetId====prevRow.index===CID:" + prevRow.CID)
                    console.log("CurrentId====currRow.index===CID:" + currRow.CID)
                    let CurrentId = currRow.CID
                    let TargetId = prevRow.CID
                    this.saveDragRowData(CurrentId, TargetId, moveType)
                  } catch (error) {

                  }
                  prevRow[options.children].splice(0, 0, currRow)
                } else {
                  try {
                    // // 移动到相邻节点
                    console.log("TargetId====prevNode.index===CID:" + prevNode.item.CID)
                    console.log("CurrentId====selfNode.index===CID:" + selfNode.item.CID)
                    let CurrentId = selfNode.item.CID
                    let TargetId = prevNode.item.CID
                    // 意为拖到最后一行
                    // if(!!!targetTrElem.nextElementSibling){
                    //      TargetId =0
                    // }
                    this.saveDragRowData(CurrentId, TargetId, moveType)
                  } catch (error) {

                  }

                  prevNode.items.splice(prevNode.index + (selfNode.index < prevNode.index ? 0 : 1), 0, currRow)
                  //debugger

                }
              } else {
                try {
                  // 移动到第一行
                  console.log("TargetId====移动到第一行===CID:" + tableTreeData[0].CID)
                  console.log("CurrentId====移动到第一行===CID:" + selfNode.item.CID)
                  let CurrentId = selfNode.item.CID
                  let TargetId = tableTreeData[0].CID
                  // let TargetId =0 // 直接设置为0 
                   this.saveDragRowData(CurrentId, TargetId, moveType)
                } catch (error) {

                }
                const currRow = selfNode.items.splice(selfNode.index, 1)[0]

                tableTreeData.unshift(currRow)
              }
            }
            // 如果变动了树层级，需要刷新数据
            xTable.reloadData([...tableTreeData])
          }
        })
      })
    },
    // rowDrop() {
    //   this.$nextTick(() => {
    //     const xTable = this.$refs.xTable;
    //     this.sortable1 = Sortable.create(
    //       xTable.$el.querySelector(".body--wrapper>.vxe-table--body tbody"),
    //       {
    //         handle: ".drag-btn",
    //         onEnd: (evt) => {
    //           let length = newIndex - oldIndex > 0 ? 10 : 0;
    //           const currRow = this.tableData.splice(oldIndex, 1)[0];

    //           this.tableData.splice(newIndex, 0, currRow);

    //           setTimeout(() => {
    //             const oldRow =
    //               newIndex - oldIndex > 0
    //                 ? this.tableData[newIndex + 1]
    //                 : this.tableData[newIndex - 1];
    //             const newRow = this.tableData[newIndex];
    //             this.rowChangeSeven(newRow?.CID, oldRow?.CID, length);
    //           }, 300);
    //         },
    //       }
    //     );
    //   });
    // },

    onSubmit() {
      this.pagObj.currentPage = 1;
    },
    //重置
    reset(row) {
      this.formData.name = "";
      this.getTreeList();
      this.getChildMenuList();
    },

    // 点击树形节点请求右侧列表数据
    nodeClick(data, node, child) {
      this.TreeCode = data.CID;
      this.getChildMenuList(data.CID);
    },

    delDepartTree(list) {
      const treeList = [
        {
          CID: 0,
          CWC_NAME: "全部",
          CPARENT: null,
          children: [],
        },
      ], // 最终要产出的树状数据的数组
        map = {}; // 存储映射关系

      list.forEach((item) => {
        item.children = [];
        map[item.CID] = item;
      });

      // 3. 循环
      list.forEach((item) => {
        // 对于每一个元素来说，先找它的上级
        //    如果能找到，说明它有上级，则要把它添加到上级的children中去
        //    如果找不到，说明它没有上级，直接添加到 treeList
        const parent = map[item.CPARENT];
        if (parent) {
          parent.children.push(item);
        } else {
          treeList[0].children.push(item);
        }
      });
      // 4. 返回出去
      return treeList;
    },

    // 新建
    addProject() {
      this.title = "新建";
      this.$nextTick(() => {
        this.$refs.child.editEvent(false, this.TreeCode);
      });
    },
    // 编辑
    edit(row) {
      this.title = "编辑";
      this.$nextTick(() => {
        this.$refs.child.editEvent(true, row);
      });
    },
    deletes(row) {
      this.dialogVisible = true;
      this.activeRow = row;
    },
    delOk() {
      DeleteWc({ CID: this.activeRow.CID }).then((res) => {
        if (res.code == 200 && res.data.Success) {
          this.$message({
            message: "操作成功",
            type: "success",
          });
          this.refresh()
          this.getChildMenuList();
          this.dialogVisible = false;
        } else {
          this.$message({
            message: res.message.msg || res.data.Content,
            type: "error",
          });
          this.dialogVisible = false;
        }
      });
    },
  },
};
</script>
<style lang="scss">
::-webkit-scrollbar {
  //   width: 20px;          /* 纵向滚动条 宽度 */
  height: 15px !important;
  /* 横向滚动条 高度 */
  // background: pink;   /* 整体背景 */
  //  border-radius: 10px;  /* 整体 圆角 */
}

.workcenter {
  .vxe-table--render-default .vxe-body--column>.vxe-cell {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    line-height: 3;
  }

  .containerCla {
    display: flex;

    .tree_left {
      flex-direction: column;
      background: #fff;

      .departmentCla {
        width: 100%;
        height: 16px;
        font-size: 16px;
        font-weight: 500;
        color: #666666;
        line-height: 16px;
        padding-top: 16px;
        padding-bottom: 16px;
        border-bottom: 1px solid #f1f1f1;
        display: flex;
      }

      padding: 5px 10px 10px 10px;
      margin-right: 10px;
      width: 280px;

      .main-select-el-tree {
        margin-top: 15px;
        height: calc(100vh - 205px);
        overflow-y: auto;
        background: #fff;
      }
    }

    .tree_right {
     // width: 100%;
      padding: 5px 10px 0px 10px;
      background: #fff;

      .toolbarCla {

        // .pinBtnAddCla {
        //   width: 72px;
        //   color: #419EFB;
        //   background: rgba(76,163,250,0.1);
        //   border-radius: 2px;
        //   border: 1px solid #419EFB;
        // }
        // .pinBtnOnCla {
        //   width: 72px;
        //   color: #72C749;
        //   background: rgba(103,194,58,0.1);
        //   border-radius: 2px;
        //   border: 1px solid #72C749;
        // }
        // .pinBtnOffCla {
        //   width: 72px;
        //   height: 32px;
        //   color: #F56C6C;
        //   border-radius: 2px;
        //   border: 1px solid #F56C6C;
        //   background: rgba(245,108,108,0.1);
        //   background-position: 12px center;
        //   background-size: 12px;
        //   background-repeat: no-repeat;
        //   text-align: right;
        // }
        .demo-form-inline {
          background: #fff;
          padding-left: 10px;
          height: 60px;

          .el-form-item {
            margin: 12px;
          }
        }
      }

      .vxe-table--body-wrapper {
        height: calc(100vh - 239px);
      }
    }
  }
}

.workcenter1 {
  .containerCla {
    display: flex;

    .tree_left {
      flex-direction: column;
      background: #fff;

      .departmentCla {
        width: 100%;
        height: 16px;
        font-size: 16px;
        font-weight: 500;
        color: #666666;
        line-height: 16px;
        padding-top: 16px;
        padding-bottom: 16px;
        border-bottom: 1px solid #f1f1f1;
        display: flex;
      }

      padding: 5px 10px 10px 10px;
      margin-right: 10px;
      width: 280px;

      .main-select-el-tree {
        margin-top: 15px;
        height: calc(100vh - 95px);
        overflow-y: auto;
        background: #fff;
      }
    }

    .tree_right {
      width: 100%;
      padding: 5px 10px 0px 10px;
      background: #fff;

      .toolbarCla {

        // .pinBtnAddCla {
        //   width: 72px;
        //   color: #419EFB;
        //   background: rgba(76,163,250,0.1);
        //   border-radius: 2px;
        //   border: 1px solid #419EFB;
        // }
        // .pinBtnOnCla {
        //   width: 72px;
        //   color: #72C749;
        //   background: rgba(103,194,58,0.1);
        //   border-radius: 2px;
        //   border: 1px solid #72C749;
        // }
        // .pinBtnOffCla {
        //   width: 72px;
        //   height: 32px;
        //   color: #F56C6C;
        //   border-radius: 2px;
        //   border: 1px solid #F56C6C;
        //   background: rgba(245,108,108,0.1);
        //   background-position: 12px center;
        //   background-size: 12px;
        //   background-repeat: no-repeat;
        //   text-align: right;
        // }
        .demo-form-inline {
          background: #fff;
          padding-left: 10px;
          height: 60px;

          .el-form-item {
            margin: 12px;
          }
        }
      }

      .vxe-table--body-wrapper {
        height: calc(100vh - 129px);
      }
    }
  }
}
</style>
