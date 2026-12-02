<template>
  <div :class="isCilent?'defects defects1':'defects'">
    <vxe-toolbar>
      <template #buttons>
        <span style="color: #333; font-size: 16px">条码扫描:&nbsp;</span>
        <el-input
       
          size="small"
          style="width: 26%; margin-top: 4px"
          v-model="formData.name"
          @keyup.enter.native="onSubmit"
          placeholder="请输入条码"
        ></el-input>
      </template>
      <!-- <template #tools>
        <span style="color: #333; font-size: 12px">关键词</span>
        <el-input
          class="searchInput"
          size="mini"
          style="width: 180px; margin-top: 4px"
          v-model="formData.name"
          @keyup.enter.native="onSubmit"
          placeholder="请输入简称或全称"
        ></el-input>
        <el-button
        type="primary"
          title="查询"
          size="mini"
          icon="el-icon-search"
          @click="onSubmit"
          >{{
        }}</el-button>
        <el-button
        type="primary"
          title="重置"
          size="mini"
          icon="el-icon-refresh-right"
          @click="reset"
        ></el-button>
      </template> -->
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
      <vxe-column type="seq" width="55" fixed="left" title="坐标"></vxe-column>
      <vxe-column
      :key="item.name"
             v-for="(item,index) in columnList"
        field=""
        :title="item"
      >
    <template #default="{row,rowIndex}">
    
      <el-tooltip v-if="getChild(index+1,rowIndex+1)!==''" class="item" effect="dark" :content="getChild(index+1,rowIndex+1)" placement="top-start">
      <div  :class="getChild(index+1,rowIndex+1)==''?'full':'remarks1'">{{  getChild(index+1,rowIndex+1) }}</div>
   
    </el-tooltip>
    <div v-else  :class="getChild(index+1,rowIndex+1)==''?'full':'remarks1'">{{  getChild(index+1,rowIndex+1) }}</div>
   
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
    
      <vxe-column
      
        field="Row"
        title="X坐标"
      >
    <template #default="{row}">
      <span>{{ row.Row }}</span>
    </template>
    
    </vxe-column>
    <vxe-column
      
      field="Col"
      title="Y坐标"
    >
  <template #default="{row}">
    <span>{{  row.Col}}</span>
  </template>
  
  </vxe-column> <vxe-column
      
      field="NG"
      title="不良类型"
    >
  <template #default="{row}">
    <span>{{  row.NG}}</span>
  </template>
  
  </vxe-column>
    </vxe-table>

  </el-tab-pane>

</el-tabs>
    
   

 
  </div>
</template>

<script>
import { GetDefectByScanBarcode } from "./Api";
import { getCookie } from '@/util/setStore'
import {
  AppGetAll,
  addApp,
  UpdateApp,
  DeleteApp,
  UpdateVersionFile,
} from "./Api";
import BMF from "browser-md5-file";
import { mapGetters } from "vuex";
export default {
  name: "defects",

  data() {
    return {
      loading:false,
      tableData:[
    
    ],
      formData:{
name:''
      },
     columnList:[],
     dataList:[]
    };
  },

  computed: {
    ...mapGetters(["userInfo"]),
   
     isCilent(){
      return getCookie('client')?true:false
     }
  
  },
  methods: {
    getChild(x,y){
     
let text=''
   var arr= this.dataList.filter(element=>element.Col==x&&element.Row==y) 
   console.log(arr);
   if(arr&&arr.length>0){
    text=arr[0].NG||null
   }
      return text
    },
    getList(){
      this.dataList=[]
      this.columnList=[]
      this.tableData=[]
      const params={
        ScanBarcode:this.formData.name
      }
      GetDefectByScanBarcode(params).then(res=>{

        if(res.code===200&&res.data.Success){
       
          this.dataList=res.data.Datas.Units;
         for (let index = 0; index < res.data.Datas.Y; index++) {
          this.columnList.push(index+1)
        
        
         }
            
         for (let index = 0; index < res.data.Datas.X; index++) {
      
          this.tableData.push({})
     
      }
        
        }else{
          this.$message.error(res.data?.Content||'服务器出错')
        }
      })
    },
    onSubmit(){
     this.getList()
    }
  },
  mounted() {
   // this.getList()
  },
};
</script>
<style lang="scss">
.defects {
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
  .full{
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
  .dialogContent {
    display: flex;
    height: 28px;
    justify-content: flex-start;
    align-items: center;
  }
}
.defects1{
  .vxe-table--body-wrapper {
    height: calc(100vh - 165px);
  }
}
</style>
