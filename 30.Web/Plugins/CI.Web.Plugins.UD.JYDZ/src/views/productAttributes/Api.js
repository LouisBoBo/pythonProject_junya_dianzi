/*
 * @Description: 
 * @Author: HuFoYang
 * @Date: 2023-01-10 17:37:19
 * @LastEditTime: 2023-01-13 15:21:52
 * @LastEditors: HuFoYang
 * @Reference: 
 */
// import request from '@/util/http';
import axios from '@/util/api.request'
export const UpdateData = (data) => axios.request({
  url: '/api/jydz/Package/ItemRule/UpdateData',
  method: 'post',
  data
});
export const GetAllData = (params) => {
  return axios.request({
    url: '/api/jydz/Package/ItemRule/GetAllData',
    method: 'get',
    params
  })
}




