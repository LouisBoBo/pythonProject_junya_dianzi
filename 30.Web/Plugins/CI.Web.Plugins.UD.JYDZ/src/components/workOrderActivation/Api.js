
import request from '@/util/request'
// 固定参数：parent=SFC_MO_STATUS
// 下拉框key：CDIC_CODE
// 下拉框value：CDIC_NAME
// 获取工单状态
export const GetDictionaryAllDatas_SFC_MO_STATUS = (data) => {
    const _url = '/api/smt/Common/GetDictionaryAllDatas?parent=SFC_MO_STATUS'
    return new Promise((resolve, reject) => {
       request["get"](_url,null, data).then(res => {
          resolve(res)
        });
      })
}
// CORDER_NO：工单编号
// CORDER_DATETIME：工单日期（只显示年月日）
// CITEM_NO：产品型号
// CITEM_VERSION：版本
// CPLAN_QTY：数量
// CSTATUS_NAME：状态
// CIS_ACTIVITY：是否激活
// CWC_NAME：生产线
// 工单列表查询 ?status=&condition=&startTime=2024-01-01&endTime=2024-05-01&pageIndex=1&pageSize=10
export const GetMoPageDatas = (data) => {
    const _url = '/api/smt/Scheduling/GetMoPageDatas'
    return new Promise((resolve, reject) => {
       request["get"](_url,null, data).then(res => {
          resolve(res)
        });
      })
}
// 获取生产线 ?condition=
export const GetWcDatas = (data) => {
    const _url = '/api/smt/Common/GetWcDatas'
    return new Promise((resolve, reject) => {
       request["get"](_url,null, data).then(res => {
          resolve(res)
        });
      })
}
 // 确认提交接口 ,工单激活：一次只能选择一条记录进行激活
//  [
// 	{
// 		"CID": 1,
// 		"CWC_ID": 166722896199750
// 	}
// ]
export const SaveScheduling = (data) => {
  const _url = '/api/smt/Scheduling/SaveScheduling'
  return new Promise((resolve, reject) => {
     request["post"](_url, data).then(res => {
        resolve(res)
      });
    })
}



