import axios from '@/util/api.request'
// 化验项目查询
export const GetItemData = (params) => {
      return axios.request({
        url: `/api/qm/assay/Report/GetItemData`,
        method: 'get',
        params
      })
}
// 工作中心下拉框
export const GetWcLikeData = (params) => {
      return axios.request({
        url: `/api/qm/assay/MedicineTank/GetWcLikeData`,
        method: 'get',
        params
      })
}
// 药水缸下拉框
// /api/qm/assay/MedicineTank/GetMtLikeDataByWc
export const GetMtLikeData = (params) => {
      return axios.request({
        url: `/api/qm/assay/MedicineTank/GetMtLikeDataByWc`,
        method: 'get',
        params
      })
}
// 保存
export const SaveProcessInfo = (data) => {
      return axios.request({
        url: `/api/qm/assay/AssaySubmit/SaveProcessInfo`,
        method: 'post',
        data
      })
}
// 保存复测数据
export const SaveRetest = (data) => {
      return axios.request({
        url: `/api/qm/assay/Report/SaveRetest`,
        method: 'post',
        data
      })
}
// 复测
export const GetRetestList = (params) => {
      return axios.request({
        url: `/api/qm/assay/Report/GetRetestList`,
        method: 'get',
        params
      })
}


// 化验项目下拉框
export const GetAssayItem = (params) => {
      return axios.request({
        url: `/api/qm/assay/Report/GetAssayItem`,
        method: 'get',
        params
      })
}