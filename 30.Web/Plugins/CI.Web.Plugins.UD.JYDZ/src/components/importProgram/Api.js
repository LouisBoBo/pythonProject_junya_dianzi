
import request from '@/util/request'
// 获取程式列表数据 api/smt/Program/GetProgramDatas?condition=0&pageIndex=1&pageSize=10
export const GetProgramDatas = (data) => {
    const _url = '/api/smt/Program/GetProgramDatas'
    return new Promise((resolve, reject) => {
       request["get"](_url,null, data).then(res => {
          resolve(res)
        });
      })
}
//  获取程式详细信息 api/smt/Program/GetMaterialDatas?id=4660030492000002
export const GetMaterialDatas = (data) => {
    const _url = '/api/smt/Program/GetMaterialDatas'
    return new Promise((resolve, reject) => {
       request["get"](_url,null, data).then(res => {
          resolve(res)
        });
      })
}

// 解析文件
export const ParseFile = (data) => {
  const _url = '/api/smt/Program/ParseFile'
  return new Promise((resolve, reject) => {
     request["post"](_url, data).then(res => {
        resolve(res)
      });
    })
}

// 确认提交接口
export const SaveDatas = (data) => {
  const _url = '/api/smt/Program/SaveDatas'
  return new Promise((resolve, reject) => {
     request["post"](_url, data).then(res => {
        resolve(res)
      });
    })
}




