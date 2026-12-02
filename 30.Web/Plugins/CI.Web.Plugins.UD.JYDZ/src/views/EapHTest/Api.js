import axios from "@/util/api.request"

export const getResultData = (params) => {
  return axios.request({
    url:'/api/eap/HTest/GetResultData',
    method: 'get',
    params
  })
}

export const getResultLogData = (params) => {
  return axios.request({
    url:'/api/eap/HTest/GetResultLogData',
    method: 'get',
    params
  })
}