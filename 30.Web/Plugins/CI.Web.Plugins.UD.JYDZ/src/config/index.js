// 阿里矢量图标库配置

let baseUrl = 'http://8.135.117.94:6686/';
const env = process.env
if (env.NODE_ENV === 'development') {
    baseUrl = 'http://192.168.64.84:6682/'//骏亚正式 YSJ
    //baseUrl = 'http://111.75.242.249:6682/'//骏亚外网 YSJ
    // baseUrl = 'http://127.0.0.1:5034/'; // 本地调试地址
    //     baseUrl = 'http://192.168.1.11:5034/'; // 开发环境地址
    //    baseUrl = 'http://8.135.117.94:6683/' // 开发环境地址
    //    baseUrl = 'http://192.168.201.101:6683/'
    //    baseUrl = 'http://192.168.1.153:6600/'//潘
    //    baseUrl = 'http://113.194.88.224:6680/'//潘  
    //    baseUrl = 'http://61.144.186.197:19715/'//潘  
    //    baseUrl = 'http://192.168.20.234:6682/'//鼎泰测试
    //    baseUrl = 'http://113.194.88.224:6680/'//鼎泰正式 
    //    baseUrl = 'http://192.168.64.89:6682/'//骏亚测式
    //    baseUrl = 'http://218.95.67.64:6682/'//中络
    //    baseUrl = 'http://192.168.1.219:6600/'//彪哥
    //    baseUrl = 'http://www.cimom.cn:19722/'; //  王 
    //    baseUrl ='http://61.144.186.197:9713/'   
    //    baseUrl = 'http://192.168.1.67:6682/'//公司测试
    //    baseUrl ='http://192.168.1.139:6689/'   
    //   baseUrl = 'http://192.168.1.127:6008/'; //张将 
    // baseUrl = 'http://192.168.201.103:6685/'//深圳博敏

} else if (env.NODE_ENV === 'production') {
    baseUrl = ''; //生产环境地址 http://192.168.108.187:6681/   http://172.16.208.227:6689
} else if (env.NODE_ENV === 'test') {
    baseUrl = ''; //测试环境地址
}
export {
    baseUrl,
    env
}
