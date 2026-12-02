import request from "../utils/request";

//校验账号
export function GetEmpolyInfo(user) {
  let url = "/TPM/Tool/GetEmpolyInfo";
  let json = { Code: user };
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}

//通过设备编号获取设备名称
export function GetProcessByWc(wcNo) {
  return request.get(
    `/SFC/WS/TemplateLink/GetTemplateByWcWithoutTemplate?wcNo=${wcNo}`
  );
}

//通过工单编号获取数据
export function GetInfoByNo(wcNo, orderNo, type) {
  return request.get(
    `/SFC/WS/TemplateLink/GetInfoByNoJYDZ?wcNo=${wcNo}&orderNo=${orderNo}&type=${type}`
  );
}

//模糊搜索获取工单数据
// export function GetLikeData(condition,number) {
//     return request.get(`/SFC/Mo/GetLikeData?condition=${condition}&number=${number}`);
// }

//模糊搜索获取工单数据
export function GetMoByWc(wcNo, condition) {
  return request.get(
    `/SFC/WS/TemplateLink/GetMoByWc?wcNo=${wcNo}&condition=${condition}`
  );
}

//通过模板ID 获取项目
export function GetTemplateItem(
  templateId,
  orderNo,
  itemNo,
  processId,
  qty,
  unit,
  machineCode
) {
  return request.get(
    `/SFC/WS/TemplateLink/GetTemplateItem?templateId=${templateId}&orderNo=${orderNo}&itemNo=${itemNo}&processId=${processId}&qty=${qty}&unit=${unit}&machineCode=${machineCode}`
  );
}
//通过模板ID 获取项目
export function GetMI_GLOBAL_VALUE(orderNo) {
  return request.get(`/JYDZ/Defective/GetMI_GLOBAL_VALUE?CORDER_NO=${orderNo}`);
}

//提交
export function WorkSubmitSave(json) {
  let url = "/SFC/WS/WorkSubmit/SaveJYDZ";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}
export function WorkSubmitSaveHY(json) {
  let url = "/hy/Ws/Save";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}
//获取生产记录历史数据
// export function GetLogData(condition,process,wc,startDt,endDt,pageIndex,pageSize) {
//     return request.get(`/SFC/WS/WorkSubmit/GetLogData?condition=${condition}&process=${process}&wc=${wc}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`);
// }

export function GetLogData(
  parentWcNo,
  wcId,
  itemNo,
  templateId,
  startDt,
  endDt,
  pageIndex,
  pageSize
) {
  return request.get(
    `/SFC/WS/Report/GetWsLogJYDZ?parentWcNo=${parentWcNo}&wcId=${wcId}&itemNo=${itemNo}&moNo=&cmoLot=&templateId=${templateId}&startDt=${startDt}&endDt=${endDt}&pageIndex=${pageIndex}&pageSize=${pageSize}`
  );
}

//获取生产记录历史详情数据
export function GetWsLogItem(wsId) {
  return request.get(`/SFC/WS/Report/GetWsLogItem?wsId=${wsId}`);
}

//获取工序
// export function GetProcess() {
//     return request.get(`/BD/Process/GetLikeData?condition=&number=500`);
// }

//获取设备
// export function GetWC(condition) {
//     return request.get(`/BD/WC/GetLikeData?condition=${condition}&number=5000`);
// }

//获取设备
// export function GetWC(wcNo) {
//     return request.get(`/SFC/WS/Report/GetMachineDataByWc?wcNo=${wcNo}&condition=`);
// }

//获取车间
export function GetProcess() {
  return request.get(`/SFC/WS/Report/GetWsWc?condition=&number=5000`);
}

//获取设备
export function GetWC(parentWcId) {
  return request.get(
    `/SFC/WS/Report/GetDataByWc?parentWcId=${parentWcId}&contition=`
  );
}

//获取模板
export function GetTemplateByWc(parentWcId) {
  return request.get(
    `/SFC/WS/Report/GetTemplateByWc?parentWcId=${parentWcId}&contition=`
  );
}

//验证物料绑定
export function CheckEqupmentMaterial(json) {
  let url = "/MEP/Material/CheckEqupmentMaterial";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}

//添加物料绑定
export function AddEqupmentMaterial(json) {
  let url = "/MEP/Material/AddEqupmentMaterial";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}

//模板顺序检测
export function CheckInfo(templateId, orderNo, itemNo, processId, machineCode) {
  return request.get(
    `/SFC/WS/TemplateLink/CheckInfo?templateId=${templateId}&orderNo=${orderNo}&itemNo=${itemNo}&processId=${processId}&machineCode=${machineCode}`
  );
}

//FQC报工
//模糊搜索获取设备数据
export function GetQmMachineList(condition, number) {
  return request.get(
    `/SFC/WS/TemplateLink/GetQmMachineList?condition=${condition}&number=${number}`
  );
}

//客户标准
export function GetStandard(orderNo, itemNo) {
  return request.get(
    `/SFC/WS/WorkSubmit/GetStandard?orderNo=${orderNo}&itemNo=${itemNo}`
  );
}

//生产记录重复提交
export function AddDatas(json) {
  let url = "/SFC/WS/WorkSubmit/AddDatas";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}

//获取在线工单
export function GetAllWorkMo(wcNo, condition) {
  return request.get(
    `/SFC/WS/TemplateLink/GetAllWorkMo?wcNo=${wcNo}&condition=${condition}`
  );
}

//获取工单是否需要涂Mark点
export function GetMoIsCheckMark(orderNo) {
  return request.get(`/sfc/Mo/GetMoIsCheckMark?orderNo=${orderNo}`);
}

//获取工单是否要求在OSP C线报工
export function GetMoIsCheckOspc(orderNo) {
  return request.get(`/sfc/Mo/GetMoIsCheckOspc?orderNo=${orderNo}`);
}
//叉板Mark点检查确认
export function CSave(json) {
  let url = "/QM/IPQC/QcMark/CSave ";
  return request.post(url, json, {
    mode: "cors",
    headers: {
      //'Content-Type': 'text/plain'
    },
  });
}
