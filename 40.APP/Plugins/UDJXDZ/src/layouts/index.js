import React from "react";
//所有报错指向这个路由
import Hello from "../pages/HelloWorld";

import PersonnelManagement from "../pages/App/PersonnelManagement"; // 上料防错

import ProductRepair from "../pages/App/ProductRepair"; //产品维修
import BatchRepair from "../pages/App/ProductRepair/BatchRepair"; //批量产品维修

//======================设备维修Start==================================
import RepairRequest from "../pages/App/RepairRequest"; //故障报修

import RepairAssign from "../pages/App/RepairAssign"; //维修指派
import RepairAssignDetail from "../pages/App/RepairAssign/Detail"; //维修指派详情
import RepairAssignDetail2 from "../pages/App/RepairAssign/Detail2"; //维修交接详情

import RepairWorkHandOver from "../pages/App/RepairWorkHandOver"; //交接查询工作台

import RepairWorkBench from "../pages/App/RepairWorkBench"; //维修工作台
import RepairWorkBenchDetail from "../pages/App/RepairWorkBench/detail"; //维修工作台详情
import MyRepairWork from "../pages/App/MyRepairWork"; //维修工作台
import MyRepairWorkDetail from "../pages/App/MyRepairWork/detail"; //维修工作台详情
import PreparationConfirm from "../pages/App/PreparationConfirm"; //备料确认

import RepairClose from "../pages/App/RepairClose"; //故障关闭
import RepairCloseDetail from "../pages/App/RepairClose/Detail"; //故障关闭详情

import RepairQuery from "../pages/App/RepairQuery"; //维修查询
import RepairQueryDetail from "../pages/App/RepairQuery/Detail"; //维修查询
//======================设备维修End=====================================

/*************************** 设备点检 *********************************/

//设备点检
import EquipCheck from "../pages/App/EquipCheck";
//设备点检录入
import EquipChecks from "../pages/App/EquipCheck/EquipCheck";
//设备点检历史记
import EquipCheckRecord from "../pages/App/EquipCheck/EquipCheckRecord";
//设备点检未检原因
import EquipNoCheck from "../pages/App/EquipCheck/EquipNoCheck";
//设备开线
import DeviceOpen from "../pages/App/EquipCheck/DeviceOpen";

//设备点检抽检
import EquipSampl from "../pages/App/EquipCheck/EquipSampl";
//设备点检抽检录入
import EquipSampling from "../pages/App/EquipCheck/EquipSampling";
//设备点检抽检历史记录
import EquipSamplingRecord from "../pages/App/EquipCheck/EquipSamplingRecord";

//待检任务查询
import PendCheck from "../pages/App/EquipCheck/PendCheck";
/*************************** 设备点检 *********************************/

/*************************** 生产记录 *********************************/

//生产记录
import WorkSubmit from "../pages/App/WorkSubmit";
import WorkSubmitNew from "../pages/App/WorkSubmitNew";
import WorkSubmitHY from "../pages/App/WorkSubmit/index1.js";
//生产记录录入
import WorkSubmitInput from "../pages/App/WorkSubmit/WorkSubmit";
import WorkSubmitInputHY from "../pages/App/WorkSubmit/WorkSubmitHY";
//生产记录历史页面
import WorkSubmitRecord from "../pages/App/WorkSubmit/WorkSubmitRecord";

import WSRecord from "../pages/App/WorkSubmit/Record"; //生产报工重复提交

//批量生产记录
import BatchWS from "../pages/App/WorkSubmit/BatchWS";
//批量生产记录录入
import BatchWSInput from "../pages/App/WorkSubmit/BatchWSInput";

//生产记录无工单
import NoTicketsInput from "../pages/App/WorkSubmit/NoTickets";
//生产记录无工单历史页面
import NoTicketsRecord from "../pages/App/WorkSubmit/NoTicketsRecord";

//检验工序生产记录（FQC、AOI、电测）记录
import InspectWS from "../pages/App/WorkSubmit/InspectWS";
//检验工序生产记录（FQC、AOI、电测）记录录入
import InspectWSInput from "../pages/App/WorkSubmit/InspectWSInput";
import ProductionRecordEdit from "../pages/App/WorkSubmit/ProductionRecordEdit";
import ProduceEdit from "../pages/App/WorkSubmit/ProduceEdit";

