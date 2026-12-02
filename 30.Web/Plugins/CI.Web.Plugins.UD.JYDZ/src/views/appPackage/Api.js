import axios from "@/util/api.request"

export const GetFJZList = (params) => {
  return axios.request({
    url:'/api/Package/Report/GetFJZList',
    method: 'get',
    params
  })
}

export const GetFJZItemList = (params) => {
  return axios.request({
    url:'/api/Package/Report/GetFJZItemList',
    method: 'get',
    params
  })
}



export const addFJZItem = (data) => {
  return axios.request({
    url:'/api/Package/Report/AddFJZItem',
    method: 'post',
    data
  })
}