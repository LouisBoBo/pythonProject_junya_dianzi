import axios from '@/util/api.request'

// 获取待检任务
export const GetWaitingTasks = (params) => {
  return axios.request({
      url:'/api/tpm/InspectionLog/GetTaskGroupList',
      method: 'get',
      params
  })
}
export const GetExecutedTaskList = (params) => {
  return axios.request({
      url:'/api/tpm/InspectionLog/GetMaintDetails',
      method: 'get',
      params
  })
}





//http://192.168.1.67:6683/api/tpm/InspectionLog/GetExecutedTaskList?

