/*************************** 生产记录 *********************************/

/*************************** 品质首件 *********************************/

// //品质首件
import FirstCheckSecondCheck from "../pages/App/FirstCheckSecondCheck";
//品质首件录入
import FirstMaterialInput1 from "../pages/App/FirstCheckSecondCheck/FirstMaterial";
//品质首件历史页面
import FirstMaterialRecord1 from "../pages/App/FirstCheckSecondCheck/FirstMaterialRecord";
//品质首件更新
import UpdateInput1 from "../pages/App/FirstCheckSecondCheck/Update";
// /*************************** 品质首件 *********************************/

/*************************** 品质首件 *********************************/

//品质首件
import FirstMaterial from "../pages/App/FirstMaterial";
import FirstMaterialWarefire from "../pages/App/FirstMaterial/Warefireindex.js";
//品质首件录入
import FirstMaterialInput from "../pages/App/FirstMaterial/FirstMaterial";
//品质首件历史页面
import FirstMaterialRecord from "../pages/App/FirstMaterial/FirstMaterialRecord";
//品质首件更新
import UpdateInput from "../pages/App/FirstMaterial/Update";
/*************************** 品质首件 *********************************/

/*************************** 品质巡检 *********************************/

//品质巡检
import Inspection from "../pages/App/Inspection";
//品质巡检录入
import InspectionInput from "../pages/App/Inspection/Inspection";
//品质巡检历史页面
import InspectionRecord from "../pages/App/Inspection/InspectionRecord";
//品质巡检更新
import InUpdateInput from "../pages/App/Inspection/Update";

/*************************** 品质巡检 *********************************/

import InspectionReport from "../pages/App/InspectionReport"; //检验记录报表
import IPQCFirstInspectionPassRate from "../pages/App/IPQCFirstInspectionPassRate"; //IPQC售价合格率
import IPQCInspectionPassRate from "../pages/App/IPQCInspectionPassRate"; //IPQC巡检合格率
import IPQCStatistics from "../pages/App/IPQCStatistics"; //IPQC统计报表
import IPQCRetest from "../pages/App/IPQCRetest"; //检验记录报表

/*************************** 不合格品 *********************************/
import Application from "../pages/App/UnacceptedProduct/Application"; //不合格品申请
import ApplicationList from "../pages/App/UnacceptedProduct/ApplicationList"; //不合格品申请列表
import Query from "../pages/App/UnacceptedProduct/Query"; //不合格品查询
import Query3 from "../pages/App/UnacceptedProduct/Query2"; //不合格品处理查询
import ApprovalList from "../pages/App/UnacceptedProduct/ApprovalList"; //不合格品审批列表
import Particulars from "../pages/App/UnacceptedProduct/Particulars"; //查看详情
import Particulars2 from "../pages/App/UnacceptedProduct/Particulars2"; //查看详情
import ExamineApprove from "../pages/App/UnacceptedProduct/ExamineApprove"; //审批详情
import FlowInformation from "../pages/App/UnacceptedProduct/FlowInformation"; //流转信息
import FlowInformation2 from "../pages/App/UnacceptedProduct/QualityInspection"; //品质点检确认
/*************************** 不合格品 *********************************/
import TestFixtureApplicationForm from "../pages/App/TestFixtureApplicationForm/Application";
import TestFixtureApplicationMyPending from "../pages/App/TestFixtureApplicationMyPending/ApplicationList";
import TestFixtureApplicationMySubmit from "../pages/App/TestFixtureApplicationMySubmit/ApplicationList";
import TestFixtureStockIn from "../pages/App/TestFixtureStockIn/ApplicationList";
import TestFixtureUseRecord from "../pages/App/TestFixtureUseRecord/ApplicationList";
/*************************** IQC检验 *********************************/
// import Application from "../pages/App/UnacceptedProduct/Application"//不合格品申请
import IQCInspection from "../pages/App/IQCInspection/"; //IQC检验列表
// import Query from "../pages/App/UnacceptedProduct/Query"//不合格品查询
// import ApprovalList from "../pages/App/UnacceptedProduct/ApprovalList"//不合格品审批列表
// import Particulars from "../pages/App/UnacceptedProduct/Particulars"//查看详情
// import ExamineApprove from "../pages/App/UnacceptedProduct/ExamineApprove"//审批详情
// import FlowInformation from "../pages/App/UnacceptedProduct/FlowInformation"//流转信息
/*************************** IQC检验 *********************************/
/*************************** FQA报表 *********************************/

