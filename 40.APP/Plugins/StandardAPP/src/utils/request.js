import fetch from 'dva/fetch';
import { notification, Tooltip } from 'antd';
import { stringify as qsStringify } from 'qs';
import './config';
const codeMessage = {
  200: '服务器成功返回请求的数据。',
  201: '新建或修改数据成功。',
  202: '一个请求已经进入后台排队（异步任务）。',
  204: '删除数据成功。',
  400: '发出的请求有错误，服务器没有进行新建或修改数据的操作。',
  401: '用户没有权限（令牌、用户名、密码错误）。',
  403: '用户得到授权，但是访问是被禁止的。',
  404: '发出的请求针对的是不存在的记录，服务器没有进行操作。',
  406: '请求的格式不可得。',
  410: '请求的资源被永久删除，且不会再得到的。',
  422: '当创建一个对象时，发生一个验证错误。',
  500: '服务器发生错误，请检查服务器。',
  502: '网关错误。',
  503: '服务不可用，服务器暂时过载或维护。',
  504: '网关超时。',
};
notification.config({ top: 100, duration: 5 });

function checkStatus(response) {
  if (response.status >= 200 && response.status < 300) {
    return response;
  }
  const errortext = codeMessage[response.status] || response.statusText;
  notification.error({
    message: `请求错误 ${response.status}: ${response.url}`,
    description: errortext,
  });
  const error = new Error(errortext);
  error.name = response.status;
  error.response = response;
  throw error;
}

/**
 * Requests a URL, returning a promise.
 *
 * @param  {string} url       The URL we want to request
 * @param  {object} [options] The options we want to pass to "fetch"
 * @return {object}           An object containing either "data" or "err"
 */
//   async function request(url, options) {
//     const response = await fetch(url, options);
//     checkStatus(response);
//     return await response.json();
//   }
function request(url, options) {
  const defaultOptions = {
    //credentials: 'include',
  };

  const newOptions = { ...defaultOptions, ...options };
  if (newOptions.method === 'POST' || newOptions.method === 'PUT' || newOptions.method === 'DELETE') {

    if (!(newOptions.body instanceof FormData)) {
      newOptions.headers = {
        Accept: 'application/json',
        'Content-Type': 'application/json; charset=utf-8',
        ...newOptions.headers,
      };
      newOptions.body = JSON.stringify(newOptions.body);
    } else {
      newOptions.headers = {
        Accept: 'application/json',
        ...newOptions.headers,
      };
    }
  }
  newOptions.headers = {
    ...newOptions.headers,
  };
  // alert(`111${url}---${JSON.stringify(newOptions)}`)
  return fetch(url, newOptions)
    .then((res) => {
      
      return res.json().then(function (obj) {
        // console.log('obj:',obj)
        return obj;
      })
    });
}

/**
 *  the proxy of request
 * @param url
 * @param options
 * @returns {*}
 */
function proxyRequest(url, options, showError = true) {

  //  console.log(url)
  //  console.log(options)
  //  console.log(showError)

  

  options = options || {};
  let code = global.constants.codeto
  // let code = 'currentusername$$xxc_-enterprisecode$$100_-OrgCode$$10' //multipart/form-data  'Content-Type': 'application/json; charset=utf-8',
  options.headers = {  "Accept": code, Authorization: "Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIxMDI1MTAzMTYzMjcyNjYiLCJ0b2tlbkV4cGlyZXMiOiIyMDI0LzcvMSAxNjowNjoyNCIsImVudGVycHJpc2VjaWQiOiIxMDAiLCJuYmYiOjE2ODM1MzMxODQsImV4cCI6MTcxOTgyMTE4NCwiaWF0IjoxNjgzNTMzMTg0LCJhdWQiOiJ0ZXN0In0.KzegFU6u9O48jMtR8bYFhI_4QRLCkb0o2FkdxZNsNYY",};
  // alert(`333${url}---${JSON.stringify(options)}`)
  return request(url, options).then((response) => {
    
    if (response && response.data) {
      showError = false;
      if (response.data.Success === false) {
        console.log(options.length)
        if (options.length != 0) {
          notification.error({
            message: response.data.Content || '操作失败'
            // message: response.data.Content || 'system error'
          })
        }
      }
      return {
        // data: response.data.Datas ||  response.data,
        data: response.data.Datas,
        msg: response.data.ResponseMessage || response.data.Content,
        total: response.data.TotalRows || 0,
        Success: response.data.Success,
        datas:response.data?.Data
      };
    }
    if (response && response.result) {
      return response.result || {};
    }
    if (showError) {
      const e = new Error();
      e.code = response.code;
      // e.message = response.message || `Failed to get data code : ${e.code}`;
      e.message = response.message || `获取数据失败，状态码 : ${e.code}`;
      throw e;
    }
    let msg = response.message || {};
    notification.error({
      message: msg.content || '操作失败',
      // message: msg.content || 'system error',
    });
  }).catch((e) => {
    var msg = (e.message || {}).content || e.message;
    notification.error({
      message: msg || '操作失败',
      // message: msg || 'system error',
    });
  });
}

