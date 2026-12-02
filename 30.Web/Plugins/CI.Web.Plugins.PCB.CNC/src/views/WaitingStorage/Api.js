import axios from '@/util/api.request'
//列表数据
export const GetWaitingStorage = (params) => {
    return axios.request({
        url:'/api/cnc/DrillBit/GetWaitingStorage',
        method: 'get',
        params
    })
}

// 待入库
export const BarcodeWarehousing = (data) => {
    return axios.request({
        url:'/api/cnc/DrillBit/BarcodeWarehousing',
        method: 'post',
        data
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