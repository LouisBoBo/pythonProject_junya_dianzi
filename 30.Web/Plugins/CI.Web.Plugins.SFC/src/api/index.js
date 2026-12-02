
// import request from '@/util/http';
import axios from '@/util/api.request'
// 菜单列表
export const getMenuList = (params) => {
  return axios.request({
    url: '/api/SYS/Module/GetAll',
    method: 'get',
    params
  })
}
//菜单类型
export const GetModuleCategorys = (params) => {
  return axios.request({
    url: '/api/SYS/Module/GetModuleCategorys',
    method: 'get',
    params
  })
}
// 客户端类型
export const GetModuleTypes = (params) => {
  return axios.request({
    url: '/api/SYS/Module/GetModuleTypes',
    method: 'get',
    params
  })
}
//新增菜单
export const AddModelAction = (data) => axios.request({
  url: '/api/SYS/Module/AddModule',
  method: 'post',
  authorization: false,
  data
});
// 编辑菜单
export const UpdateModelAction = (data) => axios.request({
  url: '/api/SYS/Module/Update',
  method: 'post',
  authorization: false,
  data
});

//删除菜单
export const DeleteModuleByModuleID = (data) => axios.request({
  url: '/api/SYS/Module/DeleteModuleByModuleID',
  method: 'post',
  authorization: false,
  data
});
// 查询角色
export const GetAllRole = (data) => axios.request({
  url: '/api/SYS/Role/Web/GetAllRole',
  method: 'post',
  authorization: false,
  data
});
// 新增角色
export const AddRole = (data) => axios.request({
  url: '/api/SYS/Role/Web/AddRole',
  method: 'post',
  authorization: false,
  data
});
//编辑角色
export const UpdateRole = (data) => axios.request({
  url: '/api/SYS/Role/Web/UpdateRole',
  method: 'post',
  authorization: false,
  data
});
//删除角色
export const DeleteRole = (data) => axios.request({
  url: '/api/SYS/Role/Web/DeleteRole',
  method: 'post',
  authorization: false,
  data
});
// 请求权限接口
export const GetRoleUserModule = (data) => axios.request({
  url: '/api/SYS/Role/Web/GetRoleUserModule',
  method: 'post',
  authorization: false,
  data
});
//用户列表
export const GetAllUser = (data) => axios.request({
  url: '/api/SYS/UserPermission/Web/GetAllUser',
  method: 'post',
  authorization: false,
  data
});
//新增用户
// export const AddUser = (data) => axios.request({
//   url: '/api/SYS/UserPermission/Web/AddUser',
//   method: 'post',
//   authorization: false,
//   data
// });
//修改用户
// export const UpdateUser = (data) => axios.request({ 
//   url: '/api/SYS/UserPermission/Web/UpdateUser',
//   method: 'post',
//   authorization: false,
//   data
// });
//删除用户
export const DeleteUser = (data) => axios.request({
  url: '/api/SYS/UserPermission/Web/DeleteUser',
  method: 'post',
  authorization: false,
  data
});


/**********************用户管理API*************************/ 
// 用户管理数据列表
export const GetUsersByOrg = (params) => {
  return axios.request({
    url: '/api/SYS/User/GetUsersByOrg',
    method: 'get',
    params
  })
}
// 新增用户
export const AddUser = (data) =>{
  return axios.request({
  url: '/api/SYS/User/Add',
  method: 'post',
  data
})
};
//修改用户
export const UpdateUser = (data) =>{
  console.log(data,'data');
  return axios.request({ 
    url: '/api/SYS/User/Update',
    method: 'post',
    data
  })
};

// 获取参与部门/所属部门
export const GetOrgsByUser = (params) => {
  return axios.request({
    url: '/api/SYS/User/GetOrgsByUser',
    method: 'get',
    params
  })
}

// 重置密码 username={username}&pwd=1
export const ResetPassword = (params) =>{
  return axios.request({ 
    url: '/api/SYS/User/UpdatePassword',
    method: 'get',
    params
  })
};

/**************************用户管理API END****************************/ 
//企业列表
export const getall = (params) => {
  return axios.request({
    url: '/api/sys/enterprise/GetAll',
    method: 'get',
    params
  })
}
//新增企业
export const addEnterprise = (data) => {
  return axios.request({
    url: '/api/sys/enterprise/Add',
    method: 'post',
    data
  })

}
// 修改企业
export const UpdateEnterprise = (data) => {
  return axios.request({
    url: '/api/sys/enterprise/Update',
    method: 'post',
    data
  })

}
//删除企业
export const DeleteEnterprise = (data) => {
  return axios.request({
    url: '/api/sys/enterprise/Delete',
    method: 'post',
    data
  })

}

// 组织列表
export const GetOrganization = (params) => {
  return axios.request({
    url: '/api/SYS/Organization/GetAllOrganization',
    method: 'get',
    params
  })

}

//保存组织
export const AddOrgData = (data) => {
  return axios.request({
    url: '/api/SYS/Organization/Add',
    method: 'post',
    data
  })
}

//保存组织
export const UpdateOrgData = (data) => {
  return axios.request({
    url: '/api/SYS/Organization/Update',
    method: 'post',
    data
  })
}

//删除组织
export const DelOrgData = (params) => {
  return axios.request({
    url: '/api/SYS/Organization/DeleteByID',
    method: 'get',
    params
  })

}
// 组织管理列表行拖拽 
export const rowChange = (params) => {
  return axios.request({
    url: '/api/SYS/Organization/Change',
    method: 'get',
    params
  })
}
// //请求组织层级
// export const GetOrgLevelCode = (params) => {
//   return axios.request({
//     url: '/api/SYS/Organization/GetOrgLevelCode',
//     method: 'get',
//     params
//   })
// }
//请求web菜单
export const GetModuleByType = (params) => {
  return axios.request({
    url: '/api/SYS/Module/GetModuleByType',
    method: 'get',
    params
  })
}
//菜单拖拽保存
export const menurowChange = (params) => {
  return axios.request({
    url: '/api/SYS/Module/Change',
    method: 'get',
    params
  })
}
//获取按钮通用模板
export const GetAction = (params) => {
  return axios.request({
    url: '/api/SYS/Module/GetAction',
    method: 'get',
    params
  })
}
//获取已有权限
export const GetModelActionByID = (params) => {
  return axios.request({
    url: '/api/SYS/Module/GetModelActionByID',
    method: 'get',
    params
  })
}

