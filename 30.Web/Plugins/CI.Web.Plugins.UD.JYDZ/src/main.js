import Vue from 'vue'
import App from './App.vue'
import router from './router'
import ElementUI from 'element-ui';
import 'element-ui/lib/theme-chalk/index.css';
import actions from '@/micors/actions';
import Print from 'vue-print-nb';
// 引入vxe-table表格插件
import VXETable from "vxe-table";
import "vxe-table/lib/style.css";
import "@/assets/style/baseCommon.scss" // 自定义基本样式类
import "./variables.scss";
//引入国际化组件
import i18n from "../public/static/lang/index";
import VXETablePluginExportXLSX from 'vxe-table-plugin-export-xlsx'
Vue.use(ElementUI, {
  i18n: (k, v) => i18n.t(k, v),
});
Vue.use(VXETable);
Vue.use(ElementUI);
Vue.use(Print);
Vue.config.productionTip = false
Vue.prototype.$VXETable = VXETable;
VXETable.use(VXETablePluginExportXLSX)
Vue.prototype.$eventBus = new Vue()
Vue.prototype.$actions = actions;
let instance = null;
function render(props) {
  if (props) actions.setActions(props)
  instance = new Vue({
    router,
    i18n,
    render: h => h(App)
  }).$mount('#appJYDZ')
}
// 动态注入路径
if (window.__POWERED_BY_QIANKUN__) {
  __webpack_public_path__ = window.__INJECTED_PUBLIC_PATH_BY_QIANKUN__;
}
// 不使用乾坤
if (!window.__POWERED_BY_QIANKUN__) {
  console.log("====export 不使用乾坤====")
  // import * as echarts from "echarts"
  // let echarts = require("echarts")
  // Vue.prototype.$echarts = echarts
  render();
}

// 子组件协议
export async function bootstrap(props) {
  // console.log(props);
}
export async function mount(props) {
  console.log("====export async function mount(props)====")
  Vue.prototype.$parentRouter = props.mainRouter;
   Vue.prototype.$echarts = props.echarts
  render(props)
    actions.setGlobalState({
      type: "loading",
    });

}
export async function unmount(props) {
  // console.log(props);
  instance.$destroy()
}




