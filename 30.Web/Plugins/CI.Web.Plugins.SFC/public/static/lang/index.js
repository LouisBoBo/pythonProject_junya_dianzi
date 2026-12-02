import Vue from 'vue' // 引入Vue
import VueI18n from 'vue-i18n' // 引入国际化的插件包
import elementEnLocale from 'element-ui/lib/locale/lang/en' // element-ui lang
import elementZhLocale from 'element-ui/lib/locale/lang/zh-CN'// element-ui lang
import elementViLocale from 'element-ui/lib/locale/lang/vi'// element-ui lang
import zhCNVxeTable from 'vxe-table/lib/locale/lang/zh-CN' // 中文(简体)
import enUSVxeTable from 'vxe-table/lib/locale/lang/en-US' // 英语(美国)
// import viVNVxeTable from 'vxe-table/lib/locale/lang/vi-VN' // 越南语 暂无
import enLocale from './en'
import zhLocale from './zh'
import viLocale from './vi'
import {  getLocalStorageStore } from '@/util/setStore'
Vue.use(VueI18n) // 全局注册国际化包
const messages = {
  zh: {
    ...elementZhLocale,
    ...zhLocale,
    ...zhCNVxeTable
  },
  en: {
    
    ...elementEnLocale,
    ...enLocale,
    ...enUSVxeTable
  },
  vi: {
    
    ...elementViLocale,
    ...viLocale,
    //...viVNVxeTable
  }
}
// 创建国际化插件的实例
const i18n = new VueI18n({
  locale: getLocalStorageStore('language') || 'zh',//zh
  messages, // set locale messages
})
export default i18n