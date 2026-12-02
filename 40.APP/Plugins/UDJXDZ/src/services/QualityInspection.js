import request from "../utils/request";

//品质点检确认-通过接口
export function InspectionCheck(data) {
  let url = "/tpm/InspectionLog/IpqcInspectionCheck";
  return request.post(url, data, {
    mode: "cors",
    headers: {
      "Content-Type": "application/json",
    },
  });
}
//获取点检确认列表
export function GetNoIpqcCheckTaskLogByShiftA(params) {
  let url = "/tpm/InspectionLog/GetNoIpqcCheckTaskLogByShiftA";
  return request.get(url, params);
}

// export function GetNoIpqcCheckTaskLogByShiftA(
//   ProcessName,
//   WCName,
//   TempName,
//   StartTime,
//   EndTime,
//   Result,
//   pageIndex,
//   pageSize,
//   UserName,
//   checkName,
//   Classes
// ) {
//   return request.get(
//     `/tpm/InspectionLog/GetNoIpqcCheckTaskLogByShiftA?ProcessName=${ProcessName}&WCName=${WCName}&TempName=${TempName}&StartTime=${StartTime}&EndTime=${EndTime}&Result=${Result}&pageIndex=${pageIndex}&pageSize=${pageSize}&UserName=${UserName}&checkName=${checkName}&Classes=${Classes}`
//   );
// }
