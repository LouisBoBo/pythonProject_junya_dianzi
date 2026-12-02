import Vue from 'vue'
import App from './App.vue'
import router from './router'

import ElementUI from 'element-ui';
import 'element-ui/lib/theme-chalk/index.css';

import actions from '@/micors/actions'

// 引入vxe-table表格插件
import VXETable from "vxe-table";
import VXETablePluginExportXLSX from 'vxe-table-plugin-export-xlsx'

import "vxe-table/lib/style.css";
import "./variables.scss";
//引入国际化组件
import i18n from "../public/static/lang/index";
import * as echarts from 'echarts'//这里要用这种方式引入
import {hiPrintPlugin} from 'vue-plugin-hiprint'
Vue.use(hiPrintPlugin, '$pluginName')
hiPrintPlugin.disAutoConnect(); // 取消自动连接直接打印客户端
// 然后使用
import Storage from 'vue-ls'
let options = {
  namespace: 'hiPrint-',
  name: 'ls',
  storage: 'local',
};
Vue.use(Storage, options);
Vue.prototype.$echarts = echarts

Vue.use(ElementUI, {
  i18n: (k, v) => i18n.t(k, v),
});
Vue.use(VXETable);

Vue.use(ElementUI);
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
  }).$mount('#lndtData')
}
// 动态注入路径
if (window.__POWERED_BY_QIANKUN__) {
  __webpack_public_path__ = window.__INJECTED_PUBLIC_PATH_BY_QIANKUN__;
}
// 不使用乾坤
if (!window.__POWERED_BY_QIANKUN__) {
  render();
}

// 子组件协议
export async function bootstrap(props) {
  // console.log(props);
}
export async function mount(props) {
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




