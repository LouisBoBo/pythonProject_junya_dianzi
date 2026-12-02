import Vue from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'
import ElementUI from 'element-ui';
import 'element-ui/lib/theme-chalk/index.css';
import VueParticles from 'vue-particles'
import actions from '@/micors/actions'
// 引入vxe-table表格插件
import VXETable from "vxe-table";
import "vxe-table/lib/style.css";

import "./variables.scss";
import './assets/style/baseCommon.scss';
import contentmenu from 'v-contextmenu'
import 'v-contextmenu/dist/index.css'
Vue.use(contentmenu)
//引入国际化组件
import i18n from "../public/static/lang/index";
import VXETablePluginExportXLSX from 'vxe-table-plugin-export-xlsx'
import { setLocalStorageStore,getCookie} from '@/util/setStore'
 if(getCookie('userInfo')){
  setLocalStorageStore('userInfo',getCookie('userInfo'))
 }
Vue.use(ElementUI, {
  i18n: (k, v) => i18n.t(k, v),
});
Vue.use(VXETable, {
  i18n: (k, v) => i18n.t(k, v),
});
Vue.config.productionTip = false
Vue.prototype.$VXETable = VXETable;

Vue.use(VueParticles)
Vue.prototype.$eventBus = new Vue()
VXETable.use(VXETablePluginExportXLSX)
Vue.prototype.$actions = actions;
let instance = null;
function render(props) {
  if (props) actions.setActions(props)
  instance = new Vue({
    router,
    store,
    i18n,
    render: h => h(App)
  }).$mount('#appSFC')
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
  console.log(props);
  Vue.prototype.$parentRouter = props.mainRouter;

  render(props)
 
    actions.setGlobalState({
      type: "loading",
    });
  

}
export async function unmount(props) {
  // console.log(props);
  instance.$destroy()
}




