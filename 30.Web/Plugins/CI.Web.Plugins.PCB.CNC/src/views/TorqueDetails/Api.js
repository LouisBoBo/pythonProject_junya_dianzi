import axios from '@/util/api.request'
//上面表单接口
export const GetDrillTwistingForce = (params) => {
    return axios.request({
        url:'/api/cnc/Report/GetDrillTwistingForce',
        method: 'get',
        params
    })
}
