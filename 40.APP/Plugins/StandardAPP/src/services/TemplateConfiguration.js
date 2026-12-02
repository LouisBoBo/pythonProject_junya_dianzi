import request from '../utils/request';

// //校验账号
// export function GetEmpolyInfo(user) {
//     let url = '/TPM/InspectionManage/ToolService/GetEmpolyInfo';
//     let json = {Code:user}
//     return request.post(url, json, {
//         mode:'cors',
//         headers: {
//            //'Content-Type': 'text/plain'
//         },
//     });
// }

//模板配置数据
export function VisualFormDesigner(id,hashCode) {
    return request.get(`/MD/VisualFormDesigner/GetTemplateById?id=${id}&hashCode=${hashCode}`);
}
//请求数据源数据

export function GetListByDataSetId(json)
{
    let url = '/MD/DataSet/GetListByDataSetId';
   
    // console.log("服务端传数据："+ JSON.stringify(json))
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}
//操作集
export function ExecuteByDataSetId(json)
{
    let url = '/MD/DataSet/ExecuteByDataSetId';
   
    // console.log("服务端传数据："+ JSON.stringify(json))
    return request.post(url, json, {
        mode:'cors',
        headers: {
           //'Content-Type': 'text/plain'
        },
    });
}
