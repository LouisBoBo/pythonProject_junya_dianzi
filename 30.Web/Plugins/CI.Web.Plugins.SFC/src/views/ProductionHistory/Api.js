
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

// 扫描工单获取
export const GetMoInfo = (params) => axios.request({
  url: '/api/sfc/ws/Count/GetMoInfo',
  method: 'get',
  params
});

// 过数提交
export const AddCount = (data) => axios.request({
  url: '/api/sfc/ws/Count/AddCount',
  method: 'post',
  data
});

// 生产过数回车
export const SacnMoCount = (params) => axios.request({
  url: '/api/sfc/ws/Count/SacnMoCount',
  method: 'get',
  params
});


// 接收列表
export const GetBatchReceive = (params) => axios.request({
  url: '/api/sfc/ws/Count/GetBatchReceive',
  method: 'get',
  params
});
// 接收提交
export const SaveBatchReceive = (data) => axios.request({
  url: '/api/sfc/ws/Count/SaveBatchReceive',
  method: 'post',
  data
});

