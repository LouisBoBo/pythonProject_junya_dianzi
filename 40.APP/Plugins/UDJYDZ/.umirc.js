import { PageRoutes } from './src/routes';
const path = require('path');
const FileManagerPlugin = require('filemanager-webpack-plugin');
export default {
    plugins: [
        ['umi-plugin-react', {
            antd: true,
            dva: true,
            css: true,
            //            polyfills:['ie9','ie10','ie11'],
            locale: {
            },
            fastClick: true,
            title: 'PDA',
        }],
    ],
    targets: {
        ie: 9,
    },
    routes: PageRoutes,
    publicPath: './',
    //复制/icon和defaulticon.png到dist文件夹
    copy: [
        {
            from: 'icon',
            to: 'icon'
        }, 
        'defaulticon.png'],
    //配置打包文件名称，默认为dist
    outputPath: './dist@JYDZ/dist@JYDZ',
    chainWebpack(config, { webpack }) {
        // DefinePlugin 无法替换 require('process') 的本地变量；改为 shim
        config.resolve.alias
            .set('is-core-module', path.resolve(__dirname, 'src/shims/is-core-module.js'))
            .set('process', path.resolve(__dirname, 'src/shims/process-browser.js'))
            .set('process/browser', path.resolve(__dirname, 'src/shims/process-browser.js'));
        if (process.env.NODE_ENV == 'production') {
            const zipPlugin = new FileManagerPlugin(
                {
                    events: {
                        onEnd: {
                            delete: ['./dist@JYDZ.zip'],
                            archive: [{
                                source: path.join(__dirname, './dist@JYDZ'),
                                destination: path.join(__dirname, './dist@JYDZ.zip')
                            }]
                        }
                    }
                }
            );
            config.plugin('zipPlugin').use(zipPlugin);
        }
    }
};