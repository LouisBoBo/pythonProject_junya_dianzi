import axios from '@/util/api.request'
// 状态下拉框
export const GetDictionaryDatas = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetDictionaryDatas',
        method: 'get',
        params
    })
}
// 列表查询
export const GetDrillBarcode = (params) => {
    return axios.request({
        url:'/api/cnc/DrillBit/GetDrillBarcode',
        method: 'get',
        params
    })
}

// 拆码
export const SplitBarcode = (params) => {
    return axios.request({
        url:'/api/cnc/DrillBit/SplitBarcode',
        method: 'get',
        params
    })
}

 //获取模板
 export const GetTemplateByCode = (params) => {
      return axios.request({
        url: '/api/bd/Template/GetTemplateByCode',
        method: 'get',
        params
      })
}

