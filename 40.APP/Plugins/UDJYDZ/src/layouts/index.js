import React from "react";
//所有报错指向这个路由
import Hello from "../pages/index";


import PersonnelManagement from "../pages/App/PersonnelManagement"; // 上料防错


//======================设备维修Start==================================
import RepairRequest from "../pages/App/RepairRequest"; //故障报修

import RepairAssign from "../pages/App/RepairAssign";//维修指派
import RepairAssignDetail from "../pages/App/RepairAssign/Detail";//维修指派详情

import RepairWorkHandOver from "../pages/App/RepairWorkHandOver";//交接查询工作台

import RepairWorkBench from "../pages/App/RepairWorkBench";//维修工作台
import RepairWorkBenchDetail from "../pages/App/RepairWorkBench/detail";//维修工作台详情

import RepairClose from "../pages/App/RepairClose";//故障关闭
import RepairCloseDetail from "../pages/App/RepairClose/Detail";//故障关闭详情

import RepairQuery from "../pages/App/RepairQuery";//维修查询
import RepairQueryDetail from "../pages/App/RepairQuery/Detail";//维修查询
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
import WorkSubmitHY from "../pages/App/WorkSubmit/index1.js";
//生产记录录入
import WorkSubmitInput from "../pages/App/WorkSubmit/WorkSubmit";
import WorkSubmitInputHY from '../pages/App/WorkSubmit/WorkSubmitHY'
//生产记录历史页面
import WorkSubmitRecord from "../pages/App/WorkSubmit/WorkSubmitRecord";

import WSRecord from "../pages/App/WorkSubmit/Record";//生产报工重复提交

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
import ProductionRecordEdit from "../pages/App/WorkSubmit/ProductionRecordEdit"
import ProduceEdit from '../pages/App/WorkSubmit/ProduceEdit'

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

import InspectionReport from "../pages/App/InspectionReport"//检验记录报表
import IPQCFirstInspectionPassRate from "../pages/App/IPQCFirstInspectionPassRate"//IPQC售价合格率
import IPQCInspectionPassRate from "../pages/App/IPQCInspectionPassRate"//IPQC巡检合格率
import IPQCStatistics from "../pages/App/IPQCStatistics"//IPQC统计报表
import IPQCRetest from "../pages/App/IPQCRetest"//检验记录报表

/*************************** 不合格品 *********************************/
import Application from "../pages/App/UnacceptedProduct/Application"//不合格品申请
import ApplicationList from "../pages/App/UnacceptedProduct/ApplicationList"//不合格品申请列表
import Query from "../pages/App/UnacceptedProduct/Query"//不合格品查询
import ApprovalList from "../pages/App/UnacceptedProduct/ApprovalList"//不合格品审批列表
import Particulars from "../pages/App/UnacceptedProduct/Particulars"//查看详情
import ExamineApprove from "../pages/App/UnacceptedProduct/ExamineApprove"//审批详情
import FlowInformation from "../pages/App/UnacceptedProduct/FlowInformation"//流转信息
/*************************** 不合格品 *********************************/
export default function (props) {
  const {
    location: { pathname },
    children,
  } = props;
  switch (location.toString().split("?")[1]) {

    case "/App/PersonnelManagement": //Andy
      return <PersonnelManagement />;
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

    case "/App/RepairWorkHandOver":
      return <RepairWorkHandOver />;

    case "/App/RepairClose":
      return <RepairClose />;
    case "/App/RepairClose/Detail":
      return <RepairCloseDetail />;
    case "/App/RepairQuery":
      return <RepairQuery />
    case "/App/RepairQuery/Detail":
      return <RepairQueryDetail />
    case "/App/HuayuanOrderScan":
          return <HuayuanOrderScan />
      
    case "/App/IPQCFirstInspectionPassRate":
        return <IPQCFirstInspectionPassRate />
    case "/App/IPQCInspectionPassRate":
        return <IPQCInspectionPassRate />
    case "/App/IPQCRetest":
        return <IPQCRetest />
    case "/App/IPQCStatistics":
        return <IPQCStatistics />        
    case "/App/InspectionReport":
      return <InspectionReport />

    //==========================设备维修End======================
    case "/App/FirstCheckSecondCheck":
      return (<FirstCheckSecondCheck />)
    case "/App/FirstCheckSecondCheck/FirstMaterial":
      return (<FirstMaterialInput1 />)
    case "/App/FirstCheckSecondCheck/FirstMaterialRecord":
      return (<FirstMaterialRecord1 />)
    case "/App/FirstCheckSecondCheck/Update":
      return (<UpdateInput1 />)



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
    case "/App/EquipCheck/PendCheck":
      return (<PendCheck />)


    case "/App/WorkSubmit":
      return (<WorkSubmit />)
    case "/App/WorkSubmitHY":
      return (<WorkSubmitHY />)
    case "/App/WorkSubmit/WorkSubmit":
      return (<WorkSubmitInput />)
    case "/App/WorkSubmit/WorkSubmitHY":
      return (<WorkSubmitInputHY />)
    case "/App/WorkSubmit/WorkSubmitRecord":
      return (<WorkSubmitRecord />)

    case "/App/WorkSubmit/BatchWS":
      return (<BatchWS />)
    case "/App/WorkSubmit/BatchWSInput":
      return (<BatchWSInput />)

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


    case "/App/Inspection":
      return (<Inspection />)
    case "/App/Inspection/Inspection":
      return (<InspectionInput />)
    case "/App/Inspection/InspectionRecord":
      return (<InspectionRecord />)
    case "/App/Inspection/Update":
      return (<InUpdateInput />)

/*************************** 不合格品 *********************************/
      
    case "/App/UnacceptedProduct/Application"://申请
      return (<Application />)
      case "/App/UnacceptedProduct/ApplicationList"://申请列表
      return (<ApplicationList />)
    case "/App/UnacceptedProduct/Query"://查询
      return (<Query />)
    case "/App/UnacceptedProduct/Particulars"://查看详情
      return (<Particulars />)
    case "/App/UnacceptedProduct/ApprovalList"://审批列表
      return (<ApprovalList />)
    case "/App/UnacceptedProduct/ExamineApprove"://审批详情
      return (<ExamineApprove />)
    case "/App/UnacceptedProduct/FlowInformation"://流转信息
      return (<FlowInformation />)
  }

  return <Hello />;
}
