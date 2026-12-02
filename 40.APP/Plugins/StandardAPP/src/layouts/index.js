import React from "react";

import Hello from "../pages/index";

import Chart from "../pages/App/Chart";

//角色管理
import Role from "../pages/App/Role";
//用户管理
import User from "../pages/App/User";


/*************************** 设备点检 *********************************/

  //设备点检
  import EquipCheck from "../pages/App/EquipCheck";
  //设备点检录入
  import EquipChecks from "../pages/App/EquipCheck/EquipCheck";
  //设备点检历史记录
  import EquipCheckRecord from "../pages/App/EquipCheck/EquipCheckRecord";
  //设备点检未检原因
  import EquipNoCheck from "../pages/App/EquipCheck/EquipNoCheck";
  //设备点检抽检
  import EquipSampl from "../pages/App/EquipCheck/EquipSampl";
  //设备点检抽检录入
  import EquipSampling from "../pages/App/EquipCheck/EquipSampling";
  //设备点检抽检历史记录
  import EquipSamplingRecord from "../pages/App/EquipCheck/EquipSamplingRecord";

  //待检任务查询
  import PendCheck from "../pages/App/EquipCheck/PendCheck";   
  // 工序点检确认
  import ProcessInspect from "../pages/App/ProcessInspect";  
  // 详情  
  import Update from "../pages/App/ProcessInspect/Update";    
  // 品质点检确认   
  import QualityInspection from "../pages/App/QualityInspection";       
  // 详情
  import Update1 from "../pages/App/QualityInspection/Update";       
/*************************** 设备点检 *********************************/

import Gong from "../pages/App/Gong";

/*************************** 设备点检报表 *********************************/

  //设备点检月度总览
  import EquipCheckReport from "../pages/App/EquipCheckReport";
  //设备点检详细月统计
  import DetailReport from "../pages/App/EquipCheckReport/DetailReport";

/*************************** 设备点检报表 *********************************/

/*************************** 生产记录 *********************************/

  //生产记录
  import WorkSubmit from "../pages/App/WorkSubmit";
  import WorkSubmitWarefire from "../pages/App/WorkSubmit/indexWarefire.js";
  import IndexWarefireUnRememberUser from "../pages/App/WorkSubmit/IndexWarefireUnRememberUser.js";
  import WorkSubmitHY from "../pages/App/WorkSubmit/index1.js";
  //生产记录录入
  import WorkSubmitInput from "../pages/App/WorkSubmit/WorkSubmit";
  import WorkSubmitInputFanying from "../pages/App/WorkSubmit/WorkSubmitFanying";
  import  WorkSubmitInputHY from '../pages/App/WorkSubmit/WorkSubmitHY'
  //生产记录历史页面
  import WorkSubmitRecord from "../pages/App/WorkSubmit/WorkSubmitRecord";
  
  import WSRecord from "../pages/App/WorkSubmit/Record";//生产报工重复提交
  //运丰返印生产记录
  import WarefireFanying from "../pages/App/WorkSubmit/WarefireFanying";

  //批量生产记录
  import BatchWS from "../pages/App/WorkSubmit/BatchWS";
  //批量生产记录录入
  import BatchWSInput from "../pages/App/WorkSubmit/BatchWSInput";

  //生产记录无工单
  import NoTicketsInput from "../pages/App/WorkSubmit/NoTickets";
  import NoTicketsWarefire from "../pages/App/WorkSubmit/NoTicketsWarefire";
  //生产记录无工单历史页面
  import NoTicketsRecord from "../pages/App/WorkSubmit/NoTicketsRecord";

  //检验工序生产记录（FQC、AOI、电测）记录
  import InspectWS from "../pages/App/WorkSubmit/InspectWS";
  //检验工序生产记录（FQC、AOI、电测）记录录入
  import InspectWSInput from "../pages/App/WorkSubmit/InspectWSInput";
  import ProductionRecordEdit from "../pages/App/WorkSubmit/ProductionRecordEdit"
  import ProduceEdit from '../pages/App/WorkSubmit/ProduceEdit'

/*************************** 生产记录 *********************************/


