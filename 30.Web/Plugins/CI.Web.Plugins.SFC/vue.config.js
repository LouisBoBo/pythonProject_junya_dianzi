const { defineConfig } = require('@vue/cli-service')
const path = require('path')
const BASE_URL = process.env.NODE_ENV === 'development' ? '/' : '/subapp/SFC'
const CompressionWebpackPlugin = require('compression-webpack-plugin')
const Timestamp = new Date().getTime()
const productionGzipExtensions = ['js', 'css']
module.exports = defineConfig({
  publicPath: BASE_URL,
  // 打包时不生成.map文件
  productionSourceMap: false,
  transpileDependencies: true,
  chainWebpack: config => {
    config.module
      .rule('svg-sprite-loader')
      .test(/\.(png|jpe?g|gif|svg)(\?.*)?$/)
      .include
      .add(path.resolve('src/static')) //处理svg目录
      .end()
      .use('svg-sprite-loader')
      .loader('svg-sprite-loader')
      .options({
        symbolId: '[name]'
      })
  },
  configureWebpack: config => {
    config.output.library = 'SFC';
    config.output.libraryTarget = 'umd';
    if (process.env.NODE_ENV === 'production') {
      return{
        output: { // 输出重构  打包编译后的 文件名称  【模块名称.版本号.时间戳】
          filename: `js/[name].${process.env.VUE_APP_Version}.${Timestamp}.js`,
          chunkFilename: `js/[name].${process.env.VUE_APP_Version}.${Timestamp}.js`
      
        },
       plugins: [
          // 如果这个值是一个对象，则会通过 webpack-merge 合并到最终的配置中
         // 如果你需要基于环境有条件地配置行为，或者想要直接修改配置，那就换成一个函数 (该函数会在环境变量被设置之后懒执行)。
         //该方法的第一个参数会收到已经解析好的配置。在函数内，你可以直接修改配置，或者返回一个将会被合并的对象
           new CompressionWebpackPlugin({
                 algorithm: 'gzip',//默认值
                 //test:/\.js$|\.html$|.\css/, //匹配文件名
                 test: new RegExp('\\.(' + productionGzipExtensions.join('|') + ')$'),//匹配文件名
                 threshold: 10240,//对超过10k的数据压缩
                 deleteOriginalAssets: false //不删除源文件
                 //配置参数详解
                 // asset： 目标资源名称。 [file] 会被替换成原始资源。[path] 会被替换成原始资源的路径， [query] 会被替换成查询字符串。默认值是 "[path].gz[query]"。
                 // algorithm： 可以是 function(buf, callback) 或者字符串。对于字符串来说依照 zlib 的算法(或者 zopfli 的算法)。默认值是 "gzip"。
                 // test： 所有匹配该正则的资源都会被处理。默认值是全部资源。
                 // threshold： 只有大小大于该值的资源会被处理。单位是 bytes。默认值是 0。
                 // minRatio： 只有压缩率小于这个值的资源才会被处理。默认值是 0.8。
             })
       ],

     }
    }
  },

  devServer: {
    port: 10003,
    headers: {
      "Access-Control-Allow-Origin": "*",
      "Access-Control-Allow-Headers": "*",
      "Access-Control-Allow-Methods": "*",
    }
  },

})








