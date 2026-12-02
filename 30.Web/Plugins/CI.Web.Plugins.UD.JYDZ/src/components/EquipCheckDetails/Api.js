import axios from '@/util/api.request'

// 添加获取点检详情的接口
export function GetLogDINFO(data) {
  return axios.request({
    url: '/api/TPM/InspectionLog/GetLogDINFO',
    method: 'post',
    data
  });
}

// 获取该设备该模板的点检记录信息
export function PostInspectionDatas(data) {
    return axios.request({
      url: '/api/TPM/InspectionReport/PostInspectionDatas',
      method: 'post',
      data
    });
  }

// 修改点检检详情的接口
export function EditInfo(data) {
    return axios.request({
      url: '/api/tpm/InspectionLog/EditInfo',
      method: 'post',
      data
    });
}