/*************************** 品质首件 *********************************/

  //品质首件
  import FirstMaterial from "../pages/App/FirstMaterial";
  import FirstMaterialWarefire from "../pages/App/FirstMaterial/Warefireindex";
  //品质首件录入
  import FirstMaterialInput from "../pages/App/FirstMaterial/FirstMaterial";
  //品质首件历史页面
  import FirstMaterialRecord from "../pages/App/FirstMaterial/FirstMaterialRecord";
  //品质首件更新
  import UpdateInput from "../pages/App/FirstMaterial/Update";
/*************************** 品质首件 *********************************/


/*************************** 品质首件无工单 *********************************/

  //品质首件无工单
  import FirstMaterialItem from "../pages/App/FirstMaterialItem";
  //品质首件无工单录入
  import FirstMaterialItemInput from "../pages/App/FirstMaterialItem/FirstMaterialItem";
  //品质首件无工单历史页面
  import FirstMaterialItemRecord from "../pages/App/FirstMaterialItem/FirstMaterialRecord";
  //品质首件无工单更新
  import FirstMaterialItemUpdateInput from "../pages/App/FirstMaterialItem/Update";
/*************************** 品质首件 *********************************/


/*************************** 品质巡检无工单 *********************************/

  //品质巡检无工单
  import InspectionItem from "../pages/App/InspectionItem";
  //品质巡检无工单录入
  import InspectionItemInput from "../pages/App/InspectionItem/InspectionItem";
  //品质巡检无工单历史页面
  import InspectionItemRecord from "../pages/App/InspectionItem/InspectionItemRecord.js";
  //品质巡检无工单更新
  import InspectionItemUpdateInput from "../pages/App/InspectionItem/Update";
/*************************** 品质巡检无工单 *********************************/

/*************************** 品质尾检 *********************************/

  //品质尾检
  import TailPieceEntry from "../pages/App/TailPieceEntry";
  //运丰品质尾检
  import TailPieceEntryWarefire from "../pages/App/TailPieceEntry/Warefireindex.js";
  //品质尾检录入
  import TailPieceEntryInput from "../pages/App/TailPieceEntry/TailPieceEntry";
  //品质尾检历史页面
  import TailPieceEntryRecord from "../pages/App/TailPieceEntry/TailPieceEntryRecord";
  //品质尾检更新
  import UpdateInput1 from "../pages/App/TailPieceEntry/Update";
/*************************** 品质尾检 *********************************/

/*************************** 品质巡检 *********************************/

  //品质巡检
  import Inspection from "../pages/App/Inspection";
  import InspectionWarefire from "../pages/App/Inspection/Warefireindex.js";
  //品质巡检录入
  import InspectionInput from "../pages/App/Inspection/Inspection";
  //品质巡检历史页面
  import InspectionRecord from "../pages/App/Inspection/InspectionRecord";
  //品质巡检更新
  import InUpdateInput from "../pages/App/Inspection/Update";

  //IPQC审核
  import IPQCAudit from "../pages/App/IPQCAudit";

  //IPQC统计报表
  import IPQCStatistics from "../pages/App/IPQCStatistics";
  //IPQC巡检合格率
  import IPQCInspectionPassRate from "../pages/App/IPQCInspectionPassRate";
  //IPQC首检合格率
  import IPQCFirstInspectionPassRate from "../pages/App/IPQCFirstInspectionPassRate";

  //品质巡检IPQA
  import IPQA from "../pages/App/IPQA";
  //品质巡检IPQA历史页面
  import IPQARecord from "../pages/App/IPQA/IPQARecord";
  //IPQA录入
  import IPQAEntry from "../pages/App/IPQA/IPQAEntry";
  //IPQA录入
  import IPQAEquipCheck from "../pages/App/IPQA/IPQAEquipCheck";
  // IPQA稽查
  import IPQAInspect from "../pages/App/IPQA/IPQAInspect"; 
  // IPQA稽查历史记录
  import IPQAInspectRecord from "../pages/App/IPQA/IPQAInspectRecord"; 


/*************************** 品质巡检 *********************************/

