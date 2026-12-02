

/*
 * @Description: 打印方法
 * @Author: 牟尚杰
 * @Date: 2024-01-5 15:21:52
 * @LastEditTime: 2024-01-5 15:21:52
 * @LastEditors: 牟尚杰
 * @Reference: 
 * @params  data=>接受的数据【数组】  template 【打印配置的模板对象】
 */
import { hiprint, defaultElementTypeProvider, autoConnect } from 'vue-plugin-hiprint'
//初始化(在mounted调用)
export function init() {
    autoConnect()
    hiprint.init({
        providers: [defaultElementTypeProvider()]
    })
}

//打印
export function print(data, template,_this) {
    console.log("开始打印了...",data, template,_this);
    // 创建模板对象 详见 "模板" 文档
    let hiprintTemplate = new hiprint.PrintTemplate({ template: template });
    hiprint.print2({
        templates: [
            { template: hiprintTemplate, data: data },
        ],
    },
        (data) => {

            _this.$message({
                message: '打印成功',
                type: "success",
            });
        }, (e) => {

            _this.$message({
                message: '打印失败',
                type: "error",
            });
        }
    );

}

