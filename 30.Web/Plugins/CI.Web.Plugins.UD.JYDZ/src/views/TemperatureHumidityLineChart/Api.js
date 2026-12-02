import axios from '@/util/api.request'

// 车间列表（复用已有接口，返回所有车间的 addressCode/addressName）
export const GetWcData = (params) => {
  return axios.request({
    url: '/api/UD/MO/HeatHumidity/GetAddressName',
    method: 'get',
    params
  })
}

// 温湿度日线图数据：按车间、日期区间、整点查询每天该时刻的温度或湿度
export const GetLineChartData = (params) => {
  return axios.request({
    url: '/api/UD/MO/HeatHumidity/GetLineChartData',
    method: 'get',
    params
  })
}