/**
 * @param url
 * @param data   such as : {name = xxx ,age = xx } equel : url ? name=xxx&age=xx
 * @param options
 * @returns {*}
 */
proxyRequest.get = (url, data, options, showError) => {
  options = options || {};
  url = data ? `${url}?${qsStringify(data)}` : url;
  let baseurl = '';//localStorage.get('serverip');
  //options.method='GET';//设置为GET请求
  options.headers = new Headers({ 'Content-Type': 'multipart/form-data', "Accept": "1112222222222222222",Authorization: "Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIxMDI1MTAzMTYzMjcyNjYiLCJ0b2tlbkV4cGlyZXMiOiIyMDI0LzcvMSAxNjowNjoyNCIsImVudGVycHJpc2VjaWQiOiIxMDAiLCJuYmYiOjE2ODM1MzMxODQsImV4cCI6MTcxOTgyMTE4NCwiaWF0IjoxNjgzNTMzMTg0LCJhdWQiOiJ0ZXN0In0.KzegFU6u9O48jMtR8bYFhI_4QRLCkb0o2FkdxZNsNYY",});
  if (global.constants.serverip != "") {
    baseurl = global.constants.serverip;
  }
  //如果中间的地址为空，表示当前处于开发者模式
  if (baseurl === "" || baseurl === null || baseurl === undefined) {
    baseurl = global.constants.backserverip;
  }
  // alert(baseurl);
  // alert(url);
  //打印中间件的服务器URL地址，便于调试
  // alert(baseurl+url)
  console.log(baseurl + url)
  return proxyRequest(baseurl + url, options, showError);
};

/**
 * 接口错误不在右侧弹出提示
 * @param {*} url
 * @param {*} data
 * @param {*} options
 */
proxyRequest.getD = (url, data, options) => {
  // console.log("3")
  return proxyRequest.get(url, data, options, false);
};

/**
 *
 * @param url
 * @param data
 * @param options
 * @returns {*}
 */
proxyRequest.post = (url, data, options, showError) => {
  options = options || {};
  // console.log("4")
  options.body = data || {};
  options.method = 'POST';
  let baseurl = '';//localStorage.get('serverip');
  if (global.constants.serverip != "") {
    baseurl = global.constants.serverip;
  }
  //如果中间的地址为空，表示当前处于开发者模式
  if (baseurl === "" || baseurl === null || baseurl === undefined) {
    baseurl = global.constants.backserverip;
  }
  //打印中间件的服务器URL地址，便于调试
  console.log(baseurl + url);
  return proxyRequest(baseurl + url, options, showError);
};

/**
 * 非中间件请求
 * @param {*} url 请求url(全)
 * @param {*} data 
 * @param {*} options 
 * @param {*} showError 
 * @returns 
 */
proxyRequest.thirdPost = (url, data, options) => {
  options = options || {};
  // console.log("4")
  options.body = data || {};
  options.method = 'POST';
  //打印URL地址，便于调试
  console.log(url);
  return fetch(url, options).then((res) => {
    return res.json().then(function (obj) {
      // console.log('obj:')
      return obj;
    })
  });
}


/**
 * 接口错误不在右侧弹出提示
 * @param {*} url
 * @param {*} data
 * @param {*} options
 */
proxyRequest.postD = (url, data, options) => {
  return proxyRequest.post(url, data, options, false);
};

/**
 *
 * @param url
 * @param data
 * @param options
 * @returns {*}
 */
proxyRequest.put = (url, data, options) => {
  options = options || {};
  options.body = data || {};
  options.method = 'PUT';
  return proxyRequest(url, options);
};

/**
 *
 * @param url
 * @param data
 * @param options
 * @returns {*}
 */
proxyRequest.delete = (url, data, options) => {
  options = options || {};
  options.body = data || {};
  options.method = 'DELETE';
  return proxyRequest(url, options);
};

/**
 * @param url
 * @param options
 * @returns {*}
 */
export default proxyRequest;