//FQA报表
import FQAReports from "../pages/App/FQAReports";
import FQAReportsWarefire from "../pages/App/FQAReports/Warefireindex.js";
// //FQA报表录入
import FQAReportsInput from "../pages/App/FQAReports/FQAReports";
// //FQA报表历史页面
import FQAReportsRecord from "../pages/App/FQAReports/FQAReportsRecord";
// //FQA报表更新
import FQAUpdateInput from "../pages/App/FQAReports/Update";
/*************************** FQA报表 *********************************/
/*************************** 点检品质确认 *********************************/
import QualityInspection from "../pages/App/QualityInspection";
import QualityInspectionUpdate from "../pages/App/QualityInspection/Update";
/*************************** 点检品质确认 *********************************/
/*************************** 理化室分析 *********************************/

//理化室分析
import PCAnalysis from "../pages/App/PCAnalysis";
import PCAnalysisWarefire from "../pages/App/PCAnalysis/Warefireindex.js";
// //理化室分析录入
import PCAnalysisInput from "../pages/App/PCAnalysis/PCAnalysis";
// //理化室分析历史页面
import PCAnalysisRecord from "../pages/App/PCAnalysis/PCAnalysisRecord";
// //理化室分析更新
import PCAnalysisUpdateInput from "../pages/App/PCAnalysis/Update";
/*************************** 理化室分析 *********************************/
/*************************** 特采单 *********************************/
import Application1 from "../pages/App/SpecialPurchaseOrder/Application"; //特采单申请
import ApplicationList1 from "../pages/App/SpecialPurchaseOrder/ApplicationList"; //特采单申请列表
import Query1 from "../pages/App/SpecialPurchaseOrder/Query"; //特采单查询
import Query2 from "../pages/App/SpecialPurchaseOrder/Query2"; //特采单处理查询
import ApprovalList1 from "../pages/App/SpecialPurchaseOrder/ApprovalList"; //特采单审批列表
import Particulars1 from "../pages/App/SpecialPurchaseOrder/Particulars"; //查看详情
import ExamineApprove1 from "../pages/App/SpecialPurchaseOrder/ExamineApprove"; //审批详情
import FlowInformation1 from "../pages/App/SpecialPurchaseOrder/FlowInformation"; //流转信息
/*************************** 特采单 *********************************/

/*************************** 设备保养 *********************************/
import Maintenance from "../pages/App/Maintenance"; //设备保养任务查询
import Maintenance1 from "../pages/App/Maintenance/Maintenance"; //设备保养任务执行
import MaintenanceQuery from "../pages/App/Maintenance/MaintenanceQuery"; //设备保养任务执行
import MaintenanceRecord from "../pages/App/Maintenance/MaintenanceRecord"; //设备保养任务执行历史记录
import ProductionConfirmation from "../pages/App/Maintenance/ProductionConfirmation"; //设备保养任务生产确认
import ProductionConfirmation1 from "../pages/App/Maintenance/ProductionConfirmation1"; //设备保养任务环管确认
import PZConfirmation from "../pages/App/Maintenance/PZConfirmation"; //设备保养任务品质确认
import GYConfirmation from "../pages/App/Maintenance/GYConfirmation"; //设备保养任务工艺确认
/*************************** 设备保养 *********************************/
/*************************** 物料防错 *********************************/

