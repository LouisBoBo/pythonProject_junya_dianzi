// 阿里矢量图标库配置
// 测试

let baseUrl = 'http://8.135.117.94:6686/';
const env = process.env
if (env.NODE_ENV === 'development') {
    // baseUrl = 'http://192.168.20.234:6683/'; // 开发环境地址  
    baseUrl = 'http://111.75.242.249:6682/'; // 开发环境地址  

} else if (env.NODE_ENV === 'production') {
    baseUrl = ''; //生产环境地址 http://192.168.108.187:6681/   http://172.16.208.227:6689
} else if (env.NODE_ENV === 'test') {
    baseUrl = ''; //测试环境地址
}
export {
    baseUrl,
    env
}
