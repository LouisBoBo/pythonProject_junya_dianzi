
import axios from '@/util/api.request'

//工单查询
// export const GetMoDatas = (data) => axios.request({
//   url: '/api/sfc/Mo/GetMoDatas',
//   method: 'post',
//   data
// });

//工单查询
export const GetMoDatas = (params) => axios.request({
  url: '/api/sfc/Mo/GetMoDatas',
  method: 'get',
  params
});


//工艺流程 {{HostServer}}/api/sfc/Mo/GetMoRoute?orderNo=M1BM2206250077
export const GetMoRoute = (params) => axios.request({
  url: '/api/sfc/Mo/GetMoRoute',
  method: 'get',
  params
});


//工艺参数 {{HostServer}}/api/sfc/Mo/GetMoRouteParam?orderNo=M1BM2206250077&processNo=A02
export const GetMoRouteParam = (params) => axios.request({
  url: '/api/sfc/Mo/GetMoRouteParam',
  method: 'get',
  params
});