/*************************** 物理实验室 *********************************/
  //送检提交
  import SendCheckSubmit from "../pages/App/SendCheckSubmit";
  //送检提交历史页面
  import SendCheckRecord from "../pages/App/SendCheckSubmit/Record";
  //物理实验室接收
  import PhysicsLab from "../pages/App/PhysicsLab";
  //物理实验室历史页面
  import PhysicsLabRecord from "../pages/App/PhysicsLab/PhysicsLabRecord";

  //物理实验室送检清单
  import PhyInput from "../pages/App/PhyInput";
  //物理实验室检验录入
  import PhyInputs from "../pages/App/PhyInput/PhyInput";
  //物理实验室检验录入记录
  import PhyInputRecord from "../pages/App/PhyInput/Record";
  // 检验合格率 
  import InspectionRate from "../pages/App/PhyInput/InspectionRate";
  // 工序检验合格率 
  import ProcessInspection from "../pages/App/PhyInput/ProcessInspection";
  // 项目检验 
  import InspectionList from "../pages/App/PhyInput/InspectionList";
  // 项目记录检验
  import InspectionRecords from "../pages/App/PhyInput/InspectionRecords";

/*************************** 物理实验室 *********************************/

/*************************** ESOP文件管理 *********************************/

  //ESOP文件管理
  import ESOP from "../pages/App/ESOP";

/*************************** ESOP文件管理 *********************************/

/*************************** 化学实验室 *********************************/

  import Liquid from "../pages/App/ChemistryLab/Liquid";//药水取样
  import LiquidRecord from "../pages/App/ChemistryLab/LiquidRecord";//药水取样历史页面
  import ChemistryLab from "../pages/App/ChemistryLab";//药水化验  
  import AssayGY from "../pages/App/ChemistryLab/AssayGY";//药水化验(工艺)  
  import ChemistryLabInput from "../pages/App/ChemistryLab/ChemistryLab"; //药水化验录入
  import ChemistryLabRecord from "../pages/App/ChemistryLab/ChemistryLabRecord"; //药水化验历史页面  
  import AssayReceive from "../pages/App/ChemistryLab/AssayReceive"; //化验接收
  import AssayItemReport from "../pages/App/ChemistryLab/AssayItemReport"; //药水趋势走势图 
  import MedicinePassRete from "../pages/App/ChemistryLab/MedicinePassRete"; //药水分析走势图 
  import ChemistryLabGY from "../pages/App/ChemistryLab/ChemistryLabGY"; //药水化验录入(工艺)  
  import PotionAddition from "../pages/App/PotionAddition"; //药水添加确认
  

/*************************** 化学实验室 *********************************/



import OrderSync from "../pages/App/OrderSync"; //工单同步

import Test from "../pages/App/Test";//测试
import Test1 from "../pages/App/Test/Test1";//测试

import DefectMark from "../pages/App/DefectMark";//缺陷打标

import CodeRecord from "../pages/App/CodeRecord";//打码记录

import TemplateConfiguration from "../pages/App/TemplateConfiguration";//首页

//======================设备维修Start==================================
import RepairRequest from "../pages/App/RepairRequest"; //故障报修

import RepairAssign from "../pages/App/RepairAssign";//维修指派
import RepairAssignDetail from "../pages/App/RepairAssign/Detail";//维修指派详情

import RepairWorkBench from "../pages/App/RepairWorkBench";//维修工作台
import RepairWorkBenchDetail from "../pages/App/RepairWorkBench/detail";//维修工作台详情

import RepairWorkBenchWarefire from "../pages/App/RepairWorkBenchWarefire";//维修工作台运丰
import RepairWorkBenchWarefireDetail from "../pages/App/RepairWorkBenchWarefire/detail";//维修工作台详情运丰

import RepairClose from "../pages/App/RepairClose"; //故障关闭
import RepairCloseDetail from "../pages/App/RepairClose/Detail"; //故障关闭详情

import RepairQuery from "../pages/App/RepairQuery";//维修查询
import RepairQueryDetail from "../pages/App/RepairQuery/Detail";//维修查询

