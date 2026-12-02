
/*
 * @Description: RouterConfig
 * @Author: HuFoYang
 * @Date: 2022-12-15 09:30:29
 * @LastEditTime: 2023-01-09 15:47:10
 * @LastEditors: HuFoYang
 * @Reference: 
 */
import Vue from "vue";
import VueRouter from "vue-router";
Vue.use(VueRouter);
/**
 * require.context('@/views',true,/\.vue$/) 
 * 通过正则获取匹配到的文件:
 * 第一个参数表示相对的文件目录，
 * 第二个参数表示是否包括子目录中的文件（true，false），
 * 如果有二级目录既可以设置为true，第三个参数表示引入的文件匹配的正则表达式。
 * 
 * */
const routers = [], contexts = require.context('@/views',true, /\.vue$/);
contexts.keys().forEach(key =>{
  // 获取组件配置
  const componentConfig = contexts(key).default;
	// 剥去文件名开头的 `./` 和`.vue`结尾的扩展名 
  const testReg = /index.vue$/g; // 正则匹配 index.vue
	const routePath = key.replace(/^\.\//,'');
  // console.log('@/views/'+routePath,'componentConfig');
  if(testReg.test(routePath)) {
    routers.push({
      path: '/'+componentConfig.name,
      name: componentConfig.name, //缺少name属性！
      component: resolve => require([`@/views/${routePath}`],resolve)
    })
  }
})
// console.log(routers,'routers');
const routes = [
  ...routers,
//   {
//     path: "/",
//     redirect: "/systemMenu",
//     component: resolve => require(['@/views/systemMenu/index.vue'],resolve),
//   },
//   {
//     //此项必须放在最后，代表不存在的请求路径，全部进默认画面
//    path: '*',
//    redirect: '/systemMenu',
//    component: resolve => require(['@/views/systemMenu/index.vue'],resolve)
//  },
  
];
// console.log(routes,'routes');
const router = new VueRouter({
  mode: "history",
  base: window.__POWERED_BY_QIANKUN__ ? "/applndtData" : process.env.BASE_URL,
  routes,
});

export default router;





