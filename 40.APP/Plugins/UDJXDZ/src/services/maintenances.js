import request from "../utils/request";

//校验账号
export function GetEmpolyInfo(user) {
  let url = "/TPM/Tool/GetEmpolyInfo";
  let json = { Code: user };
  return request.post(url, json, {
    mode: "cors",
    headers: {
      // 'Content-Type': 'text/plain'
    },
  });
}

//根据扫描的设备编号获取待执行任务信息
export function GetWcTaskInfo(code, user) {
  let url = "/BY/Maintenance/AreaInspectionApp/GetWcTaskInfo";
  let json = { CWC_NO: code, CEMPOLYEE_NO: user };
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //    'Content-Type': 'text/plain'
    },
  });
}

//根据扫描的设备编号获取本月设备保养信息
export function GetLogIpqc(data) {
  let url = "/by/Maintenance/AreaInspectionLog/GetLogIpqc";
  return request.post(url, data, {
    mode: "cors",
    headers: {
      //    'Content-Type': 'text/plain'
    },
  });
}

//根据待执行任务信息获取点检项目
// export function GetTaskItems(user,ids) {
//     let url = 'TPM/InspectionApp/GetTaskItems';
//     let json = {CEMPOLYEE_NO:user,CHIDS: ids}
//     return request.post(url, json, {
//         mode:'cors',
//         headers: {
//             'Content-Type': 'text/plain'
//         },
//     });
// }
//获取任务
export function GetTaskItems(hids) {
  return request.get(
    `/BY/Maintenance/AreaInspectionApp/GetTaskTempItems?hids=${hids}`
  );
}

//根据扫描的设备编号获取模板任务信息
export function GetWcTempInfo(code) {
  let url = "/TPM/InspectionApp/GetWcTempFreq";
  let json = { CWC_NO: code };
  return request.post(url, json, {
    mode: "cors",
    headers: {
      // 'Content-Type': 'text/plain'
    },
  });
}

//根据模板任务信息获取点检项目
export function GetWcTempItems(code, user, freqs) {
  let url = "/TPM/InspectionApp/GetWcTempItems";
  let json = {
    CWC_NO: code,
    CEMPOLYEE_NO: user,
    CFREQS: freqs,
  };
  return request.post(url, json, {
    mode: "cors",
    headers: {
      // 'Content-Type': 'text/plain'
    },
  });
}

//获取动态参数
export function GetDynamicParam(json) {
  let url = "/TPM/InspectionApp/GetDynamicParam";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}
//接口校验
export function ItemInputCheck(json) {
  let url = "/TPM/InspectionApp/ItemInputCheck";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      // 'Content-Type': 'text/plain'
    },
  });
}

//提交数据接口
export function InspectionCommit(json) {
  let url = "/BY/Maintenance/AreaInspectionApp/InspectionCommit";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}

//提交补录数据接口
export function AddupInspectionRecord(json) {
  let url = "/TPM/InspectionApp/AddupInspectionRecord";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}

//历史记录
export function GetLog(json) {
  let url = "/TPM/InspectionLog/GetLog_APP";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}

//历史记录详情
export function GetLogDINFO(json) {
  let url = "/BY/Maintenance/AreaInspectionLog/GetLogDINFO";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //   'Content-Type': 'text/plain'
    },
  });
}

//未检记录
export function GetUnExecutedTasks(
  condition,
  startTime,
  endTime,
  pageIndex,
  pageSize,
  parentWcNo
) {
  return request.get(
    `/TPM/InspectionLog/GetUnExecutedTasks?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}&parentWcNo=${parentWcNo}`
  );
}

//未检原因
export function GetByParentCode() {
  return request.get(
    "/SYS/Dictionary/GetByParentCode?parentCode=PM_UN_EXCUTE_REASON"
  );
}
//未检提交
export function SubmitRemark(json) {
  let url = "/TPM/InspectionLog/SubmitRemark";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //   'Content-Type': 'text/plain'
    },
  });
}

//获取车间
export function GetWcData(condition) {
  return request.get(`/TPM/InspectionReport/GetWcData`);
}
//模板
export function GetTemplateByWc(workshop) {
  return request.get(
    `/TPM/InspectionLog/GetTemplateByWorkshop?condition=${workshop}`
  );
}

//未开线处理
export function StopDevice(json) {
  let url = "/tpm/InspectionLog/StopDevice";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //   'Content-Type': 'text/plain'
    },
  });
}

//获取保养任务
export function GetNoCheckTaskLog(
  condition,
  startTime,
  endTime,
  pageIndex,
  pageSize,
  parentWcNo
) {
  return request.get(
    `/by/Maintenance/AreaInspectionLog/GetNoCheckTaskLog?condition=${condition}&startTime=${startTime}&endTime=${endTime}&pageIndex=${pageIndex}&pageSize=${pageSize}&parentWcNo=${parentWcNo}`
  );
}

//查询未生产确认的保养记录
export function ProductionGetNoCheckTaskLog(params) {
  let url = "/by/Maintenance/AreaInspectionLog/GetNoCheckTaskLog";
  return request.get(url, params);
}
// 保养任务详细信息接口
export function ProductionGetLogDINFO(json) {
  let url = "/by/Maintenance/AreaInspectionLog/GetLogDINFO";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}
// 保养生产确认-审批接口
export function ProductionInspectionCheck(json) {
  let url = "/by/Maintenance/AreaInspectionLog/InspectionCheck";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}

//查询未品质确认的保养记录
export function PZGetNoCheckTaskLog(params) {
  let url = "/by/Maintenance/AreaInspectionLog/GetNoIpqcCheckTaskLog";
  return request.get(url, params);
}
// 保养品质确认-审批接口
export function PZInspectionCheck(json) {
  let url = "/by/Maintenance/AreaInspectionLog/IpqcInspectionCheck";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}
//查询未工艺确认的保养记录
export function GYGetNoCheckTaskLog(params) {
  let url = "/by/Maintenance/AreaInspectionLog/GetGyNoCheckTaskLog";
  return request.get(url, params);
}
// 保养工艺确认-审批接口
export function GYInspectionCheck(json) {
  let url = "/by/Maintenance/AreaInspectionLog/GyInspectionCheck";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //  'Content-Type': 'text/plain'
    },
  });
}