import RepairCallback from "../pages/App/RepairCallback";//维修驳回
import RepairCallbackDetail from "../pages/App/RepairCallback/Detail";//维修驳回
//======================设备维修End=====================================
//保养
import EquipmentMaintenance from "../pages/App/EquipmentMaintenance"//获取保养
import EquipmentMaintenanceEquipCheck from "../pages/App/EquipmentMaintenance/EquipCheck"//设备保养录入
import EquipOvertimeMaintenance from "../pages/App/EquipmentMaintenance/EquipOvertimeMaintenance"//设备超时保养
import EquipCheckOvertime from "../pages/App/EquipmentMaintenance/EquipCheckOvertime"//设备超时保养录入
import EquipmentMaintenanceEquipCheckRecord from "../pages/App/EquipmentMaintenance/EquipCheckRecord"//历史记录
import EquipmentMaintenanceEquipNoCheck from '../pages/App/EquipmentMaintenance/EquipNoCheck'//设备保养未保养原因
import EquipmentMaintenancePendCheck from '../pages/App/EquipmentMaintenance/PendCheck' //设备未保养任务查询
import MaintenEquipCheckReport from '../pages/App/MaintenEquipCheckReport' //设备保养报表
import MaintenEquipCheckReportDetails from '../pages/App/MaintenEquipCheckReport/DetailReport'//设备保养报表详情


import EquipmentMaintenance1 from "../pages/App/EquipmentMaintenance1"//获取保养
import EquipmentMaintenanceEquipCheck1 from "../pages/App/EquipmentMaintenance1/EquipCheck"//设备保养录入


//设备保养分组查询
import MaintainReport from "../pages/App/MaintainReport"//设备保养录入


// 华远工单扫描
import HuayuanOrderScan from "../pages/App/HuayuanOrderScan"//工单扫描



import InspectionReport from "../pages/App/InspectionReport"//检验记录报表
import InspectionRecord1 from "../pages/App/InspectionRecord"//检验记录详情


