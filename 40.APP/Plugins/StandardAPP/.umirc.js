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
    // outputPath: './dist/dist',
    outputPath: './dist@StandApp/dist@StandApp',
    chainWebpack(config, { webpack }) {
        if (process.env.NODE_ENV == 'production') {
            const zipPlugin = new FileManagerPlugin(
                {
                    events: {
                        onEnd: {
                            delete: ['./dist@StandApp.zip'],
                            archive: [{
                                source: path.join(__dirname, './dist@StandApp'),
                                destination: path.join(__dirname, './dist@StandApp.zip')
                            }]
                        }
                        // onEnd: {
                        //     delete: ['./dist@StandApp.zip'],
                        //     archive: [{
                        //         source: path.join(__dirname, './dist@StandApp'),
                        //         destination: path.join(__dirname, './dist@StandApp.zip')
                        //     }]
                        // }
                    }
                }
            );
            config.plugin('zipPlugin').use(zipPlugin);
        }
    }
};