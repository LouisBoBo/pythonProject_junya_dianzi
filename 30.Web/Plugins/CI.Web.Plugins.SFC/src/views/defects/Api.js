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

 //UpdateVersionFile2
// // 获取左侧角色管理列表api
// export const GetAllRole = (params) => axios.request({
//   url: '/api/SYS/Role/GetAllRole',
//   method: 'get',
//   params
// });
// // 添加用户 data:[{CUSER_ID:用户ID,CORG_CODE:0,CENTERPRISE_CODE:0,CROLE_ID:角色ID}]
// export const addUserMap = (data) => axios.request({
//   url: '/api/SYS/UserRoleMap/AddUsers',
//   method: 'post',
//   data
// });

// // 删除全部角色成员 data: {CID:角色ID,CROLE_NAME:"角色名称"}
// export const RemoveRoleAllUser = (data) => axios.request({
//   url: '/api/SYS/Role/RemoveRoleAllUser',
//   method: 'post',
//   data
// });

// // 删除指定角色用户 data: {CID:用户ID}
// export const DeleteByID = (data) => axios.request({
//   url: '/api/SYS/UserRoleMap/Delete',
//   method: 'post',
//   data
// });

// // 获取所有角色用户 data: {CID:角色ID}
// export const GetRoleAllUser = (data) => axios.request({
//   url: '/api/SYS/Role/GetRoleAllUser',
//   method: 'post',
//   data
// });

// // 添加用户弹框列表
// export const getall = (params) => axios.request({
//   url: '/api/SYS/User/getall',
//   method: 'get',
//   params
// });
// //获取角色组织
// export const GetroleAll = (data) => axios.request({
//   url: 'api/SYS/Organization/Web/GetAll',
//   method: 'post',
//   data
// });
// //新增保存角色
// export const SaveRoleData = (data) => axios.request({
//   url: 'api/SYS/Role/SaveRoleData',
//   method: 'post',
//   data
// });
// //shanchujuese
export const GetDefectByScanBarcode = (params) => axios.request({
  url: '/api/sfc/dm/report/GetDefectByScanBarcode',
  method: 'get',
  params
});