export default function (props) {

  const {
    location: { pathname },
    children,
  } = props;
  switch (location.toString().split("?")[1]) {
    case "/App/Chart":
      return (<Chart />)
    case "/App/TemplateConfiguration":
      return (<TemplateConfiguration />)

    case "/App/Role":
      return (<Role />)
    case "/App/User":
      return (<User />)

      //保养

    case "/App/EquipmentMaintenance":
      return (<EquipmentMaintenance />)

    case "/App/EquipmentMaintenance/EquipCheck":
      return (<EquipmentMaintenanceEquipCheck />)
    case "/App/EquipmentMaintenance/EquipCheckRecord":
      return (<EquipmentMaintenanceEquipCheckRecord />)
    case "/App/EquipmentMaintenance/EquipNoCheck":
      return (<EquipmentMaintenanceEquipNoCheck />)
    case "/App/EquipmentMaintenance/PendCheck":
      return (<EquipmentMaintenancePendCheck />)
    case "/App/EquipOvertimeMaintenance":
      return (<EquipOvertimeMaintenance />)
    case "/App/EquipOvertimeMaintenance/EquipCheckOvertime":
      return (<EquipCheckOvertime />)
    case "/App/MaintenEquipCheckReport":
      return (<MaintenEquipCheckReport />)
    case "/App/MaintenEquipCheckReport/DetailReport":
      return (<MaintenEquipCheckReportDetails />)
        
    case "/App/EquipmentMaintenance1":
      return (<EquipmentMaintenance1 />)
    case "/App/EquipmentMaintenance1/EquipCheck":
      return (<EquipmentMaintenanceEquipCheck1 />)

                
    case "/App/EquipCheck":
      return (<EquipCheck />)
    case "/App/EquipCheck/EquipCheck":
      return (<EquipChecks />)
    case "/App/EquipCheck/EquipCheckRecord":
      return (<EquipCheckRecord />)
    case "/App/EquipCheck/EquipNoCheck":
      return (<EquipNoCheck />)
    case "/App/EquipCheck/EquipSampl":
      return (<EquipSampl />)
    case "/App/EquipCheck/EquipSampling":
      return (<EquipSampling />)
    case "/App/EquipCheck/EquipSamplingRecord":
      return (<EquipSamplingRecord />)
    case "/App/EquipCheckReport":
      return (<EquipCheckReport />)
    case "/App/EquipCheckReport/DetailReport":
      return (<DetailReport />)

    case "/App/EquipCheck/PendCheck":
      return (<PendCheck />)   
    case "/App/ProcessInspect":
      return (<ProcessInspect />)   
    case "/App/ProcessInspect/Update":
      return (<Update />)   
      case "/App/QualityInspection":
        return (<QualityInspection />)    
    case "/App/QualityInspection/Update":
      return (<Update1 />) 

    case "/App/WorkSubmit":
      return (<WorkSubmit />)
    case "/App/WorkSubmitWarefire":
      return (<WorkSubmitWarefire />)
    case "/App/IndexWarefireUnRememberUser":
      return (<IndexWarefireUnRememberUser />)
      case "/App/WorkSubmitHY":
        return (<WorkSubmitHY />)
    case "/App/WorkSubmit/WorkSubmit":
      return (<WorkSubmitInput />)
    case "/App/WorkSubmit/WorkSubmitFanying":
      return (<WorkSubmitInputFanying />)
      case "/App/WorkSubmit/WorkSubmitHY":
        return (<WorkSubmitInputHY />)
    case "/App/WorkSubmit/WorkSubmitRecord":
      return (<WorkSubmitRecord />)

    case "/App/WorkSubmit/BatchWS":
      return (<BatchWS />)
    case "/App/WorkSubmit/BatchWSInput":
      return (<BatchWSInput />)
      //运丰返印生产记录
    case "/App/WorkSubmit/WarefireFanying":
      return (<WarefireFanying />)

    case "/App/WorkSubmit/InspectWS":
      return (<InspectWS />)
    case "/App/WorkSubmit/InspectWSInput":
      return (<InspectWSInput />)
      // 生产记录修改
    case "/App/WorkSubmit/ProductionRecordEdit":
      return (<ProductionRecordEdit />)
    case "/App/WorkSubmit/ProduceEdit":
        return (<ProduceEdit />)
      
    case "/App/WorkSubmit/NoTickets":
      return (<NoTicketsInput />)
      
    case "/App/WorkSubmit/NoTicketsWarefire":
      return (<NoTicketsWarefire/>)
      
    case "/App/WorkSubmit/NoTicketsRecord":
      return (<NoTicketsRecord />)

    case "/App/FirstMaterial":
      return (<FirstMaterial />)
    case "/App/FirstMaterialWarefire":
      return (<FirstMaterialWarefire />)
    case "/App/FirstMaterial/FirstMaterial":
      return (<FirstMaterialInput />)
    case "/App/FirstMaterial/FirstMaterialRecord":
      return (<FirstMaterialRecord />)
    case "/App/FirstMaterial/Update":
      return (<UpdateInput />)

    case "/App/FirstMaterialItem":
      return (<FirstMaterialItem />)
  
    case "/App/FirstMaterialItem/FirstMaterialItem":
      return (<FirstMaterialItemInput />)
    case "/App/FirstMaterialItem/FirstMaterialRecord":
      return (<FirstMaterialItemRecord />)
    case "/App/FirstMaterialItem/Update":
      return (<FirstMaterialItemUpdateInput />)


    case "/App/InspectionItem":
      return (<InspectionItem />) 
    case "/App/InspectionItem/InspectionItem":
      return (<InspectionItemInput />)
    case "/App/InspectionItem/InspectionItemRecord":
      return (<InspectionItemRecord />)
    case "/App/InspectionItem/Update":
      return (<InspectionItemUpdateInput />)



      case "/App/TailPieceEntry":
        return (<TailPieceEntry />)
      case "/App/TailPieceEntryWarefire":
        return (<TailPieceEntryWarefire />)
      case "/App/TailPieceEntry/TailPieceEntry":
        return (<TailPieceEntryInput />)
      case "/App/TailPieceEntry/TailPieceEntryRecord":
        return (<TailPieceEntryRecord />)
      case "/App/TailPieceEntry/Update":
        return (<UpdateInput1 />)
    
    case "/App/Inspection":
      return (<Inspection />)
    case "/App/InspectionWarefire":
      return (<InspectionWarefire />)
    case "/App/Inspection/Inspection":
      return (<InspectionInput />)
    case "/App/Inspection/InspectionRecord":
      return (<InspectionRecord />)
    case "/App/Inspection/Update":
      return (<InUpdateInput />)
      

    case "/App/IPQA":
      return (<IPQA />)
    case "/App/IPQA/IPQARecord":
      return (<IPQARecord />)
    case "/App/IPQA/IPQAInspect":
      return (<IPQAInspect />)
    case "/App/IPQA/IPQAEntry":
      return (<IPQAEntry />)
    case "/App/IPQA/IPQAEquipCheck":
      return (<IPQAEquipCheck />)
    case "/App/IPQA/IPQAInspectRecord":
      return (<IPQAInspectRecord />)

    case "/App/SendCheckSubmit":
      return (<SendCheckSubmit />)
    case "/App/SendCheckSubmit/Record":
      return (<SendCheckRecord />)

    case "/App/PhysicsLab":
      return (<PhysicsLab />)
    case "/App/PhysicsLab/PhysicsLabRecord":
      return (<PhysicsLabRecord />)
    case "/App/PhyInput":
      return (<PhyInput />)
    case "/App/PhyInput/PhyInput":
      return (<PhyInputs />)
    case "/App/PhyInput/Record":
      return (<PhyInputRecord />)
    case "/App/PhyInput/InspectionRate":
      return (<InspectionRate />) 
    
    case "/App/ESOP":
      return (<ESOP />) 

    case "/App/ChemistryLab/Liquid":
      return (<Liquid />)
    case "/App/ChemistryLab/LiquidRecord":
      return (<LiquidRecord />)
    case "/App/ChemistryLab":
      return (<ChemistryLab />)
    case "/App/ChemistryLab/ChemistryLab":
      return (<ChemistryLabInput />)
    case "/App/ChemistryLab/ChemistryLabRecord":
      return (<ChemistryLabRecord />)
    case "/App/IPQCAudit":
      return (<IPQCAudit />) 
    case "/App/IPQCStatistics":
      return (<IPQCStatistics />) 
    case "/App/IPQCInspectionPassRate":
      return (<IPQCInspectionPassRate />) 
    case "/App/IPQCFirstInspectionPassRate":
      return (<IPQCFirstInspectionPassRate />) 
    case "/App/ChemistryLab/AssayReceive":
      return (<AssayReceive/>) 
    case "/App/ChemistryLab/AssayItemReport":
      return (<AssayItemReport/>)  
    case "/App/ChemistryLab/MedicinePassRete":
      return (<MedicinePassRete/>)  
    case "/App/ChemistryLab/ChemistryLabGY":
      return (<ChemistryLabGY/>)    
    case "/App/ChemistryLab/AssayGY":
      return (<AssayGY/>)   
    case "/App/PotionAddition":
      return (<PotionAddition/>)




    case "/App/OrderSync": //工单同步
      return <OrderSync />;
    case "/App/WorkSubmit/Record": //
      return <WSRecord />;

      case "/App/Test": //
      return <Test />;
      case "/App/Test/Test1": //
      return <Test1 />;

      case "/App/DefectMark": //
      return <DefectMark />;
      case "/App/CodeRecord": //
      return <CodeRecord />;
                //==========================设备维修Start==================
    case "/App/RepairRequest":
      return <RepairRequest />;

    case "/App/RepairAssign":
      return <RepairAssign />;
    case "/App/RepairAssign/Detail":
      return <RepairAssignDetail />;

    case "/App/RepairWorkBench":
      return <RepairWorkBench />;
    case "/App/RepairWorkBench/Detail":
      return <RepairWorkBenchDetail />;
    case "/App/RepairWorkBenchWarefire":
      return <RepairWorkBenchWarefire />;
    case "/App/RepairWorkBenchWarefire/Detail":
      return <RepairWorkBenchWarefireDetail />;

    case "/App/RepairClose":
      return <RepairClose />;
    case "/App/RepairClose/Detail":
      return <RepairCloseDetail />;
      case "/App/RepairQuery":
      return <RepairQuery />
    case "/App/RepairQuery/Detail":
      return <RepairQueryDetail />
      case "/App/RepairCallback":
      return <RepairCallback />
    case "/App/RepairCallback/Detail":
      return <RepairCallbackDetail />
  case "/App/HuayuanOrderScan":
      return <HuayuanOrderScan />
  case "/App/InspectionReport":
      return <InspectionReport />
case "/App/Gong":
      return <Gong />
case "/App/PhyInput/ProcessInspection":
      return <ProcessInspection />
case "/App/PhyInput/InspectionList":
      return <InspectionList />
case "/App/PhyInput/InspectionReport":
      return <InspectionReport />
case "/App/InspectionRecord":
      return <InspectionRecord1 />

case "/App/MaintainReport":
      return <MaintainReport />

    //==========================设备维修End======================
  }
  
  return <Hello />;
}