import PlateError from "../pages/App/PlateError"; //板材绑定
import PPError from "../pages/App/PlateError/PPError"; //PP绑定
import TBError from "../pages/App/PlateError/TBError"; //铜箔绑定
import BCRecord from "../pages/App/PlateError/BCRecord"; //板材记录
import PPRecord from "../pages/App/PlateError/PPRecord"; //PP记录
import TBRecord from "../pages/App/PlateError/TBRecord"; //PP记录
import PrintInk from "../pages/App/PrintInk"; //油墨添加
import Dryfilm from "../pages/App/PrintInk/Dryfilm"; //干膜防错
import YMRecord from "../pages/App/PrintInk/YMRecord"; //油墨记录
import GMRecord from "../pages/App/PrintInk/GMRecord"; //干膜记录
import ZHYMError from "../pages/App/PlateError/ZHYMError"; //阻焊油墨绑定
import ZHYMRecord from "../pages/App/PlateError/ZHYMRecord"; //阻焊油墨记录
import ZFYMError from "../pages/App/PlateError/ZFYMError"; //字符油墨绑定
import ZFYMRecord from "../pages/App/PlateError/ZFYMRecord"; //字符油墨记录
import PotionAdd from "../pages/App/PlateError/PotionAdd"; //药水添加
import PotionRecord from "../pages/App/PlateError/PotionRecord"; //药水添加记录
/*************************** 物料防错 *********************************/
export default function(props) {
  const {
    location: { pathname },
    children,
  } = props;
  switch (location.toString().split("?")[1]) {
    /*************************** 产品维修 *********************************/
    case "/App/ProductRepair":
      return <ProductRepair />;
    case "/App/ProductRepair/BatchRepair":
      return <BatchRepair />;
    /*************************** 产品维修 *********************************/
    /*************************** 物料防错 *********************************/
    case "/App/PlateError/PotionAdd":
      return <PotionAdd />;
    case "/App/PlateError/PotionRecord":
      return <PotionRecord />;
    case "/App/PlateError/ZFYMError":
      return <ZFYMError />;
    case "/App/PlateError/ZFYMRecord":
      return <ZFYMRecord />;
    case "/App/PlateError/ZHYMError":
      return <ZHYMError />;
    case "/App/PlateError/ZHYMRecord":
      return <ZHYMRecord />;
    case "/App/PlateError":
      return <PlateError />;
    case "/App/PlateError/PPError":
      return <PPError />;
    case "/App/PlateError/TBError":
      return <TBError />;
    case "/App/PlateError/BCRecord":
      return <BCRecord />;
    case "/App/PlateError/PPRecord":
      return <PPRecord />;
    case "/App/PlateError/TBRecord":
      return <TBRecord />;
    case "/App/PrintInk":
      return <PrintInk />;
    case "/App/PrintInk/Dryfilm":
      return <Dryfilm />;
    case "/App/PrintInk/YMRecord":
      return <YMRecord />;
    case "/App/PrintInk/GMRecord":
      return <GMRecord />;
    /*************************** 物料防错 *********************************/
    /*************************** 设备保养 *********************************/
    case "/App/Maintenance": //设备保养任务查询
      return <Maintenance />;
    case "/App/Maintenance/Maintenance": //设备保养任务执行
      return <Maintenance1 />;
    case "/App/Maintenance/MaintenanceQuery": //设备保养任务执行
      return <MaintenanceQuery />;
    case "/App/Maintenance/MaintenanceRecord": //设备保养任务执行历史记录
      return <MaintenanceRecord />;
    case "/App/Maintenance/ProductionConfirmation": //设备保养任务生产确认
      return <ProductionConfirmation />;
    case "/App/Maintenance/ProductionConfirmation1": //设备保养任务环管确认
      return <ProductionConfirmation1 />;
    case "/App/Maintenance/PZConfirmation": //设备保养任务品质确认
      return <PZConfirmation />;
    case "/App/Maintenance/GYConfirmation": //设备保养任务工艺确认
      return <GYConfirmation />;
    /*************************** 设备保养 *********************************/
    /*************************** 特采单 *********************************/

    case "/App/SpecialPurchaseOrder/Application": //申请
      return <Application1 />;
    case "/App/SpecialPurchaseOrder/ApplicationList": //申请列表
      return <ApplicationList1 />;
    case "/App/SpecialPurchaseOrder/Query": //特采单查询
      return <Query1 />;
    case "/App/SpecialPurchaseOrder/Query2": //特采单处理查询
      return <Query2 />;
    case "/App/SpecialPurchaseOrder/Particulars": //查看详情
      return <Particulars1 />;
    case "/App/SpecialPurchaseOrder/ApprovalList": //审批列表
      return <ApprovalList1 />;
    case "/App/SpecialPurchaseOrder/ExamineApprove": //审批详情
      return <ExamineApprove1 />;
    case "/App/SpecialPurchaseOrder/FlowInformation": //流转信息
      return <FlowInformation1 />;
    /*************************** 特采单 *********************************/
    /*************************** 理化室分析 *********************************/
    case "/App/PCAnalysis":
      return <PCAnalysis />;
    case "/App/PCAnalysis/Warefireindex":
      return <PCAnalysisWarefire />;
    case "/App/PCAnalysis/PCAnalysis":
      return <PCAnalysisInput />;
    case "/App/PCAnalysis/PCAnalysisRecord":
      return <PCAnalysisRecord />;
    case "/App/PCAnalysis/Update":
      return <PCAnalysisUpdateInput />;
    /*************************** 理化室分析 *********************************/
    /*************************** 点检品质确认 *********************************/
    case "/App/QualityInspection":
      return <QualityInspection />;
    case "/App/QualityInspection/Update":
      return <QualityInspectionUpdate />;
    /*************************** 点检品质确认 *********************************/
    /*************************** FQA报表 *********************************/
    case "/App/FQAReports":
      return <FQAReports />;
    case "/App/FQAReports/Warefireindex":
      return <FQAReportsWarefire />;
    case "/App/FQAReports/FQAReports":
      return <FQAReportsInput />;
    case "/App/FQAReports/FQAReportsRecord":
      return <FQAReportsRecord />;
    case "/App/FQAReports/Update":
      return <FQAUpdateInput />;
    /*************************** FQA报表 *********************************/
    case "/App/PersonnelManagement": //Andy
      return <PersonnelManagement />;
    //==========================设备维修Start==================
    case "/App/RepairRequest":
      return <RepairRequest />;

    case "/App/RepairAssign":
      return <RepairAssign />;
    case "/App/RepairAssign/Detail":
      return <RepairAssignDetail />;
    case "/App/RepairAssign/Detail2":
      return <RepairAssignDetail2 />;
    case "/App/PreparationConfirm":
      return <PreparationConfirm />;
    case "/App/MyRepairWork":
      return <MyRepairWork />;
    case "/App/MyRepairWork/Detail":
      return <MyRepairWorkDetail />;
    case "/App/RepairWorkBench":
      return <RepairWorkBench />;
    case "/App/RepairWorkBench/Detail":
      return <RepairWorkBenchDetail />;

    case "/App/RepairWorkHandOver":
      return <RepairWorkHandOver />;

    case "/App/RepairClose":
      return <RepairClose />;
    case "/App/RepairClose/Detail":
      return <RepairCloseDetail />;
    case "/App/RepairQuery":
      return <RepairQuery />;
    case "/App/RepairQuery/Detail":
      return <RepairQueryDetail />;
    case "/App/IPQCFirstInspectionPassRate":
      return <IPQCFirstInspectionPassRate />;
    case "/App/IPQCInspectionPassRate":
      return <IPQCInspectionPassRate />;
    case "/App/IPQCRetest":
      return <IPQCRetest />;
    case "/App/IPQCStatistics":
      return <IPQCStatistics />;
    case "/App/InspectionReport":
      return <InspectionReport />;

    //==========================设备维修End======================
    case "/App/FirstCheckSecondCheck":
      return <FirstCheckSecondCheck />;
    case "/App/FirstCheckSecondCheck/FirstMaterial":
      return <FirstMaterialInput1 />;
    case "/App/FirstCheckSecondCheck/FirstMaterialRecord":
      return <FirstMaterialRecord1 />;
    case "/App/FirstCheckSecondCheck/Update":
      return <UpdateInput1 />;

    case "/App/EquipCheck":
      return <EquipCheck />;
    case "/App/EquipCheck/EquipCheck":
      return <EquipChecks />;
    case "/App/EquipCheck/EquipCheckRecord":
      return <EquipCheckRecord />;
    case "/App/EquipCheck/EquipNoCheck":
      return <EquipNoCheck />;
    case "/App/EquipCheck/DeviceOpen":
      return <DeviceOpen />;
    case "/App/EquipCheck/EquipSampl":
      return <EquipSampl />;
    case "/App/EquipCheck/EquipSampling":
      return <EquipSampling />;
    case "/App/EquipCheck/EquipSamplingRecord":
      return <EquipSamplingRecord />;
    case "/App/EquipCheck/PendCheck":
      return <PendCheck />;

    case "/App/WorkSubmit":
      return <WorkSubmit />;
    case "/App/WorkSubmitNew":
      return <WorkSubmitNew />;
    case "/App/WorkSubmitHY":
      return <WorkSubmitHY />;
    case "/App/WorkSubmit/WorkSubmit":
      return <WorkSubmitInput />;
    case "/App/WorkSubmit/WorkSubmitHY":
      return <WorkSubmitInputHY />;
    case "/App/WorkSubmit/WorkSubmitRecord":
      return <WorkSubmitRecord />;

    case "/App/WorkSubmit/BatchWS":
      return <BatchWS />;
    case "/App/WorkSubmit/BatchWSInput":
      return <BatchWSInput />;

    case "/App/WorkSubmit/InspectWS":
      return <InspectWS />;
    case "/App/WorkSubmit/InspectWSInput":
      return <InspectWSInput />;
    // 生产记录修改
    case "/App/WorkSubmit/ProductionRecordEdit":
      return <ProductionRecordEdit />;
    case "/App/WorkSubmit/ProduceEdit":
      return <ProduceEdit />;

    case "/App/WorkSubmit/NoTickets":
      return <NoTicketsInput />;
    case "/App/WorkSubmit/NoTicketsRecord":
      return <NoTicketsRecord />;

    case "/App/FirstMaterial":
      return <FirstMaterial />;
    case "/App/FirstMaterialWarefire":
      return <FirstMaterialWarefire />;
    case "/App/FirstMaterial/FirstMaterial":
      return <FirstMaterialInput />;
    case "/App/FirstMaterial/FirstMaterialRecord":
      return <FirstMaterialRecord />;
    case "/App/FirstMaterial/Update":
      return <UpdateInput />;

    case "/App/Inspection":
      return <Inspection />;
    case "/App/Inspection/Inspection":
      return <InspectionInput />;
    case "/App/Inspection/InspectionRecord":
      return <InspectionRecord />;
    case "/App/Inspection/Update":
      return <InUpdateInput />;

    /*************************** 不合格品 *********************************/

    case "/App/UnacceptedProduct/Application": //申请
      return <Application />;
    case "/App/UnacceptedProduct/ApplicationList": //申请列表
      return <ApplicationList />;
    case "/App/UnacceptedProduct/Query": //不合格品查询
      return <Query />;
    case "/App/UnacceptedProduct/Query2": //不合格品处理查询
      return <Query3 />;
    case "/App/UnacceptedProduct/Particulars": //查看详情
      return <Particulars />;
    case "/App/UnacceptedProduct/Particulars2": //查看详情
      return <Particulars2 />;
    case "/App/UnacceptedProduct/ApprovalList": //审批列表
      return <ApprovalList />;
    case "/App/UnacceptedProduct/ExamineApprove": //审批详情
      return <ExamineApprove />;
    case "/App/UnacceptedProduct/FlowInformation": //流转信息
      return <FlowInformation />;
    case "/App/UnacceptedProduct/QualityInspection": //品质点检确认
      return <FlowInformation2 />;
    case "/App/TestFixtureApplicationForm":
      return <TestFixtureApplicationForm />;
    case "/App/TestFixtureApplicationMyPending":
      return <TestFixtureApplicationMyPending />;
    case "/App/TestFixtureApplicationMySubmit":
      return <TestFixtureApplicationMySubmit />;
    case "/App/TestFixtureStockIn":
      return <TestFixtureStockIn />;
    case "/App/TestFixtureUseRecord":
      return <TestFixtureUseRecord />;
    /*************************** IQC检验 *********************************/
    case "/App/IQCInspection": //申请列表
      return <IQCInspection />;
  }

  return <Hello />;
}
