///api/BD/Workcenter/WorkCenterView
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
// 获取工作中心树数据
export const WorkGetTree = (params) => {
  return axios.request({
    url: '/api/BD/WC/QueryJYDZ',
    method: 'get',
    params
  })
}
// 增加工作中心树

export const AddWC = (data) => axios.request({
  url: '/api/BD/WC/Add',
  method: 'post',
  data
});
//更新
export const UpdateWc = (data) => axios.request({
  url: '/api/BD/WC/Update',
  method: 'post',
  data
});
//删除
export const DeleteWc = (data) => axios.request({
  url: '/api/BD/WC/Delete',
  method: 'post',
  data
});

//获取类型
export const GetDictionaryByParentCode = (params) => {
  return axios.request({
    url: '/api/sys/Dictionary/GetByParentCode',
    method: 'get',
    params
  })
}
export const Change = (params) => {
  return axios.request({
    url: '/api/BD/WC/Change',
    method: 'get',
    params
  })
}
export const Search = (params) => {
  return axios.request({
    url: '/api/bd/WC/SearchJYDZ',
    method: 'get',
    params
  })
}
export const Import = (data) => axios.request({
  url: '/api/bd/WC/Import',
  method: 'post',
  data
});

export const ChangeSeq = (data) => axios.request({
  url: '/api/bd/WC/ChangeSeq',
  method: 'post',
  authorization: false,
  data
});





