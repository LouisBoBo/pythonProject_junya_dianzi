import axios from '@/util/api.request'
//物料弹窗
export const GetMaterialDatas = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetMaterialDatas',
        method: 'get',
        params
    })
}

// 供应商弹窗
export const GetSupplierDatas = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetSupplierDatas',
        method: 'get',
        params
    })
}

// 货位条码弹窗
export const GetDrillLocationDatas = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetDrillLocationDatas',
        method: 'get',
        params
    })
}

// 打印条码
export const SaveDrillBarcode = (data) => {
    return axios.request({
        url:'/api/cnc/DrillBit/SaveDrillBarcode',
        method: 'post',
        data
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
