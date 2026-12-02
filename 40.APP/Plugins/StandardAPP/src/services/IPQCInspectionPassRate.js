import request from '../utils/request';

//报表查询
export function GetLog(json) {
    let url = '/qm/ipqc/Report/PatrolRate';
    return request.get(url, json, {
        mode:'cors',
        headers: {
          //  'Content-Type': 'text/plain'
        },
    });
}
//获取工序
export function GetProcessList(json) {
    let url = '/qm/ipqc/TemplateLink/GetProcessList';
    return request.get(url, json, {
        mode:'cors',
        headers: {
          //  'Content-Type': 'text/plain'
        },
    });
}

