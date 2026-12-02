import Vue from 'vue' // 引入Vue
import VueI18n from 'vue-i18n' // 引入国际化的插件包
import elementEnLocale from 'element-ui/lib/locale/lang/en' // element-ui lang
import elementZhLocale from 'element-ui/lib/locale/lang/zh-CN'// element-ui lang
import enLocale from './en'
import zhLocale from './zh'
import {  getLocalStorageStore } from '@/util/setStore'
Vue.use(VueI18n) // 全局注册国际化包
const messages = {
  zh: {
  
    ...elementZhLocale,
    ...zhLocale
  },
  en: {
    
    ...elementEnLocale,
    ...enLocale
  }
}
// 创建国际化插件的实例
const i18n = new VueI18n({
  locale: getLocalStorageStore('language') || 'zh',
  messages, // set locale messages
})
export default i18n