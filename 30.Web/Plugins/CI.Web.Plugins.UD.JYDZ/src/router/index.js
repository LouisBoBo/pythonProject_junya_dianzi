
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
  {
    path: "/",
    name: "home",
    component: {
      render(h) {
        const links = routers
          .filter(item => item.name)
          .slice()
          .sort((a, b) => String(a.name).localeCompare(String(b.name)));
        return h("div", { style: { padding: "16px 24px", fontFamily: "Microsoft YaHei, sans-serif" } }, [
          h("h2", { style: { margin: "0 0 12px" } }, "骏亚电子"),
          h("p", { style: { color: "#666", margin: "0 0 16px" } }, "选择一个页面进入。"),
          h("ul", { style: { columns: "3", lineHeight: "1.9", paddingLeft: "18px" } },
            links.map(item => h("li", [
              h("router-link", { props: { to: item.path } }, item.name)
            ]))
          )
        ]);
      }
    }
  },
  ...routers,
  {
    // 手动注册：包装信息查询页（文件名不是 index.vue，不会被上面的自动扫描注册）
    path: '/appPackage/fjzQuery',
    name: 'fjzQuery',
    component: resolve => require(['@/views/appPackage/fjzQuery.vue'], resolve)
  },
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
  base: window.__POWERED_BY_QIANKUN__ ? "/JYDZ" : process.env.BASE_URL,
  routes,
});

export default router;





// import Vue from "vue";
// import VueRouter from "vue-router";
// import SystemMenu from "../views/systemMenu/index.vue";
// import SystemIcon from "../views/systemIcon/SystemIcon.vue";
// import stytemsRole from "../views/stytemsRole/stytemsRole.vue";
// import userManagement from "../views/userManagement/userManagement.vue";
// import Business from '../views/businessManagement/index.vue'
// import  organizaTion from '../views/organizationalManagement/index.vue'
// import  dataDictionary from '../views/dataDictionary/index.vue'
// import  StandardOperation from '../views/secondaryDev/standardOperation/index.vue'
// import  MenuConfig from '../views/secondaryDev/menuConfig/index.vue'
// import  ImageResources from '../views/secondaryDev/imageResources/index.vue'
// // const originalPush = VueRouter.prototype.push
// // VueRouter.prototype.push = function push(location) {
// //   return originalPush.call(this, location).catch(err => err)
// // }
// Vue.use(VueRouter);

// const routes = [
//   {
//     path: "/",
//     redirect: "/systemMenu",
//     component: SystemMenu,
//   },
//   // 系统菜单
//   {
//     path: "/systemMenu",
//     name: "systemMenu",
//     component: SystemMenu,
//   },
//   // 系统图标
//   {
//     path: "/systemicon",
//     name: "SystemIcon",
//     component: SystemIcon,
//   },
//   // 角色管理
//   {
//     path: "/role",
//     name: "stytemsRole",
//     component: stytemsRole,
//   },
//   // 用户管理
//   {
//     path: "/userManagement",
//     name: "userManagement",
//     component: userManagement,
//   },
//   // 启用管理
//   {
//     path: "/business",
//     name: "business",
//     component: Business,
//   },
//   // 组织管理
//   {
//     path: "/organization",
//     name: "organization",
//     component: organizaTion,
//   },
//   // 数据字典
//   { 
//     path: "/dataDictionary",
//     name: "dataDictionary",
//     component: dataDictionary,
//   },
//   // 二次开发--菜单配置
//   {
//     path: "/secondaryDev/menuConfig",
//     name: "menuConfig",
//     meta: {title: '菜单配置'},
//     component: MenuConfig
//   },
//   // 二次开发--标准操作
//   {
//     path: "/secondaryDev/standardOperation",
//     name: "standardOperation",
//     meta: { title: '标准操作' },
//     component: StandardOperation
//   },
//   // 二次开发--图片资源
//   {
//     path: "/secondaryDev/imageResources",
//     name: "imageResources",
//     meta: { title: '图片资源' },
//     component: ImageResources
//   }
// ];

// const router = new VueRouter({
//   mode: "history",
//   base: window.__POWERED_BY_QIANKUN__ ? "/stytems" : process.env.BASE_URL,
//   routes
// });

// export default router;
