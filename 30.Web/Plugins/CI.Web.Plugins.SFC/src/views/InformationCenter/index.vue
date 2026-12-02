<template lang="">
    <div :class="isCilent ? 'InformationCenter InformationCenter1' : 'InformationCenter'">     
          <vxe-toolbar class="toolbarCla" ref="xToolbar">
            <template #buttons>
                <div style="margin:auto">
                    <span>流程卡号：</span>
                    <el-input
                            clearable
                            style="width:380px; margin: 0 10px"
                            v-model="orderNo"
                            @keyup.enter.native="onSubmit"
                            placeholder="请输入流程卡号搜索"
                    >
                    <el-button slot="append" icon="el-icon-search"  @click="selectOder"></el-button>
                    </el-input>
                    <vxe-button
                            status="primary"
                            content="查询"
                            icon="el-icon-search"
                            @click="onSubmit"
                            >
                    </vxe-button>
                    <vxe-button 
                            status="info" 
                            content="重置" 
                            @click="reset"  
                            icon="el-icon-refresh-right"
                            >
                    </vxe-button>
                    <vxe-button 
                            content="导出" 
                            v-if="activeName !== 'first'"   
                            icon="el-icon-upload"   
                            @click="exportAllDataEvent"  
                         >
                    </vxe-button>
                </div>

            </template>
          </vxe-toolbar>
           <div class="boxCard">
                <el-tabs type="border-card" @tab-click="handCilck" v-model="activeName" class="boxCard">
                        <el-tab-pane label="基本信息" name="first" v-if="infocenter_basic[0]?.CDIC_VALUE == '1'">
                           <div style="margin-bottom:20px">
                              <div class="cardBasic">
                                    <span>流程卡号：{{basicForm.CMO_LOT}}</span>
                                    <span>工单编号：{{basicForm.CORDER_NO}}</span>
                                    <span>工单日期：{{getTime(basicForm.CORDER_DATETIME)}}</span>
                              </div>
                              <div class="cardBasic">
                                    <span>产品型号：{{basicForm.CITEM_NO}}</span>
                                    <span>数量：{{basicForm.CPLAN_QTY}}</span>
                                    <span>客户编号：{{basicForm.CUSTOMER_CODE}}</span>
                              </div>
                           </div> 
                           
                           <vxe-table border 
                                ref="technologyData" 
                                :data="technologyData"
                                :loading="loadingTechnology"
                                resizable
                                :row-config="{isHover: true, isCurrent:true}"
                                show-overflow
                            >
                            <vxe-column sortable field="FlowIndex" title="排序"  width="80"></vxe-column>
                            <vxe-column sortable field="ProcessID" title="工序编码" width="150"> </vxe-column>
                            <vxe-column sortable field="CPROCESS_NAME" title="工序名称" width="150"></vxe-column>
                            <vxe-column sortable field="Remark" title="备注"></vxe-column>
                        </vxe-table>
                        </el-tab-pane>

                        <el-tab-pane label="ERP过数" name="second" v-if="infocenter_erp_count[0]?.CDIC_VALUE === '1'">
                        </el-tab-pane>
                        <el-tab-pane label="生产记录"  v-if="infocenter_ws[0]?.CDIC_VALUE === '1'">
                             <!-- 表单 -->
                            <vxe-table border ref="xTable1"
                                :export-config="{}"
                                :data="tableData"
                                :loading="loading"
                                show-footer
                                @cell-dblclick="handleTableRow"
                                :footer-method="footerMethod"
                                :edit-config="{trigger: 'click', mode: 'row'}"
                                resizable
                                :row-config="{isHover: true, isCurrent:true}"
                                show-overflow
                              >
                                    <vxe-column sortable 
                                        field="CPROCESS_NO" 
                                        title="工序编码" 
                                        width="110" 
                                        fixed="left">
                                    </vxe-column>
                                    <vxe-column sortable 
                                        field="CPROCESS_NAME" 
                                        title="工序" 
                                        width="100" 
                                        fixed="left">
                                    </vxe-column>
                                    <vxe-column sortable 
                                        field="CPARENT_WC_NAME" 
                                        title="车间" 
                                        width="140" 
                                        fixed="left">
                                    </vxe-column>
                                    <vxe-column sortable 
                                        field="CTEMPLATE_NAME" 
                                        title="模板名称"
                                        width="180" >
                                    </vxe-column>
                                    <vxe-column sortable 
                                        field="CWC_NO" 
                                        title="设备编码" 
                                        width="140">
                                    </vxe-column>
                                    <vxe-column sortable 
                                        field="CWC_NAME" 
                                        title="设备" 
                                        width="140" >
                                    </vxe-column>
                                    <vxe-column sortable 
                                        field="CITEM_NO" 
                                        title="产品型号" 
                                        width="140" >
                                    </vxe-column>
                                    <vxe-column sortable 
                                        field="CSCAN_BARCODE"
                                        title="工单"
                                        width="120" >
                                    </vxe-column>
                                    <vxe-column sortable 
                                        field="CMO_LOT" 
                                        title="流程卡号" 
                                        width="160" >
                                    </vxe-column>
                                    <vxe-column sortable
                                        field="CWORK_NUMBER"
                                        width="90" 
                                        title="数量"
                                        show-overflow
                                        :edit-render="{autofocus: '.vxe-input--inner'}">
                                        <template #edit="{ row }">
                                            <vxe-input 
                                                v-model="row.CWORK_NUMBER"
                                                type="text" 
                                                disabled
                                                @input="updateFooterEvent">
                                            </vxe-input>
                                        </template>
                                    </vxe-column>
                                    <vxe-column sortable
                                        field="CSTART_DISPLAY_NAME"
                                        width="90" 
                                        title="作业员"
                                        show-overflow>
                                    </vxe-column>
                                    <vxe-column sortable
                                        field="CSTART_TIME"
                                        title="录入时间"
                                        show-overflow
                                        width="150" >
                                        <template #default="{row}">
                                            <span>{{getTime(row.CSTART_TIME)}}</span>
                                        </template>
                                    </vxe-column>
                                    <vxe-column sortable 
                                        title="操作" 
                                        show-overflow 
                                        width="180" 
                                        align="center" 
                                        fixed="right">
                                        <template #default="{ row }">
                                            <el-button 
                                                type="text" 
                                                @click="details(row)">项目详情</el-button>
                                            <el-button 
                                                type="text" 
                                                @click="previewImages(row)" class="previewImages" 
                                                :disabled="row.CIS_IMAGES == 'Y' ? false : true">查看图片</el-button>
                                        </template>
                                    </vxe-column>
                            </vxe-table>
                        </el-tab-pane>
                        <el-tab-pane label="品质检验" v-if="infocenter_ipqc[0]?.CDIC_VALUE === '1'">
                            <vxe-table border ref="xTable2" 
                                show-overflow
                                :data="tableData1" 
                                resizable
                                @cell-dblclick="handleTableRow"
                                :row-config="{isHover: true, isCurrent:true}"
                                :export-config="{}"
                                class="mytable-scrollbar"
                                :footer-method="footerMethod"
                                :loading="loading1"
                                show-footer
                              >
                            <vxe-column sortable 
                                field="CINSPECT_TYPE"
                                title="检验类型" 
                                width="100" 
                                fixed="left">        
                                <template #default="{row}">
                                    <span>{{row.CINSPECT_TYPE == 1 ? '首件' : '巡检'}}</span>
                                </template>
                            </vxe-column>
                            <vxe-column sortable 
                                field="CINSPECT_CODE" 
                                title="检验单号" 
                                fixed="left"  
                                width="140" 
                            ></vxe-column>
                            <vxe-column sortable 
                                field="CPROCESS_NAME" 
                                title="工序"  
                                width="100" 
                                fixed="left" 
                            ></vxe-column>
                            <vxe-column sortable
                                field="CSCAN_BARCODE"
                                title="工单编号"
                                width="120"
                                show-overflow
                            ></vxe-column>
                            <vxe-column sortable
                                field="CITEM_NO"
                                title="产品型号"
                                width="150"
                                show-overflow
                            ></vxe-column>

                            <vxe-column sortable
                                field="CTEMPLATE_NAME"
                                title="模板名称"
                                width="180"
                                show-overflow
                            ></vxe-column>

                            <vxe-column sortable
                                field="CMO_LOT"
                                title="流程卡号"
                                width="180"
                                show-overflow
                            ></vxe-column>

                            <vxe-column sortable
                                field="CUSTOMER_CODE"
                                title="客户代码"
                                width="120"
                                show-overflow
                            ></vxe-column>

                            <vxe-column sortable
                                field="CSHIFT"
                                title="班次"
                                width="120"
                                show-overflow
                            ></vxe-column>
                            <vxe-column sortable
                                field="CINSPECT_QTY"
                                title="检查数量"
                                width="120"
                                show-overflow
                            ></vxe-column>
                    
                            <vxe-column sortable 
                                field="CINSPECT_TIME" 
                                title="检验时间" 
                                show-overflow 
                                width="150">
                                <template #default="{ row }">
                                    <span>{{ getTime(row.CINSPECT_TIME) }}</span>
                                </template>
                            </vxe-column>
                            <vxe-column sortable
                                field="CDISPLAY_NAME"
                                title="检验人"
                                width="120"
                                show-overflow
                            ></vxe-column>
                    
                            <vxe-column sortable 
                                title="操作" 
                                show-overflow
                                width="130" 
                                fixed="right">
                                <template #default="{ row }">
                                    <el-button type="text" @click="edit(row)">项目详情</el-button>
                                </template>
                            </vxe-column>
                          </vxe-table>

                        </el-tab-pane>
                        <el-tab-pane label="物理实验室" v-if="infocenter_pl[0]?.CDIC_VALUE === '1'">
                            <vxe-table 
                                border 
                                ref="xTable3" 
                                show-overflow
                                :data="physicsData" 
                                :export-config="{}"
                                :footer-method="footerMethod"
                                :loading="loading3"
                                resizable
                                @cell-dblclick="handleTableRow"
                                :row-config="{isHover: true, isCurrent:true}"
                                show-footer
                            >
                                <vxe-column sortable 
                                    field="CINSPECT_CODE" 
                                    title="检验单号" 
                                    width="120"
                                    fixed="left">
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CINSPECT_CODE}}</span>
                                    </template>
                                </vxe-column>  

                                <vxe-column sortable 
                                    field="CINSPECT_TYPE" 
                                    title="检验类型"  
                                    width="90"
                                    fixed="left">
                                    <template #default="{row}">
                                        <span  :style="{color:row.CRESULT == '2' ? 'red' :''}">{{ row.CINSPECT_TYPE == '1' ? '首件' : (row.CINSPECT_TYPE == '2' ? '巡检' : '')}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CPROCESS_NAME" 
                                    title="工序"
                                    width="100">
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CPROCESS_NAME}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CSCAN_BARCODE" 
                                    title="工单编号"
                                    width="120" >
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CSCAN_BARCODE}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CMO_LOT" 
                                    title="流程卡号"  
                                    width="160" >
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CMO_LOT}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CITEM_NO" 
                                    title="产品型号"   
                                    width="140" >
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CITEM_NO}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CSUBMIT_QTY" 
                                    title="送检数量"   
                                    width="90" >
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CSUBMIT_QTY}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CUNIT" 
                                    title="单位"    
                                    width="90" >
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CUNIT}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CSTATUS" 
                                    title="状态"     
                                    width="90" >
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CSTATUS == 0 ? '待接收' :(row.CSTATUS == 1 ? '待检验' :'已检验')}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CSUBMIT_TIME" 
                                    title="送检时间"    
                                    width="150">
                                    <template #default="{ row }">
                                          <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{ getTime(row.CSUBMIT_TIME) }}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CSUBMIT_USER_NAME" 
                                    title="送检人"     
                                    width="90" >
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CSUBMIT_USER_NAME}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CSUBMIT_REMARK"
                                    title="送检备注"     
                                    width="120">
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CSUBMIT_REMARK}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CINSPECT_TIME" 
                                    title="检验时间"     
                                    width="150">
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{getTime(row.CINSPECT_TIME)}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CINSPECT_USER_NAME" 
                                    title="检验人"     
                                    width="90">
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CINSPECT_USER_NAME}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable  
                                    title="检验结果"     
                                    width="90">
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CRESULT == '1' ? '合格' : (row.CRESULT == '2' ? '不合格' : '')}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CINSPECT_REMARK" 
                                    title="检验备注"     
                                    width="100">
                                    <template #default="{row}">
                                        <span :style="{color:row.CRESULT == '2' ? 'red' :''}">{{row.CINSPECT_REMARK}}</span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    title="操作"     
                                    width="90"
                                    fixed="right">
                                    <template #default="{row}">
                                        <el-button type="text" @click="detailBtn(row)">项目详情</el-button>
                                    </template>
                                </vxe-column>
                            </vxe-table>

                        </el-tab-pane>
                        <el-tab-pane label="化学实验室" v-if="infocenter_assay[0]?.CDIC_VALUE === '1'">
                           <vxe-table border ref="xTable4" 
                                resizable
                                :loading="chemistryLoading"
                                show-overflow
                                resizable
                                :export-config="{}"
                                :row-config="{isHover: true, isCurrent:true}"
                                :data="chemistryData" >
                                <vxe-column sortable 
                                    title="工作中心编码" 
                                    field="CWC_NO" 
                                    width="9%" 
                                    fixed="left">
                                        <template #default="{row}">
                                        <span 
                                        :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CWC_NO}}</span>
                                        </template>
                                </vxe-column>
                                <vxe-column sortable 
                                    field="CWC_NAME" 
                                    title="工作中心名称" 
                                    width="9%" 
                                    fixed="left"> 
                                        <template #default="{row}">
                                         <span 
                                            :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                            {{row.CWC_NAME}}
                                         </span>
                                        </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CMEDICINE_TANK_NO" 
                                    title="药水缸编码" 
                                    width="9%">
                                    <template #default="{row}">
                                        <span 
                                        :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                            {{row.CMEDICINE_TANK_NO}}
                                        </span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CMEDICINE_TANK_NAME" 
                                    title="药水缸名称" 
                                    width="9%">
                                    <template #default="{row}">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CMEDICINE_TANK_NAME}}
                                        </span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CASSAY_TIME" 
                                    title="化验时间" 
                                    width="10%">
                                        <template #default="{row}">
                                            <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">{{ getTime(row.CASSAY_TIME)}}</span>
                                        </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CSHIFT" 
                                    title="化验班次" 
                                    width="7%">
                                    <template #default="{row}">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CSHIFT}}
                                        </span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CASSAY_USER_NAME" 
                                    title="化验员" 
                                    width="7%">
                                        <template #default="{row}">
                                         <span 
                                          :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row. CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                             {{row.CASSAY_USER_NAME}}
                                         </span>
                                        </template>
                                </vxe-column>


                                <vxe-column sortable 
                                    field="CTEMPLATE_ITEM_NAME" 
                                    title="化验项目" 
                                    width="7%">
                                    <template #default="{row}">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CTEMPLATE_ITEM_NAME}}
                                        </span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CINPUT_VALUE" 
                                    title="化验值" 
                                    width="7%">
                                    <template #default="{row}">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CINPUT_VALUE}}
                                        </span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CSTART_VALUE" 
                                    title="始值" 
                                    width="5%">
                                    <template #default="{row}">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CSTART_VALUE}}
                                        </span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable 
                                    field="CEND_VALUE" 
                                    title="终值" 
                                    width="5%">
                                    <template #default="{row}">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CEND_VALUE}}
                                        </span>
                                    </template>
                                </vxe-column>

                                <vxe-column sortable  
                                    title="警示范围" 
                                    width="7%" 
                                    field="CSTANDARD_MIN_VALUE">
                                    <template #default="{ row }">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                            {{row.CALARM_MIN_VALUE}}-{{row.CALARM_MAX_VALUE}}
                                        </span>
                                    </template>
                                </vxe-column>
                                <vxe-column sortable 
                                    field="CALARM_MIN_VALUE" 
                                    title="工艺范围" 
                                    width="7%">
                                    <template #default="{ row }">
                                    <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CSTANDARD_MIN_VALUE}}-{{row.CSTANDARD_MAX_VALUE}}
                                       
                                    </span>
                                </template>
                                </vxe-column>

                                <vxe-column sortable  
                                    title="补加量" 
                                    field="CREPLENISHMENT" 
                                    width="7%">
                                    <template #default="{row}">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CREPLENISHMENT}}
                                        </span>
                                    </template>
                                </vxe-column>
                                <vxe-column sortable 
                                    field="CREMARK" 
                                    title="备注" 
                                    width="7%">
                                    <template #default="{row}">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">
                                        {{row.CREMARK}}
                                        </span>
                                    </template>
                                </vxe-column>
                                <vxe-column sortable 
                                    field="CRESULT" 
                                    title="化验结果" 
                                    width="7%" 
                                    fixed="right">
                                        <template #default="{ row }">
                                        <span :style="{color:emptyValueRows.includes(row.CID) ? 'red' : (row.CINPUT_VALUE < row.CSTANDARD_MIN_VALUE|| row.CINPUT_VALUE > row.CSTANDARD_MAX_VALUE ? 'orange' :'') }">{{row.CRESULT == '0' ? '异常' :(row.CRESULT == '1' ? '正常' : '')}}</span>
                                        </template>
                                </vxe-column>
                            </vxe-table>     

                        </el-tab-pane>
                        <el-tab-pane label="物料追溯" v-if="infocenter_material[0]?.CDIC_VALUE === '1'">
                            <vxe-table
                                ref="xTable5"
                                border
                                align="center"
                                height="600"
                                show-overflow
                                :export-config="{}"
                                resizable
                                :row-config="{isHover: true, isCurrent:true}"
                                :data="materialData"
                            >
                                <vxe-column sortable
                                    align="left"
                                    width="150"
                                    field="CSEQ"
                                    title="时间"
                                    fixed="left"
                                    >
                                    <template #default="{ row }">
                                       <span>{{getTime(row.CDATETIME_CREATED)}}</span>
                                    </template>
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CDISPLAY_NAME"
                                    title="人员"
                                    width="150"
                                    fixed="left"
                                    >
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CACTUAL_CODE"
                                    title="物料编码"   
                                    width="150"           
                                    > 
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CMATERIAL_NAME"
                                    title="物料名称"   
                                    width="150"             
                                    > 
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CSERIAL_NO"
                                    width="150"
                                    title="批次号"
                                    > 
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CVENDOR_NO"
                                    width="150"
                                    title="供应商代码"
                                    > 
                                </vxe-column>
                                <vxe-column sortable 
                                    align="left"
                                    width="150"
                                    field="CSUPPLIER_NAME" 
                                    title="供应商名称"
                                ></vxe-column>

                                <vxe-column sortable
                                    align="left"
                                    field="CPROOF_TYPE"
                                    width="150"
                                    title="类别"
                                    > 
                                    <template #default="{row}">
                                    <span>{{row.CPROOF_TYPE == 'BC' ? '板材' :(row.CPROOF_TYPE == 'PP' ? 'PP' : (row.CPROOF_TYPE == 'YM' ? '油墨' : (row.CPROOF_TYPE == 'GM' ? '干膜' : '')))}}</span>
                                    </template>
                                </vxe-column>
                    
                                <!-- <vxe-column sortable
                                    align="left"
                                    width="120"
                                    field="CRESULT"
                                    title="结果"
                                    >        
                                </vxe-column> -->
                            </vxe-table>

                        </el-tab-pane>
                        <el-tab-pane label="设备点检" v-if="infocenter_pm[0]?.CDIC_VALUE === '1'">
                            <vxe-table 
                                border 
                                ref="xTable6" 
                                :data="deviceData" 
                                :export-config="{}"
                                keep-source
                                @cell-dblclick="handleTableRow"
                                :row-config="{isHover: true, isCurrent:true}"
                                :column-config="{ resizable: true }"
                                :loading="deviceLoading">
                            <vxe-column sortable 
                                title="车间名称" 
                                field="CWC_PROCESS_NAME" 
                                fixed="left" 
                                width="150">
                            </vxe-column>
                                <vxe-column sortable 
                                title="设备编号" 
                                field="CWC_NO" 
                                fixed="left" 
                                width="150">
                            </vxe-column>
                                <vxe-column sortable 
                                field="CWC_NAME" 
                                title="设备名称"  
                                fixed="left"  
                                width="150">
                            </vxe-column>
                            <vxe-column sortable 
                                field="CTEMP_NAME" 
                                title="模板名称"  
                                fixed="left"  
                               >
                            </vxe-column>
                            <vxe-column sortable 
                                field="CTASK_TAG" 
                                title="任务" 
                                width="150">
                            </vxe-column>
                          
                            <vxe-column sortable 
                                field="CEMPOLYEE_NAME" 
                                title="点检人" 
                                width="110">
                            </vxe-column>
                            <vxe-column sortable 
                                field="CTASK_STAND_TIME_S"
                                title="任务有效时间" 
                               >
                                <template #default="{row}">
                                    <span>{{ getTime(row.CTASK_STAND_TIME_S)}}~{{getTime(row.CTASK_STAND_TIME_E)}}</span>
                            </template>
                            </vxe-column>
                            <vxe-column sortable 
                                field="CINSPECTION_TIME" 
                                title="点检时间" 
                                show-overflow 
                                width="200">
                                <template #default="{row}">
                                    <span>{{getTime(row.CINSPECTION_TIME)}}</span>
                                </template>
                            </vxe-column>
                        
                            <vxe-column sortable 
                                title="操作" 
                                show-overflow 
                                fixed="right" 
                                width="80">
                                <template #default="{ row }">
                                    <el-button type="text" @click="detailDevice(row)">详情</el-button>
                                </template>
                            </vxe-column>
                         </vxe-table>
                        </el-tab-pane>
                        <el-tab-pane label="设备保养" v-if="infocenter_maintain[0]?.CDIC_VALUE === '1'">
                        </el-tab-pane>
                        <el-tab-pane label="设备参数" v-if="infocenter_eap_config[0]?.CDIC_VALUE === '1'">
                        </el-tab-pane>
                        <el-tab-pane label="设备报警" v-if="infocenter_eap_alarm[0]?.CDIC_VALUE === '1'">
                        </el-tab-pane>
                        <el-tab-pane label="关键参数" v-if="infocenter_eap[0]?.CDIC_VALUE === '1'">
                            <div style="display:flex;justify-content:space-between">
                                <vxe-table 
                                    border 
                                    style="width:49%"
                                    ref="xTable8" 
                                    :data="tableData6" 
                                    :export-config="{}"
                                    keep-source
                                    @cell-click="handleTableRow6"
                                    :row-config="{isHover: true, isCurrent:true}"
                                    :column-config="{ resizable: true }"
                                    :loading="loading6">
                                    <vxe-column sortable title="工序" field="CPROCESS_NAME" />
                                    <vxe-column sortable title="车间" field="CPARENT_WC_NAME" />
                                    <vxe-column sortable title="设备" field="CWC_NAME" />
                                    <vxe-column sortable title="时间" field="CSTART_TIME" />
                                
                                </vxe-table>


                                <vxe-table 
                                    border 
                                    ref="xTable9" 
                                     style="width:50%"
                                    :data="tableData7" 
                                    :export-config="{}"
                                    keep-source
                                    :row-config="{isHover: true, isCurrent:true}"
                                    :column-config="{ resizable: true }"
                                    :loading7="loading7"
                                    >
                                    <vxe-column sortable title="采集设备" field="CDEVICE_NAME" />
                                    <vxe-column sortable title="测点名称" field="CTAG_NAME" />
                                    <vxe-column sortable title="测点分组" field="CGROUP_NAME" />
                                    <vxe-column sortable title="值" field="CVALUE_STRING" />
                                    <vxe-column sortable title="采集时间" field="CDATETIME_CREATED" />
                                
                                </vxe-table>

                            </div>

                        </el-tab-pane>
                        <el-tab-pane label="包装信息" v-if="infocenter_package[0]?.CDIC_VALUE === '1'">
                            <vxe-table
                                ref="xTable10"
                                border
                                align="center"
                                height="600"
                                show-overflow
                                :export-config="{}"
                                resizable
                                :row-config="{isHover: true, isCurrent:true}"
                                :data="packageData"
                            >
                               
                                <vxe-column sortable
                                    align="left"
                                    field="COUT_BARCODE"
                                    title="外箱条码"
                                    width="150"
                                    fixed="left"
                                    >
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CBARCODE"
                                    title="内箱条码"   
                                    width="150"           
                                    > 
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CMATERIAL_NAME"
                                    title="物料名称"   
                                    width="150"             
                                    > 
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CITEM_NAME"
                                    width="150"
                                    title="产品型号"
                                    > 
                                </vxe-column>
                                <vxe-column sortable
                                    align="left"
                                    field="CQTY"
                                    width="150"
                                    title="数量"
                                    > 
                                </vxe-column>
                                <vxe-column sortable 
                                    align="left"
                                    width="150"
                                    field="CDISPLAY_NAME" 
                                    title="包装人"
                                ></vxe-column>

                              
                    
                                <vxe-column sortable
                                    align="left"
                                    width="120"
                                    field="CDATETIME_CREATED"
                                    title="包装时间"
                                    >      
                                    <template #default="{ row }">
                                        {{getTime(row.CDATETIME_CREATED) }}
                                    </template>  
                                </vxe-column>
                            </vxe-table>

                        </el-tab-pane>

                </el-tabs>
            </div>

            <!-- 生产记录项目详情 -->
            <vxe-modal
                title="生产记录详情"
                v-model="showModal"
                width="700"
               >
                    <template #default>
                        <vxe-table 
                            show-overflow  
                            resizable
                            :row-config="{isHover: true, isCurrent:true}" 
                            height="400" 
                            :data="modalTable">
                        <vxe-column sortable field="CSEQ" width="60" title="排序" >    
                        </vxe-column>
                        <vxe-column sortable  title="项目名称" field="CTEMPLATE_ITEM_NAME">             
                        </vxe-column>
                        <vxe-column sortable title="录入值" field="CINPUT_VALUE">
                        </vxe-column>  
                        </vxe-table>
                    </template>
            </vxe-modal> 
            <!-- 图片弹窗 -->
            <vxe-modal
                    title="查看图片详情"
                    v-model="showImgeModal" 
                    width="1200" 
                    height="550"
                >
                    <template #default>
                        <div style="display:flex;">
                            <el-image
                                style="width: 250px;margin-right:10px;height:200px;"
                                v-for="(item,index) in imageValue"
                                :src="item"
                                :key="index"
                                :preview-src-list="srcList"
                            >
                            </el-image>
                        </div>   
                    </template>
            </vxe-modal>
             <!-- 品质检验详情弹窗 -->
            <vxe-modal
                v-model="showQualityModal"
                v-if="showQualityModal"
                width="600"
                @close="close('form')" >
                <template #title>
                <span>检验记录详情</span>
                </template>
                <template #default>
                <vxe-table
                    ref="xTable2"
                    border
                    align="center"
                    show-overflow
                    keep-source
                    height="500"
                    :loading="loading1"
                    :column-config="{ resizable: true }"
                    :row-config="{ isHover: true}"
                    :data="tableQuality"
                 >
                    <vxe-column sortable
                        align="left"
                        width="80"
                        field="CSEQ"
                        title="排序"
                        fixed="left"
                     >
                        <template #default ="{row}">
                            <span :style="{color: row.CRESULT == 1 ?'' : 'red'}" >{{row.CSEQ}}</span>
                        </template> 
                    </vxe-column>
                    <vxe-column sortable
                        align="left"
                      
                        field="CTEMPLATE_ITEM_NAME"
                        title="项目名称"
                        fixed="left"
                    >
                        <template #default ="{row}">
                           <span :style="{color:row.CRESULT == 1 ?'' : 'red'}" >{{row.CTEMPLATE_ITEM_NAME}}</span>
                        </template>
                    </vxe-column>

                    <vxe-column sortable
                        align="left"
                        width="140"
                        field="CINPUT_VALUE"
                        title="录入值"
                        fixed="right"
                        >  
                        <template #default ="{row}">
                           <span :style="{color: row.CRESULT == 1 ?'' : 'red'}" >{{row.CINPUT_VALUE}}</span>
                        </template>      
                    </vxe-column>

                    <vxe-column sortable
                        align="left"
                        width="90"
                        field="CSTANDARD_MAX_EDIT"
                        title="结果"
                        fixed="right"
                        > 
                        <template #default="{ row }">
                           <span :style="{color: row.CRESULT == 1 ?'' : 'red'}">{{row.CRESULT == '1' ? '合格' : (row.CRESULT == '0' ? '不合格' : '')}}</span>
                       </template>      
                   </vxe-column>
                </vxe-table>
                </template>
            </vxe-modal>
            <!-- 物理实验室详情弹窗 -->
            <vxe-modal
                v-model="showPhysicsModal"
                v-if="showPhysicsModal"
                width="1100"
                @close="close('form')" >
                <template #title>
                <span>项目详情</span>
                </template>
                <template #default>
                <vxe-table
                    ref="xTable2"
                    border
                    align="center"
                    height="600"
                    show-overflow
                    keep-source
                    :column-config="{ resizable: true }"
                    :row-config="{ isHover: true}"
                    :data="tablePhysics"
                >
                    <vxe-column sortable
                    align="left"
                    width="80"
                    field="CSEQ"
                    title="排序"
                    fixed="left"
                    >
                    <template #default ="{row}">
                    <span :style="{color: row.CRESULT == '2' ?'red' : 'green'}" >{{row.CSEQ}}</span>
                    </template> 
                    </vxe-column>
                    <vxe-column sortable
                    align="left"
                    field="CTEMPLATE_ITEM_NAME"
                    title="项目名称"
                    fixed="left"
                    >
                    <template #default ="{row}">
                    <span :style="{color: row.CRESULT == '2' ?'red' : 'green'}" >{{row.CTEMPLATE_ITEM_NAME}}</span>
                    </template>
                    </vxe-column>
                    <vxe-column sortable
                    align="left"
                    field="CTEMPLATE_ITEM_DESC"
                    title="项目描述"
                    fixed="left"
                    > 
                    <template #default ="{row}">
                    <span :style="{color: row.CRESULT == '2' ?'red' : 'green'}" >{{row.CTEMPLATE_ITEM_DESC}}</span>
                    </template>
                    </vxe-column>

                    <vxe-column sortable
                    align="left"
                    field="CPOSITION"
                    title="取样位置"
                    fixed="left"
                    > 
                    <template #default ="{row}">
                    <span :style="{color: row.CRESULT == '2' ?'red' : 'green'}" >{{row.CPOSITION}}</span>
                    </template>
                    </vxe-column>

                    <vxe-column sortable
                    align="left"
                    field="CSUBMIT_REQUEST"
                    title="送检要求"
                    fixed="left"
                    > 
                    <template #default ="{row}">
                    <span :style="{color: row.CRESULT == '2' ?'red' : 'green'}" >{{row.CSUBMIT_REQUEST}}</span>
                    </template>
                    </vxe-column>
        
                    <vxe-column sortable
                    align="left"
                    width="200"
                    field="CINPUT_VALUE"
                    title="录入值"
                    >  
                    <template #default ="{row}">
                    <span :style="{color: row.CRESULT == '2' ?'red' : 'green'}" >{{row.CINPUT_VALUE}}</span>
                    </template>      
                    </vxe-column>
                </vxe-table>
                </template>
            </vxe-modal>
             <!-- 选择流程卡号弹窗 -->
            <vxe-modal 
                v-model="showOderModal" 
                @close="colseDetail" 
                v-if="showOderModal"
                width="1000" 
                title="选择流程卡号">
                <template #default>
                    <vxe-toolbar class="toolbarCla" ref="xToolbar">
                        <template #tools>
                            <el-input
                                size="small"
                                style="width:180px;margin-right:15px"
                                placeholder="请输入客户编码"
                                v-model="customerCode"
                                clearable>
                            </el-input>

                            <el-input
                                size="small"
                                style="width:180px;margin-right:15px"
                                placeholder="请输入关键字"
                                v-model="keyWords"
                                clearable>
                            </el-input>
                            <el-date-picker
                                style="width:40%;margin-right:2%"
                                size="small"
                                value-format="yyyy-MM-dd"
                                v-model="dataValue"
                                type="daterange"
                                align="right"
                            >
                            </el-date-picker> 
                            <el-button 
                                type="primary"
                                size="small"
                                @click="searchBtn">查询</el-button>
                            <el-button 
                                @click="resetBtn" 
                                size="small">重置</el-button>
                        </template>
                    </vxe-toolbar>
                    <vxe-table border 
                        ref="orderData" 
                        :data="orderData"
                        :loading="loadingOrder"
                        resizable
                        height="600"
                        :row-config="{isHover: true, isCurrent:true}"
                        show-overflow
                    >
                        <vxe-column sortable field="CMO_LOT" title="流程卡号" width="200"></vxe-column>
                        <vxe-column sortable field="CORDER_NO" title="工单编号"> </vxe-column>
                        <vxe-column sortable field="CORDER_DATETIME" title="工单日期">
                            <template #default="{row}">
                              <span>{{GetTime(row.CORDER_DATETIME)}}</span>
                            </template>
                        </vxe-column>
                        <vxe-column sortable field="CITEM_NO" title="产品型号" ></vxe-column>
                        <vxe-column sortable field="CPLAN_QTY" title="数量" width="80"></vxe-column>
                        <vxe-column sortable field="CUSTOMER_CODE" title="客户编号" width="100"></vxe-column>
                    </vxe-table>
                    <div style="text-align: right; margin-top: 10px; margin-right: 20px">
                        <vxe-button
                            type="submit"
                            status="primary"
                            @click="submitForm"
                            text-align="right"
                            >确定</vxe-button
                        >
                        <vxe-button 
                            type="reset"
                            @click="cancel"
                            style="text-align: right"
                            >取消</vxe-button
                        >
                    </div>
             </template>
           </vxe-modal>

            <!-- 设备点检详情 -->
            <vxe-modal
                title="设备点检项目详情"
                v-model="showDeviceModal"
                width="1200"
                >   
             <vxe-table 
                border
                show-overflow
                auto-resize 
                height="450" 
                :column-config="{resizable: true}"
                :data="DeviceModalData">
                <vxe-column sortable 
                    type="seq" 
                    title="序号" 
                    width="60"></vxe-column>
                <vxe-column sortable  title="项目名称" >  
                <template #default ="{row}">
                    <span :style="{color: row.CRESULT === 'NG' ?'red' : ''}" >{{row.CITEM_NAME}}</span>
                </template> 
                </vxe-column>
                <vxe-column sortable  title="录入值" >
                <template #default ="{row}">
                    <span :style="{color: row.CRESULT === 'NG' ?'red' : ''}" >{{row.CINPUT_VALUE}}</span>
                </template> 
                </vxe-column>
                <vxe-column sortable title="单位" >
                <template #default ="{row}">
                    <span :style="{color: row.CRESULT === 'NG' ?'red' : ''}" >{{row.CUNIT}}</span>
                </template> 
                </vxe-column>
                <vxe-column sortable title="标准值" >
                <template #default ="{row}">
                    <span :style="{color: row.CRESULT === 'NG' ?'red' : ''}" >{{row.CSTANDARD_VALUE}}</span>
                </template> 
                </vxe-column>
                <vxe-column sortable title="标准值下限" >
                <template #default ="{row}">
                    <span :style="{color: row.CRESULT === 'NG' ?'red' : ''}" >{{row.CALARM_MIN}}</span>
                </template> 
                </vxe-column>
                <vxe-column sortable title="标准值上限" >
                <template #default ="{row}">
                    <span :style="{color: row.CRESULT === 'NG' ?'red' : ''}" >{{row.CALARM_MAX}}</span>
                </template> 
                </vxe-column>
                <vxe-column sortable title="预警值下限" >
                <template #default ="{row}">
                    <span :style="{color: row.CRESULT === 'NG' ?'red' : ''}" >{{row.CWARM_MIN}}</span>
                </template> 
                </vxe-column>
                <vxe-column sortable title="预警值上限" >
                <template #default ="{row}">
                    <span :style="{color: row.CRESULT === 'NG' ?'red' : ''}" >{{row.CWARM_MAX}}</span>
                </template> 
                </vxe-column>

                <vxe-column sortable title="结果">
                <template #default="{row}">
                    <span v-if="row.CRESULT== 'OK'">合格</span>
                    <span v-else-if="row.CRESULT== 'NG'" style="color:red;">不合格</span>
                    <span v-else>不校验</span>
                </template>
                </vxe-column>
                <vxe-column sortable title="录入图片" >
                <template #default ="{row}">
                    <el-button type="text" @click="getImage(row)"> {{row.FileLists.length==0 ? 0 : row.FileLists.length}}张图片</el-button>
                </template> 
                </vxe-column>
             </vxe-table>
      
          </vxe-modal>

          
         </div>
         

     
  </template>
  <script>
  import { 
    GetBasicsInfo,
    GetWsLogItem,
    GetImages,
    GetWsLogByMo,
    GetInspectRecordByMo,
    GetInspectItem,
    GetphysicsByMo,
    GetphysicsItem,
    GetMaterialInfo,
    GetMoDatas,
    GetMIProcessFlowByMo,
    GetAssayLogByMo,
    GetPMByMo,
    GetLogDINFO,
    GetByParentCode,
    GetParameter,
    GetDatas,
    getPackageData

 } from "./Api";
