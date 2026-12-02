
import axios from '@/util/api.request'

// 工序下拉框
export const GetProcessDatas = (params) => axios.request({
  url: '/api/sfc/ws/Count/GetProcessDatas',
  method: 'get',
  params
});

// 列表查询
export const GetAll = (params) => axios.request({
  url: '/api/sfc/ws/Count/GetWipDatas',
  method: 'get',
  params
});

// 批量转出
export const BatchTransfer = (data) => axios.request({
  url: '/api/sfc/ws/Count/BatchTransfer',
  method: 'post',
  data
});

// 批量接收
export const BatchReceive = (data) => axios.request({
  url: '/api/sfc/ws/Count/BatchReceive',
  method: 'post',
  data
});
