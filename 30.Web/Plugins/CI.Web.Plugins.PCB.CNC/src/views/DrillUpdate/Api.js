import axios from '@/util/api.request'
//条码获取数据
export const GetDrillBarcodeInfo = (params) => {
    return axios.request({
        url:'/api/cnc/DrillBit/GetDrillBarcodeInfo',
        method: 'get',
        params
    })
}

// 报废原因下拉框
export const GetDictionaryDatas = (params) => {
    return axios.request({
        url:'/api/cnc/Common/GetDictionaryDatas',
        method: 'get',
        params
    })
}

// 保存接口
export const AddChange = (data) => {
    return axios.request({
        url:'/api/cnc/DrillBit/AddChange',
        method: 'post',
        data
    })
}