import moment from "moment";
import { getCookie } from "@/util/setStore";
    export default {
        name: "InformationCenter",
        data() {
        return {
            moment,
            orderNo:'', //流程卡号
            basicForm:{},//基本信息
            tableData:[],  //生产记录表单
            loading:false, //生产记录加载状态
            modalTable:[], //详情数据
            imageValue:[], //图片数据
            srcList:[], //图片列表
            markLabel:'', 
            activeName:'first',
            showModal:false, //详情弹窗
            showImgeModal:false , //图片弹窗
            tableData1:[], //品质检验表单
            loading1:false, //品质检验加载状态
            showQualityModal:false, //品质检验弹窗
            tableQuality:[], //品质检验弹窗数据
            loading2:false, //品质检验加载状态
            loading3:false, //物理实验室加载状态
            physicsData:[], //物理实验室表单数据
            showPhysicsModal:false, //物理实验室弹窗
            tablePhysics:[], //物理实验室弹窗
            materialData:[],//物料防错表单数据
            showOderModal:false ,//流程卡号弹窗
            dataValue:[],//默认时间
            keyWords:'', //流程卡号关键字
            loadingOrder:false,//加载状态
            orderData:[], //流程卡号数据
            technologyData:[], //工艺流程表单
            loadingTechnology:false, //工艺流程加载
            chemistryData:[], //化学实验室
            chemistryLoading:false, //化学实验室加载状态
            deviceData:[],//设备点检表单
            deviceLoading:false, //设备点检加载状态
            showDeviceModal:false, //设备点检弹窗
            DeviceModalData:[], //设备点检弹窗数据
            customerCode:'',
            tableData6:[],
            tableData7:[],
            loading6:false,
            loading7:false,
            packageData:[],

            infocenter_basic:[], //基本信息
            infocenter_erp_count:[],//	ERP过数
            infocenter_ws:[],//	生产记录
            infocenter_ipqc:[],//	品质检验
            infocenter_assay:[],//	化学实验室
            infocenter_pl:[],//	物理实验室
            infocenter_material:[],//	物料追溯
            infocenter_pm:[],//	设备点检
            infocenter_eap:[], 
            infocenter_maintain:[],//	设备保养
            infocenter_eap_config:[],//	设备参数
            infocenter_eap_alarm:[],//	设备报警
            infocenter_package:[],
        };
        },
        watch:{
        chemistryData: {
        deep: true,
        handler(newValue) {
            let emptyArr =  newValue.filter(item => {
            // return  item.CINPUT_VALUE < item.CALARM_MIN_VALUE || item.CINPUT_VALUE > item.CALARM_MAX_VALUE
            return  item.CRESULT=='0'
            })
            this.emptyValueRows = emptyArr.map(item => item.CID)
        }

        },
    },
    computed: {
        isCilent() {
        return getCookie("client") ? true : false;
        },
    },
    created() {
       
     
    },
    mounted() {
        this.GetByParentCode()
    },
    methods: {

        GetByParentCode(){
            GetByParentCode({parentCode:'infocenter'}).then(res=>{
                const dataMap = {
                    infocenter_erp_count: [],
                    infocenter_basic: [],
                    infocenter_ws: [],
                    infocenter_ipqc: [],
                    infocenter_assay: [],
                    infocenter_pl: [],
                    infocenter_material: [],
                    infocenter_pm: [],
                    infocenter_maintain: [],
                    infocenter_eap_config: [],
                    infocenter_eap_alarm: [],
                    infocenter_package:[],
                    infocenter_eap:[]
                };

                res.data.Datas.forEach(item => {
                    const code = item.CDIC_CODE;
                    if (dataMap.hasOwnProperty(code)) {
                        dataMap[code].push(item);
                    }
                });

                this.infocenter_erp_count = dataMap['infocenter_erp_count'];
                this.infocenter_basic = dataMap['infocenter_basic'];
                this.infocenter_ws = dataMap['infocenter_ws'];
                this.infocenter_ipqc = dataMap['infocenter_ipqc'];
                this.infocenter_assay = dataMap['infocenter_assay'];
                this.infocenter_pl = dataMap['infocenter_pl'];
                this.infocenter_material = dataMap['infocenter_material'];
                this.infocenter_pm = dataMap['infocenter_pm'];
                this.infocenter_maintain = dataMap['infocenter_maintain'];
                this.infocenter_eap_config = dataMap['infocenter_eap_config'];
                this.infocenter_eap_alarm = dataMap['infocenter_eap_alarm']
                this.infocenter_eap = dataMap['infocenter_eap']
                this.infocenter_package = dataMap['infocenter_package']
                // console.log(this.infocenter_eap_config,this.infocenter_eap_alarm,this.infocenter_erp_count,this.infocenter_eap);
                
            })
        },
        // 选择流程卡号
        selectOder(){
            this.setTimeValue()
            this.showOderModal = true
            this.searchBtn()
        },

        // 确定选择流程卡号
        submitForm(){
            const tempValue = this.$refs.orderData.getCurrentRecord()
            this.orderNo = tempValue.CMO_LOT
            this.showOderModal = false
        },

        // 导出
        exportAllDataEvent(){
            if(this.markLabel == '生产记录'){
                this.$refs.xTable1.exportData({
                    filename: '生产记录',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.tableData})
            } else if (this.markLabel == '品质检验'){
                this.$refs.xTable2.exportData({
                    filename: '品质检验',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.tableData1})
            } else if (this.markLabel == '物理实验室') {
                this.$refs.xTable3.exportData({
                    filename: '物理实验室',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.physicsData})
            }else if(this.markLabel == '化学实验室') {
                this.$refs.xTable4.exportData({
                    filename: '化学实验室',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.chemistryData})
            }else if(this.markLabel == '物料追溯'){
                this.$refs.xTable5.exportData({
                    filename: '物料追溯',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.materialData})
            } else if(this.markLabel == '设备点检'){
                GetPMByMo({condition:this.orderNo}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    res.data.Datas.forEach(item=>{
                        if(item.CTASK_STAND_TIME_S !== null){
                        item.CTASK_STAND_TIME_S = `${this.getTime(item.CTASK_STAND_TIME_S)}~${this.getTime(item.CTASK_STAND_TIME_E)}`
                        }
                        if(item.CINSPECTION_TIME !==null){
                            item.CINSPECTION_TIME = this.getTime(item.CINSPECTION_TIME)
                        }
                    })
                    this.$refs.xTable6.exportData({
                        filename: '设备点检',
                        type: 'xlsx',
                        isHeader: true,
                        isFooter: true,
                        data: res.data.Datas})
                }
                }) 
                
            } else if(this.markLabel == '关键参数') {
                this.$refs.xTable8.exportData({
                    filename: '关键参数',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.tableData6})
            }else if(this.markLabel == '包装信息') {
                this.$refs.xTable8.exportData({
                    filename: '包装信息',
                    type: 'xlsx',
                    isHeader: true,
                    isFooter: true,
                    data: this.packageData})
            }
        },

        // 默认时间设置
        setTimeValue() { 
            let timeDate = new Date();
            let Y = timeDate.getFullYear();
            let H = timeDate.getHours();
            let M = timeDate.getMonth() + 1;
            let D = timeDate.getDate(); 
            M = M < 10 ? "0" + M : M;
            D = D < 10 ? "0" + D : D;  
            this.dataValue[0] = moment(`${Y}-${M}-${D}`).subtract(30, 'days').format('yyyy-MM-DD')
            this.dataValue[1] = `${Y}-${M }-${D}`
        },

        // 流程卡号查询
        searchBtn(){
            let params = {
                customerCode:this.customerCode,
                condition:this.keyWords,
                startDt:this.dataValue[0],
                endDt:this.dataValue[1]
            }
            GetMoDatas(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.orderData = res.data.Datas
                }else{
                    this.$message.error(res.data.Content)
                }
            })
        }, 

        // 设备点检
        GetPMByMo(){
            this.deviceLoading = true
            GetPMByMo({condition:this.orderNo}).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.deviceData = res.data.Datas
                this.deviceLoading = false
            }else {
                this.$message.error(res.data.Content)
            }
            this.deviceLoading = false
            }) 
        },

        // 包装信息
        getPackageData(){
            getPackageData({condition:this.orderNo}).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.packageData = res.data.Datas
                if (res.data.Datas.length === 0) {
                   this.$message.error('暂无数据')
                }
            }else {
                this.$message.error(res.data.Content)
            }
            }) 
        },


        // 关键参数
        GetParameterFn(){
            this.loading6 = true
            GetParameter({condition:this.orderNo}).then(res=>{
            if(res.code == 200 && res.data.Success){
                this.tableData6 = res.data.Datas
                this.loading6 = false
            }else {
                this.$message.error(res.data.Content)
            }
            this.loading6 = false
            }) 
        },

        handleTableRow6({row}){
            this.loading7 = true
            let params = {
                wcId:row.CWC_ID,
                dateTime:row.CSTART_TIME
            }
            GetDatas(params).then(res=>{
                if(res.code == 200 && res.data.Success){
                    if (res.data.Datas.length === 0) {
                        this.$message.info('暂无数据')
                    }
                    this.tableData7 = res.data.Datas
                    this.loading7 = false
                }else {
                    this.$message.error(res.data.Content)
                }
                this.loading7 = false
            })
        },
        
        // 设备点检详情
        detailDevice(row){
            this.showDeviceModal = true
            GetLogDINFO(row.CID).then(res=>{
                if(res.code == 200 && res.data.Success) {
                    this.DeviceModalData = res.data.Datas
                }
            })
        },

        // 设备点检图片
        getImage(row){
            this.showImgeModal= true
            this.imageValue = row.FileLists.map(item=>{
            return item.CFILE_BASE64
            })
        },

        // 化学实验室
        GetAssayLogByMo(){
            this.chemistryLoading = true
            GetAssayLogByMo({condition:this.orderNo}).then(res=>{
                if(res.code == 200 && res.data.Success){
                this.chemistryData = res.data.Datas
                this.chemistryLoading = false
                }else{
                    this.$message.error(res.data.Content)
                }
            })
        },

        // 重置
        resetBtn(){
            this.customerCode = ''
            this.keyWords = ''
            this.$set(this.dataValue)
            this.setTimeValue()
            this.searchBtn()
        },
        // 取消弹窗
        cancel(){
            this.showOderModal = false
        },
        colseDetail(){
            this.showOderModal = false
        },
        // 物料防错表单数据
        GetMaterialInfo(){
            GetMaterialInfo({condition:this.orderNo}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.materialData = res.data.Datas
                } else {
                    this.$message.error(res.data.Content || res.message.msg) 
                }
            })
            },
        // 物理实验室表单数据
        GetphysicsByMo(){
            GetphysicsByMo({condition:this.orderNo}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.physicsData = res.data.Datas
                } else {
                    this.$message.error(res.data.Content || res.message.msg) 
                }
            })
        },

        close(){
            this.showQualityModal = false
        },

        // 品质检验详情
        edit(row) {  
            this.loading2 = true
            this.showQualityModal = true;
            console.log(row.CID);
            GetInspectItem(row.CID).then(res=>{
            if(res.code == 200 && res.data.Success){
                console.log(res);
                this.tableQuality = res.data.Datas
                this.loading2 = false
            } else {
                this.$message.error(res.data.Content)
            }
            })
        },
        // 品质检验列表
        GetInspectRecordByMo(){
            this.loading1 = true
            GetInspectRecordByMo({condition:this.orderNo}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData1 = res.data.Datas
                    this.loading1 = false
                } else {
                    this.$message.error(res.data.Content || res.message.msg) 
                }
                this.loading1 = false
            })
        },
        handCilck(tab){
            this.markLabel = tab.label 
            if(this.orderNo == '') return
            if(tab.label == '基本信息'){
                this.GetBasicsInfo()
                this.GetMIProcessFlowByMo()
                return
            }
            if(tab.label == '生产记录'){
                this.GetWsLogByMo()  
                return
            }
            if(tab.label == '品质检验'){
                this.GetInspectRecordByMo()    
            }
            if(tab.label == '物理实验室'){
                this.GetphysicsByMo()
            }
            if(tab.label == '物料追溯'){
                this.GetMaterialInfo()
            }
            if(tab.label == '化学实验室'){
                this.GetAssayLogByMo()
            }
            if(tab.label == '设备点检'){
                this.GetPMByMo()
            }
            if(tab.label == '关键参数'){
                this.GetParameterFn()
            }if(tab.label == '包装信息'){
                this.getPackageData()
            }  
        },
        //   获取生产记录
        GetWsLogByMo(){
            GetWsLogByMo({condition:this.orderNo}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.tableData = res.data.Datas
                } else {
                    this.$message.error(res.data.Content || res.message.msg)
                }
            })
        },

        
        // 生产记录点击一整行显示弹窗
        handleTableRow({row,column}){ 
                if(this.markLabel == '品质检验'){
                this.edit(row) 
                }
                if(this.markLabel == '生产记录'){
                    this.details(row)
                }
                if(this.markLabel == '物理实验室'){
                    this.detailBtn(row)
                }    
                if(this.markLabel == '设备点检'){
                this.detailDevice(row)
                }          
          },

        // 物理实验室详情
            detailBtn(row){
                this.showPhysicsModal = true
                GetphysicsItem(row.CID).then(res=>{
                    if(res.code == 200 && res.data.Success){
                        this.tablePhysics = res.data.Datas
                    } else {
                        this.$message.error(res.data.Content)
                    }
                })
            },


        // 重置
        reset(){
            this.orderNo = ''
            this.basicForm = {}
            this.tableData = []
            this.tableData1 = []
            this.physicsData = []
            this.materialData = []
            this.technologyData = []
            this.tableData6 = []
            this.tableData7 = []
            this.packageData = []
        },

        // 基本信息
        GetBasicsInfo(){
            GetBasicsInfo({condition:this.orderNo}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.basicForm = res.data.Datas
                } else {
                    this.$message.error(res.data.Content || res.message.msg)
                }
            })
        },

        // 工艺流程
        GetMIProcessFlowByMo(){
            this.loadingTechnology = true
            GetMIProcessFlowByMo({condition:this.orderNo}).then(res=>{
                if(res.code == 200 && res.data.Success){
                    this.technologyData = res.data.Datas
                    this.loadingTechnology = false
                } else {
                    this.$message.error(res.data.Content || res.message.msg)
                } 
            })  
        },

        //查询
        onSubmit() {
            if(this.orderNo == ''){
                this.$message.error('请先输入流程卡号')
                return
            }
            if(this.activeName == 'first' || this.markLabel == '基本信息'){
                this.GetBasicsInfo()
                this.GetMIProcessFlowByMo()
            }
            if(this.markLabel == '生产记录'){
                 this.GetWsLogByMo()  
            }
            if(this.markLabel == '品质检验'){
                this.GetInspectRecordByMo()
            }
            if(this.markLabel == '物理实验室') {
                this.GetphysicsByMo()
            }     
            if(this.markLabel == '物料追溯'){
                this.GetMaterialInfo()
            }   
            if(this.markLabel == '设备点检'){
                this.GetPMByMo()
            }   
            if(this.markLabel == '关键参数'){
                this.GetParameterFn()
            }   
            if(this.markLabel == '包装信息'){
                this.getPackageData()
            }   
        },

        // 查看图片
        previewImages(row){
            this.showImgeModal = true
            GetImages(row.CID).then(res=>{
            if(res.code == 200 && res.data.Success){
            this.imageValue = res.data.Datas.map(item => {
                return item.CIMAGE_CONTENT
            })
            this.srcList = res.data.Datas.map(item => {
                return item.CIMAGE_CONTENT
            })
            }
            })
        },

        // 项目详情 
        details(row) {
            this.showModal = true
            GetWsLogItem(row.CID).then(res=>{     
            if(res.code==200 && res.data.Success) {
                this.modalTable = res.data.Datas
                const red = this.modalTable.map(item=>{
                return item.CRESULT})
            } else {
                this.$message.error(res.data.Content)
            }
            })
        },

        // 表尾求和
        footerMethod ({ columns, data }) {
            return [
            columns.map((column, columnIndex) => {
                if (columnIndex === 0) {
                return '和值'
                }
                if (['CWORK_NUMBER','CSUBMIT_QTY','CINSPECT_QTY'].includes(column.property)) {
                return this.sumNum(data, column.property)
                }
                return null
            })
            ]
        },

        sumNum (list, field) {
              let count = 0
              list.forEach(item => {
                count += Number(item[field])
              })
              return count
        },

         // 时间格式化
         GetTime(date) {
              if (date == null) {
                return;
              }
              let dateString = new Date(date);
              let Y = dateString.getFullYear()
              let M = (dateString.getMonth() + 1) < '10' ? '0'+ (dateString.getMonth () + 1) : (dateString.getMonth() + 1)
              let D = dateString.getDate() < '10' ? '0' + dateString.getDate() : dateString.getDate()
             
              let FormattedDateTime = Y + "-" + M + "-" + D 
              return FormattedDateTime;
        },


        // 时间格式化
        getTime(date) {
          if (date == null) {
            return;
          }
          let dateString = new Date(date);
          let Y = dateString.getFullYear()
          let M = (dateString.getMonth() + 1) < '10' ? '0'+ (dateString.getMonth () + 1) : (dateString.getMonth() + 1)
          let D = dateString.getDate() < '10' ? '0' + dateString.getDate() : dateString.getDate()
          let H = dateString.getHours() < '10' ? '0' + dateString.getHours() : dateString.getHours()
          let min = dateString.getMinutes() < '10' ? '0' + dateString.getMinutes() : dateString.getMinutes()
          let S = dateString.getSeconds() < '10' ? '0' + dateString.getSeconds() : dateString.getSeconds()
          let FormattedDateTime = Y + "-" + M + "-" + D +" " + H + ":" + min + ":" + S
          return FormattedDateTime;
        },
      },
  };
  </script>
  <style lang="scss">
  .InformationCenter {
   
    height: calc(100vh - 115px);
    padding: 5px 10px 0px 10px;
    .boxCard {
         //用表格高度去撑起
    .vxe-table--body-wrapper {
      height: calc(100vh - 400px) !important;
    }
        // width: 1000px;
        height: calc(100vh - 200px);
        margin: 15px 0;
        .cardBasic {
            display: flex;
            margin: 10px;
            padding: 0 20px;
            justify-content: space-between;
        }
        .cardBasic span {
            width: 300px;
        }
    }
    background: #fff;
  }

  .InformationCenter1{
      height: calc(100vh - 29px);
          //用表格高度去撑起
     .vxe-table--body-wrapper {
      height: calc(100vh - 245px);
    }
}
  </style>