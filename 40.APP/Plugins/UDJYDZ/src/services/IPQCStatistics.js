import request from '../utils/request';

//报表查询
export function GetLog(json) {
    let url = '/MD/DataSet/GetListByDataSetId';
    return request.post(url, json, {
        mode:'cors',
        headers: {
          //  'Content-Type': 'text/plain'
        },
    });
}

