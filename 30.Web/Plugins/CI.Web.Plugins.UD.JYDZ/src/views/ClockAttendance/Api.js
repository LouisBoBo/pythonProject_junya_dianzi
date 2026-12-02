import axios from '@/util/api.request'



  // 解析
  export const ParseFileFn = (data) => axios.request({
    url: '/api/hy/cost/import/mainmaterial/one',
    method: 'post',
    data
  })

  // export const ParseFileFn = (data) => axios.request({
  //   url: '/api/hy/cost/import/backmaterial',
  //   method: 'post',
  //   data
  // })



  // 列表查询
  export const getAll = (params) => axios.request({
    url: '/api/UD/MO/UserAttendance/GetAttendanceReport',
    method: 'get',
    params
  })


