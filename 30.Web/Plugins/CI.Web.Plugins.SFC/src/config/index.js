/*
 * @Description: config
 * @Author: HuFoYang
 * @Date: 2022-12-15 09:30:29
 * @LastEditTime: 2023-01-09 19:24:45
 * @LastEditors: HuFoYang
 * @Reference: 
 */

let baseUrl = '';
const env = process.env
if (env.NODE_ENV === 'development') {
    //曾工
    // baseUrl = 'http://192.168.1.13:5159'; // 开发环境地址
    //老邪
   //   baseUrl = 'http://192.168.1.83:5159/'; // 开发环境地址
  //    baseUrl = 'http://192.168.1.7:5034/'
    //   baseUrl = 'http://218.95.67.64:6682/'
//    baseUrl = 'http://www.cimom.cn:19722/'  //公司测试
//    baseUrl = 'http://192.168.49.16:6683/'  //中络测试
   baseUrl = 'http://218.95.67.64:6682/'  //公司测试
    // baseUrl = 'http://8.135.117.94:6686/'
    //baseUrl = 'http://192.168.1.52:6686/'; // 开发环境地址
    // baseUrl = 'http://192.168.1.13:6681/'; // 测试环境地址
   // baseUrl = 'http://192.168.1.61:8068/'
    console.log(env.NODE_ENV,'development');
} else if (env.NODE_ENV === 'production') {
    baseUrl = ''; //生产环境地址
    console.log(env.NODE_ENV,'env.NODE_ENV');
} 
export {
    baseUrl,
    env
}

